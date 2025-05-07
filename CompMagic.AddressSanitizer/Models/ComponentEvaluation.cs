namespace CompMagic.AddressSanitizer.Models;

internal class ComponentEvaluation
{
    public ComponentEvaluation(EvaluationCallback evaluationExpression, int affirmativeScore)
    {
        EvaluationExpression = evaluationExpression;
        AffirmativeScore = affirmativeScore;
    }
    public EvaluationCallback EvaluationExpression { get; }
    public int AffirmativeScore { get; }
}