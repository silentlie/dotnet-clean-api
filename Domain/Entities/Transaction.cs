using System;
using Domain.Common;
using Domain.Exceptions;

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
                throw new InvalidTransactionAmountException(nameof(amountInMinorUnits));
            }

            if (fromAccount.Id == toAccount.Id)
            {
                throw new SameAccountTransferException(nameof(toAccount));
            }

            if (fromAccount.Status != AccountStatus.Active)
            {
                throw new AccountNotActiveException("source");
            }

            if (toAccount.Status != AccountStatus.Active)
            {
                throw new AccountNotActiveException("destination");
            }

            if (!fromAccount.HasSameCurrencyAs(toAccount))
            {
                throw new TransactionCurrencyMismatchException();
            }

            if (fromAccount.Balance < amountInMinorUnits)
            {
                throw new InsufficientFundsException("source");
            }

            // Validate both mutations before changing either account so an overflow
            // or domain rule cannot leave an in-memory half-transfer.
            fromAccount.EnsureCanDebit(amountInMinorUnits);
            toAccount.EnsureCanCredit(amountInMinorUnits);

            FromAccount = fromAccount;
            ToAccount = toAccount;
            FromAccountId = fromAccount.Id;
            ToAccountId = toAccount.Id;
            Amount = amountInMinorUnits;
            Currency = fromAccount.Currency;
            CurrencyCode = fromAccount.Currency.Code;
            Description = description;

            fromAccount.Debit(amountInMinorUnits);
            toAccount.Credit(amountInMinorUnits);
            fromAccount.AddOutgoingTransaction(this);
            toAccount.AddIncomingTransaction(this);
        }
    }
}
