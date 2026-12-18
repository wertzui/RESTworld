using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Buffers.Binary;

namespace RESTworld.EntityFrameworkCore;

/// <summary>
/// Adapts the model for PostgreSQL. Add it with <c>configurationBuilder.Conventions.Add(_ => new NpgsqlConventions())</c>
/// (<see cref="DbContextBase"/> does this automatically when the Npgsql provider is used).
/// <list type="bullet">
/// <item>Row versions (<c>[Timestamp] byte[]</c>) are mapped onto the <c>xmin</c> system column via a value converter, so entities can keep their <c>byte[]</c> property.</item>
/// <item><see cref="DateTimeOffset"/> values are converted to UTC, because PostgreSQL (<c>timestamptz</c>) only accepts an offset of 0.</item>
/// <item>Optionally (enabled by default), the case and accent insensitive ICU collation <see cref="CaseInsensitiveCollation"/> is added to the model. <see cref="DbContextBase"/> applies it to all <see cref="string"/> properties, so comparisons and unique indexes are case insensitive as they are on SQL Server. This keeps OData <c>$filter</c>s working the same. Needs PostgreSQL 18 or later, because older versions cannot use <c>LIKE</c> with it.</item>
/// </list>
/// </summary>
public class NpgsqlConventions : IModelFinalizingConvention
{
    /// <summary>
    /// The name of the non-deterministic ICU collation which ignores case and accents (level 1).
    /// </summary>
    public const string CaseInsensitiveCollation = "restworld_ci_ai";

    private readonly bool _caseInsensitiveStrings;

    /// <summary>
    /// Initializes a new instance of the <see cref="NpgsqlConventions"/> class.
    /// </summary>
    /// <param name="caseInsensitiveStrings">If <c>true</c>, the <see cref="CaseInsensitiveCollation"/> is added to the model.</param>
    public NpgsqlConventions(bool caseInsensitiveStrings = true)
    {
        _caseInsensitiveStrings = caseInsensitiveStrings;
    }

    private static readonly ValueConverter<byte[], uint> _xminConverter = new(
        timestamp => TimestampToXmin(timestamp),
        xmin => XminToTimestamp(xmin));

    private static readonly ValueConverter<DateTimeOffset, DateTimeOffset> _utcConverter = new(
        value => value.ToUniversalTime(),
        value => value);

    /// <inheritdoc/>
    public void ProcessModelFinalizing(IConventionModelBuilder modelBuilder, IConventionContext<IConventionModelBuilder> context)
    {
        foreach (var entityType in modelBuilder.Metadata.GetEntityTypes())
        {
            foreach (var property in entityType.GetDeclaredProperties())
            {
                if (property.GetValueConverter() is not null)
                    continue;

                if (property.ClrType == typeof(byte[]) && property.IsConcurrencyToken && property.ValueGenerated == ValueGenerated.OnAddOrUpdate)
                {
                    property.Builder.HasColumnName("xmin")?
                        .HasColumnType("xid")?
                        .HasConversion(_xminConverter);
                }
                else if (property.ClrType == typeof(DateTimeOffset) || property.ClrType == typeof(DateTimeOffset?))
                {
                    property.Builder.HasConversion(_utcConverter);
                }
            }
        }

        if (_caseInsensitiveStrings)
            ((IMutableModel)modelBuilder.Metadata).GetOrAddCollation(null, CaseInsensitiveCollation, "und-u-ks-level1", "und-u-ks-level1", "icu", false);
    }

    internal static uint TimestampToXmin(byte[] timestamp)
        // A value which does not originate from PostgreSQL can never match a row, so the update is rejected as a concurrency conflict.
        => timestamp.Length == sizeof(uint) ? BinaryPrimitives.ReadUInt32BigEndian(timestamp) : 0;

    internal static byte[] XminToTimestamp(uint xmin)
    {
        var timestamp = new byte[sizeof(uint)];
        BinaryPrimitives.WriteUInt32BigEndian(timestamp, xmin);
        return timestamp;
    }
}
