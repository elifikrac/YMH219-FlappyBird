namespace FlappyBird
{
    // Sağdan sola hareket eden bir boru (engel). GameObject sınıfından türetilmiştir.
    public class Pipe : GameObject
    {
        private int speed;
        private bool passed;

        public Pipe(int x, int y, int width, int height, int speed) : base(x, y, width, height)
        {
            this.speed = speed;
            this.passed = false;
        }

        public int Speed
        {
            get { return speed; }
            set { speed = value; }
        }

        // Kuş bu boruyu geçtiyse true olur (skor bir kez artsın diye).
        public bool Passed
        {
            get { return passed; }
            set { passed = value; }
        }

        // Boru ekranın tamamen solundan çıktıysa true döner.
        public bool IsOffScreen
        {
            get { return x + width < 0; }
        }

        // Boruyu hız kadar sola kaydırır.
        public override void Move()
        {
            x = x - speed;
        }
    }
}