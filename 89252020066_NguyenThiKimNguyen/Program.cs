using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using _89252020066_NguyenThiKimNguyen.Data;
using _89252020066_NguyenThiKimNguyen.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();
builder.Services.AddSession(options =>
{
options.IdleTimeout = TimeSpan.FromMinutes(100);
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();
app.UseSession();
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Movies}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var genreNames = new[] { "Hoạt hình", "Phiêu lưu", "Khoa học viễn tưởng" };

    foreach (var genreName in genreNames)
    {
        if (!context.Genres.Any(x => x.Name == genreName))
        {
            context.Genres.Add(new Genre
            {
                Name = genreName,
                Movies = new List<Movie>()
            });
        }
    }

    context.SaveChanges();

    var genres = context.Genres.ToDictionary(x => x.Name, x => x);

    var hotMovies = new[]
    {
        new
        {
            Title = "Na Tra 2: Ma Đồng Náo Hải",
            Summary = "Sau cơn kiếp nạn, linh hồn Na Tra và Ngao Bính được bảo toàn nhưng thân xác sắp tan rã; họ cùng đối mặt thử thách tái tạo và vận mệnh.",
            ReleaseDate = new DateTime(2025, 1, 29),
            GenreName = "Hoạt hình",
            Price = 129000m,
            Rated = 4.8,
            PicturePath = "https://media.themoviedb.org/t/p/w500/qJh6xpfFUg030ldvZruBob3i0Z7.jpg"
        },
        new
        {
            Title = "Phi Vụ Động Trời 2",
            Summary = "Judy Hopps và Nick Wilde truy tìm một sinh vật bò sát bí ẩn, khám phá những khu vực mới và thử thách mối quan hệ đồng đội.",
            ReleaseDate = new DateTime(2025, 11, 26),
            GenreName = "Hoạt hình",
            Price = 139000m,
            Rated = 4.7,
            PicturePath = "https://media.themoviedb.org/t/p/w500/5wXpOF9WPUKliIzNBdAqwAStLHU.jpg"
        },
        new
        {
            Title = "Avatar: Lửa và Tro Tàn",
            Summary = "Jake Sully và Neytiri đối mặt tộc Tro Tàn hung bạo trên Pandora sau những mất mát và cuộc chiến khốc liệt.",
            ReleaseDate = new DateTime(2025, 12, 19),
            GenreName = "Khoa học viễn tưởng",
            Price = 149000m,
            Rated = 4.6,
            PicturePath = "https://media.themoviedb.org/t/p/w500/w6DBmG260sCHBQdGzkBIVn9gAQZ.jpg"
        },
        new
        {
            Title = "Một bộ phim Minecraft",
            Summary = "Bốn người ngoài cuộc bất ngờ bước vào Overworld và phải làm chủ thế giới khối lập phương để tìm đường trở về.",
            ReleaseDate = new DateTime(2025, 4, 4),
            GenreName = "Phiêu lưu",
            Price = 119000m,
            Rated = 4.5,
            PicturePath = "https://media.themoviedb.org/t/p/w500/wRrGBv4uNofBVyShxfS0iugbcm8.jpg"
        },
        new
        {
            Title = "Lilo và Stitch",
            Summary = "Lilo nhận nuôi một sinh vật ngoài hành tinh tưởng là thú cưng, rồi cùng Stitch xây dựng tình bạn và ý nghĩa của gia đình.",
            ReleaseDate = new DateTime(2025, 5, 23),
            GenreName = "Khoa học viễn tưởng",
            Price = 119000m,
            Rated = 4.6,
            PicturePath = "https://media.themoviedb.org/t/p/w500/aOfmWQHIdunw4Xnc4ZL7DUDDgNl.jpg"
        }
    };

    foreach (var item in hotMovies)
    {
        if (!context.Movies.Any(x => x.Title == item.Title))
        {
            var genre = genres[item.GenreName];
            context.Movies.Add(new Movie
            {
                Title = item.Title,
                Summary = item.Summary,
                ReleaseDate = item.ReleaseDate,
                Genre = genre.ID.ToString(),
                GenreID = genre.ID,
                GenreObj = genre,
                Price = item.Price,
                Rated = item.Rated,
                PicturePath = item.PicturePath
            });
        }
    }

    context.SaveChanges();
}

app.Run();
