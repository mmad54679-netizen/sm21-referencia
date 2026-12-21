public class cPlayerDecisions
{
	public eDecisionSet decisionSet;

	private const float DEFAULT_TIME = -1f;

	public int bestDecisionIndex;

	public static readonly int TOTAL_ON_BALL_DECISIONS;

	public static readonly int TOTAL_ATTACKING_DECISIONS;

	public static readonly int TOTAL_DEFENSIVE_DECISIONS;

	public bool resultsGenerated;

	public cDecisionResult[] results;

	public bool decisionMade;

	public float decisionTime;

	public float decisionDuration;

	public int totalConsideredResults;

	public int totalCompletedResults;

	public void Reset()
	{
		throw null;
	}

	public int GetHighestScoringDecision()
	{
		throw null;
	}

	public cDecisionResult GetHighestScoringResult(float skillNoise)
	{
		throw null;
	}

	public cPlayerDecisions()
	{
		throw null;
	}

	static cPlayerDecisions()
	{
		throw null;
	}
}
