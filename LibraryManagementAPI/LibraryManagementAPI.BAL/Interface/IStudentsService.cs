using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementAPI.Entity.Common;
using LibraryManagementAPI.Entity.DTO;

namespace LibraryManagementAPI.BAL.Interface
{
    public interface IStudentsService
    {
        ResponseData Save(StudentsDTO vm);
        ResponseData Delete(int id);
        ResponseData<StudentsDTO> GetById(int id);
        ResponseData<List<StudentsDTO>> GetList(string name, string code);
    }
}
