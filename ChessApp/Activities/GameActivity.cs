using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Android;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Telephony;
using Android.Widget;
using AndroidX.AppCompat.App;
using AndroidX.Core.App;
using AndroidX.Core.Content;
using ChessApp.Database;
using ChessApp.Engine;
using ChessApp.Models;
using ChessApp.Receivers;
using ChessApp.Views;
using AlertDialog = AndroidX.AppCompat.App.AlertDialog;
using GameManager = ChessApp.Engine.GameManager;

namespace ChessApp.Activities
{
    /// <summary>
    /// Active chess gameplay screen integrating Custom View, AI Threading, CountDownTimer, SQLite, and CallStateReceiver.
    /// </summary>
    [Activity(Label = "Chess Match")]
    public class GameActivity : AppCompatActivity
    {
        private ChessBoardView boardView;
        private TextView tvStatus;
        private TextView tvWhiteTimer;
        private TextView tvBlackTimer;

        private readonly GameManager gameManager = new GameManager();
        private readonly ChessAI chessAI = new ChessAI();
        private DatabaseHelper dbHelper;
        private CallStateReceiver callReceiver;

        private bool isVsAI;
        private AIDifficulty difficulty = AIDifficulty.Medium;
        private string whitePlayerName;
        private string blackPlayerName;
        private bool isAIThinking;
        private bool isPaused;

        private int selectedRow = -1, selectedCol = -1;
        private List<Move> currentLegalMoves = new List<Move>();

        // 5 minutes per player (in milliseconds) for CountDownTimer (Rubric 10.8)
        private long whiteMillisLeft = 300_000;
        private long blackMillisLeft = 300_000;
        private ChessClockTimer activeTimer;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.activity_game);

            dbHelper = new DatabaseHelper();
            isVsAI = Intent.GetBooleanExtra("IsVsAI", false);
            string diffStr = Intent.GetStringExtra("Difficulty") ?? "Medium";
            Enum.TryParse(diffStr, out difficulty);
            whitePlayerName = Intent.GetStringExtra("WhitePlayer") ?? "Player 1";
            blackPlayerName = Intent.GetStringExtra("BlackPlayer") ?? "Player 2";

            boardView = FindViewById<ChessBoardView>(Resource.Id.chessBoardView);
            tvStatus = FindViewById<TextView>(Resource.Id.tvGameStatus);
            tvWhiteTimer = FindViewById<TextView>(Resource.Id.tvWhiteTimer);
            tvBlackTimer = FindViewById<TextView>(Resource.Id.tvBlackTimer);

            boardView.OnSquareTapped += HandleSquareTap;
            gameManager.OnCheck += color => Toast.MakeText(this, $"{color} is in Check!", ToastLength.Short).Show();
            gameManager.OnGameOver += HandleGameOver;

            FindViewById<Button>(Resource.Id.btnUndo).Click += (s, e) => HandleUndo();
            FindViewById<Button>(Resource.Id.btnResign).Click += (s, e) => ConfirmResign();

            callReceiver = new CallStateReceiver(() => RunOnUiThread(PauseMatch));
            RequestPhoneStatePermissionIfNeeded();

