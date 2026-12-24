using System.Globalization;
using System.Reflection;
using Perfolizer.Mathematics.Common;

namespace Perfolizer.Tests.Mathematics.Common;

public class ConfidenceLevelTests
{
    public static TheoryData<string> PredefinedLevelNames()
    {
        var data = new TheoryData<string>();
        foreach (var field in typeof(ConfidenceLevel).GetFields(BindingFlags.Public | BindingFlags.Static))
            if (field.FieldType == typeof(ConfidenceLevel))
                data.Add(field.Name);
        return data;
    }

    [Theory]
    [MemberData(nameof(PredefinedLevelNames))]
    public void PredefinedLevelMatchesItsName(string name)
    {
        // L85 is 0.85, L999 is 0.999
        double expected = double.Parse("0." + name.Substring(1), CultureInfo.InvariantCulture);
        var level = (ConfidenceLevel)typeof(ConfidenceLevel).GetField(name)!.GetValue(null)!;
        Assert.Equal(expected, level.Value);
    }
}
