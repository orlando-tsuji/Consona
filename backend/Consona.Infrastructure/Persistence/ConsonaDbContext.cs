using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Consona.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Consona.Domain.Entities;
using Consona.Application.Persons.Repositories;
using Consona.Application.Abstractions.Persistence;

namespace Consona.Infrastructure.Persistence
{
    public class ConsonaDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>, IUnitOfWork
    {
        public ConsonaDbContext(DbContextOptions<ConsonaDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(typeof(ConsonaDbContext).Assembly);
        }

        public DbSet<Person> Persons { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Instrument> Instruments { get; set; }
        public DbSet<Naipe> Naipes { get; set; }

        public Task<int> CommitAsync(CancellationToken cancellationToken = default)
        {
            return SaveChangesAsync(cancellationToken);
        }
    }
}