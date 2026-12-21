using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MatchReportScreen : MonoBehaviour
{
	private enum MatchReportTabs
	{
		Overview,
		TeamStats,
		Lineups,
		PlayerStats
	}

	private enum MatchEventType
	{
		Goal,
		Assist,
		Injury,
		YellowCard,
		RedCard,
		Sub
	}

	private enum MatchReportTeam
	{
		Home,
		Away
	}

	private sealed class _003C_003Ec__DisplayClass38_0
	{
		public MatchReportScreen _003C_003E4__this;

		public Color buttonUnselected;

		public Color buttonSelected;

		public _003C_003Ec__DisplayClass38_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass38_1
	{
		public MatchReportTabs tab;

		public _003C_003Ec__DisplayClass38_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass38_1()
		{
			throw null;
		}

		internal void _003CInitMatchReportScreen_003Eb__0()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static UnityAction _003C_003E9__41_1;

		public static Comparison<int[]> _003C_003E9__53_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CDrawMatchReport_003Eb__41_1()
		{
			throw null;
		}

		internal int _003CFillFixtureData_003Eb__53_0(int[] a, int[] b)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass43_0
	{
		public int playerID;

		public _003C_003Ec__DisplayClass43_0()
		{
			throw null;
		}

		internal void _003CDrawHomeLineup_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass44_0
	{
		public int playerID;

		public _003C_003Ec__DisplayClass44_0()
		{
			throw null;
		}

		internal void _003CDrawAwayLineup_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass45_0
	{
		public int playerID;

		public _003C_003Ec__DisplayClass45_0()
		{
			throw null;
		}

		internal void _003CDrawSubs_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass47_0
	{
		public int playerID;

		public _003C_003Ec__DisplayClass47_0()
		{
			throw null;
		}

		internal void _003CDrawManOfMatch_003Eb__0()
		{
			throw null;
		}
	}

	public Sprite goalIcon;

	public Sprite assistIcon;

	public Sprite yellowCardIcon;

	public Sprite redCardIcon;

	public Sprite injuryIcon;

	public Sprite subIcon;

	public bool isModal;

	private MatchReportTabs CurrentTab;

	private Fixture fixture;

	private FixtureHelper fixtureHelper;

	private GameObject scorePanel;

	private GameObject homeTeamStats;

	private GameObject awayTeamStats;

	private GameObject lineupPlayerRow;

	private Button continueBtn;

	private GameObject HeaderTabs;

	private Button homeHelperBtn;

	private Dictionary<MatchReportTabs, Button> TabButtons;

	private Dictionary<MatchReportTabs, GameObject> TabContents;

	private GameObject continueBtnDiabled;

	public GameObject gameCanvasDesktop;

	public GameObject overlayCanvasDesktop;

	private GameObject matchEventsContainer;

	private Dictionary<int, MatchReportPlayer> homePlayers;

	private Dictionary<int, MatchReportPlayer> awayPlayers;

	private List<int[]> matchEvents;

	private const int MATCH_STATS_TAB = 1;

	private const int AWAY_STATS_TAB = 2;

	private const int HOME_STATS_TAB = 3;

	private const byte numCols = 7;

	private const byte numRows = 9;

	private FixtureKitHelper fixtureKitHelper;

	private MatchReportSponsor matchReportSponsor;

	private bool ShowAd;

	private byte currentFormationID;

	public void Update()
	{
		throw null;
	}

	public void InitMatchReportScreen(bool modal = false)
	{
		throw null;
	}

	private void DrawScorePanel(Fixture fix)
	{
		throw null;
	}

	private void DrawCompDetailsPanel(Fixture fix)
	{
		throw null;
	}

	public void DrawMatchReport(Fixture fix)
	{
		throw null;
	}

	private void DrawHomeLineup()
	{
		throw null;
	}

	private void DrawAwayLineup()
	{
		throw null;
	}

	private void DrawSubs(GameObject container, FixturePlayer[] _Lineup, MatchReportTeam team)
	{
		throw null;
	}

	private void DrawAggPenPanel()
	{
		throw null;
	}

	private void DrawManOfMatch()
	{
		throw null;
	}

	private void DrawMatchEventsTimeline()
	{
		throw null;
	}

	private void DrawOverviewTab()
	{
		throw null;
	}

	private void DrawMatchStats()
	{
		throw null;
	}

	private void DrawMatchEvents()
	{
		throw null;
	}

	private void SwitchTabs(MatchReportTabs selectedTab)
	{
		throw null;
	}

	private void FillFixtureData()
	{
		throw null;
	}

	private void DrawPlayerRatings()
	{
		throw null;
	}

	private void DrawTeamsRatings(MatchReportTeam team, GameObject container)
	{
		throw null;
	}

	private int SwitchPosXFormationData(int posX)
	{
		throw null;
	}

	public MatchReportScreen()
	{
		throw null;
	}

	private void _003CDrawMatchReport_003Eb__41_0()
	{
		throw null;
	}
}