            RefreshBoardUI();
            StartTurnTimer();
        }

        private void HandleSquareTap(int row, int col)
        {
            if (isAIThinking || gameManager.IsGameOver || isPaused) return;
            if (isVsAI && gameManager.CurrentTurn == PieceColor.Black) return;

            // Check if user tapped a highlighted legal destination
            Move chosenMove = currentLegalMoves.Find(m => m.ToRow == row && m.ToCol == col);
            if (chosenMove != null)
            {
                if (chosenMove.PromotionType.HasValue)
                {
                    ShowPromotionDialog(chosenMove);
                }
                else
                {
                    CompletePlayerMove(chosenMove);
                }
                return;
            }

            // Otherwise select a piece belonging to the current player
            Piece tapped = gameManager.Board.Grid[row, col];
            if (tapped != null && tapped.Color == gameManager.CurrentTurn)
            {
                selectedRow = row;
                selectedCol = col;
                currentLegalMoves = gameManager.GetLegalMovesForSquare(row, col);
            }
            else
            {
                selectedRow = -1;
                selectedCol = -1;
                currentLegalMoves.Clear();
            }

            RefreshBoardUI();
        }

        private void CompletePlayerMove(Move move)
        {
            gameManager.ApplyMove(move);
            selectedRow = -1;
            selectedCol = -1;
            currentLegalMoves.Clear();
            RefreshBoardUI();

            if (!gameManager.IsGameOver)
            {
                StartTurnTimer();
                TriggerAITurnIfNeeded();
            }
        }

        private async void TriggerAITurnIfNeeded()
        {
            if (!isVsAI || gameManager.CurrentTurn != PieceColor.Black || gameManager.IsGameOver)
                return;

            isAIThinking = true;
            tvStatus.Text = $"{blackPlayerName} is thinking...";

            // Run Minimax on background thread (Rubric 6.7)
            Move aiMove = await Task.Run(() => chessAI.FindBestMove(gameManager, difficulty));

            RunOnUiThread(() =>
            {
                isAIThinking = false;
                if (aiMove != null && !gameManager.IsGameOver)
                {
                    gameManager.ApplyMove(aiMove);
                    RefreshBoardUI();
                    if (!gameManager.IsGameOver) StartTurnTimer();
                }
            });
        }

        private void ShowPromotionDialog(Move move)
        {
            string[] options = { "Queen", "Rook", "Bishop", "Knight" };
            PieceType[] types = { PieceType.Queen, PieceType.Rook, PieceType.Bishop, PieceType.Knight };

            new AlertDialog.Builder(this)
                .SetTitle("Promote Pawn")
                .SetItems(options, (s, args) =>
                {
                    move.PromotionType = types[args.Which];
                    CompletePlayerMove(move);
                })
                .SetCancelable(false)
                .Show();
        }

        private void HandleUndo()
        {
            if (isAIThinking || gameManager.Board.MoveHistory.Count == 0 || gameManager.IsGameOver) return;

            gameManager.Board.UndoLastMove();
            if (isVsAI && gameManager.Board.MoveHistory.Count > 0)
            {
                gameManager.Board.UndoLastMove(); // Undo both AI and Player move
            }
            selectedRow = -1;
            selectedCol = -1;
            currentLegalMoves.Clear();
            RefreshBoardUI();
        }

        private void ConfirmResign()
        {
            new AlertDialog.Builder(this)
                .SetTitle("Resign Match")
                .SetMessage("Are you sure you want to resign?")
                .SetPositiveButton("Yes", (s, e) => Finish())
                .SetNegativeButton("No", (s, e) => { })
                .Show();
        }

        private void HandleGameOver(GameResult result)
        {
            activeTimer?.Cancel();
            string summary = result.ToString();
            tvStatus.Text = $"Game Over: {summary}";

            // Persist match result to SQLite (Rubric Section 7)
            dbHelper.SaveGame(new GameRecord
            {
                WhitePlayer = whitePlayerName,
                BlackPlayer = blackPlayerName,
                Mode = isVsAI ? "AI" : "Local",
                Difficulty = isVsAI ? difficulty.ToString() : "None",
                ResultText = summary,
                TotalMoves = gameManager.Board.MoveHistory.Count,
                PlayedAt = DateTime.Now
            });

            new AlertDialog.Builder(this)
                .SetTitle("Game Over")
                .SetMessage(summary)
                .SetPositiveButton("Back to Menu", (s, e) => Finish())
                .SetCancelable(false)
                .Show();
        }

        private void RefreshBoardUI()
        {
            boardView.UpdateBoard(gameManager.Board, selectedRow, selectedCol, currentLegalMoves);
            if (!gameManager.IsGameOver)
            {
                string current = gameManager.CurrentTurn == PieceColor.White ? whitePlayerName : blackPlayerName;
                tvStatus.Text = $"Turn: {current} ({gameManager.CurrentTurn})";
            }
            UpdateTimerLabels();
        }

        private void StartTurnTimer()
        {
            activeTimer?.Cancel();
            long duration = gameManager.CurrentTurn == PieceColor.White ? whiteMillisLeft : blackMillisLeft;
            PieceColor side = gameManager.CurrentTurn;

            activeTimer = new ChessClockTimer(duration, 1000,
                millisLeft =>
                {
                    if (side == PieceColor.White) whiteMillisLeft = millisLeft;
                    else blackMillisLeft = millisLeft;
                    UpdateTimerLabels();
                },
                () => gameManager.EndByTimeout(side));

            activeTimer.Start();
        }

        private void UpdateTimerLabels()
        {
            tvWhiteTimer.Text = $"White: {FormatTime(whiteMillisLeft)}";
            tvBlackTimer.Text = $"Black: {FormatTime(blackMillisLeft)}";
        }

        private string FormatTime(long ms)
        {
            var span = TimeSpan.FromMilliseconds(ms);
            return $"{(int)span.TotalMinutes:D2}:{span.Seconds:D2}";
        }

        private void PauseMatch()
        {
            isPaused = true;
            activeTimer?.Cancel();
            tvStatus.Text = "Match Paused (Incoming Call)";
        }

        private void RequestPhoneStatePermissionIfNeeded()
        {
            if (ContextCompat.CheckSelfPermission(this, Manifest.Permission.ReadPhoneState) != Permission.Granted)
            {
                ActivityCompat.RequestPermissions(this, new[] { Manifest.Permission.ReadPhoneState }, 101);
            }
        }

        protected override void OnResume()
        {
            base.OnResume();
            RegisterReceiver(callReceiver, new IntentFilter(TelephonyManager.ActionPhoneStateChanged));
            if (isPaused && !gameManager.IsGameOver)
            {
                isPaused = false;
                StartTurnTimer();
                RefreshBoardUI();
            }
        }

        protected override void OnPause()
        {
            base.OnPause();
            UnregisterReceiver(callReceiver);
            activeTimer?.Cancel();
        }

        private class ChessClockTimer : CountDownTimer
        {
            private readonly Action<long> onTickAction;
            private readonly Action onFinishAction;

            public ChessClockTimer(long millisInFuture, long countDownInterval,
                Action<long> onTick, Action onFinish) : base(millisInFuture, countDownInterval)
            {
                onTickAction = onTick;
                onFinishAction = onFinish;
            }

            public override void OnTick(long millisUntilFinished) => onTickAction?.Invoke(millisUntilFinished);
            public override void OnFinish() => onFinishAction?.Invoke();
        }
    }
}
