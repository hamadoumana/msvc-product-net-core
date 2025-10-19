namespace ApiProduct.SharedTestHelpers.Fakes.User;

using AutoBogus;
using ApiProduct.Domain;
using ApiProduct.Domain.Users.Dtos;
using ApiProduct.Domain.Roles;
using ApiProduct.Domain.Users.Models;

public sealed class FakeUserForUpdateDto : AutoFaker<UserForUpdateDto>
{
    public FakeUserForUpdateDto()
    {
        RuleFor(u => u.Email, f => f.Person.Email);
    }
}