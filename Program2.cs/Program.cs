//Варіант 4: Проста перевірка пароля
//Завдання: Створити програму, яка "знає" секретний пароль(наприклад, "1234").Програма запитуе пароль у користувача. Якщо введений пароль збігається із секретним, вивести "Доступ дозволено", ", інакше — "Пароль невірний". Введіть пароль: 1234

using System;
class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        int secret = 1234;

        Console.Write("Введіть пароль: ");
        string input = Console.ReadLine();

        int enteredPassword;
        bool isNumber = int.TryParse(input, out enteredPassword);

        if (!isNumber)
        {
            Console.WriteLine("Пароль повинен бути числом!");
        }
        else if (enteredPassword == secret)
        {
            Console.WriteLine("Доступ дозволено");
        }
        else
        {
            Console.WriteLine("Пароль невірний");
        }
    }
}