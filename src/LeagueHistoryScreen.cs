using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LeagueHistoryScreen : MonoBehaviour
{
	private sealed class _003C_003Ec__DisplayClass23_0
	{
		public int selectedCountryId;

		public _003C_003Ec__DisplayClass23_0()
		{
			throw null;
		}

		internal bool _003CInitialiseLeagueFilter_003Eb__0(ChosenLeague x)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass26_0
	{
		public int leagueId;

		public _003C_003Ec__DisplayClass26_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass26_1
	{
		public PlayerAwardContainer award;

		public int month;

		public _003C_003Ec__DisplayClass26_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass26_1()
		{
			throw null;
		}

		internal void _003CDrawAwardsTable_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawAwardsTable_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass27_0
	{
		public short clubID;

		public _003C_003Ec__DisplayClass27_0()
		{
			throw null;
		}

		internal void _003CDrawHistoryTable_003Eb__3()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<KeyValuePair<short, short>, short> _003C_003E9__27_0;

		public static Func<KeyValuePair<short, short>, short> _003C_003E9__27_1;

		public static Func<KeyValuePair<short, short>, short> _003C_003E9__27_2;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal short _003CDrawHistoryTable_003Eb__27_0(KeyValuePair<short, short> i)
		{
			throw null;
		}

		internal short _003CDrawHistoryTable_003Eb__27_1(KeyValuePair<short, short> i)
		{
			throw null;
		}

		internal short _003CDrawHistoryTable_003Eb__27_2(KeyValuePair<short, short> x)
		{
			throw null;
		}
	}

	public static LeagueHistoryScreen Instance;

	private ChosenLeague leagueToShow;

	private LeagueData leagueDataToShow;

	private ChosenLeague chosenLeagueToShow;

	private List<ChosenLeague> loadedLeagues;

	private Transform container;

	private Transform optionsBar;

	private Transform historyTable;

	private Transform historyPanel;

	private Transform awardsPanel;

	private Transform awardRowsContainer;

	private GameObject currentHoldersRow;

	private GameObject historyRow;

	private GameObject awardRow;

	private Text leagueName;

	public Dropdown countryDropdown;

	public Dropdown leagueDropdown;

	private List<GameObject> gameObjectPool;

	public void Awake()
	{
		throw null;
	}

	private void OnEnable()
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

	private void ClearRows()
	{
		throw null;
	}

	private void DrawAwardsTable()
	{
		throw null;
	}

	private void DrawHistoryTable()
	{
		throw null;
	}

	private void ChangeLeague(int leagueId = 0)
	{
		throw null;
	}

	public LeagueHistoryScreen()
	{
		throw null;
	}

	private void _003CAwake_003Eb__18_0(int value)
	{
		throw null;
	}

	private void _003CAwake_003Eb__18_1()
	{
		throw null;
	}

	private void _003CAwake_003Eb__18_2(int value)
	{
		throw null;
	}

	private void _003CAwake_003Eb__18_3()
	{
		throw null;
	}
}
