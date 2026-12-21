using System.Collections.Generic;

public class cDecisionResult
{
	private const eDecisionSet DEFAULT_DECISION_SET = eDecisionSet.ON_BALL;

	public eDecisionSet decisionSet;

	private const eDecisionState DEFAULT_STATE = eDecisionState.IGNORED;

	private eDecisionState state;

	public string reason;

	public int type;

	public cDecisionScoreData scoreData;

	public Dictionary<string, object> options;

	public cDecisionData decisionData;

	public cDecisionPositions positionData;

	public cPlayerDecisions parent;

	public float duration;

	public eDecisionState State
	{
		get
		{
			throw null;
		}
	}

	public bool HasOptions
	{
		get
		{
			throw null;
		}
	}

	public virtual string Name
	{
		get
		{
			throw null;
		}
	}

	public void SetAsConsidered()
	{
		throw null;
	}

	public void SetAsCompleted()
	{
		throw null;
	}

	public void Reject(string reason)
	{
		throw null;
	}

	public void Reset()
	{
		throw null;
	}

	public cDecisionResult()
	{
		throw null;
	}
}
