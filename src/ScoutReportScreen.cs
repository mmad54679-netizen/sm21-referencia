using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoutReportScreen : MonoBehaviour
{
	private enum FilterType
	{
		MIN_AGE,
		MAX_AGE,
		POSITION,
		MIN_VALUE,
		MAX_VALUE,
		RATING,
		POTENTIAL,
		INTERESTED
	}

	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public GameObject minAgeButton;

		public ScoutReportScreen _003C_003E4__this;

		public GameObject maxAgeButton;

		public GameObject posButton;

		public GameObject minValButton;

		public GameObject maxValButton;

		public GameObject ratingButton;

		public GameObject potentialButton;

		public GameObject interestedButton;

		public _003C_003Ec__DisplayClass9_0()
		{
			throw null;
		}

		internal void _003CAwake_003Eb__0()
		{
			throw null;
		}

		internal void _003CAwake_003Eb__1()
		{
			throw null;
		}

		internal void _003CAwake_003Eb__2()
		{
			throw null;
		}

		internal void _003CAwake_003Eb__3()
		{
			throw null;
		}

		internal void _003CAwake_003Eb__4()
		{
			throw null;
		}

		internal void _003CAwake_003Eb__5()
		{
			throw null;
		}

		internal void _003CAwake_003Eb__6()
		{
			throw null;
		}

		internal void _003CAwake_003Eb__7()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass14_0
	{
		public ScoutSearchPlayer player;

		public ScoutReportScreen _003C_003E4__this;

		public GameObject newPlayer;

		public _003C_003Ec__DisplayClass14_0()
		{
			throw null;
		}

		internal void _003CDrawPlayer_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawPlayer_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass16_0
	{
		public ScoutReportScreen _003C_003E4__this;

		public Dropdown minAgeDropdown;

		public Dropdown maxAgeDropdown;

		public Dropdown positionDropdown;

		public Dropdown minValDropdown;

		public Dropdown maxValDropdown;

		public Dropdown ratingDropdown;

		public Dropdown potentialDropdown;

		public Dropdown interestedDropdown;

		public _003C_003Ec__DisplayClass16_0()
		{
			throw null;
		}

		internal void _003CInitFilters_003Eb__0(int _003Cp0_003E)
		{
			throw null;
		}

		internal void _003CInitFilters_003Eb__1(int _003Cp0_003E)
		{
			throw null;
		}

		internal void _003CInitFilters_003Eb__2(int _003Cp0_003E)
		{
			throw null;
		}

		internal void _003CInitFilters_003Eb__3(int _003Cp0_003E)
		{
			throw null;
		}

		internal void _003CInitFilters_003Eb__4(int _003Cp0_003E)
		{
			throw null;
		}

		internal void _003CInitFilters_003Eb__5(int _003Cp0_003E)
		{
			throw null;
		}

		internal void _003CInitFilters_003Eb__6(int _003Cp0_003E)
		{
			throw null;
		}

		internal void _003CInitFilters_003Eb__7(int _003Cp0_003E)
		{
			throw null;
		}
	}

	private List<ScoutSearch> searchsDrawn;

	private List<int> scoutedPositions;

	private double minVal;

	private double maxVal;

	private FilterSettings FilterSettings;

	private int[] ratingBands;

	private int[] ageBands;

	private double[] valueBands;

	public void Awake()
	{
		throw null;
	}

	public void DrawScreen()
	{
		throw null;
	}

	private void EnableFilteredResults()
	{
		throw null;
	}

	private void DrawResults()
	{
		throw null;
	}

	private void DrawPlayersFromReport(ScoutSearch scoutSearch)
	{
		throw null;
	}

	private void DrawPlayer(ScoutSearchPlayer player, DateTime dateend)
	{
		throw null;
	}

	private void DeleteReport(ScoutSearchPlayer player, GameObject row)
	{
		throw null;
	}

	private void InitFilters()
	{
		throw null;
	}

	private List<Dropdown.OptionData> GetAgeData()
	{
		throw null;
	}

	private List<Dropdown.OptionData> GetPositionData()
	{
		throw null;
	}

	private List<Dropdown.OptionData> GetValueData()
	{
		throw null;
	}

	private List<Dropdown.OptionData> GetRatingData()
	{
		throw null;
	}

	private double RoundDown(double val)
	{
		throw null;
	}

	private double RoundUp(double val)
	{
		throw null;
	}

	private void SetFilterValue(FilterType filterType, int value)
	{
		throw null;
	}

	private void FilterResults()
	{
		throw null;
	}

	private bool ShouldDisablePlayer(ScoutSearchPlayer player)
	{
		throw null;
	}

	private void FillPlayerInfo(int playerID, short clubID, GameObject playerClone)
	{
		throw null;
	}

	private void DrawTopBar()
	{
		throw null;
	}

	public ScoutReportScreen()
	{
		throw null;
	}
}
