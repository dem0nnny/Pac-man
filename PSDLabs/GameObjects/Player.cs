namespace GameObjects
{
    class Player : GameObject
    {
        private int score = 0;
        public Player(int startX, int startY) : base(startX, startY) { }
        public override void Update(char[,] maze)
        {
            if (!Console.KeyAvailable)
                return;
            var key = Console.ReadKey(true).Key;
            switch (key)
            {
                case ConsoleKey.UpArrow: Move(0, -1, maze); break;
                case ConsoleKey.DownArrow: Move(0, 1, maze); break;
                case ConsoleKey.LeftArrow: Move(-1, 0, maze); break;
                case ConsoleKey.RightArrow: Move(1, 0, maze); break;
            }
            if (maze[posY, posX] == '*')
            {
                maze[posY, posX] = ' ';
                score++;
            }
        }

        public int GetScore() => score;
    }
}
