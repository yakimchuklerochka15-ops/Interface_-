using System.Windows.Controls;

namespace Interface_Yakimchuk.Elements
{
    public partial class Users : UserControl
    {
        // Пользователь, с которым взаимодействуем
        public Models.Users ThisUser;

        // Конструктор элемента
        public Users(Models.Users User)
        {
            InitializeComponent();

            // Запоминаем пользователя
            ThisUser = User;

            // Отображаем его данные
            FIO.Text = User.FIO;
        }

        // Метод выбора пользователя
        private void SelectUser(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            MainWindow.mainWindow.SelectUser(ThisUser);
        }
    }
}
