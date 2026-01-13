using System;

namespace GameObjects
{
    abstract class GameObject
    {
        protected int posX;
        protected int posY;
        protected int prevX;
        protected int prevY;
        public int X => posX;
        public int Y => posY;
        public GameObject(int startX, int startY)
        {
            posX = startX;
            posY = startY;

            prevX = startX;
            prevY = startY;
        }
        public abstract void Update(char[,] maze);
        public virtual void Draw(char symbol, char[,] maze)
        {
            Console.CursorVisible = false;
            if (posX != prevX || posY != prevY)
            {
                Console.SetCursorPosition(prevX, prevY);
                char tile = maze[prevY, prevX];
                if (tile == '*' || tile == '/')
                    Console.Write(tile);
                else
                    Console.Write(' ');
            }
            Console.SetCursorPosition(posX, posY);
            Console.Write(symbol);
        }
        protected bool Move(int dx, int dy, char[,] maze)
        {
            int newX = posX + dx;
            int newY = posY + dy;
            int width = maze.GetLength(1);
            int height = maze.GetLength(0);
            if (newY == 7 && newX < 0) newX = width - 1;
            if (newY == 7 && newX >= width) newX = 0;
            if (newX < 0 || newX >= width || newY < 0 || newY >= height)
                return false;
            if (maze[newY, newX] != '#')
            {
                prevX = posX;
                prevY = posY;
                posX = newX;
                posY = newY;
                return true;
            }
            return false;
        }
    }
}
