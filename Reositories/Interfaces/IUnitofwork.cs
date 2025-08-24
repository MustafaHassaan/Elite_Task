using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reositories.Interfaces
{
    public interface IUnitofwork
    {
        IBaseRepository<Balance> Balances { get; }
        IBaseRepository<BalanceHistory> BalanceHistory { get; }
    }
}
