using System.Collections.Generic;

public class CountryData
{
	public string Code;

	public string Name;

	public string Nationality;

	public int Continent;

	public int Economy;

	public float Latitude;

	public float Longitude;

	public bool Popular;

	public int FlagID;

	public string HomeColour1;

	private readonly List<short> _003CinternationalTransferAssociationPartners_003Ek__BackingField;

	private bool _003CisTransferWindowOpen_003Ek__BackingField;

	public List<short> internationalTransferAssociationPartners
	{
		get
		{
			throw null;
		}
	}

	public bool isTransferWindowOpen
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

	public CountryData()
	{
		throw null;
	}

	public CountryData(string file, List<int> FieldsInFile)
	{
		throw null;
	}

	public CountryData(string[] fields)
	{
		throw null;
	}

	internal bool WillBuyFromAssociation(short partnerAssocId)
	{
		throw null;
	}

	public static string GetNationality(int id)
	{
		throw null;
	}

	public static string GetCupName(int id, string nationality)
	{
		throw null;
	}

	public static float GetLatitude(int ID)
	{
		throw null;
	}

	public static float GetLongitude(int ID)
	{
		throw null;
	}

	public static int GetEconomy(int ID)
	{
		throw null;
	}

	public static int GetContinent(int ID)
	{
		throw null;
	}

	public static string GetName(int ID)
	{
		throw null;
	}

	public static int GetCountryIDFromCode(string code)
	{
		throw null;
	}

	public static CountryData getCountryDataFromCode(string code)
	{
		throw null;
	}

	public static string GetCode(int ID)
	{
		throw null;
	}
}
