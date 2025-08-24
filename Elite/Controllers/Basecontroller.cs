using Microsoft.AspNetCore.Mvc;
using Reositories.Interfaces;

namespace Elite.Controllers
{
    public class Basecontroller : Controller
    {
        protected readonly IUnitofwork _IUW;
        public Basecontroller(IUnitofwork IUW)
        {
            _IUW = IUW;
        }
    }
}
