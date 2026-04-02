﻿using System;

class Program
{
    static void Main()
    {
        string fio = "Маркин Николай Владимирович";
        string group = "ИСП-232";
        string date = "13.03.2026";

        while (true)
        {
            Console.WriteLine("\n1 — Показать ФИО");
            Console.WriteLine("2 — Показать группу");
            Console.WriteLine("3 — Показать дату рождения");
            Console.WriteLine("4 — Выход");
            Console.Write("Выберите действие: ");

            string input = Console.ReadLine();

            if (input == "1")
            {
                Console.WriteLine($"ФИО: {fio}");
            }
            else if (input == "2")
            {
                Console.WriteLine($"Группа: {group}");
            }
            else if (input == "3")
            {
                Console.WriteLine($"Дата рождения: {date}");
            }
            else if (input == "4")
            {
                Console.WriteLine("Программа завершена.");
                break;
            }
            else
            {
                Console.WriteLine("Неверный выбор. Попробуйте снова.");
            }
        }
    }
}