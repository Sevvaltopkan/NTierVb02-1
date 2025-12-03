using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NTierVb02._1.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Conf.Options
{
    public class TagConfiguration : BaseConfiguration<Tag>
    {
        public override void Configure(EntityTypeBuilder<Tag> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.TagName).IsRequired().HasMaxLength(50);
        }
    }
}
