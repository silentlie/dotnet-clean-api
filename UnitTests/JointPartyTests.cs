using Domain.Entities;
using Domain.Exceptions;

namespace UnitTests;

public class JointPartyTests
{
    [Fact]
    public void Constructor_rejects_null_members()
    {
        var members = new List<Person> { CreatePerson(), null! };

        var exception = Assert.Throws<NullJointPartyMemberException>(
            () => new JointParty(members));

        Assert.Equal(DomainErrorCodes.JointParty.NullMember, exception.Code);
        Assert.Equal("people", exception.ParameterName);
    }

    [Fact]
    public void Constructor_requires_at_least_two_members()
    {
        var exception = Assert.Throws<InsufficientJointPartyMembersException>(
            () => new JointParty([CreatePerson()]));

        Assert.Equal(DomainErrorCodes.JointParty.MinimumMembers, exception.Code);
    }

    [Fact]
    public void Constructor_rejects_duplicate_members()
    {
        var person = CreatePerson();

        var exception = Assert.Throws<DuplicateJointPartyMemberException>(
            () => new JointParty([person, person]));

        Assert.Equal(DomainErrorCodes.JointParty.DuplicateMember, exception.Code);
    }

    private static Person CreatePerson() =>
        new("Test", "Person", $"{Guid.NewGuid()}@example.com", "0400000000");
}
