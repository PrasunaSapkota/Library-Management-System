using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementAPI.Entity.Common;
using LibraryManagementAPI.Entity.Models;

namespace LibraryManagementAPI.DAL.Interface
{
    public interface IBooksRepo
    {
        ResponseData Save(Books vm);
        ResponseData Update(Books vm);
        ResponseData Delete(int id);
        ResponseData<Books> GetById(int id);
        ResponseData<List<Books>> GetAllList(string name, string code);
    }
}
