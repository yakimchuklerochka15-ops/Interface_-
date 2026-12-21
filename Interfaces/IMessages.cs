using Interface_Yakimchuk.Models;
using System.Collections.Generic;

namespace Interface_Yakimchuk.Interfaces
{
    public interface IMessages
    {
        // Метод получения всех сообщений
        void All(out List<Messages> Messages);

        // Метод сохранения сообщения
        void Save(bool Update = false);

        // Метод удаления сообщения
        void Delete();
    }
}
