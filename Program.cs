//using System;

//namespace ConsoleApp
//{
//    class Program
//    {
//        static void Main(string[] args)
//        {
//            while (true)
//            {
//                Console.WriteLine("\n\tNumber System Converter");
//                Console.WriteLine("1. \tDecimal → Binary");
//                Console.WriteLine("2. \tDecimal → Octal");
//                Console.WriteLine("3. \tDecimal → Hexadecimal");
//                Console.WriteLine("4. \tBinary → Decimal");
//                Console.WriteLine("5. \tOctal → Decimal");
//                Console.WriteLine("6. \tHexadecimal → Decimal");
//                Console.WriteLine("0. \tExit");
//                Console.Write("\tYour choice: ");

//                string choice = Console.ReadLine();
//                if (choice == "0") break;

//                Console.Write("Enter the number: ");
//                string input = Console.ReadLine();

//                try
//                {
//                    string result;

//                    switch (choice)
//                    {
//                        case "1":
//                            result = Convert.ToString(int.Parse(input), 2);
//                            break;
//                        case "2":
//                            result = Convert.ToString(int.Parse(input), 8);
//                            break;
//                        case "3":
//                            result = Convert.ToString(int.Parse(input), 16);
//                            break;
//                        case "4":
//                            result = Convert.ToInt32(input, 2).ToString();
//                            break;
//                        case "5":
//                            result = Convert.ToInt32(input, 8).ToString();
//                            break;
//                        case "6":
//                            result = Convert.ToInt32(input, 16).ToString();
//                            break;
//                        default:
//                            Console.WriteLine("Invalid menu option");
//                            continue;
//                    }
//                    Console.WriteLine($"Result: {result}");
//                }
//                catch (FormatException)
//                {
//                    Console.WriteLine("Error: invalid number format");
//                }
//                catch (OverflowException)
//                {
//                    Console.WriteLine("Error: number is out of range for type int");
//                }
//                catch (Exception ex)
//                {
//                    Console.WriteLine($"Unknown error: {ex.Message}");
//                }
//                Console.WriteLine();
//            }
//        }
//    }
//}
