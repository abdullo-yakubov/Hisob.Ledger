namespace Hisob.Ledger;

/// <summary>Owner of the books: a shop in Hisob, a learning center in Dars.</summary>
public readonly record struct TenantId(Guid Value);

/// <summary>Account in the chart of accounts (cash, wallet, customer debt, revenue...).</summary>
public readonly record struct AccountId(Guid Value);

/// <summary>Journal entry: one business event made of two or more postings.</summary>
public readonly record struct EntryId(Guid Value);
