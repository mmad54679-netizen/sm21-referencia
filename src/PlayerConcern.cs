public abstract class PlayerConcern : IPlayerConcernDebug
{
	private sbyte _003CConcern_003Ek__BackingField;

	public sbyte Concern
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public bool IsConcerned
	{
		get
		{
			throw null;
		}
	}

	public bool IsHappy
	{
		get
		{
			throw null;
		}
	}

	public abstract string GetReasonTextID(int playerID);

	public abstract int GetMinValue();

	public abstract int GetMaxValue();

	public abstract ConcernType GetConcernType();

	protected abstract int GetMoraleEffectMultiplier(int playerID, bool isConcerned);

	protected abstract PlayerConcernChangeDebug CreateDebugObject(int playerID, sbyte change, sbyte concern);

	public sbyte GetConcern()
	{
		throw null;
	}

	public void UpdateConcern(int playerID, sbyte newVal)
	{
		throw null;
	}

	public void IncreaseConcern(int playerID)
	{
		throw null;
	}

	public void ReduceConcern(int playerID)
	{
		throw null;
	}

	protected void IncreaseHappiness(int playerID)
	{
		throw null;
	}

	protected void DecreaseHappiness(int playerID)
	{
		throw null;
	}

	private void OnConcernChange(int playerID, int change)
	{
		throw null;
	}

	protected bool HasPromiseGracePeriod(int playerID)
	{
		throw null;
	}

	public int GetMoraleEffect(int playerID)
	{
		throw null;
	}

	protected PlayerConcernSummary AdjustDecisionIfSpotlightPlayer(int playerID, PlayerConcernSummary isHappy)
	{
		throw null;
	}

	private void CreateLog(int playerID, int change)
	{
		throw null;
	}

	public virtual void Reset()
	{
		throw null;
	}

	protected PlayerConcern()
	{
		throw null;
	}
}
