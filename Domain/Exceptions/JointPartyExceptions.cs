namespace Domain.Exceptions;

public sealed class NullJointPartyMemberException(string parameterName)
    : DomainValidationException(
        DomainErrorCodes.JointParty.NullMember,
        "Members cannot contain null values.",
        parameterName);

public sealed class InsufficientJointPartyMembersException(string parameterName)
    : DomainValidationException(
        DomainErrorCodes.JointParty.MinimumMembers,
        "A joint party must contain at least two people.",
        parameterName);

public sealed class DuplicateJointPartyMemberException(string parameterName)
    : DomainValidationException(
        DomainErrorCodes.JointParty.DuplicateMember,
        "A joint party cannot contain duplicate people.",
        parameterName);
