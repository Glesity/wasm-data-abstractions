using System.Reflection;

namespace Glesity.Wasm.Data.Abstractions.Tests;

public sealed class AttributeTests
{
    [Fact]
    public void DataEntityAttribute_SetsNameAndSchema()
    {
        var attr = new DataEntityAttribute("player_accounts") { Schema = "game" };

        Assert.Equal("player_accounts", attr.Name);
        Assert.Equal("game", attr.Schema);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void DataEntityAttribute_ThrowsOnInvalidName(string invalidName)
    {
        Assert.Throws<ArgumentException>(() => new DataEntityAttribute(invalidName));
    }

    [Fact]
    public void ColumnAttribute_SetsProperties()
    {
        var attr = new ColumnAttribute("player_name")
        {
            IsUnique = true,
            MaxLength = 64
        };

        Assert.Equal("player_name", attr.Name);
        Assert.True(attr.IsUnique);
        Assert.Equal(64, attr.MaxLength);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void ColumnAttribute_ThrowsOnInvalidName(string invalidName)
    {
        Assert.Throws<ArgumentException>(() => new ColumnAttribute(invalidName));
    }

    [Fact]
    public void PrimaryKeyAttribute_DefaultsToNonAutoIncrement()
    {
        var attr = new PrimaryKeyAttribute();
        Assert.False(attr.AutoIncrement);

        attr.AutoIncrement = true;
        Assert.True(attr.AutoIncrement);
    }

    [Fact]
    public void IndexAttribute_SupportsMultipleIndicesOnSameProperty()
    {
        var prop = typeof(SampleEntity).GetProperty(nameof(SampleEntity.Username))!;
        var indices = prop.GetCustomAttributes<IndexAttribute>().ToArray();

        Assert.Equal(2, indices.Length);
        Assert.Contains(indices, i => i.Name == "idx_username" && i.IsUnique);
        Assert.Contains(indices, i => i.Name == "idx_username_lookup" && !i.IsUnique);
    }

    [Fact]
    public void IgnoreAttribute_MarksTransientProperty()
    {
        var prop = typeof(SampleEntity).GetProperty(nameof(SampleEntity.TransientCache))!;
        Assert.NotNull(prop.GetCustomAttribute<IgnoreAttribute>());
    }

    [DataEntity("sample_entities", Schema = "public")]
    private sealed record SampleEntity(
        [property: PrimaryKey(AutoIncrement = false)] Guid Id,
        [property: Column("user_name", IsUnique = true, MaxLength = 32)]
        [property: Index("idx_username", IsUnique = true)]
        [property: Index("idx_username_lookup")]
        string Username,
        [property: Ignore] string? TransientCache
    );
}