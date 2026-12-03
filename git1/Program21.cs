using System;
using System.Diagnostics;
class Programmm
{
    static void Main()
    {
        double choi;
        bool menu = true;
        while (menu)
        {
            Console.WriteLine("Выберите действие: \n1. Отгадай ответ\n2. Об авторе\n3. Сортировка\n4. Выход");
            choi = InputD();
            switch (choi)
            {
                case 1:
                    GuessAnswer();
                    break;
                case 2:
                    AboutAuthor();
                    break;
                case 3:
                    SortArr();
                    break;
                case 4:
                    if (ExitProgram())
                    {
                        menu = false;
                    }
                    break;
            }
        }

    }

    static void GuessAnswer()
    {
        Console.WriteLine("Вы выбрали действие 1");
        Console.WriteLine("Введите значение a: ");
        double a = InputD();
        Console.WriteLine("Введите значение b:");
        double b = InputD();

        if (b <= 0)
        {
            Console.WriteLine("Значение b должно быть больше нуля.");
            return;
        }
        if (b == 1)
        {
            Console.WriteLine("Значение b не должно быть равно 1.");
            return;
        }

        CalculateFunction(a, b, out double f2);
        if (double.IsNaN(f2))
        {

            return;
        }
        else
        {
            Popytka(f2);
        }



    }
    static void CalculateFunction(double a, double b, out double f2)
    {
        a = a * Math.PI / 180;
        double sinA = Math.Sin(a);
        double cosA = Math.Cos(a);
        double f = Math.Sqrt(b + sinA);
        if (b + sinA < 0)
        {
            Console.WriteLine("Ошибка");
            f2 = double.NaN;
            return;
        }
        double cosA3 = Math.Pow(cosA, 3);
        if (f / cosA3 <= 0)
        {
            Console.WriteLine("Ошибка: значение под логарифмом должно быть больше нуля.");
            f2 = double.NaN;
            return;
        }
        f2 = Math.Log(f / cosA3, b);
        Console.WriteLine("Результат вычисления функции: " + f2);
    }
    static void Popytka(double f2)
    {
        for (byte i = 3; i > 0; i--)
        {
            Console.WriteLine("Попыток осталось: " + i);
            Console.WriteLine("Введите предполагаемый результат: ");
            double userRes = InputD();


            if (Math.Round(f2, 2) == Math.Round(userRes, 2))
            {
                Console.WriteLine("Поздравляем! Вы угадали результат.");
                break;
            }
            else
            {
                Console.WriteLine("Неверный результат. Попробуйте снова.");
            }
        }
    }


    static void AboutAuthor()
    {
        Console.WriteLine("Вы выбрали действие 2");
        Console.WriteLine("Автор: Дмитрий Постнов");
        Console.WriteLine("Группа: 6102-090301D");
    }
    static int EnterLength()
    {
        Console.WriteLine("Введите количество элементов массива: ");
        int n;
        while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
        {
            Console.WriteLine("Размер массива должен быть целым числом больше нуля.\nА также массивы не могут быть выведены на экран, так как длина массива больше 10");
            n = 0;
        }

        return n;
    }
    static double InputD()
    {
        double d;
        while (!double.TryParse(Console.ReadLine(), out d))
        {
            Console.WriteLine("Неверный формат числа.");
            return 0;
        }
        return d;
    }


    static void SortArr()
    {
        int n = EnterLength();
        if (n == 0)
        {
            return;
        }
        int[] orig = RandomArr(n);


        double time1 = MeasureSort(ShellSort, CloneArray(orig));
        double time2 = MeasureSort(InsertionSort, CloneArray(orig));
        int[] sorted = CloneArray(orig);
        ShellSort(sorted);

        Console.WriteLine("Время сортировки методом Шелла: " + time1 + " мс");
        Console.WriteLine("Время сортировки методом вставки: " + time2 + " мс");
        PrintArray(orig);
        PrintArray(sorted);




    }
    static void PrintArray(int[] arr)
    {
        if (arr.Length <= 10)
        {
            Console.WriteLine(string.Join(", ", arr));
        }

    }
    static int[] CloneArray(int[] arr)
    {
        return (int[])arr.Clone();
    }
    static bool ExitProgram()
    {

        Console.WriteLine("Выход из программы\nВы уверены, что хотите выйти ? Нажмите д, чтобы ВЫЙТИ\nНажмите н, чтобы остаться");
        while (true)
        {
            string? d = Console.ReadLine();
            if (d == "д")
            {

                Console.WriteLine("Выход из программы.");
                return true;
            }
            else if (d == "н")
            {

                Console.WriteLine("Остаемся в программе.");
                return false;
            }
            else
            {
                Console.WriteLine("Неверный ввод. Пожалуйста, введите 'д' или 'н'.");
            }
        }

    }
    static void ShellSort(int[] arr)
    {
        int n = arr.Length;
        for (int gap = n / 2; gap > 0; gap /= 2)
        {
            for (int i = gap; i < n; i++)
            {
                int temp = arr[i];
                int j;
                for (j = i; j >= gap && arr[j - gap] > temp; j -= gap)
                {
                    arr[j] = arr[j - gap];
                }
                arr[j] = temp;
            }
        }
    }
    static void InsertionSort(int[] arr)
    {
        int n = arr.Length;
        for (int i = 1; i < n; ++i)
        {
            int key = arr[i];
            int j = i - 1;

            while (j >= 0 && arr[j] > key)
            {
                arr[j + 1] = arr[j];
                j = j - 1;
            }
            arr[j + 1] = key;
        }
    }
    static double MeasureSort(Action<int[]> sort, int[] array)
    {
        Stopwatch sw = Stopwatch.StartNew();
        sort(array);
        sw.Stop();
        return sw.Elapsed.TotalMilliseconds;
    }
    static int[] RandomArr(int n)
    {
        Random rand = new Random();
        int[] arr = new int[n];
        for (int i = 0; i < n; i++)
        {
            arr[i] = rand.Next(1, 101);

        }
        return arr;
    }


}
