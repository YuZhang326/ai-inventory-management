using AIInventory.Application.Common.Exceptions;
using AIInventory.Application.Common.Interfaces;
using AIInventory.Application.Common.Messaging;
using AIInventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AIInventory.Application.Features.Categories
    .Commands.CreateCategory;

public sealed class CreateCategoryCommandHandler(
    IInventoryDbContext context)
    : ICommandHandler<CreateCategoryCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();

        var exists = await context.Categories
            .AnyAsync(
                x => x.Name == name,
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

        var category = new Category(
            name,
            description);

        context.Categories.Add(category);

        await context.SaveChangesAsync(
            cancellationToken);

        return category.Id;
    }
}