namespace FlappyBird
{
    // Oyuncunun kontrol ettiği kuş. GameObject sınıfından türetilmiştir.
    public class Bird : GameObject
    {
        private const int Gravity = 1;          // her adımda hıza eklenen yer çekimi
        private const int FlapPower = -11;      // zıplama anında verilen hız (yukarı)
        private const int MaxFallSpeed = 10;    // en fazla düşme hızı

        private int startY;
        private int topLimit;
        private int velocity;

        public Bird(int x, int y, int topLimit) : base(x, y, 34, 26)
        {
            this.startY = y;
            this.topLimit = topLimit;
            this.velocity = 0;
        }

        public int Velocity
        {
            get { return velocity; }
        }

        // Kuşu yukarı doğru zıplatır.
        public void Flap()
        {
            velocity = FlapPower;
        }

        // Yer çekimi etkisiyle kuşun konumunu günceller.
        public override void Move()
        {
            velocity = velocity + Gravity;
            if (velocity > MaxFallSpeed)
                velocity = MaxFallSpeed;

            y = y + velocity;

            // Kuş ekranın üstünden dışarı çıkamaz.
            if (y < topLimit)
            {
                y = topLimit;
                velocity = 0;
            }
        }

        // Kuşu başlangıç konumuna döndürür.
        public void Reset()
        {
            y = startY;
            velocity = 0;
        }
    }
}