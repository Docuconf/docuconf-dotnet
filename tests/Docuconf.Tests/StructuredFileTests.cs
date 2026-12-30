using System.Text;
using Docuconf.Runtime;

namespace Docuconf.Tests;

public sealed class StructuredFileTests
{
    // A stack overflow cannot be caught, so any of these reaching one ends the test process.
    [Theory]
    // GHSA-r5w3-c3gf-w53h: a sequence that holds itself, used as a mapping key, overflowed the stack while loading.
    [InlineData("? &a [*a]\n: 1\n")]
    [InlineData("? &a {k: *a}\n: 1\n")]
    // The same cycle in a value.
    [InlineData("a: &a [*a]\n")]
    public void Yaml_that_contains_itself_is_malformed(string yaml) => AssertMalformed(yaml);

    [Theory]
    [InlineData(80)] // beyond this library's limit
    [InlineData(5000)] // beyond YamlDotNet's
    public void Yaml_nested_too_deeply_is_malformed(int depth) =>
        AssertMalformed(new string('[', depth) + new string(']', depth));

    private static void AssertMalformed(string yaml)
    {
        Assert.False(StructuredFile.TryParse("yaml", Encoding.UTF8.GetBytes(yaml), out var node, out var error, out var detail));
        Assert.Null(node);
        Assert.Equal("is not valid YAML", error);
        Assert.NotNull(detail);
    }
}
