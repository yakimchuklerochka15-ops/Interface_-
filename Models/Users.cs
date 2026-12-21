namespace Interface_Yakimchuk.Models
{
    public class Users
    {
        // Код пользователя
        public int Id { get; set; }

        // ФИО пользователя
        public string FIO { get; set; }

        // Пустой конструктор
        public Users() { }

        // Конструктор для заполнения данных
        public Users(int Id, string FIO)
        {
            this.Id = Id;
            this.FIO = FIO;
        }
    }
}
