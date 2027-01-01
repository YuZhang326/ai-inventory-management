using AIInventory.Application.Common.Messaging;

namespace AIInventory.Application.Features.Categories
    .Commands.CreateCategory;

public sealed record CreateCategoryCommand(
    string Name,
    string? Description = null
) : ICommand<Guid>;