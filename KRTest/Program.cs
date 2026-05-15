using KR.JBI.Infrastructure.Persistence;
using KR.JBI.Presentation.ViewModels;
using KR.JBI.Presentation.Views;
using KR.JBI.Domain.Entities;
using System.Globalization;
using System.Windows;

namespace KRTest
{
    internal class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            // 1. Фиксируем глобальную культуру en-US (InvariantCulture) для защиты от багов double (точка/запятая)
            Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
            Thread.CurrentThread.CurrentUICulture = CultureInfo.InvariantCulture;

            try
            {
                // 2. Инициализируем инфраструктуру базы данных и сортамента
                using (var dbContext = new JbiDbContext())
                {
                    var sortaments = new List<MetalSortament>(); // Сюда подгружается ваш rebars.json

                    // 3. Создаем вью-модель и наполняем дерево данными из SQLite графа
                    var viewModel = new MainViewModel(dbContext, sortaments);
                    viewModel.LoadTreeData();

                    // 4. Программный запуск графического движка WPF
                    var app = new Application();

                    // Создаем окно и передаем ему подготовленный DataContext со спецификацией
                    var mainWindow = new MainWindow
                    {
                        DataContext = viewModel
                    };

                    // Запускаем цикл обработки визуальных сообщений (WPF Message Loop)
                    app.Run(mainWindow);
                }
            }
            catch (Exception ex)
            {
                // Выводим системную ошибку, если инициализация или база данных упали на старте
                MessageBox.Show($"Критическая ошибка при запуске WPF-модуля ЖБИ:\n{ex.Message}",
                                "Сбой запуска",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }
    }
}


