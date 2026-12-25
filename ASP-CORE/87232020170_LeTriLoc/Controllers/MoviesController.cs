using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using _87232020170_LeTriLoc.Data;
using _87232020170_LeTriLoc.Extension;
using _87232020170_LeTriLoc.Models;

namespace _87232020170_LeTriLoc.Controllers
{
    public class MoviesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;

        public MoviesController(ApplicationDbContext context, IWebHostEnvironment env, IConfiguration config)
        {
            _context = context;
            _env = env;
            _config = config;
        }

        // Lưu file ảnh vào wwwroot/images, trả về đường dẫn để lưu trong CSDL
        private async Task<string?> SaveImageAsync(IFormFile? file)
        {
            if (file == null || file.Length == 0) return null;

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" }.Contains(ext)) return null;

            var folder = Path.Combine(_env.WebRootPath, "images");
            Directory.CreateDirectory(folder);

            var fileName = Guid.NewGuid().ToString("N") + ext;
            using var stream = System.IO.File.Create(Path.Combine(folder, fileName));
            await file.CopyToAsync(stream);

            return "/images/" + fileName;
        }

        // GET: Movies
        public async Task<IActionResult> Index(int? genreId, string? search, string? sort)
        {
            await SeedShopDataAsync();

            var movies = _context.Movies
                .Where(m => m.IsActive)
                .Include(m => m.GenreObj)
                .AsQueryable();

            if (genreId.HasValue)
            {
                movies = movies.Where(m => m.GenreID == genreId.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                movies = movies.Where(m =>
                    m.Title.Contains(term) ||
                    (m.Summary != null && m.Summary.Contains(term)));
            }

            ViewBag.Genres = await _context.Genres
                .Where(g => g.IsActive)
                .OrderBy(g => g.Name)
                .ToListAsync();
            ViewBag.SelectedGenre = genreId;
            ViewBag.Search = search;
            ViewBag.Sort = sort;

            movies = sort switch
            {
                "price-asc" => movies.OrderBy(m => m.Price),
                "price-desc" => movies.OrderByDescending(m => m.Price),
                "rating" => movies.OrderByDescending(m => m.Rated),
                "name" => movies.OrderBy(m => m.Title),
                _ => movies.OrderByDescending(m => m.ReleaseDate)
            };

            return View(await movies.ToListAsync());
        }

        private async Task SeedShopDataAsync()
        {
            if (await _context.Movies.AnyAsync(movie => movie.IsActive))
            {
                return;
            }

            var adventure = await _context.Genres.FirstOrDefaultAsync(g => g.IsActive && g.Name == "Phiêu lưu")
                ?? new Genre { Name = "Phiêu lưu" };
            var scienceFiction = await _context.Genres.FirstOrDefaultAsync(g => g.IsActive && g.Name == "Khoa học")
                ?? new Genre { Name = "Khoa học" };
            var drama = await _context.Genres.FirstOrDefaultAsync(g => g.IsActive && g.Name == "Tâm lý")
                ?? new Genre { Name = "Tâm lý" };

            var newGenres = new[] { adventure, scienceFiction, drama }
                .Where(genre => genre.ID == 0)
                .ToArray();
            if (newGenres.Length > 0)
            {
                _context.Genres.AddRange(newGenres);
                await _context.SaveChangesAsync();
            }

            var products = new[]
            {
                new Movie
                {
                    Title = "Hải Trình Cuối Trời",
                    Summary = "Một người dẫn đường trẻ vượt đại dương sương mù để tìm con tàu mất tích và bí mật của gia đình.",
                    ReleaseDate = new DateTime(2024, 4, 18),
                    Genre = adventure.Name,
                    GenreObj = adventure,
                    GenreID = adventure.ID,
                    Price = 99000,
                    Rated = 4.8,
                    PicturePath = "/images/poster-hai-trinh.jpg"
                },
                new Movie
                {
                    Title = "Đảo Trong Sương",
                    Summary = "Sau một cơn bão, nhóm bạn bị mắc kẹt trên hòn đảo lạ và phải lần theo những dấu vết cổ xưa để trở về.",
                    ReleaseDate = new DateTime(2023, 8, 3),
                    Genre = adventure.Name,
                    GenreObj = adventure,
                    GenreID = adventure.ID,
                    Price = 89000,
                    Rated = 4.6,
                    PicturePath = "/images/poster-dao-trong-suong.jpg"
                },
                new Movie
                {
                    Title = "Tín Hiệu Sao Băng",
                    Summary = "Một kỹ sư vô tuyến nhận được tín hiệu lặp lại từ vùng trời đã bị xóa khỏi mọi bản đồ.",
                    ReleaseDate = new DateTime(2025, 2, 14),
                    Genre = scienceFiction.Name,
                    GenreObj = scienceFiction,
                    GenreID = scienceFiction.ID,
                    Price = 119000,
                    Rated = 4.9,
                    PicturePath = "/images/poster-tin-hieu-sao-bang.jpg"
                },
                new Movie
                {
                    Title = "Thành Phố Ngày Mai",
                    Summary = "Trong thành phố vận hành bằng trí tuệ nhân tạo, một kỹ thuật viên phát hiện ký ức của cư dân đang biến mất.",
                    ReleaseDate = new DateTime(2024, 11, 7),
                    Genre = scienceFiction.Name,
                    GenreObj = scienceFiction,
                    GenreID = scienceFiction.ID,
                    Price = 109000,
                    Rated = 4.7,
                    PicturePath = "/images/poster-thanh-pho-ngay-mai.jpg"
                },
                new Movie
                {
                    Title = "Mùa Hạ Trong Ngăn Kéo",
                    Summary = "Một lá thư cũ đưa hai chị em trở về miền biển, nơi họ học cách đối diện với những điều chưa từng nói.",
                    ReleaseDate = new DateTime(2022, 6, 21),
                    Genre = drama.Name,
                    GenreObj = drama,
                    GenreID = drama.ID,
                    Price = 79000,
                    Rated = 4.5,
                    PicturePath = "/images/poster-mua-ha.jpg"
                }
            };

            _context.Movies.AddRange(products);
            await _context.SaveChangesAsync();
        }

        // GET: Movies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id && m.IsActive);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // GET: Movies/Create
        public IActionResult Create()
        {
            ViewData["GenreID"] = new SelectList(_context.Genres.Where(genre => genre.IsActive), "ID", "Name");
            return View();
        }

        // POST: Movies/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Movie movie)
        {
            if (ModelState.IsValid)
            {
                movie.Genre = await _context.Genres
                    .Where(genre => genre.ID == movie.GenreID)
                    .Select(genre => genre.Name)
                    .FirstOrDefaultAsync();
                // Không upload thì dùng ảnh mặc định
                movie.PicturePath = await SaveImageAsync(movie.PictureUpload) ?? "/images/noimage.jpg";
                _context.Add(movie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["GenreID"] = new SelectList(_context.Genres.Where(genre => genre.IsActive), "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // GET: Movies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies.FirstOrDefaultAsync(m => m.ID == id && m.IsActive);
            if (movie == null)
            {
                return NotFound();
            }
            ViewData["GenreID"] = new SelectList(_context.Genres.Where(genre => genre.IsActive), "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // POST: Movies/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Movie movie)
        {
            if (id != movie.ID)
            {
                return NotFound();
            }

            if (!await _context.Movies.AnyAsync(existing => existing.ID == id && existing.IsActive))
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    movie.Genre = await _context.Genres
                        .Where(genre => genre.ID == movie.GenreID)
                        .Select(genre => genre.Name)
                        .FirstOrDefaultAsync();
                    var newPath = await SaveImageAsync(movie.PictureUpload);
                    if (newPath != null)
                        movie.PicturePath = newPath;
                    else if (string.IsNullOrEmpty(movie.PicturePath))
                        movie.PicturePath = "/images/noimage.jpg";

                    _context.Update(movie);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovieExists(movie.ID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["GenreID"] = new SelectList(_context.Genres.Where(genre => genre.IsActive), "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // GET: Movies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id && m.IsActive);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // POST: Movies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FirstOrDefaultAsync(m => m.ID == id && m.IsActive);
            if (movie != null)
            {
                movie.IsActive = false;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public ActionResult AddToCart(int id)
        {
            // Kiểm tra Id movie tồn tại hay không
            var movie = _context.Movies
                .Include(x => x.GenreObj)
                .FirstOrDefault(x => x.ID == id && x.IsActive);
            if (movie == null)
            {
                return RedirectToAction("Index");
            }

            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon") ?? new HoaDon();

            // Kiểm tra sản phẩm đã có trong giỏ chưa
            var chiTietHoaDon = hoaDon.ChiTietHoaDons.Where(x => x.MaMovie == id).FirstOrDefault();
            if (chiTietHoaDon == null)
            {
                chiTietHoaDon = new ChiTietHoaDon();
                chiTietHoaDon.MaMovie = id;
                chiTietHoaDon.MovieObj = movie;
                chiTietHoaDon.SoLuong = 1;
                hoaDon.ChiTietHoaDons.Add(chiTietHoaDon);
            }
            else
            {
                chiTietHoaDon.SoLuong++;
            }

            hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(x => x.SoLuong * x.MovieObj.Price);
            HttpContext.Session.Set<HoaDon>("HoaDon", hoaDon);

            return View(hoaDon);
        }

        public ActionResult RemoveFromCart(int maMovies)
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon") ?? new HoaDon();
            var chiTietHoaDon = hoaDon.ChiTietHoaDons.Where(x => x.MaMovie == maMovies).FirstOrDefault();
            if (chiTietHoaDon != null)
            {
                hoaDon.ChiTietHoaDons.Remove(chiTietHoaDon);
            }
            hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(x => x.SoLuong * x.MovieObj.Price);
            HttpContext.Session.Set<HoaDon>("HoaDon", hoaDon);
            return View("AddToCart", hoaDon);
        }

        public ActionResult ViewCart()
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon") ?? new HoaDon();
            return View("AddToCart", hoaDon);
        }

        public ActionResult Checkout()
        {
            return View(new ShippingDetail());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Checkout(ShippingDetail detail)
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon") ?? new HoaDon();
            if (hoaDon.ChiTietHoaDons.Count == 0)
            {
                ModelState.AddModelError("", "Sorry, your cart is empty!");
            }

            if (ModelState.IsValid)
            {
                // Lưu đơn hàng vào CSDL trên Somee
                var order = new HoaDon { NgayLap = DateTime.Now, TongTien = hoaDon.TongTien };
                foreach (var ct in hoaDon.ChiTietHoaDons)
                {
                    order.ChiTietHoaDons.Add(new ChiTietHoaDon
                    {
                        MaMovie = ct.MaMovie,
                        SoLuong = ct.SoLuong
                    });
                }
                _context.HoaDons.Add(order);
                _context.ShippingDetails.Add(detail);
                await _context.SaveChangesAsync();

                HttpContext.Session.Remove("HoaDon");
                return View("CheckoutCompleted");
            }

            return View(detail);
        }

        private bool MovieExists(int id)
        {
            return _context.Movies.Any(e => e.ID == id && e.IsActive);
        }
    }
}