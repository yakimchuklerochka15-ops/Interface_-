using Interface_Yakimchuk.Classes;
using System.Windows;
using System.Windows.Input;
using System.Linq;

namespace Interface_Yakimchuk
{
    public partial class MainWindow : Window
    {
        // Пользователи, которые существуют в системе
        public UsersContext usersContext = new UsersContext();

        // Сообщения, которые существуют в системе
        public MessagesContext messagesContext = new MessagesContext();

        // Код выбранного пользователя
        public int IdSelectUser = -1;

        // Ссылка на главное окно
        public static MainWindow mainWindow;

        public MainWindow()
        {
            InitializeComponent();
            mainWindow = this;
            LoadUser();
        }

        // Метод загрузки пользователей
        public void LoadUser()
        {
            foreach (Models.Users User in usersContext.AllUsers)
            {
                ParentUser.Children.Add(new Elements.Users(User));
            }
        }

        // Метод выбора пользователя
        public void SelectUser(Models.Users User)
        {
            if (User != null)
                IdSelectUser = User.Id;

            parentMessage.Children.Clear();

            foreach (MessagesContext item in MessagesContext.AllMessages.FindAll(x => x.IdUser == IdSelectUser).Cast<MessagesContext>())
            {
                parentMessage.Children.Add(new Elements.Messages(item));
            }

            BlockMessage.IsEnabled = IdSelectUser != -1;
        }

        // Метод отправки сообщений
        private void SendMessages(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (IdSelectUser == -1) return;
                if (Message.Text.Trim() == "") return;

                MessagesContext newMessages = new MessagesContext(Message.Text.Trim(), System.DateTime.Now, IdSelectUser);
                newMessages.Save();
                Message.Text = "";
                SelectUser(null);
            }
        }
    }
}
