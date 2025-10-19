namespace ApiProduct.Domain.Users.Features;

using ApiProduct.Domain.Users;
using ApiProduct.Domain.Users.Dtos;
using ApiProduct.Databases;
using ApiProduct.Services;
using ApiProduct.Domain.Users.Models;
using ApiProduct.Exceptions;
using ApiProduct.Domain;
using HeimGuard;
using Mappings;
using MediatR;

public static class UpdateUser
{
    public sealed record Command(Guid UserId, UserForUpdateDto UpdatedUserData) : IRequest;

    public sealed class Handler(ProductDbContext dbContext, IHeimGuardClient heimGuard)
        : IRequestHandler<Command>
    {
        public async Task Handle(Command request, CancellationToken cancellationToken)
        {
            await heimGuard.MustHavePermission<ForbiddenAccessException>(Permissions.CanUpdateUsers);

            var userToUpdate = await dbContext.Users.GetById(request.UserId, cancellationToken: cancellationToken);
            var userToAdd = request.UpdatedUserData.ToUserForUpdate();
            userToUpdate.Update(userToAdd);

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}