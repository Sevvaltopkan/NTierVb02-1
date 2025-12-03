using Project.Dal.ContextClasses;
using Project.Dal.Repositories.Abstracts;
using NTierVb02._1.Entities.Models;

namespace Project.Dal.Repositories.EFConcretes
{
    public class TagRepository(MyContext context) : BaseRepository<Tag>(context), ITagRepository
    {
    }
}

