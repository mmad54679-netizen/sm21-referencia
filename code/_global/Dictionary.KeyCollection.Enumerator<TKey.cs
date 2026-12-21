// namespace: (global)
// kind: struct
// source: dump.cs lines 132652-134107

public struct Dictionary.KeyCollection.Enumerator<TKey, TValue> : IEnumerator<TKey>, IDisposable, IEnumerator // TypeDefIndex: 1487
{
	// Fields
	private Dictionary<TKey, TValue> dictionary; // 0x0
	private int index; // 0x0
	private int version; // 0x0
	private TKey currentKey; // 0x0

	// Properties
	public TKey Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(Dictionary<TKey, TValue> dictionary) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF32CE8 Offset: 0xF32CE8 VA: 0xF32CE8
	|-Dictionary.KeyCollection.Enumerator<ChartSparseDataSource.KeyElement, double>..ctor
	|
	|-RVA: 0xF32D34 Offset: 0xF32D34 VA: 0xF32D34
	|-Dictionary.KeyCollection.Enumerator<ChartItemIndex, object>..ctor
	|
	|-RVA: 0xF32D7C Offset: 0xF32D7C VA: 0xF32D7C
	|-Dictionary.KeyCollection.Enumerator<DoubleVector3, KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0xF32DCC Offset: 0xF32DCC VA: 0xF32DCC
	|-Dictionary.KeyCollection.Enumerator<CompStatsInfo, object>..ctor
	|
	|-RVA: 0xF32E14 Offset: 0xF32E14 VA: 0xF32E14
	|-Dictionary.KeyCollection.Enumerator<XPathNodeRef, XPathNodeRef>..ctor
	|
	|-RVA: 0xF32E60 Offset: 0xF32E60 VA: 0xF32E60
	|-Dictionary.KeyCollection.Enumerator<BSYMMGR.TypeArrayKey, object>..ctor
	|
	|-RVA: 0xF32EAC Offset: 0xF32EAC VA: 0xF32EAC
	|-Dictionary.KeyCollection.Enumerator<KeyPair<object, object>, object>..ctor
	|
	|-RVA: 0xF32EF8 Offset: 0xF32EF8 VA: 0xF32EF8
	|-Dictionary.KeyCollection.Enumerator<byte, CupWeekNumInfo>..ctor
	|
	|-RVA: 0xF32F40 Offset: 0xF32F40 VA: 0xF32F40
	|-Dictionary.KeyCollection.Enumerator<byte, bool>..ctor
	|
	|-RVA: 0xF32F88 Offset: 0xF32F88 VA: 0xF32F88
	|-Dictionary.KeyCollection.Enumerator<byte, byte>..ctor
	|
	|-RVA: 0xF32FD0 Offset: 0xF32FD0 VA: 0xF32FD0
	|-Dictionary.KeyCollection.Enumerator<byte, int>..ctor
	|
	|-RVA: 0xF33018 Offset: 0xF33018 VA: 0xF33018
	|-Dictionary.KeyCollection.Enumerator<byte, object>..ctor
	|
	|-RVA: 0xF33060 Offset: 0xF33060 VA: 0xF33060
	|-Dictionary.KeyCollection.Enumerator<byte, float>..ctor
	|
	|-RVA: 0xF330A8 Offset: 0xF330A8 VA: 0xF330A8
	|-Dictionary.KeyCollection.Enumerator<KeyValuePair<object, object>, object>..ctor
	|
	|-RVA: 0xF330F4 Offset: 0xF330F4 VA: 0xF330F4
	|-Dictionary.KeyCollection.Enumerator<DateTime, int>..ctor
	|
	|-RVA: 0xF3313C Offset: 0xF3313C VA: 0xF3313C
	|-Dictionary.KeyCollection.Enumerator<double, object>..ctor
	|
	|-RVA: 0xF33184 Offset: 0xF33184 VA: 0xF33184
	|-Dictionary.KeyCollection.Enumerator<Guid, object>..ctor
	|
	|-RVA: 0xF331D0 Offset: 0xF331D0 VA: 0xF331D0
	|-Dictionary.KeyCollection.Enumerator<short, byte>..ctor
	|
	|-RVA: 0xF33218 Offset: 0xF33218 VA: 0xF33218
	|-Dictionary.KeyCollection.Enumerator<short, DateTime>..ctor
	|
	|-RVA: 0xF33260 Offset: 0xF33260 VA: 0xF33260
	|-Dictionary.KeyCollection.Enumerator<short, double>..ctor
	|
	|-RVA: 0xF332A8 Offset: 0xF332A8 VA: 0xF332A8
	|-Dictionary.KeyCollection.Enumerator<short, short>..ctor
	|
	|-RVA: 0xF332F0 Offset: 0xF332F0 VA: 0xF332F0
	|-Dictionary.KeyCollection.Enumerator<short, object>..ctor
	|
	|-RVA: 0xF33338 Offset: 0xF33338 VA: 0xF33338
	|-Dictionary.KeyCollection.Enumerator<short, float>..ctor
	|
	|-RVA: 0xF33380 Offset: 0xF33380 VA: 0xF33380
	|-Dictionary.KeyCollection.Enumerator<int, bool>..ctor
	|
	|-RVA: 0xF333C8 Offset: 0xF333C8 VA: 0xF333C8
	|-Dictionary.KeyCollection.Enumerator<int, byte>..ctor
	|
	|-RVA: 0xF33410 Offset: 0xF33410 VA: 0xF33410
	|-Dictionary.KeyCollection.Enumerator<int, char>..ctor
	|
	|-RVA: 0xF33458 Offset: 0xF33458 VA: 0xF33458
	|-Dictionary.KeyCollection.Enumerator<int, KeyValuePair<object, float>>..ctor
	|
	|-RVA: 0xF334A0 Offset: 0xF334A0 VA: 0xF334A0
	|-Dictionary.KeyCollection.Enumerator<int, DateTime>..ctor
	|
	|-RVA: 0xF334E8 Offset: 0xF334E8 VA: 0xF334E8
	|-Dictionary.KeyCollection.Enumerator<int, double>..ctor
	|
	|-RVA: 0xF33530 Offset: 0xF33530 VA: 0xF33530
	|-Dictionary.KeyCollection.Enumerator<int, short>..ctor
	|
	|-RVA: 0xF33578 Offset: 0xF33578 VA: 0xF33578
	|-Dictionary.KeyCollection.Enumerator<int, int>..ctor
	|
	|-RVA: 0xF335C0 Offset: 0xF335C0 VA: 0xF335C0
	|-Dictionary.KeyCollection.Enumerator<int, Int32Enum>..ctor
	|
	|-RVA: 0xF33608 Offset: 0xF33608 VA: 0xF33608
	|-Dictionary.KeyCollection.Enumerator<int, long>..ctor
	|
	|-RVA: 0xF33650 Offset: 0xF33650 VA: 0xF33650
	|-Dictionary.KeyCollection.Enumerator<int, IntPtr>..ctor
	|
	|-RVA: 0xF33698 Offset: 0xF33698 VA: 0xF33698
	|-Dictionary.KeyCollection.Enumerator<int, object>..ctor
	|
	|-RVA: 0xF336E0 Offset: 0xF336E0 VA: 0xF336E0
	|-Dictionary.KeyCollection.Enumerator<int, float>..ctor
	|
	|-RVA: 0xF33728 Offset: 0xF33728 VA: 0xF33728
	|-Dictionary.KeyCollection.Enumerator<int, Vector3>..ctor
	|
	|-RVA: 0xF33770 Offset: 0xF33770 VA: 0xF33770
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, bool>..ctor
	|
	|-RVA: 0xF337B8 Offset: 0xF337B8 VA: 0xF337B8
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, double>..ctor
	|
	|-RVA: 0xF33800 Offset: 0xF33800 VA: 0xF33800
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, int>..ctor
	|
	|-RVA: 0xF33848 Offset: 0xF33848 VA: 0xF33848
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, Int32Enum>..ctor
	|
	|-RVA: 0xF33890 Offset: 0xF33890 VA: 0xF33890
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, object>..ctor
	|
	|-RVA: 0xF338D8 Offset: 0xF338D8 VA: 0xF338D8
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, float>..ctor
	|
	|-RVA: 0xF33920 Offset: 0xF33920 VA: 0xF33920
	|-Dictionary.KeyCollection.Enumerator<long, object>..ctor
	|
	|-RVA: 0xF33968 Offset: 0xF33968 VA: 0xF33968
	|-Dictionary.KeyCollection.Enumerator<IntPtr, object>..ctor
	|
	|-RVA: 0xF339B0 Offset: 0xF339B0 VA: 0xF339B0
	|-Dictionary.KeyCollection.Enumerator<object, ES2Header>..ctor
	|
	|-RVA: 0xF339F8 Offset: 0xF339F8 VA: 0xF339F8
	|-Dictionary.KeyCollection.Enumerator<object, ES2Tag>..ctor
	|
	|-RVA: 0xF33A40 Offset: 0xF33A40 VA: 0xF33A40
	|-Dictionary.KeyCollection.Enumerator<object, XPathNodeRef>..ctor
	|
	|-RVA: 0xF33A88 Offset: 0xF33A88 VA: 0xF33A88
	|-Dictionary.KeyCollection.Enumerator<object, SQLiteConnection.IndexInfo>..ctor
	|
	|-RVA: 0xF33AD0 Offset: 0xF33AD0 VA: 0xF33AD0
	|-Dictionary.KeyCollection.Enumerator<object, bool>..ctor
	|
	|-RVA: 0xF33B18 Offset: 0xF33B18 VA: 0xF33B18
	|-Dictionary.KeyCollection.Enumerator<object, byte>..ctor
	|
	|-RVA: 0xF33B60 Offset: 0xF33B60 VA: 0xF33B60
	|-Dictionary.KeyCollection.Enumerator<object, Decimal>..ctor
	|
	|-RVA: 0xF33BA8 Offset: 0xF33BA8 VA: 0xF33BA8
	|-Dictionary.KeyCollection.Enumerator<object, double>..ctor
	|
	|-RVA: 0xF33BF0 Offset: 0xF33BF0 VA: 0xF33BF0
	|-Dictionary.KeyCollection.Enumerator<object, short>..ctor
	|
	|-RVA: 0xF33C38 Offset: 0xF33C38 VA: 0xF33C38
	|-Dictionary.KeyCollection.Enumerator<object, int>..ctor
	|
	|-RVA: 0xF33C80 Offset: 0xF33C80 VA: 0xF33C80
	|-Dictionary.KeyCollection.Enumerator<object, Int32Enum>..ctor
	|
	|-RVA: 0xF33CC8 Offset: 0xF33CC8 VA: 0xF33CC8
	|-Dictionary.KeyCollection.Enumerator<object, object>..ctor
	|
	|-RVA: 0xF33D10 Offset: 0xF33D10 VA: 0xF33D10
	|-Dictionary.KeyCollection.Enumerator<object, ResourceLocator>..ctor
	|
	|-RVA: 0xF33D58 Offset: 0xF33D58 VA: 0xF33D58
	|-Dictionary.KeyCollection.Enumerator<object, float>..ctor
	|
	|-RVA: 0xF33DA0 Offset: 0xF33DA0 VA: 0xF33DA0
	|-Dictionary.KeyCollection.Enumerator<object, uint>..ctor
	|
	|-RVA: 0xF33DE8 Offset: 0xF33DE8 VA: 0xF33DE8
	|-Dictionary.KeyCollection.Enumerator<object, UInt32Enum>..ctor
	|
	|-RVA: 0xF33E30 Offset: 0xF33E30 VA: 0xF33E30
	|-Dictionary.KeyCollection.Enumerator<object, Playable>..ctor
	|
	|-RVA: 0xF33E78 Offset: 0xF33E78 VA: 0xF33E78
	|-Dictionary.KeyCollection.Enumerator<HandleRef, object>..ctor
	|
	|-RVA: 0xF33EC4 Offset: 0xF33EC4 VA: 0xF33EC4
	|-Dictionary.KeyCollection.Enumerator<float, int>..ctor
	|
	|-RVA: 0xF33F0C Offset: 0xF33F0C VA: 0xF33F0C
	|-Dictionary.KeyCollection.Enumerator<uint, int>..ctor
	|
	|-RVA: 0xF33F54 Offset: 0xF33F54 VA: 0xF33F54
	|-Dictionary.KeyCollection.Enumerator<uint, object>..ctor
	|
	|-RVA: 0xF33F9C Offset: 0xF33F9C VA: 0xF33F9C
	|-Dictionary.KeyCollection.Enumerator<ValueTuple<object, int>, object>..ctor
	|
	|-RVA: 0xF33FE8 Offset: 0xF33FE8 VA: 0xF33FE8
	|-Dictionary.KeyCollection.Enumerator<TerrainUtility.TerrainMap.TileCoord, object>..ctor
	|
	|-RVA: 0xF34030 Offset: 0xF34030 VA: 0xF34030
	|-Dictionary.KeyCollection.Enumerator<Vector2Int, HalfEdgeMesh.HalfEdge>..ctor
	|
	|-RVA: 0xF34078 Offset: 0xF34078 VA: 0xF34078
	|-Dictionary.KeyCollection.Enumerator<Vector3, HalfEdgeMesh.Vertex>..ctor
	|
	|-RVA: 0xF340C8 Offset: 0xF340C8 VA: 0xF340C8
	|-Dictionary.KeyCollection.Enumerator<Vector3, Vector3>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF32D0C Offset: 0xF32D0C VA: 0xF32D0C
	|-Dictionary.KeyCollection.Enumerator<ChartSparseDataSource.KeyElement, double>.Dispose
	|
	|-RVA: 0xF32D58 Offset: 0xF32D58 VA: 0xF32D58
	|-Dictionary.KeyCollection.Enumerator<ChartItemIndex, object>.Dispose
	|
	|-RVA: 0xF32DA4 Offset: 0xF32DA4 VA: 0xF32DA4
	|-Dictionary.KeyCollection.Enumerator<DoubleVector3, KeyValuePair<object, object>>.Dispose
	|
	|-RVA: 0xF338B4 Offset: 0xF338B4 VA: 0xF338B4
	|-Dictionary.KeyCollection.Enumerator<ClubTransfersScreen.ClubTransfersTabs, GameObject>.Dispose
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, object>.Dispose
	|
	|-RVA: 0xF32DF0 Offset: 0xF32DF0 VA: 0xF32DF0
	|-Dictionary.KeyCollection.Enumerator<CompStatsInfo, CompetitionStatsContainer>.Dispose
	|-Dictionary.KeyCollection.Enumerator<CompStatsInfo, object>.Dispose
	|
	|-RVA: 0xF32E38 Offset: 0xF32E38 VA: 0xF32E38
	|-Dictionary.KeyCollection.Enumerator<XPathNodeRef, XPathNodeRef>.Dispose
	|
	|-RVA: 0xF32E84 Offset: 0xF32E84 VA: 0xF32E84
	|-Dictionary.KeyCollection.Enumerator<BSYMMGR.TypeArrayKey, object>.Dispose
	|
	|-RVA: 0xF32ED0 Offset: 0xF32ED0 VA: 0xF32ED0
	|-Dictionary.KeyCollection.Enumerator<KeyPair<object, object>, object>.Dispose
	|
	|-RVA: 0xF32F1C Offset: 0xF32F1C VA: 0xF32F1C
	|-Dictionary.KeyCollection.Enumerator<byte, CupWeekNumInfo>.Dispose
	|
	|-RVA: 0xF32F64 Offset: 0xF32F64 VA: 0xF32F64
	|-Dictionary.KeyCollection.Enumerator<byte, bool>.Dispose
	|
	|-RVA: 0xF32FAC Offset: 0xF32FAC VA: 0xF32FAC
	|-Dictionary.KeyCollection.Enumerator<byte, byte>.Dispose
	|
	|-RVA: 0xF3303C Offset: 0xF3303C VA: 0xF3303C
	|-Dictionary.KeyCollection.Enumerator<byte, List<string>>.Dispose
	|-Dictionary.KeyCollection.Enumerator<byte, object>.Dispose
	|
	|-RVA: 0xF32FF4 Offset: 0xF32FF4 VA: 0xF32FF4
	|-Dictionary.KeyCollection.Enumerator<byte, int>.Dispose
	|
	|-RVA: 0xF33084 Offset: 0xF33084 VA: 0xF33084
	|-Dictionary.KeyCollection.Enumerator<byte, float>.Dispose
	|
	|-RVA: 0xF330CC Offset: 0xF330CC VA: 0xF330CC
	|-Dictionary.KeyCollection.Enumerator<KeyValuePair<object, object>, object>.Dispose
	|
	|-RVA: 0xF33118 Offset: 0xF33118 VA: 0xF33118
	|-Dictionary.KeyCollection.Enumerator<DateTime, int>.Dispose
	|
	|-RVA: 0xF33160 Offset: 0xF33160 VA: 0xF33160
	|-Dictionary.KeyCollection.Enumerator<double, object>.Dispose
	|-Dictionary.KeyCollection.Enumerator<double, string>.Dispose
	|
	|-RVA: 0xF331A8 Offset: 0xF331A8 VA: 0xF331A8
	|-Dictionary.KeyCollection.Enumerator<Guid, object>.Dispose
	|
	|-RVA: 0xF33314 Offset: 0xF33314 VA: 0xF33314
	|-Dictionary.KeyCollection.Enumerator<short, Club>.Dispose
	|-Dictionary.KeyCollection.Enumerator<short, StatContainer>.Dispose
	|-Dictionary.KeyCollection.Enumerator<short, List<short>>.Dispose
	|-Dictionary.KeyCollection.Enumerator<short, List<string>>.Dispose
	|-Dictionary.KeyCollection.Enumerator<short, object>.Dispose
	|-Dictionary.KeyCollection.Enumerator<short, string>.Dispose
	|
	|-RVA: 0xF331F4 Offset: 0xF331F4 VA: 0xF331F4
	|-Dictionary.KeyCollection.Enumerator<short, byte>.Dispose
	|
	|-RVA: 0xF3323C Offset: 0xF3323C VA: 0xF3323C
	|-Dictionary.KeyCollection.Enumerator<short, DateTime>.Dispose
	|
	|-RVA: 0xF33284 Offset: 0xF33284 VA: 0xF33284
	|-Dictionary.KeyCollection.Enumerator<short, double>.Dispose
	|
	|-RVA: 0xF332CC Offset: 0xF332CC VA: 0xF332CC
	|-Dictionary.KeyCollection.Enumerator<short, short>.Dispose
	|
	|-RVA: 0xF3335C Offset: 0xF3335C VA: 0xF3335C
	|-Dictionary.KeyCollection.Enumerator<short, float>.Dispose
	|
	|-RVA: 0xF336BC Offset: 0xF336BC VA: 0xF336BC
	|-Dictionary.KeyCollection.Enumerator<int, Club>.Dispose
	|-Dictionary.KeyCollection.Enumerator<int, CoachReport>.Dispose
	|-Dictionary.KeyCollection.Enumerator<int, ContinentalComp>.Dispose
	|-Dictionary.KeyCollection.Enumerator<int, CountryData>.Dispose
	|-Dictionary.KeyCollection.Enumerator<int, CupData>.Dispose
	|-Dictionary.KeyCollection.Enumerator<int, FreeAgent>.Dispose
	|-Dictionary.KeyCollection.Enumerator<int, LeagueData>.Dispose
	|-Dictionary.KeyCollection.Enumerator<int, ManagerData>.Dispose
	|-Dictionary.KeyCollection.Enumerator<int, MatchReportPlayer>.Dispose
	|-Dictionary.KeyCollection.Enumerator<int, PlayerCareerStats>.Dispose
	|-Dictionary.KeyCollection.Enumerator<int, PlayerData>.Dispose
	|-Dictionary.KeyCollection.Enumerator<int, PlayerShortlist>.Dispose
	|-Dictionary.KeyCollection.Enumerator<int, PlayerStatusInfo>.Dispose
	|-Dictionary.KeyCollection.Enumerator<int, SaveMetadata>.Dispose
	|-Dictionary.KeyCollection.Enumerator<int, StadiumData>.Dispose
	|-Dictionary.KeyCollection.Enumerator<int, Staff>.Dispose
	|-Dictionary.KeyCollection.Enumerator<int, List<short>>.Dispose
	|-Dictionary.KeyCollection.Enumerator<int, List<int>>.Dispose
	|-Dictionary.KeyCollection.Enumerator<int, object>.Dispose
	|-Dictionary.KeyCollection.Enumerator<int, string>.Dispose
	|-Dictionary.KeyCollection.Enumerator<int, string[]>.Dispose
	|-Dictionary.KeyCollection.Enumerator<int, GameObject>.Dispose
	|
	|-RVA: 0xF333A4 Offset: 0xF333A4 VA: 0xF333A4
	|-Dictionary.KeyCollection.Enumerator<int, bool>.Dispose
	|
	|-RVA: 0xF333EC Offset: 0xF333EC VA: 0xF333EC
	|-Dictionary.KeyCollection.Enumerator<int, byte>.Dispose
	|
	|-RVA: 0xF33434 Offset: 0xF33434 VA: 0xF33434
	|-Dictionary.KeyCollection.Enumerator<int, char>.Dispose
	|
	|-RVA: 0xF3347C Offset: 0xF3347C VA: 0xF3347C
	|-Dictionary.KeyCollection.Enumerator<int, KeyValuePair<object, float>>.Dispose
	|
	|-RVA: 0xF334C4 Offset: 0xF334C4 VA: 0xF334C4
	|-Dictionary.KeyCollection.Enumerator<int, DateTime>.Dispose
	|
	|-RVA: 0xF3350C Offset: 0xF3350C VA: 0xF3350C
	|-Dictionary.KeyCollection.Enumerator<int, double>.Dispose
	|
	|-RVA: 0xF33554 Offset: 0xF33554 VA: 0xF33554
	|-Dictionary.KeyCollection.Enumerator<int, short>.Dispose
	|
	|-RVA: 0xF3359C Offset: 0xF3359C VA: 0xF3359C
	|-Dictionary.KeyCollection.Enumerator<int, int>.Dispose
	|
	|-RVA: 0xF335E4 Offset: 0xF335E4 VA: 0xF335E4
	|-Dictionary.KeyCollection.Enumerator<int, Int32Enum>.Dispose
	|
	|-RVA: 0xF3362C Offset: 0xF3362C VA: 0xF3362C
	|-Dictionary.KeyCollection.Enumerator<int, long>.Dispose
	|
	|-RVA: 0xF33674 Offset: 0xF33674 VA: 0xF33674
	|-Dictionary.KeyCollection.Enumerator<int, IntPtr>.Dispose
	|
	|-RVA: 0xF33704 Offset: 0xF33704 VA: 0xF33704
	|-Dictionary.KeyCollection.Enumerator<int, float>.Dispose
	|
	|-RVA: 0xF3374C Offset: 0xF3374C VA: 0xF3374C
	|-Dictionary.KeyCollection.Enumerator<int, Vector3>.Dispose
	|
	|-RVA: 0xF33794 Offset: 0xF33794 VA: 0xF33794
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, bool>.Dispose
	|
	|-RVA: 0xF337DC Offset: 0xF337DC VA: 0xF337DC
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, double>.Dispose
	|
	|-RVA: 0xF33824 Offset: 0xF33824 VA: 0xF33824
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, int>.Dispose
	|
	|-RVA: 0xF3386C Offset: 0xF3386C VA: 0xF3386C
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, Int32Enum>.Dispose
	|
	|-RVA: 0xF338FC Offset: 0xF338FC VA: 0xF338FC
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, float>.Dispose
	|
	|-RVA: 0xF33944 Offset: 0xF33944 VA: 0xF33944
	|-Dictionary.KeyCollection.Enumerator<long, object>.Dispose
	|
	|-RVA: 0xF3398C Offset: 0xF3398C VA: 0xF3398C
	|-Dictionary.KeyCollection.Enumerator<IntPtr, object>.Dispose
	|
	|-RVA: 0xF33CEC Offset: 0xF33CEC VA: 0xF33CEC
	|-Dictionary.KeyCollection.Enumerator<ParameterExpression, LocalVariable>.Dispose
	|-Dictionary.KeyCollection.Enumerator<object, object>.Dispose
	|-Dictionary.KeyCollection.Enumerator<string, MultiplayerParticipant>.Dispose
	|-Dictionary.KeyCollection.Enumerator<string, SeasonStatsContainer>.Dispose
	|-Dictionary.KeyCollection.Enumerator<string, JSONNode>.Dispose
	|-Dictionary.KeyCollection.Enumerator<string, List<double>>.Dispose
	|-Dictionary.KeyCollection.Enumerator<string, object>.Dispose
	|-Dictionary.KeyCollection.Enumerator<string, string>.Dispose
	|-Dictionary.KeyCollection.Enumerator<string, JSONNode>.Dispose
	|
	|-RVA: 0xF339D4 Offset: 0xF339D4 VA: 0xF339D4
	|-Dictionary.KeyCollection.Enumerator<object, ES2Header>.Dispose
	|
	|-RVA: 0xF33A1C Offset: 0xF33A1C VA: 0xF33A1C
	|-Dictionary.KeyCollection.Enumerator<object, ES2Tag>.Dispose
	|
	|-RVA: 0xF33A64 Offset: 0xF33A64 VA: 0xF33A64
	|-Dictionary.KeyCollection.Enumerator<object, XPathNodeRef>.Dispose
	|
	|-RVA: 0xF33AAC Offset: 0xF33AAC VA: 0xF33AAC
	|-Dictionary.KeyCollection.Enumerator<object, SQLiteConnection.IndexInfo>.Dispose
	|-Dictionary.KeyCollection.Enumerator<string, SQLiteConnection.IndexInfo>.Dispose
	|
	|-RVA: 0xF33AF4 Offset: 0xF33AF4 VA: 0xF33AF4
	|-Dictionary.KeyCollection.Enumerator<object, bool>.Dispose
	|-Dictionary.KeyCollection.Enumerator<string, bool>.Dispose
	|
	|-RVA: 0xF33B3C Offset: 0xF33B3C VA: 0xF33B3C
	|-Dictionary.KeyCollection.Enumerator<object, byte>.Dispose
	|-Dictionary.KeyCollection.Enumerator<string, byte>.Dispose
	|
	|-RVA: 0xF33B84 Offset: 0xF33B84 VA: 0xF33B84
	|-Dictionary.KeyCollection.Enumerator<object, Decimal>.Dispose
	|
	|-RVA: 0xF33BCC Offset: 0xF33BCC VA: 0xF33BCC
	|-Dictionary.KeyCollection.Enumerator<object, double>.Dispose
	|-Dictionary.KeyCollection.Enumerator<string, double>.Dispose
	|
	|-RVA: 0xF33C14 Offset: 0xF33C14 VA: 0xF33C14
	|-Dictionary.KeyCollection.Enumerator<object, short>.Dispose
	|
	|-RVA: 0xF33C5C Offset: 0xF33C5C VA: 0xF33C5C
	|-Dictionary.KeyCollection.Enumerator<object, int>.Dispose
	|
	|-RVA: 0xF33CA4 Offset: 0xF33CA4 VA: 0xF33CA4
	|-Dictionary.KeyCollection.Enumerator<object, Int32Enum>.Dispose
	|
	|-RVA: 0xF33D34 Offset: 0xF33D34 VA: 0xF33D34
	|-Dictionary.KeyCollection.Enumerator<object, ResourceLocator>.Dispose
	|
	|-RVA: 0xF33D7C Offset: 0xF33D7C VA: 0xF33D7C
	|-Dictionary.KeyCollection.Enumerator<object, float>.Dispose
	|
	|-RVA: 0xF33DC4 Offset: 0xF33DC4 VA: 0xF33DC4
	|-Dictionary.KeyCollection.Enumerator<object, uint>.Dispose
	|
	|-RVA: 0xF33E0C Offset: 0xF33E0C VA: 0xF33E0C
	|-Dictionary.KeyCollection.Enumerator<object, UInt32Enum>.Dispose
	|
	|-RVA: 0xF33E54 Offset: 0xF33E54 VA: 0xF33E54
	|-Dictionary.KeyCollection.Enumerator<object, Playable>.Dispose
	|
	|-RVA: 0xF33E9C Offset: 0xF33E9C VA: 0xF33E9C
	|-Dictionary.KeyCollection.Enumerator<HandleRef, object>.Dispose
	|
	|-RVA: 0xF33EE8 Offset: 0xF33EE8 VA: 0xF33EE8
	|-Dictionary.KeyCollection.Enumerator<float, int>.Dispose
	|
	|-RVA: 0xF33F30 Offset: 0xF33F30 VA: 0xF33F30
	|-Dictionary.KeyCollection.Enumerator<uint, int>.Dispose
	|
	|-RVA: 0xF33F78 Offset: 0xF33F78 VA: 0xF33F78
	|-Dictionary.KeyCollection.Enumerator<uint, object>.Dispose
	|
	|-RVA: 0xF33FC0 Offset: 0xF33FC0 VA: 0xF33FC0
	|-Dictionary.KeyCollection.Enumerator<ValueTuple<object, int>, object>.Dispose
	|
	|-RVA: 0xF3400C Offset: 0xF3400C VA: 0xF3400C
	|-Dictionary.KeyCollection.Enumerator<TerrainUtility.TerrainMap.TileCoord, object>.Dispose
	|-Dictionary.KeyCollection.Enumerator<TerrainUtility.TerrainMap.TileCoord, Terrain>.Dispose
	|
	|-RVA: 0xF34054 Offset: 0xF34054 VA: 0xF34054
	|-Dictionary.KeyCollection.Enumerator<Vector2Int, HalfEdgeMesh.HalfEdge>.Dispose
	|
	|-RVA: 0xF340A0 Offset: 0xF340A0 VA: 0xF340A0
	|-Dictionary.KeyCollection.Enumerator<Vector3, HalfEdgeMesh.Vertex>.Dispose
	|
	|-RVA: 0xF340F0 Offset: 0xF340F0 VA: 0xF340F0
	|-Dictionary.KeyCollection.Enumerator<Vector3, Vector3>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF32D10 Offset: 0xF32D10 VA: 0xF32D10
	|-Dictionary.KeyCollection.Enumerator<ChartSparseDataSource.KeyElement, double>.MoveNext
	|
	|-RVA: 0xF32D5C Offset: 0xF32D5C VA: 0xF32D5C
	|-Dictionary.KeyCollection.Enumerator<ChartItemIndex, object>.MoveNext
	|
	|-RVA: 0xF32DA8 Offset: 0xF32DA8 VA: 0xF32DA8
	|-Dictionary.KeyCollection.Enumerator<DoubleVector3, KeyValuePair<object, object>>.MoveNext
	|
	|-RVA: 0xF338B8 Offset: 0xF338B8 VA: 0xF338B8
	|-Dictionary.KeyCollection.Enumerator<ClubTransfersScreen.ClubTransfersTabs, GameObject>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, object>.MoveNext
	|
	|-RVA: 0xF32DF4 Offset: 0xF32DF4 VA: 0xF32DF4
	|-Dictionary.KeyCollection.Enumerator<CompStatsInfo, CompetitionStatsContainer>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<CompStatsInfo, object>.MoveNext
	|
	|-RVA: 0xF32E3C Offset: 0xF32E3C VA: 0xF32E3C
	|-Dictionary.KeyCollection.Enumerator<XPathNodeRef, XPathNodeRef>.MoveNext
	|
	|-RVA: 0xF32E88 Offset: 0xF32E88 VA: 0xF32E88
	|-Dictionary.KeyCollection.Enumerator<BSYMMGR.TypeArrayKey, object>.MoveNext
	|
	|-RVA: 0xF32ED4 Offset: 0xF32ED4 VA: 0xF32ED4
	|-Dictionary.KeyCollection.Enumerator<KeyPair<object, object>, object>.MoveNext
	|
	|-RVA: 0xF32F20 Offset: 0xF32F20 VA: 0xF32F20
	|-Dictionary.KeyCollection.Enumerator<byte, CupWeekNumInfo>.MoveNext
	|
	|-RVA: 0xF32F68 Offset: 0xF32F68 VA: 0xF32F68
	|-Dictionary.KeyCollection.Enumerator<byte, bool>.MoveNext
	|
	|-RVA: 0xF32FB0 Offset: 0xF32FB0 VA: 0xF32FB0
	|-Dictionary.KeyCollection.Enumerator<byte, byte>.MoveNext
	|
	|-RVA: 0xF33040 Offset: 0xF33040 VA: 0xF33040
	|-Dictionary.KeyCollection.Enumerator<byte, List<string>>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<byte, object>.MoveNext
	|
	|-RVA: 0xF32FF8 Offset: 0xF32FF8 VA: 0xF32FF8
	|-Dictionary.KeyCollection.Enumerator<byte, int>.MoveNext
	|
	|-RVA: 0xF33088 Offset: 0xF33088 VA: 0xF33088
	|-Dictionary.KeyCollection.Enumerator<byte, float>.MoveNext
	|
	|-RVA: 0xF330D0 Offset: 0xF330D0 VA: 0xF330D0
	|-Dictionary.KeyCollection.Enumerator<KeyValuePair<object, object>, object>.MoveNext
	|
	|-RVA: 0xF3311C Offset: 0xF3311C VA: 0xF3311C
	|-Dictionary.KeyCollection.Enumerator<DateTime, int>.MoveNext
	|
	|-RVA: 0xF33164 Offset: 0xF33164 VA: 0xF33164
	|-Dictionary.KeyCollection.Enumerator<double, object>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<double, string>.MoveNext
	|
	|-RVA: 0xF331AC Offset: 0xF331AC VA: 0xF331AC
	|-Dictionary.KeyCollection.Enumerator<Guid, object>.MoveNext
	|
	|-RVA: 0xF33318 Offset: 0xF33318 VA: 0xF33318
	|-Dictionary.KeyCollection.Enumerator<short, Club>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<short, StatContainer>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<short, List<short>>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<short, List<string>>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<short, object>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<short, string>.MoveNext
	|
	|-RVA: 0xF331F8 Offset: 0xF331F8 VA: 0xF331F8
	|-Dictionary.KeyCollection.Enumerator<short, byte>.MoveNext
	|
	|-RVA: 0xF33240 Offset: 0xF33240 VA: 0xF33240
	|-Dictionary.KeyCollection.Enumerator<short, DateTime>.MoveNext
	|
	|-RVA: 0xF33288 Offset: 0xF33288 VA: 0xF33288
	|-Dictionary.KeyCollection.Enumerator<short, double>.MoveNext
	|
	|-RVA: 0xF332D0 Offset: 0xF332D0 VA: 0xF332D0
	|-Dictionary.KeyCollection.Enumerator<short, short>.MoveNext
	|
	|-RVA: 0xF33360 Offset: 0xF33360 VA: 0xF33360
	|-Dictionary.KeyCollection.Enumerator<short, float>.MoveNext
	|
	|-RVA: 0xF336C0 Offset: 0xF336C0 VA: 0xF336C0
	|-Dictionary.KeyCollection.Enumerator<int, Club>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<int, CoachReport>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<int, ContinentalComp>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<int, CountryData>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<int, CupData>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<int, FreeAgent>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<int, LeagueData>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<int, ManagerData>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<int, MatchReportPlayer>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<int, PlayerCareerStats>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<int, PlayerData>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<int, PlayerShortlist>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<int, PlayerStatusInfo>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<int, SaveMetadata>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<int, StadiumData>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<int, Staff>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<int, List<short>>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<int, List<int>>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<int, object>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<int, string>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<int, string[]>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<int, GameObject>.MoveNext
	|
	|-RVA: 0xF333A8 Offset: 0xF333A8 VA: 0xF333A8
	|-Dictionary.KeyCollection.Enumerator<int, bool>.MoveNext
	|
	|-RVA: 0xF333F0 Offset: 0xF333F0 VA: 0xF333F0
	|-Dictionary.KeyCollection.Enumerator<int, byte>.MoveNext
	|
	|-RVA: 0xF33438 Offset: 0xF33438 VA: 0xF33438
	|-Dictionary.KeyCollection.Enumerator<int, char>.MoveNext
	|
	|-RVA: 0xF33480 Offset: 0xF33480 VA: 0xF33480
	|-Dictionary.KeyCollection.Enumerator<int, KeyValuePair<object, float>>.MoveNext
	|
	|-RVA: 0xF334C8 Offset: 0xF334C8 VA: 0xF334C8
	|-Dictionary.KeyCollection.Enumerator<int, DateTime>.MoveNext
	|
	|-RVA: 0xF33510 Offset: 0xF33510 VA: 0xF33510
	|-Dictionary.KeyCollection.Enumerator<int, double>.MoveNext
	|
	|-RVA: 0xF33558 Offset: 0xF33558 VA: 0xF33558
	|-Dictionary.KeyCollection.Enumerator<int, short>.MoveNext
	|
	|-RVA: 0xF335A0 Offset: 0xF335A0 VA: 0xF335A0
	|-Dictionary.KeyCollection.Enumerator<int, int>.MoveNext
	|
	|-RVA: 0xF335E8 Offset: 0xF335E8 VA: 0xF335E8
	|-Dictionary.KeyCollection.Enumerator<int, Int32Enum>.MoveNext
	|
	|-RVA: 0xF33630 Offset: 0xF33630 VA: 0xF33630
	|-Dictionary.KeyCollection.Enumerator<int, long>.MoveNext
	|
	|-RVA: 0xF33678 Offset: 0xF33678 VA: 0xF33678
	|-Dictionary.KeyCollection.Enumerator<int, IntPtr>.MoveNext
	|
	|-RVA: 0xF33708 Offset: 0xF33708 VA: 0xF33708
	|-Dictionary.KeyCollection.Enumerator<int, float>.MoveNext
	|
	|-RVA: 0xF33750 Offset: 0xF33750 VA: 0xF33750
	|-Dictionary.KeyCollection.Enumerator<int, Vector3>.MoveNext
	|
	|-RVA: 0xF33798 Offset: 0xF33798 VA: 0xF33798
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, bool>.MoveNext
	|
	|-RVA: 0xF337E0 Offset: 0xF337E0 VA: 0xF337E0
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, double>.MoveNext
	|
	|-RVA: 0xF33828 Offset: 0xF33828 VA: 0xF33828
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, int>.MoveNext
	|
	|-RVA: 0xF33870 Offset: 0xF33870 VA: 0xF33870
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, Int32Enum>.MoveNext
	|
	|-RVA: 0xF33900 Offset: 0xF33900 VA: 0xF33900
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, float>.MoveNext
	|
	|-RVA: 0xF33948 Offset: 0xF33948 VA: 0xF33948
	|-Dictionary.KeyCollection.Enumerator<long, object>.MoveNext
	|
	|-RVA: 0xF33990 Offset: 0xF33990 VA: 0xF33990
	|-Dictionary.KeyCollection.Enumerator<IntPtr, object>.MoveNext
	|
	|-RVA: 0xF33CF0 Offset: 0xF33CF0 VA: 0xF33CF0
	|-Dictionary.KeyCollection.Enumerator<ParameterExpression, LocalVariable>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<object, object>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<string, MultiplayerParticipant>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<string, SeasonStatsContainer>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<string, JSONNode>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<string, List<double>>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<string, object>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<string, string>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<string, JSONNode>.MoveNext
	|
	|-RVA: 0xF339D8 Offset: 0xF339D8 VA: 0xF339D8
	|-Dictionary.KeyCollection.Enumerator<object, ES2Header>.MoveNext
	|
	|-RVA: 0xF33A20 Offset: 0xF33A20 VA: 0xF33A20
	|-Dictionary.KeyCollection.Enumerator<object, ES2Tag>.MoveNext
	|
	|-RVA: 0xF33A68 Offset: 0xF33A68 VA: 0xF33A68
	|-Dictionary.KeyCollection.Enumerator<object, XPathNodeRef>.MoveNext
	|
	|-RVA: 0xF33AB0 Offset: 0xF33AB0 VA: 0xF33AB0
	|-Dictionary.KeyCollection.Enumerator<object, SQLiteConnection.IndexInfo>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<string, SQLiteConnection.IndexInfo>.MoveNext
	|
	|-RVA: 0xF33AF8 Offset: 0xF33AF8 VA: 0xF33AF8
	|-Dictionary.KeyCollection.Enumerator<object, bool>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<string, bool>.MoveNext
	|
	|-RVA: 0xF33B40 Offset: 0xF33B40 VA: 0xF33B40
	|-Dictionary.KeyCollection.Enumerator<object, byte>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<string, byte>.MoveNext
	|
	|-RVA: 0xF33B88 Offset: 0xF33B88 VA: 0xF33B88
	|-Dictionary.KeyCollection.Enumerator<object, Decimal>.MoveNext
	|
	|-RVA: 0xF33BD0 Offset: 0xF33BD0 VA: 0xF33BD0
	|-Dictionary.KeyCollection.Enumerator<object, double>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<string, double>.MoveNext
	|
	|-RVA: 0xF33C18 Offset: 0xF33C18 VA: 0xF33C18
	|-Dictionary.KeyCollection.Enumerator<object, short>.MoveNext
	|
	|-RVA: 0xF33C60 Offset: 0xF33C60 VA: 0xF33C60
	|-Dictionary.KeyCollection.Enumerator<object, int>.MoveNext
	|
	|-RVA: 0xF33CA8 Offset: 0xF33CA8 VA: 0xF33CA8
	|-Dictionary.KeyCollection.Enumerator<object, Int32Enum>.MoveNext
	|
	|-RVA: 0xF33D38 Offset: 0xF33D38 VA: 0xF33D38
	|-Dictionary.KeyCollection.Enumerator<object, ResourceLocator>.MoveNext
	|
	|-RVA: 0xF33D80 Offset: 0xF33D80 VA: 0xF33D80
	|-Dictionary.KeyCollection.Enumerator<object, float>.MoveNext
	|
	|-RVA: 0xF33DC8 Offset: 0xF33DC8 VA: 0xF33DC8
	|-Dictionary.KeyCollection.Enumerator<object, uint>.MoveNext
	|
	|-RVA: 0xF33E10 Offset: 0xF33E10 VA: 0xF33E10
	|-Dictionary.KeyCollection.Enumerator<object, UInt32Enum>.MoveNext
	|
	|-RVA: 0xF33E58 Offset: 0xF33E58 VA: 0xF33E58
	|-Dictionary.KeyCollection.Enumerator<object, Playable>.MoveNext
	|
	|-RVA: 0xF33EA0 Offset: 0xF33EA0 VA: 0xF33EA0
	|-Dictionary.KeyCollection.Enumerator<HandleRef, object>.MoveNext
	|
	|-RVA: 0xF33EEC Offset: 0xF33EEC VA: 0xF33EEC
	|-Dictionary.KeyCollection.Enumerator<float, int>.MoveNext
	|
	|-RVA: 0xF33F34 Offset: 0xF33F34 VA: 0xF33F34
	|-Dictionary.KeyCollection.Enumerator<uint, int>.MoveNext
	|
	|-RVA: 0xF33F7C Offset: 0xF33F7C VA: 0xF33F7C
	|-Dictionary.KeyCollection.Enumerator<uint, object>.MoveNext
	|
	|-RVA: 0xF33FC4 Offset: 0xF33FC4 VA: 0xF33FC4
	|-Dictionary.KeyCollection.Enumerator<ValueTuple<object, int>, object>.MoveNext
	|
	|-RVA: 0xF34010 Offset: 0xF34010 VA: 0xF34010
	|-Dictionary.KeyCollection.Enumerator<TerrainUtility.TerrainMap.TileCoord, object>.MoveNext
	|-Dictionary.KeyCollection.Enumerator<TerrainUtility.TerrainMap.TileCoord, Terrain>.MoveNext
	|
	|-RVA: 0xF34058 Offset: 0xF34058 VA: 0xF34058
	|-Dictionary.KeyCollection.Enumerator<Vector2Int, HalfEdgeMesh.HalfEdge>.MoveNext
	|
	|-RVA: 0xF340A4 Offset: 0xF340A4 VA: 0xF340A4
	|-Dictionary.KeyCollection.Enumerator<Vector3, HalfEdgeMesh.Vertex>.MoveNext
	|
	|-RVA: 0xF340F4 Offset: 0xF340F4 VA: 0xF340F4
	|-Dictionary.KeyCollection.Enumerator<Vector3, Vector3>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public TKey get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF338C0 Offset: 0xF338C0 VA: 0xF338C0
	|-Dictionary.KeyCollection.Enumerator<ClubTransfersScreen.ClubTransfersTabs, GameObject>.get_Current
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, object>.get_Current
	|
	|-RVA: 0xF32DFC Offset: 0xF32DFC VA: 0xF32DFC
	|-Dictionary.KeyCollection.Enumerator<CompStatsInfo, CompetitionStatsContainer>.get_Current
	|-Dictionary.KeyCollection.Enumerator<CompStatsInfo, object>.get_Current
	|
	|-RVA: 0xF33048 Offset: 0xF33048 VA: 0xF33048
	|-Dictionary.KeyCollection.Enumerator<byte, List<string>>.get_Current
	|-Dictionary.KeyCollection.Enumerator<byte, object>.get_Current
	|
	|-RVA: 0xF33000 Offset: 0xF33000 VA: 0xF33000
	|-Dictionary.KeyCollection.Enumerator<byte, int>.get_Current
	|
	|-RVA: 0xF33124 Offset: 0xF33124 VA: 0xF33124
	|-Dictionary.KeyCollection.Enumerator<DateTime, int>.get_Current
	|
	|-RVA: 0xF3316C Offset: 0xF3316C VA: 0xF3316C
	|-Dictionary.KeyCollection.Enumerator<double, string>.get_Current
	|-Dictionary.KeyCollection.Enumerator<double, object>.get_Current
	|
	|-RVA: 0xF33320 Offset: 0xF33320 VA: 0xF33320
	|-Dictionary.KeyCollection.Enumerator<short, Club>.get_Current
	|-Dictionary.KeyCollection.Enumerator<short, StatContainer>.get_Current
	|-Dictionary.KeyCollection.Enumerator<short, List<short>>.get_Current
	|-Dictionary.KeyCollection.Enumerator<short, List<string>>.get_Current
	|-Dictionary.KeyCollection.Enumerator<short, string>.get_Current
	|-Dictionary.KeyCollection.Enumerator<short, object>.get_Current
	|
	|-RVA: 0xF33290 Offset: 0xF33290 VA: 0xF33290
	|-Dictionary.KeyCollection.Enumerator<short, double>.get_Current
	|
	|-RVA: 0xF336C8 Offset: 0xF336C8 VA: 0xF336C8
	|-Dictionary.KeyCollection.Enumerator<int, Club>.get_Current
	|-Dictionary.KeyCollection.Enumerator<int, CoachReport>.get_Current
	|-Dictionary.KeyCollection.Enumerator<int, ContinentalComp>.get_Current
	|-Dictionary.KeyCollection.Enumerator<int, CountryData>.get_Current
	|-Dictionary.KeyCollection.Enumerator<int, CupData>.get_Current
	|-Dictionary.KeyCollection.Enumerator<int, FreeAgent>.get_Current
	|-Dictionary.KeyCollection.Enumerator<int, LeagueData>.get_Current
	|-Dictionary.KeyCollection.Enumerator<int, ManagerData>.get_Current
	|-Dictionary.KeyCollection.Enumerator<int, MatchReportPlayer>.get_Current
	|-Dictionary.KeyCollection.Enumerator<int, PlayerCareerStats>.get_Current
	|-Dictionary.KeyCollection.Enumerator<int, PlayerData>.get_Current
	|-Dictionary.KeyCollection.Enumerator<int, PlayerShortlist>.get_Current
	|-Dictionary.KeyCollection.Enumerator<int, PlayerStatusInfo>.get_Current
	|-Dictionary.KeyCollection.Enumerator<int, SaveMetadata>.get_Current
	|-Dictionary.KeyCollection.Enumerator<int, StadiumData>.get_Current
	|-Dictionary.KeyCollection.Enumerator<int, Staff>.get_Current
	|-Dictionary.KeyCollection.Enumerator<int, List<short>>.get_Current
	|-Dictionary.KeyCollection.Enumerator<int, List<int>>.get_Current
	|-Dictionary.KeyCollection.Enumerator<int, string>.get_Current
	|-Dictionary.KeyCollection.Enumerator<int, string[]>.get_Current
	|-Dictionary.KeyCollection.Enumerator<int, GameObject>.get_Current
	|-Dictionary.KeyCollection.Enumerator<int, object>.get_Current
	|
	|-RVA: 0xF333B0 Offset: 0xF333B0 VA: 0xF333B0
	|-Dictionary.KeyCollection.Enumerator<int, bool>.get_Current
	|
	|-RVA: 0xF333F8 Offset: 0xF333F8 VA: 0xF333F8
	|-Dictionary.KeyCollection.Enumerator<int, byte>.get_Current
	|
	|-RVA: 0xF335A8 Offset: 0xF335A8 VA: 0xF335A8
	|-Dictionary.KeyCollection.Enumerator<int, int>.get_Current
	|
	|-RVA: 0xF33710 Offset: 0xF33710 VA: 0xF33710
	|-Dictionary.KeyCollection.Enumerator<int, float>.get_Current
	|
	|-RVA: 0xF33CF8 Offset: 0xF33CF8 VA: 0xF33CF8
	|-Dictionary.KeyCollection.Enumerator<ParameterExpression, LocalVariable>.get_Current
	|-Dictionary.KeyCollection.Enumerator<string, MultiplayerParticipant>.get_Current
	|-Dictionary.KeyCollection.Enumerator<string, SeasonStatsContainer>.get_Current
	|-Dictionary.KeyCollection.Enumerator<string, JSONNode>.get_Current
	|-Dictionary.KeyCollection.Enumerator<string, List<double>>.get_Current
	|-Dictionary.KeyCollection.Enumerator<string, object>.get_Current
	|-Dictionary.KeyCollection.Enumerator<string, JSONNode>.get_Current
	|-Dictionary.KeyCollection.Enumerator<object, object>.get_Current
	|-Dictionary.KeyCollection.Enumerator<string, string>.get_Current
	|
	|-RVA: 0xF33AB8 Offset: 0xF33AB8 VA: 0xF33AB8
	|-Dictionary.KeyCollection.Enumerator<string, SQLiteConnection.IndexInfo>.get_Current
	|-Dictionary.KeyCollection.Enumerator<object, SQLiteConnection.IndexInfo>.get_Current
	|
	|-RVA: 0xF33B00 Offset: 0xF33B00 VA: 0xF33B00
	|-Dictionary.KeyCollection.Enumerator<string, bool>.get_Current
	|-Dictionary.KeyCollection.Enumerator<object, bool>.get_Current
	|
	|-RVA: 0xF33B48 Offset: 0xF33B48 VA: 0xF33B48
	|-Dictionary.KeyCollection.Enumerator<string, byte>.get_Current
	|-Dictionary.KeyCollection.Enumerator<object, byte>.get_Current
	|
	|-RVA: 0xF33BD8 Offset: 0xF33BD8 VA: 0xF33BD8
	|-Dictionary.KeyCollection.Enumerator<string, double>.get_Current
	|-Dictionary.KeyCollection.Enumerator<object, double>.get_Current
	|
	|-RVA: 0xF34018 Offset: 0xF34018 VA: 0xF34018
	|-Dictionary.KeyCollection.Enumerator<TerrainUtility.TerrainMap.TileCoord, Terrain>.get_Current
	|-Dictionary.KeyCollection.Enumerator<TerrainUtility.TerrainMap.TileCoord, object>.get_Current
	|
	|-RVA: 0xF32D18 Offset: 0xF32D18 VA: 0xF32D18
	|-Dictionary.KeyCollection.Enumerator<ChartSparseDataSource.KeyElement, double>.get_Current
	|
	|-RVA: 0xF32D64 Offset: 0xF32D64 VA: 0xF32D64
	|-Dictionary.KeyCollection.Enumerator<ChartItemIndex, object>.get_Current
	|
	|-RVA: 0xF32DB0 Offset: 0xF32DB0 VA: 0xF32DB0
	|-Dictionary.KeyCollection.Enumerator<DoubleVector3, KeyValuePair<object, object>>.get_Current
	|
	|-RVA: 0xF32E44 Offset: 0xF32E44 VA: 0xF32E44
	|-Dictionary.KeyCollection.Enumerator<XPathNodeRef, XPathNodeRef>.get_Current
	|
	|-RVA: 0xF32E90 Offset: 0xF32E90 VA: 0xF32E90
	|-Dictionary.KeyCollection.Enumerator<BSYMMGR.TypeArrayKey, object>.get_Current
	|
	|-RVA: 0xF32EDC Offset: 0xF32EDC VA: 0xF32EDC
	|-Dictionary.KeyCollection.Enumerator<KeyPair<object, object>, object>.get_Current
	|
	|-RVA: 0xF32F28 Offset: 0xF32F28 VA: 0xF32F28
	|-Dictionary.KeyCollection.Enumerator<byte, CupWeekNumInfo>.get_Current
	|
	|-RVA: 0xF32F70 Offset: 0xF32F70 VA: 0xF32F70
	|-Dictionary.KeyCollection.Enumerator<byte, bool>.get_Current
	|
	|-RVA: 0xF32FB8 Offset: 0xF32FB8 VA: 0xF32FB8
	|-Dictionary.KeyCollection.Enumerator<byte, byte>.get_Current
	|
	|-RVA: 0xF33090 Offset: 0xF33090 VA: 0xF33090
	|-Dictionary.KeyCollection.Enumerator<byte, float>.get_Current
	|
	|-RVA: 0xF330D8 Offset: 0xF330D8 VA: 0xF330D8
	|-Dictionary.KeyCollection.Enumerator<KeyValuePair<object, object>, object>.get_Current
	|
	|-RVA: 0xF331B4 Offset: 0xF331B4 VA: 0xF331B4
	|-Dictionary.KeyCollection.Enumerator<Guid, object>.get_Current
	|
	|-RVA: 0xF33200 Offset: 0xF33200 VA: 0xF33200
	|-Dictionary.KeyCollection.Enumerator<short, byte>.get_Current
	|
	|-RVA: 0xF33248 Offset: 0xF33248 VA: 0xF33248
	|-Dictionary.KeyCollection.Enumerator<short, DateTime>.get_Current
	|
	|-RVA: 0xF332D8 Offset: 0xF332D8 VA: 0xF332D8
	|-Dictionary.KeyCollection.Enumerator<short, short>.get_Current
	|
	|-RVA: 0xF33368 Offset: 0xF33368 VA: 0xF33368
	|-Dictionary.KeyCollection.Enumerator<short, float>.get_Current
	|
	|-RVA: 0xF33440 Offset: 0xF33440 VA: 0xF33440
	|-Dictionary.KeyCollection.Enumerator<int, char>.get_Current
	|
	|-RVA: 0xF33488 Offset: 0xF33488 VA: 0xF33488
	|-Dictionary.KeyCollection.Enumerator<int, KeyValuePair<object, float>>.get_Current
	|
	|-RVA: 0xF334D0 Offset: 0xF334D0 VA: 0xF334D0
	|-Dictionary.KeyCollection.Enumerator<int, DateTime>.get_Current
	|
	|-RVA: 0xF33518 Offset: 0xF33518 VA: 0xF33518
	|-Dictionary.KeyCollection.Enumerator<int, double>.get_Current
	|
	|-RVA: 0xF33560 Offset: 0xF33560 VA: 0xF33560
	|-Dictionary.KeyCollection.Enumerator<int, short>.get_Current
	|
	|-RVA: 0xF335F0 Offset: 0xF335F0 VA: 0xF335F0
	|-Dictionary.KeyCollection.Enumerator<int, Int32Enum>.get_Current
	|
	|-RVA: 0xF33638 Offset: 0xF33638 VA: 0xF33638
	|-Dictionary.KeyCollection.Enumerator<int, long>.get_Current
	|
	|-RVA: 0xF33680 Offset: 0xF33680 VA: 0xF33680
	|-Dictionary.KeyCollection.Enumerator<int, IntPtr>.get_Current
	|
	|-RVA: 0xF33758 Offset: 0xF33758 VA: 0xF33758
	|-Dictionary.KeyCollection.Enumerator<int, Vector3>.get_Current
	|
	|-RVA: 0xF337A0 Offset: 0xF337A0 VA: 0xF337A0
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, bool>.get_Current
	|
	|-RVA: 0xF337E8 Offset: 0xF337E8 VA: 0xF337E8
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, double>.get_Current
	|
	|-RVA: 0xF33830 Offset: 0xF33830 VA: 0xF33830
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, int>.get_Current
	|
	|-RVA: 0xF33878 Offset: 0xF33878 VA: 0xF33878
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, Int32Enum>.get_Current
	|
	|-RVA: 0xF33908 Offset: 0xF33908 VA: 0xF33908
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, float>.get_Current
	|
	|-RVA: 0xF33950 Offset: 0xF33950 VA: 0xF33950
	|-Dictionary.KeyCollection.Enumerator<long, object>.get_Current
	|
	|-RVA: 0xF33998 Offset: 0xF33998 VA: 0xF33998
	|-Dictionary.KeyCollection.Enumerator<IntPtr, object>.get_Current
	|
	|-RVA: 0xF339E0 Offset: 0xF339E0 VA: 0xF339E0
	|-Dictionary.KeyCollection.Enumerator<object, ES2Header>.get_Current
	|
	|-RVA: 0xF33A28 Offset: 0xF33A28 VA: 0xF33A28
	|-Dictionary.KeyCollection.Enumerator<object, ES2Tag>.get_Current
	|
	|-RVA: 0xF33A70 Offset: 0xF33A70 VA: 0xF33A70
	|-Dictionary.KeyCollection.Enumerator<object, XPathNodeRef>.get_Current
	|
	|-RVA: 0xF33B90 Offset: 0xF33B90 VA: 0xF33B90
	|-Dictionary.KeyCollection.Enumerator<object, Decimal>.get_Current
	|
	|-RVA: 0xF33C20 Offset: 0xF33C20 VA: 0xF33C20
	|-Dictionary.KeyCollection.Enumerator<object, short>.get_Current
	|
	|-RVA: 0xF33C68 Offset: 0xF33C68 VA: 0xF33C68
	|-Dictionary.KeyCollection.Enumerator<object, int>.get_Current
	|
	|-RVA: 0xF33CB0 Offset: 0xF33CB0 VA: 0xF33CB0
	|-Dictionary.KeyCollection.Enumerator<object, Int32Enum>.get_Current
	|
	|-RVA: 0xF33D40 Offset: 0xF33D40 VA: 0xF33D40
	|-Dictionary.KeyCollection.Enumerator<object, ResourceLocator>.get_Current
	|
	|-RVA: 0xF33D88 Offset: 0xF33D88 VA: 0xF33D88
	|-Dictionary.KeyCollection.Enumerator<object, float>.get_Current
	|
	|-RVA: 0xF33DD0 Offset: 0xF33DD0 VA: 0xF33DD0
	|-Dictionary.KeyCollection.Enumerator<object, uint>.get_Current
	|
	|-RVA: 0xF33E18 Offset: 0xF33E18 VA: 0xF33E18
	|-Dictionary.KeyCollection.Enumerator<object, UInt32Enum>.get_Current
	|
	|-RVA: 0xF33E60 Offset: 0xF33E60 VA: 0xF33E60
	|-Dictionary.KeyCollection.Enumerator<object, Playable>.get_Current
	|
	|-RVA: 0xF33EA8 Offset: 0xF33EA8 VA: 0xF33EA8
	|-Dictionary.KeyCollection.Enumerator<HandleRef, object>.get_Current
	|
	|-RVA: 0xF33EF4 Offset: 0xF33EF4 VA: 0xF33EF4
	|-Dictionary.KeyCollection.Enumerator<float, int>.get_Current
	|
	|-RVA: 0xF33F3C Offset: 0xF33F3C VA: 0xF33F3C
	|-Dictionary.KeyCollection.Enumerator<uint, int>.get_Current
	|
	|-RVA: 0xF33F84 Offset: 0xF33F84 VA: 0xF33F84
	|-Dictionary.KeyCollection.Enumerator<uint, object>.get_Current
	|
	|-RVA: 0xF33FCC Offset: 0xF33FCC VA: 0xF33FCC
	|-Dictionary.KeyCollection.Enumerator<ValueTuple<object, int>, object>.get_Current
	|
	|-RVA: 0xF34060 Offset: 0xF34060 VA: 0xF34060
	|-Dictionary.KeyCollection.Enumerator<Vector2Int, HalfEdgeMesh.HalfEdge>.get_Current
	|
	|-RVA: 0xF340AC Offset: 0xF340AC VA: 0xF340AC
	|-Dictionary.KeyCollection.Enumerator<Vector3, HalfEdgeMesh.Vertex>.get_Current
	|
	|-RVA: 0xF340FC Offset: 0xF340FC VA: 0xF340FC
	|-Dictionary.KeyCollection.Enumerator<Vector3, Vector3>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF32D24 Offset: 0xF32D24 VA: 0xF32D24
	|-Dictionary.KeyCollection.Enumerator<ChartSparseDataSource.KeyElement, double>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF32D6C Offset: 0xF32D6C VA: 0xF32D6C
	|-Dictionary.KeyCollection.Enumerator<ChartItemIndex, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF32DBC Offset: 0xF32DBC VA: 0xF32DBC
	|-Dictionary.KeyCollection.Enumerator<DoubleVector3, KeyValuePair<object, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF32E04 Offset: 0xF32E04 VA: 0xF32E04
	|-Dictionary.KeyCollection.Enumerator<CompStatsInfo, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF32E50 Offset: 0xF32E50 VA: 0xF32E50
	|-Dictionary.KeyCollection.Enumerator<XPathNodeRef, XPathNodeRef>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF32E9C Offset: 0xF32E9C VA: 0xF32E9C
	|-Dictionary.KeyCollection.Enumerator<BSYMMGR.TypeArrayKey, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF32EE8 Offset: 0xF32EE8 VA: 0xF32EE8
	|-Dictionary.KeyCollection.Enumerator<KeyPair<object, object>, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF32F30 Offset: 0xF32F30 VA: 0xF32F30
	|-Dictionary.KeyCollection.Enumerator<byte, CupWeekNumInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF32F78 Offset: 0xF32F78 VA: 0xF32F78
	|-Dictionary.KeyCollection.Enumerator<byte, bool>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF32FC0 Offset: 0xF32FC0 VA: 0xF32FC0
	|-Dictionary.KeyCollection.Enumerator<byte, byte>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33008 Offset: 0xF33008 VA: 0xF33008
	|-Dictionary.KeyCollection.Enumerator<byte, int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33050 Offset: 0xF33050 VA: 0xF33050
	|-Dictionary.KeyCollection.Enumerator<byte, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33098 Offset: 0xF33098 VA: 0xF33098
	|-Dictionary.KeyCollection.Enumerator<byte, float>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF330E4 Offset: 0xF330E4 VA: 0xF330E4
	|-Dictionary.KeyCollection.Enumerator<KeyValuePair<object, object>, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3312C Offset: 0xF3312C VA: 0xF3312C
	|-Dictionary.KeyCollection.Enumerator<DateTime, int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33174 Offset: 0xF33174 VA: 0xF33174
	|-Dictionary.KeyCollection.Enumerator<double, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF331C0 Offset: 0xF331C0 VA: 0xF331C0
	|-Dictionary.KeyCollection.Enumerator<Guid, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33208 Offset: 0xF33208 VA: 0xF33208
	|-Dictionary.KeyCollection.Enumerator<short, byte>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33250 Offset: 0xF33250 VA: 0xF33250
	|-Dictionary.KeyCollection.Enumerator<short, DateTime>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33298 Offset: 0xF33298 VA: 0xF33298
	|-Dictionary.KeyCollection.Enumerator<short, double>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF332E0 Offset: 0xF332E0 VA: 0xF332E0
	|-Dictionary.KeyCollection.Enumerator<short, short>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33328 Offset: 0xF33328 VA: 0xF33328
	|-Dictionary.KeyCollection.Enumerator<short, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33370 Offset: 0xF33370 VA: 0xF33370
	|-Dictionary.KeyCollection.Enumerator<short, float>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF333B8 Offset: 0xF333B8 VA: 0xF333B8
	|-Dictionary.KeyCollection.Enumerator<int, bool>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33400 Offset: 0xF33400 VA: 0xF33400
	|-Dictionary.KeyCollection.Enumerator<int, byte>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33448 Offset: 0xF33448 VA: 0xF33448
	|-Dictionary.KeyCollection.Enumerator<int, char>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33490 Offset: 0xF33490 VA: 0xF33490
	|-Dictionary.KeyCollection.Enumerator<int, KeyValuePair<object, float>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF334D8 Offset: 0xF334D8 VA: 0xF334D8
	|-Dictionary.KeyCollection.Enumerator<int, DateTime>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33520 Offset: 0xF33520 VA: 0xF33520
	|-Dictionary.KeyCollection.Enumerator<int, double>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33568 Offset: 0xF33568 VA: 0xF33568
	|-Dictionary.KeyCollection.Enumerator<int, short>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF335B0 Offset: 0xF335B0 VA: 0xF335B0
	|-Dictionary.KeyCollection.Enumerator<int, int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF335F8 Offset: 0xF335F8 VA: 0xF335F8
	|-Dictionary.KeyCollection.Enumerator<int, Int32Enum>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33640 Offset: 0xF33640 VA: 0xF33640
	|-Dictionary.KeyCollection.Enumerator<int, long>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33688 Offset: 0xF33688 VA: 0xF33688
	|-Dictionary.KeyCollection.Enumerator<int, IntPtr>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF336D0 Offset: 0xF336D0 VA: 0xF336D0
	|-Dictionary.KeyCollection.Enumerator<int, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33718 Offset: 0xF33718 VA: 0xF33718
	|-Dictionary.KeyCollection.Enumerator<int, float>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33760 Offset: 0xF33760 VA: 0xF33760
	|-Dictionary.KeyCollection.Enumerator<int, Vector3>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF337A8 Offset: 0xF337A8 VA: 0xF337A8
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, bool>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF337F0 Offset: 0xF337F0 VA: 0xF337F0
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, double>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33838 Offset: 0xF33838 VA: 0xF33838
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33880 Offset: 0xF33880 VA: 0xF33880
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, Int32Enum>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF338C8 Offset: 0xF338C8 VA: 0xF338C8
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33910 Offset: 0xF33910 VA: 0xF33910
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, float>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33958 Offset: 0xF33958 VA: 0xF33958
	|-Dictionary.KeyCollection.Enumerator<long, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF339A0 Offset: 0xF339A0 VA: 0xF339A0
	|-Dictionary.KeyCollection.Enumerator<IntPtr, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF339E8 Offset: 0xF339E8 VA: 0xF339E8
	|-Dictionary.KeyCollection.Enumerator<object, ES2Header>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33A30 Offset: 0xF33A30 VA: 0xF33A30
	|-Dictionary.KeyCollection.Enumerator<object, ES2Tag>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33A78 Offset: 0xF33A78 VA: 0xF33A78
	|-Dictionary.KeyCollection.Enumerator<object, XPathNodeRef>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33AC0 Offset: 0xF33AC0 VA: 0xF33AC0
	|-Dictionary.KeyCollection.Enumerator<object, SQLiteConnection.IndexInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33B08 Offset: 0xF33B08 VA: 0xF33B08
	|-Dictionary.KeyCollection.Enumerator<object, bool>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33B50 Offset: 0xF33B50 VA: 0xF33B50
	|-Dictionary.KeyCollection.Enumerator<object, byte>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33B98 Offset: 0xF33B98 VA: 0xF33B98
	|-Dictionary.KeyCollection.Enumerator<object, Decimal>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33BE0 Offset: 0xF33BE0 VA: 0xF33BE0
	|-Dictionary.KeyCollection.Enumerator<object, double>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33C28 Offset: 0xF33C28 VA: 0xF33C28
	|-Dictionary.KeyCollection.Enumerator<object, short>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33C70 Offset: 0xF33C70 VA: 0xF33C70
	|-Dictionary.KeyCollection.Enumerator<object, int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33CB8 Offset: 0xF33CB8 VA: 0xF33CB8
	|-Dictionary.KeyCollection.Enumerator<object, Int32Enum>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33D00 Offset: 0xF33D00 VA: 0xF33D00
	|-Dictionary.KeyCollection.Enumerator<object, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33D48 Offset: 0xF33D48 VA: 0xF33D48
	|-Dictionary.KeyCollection.Enumerator<object, ResourceLocator>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33D90 Offset: 0xF33D90 VA: 0xF33D90
	|-Dictionary.KeyCollection.Enumerator<object, float>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33DD8 Offset: 0xF33DD8 VA: 0xF33DD8
	|-Dictionary.KeyCollection.Enumerator<object, uint>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33E20 Offset: 0xF33E20 VA: 0xF33E20
	|-Dictionary.KeyCollection.Enumerator<object, UInt32Enum>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33E68 Offset: 0xF33E68 VA: 0xF33E68
	|-Dictionary.KeyCollection.Enumerator<object, Playable>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33EB4 Offset: 0xF33EB4 VA: 0xF33EB4
	|-Dictionary.KeyCollection.Enumerator<HandleRef, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33EFC Offset: 0xF33EFC VA: 0xF33EFC
	|-Dictionary.KeyCollection.Enumerator<float, int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33F44 Offset: 0xF33F44 VA: 0xF33F44
	|-Dictionary.KeyCollection.Enumerator<uint, int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33F8C Offset: 0xF33F8C VA: 0xF33F8C
	|-Dictionary.KeyCollection.Enumerator<uint, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF33FD8 Offset: 0xF33FD8 VA: 0xF33FD8
	|-Dictionary.KeyCollection.Enumerator<ValueTuple<object, int>, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34020 Offset: 0xF34020 VA: 0xF34020
	|-Dictionary.KeyCollection.Enumerator<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34068 Offset: 0xF34068 VA: 0xF34068
	|-Dictionary.KeyCollection.Enumerator<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF340B8 Offset: 0xF340B8 VA: 0xF340B8
	|-Dictionary.KeyCollection.Enumerator<Vector3, HalfEdgeMesh.Vertex>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34108 Offset: 0xF34108 VA: 0xF34108
	|-Dictionary.KeyCollection.Enumerator<Vector3, Vector3>.System.Collections.IEnumerator.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF32D2C Offset: 0xF32D2C VA: 0xF32D2C
	|-Dictionary.KeyCollection.Enumerator<ChartSparseDataSource.KeyElement, double>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF32D74 Offset: 0xF32D74 VA: 0xF32D74
	|-Dictionary.KeyCollection.Enumerator<ChartItemIndex, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF32DC4 Offset: 0xF32DC4 VA: 0xF32DC4
	|-Dictionary.KeyCollection.Enumerator<DoubleVector3, KeyValuePair<object, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF32E0C Offset: 0xF32E0C VA: 0xF32E0C
	|-Dictionary.KeyCollection.Enumerator<CompStatsInfo, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF32E58 Offset: 0xF32E58 VA: 0xF32E58
	|-Dictionary.KeyCollection.Enumerator<XPathNodeRef, XPathNodeRef>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF32EA4 Offset: 0xF32EA4 VA: 0xF32EA4
	|-Dictionary.KeyCollection.Enumerator<BSYMMGR.TypeArrayKey, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF32EF0 Offset: 0xF32EF0 VA: 0xF32EF0
	|-Dictionary.KeyCollection.Enumerator<KeyPair<object, object>, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF32F38 Offset: 0xF32F38 VA: 0xF32F38
	|-Dictionary.KeyCollection.Enumerator<byte, CupWeekNumInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF32F80 Offset: 0xF32F80 VA: 0xF32F80
	|-Dictionary.KeyCollection.Enumerator<byte, bool>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF32FC8 Offset: 0xF32FC8 VA: 0xF32FC8
	|-Dictionary.KeyCollection.Enumerator<byte, byte>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33010 Offset: 0xF33010 VA: 0xF33010
	|-Dictionary.KeyCollection.Enumerator<byte, int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33058 Offset: 0xF33058 VA: 0xF33058
	|-Dictionary.KeyCollection.Enumerator<byte, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF330A0 Offset: 0xF330A0 VA: 0xF330A0
	|-Dictionary.KeyCollection.Enumerator<byte, float>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF330EC Offset: 0xF330EC VA: 0xF330EC
	|-Dictionary.KeyCollection.Enumerator<KeyValuePair<object, object>, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33134 Offset: 0xF33134 VA: 0xF33134
	|-Dictionary.KeyCollection.Enumerator<DateTime, int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3317C Offset: 0xF3317C VA: 0xF3317C
	|-Dictionary.KeyCollection.Enumerator<double, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF331C8 Offset: 0xF331C8 VA: 0xF331C8
	|-Dictionary.KeyCollection.Enumerator<Guid, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33210 Offset: 0xF33210 VA: 0xF33210
	|-Dictionary.KeyCollection.Enumerator<short, byte>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33258 Offset: 0xF33258 VA: 0xF33258
	|-Dictionary.KeyCollection.Enumerator<short, DateTime>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF332A0 Offset: 0xF332A0 VA: 0xF332A0
	|-Dictionary.KeyCollection.Enumerator<short, double>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF332E8 Offset: 0xF332E8 VA: 0xF332E8
	|-Dictionary.KeyCollection.Enumerator<short, short>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33330 Offset: 0xF33330 VA: 0xF33330
	|-Dictionary.KeyCollection.Enumerator<short, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33378 Offset: 0xF33378 VA: 0xF33378
	|-Dictionary.KeyCollection.Enumerator<short, float>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF333C0 Offset: 0xF333C0 VA: 0xF333C0
	|-Dictionary.KeyCollection.Enumerator<int, bool>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33408 Offset: 0xF33408 VA: 0xF33408
	|-Dictionary.KeyCollection.Enumerator<int, byte>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33450 Offset: 0xF33450 VA: 0xF33450
	|-Dictionary.KeyCollection.Enumerator<int, char>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33498 Offset: 0xF33498 VA: 0xF33498
	|-Dictionary.KeyCollection.Enumerator<int, KeyValuePair<object, float>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF334E0 Offset: 0xF334E0 VA: 0xF334E0
	|-Dictionary.KeyCollection.Enumerator<int, DateTime>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33528 Offset: 0xF33528 VA: 0xF33528
	|-Dictionary.KeyCollection.Enumerator<int, double>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33570 Offset: 0xF33570 VA: 0xF33570
	|-Dictionary.KeyCollection.Enumerator<int, short>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF335B8 Offset: 0xF335B8 VA: 0xF335B8
	|-Dictionary.KeyCollection.Enumerator<int, int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33600 Offset: 0xF33600 VA: 0xF33600
	|-Dictionary.KeyCollection.Enumerator<int, Int32Enum>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33648 Offset: 0xF33648 VA: 0xF33648
	|-Dictionary.KeyCollection.Enumerator<int, long>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33690 Offset: 0xF33690 VA: 0xF33690
	|-Dictionary.KeyCollection.Enumerator<int, IntPtr>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF336D8 Offset: 0xF336D8 VA: 0xF336D8
	|-Dictionary.KeyCollection.Enumerator<int, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33720 Offset: 0xF33720 VA: 0xF33720
	|-Dictionary.KeyCollection.Enumerator<int, float>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33768 Offset: 0xF33768 VA: 0xF33768
	|-Dictionary.KeyCollection.Enumerator<int, Vector3>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF337B0 Offset: 0xF337B0 VA: 0xF337B0
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, bool>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF337F8 Offset: 0xF337F8 VA: 0xF337F8
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, double>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33840 Offset: 0xF33840 VA: 0xF33840
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33888 Offset: 0xF33888 VA: 0xF33888
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, Int32Enum>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF338D0 Offset: 0xF338D0 VA: 0xF338D0
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33918 Offset: 0xF33918 VA: 0xF33918
	|-Dictionary.KeyCollection.Enumerator<Int32Enum, float>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33960 Offset: 0xF33960 VA: 0xF33960
	|-Dictionary.KeyCollection.Enumerator<long, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF339A8 Offset: 0xF339A8 VA: 0xF339A8
	|-Dictionary.KeyCollection.Enumerator<IntPtr, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF339F0 Offset: 0xF339F0 VA: 0xF339F0
	|-Dictionary.KeyCollection.Enumerator<object, ES2Header>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33A38 Offset: 0xF33A38 VA: 0xF33A38
	|-Dictionary.KeyCollection.Enumerator<object, ES2Tag>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33A80 Offset: 0xF33A80 VA: 0xF33A80
	|-Dictionary.KeyCollection.Enumerator<object, XPathNodeRef>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33AC8 Offset: 0xF33AC8 VA: 0xF33AC8
	|-Dictionary.KeyCollection.Enumerator<object, SQLiteConnection.IndexInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33B10 Offset: 0xF33B10 VA: 0xF33B10
	|-Dictionary.KeyCollection.Enumerator<object, bool>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33B58 Offset: 0xF33B58 VA: 0xF33B58
	|-Dictionary.KeyCollection.Enumerator<object, byte>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33BA0 Offset: 0xF33BA0 VA: 0xF33BA0
	|-Dictionary.KeyCollection.Enumerator<object, Decimal>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33BE8 Offset: 0xF33BE8 VA: 0xF33BE8
	|-Dictionary.KeyCollection.Enumerator<object, double>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33C30 Offset: 0xF33C30 VA: 0xF33C30
	|-Dictionary.KeyCollection.Enumerator<object, short>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33C78 Offset: 0xF33C78 VA: 0xF33C78
	|-Dictionary.KeyCollection.Enumerator<object, int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33CC0 Offset: 0xF33CC0 VA: 0xF33CC0
	|-Dictionary.KeyCollection.Enumerator<object, Int32Enum>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33D08 Offset: 0xF33D08 VA: 0xF33D08
	|-Dictionary.KeyCollection.Enumerator<object, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33D50 Offset: 0xF33D50 VA: 0xF33D50
	|-Dictionary.KeyCollection.Enumerator<object, ResourceLocator>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33D98 Offset: 0xF33D98 VA: 0xF33D98
	|-Dictionary.KeyCollection.Enumerator<object, float>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33DE0 Offset: 0xF33DE0 VA: 0xF33DE0
	|-Dictionary.KeyCollection.Enumerator<object, uint>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33E28 Offset: 0xF33E28 VA: 0xF33E28
	|-Dictionary.KeyCollection.Enumerator<object, UInt32Enum>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33E70 Offset: 0xF33E70 VA: 0xF33E70
	|-Dictionary.KeyCollection.Enumerator<object, Playable>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33EBC Offset: 0xF33EBC VA: 0xF33EBC
	|-Dictionary.KeyCollection.Enumerator<HandleRef, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33F04 Offset: 0xF33F04 VA: 0xF33F04
	|-Dictionary.KeyCollection.Enumerator<float, int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33F4C Offset: 0xF33F4C VA: 0xF33F4C
	|-Dictionary.KeyCollection.Enumerator<uint, int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33F94 Offset: 0xF33F94 VA: 0xF33F94
	|-Dictionary.KeyCollection.Enumerator<uint, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF33FE0 Offset: 0xF33FE0 VA: 0xF33FE0
	|-Dictionary.KeyCollection.Enumerator<ValueTuple<object, int>, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34028 Offset: 0xF34028 VA: 0xF34028
	|-Dictionary.KeyCollection.Enumerator<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34070 Offset: 0xF34070 VA: 0xF34070
	|-Dictionary.KeyCollection.Enumerator<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF340C0 Offset: 0xF340C0 VA: 0xF340C0
	|-Dictionary.KeyCollection.Enumerator<Vector3, HalfEdgeMesh.Vertex>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34110 Offset: 0xF34110 VA: 0xF34110
	|-Dictionary.KeyCollection.Enumerator<Vector3, Vector3>.System.Collections.IEnumerator.Reset
	*/
}

// Namespace: 
[DebuggerTypeProxyAttribute] // RVA: 0xD953A8 Offset: 0xD953A8 VA: 0xD953A8
[DebuggerDisplayAttribute] // RVA: 0xD953A8 Offset: 0xD953A8 VA: 0xD953A8
[Serializable]
