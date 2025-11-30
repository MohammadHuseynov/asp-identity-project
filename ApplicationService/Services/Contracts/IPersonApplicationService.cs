using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationService.Dtos.PersonDto;
using ResponseFramework;

namespace ApplicationService.Services.Contracts
{
    public interface IPersonApplicationService
    {
        #region [- POST -]
        Task<IResponse<bool>> Post(PostPersonDto postPersonDto);
        #endregion

        #region [- GET -]
        Task<IResponse<GetByIdPersonDto>> GetByIdPerson(GetByIdPersonDto getByIdPersonDto);

        Task<IResponse<GetAllPersonDto>> GetAllPerson();
        #endregion

        #region [- PUT -]
        Task<IResponse<bool>> Put(PutPersonDto putPersonDto);
        #endregion

        #region [- DELETE -]
        Task<IResponse<bool>> Delete(DeletePersonDto deletePersonDto);
        #endregion
    }
}
