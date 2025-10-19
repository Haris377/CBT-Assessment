using KT.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KT_IRepository
{
    public interface IDashboardService
    {
        Task<IEnumerable<FinancingCard>> GetFinancingCardsAsync();
        Task<IEnumerable<PrizeOffer>> GetPrizeOffersAsync();
    }
}
