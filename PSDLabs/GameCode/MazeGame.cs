using System;
using System.Threading;
using GameObjects;
using HighScoreLibrary;

namespace GameCode
{
    class MazeGame
    {
        private Player player;
        private Enemy[] enemies;
        private char[,] maze;
        private bool isRunning;
        private HighScoreManager highScoreManager;

        public MazeGame()
        {
            Console.CursorVisible = false;
            highScoreManager = new HighScoreManager("highscores.txt");
            Initialize();
        }
        public void Run()
        {
            isRunning = true;

            Console.Clear();
            DrawMaze();
            player.Draw('P', maze);
            foreach (var e in enemies)
                e.Draw('E', maze);
            while (isRunning)
            {
                player.Update(maze);
                player.Draw('P', maze);
                foreach (var enemy in enemies)
                {
                    if (enemy is ChasingEnemy chaser)
                        chaser.ChaseUpdate(maze, player.X, player.Y);
                    else
                        enemy.Update(maze);

                    enemy.Draw('E', maze);
                }
                if (AllPelletsCollected())
                {
                    isRunning = false;
                    Console.Clear();
                    Console.WriteLine("YOU WIN!");
                    highScoreManager.EndOfGame(player.GetScore(), "WIN");
                    return;
                }
                foreach (var enemy in enemies)
                {
                    if (enemy.X == player.X && enemy.Y == player.Y)
                    {
                        isRunning = false;
                        Console.Clear();
                        Console.WriteLine("You were caught!");
                        highScoreManager.EndOfGame(player.GetScore(), "LOSE");
                        return;
                    }
                }
                Thread.Sleep(50);
            }
        }
        private bool AllPelletsCollected()
        {
            for (int y = 0; y < maze.GetLength(0); y++)
            {
                for (int x = 0; x < maze.GetLength(1); x++)
                {
                    if (maze[y, x] == '*')
                        return false;
                }
            }
            return true;
        }

        private void Initialize()
        {
            player = new Player(1, 1);

            enemies = new Enemy[]
            {
                new Enemy(25, 1),
                new Enemy(1, 20),
                new Enemy(25, 20)
            };
            Random rnd = new Random();
            int idx = rnd.Next(3);
            enemies[idx] = new ChasingEnemy(enemies[idx].X, enemies[idx].Y);
            maze = new char[,]
            {
                {'#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#'},
                {'#','*','*','*','*','*','*','*','*','*','*','*','*','#','*','*','*','*','*','*','*','*','*','*','*','*','#'},
                {'#','*','#','#','#','#','*','#','#','#','#','#','*','#','*','#','#','#','#','#','*','#','#','#','#','*','#'},
                {'#','*','#','#','#','#','*','#','#','#','#','#','*','*','*','#','#','#','#','#','*','#','#','#','#','*','#'},
                {'#','*','*','*','*','*','*','*','*','*','*','*','*','#','*','*','*','*','*','*','*','*','*','*','*','*','#'},
                {'#','*','#','#','#','#','*','#','*','#','#','#','#','#','#','#','#','#','*','#','*','#','#','#','#','*','#'},
                {'#','*','*','*','*','*','*','#','*','*','*','*','*','#','*','*','*','*','*','#','*','*','*','*','*','*','#'},
                {'/','*','*','*','*','#','*','#','#','#','#','#','*','#','*','#','#','#','#','#','*','#','*','#','*','*','/'},
                {'#','*','*','*','*','#','*','*','*','*','*','*','*','*','*','*','*','*','*','*','*','*','#','*','*','*','#'},
                {'#','*','#','#','#','#','*','#','*','#','#','#','#','#','#','#','#','#','*','#','*','#','#','#','#','*','#'},
                {'#','*','*','*','*','*','*','#','*','#','*','*','*','*','*','*','*','*','#','*','#','*','*','*','*','*','#'},
                {'#','*','#','#','#','#','*','#','*','#','#','#','#','#','#','#','#','#','*','#','*','#','#','#','#','*','#'},
                {'#','*','*','*','*','#','*','#','*','*','*','*','*','*','*','*','*','*','*','#','*','#','*','*','*','*','#'},
                {'#','#','#','#','*','#','*','#','*','#','#','#','#','#','#','#','#','#','*','#','*','#','*','#','#','#','#'},
                {'#','*','*','*','*','*','*','*','*','*','*','*','*','*','*','*','*','*','*','*','*','*','*','*','*','*','#'},
                {'#','*','#','#','#','#','*','#','#','#','#','#','*','#','*','#','#','#','#','#','*','#','#','#','#','*','#'},
                {'#','*','*','*','*','#','*','*','*','*','*','*','*','#','*','*','*','*','*','*','*','#','*','*','*','*','#'},
                {'#','#','#','#','*','#','*','#','*','#','#','#','#','#','#','#','#','#','*','#','*','#','*','#','#','#','#'},
                {'#','*','*','*','*','*','*','#','*','*','*','*','*','#','*','*','*','*','*','*','*','*','*','*','*','*','#'},
                {'#','*','#','#','#','#','*','#','#','#','#','#','*','#','*','#','#','#','#','#','*','#','#','#','#','*','#'},
                {'#','*','*','*','*','*','*','*','*','*','*','*','*','*','*','*','*','*','*','*','*','*','*','*','*','*','#'},
                {'#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#'},
            };
        }
        private void DrawMaze()
        {
            for (int y = 0; y < maze.GetLength(0); y++)
            {
                for (int x = 0; x < maze.GetLength(1); x++)
                {
                    Console.SetCursorPosition(x, y);
                    Console.Write(maze[y, x]);
                }
            }
        }
    }
}
