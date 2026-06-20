namespace Domain.Exceptions;

public static class DomainErrorCodes
{
    public static class Account
    {
        public const string ProductUnavailable = "account.product_unavailable";
        public const string BalanceNotZero = "account.balance_not_zero";
        public const string InsufficientFunds = "account.insufficient_funds";
        public const string AmountNotPositive = "account.amount_not_positive";
        public const string NotActive = "account.not_active";
        public const string Closed = "account.closed";
        public const string BalanceLimitExceeded = "account.balance_limit_exceeded";
    }

    public static class AccountProduct
    {
        public const string InvalidAvailabilityWindow = "account_product.invalid_availability_window";
    }

    public static class Transaction
    {
        public const string AmountNotPositive = "transaction.amount_not_positive";
        public const string SameAccount = "transaction.same_account";
        public const string CurrencyMismatch = "transaction.currency_mismatch";
    }

    public static class Currency
    {
        public const string InvalidCode = "currency.invalid_code";
    }

    public static class JointParty
    {
        public const string NullMember = "joint_party.null_member";
        public const string MinimumMembers = "joint_party.minimum_members";
        public const string DuplicateMember = "joint_party.duplicate_member";
    }
}
