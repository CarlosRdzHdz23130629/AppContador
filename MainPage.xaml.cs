namespace AppContador
{
    public partial class MainPage : ContentPage
    {
        int team1Score = 0;
        int team2Score = 0;

        public MainPage()
        {
            InitializeComponent();
            UpdateScoresDisplay();
        }

        private void AddGoalTeam1(object sender, EventArgs e)
        {
            team1Score++;
            UpdateScoresDisplay();
        }

        private void AddGoalTeam2(object sender, EventArgs e)
        {
            team2Score++;
            UpdateScoresDisplay();
        }

        private void SubtractGoalTeam1(object sender, EventArgs e)
        {
        
            if (team1Score > 0)
            {
                team1Score--;
                UpdateScoresDisplay();
            }
        }

        private void SubtractGoalTeam2(object sender, EventArgs e)
        {
         
            if (team2Score > 0)
            {
                team2Score--;
                UpdateScoresDisplay();
            }
        }

        
        private void UpdateScoresDisplay()
        {
            Team1ScoreLabel.Text = team1Score.ToString();
            Team2ScoreLabel.Text = team2Score.ToString();
        }

        private void ResetScores(object sender, EventArgs e)
        {
            team1Score = 0;
            team2Score = 0;
            UpdateScoresDisplay();

            Team1NameEntry.Text = "Equipo A";
            Team2NameEntry.Text = "Equipo B";

        }
    }
}