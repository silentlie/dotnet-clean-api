using System;
using System.Collections.Generic;
using Domain.Common;
using Domain.Exceptions;

namespace Domain.Entities
{
    public enum ProductStatus
    {
        Active = 0,
        Deprecated = 1,
        Disabled = 2,
        Pending = 3
    }

    public class AccountProduct : TimestampedEntity
    {
        // Business code identifier for the product (PK)
        public string Code { get; private init; } = null!;

        public string Name { get; private set; } = null!;
        public string? Description { get; private set; }

        // Currency for the product (ISO 4217 code)
        public string CurrencyCode { get; private init; } = null!;
        public Currency Currency { get; private init; } = null!;

        // Optional availability window
        public DateTime? From { get; private set; }
        public DateTime? To { get; private set; }

        // Lifecycle status for the product.
        public ProductStatus Status { get; private set; } = ProductStatus.Active;
        // CreatedAt/UpdatedAt inherited from TimestampedEntity

        // Accounts that reference this product
        public ICollection<Account> Accounts { get; private init; } = [];

        private AccountProduct()
        {
        }

        public AccountProduct(string code, string name, Currency currency)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(code);
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentNullException.ThrowIfNull(currency);

            Code = code.Trim();
            Name = name.Trim();
            Currency = currency;
            CurrencyCode = currency.Code;
        }

        public void UpdateDetails(string name, string? description = null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);

            Name = name.Trim();
            Description = description?.Trim();
            Touch();
        }

        public void SetAvailability(DateTime? from, DateTime? to)
        {
            if (from.HasValue && to.HasValue && from.Value > to.Value)
            {
                throw new InvalidProductAvailabilityWindowException(nameof(from));
            }

            From = from;
            To = to;
            Touch();
        }

        public bool IsAvailableAt(DateTime instant) =>
            Status == ProductStatus.Active &&
            (!From.HasValue || From.Value <= instant) &&
            (!To.HasValue || To.Value >= instant);

        public void Activate() => ChangeStatus(ProductStatus.Active);

        public void MarkPending() => ChangeStatus(ProductStatus.Pending);

        public void Deprecate() => ChangeStatus(ProductStatus.Deprecated);

        public void Disable() => ChangeStatus(ProductStatus.Disabled);

        private void ChangeStatus(ProductStatus status)
        {
            if (Status == status)
            {
                return;
            }

            Status = status;
            Touch();
        }
    }
}
