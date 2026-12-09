using Microsoft.AspNetCore.Identity;

namespace TodoApp.Services;

// Mesazhet e Identity në shqip (FR-012).
public class AlbanianIdentityErrorDescriber : IdentityErrorDescriber
{
    public override IdentityError DuplicateEmail(string email) =>
        new() { Code = nameof(DuplicateEmail), Description = "Ky email është i regjistruar tashmë." };

    public override IdentityError DuplicateUserName(string userName) =>
        new() { Code = nameof(DuplicateUserName), Description = "Ky email është i regjistruar tashmë." };

    public override IdentityError InvalidEmail(string? email) =>
        new() { Code = nameof(InvalidEmail), Description = "Emaili nuk është i vlefshëm." };

    public override IdentityError InvalidUserName(string? userName) =>
        new() { Code = nameof(InvalidUserName), Description = "Emaili nuk është i vlefshëm." };

    public override IdentityError PasswordTooShort(int length) =>
        new() { Code = nameof(PasswordTooShort), Description = $"Fjalëkalimi duhet të ketë të paktën {length} karaktere." };

    public override IdentityError PasswordMismatch() =>
        new() { Code = nameof(PasswordMismatch), Description = "Fjalëkalimi është i gabuar." };

    public override IdentityError DefaultError() =>
        new() { Code = nameof(DefaultError), Description = "Ndodhi një gabim i papritur." };
}
