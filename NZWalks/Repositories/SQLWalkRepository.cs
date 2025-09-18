using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using NZWalks.Data;
using NZWalks.Models.Domain;
using System.Globalization;

namespace NZWalks.Repositories
{
    public class SQLWalkRepository : IWalkRepository
    {
        private readonly NZWalksDbContext dbContext;

        public SQLWalkRepository(NZWalksDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<Walk> CreateAsync(Walk walk)
        {
           await dbContext.Walks.AddAsync(walk);
            await dbContext.SaveChangesAsync();
            return walk;
        }

        public async Task<Walk> DeleteAsync(Guid id)
        {
            var deletedomain = await dbContext.Walks.FirstOrDefaultAsync(x => x.Id == id);
            if (deletedomain == null)
            {
                return null;
            }
            dbContext.Walks.Remove(deletedomain);
            await dbContext.SaveChangesAsync();
            return deletedomain;
        }

        public async Task<List<Walk>> GetAllAsync(string? filterOn,string? filterQuery,string? sortBy, bool isAscending=true,int pageNumber=1,int pageSize = 3)
        {
            var walks = dbContext.Walks.Include("Difficulty").Include("Region").AsQueryable();
            if(string.IsNullOrWhiteSpace(filterOn)==false && string.IsNullOrWhiteSpace(filterQuery)==false)
            {
                if(filterOn.Equals("Name", StringComparison.OrdinalIgnoreCase)) {
                    walks = walks.Where(x => x.Name.Contains(filterQuery));
                }
            }
            //sorting
            if (string.IsNullOrWhiteSpace(sortBy) == false)
            {
                if (sortBy.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    walks = isAscending ? walks.OrderBy(x => x.Name) : walks.OrderByDescending(x => x.Name);
                }
                else
                {
                    if (sortBy.Equals("Length", StringComparison.OrdinalIgnoreCase))
                    {
                        walks = isAscending ? walks.OrderBy(x => x.LengthInkm) : walks.OrderByDescending(x => x.LengthInkm);
                    }
                }
               
            }
            //Paging
            var splitResult = (pageNumber - 1) * pageSize;

            return await walks.Skip(splitResult).Take(pageSize).ToListAsync();
            //return await dbContext.Walks.Include("Difficulty").Include("Region").ToListAsync();  
        }

     

        public Task<Walk> GetByIdAsync(Guid id)
        {
            var walk = dbContext.Walks.Include("Difficulty").Include("Region").FirstOrDefaultAsync(X=>X.Id == id);
            if (walk == null)
            {
                return null;
            }
            return walk;
        }

        public async Task<Walk> UpdateAsync(Guid id,Walk walk)
        {
            var domainwalk = await dbContext.Walks.FirstOrDefaultAsync(X => X.Id == id);
            if (domainwalk == null)
            {
                return null;
            }
            domainwalk.Name = walk.Name;
            domainwalk.Description = walk.Description;
            domainwalk.LengthInkm = walk.LengthInkm;
            domainwalk.WalkImageUrl = walk.WalkImageUrl;
            domainwalk.RegionId = walk.RegionId;
            domainwalk.DifficultyId = walk.DifficultyId;
            return domainwalk;
        }
    }
}
