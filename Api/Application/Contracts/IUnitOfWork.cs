using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace Application.Contracts
{
    public interface IUnitOfWork
    {
         IAppUserRepo _appUserRepo { get; }
         Task SaveChangesAsync();
    }
}