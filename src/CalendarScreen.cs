using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CalendarScreen : MonoBehaviour
{
	private sealed class _003C_003Ec__DisplayClass40_0
	{
		public CalendarScreen _003C_003E4__this;

		public string fixtureKey;

		public _003C_003Ec__DisplayClass40_0()
		{
			throw null;
		}

		internal void _003CCancelClick_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass43_0
	{
		public CalendarScreen _003C_003E4__this;

		public string cellName;

		public _003C_003Ec__DisplayClass43_0()
		{
			throw null;
		}

		internal void _003CArrangeClick_003Eb__0(short pickedClubId)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass46_0
	{
		public string cellName;

		public CalendarScreen _003C_003E4__this;

		public _003C_003Ec__DisplayClass46_0()
		{
			throw null;
		}

		internal void _003CInjectCellAccordingToDate_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass47_0
	{
		public CalendarScreen _003C_003E4__this;

		public string cellName;

		public ClubScheduleInfo scheduleItem;

		public _003C_003Ec__DisplayClass47_0()
		{
			throw null;
		}

		internal void _003CInjectCellAccordingToFixture_003Eb__0()
		{
			throw null;
		}

		internal void _003CInjectCellAccordingToFixture_003Eb__1()
		{
			throw null;
		}
	}

	public static bool CalendarHasChangedSchedule;

	private const int NumCells = 42;

	private const int NumDaysAfterSeasonStartForLastFriendlyFixtures = 14;

	private const string DateFormat = "dd-MM-yyyy";

	private Transform container;

	private Transform grid;

	private Transform gridDaysOfWeek;

	private GameObject prefabBlankDiffMonth;

	private GameObject prefabBlankDay;

	private GameObject prefabFriendlyCancel;

	private GameObject prefabFriendlyCreate;

	private GameObject prefabMatchDay;

	private Text monthYearText;

	private Button leftButton;

	private Button rightButton;

	private DateTime seasonStartDate;

	private DateTime currentlySelectedDate;

	private DateTime lastFixtureDate;

	private DateTime firstFixtureAllowedDate;

	private DateTime lastKnownGameDate;

	private DateTime lastFriendlyAllowedDate;

	private List<ClubScheduleInfo> schedule;

	private Dictionary<string, Transform> cellsPool;

	private Dictionary<string, Transform> injectedPrefabsPool;

	private Dictionary<string, Fixture> friendlyFixtures;

	private short managedClubId;

	private int clubContinentId;

	public void Awake()
	{
		throw null;
	}

	private void Translate()
	{
		throw null;
	}

	public void OnEnable()
	{
		throw null;
	}

	private void LoadScheduleData()
	{
		throw null;
	}

	private void DrawNextMonth()
	{
		throw null;
	}

	private void DrawPreviousMonth()
	{
		throw null;
	}

	private void DrawCurrentMonth()
	{
		throw null;
	}

	private void DrawStartMonth()
	{
		throw null;
	}

	private void DrawEndMonth()
	{
		throw null;
	}

	private void DrawMonth(int monthOffset = 0)
	{
		throw null;
	}

	private void UpdateMonthYearText()
	{
		throw null;
	}

	private void DrawDays(DateTime scheduleStartDateForView)
	{
		throw null;
	}

	private void DrawFixtures(DateTime scheduleStartDateForView, DateTime scheduleEndDateForView)
	{
		throw null;
	}

	private void CancelClick(string fixtureKey)
	{
		throw null;
	}

	private void CancelFriendly(string fixtureKey)
	{
		throw null;
	}

	private List<short> GetOmittedClubsForClubPicker()
	{
		throw null;
	}

	private void ArrangeClick(string cellName)
	{
		throw null;
	}

	private void ArrangeFriendly(short pickedClubId, string cellName)
	{
		throw null;
	}

	private void SendArrangeFriendlyTracking(short pickedClubId)
	{
		throw null;
	}

	private void InjectCellAccordingToDate(Transform gridCell, DateTime dayDate)
	{
		throw null;
	}

	private void InjectCellAccordingToFixture(Transform cell, ClubScheduleInfo scheduleItem)
	{
		throw null;
	}

	private void ClearMonth()
	{
		throw null;
	}

	private int GetCellIndex(DayOfWeek dayOfWeek)
	{
		throw null;
	}

	private Color GetResultBoxColour(Fixture fixture)
	{
		throw null;
	}

	private string GetScoreText(Fixture fixture)
	{
		throw null;
	}

	public CalendarScreen()
	{
		throw null;
	}

	private void _003CAwake_003Eb__27_0()
	{
		throw null;
	}

	private void _003CAwake_003Eb__27_1()
	{
		throw null;
	}
}
