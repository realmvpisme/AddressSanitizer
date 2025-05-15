using System.Linq.Expressions;
using CompMagic.AddressSanitizer.Interfaces;

namespace CompMagic.AddressSanitizer.Models;

public class TargetMatchScenario : ITargetMatchScenario
{
    public required string TargetProperty { get; set; }
    
    public int ScenarioNumber { get; set; }
    public object MatchCallbackExpression { get; set; }

    public object TargetValueParserCallback { get; set; }


}