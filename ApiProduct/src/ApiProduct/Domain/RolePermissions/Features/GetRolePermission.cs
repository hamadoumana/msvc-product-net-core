namespace ApiProduct.Domain.RolePermissions.Features;

using ApiProduct.Domain.RolePermissions.Dtos;
using ApiProduct.Databases;
using ApiProduct.Exceptions;
using ApiProduct.Domain;
using HeimGuard;
using Mappings;
using MediatR;
using Microsoft.EntityFrameworkCore;

public static class GetRolePermission
{
    public sealed record Query(Guid RolePermissionId) : IRequest<RolePermissionDto>;

    public sealed class Handler(ProductDbContext dbContext, IHeimGuardClient heimGuard)
        : IRequestHandler<Query, RolePermissionDto>
    {
        public async Task<RolePermissionDto> Handle(Query request, CancellationToken cancellationToken)
        {
            await heimGuard.MustHavePermission<ForbiddenAccessException>(Permissions.CanReadRolePermissions);

            var result = await dbContext.RolePermissions
                .AsNoTracking()
                .GetById(request.RolePermissionId, cancellationToken);
            return result.ToRolePermissionDto();
        }
    }
}