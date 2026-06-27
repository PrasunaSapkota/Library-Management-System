using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementAPI.Entity.Common;
using LibraryManagementAPI.Entity.DTO;

namespace LibraryManagementAPI.BAL.Interface
{
    public interface IBooksService
    {
        ResponseData Save(BooksDTO vm);
        ResponseData Delete(int id);
        ResponseData<BooksDTO> GetById(int id);
        ResponseData<List<BooksDTO>> GetList(string name, string code);
    }
}
