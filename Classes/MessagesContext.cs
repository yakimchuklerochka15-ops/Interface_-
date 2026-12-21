using Interface_Yakimchuk.Interfaces;
using Interface_Yakimchuk.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Interface_Yakimchuk.Classes
{
    public class MessagesContext : Messages, IMessages
    {
        // Список всех сообщений
        public static List<Messages> AllMessages;

        // Конструктор, который загружает все сообщения
        public MessagesContext()
        {
            if (AllMessages == null)
                All(out AllMessages);
        }

        // Конструктор, который принимает значения и передает их в модель
        public MessagesContext(string Message, DateTime Create, int IdUser)
            : base(Message, Create, IdUser)
        {
        }

        // Метод получения сообщений
        public void All(out List<Messages> Messages)
        {
            // Инициализируем коллекцию
            Messages = new List<Messages>();
        }

        // Метод удаления сообщения
        public void Delete()
        {
            // Удаляем сообщение из коллекции
            AllMessages.Remove(this);
        }

        // Метод добавления сообщения
        public void Save(bool Update = false)
        {
            // Если не обновляем, то добавляем
            if (Update == false)
            {
                // Добавляем в коллекцию
                Id = AllMessages.Count == 0 ? 1 : AllMessages.Max(x => x.Id) + 1;
                AllMessages.Add(this);
            }
        }
    }
}
