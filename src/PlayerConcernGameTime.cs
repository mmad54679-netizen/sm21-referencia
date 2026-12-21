public class PlayerConcernGameTime : PlayerConcern
{
	public enum ConcernLevel
	{
		Happy = -1,
		Content,
		WantsMoreInvolvement,
		UpsetAtLackOfInvolvement,
		AngryAtLackOfInvolvement
	}

	private static readonly (int, int) MinMax;

	private static readonly (int, int) MoraleMultiplier;

	private const int MinDaysBetweenLevelChange = 30;

	private static GameTimeConcernsCalculator gameTimeCalc;

	private GameDaysElapsedShort _003CLastLevelChange_003Ek__BackingField;

	public GameDaysElapsedShort LastLevelChange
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

	public void Process(int playerID)
	{
		throw null;
	}

	private bool WasRecentConcernLevelIncrease()
	{
		throw null;
	}

	private void UpdateLastLevelChange()
	{
		throw null;
	}

	public override string GetReasonTextID(int playerID)
	{
		throw null;
	}

	protected override int GetMoraleEffectMultiplier(int playerID, bool isConcerned)
	{
		throw null;
	}

	public override int GetMinValue()
	{
		throw null;
	}

	public override int GetMaxValue()
	{
		throw null;
	}

	public override ConcernType GetConcernType()
	{
		throw null;
	}

	protected void Debug(int playerID)
	{
		throw null;
	}

	protected override PlayerConcernChangeDebug CreateDebugObject(int playerID, sbyte change = 0, sbyte concern = 0)
	{
		throw null;
	}

	public PlayerConcernGameTime()
	{
		throw null;
	}

	static PlayerConcernGameTime()
	{
		throw null;
	}
}
