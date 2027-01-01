using AIInventory.Application.Common.Exceptions;
using AIInventory.Application.Common.Interfaces;
using AIInventory.Application.Common.Messaging;
using AIInventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AIInventory.Application.Features.Categories
    .Commands.DeleteCategory;

public sealed class DeleteCategoryCommandHandler(
    IInventoryDbContext context)
    : ICommandHandler<DeleteCategoryCommand>
{
    public async Task Handle(
        DeleteCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var category = await context.Categories
            .SingleOrDefaultAsync(
                x => x.Id == request.Id,
                cancellationToken);

        if (category is null)
        {
            throw new NotFoundException(
                nameof(Category),
                request.Id);
        }

        var hasProducts = await context.Products
            .AnyAsync(
                x => x.CategoryId == request.Id,
                cancellationToken);

        if (hasProducts)
        {
            throw new ConflictException(
                "The category cannot be deleted because " +
                "it contains one or more products.");
        }

        context.Categories.Remove(category);

        await context.SaveChangesAsync(
            cancellationToken);
    }
}