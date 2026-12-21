using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ClubWorldScreen : MonoBehaviour
{
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public GameObject clubPickerPanel;

		public ClubWorldScreen _003C_003E4__this;

		public _003C_003Ec__DisplayClass12_0()
		{
			throw null;
		}

		internal void _003CSetupClubPickerFromWorldMap_003Eb__0()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static UnityAction _003C_003E9__13_0;

		public static Func<short, short> _003C_003E9__16_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CSetupClubPickerForModal_003Eb__13_0()
		{
			throw null;
		}

		internal short _003CPopulateCountriesLeague_003Eb__16_0(short clubid)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass17_0
	{
		public int countryIndex;

		public ClubWorldScreen _003C_003E4__this;

		public _003C_003Ec__DisplayClass17_0()
		{
			throw null;
		}

		internal void _003CDrawCountries_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass18_0
	{
		public ClubWorldScreen _003C_003E4__this;

		public int countryID;

		public int leagueIndex;

		public int leagueID;

		public _003C_003Ec__DisplayClass18_0()
		{
			throw null;
		}

		internal void _003CDrawLeague_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawLeague_003Eb__1()
		{
			throw null;
		}

		internal void _003CDrawLeague_003Eb__2()
		{
			throw null;
		}

		internal void _003CDrawLeague_003Eb__3()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass18_1
	{
		public int teamIndex;

		public _003C_003Ec__DisplayClass18_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass18_1()
		{
			throw null;
		}

		internal void _003CDrawLeague_003Eb__4()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass21_0
	{
		public ClubWorldScreen _003C_003E4__this;

		public short clubID;

		public _003C_003Ec__DisplayClass21_0()
		{
			throw null;
		}

		internal void _003CDrawClub_003Eb__0()
		{
			throw null;
		}
	}

	private List<int> chosenCountries;

	private Dictionary<int, List<int>> leaguesSelected;

	private Dictionary<int, List<short>> clubsSelected;

	public Sprite StarOn;

	public Sprite StarOff;

	public Sprite StarHalf;

	private Action<short> clubSelectedClick;

	private List<short> omittedClubs;

	private string selectClubButtonText;

	public void Initialise()
	{
		throw null;
	}

	public void ShowContinentClubPickerFromWorldMap(int continentID, int continentID2 = -1)
	{
		throw null;
	}

	public void ShowContinentClubPickerForModal(int continentID, Action<short> clubSelectedClick, List<short> omittedClubs = null)
	{
		throw null;
	}

	private void SetupClubPickerFromWorldMap()
	{
		throw null;
	}

	private void SetupClubPickerForModal()
	{
		throw null;
	}

	public void DrawContinentClubPicker(int continentID, int continentID2 = -1)
	{
		throw null;
	}

	private void PopulateCountriesData(int continentID, int continentID2 = -1)
	{
		throw null;
	}

	private void PopulateCountriesLeague()
	{
		throw null;
	}

	private void DrawCountries()
	{
		throw null;
	}

	private void DrawLeague(int countryID, int leagueIndex)
	{
		throw null;
	}

	private void SelectClub(int clubIndex, int leagueID)
	{
		throw null;
	}

	private void SelectCountry(int chosenCountryIndex)
	{
		throw null;
	}

	private void DrawClub(short clubID)
	{
		throw null;
	}

	private void ClubButtonClicked(short clubID)
	{
		throw null;
	}

	private void calculateStarRating(GameObject container, short clubID)
	{
		throw null;
	}

	public ClubWorldScreen()
	{
		throw null;
	}
}
