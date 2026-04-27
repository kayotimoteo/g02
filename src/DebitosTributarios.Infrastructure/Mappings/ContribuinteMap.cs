using DebitosTributarios.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DebitosTributarios.Infrastructure.Mappings;

internal sealed class ContribuinteMap : IEntityTypeConfiguration<Contribuinte>
{
    public void Configure(EntityTypeBuilder<Contribuinte> builder)
    {
        builder.ToTable("Contribuintes");

    }
}
