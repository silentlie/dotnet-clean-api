using System;
using System.Collections.Generic;
using Domain.Common;

namespace Domain.Entities
{
    public enum AccountStatus
    {
        Active = 0,
        Pending = 1,
        Frozen = 2,
        Closed = 3
    }

    public class Account : TimestampedEntity
    {
        private Account()
        {
        }

        // Domain ctor enforces required owner and product
        public Account(Party owner, AccountProduct product)
        {
            ArgumentNullException.ThrowIfNull(owner, nameof(owner));
            ArgumentNullException.ThrowIfNull(product, nameof(product));
            Owner = owner;
            OwnerId = owner.Id;
            Product = product;
            ProductCode = product.Code;
        }

        public Guid Id { get; private init; } = Guid.NewGuid();

        // Human-friendly account number (9 digits). Assigned when the account is persisted.
        public int Number { get; private init; }

        // Account lifecycle status.
        public AccountStatus Status { get; private set; } = AccountStatus.Active;

        // Polymorphic owner: references Party (User or Organization)
        public Guid OwnerId { get; private init; }
        public Party Owner { get; private init; } = null!;

        // Stored as minor units for the product currency.
        public long Balance { get; private set; }

        // Product reference (defines currency and product metadata)
        public string ProductCode { get; private init; } = null!;
        public AccountProduct Product { get; private init; } = null!;

        // Expose the currency via the product (convenience getter)
        public Currency Currency => Product.Currency;

        /// <summary>
        /// Determines whether another account uses the same currency.
        /// Account balances are always denominated in their product currency.
        /// </summary>
        public bool HasSameCurrencyAs(Account? other) =>
            other is not null && Currency.HasSameCodeAs(other.Currency);

        // CreatedAt/UpdatedAt inherited from TimestampedEntity

        // Transactions sent from this account.
        public ICollection<Transaction> OutgoingTransactions { get; private init; } = [];

        // Transactions received by this account.
        public ICollection<Transaction> IncomingTransactions { get; private init; } = [];
    }
}
