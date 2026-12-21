using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WorldTransfersScreen : MonoBehaviour
{
	private enum Column
	{
		None,
		Position,
		Amount,
		Age,
		Nationality,
		Rating,
		PlayerName,
		ClubFromName,
		ClubToName,
		Date
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<int, int> _003C_003E9__35_0;

		public static Func<int, short> _003C_003E9__35_2;

		public static Func<int, int> _003C_003E9__35_3;

		public static Func<int, string> _003C_003E9__35_4;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal int _003CSortTableByColumn_003Eb__35_0(int key)
		{
			throw null;
		}

		internal short _003CSortTableByColumn_003Eb__35_2(int key)
		{
			throw null;
		}

		internal int _003CSortTableByColumn_003Eb__35_3(int key)
		{
			throw null;
		}

		internal string _003CSortTableByColumn_003Eb__35_4(int key)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass36_0
	{
		public int playerID;

		public _003C_003Ec__DisplayClass36_0()
		{
			throw null;
		}

		internal void _003CDrawPlayerRow_003Eb__0()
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

		internal bool _003CInitialiseLeagueFilter_003Eb__0(ChosenLeague x)
		{
			throw null;
		}
	}

	private int currentPage;

	private int pageCount;

	private int totalPages;

	private List<int> playersAlreadyAdded;

	private int numberPerPage;

	private int rowCountPerPage;

	private List<int> countries;

	private List<ChosenLeague> loadedLeagues;

	private int countryIndex;

	private GameObject countryDropdownObj;

	private GameObject leagueDropdownObj;

	private Transform optionsBar;

	private Transform container;

	private Transform panel;

	private Transform helperRow;

	private Transform noResultsRow;

	private Transform tableHeader;

	private Dropdown countryDropdown;

	private Dropdown leagueDropdown;

	private TransferSearch transferSearch;

	private Dictionary<int, PlayerData> transferPlayers;

	private IEnumerable<Transfer> TopTransfers;

	private Dictionary<int, Transform> playerRows;

	private Dictionary<int, Transfer> playerTransfers;

	private Column lastPlayerColumnNameThatWasSorted;

	private bool sortTableAscending;

	public void Awake()
	{
		throw null;
	}

	private void Translate()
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

	public void SetupPage()
	{
		throw null;
	}

	private void SetupDropdowns()
	{
		throw null;
	}

	private void DrawPage()
	{
		throw null;
	}

	private void SortTableByColumn(Column columnName)
	{
		throw null;
	}

	private void DrawPlayerRow(Transfer transfer)
	{
		throw null;
	}

	private void SetPageButtonsPanel()
	{
		throw null;
	}

	private void DrawPage(int pageModifier = 0)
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

	public string getTransferCostText(int value)
	{
		throw null;
	}

	private void DrawPlayerRow(GameObject row, int playerID)
	{
		throw null;
	}

	public WorldTransfersScreen()
	{
		throw null;
	}

	private void _003CSetupPage_003Eb__32_0()
	{
		throw null;
	}

	private void _003CSetupPage_003Eb__32_1()
	{
		throw null;
	}

	private void _003CSetupDropdowns_003Eb__33_0(int value)
	{
		throw null;
	}

	private void _003CSetupDropdowns_003Eb__33_1(int value)
	{
		throw null;
	}

	private void _003CDrawPage_003Eb__34_0()
	{
		throw null;
	}

	private void _003CDrawPage_003Eb__34_1()
	{
		throw null;
	}

	private void _003CDrawPage_003Eb__34_2()
	{
		throw null;
	}

	private void _003CDrawPage_003Eb__34_3()
	{
		throw null;
	}

	private void _003CDrawPage_003Eb__34_4()
	{
		throw null;
	}

	private void _003CDrawPage_003Eb__34_5()
	{
		throw null;
	}

	private void _003CDrawPage_003Eb__34_6()
	{
		throw null;
	}

	private void _003CDrawPage_003Eb__34_7()
	{
		throw null;
	}

	private int _003CSortTableByColumn_003Eb__35_1(int key)
	{
		throw null;
	}

	private string _003CSortTableByColumn_003Eb__35_5(int key)
	{
		throw null;
	}

	private string _003CSortTableByColumn_003Eb__35_6(int key)
	{
		throw null;
	}

	private DateTime _003CSortTableByColumn_003Eb__35_7(int key)
	{
		throw null;
	}

	private void _003CSetPageButtonsPanel_003Eb__37_0()
	{
		throw null;
	}

	private void _003CSetPageButtonsPanel_003Eb__37_1()
	{
		throw null;
	}
}
