using KT.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KT_IRepository
{
    public interface ICommonDataRepository
    {
        Task<IEnumerable<Policy>> GetPoliciesAsync();
        Task<IEnumerable<PhoneCode>> GetPhoneCodesAsync();
    }
}
