using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationService.Dtos.ProductDto
{
    public class GetAllProductDto
    {
        public List<GetByIdProductDto> GetByIdProductDto { get; set; }
    }
}
