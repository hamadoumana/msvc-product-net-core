namespace ApiProduct.SharedTestHelpers.Fakes.RolePermission;

using AutoBogus;
using ApiProduct.Domain;
using ApiProduct.Domain.RolePermissions.Dtos;
using ApiProduct.Domain.Roles;
using ApiProduct.Domain.RolePermissions.Models;

public sealed class FakeRolePermissionForCreationDto : AutoFaker<RolePermissionForCreationDto>
{
    public FakeRolePermissionForCreationDto()
    {
        RuleFor(rp => rp.Permission, f => f.PickRandom(Permissions.List()));
        RuleFor(rp => rp.Role, f => f.PickRandom(Role.ListNames()));
    }
}