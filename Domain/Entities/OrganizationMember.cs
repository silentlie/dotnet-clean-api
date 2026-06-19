using System;
using Domain.Common;

namespace Domain.Entities
{
    public class OrganizationMember : TimestampedEntity
    {
        // Backing properties are assigned via constructor in domain code.
        public Guid OrganizationId { get; private init; }
        public Organization Organization { get; private init; } = null!;

        public Guid PersonId { get; private init; }
        public Person Person { get; private init; } = null!;

        public string Role { get; private init; } = "Member";
        public DateTime JoinedAt { get; private set; } = DateTime.UtcNow;

        // CreatedAt/UpdatedAt inherited from TimestampedEntity

        private OrganizationMember()
        {
        }

        public OrganizationMember(Organization organization, Person person, string role = "Member")
        {
            ArgumentNullException.ThrowIfNull(organization);
            Organization = organization;
            OrganizationId = organization.Id;

            ArgumentNullException.ThrowIfNull(person);
            Person = person;
            PersonId = person.Id;

            Role = role;
        }
    }
}
