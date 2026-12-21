using System;
using System.Collections.Generic;

public class TacticsController
{
	public enum TacticSwapType
	{
		Lineup,
		LineupSub,
		SubLineup,
		LineupSquad,
		SquadLineup,
		SubSquad,
		SquadSub,
		Sub,
		Squad
	}

	public enum TacticsInstructionRole
	{
		NONE,
		CAPTAIN,
		PEN_TAKER,
		FK_LEFT,
		FK_RIGHT,
		CORNER_LEFT,
		CORNER_RIGHT
	}

	public enum TacticsUsage
	{
		LINEUP,
		SUB,
		SQUAD,
		ROLES
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<int, bool> _003C_003E9__41_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal bool _003CInitMainSceneTactics_003Eb__41_0(int i)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass44_0
	{
		public int i;

		public TacticsController _003C_003E4__this;

		public _003C_003Ec__DisplayClass44_0()
		{
			throw null;
		}

		internal bool _003CConfirmedTactics_003Eb__1(TacticsPlayer p)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass50_0
	{
		public int playerID;

		public _003C_003Ec__DisplayClass50_0()
		{
			throw null;
		}

		internal bool _003CSetPlayerYellowCards_003Eb__0(TacticsPlayer i)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass51_0
	{
		public int playerID;

		public _003C_003Ec__DisplayClass51_0()
		{
			throw null;
		}

		internal bool _003CSetPlayerToSentOff_003Eb__0(TacticsPlayer i)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass52_0
	{
		public int playerID;

		public _003C_003Ec__DisplayClass52_0()
		{
			throw null;
		}

		internal bool _003CSetPlayerInjured_003Eb__0(TacticsPlayer i)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass72_0
	{
		public TacticsInstructionRole role;

		public int playerID;

		public _003C_003Ec__DisplayClass72_0()
		{
			throw null;
		}

		internal bool _003CAddInstructionRole_003Eb__0(TacticsPlayer i)
		{
			throw null;
		}

		internal bool _003CAddInstructionRole_003Eb__1(TacticsPlayer i)
		{
			throw null;
		}

		internal bool _003CAddInstructionRole_003Eb__2(TacticsPlayer i)
		{
			throw null;
		}
	}

	public static TacticsController Instance;

	private byte formationID;

	private byte widthStyle;

	private float mentalityValue;

	private float backlineValue;

	private int captainPlayerID;

	private int captainLineupIndex;

	private int penaltyPlayerID;

	private int penaltyLineupIndex;

	private int freeKickLeftPlayerID;

	private int freeKickLeftLineupIndex;

	private int freeKickRightPlayerID;

	private int freeKickRightLineupIndex;

	private int cornerLeftPlayerID;

	private int cornerLeftLineupIndex;

	private int cornerRightPlayerID;

	private int cornerRightLineupIndex;

	public cTactics MainSceneTactics;

	public cPlayerStats[] MatchPlayerStats;

	public cTactics MatchTactics;

	public cTactics MatchPlayerIdTactics;

	public cTactics ModifiedMatchTactics;

	public cTactics ModifiedMatchPlayerIdTactics;

	public static bool IsMatchTactics;

	public List<int> squadPlayers;

	private List<int> subPlayers;

	private int subsUsed;

	private int pendingSubCount;

	private List<int> pendingSubs;

	public List<TacticsPlayer> TacticsPlayers;

	public TacticsScreen tacticsScreen;

	public TacticsInstructionsScreen tacticsInstructionScreen;

	public static bool ReInitialise;

	public static bool TacticsPending;

	public NextFixtureInfo NextFixture;

	public cTactics GetTacticsReference()
	{
		throw null;
	}

	public cTactics GetPlayerIDTactics()
	{
		throw null;
	}

	public static TacticsController GetInstance()
	{
		throw null;
	}

	public void InitMainSceneTactics()
	{
		throw null;
	}

	public void InitMatchTactics(cTactics matchTactics, cPlayerStats[] playerStats)
	{
		throw null;
	}

	public void UpdateAllPlayersMatchStats()
	{
		throw null;
	}

	public void ConfirmedTactics()
	{
		throw null;
	}

	public void CancelTactics()
	{
		throw null;
	}

	public bool MatchTacticsChanged()
	{
		throw null;
	}

	public float GetTotalTeamCohesion()
	{
		throw null;
	}

	private bool SubsLeft()
	{
		throw null;
	}

	private bool PendingSubsLeft()
	{
		throw null;
	}

	public void SetPlayerYellowCards(int playerID)
	{
		throw null;
	}

	public void SetPlayerToSentOff(int playerID)
	{
		throw null;
	}

	public void SetPlayerInjured(int playerID)
	{
		throw null;
	}

	public void SetFormationID(int formationID)
	{
		throw null;
	}

	private void SetupInstructionRoles()
	{
		throw null;
	}

	public List<Tactics.PlayerRoles> GetPlayerRoles(int lineupIndex)
	{
		throw null;
	}

	public List<Tactics.PlayerRoles> GetUpdatedPlayerRoles(int lineupIndex)
	{
		throw null;
	}

	public List<TacticsInstructionRole> GetInstructionRoles(int playerID)
	{
		throw null;
	}

	public void AssignInstructionRole(TacticsInstructionRole role, int lineupIndex)
	{
		throw null;
	}

	public int GetPlayerRoleIndex(int lineupIndex)
	{
		throw null;
	}

	public void SetPlayerRole(int lineupIndex, int roleIndex)
	{
		throw null;
	}

	private byte GetPlayerInstructionIndex(TacticsInstructionRole role)
	{
		throw null;
	}

	private int GetPlayerInstructionID(TacticsInstructionRole role)
	{
		throw null;
	}

	private void SetPlayerInstructionIndex(TacticsInstructionRole role, byte playerIx)
	{
		throw null;
	}

	private void SetPlayerInstructionID(TacticsInstructionRole role, int playerID)
	{
		throw null;
	}

	private TacticSwapType GetSwapType(TacticsUsage player1Area, TacticsUsage player2Area)
	{
		throw null;
	}

	public void SwapPlayer(TacticsPlayer player1, TacticsPlayer player2)
	{
		throw null;
	}

	private void AddPlayerToSquad(int addPlayerID, int removePlayerID)
	{
		throw null;
	}

	private void AddPlayerToLineup(int playerID, int lineupIndex)
	{
		throw null;
	}

	public bool SwapPlayersMatch(TacticsPlayer player1, TacticsPlayer player2)
	{
		throw null;
	}

	private void SwapInstructionRoleIndex(TacticsPlayer player1, TacticsPlayer player2)
	{
		throw null;
	}

	private void SwapInstructionRoles(TacticsPlayer player1, TacticsPlayer player2)
	{
		throw null;
	}

	private void AddInstructionRole(TacticsInstructionRole role, int playerID)
	{
		throw null;
	}

	private void SwapTacticsArea(TacticsPlayer player1, TacticsPlayer player2)
	{
		throw null;
	}

	private void SetTacticsAreas()
	{
		throw null;
	}

	public void AutoPickTeam()
	{
		throw null;
	}

	public static int SwitchPosXFormationData(int posX)
	{
		throw null;
	}

	public TacticsController()
	{
		throw null;
	}

	static TacticsController()
	{
		throw null;
	}

	private bool _003CConfirmedTactics_003Eb__44_0(int i)
	{
		throw null;
	}
}
