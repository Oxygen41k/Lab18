using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab18
{
    public partial class Form1 : Form
    {
        // Змінна для зберігання двовимірного масиву між натисканнями кнопок
        private int[,] matrix;

        public Form1()
        {
            InitializeComponent();
            this.Text = "Lab18 Sotnyk"; // Твій підпис
        }

        // --- ЗАВДАННЯ 1: ОДНОМІРНИЙ МАСИВ ---
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Зчитуємо масив з textBox1 (числа через пробіл)
                double[] array = textBox1.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                                              .Select(double.Parse).ToArray();

                // а) Кількість додатних
                int countPositive = array.Count(x => x > 0);

                // б) Сума після останнього нуля
                int lastZeroIndex = Array.LastIndexOf(array, 0);
                double sumAfterZero = 0;
                bool zeroFound = lastZeroIndex != -1;

                if (zeroFound)
                {
                    for (int i = lastZeroIndex + 1; i < array.Length; i++)
                    {
                        sumAfterZero += array[i];
                    }
                }

                // в) Перетворення: ціла частина <= 1 спочатку, потім інші
                var transformed = array.OrderBy(x => (int)Math.Truncate(x) <= 1 ? 0 : 1).ToArray();

                // Формуємо текст для виведення в label1
                StringBuilder res = new StringBuilder();
                res.AppendLine("Початковий масив: " + string.Join("  ", array));
                res.AppendLine($"Кількість додатних: {countPositive}");
                res.AppendLine(zeroFound ? $"Сума після останнього нуля: {sumAfterZero}" : "Нулів не знайдено");
                res.AppendLine("Перетворений масив: " + string.Join("  ", transformed));

                label1.Text = res.ToString();
            }
            catch
            {
                MessageBox.Show("Помилка! Перевірте дані в textBox1 (числа через пробіл).");
            }
        }

        // --- ЗАВДАННЯ 2: СТВОРЕННЯ ДВОВИМІРНОГО МАСИВУ ---
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                int n = int.Parse(textBox2.Text); // Рядки
                int m = int.Parse(textBox3.Text); // Стовпці

                int[] values = textBox4.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                                            .Select(int.Parse).ToArray();

                matrix = new int[n, m];
                int k = 0;

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Двовимірний масив:");
                sb.AppendLine(); // Додатковий порожній рядок для краси

                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < m; j++)
                    {
                        if (k < values.Length)
                            matrix[i, j] = values[k++];

                        // Варіант 1: Використовуємо PadRight для однакової ширини колонки (наприклад, 6 символів)
                        // Це зробить відстань між числами великою і рівною
                        sb.Append(matrix[i, j].ToString().PadRight(8));
                    }
                    sb.AppendLine(); // Новий рядок
                    sb.AppendLine(); // Додаємо ще один порожній рядок між рядами для вертикального простору
                }

                label2.Text = sb.ToString();
            }
            catch
            {
                MessageBox.Show("Помилка! Перевірте введені дані.");
            }
        }

        // --- ЗАВДАННЯ 2: ВИВЕДЕННЯ РЯДКА ТА СТОВПЦЯ ---
        private void button3_Click(object sender, EventArgs e)
        {
            if (matrix == null)
            {
                MessageBox.Show("Спочатку створіть масив (Button2)!");
                return;
            }

            try
            {
                int s = int.Parse(textBox5.Text); // Номер стовбця
                int rows = matrix.GetLength(0);
                int cols = matrix.GetLength(1);

                StringBuilder sb = new StringBuilder();

                // б) Усі елементи п'ятого рядка (індекс 4)
                sb.AppendLine("Елементи 5-го рядка:");
                if (rows >= 5)
                {
                    for (int j = 0; j < cols; j++) sb.Append(matrix[4, j] + " ");
                }
                else sb.Append("Рядка №5 не існує");

                sb.AppendLine("\n");

                // в) Усі елементи s-го стовбця (індекс s-1)
                sb.AppendLine($"Елементи {s}-го стовбця:");
                if (s > 0 && s <= cols)
                {
                    for (int i = 0; i < rows; i++) sb.AppendLine(matrix[i, s - 1].ToString());
                }
                else sb.Append("Такого стовбця не існує");

                // Виводимо результат у вікні (як на скріншоті)
                MessageBox.Show(sb.ToString(), "Результат аналізу");
            }
            catch
            {
                MessageBox.Show("Введіть коректний номер стовбця в textBox5!");
            }
        }

        // Порожні методи залишаємо, щоб не було помилок у дизайнері
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void textBox5_TextChanged(object sender, EventArgs e) { }
    }
}