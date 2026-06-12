namespace Presentation.UI
{
    public static class ConsoleUI
    {
        public static void ShowHeader()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine("╔════════════════════════════════════════════╗");
            Console.WriteLine("║       SMART LIBRARY MANAGEMENT SYSTEM      ║");
            Console.WriteLine("╚════════════════════════════════════════════╝");

            Console.ResetColor();
            Console.WriteLine();
        }

        public static void ShowOption(
            string number,
            string text)
        {

            Console.ForegroundColor = ConsoleColor.White;

            Console.WriteLine($"► [{number}] {text}");

            Console.ResetColor();
        }

        public static void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine();
            Console.WriteLine($"❌ {message}");

            Console.ResetColor();
        }

        public static void ShowSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine();
            Console.WriteLine($"✅ {message}");

            Console.ResetColor();
        }
        public static void Pause()
        {
            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}