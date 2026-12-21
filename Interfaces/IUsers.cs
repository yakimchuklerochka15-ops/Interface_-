using Interface_Yakimchuk.Models;
using System.Collections.Generic;

namespace Interface_Yakimchuk.Interfaces
{
    public interface IUsers
    {
        // Метод получения всех пользователей
        void All(out List<Users> Users);
    }
}
