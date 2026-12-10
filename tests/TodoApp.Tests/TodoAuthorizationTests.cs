using TodoApp.Services;

namespace TodoApp.Tests;

public class TodoAuthorizationTests
{
    private readonly TodoAuthorization _auth = new();

    [Fact]
    public void Owner_CanModifyOwnRecord() =>
        Assert.True(_auth.CanModify("u1", "u1", isAdmin: false));

    [Fact]
    public void OtherUser_CannotModify() =>
        Assert.False(_auth.CanModify("u1", "u2", isAdmin: false));

    [Fact]
    public void Admin_CanModifyAnyRecord() =>
        Assert.True(_auth.CanModify("u1", "admin", isAdmin: true));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void RecordWithoutOwner_OnlyAdminCanModify(string? ownerId)
    {
        Assert.False(_auth.CanModify(ownerId, "u1", isAdmin: false));
        Assert.True(_auth.CanModify(ownerId, "admin", isAdmin: true));
    }

    [Fact]
    public void Anonymous_CannotModify()
    {
        Assert.False(_auth.CanModify("u1", null, isAdmin: false));
        Assert.False(_auth.CanModify(null, null, isAdmin: false));
    }
}
