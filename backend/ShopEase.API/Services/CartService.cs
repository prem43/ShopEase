using ShopEase.API.DTOs;
using ShopEase.API.Models;
using ShopEase.API.Repositories.Interfaces;
using ShopEase.API.Services.Interfaces;

namespace ShopEase.API.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;

    public CartService(ICartRepository cartRepository, IProductRepository productRepository)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
    }

    public async Task<CartDTO?> GetCartAsync(int userId)
    {
        var cart = await _cartRepository.GetByUserIdAsync(userId);
        if (cart == null)
        {
            var cartId = await _cartRepository.CreateCartAsync(userId);
            cart = new Cart { Id = cartId, UserId = userId, Items = new List<CartItem>() };
        }

        return MapToDTO(cart);
    }

    public async Task<CartDTO> AddItemAsync(int userId, AddToCartDTO dto)
    {
        var cart = await _cartRepository.GetByUserIdAsync(userId);
        if (cart == null)
        {
            var cartId = await _cartRepository.CreateCartAsync(userId);
            cart = new Cart { Id = cartId, UserId = userId, Items = new List<CartItem>() };
        }

        var product = await _productRepository.GetByIdAsync(dto.ProductId);
        if (product == null)
            throw new InvalidOperationException("Product not found");

        if (product.Stock < dto.Quantity)
            throw new InvalidOperationException("Insufficient stock");

        var existingItem = await _cartRepository.GetCartItemAsync(cart.Id, dto.ProductId);
        if (existingItem != null)
        {
            var newQuantity = existingItem.Quantity + dto.Quantity;
            if (newQuantity > product.Stock)
                throw new InvalidOperationException("Insufficient stock");

            await _cartRepository.UpdateItemQuantityAsync(existingItem.Id, newQuantity);
        }
        else
        {
            var item = new CartItem
            {
                CartId = cart.Id,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity
            };
            await _cartRepository.AddItemAsync(item);
        }

        return await GetCartAsync(userId) ?? throw new InvalidOperationException("Failed to retrieve cart");
    }

    public async Task<CartDTO> UpdateItemQuantityAsync(int userId, int itemId, UpdateCartItemDTO dto)
    {
        var cart = await _cartRepository.GetByUserIdAsync(userId);
        if (cart == null)
            throw new InvalidOperationException("Cart not found");

        var item = cart.Items.FirstOrDefault(i => i.Id == itemId);
        if (item == null)
            throw new InvalidOperationException("Cart item not found");

        var product = await _productRepository.GetByIdAsync(item.ProductId);
        if (product == null || dto.Quantity > product.Stock)
            throw new InvalidOperationException("Insufficient stock");

        await _cartRepository.UpdateItemQuantityAsync(itemId, dto.Quantity);

        return await GetCartAsync(userId) ?? throw new InvalidOperationException("Failed to retrieve cart");
    }

    public async Task<CartDTO> RemoveItemAsync(int userId, int itemId)
    {
        var cart = await _cartRepository.GetByUserIdAsync(userId);
        if (cart == null)
            throw new InvalidOperationException("Cart not found");

        await _cartRepository.RemoveItemAsync(itemId);

        return await GetCartAsync(userId) ?? throw new InvalidOperationException("Failed to retrieve cart");
    }

    public async Task<bool> ClearCartAsync(int userId)
    {
        var cart = await _cartRepository.GetByUserIdAsync(userId);
        if (cart == null) return true;

        return await _cartRepository.ClearCartAsync(cart.Id);
    }

    private static CartDTO MapToDTO(Cart cart)
    {
        return new CartDTO
        {
            Id = cart.Id,
            Items = cart.Items.Select(i => new CartItemDTO
            {
                Id = i.Id,
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                ProductImage = i.ProductImage,
                Price = i.Price,
                Quantity = i.Quantity,
                Stock = i.Stock,
                Total = i.Price * i.Quantity
            }).ToList(),
            Subtotal = cart.TotalAmount,
            TotalItems = cart.TotalItems
        };
    }
}
