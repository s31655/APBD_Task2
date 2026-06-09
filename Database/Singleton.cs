using APBD_Task2.Models;

namespace APBD_Task2.Database
{
    public class Singleton
    {
        private static Singleton? _instance;
        public static Singleton Instance
        {
            get
            {
                _instance ??= new Singleton();
                return _instance;
            }
        }
        private Singleton() {}

        public List<Equipment> Equipments { get; } = new();
        public List<User> Users { get; } = new();
        public List<Rental> Rentals { get; } = new();
    }
}
