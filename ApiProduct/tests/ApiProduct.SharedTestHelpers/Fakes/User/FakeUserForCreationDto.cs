namespace ApiProduct.SharedTestHelpers.Fakes.User;

using AutoBogus;
using ApiProduct.Domain;
using ApiProduct.Domain.Users.Dtos;
using ApiProduct.Domain.Roles;
using ApiProduct.Domain.Users.Models;

public sealed class FakeUserForCreationDto : AutoFaker<UserForCreationDto>
{
    public FakeUserForCreationDto()
    {
        RuleFor(u => u.Email, f => f.Person.Email);
    }
}