using System;
using System.Collections;
using System.Collections.Generic;
using CielaSpike;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ClubSearchScreen : MonoBehaviour
{
	private enum Column
	{
		None,
		Position,
		Value,
		Age,
		Nationality,
		Rating,
		PlayerName,
		ClubName,
		LeagueName
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static InputField.OnValidateInput _003C_003E9__22_0;

		public static UnityAction _003C_003E9__25_6;

		public static UnityAction _003C_003E9__25_7;

		public static UnityAction _003C_003E9__25_8;

		public static UnityAction _003C_003E9__25_9;

		public static UnityAction _003C_003E9__25_10;

		public static UnityAction _003C_003E9__25_11;

		public static UnityAction _003C_003E9__25_12;

		public static UnityAction _003C_003E9__25_13;

		public static UnityAction _003C_003E9__25_14;

		public static UnityAction _003C_003E9__25_15;

		public static UnityAction _003C_003E9__25_16;

		public static Func<KeyValuePair<short, Club>, short> _003C_003E9__44_0;

		public static Func<KeyValuePair<short, Club>, Club> _003C_003E9__44_1;

		public static Func<KeyValuePair<short, Club>, bool> _003C_003E9__44_2;

		public static Func<KeyValuePair<short, Club>, short> _003C_003E9__44_3;

		public static Func<KeyValuePair<short, Club>, Club> _003C_003E9__44_4;

		public static Func<short, short> _003C_003E9__48_0;

		public static Func<short, byte> _003C_003E9__48_1;

		public static Func<short, string> _003C_003E9__48_2;

		public static Func<short, string> _003C_003E9__48_3;

		public static Func<int, int> _003C_003E9__49_0;

		public static Func<int, float> _003C_003E9__49_1;

		public static Func<int, byte> _003C_003E9__49_2;

		public static Func<int, short> _003C_003E9__49_3;

		public static Func<int, int> _003C_003E9__49_4;

		public static Func<int, string> _003C_003E9__49_5;

		public static Func<int, string> _003C_003E9__49_6;

		public static Func<KeyValuePair<int, PlayerData>, bool> _003C_003E9__51_0;

		public static Func<KeyValuePair<int, PlayerData>, int> _003C_003E9__51_1;

		public static Func<KeyValuePair<int, PlayerData>, PlayerData> _003C_003E9__51_2;

		public static Func<KeyValuePair<int, PlayerData>, bool> _003C_003E9__52_0;

		public static Func<KeyValuePair<int, PlayerData>, int> _003C_003E9__52_1;

		public static Func<KeyValuePair<int, PlayerData>, PlayerData> _003C_003E9__52_2;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal char _003CsideBarSearch_003Eb__22_0(string input, int chardIndex, char addedChar)
		{
			throw null;
		}

		internal void _003CDrawClubSearchScreen_003Eb__25_6()
		{
			throw null;
		}

		internal void _003CDrawClubSearchScreen_003Eb__25_7()
		{
			throw null;
		}

		internal void _003CDrawClubSearchScreen_003Eb__25_8()
		{
			throw null;
		}

		internal void _003CDrawClubSearchScreen_003Eb__25_9()
		{
			throw null;
		}

		internal void _003CDrawClubSearchScreen_003Eb__25_10()
		{
			throw null;
		}

		internal void _003CDrawClubSearchScreen_003Eb__25_11()
		{
			throw null;
		}

		internal void _003CDrawClubSearchScreen_003Eb__25_12()
		{
			throw null;
		}

		internal void _003CDrawClubSearchScreen_003Eb__25_13()
		{
			throw null;
		}

		internal void _003CDrawClubSearchScreen_003Eb__25_14()
		{
			throw null;
		}

		internal void _003CDrawClubSearchScreen_003Eb__25_15()
		{
			throw null;
		}

		internal void _003CDrawClubSearchScreen_003Eb__25_16()
		{
			throw null;
		}

		internal short _003CgetCombinedResults_003Eb__44_0(KeyValuePair<short, Club> i)
		{
			throw null;
		}

		internal Club _003CgetCombinedResults_003Eb__44_1(KeyValuePair<short, Club> i)
		{
			throw null;
		}

		internal bool _003CgetCombinedResults_003Eb__44_2(KeyValuePair<short, Club> kvp)
		{
			throw null;
		}

		internal short _003CgetCombinedResults_003Eb__44_3(KeyValuePair<short, Club> i)
		{
			throw null;
		}

		internal Club _003CgetCombinedResults_003Eb__44_4(KeyValuePair<short, Club> i)
		{
			throw null;
		}

		internal short _003CSortClubTableByColumn_003Eb__48_0(short key)
		{
			throw null;
		}

		internal byte _003CSortClubTableByColumn_003Eb__48_1(short key)
		{
			throw null;
		}

		internal string _003CSortClubTableByColumn_003Eb__48_2(short key)
		{
			throw null;
		}

		internal string _003CSortClubTableByColumn_003Eb__48_3(short key)
		{
			throw null;
		}

		internal int _003CSortPlayerTableByColumn_003Eb__49_0(int key)
		{
			throw null;
		}

		internal float _003CSortPlayerTableByColumn_003Eb__49_1(int key)
		{
			throw null;
		}

		internal byte _003CSortPlayerTableByColumn_003Eb__49_2(int key)
		{
			throw null;
		}

		internal short _003CSortPlayerTableByColumn_003Eb__49_3(int key)
		{
			throw null;
		}

		internal int _003CSortPlayerTableByColumn_003Eb__49_4(int key)
		{
			throw null;
		}

		internal string _003CSortPlayerTableByColumn_003Eb__49_5(int key)
		{
			throw null;
		}

		internal string _003CSortPlayerTableByColumn_003Eb__49_6(int key)
		{
			throw null;
		}

		internal bool _003CdrawTransferList_003Eb__51_0(KeyValuePair<int, PlayerData> kvp)
		{
			throw null;
		}

		internal int _003CdrawTransferList_003Eb__51_1(KeyValuePair<int, PlayerData> i)
		{
			throw null;
		}

		internal PlayerData _003CdrawTransferList_003Eb__51_2(KeyValuePair<int, PlayerData> i)
		{
			throw null;
		}

		internal bool _003CdrawLoanList_003Eb__52_0(KeyValuePair<int, PlayerData> kvp)
		{
			throw null;
		}

		internal int _003CdrawLoanList_003Eb__52_1(KeyValuePair<int, PlayerData> i)
		{
			throw null;
		}

		internal PlayerData _003CdrawLoanList_003Eb__52_2(KeyValuePair<int, PlayerData> i)
		{
			throw null;
		}
	}

	private sealed class _003CDelaySideBarSearch_003Ed__23 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ClubSearchScreen _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			get
			{
				throw null;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				throw null;
			}
		}

		public _003CDelaySideBarSearch_003Ed__23(int _003C_003E1__state)
		{
			throw null;
		}

		void IDisposable.Dispose()
		{
			throw null;
		}

		private bool MoveNext()
		{
			throw null;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass25_0
	{
		public ClubSearchScreen _003C_003E4__this;

		public Transform container;

		public _003C_003Ec__DisplayClass25_0()
		{
			throw null;
		}

		internal void _003CDrawClubSearchScreen_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawClubSearchScreen_003Eb__1()
		{
			throw null;
		}

		internal void _003CDrawClubSearchScreen_003Eb__2()
		{
			throw null;
		}

		internal void _003CDrawClubSearchScreen_003Eb__3()
		{
			throw null;
		}

		internal void _003CDrawClubSearchScreen_003Eb__4()
		{
			throw null;
		}

		internal void _003CDrawClubSearchScreen_003Eb__5()
		{
			throw null;
		}
	}

	private sealed class _003Csearch_003Ed__42 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ClubSearchScreen _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			get
			{
				throw null;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				throw null;
			}
		}

		public _003Csearch_003Ed__42(int _003C_003E1__state)
		{
			throw null;
		}

		void IDisposable.Dispose()
		{
			throw null;
		}

		private bool MoveNext()
		{
			throw null;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw null;
		}
	}

	private sealed class _003CQuickSearch_003Ed__43 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ClubSearchScreen _003C_003E4__this;

		public string sideBarText;

		object IEnumerator<object>.Current
		{
			get
			{
				throw null;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				throw null;
			}
		}

		public _003CQuickSearch_003Ed__43(int _003C_003E1__state)
		{
			throw null;
		}

		void IDisposable.Dispose()
		{
			throw null;
		}

		private bool MoveNext()
		{
			throw null;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw null;
		}
	}

	private sealed class _003CgetCombinedResults_003Ed__44 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ClubSearchScreen _003C_003E4__this;

		public string sideBarText;

		object IEnumerator<object>.Current
		{
			get
			{
				throw null;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				throw null;
			}
		}

		public _003CgetCombinedResults_003Ed__44(int _003C_003E1__state)
		{
			throw null;
		}

		void IDisposable.Dispose()
		{
			throw null;
		}

		private bool MoveNext()
		{
			throw null;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw null;
		}
	}

	private sealed class _003CgetResults_003Ed__45 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ClubSearchScreen _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			get
			{
				throw null;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				throw null;
			}
		}

		public _003CgetResults_003Ed__45(int _003C_003E1__state)
		{
			throw null;
		}

		void IDisposable.Dispose()
		{
			throw null;
		}

		private bool MoveNext()
		{
			throw null;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass46_0
	{
		public ClubSearchScreen _003C_003E4__this;

		public Dictionary<int, PlayerData> results;

		public Transform searchResultsScreen;

		public Dictionary<short, Club> resultsClub;

		public _003C_003Ec__DisplayClass46_0()
		{
			throw null;
		}

		internal void _003CDrawQuickSearchResults_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawQuickSearchResults_003Eb__1()
		{
			throw null;
		}

		internal void _003CDrawQuickSearchResults_003Eb__2()
		{
			throw null;
		}

		internal void _003CDrawQuickSearchResults_003Eb__3()
		{
			throw null;
		}

		internal void _003CDrawQuickSearchResults_003Eb__4()
		{
			throw null;
		}

		internal void _003CDrawQuickSearchResults_003Eb__5()
		{
			throw null;
		}

		internal void _003CDrawQuickSearchResults_003Eb__6()
		{
			throw null;
		}

		internal void _003CDrawQuickSearchResults_003Eb__7()
		{
			throw null;
		}

		internal void _003CDrawQuickSearchResults_003Eb__8()
		{
			throw null;
		}

		internal void _003CDrawQuickSearchResults_003Eb__9()
		{
			throw null;
		}

		internal void _003CDrawQuickSearchResults_003Eb__10()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass46_1
	{
		public int playerID;

		public _003C_003Ec__DisplayClass46_1()
		{
			throw null;
		}

		internal void _003CDrawQuickSearchResults_003Eb__11()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass46_2
	{
		public short clubID;

		public _003C_003Ec__DisplayClass46_2()
		{
			throw null;
		}

		internal void _003CDrawQuickSearchResults_003Eb__12()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass47_0
	{
		public ClubSearchScreen _003C_003E4__this;

		public Dictionary<int, PlayerData> results;

		public Transform searchResultsScreen;

		public _003C_003Ec__DisplayClass47_0()
		{
			throw null;
		}

		internal void _003CDrawCategorySearchResults_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawCategorySearchResults_003Eb__1()
		{
			throw null;
		}

		internal void _003CDrawCategorySearchResults_003Eb__2()
		{
			throw null;
		}

		internal void _003CDrawCategorySearchResults_003Eb__3()
		{
			throw null;
		}

		internal void _003CDrawCategorySearchResults_003Eb__4()
		{
			throw null;
		}

		internal void _003CDrawCategorySearchResults_003Eb__5()
		{
			throw null;
		}

		internal void _003CDrawCategorySearchResults_003Eb__6()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass47_1
	{
		public int playerID;

		public _003C_003Ec__DisplayClass47_1()
		{
			throw null;
		}

		internal void _003CDrawCategorySearchResults_003Eb__7()
		{
			throw null;
		}
	}

	private static Dictionary<int, CountryData> nationalityList;

	private static Dictionary<int, LeagueData> leagueList;

	private static Dictionary<int, Club> clubList;

	private List<int> playersAlreadyAdded;

	public static PlayerSearch playerSearch;

	public static int[] selectedAmount;

	public static bool searching;

	private Dictionary<int, PlayerData> resultsPlayers;

	private Dictionary<short, Club> resultsClubs;

	private IEnumerator runResults;

	private Task task;

	public bool sideBarSearchActived;

	public string sideBarSearchInput;

	public static string unselectedColour;

	public static string selectedColour;

	public static ClubSearchScreen Instance;

	private Column lastPlayerColumnNameThatWasSorted;

	private Column lastClubColumnNameThatWasSorted;

	private bool sortClubTableAscending;

	private bool sortPlayerTableAscending;

	public void Awake()
	{
		throw null;
	}

	public void sideBarSearch(string sideBarSearchInput)
	{
		throw null;
	}

	private IEnumerator DelaySideBarSearch()
	{
		throw null;
	}

	public void backToSearchScreen()
	{
		throw null;
	}

	public void DrawClubSearchScreen()
	{
		throw null;
	}

	public void SetPositionToSearch(int position, GameObject btn)
	{
		throw null;
	}

	public void SetRoleToSearch(int role, string roleName)
	{
		throw null;
	}

	public void SetNatToSearch(int associd)
	{
		throw null;
	}

	public void SetCountryToSearch(int associd)
	{
		throw null;
	}

	public void SetLeagueIdToSearch(int leagueId, string leagueName = null)
	{
		throw null;
	}

	public void SetClubIdToSearch(int clubId, string clubName)
	{
		throw null;
	}

	public void SetRatingToSearch(int minRat, int maxRat)
	{
		throw null;
	}

	public void SetAgeToSearch(int minA, int maxA)
	{
		throw null;
	}

	public void SetValueToSearch(int minA, int maxA)
	{
		throw null;
	}

	public void SetTransferStatusToSearch(eTransferSearchStatus status)
	{
		throw null;
	}

	public void SetContractLengthToSearch(Constants.SearchEnquiry searchReq)
	{
		throw null;
	}

	public void SetContractLengthToSearch(int min, int max)
	{
		throw null;
	}

	public void ResetSelectedPositions()
	{
		throw null;
	}

	public void PopulateLeagues(int associd)
	{
		throw null;
	}

	public void PopulateClubs(LeagueData league)
	{
		throw null;
	}

	public void ToggleButtons(bool toggle)
	{
		throw null;
	}

	public IEnumerator search()
	{
		throw null;
	}

	public IEnumerator QuickSearch(string sideBarText = null)
	{
		throw null;
	}

	protected IEnumerator getCombinedResults(string sideBarText = null)
	{
		throw null;
	}

	protected IEnumerator getResults()
	{
		throw null;
	}

	private void DrawQuickSearchResults(Dictionary<short, Club> resultsClub, Dictionary<int, PlayerData> results)
	{
		throw null;
	}

	private void DrawCategorySearchResults(Dictionary<int, PlayerData> results)
	{
		throw null;
	}

	private void SortClubTableByColumn(Column columnName, Dictionary<short, Club> results, Transform searchResultsScreen)
	{
		throw null;
	}

	private void SortPlayerTableByColumn(Column columnName, Dictionary<int, PlayerData> results, Transform searchResultsScreen)
	{
		throw null;
	}

	public void ResetSearch()
	{
		throw null;
	}

	public void drawTransferList()
	{
		throw null;
	}

	public void drawLoanList()
	{
		throw null;
	}

	public bool checkPositions(int playerID, string pos)
	{
		throw null;
	}

	public ClubSearchScreen()
	{
		throw null;
	}

	static ClubSearchScreen()
	{
		throw null;
	}
}
