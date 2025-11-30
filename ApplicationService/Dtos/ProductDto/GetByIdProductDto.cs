using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationService.Dtos.ProductDto
{
    public class GetByIdProductDto
    {
        public Guid Id { get; set; }
        public string? Title { get; set; }
        public decimal UnitPrice { get; set; }

    }
}
