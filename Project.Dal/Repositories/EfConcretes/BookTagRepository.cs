using Project.Dal.ContextClasses;
using Project.Dal.Repositories.Abstracts;
using NTierVb02._1.Entities.Models;

namespace Project.Dal.Repositories.EFConcretes
{
    public class BookTagRepository(MyContext context) : BaseRepository<BookTag>(context), IBookTagRepository
    {
    }
}

