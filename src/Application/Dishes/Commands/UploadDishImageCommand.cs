using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.Dishes.Exceptions;
using Domain.Dishes;
using LanguageExt;
using MediatR;

namespace Application.Dishes.Commands;

public record UploadDishImageCommand : IRequest<Either<DishException, DishImage>>
{
    public required Guid DishId { get; init; }
    public required string FileName { get; init; }
    public required Stream FileStream { get; init; }
}

public class UploadDishImageCommandHandler(
    IDishRepository dishRepository,
    IFileStorage fileStorage)
    : IRequestHandler<UploadDishImageCommand, Either<DishException, DishImage>>
{
    public async Task<Either<DishException, DishImage>> Handle(
        UploadDishImageCommand request,
        CancellationToken cancellationToken)
    {
        var dishId = new DishId(request.DishId);
        var existingDish = await dishRepository.GetById(dishId, cancellationToken);

        return await existingDish.MatchAsync(
            dish => UploadImage(dish, request, cancellationToken),
            () => new DishNotFoundException(dishId));
    }

    private async Task<Either<DishException, DishImage>> UploadImage(
        Dish dish,
        UploadDishImageCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var imageId = DishImageId.New();
            var originalName = Path.GetFileName(request.FileName);
            var extension = Path.GetExtension(originalName);

            var dishImage = DishImage.New(imageId, originalName, dish.Id);
            await dishRepository.AddImage(dishImage, cancellationToken);

            var relativePath = $"{dish.Id}/{imageId}{extension}";
            await fileStorage.SaveAsync(relativePath, request.FileStream, cancellationToken);

            return dishImage;
        }
        catch (Exception exception)
        {
            return new DishUnhandledException(dish.Id, exception);
        }
    }
}
