using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

internal class SquadList : MonoBehaviour
{
	public enum SortColumn
	{
		Position,
		Number,
		Name,
		Info,
		Rating,
		Potential,
		Age,
		Nationality,
		Condition,
		Morale,
		Chemistry,
		Value,
		Wage,
		Appearances,
		Goals,
		Assists,
		MoM,
		AvgRating,
		Yellow,
		Red,
		Attack,
		Defence,
		Contract,
		Status
	}

	private sealed class _003C_003Ec__DisplayClass32_0
	{
		public Transform child;

		public SquadList _003C_003E4__this;

		public _003C_003Ec__DisplayClass32_0()
		{
			throw null;
		}

		internal void _003CSetupHeadingToggleButtons_003Eb__0(bool _003Cp0_003E)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass34_0
	{
		public int playerID;

		public SquadList _003C_003E4__this;

		public _003C_003Ec__DisplayClass34_0()
		{
			throw null;
		}

		internal bool _003CSquadRowScreenSpecifics_003Eb__0(float[] x)
		{
			throw null;
		}

		internal void _003CSquadRowScreenSpecifics_003Eb__1()
		{
			throw null;
		}

		internal void _003CSquadRowScreenSpecifics_003Eb__2()
		{
			throw null;
		}

		internal void _003CSquadRowScreenSpecifics_003Eb__3()
		{
			throw null;
		}

		internal void _003CSquadRowScreenSpecifics_003Eb__4()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass38_0
	{
		public int multiplyer;

		public _003C_003Ec__DisplayClass38_0()
		{
			throw null;
		}

		internal int _003CSortSquadByRating_003Eb__0(KeyValuePair<int, int> x, KeyValuePair<int, int> y)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass39_0
	{
		public int multiplyer;

		public _003C_003Ec__DisplayClass39_0()
		{
			throw null;
		}

		internal int _003CSortSquadByPosAndRating_003Eb__0(KeyValuePair<int, List<int>> x, KeyValuePair<int, List<int>> y)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass45_0
	{
		public int multiplyer;

		public _003C_003Ec__DisplayClass45_0()
		{
			throw null;
		}

		internal int _003CSquadSortRowsByString_003Eb__1(KeyValuePair<int, string> x, KeyValuePair<int, string> y)
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<int, bool> _003C_003E9__45_0;

		public static Func<int, bool> _003C_003E9__47_0;

		public static Func<int, bool> _003C_003E9__48_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal bool _003CSquadSortRowsByString_003Eb__45_0(int x)
		{
			throw null;
		}

		internal bool _003CSquadSortRowsByInt_003Eb__47_0(int x)
		{
			throw null;
		}

		internal bool _003CSquadSortRowsByPosRating_003Eb__48_0(int x)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass46_0
	{
		public List<int> Players;

		public int multiplyer;

		public _003C_003Ec__DisplayClass46_0()
		{
			throw null;
		}

		internal int _003CSquadSortRowsByStats_003Eb__0(KeyValuePair<int, float> x, KeyValuePair<int, float> y)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass46_1
	{
		public int i;

		public _003C_003Ec__DisplayClass46_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass46_1()
		{
			throw null;
		}

		internal bool _003CSquadSortRowsByStats_003Eb__1(float[] x)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass47_0
	{
		public int multiplyer;

		public _003C_003Ec__DisplayClass47_0()
		{
			throw null;
		}

		internal int _003CSquadSortRowsByInt_003Eb__1(KeyValuePair<int, int> x, KeyValuePair<int, int> y)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass49_0
	{
		public int playerID;

		public _003C_003Ec__DisplayClass49_0()
		{
			throw null;
		}

		internal bool _003CShowPlayerInfo_003Eb__0(float[] y)
		{
			throw null;
		}
	}

	private OnPlayerSelected _003CCallback_003Ek__BackingField;

	private GameObject screen;

	private GameObject panel;

	private short clubID;

	private GameObject SelectedRow;

	private int selectedPlayerID;

	private string selectedPhotoFileName;

	private bool drawPlayerImage;

	private int playerCount;

	private Dictionary<int, bool> firstTeamPlayers;

	private List<float[]> squadStats;

	private bool isOwnSquad;

	private bool isSquadModal;

	private bool[] isDrawn;

	private int currentScreen;

	private GameObject generalHeader;

	private GameObject statsHeader;

	private GameObject attrHeader;

	private GameObject contractHeader;

	public SortColumn LastSortType;

	public bool LastSortDir;

	public bool SortUsed;

	private readonly Dictionary<int, List<int>> infoToDisplay;

	public Dictionary<int, string> playerPhotoFileNames;

	public OnPlayerSelected Callback
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public SquadList(GameObject SquadScreen, GameObject screenPanel, int currScreen, bool ownTeam = true)
	{
		throw null;
	}

	public void PopulateFirstTeamPlayers(short clubID, List<int> players)
	{
		throw null;
	}

	private void populatePlayerStatsData(short clubID)
	{
		throw null;
	}

	public void DrawSquad(short clubID, byte sel = 1)
	{
		throw null;
	}

	private void SetupHeadingToggleButtons()
	{
		throw null;
	}

	private void SquadListScreenSpecifics()
	{
		throw null;
	}

	private void SquadRowScreenSpecifics(GameObject playerClone, int playerID)
	{
		throw null;
	}

	public void SelectPlayerRow(int playerID)
	{
		throw null;
	}

	public void DrawSquadRow(int playerID, GameObject playerClone, int clubID)
	{
		throw null;
	}

	public void ClearSquadList()
	{
		throw null;
	}

	public static List<KeyValuePair<int, int>> SortSquadByRating(List<int> Players, bool accending = true)
	{
		throw null;
	}

	public List<KeyValuePair<int, List<int>>> SortSquadByPosAndRating(List<int> Players, bool accending = true)
	{
		throw null;
	}

	public void SquadShowFirstTeam(GameObject numDisplay = null)
	{
		throw null;
	}

	public void SquadShowReserveTeam(GameObject numDisplay = null)
	{
		throw null;
	}

	public void SquadShowOnLoan(GameObject numDisplay = null)
	{
		throw null;
	}

	public void SquadShowPlayersInPos(int position, int playerID)
	{
		throw null;
	}

	public void SortByLineup()
	{
		throw null;
	}

	public void SquadSortRowsByString(bool accending, SortColumn column)
	{
		throw null;
	}

	public void SquadSortRowsByStats(bool accending, SortColumn column)
	{
		throw null;
	}

	public void SquadSortRowsByInt(bool accending, SortColumn column)
	{
		throw null;
	}

	public void SquadSortRowsByPosRating(bool accending)
	{
		throw null;
	}

	public void ShowPlayerInfo(int infoType)
	{
		throw null;
	}

	public SortColumn GetSortColumn(string toggleName)
	{
		throw null;
	}

	public void SortPlayerRows(bool ascending, SortColumn column)
	{
		throw null;
	}

	public void ChangeSquadView(Dropdown squadViewDropDown)
	{
		throw null;
	}

	public void SetClubID(short clubid)
	{
		throw null;
	}

	public void SetSquadModalFlag(bool squadModal)
	{
		throw null;
	}

	public void SetPanel(GameObject newPanel)
	{
		throw null;
	}
}
