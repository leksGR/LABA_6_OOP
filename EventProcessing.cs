using System;
using System.Windows.Forms;

namespace Laba_6_OOP
{
    /// <summary>
    /// Обеспечивает потокобезопасную обработку событий, генерируемых классом <see cref="AsyncVector"/>,
    /// и отображение сообщений в элементе Label формы.
    /// </summary>
    public class EventProcessing
    {
        private Label _label;
        private AsyncVector _vecAsync;

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="label">Метка, в которую будут выводиться сообщения.</param>
        /// <param name="vecAsync">Объект AsyncVector, чьи события обрабатываются.</param>
        public EventProcessing(Label label, AsyncVector vecAsync)
        {
            _label = label;
            _vecAsync = vecAsync;
            _vecAsync.SomeAction += OnAction;
        }

        /// <summary>
        /// Обработчик события. Обновляет текст метки, при необходимости используя Invoke
        /// для перехода в поток пользовательского интерфейса.
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие.</param>
        /// <param name="message">Текстовое сообщение о ходе выполнения операции.</param>
        public void OnAction(object? sender, string message)
        {
            if (_label.InvokeRequired)
                _label.Invoke(new Action(() => _label.Text = message));
            else
                _label.Text = message;
        }
    }
}