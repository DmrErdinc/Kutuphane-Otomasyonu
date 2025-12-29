using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KutuphaneOtomasyon_DataAccess.Context
{
    public class KutuphaneDbContextFactory
        : IDesignTimeDbContextFactory<KutuphaneDbContext>
    {
        public KutuphaneDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<KutuphaneDbContext>();

            optionsBuilder.UseSqlServer(
                "Server=NISA;Database=KutuphaneOtomasyonDB;Trusted_Connection=True;TrustServerCertificate=True");

            return new KutuphaneDbContext(optionsBuilder.Options);
        }
    }
}
