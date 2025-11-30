using ApplicationService.Dtos.PersonDto;
using ApplicationService.Services.Contracts;
using Model.Models.DomainModels.PersonAggregates;
using Model.Models.Services.Contracts;
using ResponseFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationService.Services
{
    public class PersonApplicationService : IPersonApplicationService
    {
        private readonly IPersonRepository _personRepository;

        public PersonApplicationService(IPersonRepository personRepository)
        {
            _personRepository = personRepository;
        }


        #region [- Post() -]
        public async Task<IResponse<bool>> Post(PostPersonDto postPersonDto)
        {
            if (postPersonDto == null)
                return new Response<bool>("Request body cannot be null.");
            if (string.IsNullOrWhiteSpace(postPersonDto.FirstName))
                return new Response<bool>("First Name is a required field.");
            if (string.IsNullOrWhiteSpace(postPersonDto.LastName))
                return new Response<bool>("Last Name is a required field.");



            var person = new Person
            {
                FirstName = postPersonDto.FirstName,
                LastName = postPersonDto.LastName,

            };


            await _personRepository.Insert(person);

            return new Response<bool>(true);
        }
        #endregion

        #region [- GetById() -]
        public async Task<IResponse<GetByIdPersonDto>> GetByIdPerson(GetByIdPersonDto getByIdPersonDto)
        {

            if (getByIdPersonDto == null)
                return new Response<GetByIdPersonDto>("Request body cannot be null.");
            if (getByIdPersonDto.Id == Guid.Empty)
                return new Response<GetByIdPersonDto>("Person ID is required.");


            var personResponse = await _personRepository.SelectById(getByIdPersonDto.Id);

            if (!personResponse.IsSuccessful || personResponse.Result == null)
                return new Response<GetByIdPersonDto>("Person not found.");



            var person = personResponse.Result;

            var result = new GetByIdPersonDto
            {
                Id = person.Id,
                FirstName = person.FirstName,
                LastName = person.LastName,

            };

            return new Response<GetByIdPersonDto>(result);
        }
        #endregion

        #region [- GetAll() -]
        public async Task<IResponse<GetAllPersonDto>> GetAllPerson()
        {

            var response = await _personRepository.SelectAll();

            if (!response.IsSuccessful || response.Result == null)
                return new Response<GetAllPersonDto>(response.ErrorMessage ?? "Failed to retrieve persons.");



            var persons = response.Result.Select(person => new GetByIdPersonDto
            {
                Id = person.Id,
                FirstName = person.FirstName,
                LastName = person.LastName,

            }).ToList();

            var result = new GetAllPersonDto
            {
                GetByIdPersonDto = persons
            };

            return new Response<GetAllPersonDto>(result);
        }
        #endregion

        #region [- Put() -]
        public async Task<IResponse<bool>> Put(PutPersonDto putPersonDto)
        {

            if (putPersonDto == null)
                return new Response<bool>("Request body cannot be null.");
            if (putPersonDto.Id == Guid.Empty)
                return new Response<bool>("Person ID is required for an update.");
            if (string.IsNullOrWhiteSpace(putPersonDto.FirstName))
                return new Response<bool>("First Name is a required field.");
            if (string.IsNullOrWhiteSpace(putPersonDto.LastName))
                return new Response<bool>("Last Name is a required field.");


            var personResponse = await _personRepository.SelectById(putPersonDto.Id);

            if (!personResponse.IsSuccessful || personResponse.Result == null)
                return new Response<bool>("Person not found to update.");



            var person = personResponse.Result;
            person.FirstName = putPersonDto.FirstName;
            person.LastName = putPersonDto.LastName;


            await _personRepository.Update(person);
            return new Response<bool>(true);
        }
        #endregion

        #region [- Delete() -]
        public async Task<IResponse<bool>> Delete(DeletePersonDto deletePersonDto)
        {

            if (deletePersonDto == null)
                return new Response<bool>("Request body cannot be null.");
            if (deletePersonDto.Id == Guid.Empty)
                return new Response<bool>("Person ID is required for deletion.");


            var personResponse = await _personRepository.SelectById(deletePersonDto.Id);

            if (!personResponse.IsSuccessful || personResponse.Result == null)
                return new Response<bool>("Person not found to delete.");



            await _personRepository.Delete(personResponse.Result);
            return new Response<bool>(true);
        }
        #endregion
    }
}
