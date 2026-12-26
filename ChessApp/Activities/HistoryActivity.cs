using System.Collections.Generic;
using Android.App;
using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.AppCompat.App;
using AndroidX.RecyclerView.Widget;
using ChessApp.Database;

namespace ChessApp.Activities
{
    /// <summary>
    /// Displays saved match history from SQLite inside a RecyclerView (Rubric 6.2 & Section 7).
    /// </summary>
    [Activity(Label = "Match History")]
    public class HistoryActivity : AppCompatActivity
    {
        private RecyclerView recyclerView;
        private DatabaseHelper dbHelper;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.activity_history);

            dbHelper = new DatabaseHelper();
            recyclerView = FindViewById<RecyclerView>(Resource.Id.rvHistory);
            recyclerView.SetLayoutManager(new LinearLayoutManager(this));

            List<GameRecord> records = dbHelper.GetAllGames();
            recyclerView.SetAdapter(new HistoryAdapter(records));
        }

        private class HistoryAdapter : RecyclerView.Adapter
        {
            private readonly List<GameRecord> items;

            public HistoryAdapter(List<GameRecord> items) => this.items = items;

            public override int ItemCount => items.Count;

            public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType)
            {
                View view = LayoutInflater.From(parent.Context)
                    .Inflate(Resource.Layout.item_game_record, parent, false);
                return new HistoryViewHolder(view);
            }

            public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
            {
                var vh = (HistoryViewHolder)holder;
                var rec = items[position];
                vh.Title.Text = $"{rec.WhitePlayer} vs {rec.BlackPlayer} ({rec.Mode})";
                vh.Subtitle.Text = $"{rec.ResultText} • {rec.TotalMoves} moves • {rec.PlayedAt:g}";
            }

            private class HistoryViewHolder : RecyclerView.ViewHolder
            {
                public TextView Title { get; }
                public TextView Subtitle { get; }

                public HistoryViewHolder(View itemView) : base(itemView)
                {
                    Title = itemView.FindViewById<TextView>(Resource.Id.tvRecordTitle);
                    Subtitle = itemView.FindViewById<TextView>(Resource.Id.tvRecordSubtitle);
                }
            }
        }
    }
}
