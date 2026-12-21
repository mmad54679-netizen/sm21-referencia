using System;
using System.Collections.Generic;

[Serializable]
public class FacilityLevel
{
	public byte Level;

	public int Cost;

	public int DaysToComplete;

	public int ManagerLevelRequired;

	public Dictionary<byte, float> Benefits;

	public FacilityLevel()
	{
		throw null;
	}

	public FacilityLevel(byte Level, int Cost, int DaysToComplete, int ManagerLevelRequired, Dictionary<byte, float> Benefits)
	{
		throw null;
	}

	public int GetDaysToComplete()
	{
		throw null;
	}
}
