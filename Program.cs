namespace Laba_6_OOP
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FirstForm());   
        }
    }
}