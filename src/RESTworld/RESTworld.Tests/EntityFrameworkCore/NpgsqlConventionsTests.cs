using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RESTworld.EntityFrameworkCore;
using RESTworld.EntityFrameworkCore.Models;
using System;

namespace RESTworld.Tests;

[TestClass]
public class NpgsqlConventionsTests
{
    [TestMethod]
    public void Timestamp_is_mapped_onto_xmin_with_a_converter_for_Npgsql()
    {
        // Arrange
        using var context = CreateNpgsqlContext();

        // Act
        var property = context.Model.FindEntityType(typeof(NpgsqlTestModel))!.FindProperty(nameof(NpgsqlTestModel.Timestamp))!;

        // Assert
        Assert.AreEqual(typeof(byte[]), property.ClrType);
        Assert.AreEqual("xmin", property.GetColumnName());
        Assert.AreEqual("xid", property.GetColumnType());
        Assert.IsTrue(property.IsConcurrencyToken);
        Assert.AreEqual(typeof(uint), property.GetValueConverter()!.ProviderClrType);
    }

    [TestMethod]
    public void Timestamp_is_not_created_as_a_column_for_Npgsql()
    {
        // Arrange
        using var context = CreateNpgsqlContext();

        // Act
        var script = context.Database.GenerateCreateScript();

        // Assert
        Assert.DoesNotContain("xmin", script);
    }

    [TestMethod]
    public void DateTimeOffset_is_converted_to_UTC_for_Npgsql()
    {
        // Arrange
        using var context = CreateNpgsqlContext();
        var converter = context.Model.FindEntityType(typeof(NpgsqlTestModel))!.FindProperty(nameof(NpgsqlTestModel.CreatedAt))!.GetValueConverter()!;
        var value = new DateTimeOffset(2026, 1, 2, 3, 4, 5, TimeSpan.FromHours(2));

        // Act
        var result = (DateTimeOffset)converter.ConvertToProvider(value)!;

        // Assert
        Assert.AreEqual(TimeSpan.Zero, result.Offset);
        Assert.AreEqual(value, result);
    }

    [TestMethod]
    public void Strings_get_the_case_insensitive_collation_for_Npgsql()
    {
        // Arrange
        using var context = CreateNpgsqlContext();

        // Act
        var property = context.GetService<IDesignTimeModel>().Model.FindEntityType(typeof(NpgsqlTestModel))!.FindProperty(nameof(NpgsqlTestModel.Foo))!;
        var script = context.Database.GenerateCreateScript();

        // Assert
        Assert.AreEqual(NpgsqlConventions.CaseInsensitiveCollation, property.GetCollation());
        Assert.Contains($"CREATE COLLATION {NpgsqlConventions.CaseInsensitiveCollation} (LOCALE = 'und-u-ks-level1'", script);
        Assert.Contains("DETERMINISTIC = False", script);
        Assert.Contains($"\"Foo\" text COLLATE {NpgsqlConventions.CaseInsensitiveCollation}", script);
    }

    [TestMethod]
    public void Strings_keep_the_default_collation_when_disabled_for_Npgsql()
    {
        // Arrange
        using var context = new NpgsqlCaseSensitiveTestDatabase(new DbContextOptionsBuilder<NpgsqlCaseSensitiveTestDatabase>().UseNpgsql("Host=localhost").Options);

        // Act
        var property = context.GetService<IDesignTimeModel>().Model.FindEntityType(typeof(NpgsqlTestModel))!.FindProperty(nameof(NpgsqlTestModel.Foo))!;
        var script = context.Database.GenerateCreateScript();

        // Assert
        Assert.IsNull(property.GetCollation());
        Assert.DoesNotContain("COLLATION", script);
    }
    [TestMethod]
    public void Timestamp_is_unchanged_for_SqlServer()
    {
        // Arrange
        using var context = new NpgsqlTestDatabase(new DbContextOptionsBuilder<NpgsqlTestDatabase>().UseSqlServer("Server=localhost").Options);

        // Act
        var property = context.Model.FindEntityType(typeof(NpgsqlTestModel))!.FindProperty(nameof(NpgsqlTestModel.Timestamp))!;

        // Assert
        Assert.AreEqual("Timestamp", property.GetColumnName());
        Assert.IsNull(property.GetValueConverter());
    }

    [TestMethod]
    [DataRow(new byte[] { 0, 0, 0, 0 }, 0u)]
    [DataRow(new byte[] { 0, 0, 1, 0 }, 256u)]
    [DataRow(new byte[] { 255, 255, 255, 255 }, uint.MaxValue)]
    public void Xmin_conversion_roundtrips(byte[] timestamp, uint xmin)
    {
        // Arrange
        var converter = GetTimestampConverter();

        // Act
        var convertedToProvider = converter.ConvertToProvider(timestamp);
        var convertedFromProvider = (byte[])converter.ConvertFromProvider(xmin)!;

        // Assert
        Assert.AreEqual(xmin, convertedToProvider);
        CollectionAssert.AreEqual(timestamp, convertedFromProvider);
    }

    [TestMethod]
    public void A_timestamp_which_does_not_originate_from_Postgres_never_matches()
    {
        // Arrange
        var converter = GetTimestampConverter();
        var sqlServerTimestamp = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 };

        // Act
        var result = converter.ConvertToProvider(sqlServerTimestamp);

        // Assert
        Assert.AreEqual(0u, result);
    }

    [TestMethod]
    public void Migration_timeout_is_infinite_for_Npgsql()
    {
        // Arrange
        using var context = CreateNpgsqlContext();

        // Act
        var timeout = context.Database.GetMigrationCommandTimeout();

        // Assert
        // Npgsql cannot handle int.MaxValue seconds, but treats 0 as infinite.
        Assert.AreEqual(0, timeout);
    }

    [TestMethod]
    public void Migration_timeout_is_unchanged_for_SqlServer()
    {
        // Arrange
        using var context = new NpgsqlTestDatabase(new DbContextOptionsBuilder<NpgsqlTestDatabase>().UseSqlServer("Server=localhost").Options);

        // Act
        var timeout = context.Database.GetMigrationCommandTimeout();

        // Assert
        Assert.AreEqual(int.MaxValue, timeout);
    }

    private static Microsoft.EntityFrameworkCore.Storage.ValueConversion.ValueConverter GetTimestampConverter()
    {
        using var context = CreateNpgsqlContext();
        return context.Model.FindEntityType(typeof(NpgsqlTestModel))!.FindProperty(nameof(NpgsqlTestModel.Timestamp))!.GetValueConverter()!;
    }
    private static NpgsqlTestDatabase CreateNpgsqlContext()
        => new(new DbContextOptionsBuilder<NpgsqlTestDatabase>().UseNpgsql("Host=localhost").Options);
}

public class NpgsqlTestModel : ChangeTrackingEntityBase
{
    public string? Foo { get; set; }
}

public class NpgsqlTestDatabase : DbContextBase
{
    public NpgsqlTestDatabase(DbContextOptions<NpgsqlTestDatabase> options) : base(options)
    {
    }

    public DbSet<NpgsqlTestModel> TestModels { get; set; } = default!;
}

public class NpgsqlCaseSensitiveTestDatabase : DbContextBase
{
    public NpgsqlCaseSensitiveTestDatabase(DbContextOptions<NpgsqlCaseSensitiveTestDatabase> options) : base(options)
    {
    }

    public DbSet<NpgsqlTestModel> TestModels { get; set; } = default!;

    protected override bool CaseInsensitiveStringsOnNpgsql => false;
}
