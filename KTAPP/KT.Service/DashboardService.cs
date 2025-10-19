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
    public class DashboardService : IDashboardService
    {
        private readonly KTAppDbContext _context;
        public DashboardService(KTAppDbContext context) => _context = context;

        public async Task<IEnumerable<FinancingCard>> GetFinancingCardsAsync() => await _context.FinancingCards.AsNoTracking().ToListAsync();

        public async Task<IEnumerable<PrizeOffer>> GetPrizeOffersAsync() => await _context.PrizeOffers.AsNoTracking().ToListAsync();
    }
}
