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
    public class StudentsService : IStudentsService
    {
        private readonly IStudentsRepo _repo;

        public StudentsService(IStudentsRepo repo)
        {
            _repo = repo;
        }

        public ResponseData Save(StudentsDTO vm)
        {
            if (vm.ID != 0)
            {
                var oldData = _repo.GetById(vm.ID);

                oldData.Data.FullName = vm.FullName;
                oldData.Data.RollNumber = vm.RollNumber;
                oldData.Data.Description = vm.Description;
                oldData.Data.IsActive = true;


                return _repo.Update(oldData.Data);
            }
            else
            {
                Students ci = new Students()
                {
                    ID = vm.ID,
                    FullName = vm.FullName,
                    RollNumber = vm.RollNumber,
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

        public ResponseData<StudentsDTO> GetById(int id)
        {
            var data = _repo.GetById(id);

            if (data.Data == null)
            {
                return new ResponseData<StudentsDTO>
                {
                    SuccessStatus = false,
                    Message = "Students not found"
                };
            }
            else
            {
                var vm = new StudentsDTO
                {
                    ID = data.Data.ID,
                    FullName = data.Data.FullName,
                    RollNumber = data.Data.RollNumber,
                    IsActive = data.Data.IsActive,
                    Description = data.Data.Description
                };

                return new ResponseData<StudentsDTO>
                {
                    SuccessStatus = true,
                    Data = vm
                };
            }


        }

        public ResponseData<List<StudentsDTO>> GetList(string name, string code)
        {
            var data = _repo.GetAllList(name, code);
            var vm = data.Data.Select(abc => new StudentsDTO
            {
                ID = abc.ID,
                FullName = abc.FullName,
                RollNumber = abc.RollNumber,
                IsActive = abc.IsActive,
                Description = abc.Description
            })
            .ToList();


            return new ResponseData<List<StudentsDTO>>
            {
                SuccessStatus = true,
                Data = vm
            };
        }
    }
}
