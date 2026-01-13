using System;

namespace GameObjects
{
    class ChasingEnemy : Enemy
    {
        private bool chasing = false;
        private long nextSwitch;
        private Random rnd;
        public ChasingEnemy(int x, int y) : base(x, y)
        {
            rnd = new Random();
            nextSwitch = Environment.TickCount64 + 2000;
        }
        public void ChaseUpdate(char[,] maze, int px, int py)
        {
            long now = Environment.TickCount64;
            if (now > nextSwitch)
            {
                chasing = !chasing;
                nextSwitch = now + (chasing ? 3500 : 2000);
            }
            if (chasing)
            {
                int dx = px > posX ? 1 : px < posX ? -1 : 0;
                int dy = py > posY ? 1 : py < posY ? -1 : 0;
                if (!Move(dx, 0, maze))
                {
                    Move(0, dy, maze);
                }
                return;
            }
            base.Update(maze);
        }
    }
}
