using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationService.Dtos.PersonDto
{
    public class GetAllPersonDto
    {
        public List<GetByIdPersonDto> GetByIdPersonDto { get; set; }
    }
}
