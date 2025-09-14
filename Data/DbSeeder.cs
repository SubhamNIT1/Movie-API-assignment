using MovieCatalogApi.Models;

namespace MovieCatalogApi.Data
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext db)
        {
            if (db.Directors.Any()) return;

            var d1 = new Director { Name = "Christopher Nolan" };
            var d2 = new Director { Name = "Sofia Coppola" };

            db.Directors.AddRange(d1, d2);
            db.Movies.AddRange(
                new Movie { Title = "Inception", ReleaseYear = 2010, Director = d1 },
                new Movie { Title = "Interstellar", ReleaseYear = 2014, Director = d1 },
                new Movie { Title = "Lost in Translation", ReleaseYear = 2003, Director = d2 }
            );
            db.SaveChanges();
        }
    }
}
