using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualBasic.ApplicationServices;

namespace SamSungManager
{
    public static class DataManager
    {
        public static List<Equipment> Equipments = new List<Equipment>();
        public static List<User> Users = new List<User>();

        public static void Save()
        {
            // 필요 시 파일 저장 구현 (JSON, XML 등)
        }
    }
}
