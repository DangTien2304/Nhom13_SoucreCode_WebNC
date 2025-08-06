using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using WebShop.Areas.Admin.Models;
using WebShop.Extension;
using WebShop.Helpper;
using WebShop.Models;

namespace WebShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(AuthenticationSchemes = "AdminAuthentication")]
    public class AdminPromotionsController : Controller
    {
        private readonly webshopContext _context;
        public INotyfService _notifyService { get; }

        public AdminPromotionsController(webshopContext context, INotyfService notifyService)
        {
            _context = context;
            _notifyService = notifyService;
        }

        // GET: Admin/AdminPromotions
        public async Task<IActionResult> Index()
        {
            var promotions = await _context.Promotions
                .Include(p => p.PromotionProducts)
                .Include(p => p.UserPromotions)
                .Include(p => p.Orders)
                .ToListAsync();
            return View(promotions);
        }

        // GET: Admin/AdminPromotions/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/AdminPromotions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Promotion promotion)
        {
            // Validation bổ sung
            if (promotion.StartDate >= promotion.EndDate)
            {
                ModelState.AddModelError("EndDate", "Ngày kết thúc phải sau ngày bắt đầu");
                _notifyService.Error("Ngày kết thúc phải sau ngày bắt đầu");
            }

            if (promotion.Discount <= 0 || promotion.Discount > 100)
            {
                ModelState.AddModelError("Discount", "Giảm giá phải từ 0.01% đến 100%");
                _notifyService.Error("Giảm giá phải từ 0.01% đến 100%");
            }

            if (promotion.DefaultUserMaxUsage <= 0)
            {
                ModelState.AddModelError("DefaultUserMaxUsage", "Số lần tối đa phải lớn hơn 0");
                _notifyService.Error("Số lần tối đa phải lớn hơn 0");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Convert percentage to decimal (e.g., 50% -> 0.5)
                    promotion.Discount = promotion.Discount / 100m;

                    // Sử dụng Entity Framework thay vì stored procedure để tránh lỗi
                    // Vì stored procedure sp_CreatePromotions được thiết kế để tạo nhiều khuyến mãi cùng lúc
                    // và tự động phân phối cho tất cả khách hàng, không phù hợp với form tạo 1 khuyến mãi
                    _context.Promotions.Add(promotion);
                    await _context.SaveChangesAsync();

                    _notifyService.Success("Tạo mới khuyến mãi thành công");
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _notifyService.Error($"Lỗi khi tạo khuyến mãi: {ex.Message}");
                    // Convert discount back to percentage for display
                    promotion.Discount = promotion.Discount * 100m;
                    return View(promotion);
                }
            }
            // Convert discount back to percentage for display
            promotion.Discount = promotion.Discount * 100m;
            return View(promotion);
        }

        // GET: Admin/AdminPromotions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                _notifyService.Error("Không tìm thấy khuyến mãi.");
                return NotFound();
            }

            var promotion = await _context.Promotions
                .Include(p => p.PromotionProducts)
                .Include(p => p.UserPromotions)
                .Include(p => p.Orders)
                .FirstOrDefaultAsync(m => m.PromotionId == id);
            if (promotion == null)
            {
                _notifyService.Error("Không tìm thấy khuyến mãi.");
                return NotFound();
            }

            return View(promotion);
        }

        // GET: Admin/AdminPromotions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                _notifyService.Error("Không tìm thấy khuyến mãi.");
                return NotFound();
            }

            var promotion = await _context.Promotions.FindAsync(id);
            if (promotion == null)
            {
                _notifyService.Error("Không tìm thấy khuyến mãi.");
                return NotFound();
            }
            // Convert discount to percentage for display
            promotion.Discount = promotion.Discount * 100m;
            return View(promotion);
        }

        // POST: Admin/AdminPromotions/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Promotion promotion)
        {
            if (id != promotion.PromotionId)
            {
                _notifyService.Error("Không tìm thấy khuyến mãi.");
                return NotFound();
            }

            // Validation bổ sung
            if (promotion.StartDate >= promotion.EndDate)
            {
                ModelState.AddModelError("EndDate", "Ngày kết thúc phải sau ngày bắt đầu");
                _notifyService.Error("Ngày kết thúc phải sau ngày bắt đầu");
            }

            if (promotion.Discount <= 0 || promotion.Discount > 100)
            {
                ModelState.AddModelError("Discount", "Giảm giá phải từ 0.01% đến 100%");
                _notifyService.Error("Giảm giá phải từ 0.01% đến 100%");
            }

            if (promotion.DefaultUserMaxUsage <= 0)
            {
                ModelState.AddModelError("DefaultUserMaxUsage", "Số lần tối đa phải lớn hơn 0");
                _notifyService.Error("Số lần tối đa phải lớn hơn 0");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Convert percentage to decimal (e.g., 50% -> 0.5)
                    promotion.Discount = promotion.Discount / 100m;
                    _context.Update(promotion);
                    await _context.SaveChangesAsync();
                    _notifyService.Success("Cập nhật khuyến mãi thành công!");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PromotionExists(promotion.PromotionId))
                    {
                        _notifyService.Error("Không tìm thấy khuyến mãi.");
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            // Convert discount back to percentage for display
            promotion.Discount = promotion.Discount * 100m;
            return View(promotion);
        }

        // GET: Admin/AdminPromotions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                _notifyService.Error("Không tìm thấy khuyến mãi.");
                return NotFound();
            }

            var promotion = await _context.Promotions
                .Include(p => p.PromotionProducts)
                .Include(p => p.UserPromotions) // SỬA Ở ĐÂY: Thêm Include để tải dữ liệu từ UserPromotions, kiểm tra xem Promotion có được tham chiếu không
                .Include(p => p.Orders) // SỬA Ở ĐÂY: Thêm Include để tải dữ liệu từ Orders, kiểm tra xem Promotion có được tham chiếu không
                .FirstOrDefaultAsync(m => m.PromotionId == id);
            if (promotion == null)
            {
                _notifyService.Error("Không tìm thấy khuyến mãi.");
                return NotFound();
            }

            ViewBag.ProductDetailCount = promotion.PromotionProducts.Count;
            ViewBag.CanDelete = promotion.PromotionProducts.Count == 0;

            return View(promotion);
        }

        // POST: Admin/AdminPromotions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var promotion = await _context.Promotions
                    .Include(p => p.PromotionProducts)
                    .Include(p => p.UserPromotions)
                    .FirstOrDefaultAsync(m => m.PromotionId == id);
                
                if (promotion != null)
                {
                    // Xóa các bản ghi liên quan trước
                    if (promotion.UserPromotions.Any())
                    {
                        _context.UserPromotions.RemoveRange(promotion.UserPromotions);
                    }
                    
                    if (promotion.PromotionProducts.Any())
                    {
                        _context.PromotionProducts.RemoveRange(promotion.PromotionProducts);
                    }
                    
                    // Sau đó xóa khuyến mãi
                    _context.Promotions.Remove(promotion);
                    await _context.SaveChangesAsync();
                    _notifyService.Success("Xóa khuyến mãi thành công!");
                }
                else
                {
                    _notifyService.Error("Không tìm thấy khuyến mãi để xóa!");
                }
            }
            catch (Exception ex)
            {
                _notifyService.Error($"Lỗi khi xóa khuyến mãi: {ex.Message}");
            }
            
            return RedirectToAction(nameof(Index));
        }

        private bool PromotionExists(int id)
        {
            return _context.Promotions.Any(e => e.PromotionId == id);
        }
    }
}