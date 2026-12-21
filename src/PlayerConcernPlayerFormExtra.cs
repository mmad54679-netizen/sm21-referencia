using System.Collections.Generic;

public class PlayerConcernPlayerFormExtra : PlayerConcernPlayerForm
{
	private const int MinDaysBetweenLevelChange = 28;

	private const int MinMinutesForAppearance = 10;

	private const int NumDaysPreviousFixtures = -31;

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

	public static List<Fixture> GetFixturesForChecks(short clubID)
	{
		throw null;
	}

	public void Process(int playerID, List<Fixture> fixtureList)
	{
		throw null;
	}

	private PlayerConcernSummary GetHappinessFromFixtures(int playerID, List<Fixture> fixtureList)
	{
		throw null;
	}

	private float GetAveragePerformanceFromFixtures(int playerID, List<Fixture> fixtureList)
	{
		throw null;
	}

	protected override bool WasRecentHappinessLevelIncrease()
	{
		throw null;
	}

	protected override bool WasRecentConcernLevelIncrease()
	{
		throw null;
	}

	protected override void UpdateLastLevelChange()
	{
		throw null;
	}

	protected void Debug(int playerID, List<Fixture> fixtureList)
	{
		throw null;
	}

	private PlayerConcernChangeDebug CreateDebugObject(int playerID, List<Fixture> fixtureList, sbyte change = 0, sbyte concern = 0)
	{
		throw null;
	}

	protected override PlayerConcernChangeDebug CreateDebugObject(int playerID, sbyte change = 0, sbyte concern = 0)
	{
		throw null;
	}

	public PlayerConcernPlayerFormExtra()
	{
		throw null;
	}
}
