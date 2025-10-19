namespace ApiProduct.Domain.RolePermissions.Features;

using ApiProduct.Databases;
using ApiProduct.Domain.RolePermissions;
using ApiProduct.Domain.RolePermissions.Dtos;
using ApiProduct.Domain.RolePermissions.Models;
using ApiProduct.Services;
using ApiProduct.Exceptions;
using ApiProduct.Domain;
using HeimGuard;
using Mappings;
using MediatR;

public static class AddRolePermission
{
    public sealed record Command(RolePermissionForCreationDto RolePermissionToAdd) : IRequest<RolePermissionDto>;

    public sealed class Handler(ProductDbContext dbContext, IHeimGuardClient heimGuard)
        : IRequestHandler<Command, RolePermissionDto>
    {
        public async Task<RolePermissionDto> Handle(Command request, CancellationToken cancellationToken)
        {
            await heimGuard.MustHavePermission<ForbiddenAccessException>(Permissions.CanAddPermissions);

            var rolePermissionToAdd = request.RolePermissionToAdd.ToRolePermissionForCreation();
            var rolePermission = RolePermission.Create(rolePermissionToAdd);

            await dbContext.RolePermissions.AddAsync(rolePermission, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);

            return rolePermission.ToRolePermissionDto();
        }
    }
}