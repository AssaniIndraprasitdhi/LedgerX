using System.Security.Claims;
using LedgerX.Models;
using LedgerX.Services.Interfaces;
using LedgerX.ViewModels.Category;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LedgerX.Controllers;

[Authorize]
public class CategoryController : Controller
{
    private readonly ICategoryService _categoryService;

    public CategoryController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index()
    {
        var categories = await _categoryService.GetAllAsync(UserId);
        return View(categories);
    }

    [HttpGet]
    public async Task<IActionResult> Get(int id)
    {
        var item = await _categoryService.GetByIdAsync(id, UserId);
        if (item == null) return NotFound();
        return Json(new
        {
            item.Id,
            item.Name,
            type = (int)item.Type,
            item.Color,
            item.Icon
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryFormViewModel model)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var category = new Category
        {
            Name = model.Name,
            Type = model.Type,
            Color = model.Color,
            Icon = model.Icon,
            UserId = UserId
        };

        await _categoryService.CreateAsync(category);
        TempData["Success"] = "เพิ่มหมวดหมู่เรียบร้อยแล้ว";
        return Ok();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CategoryFormViewModel model)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var category = await _categoryService.GetByIdAsync(model.Id, UserId);
        if (category == null) return NotFound();

        category.Name = model.Name;
        category.Type = model.Type;
        category.Color = model.Color;
        category.Icon = model.Icon;

        await _categoryService.UpdateAsync(category);
        TempData["Success"] = "แก้ไขหมวดหมู่เรียบร้อยแล้ว";
        return Ok();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _categoryService.DeleteAsync(id, UserId);
        if (!result)
        {
            TempData["Error"] = "ไม่สามารถลบหมวดหมู่นี้ได้ เนื่องจากมีรายการที่ใช้งานอยู่";
            return BadRequest();
        }
        TempData["Success"] = "ลบหมวดหมู่เรียบร้อยแล้ว";
        return Ok();
    }
}
