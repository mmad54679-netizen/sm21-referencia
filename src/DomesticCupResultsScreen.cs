using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DomesticCupResultsScreen : MonoBehaviour
{
	private sealed class _003C_003Ec__DisplayClass29_0
	{
		public Fixture fixture;

		public _003C_003Ec__DisplayClass29_0()
		{
			throw null;
		}

		internal void _003CDrawFixtures_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawFixtures_003Eb__1()
		{
			throw null;
		}

		internal void _003CDrawFixtures_003Eb__2()
		{
			throw null;
		}

		internal void _003CDrawFixtures_003Eb__3()
		{
			throw null;
		}

		internal void _003CDrawFixtures_003Eb__4()
		{
			throw null;
		}
	}

	public static DomesticCupResultsScreen Instance;

	private Cup cupToShow;

	private int cupShownCurrentRound;

	private int cupShownLastPlayedRound;

	private List<Cup> cupsLoaded;

	private Transform container;

	private Transform optionsBar;

	private Transform scheduleTable;

	private Transform fixturePanel;

	private GameObject fixtureContainer;

	private GameObject fixtureRow;

	private Text cupName;

	private List<GameObject> gameObjectPool;

	public Dropdown countryDropdown;

	public Dropdown cupDropdown;

	public Dropdown roundDropdown;

	public void Awake()
	{
		throw null;
	}

	private void OnEnable()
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

	private void InitialiseRoundFilter()
	{
		throw null;
	}

	private void UpdateRoundFilter(int value)
	{
		throw null;
	}

	private void ClearRows()
	{
		throw null;
	}

	private void DrawFixtures(int round)
	{
		throw null;
	}

	private bool HighlightRowRequired(short homeClubID, short awayClubID)
	{
		throw null;
	}

	public DomesticCupResultsScreen()
	{
		throw null;
	}

	private void _003CAwake_003Eb__16_0(int value)
	{
		throw null;
	}

	private void _003CAwake_003Eb__16_1()
	{
		throw null;
	}

	private void _003CAwake_003Eb__16_2(int value)
	{
		throw null;
	}

	private void _003CAwake_003Eb__16_3()
	{
		throw null;
	}

	private void _003CAwake_003Eb__16_4(int value)
	{
		throw null;
	}

	private void _003CAwake_003Eb__16_5()
	{
		throw null;
	}
}
