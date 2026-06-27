using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementAPI.DAL.Interface;
using LibraryManagementAPI.Entity.Common;
using LibraryManagementAPI.Entity.Models;

namespace LibraryManagementAPI.DAL.Repository
{
    public class StudentsRepo : IStudentsRepo
    {
        private readonly ApplicationDbContext _context;

        public StudentsRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public ResponseData Save(Students vm)
        {
            _context.Add(vm);
            _context.SaveChanges();
            return new ResponseData
            {
                SuccessStatus = true,
                Message = "Students Saved Successfully"
            };
        }

        public ResponseData Update(Students status)
        {
            _context.SaveChanges();
            return new ResponseData
            {
                SuccessStatus = true,
                Message = "Students Updated Successfully"
            };
        }

        public ResponseData Delete(int id)
        {
            var data = _context.Students
                        .Where(x => x.ID == id && x.IsActive == true)
                        .FirstOrDefault();

            if (data == null)
            {
                return new ResponseData
                {
                    SuccessStatus = false,
                    Message = "Students not found."
                };
            }
            else
            {
                data.IsActive = false;
                _context.SaveChanges();
                return new ResponseData
                {
                    SuccessStatus = true,
                    Message = "Students deleted successfully."
                };
            }
        }

        public ResponseData<Students> GetById(int id)
        {
            var data = _context.Students
                        .Where(xyz => xyz.IsActive == true
                                && xyz.ID == id)
                        .FirstOrDefault();

            return new ResponseData<Students>
            {
                SuccessStatus = true,
                Data = data
            };
        }

        public ResponseData<List<Students>> GetAllList(string name, string code)
        {
            var data = _context.Students
                        .Where(x => x.IsActive == true
                            && (string.IsNullOrEmpty(name) || x.FullName.Contains(name))
                            && (string.IsNullOrEmpty(code) || x.RollNumber.Contains(code))
                        )
                        .ToList();

            return new ResponseData<List<Students>>
            {
                SuccessStatus = true,
                Data = data
            };
        }
    }
}
