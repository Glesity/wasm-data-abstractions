using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Glesity.Wasm.Data.Abstractions.Tests;

public sealed class AttributeTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void DataEntityAttribute_Throws_On_Empty_Or_Whitespace_TableName(string invalidName)
    {
        Assert.Throws<ArgumentException>(() => new DataEntityAttribute(invalidName));
    }

    [Fact]
    public void DataEntityAttribute_Throws_On_Null_TableName()
    {
        Assert.Throws<ArgumentNullException>(() => new DataEntityAttribute(null!));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void DataEntityAttribute_Throws_On_Empty_Or_Whitespace_Schema(string invalidSchema)
    {
        var attr = new DataEntityAttribute("users");
        Assert.Throws<ArgumentException>(() => attr.Schema = invalidSchema);
    }

    [Fact]
    public void DataEntityAttribute_Allows_Null_Or_Valid_Schema()
    {
        var attr = new DataEntityAttribute("users") { Schema = "public" };
        Assert.Equal("public", attr.Schema);

        attr.Schema = null;
        Assert.Null(attr.Schema);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void ColumnAttribute_Throws_On_Empty_Or_Whitespace_Name(string invalidName)
    {
        Assert.Throws<ArgumentException>(() => new ColumnAttribute(invalidName));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void ColumnAttribute_Throws_On_NonPositive_MaxLength(int invalidLength)
    {
        var attr = new ColumnAttribute("title");
        Assert.Throws<ArgumentOutOfRangeException>(() => attr.MaxLength = invalidLength);
    }

    [Fact]
    public void ColumnAttribute_Accepts_Positive_MaxLength()
    {
        var attr = new ColumnAttribute("title") { IsUnique = true, MaxLength = 255 };
        Assert.Equal("title", attr.Name);
        Assert.True(attr.IsUnique);
        Assert.Equal(255, attr.MaxLength);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void IndexAttribute_Throws_On_Empty_Or_Whitespace_Name(string invalidName)
    {
        Assert.Throws<ArgumentException>(() => new IndexAttribute(invalidName));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void FlattenAttribute_Throws_On_Empty_Or_Whitespace_Prefix(string invalidPrefix)
    {
        var attr = new FlattenAttribute();
        Assert.Throws<ArgumentException>(() => attr.Prefix = invalidPrefix);
    }

    [Fact]
    public void JsonColumnAttribute_Validates_JsonSerializerContext_Inheritance()
    {
        Assert.Throws<ArgumentNullException>(() => new JsonColumnAttribute(null!));
        Assert.Throws<ArgumentException>(() => new JsonColumnAttribute(typeof(string)));
        Assert.Throws<ArgumentException>(() => new JsonColumnAttribute(typeof(List<int>)));

        var valid = new JsonColumnAttribute(typeof(ValidTestJsonContext));
        Assert.Equal(typeof(ValidTestJsonContext), valid.SerializerContextType);
    }

    [Fact]
    public void ValueConverterAttribute_Validates_IValueConverter_Implementation()
    {
        Assert.Throws<ArgumentNullException>(() => new ValueConverterAttribute(null!));
        Assert.Throws<ArgumentException>(() => new ValueConverterAttribute(typeof(string)));
        Assert.Throws<ArgumentException>(() => new ValueConverterAttribute(typeof(NotAConverter)));

        var valid = new ValueConverterAttribute(typeof(SlugConverter));
        Assert.Equal(typeof(SlugConverter), valid.ConverterType);
    }

    [Theory]
    [InlineData(typeof(DataEntityAttribute))]
    [InlineData(typeof(PrimaryKeyAttribute))]
    [InlineData(typeof(ColumnAttribute))]
    [InlineData(typeof(IndexAttribute))]
    [InlineData(typeof(OrderByAttribute))]
    [InlineData(typeof(IgnoreAttribute))]
    [InlineData(typeof(FlattenAttribute))]
    [InlineData(typeof(JsonColumnAttribute))]
    [InlineData(typeof(ValueConverterAttribute))]
    [InlineData(typeof(DefaultValueConverterAttribute))]
    public void All_Attributes_Are_Not_Inherited(Type attributeType)
    {
        var usage = attributeType.GetCustomAttribute<AttributeUsageAttribute>();
        Assert.NotNull(usage);
        Assert.False(usage!.Inherited, $"{attributeType.Name} must specify Inherited = false.");
    }

    private sealed class ValidTestJsonContext : JsonSerializerContext
    {
        public ValidTestJsonContext() : base(new JsonSerializerOptions()) { }
        protected override JsonSerializerOptions? GeneratedSerializerOptions => Options;
        public override JsonTypeInfo? GetTypeInfo(Type type) => null;
    }

    private readonly struct NotAConverter;

    private readonly struct SlugConverter : IValueConverter<string, string>
    {
        public string ToProvider(string value) => value;
        public string FromProvider(string value) => value;
    }
}