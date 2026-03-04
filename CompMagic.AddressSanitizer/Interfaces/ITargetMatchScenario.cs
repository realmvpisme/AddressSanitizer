namespace CompMagic.AddressSanitizer.Interfaces;

public interface ITargetMatchScenario
{
    string TargetProperty { get; set; }
    int ScenarioNumber { get; set; }
    object MatchCallbackExpression { get; set; }
    object TargetValueParserCallback { get; set; }
}