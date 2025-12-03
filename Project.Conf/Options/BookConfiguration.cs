using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NTierVb02._1.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Conf.Options
{
    public class BookConfiguration : BaseConfiguration<Book>
    {
        public override void Configure(EntityTypeBuilder<Book> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Title).IsRequired().HasMaxLength(200);
            builder.Property(x => x.ISBN).IsRequired().HasMaxLength(20);
            builder.Property(x => x.PageCount).IsRequired();
            builder.Property(x => x.Price).IsRequired();
        }
    }
}
