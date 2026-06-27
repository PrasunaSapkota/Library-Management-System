using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementAPI.Entity.Common;
using LibraryManagementAPI.Entity.DTO;

namespace LibraryManagementAPI.BAL.Interface
{
    public interface IUserService
    {
        ResponseData Save(UserDTO vm);
        ResponseData Delete(int id);
        ResponseData<UserDTO> GetById(int id);
        ResponseData<List<UserDTO>> GetList(string name);
    }
}
