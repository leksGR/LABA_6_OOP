using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Laba_6_OOP
{
    /// <summary>
    /// Предоставляет асинхронные методы для работы с вектором целых чисел:
    /// создание, поиск максимума, вычисление суммы.
    /// </summary>
    public class AsyncVector
    {
        /// <summary>
        /// Событие, возникающее при выполнении какого-либо действия (создание, поиск, вычисление).
        /// Передаёт отправителя и текстовое сообщение о ходе выполнения.
        /// </summary>
        public event EventHandler<string>? SomeAction;

        /// <summary>
        /// Асинхронно создаёт вектор заданной длины, заполняя его случайными целыми числами
        /// в диапазоне [min, max).
        /// </summary>
        /// <param name="length">Длина вектора.</param>
        /// <param name="min">Минимальное значение элемента.</param>
        /// <param name="max">Максимальное значение элемента.</param>
        /// <returns>Задача, результатом которой является список целых чисел – созданный вектор.</returns>
        public async Task<List<int>> CreateVector(int length, int min, int max)
        {
            Random rnd = new Random();
            return await Task.Run(() =>
            {
                SomeAction?.Invoke(this, "Начало создания вектора");
                List<int> list = new List<int>();
                for (int i = 0; i < length; i++)
                {
                    list.Add(rnd.Next(min, max));
                    SomeAction?.Invoke(this, "Создание вектора...");
                }
                SomeAction?.Invoke(this, "Вектор создан!");
                return list;
            });
        }

        /// <summary>
        /// Асинхронно находит максимальный элемент в векторе.
        /// </summary>
        /// <param name="list">Вектор целых чисел.</param>
        /// <returns>Задача, результатом которой является максимальное значение.</returns>
        public async Task<int> FoundMaximum(List<int> list)
        {
            return await Task.Run(() =>
            {
                SomeAction?.Invoke(this, "Поиск максимального...");
                int max = list[0];
                for (int i = 1; i < list.Count; i++)
                {
                    if (list[i] > max)
                    {
                        max = list[i];
                        SomeAction?.Invoke(this, $"Текущее максимальное: {max}");
                    }
                }
                SomeAction?.Invoke(this, "Максимальное найдено!");
                return max;
            });
        }

        /// <summary>
        /// Асинхронно вычисляет сумму всех элементов вектора.
        /// </summary>
        /// <param name="list">Вектор целых чисел.</param>
        /// <returns>Задача, результатом которой является сумма элементов.</returns>
        /// <remarks>
        /// В процессе вычисления каждые 100 элементов генерируется событие SomeAction
        /// для демонстрации асинхронности.
        /// </remarks>
        public async Task<int> CalculateSumAsync(List<int> list)
        {
            return await Task.Run(() =>
            {
                SomeAction?.Invoke(this, "Начало вычисления суммы...");
                int sum = 0;
                for (int i = 0; i < list.Count; i++)
                {
                    sum += list[i];
                    if (i % 100 == 0)
                        SomeAction?.Invoke(this, $"Вычисление суммы: обработано {i + 1} элементов...");
                }
                SomeAction?.Invoke(this, $"Сумма элементов вычислена: {sum}");
                return sum;
            });
        }
    }
}