using AIInventory.Application.Common.Exceptions;
using AIInventory.Application.Common.Interfaces;
using AIInventory.Application.Common.Messaging;
using AIInventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AIInventory.Application.Features.Categories
    .Commands.UpdateCategory;

public sealed class UpdateCategoryCommandHandler(
    IInventoryDbContext context)
    : ICommandHandler<UpdateCategoryCommand>
{
    public async Task Handle(
        UpdateCategoryCommand request,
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

        var name = request.Name.Trim();

        var normalizedName = name.ToLowerInvariant();

        var exists = await context.Categories
            .AnyAsync(
                x => x.Id != request.Id &&
                    x.Name == name,
                cancellationToken);

        if (exists)
        {
            throw new ConflictException(
                $"Category '{name}' already exists.");
        }

        var description = string.IsNullOrWhiteSpace(
            request.Description)
                ? null
                : request.Description.Trim();

        category.Update(
            name,
            description);

        await context.SaveChangesAsync(
            cancellationToken);
    }
}