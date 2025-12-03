
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NTierVb02._1.Entities.Models
{
    public class Tag : BaseEntity
    {
        public string TagName { get; set; }

        public virtual ICollection<BookTag> BookTags { get; set; }
    }
}
