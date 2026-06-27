using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementAPI.Entity.Common;
using LibraryManagementAPI.Entity.Models;

namespace LibraryManagementAPI.DAL.Interface
{
    public interface IStudentsRepo
    {
        ResponseData Save(Students vm);
        ResponseData Update(Students vm);
        ResponseData Delete(int id);
        ResponseData<Students> GetById(int id);
        ResponseData<List<Students>> GetAllList(string name, string code);
    }
}
