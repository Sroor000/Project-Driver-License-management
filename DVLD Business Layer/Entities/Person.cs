using Acess_Data_Layer.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business_Layer.Entities
{
    public class Person : BaseEntity
    {
        public string NationalNo { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string SecondName { get; set; } = string.Empty;
        public string ThirdName { get; set; } // Nullable: لأن الاسم الثالث اختياري
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public byte Gender { get; set; }
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = null; // Nullable: الإيميل اختياري
        public int NationalityCountryID { get; set; }
        public string ImagePath { get; set; } = null;

        // Helper Property (مش جزر من الداتابيز، بس بتسهل على الـ UI)
        public string FullName => $"{FirstName} {SecondName} {(string.IsNullOrEmpty(ThirdName) ? "" : ThirdName + " ")}{LastName}".Trim();
    }
}
