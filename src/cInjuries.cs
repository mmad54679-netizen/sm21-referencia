using System.Collections.Generic;

public class cInjuries
{
	public delegate bool injuryFilterCallback(cInjuredPart inf, object obj);

	public class cInjuredPart
	{
		public string id;

		public int minDays;

		public int maxDays;

		public int severity;

		public int cause;

		public int height;

		public int direction;

		public cInjuredPart(string id, int minDays, int maxDays, int severity, int cause = 0, int height = 1, int direction = 0)
		{
			throw null;
		}
	}

	public cSoccerEngine soccerEngine;

	public Dictionary<string, int> causes;

	public Dictionary<string, int> height;

	public Dictionary<string, int> direction;

	public static Dictionary<int, cInjuredPart> dataStatic;

	public Dictionary<int, cInjuredPart> data;

	public List<int> getInjuryIDsFromLength(int length)
	{
		throw null;
	}

	public List<int> filter(injuryFilterCallback callback, object obj)
	{
		throw null;
	}

	public bool testInj(cInjuredPart inf, object obj)
	{
		throw null;
	}

	public int getTestInjury(int severity)
	{
		throw null;
	}

	public int getDuration(cInjuredPart injData)
	{
		throw null;
	}

	public bool needsPhysio(cInjuredPart injData)
	{
		throw null;
	}

	public bool needsMedics(cInjuredPart injData)
	{
		throw null;
	}

	public bool isMatchEnding(cInjuredPart injuryData)
	{
		throw null;
	}

	public bool isInjuryRecordState(int engineState)
	{
		throw null;
	}

	public int heightToBodyArea(float challengeHeight, float playerHeight, Dictionary<string, float> humanDims)
	{
		throw null;
	}

	public cInjuries()
	{
		throw null;
	}

	static cInjuries()
	{
		throw null;
	}
}
