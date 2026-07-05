using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.API.Controllers;

[ApiController]
[Route("api/product-categories")]
[Authorize]
public class ProductCategoriesController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ProductCategoriesController> _logger;

    public ProductCategoriesController(IUnitOfWork unitOfWork, ILogger<ProductCategoriesController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    private Guid GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
            throw new InvalidOperationException("Invalid user ID in token");
        return userId;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Approver,FieldAgent")]
    public async Task<IActionResult> GetCategories()
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null) return Unauthorized();

            var categories = await _unitOfWork.ProductCategories.GetByCompanyIdAsync(user.CompanyId);
            return Ok(new { items = categories });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting product categories");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateCategory([FromBody] CreateProductCategoryRequest request)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null) return Unauthorized();

            var category = new ProductCategory
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                IsActive = true,
                CompanyId = user.CompanyId,
                CreatedAt = DateTime.UtcNow
            };

            _unitOfWork.ProductCategories.Add(category);
            await _unitOfWork.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCategories), new { id = category.Id }, MapToResponse(category));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating product category");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateCategory(Guid id, [FromBody] UpdateProductCategoryRequest request)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null) return Unauthorized();

            var category = await _unitOfWork.ProductCategories.GetByIdAsync(id)
                ?? throw new InvalidOperationException("Category not found");

            if (category.CompanyId != user.CompanyId)
                throw new InvalidOperationException("Category not found");

            category.Name = request.Name;
            category.IsActive = request.IsActive;
            category.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.ProductCategories.Update(category);
            await _unitOfWork.SaveChangesAsync();

            return Ok(MapToResponse(category));
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating product category");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteCategory(Guid id)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null) return Unauthorized();

            var category = await _unitOfWork.ProductCategories.GetByIdAsync(id)
                ?? throw new InvalidOperationException("Category not found");

            if (category.CompanyId != user.CompanyId)
                throw new InvalidOperationException("Category not found");

            _unitOfWork.ProductCategories.Remove(category);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting product category");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    private static object MapToResponse(ProductCategory category) => new
    {
        id = category.Id,
        name = category.Name,
        isActive = category.IsActive,
        createdAt = category.CreatedAt,
        updatedAt = category.UpdatedAt
    };
}

public class CreateProductCategoryRequest
{
    public string Name { get; set; } = string.Empty;
}

public class UpdateProductCategoryRequest
{
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}
