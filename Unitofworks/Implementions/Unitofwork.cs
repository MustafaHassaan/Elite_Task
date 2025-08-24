using Domain.Models;
using Reositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Unitofworks.Implementions
{
    public class Unitofwork : IUnitofwork
    {
        EliteContext _ECon;
        public IBaseRepository<Balance> Balances { get; private set; }
        public IBaseRepository<BalanceHistory> BalanceHistory { get; private set; }

        public Unitofwork(EliteContext ECon)
        {
            _ECon = ECon;
            Balances = new BaseRepository<Balance>(_ECon);
            BalanceHistory = new BaseRepository<BalanceHistory>(_ECon);
        }
    }
}
