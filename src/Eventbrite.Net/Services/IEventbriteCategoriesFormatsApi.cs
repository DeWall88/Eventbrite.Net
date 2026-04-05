using Eventbrite.Models;

namespace Eventbrite.Services;

/// <summary>
/// Category, subcategory, and format endpoints exposed by the Eventbrite API.
/// </summary>
public interface IEventbriteCategoriesFormatsApi
{
    /// <summary>Returns a single event category by its unique identifier.</summary>
    /// <param name="categoryId">The unique identifier of the category.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The <see cref="Category"/>, or <see langword="null"/> if not found.</returns>
    Task<Category?> GetCategoryAsync(string categoryId, CancellationToken cancellationToken = default);

    /// <summary>Returns a single event subcategory by its unique identifier.</summary>
    /// <param name="subcategoryId">The unique identifier of the subcategory.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The <see cref="Subcategory"/>, or <see langword="null"/> if not found.</returns>
    Task<Subcategory?> GetSubcategoryAsync(string subcategoryId, CancellationToken cancellationToken = default);

    /// <summary>Returns all available event categories.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A <see cref="CategoryListResponse"/> containing all categories, or <see langword="null"/>.</returns>
    Task<CategoryListResponse?> ListCategoriesAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns all available event subcategories.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A <see cref="CategoryListResponse"/> containing all subcategories, or <see langword="null"/>.</returns>
    Task<CategoryListResponse?> ListSubcategoriesAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns a single event format by its unique identifier.</summary>
    /// <param name="formatId">The unique identifier of the format.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The <see cref="Format"/>, or <see langword="null"/> if not found.</returns>
    Task<Format?> GetFormatAsync(string formatId, CancellationToken cancellationToken = default);

    /// <summary>Returns all available event formats.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A <see cref="FormatListResponse"/> containing all formats, or <see langword="null"/>.</returns>
    Task<FormatListResponse?> ListFormatsAsync(CancellationToken cancellationToken = default);
}
