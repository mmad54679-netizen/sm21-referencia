using System;

public abstract class PlayerConcernChangeDebug
{
	private readonly DateTime _003CDate_003Ek__BackingField;

	private readonly int _003CPlayerID_003Ek__BackingField;

	private readonly sbyte _003CConcernChange_003Ek__BackingField;

	private readonly sbyte _003CConcernValue_003Ek__BackingField;

	public DateTime Date
	{
		get
		{
			throw null;
		}
	}

	public int PlayerID
	{
		get
		{
			throw null;
		}
	}

	public sbyte ConcernChange
	{
		get
		{
			throw null;
		}
	}

	public sbyte ConcernValue
	{
		get
		{
			throw null;
		}
	}

	public PlayerConcernChangeDebug(int playerID, sbyte concernChange, sbyte concernValue)
	{
		throw null;
	}

	public override string ToString()
	{
		throw null;
	}

	public string GetPlayerDebugString(int playerID)
	{
		throw null;
	}

	protected string GetHiddenAttributeDebugColour(AttributeDiscreteValue value)
	{
		throw null;
	}

	protected string GetPlayerConcernHappinessDebugColour(PlayerConcernSummary concern)
	{
		throw null;
	}

	protected string GetGreenOrangeRedValue(double okay, double good, double val)
	{
		throw null;
	}

	public abstract void WriteToSql();
}
