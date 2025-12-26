// Файл: Program.cs
using System;

/// <summary>
/// Главный класс программы
/// </summary>
class Program
{
    /// <summary>
    /// Точка входа в программу
    /// </summary>
    static void Main()
    {
        bool isRunning = true;

        while (isRunning)
        {
            PrintMenu();

            int userInput = InputValidator.GetIntInRange(1, 5);

            switch (userInput)
            {
                case 1:
                    RunFunctionGame();
                    break;
                case 2:
                    ShowAuthorInfo();
                    break;
                case 3:
                    RunArraySorting();
                    break;
                case 4:
                    RunChessGame();
                    break;
                case 5:
                    isRunning = ExitProgram();
                    break;
            }
        }
    }

    /// <summary>
    /// Выводит главное меню программы
    /// </summary>
    private static void PrintMenu()
    {
        Console.WriteLine("1. Отгадать ответ");
        Console.WriteLine("2. Об авторе");
        Console.WriteLine("3. Сортировка массива");
        Console.WriteLine("4. Шахматы");
        Console.WriteLine("5. Выход");
        Console.WriteLine("Выберите вариант (1-5): ");
    }

    /// <summary>
    /// Запускает игру по отгадыванию значения функции
    /// </summary>
    private static void RunFunctionGame()
    {
        Console.Write("Введите значение A: ");
        double a = InputValidator.GetDouble();

        Console.Write("Введите значение B: ");
        double b = InputValidator.GetDouble();

        FunctionGame.PlayGuessingGame(a, b);
    }

    /// <summary>
    /// Отображает информацию об авторе
    /// </summary>
    private static void ShowAuthorInfo()
    {
        Console.WriteLine("\n----------------------------------------");
        Console.WriteLine("Кошель Виталий Михайлович / 6106-090301D");
        Console.WriteLine("----------------------------------------\n");
    }

    /// <summary>
    /// Запускает демонстрацию работы с массивами и сортировками
    /// </summary>
    private static void RunArraySorting()
    {
        // Демонстрация конструктора с параметрами
        Console.WriteLine("Создание массива с заданным размером:");
        Console.Write("Введите размер массива: ");
        int size = InputValidator.GetIntInRange(1, 100);
        
        ArrayProcessor processor1 = new ArrayProcessor(size);
        Console.WriteLine("\nМассив создан:");
        processor1.DisplayArray();

        // Демонстрация конструктора без параметров
        Console.WriteLine("\nСоздание массива со стандартным размером (10):");
        ArrayProcessor processor2 = new ArrayProcessor();
        Console.WriteLine("Массив создан:");
        processor2.DisplayArray();

        // Сортировка первого массива
        Console.WriteLine("Сортировка первого массива:");
        double time1 = processor1.SortWithGnomeSort();
        Console.WriteLine($">> Gnome Sort - Время выполнения: {time1} мс");
        
        double time2 = processor1.SortWithCocktailSort();
        Console.WriteLine($">> Cocktail Sort - Время выполнения: {time2} мс");
        
        Console.WriteLine("\nОтсортированный массив:");
        processor1.DisplayArray();
    }

    /// <summary>
    /// Запускает шахматную игру
    /// </summary>
    private static void RunChessGame()
    {
        ChessGame game = new ChessGame();
        game.Play();
    }

    /// <summary>
    /// Завершает работу программы после подтверждения пользователя
    /// </summary>
    /// <returns>true если нужно продолжить работу, false для выхода</returns>
    private static bool ExitProgram()
    {
        return !InputValidator.GetConfirmation("Вы уверены, что хотите выйти? (д/н)");
    }
}