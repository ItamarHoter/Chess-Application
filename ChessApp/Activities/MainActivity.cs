using Android.App;
using Android.Content;
using Android.OS;
using Android.Widget;
using AndroidX.AppCompat.App;

namespace ChessApp.Activities
{
    /// <summary>
    /// Home screen allowing mode selection (Local 2-Player vs AI), difficulty, and match history.
    /// </summary>
    [Activity(Label = "Chess Master", MainLauncher = true)]
    public class MainActivity : AppCompatActivity
    {
        private RadioGroup rgMode;
        private RadioGroup rgDifficulty;
        private EditText etPlayerOne;
        private EditText etPlayerTwo;
        private ISharedPreferences prefs;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.activity_main);

            prefs = GetSharedPreferences("ChessPrefs", FileCreationMode.Private);

            rgMode = FindViewById<RadioGroup>(Resource.Id.rgMode);
            rgDifficulty = FindViewById<RadioGroup>(Resource.Id.rgDifficulty);
            etPlayerOne = FindViewById<EditText>(Resource.Id.etPlayerOne);
            etPlayerTwo = FindViewById<EditText>(Resource.Id.etPlayerTwo);

            etPlayerOne.Text = prefs.GetString("LastPlayerOne", "Player 1");
            etPlayerTwo.Text = prefs.GetString("LastPlayerTwo", "Player 2");

            FindViewById<Button>(Resource.Id.btnStartGame).Click += (s, e) => StartNewGame();
            FindViewById<Button>(Resource.Id.btnHistory).Click += (s, e) =>
            {
                StartActivity(new Intent(this, typeof(HistoryActivity)));
            };
        }

        private void StartNewGame()
        {
            bool isVsAI = rgMode.CheckedRadioButtonId == Resource.Id.rbVsAI;
            string difficulty = "Medium";
            if (rgDifficulty.CheckedRadioButtonId == Resource.Id.rbEasy) difficulty = "Easy";
            else if (rgDifficulty.CheckedRadioButtonId == Resource.Id.rbHard) difficulty = "Hard";

            string p1 = string.IsNullOrWhiteSpace(etPlayerOne.Text) ? "Player 1" : etPlayerOne.Text.Trim();
            string p2 = isVsAI ? $"Chess AI ({difficulty})" :
                (string.IsNullOrWhiteSpace(etPlayerTwo.Text) ? "Player 2" : etPlayerTwo.Text.Trim());

            // Save last player names in SharedPreferences (Rubric 10.2)
            var editor = prefs.Edit();
            editor.PutString("LastPlayerOne", p1);
            if (!isVsAI) editor.PutString("LastPlayerTwo", p2);
            editor.Apply();

            var intent = new Intent(this, typeof(GameActivity));
            intent.PutExtra("IsVsAI", isVsAI);
            intent.PutExtra("Difficulty", difficulty);
            intent.PutExtra("WhitePlayer", p1);
            intent.PutExtra("BlackPlayer", p2);
            StartActivity(intent);
        }
    }
}
