using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmailSender
{
    static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            /*
            // Указываем дату, после которой программа не будет запускаться
            DateTime expirationDate = new DateTime(2025, 3, 5); // Год, месяц, день

            if (DateTime.Now > expirationDate)
            {
                MessageBox.Show("Срок действия пробной версии программы истёк.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // Завершаем выполнение программы
            }
            */
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
