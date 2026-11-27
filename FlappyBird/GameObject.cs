namespace FlappyBird
{
    // Oyundaki tüm nesnelerin (kuş ve borular) ortak özelliklerini tutan
    // soyut (abstract) temel sınıf. Bird ve Pipe sınıfları bu sınıftan türetilir.
    public abstract class GameObject
    {
        protected int x;
        protected int y;
        protected int width;
        protected int height;

        public GameObject(int x, int y, int width, int height)
        {
            this.x = x;
            this.y = y;
            this.width = width;
            this.height = height;
        }

        public int X
        {
            get { return x; }
            set { x = value; }
        }

        public int Y
        {
            get { return y; }
            set { y = value; }
        }

        public int Width
        {
            get { return width; }
        }

        public int Height
        {
            get { return height; }
            set
            {
                if (value < 0) height = 0;
                else height = value;
            }
        }

        // Her nesne kendi hareketini türetilen sınıfta tanımlar.
        public abstract void Move();

        // İki dikdörtgenin üst üste gelip gelmediğini koşullarla kontrol eder.
        public bool CollidesWith(GameObject other)
        {
            if (x + width < other.X) return false;          // bu nesne diğerinin solunda
            if (x > other.X + other.Width) return false;    // bu nesne diğerinin sağında
            if (y + height < other.Y) return false;         // bu nesne diğerinin üstünde
            if (y > other.Y + other.Height) return false;   // bu nesne diğerinin altında
            return true;
        }
    }
}