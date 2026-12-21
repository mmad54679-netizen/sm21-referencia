using System.Collections.Generic;

public class PlayerHiddenAttributes
{
	private static readonly Dictionary<byte, byte> HandlingPressureAgeIncrease;

	public static readonly (int, int) MinMax;

	private static readonly (int, int) AmbitionThreshold;

	private static readonly (int, int) LoyaltyThreshold;

	private static readonly (int, int) HandlingPressureThreshold;

	private static readonly (int, int) LoyaltyRandomnessAgeRange;

	private byte _003CAmbition_003Ek__BackingField;

	private byte _003CLoyalty_003Ek__BackingField;

	private byte _003CHandlingPressure_003Ek__BackingField;

	private byte rawLoyalty;

	public byte Ambition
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

	public byte Loyalty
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

	public byte HandlingPressure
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

	public AttributeDiscreteValue AmbitionDiscreteValue
	{
		get
		{
			throw null;
		}
	}

	public AttributeDiscreteValue LoyaltyDiscreteValue
	{
		get
		{
			throw null;
		}
	}

	public AttributeDiscreteValue HandlingPressureDiscreteValue
	{
		get
		{
			throw null;
		}
	}

	public static void ProcessAnnual()
	{
		throw null;
	}

	private AttributeDiscreteValue GetAttributeDiscreteValue(byte attribute, (int, int) lowHighThreshold)
	{
		throw null;
	}

	public void Init(int playerId)
	{
		throw null;
	}

	public void InitRegen(int playerID)
	{
		throw null;
	}

	public void SetRawLoyalty(byte rawLoyalty)
	{
		throw null;
	}

	protected byte GenerateAmbition(int playerPotential)
	{
		throw null;
	}

	protected byte GenerateHandlingPressure(byte playerAge)
	{
		throw null;
	}

	protected byte GenerateLoyalty(byte playerAge)
	{
		throw null;
	}

	private static byte GetHandlingPressureIncrement(byte playerAge)
	{
		throw null;
	}

	public PlayerHiddenAttributes()
	{
		throw null;
	}

	static PlayerHiddenAttributes()
	{
		throw null;
	}
}
