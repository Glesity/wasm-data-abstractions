using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Glesity.Wasm.Data.Abstractions.Tests;

public sealed class ContractTests
{
    private readonly struct GuidToStringConverter : IValueConverter<Guid, string>
    {
        public string ToProvider(Guid value) => value.ToString("N");
        public Guid FromProvider(string value) => Guid.ParseExact(value, "N");
    }

    private sealed class DummyJsonContext : JsonSerializerContext
    {
        public DummyJsonContext() : base(null) { }
        protected override JsonSerializerOptions? GeneratedSerializerOptions => null;
        public override JsonTypeInfo? GetTypeInfo(Type type) => null;
    }

    [Fact]
    public void ValueConverter_Struct_Converts_RoundTrip()
    {
        var converter = default(GuidToStringConverter);
        var id = Guid.NewGuid();

        string raw = converter.ToProvider(id);
        Guid restored = converter.FromProvider(raw);

        Assert.Equal(32, raw.Length);
        Assert.Equal(id, restored);
    }

    [Fact]
    public void ValueConverterAttribute_Supports_Assembly_Class_Struct_Property_And_AllowMultiple()
    {
        var usage = typeof(ValueConverterAttribute).GetCustomAttribute<AttributeUsageAttribute>();

        Assert.NotNull(usage);
        Assert.True(usage.AllowMultiple);
        Assert.True(usage.ValidOn.HasFlag(AttributeTargets.Assembly));
        Assert.True(usage.ValidOn.HasFlag(AttributeTargets.Class));
        Assert.True(usage.ValidOn.HasFlag(AttributeTargets.Struct));
        Assert.True(usage.ValidOn.HasFlag(AttributeTargets.Property));

        var attr = new ValueConverterAttribute(typeof(GuidToStringConverter));
        Assert.Equal(typeof(GuidToStringConverter), attr.ConverterType);
    }

    [Fact]
    public void NewAttributes_Have_Expected_Targets_And_Defaults()
    {
        var orderByUsage = typeof(OrderByAttribute).GetCustomAttribute<AttributeUsageAttribute>();
        Assert.NotNull(orderByUsage);
        Assert.True(orderByUsage.ValidOn.HasFlag(AttributeTargets.Property));
        Assert.True(new OrderByAttribute().Descending);

        var flattenUsage = typeof(FlattenAttribute).GetCustomAttribute<AttributeUsageAttribute>();
        Assert.NotNull(flattenUsage);
        Assert.True(flattenUsage.ValidOn.HasFlag(AttributeTargets.Property));
        var flatten = new FlattenAttribute { Prefix = "pos" };
        Assert.Equal("pos", flatten.Prefix);

        var jsonUsage = typeof(JsonColumnAttribute).GetCustomAttribute<AttributeUsageAttribute>();
        Assert.NotNull(jsonUsage);
        Assert.True(jsonUsage.ValidOn.HasFlag(AttributeTargets.Property));
        var jsonAttr = new JsonColumnAttribute(typeof(DummyJsonContext));
        Assert.Equal(typeof(DummyJsonContext), jsonAttr.JsonSerializerContextType);
    }
}