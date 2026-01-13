using Tunewave.API.Data;
using Tunewave.API.Models;
using Tunewave.API.Repository.Interfaces;

namespace Tunewave.API.Repository.Implementations
{
    public class InviteRepository : GenericRepository<InviteRequest>, IInviteRepository
    {
        public InviteRepository(AppDbContext db) : base(db)
        {
        }
    }
}
