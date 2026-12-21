using System;
using System.Collections.Generic;
using UnityEngine;

public class ClubProfileScreen : MonoBehaviour
{
	public enum ClubTabs
	{
		Overview,
		Squad,
		Schedule,
		Transfers,
		Lineup,
		Stats
	}

	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public string clubName;

		public ClubProfileScreen _003C_003E4__this;

		public _003C_003Ec__DisplayClass12_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass12_1
	{
		public int takeoverPrice;

		public _003C_003Ec__DisplayClass12_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass12_1()
		{
			throw null;
		}

		internal void _003CFillTopInfo_003Eb__0()
		{
			throw null;
		}

		internal void _003CFillTopInfo_003Eb__1()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Action _003C_003E9__12_2;

		public static Func<Top3Players, int> _003C_003E9__13_0;

		public static Func<Top3Players, int> _003C_003E9__14_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CFillTopInfo_003Eb__12_2()
		{
			throw null;
		}

		internal int _003CFilllOverviewInfo_003Eb__13_0(Top3Players g)
		{
			throw null;
		}

		internal int _003CdrawNextMatch_003Eb__14_0(Top3Players g)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass13_0
	{
		public List<Top3Players> top3;

		public _003C_003Ec__DisplayClass13_0()
		{
			throw null;
		}

		internal void _003CFilllOverviewInfo_003Eb__1()
		{
			throw null;
		}

		internal void _003CFilllOverviewInfo_003Eb__2()
		{
			throw null;
		}

		internal void _003CFilllOverviewInfo_003Eb__3()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass14_0
	{
		public List<Top3Players> top3;

		public _003C_003Ec__DisplayClass14_0()
		{
			throw null;
		}

		internal void _003CdrawNextMatch_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass14_1
	{
		public int playerID;

		public _003C_003Ec__DisplayClass14_1()
		{
			throw null;
		}

		internal void _003CdrawNextMatch_003Eb__2()
		{
			throw null;
		}
	}

	private Dictionary<ClubTabs, GameObject> tabButtons;

	private static Dictionary<ClubTabs, GameObject> tabContent;

	private ClubTabs currentTab;

	private GameObject clubProfileNavBar;

	private GameObject clubProfileContent;

	private short clubID;

	private List<int> Top3Players;

	public int keyPlayer;

	public bool isModal;

	public void InitClubProfileScreen(short clubid, bool IsModal)
	{
		throw null;
	}

	private void InitNavBar()
	{
		throw null;
	}

	public void FillTopInfo()
	{
		throw null;
	}

	public void FilllOverviewInfo()
	{
		throw null;
	}

	public void drawNextMatch(GameObject LineUp)
	{
		throw null;
	}

	private int SwitchPosXFormationData(int posX)
	{
		throw null;
	}

	public void SwitchTab(ClubTabs selectedTab)
	{
		throw null;
	}

	public ClubProfileScreen()
	{
		throw null;
	}

	private void _003CInitNavBar_003Eb__11_0()
	{
		throw null;
	}

	private void _003CInitNavBar_003Eb__11_1()
	{
		throw null;
	}

	private void _003CInitNavBar_003Eb__11_2()
	{
		throw null;
	}

	private void _003CInitNavBar_003Eb__11_3()
	{
		throw null;
	}

	private void _003CInitNavBar_003Eb__11_4()
	{
		throw null;
	}

	private void _003CInitNavBar_003Eb__11_5()
	{
		throw null;
	}
}
