using Interface_Yakimchuk.Interfaces;
using Interface_Yakimchuk.Models;
using System.Collections.Generic;

namespace Interface_Yakimchuk.Classes
{
    public class UsersContext : Users, IUsers
    {
        // Список всех пользователей
        public List<Users> AllUsers;

        // Конструктор
        public UsersContext()
        {
            this.All(out AllUsers);
        }

        // Метод получения пользователей
        public void All(out List<Users> Users)
        {
            // Инициализируем список
            Users = new List<Users>();

            // Вносим данные
            Users.Add(new Users(1, "Аликина Ольга"));
            Users.Add(new Users(2, "Бояркин Даниил"));
            Users.Add(new Users(3, "Бурмантов Владислав"));
            Users.Add(new Users(4, "Дылдин Максим"));
            Users.Add(new Users(5, "Евдокимов Даниил"));
            Users.Add(new Users(6, "Костюнин Никита"));
            Users.Add(new Users(7, "Кучин Даниил"));
            Users.Add(new Users(8, "Мотырев Александр"));
            Users.Add(new Users(9, "Мухридинов Далер"));
            Users.Add(new Users(10, "Олейник Владимир"));
            Users.Add(new Users(11, "Саблин Константин"));
            Users.Add(new Users(12, "Субботин Валерий"));
            Users.Add(new Users(13, "Сукрушев Егор"));
            Users.Add(new Users(14, "Торсунов Даниил"));
            Users.Add(new Users(15, "Хабибрахманов Никита"));
            Users.Add(new Users(16, "Хикматуллин Григорий"));
            Users.Add(new Users(17, "Черепнев Сергей"));
            Users.Add(new Users(18, "Чупин Дмитрий"));
            Users.Add(new Users(19, "Шилов Дмитрий"));
            Users.Add(new Users(20, "Якимчук Валерия"));
        }
    }
}
