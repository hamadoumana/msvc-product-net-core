namespace ApiProduct.Domain.RolePermissions.Features;

using ApiProduct.Domain.RolePermissions;
using ApiProduct.Domain.RolePermissions.Dtos;
using ApiProduct.Databases;
using ApiProduct.Services;
using ApiProduct.Domain.RolePermissions.Models;
using ApiProduct.Exceptions;
using ApiProduct.Domain;
using HeimGuard;
using Mappings;
using MediatR;

public static class UpdateRolePermission
{
    public sealed record Command(Guid RolePermissionId, RolePermissionForUpdateDto UpdatedRolePermissionData) : IRequest;

    public sealed class Handler(ProductDbContext dbContext, IHeimGuardClient heimGuard)
        : IRequestHandler<Command>
    {
        public async Task Handle(Command request, CancellationToken cancellationToken)
        {
            await heimGuard.MustHavePermission<ForbiddenAccessException>(Permissions.CanUpdatePermissions);

            var rolePermissionToUpdate = await dbContext.RolePermissions.GetById(request.RolePermissionId, cancellationToken: cancellationToken);
            var rolePermissionToAdd = request.UpdatedRolePermissionData.ToRolePermissionForUpdate();
            rolePermissionToUpdate.Update(rolePermissionToAdd);

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}