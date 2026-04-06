using System;
using System.Windows.Forms;

namespace Laba_6_OOP
{
    /// <summary>
    /// Приветственная форма, отображаемая при запуске приложения.
    /// </summary>
    public partial class FirstForm : Form
    {
        /// <summary>
        /// Конструктор по умолчанию. Инициализирует компоненты формы.
        /// </summary>
        public FirstForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Продолжить".
        /// После закрытия главной формы завершает работу приложения.
        /// </summary>
        private void btnContinue_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var mainForm = new MainForm())
            {
                mainForm.ShowDialog();
            }
            this.Close();
        }
    }
}