using AIInventory.Application.Common.Messaging;

namespace AIInventory.Application.Features.Categories
    .Commands.DeleteCategory;

public sealed record DeleteCategoryCommand(
    Guid Id
) : ICommand;