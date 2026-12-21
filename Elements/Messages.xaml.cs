using Interface_Yakimchuk.Classes;
using System.Windows.Controls;

namespace Interface_Yakimchuk.Elements
{
    public partial class Messages : UserControl
    {
        // Данные о сообщении, с которым работаем
        public MessagesContext ThisMessage;

        public Messages(MessagesContext messages)
        {
            InitializeComponent();

            // Запоминаем сообщение
            ThisMessage = messages;

            // Отображаем текст сообщения
            Message.Text = messages.Message;

            // Отображаем дату сообщения
            Date.Text = messages.Create.ToString("dd.MM.yyyy HH:mm");
        }

        // Метод удаления сообщения
        private void DeleteMessage(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                // Удаляем сообщение из списка
                ThisMessage.Delete();
                MainWindow.mainWindow.parentMessage.Children.Remove(this);
            }
        }
    }
}
