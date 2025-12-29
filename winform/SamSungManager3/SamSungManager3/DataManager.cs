using SamSungManager;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace SamSungManager
{
    internal class DataManager
    {
        public static List<Equipments> Equipments = new List<Equipments>();
        public static List<User> Users = new List<User>();

        static DataManager()
        {
            Load();
        }

        public static void Load()
        {
            try
            {
                string equipmentsOutput = File.ReadAllText(@"./Equipments.xml");
                XElement equipmentsXElement = XElement.Parse(equipmentsOutput);
                Equipments = (from item in equipmentsXElement.Descendants("equipment")
                              select new Equipments()
                              {
                                  equipmentID = item.Element("equipmentId")?.Value,
                                  equipmentCategory = item.Element("equipmentCategory")?.Value,
                                  equipmentName = item.Element("equipmentName")?.Value,
                                  equipmentStatus = item.Element("equipmentStatus")?.Value,

                                  renterId = int.Parse(item.Element("renterId")?.Value ?? "0"),
                                  renterName = item.Element("renterName")?.Value ?? "",

                                  // ★★★ 핵심: borrowedAt 빈 값 → null 처리
                                  BorrowedAt = string.IsNullOrWhiteSpace(item.Element("borrowedAt")?.Value)
                                                ? (DateTime?)null
                                                : DateTime.Parse(item.Element("borrowedAt").Value),

                                  isBorrowed = item.Element("isBorrowed")?.Value != "0" ? true : false
                              }).ToList<Equipments>();
            }
            catch (FileNotFoundException)
            {
                Save();
            }

            try
            {
                string usersOutput = File.ReadAllText(@"./Users.xml");
                XElement usersXElement = XElement.Parse(usersOutput);
                Users = (from item in usersXElement.Descendants("user")
                         select new User()
                         {
                             Id = int.Parse(item.Element("id").Value),
                             Name = item.Element("name").Value
                         }).ToList();
            }
            catch (FileNotFoundException)
            {
                Save();
            }
        }

        public static void Save()
        {
            string equipmentsOutput = "";
            equipmentsOutput += "<equipments>\n";
            foreach (var item in Equipments)
            {
                equipmentsOutput += "<equipment>\n";
                equipmentsOutput += "    <equipmentId>" + item.equipmentID + "</equipmentId>\n";
                equipmentsOutput += "    <equipmentCategory>" + item.equipmentCategory + "</equipmentCategory>\n";
                equipmentsOutput += "    <equipmentName>" + item.equipmentName + "</equipmentName>\n";
                equipmentsOutput += "    <equipmentStatus>" + item.equipmentStatus + "</equipmentStatus>\n";
                equipmentsOutput += "    <borrowedAt>" + item.BorrowedAt?.ToString("yyyy-MM-dd HH:mm:ss") + "</borrowedAt>\n";
                equipmentsOutput += "    <isBorrowed>" + (item.isBorrowed ? 1 : 0) + "</isBorrowed>\n";
                equipmentsOutput += "    <renterId>" + item.renterId + "</renterId>\n";
                equipmentsOutput += "    <renterName>" + item.renterName + "</renterName>\n";
                equipmentsOutput += "</equipment>\n";
            }
            equipmentsOutput += "</equipments>\n";

            string usersOutput = "";
            usersOutput += "<users>\n";
            foreach (var item in Users)
            {
                usersOutput += "<user>\n";
                usersOutput += "    <id>" + item.Id + "</id>\n";
                usersOutput += "    <name>" + item.Name + "</name>\n";
                usersOutput += "</user>\n";
            }
            usersOutput += "</users>\n";

            File.WriteAllText(@"./Equipments.xml", equipmentsOutput);
            File.WriteAllText(@"./Users.xml", usersOutput);
        }
    }
}
