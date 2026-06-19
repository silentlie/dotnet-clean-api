using System;
using System.Collections.Generic;
using Domain.Common;

namespace Domain.Entities
{

    public abstract class Party : TimestampedEntity
    {
        // Immutable identity properties. Provide safe defaults for new aggregate instances.
        public Guid Id { get; private init; } = Guid.NewGuid();

        // Display name is computed by derived types (Person, Organization, JointParty).
        // Runtime convenience for UI; not used for searching/indexing.
        public abstract string Name { get; }

        // CreatedAt/UpdatedAt are provided by TimestampedEntity

        // Accounts owned by this party (User or Organization)
        public ICollection<Account> Accounts { get; private init; } = [];

        protected Party()
        {
        }

        // Domain constructor for derived types. No Name here; derived classes compute Name from their fields.
    }
}
