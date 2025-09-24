using System;
using System.Threading;

namespace ConsoleApp1
{
    internal class Program
    { // Output your image // clear the screen //Console.Clear(); //uk country ball 

        // Full Block Character 
        private const char wallchar = '\u2588';

        // Space Character 
        private const char mazechar = '\u0020';

        // Colours 
        static ConsoleColor color1 = ConsoleColor.White;
        static ConsoleColor color2 = ConsoleColor.Black;
        static ConsoleColor color3 = ConsoleColor.Blue;
        static ConsoleColor color4 = ConsoleColor.Red;
        static ConsoleColor color5 = ConsoleColor.Yellow;
        static ConsoleColor color6 = ConsoleColor.Cyan;
        static ConsoleColor color7 = ConsoleColor.DarkRed;


        static private int[][] mazeLayout =
        {
            new[] {1, 1, 1, 1, 1, 1, 1, 1, 2, 2, 2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1},
            new[] {1, 1, 1, 1, 1, 1, 1, 2, 2, 2, 2, 2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1},
            new[] {1, 1, 1, 1, 1, 1, 1, 2, 2, 2, 2, 2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1},
            new[] {1, 1, 1, 1, 1, 1, 1, 2, 2, 2, 2, 2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 7, 7, 7, 7, 7, 1, 7, 1, 1, 1, 7, 1, 1, 7, 7, 1, 1, 7, 7, 7, 1, 1, 7, 7, 1, 1, 7, 7, 7, 7, 7, 1, 1, 7, 7, 1, 1, 7, 1, 1, 1, 7, 1, 1, 7, 7, 7, 1, 1, 1, 1},
            new[] {1, 1, 1, 1, 1, 1, 1, 2, 2, 2, 2, 2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 7, 1, 1, 1, 7, 7, 1, 7, 7, 1, 7, 1, 1, 7, 1, 7, 1, 1, 1, 7, 1, 1, 7, 1, 1, 1, 7, 1, 1, 1, 7, 1, 1, 7, 1, 7, 1, 1, 7, 1, 1, 7, 1, 1, 1, 1, 1, 1, 1},
            new[] {1, 1, 1, 1, 1, 1, 1, 2, 2, 2, 2, 2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 7, 1, 1, 1, 7, 1, 7, 1, 7, 1, 7, 1, 1, 7, 1, 7, 1, 1, 1, 7, 1, 1, 7, 1, 1, 1, 7, 1, 1, 1, 7, 1, 1, 7, 1, 7, 1, 1, 1, 1, 1, 7, 1, 1, 1, 1, 1, 1, 1},
            new[] {1, 1, 1, 1, 1, 1, 1, 2, 2, 2, 2, 2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 7, 1, 1, 1, 7, 1, 1, 1, 7, 1, 7, 7, 7, 1, 1, 7, 7, 1, 1, 7, 7, 7, 1, 1, 1, 1, 7, 1, 1, 1, 7, 7, 7, 7, 1, 7, 1, 1, 1, 1, 1, 1, 7, 7, 1, 1, 1, 1, 1},
            new[] {1 ,1, 1, 1, 1, 1, 1, 2, 2, 2, 2, 2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 7, 1, 1, 1, 7, 1, 1, 1, 7, 1, 7, 1, 1, 1, 1, 7, 1, 1, 1, 7, 1, 1, 7, 1, 1, 1, 7, 1, 1, 1, 7, 1, 1, 7, 1, 7, 1, 1, 1, 1, 1, 1, 1, 1, 7, 1, 1, 1, 1},
            new[] {1, 1, 1, 1, 1, 1, 1, 2, 2, 2, 2, 2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 7, 1, 1, 1, 7, 1, 1, 1, 7, 1, 7, 1, 1, 1, 1, 7, 1, 1, 1, 7, 1, 1, 7, 1, 1, 1, 7, 1, 1, 1, 7, 1, 1, 7, 1, 7, 1, 1, 1, 1, 1, 1, 1, 1, 7, 1, 1, 1, 1},
            new[] {1, 1, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 1, 1, 1, 1, 7, 7, 7, 7, 7, 1, 7, 1, 1, 1, 7, 1, 7, 1, 1, 1, 1, 7, 7, 7, 1, 7, 1, 1, 7, 1, 7, 7, 7, 7, 7, 1, 7, 1, 1, 7, 1, 7, 7, 7, 1, 1, 1, 7, 7, 7, 1, 1, 1, 1, 1},
            new[] {1, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1},
            new[] {1, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1},
            new[] {1, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1},
            new[] {1, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1},
            new[] {1, 1, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 7, 7, 1, 1, 7, 7, 7, 7, 7, 1, 1, 7, 7, 7, 1, 7, 7, 7, 1, 1, 1, 1, 1, 1, 7, 7, 7, 7, 7, 1, 1, 7, 7, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1},
            new[] {1, 1, 1, 1, 2, 2, 3, 3, 1, 4, 4, 4, 4, 1, 3, 3, 2, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 7, 1, 1, 7, 1, 1, 1, 7, 1, 1, 1, 7, 1, 1, 1, 1, 7, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 7, 1, 1, 1, 7, 1, 1, 7, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1},
            new[] {1, 1, 1, 2, 2, 1, 3, 3, 1, 4, 4, 4, 4, 1, 3, 3, 1, 2, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 7, 1, 1, 7, 1, 1, 1, 7, 1, 1, 1, 7, 1, 1, 1, 1, 7, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 7, 1, 1, 1, 7, 1, 1, 7, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1},
            new[] {1, 1, 2, 2, 4, 4, 1, 3, 1, 4, 4, 4, 4, 1, 3, 1, 4, 4, 2, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 7, 7, 7, 1, 1, 1, 1, 7, 1, 1, 1, 1, 7, 7, 1, 1, 7, 7, 1, 1, 1, 1, 1, 1, 1, 1, 1, 7, 1, 1, 1, 7, 1, 1, 7, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1},
            new[] {1, 2, 2, 1, 4, 4, 4, 1, 1, 4, 4, 4, 4, 1, 1, 4, 4, 4, 1, 2, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 7, 1, 1, 7, 1, 1, 1, 7, 1, 1, 1, 1, 1, 1, 7, 1, 7, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 7, 1, 1, 1, 7, 1, 1, 7, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1},
            new[] {1, 2, 3, 3, 1, 4, 4, 4, 1, 4, 4, 4, 4, 1, 4, 4, 4, 1, 3, 3, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 7, 1, 1, 7, 1, 1, 1, 7, 1, 1, 1, 1, 1, 1, 7, 1, 7, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 7, 1, 1, 1, 7, 1, 1, 7, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1},
            new[] {1, 2, 3, 3, 3, 1, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 1, 3, 3, 3, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 7, 1, 1, 7, 1, 7, 7, 7, 7, 7, 1, 7, 7, 7, 1, 1, 7, 7, 7, 1, 1, 1, 1, 1, 1, 1, 1, 7, 1, 1, 1, 1, 7, 7, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1},
            new[] {1, 2, 1, 1, 1, 1, 1, 2, 2, 4, 4, 4, 4, 5, 5, 1, 1, 1, 1, 1, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1},
            new[] {1, 2, 4, 4, 4, 4, 2, 1, 1, 2, 4, 4, 5, 6, 6, 5, 4, 4, 4, 4, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1},
            new[] {1, 2, 4, 4, 4, 4, 2, 1, 1, 2, 4, 4, 5, 6, 6, 5, 4, 4, 4, 4, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1},
            new[] {1, 2, 4, 4, 4, 4, 4, 2, 2, 4, 4, 4, 4, 5, 5, 5, 4, 4, 4, 4, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 7, 7, 1, 1, 1, 7, 7, 1, 1, 7, 1, 1, 1, 7, 1, 7, 7, 7, 1, 1, 7, 7, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1},
            new[] {1, 2, 1, 1, 1, 1, 1, 4, 4, 4, 4, 4, 4, 4, 4, 5, 5, 5, 1, 1, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 7, 1, 1, 7, 1, 7, 1, 1, 7, 1, 7, 1, 1, 1, 7, 1, 7, 1, 1, 1, 7, 1, 1, 7, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1},
            new[] {1, 2, 3, 3, 3, 1, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 1, 5, 5, 5, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 7, 1, 1, 7, 1, 7, 1, 1, 7, 1, 7, 1, 1, 1, 7, 1, 7, 1, 1, 1, 7, 1, 1, 7, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1},
            new[] {1, 2, 3, 3, 1, 4, 4, 4, 1, 4, 4, 4, 4, 1, 4, 4, 4, 1, 3, 3, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 7, 7, 7, 1, 1, 7, 1, 1, 7, 1, 7, 1, 1, 1, 7, 1, 7, 7, 1, 1, 7, 7, 7, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1},
            new[] {1, 2, 2, 1, 4, 4, 4, 1, 1, 4, 4, 4, 4, 1, 1, 4, 4, 4, 1, 2, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 7, 1, 1, 1, 1, 7, 1, 1, 7, 1, 7, 1, 7, 1, 7, 1, 7, 1, 1, 1, 7, 1, 7, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1},
            new[] {1, 1, 2, 2, 4, 4, 1, 3, 1, 4, 4, 4, 4, 1, 3, 1, 4, 4, 2, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 7, 1, 1, 1, 1, 7, 1, 1, 7, 1, 7, 7, 1, 7, 7, 1, 7, 1, 1, 1, 7, 1, 7, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1},
            new[] {1, 1, 1, 2, 2, 1, 3, 3, 1, 4, 4, 4, 4, 1, 3, 3, 1, 2, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 7, 1, 1, 1, 1, 1, 7, 7, 1, 1, 7, 1, 1, 1, 7, 1, 7, 7, 7, 1, 7, 1, 7, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1},
            new[] {1, 1, 1, 1, 2, 2, 3, 3, 1, 4, 4, 4, 4, 1, 3, 3, 2, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1},
            new[] {1, 1, 1, 1, 1, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1}
            };


