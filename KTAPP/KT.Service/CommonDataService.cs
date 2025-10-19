using KT.DAL.Models;
using KT_IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KT_Repository
{
    public class CommonDataService : ICommonDataRepository
    {
        private readonly KTAppDbContext _context;
        public CommonDataService(KTAppDbContext context) => _context = context;
        public async Task<IEnumerable<Policy>> GetPoliciesAsync() => await _context.Policies.AsNoTracking().ToListAsync();
        public async Task<IEnumerable<PhoneCode>> GetPhoneCodesAsync() => await _context.PhoneCodes.AsNoTracking().ToListAsync();
    }
}
