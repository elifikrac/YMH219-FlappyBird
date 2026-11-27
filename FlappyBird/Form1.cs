using System;
using System.IO.Pipelines;
using System.Windows.Forms;

namespace FlappyBird
{
    public partial class Form1 : Form
    {
        private const int GameTop = 40;       // oyun alanının üst sınırı (bilgi panelinin altı)
        private const int GroundY = 540;      // zeminin başladığı Y konumu
        private const int PipeWidth = 60;
        private const int GapHeight = 150;    // üst ve alt boru arasındaki boşluk
        private const int PipeSpacing = 240;  // iki engel arasındaki yatay mesafe
        private const int PipeCount = 2;      // ekrandaki engel sayısı

        private Bird bird;
        private GameState state;
        private Random random;

        // Engellerin nesneleri ve ekrandaki PictureBox karşılıkları (aynı indeks = aynı engel)
        private Pipe[] topPipes;
        private Pipe[] bottomPipes;
        private PictureBox[] topBoxes;
        private PictureBox[] bottomBoxes;

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true; // titremeyi azaltır

            random = new Random();
            state = new GameState();
            bird = new Bird(80, 270, GameTop);

            topPipes = new Pipe[PipeCount];
            bottomPipes = new Pipe[PipeCount];
            for (int i = 0; i < PipeCount; i++)
            {
                topPipes[i] = new Pipe(0, GameTop, PipeWidth, 0, state.Speed);
                bottomPipes[i] = new Pipe(0, 0, PipeWidth, 0, state.Speed);
            }

            topBoxes = new PictureBox[] { picTop1, picTop2 };
            bottomBoxes = new PictureBox[] { picBottom1, picBottom2 };

            NewGame();
        }

        // Oyunu başlangıç durumuna getirir.
        private void NewGame()
        {
            state.Reset();
            bird.Reset();

            for (int i = 0; i < PipeCount; i++)
                PlacePipe(i, 450 + i * PipeSpacing);

            lblMessage.Text = "SPACE veya ↑ tuşu ile başla";
            lblMessage.Visible = true;

            UpdateScreen();
            UpdateLabels();
            gameTimer.Start();
            this.ActiveControl = null; // Space tuşu butona değil forma gelsin
        }

        // i numaralı engeli verilen X konumuna yerleştirir, boşluğu rastgele seçer.
        private void PlacePipe(int i, int x)
        {
            int gapY = random.Next(GameTop + 50, GroundY - GapHeight - 50);

            topPipes[i].X = x;
            topPipes[i].Y = GameTop;
            topPipes[i].Height = gapY - GameTop;
            topPipes[i].Speed = state.Speed;
            topPipes[i].Passed = false;

            bottomPipes[i].X = x;
            bottomPipes[i].Y = gapY + GapHeight;
            bottomPipes[i].Height = GroundY - (gapY + GapHeight);
            bottomPipes[i].Speed = state.Speed;
        }

        // En sağdaki engelin X konumunu bulur.
        private int GetRightmostPipeX()
        {
            int max = 0;
            for (int i = 0; i < PipeCount; i++)
            {
                if (topPipes[i].X > max)
                    max = topPipes[i].X;
            }
            return max;
        }

        // Oyun döngüsü: Timer her çalıştığında nesneler hareket eder.
        private void gameTimer_Tick(object sender, EventArgs e)
        {
            if (state.Status != GameStatus.Running)
                return;

            bird.Move();

            for (int i = 0; i < PipeCount; i++)
            {
                topPipes[i].Move();
                bottomPipes[i].Move();

                // Kuş engeli geçtiyse skor artar.
                if (!topPipes[i].Passed && topPipes[i].X + PipeWidth < bird.X)
                {
                    topPipes[i].Passed = true;
                    state.AddScore();
                }

                // Ekrandan çıkan engel en sağdaki engelin arkasına taşınır.
                if (topPipes[i].IsOffScreen)
                    PlacePipe(i, GetRightmostPipeX() + PipeSpacing);
            }

            if (CheckCollision())
                GameOver();

            UpdateScreen();
            UpdateLabels();
        }

        // Kuş zemine veya bir boruya çarptı mı?
        private bool CheckCollision()
        {
            if (bird.Y + bird.Height >= GroundY)
                return true;

            for (int i = 0; i < PipeCount; i++)
            {
                if (bird.CollidesWith(topPipes[i]) || bird.CollidesWith(bottomPipes[i]))
                    return true;
            }
            return false;
        }

        private void GameOver()
        {
            state.End();
            gameTimer.Stop();
            lblMessage.Text = "GAME OVER\nSkor: " + state.Score + "\nYeni Oyun butonuna bas";
            lblMessage.Visible = true;
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Up)
            {
                if (state.Status == GameStatus.GameOver)
                    return;

                if (state.Status == GameStatus.Ready)
                {
                    state.Start();
                    lblMessage.Visible = false;
                }

                bird.Flap();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            NewGame();
        }

        // Nesnelerin konumlarını ekrandaki kontrollere aktarır.
        private void UpdateScreen()
        {
            picBird.Left = bird.X;
            picBird.Top = bird.Y;

            for (int i = 0; i < PipeCount; i++)
            {
                topBoxes[i].Left = topPipes[i].X;
                topBoxes[i].Top = topPipes[i].Y;
                topBoxes[i].Height = topPipes[i].Height;

                bottomBoxes[i].Left = bottomPipes[i].X;
                bottomBoxes[i].Top = bottomPipes[i].Y;
                bottomBoxes[i].Height = bottomPipes[i].Height;
            }
        }

        private void UpdateLabels()
        {
            lblScore.Text = "Skor: " + state.Score;
            lblSpeed.Text = "Hız: " + state.Speed;

            switch (state.Status)
            {
                case GameStatus.Ready:
                    lblStatus.Text = "Durum: Hazır";
                    break;
                case GameStatus.Running:
                    lblStatus.Text = "Durum: Oynanıyor";
                    break;
                case GameStatus.GameOver:
                    lblStatus.Text = "Durum: Oyun Bitti";
                    break;
            }
        }
    }
}