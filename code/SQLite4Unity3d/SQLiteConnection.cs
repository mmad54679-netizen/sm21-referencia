// namespace: SQLite4Unity3d
// kind: class
// source: dump.cs lines 552615-553110

public class SQLiteConnection : IDisposable // TypeDefIndex: 10955
{
	// Fields
	private bool _open; // 0x10
	private TimeSpan _busyTimeout; // 0x18
	private Dictionary<string, TableMapping> _mappings; // 0x20
	private Dictionary<string, TableMapping> _tables; // 0x28
	private Stopwatch _sw; // 0x30
	private TimeSpan _elapsed; // 0x38
	private int _transactionDepth; // 0x40
	private Random _rand; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xE48580 Offset: 0xE48580 VA: 0xE48580
	private IntPtr <Handle>k__BackingField; // 0x50
	internal static readonly IntPtr NullHandle; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xE48590 Offset: 0xE48590 VA: 0xE48590
	private string <DatabasePath>k__BackingField; // 0x58
	private static Dictionary<string, object> syncObjects; // 0x8
	[CompilerGeneratedAttribute] // RVA: 0xE485A0 Offset: 0xE485A0 VA: 0xE485A0
	private bool <Trace>k__BackingField; // 0x60
	[CompilerGeneratedAttribute] // RVA: 0xE485B0 Offset: 0xE485B0 VA: 0xE485B0
	private bool <TimeExecution>k__BackingField; // 0x61
	[CompilerGeneratedAttribute] // RVA: 0xE485C0 Offset: 0xE485C0 VA: 0xE485C0
	private SQLiteConnection.TraceHandler TraceEvent; // 0x68
	[CompilerGeneratedAttribute] // RVA: 0xE485D0 Offset: 0xE485D0 VA: 0xE485D0
	private SQLiteConnection.TimeExecutionHandler TimeExecutionEvent; // 0x70
	[CompilerGeneratedAttribute] // RVA: 0xE485E0 Offset: 0xE485E0 VA: 0xE485E0
	private bool <StoreDateTimeAsTicks>k__BackingField; // 0x78
	private static bool _preserveDuringLinkMagic; // 0x10

