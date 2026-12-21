using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LeagueTableScreen : MonoBehaviour
{
	private enum ViewOption
	{
		Normal,
		HomeAway,
		Form,
		Attendance
	}

	public class DetailedStat
	{
		public int ClubId;

		public int HomeGames;

		public int HomeWins;

		public int AwayWins;

		public int HomeDraws;

		public int AwayDraws;

		public int HomeLosses;

		public int AwayLosses;

		public int HomeGoalsFor;

		public int HomeGoalsAgainst;

		public int AwayGoalsFor;

		public int AwayGoalsAgainst;

		public double AttendanceTotal;

		public DetailedStat(int clubId)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass32_0
	{
		public int selectedCountryId;

		public _003C_003Ec__DisplayClass32_0()
		{
			throw null;
		}

		internal bool _003CInitialiseLeagueFilter_003Eb__0(ChosenLeague x)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass38_0
	{
		public short clubId;

		public _003C_003Ec__DisplayClass38_0()
		{
			throw null;
		}

		internal void _003CCreateRow_003Eb__0()
		{
			throw null;
		}
	}

	public static LeagueTableScreen Instance;

	private const string CapacityStringFormat = "{0:#,###0}";

	private Dictionary<ViewOption, string> viewOptions;

	private ChosenLeague leagueToShow;

	private LeagueData leagueDataToShow;

	private List<int> contiPromotions;

	private List<ChosenLeague> loadedLeagues;

	private Dictionary<short, DetailedStat> detailedStatistics;

	private List<GameObject> rowsPool;

	private Transform container;

	private Transform optionsBar;

	private Transform simpleTable;

	private Transform detailedTable;

	private Transform attendanceTable;

	private Transform formTable;

	private Transform simpleTableHelperRow;

	private Transform detailedTableHelperRow;

	private Transform attendanceTableHelperRow;

	private Transform formTableHelperRow;

	public Dropdown countryDropdown;

	public Dropdown leagueDropdown;

	public Dropdown viewDropdown;

	public void Awake()
	{
		throw null;
	}

	private void TranslateHeadings()
	{
		throw null;
	}

	public void OnEnable()
	{
		throw null;
	}

	private void OnDisable()
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	private void HideDropdowns()
	{
		throw null;
	}

	private void LoadOptionsBar()
	{
		throw null;
	}

	private void InitialiseCountryFilter()
	{
		throw null;
	}

	private void UpdateCountryFilter(int value)
	{
		throw null;
	}

	private void InitialiseLeagueFilter()
	{
		throw null;
	}

	private void UpdateLeagueFilter(int value)
	{
		throw null;
	}

	private void InitialiseViewFilter()
	{
		throw null;
	}

	private void UpdateViewFilter(int value)
	{
		throw null;
	}

	private void ChangeLeague(int leagueId = 0)
	{
		throw null;
	}

	private void ClearRows()
	{
		throw null;
	}

	private Transform CreateRow(Transform helperRow, short clubId)
	{
		throw null;
	}

	private void DrawTable()
	{
		throw null;
	}

	private void DrawTableSimple()
	{
		throw null;
	}

	private void DrawTableHomeAway()
	{
		throw null;
	}

	private void DrawTableForm()
	{
		throw null;
	}

	private void DrawTableAttendance()
	{
		throw null;
	}

	private void SetPositionHighlighting(Transform positionHighlight, short position)
	{
		throw null;
	}

	private bool HighlightRowRequired(short clubId)
	{
		throw null;
	}

	private void LoadHomeAwayAndCapacityData()
	{
		throw null;
	}

	public LeagueTableScreen()
	{
		throw null;
	}

	private void _003CAwake_003Eb__23_0(int value)
	{
		throw null;
	}

	private void _003CAwake_003Eb__23_1()
	{
		throw null;
	}

	private void _003CAwake_003Eb__23_2(int value)
	{
		throw null;
	}

	private void _003CAwake_003Eb__23_3()
	{
		throw null;
	}

	private void _003CAwake_003Eb__23_4(int value)
	{
		throw null;
	}

	private void _003CAwake_003Eb__23_5()
	{
		throw null;
	}
}
