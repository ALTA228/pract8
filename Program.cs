using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace Variant10_AsyncFileIO
{
    class Program
    {
        // Шляхи до файлів
        static readonly string SourceFile = "source_code.txt";
        static readonly string DestFileSync = "output_sync.txt";
        static readonly string DestFileAsync = "output_async.txt";

        static async Task Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // 1. Створюємо тестовий файл (імітація коду програми)
            PrepareSourceFile();

            while (true)
            {
                Console.WriteLine("\n--- МЕНЮ ---");
                Console.WriteLine("1. Запустити СИНХРОННУ обробку");
                Console.WriteLine("2. Запустити АСИНХРОННУ обробку");
                Console.WriteLine("3. Вихід");
                Console.Write("Ваш вибір: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        RunSync();
                        break;
                    case "2":
                        await RunAsync();
                        break;
                    case "3":
                        return;
                    default:
                        Console.WriteLine("Невірний вибір.");
                        break;
                }
            }
        }

        // --- СИНХРОННИЙ МЕТОД ---
        static void RunSync()
        {
            Console.WriteLine("\n[Sync] Початок роботи...");
            Stopwatch sw = Stopwatch.StartNew();

            try
            {
                // 1. Читання (блокує потік, поки не прочитає все)
                string content = File.ReadAllText(SourceFile);

                // 2. Вивід на екран
                Console.WriteLine($"\n--- Вміст файлу (початок) ---\n{content.Substring(0, Math.Min(100, content.Length))}...\n--- (далі текст пропущено для економії місця) ---");

                // 3. Запис у новий файл
                File.WriteAllText(DestFileSync, content);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Sync] Помилка: {ex.Message}");
            }

            sw.Stop();
            Console.WriteLine($"[Sync] Завершено. Час виконання: {sw.ElapsedMilliseconds} мс");
        }

        // --- АСИНХРОННИЙ МЕТОД ---
        static async Task RunAsync()
        {
            Console.WriteLine("\n[Async] Початок роботи...");
            Stopwatch sw = Stopwatch.StartNew();

            try
            {
                // 1. Асинхронне читання (не блокує основний потік UI, якби це був WinForms)
                string content = await File.ReadAllTextAsync(SourceFile);

                // 2. Одночасний запуск виводу на екран та запису у файл
                // Task.Run використовується для емуляції паралельної роботи CPU-bound або I/O операцій
                var displayTask = Task.Run(() =>
                {
                    Console.WriteLine($"\n--- Вміст файлу (початок) ---\n{content.Substring(0, Math.Min(100, content.Length))}...\n--- (далі текст пропущено для економії місця) ---");
                });

                var writeTask = File.WriteAllTextAsync(DestFileAsync, content);

                // Очікуємо завершення обох задач (Variant 10: "одночасно виводить... та записує")
                await Task.WhenAll(displayTask, writeTask);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Async] Помилка: {ex.Message}");
            }

            sw.Stop();
            Console.WriteLine($"[Async] Завершено. Час виконання: {sw.ElapsedMilliseconds} мс");
        }

        // Допоміжний метод для створення файлу
        static void PrepareSourceFile()
        {
            if (!File.Exists(SourceFile))
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("// Це автоматично згенерований файл з кодом");
                sb.AppendLine("using System;");
                sb.AppendLine("namespace Test { class Program { static void Main() { } } }");

                // Додамо трохи "сміття" щоб файл мав вагу
                for (int i = 0; i < 10000; i++)
                {
                    sb.AppendLine($"// Line of code number {i}; var x = {i} * 2;");
                }

                File.WriteAllText(SourceFile, sb.ToString());
                Console.WriteLine($"Файл '{SourceFile}' створено для тесту.");
            }
        }
    }
}