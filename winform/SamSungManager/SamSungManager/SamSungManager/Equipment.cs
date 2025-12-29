using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SamSungManager
{
    public class Equipment
    {
        public int EquipId { get; set; }
        public string Category { get; set; }
        public string EquipName { get; set; }
        public string Status { get; set; }

        public int BorrowUserId { get; set; }
        public string BorrowUserName { get; set; }
        public bool IsBorrowed { get; set; }
        public DateTime BorrowedAt { get; set; }
    }

}
