using Project.Dal.ContextClasses;
using Project.Dal.Repositories.Abstracts;
using NTierVb02._1.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Dal.Repositories.EFConcretes
{
    public class CategoryRepository(MyContext context) : BaseRepository<Category>(context),ICategoryRepository
    {
    }
}
