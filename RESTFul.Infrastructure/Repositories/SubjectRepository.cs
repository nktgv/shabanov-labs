using Microsoft.EntityFrameworkCore;
using RESTFul.Domain.Entities;

namespace RESTFul.Infrastructure.Repositories;

public class SubjectRepository : Repository<Subject>, ISubjectRepository
{
    public SubjectRepository(Context context) : base(context)
    {
    }

    public async Task<Subject?> GetWithDetailsAsync(Guid id)
    {
        return await _dbSet
            .Include(s => s.Performances)
            .FirstOrDefaultAsync(s => s.Id == id);
    }
}
