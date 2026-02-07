using System;

namespace Chat_Bot
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Привет! Это чат-бот.");

            while (true)
            {
                Console.Write("Введи текст: ");
                string input = Console.ReadLine();

                if (input == "выход")
                {
                    break;
                }

                // Здесь можно добавлять логику для обработки ввода пользователя
                Console.WriteLine("Ответ чат-бота:");
                // Пишем ответ чат-бота
            }
        }
    }
}
