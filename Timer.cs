using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Laba_6_OOP
{
    /// <summary>
    /// Асинхронный таймер, обновляющий метку с текущим системным временем каждую секунду.
    /// </summary>
    public class Timer
    {
        private readonly Label _label;
        private static bool _IS_RUNNING = false;

        /// <summary>
        /// Конструктор. Запускает таймер (устанавливает флаг работы).
        /// </summary>
        /// <param name="label">Метка, в которую будет выводиться время.</param>
        /// <remarks>
        /// При создании объекта таймера автоматически устанавливается флаг работы в значение true.
        /// Таймер начинает работу только после вызова метода <see cref="TimeAsync"/>.
        /// </remarks>
        public Timer(Label label)
        {
            _label = label;
            _IS_RUNNING = true;
        }

        /// <summary>
        /// Асинхронно запускает бесконечный цикл обновления времени.
        /// </summary>
        /// <returns>Задача, выполняющаяся до остановки приложения.</returns>
        /// <remarks>
        /// Использует <see cref="Task.Delay"/> для неблокирующей задержки в 1 секунду.
        /// </remarks>
        public async Task TimeAsync()
        {
            while (_IS_RUNNING)
            {
                _label.Text = "Время: " + DateTime.Now.ToString("HH:mm:ss");
                await Task.Delay(1000);
            }
        }
    }
}