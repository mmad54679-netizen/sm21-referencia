using System.Collections.Generic;

public class CupData
{
	public short CupDataID;

	public string Name;

	public string LogoFilename;

	public List<int> stadiumID;

	public string CountryCode;

	public CupTypeID SubType;

	public int CupOrderIndex;

	public short LastSeasonsWinner;

	public Dictionary<short, short> Honours;

	public List<short> Entrants;

	public void LoadNamePack(string nameString, string logoFileUrl)
	{
		throw null;
	}

	public void LoadNamePack(string[] fields)
	{
		throw null;
	}

	public void LoadCupHonors(List<short> honours)
	{
		throw null;
	}

	public static short GetFirstCupIDForCountry(int associd)
	{
		throw null;
	}

	public static string GetName(int cupDataID)
	{
		throw null;
	}

	public static string GetCupLogoFilename(int cupDataID)
	{
		throw null;
	}

	public static CupData GetCupData(int cupDataID)
	{
		throw null;
	}

	public static string GetLastWinnerClubName(int cupDataID)
	{
		throw null;
	}

	public static short GetLastWinnerClubID(int cupDataID)
	{
		throw null;
	}

	public CupData()
	{
		throw null;
	}
}
