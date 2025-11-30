using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Models.DomainModels.PersonAggregates;
using Model.Models.Services.Contracts.RepositoryFrameworks;

namespace Model.Models.Services.Contracts
{
    public interface IPersonRepository : IRepository<Person>
    {

    }
}
