using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LeagueScheduleScreen : MonoBehaviour
{
	private sealed class _003C_003Ec__DisplayClass27_0
	{
		public int selectedCountryId;

		public _003C_003Ec__DisplayClass27_0()
		{
			throw null;
		}

		internal bool _003CInitialiseLeagueFilter_003Eb__0(ChosenLeague x)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass36_0
	{
		public Fixture fixture;

		public _003C_003Ec__DisplayClass36_0()
		{
			throw null;
		}

		internal void _003CDrawTurn_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawTurn_003Eb__1()
		{
			throw null;
		}

		internal void _003CDrawTurn_003Eb__2()
		{
			throw null;
		}

		internal void _003CDrawTurn_003Eb__3()
		{
			throw null;
		}

		internal void _003CDrawTurn_003Eb__4()
		{
			throw null;
		}
	}

	private const string DateFormat = "dd/MM";

	private string matchWeekText;

	public static LeagueScheduleScreen Instance;

	private int currentPositionInScheduleIndex;

	private bool initialisedSinceOnEnable;

	private ChosenLeague leagueToShow;

	private Dictionary<int, List<FixtureSet>> scheduleToShow;

	private List<ChosenLeague> loadedLeagues;

	private List<int> roundsList;

	private List<GameObject> turnsPool;

	private Transform container;

	private Transform optionsBar;

	private Transform scrollView;

	private Transform fixturePanel;

	private Transform turnPanel;

	private ScrollRect scrollRect;

	public Dropdown countryDropdown;

	public Dropdown leagueDropdown;

	public Dropdown roundsDropdown;

	public void Awake()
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

	private void HideDropdowns()
	{
		throw null;
	}

	public void OnPageShown(int leagueID = 0)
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

	private void InitialiseRoundsFilter()
	{
		throw null;
	}

	private void UpdateRoundsFilter(int value)
	{
		throw null;
	}

	private void ClearFixtures()
	{
		throw null;
	}

	private void ChangeLeague(int leagueId = 0)
	{
		throw null;
	}

	private void LoadScheduleData()
	{
		throw null;
	}

	private bool HighlightFixtureRequired(Fixture fixture)
	{
		throw null;
	}

	private void DrawFixtures(int week)
	{
		throw null;
	}

	private void DrawTurn(FixtureSet fixtureSet)
	{
		throw null;
	}

	public LeagueScheduleScreen()
	{
		throw null;
	}

	private void _003CAwake_003Eb__19_0(int value)
	{
		throw null;
	}

	private void _003CAwake_003Eb__19_1()
	{
		throw null;
	}

	private void _003CAwake_003Eb__19_2(int value)
	{
		throw null;
	}

	private void _003CAwake_003Eb__19_3()
	{
		throw null;
	}

	private void _003CAwake_003Eb__19_4(int value)
	{
		throw null;
	}

	private void _003CAwake_003Eb__19_5()
	{
		throw null;
	}
}
