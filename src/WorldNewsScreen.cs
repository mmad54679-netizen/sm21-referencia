using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class WorldNewsScreen : MonoBehaviour
{
	public enum NewsFeedTabs
	{
		LatestNews,
		Stats,
		Transfers
	}

	private sealed class _003C_003Ec__DisplayClass20_0
	{
		public int playerID;

		public _003C_003Ec__DisplayClass20_0()
		{
			throw null;
		}

		internal void _003CDrawPlayerHeadline_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass23_0
	{
		public Message msg;

		public _003C_003Ec__DisplayClass23_0()
		{
			throw null;
		}

		internal void _003CSetButton_003Eb__2()
		{
			throw null;
		}

		internal void _003CSetButton_003Eb__3()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass23_1
	{
		public int month;

		public List<int> nominations;

		public _003C_003Ec__DisplayClass23_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass23_1()
		{
			throw null;
		}

		internal void _003CSetButton_003Eb__4()
		{
			throw null;
		}

		internal void _003CSetButton_003Eb__5()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static UnityAction _003C_003E9__23_0;

		public static UnityAction _003C_003E9__23_1;

		public static Func<KeyValuePair<int, StatContainer>, int> _003C_003E9__25_0;

		public static Func<KeyValuePair<int, StatContainer>, bool> _003C_003E9__25_1;

		public static Func<KeyValuePair<int, StatContainer>, int> _003C_003E9__25_2;

		public static Func<KeyValuePair<int, StatContainer>, StatContainer> _003C_003E9__25_3;

		public static Func<KeyValuePair<int, StatContainer>, int> _003C_003E9__25_4;

		public static Func<KeyValuePair<int, StatContainer>, bool> _003C_003E9__25_5;

		public static Func<KeyValuePair<int, StatContainer>, int> _003C_003E9__25_6;

		public static Func<KeyValuePair<int, StatContainer>, StatContainer> _003C_003E9__25_7;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CSetButton_003Eb__23_0()
		{
			throw null;
		}

		internal void _003CSetButton_003Eb__23_1()
		{
			throw null;
		}

		internal int _003CLoadStatisticsDataIfRequired_003Eb__25_0(KeyValuePair<int, StatContainer> x)
		{
			throw null;
		}

		internal bool _003CLoadStatisticsDataIfRequired_003Eb__25_1(KeyValuePair<int, StatContainer> x)
		{
			throw null;
		}

		internal int _003CLoadStatisticsDataIfRequired_003Eb__25_2(KeyValuePair<int, StatContainer> x)
		{
			throw null;
		}

		internal StatContainer _003CLoadStatisticsDataIfRequired_003Eb__25_3(KeyValuePair<int, StatContainer> x)
		{
			throw null;
		}

		internal int _003CLoadStatisticsDataIfRequired_003Eb__25_4(KeyValuePair<int, StatContainer> x)
		{
			throw null;
		}

		internal bool _003CLoadStatisticsDataIfRequired_003Eb__25_5(KeyValuePair<int, StatContainer> x)
		{
			throw null;
		}

		internal int _003CLoadStatisticsDataIfRequired_003Eb__25_6(KeyValuePair<int, StatContainer> x)
		{
			throw null;
		}

		internal StatContainer _003CLoadStatisticsDataIfRequired_003Eb__25_7(KeyValuePair<int, StatContainer> x)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass24_0
	{
		public short clubID1;

		public short clubID2;

		public _003C_003Ec__DisplayClass24_0()
		{
			throw null;
		}

		internal void _003CDrawClubs_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawClubs_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass31_0
	{
		public Transfer transfer;

		public _003C_003Ec__DisplayClass31_0()
		{
			throw null;
		}

		internal void _003CPopulateTopTransfersPanel_003Eb__0()
		{
			throw null;
		}
	}

	private NewsFeedTabs currentlySelectedTab;

	private Dictionary<NewsFeedTabs, Transform> tabButtons;

	private Dictionary<NewsFeedTabs, Transform> tabContents;

	private Dictionary<int, StatContainer> topGoalScorers;

	private Dictionary<int, StatContainer> topAssistPlayers;

	private List<Transfer> transferStats;

	private DateTime? lastStatisticsDataLoadTime;

	private DateTime? lastTransfersDataLoadTime;

	public void Awake()
	{
		throw null;
	}

	private static void DeleteAtIndex(int index)
	{
		throw null;
	}

	public static void DeleteAllMessages()
	{
		throw null;
	}

	private void InitialiseTabs()
	{
		throw null;
	}

	private void SwitchTabs(NewsFeedTabs selectedTab)
	{
		throw null;
	}

	public static void Refresh()
	{
		throw null;
	}

	public void DrawNewsScreen(bool updateReadCount = false)
	{
		throw null;
	}

	private void DisplayMessage(Message msg, Transform parent, int index, bool updateRead)
	{
		throw null;
	}

	private bool CheckIfAwardMessage(MessageID ID)
	{
		throw null;
	}

	public void UpdateOverviewBlob()
	{
		throw null;
	}

	private void UpdateMessagesBlob(bool unopenedMessage, GameObject messageBlob)
	{
		throw null;
	}

	private void DrawPlayerHeadline(Message msg, Transform parent, int index)
	{
		throw null;
	}

	private void DrawCompetitionHeadline(Message msg, Transform parent, int index)
	{
		throw null;
	}

	private void DrawAwardHeadline(Message msg, Transform parent, int index)
	{
		throw null;
	}

	private void SetButton(GameObject button, Message msg)
	{
		throw null;
	}

	private void DrawClubs(short clubID1, short clubID2, GameObject row)
	{
		throw null;
	}

	private void LoadStatisticsDataIfRequired()
	{
		throw null;
	}

	private void LoadTransfersDataIfRequired()
	{
		throw null;
	}

	public void DrawStatsPageIfSelectedTab()
	{
		throw null;
	}

	private void DrawStatsPage()
	{
		throw null;
	}

	public void DrawTransfersPageIfSelectedTab()
	{
		throw null;
	}

	private void DrawTransfersPage()
	{
		throw null;
	}

	private void PopulateTopTransfersPanel(Transform panel, List<Transfer> transfers)
	{
		throw null;
	}

	public WorldNewsScreen()
	{
		throw null;
	}

	private void _003CInitialiseTabs_003Eb__12_0()
	{
		throw null;
	}

	private void _003CInitialiseTabs_003Eb__12_1()
	{
		throw null;
	}

	private void _003CInitialiseTabs_003Eb__12_2()
	{
		throw null;
	}
}
