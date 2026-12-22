namespace Hisob.Ledger.Tests;

/// <summary>Real, passing tests: the core stays free of infrastructure.</summary>
public sealed class ArchitectureTests
{
    [Fact]
    public void Core_has_no_infrastructure_dependencies()
    {
        var references = typeof(ILedger).Assembly
            .GetReferencedAssemblies()
            .Select(a => a.Name ?? string.Empty)
            .ToList();

        Assert.DoesNotContain(references, n => n.StartsWith("Npgsql", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(references, n => n.StartsWith("Microsoft.EntityFrameworkCore", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Money_uses_decimal()
    {
        var amount = typeof(Money).GetProperty(nameof(Money.Amount));

        Assert.NotNull(amount);
        Assert.Equal(typeof(decimal), amount.PropertyType);
    }
}
