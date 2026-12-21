using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DomesticCupScheduleScreen : MonoBehaviour
{
	private sealed class _003C_003Ec__DisplayClass29_0
	{
		public Fixture finalFixture;

		public _003C_003Ec__DisplayClass29_0()
		{
			throw null;
		}

		internal void _003CDrawCupFinal_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawCupFinal_003Eb__1()
		{
			throw null;
		}

		internal void _003CDrawCupFinal_003Eb__2()
		{
			throw null;
		}

		internal void _003CDrawCupFinal_003Eb__3()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass31_0
	{
		public Fixture fixture;

		public _003C_003Ec__DisplayClass31_0()
		{
			throw null;
		}

		internal void _003CDrawCupFixtures_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawCupFixtures_003Eb__1()
		{
			throw null;
		}

		internal void _003CDrawCupFixtures_003Eb__2()
		{
			throw null;
		}

		internal void _003CDrawCupFixtures_003Eb__3()
		{
			throw null;
		}
	}

	public static DomesticCupScheduleScreen Instance;

	private Cup cupToShow;

	private int cupShownCurrentRound;

	private int cupShownLastPlayedRound;

	private int cupShownNumRounds;

	private List<Cup> cupsLoaded;

	private Transform container;

	private Transform optionsBar;

	private Transform fixturesLeft;

	private Transform fixturesRight;

	private Transform cupInfoContainer;

	private GameObject fixtureLeftRow;

	private GameObject fixtureRightRow;

	private GameObject finalLeftRow;

	private GameObject finalRightRow;

	private Text cupName;

	private List<GameObject> gameObjectPool;

	public Dropdown countryDropdown;

	public Dropdown cupDropdown;

	public Dropdown viewDropdown;

	public void Awake()
	{
		throw null;
	}

	private void OnEnable()
	{
		throw null;
	}

	public void ShowCupSchedule(int cupID)
	{
		throw null;
	}

	private void LoadOptionsBar()
	{
		throw null;
	}

	private void ChangeCup()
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

	private void InitialiseCupFilter()
	{
		throw null;
	}

	private void UpdateCupFilter(int value)
	{
		throw null;
	}

	private void DrawCupFinal(int round)
	{
		throw null;
	}

	private void DrawCupInfo()
	{
		throw null;
	}

	private void DrawCupFixtures()
	{
		throw null;
	}

	private void ClearRows()
	{
		throw null;
	}

	private bool HighlightRowRequired(short homeClubID, short awayClubID)
	{
		throw null;
	}

	public DomesticCupScheduleScreen()
	{
		throw null;
	}

	private void _003CAwake_003Eb__20_0(int value)
	{
		throw null;
	}

	private void _003CAwake_003Eb__20_1()
	{
		throw null;
	}

	private void _003CAwake_003Eb__20_2(int value)
	{
		throw null;
	}

	private void _003CAwake_003Eb__20_3()
	{
		throw null;
	}
}