        public static void WelcomeScreen()
        {


            //Console.SetWindowSize(10, 10); 

            // mazechar (space) with use this line 
            Console.BackgroundColor = ConsoleColor.White;
            // wallchar (block) with use this line      
            Console.ForegroundColor = ConsoleColor.DarkBlue;

            Console.WriteLine("");

            //Make maze 
            for (int i = 0; i < mazeLayout.Length; i++)
            {
                for (int j = 0; j < mazeLayout[i].Length; j++)
                {

                    switch (mazeLayout[i][j])
                    {
                        case 5:
                            Console.BackgroundColor = color5;
                            Console.Write(mazechar);
                            break;

                        case 4:
                            Console.BackgroundColor = color4;
                            Console.Write(mazechar);
                            break;

                        case 3:
                            Console.BackgroundColor = color3;
                            Console.Write(mazechar);
                            break;

                        case 2:
                            Console.BackgroundColor = color2;
                            Console.Write(mazechar);
                            break;

                        case 1:
                            Console.BackgroundColor = color1;
                            Console.Write(mazechar);
                            break;

                        case 6:
                            Console.BackgroundColor = color6;
                            Console.Write(mazechar);
                            break;

                        case 7:
                            Console.BackgroundColor = color7;
                            Console.Write(mazechar);
                            break;
                    }


                    //Console.Write(Convert.ToBoolean(mazeLayout[i][j]) ? wallchar : mazechar); 
                }

                Console.ResetColor();

                Console.Write("\n");
            }



        }





