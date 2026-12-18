using System;
using System.Text;

namespace CinemaApp.ConsoleUI
{
    public static class ConsoleUIHelper
    {
        // 1. MacBook terminalında Azərbaycan hərfləri və çərçivələrin düzgün çıxması üçün
        public static void Init()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
        }

        // 2. Hər bölmənin yuxarısında gözəl çərçivəli başlıq yaradır
        public static void PrintTitle(string title)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
            Console.WriteLine($"║  🎬  {title.ToUpper().PadRight(51)} ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();
        }

        // 3. Menyu bəndlərini rəngli nömrələrlə çap edir
        public static void PrintOption(string number, string text, bool isDanger = false)
        {
            Console.ForegroundColor = isDanger ? ConsoleColor.Red : ConsoleColor.Yellow;
            Console.Write($"  [{number}] ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(text);
            Console.ResetColor();
        }

        // 4. İstifadəçidən məlumat alanda ox işarəsi və rəng verir
        public static string ReadInput(string label)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write($"\n  ➤ {label}: ");
            Console.ForegroundColor = ConsoleColor.White;
            string result = Console.ReadLine() ?? "";
            Console.ResetColor();
            return result;
        }

        // 5. Uğurlu əməliyyat mesajı (Yaşıl)
        public static void PrintSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n  ✔ {message}");
            Console.ResetColor();
        }

        // 6. Xəta mesajı (Qırmızı)
        public static void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n  ✖ {message}");
            Console.ResetColor();
        }

        // 7. İstifadəçinin nəticəni görməsi üçün ekranı saxlayır
        public static void WaitKey()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\n  Davam etmək üçün klaviaturada hər hansı düyməyə basın...");
            Console.ResetColor();
            Console.ReadKey(true);
        }
    }
}