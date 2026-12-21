using System.Collections.Generic;
using SQLite4Unity3d;

public class SQLiteService
{
	private int _003CSlotNumber_003Ek__BackingField;

	private SQLiteConnection _003CdbConnection_003Ek__BackingField;

	private GameDisciplinaryEventTbl _003CgameDisciplinaryEventTbl_003Ek__BackingField;

	private GameInjuryEventTbl _003CgameInjuryEventTbl_003Ek__BackingField;

	private GameSubEventTbl _003CgameSubEventTbl_003Ek__BackingField;

	private GameGoalEventTbl _003CgameGoalEventTbl_003Ek__BackingField;

	private GameAssistEventTbl _003CgameAssistEventTbl_003Ek__BackingField;

	private FixtureTbl _003CfixtureTbl_003Ek__BackingField;

	private FixtureClubTbl _003CfixtureClubTbl_003Ek__BackingField;

	private List<int> _003CPlayerStaticAdd_003Ek__BackingField;

	private List<int> _003CPlayerStaticUpdate_003Ek__BackingField;

	private PlayerStaticTbl _003CplayerStaticDataTbl_003Ek__BackingField;

	private CareerItemTbl _003CcareerTbl_003Ek__BackingField;

	private PlayerAwardTbl _003CplayerAwardTbl_003Ek__BackingField;

	private PlayerInjuryTbl _003CplayerInjuryTbl_003Ek__BackingField;

	private PlayerInjuryHistoryTbl _003CplayerInjuryHistoryTbl_003Ek__BackingField;

	private RetiredPlayerTbl _003CretiredPlayerTbl_003Ek__BackingField;

	private BidTbl _003CbidTbl_003Ek__BackingField;

	private ContractInfoTbl _003CcontractInfoTbl_003Ek__BackingField;

	private LoanProfileTbl _003CloanProfileTbl_003Ek__BackingField;

	private RatingBandingGroupTbl _003CratingBandingGroupTbl_003Ek__BackingField;

	private SquadProfileTbl _003CsquadProfileTbl_003Ek__BackingField;

	private TransferHistoryTbl _003CtransferHistoryTbl_003Ek__BackingField;

	private TransferProfileTbl _003CtransferProfileTbl_003Ek__BackingField;

	private FreeAgentTbl _003CfreeAgentTbl_003Ek__BackingField;

	internal BestTeamAwardTbl bestTeamAwardTbl;

	internal TrainingDrillsLogTbl trainingDrillsTbl;

	private int SlotNumber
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

	private SQLiteConnection dbConnection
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

	internal GameDisciplinaryEventTbl gameDisciplinaryEventTbl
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

	internal GameInjuryEventTbl gameInjuryEventTbl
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

	internal GameSubEventTbl gameSubEventTbl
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

	internal GameGoalEventTbl gameGoalEventTbl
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

	internal GameAssistEventTbl gameAssistEventTbl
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

	internal FixtureTbl fixtureTbl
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

	internal FixtureClubTbl fixtureClubTbl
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

	internal List<int> PlayerStaticAdd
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

	internal List<int> PlayerStaticUpdate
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

	private PlayerStaticTbl playerStaticDataTbl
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

	internal CareerItemTbl careerTbl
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

	internal PlayerAwardTbl playerAwardTbl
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

	internal PlayerInjuryTbl playerInjuryTbl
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

	internal PlayerInjuryHistoryTbl playerInjuryHistoryTbl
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

	internal RetiredPlayerTbl retiredPlayerTbl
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

	internal BidTbl bidTbl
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

	internal ContractInfoTbl contractInfoTbl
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

	internal LoanProfileTbl loanProfileTbl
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

	internal RatingBandingGroupTbl ratingBandingGroupTbl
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

	internal SquadProfileTbl squadProfileTbl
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

	internal TransferHistoryTbl transferHistoryTbl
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

	internal TransferProfileTbl transferProfileTbl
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

	internal FreeAgentTbl freeAgentTbl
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

	internal void Start(int slotNumber)
	{
		throw null;
	}

	internal void OpenConnection(int slotNumber)
	{
		throw null;
	}

	internal void CloseConnection()
	{
		throw null;
	}

	internal void CloseConnectionWithGarbageCollection()
	{
		throw null;
	}

	public void BeginTransaction()
	{
		throw null;
	}

	public void EndTransaction()
	{
		throw null;
	}

	private void CreateDB()
	{
		throw null;
	}

	private void CreateTransferTables()
	{
		throw null;
	}

	private void CreatePlayerTables()
	{
		throw null;
	}

	public void CreateInjuryTbl()
	{
		throw null;
	}

	internal void CreateFixtureTables()
	{
		throw null;
	}

	private void DeleteFixtureTables()
	{
		throw null;
	}

	public void RemoveAllSingleSeasonData()
	{
		throw null;
	}

	private bool OpenSQLite(string databaseName)
	{
		throw null;
	}

	public void DeleteDB(int slotNumber)
	{
		throw null;
	}

	public void CopyDB(int sourceSlot, int destSlot)
	{
		throw null;
	}

	public void SaveDBToTemp()
	{
		throw null;
	}

	internal void Persist()
	{
		throw null;
	}

	internal void RestoreAll()
	{
		throw null;
	}

	public void Add(eSQLiteTbl eSqLiteTbl, TransferProfileData transferProfileData, short clubId, bool isOriginal)
	{
		throw null;
	}

	public bool Add(eSQLiteTbl eSqLiteTbl, Transfer _transfer)
	{
		throw null;
	}

	public SQLiteService()
	{
		throw null;
	}
}
