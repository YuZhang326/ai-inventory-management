using AIInventory.Application.Common.Messaging;

namespace AIInventory.Application.Features.Categories
    .Commands.UpdateCategory;

public sealed record UpdateCategoryCommand(
    Guid Id,
    string Name,
    string? Description
) : ICommand;