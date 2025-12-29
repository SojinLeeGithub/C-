using System;
using System.Collections.Generic;

namespace ThirdFormApplication
{
    public class Equipment
    {
        public int ID { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
        public DateTime LastCheckDate { get; set; }
    }

    public static class EquipmentData
    {
        public static List<Equipment> Equipments = new List<Equipment>();

        public static int GetNextID()
        {
            return Equipments.Count + 1;
        }
    }
}