        static void Main(string[] args)
        {

            WelcomeScreen();

            Thread.Sleep(1000);

            //Console.Title = "Write and WriteLine examples"; 
            //Console.ForegroundColor = ConsoleColor.Cyan; 
            //Console.Write("Write example 01"); 
            //Console.groundColor = ConsoleColor.Yellow; 
            //Console.WriteLine("WriteLine example 02"); 
            //Console.ForegroundColor = ConsoleColor.Green; 
            //Console.Write("Write example 03"); 
            //Console.ForegroundColor = ConsoleColor.White; 
            //Console.Write("Write example 04"); 
            //Console.ForegroundColor = ConsoleColor.Magenta; 
            //Console.WriteLine("WriteLine example 05"); 
            //Console.BackgroundColor = ConsoleColor.DarkGreen; 

            Console.Clear();
            Console.BackgroundColor = ConsoleColor.Black;
            bool direction = false;
            do
            {
                Console.WriteLine("Enter direction");
                var _Key = Console.ReadKey(true);


                switch (_Key.Key)
                {
                    case ConsoleKey.A:
                        Console.WriteLine("A");
                        direction = true;
                        break;
                    case ConsoleKey.RightArrow:
                        Console.WriteLine("Right Arrow");
                        direction = true;
                        break;
                    case ConsoleKey.LeftArrow:
                        Console.WriteLine("Left Arrow");
                        direction = true;
                        break;
                    case ConsoleKey.UpArrow:
                        Console.WriteLine("Up Arrow");
                        direction = true;
                        break;
                    case ConsoleKey.DownArrow:
                        Console.WriteLine("Down Arrow");
                        direction = true;
                        break;
                    default:
                        Console.WriteLine("Other Arrow");
                        direction = true;
                        break;

                }
            } while (direction == false);




            Thread.Sleep(1000);
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Hello there");
            Thread.Sleep(1000);
            Console.Clear();


            Console.WriteLine(@"                                @@@@@@@@                
                               @@@@@@@@@@               
                             @@@@%%@@%%@@@@             
                            (@@@ @@@@@@ @@@             
                             @@@@@@@@@@@@@@             
                              @@@@    @@@@              
                                (@@@@@@@.   ");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(@"                               @@@@@@@@@@@              
                              @@@@@@@@@@@@@             
                            @@@@@@@@@@(@@@@@&           
                           @@@@@, @@@@( ,@@@@@          
                         @@@@@@   @@@@(   @@@@@@        
                        @@@@@     @@@@(    &@@@@@       
                         @@@      @@@@(      @@@        
                                  @@@@(                 
                                  @@@@(                 
                                  @@@@(                 
                                  @@@@(                 
                                  @@@@(                 
                                 (@@@@@@                 
                                 @@@@@@@@,               
                               .@@@@@@@@@@               
                               @@@@@  @@@@@              
                              @@@@@    @@@@@             
                             @@@@@      @@@@@            
                            @@@@@        @@@@@           
                           @@@@@          @@@@@          
                          @@@@@            @@@@(         
  

"); Thread.Sleep(500);

            Console.WriteLine("mine name is Jim. What is your name?");
            //Console.ReadLine(); 
            string myName = Console.ReadLine();
            Console.WriteLine("Hello " + myName);
            Console.WriteLine("there is a castle up ahead");
            Thread.Sleep(2000);

            // clears the screen 
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Clear();
            Console.WriteLine(@" 
   zz.                        zz. 
 |Z                        |Z 
 |                         | 
_L__                      _| 
  

(_) _ / 

 /\ /\ / 

 () | | () | U || |________| U | |u | | | __ | | | u| | | | | |||| | | | | -------------""""-------------- "); //Add the “System.Threading;” to the header 

            //Console.WriteLine("Sleep for 2 seconds."); 
            Thread.Sleep(500);

            // clears the screen 
            Console.Clear();
            Console.WriteLine(@"   
 
 |Zz.                      |Zz. 
 |                         | 
_L__                      _| 
  

(_) _ / 

 /\ /\ / 

 () | | () | U || |________| U | |u | | | __ | | | u| | | | | |||| | | | | -------------""""-------------- "); // clears the screen //Add the “System.Threading;” to the header 

            //Console.WriteLine("Sleep for 2 seconds."); 
            Thread.Sleep(500);

            Console.Clear();
            Console.WriteLine(@" 
   zz.                       zz. 
 |Z                        |Z 
 |                         | 
_L__                      _| 
  

(_) _ / 

 /\ /\ / 

 () | | () | U || |________| U | |u | | | __ | | | u| | | | | |||| | | | | -------------""""-------------- "); //Add the “System.Threading;” to the header 

            //Console.WriteLine("Sleep for 2 seconds."); 
            Thread.Sleep(500);

            // clears the screen 
            Console.Clear();
            Console.WriteLine(@"   
 
 |Zz.                      |Zz. 
 |                         | 
_L__                      _| 
  

(_) _ / 

 /\ /\ / 

 () | | () | U || |________| U | |u | | | __ | | | u| | | | | |||| | | | | -------------""""-------------- "); // clears the screen //Add the “System.Threading;” to the header 

            //Console.WriteLine("Sleep for 2 seconds."); 
            Thread.Sleep(500);

            Console.Clear();
            Console.WriteLine(@" 
   zz.                       zz. 
 |Z                        |Z 
 |                         | 
_L__                      _| 
  

(_) _ / 

 /\ /\ / 

 () | | () | U || |________| U | |u | | | __ | | | u| | | | | |||| | | | | -------------""""-------------- "); //Add the “System.Threading;” to the header 

            //Console.WriteLine("Sleep for 2 seconds."); 
            Thread.Sleep(500);

            // clears the screen 
            Console.Clear();
            Console.WriteLine(@"   
 
 |Zz.                      |Zz. 
 |                         | 
_L__                      _| 
  

(_) _ / 

 /\ /\ / 

 () | | () | U || |________| U | |u | | | __ | | | u| | | | | |||| | | | | -------------""""-------------- "); // clears the screen //Add the “System.Threading;” to the header 

            //Console.WriteLine("Sleep for 2 seconds."); 
            Thread.Sleep(500);

            Console.Clear();
            Console.WriteLine(@" 
   zz.                       zz. 
 |Z                        |Z 
 |                         | 
_L__                      _| 
  

(_) _ / 

 /\ /\ / 

 () | | () | U || |________| U | |u | | | __ | | | u| | | | | |||| | | | | -------------""""-------------- "); //Add the “System.Threading;” to the header 

            //Console.WriteLine("Sleep for 2 seconds."); 
            Thread.Sleep(500);

            // clears the screen 
            Console.Clear();
            Console.WriteLine(@"   
 
 |Zz.                      |Zz. 
 |                         | 
_L__                      _| 
  

(_) _ / 

 /\ /\ / 

 () | | () | U || |________| U | |u | | | __ | | | u| | | | | |||| | | | | -------------""""-------------- "); // clears the screen //Add the “System.Threading;” to the header 

            //Console.WriteLine("Sleep for 2 seconds."); 
            Thread.Sleep(500);

            Console.Clear();
            Console.WriteLine(@" 
   zz.                       zz. 
 |Z                        |Z 
 |                         | 
_L__                      _| 
  

(_) _ / 

 /\ /\ / 

 () | | () | U || |________| U | |u | | | __ | | | u| | | | | |||| | | | | -------------""""-------------- "); Console.Clear();

            Console.WriteLine("will you help me overthrow this tyrant?");
            Console.WriteLine("here is what he looks like");
            Thread.Sleep(1000);
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine(@"                                        
       .@@@,  #@@(   &@@*            
       @@@@@ %@@@@( @@@@@,           
        @@(   (@@,   %@%             
       ,@@@%  @@@@   @@@(            
      /@@@@@ %@@@@(,@@@@@, 
      @@@@@@@@@@@@@@@@@@@@           
      @@@@@@@@@@@@@@@@@@@@");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(@"          (@@@@@@@@@@@@@@@@@@,           
     %@@@@@&  (@@#  %@@@@@,          
     %@@@@@@@@@@@@@@@@@@@@(          
     %@@@@@@@@@@@@@@@@@@@@(          
      @@@@@@@@@@@@@@@@@@@@           
      /@@@@@@(    (@@@@@@            
        (@@@@@%((%@@@@@*             
           @@@@@@@@@@@               
         .@@@@@@@@@@@@@.             
        #@@@@@@@@@@@@@@@#            
       @@@@@@@@@@@@@@@@@@@           
      @@@@@@@@@@@@@@@@@@@@@          
     @@@@@@@@@@@@@@&@@@@@@@@         
   /@@@@@@@% @@@@@@% %@@@@@@@/       
  &@@@@@@@(  @@@@@@%  (@@@@@@@&      
 @@@@@@@@,   @@@@@@%   ,@@@@@@@@     
  

,@@@@@@@@ @@@@@@% @@@@@@@@, 

 @@@@@@@# @@@@@@% #@@@@@@@( /@@@@@@, @@@@@@% ,@@@@@@/ /// @@@@@@% */// 

 @@@@@@% 

 @@@@@@% 

 @@@@@@% 

 @@@@@@% 

 @@@@@@% 

 @@@@@@% 

 @@@@@@% 

 #@@@@@@% 

 ,@@@@@@@@ 

 (@@@@@@@@@@. 

 @@@@@@@@@@@@ 

 &@@@@@@@@@@@@# 

 @@@@@@@&@@@@@@@% 

 ,@@@@@@@ @@@@@@@ 

 ,@@@@@@@, %@@@@@@@. 

 @@@@@@@/ #@@@@@@@ 

 &@@@@@@@ @@@@@@@( 

 @@@@@@@& ,@@@@@@@/ 

 ,@@@@@@@ @@@@@@@ 

 .@@@@@@@( %@@@@@@@ 

 @@@@@@@/ @@@@@@@& 

 %@@@@@@@ @@@@@@@( 

 @@@@@@@ ,@@@@@@@ 

 @@@@@@ @@@@@( "); Thread.Sleep(2000); Console.Clear();

            bool inCastle = false;

            while (inCastle == false)
            {
                Console.WriteLine(" You reach the castle. Do you want to go in or around?");
                string newdirection = "    ";

                newdirection = Console.ReadLine();

                string myDirection = newdirection.ToUpper();


                myDirection = myDirection.Substring(0, 1);

                if (myDirection == "I")
                {
                    inCastle = true;
                    Console.WriteLine("You choose the path which leads into the castle.", newdirection);
                    Console.WriteLine("you went into the castle. Inside was a path  leading left and a path leading right. You hear a guard coming from the    right. What path do you choose? The left or right?");
                    string direction1 = Console.ReadLine();
                    string myDirection1 = direction1.ToUpper();
                    myDirection1 = myDirection1.Substring(0, 1);

                    if (myDirection1 == "L")
                    {
                        Console.Clear();

                        Console.WriteLine("You went to the {0} where you come across a different crossway. This is strange. Going to the right seeming leads to   the throne room and going left leads to a place that looks really bright", direction1);
                        Console.WriteLine("Which way do you go?");
                        string direction2 = Console.ReadLine();
                        string myDirection2 = direction2.ToUpper();
                        myDirection2 = myDirection2.Substring(0, 1);

                        if (myDirection2 == "L")
                        {
                            Console.Clear();

                            Console.WriteLine("You went to the {0} and are now outside. You can go left or right. The choice is up to you.What is your choice", direction2);
                            string direction3 = Console.ReadLine();
                            string myDirection3 = direction3.ToUpper();
                            myDirection3 = myDirection3.Substring(0, 1);

                            if (myDirection3 == "L")
                            {
                                Console.Clear();

                                Console.WriteLine("You went left and are now back you came from. Jim is really annoyed and snaps you neck for wasting time");
                            }
                            else
                            {
                                Console.WriteLine("You went to the right where you find someone Jim worked with previously. His head is torn from his body.You feel a sharp pain as you realise Jim had stabbed you. He wispers something in your ear that you couldnt understand before you head  to turned to face him while your body remains stationary", direction3);
                            }

                        }
                        else
                        {
                            Console.WriteLine("You went to the {0} where you run into the throne room. The king sees you. He orders your capture and prompt execution.You are taken outside and beheaded", direction2);
                        }

                    }
                    else
                    {
                        Console.WriteLine("You went to the {0} where you run into the guard and are killed on the spot", newdirection);
                    }
                }
                else
                {
                    Console.WriteLine("You choose the path which leads all they around the castle.", newdirection);

                }
            }


        }
    }


}


