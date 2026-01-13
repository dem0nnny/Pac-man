using System;

namespace GameObjects
{
    class Enemy : GameObject
    {
        protected int dx = 1;
        protected int dy = 0;
        private long lastMove = 0;
        private int speed = 200;
        public Enemy(int startX, int startY) : base(startX, startY) { }
        public override void Update(char[,] maze)
        {
            long now = Environment.TickCount64;
            if (now - lastMove < speed)
                return;

            lastMove = now;
            if (!Move(dx, dy, maze))
            {
                Random rnd = new Random();
                int dir = rnd.Next(4);

                (dx, dy) = dir switch
                {
                    0 => (1, 0),
                    1 => (-1, 0),
                    2 => (0, 1),
                    _ => (0, -1)
                };
            }
        }
        public void Draw(char symbol, char[,] maze)
        {
            base.Draw(symbol, maze);
        }
    }
}
