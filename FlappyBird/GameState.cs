namespace FlappyBird
{
    // Skor, hız ve oyun durumu bilgilerini tutan sınıf.
    public class GameState
    {
        public const int StartSpeed = 4;

        private int score;
        private int speed;
        private GameStatus status;

        public GameState()
        {
            Reset();
        }

        public int Score
        {
            get { return score; }
        }

        public int Speed
        {
            get { return speed; }
        }

        public GameStatus Status
        {
            get { return status; }
        }

        public void Start()
        {
            status = GameStatus.Running;
        }

        public void AddScore()
        {
            score++;
        }

        public void End()
        {
            status = GameStatus.GameOver;
        }

        // Yeni oyun için değerleri sıfırlar.
        public void Reset()
        {
            score = 0;
            speed = StartSpeed;
            status = GameStatus.Ready;
        }
    }
}