using System;
using System.Collections.Generic;

public class ManagerData
{
	public string Forename;

	public string Surname;

	public int CountryDataID;

	public DateTime DateOfBirth;

	public short ClubID;

	private RGYBCode _003CRGYBCode_003Ek__BackingField;

	public string PhotoFilename;

	public int ManagerDataID;

	public byte Rating;

	public byte TeamFormation;

	public int PlayerDataID;

	public CareerEntryList CareerHistory;

	public RGYBCode RGYBCode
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

	public ManagerData()
	{
		throw null;
	}

	public ManagerData(string file, List<int> FieldsInFile, int ID, int endLine)
	{
		throw null;
	}

	public ManagerData(string[] fields)
	{
		throw null;
	}

	public void LoadNamePack(string forenameString, string surNameString, string photoUrlString)
	{
		throw null;
	}

	public static void InitRGYBCodes()
	{
		throw null;
	}

	public static RGYBCode GetRGYBCode(int managerID)
	{
		throw null;
	}

	public static List<CareerEntry> GetCareerHistory(int managerID)
	{
		throw null;
	}

	public static DateTime GetCurrentJobStartDate(int managerID)
	{
		throw null;
	}

	public static string GetName(int ID)
	{
		throw null;
	}

	public static int GetCountryDataID(int ID)
	{
		throw null;
	}

	public static short GetClubID(int managerID)
	{
		throw null;
	}
}
