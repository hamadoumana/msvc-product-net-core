namespace ApiProduct.Domain.RolePermissions.Features;

using ApiProduct.Databases;
using ApiProduct.Services;
using ApiProduct.Exceptions;
using ApiProduct.Domain;
using HeimGuard;
using MediatR;

public static class DeleteRolePermission
{
    public sealed record Command(Guid RolePermissionId) : IRequest;

    public sealed class Handler(ProductDbContext dbContext, IHeimGuardClient heimGuard)
        : IRequestHandler<Command>
    {
        public async Task Handle(Command request, CancellationToken cancellationToken)
        {
            await heimGuard.MustHavePermission<ForbiddenAccessException>(Permissions.CanDeletePermissions);

            var recordToDelete = await dbContext.RolePermissions
                .GetById(request.RolePermissionId, cancellationToken: cancellationToken);
            dbContext.Remove(recordToDelete);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}