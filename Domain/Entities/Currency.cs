using System;
using System.Linq;

namespace Domain.Entities
{
    public class Currency
    {
        // ISO 4217 code, e.g. USD, EUR.
        public string Code { get; private init; } = null!;
        public string Name { get; private init; } = null!;
        public string? Symbol { get; private init; }
        public byte DecimalPlaces { get; private init; } = 2;

        private Currency() { }

        public Currency(string code, string name, string? symbol = null, byte decimalPlaces = 2)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(code);
            ArgumentNullException.ThrowIfNull(name);

            var normalizedCode = code.Trim().ToUpperInvariant();
            if (normalizedCode.Length != 3 || normalizedCode.Any(character => character is < 'A' or > 'Z'))
            {
                throw new ArgumentException("Currency code must contain exactly three letters.", nameof(code));
            }

            Code = normalizedCode;
            Name = name;
            Symbol = symbol;
            DecimalPlaces = decimalPlaces;
        }

        /// <summary>
        /// Determines whether another currency has the same ISO 4217 code.
        /// Descriptive metadata such as name and symbol does not affect currency identity.
        /// </summary>
        public bool HasSameCodeAs(Currency? other) =>
            other is not null && string.Equals(Code, other.Code, StringComparison.OrdinalIgnoreCase);
    }
}
