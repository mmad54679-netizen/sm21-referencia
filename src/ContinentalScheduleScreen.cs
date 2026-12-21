using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ContinentalScheduleScreen : MonoBehaviour
{
	private sealed class _003C_003Ec__DisplayClass33_0
	{
		public Fixture fixture;

		public _003C_003Ec__DisplayClass33_0()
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

	public static ContinentalScheduleScreen Instance;

	private int currentPositionInScheduleIndex;

	private bool initialisedSinceOnEnable;

	private ContinentalComp compToShow;

	private List<int> loadedCompetitionIDs;

	private Dictionary<int, List<FixtureSet>> scheduleToShow;

	private List<int> roundsList;

	private List<GameObject> turnsPool;

	private Transform container;

	private Transform optionsBar;

	private Transform scrollView;

	private Transform fixturePanel;

	private Transform turnPanel;

	private Transform noInfoAvailablePanel;

	private ScrollRect scrollRect;

	public Dropdown compDropdown;

	public Dropdown roundDropdown;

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

	public void OnPageShown()
	{
		throw null;
	}

	private void InitialiseCompFilter()
	{
		throw null;
	}

	private void UpdateCompFilter(int value)
	{
		throw null;
	}

	private void InitialiseRoundFilter()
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

	private void ChangeCompetition(int competitionId = 0)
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

	public ContinentalScheduleScreen()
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
}
