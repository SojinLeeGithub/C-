using System;
using System.Collections.Generic;
using System.Text;

namespace SamSungManager
{
    internal class Equipments
    {
        public string equipmentID { get; set; }
        public string equipmentCategory { get; set; }
        public string equipmentName { get; set; }
        public string equipmentStatus { get; set; }
        public int renterId { get; set; }
        public string renterName { get; set; }
        public bool isBorrowed { get; set; }
        public DateTime? BorrowedAt { get; set; }

    }
}
