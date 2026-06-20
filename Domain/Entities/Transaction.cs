using System;
using Domain.Common;
using Domain.ValueObjects;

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

        /// <summary>
        /// Computed Money value built from Amount and Currency. This property does
        /// not store a Money instance; it constructs one on get. The init accessor
        /// allows initializing the Transaction from a Money value which will set
        /// the Amount, Currency and CurrencyCode fields appropriately.
        /// </summary>
        public Money Money
        {
            get => new(Amount, Currency);
        }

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
        /// Create a new Transaction using Account objects and a Money value.
        /// </summary>
        public Transaction(Account fromAccount, Account toAccount, Money money, string? description = null)
        {
            ArgumentNullException.ThrowIfNull(fromAccount, nameof(fromAccount));
            ArgumentNullException.ThrowIfNull(toAccount, nameof(toAccount));
            ArgumentNullException.ThrowIfNull(money.Currency, nameof(money.Currency));

            if (money.Amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(money), "Transaction amount must be greater than zero.");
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

            if (!HasCurrency(fromAccount, money.Currency))
            {
                throw new InvalidOperationException("Transaction currency must match the source account currency.");
            }

            if (!HasCurrency(toAccount, money.Currency))
            {
                throw new InvalidOperationException("Transaction currency must match the destination account currency.");
            }

            if (fromAccount.Balance < money.Amount)
            {
                throw new InvalidOperationException("The source account has insufficient funds.");
            }

            FromAccount = fromAccount;
            ToAccount = toAccount;
            FromAccountId = fromAccount.Id;
            ToAccountId = toAccount.Id;
            Amount = money.Amount;
            Currency = money.Currency;
            CurrencyCode = money.Currency.Code;
            Description = description;
        }

        private static bool HasCurrency(Account account, Currency currency) =>
            string.Equals(account.Currency.Code, currency.Code, StringComparison.OrdinalIgnoreCase);
    }
}
