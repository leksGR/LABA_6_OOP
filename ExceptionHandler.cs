using System.Runtime.InteropServices;

namespace Laba_6_OOP
{
    /// <summary>
    /// Предоставляет статический метод для отображения стандартного окна сообщений Windows
    /// (MessageBox) с использованием P/Invoke.
    /// </summary>
    public class ExceptionHandler
    {
        /// <summary>
        /// Вызывает нативное окно сообщения Windows.
        /// </summary>
        /// <param name="hWnd">Дескриптор родительского окна.</param>
        /// <param name="text">Текст сообщения.</param>
        /// <param name="caption">Заголовок окна.</param>
        /// <param name="type">Тип сообщения (кнопки и иконка).</param>
        /// <returns>Результат нажатия пользователя.</returns>
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern nint MessageBox(
            nint hWnd,
            string text,
            string caption,
            uint type);
    }
}