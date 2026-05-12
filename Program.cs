using Lab_1.Models;
using Microsoft.EntityFrameworkCore;


    const string connectionString = @"Data Source=DESKTOP-8H5UNIJ\SQLEXPRESS;Database=DatabaseDbContext;Integrated Security = True; 
                 TrustServerCertificate=true";
    var optionsBuilder = new DbContextOptionsBuilder<DatabaseDbContext>();
    var contextOptions = optionsBuilder.UseSqlServer<DatabaseDbContext>(connectionString);
    var options = contextOptions.Options;
    #region CreateDataBase
    using (var db = new DatabaseDbContext(options))
    {
        db.Database.EnsureDeleted();
        db.Database.EnsureCreated();
    }
    #endregion CreateDataBase

