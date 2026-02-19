using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace SnakeGame
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Snake C# Edition";
            Console.CursorVisible = false;

            int width = 30;
            int height = 20;
            int score = 0;

            var snake = new List<Position> { new Position(15, 10) };
            var direction = new Position(1, 0);
            var food = GenerateFood(width, height, snake);

            while (true)
            {
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true).Key;
                    if (key == ConsoleKey.UpArrow && direction.Y != 1) direction = new Position(0, -1);
                    else if (key == ConsoleKey.DownArrow && direction.Y != -1) direction = new Position(0, 1);
                    else if (key == ConsoleKey.LeftArrow && direction.X != 1) direction = new Position(-1, 0);
                    else if (key == ConsoleKey.RightArrow && direction.X != -1) direction = new Position(1, 0);
                }

                var head = new Position(snake[0].X + direction.X, snake[0].Y + direction.Y);

                if (head.X < 0 || head.X >= width || head.Y < 0 || head.Y >= height ||
                    snake.Any(s => s.X == head.X && s.Y == head.Y))
                {
                    Console.Clear();
                    Console.WriteLine($"Играта Свърши, Много добре! Точки: {score}");
                    break;
                }

                snake.Insert(0, head);

                if (head.X == food.X && head.Y == food.Y)
                {
                    score++;
                    food = GenerateFood(width, height, snake);
                }
                else
                {
                    snake.RemoveAt(snake.Count - 1);
                }

                Console.SetCursorPosition(0, 0);
                for (int y = 0; y < height; y++)
                {
                    string line = "";
                    for (int x = 0; x < width; x++)
                    {
                        if (snake[0].X == x && snake[0].Y == y) line += "O";
                        else if (snake.Any(s => s.X == x && s.Y == y)) line += "o";
                        else if (food.X == x && food.Y == y) line += "■";
                        else line += "·";
                    }
                    Console.WriteLine(line);
                }

                Thread.Sleep(100);
            }
        }

        static Position GenerateFood(int width, int height, List<Position> snake)
        {
            Random rand = new Random();
            Position newFood;
            do
            {
                newFood = new Position(rand.Next(0, width), rand.Next(0, height));
            } while (snake.Any(s => s.X == newFood.X && s.Y == newFood.Y));
            return newFood;
        }
    }

    class Position
    {
        public int X { get; set; }
        public int Y { get; set; }
        public Position(int x, int y) { X = x; Y = y; }
    }
}