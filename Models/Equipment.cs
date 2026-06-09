using APBD_Task2.Enum;

namespace APBD_Task2.Models
{
    public abstract class Equipment
    {
        private static int _nextId = 1;

        public int Id { get; }
        public string Name { get; set; }
        public abstract string Description { get; set; }
        public EquipmentStatus Status { get; set; } = EquipmentStatus.Available;
        public DateTime AddedDate { get; set; }

        public Equipment(string name)
        {
            Id = _nextId++;
            Name = name;
            Status = EquipmentStatus.Available;
            AddedDate = DateTime.Now;
        }
    }
}