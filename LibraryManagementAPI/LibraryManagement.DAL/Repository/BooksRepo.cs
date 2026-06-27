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
    public class BooksRepo : IBooksRepo
    {
        private readonly ApplicationDbContext _context;

        public BooksRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public ResponseData Save(Books vm)
        {
            _context.Add(vm);
            _context.SaveChanges();
            return new ResponseData
            {
                SuccessStatus = true,
                Message = "Books Saved Successfully"
            };
        }

        public ResponseData Update(Books category)
        {
            _context.SaveChanges();
            return new ResponseData
            {
                SuccessStatus = true,
                Message = "Books Updated Successfully"
            };
        }

        public ResponseData Delete(int id)
        {
            var data = _context.Books
                        .Where(x => x.ID == id && x.IsActive == true)
                        .FirstOrDefault();

            if (data == null)
            {
                return new ResponseData
                {
                    SuccessStatus = false,
                    Message = "Books not found."
                };
            }
            else
            {
                data.IsActive = false;
                _context.SaveChanges();
                return new ResponseData
                {
                    SuccessStatus = true,
                    Message = "Books deleted successfully."
                };
            }
        }

        public ResponseData<Books> GetById(int id)
        {
            var data = _context.Books
                        .Where(xyz => xyz.IsActive == true
                                && xyz.ID == id)
                        .FirstOrDefault();

            return new ResponseData<Books>
            {
                SuccessStatus = true,
                Data = data
            };
        }

        public ResponseData<List<Books>> GetAllList(string name, string code)
        {
            var data = _context.Books
                        .Where(x => x.IsActive == true
                            && (string.IsNullOrEmpty(name) || x.Name.Contains(name))
                            && (string.IsNullOrEmpty(code) || x.Code.Contains(name))
                        )
                        .ToList();

            return new ResponseData<List<Books>>
            {
                SuccessStatus = true,
                Data = data
            };
        }
    }
}
