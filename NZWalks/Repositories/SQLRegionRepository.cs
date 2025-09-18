using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NZWalks.Data;
using NZWalks.Models.Domain;
using NZWalks.Models.DTO;

namespace NZWalks.Repositories
{
    public class SQLRegionRepository : IRegionRepository
    {
        private readonly NZWalksDbContext dbContext;

        public SQLRegionRepository(NZWalksDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<Region?> AddRegionAsync(Region region)
        {
            dbContext.Regions.Add(region);
            dbContext.SaveChanges();
            return region;
        }

        public async Task<Region?> DeleteRegionAsync(Guid id)
        {
            var deleteregion = await dbContext.Regions.FirstOrDefaultAsync(x=>x.Id == id);
            if (deleteregion == null)
            {
                return null;
            }
            dbContext.Regions.Remove(deleteregion);
            await dbContext.SaveChangesAsync();
            return deleteregion;

        }

        public async Task<List<Region>> GetAllAsync()
        {
            return await dbContext.Regions.ToListAsync();
        }
        public async Task<Region?> GetByidAsync(Guid id)
        {
            return dbContext.Regions.FirstOrDefault(r => r.Id == id);
        }

        public async Task<Region?> UpdateRegionAsync(Guid id, Region region)
        {
            var existingregion = dbContext.Regions.FirstOrDefault(s => s.Id == id);
            if (existingregion == null)
            {
                return null;
            }
            existingregion.Code = region.Code;
            existingregion.Name = region.Name;
            existingregion.RegionImageUrl = region.RegionImageUrl;
            await dbContext.SaveChangesAsync();
            return existingregion;
        }

        
    }
}
