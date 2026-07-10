using Schema_to_POCO.Application.DTOs.Category;
using Schema_to_POCO.Application.Exceptions;
using Schema_to_POCO.Application.Interfaces;
using Schema_to_POCO.SqlServer.Domain.Entities;

namespace Schema_to_POCO.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<IReadOnlyList<CategoryResponse>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var categories = await _categoryRepository.GetAllAsync(cancellationToken);

        return categories
            .Select(MapToResponse)
            .ToList();
    }

    public async Task<CategoryResponse> GetByIdAsync(
        int categoryId,
        CancellationToken cancellationToken = default)
    {
        var category = await _categoryRepository.GetByIdAsync(
            categoryId,
            cancellationToken);

        if (category == null)
        {
            throw new NotFoundException(nameof(Category), categoryId);
        }

        return MapToResponse(category);
    }

    public async Task<CategoryResponse> CreateAsync(
        CategoryRequest request,
        CancellationToken cancellationToken = default)
    {

        if (await _categoryRepository.NameExistsAsync(
        request.CategoryName,
        cancellationToken))
        {
            throw new ConflictException(
                $"Category '{request.CategoryName}' already exists.");
        }


        var category = new Category
        {
            CategoryName = request.CategoryName
        };

        var createdCategory = await _categoryRepository.CreateAsync(
            category,
            cancellationToken);

        return MapToResponse(createdCategory);
    }

    public async Task UpdateAsync(
        int categoryId,
        CategoryRequest request,
        CancellationToken cancellationToken = default)
    {

        if (await _categoryRepository.NameExistsAsync(
        request.CategoryName,
        cancellationToken))
        {
            throw new ConflictException(
                $"Category '{request.CategoryName}' already exists.");
        }

        var category = await _categoryRepository.GetByIdAsync(
            categoryId,
            cancellationToken);

        if (category == null)
        {
            throw new NotFoundException(nameof(Category), categoryId);
        }

        category.CategoryName = request.CategoryName;

        await _categoryRepository.UpdateAsync(
            category,
            cancellationToken);
    }

    public async Task DeleteAsync(
        int categoryId,
        CancellationToken cancellationToken = default)
    {
        if (!await _categoryRepository.ExistsAsync(
            categoryId,
            cancellationToken))
        {
            throw new NotFoundException(nameof(Category), categoryId);
        }

        await _categoryRepository.DeleteAsync(
            categoryId,
            cancellationToken);
    }

    private static CategoryResponse MapToResponse(Category category)
    {
        return new CategoryResponse
        {
            CategoryId = category.CategoryId,
            CategoryName = category.CategoryName
        };
    }
}