using System;
using Domain.Common;

namespace Domain.Entities
{
    public class Transaction : TimestampedEntity
    {
        public Guid Id { get; private init; } = Guid.NewGuid();

        public Guid FromAccountId { get; private init; }
        public Account FromAccount { get; private init; } = null!;

        public Guid ToAccountId { get; private init; }
        public Account ToAccount { get; private init; } = null!;

        // Stored as minor units for Currency.
        public long Amount { get; private init; }

        // Currency for this transaction (ISO 4217 code)
        public string CurrencyCode { get; private init; } = null!;
        public Currency Currency { get; private init; } = null!;

        // CreatedAt/UpdatedAt inherited from TimestampedEntity
        public string? Description { get; private init; }

        // Required by serializers and object materializers.
        protected Transaction()
        {
            FromAccount = null!;
            ToAccount = null!;
            Currency = null!;
            CurrencyCode = string.Empty;
        }

        /// <summary>
        /// Create a new transaction between accounts that use the same currency.
        /// The amount is expressed in the accounts' currency minor units.
        /// </summary>
        public Transaction(
            Account fromAccount,
            Account toAccount,
            long amountInMinorUnits,
            string? description = null)
        {
            ArgumentNullException.ThrowIfNull(fromAccount, nameof(fromAccount));
            ArgumentNullException.ThrowIfNull(toAccount, nameof(toAccount));

            if (amountInMinorUnits <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(amountInMinorUnits),
                    "Transaction amount must be greater than zero.");
            }

            if (fromAccount.Id == toAccount.Id)
            {
                throw new ArgumentException("Source and destination accounts must be different.", nameof(toAccount));
            }

            if (fromAccount.Status != AccountStatus.Active)
            {
                throw new InvalidOperationException("The source account must be active.");
            }

            if (toAccount.Status != AccountStatus.Active)
            {
                throw new InvalidOperationException("The destination account must be active.");
            }

            if (!fromAccount.HasSameCurrencyAs(toAccount))
            {
                throw new InvalidOperationException("Source and destination accounts must use the same currency.");
            }

            if (fromAccount.Balance < amountInMinorUnits)
            {
                throw new InvalidOperationException("The source account has insufficient funds.");
            }

            FromAccount = fromAccount;
            ToAccount = toAccount;
            FromAccountId = fromAccount.Id;
            ToAccountId = toAccount.Id;
            Amount = amountInMinorUnits;
            Currency = fromAccount.Currency;
            CurrencyCode = fromAccount.Currency.Code;
            Description = description;
        }
    }
}
