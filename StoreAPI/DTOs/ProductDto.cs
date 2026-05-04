namespace StoreAPI.DTOs;

public record CreateProductDto(string Name, string Category, decimal Price, int Stock);
public record UpdateProductDto(string? Name, string? Category, decimal? Price, int? Stock);
