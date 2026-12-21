using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EndOfSeasonScreen : MonoBehaviour
{
	private enum Tabs
	{
		TeamStats,
		Board,
		Finances,
		CompWinners,
		TeamSeason
	}

	private sealed class _003C_003Ec__DisplayClass35_0
	{
		public int selectedCountryId;

		public _003C_003Ec__DisplayClass35_0()
		{
			throw null;
		}

		internal bool _003CInitialiseLeagueFilter_003Eb__0(ChosenLeague x)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass39_0
	{
		public int playerID;

		public _003C_003Ec__DisplayClass39_0()
		{
			throw null;
		}

		internal void _003CDrawTeam_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass41_0
	{
		public int selectedCountryId;

		public _003C_003Ec__DisplayClass41_0()
		{
			throw null;
		}

		internal bool _003CDrawCompWinners_003Eb__0(ChosenLeague x)
		{
			throw null;
		}

		internal bool _003CDrawCompWinners_003Eb__1(Cup x)
		{
			throw null;
		}

		internal bool _003CDrawCompWinners_003Eb__2(ContinentalComp x)
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<PromotionLog, bool> _003C_003E9__45_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal bool _003CDrawTeamRecords_003Eb__45_0(PromotionLog i)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass46_0
	{
		public int playerID;

		public _003C_003Ec__DisplayClass46_0()
		{
			throw null;
		}

		internal void _003CDrawPlayerOfSeason_003Eb__0()
		{
			throw null;
		}
	}

	private Button teamStatsTab;

	private Button boardTab;

	private Button financesTab;

	private Button compWinnersTab;

	private Button teamSeasonTab;

	private Transform teamStats;

	private Transform board;

	private Transform finances;

	private Transform compWinners;

	private Transform teamOfSeason;

	private Transform teamStatsSquadSection;

	private Transform teamStatsRecordsSection;

	private Transform teamPlayerOfSeason;

	private Transform teamSeasonPitch;

	private Dropdown countryDropdownTeam;

	private Dropdown leagueDropdownTeam;

	private Dropdown countryDropdownComp;

	private Transform compHistoryContainer;

	private GameObject compHistoryRow;

	private ChosenLeague leagueToShow;

	private LeagueData leagueDataToShow;

	private List<ChosenLeague> loadedLeagues;

	private Button continueBtn;

	public Sprite fullStar;

	public Sprite halfStar;

	public Sprite emptyStar;

	private void Awake()
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	private void OnEnable()
	{
		throw null;
	}

	private void InitTranslations()
	{
		throw null;
	}

	private void Init()
	{
		throw null;
	}

	private void InitialiseCountryFilter()
	{
		throw null;
	}

	private void UpdateCountryFilterTeam(int value)
	{
		throw null;
	}

	private void UpdateCountryFilterComp(int value)
	{
		throw null;
	}

	private void InitialiseLeagueFilter()
	{
		throw null;
	}

	private void ChangeLeague(int leagueId = 0)
	{
		throw null;
	}

	private void UpdateLeagueFilter(int value)
	{
		throw null;
	}

	private void DrawTeamOfTheSeason()
	{
		throw null;
	}

	private void DrawTeam(PlayerForBestTeamList team)
	{
		throw null;
	}

	private void ClearCompHistory()
	{
		throw null;
	}

	private void DrawCompWinners()
	{
		throw null;
	}

	private void ChangeView(Tabs tab)
	{
		throw null;
	}

	private void DrawTeamStats()
	{
		throw null;
	}

	private void DrawSquadStats()
	{
		throw null;
	}

	private void DrawTeamRecords()
	{
		throw null;
	}

	private void DrawPlayerOfSeason()
	{
		throw null;
	}

	public EndOfSeasonScreen()
	{
		throw null;
	}

	private void _003CInit_003Eb__31_0()
	{
		throw null;
	}

	private void _003CInit_003Eb__31_1()
	{
		throw null;
	}

	private void _003CInit_003Eb__31_2()
	{
		throw null;
	}

	private void _003CInit_003Eb__31_3()
	{
		throw null;
	}

	private void _003CInit_003Eb__31_4()
	{
		throw null;
	}

	private void _003CInit_003Eb__31_5()
	{
		throw null;
	}

	private void _003CInit_003Eb__31_6(int value)
	{
		throw null;
	}

	private void _003CInit_003Eb__31_7()
	{
		throw null;
	}

	private void _003CInit_003Eb__31_8(int value)
	{
		throw null;
	}

	private void _003CInit_003Eb__31_9()
	{
		throw null;
	}

	private void _003CInit_003Eb__31_10(int value)
	{
		throw null;
	}

	private void _003CInit_003Eb__31_11()
	{
		throw null;
	}
}
