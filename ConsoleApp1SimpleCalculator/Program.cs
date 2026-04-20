using System;

namespace SimpleCalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
           while (true)
           {
                

                Console.WriteLine("Введите первое число:");
                if (!double.TryParse(Console.ReadLine(), out double num1))
                {
                    Console.WriteLine("Ошибка. Введите число!");
                    continue;
                }

                Console.WriteLine("Введите оператор: + - / * %\n или Exit - для выхода ");
                string _operator = Console.ReadLine();
                if (_operator == "Exit")
                    break;


                if (_operator != "+" && _operator != "-" && _operator != "*" && _operator != "/" && _operator != "%" && _operator !="")
                {
                    Console.WriteLine("Неверный оператор!");
                    continue;
                }

                Console.WriteLine("Введите второе число");
                if (!double.TryParse(Console.ReadLine(),out double num2))
                {
                    Console.WriteLine("Ошибка. Введите число!");
                    continue;
                }

                double result = 0;
                bool isValidOperation = true;

                switch (_operator)
                {
                    case "+":
                        result = num1 + num2;
                        break;
                    case "-":
                        result = num2 - num1;
                        break;
                    case "*":
                        result = num1 * num2;
                        break;
                    case "/":
                        if (num2 == 0 | num1 == 0)
                        {
                            Console.WriteLine("Деление на 0 не возможно!");
                            isValidOperation = false;
                        }
                        else
                        {
                            result = num1 / num2;
                        }
                            
                        break;
                    case "%":
                        if(num2 == 0 | num1 == 0)
                        {
                            Console.WriteLine("Остаток от деление на 0 не возможен!");
                            isValidOperation = false;
                        }
                        else
                        {  result = num1 % num2; }
                        break;
                    default:
                        Console.WriteLine("Неисзвестная операция");
                        isValidOperation = false;
                        result = 0;
                        break;
                }
                if(isValidOperation)
                {
                    Console.WriteLine($"Результат {num1} {_operator} {num2} = {result}");
                }
                Console.WriteLine(new string('-',30));
           }
            Console.WriteLine("Спасиб");


        }
    }
}
