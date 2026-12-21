using System;

namespace Interface_Yakimchuk.Models
{
    public class Messages
    {
        // Код сообщения
        public int Id { get; set; }

        // Сообщение
        public string Message { get; set; }

        // Время создания сообщения
        public DateTime Create { get; set; }

        // Код пользователя
        public int IdUser { get; set; }

        // Пустой конструктор
        public Messages() { }

        // Конструктор для заполнения информации о сообщении
        public Messages(string Message, DateTime Create, int IdUser)
        {
            this.Message = Message;
            this.Create = Create;
            this.IdUser = IdUser;
        }
    }
}
