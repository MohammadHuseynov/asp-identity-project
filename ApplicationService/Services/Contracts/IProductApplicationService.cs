using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationService.Dtos.ProductDto;
using ResponseFramework;

namespace ApplicationService.Services.Contracts
{
    public interface IProductApplicationService
    { 
        #region [- POST -]
        Task<IResponse<bool>> Post(PostProductDto postProductDto);
        #endregion

        #region [- GET -]
        Task<IResponse<GetByIdProductDto>> GetByIdProduct(GetByIdProductDto getByIdProductDto);

        Task<IResponse<GetAllProductDto>> GetAllProduct();
        #endregion

        #region [- PUT -]
        Task<IResponse<bool>> Put(PutProductDto putProductDto);
        #endregion

        #region [- DELETE -]
        Task<IResponse<bool>> Delete(DeleteProductDto deleteProductDto);
        #endregion

    }
}