	// Properties
	public IntPtr Handle { get; set; }
	public string DatabasePath { get; set; }
	public bool Trace { get; set; }
	public bool TimeExecution { get; set; }
	public bool StoreDateTimeAsTicks { get; set; }
	public object SyncObject { get; }
	public TimeSpan BusyTimeout { get; set; }
	public IEnumerable<TableMapping> TableMappings { get; }
	public bool IsInTransaction { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE62968 Offset: 0xE62968 VA: 0xE62968
	// RVA: 0x1742CEC Offset: 0x1742CEC VA: 0x1742CEC
	public IntPtr get_Handle() { }

	[CompilerGeneratedAttribute] // RVA: 0xE62978 Offset: 0xE62978 VA: 0xE62978
	// RVA: 0x1742CF4 Offset: 0x1742CF4 VA: 0x1742CF4
	private void set_Handle(IntPtr value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE62988 Offset: 0xE62988 VA: 0xE62988
	// RVA: 0x1742CFC Offset: 0x1742CFC VA: 0x1742CFC
	public string get_DatabasePath() { }

	[CompilerGeneratedAttribute] // RVA: 0xE62998 Offset: 0xE62998 VA: 0xE62998
	// RVA: 0x1742D04 Offset: 0x1742D04 VA: 0x1742D04
	private void set_DatabasePath(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE629A8 Offset: 0xE629A8 VA: 0xE629A8
	// RVA: 0x1742D0C Offset: 0x1742D0C VA: 0x1742D0C
	public bool get_Trace() { }

	[CompilerGeneratedAttribute] // RVA: 0xE629B8 Offset: 0xE629B8 VA: 0xE629B8
	// RVA: 0x1742D14 Offset: 0x1742D14 VA: 0x1742D14
	public void set_Trace(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE629C8 Offset: 0xE629C8 VA: 0xE629C8
	// RVA: 0x1742D20 Offset: 0x1742D20 VA: 0x1742D20
	public bool get_TimeExecution() { }

	[CompilerGeneratedAttribute] // RVA: 0xE629D8 Offset: 0xE629D8 VA: 0xE629D8
	// RVA: 0x1742D28 Offset: 0x1742D28 VA: 0x1742D28
	public void set_TimeExecution(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE629E8 Offset: 0xE629E8 VA: 0xE629E8
	// RVA: 0x1742D34 Offset: 0x1742D34 VA: 0x1742D34
	public void add_TraceEvent(SQLiteConnection.TraceHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE629F8 Offset: 0xE629F8 VA: 0xE629F8
	// RVA: 0x1742DD8 Offset: 0x1742DD8 VA: 0x1742DD8
	public void remove_TraceEvent(SQLiteConnection.TraceHandler value) { }

	// RVA: 0x173FBB0 Offset: 0x173FBB0 VA: 0x173FBB0
	internal void InvokeTrace(string message) { }

	[CompilerGeneratedAttribute] // RVA: 0xE62A08 Offset: 0xE62A08 VA: 0xE62A08
	// RVA: 0x1743210 Offset: 0x1743210 VA: 0x1743210
	public void add_TimeExecutionEvent(SQLiteConnection.TimeExecutionHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE62A18 Offset: 0xE62A18 VA: 0xE62A18
	// RVA: 0x17432B4 Offset: 0x17432B4 VA: 0x17432B4
	public void remove_TimeExecutionEvent(SQLiteConnection.TimeExecutionHandler value) { }

	// RVA: 0x1743358 Offset: 0x1743358 VA: 0x1743358
	internal void InvokeTimeExecution(TimeSpan executionTime, TimeSpan totalExecutionTime) { }

	[CompilerGeneratedAttribute] // RVA: 0xE62A28 Offset: 0xE62A28 VA: 0xE62A28
	// RVA: 0x17435EC Offset: 0x17435EC VA: 0x17435EC
	public bool get_StoreDateTimeAsTicks() { }

	[CompilerGeneratedAttribute] // RVA: 0xE62A38 Offset: 0xE62A38 VA: 0xE62A38
	// RVA: 0x17435F4 Offset: 0x17435F4 VA: 0x17435F4
	private void set_StoreDateTimeAsTicks(bool value) { }

	// RVA: 0x1743600 Offset: 0x1743600 VA: 0x1743600
	public void .ctor(string databasePath, bool storeDateTimeAsTicks = False) { }

	// RVA: 0x174360C Offset: 0x174360C VA: 0x174360C
	public void .ctor(string databasePath, SQLiteOpenFlags openFlags, bool storeDateTimeAsTicks = False) { }

	// RVA: 0x1743A60 Offset: 0x1743A60 VA: 0x1743A60
	private static void .cctor() { }

	// RVA: 0x17437F4 Offset: 0x17437F4 VA: 0x17437F4
	private void mayCreateSyncObject(string databasePath) { }

	// RVA: 0x1741ED0 Offset: 0x1741ED0 VA: 0x1741ED0
	public object get_SyncObject() { }

	// RVA: 0x1743B28 Offset: 0x1743B28 VA: 0x1743B28
	public void EnableLoadExtension(int onoff) { }

	// RVA: 0x17438F4 Offset: 0x17438F4 VA: 0x17438F4
	private static byte[] GetNullTerminatedUtf8(string s) { }

	// RVA: 0x1743BAC Offset: 0x1743BAC VA: 0x1743BAC
	public TimeSpan get_BusyTimeout() { }

	// RVA: 0x17439A8 Offset: 0x17439A8 VA: 0x17439A8
	public void set_BusyTimeout(TimeSpan value) { }

	// RVA: 0x1743BB4 Offset: 0x1743BB4 VA: 0x1743BB4
	public IEnumerable<TableMapping> get_TableMappings() { }

	// RVA: 0x1743C9C Offset: 0x1743C9C VA: 0x1743C9C
	public TableMapping GetMapping(Type type, CreateFlags createFlags = 0) { }

	// RVA: -1 Offset: -1
	public TableMapping GetMapping<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2542E24 Offset: 0x2542E24 VA: 0x2542E24
	|-SQLiteConnection.GetMapping<object>
	*/

	// RVA: -1 Offset: -1
	public int DropTable<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C9C140 Offset: 0x1C9C140 VA: 0x1C9C140
	|-SQLiteConnection.DropTable<FixtureClubRec>
	|-SQLiteConnection.DropTable<FixtureRec>
	|-SQLiteConnection.DropTable<GameAssistEventRec>
	|-SQLiteConnection.DropTable<GameDisciplinaryEventRec>
	|-SQLiteConnection.DropTable<GameGoalEventRec>
	|-SQLiteConnection.DropTable<GameInjuryEventRec>
	|-SQLiteConnection.DropTable<GameSubEventRec>
	|-SQLiteConnection.DropTable<PlayerInjuryRec>
	|-SQLiteConnection.DropTable<object>
	*/

	// RVA: -1 Offset: -1
	public int CreateTable<T>(CreateFlags createFlags = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C9BDBC Offset: 0x1C9BDBC VA: 0x1C9BDBC
	|-SQLiteConnection.CreateTable<BestTeamAwardRec>
	|-SQLiteConnection.CreateTable<BidRec>
	|-SQLiteConnection.CreateTable<CareerItemRec>
	|-SQLiteConnection.CreateTable<ClubDataRec>
	|-SQLiteConnection.CreateTable<ClubKitStyleRec>
	|-SQLiteConnection.CreateTable<ConcernsClubStatusLogRec>
	|-SQLiteConnection.CreateTable<ConcernsContractWageLogRec>
	|-SQLiteConnection.CreateTable<ConcernsGameTimeLogRec>
	|-SQLiteConnection.CreateTable<ConcernsSquadStatusLogRec>
	|-SQLiteConnection.CreateTable<ContinentalCompScheduleRec>
	|-SQLiteConnection.CreateTable<ContinentalWinnersLogRec>
	|-SQLiteConnection.CreateTable<ContractInfoRec>
	|-SQLiteConnection.CreateTable<CupScheduleRec>
	|-SQLiteConnection.CreateTable<DisciplineLogRec>
	|-SQLiteConnection.CreateTable<DivisionPromRelegLogRec>
	|-SQLiteConnection.CreateTable<FixtureClubRec>
	|-SQLiteConnection.CreateTable<FixtureLogRec>
	|-SQLiteConnection.CreateTable<FixturePlayerRec>
	|-SQLiteConnection.CreateTable<FixtureRec>
	|-SQLiteConnection.CreateTable<FixtureStatsRec>
	|-SQLiteConnection.CreateTable<FreeAgentLogRec>
	|-SQLiteConnection.CreateTable<FreeAgentRec>
	|-SQLiteConnection.CreateTable<GameAssistEventRec>
	|-SQLiteConnection.CreateTable<GameDisciplinaryEventRec>
	|-SQLiteConnection.CreateTable<GameGoalEventRec>
	|-SQLiteConnection.CreateTable<GameInjuryEventRec>
	|-SQLiteConnection.CreateTable<GameSubEventRec>
	|-SQLiteConnection.CreateTable<GoalscorerLogRec>
	|-SQLiteConnection.CreateTable<InboxLogRec>
	|-SQLiteConnection.CreateTable<LeagueDataRec>
	|-SQLiteConnection.CreateTable<LeagueScheduleRec>
	|-SQLiteConnection.CreateTable<LoanProfileRec>
	|-SQLiteConnection.CreateTable<PlayerAwardRec>
	|-SQLiteConnection.CreateTable<PlayerHiddenDataLogRec>
	|-SQLiteConnection.CreateTable<PlayerInjuryHistoryRec>
	|-SQLiteConnection.CreateTable<PlayerInjuryLogRec>
	|-SQLiteConnection.CreateTable<PlayerInjuryRec>
	|-SQLiteConnection.CreateTable<PlayerLogRec>
	|-SQLiteConnection.CreateTable<PlayerPotentialLogRec>
	|-SQLiteConnection.CreateTable<PlayerRatingLogRec>
	|-SQLiteConnection.CreateTable<PlayerRatingTrainingLogRec>
	|-SQLiteConnection.CreateTable<PlayerRespawnLogRec>
	|-SQLiteConnection.CreateTable<PlayerRespawnRequestLogRec>
	|-SQLiteConnection.CreateTable<PlayerRespawnToLogRec>
	|-SQLiteConnection.CreateTable<PlayerRetireLogRec>
	|-SQLiteConnection.CreateTable<PlayerStaticRec>
	|-SQLiteConnection.CreateTable<PlayerTransferLogRec>
	|-SQLiteConnection.CreateTable<RatingBandRec>
	|-SQLiteConnection.CreateTable<RatingDeclineLogRec>
	|-SQLiteConnection.CreateTable<RetiredPlayerRec>
	|-SQLiteConnection.CreateTable<SaveHistoryRec>
	|-SQLiteConnection.CreateTable<SeasonEndRec>
	|-SQLiteConnection.CreateTable<SquadProfileRec>
	|-SQLiteConnection.CreateTable<SquadRoleLogRec>
	|-SQLiteConnection.CreateTable<SquadStatusLogRec>
	|-SQLiteConnection.CreateTable<StadiumBuildTimesRec>
	|-SQLiteConnection.CreateTable<StadiumBuildingRec>
	|-SQLiteConnection.CreateTable<StadiumPieceCapacitiesRec>
	|-SQLiteConnection.CreateTable<object>
	|-SQLiteConnection.CreateTable<TrainingDrillLogRec>
	|-SQLiteConnection.CreateTable<TransferHistoryRec>
	|-SQLiteConnection.CreateTable<TransferProfileRec>
	|-SQLiteConnection.CreateTable<TransferRec>
	|-SQLiteConnection.CreateTable<TransferTierRec>
	|-SQLiteConnection.CreateTable<TransferTransactionLogRec>
	|-SQLiteConnection.CreateTable<TransferTransactionsRec>
	|-SQLiteConnection.CreateTable<TransferWeeklyActivityLogRec>
	|-SQLiteConnection.CreateTable<TransferWindowLogRec>
	*/

	// RVA: 0x1744108 Offset: 0x1744108 VA: 0x1744108
	public int CreateTable(Type ty, CreateFlags createFlags = 0) { }

	// RVA: 0x1745160 Offset: 0x1745160 VA: 0x1745160
	public int CreateIndex(string indexName, string tableName, string[] columnNames, bool unique = False) { }

	// RVA: 0x1745380 Offset: 0x1745380 VA: 0x1745380
	public int CreateIndex(string indexName, string tableName, string columnName, bool unique = False) { }

	// RVA: 0x1745450 Offset: 0x1745450 VA: 0x1745450
	public int CreateIndex(string tableName, string columnName, bool unique = False) { }

	// RVA: 0x17454DC Offset: 0x17454DC VA: 0x17454DC
	public int CreateIndex(string tableName, string[] columnNames, bool unique = False) { }

	// RVA: -1 Offset: -1
	public void CreateIndex<T>(Expression<Func<T, object>> property, bool unique = False) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x188EE3C Offset: 0x188EE3C VA: 0x188EE3C
	|-SQLiteConnection.CreateIndex<object>
	*/

	// RVA: 0x1745578 Offset: 0x1745578 VA: 0x1745578
	public List<SQLiteConnection.ColumnInfo> GetTableInfo(string tableName) { }

	// RVA: 0x1744DA8 Offset: 0x1744DA8 VA: 0x1744DA8
	private void MigrateTable(TableMapping map) { }

	// RVA: 0x174568C Offset: 0x174568C VA: 0x174568C Slot: 5
	protected virtual SQLiteCommand NewCommand() { }

	// RVA: 0x17456EC Offset: 0x17456EC VA: 0x17456EC
	public SQLiteCommand CreateCommand(string cmdText, object[] ps) { }

	// RVA: 0x1744C48 Offset: 0x1744C48 VA: 0x1744C48
	public int Execute(string query, object[] args) { }

	// RVA: -1 Offset: -1
	public T ExecuteScalar<T>(string query, object[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x175C1A8 Offset: 0x175C1A8 VA: 0x175C1A8
	|-SQLiteConnection.ExecuteScalar<object>
	*/

	// RVA: -1 Offset: -1
	public List<T> Query<T>(string query, object[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C91444 Offset: 0x1C91444 VA: 0x1C91444
	|-SQLiteConnection.Query<SQLiteConnection.ColumnInfo>
	|-SQLiteConnection.Query<object>
	*/

	// RVA: -1 Offset: -1
	public IEnumerable<T> DeferredQuery<T>(string query, object[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x18DF1D0 Offset: 0x18DF1D0 VA: 0x18DF1D0
	|-SQLiteConnection.DeferredQuery<object>
	*/

	// RVA: 0x17457DC Offset: 0x17457DC VA: 0x17457DC
	public List<object> Query(TableMapping map, string query, object[] args) { }

	// RVA: 0x1745860 Offset: 0x1745860 VA: 0x1745860
	public IEnumerable<object> DeferredQuery(TableMapping map, string query, object[] args) { }

	// RVA: -1 Offset: -1
	public TableQuery<T> Table<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2542EBC Offset: 0x2542EBC VA: 0x2542EBC
	|-SQLiteConnection.Table<BestTeamAwardRec>
	|-SQLiteConnection.Table<BidRec>
	|-SQLiteConnection.Table<CareerItemRec>
	|-SQLiteConnection.Table<ClubDataRec>
	|-SQLiteConnection.Table<ClubKitStyleRec>
	|-SQLiteConnection.Table<ContinentalCompScheduleRec>
	|-SQLiteConnection.Table<ContractInfoRec>
	|-SQLiteConnection.Table<CupScheduleRec>
	|-SQLiteConnection.Table<FixtureClubRec>
	|-SQLiteConnection.Table<FixturePlayerRec>
	|-SQLiteConnection.Table<FixtureRec>
	|-SQLiteConnection.Table<FreeAgentRec>
	|-SQLiteConnection.Table<GameAssistEventRec>
	|-SQLiteConnection.Table<GameDisciplinaryEventRec>
	|-SQLiteConnection.Table<GameGoalEventRec>
	|-SQLiteConnection.Table<GameInjuryEventRec>
	|-SQLiteConnection.Table<GameSubEventRec>
	|-SQLiteConnection.Table<LeagueDataRec>
	|-SQLiteConnection.Table<LeagueScheduleRec>
	|-SQLiteConnection.Table<LoanProfileRec>
	|-SQLiteConnection.Table<PlayerAwardRec>
	|-SQLiteConnection.Table<PlayerInjuryRec>
	|-SQLiteConnection.Table<PlayerStaticRec>
	|-SQLiteConnection.Table<RatingBandRec>
	|-SQLiteConnection.Table<RetiredPlayerRec>
	|-SQLiteConnection.Table<SquadProfileRec>
	|-SQLiteConnection.Table<StadiumBuildTimesRec>
	|-SQLiteConnection.Table<StadiumBuildingRec>
	|-SQLiteConnection.Table<StadiumPieceCapacitiesRec>
	|-SQLiteConnection.Table<SuperCupEntrantDataRec>
	|-SQLiteConnection.Table<object>
	|-SQLiteConnection.Table<TransferHistoryRec>
	|-SQLiteConnection.Table<TransferProfileRec>
	|-SQLiteConnection.Table<TransferRec>
	|-SQLiteConnection.Table<TransferTierRec>
	|-SQLiteConnection.Table<TransferTransactionsRec>
	|-SQLiteConnection.Table<TransferWindowRec>
	*/

	// RVA: -1 Offset: -1
	public T Get<T>(object pk) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x175C514 Offset: 0x175C514 VA: 0x175C514
	|-SQLiteConnection.Get<object>
	*/

	// RVA: -1 Offset: -1
	public T Get<T>(Expression<Func<T, bool>> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x175C4B4 Offset: 0x175C4B4 VA: 0x175C4B4
	|-SQLiteConnection.Get<object>
	*/

	// RVA: -1 Offset: -1
	public T Find<T>(object pk) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x175C384 Offset: 0x175C384 VA: 0x175C384
	|-SQLiteConnection.Find<object>
	*/

	// RVA: 0x17458E4 Offset: 0x17458E4 VA: 0x17458E4
	public object Find(object pk, TableMapping map) { }

	// RVA: -1 Offset: -1
	public T Find<T>(Expression<Func<T, bool>> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x175C324 Offset: 0x175C324 VA: 0x175C324
	|-SQLiteConnection.Find<object>
	*/

	// RVA: 0x17459C0 Offset: 0x17459C0 VA: 0x17459C0
	public bool get_IsInTransaction() { }

	// RVA: 0x17459D0 Offset: 0x17459D0 VA: 0x17459D0
	public void BeginTransaction() { }

	// RVA: 0x1745DCC Offset: 0x1745DCC VA: 0x1745DCC
	public string SaveTransactionPoint() { }

	// RVA: 0x1746140 Offset: 0x1746140 VA: 0x1746140
	public void Rollback() { }

	// RVA: 0x174614C Offset: 0x174614C VA: 0x174614C
	public void RollbackTo(string savepoint) { }

	// RVA: 0x1745C08 Offset: 0x1745C08 VA: 0x1745C08
	private void RollbackTo(string savepoint, bool noThrow) { }

	// RVA: 0x1746310 Offset: 0x1746310 VA: 0x1746310
	public void Release(string savepoint) { }

	// RVA: 0x1746154 Offset: 0x1746154 VA: 0x1746154
	private void DoSavePointExecute(string savepoint, string cmd) { }

	// RVA: 0x1746370 Offset: 0x1746370 VA: 0x1746370
	public void Commit() { }

	// RVA: 0x1746478 Offset: 0x1746478 VA: 0x1746478
	public void RunInTransaction(Action action) { }

	// RVA: 0x1746648 Offset: 0x1746648 VA: 0x1746648
	public void RunInDatabaseLock(Action action) { }

	// RVA: 0x1746750 Offset: 0x1746750 VA: 0x1746750
	public int InsertAll(IEnumerable objects) { }

	// RVA: 0x1746810 Offset: 0x1746810 VA: 0x1746810
	public int InsertAll(IEnumerable objects, string extra) { }

	// RVA: 0x17468D4 Offset: 0x17468D4 VA: 0x17468D4
	public int InsertAll(IEnumerable objects, Type objType) { }

	// RVA: 0x1746998 Offset: 0x1746998 VA: 0x1746998
	public int Insert(object obj) { }

	// RVA: 0x1746E20 Offset: 0x1746E20 VA: 0x1746E20
	public int InsertOrReplace(object obj) { }

	// RVA: 0x1746EA8 Offset: 0x1746EA8 VA: 0x1746EA8
	public int Insert(object obj, Type objType) { }

	// RVA: 0x1746F10 Offset: 0x1746F10 VA: 0x1746F10
	public int InsertOrReplace(object obj, Type objType) { }

	// RVA: 0x1746F78 Offset: 0x1746F78 VA: 0x1746F78
	public int Insert(object obj, string extra) { }

	// RVA: 0x1746A20 Offset: 0x1746A20 VA: 0x1746A20
	public int Insert(object obj, string extra, Type objType) { }

	// RVA: 0x17472EC Offset: 0x17472EC VA: 0x17472EC
	public int Update(object obj) { }

	// RVA: 0x1747330 Offset: 0x1747330 VA: 0x1747330
	public int Update(object obj, Type objType) { }

	// RVA: 0x1747798 Offset: 0x1747798 VA: 0x1747798
	public int UpdateAll(IEnumerable objects) { }

	// RVA: 0x1747858 Offset: 0x1747858 VA: 0x1747858
	public int Delete(object objectToDelete) { }

	// RVA: -1 Offset: -1
	public int Delete<T>(object primaryKey) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C9BE58 Offset: 0x1C9BE58 VA: 0x1C9BE58
	|-SQLiteConnection.Delete<FixtureRec>
	|-SQLiteConnection.Delete<FreeAgentRec>
	|-SQLiteConnection.Delete<GameAssistEventRec>
	|-SQLiteConnection.Delete<GameDisciplinaryEventRec>
	|-SQLiteConnection.Delete<GameGoalEventRec>
	|-SQLiteConnection.Delete<GameInjuryEventRec>
	|-SQLiteConnection.Delete<object>
	*/

	// RVA: -1 Offset: -1
	public int DeleteAll<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C9BFEC Offset: 0x1C9BFEC VA: 0x1C9BFEC
	|-SQLiteConnection.DeleteAll<object>
	*/

	// RVA: 0x17479D0 Offset: 0x17479D0 VA: 0x17479D0 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x1747A44 Offset: 0x1747A44 VA: 0x1747A44 Slot: 4
	public void Dispose() { }

	// RVA: 0x1747AC0 Offset: 0x1747AC0 VA: 0x1747AC0 Slot: 6
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x1747AC4 Offset: 0x1747AC4 VA: 0x1747AC4
	public void Close() { }

	[CompilerGeneratedAttribute] // RVA: 0xE62A48 Offset: 0xE62A48 VA: 0xE62A48
	// RVA: 0x1747D44 Offset: 0x1747D44 VA: 0x1747D44
	private string <CreateTable>b__60_0(TableMapping.Column p) { }
}

// Namespace: 
