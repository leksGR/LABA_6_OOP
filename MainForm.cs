using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Laba_6_OOP
{
    /// <summary>
    /// Главная форма приложения. Позволяет асинхронно создавать вектор целых чисел,
    /// находить максимальный элемент и вычислять сумму элементов.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly Timer _timer;
        private AsyncVector _vectorAsync;
        private EventProcessing _event;
        private List<int> _list;

        /// <summary>
        /// Конструктор формы. Инициализирует компоненты, создаёт объекты таймера,
        /// асинхронного вектора и обработчика событий.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();
            _timer = new Timer(lblTime);
            _vectorAsync = new AsyncVector();
            _event = new EventProcessing(lblEvent, _vectorAsync);
            _list = new List<int>();
        }

        /// <summary>
        /// Обработчик события загрузки формы. Запускает асинхронный таймер отображения времени.
        /// </summary>
        /// <param name="sender">Объект-отправитель (форма).</param>
        /// <param name="e">Аргументы события.</param>
        private async void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                await _timer.TimeAsync();
            }
            catch (Exception ex)
            {
                ExceptionHandler.MessageBox(Handle, ex.Message, "Ошибка загрузки", 16);
            }
        }

        /// <summary>
        /// Асинхронный обработчик кнопки "Создать вектор".
        /// Блокирует кнопки поиска и суммы, создаёт вектор заданной длины в диапазоне [min, max),
        /// после разблокирует кнопки и очищает предыдущие результаты.
        /// </summary>
        private async void CreateButton_Click(object sender, EventArgs e)
        {
            try
            {
                btnFindMax.Enabled = false;
                btnCalcSum.Enabled = false;

                _list = await _vectorAsync.CreateVector(
                    (int)numLength.Value,
                    (int)numMin.Value,
                    (int)numMax.Value);

                lblMaxResult.Text = "Максимум: (не найден)";
                lblSumResult.Text = "Сумма: (не найдена)";

                btnFindMax.Enabled = true;
                btnCalcSum.Enabled = true;
            }
            catch (Exception ex)
            {
                ExceptionHandler.MessageBox(Handle, ex.Message, "Ошибка создания вектора", 16);
            }
        }

        /// <summary>
        /// Асинхронный обработчик кнопки "Найти максимум".
        /// Проверяет, что вектор создан, затем асинхронно находит максимальный элемент
        /// и отображает результат.
        /// </summary>
        private async void FoundButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (_list == null || _list.Count == 0)
                {
                    ExceptionHandler.MessageBox(Handle, "Сначала создайте вектор!", "Предупреждение", 48);
                    return;
                }

                btnCreate.Enabled = false;
                btnCalcSum.Enabled = false;

                int max = await _vectorAsync.FoundMaximum(_list);
                lblMaxResult.Text = $"Максимум: {max}";

                btnCreate.Enabled = true;
                btnCalcSum.Enabled = true;
            }
            catch (Exception ex)
            {
                ExceptionHandler.MessageBox(Handle, ex.Message, "Ошибка поиска максимума", 16);
            }
        }

        /// <summary>
        /// Асинхронный обработчик кнопки "Вычислить сумму".
        /// Проверяет, что вектор создан, затем асинхронно вычисляет сумму элементов
        /// и отображает результат.
        /// </summary>
        private async void SumButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (_list == null || _list.Count == 0)
                {
                    ExceptionHandler.MessageBox(Handle, "Сначала создайте вектор!", "Предупреждение", 48);
                    return;
                }

                btnCreate.Enabled = false;
                btnFindMax.Enabled = false;

                int sum = await _vectorAsync.CalculateSumAsync(_list);
                lblSumResult.Text = $"Сумма: {sum}";

                btnCreate.Enabled = true;
                btnFindMax.Enabled = true;
            }
            catch (Exception ex)
            {
                ExceptionHandler.MessageBox(Handle, ex.Message, "Ошибка вычисления суммы", 16);
            }
        }

        /// <summary>
        /// Обработчик кнопки "Выход". Завершает приложение.
        /// </summary>
        private void ExitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}