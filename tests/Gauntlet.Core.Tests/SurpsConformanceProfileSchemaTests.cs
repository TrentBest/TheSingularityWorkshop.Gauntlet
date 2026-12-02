using System.Text.Json.Nodes;
using Xunit;

namespace TheSingularityWorkshop.Gauntlet.Tests;

public sealed class SurpsConformanceProfileSchemaTests
{
    private const string ProfilePath = "Fixtures/surps-core-spying.profile.json";
    private const string SchemaPath = "Fixtures/surps-conformance-profile-v1.schema.json";

    [Fact]
    public void Published_schema_is_closed_and_describes_every_fixture_root_member()
    {
        var schema = Load(SchemaPath);
        var profile = Load(ProfilePath);

        Assert.Equal("https://json-schema.org/draft/2020-12/schema",
            schema["$schema"]!.GetValue<string>());
        Assert.Equal("object", schema["type"]!.GetValue<string>());
        Assert.False(schema["additionalProperties"]!.GetValue<bool>());

        var required = schema["required"]!.AsArray()
            .Select(node => node!.GetValue<string>())
            .Order(StringComparer.Ordinal)
            .ToArray();
        var properties = schema["properties"]!.AsObject().Select(pair => pair.Key)
            .Order(StringComparer.Ordinal)
            .ToArray();
        var fixtureMembers = profile.AsObject().Select(pair => pair.Key)
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(required, properties);
        Assert.Equal(required, fixtureMembers);
        Assert.Equal(1, schema["properties"]!["schemaVersion"]!["const"]!.GetValue<int>());
        Assert.Equal("fixture", schema["properties"]!["status"]!["const"]!.GetValue<string>());
    }

    [Fact]
    public void Schema_keeps_selection_and_execution_boundaries_explicit_and_fail_closed()
    {
        var schema = Load(SchemaPath);
        var properties = schema["properties"]!;

        var selection = properties["selection"]!;
        Assert.False(selection["additionalProperties"]!.GetValue<bool>());
        Assert.True(selection["properties"]!["optIn"]!["const"]!.GetValue<bool>());
        Assert.Equal("explicit-selection-no-implicit-override",
            selection["properties"]!["lodPolicy"]!["const"]!.GetValue<string>());

        var rulebook = selection["properties"]!["rulebooks"]!["items"]!;
        Assert.False(rulebook["additionalProperties"]!.GetValue<bool>());
        Assert.Contains("id", rulebook["required"]!.AsArray().Select(x => x!.GetValue<string>()));
        Assert.Contains("version", rulebook["required"]!.AsArray().Select(x => x!.GetValue<string>()));
        Assert.Contains("lod", rulebook["required"]!.AsArray().Select(x => x!.GetValue<string>()));
        Assert.Contains("scope", rulebook["required"]!.AsArray().Select(x => x!.GetValue<string>()));

        Assert.Equal("not-implemented",
            properties["scenario"]!["properties"]!["digitalExecution"]!["const"]!.GetValue<string>());

        var limits = properties["limits"]!["properties"]!;
        Assert.False(limits["candidateCodeExecution"]!["const"]!.GetValue<bool>());
        Assert.False(limits["networkEgress"]!["const"]!.GetValue<bool>());
        Assert.False(limits["hostIsolationClaim"]!["const"]!.GetValue<bool>());
    }

    [Fact]
    public void Schema_probe_limit_covers_the_fixture_inventory_without_exceeding_contract_maximum()
    {
        var schema = Load(SchemaPath);
        var profile = Load(ProfilePath);
        var probeSchema = schema["properties"]!["probes"]!;
        var limitsSchema = schema["properties"]!["limits"]!["properties"]!["maxProbeCount"]!;
        var probeCount = profile["probes"]!.AsArray().Count;
        var declaredMaximum = probeSchema["maxItems"]!.GetValue<int>();
        var fixtureLimit = profile["limits"]!["maxProbeCount"]!.GetValue<int>();
        var contractMaximum = limitsSchema["maximum"]!.GetValue<int>();

        Assert.InRange(probeCount, probeSchema["minItems"]!.GetValue<int>(), declaredMaximum);
        Assert.InRange(fixtureLimit, probeCount, contractMaximum);
        Assert.False(probeSchema["items"]!["additionalProperties"]!.GetValue<bool>());
    }

    private static JsonObject Load(string relativePath)
    {
        var path = Path.Combine(AppContext.BaseDirectory, relativePath);
        return JsonNode.Parse(File.ReadAllText(path))!.AsObject();
    }
}
