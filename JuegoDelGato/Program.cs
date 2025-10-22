using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JuegoDelGato
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool goOut = false;
            Console.Clear();
            Console.WriteLine("====== 🎮 Juego del gato ======");
            Console.WriteLine("======Selecciona una opción: ======");
            Console.WriteLine("====== 1. Jugar ======");
            Console.WriteLine("====== 2. Salir ======");

            string option = Console.ReadLine();

            while(!goOut)
            {
                switch(option)
                {
                    case "1":
                        bool continueGame = play();

                        if(!continueGame)
                        {
                            goOut = true;
                        }
                        break;
                    case "2":
                        Console.WriteLine("\n Gracias por jugar.");
                        goOut = true;
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Intenta de nuevo");
                        break;
                }
            }
        }

        static bool play()
        {
            string[,] board = new string[3, 3];

            initBoard(board);

            string player = "X";
            int moves = 0;
            bool gameOver = false;

            while (moves < 9 && !gameOver)
            {
                Console.Clear();
                showBoard(board);
                int row, col;
                do
                {
                    Console.WriteLine($"\n Turno del jugador {player}");
                    Console.WriteLine("Ingresa la fila { 0-2 }");
                    string rowInput = Console.ReadLine();
                    Console.WriteLine("Ingrese la columna { 0-2 }");
                    col = int.Parse(Console.ReadLine());

                    if (!int.TryParse(rowInput, out row))
                    {
                        Console.WriteLine("Solo se admiten números enteros.");
                        continue;
                    }

                    if (row < 0 || row > 2 || col < 0 || col > 2)
                    {
                        Console.WriteLine("La opción que elegiste está fuera del rango");
                        continue;
                    }

                    if (board[row, col] != " ")
                    {
                        Console.WriteLine("Posición ocupada, selecciona otra porfavor ...");
                        continue;
                    }

                    break;
                } while (true);

                board[row, col] = player;
                moves++;

                if (ThereIsAWinner(board, player))
                {
                    Console.Clear();
                    showBoard(board);
                    Console.WriteLine($"Juego terminado: Ganador {player}");
                    gameOver = true;
                }
                else if (moves == 9)
                {
                    Console.Clear();
                    showBoard(board);
                    Console.WriteLine("Ya se terminaron los movimientos \n EMPATE !!!");
                    gameOver = true;
                }
                else
                {
                    player = (player == "X") ? "O" : "X";
                }
            }

            Console.WriteLine("¿Deseas reiniciar el juego  (s/n)?");
            string answer = Console.ReadLine()?.ToLower();

            if(answer == "s")
            {
                return true;
            } else
            {
                Console.WriteLine("Saliendo...");
                return false;
            }
        }

        static void initBoard(string[,] board)
        {
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    board[row, col] = " ";
                }
            }
        }

        static void showBoard(string[,] board)
        {
            for(int row = 0; row < 3; row++)
            {
                for(int col = 0; col < 3; col++)
                {
                    Console.Write($" {board[row, col]} ");

                    if(col < 2) Console.Write("|");
                }
                Console.WriteLine();
                if(row < 2) Console.WriteLine("---*---*---");
            }
        }

        static bool ThereIsAWinner(string[,] board, string player)
        {
            for (int i = 0; i < 3; i++) {
                if (board[i, 0] == player && board[i, 1] == player && board[i, 2] == player) return true;
            }

            for (int i = 0; i < 3; i++) {
                if (board[0, i] == player && board[1, i] == player && board[2, i] == player) return true;
            }

            if (board[0, 0] == player && board[1, 1] == player && board[2, 2] == player) return true;
            if(board[0, 2] == player && board[1, 1] == player && board[2, 0] == player) return true;

            return false;
        }
    }
}