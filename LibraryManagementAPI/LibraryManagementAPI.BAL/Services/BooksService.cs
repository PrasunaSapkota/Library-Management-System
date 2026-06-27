using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementAPI.BAL.Interface;
using LibraryManagementAPI.DAL.Interface;
using LibraryManagementAPI.Entity.Common;
using LibraryManagementAPI.Entity.DTO;
using LibraryManagementAPI.Entity.Models;

namespace LibraryManagementAPI.BAL.Services
{
    public class BooksService : IBooksService
    {
        private readonly IBooksRepo _repo;

        public BooksService(IBooksRepo repo)
        {
            _repo = repo;
        }

        public ResponseData Save(BooksDTO vm)
        {
            if (vm.ID != 0)
            {
                var oldData = _repo.GetById(vm.ID);

                oldData.Data.Name = vm.Name;
                oldData.Data.Code = vm.Code;
                oldData.Data.Description = vm.Description;
                oldData.Data.IsActive = true;


                return _repo.Update(oldData.Data);
            }
            else
            {
                Books ci = new Books()
                {
                    ID = vm.ID,
                    Name = vm.Name,
                    Code = vm.Code,
                    IsActive = true,
                    Description = vm.Description
                };


                return _repo.Save(ci);
            }
        }

        public ResponseData Delete(int id)
        {
            var response = _repo.Delete(id);

            return response;
        }

        public ResponseData<BooksDTO> GetById(int id)
        {
            var data = _repo.GetById(id);

            if (data.Data == null)
            {
                return new ResponseData<BooksDTO>
                {
                    SuccessStatus = false,
                    Message = "Category not found"
                };
            }
            else
            {
                var vm = new BooksDTO
                {
                    ID = data.Data.ID,
                    Name = data.Data.Name,
                    Code = data.Data.Code,
                    IsActive = data.Data.IsActive,
                    Description = data.Data.Description
                };

                return new ResponseData<BooksDTO>
                {
                    SuccessStatus = true,
                    Data = vm
                };
            }


        }

        public ResponseData<List<BooksDTO>> GetList(string name, string code)
        {
            var data = _repo.GetAllList(name, code);
            var vm = data.Data.Select(abc => new BooksDTO
            {
                ID = abc.ID,
                Name = abc.Name,
                Code = abc.Code,
                IsActive = abc.IsActive,
                Description = abc.Description
            })
            .ToList();


            return new ResponseData<List<BooksDTO>>
            {
                SuccessStatus = true,
                Data = vm
            };
        }
    }
}
