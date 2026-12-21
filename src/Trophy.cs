using System.Collections.Generic;
using UnityEngine;

public class Trophy
{
	public enum TrophyType
	{
		League,
		Cup,
		Continental
	}

	public string TrophyID;

	public string TrophyImagePath;

	public int TimesWon;

	private List<string> _003CSeasonsWon_003Ek__BackingField;

	public TrophyType Type;

	public int CompID;

	public List<string> SeasonsWon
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

	public Trophy()
	{
		throw null;
	}

	public Trophy(TrophyType type, int compID, string trophyID, string imagePath)
	{
		throw null;
	}

	public Trophy(Trophy baseTrophy)
	{
		throw null;
	}

	public Sprite GetTrophyImage()
	{
		throw null;
	}

	public string GetCountryOfTrophy()
	{
		throw null;
	}

	public string GetCurrentWinnerClubName()
	{
		throw null;
	}
}
