using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementAPI.Entity.DTO
{
    public class StudentsDTO
    {
        public int ID { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string RollNumber { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }
}
