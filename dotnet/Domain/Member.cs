using System.ComponentModel.DataAnnotations;

namespace Library.Domain;

public record Member(long Id, string Name, string Email);

public record NewMember(
    [property: Required, MaxLength(100)] string Name,
    [property: Required, EmailAddress] string Email);
