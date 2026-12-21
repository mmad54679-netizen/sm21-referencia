// namespace: (global)
// kind: class
// source: dump.cs lines 129759-132651

public sealed class Dictionary.KeyCollection<TKey, TValue> : ICollection<TKey>, IEnumerable<TKey>, IEnumerable, ICollection, IReadOnlyCollection<TKey> // TypeDefIndex: 1486
{
	// Fields
	private Dictionary<TKey, TValue> dictionary; // 0x0

	// Properties
	public int Count { get; }
	private bool System.Collections.Generic.ICollection<TKey>.IsReadOnly { get; }
	private object System.Collections.ICollection.SyncRoot { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(Dictionary<TKey, TValue> dictionary) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x17EB0B0 Offset: 0x17EB0B0 VA: 0x17EB0B0
	|-Dictionary.KeyCollection<ChartSparseDataSource.KeyElement, double>..ctor
	|
	|-RVA: 0x17EBA78 Offset: 0x17EBA78 VA: 0x17EBA78
	|-Dictionary.KeyCollection<ChartItemIndex, object>..ctor
	|
	|-RVA: 0x17EC440 Offset: 0x17EC440 VA: 0x17EC440
	|-Dictionary.KeyCollection<DoubleVector3, KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x243AF90 Offset: 0x243AF90 VA: 0x243AF90
	|-Dictionary.KeyCollection<CompStatsInfo, object>..ctor
	|
	|-RVA: 0x243B9AC Offset: 0x243B9AC VA: 0x243B9AC
	|-Dictionary.KeyCollection<XPathNodeRef, XPathNodeRef>..ctor
	|
	|-RVA: 0x243C3BC Offset: 0x243C3BC VA: 0x243C3BC
	|-Dictionary.KeyCollection<BSYMMGR.TypeArrayKey, object>..ctor
	|
	|-RVA: 0x243CDCC Offset: 0x243CDCC VA: 0x243CDCC
	|-Dictionary.KeyCollection<KeyPair<object, object>, object>..ctor
	|
	|-RVA: 0x243D7DC Offset: 0x243D7DC VA: 0x243D7DC
	|-Dictionary.KeyCollection<byte, CupWeekNumInfo>..ctor
	|
	|-RVA: 0x243E1F8 Offset: 0x243E1F8 VA: 0x243E1F8
	|-Dictionary.KeyCollection<byte, bool>..ctor
	|
	|-RVA: 0x243EC14 Offset: 0x243EC14 VA: 0x243EC14
	|-Dictionary.KeyCollection<byte, byte>..ctor
	|
	|-RVA: 0x243F630 Offset: 0x243F630 VA: 0x243F630
	|-Dictionary.KeyCollection<byte, int>..ctor
	|
	|-RVA: 0x244004C Offset: 0x244004C VA: 0x244004C
	|-Dictionary.KeyCollection<byte, object>..ctor
	|
	|-RVA: 0x2440A68 Offset: 0x2440A68 VA: 0x2440A68
	|-Dictionary.KeyCollection<byte, float>..ctor
	|
	|-RVA: 0x2441484 Offset: 0x2441484 VA: 0x2441484
	|-Dictionary.KeyCollection<KeyValuePair<object, object>, object>..ctor
	|
	|-RVA: 0x2441E94 Offset: 0x2441E94 VA: 0x2441E94
	|-Dictionary.KeyCollection<DateTime, int>..ctor
	|
	|-RVA: 0x24428B0 Offset: 0x24428B0 VA: 0x24428B0
	|-Dictionary.KeyCollection<double, object>..ctor
	|
	|-RVA: 0x24432CC Offset: 0x24432CC VA: 0x24432CC
	|-Dictionary.KeyCollection<Guid, object>..ctor
	|
	|-RVA: 0x2443CDC Offset: 0x2443CDC VA: 0x2443CDC
	|-Dictionary.KeyCollection<short, byte>..ctor
	|
	|-RVA: 0x24446F8 Offset: 0x24446F8 VA: 0x24446F8
	|-Dictionary.KeyCollection<short, DateTime>..ctor
	|
	|-RVA: 0x2445114 Offset: 0x2445114 VA: 0x2445114
	|-Dictionary.KeyCollection<short, double>..ctor
	|
	|-RVA: 0x2445B30 Offset: 0x2445B30 VA: 0x2445B30
	|-Dictionary.KeyCollection<short, short>..ctor
	|
	|-RVA: 0x244654C Offset: 0x244654C VA: 0x244654C
	|-Dictionary.KeyCollection<short, object>..ctor
	|
	|-RVA: 0x2446F68 Offset: 0x2446F68 VA: 0x2446F68
	|-Dictionary.KeyCollection<short, float>..ctor
	|
	|-RVA: 0x2447984 Offset: 0x2447984 VA: 0x2447984
	|-Dictionary.KeyCollection<int, bool>..ctor
	|
	|-RVA: 0x24483A0 Offset: 0x24483A0 VA: 0x24483A0
	|-Dictionary.KeyCollection<int, byte>..ctor
	|
	|-RVA: 0x2448DBC Offset: 0x2448DBC VA: 0x2448DBC
	|-Dictionary.KeyCollection<int, char>..ctor
	|
	|-RVA: 0x24497D8 Offset: 0x24497D8 VA: 0x24497D8
	|-Dictionary.KeyCollection<int, KeyValuePair<object, float>>..ctor
	|
	|-RVA: 0x244A1F4 Offset: 0x244A1F4 VA: 0x244A1F4
	|-Dictionary.KeyCollection<int, DateTime>..ctor
	|
	|-RVA: 0x244AC10 Offset: 0x244AC10 VA: 0x244AC10
	|-Dictionary.KeyCollection<int, double>..ctor
	|
	|-RVA: 0x244B62C Offset: 0x244B62C VA: 0x244B62C
	|-Dictionary.KeyCollection<int, short>..ctor
	|
	|-RVA: 0x244C048 Offset: 0x244C048 VA: 0x244C048
	|-Dictionary.KeyCollection<int, int>..ctor
	|
	|-RVA: 0x244CA64 Offset: 0x244CA64 VA: 0x244CA64
	|-Dictionary.KeyCollection<int, Int32Enum>..ctor
	|
	|-RVA: 0x244D480 Offset: 0x244D480 VA: 0x244D480
	|-Dictionary.KeyCollection<int, long>..ctor
	|
	|-RVA: 0x244DE9C Offset: 0x244DE9C VA: 0x244DE9C
	|-Dictionary.KeyCollection<int, IntPtr>..ctor
	|
	|-RVA: 0x244E8B8 Offset: 0x244E8B8 VA: 0x244E8B8
	|-Dictionary.KeyCollection<int, object>..ctor
	|
	|-RVA: 0x244F2D4 Offset: 0x244F2D4 VA: 0x244F2D4
	|-Dictionary.KeyCollection<int, float>..ctor
	|
	|-RVA: 0x244FCF0 Offset: 0x244FCF0 VA: 0x244FCF0
	|-Dictionary.KeyCollection<int, Vector3>..ctor
	|
	|-RVA: 0x245070C Offset: 0x245070C VA: 0x245070C
	|-Dictionary.KeyCollection<Int32Enum, bool>..ctor
	|
	|-RVA: 0x224A1A4 Offset: 0x224A1A4 VA: 0x224A1A4
	|-Dictionary.KeyCollection<Int32Enum, double>..ctor
	|
	|-RVA: 0x224ABC0 Offset: 0x224ABC0 VA: 0x224ABC0
	|-Dictionary.KeyCollection<Int32Enum, int>..ctor
	|
	|-RVA: 0x224B5DC Offset: 0x224B5DC VA: 0x224B5DC
	|-Dictionary.KeyCollection<Int32Enum, Int32Enum>..ctor
	|
	|-RVA: 0x224BFF8 Offset: 0x224BFF8 VA: 0x224BFF8
	|-Dictionary.KeyCollection<Int32Enum, object>..ctor
	|
	|-RVA: 0x224CA14 Offset: 0x224CA14 VA: 0x224CA14
	|-Dictionary.KeyCollection<Int32Enum, float>..ctor
	|
	|-RVA: 0x224D430 Offset: 0x224D430 VA: 0x224D430
	|-Dictionary.KeyCollection<long, object>..ctor
	|
	|-RVA: 0x224DE4C Offset: 0x224DE4C VA: 0x224DE4C
	|-Dictionary.KeyCollection<IntPtr, object>..ctor
	|
	|-RVA: 0x224E868 Offset: 0x224E868 VA: 0x224E868
	|-Dictionary.KeyCollection<object, ES2Header>..ctor
	|
	|-RVA: 0x224F248 Offset: 0x224F248 VA: 0x224F248
	|-Dictionary.KeyCollection<object, ES2Tag>..ctor
	|
	|-RVA: 0x224FC28 Offset: 0x224FC28 VA: 0x224FC28
	|-Dictionary.KeyCollection<object, XPathNodeRef>..ctor
	|
	|-RVA: 0x2250608 Offset: 0x2250608 VA: 0x2250608
	|-Dictionary.KeyCollection<object, SQLiteConnection.IndexInfo>..ctor
	|
	|-RVA: 0x2250FE8 Offset: 0x2250FE8 VA: 0x2250FE8
	|-Dictionary.KeyCollection<object, bool>..ctor
	|
	|-RVA: 0x22519C8 Offset: 0x22519C8 VA: 0x22519C8
	|-Dictionary.KeyCollection<object, byte>..ctor
	|
	|-RVA: 0x22523A8 Offset: 0x22523A8 VA: 0x22523A8
	|-Dictionary.KeyCollection<object, Decimal>..ctor
	|
	|-RVA: 0x2252D88 Offset: 0x2252D88 VA: 0x2252D88
	|-Dictionary.KeyCollection<object, double>..ctor
	|
	|-RVA: 0x2253768 Offset: 0x2253768 VA: 0x2253768
	|-Dictionary.KeyCollection<object, short>..ctor
	|
	|-RVA: 0x2254148 Offset: 0x2254148 VA: 0x2254148
	|-Dictionary.KeyCollection<object, int>..ctor
	|
	|-RVA: 0x2254B28 Offset: 0x2254B28 VA: 0x2254B28
	|-Dictionary.KeyCollection<object, Int32Enum>..ctor
	|
	|-RVA: 0x2255508 Offset: 0x2255508 VA: 0x2255508
	|-Dictionary.KeyCollection<object, object>..ctor
	|
	|-RVA: 0x2255EE8 Offset: 0x2255EE8 VA: 0x2255EE8
	|-Dictionary.KeyCollection<object, ResourceLocator>..ctor
	|
	|-RVA: 0x22568C8 Offset: 0x22568C8 VA: 0x22568C8
	|-Dictionary.KeyCollection<object, float>..ctor
	|
	|-RVA: 0x22572A8 Offset: 0x22572A8 VA: 0x22572A8
	|-Dictionary.KeyCollection<object, uint>..ctor
	|
	|-RVA: 0x2257C88 Offset: 0x2257C88 VA: 0x2257C88
	|-Dictionary.KeyCollection<object, UInt32Enum>..ctor
	|
	|-RVA: 0x2258668 Offset: 0x2258668 VA: 0x2258668
	|-Dictionary.KeyCollection<object, Playable>..ctor
	|
	|-RVA: 0x2259048 Offset: 0x2259048 VA: 0x2259048
	|-Dictionary.KeyCollection<HandleRef, object>..ctor
	|
	|-RVA: 0x2259A58 Offset: 0x2259A58 VA: 0x2259A58
	|-Dictionary.KeyCollection<float, int>..ctor
	|
	|-RVA: 0x225A474 Offset: 0x225A474 VA: 0x225A474
	|-Dictionary.KeyCollection<uint, int>..ctor
	|
	|-RVA: 0x225AE90 Offset: 0x225AE90 VA: 0x225AE90
	|-Dictionary.KeyCollection<uint, object>..ctor
	|
	|-RVA: 0x225B8AC Offset: 0x225B8AC VA: 0x225B8AC
	|-Dictionary.KeyCollection<ValueTuple<object, int>, object>..ctor
	|
	|-RVA: 0x225C2BC Offset: 0x225C2BC VA: 0x225C2BC
	|-Dictionary.KeyCollection<TerrainUtility.TerrainMap.TileCoord, object>..ctor
	|
	|-RVA: 0x225CCD8 Offset: 0x225CCD8 VA: 0x225CCD8
	|-Dictionary.KeyCollection<Vector2Int, HalfEdgeMesh.HalfEdge>..ctor
	|
	|-RVA: 0x225D6F4 Offset: 0x225D6F4 VA: 0x225D6F4
	|-Dictionary.KeyCollection<Vector3, HalfEdgeMesh.Vertex>..ctor
	|
	|-RVA: 0x225E11C Offset: 0x225E11C VA: 0x225E11C
	|-Dictionary.KeyCollection<Vector3, Vector3>..ctor
	*/

	// RVA: -1 Offset: -1
	public Dictionary.KeyCollection.Enumerator<TKey, TValue> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x224C09C Offset: 0x224C09C VA: 0x224C09C
	|-Dictionary.KeyCollection<ClubTransfersScreen.ClubTransfersTabs, GameObject>.GetEnumerator
	|-Dictionary.KeyCollection<Int32Enum, object>.GetEnumerator
	|
	|-RVA: 0x243B034 Offset: 0x243B034 VA: 0x243B034
	|-Dictionary.KeyCollection<CompStatsInfo, CompetitionStatsContainer>.GetEnumerator
	|-Dictionary.KeyCollection<CompStatsInfo, object>.GetEnumerator
	|
	|-RVA: 0x24400F0 Offset: 0x24400F0 VA: 0x24400F0
	|-Dictionary.KeyCollection<byte, List<string>>.GetEnumerator
	|-Dictionary.KeyCollection<byte, object>.GetEnumerator
	|
	|-RVA: 0x243F6D4 Offset: 0x243F6D4 VA: 0x243F6D4
	|-Dictionary.KeyCollection<byte, int>.GetEnumerator
	|
	|-RVA: 0x2441F38 Offset: 0x2441F38 VA: 0x2441F38
	|-Dictionary.KeyCollection<DateTime, int>.GetEnumerator
	|
	|-RVA: 0x2442954 Offset: 0x2442954 VA: 0x2442954
	|-Dictionary.KeyCollection<double, string>.GetEnumerator
	|-Dictionary.KeyCollection<double, object>.GetEnumerator
	|
	|-RVA: 0x24465F0 Offset: 0x24465F0 VA: 0x24465F0
	|-Dictionary.KeyCollection<short, Club>.GetEnumerator
	|-Dictionary.KeyCollection<short, StatContainer>.GetEnumerator
	|-Dictionary.KeyCollection<short, List<short>>.GetEnumerator
	|-Dictionary.KeyCollection<short, List<string>>.GetEnumerator
	|-Dictionary.KeyCollection<short, string>.GetEnumerator
	|-Dictionary.KeyCollection<short, object>.GetEnumerator
	|
	|-RVA: 0x24451B8 Offset: 0x24451B8 VA: 0x24451B8
	|-Dictionary.KeyCollection<short, double>.GetEnumerator
	|
	|-RVA: 0x244E95C Offset: 0x244E95C VA: 0x244E95C
	|-Dictionary.KeyCollection<int, Club>.GetEnumerator
	|-Dictionary.KeyCollection<int, CoachReport>.GetEnumerator
	|-Dictionary.KeyCollection<int, ContinentalComp>.GetEnumerator
	|-Dictionary.KeyCollection<int, CountryData>.GetEnumerator
	|-Dictionary.KeyCollection<int, CupData>.GetEnumerator
	|-Dictionary.KeyCollection<int, FreeAgent>.GetEnumerator
	|-Dictionary.KeyCollection<int, LeagueData>.GetEnumerator
	|-Dictionary.KeyCollection<int, ManagerData>.GetEnumerator
	|-Dictionary.KeyCollection<int, MatchReportPlayer>.GetEnumerator
	|-Dictionary.KeyCollection<int, PlayerCareerStats>.GetEnumerator
	|-Dictionary.KeyCollection<int, PlayerData>.GetEnumerator
	|-Dictionary.KeyCollection<int, PlayerShortlist>.GetEnumerator
	|-Dictionary.KeyCollection<int, PlayerStatusInfo>.GetEnumerator
	|-Dictionary.KeyCollection<int, SaveMetadata>.GetEnumerator
	|-Dictionary.KeyCollection<int, StadiumData>.GetEnumerator
	|-Dictionary.KeyCollection<int, Staff>.GetEnumerator
	|-Dictionary.KeyCollection<int, List<short>>.GetEnumerator
	|-Dictionary.KeyCollection<int, List<int>>.GetEnumerator
	|-Dictionary.KeyCollection<int, string>.GetEnumerator
	|-Dictionary.KeyCollection<int, string[]>.GetEnumerator
	|-Dictionary.KeyCollection<int, GameObject>.GetEnumerator
	|-Dictionary.KeyCollection<int, object>.GetEnumerator
	|
	|-RVA: 0x2447A28 Offset: 0x2447A28 VA: 0x2447A28
	|-Dictionary.KeyCollection<int, bool>.GetEnumerator
	|
	|-RVA: 0x2448444 Offset: 0x2448444 VA: 0x2448444
	|-Dictionary.KeyCollection<int, byte>.GetEnumerator
	|
	|-RVA: 0x244C0EC Offset: 0x244C0EC VA: 0x244C0EC
	|-Dictionary.KeyCollection<int, int>.GetEnumerator
	|
	|-RVA: 0x244F378 Offset: 0x244F378 VA: 0x244F378
	|-Dictionary.KeyCollection<int, float>.GetEnumerator
	|
	|-RVA: 0x22555AC Offset: 0x22555AC VA: 0x22555AC
	|-Dictionary.KeyCollection<ParameterExpression, LocalVariable>.GetEnumerator
	|-Dictionary.KeyCollection<string, MultiplayerParticipant>.GetEnumerator
	|-Dictionary.KeyCollection<string, SeasonStatsContainer>.GetEnumerator
	|-Dictionary.KeyCollection<string, JSONNode>.GetEnumerator
	|-Dictionary.KeyCollection<string, List<double>>.GetEnumerator
	|-Dictionary.KeyCollection<string, object>.GetEnumerator
	|-Dictionary.KeyCollection<string, JSONNode>.GetEnumerator
	|-Dictionary.KeyCollection<object, object>.GetEnumerator
	|-Dictionary.KeyCollection<string, string>.GetEnumerator
	|
	|-RVA: 0x22506AC Offset: 0x22506AC VA: 0x22506AC
	|-Dictionary.KeyCollection<string, SQLiteConnection.IndexInfo>.GetEnumerator
	|-Dictionary.KeyCollection<object, SQLiteConnection.IndexInfo>.GetEnumerator
	|
	|-RVA: 0x225108C Offset: 0x225108C VA: 0x225108C
	|-Dictionary.KeyCollection<string, bool>.GetEnumerator
	|-Dictionary.KeyCollection<object, bool>.GetEnumerator
	|
	|-RVA: 0x2251A6C Offset: 0x2251A6C VA: 0x2251A6C
	|-Dictionary.KeyCollection<string, byte>.GetEnumerator
	|-Dictionary.KeyCollection<object, byte>.GetEnumerator
	|
	|-RVA: 0x2252E2C Offset: 0x2252E2C VA: 0x2252E2C
	|-Dictionary.KeyCollection<string, double>.GetEnumerator
	|-Dictionary.KeyCollection<object, double>.GetEnumerator
	|
	|-RVA: 0x225C360 Offset: 0x225C360 VA: 0x225C360
	|-Dictionary.KeyCollection<TerrainUtility.TerrainMap.TileCoord, Terrain>.GetEnumerator
	|-Dictionary.KeyCollection<TerrainUtility.TerrainMap.TileCoord, object>.GetEnumerator
	|
	|-RVA: 0x17EB154 Offset: 0x17EB154 VA: 0x17EB154
	|-Dictionary.KeyCollection<ChartSparseDataSource.KeyElement, double>.GetEnumerator
	|
	|-RVA: 0x17EBB1C Offset: 0x17EBB1C VA: 0x17EBB1C
	|-Dictionary.KeyCollection<ChartItemIndex, object>.GetEnumerator
	|
	|-RVA: 0x17EC4E4 Offset: 0x17EC4E4 VA: 0x17EC4E4
	|-Dictionary.KeyCollection<DoubleVector3, KeyValuePair<object, object>>.GetEnumerator
	|
	|-RVA: 0x243BA50 Offset: 0x243BA50 VA: 0x243BA50
	|-Dictionary.KeyCollection<XPathNodeRef, XPathNodeRef>.GetEnumerator
	|
	|-RVA: 0x243C460 Offset: 0x243C460 VA: 0x243C460
	|-Dictionary.KeyCollection<BSYMMGR.TypeArrayKey, object>.GetEnumerator
	|
	|-RVA: 0x243CE70 Offset: 0x243CE70 VA: 0x243CE70
	|-Dictionary.KeyCollection<KeyPair<object, object>, object>.GetEnumerator
	|
	|-RVA: 0x243D880 Offset: 0x243D880 VA: 0x243D880
	|-Dictionary.KeyCollection<byte, CupWeekNumInfo>.GetEnumerator
	|
	|-RVA: 0x243E29C Offset: 0x243E29C VA: 0x243E29C
	|-Dictionary.KeyCollection<byte, bool>.GetEnumerator
	|
	|-RVA: 0x243ECB8 Offset: 0x243ECB8 VA: 0x243ECB8
	|-Dictionary.KeyCollection<byte, byte>.GetEnumerator
	|
	|-RVA: 0x2440B0C Offset: 0x2440B0C VA: 0x2440B0C
	|-Dictionary.KeyCollection<byte, float>.GetEnumerator
	|
	|-RVA: 0x2441528 Offset: 0x2441528 VA: 0x2441528
	|-Dictionary.KeyCollection<KeyValuePair<object, object>, object>.GetEnumerator
	|
	|-RVA: 0x2443370 Offset: 0x2443370 VA: 0x2443370
	|-Dictionary.KeyCollection<Guid, object>.GetEnumerator
	|
	|-RVA: 0x2443D80 Offset: 0x2443D80 VA: 0x2443D80
	|-Dictionary.KeyCollection<short, byte>.GetEnumerator
	|
	|-RVA: 0x244479C Offset: 0x244479C VA: 0x244479C
	|-Dictionary.KeyCollection<short, DateTime>.GetEnumerator
	|
	|-RVA: 0x2445BD4 Offset: 0x2445BD4 VA: 0x2445BD4
	|-Dictionary.KeyCollection<short, short>.GetEnumerator
	|
	|-RVA: 0x244700C Offset: 0x244700C VA: 0x244700C
	|-Dictionary.KeyCollection<short, float>.GetEnumerator
	|
	|-RVA: 0x2448E60 Offset: 0x2448E60 VA: 0x2448E60
	|-Dictionary.KeyCollection<int, char>.GetEnumerator
	|
	|-RVA: 0x244987C Offset: 0x244987C VA: 0x244987C
	|-Dictionary.KeyCollection<int, KeyValuePair<object, float>>.GetEnumerator
	|
	|-RVA: 0x244A298 Offset: 0x244A298 VA: 0x244A298
	|-Dictionary.KeyCollection<int, DateTime>.GetEnumerator
	|
	|-RVA: 0x244ACB4 Offset: 0x244ACB4 VA: 0x244ACB4
	|-Dictionary.KeyCollection<int, double>.GetEnumerator
	|
	|-RVA: 0x244B6D0 Offset: 0x244B6D0 VA: 0x244B6D0
	|-Dictionary.KeyCollection<int, short>.GetEnumerator
	|
	|-RVA: 0x244CB08 Offset: 0x244CB08 VA: 0x244CB08
	|-Dictionary.KeyCollection<int, Int32Enum>.GetEnumerator
	|
	|-RVA: 0x244D524 Offset: 0x244D524 VA: 0x244D524
	|-Dictionary.KeyCollection<int, long>.GetEnumerator
	|
	|-RVA: 0x244DF40 Offset: 0x244DF40 VA: 0x244DF40
	|-Dictionary.KeyCollection<int, IntPtr>.GetEnumerator
	|
	|-RVA: 0x244FD94 Offset: 0x244FD94 VA: 0x244FD94
	|-Dictionary.KeyCollection<int, Vector3>.GetEnumerator
	|
	|-RVA: 0x24507B0 Offset: 0x24507B0 VA: 0x24507B0
	|-Dictionary.KeyCollection<Int32Enum, bool>.GetEnumerator
	|
	|-RVA: 0x224A248 Offset: 0x224A248 VA: 0x224A248
	|-Dictionary.KeyCollection<Int32Enum, double>.GetEnumerator
	|
	|-RVA: 0x224AC64 Offset: 0x224AC64 VA: 0x224AC64
	|-Dictionary.KeyCollection<Int32Enum, int>.GetEnumerator
	|
	|-RVA: 0x224B680 Offset: 0x224B680 VA: 0x224B680
	|-Dictionary.KeyCollection<Int32Enum, Int32Enum>.GetEnumerator
	|
	|-RVA: 0x224CAB8 Offset: 0x224CAB8 VA: 0x224CAB8
	|-Dictionary.KeyCollection<Int32Enum, float>.GetEnumerator
	|
	|-RVA: 0x224D4D4 Offset: 0x224D4D4 VA: 0x224D4D4
	|-Dictionary.KeyCollection<long, object>.GetEnumerator
	|
	|-RVA: 0x224DEF0 Offset: 0x224DEF0 VA: 0x224DEF0
	|-Dictionary.KeyCollection<IntPtr, object>.GetEnumerator
	|
	|-RVA: 0x224E90C Offset: 0x224E90C VA: 0x224E90C
	|-Dictionary.KeyCollection<object, ES2Header>.GetEnumerator
	|
	|-RVA: 0x224F2EC Offset: 0x224F2EC VA: 0x224F2EC
	|-Dictionary.KeyCollection<object, ES2Tag>.GetEnumerator
	|
	|-RVA: 0x224FCCC Offset: 0x224FCCC VA: 0x224FCCC
	|-Dictionary.KeyCollection<object, XPathNodeRef>.GetEnumerator
	|
	|-RVA: 0x225244C Offset: 0x225244C VA: 0x225244C
	|-Dictionary.KeyCollection<object, Decimal>.GetEnumerator
	|
	|-RVA: 0x225380C Offset: 0x225380C VA: 0x225380C
	|-Dictionary.KeyCollection<object, short>.GetEnumerator
	|
	|-RVA: 0x22541EC Offset: 0x22541EC VA: 0x22541EC
	|-Dictionary.KeyCollection<object, int>.GetEnumerator
	|
	|-RVA: 0x2254BCC Offset: 0x2254BCC VA: 0x2254BCC
	|-Dictionary.KeyCollection<object, Int32Enum>.GetEnumerator
	|
	|-RVA: 0x2255F8C Offset: 0x2255F8C VA: 0x2255F8C
	|-Dictionary.KeyCollection<object, ResourceLocator>.GetEnumerator
	|
	|-RVA: 0x225696C Offset: 0x225696C VA: 0x225696C
	|-Dictionary.KeyCollection<object, float>.GetEnumerator
	|
	|-RVA: 0x225734C Offset: 0x225734C VA: 0x225734C
	|-Dictionary.KeyCollection<object, uint>.GetEnumerator
	|
	|-RVA: 0x2257D2C Offset: 0x2257D2C VA: 0x2257D2C
	|-Dictionary.KeyCollection<object, UInt32Enum>.GetEnumerator
	|
	|-RVA: 0x225870C Offset: 0x225870C VA: 0x225870C
	|-Dictionary.KeyCollection<object, Playable>.GetEnumerator
	|
	|-RVA: 0x22590EC Offset: 0x22590EC VA: 0x22590EC
	|-Dictionary.KeyCollection<HandleRef, object>.GetEnumerator
	|
	|-RVA: 0x2259AFC Offset: 0x2259AFC VA: 0x2259AFC
	|-Dictionary.KeyCollection<float, int>.GetEnumerator
	|
	|-RVA: 0x225A518 Offset: 0x225A518 VA: 0x225A518
	|-Dictionary.KeyCollection<uint, int>.GetEnumerator
	|
	|-RVA: 0x225AF34 Offset: 0x225AF34 VA: 0x225AF34
	|-Dictionary.KeyCollection<uint, object>.GetEnumerator
	|
	|-RVA: 0x225B950 Offset: 0x225B950 VA: 0x225B950
	|-Dictionary.KeyCollection<ValueTuple<object, int>, object>.GetEnumerator
	|
	|-RVA: 0x225CD7C Offset: 0x225CD7C VA: 0x225CD7C
	|-Dictionary.KeyCollection<Vector2Int, HalfEdgeMesh.HalfEdge>.GetEnumerator
	|
	|-RVA: 0x225D798 Offset: 0x225D798 VA: 0x225D798
	|-Dictionary.KeyCollection<Vector3, HalfEdgeMesh.Vertex>.GetEnumerator
	|
	|-RVA: 0x225E1C0 Offset: 0x225E1C0 VA: 0x225E1C0
	|-Dictionary.KeyCollection<Vector3, Vector3>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public void CopyTo(TKey[] array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x17EB17C Offset: 0x17EB17C VA: 0x17EB17C
	|-Dictionary.KeyCollection<ChartSparseDataSource.KeyElement, double>.CopyTo
	|
	|-RVA: 0x17EBB44 Offset: 0x17EBB44 VA: 0x17EBB44
	|-Dictionary.KeyCollection<ChartItemIndex, object>.CopyTo
	|
	|-RVA: 0x17EC510 Offset: 0x17EC510 VA: 0x17EC510
	|-Dictionary.KeyCollection<DoubleVector3, KeyValuePair<object, object>>.CopyTo
	|
	|-RVA: 0x243B088 Offset: 0x243B088 VA: 0x243B088
	|-Dictionary.KeyCollection<CompStatsInfo, object>.CopyTo
	|
	|-RVA: 0x243BAA0 Offset: 0x243BAA0 VA: 0x243BAA0
	|-Dictionary.KeyCollection<XPathNodeRef, XPathNodeRef>.CopyTo
	|
	|-RVA: 0x243C4B0 Offset: 0x243C4B0 VA: 0x243C4B0
	|-Dictionary.KeyCollection<BSYMMGR.TypeArrayKey, object>.CopyTo
	|
	|-RVA: 0x243CEC0 Offset: 0x243CEC0 VA: 0x243CEC0
	|-Dictionary.KeyCollection<KeyPair<object, object>, object>.CopyTo
	|
	|-RVA: 0x243D8D4 Offset: 0x243D8D4 VA: 0x243D8D4
	|-Dictionary.KeyCollection<byte, CupWeekNumInfo>.CopyTo
	|
	|-RVA: 0x243E2F0 Offset: 0x243E2F0 VA: 0x243E2F0
	|-Dictionary.KeyCollection<byte, bool>.CopyTo
	|
	|-RVA: 0x243ED0C Offset: 0x243ED0C VA: 0x243ED0C
	|-Dictionary.KeyCollection<byte, byte>.CopyTo
	|
	|-RVA: 0x243F728 Offset: 0x243F728 VA: 0x243F728
	|-Dictionary.KeyCollection<byte, int>.CopyTo
	|
	|-RVA: 0x2440144 Offset: 0x2440144 VA: 0x2440144
	|-Dictionary.KeyCollection<byte, object>.CopyTo
	|
	|-RVA: 0x2440B60 Offset: 0x2440B60 VA: 0x2440B60
	|-Dictionary.KeyCollection<byte, float>.CopyTo
	|
	|-RVA: 0x2441578 Offset: 0x2441578 VA: 0x2441578
	|-Dictionary.KeyCollection<KeyValuePair<object, object>, object>.CopyTo
	|
	|-RVA: 0x2441F8C Offset: 0x2441F8C VA: 0x2441F8C
	|-Dictionary.KeyCollection<DateTime, int>.CopyTo
	|
	|-RVA: 0x24429A8 Offset: 0x24429A8 VA: 0x24429A8
	|-Dictionary.KeyCollection<double, object>.CopyTo
	|
	|-RVA: 0x24433C0 Offset: 0x24433C0 VA: 0x24433C0
	|-Dictionary.KeyCollection<Guid, object>.CopyTo
	|
	|-RVA: 0x2443DD4 Offset: 0x2443DD4 VA: 0x2443DD4
	|-Dictionary.KeyCollection<short, byte>.CopyTo
	|
	|-RVA: 0x24447F0 Offset: 0x24447F0 VA: 0x24447F0
	|-Dictionary.KeyCollection<short, DateTime>.CopyTo
	|
	|-RVA: 0x244520C Offset: 0x244520C VA: 0x244520C
	|-Dictionary.KeyCollection<short, double>.CopyTo
	|
	|-RVA: 0x2445C28 Offset: 0x2445C28 VA: 0x2445C28
	|-Dictionary.KeyCollection<short, short>.CopyTo
	|
	|-RVA: 0x2446644 Offset: 0x2446644 VA: 0x2446644
	|-Dictionary.KeyCollection<short, object>.CopyTo
	|
	|-RVA: 0x2447060 Offset: 0x2447060 VA: 0x2447060
	|-Dictionary.KeyCollection<short, float>.CopyTo
	|
	|-RVA: 0x2447A7C Offset: 0x2447A7C VA: 0x2447A7C
	|-Dictionary.KeyCollection<int, bool>.CopyTo
	|
	|-RVA: 0x2448498 Offset: 0x2448498 VA: 0x2448498
	|-Dictionary.KeyCollection<int, byte>.CopyTo
	|
	|-RVA: 0x2448EB4 Offset: 0x2448EB4 VA: 0x2448EB4
	|-Dictionary.KeyCollection<int, char>.CopyTo
	|
	|-RVA: 0x24498D0 Offset: 0x24498D0 VA: 0x24498D0
	|-Dictionary.KeyCollection<int, KeyValuePair<object, float>>.CopyTo
	|
	|-RVA: 0x244A2EC Offset: 0x244A2EC VA: 0x244A2EC
	|-Dictionary.KeyCollection<int, DateTime>.CopyTo
	|
	|-RVA: 0x244AD08 Offset: 0x244AD08 VA: 0x244AD08
	|-Dictionary.KeyCollection<int, double>.CopyTo
	|
	|-RVA: 0x244B724 Offset: 0x244B724 VA: 0x244B724
	|-Dictionary.KeyCollection<int, short>.CopyTo
	|
	|-RVA: 0x244C140 Offset: 0x244C140 VA: 0x244C140
	|-Dictionary.KeyCollection<int, int>.CopyTo
	|
	|-RVA: 0x244CB5C Offset: 0x244CB5C VA: 0x244CB5C
	|-Dictionary.KeyCollection<int, Int32Enum>.CopyTo
	|
	|-RVA: 0x244D578 Offset: 0x244D578 VA: 0x244D578
	|-Dictionary.KeyCollection<int, long>.CopyTo
	|
	|-RVA: 0x244DF94 Offset: 0x244DF94 VA: 0x244DF94
	|-Dictionary.KeyCollection<int, IntPtr>.CopyTo
	|
	|-RVA: 0x244E9B0 Offset: 0x244E9B0 VA: 0x244E9B0
	|-Dictionary.KeyCollection<int, object>.CopyTo
	|
	|-RVA: 0x244F3CC Offset: 0x244F3CC VA: 0x244F3CC
	|-Dictionary.KeyCollection<int, float>.CopyTo
	|
	|-RVA: 0x244FDE8 Offset: 0x244FDE8 VA: 0x244FDE8
	|-Dictionary.KeyCollection<int, Vector3>.CopyTo
	|
	|-RVA: 0x2450804 Offset: 0x2450804 VA: 0x2450804
	|-Dictionary.KeyCollection<Int32Enum, bool>.CopyTo
	|
	|-RVA: 0x224A29C Offset: 0x224A29C VA: 0x224A29C
	|-Dictionary.KeyCollection<Int32Enum, double>.CopyTo
	|
	|-RVA: 0x224ACB8 Offset: 0x224ACB8 VA: 0x224ACB8
	|-Dictionary.KeyCollection<Int32Enum, int>.CopyTo
	|
	|-RVA: 0x224B6D4 Offset: 0x224B6D4 VA: 0x224B6D4
	|-Dictionary.KeyCollection<Int32Enum, Int32Enum>.CopyTo
	|
	|-RVA: 0x224C0F0 Offset: 0x224C0F0 VA: 0x224C0F0
	|-Dictionary.KeyCollection<Int32Enum, object>.CopyTo
	|
	|-RVA: 0x224CB0C Offset: 0x224CB0C VA: 0x224CB0C
	|-Dictionary.KeyCollection<Int32Enum, float>.CopyTo
	|
	|-RVA: 0x224D528 Offset: 0x224D528 VA: 0x224D528
	|-Dictionary.KeyCollection<long, object>.CopyTo
	|
	|-RVA: 0x224DF44 Offset: 0x224DF44 VA: 0x224DF44
	|-Dictionary.KeyCollection<IntPtr, object>.CopyTo
	|
	|-RVA: 0x224E960 Offset: 0x224E960 VA: 0x224E960
	|-Dictionary.KeyCollection<object, ES2Header>.CopyTo
	|
	|-RVA: 0x224F340 Offset: 0x224F340 VA: 0x224F340
	|-Dictionary.KeyCollection<object, ES2Tag>.CopyTo
	|
	|-RVA: 0x224FD20 Offset: 0x224FD20 VA: 0x224FD20
	|-Dictionary.KeyCollection<object, XPathNodeRef>.CopyTo
	|
	|-RVA: 0x2250700 Offset: 0x2250700 VA: 0x2250700
	|-Dictionary.KeyCollection<object, SQLiteConnection.IndexInfo>.CopyTo
	|
	|-RVA: 0x22510E0 Offset: 0x22510E0 VA: 0x22510E0
	|-Dictionary.KeyCollection<object, bool>.CopyTo
	|
	|-RVA: 0x2251AC0 Offset: 0x2251AC0 VA: 0x2251AC0
	|-Dictionary.KeyCollection<object, byte>.CopyTo
	|
	|-RVA: 0x22524A0 Offset: 0x22524A0 VA: 0x22524A0
	|-Dictionary.KeyCollection<object, Decimal>.CopyTo
	|
	|-RVA: 0x2252E80 Offset: 0x2252E80 VA: 0x2252E80
	|-Dictionary.KeyCollection<object, double>.CopyTo
	|
	|-RVA: 0x2253860 Offset: 0x2253860 VA: 0x2253860
	|-Dictionary.KeyCollection<object, short>.CopyTo
	|
	|-RVA: 0x2254240 Offset: 0x2254240 VA: 0x2254240
	|-Dictionary.KeyCollection<object, int>.CopyTo
	|
	|-RVA: 0x2254C20 Offset: 0x2254C20 VA: 0x2254C20
	|-Dictionary.KeyCollection<object, Int32Enum>.CopyTo
	|
	|-RVA: 0x2255600 Offset: 0x2255600 VA: 0x2255600
	|-Dictionary.KeyCollection<object, object>.CopyTo
	|
	|-RVA: 0x2255FE0 Offset: 0x2255FE0 VA: 0x2255FE0
	|-Dictionary.KeyCollection<object, ResourceLocator>.CopyTo
	|
	|-RVA: 0x22569C0 Offset: 0x22569C0 VA: 0x22569C0
	|-Dictionary.KeyCollection<object, float>.CopyTo
	|
	|-RVA: 0x22573A0 Offset: 0x22573A0 VA: 0x22573A0
	|-Dictionary.KeyCollection<object, uint>.CopyTo
	|
	|-RVA: 0x2257D80 Offset: 0x2257D80 VA: 0x2257D80
	|-Dictionary.KeyCollection<object, UInt32Enum>.CopyTo
	|
	|-RVA: 0x2258760 Offset: 0x2258760 VA: 0x2258760
	|-Dictionary.KeyCollection<object, Playable>.CopyTo
	|
	|-RVA: 0x225913C Offset: 0x225913C VA: 0x225913C
	|-Dictionary.KeyCollection<HandleRef, object>.CopyTo
	|
	|-RVA: 0x2259B50 Offset: 0x2259B50 VA: 0x2259B50
	|-Dictionary.KeyCollection<float, int>.CopyTo
	|
	|-RVA: 0x225A56C Offset: 0x225A56C VA: 0x225A56C
	|-Dictionary.KeyCollection<uint, int>.CopyTo
	|
	|-RVA: 0x225AF88 Offset: 0x225AF88 VA: 0x225AF88
	|-Dictionary.KeyCollection<uint, object>.CopyTo
	|
	|-RVA: 0x225B9A0 Offset: 0x225B9A0 VA: 0x225B9A0
	|-Dictionary.KeyCollection<ValueTuple<object, int>, object>.CopyTo
	|
	|-RVA: 0x225C3B4 Offset: 0x225C3B4 VA: 0x225C3B4
	|-Dictionary.KeyCollection<TerrainUtility.TerrainMap.TileCoord, object>.CopyTo
	|
	|-RVA: 0x225CDD0 Offset: 0x225CDD0 VA: 0x225CDD0
	|-Dictionary.KeyCollection<Vector2Int, HalfEdgeMesh.HalfEdge>.CopyTo
	|
	|-RVA: 0x225D7E8 Offset: 0x225D7E8 VA: 0x225D7E8
	|-Dictionary.KeyCollection<Vector3, HalfEdgeMesh.Vertex>.CopyTo
	|
	|-RVA: 0x225E210 Offset: 0x225E210 VA: 0x225E210
	|-Dictionary.KeyCollection<Vector3, Vector3>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 16
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x17EB360 Offset: 0x17EB360 VA: 0x17EB360
	|-Dictionary.KeyCollection<ChartSparseDataSource.KeyElement, double>.get_Count
	|
	|-RVA: 0x17EBD28 Offset: 0x17EBD28 VA: 0x17EBD28
	|-Dictionary.KeyCollection<ChartItemIndex, object>.get_Count
	|
	|-RVA: 0x17EC704 Offset: 0x17EC704 VA: 0x17EC704
	|-Dictionary.KeyCollection<DoubleVector3, KeyValuePair<object, object>>.get_Count
	|
	|-RVA: 0x243B26C Offset: 0x243B26C VA: 0x243B26C
	|-Dictionary.KeyCollection<CompStatsInfo, object>.get_Count
	|
	|-RVA: 0x243BC84 Offset: 0x243BC84 VA: 0x243BC84
	|-Dictionary.KeyCollection<XPathNodeRef, XPathNodeRef>.get_Count
	|
	|-RVA: 0x243C694 Offset: 0x243C694 VA: 0x243C694
	|-Dictionary.KeyCollection<BSYMMGR.TypeArrayKey, object>.get_Count
	|
	|-RVA: 0x243D0A4 Offset: 0x243D0A4 VA: 0x243D0A4
	|-Dictionary.KeyCollection<KeyPair<object, object>, object>.get_Count
	|
	|-RVA: 0x243DAB8 Offset: 0x243DAB8 VA: 0x243DAB8
	|-Dictionary.KeyCollection<byte, CupWeekNumInfo>.get_Count
	|
	|-RVA: 0x243E4D4 Offset: 0x243E4D4 VA: 0x243E4D4
	|-Dictionary.KeyCollection<byte, bool>.get_Count
	|
	|-RVA: 0x243EEF0 Offset: 0x243EEF0 VA: 0x243EEF0
	|-Dictionary.KeyCollection<byte, byte>.get_Count
	|
	|-RVA: 0x243F90C Offset: 0x243F90C VA: 0x243F90C
	|-Dictionary.KeyCollection<byte, int>.get_Count
	|
	|-RVA: 0x2440328 Offset: 0x2440328 VA: 0x2440328
	|-Dictionary.KeyCollection<byte, object>.get_Count
	|
	|-RVA: 0x2440D44 Offset: 0x2440D44 VA: 0x2440D44
	|-Dictionary.KeyCollection<byte, float>.get_Count
	|
	|-RVA: 0x244175C Offset: 0x244175C VA: 0x244175C
	|-Dictionary.KeyCollection<KeyValuePair<object, object>, object>.get_Count
	|
	|-RVA: 0x2442170 Offset: 0x2442170 VA: 0x2442170
	|-Dictionary.KeyCollection<DateTime, int>.get_Count
	|
	|-RVA: 0x2442B8C Offset: 0x2442B8C VA: 0x2442B8C
	|-Dictionary.KeyCollection<double, object>.get_Count
	|
	|-RVA: 0x24435A4 Offset: 0x24435A4 VA: 0x24435A4
	|-Dictionary.KeyCollection<Guid, object>.get_Count
	|
	|-RVA: 0x2443FB8 Offset: 0x2443FB8 VA: 0x2443FB8
	|-Dictionary.KeyCollection<short, byte>.get_Count
	|
	|-RVA: 0x24449D4 Offset: 0x24449D4 VA: 0x24449D4
	|-Dictionary.KeyCollection<short, DateTime>.get_Count
	|
	|-RVA: 0x24453F0 Offset: 0x24453F0 VA: 0x24453F0
	|-Dictionary.KeyCollection<short, double>.get_Count
	|
	|-RVA: 0x2445E0C Offset: 0x2445E0C VA: 0x2445E0C
	|-Dictionary.KeyCollection<short, short>.get_Count
	|
	|-RVA: 0x2446828 Offset: 0x2446828 VA: 0x2446828
	|-Dictionary.KeyCollection<short, object>.get_Count
	|
	|-RVA: 0x2447244 Offset: 0x2447244 VA: 0x2447244
	|-Dictionary.KeyCollection<short, float>.get_Count
	|
	|-RVA: 0x2447C60 Offset: 0x2447C60 VA: 0x2447C60
	|-Dictionary.KeyCollection<int, bool>.get_Count
	|
	|-RVA: 0x244867C Offset: 0x244867C VA: 0x244867C
	|-Dictionary.KeyCollection<int, byte>.get_Count
	|
	|-RVA: 0x2449098 Offset: 0x2449098 VA: 0x2449098
	|-Dictionary.KeyCollection<int, char>.get_Count
	|
	|-RVA: 0x2449AB4 Offset: 0x2449AB4 VA: 0x2449AB4
	|-Dictionary.KeyCollection<int, KeyValuePair<object, float>>.get_Count
	|
	|-RVA: 0x244A4D0 Offset: 0x244A4D0 VA: 0x244A4D0
	|-Dictionary.KeyCollection<int, DateTime>.get_Count
	|
	|-RVA: 0x244AEEC Offset: 0x244AEEC VA: 0x244AEEC
	|-Dictionary.KeyCollection<int, double>.get_Count
	|
	|-RVA: 0x244B908 Offset: 0x244B908 VA: 0x244B908
	|-Dictionary.KeyCollection<int, short>.get_Count
	|
	|-RVA: 0x244C324 Offset: 0x244C324 VA: 0x244C324
	|-Dictionary.KeyCollection<int, int>.get_Count
	|
	|-RVA: 0x244CD40 Offset: 0x244CD40 VA: 0x244CD40
	|-Dictionary.KeyCollection<int, Int32Enum>.get_Count
	|
	|-RVA: 0x244D75C Offset: 0x244D75C VA: 0x244D75C
	|-Dictionary.KeyCollection<int, long>.get_Count
	|
	|-RVA: 0x244E178 Offset: 0x244E178 VA: 0x244E178
	|-Dictionary.KeyCollection<int, IntPtr>.get_Count
	|
	|-RVA: 0x244EB94 Offset: 0x244EB94 VA: 0x244EB94
	|-Dictionary.KeyCollection<int, object>.get_Count
	|-Dictionary.KeyCollection<int, float[]>.get_Count
	|
	|-RVA: 0x244F5B0 Offset: 0x244F5B0 VA: 0x244F5B0
	|-Dictionary.KeyCollection<int, float>.get_Count
	|
	|-RVA: 0x244FFCC Offset: 0x244FFCC VA: 0x244FFCC
	|-Dictionary.KeyCollection<int, Vector3>.get_Count
	|
	|-RVA: 0x24509E8 Offset: 0x24509E8 VA: 0x24509E8
	|-Dictionary.KeyCollection<Int32Enum, bool>.get_Count
	|
	|-RVA: 0x224A480 Offset: 0x224A480 VA: 0x224A480
	|-Dictionary.KeyCollection<Int32Enum, double>.get_Count
	|
	|-RVA: 0x224AE9C Offset: 0x224AE9C VA: 0x224AE9C
	|-Dictionary.KeyCollection<Int32Enum, int>.get_Count
	|
	|-RVA: 0x224B8B8 Offset: 0x224B8B8 VA: 0x224B8B8
	|-Dictionary.KeyCollection<Int32Enum, Int32Enum>.get_Count
	|
	|-RVA: 0x224C2D4 Offset: 0x224C2D4 VA: 0x224C2D4
	|-Dictionary.KeyCollection<Int32Enum, object>.get_Count
	|
	|-RVA: 0x224CCF0 Offset: 0x224CCF0 VA: 0x224CCF0
	|-Dictionary.KeyCollection<Int32Enum, float>.get_Count
	|
	|-RVA: 0x224D70C Offset: 0x224D70C VA: 0x224D70C
	|-Dictionary.KeyCollection<long, object>.get_Count
	|
	|-RVA: 0x224E128 Offset: 0x224E128 VA: 0x224E128
	|-Dictionary.KeyCollection<IntPtr, object>.get_Count
	|
	|-RVA: 0x224EB44 Offset: 0x224EB44 VA: 0x224EB44
	|-Dictionary.KeyCollection<object, ES2Header>.get_Count
	|
	|-RVA: 0x224F524 Offset: 0x224F524 VA: 0x224F524
	|-Dictionary.KeyCollection<object, ES2Tag>.get_Count
	|
	|-RVA: 0x224FF04 Offset: 0x224FF04 VA: 0x224FF04
	|-Dictionary.KeyCollection<object, XPathNodeRef>.get_Count
	|
	|-RVA: 0x22508E4 Offset: 0x22508E4 VA: 0x22508E4
	|-Dictionary.KeyCollection<object, SQLiteConnection.IndexInfo>.get_Count
	|
	|-RVA: 0x22512C4 Offset: 0x22512C4 VA: 0x22512C4
	|-Dictionary.KeyCollection<object, bool>.get_Count
	|
	|-RVA: 0x2251CA4 Offset: 0x2251CA4 VA: 0x2251CA4
	|-Dictionary.KeyCollection<object, byte>.get_Count
	|
	|-RVA: 0x2252684 Offset: 0x2252684 VA: 0x2252684
	|-Dictionary.KeyCollection<object, Decimal>.get_Count
	|
	|-RVA: 0x2253064 Offset: 0x2253064 VA: 0x2253064
	|-Dictionary.KeyCollection<object, double>.get_Count
	|
	|-RVA: 0x2253A44 Offset: 0x2253A44 VA: 0x2253A44
	|-Dictionary.KeyCollection<object, short>.get_Count
	|
	|-RVA: 0x2254424 Offset: 0x2254424 VA: 0x2254424
	|-Dictionary.KeyCollection<object, int>.get_Count
	|
	|-RVA: 0x2254E04 Offset: 0x2254E04 VA: 0x2254E04
	|-Dictionary.KeyCollection<object, Int32Enum>.get_Count
	|
	|-RVA: 0x22557E4 Offset: 0x22557E4 VA: 0x22557E4
	|-Dictionary.KeyCollection<object, object>.get_Count
	|
	|-RVA: 0x22561C4 Offset: 0x22561C4 VA: 0x22561C4
	|-Dictionary.KeyCollection<object, ResourceLocator>.get_Count
	|
	|-RVA: 0x2256BA4 Offset: 0x2256BA4 VA: 0x2256BA4
	|-Dictionary.KeyCollection<object, float>.get_Count
	|
	|-RVA: 0x2257584 Offset: 0x2257584 VA: 0x2257584
	|-Dictionary.KeyCollection<object, uint>.get_Count
	|
	|-RVA: 0x2257F64 Offset: 0x2257F64 VA: 0x2257F64
	|-Dictionary.KeyCollection<object, UInt32Enum>.get_Count
	|
	|-RVA: 0x2258944 Offset: 0x2258944 VA: 0x2258944
	|-Dictionary.KeyCollection<object, Playable>.get_Count
	|
	|-RVA: 0x2259320 Offset: 0x2259320 VA: 0x2259320
	|-Dictionary.KeyCollection<HandleRef, object>.get_Count
	|
	|-RVA: 0x2259D34 Offset: 0x2259D34 VA: 0x2259D34
	|-Dictionary.KeyCollection<float, int>.get_Count
	|
	|-RVA: 0x225A750 Offset: 0x225A750 VA: 0x225A750
	|-Dictionary.KeyCollection<uint, int>.get_Count
	|
	|-RVA: 0x225B16C Offset: 0x225B16C VA: 0x225B16C
	|-Dictionary.KeyCollection<uint, object>.get_Count
	|
	|-RVA: 0x225BB84 Offset: 0x225BB84 VA: 0x225BB84
	|-Dictionary.KeyCollection<ValueTuple<object, int>, object>.get_Count
	|
	|-RVA: 0x225C598 Offset: 0x225C598 VA: 0x225C598
	|-Dictionary.KeyCollection<TerrainUtility.TerrainMap.TileCoord, object>.get_Count
	|
	|-RVA: 0x225CFB4 Offset: 0x225CFB4 VA: 0x225CFB4
	|-Dictionary.KeyCollection<Vector2Int, HalfEdgeMesh.HalfEdge>.get_Count
	|
	|-RVA: 0x225D9DC Offset: 0x225D9DC VA: 0x225D9DC
	|-Dictionary.KeyCollection<Vector3, HalfEdgeMesh.Vertex>.get_Count
	|
	|-RVA: 0x225E404 Offset: 0x225E404 VA: 0x225E404
	|-Dictionary.KeyCollection<Vector3, Vector3>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private bool System.Collections.Generic.ICollection<TKey>.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x17EB388 Offset: 0x17EB388 VA: 0x17EB388
	|-Dictionary.KeyCollection<ChartSparseDataSource.KeyElement, double>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x17EBD50 Offset: 0x17EBD50 VA: 0x17EBD50
	|-Dictionary.KeyCollection<ChartItemIndex, object>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x17EC72C Offset: 0x17EC72C VA: 0x17EC72C
	|-Dictionary.KeyCollection<DoubleVector3, KeyValuePair<object, object>>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x243B294 Offset: 0x243B294 VA: 0x243B294
	|-Dictionary.KeyCollection<CompStatsInfo, object>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x243BCAC Offset: 0x243BCAC VA: 0x243BCAC
	|-Dictionary.KeyCollection<XPathNodeRef, XPathNodeRef>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x243C6BC Offset: 0x243C6BC VA: 0x243C6BC
	|-Dictionary.KeyCollection<BSYMMGR.TypeArrayKey, object>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x243D0CC Offset: 0x243D0CC VA: 0x243D0CC
	|-Dictionary.KeyCollection<KeyPair<object, object>, object>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x243DAE0 Offset: 0x243DAE0 VA: 0x243DAE0
	|-Dictionary.KeyCollection<byte, CupWeekNumInfo>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x243E4FC Offset: 0x243E4FC VA: 0x243E4FC
	|-Dictionary.KeyCollection<byte, bool>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x243EF18 Offset: 0x243EF18 VA: 0x243EF18
	|-Dictionary.KeyCollection<byte, byte>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x243F934 Offset: 0x243F934 VA: 0x243F934
	|-Dictionary.KeyCollection<byte, int>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x2440350 Offset: 0x2440350 VA: 0x2440350
	|-Dictionary.KeyCollection<byte, object>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x2440D6C Offset: 0x2440D6C VA: 0x2440D6C
	|-Dictionary.KeyCollection<byte, float>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x2441784 Offset: 0x2441784 VA: 0x2441784
	|-Dictionary.KeyCollection<KeyValuePair<object, object>, object>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x2442198 Offset: 0x2442198 VA: 0x2442198
	|-Dictionary.KeyCollection<DateTime, int>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x2442BB4 Offset: 0x2442BB4 VA: 0x2442BB4
	|-Dictionary.KeyCollection<double, object>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x24435CC Offset: 0x24435CC VA: 0x24435CC
	|-Dictionary.KeyCollection<Guid, object>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x2443FE0 Offset: 0x2443FE0 VA: 0x2443FE0
	|-Dictionary.KeyCollection<short, byte>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x24449FC Offset: 0x24449FC VA: 0x24449FC
	|-Dictionary.KeyCollection<short, DateTime>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x2445418 Offset: 0x2445418 VA: 0x2445418
	|-Dictionary.KeyCollection<short, double>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x2445E34 Offset: 0x2445E34 VA: 0x2445E34
	|-Dictionary.KeyCollection<short, short>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x2446850 Offset: 0x2446850 VA: 0x2446850
	|-Dictionary.KeyCollection<short, object>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x244726C Offset: 0x244726C VA: 0x244726C
	|-Dictionary.KeyCollection<short, float>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x2447C88 Offset: 0x2447C88 VA: 0x2447C88
	|-Dictionary.KeyCollection<int, bool>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x24486A4 Offset: 0x24486A4 VA: 0x24486A4
	|-Dictionary.KeyCollection<int, byte>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x24490C0 Offset: 0x24490C0 VA: 0x24490C0
	|-Dictionary.KeyCollection<int, char>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x2449ADC Offset: 0x2449ADC VA: 0x2449ADC
	|-Dictionary.KeyCollection<int, KeyValuePair<object, float>>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x244A4F8 Offset: 0x244A4F8 VA: 0x244A4F8
	|-Dictionary.KeyCollection<int, DateTime>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x244AF14 Offset: 0x244AF14 VA: 0x244AF14
	|-Dictionary.KeyCollection<int, double>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x244B930 Offset: 0x244B930 VA: 0x244B930
	|-Dictionary.KeyCollection<int, short>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x244C34C Offset: 0x244C34C VA: 0x244C34C
	|-Dictionary.KeyCollection<int, int>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x244CD68 Offset: 0x244CD68 VA: 0x244CD68
	|-Dictionary.KeyCollection<int, Int32Enum>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x244D784 Offset: 0x244D784 VA: 0x244D784
	|-Dictionary.KeyCollection<int, long>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x244E1A0 Offset: 0x244E1A0 VA: 0x244E1A0
	|-Dictionary.KeyCollection<int, IntPtr>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x244EBBC Offset: 0x244EBBC VA: 0x244EBBC
	|-Dictionary.KeyCollection<int, object>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x244F5D8 Offset: 0x244F5D8 VA: 0x244F5D8
	|-Dictionary.KeyCollection<int, float>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x244FFF4 Offset: 0x244FFF4 VA: 0x244FFF4
	|-Dictionary.KeyCollection<int, Vector3>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x2450A10 Offset: 0x2450A10 VA: 0x2450A10
	|-Dictionary.KeyCollection<Int32Enum, bool>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x224A4A8 Offset: 0x224A4A8 VA: 0x224A4A8
	|-Dictionary.KeyCollection<Int32Enum, double>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x224AEC4 Offset: 0x224AEC4 VA: 0x224AEC4
	|-Dictionary.KeyCollection<Int32Enum, int>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x224B8E0 Offset: 0x224B8E0 VA: 0x224B8E0
	|-Dictionary.KeyCollection<Int32Enum, Int32Enum>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x224C2FC Offset: 0x224C2FC VA: 0x224C2FC
	|-Dictionary.KeyCollection<Int32Enum, object>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x224CD18 Offset: 0x224CD18 VA: 0x224CD18
	|-Dictionary.KeyCollection<Int32Enum, float>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x224D734 Offset: 0x224D734 VA: 0x224D734
	|-Dictionary.KeyCollection<long, object>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x224E150 Offset: 0x224E150 VA: 0x224E150
	|-Dictionary.KeyCollection<IntPtr, object>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x224EB6C Offset: 0x224EB6C VA: 0x224EB6C
	|-Dictionary.KeyCollection<object, ES2Header>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x224F54C Offset: 0x224F54C VA: 0x224F54C
	|-Dictionary.KeyCollection<object, ES2Tag>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x224FF2C Offset: 0x224FF2C VA: 0x224FF2C
	|-Dictionary.KeyCollection<object, XPathNodeRef>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x225090C Offset: 0x225090C VA: 0x225090C
	|-Dictionary.KeyCollection<object, SQLiteConnection.IndexInfo>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x22512EC Offset: 0x22512EC VA: 0x22512EC
	|-Dictionary.KeyCollection<object, bool>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x2251CCC Offset: 0x2251CCC VA: 0x2251CCC
	|-Dictionary.KeyCollection<object, byte>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x22526AC Offset: 0x22526AC VA: 0x22526AC
	|-Dictionary.KeyCollection<object, Decimal>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x225308C Offset: 0x225308C VA: 0x225308C
	|-Dictionary.KeyCollection<object, double>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x2253A6C Offset: 0x2253A6C VA: 0x2253A6C
	|-Dictionary.KeyCollection<object, short>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x225444C Offset: 0x225444C VA: 0x225444C
	|-Dictionary.KeyCollection<object, int>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x2254E2C Offset: 0x2254E2C VA: 0x2254E2C
	|-Dictionary.KeyCollection<object, Int32Enum>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x225580C Offset: 0x225580C VA: 0x225580C
	|-Dictionary.KeyCollection<object, object>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x22561EC Offset: 0x22561EC VA: 0x22561EC
	|-Dictionary.KeyCollection<object, ResourceLocator>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x2256BCC Offset: 0x2256BCC VA: 0x2256BCC
	|-Dictionary.KeyCollection<object, float>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x22575AC Offset: 0x22575AC VA: 0x22575AC
	|-Dictionary.KeyCollection<object, uint>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x2257F8C Offset: 0x2257F8C VA: 0x2257F8C
	|-Dictionary.KeyCollection<object, UInt32Enum>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x225896C Offset: 0x225896C VA: 0x225896C
	|-Dictionary.KeyCollection<object, Playable>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x2259348 Offset: 0x2259348 VA: 0x2259348
	|-Dictionary.KeyCollection<HandleRef, object>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x2259D5C Offset: 0x2259D5C VA: 0x2259D5C
	|-Dictionary.KeyCollection<float, int>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x225A778 Offset: 0x225A778 VA: 0x225A778
	|-Dictionary.KeyCollection<uint, int>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x225B194 Offset: 0x225B194 VA: 0x225B194
	|-Dictionary.KeyCollection<uint, object>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x225BBAC Offset: 0x225BBAC VA: 0x225BBAC
	|-Dictionary.KeyCollection<ValueTuple<object, int>, object>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x225C5C0 Offset: 0x225C5C0 VA: 0x225C5C0
	|-Dictionary.KeyCollection<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x225CFDC Offset: 0x225CFDC VA: 0x225CFDC
	|-Dictionary.KeyCollection<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x225DA04 Offset: 0x225DA04 VA: 0x225DA04
	|-Dictionary.KeyCollection<Vector3, HalfEdgeMesh.Vertex>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x225E42C Offset: 0x225E42C VA: 0x225E42C
	|-Dictionary.KeyCollection<Vector3, Vector3>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private void System.Collections.Generic.ICollection<TKey>.Add(TKey item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x17EB390 Offset: 0x17EB390 VA: 0x17EB390
	|-Dictionary.KeyCollection<ChartSparseDataSource.KeyElement, double>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x17EBD58 Offset: 0x17EBD58 VA: 0x17EBD58
	|-Dictionary.KeyCollection<ChartItemIndex, object>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x17EC734 Offset: 0x17EC734 VA: 0x17EC734
	|-Dictionary.KeyCollection<DoubleVector3, KeyValuePair<object, object>>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x243B29C Offset: 0x243B29C VA: 0x243B29C
	|-Dictionary.KeyCollection<CompStatsInfo, object>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x243BCB4 Offset: 0x243BCB4 VA: 0x243BCB4
	|-Dictionary.KeyCollection<XPathNodeRef, XPathNodeRef>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x243C6C4 Offset: 0x243C6C4 VA: 0x243C6C4
	|-Dictionary.KeyCollection<BSYMMGR.TypeArrayKey, object>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x243D0D4 Offset: 0x243D0D4 VA: 0x243D0D4
	|-Dictionary.KeyCollection<KeyPair<object, object>, object>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x243DAE8 Offset: 0x243DAE8 VA: 0x243DAE8
	|-Dictionary.KeyCollection<byte, CupWeekNumInfo>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x243E504 Offset: 0x243E504 VA: 0x243E504
	|-Dictionary.KeyCollection<byte, bool>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x243EF20 Offset: 0x243EF20 VA: 0x243EF20
	|-Dictionary.KeyCollection<byte, byte>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x243F93C Offset: 0x243F93C VA: 0x243F93C
	|-Dictionary.KeyCollection<byte, int>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x2440358 Offset: 0x2440358 VA: 0x2440358
	|-Dictionary.KeyCollection<byte, object>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x2440D74 Offset: 0x2440D74 VA: 0x2440D74
	|-Dictionary.KeyCollection<byte, float>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x244178C Offset: 0x244178C VA: 0x244178C
	|-Dictionary.KeyCollection<KeyValuePair<object, object>, object>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x24421A0 Offset: 0x24421A0 VA: 0x24421A0
	|-Dictionary.KeyCollection<DateTime, int>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x2442BBC Offset: 0x2442BBC VA: 0x2442BBC
	|-Dictionary.KeyCollection<double, object>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x24435D4 Offset: 0x24435D4 VA: 0x24435D4
	|-Dictionary.KeyCollection<Guid, object>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x2443FE8 Offset: 0x2443FE8 VA: 0x2443FE8
	|-Dictionary.KeyCollection<short, byte>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x2444A04 Offset: 0x2444A04 VA: 0x2444A04
	|-Dictionary.KeyCollection<short, DateTime>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x2445420 Offset: 0x2445420 VA: 0x2445420
	|-Dictionary.KeyCollection<short, double>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x2445E3C Offset: 0x2445E3C VA: 0x2445E3C
	|-Dictionary.KeyCollection<short, short>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x2446858 Offset: 0x2446858 VA: 0x2446858
	|-Dictionary.KeyCollection<short, object>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x2447274 Offset: 0x2447274 VA: 0x2447274
	|-Dictionary.KeyCollection<short, float>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x2447C90 Offset: 0x2447C90 VA: 0x2447C90
	|-Dictionary.KeyCollection<int, bool>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x24486AC Offset: 0x24486AC VA: 0x24486AC
	|-Dictionary.KeyCollection<int, byte>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x24490C8 Offset: 0x24490C8 VA: 0x24490C8
	|-Dictionary.KeyCollection<int, char>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x2449AE4 Offset: 0x2449AE4 VA: 0x2449AE4
	|-Dictionary.KeyCollection<int, KeyValuePair<object, float>>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x244A500 Offset: 0x244A500 VA: 0x244A500
	|-Dictionary.KeyCollection<int, DateTime>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x244AF1C Offset: 0x244AF1C VA: 0x244AF1C
	|-Dictionary.KeyCollection<int, double>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x244B938 Offset: 0x244B938 VA: 0x244B938
	|-Dictionary.KeyCollection<int, short>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x244C354 Offset: 0x244C354 VA: 0x244C354
	|-Dictionary.KeyCollection<int, int>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x244CD70 Offset: 0x244CD70 VA: 0x244CD70
	|-Dictionary.KeyCollection<int, Int32Enum>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x244D78C Offset: 0x244D78C VA: 0x244D78C
	|-Dictionary.KeyCollection<int, long>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x244E1A8 Offset: 0x244E1A8 VA: 0x244E1A8
	|-Dictionary.KeyCollection<int, IntPtr>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x244EBC4 Offset: 0x244EBC4 VA: 0x244EBC4
	|-Dictionary.KeyCollection<int, object>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x244F5E0 Offset: 0x244F5E0 VA: 0x244F5E0
	|-Dictionary.KeyCollection<int, float>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x244FFFC Offset: 0x244FFFC VA: 0x244FFFC
	|-Dictionary.KeyCollection<int, Vector3>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x2450A18 Offset: 0x2450A18 VA: 0x2450A18
	|-Dictionary.KeyCollection<Int32Enum, bool>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x224A4B0 Offset: 0x224A4B0 VA: 0x224A4B0
	|-Dictionary.KeyCollection<Int32Enum, double>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x224AECC Offset: 0x224AECC VA: 0x224AECC
	|-Dictionary.KeyCollection<Int32Enum, int>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x224B8E8 Offset: 0x224B8E8 VA: 0x224B8E8
	|-Dictionary.KeyCollection<Int32Enum, Int32Enum>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x224C304 Offset: 0x224C304 VA: 0x224C304
	|-Dictionary.KeyCollection<Int32Enum, object>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x224CD20 Offset: 0x224CD20 VA: 0x224CD20
	|-Dictionary.KeyCollection<Int32Enum, float>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x224D73C Offset: 0x224D73C VA: 0x224D73C
	|-Dictionary.KeyCollection<long, object>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x224E158 Offset: 0x224E158 VA: 0x224E158
	|-Dictionary.KeyCollection<IntPtr, object>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x224EB74 Offset: 0x224EB74 VA: 0x224EB74
	|-Dictionary.KeyCollection<object, ES2Header>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x224F554 Offset: 0x224F554 VA: 0x224F554
	|-Dictionary.KeyCollection<object, ES2Tag>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x224FF34 Offset: 0x224FF34 VA: 0x224FF34
	|-Dictionary.KeyCollection<object, XPathNodeRef>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x2250914 Offset: 0x2250914 VA: 0x2250914
	|-Dictionary.KeyCollection<object, SQLiteConnection.IndexInfo>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x22512F4 Offset: 0x22512F4 VA: 0x22512F4
	|-Dictionary.KeyCollection<object, bool>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x2251CD4 Offset: 0x2251CD4 VA: 0x2251CD4
	|-Dictionary.KeyCollection<object, byte>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x22526B4 Offset: 0x22526B4 VA: 0x22526B4
	|-Dictionary.KeyCollection<object, Decimal>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x2253094 Offset: 0x2253094 VA: 0x2253094
	|-Dictionary.KeyCollection<object, double>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x2253A74 Offset: 0x2253A74 VA: 0x2253A74
	|-Dictionary.KeyCollection<object, short>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x2254454 Offset: 0x2254454 VA: 0x2254454
	|-Dictionary.KeyCollection<object, int>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x2254E34 Offset: 0x2254E34 VA: 0x2254E34
	|-Dictionary.KeyCollection<object, Int32Enum>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x2255814 Offset: 0x2255814 VA: 0x2255814
	|-Dictionary.KeyCollection<object, object>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x22561F4 Offset: 0x22561F4 VA: 0x22561F4
	|-Dictionary.KeyCollection<object, ResourceLocator>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x2256BD4 Offset: 0x2256BD4 VA: 0x2256BD4
	|-Dictionary.KeyCollection<object, float>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x22575B4 Offset: 0x22575B4 VA: 0x22575B4
	|-Dictionary.KeyCollection<object, uint>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x2257F94 Offset: 0x2257F94 VA: 0x2257F94
	|-Dictionary.KeyCollection<object, UInt32Enum>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x2258974 Offset: 0x2258974 VA: 0x2258974
	|-Dictionary.KeyCollection<object, Playable>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x2259350 Offset: 0x2259350 VA: 0x2259350
	|-Dictionary.KeyCollection<HandleRef, object>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x2259D64 Offset: 0x2259D64 VA: 0x2259D64
	|-Dictionary.KeyCollection<float, int>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x225A780 Offset: 0x225A780 VA: 0x225A780
	|-Dictionary.KeyCollection<uint, int>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x225B19C Offset: 0x225B19C VA: 0x225B19C
	|-Dictionary.KeyCollection<uint, object>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x225BBB4 Offset: 0x225BBB4 VA: 0x225BBB4
	|-Dictionary.KeyCollection<ValueTuple<object, int>, object>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x225C5C8 Offset: 0x225C5C8 VA: 0x225C5C8
	|-Dictionary.KeyCollection<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x225CFE4 Offset: 0x225CFE4 VA: 0x225CFE4
	|-Dictionary.KeyCollection<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x225DA0C Offset: 0x225DA0C VA: 0x225DA0C
	|-Dictionary.KeyCollection<Vector3, HalfEdgeMesh.Vertex>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x225E434 Offset: 0x225E434 VA: 0x225E434
	|-Dictionary.KeyCollection<Vector3, Vector3>.System.Collections.Generic.ICollection<TKey>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private void System.Collections.Generic.ICollection<TKey>.Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x17EB3FC Offset: 0x17EB3FC VA: 0x17EB3FC
	|-Dictionary.KeyCollection<ChartSparseDataSource.KeyElement, double>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x17EBDC4 Offset: 0x17EBDC4 VA: 0x17EBDC4
	|-Dictionary.KeyCollection<ChartItemIndex, object>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x17EC7A0 Offset: 0x17EC7A0 VA: 0x17EC7A0
	|-Dictionary.KeyCollection<DoubleVector3, KeyValuePair<object, object>>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x243B308 Offset: 0x243B308 VA: 0x243B308
	|-Dictionary.KeyCollection<CompStatsInfo, object>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x243BD20 Offset: 0x243BD20 VA: 0x243BD20
	|-Dictionary.KeyCollection<XPathNodeRef, XPathNodeRef>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x243C730 Offset: 0x243C730 VA: 0x243C730
	|-Dictionary.KeyCollection<BSYMMGR.TypeArrayKey, object>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x243D140 Offset: 0x243D140 VA: 0x243D140
	|-Dictionary.KeyCollection<KeyPair<object, object>, object>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x243DB54 Offset: 0x243DB54 VA: 0x243DB54
	|-Dictionary.KeyCollection<byte, CupWeekNumInfo>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x243E570 Offset: 0x243E570 VA: 0x243E570
	|-Dictionary.KeyCollection<byte, bool>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x243EF8C Offset: 0x243EF8C VA: 0x243EF8C
	|-Dictionary.KeyCollection<byte, byte>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x243F9A8 Offset: 0x243F9A8 VA: 0x243F9A8
	|-Dictionary.KeyCollection<byte, int>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x24403C4 Offset: 0x24403C4 VA: 0x24403C4
	|-Dictionary.KeyCollection<byte, object>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x2440DE0 Offset: 0x2440DE0 VA: 0x2440DE0
	|-Dictionary.KeyCollection<byte, float>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x24417F8 Offset: 0x24417F8 VA: 0x24417F8
	|-Dictionary.KeyCollection<KeyValuePair<object, object>, object>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x244220C Offset: 0x244220C VA: 0x244220C
	|-Dictionary.KeyCollection<DateTime, int>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x2442C28 Offset: 0x2442C28 VA: 0x2442C28
	|-Dictionary.KeyCollection<double, object>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x2443640 Offset: 0x2443640 VA: 0x2443640
	|-Dictionary.KeyCollection<Guid, object>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x2444054 Offset: 0x2444054 VA: 0x2444054
	|-Dictionary.KeyCollection<short, byte>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x2444A70 Offset: 0x2444A70 VA: 0x2444A70
	|-Dictionary.KeyCollection<short, DateTime>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x244548C Offset: 0x244548C VA: 0x244548C
	|-Dictionary.KeyCollection<short, double>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x2445EA8 Offset: 0x2445EA8 VA: 0x2445EA8
	|-Dictionary.KeyCollection<short, short>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x24468C4 Offset: 0x24468C4 VA: 0x24468C4
	|-Dictionary.KeyCollection<short, object>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x24472E0 Offset: 0x24472E0 VA: 0x24472E0
	|-Dictionary.KeyCollection<short, float>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x2447CFC Offset: 0x2447CFC VA: 0x2447CFC
	|-Dictionary.KeyCollection<int, bool>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x2448718 Offset: 0x2448718 VA: 0x2448718
	|-Dictionary.KeyCollection<int, byte>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x2449134 Offset: 0x2449134 VA: 0x2449134
	|-Dictionary.KeyCollection<int, char>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x2449B50 Offset: 0x2449B50 VA: 0x2449B50
	|-Dictionary.KeyCollection<int, KeyValuePair<object, float>>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x244A56C Offset: 0x244A56C VA: 0x244A56C
	|-Dictionary.KeyCollection<int, DateTime>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x244AF88 Offset: 0x244AF88 VA: 0x244AF88
	|-Dictionary.KeyCollection<int, double>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x244B9A4 Offset: 0x244B9A4 VA: 0x244B9A4
	|-Dictionary.KeyCollection<int, short>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x244C3C0 Offset: 0x244C3C0 VA: 0x244C3C0
	|-Dictionary.KeyCollection<int, int>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x244CDDC Offset: 0x244CDDC VA: 0x244CDDC
	|-Dictionary.KeyCollection<int, Int32Enum>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x244D7F8 Offset: 0x244D7F8 VA: 0x244D7F8
	|-Dictionary.KeyCollection<int, long>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x244E214 Offset: 0x244E214 VA: 0x244E214
	|-Dictionary.KeyCollection<int, IntPtr>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x244EC30 Offset: 0x244EC30 VA: 0x244EC30
	|-Dictionary.KeyCollection<int, object>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x244F64C Offset: 0x244F64C VA: 0x244F64C
	|-Dictionary.KeyCollection<int, float>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x2450068 Offset: 0x2450068 VA: 0x2450068
	|-Dictionary.KeyCollection<int, Vector3>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x2450A84 Offset: 0x2450A84 VA: 0x2450A84
	|-Dictionary.KeyCollection<Int32Enum, bool>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x224A51C Offset: 0x224A51C VA: 0x224A51C
	|-Dictionary.KeyCollection<Int32Enum, double>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x224AF38 Offset: 0x224AF38 VA: 0x224AF38
	|-Dictionary.KeyCollection<Int32Enum, int>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x224B954 Offset: 0x224B954 VA: 0x224B954
	|-Dictionary.KeyCollection<Int32Enum, Int32Enum>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x224C370 Offset: 0x224C370 VA: 0x224C370
	|-Dictionary.KeyCollection<Int32Enum, object>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x224CD8C Offset: 0x224CD8C VA: 0x224CD8C
	|-Dictionary.KeyCollection<Int32Enum, float>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x224D7A8 Offset: 0x224D7A8 VA: 0x224D7A8
	|-Dictionary.KeyCollection<long, object>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x224E1C4 Offset: 0x224E1C4 VA: 0x224E1C4
	|-Dictionary.KeyCollection<IntPtr, object>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x224EBE0 Offset: 0x224EBE0 VA: 0x224EBE0
	|-Dictionary.KeyCollection<object, ES2Header>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x224F5C0 Offset: 0x224F5C0 VA: 0x224F5C0
	|-Dictionary.KeyCollection<object, ES2Tag>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x224FFA0 Offset: 0x224FFA0 VA: 0x224FFA0
	|-Dictionary.KeyCollection<object, XPathNodeRef>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x2250980 Offset: 0x2250980 VA: 0x2250980
	|-Dictionary.KeyCollection<object, SQLiteConnection.IndexInfo>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x2251360 Offset: 0x2251360 VA: 0x2251360
	|-Dictionary.KeyCollection<object, bool>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x2251D40 Offset: 0x2251D40 VA: 0x2251D40
	|-Dictionary.KeyCollection<object, byte>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x2252720 Offset: 0x2252720 VA: 0x2252720
	|-Dictionary.KeyCollection<object, Decimal>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x2253100 Offset: 0x2253100 VA: 0x2253100
	|-Dictionary.KeyCollection<object, double>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x2253AE0 Offset: 0x2253AE0 VA: 0x2253AE0
	|-Dictionary.KeyCollection<object, short>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x22544C0 Offset: 0x22544C0 VA: 0x22544C0
	|-Dictionary.KeyCollection<object, int>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x2254EA0 Offset: 0x2254EA0 VA: 0x2254EA0
	|-Dictionary.KeyCollection<object, Int32Enum>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x2255880 Offset: 0x2255880 VA: 0x2255880
	|-Dictionary.KeyCollection<object, object>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x2256260 Offset: 0x2256260 VA: 0x2256260
	|-Dictionary.KeyCollection<object, ResourceLocator>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x2256C40 Offset: 0x2256C40 VA: 0x2256C40
	|-Dictionary.KeyCollection<object, float>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x2257620 Offset: 0x2257620 VA: 0x2257620
	|-Dictionary.KeyCollection<object, uint>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x2258000 Offset: 0x2258000 VA: 0x2258000
	|-Dictionary.KeyCollection<object, UInt32Enum>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x22589E0 Offset: 0x22589E0 VA: 0x22589E0
	|-Dictionary.KeyCollection<object, Playable>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x22593BC Offset: 0x22593BC VA: 0x22593BC
	|-Dictionary.KeyCollection<HandleRef, object>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x2259DD0 Offset: 0x2259DD0 VA: 0x2259DD0
	|-Dictionary.KeyCollection<float, int>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x225A7EC Offset: 0x225A7EC VA: 0x225A7EC
	|-Dictionary.KeyCollection<uint, int>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x225B208 Offset: 0x225B208 VA: 0x225B208
	|-Dictionary.KeyCollection<uint, object>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x225BC20 Offset: 0x225BC20 VA: 0x225BC20
	|-Dictionary.KeyCollection<ValueTuple<object, int>, object>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x225C634 Offset: 0x225C634 VA: 0x225C634
	|-Dictionary.KeyCollection<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x225D050 Offset: 0x225D050 VA: 0x225D050
	|-Dictionary.KeyCollection<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x225DA78 Offset: 0x225DA78 VA: 0x225DA78
	|-Dictionary.KeyCollection<Vector3, HalfEdgeMesh.Vertex>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x225E4A0 Offset: 0x225E4A0 VA: 0x225E4A0
	|-Dictionary.KeyCollection<Vector3, Vector3>.System.Collections.Generic.ICollection<TKey>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private bool System.Collections.Generic.ICollection<TKey>.Contains(TKey item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x17EB468 Offset: 0x17EB468 VA: 0x17EB468
	|-Dictionary.KeyCollection<ChartSparseDataSource.KeyElement, double>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x17EBE30 Offset: 0x17EBE30 VA: 0x17EBE30
	|-Dictionary.KeyCollection<ChartItemIndex, object>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x17EC80C Offset: 0x17EC80C VA: 0x17EC80C
	|-Dictionary.KeyCollection<DoubleVector3, KeyValuePair<object, object>>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x243B374 Offset: 0x243B374 VA: 0x243B374
	|-Dictionary.KeyCollection<CompStatsInfo, object>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x243BD8C Offset: 0x243BD8C VA: 0x243BD8C
	|-Dictionary.KeyCollection<XPathNodeRef, XPathNodeRef>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x243C79C Offset: 0x243C79C VA: 0x243C79C
	|-Dictionary.KeyCollection<BSYMMGR.TypeArrayKey, object>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x243D1AC Offset: 0x243D1AC VA: 0x243D1AC
	|-Dictionary.KeyCollection<KeyPair<object, object>, object>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x243DBC0 Offset: 0x243DBC0 VA: 0x243DBC0
	|-Dictionary.KeyCollection<byte, CupWeekNumInfo>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x243E5DC Offset: 0x243E5DC VA: 0x243E5DC
	|-Dictionary.KeyCollection<byte, bool>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x243EFF8 Offset: 0x243EFF8 VA: 0x243EFF8
	|-Dictionary.KeyCollection<byte, byte>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x243FA14 Offset: 0x243FA14 VA: 0x243FA14
	|-Dictionary.KeyCollection<byte, int>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x2440430 Offset: 0x2440430 VA: 0x2440430
	|-Dictionary.KeyCollection<byte, object>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x2440E4C Offset: 0x2440E4C VA: 0x2440E4C
	|-Dictionary.KeyCollection<byte, float>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x2441864 Offset: 0x2441864 VA: 0x2441864
	|-Dictionary.KeyCollection<KeyValuePair<object, object>, object>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x2442278 Offset: 0x2442278 VA: 0x2442278
	|-Dictionary.KeyCollection<DateTime, int>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x2442C94 Offset: 0x2442C94 VA: 0x2442C94
	|-Dictionary.KeyCollection<double, object>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x24436AC Offset: 0x24436AC VA: 0x24436AC
	|-Dictionary.KeyCollection<Guid, object>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x24440C0 Offset: 0x24440C0 VA: 0x24440C0
	|-Dictionary.KeyCollection<short, byte>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x2444ADC Offset: 0x2444ADC VA: 0x2444ADC
	|-Dictionary.KeyCollection<short, DateTime>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x24454F8 Offset: 0x24454F8 VA: 0x24454F8
	|-Dictionary.KeyCollection<short, double>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x2445F14 Offset: 0x2445F14 VA: 0x2445F14
	|-Dictionary.KeyCollection<short, short>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x2446930 Offset: 0x2446930 VA: 0x2446930
	|-Dictionary.KeyCollection<short, object>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x244734C Offset: 0x244734C VA: 0x244734C
	|-Dictionary.KeyCollection<short, float>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x2447D68 Offset: 0x2447D68 VA: 0x2447D68
	|-Dictionary.KeyCollection<int, bool>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x2448784 Offset: 0x2448784 VA: 0x2448784
	|-Dictionary.KeyCollection<int, byte>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x24491A0 Offset: 0x24491A0 VA: 0x24491A0
	|-Dictionary.KeyCollection<int, char>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x2449BBC Offset: 0x2449BBC VA: 0x2449BBC
	|-Dictionary.KeyCollection<int, KeyValuePair<object, float>>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x244A5D8 Offset: 0x244A5D8 VA: 0x244A5D8
	|-Dictionary.KeyCollection<int, DateTime>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x244AFF4 Offset: 0x244AFF4 VA: 0x244AFF4
	|-Dictionary.KeyCollection<int, double>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x244BA10 Offset: 0x244BA10 VA: 0x244BA10
	|-Dictionary.KeyCollection<int, short>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x244C42C Offset: 0x244C42C VA: 0x244C42C
	|-Dictionary.KeyCollection<int, int>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x244CE48 Offset: 0x244CE48 VA: 0x244CE48
	|-Dictionary.KeyCollection<int, Int32Enum>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x244D864 Offset: 0x244D864 VA: 0x244D864
	|-Dictionary.KeyCollection<int, long>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x244E280 Offset: 0x244E280 VA: 0x244E280
	|-Dictionary.KeyCollection<int, IntPtr>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x244EC9C Offset: 0x244EC9C VA: 0x244EC9C
	|-Dictionary.KeyCollection<int, object>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x244F6B8 Offset: 0x244F6B8 VA: 0x244F6B8
	|-Dictionary.KeyCollection<int, float>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x24500D4 Offset: 0x24500D4 VA: 0x24500D4
	|-Dictionary.KeyCollection<int, Vector3>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x2450AF0 Offset: 0x2450AF0 VA: 0x2450AF0
	|-Dictionary.KeyCollection<Int32Enum, bool>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x224A588 Offset: 0x224A588 VA: 0x224A588
	|-Dictionary.KeyCollection<Int32Enum, double>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x224AFA4 Offset: 0x224AFA4 VA: 0x224AFA4
	|-Dictionary.KeyCollection<Int32Enum, int>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x224B9C0 Offset: 0x224B9C0 VA: 0x224B9C0
	|-Dictionary.KeyCollection<Int32Enum, Int32Enum>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x224C3DC Offset: 0x224C3DC VA: 0x224C3DC
	|-Dictionary.KeyCollection<Int32Enum, object>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x224CDF8 Offset: 0x224CDF8 VA: 0x224CDF8
	|-Dictionary.KeyCollection<Int32Enum, float>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x224D814 Offset: 0x224D814 VA: 0x224D814
	|-Dictionary.KeyCollection<long, object>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x224E230 Offset: 0x224E230 VA: 0x224E230
	|-Dictionary.KeyCollection<IntPtr, object>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x224EC4C Offset: 0x224EC4C VA: 0x224EC4C
	|-Dictionary.KeyCollection<object, ES2Header>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x224F62C Offset: 0x224F62C VA: 0x224F62C
	|-Dictionary.KeyCollection<object, ES2Tag>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x225000C Offset: 0x225000C VA: 0x225000C
	|-Dictionary.KeyCollection<object, XPathNodeRef>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x22509EC Offset: 0x22509EC VA: 0x22509EC
	|-Dictionary.KeyCollection<object, SQLiteConnection.IndexInfo>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x22513CC Offset: 0x22513CC VA: 0x22513CC
	|-Dictionary.KeyCollection<object, bool>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x2251DAC Offset: 0x2251DAC VA: 0x2251DAC
	|-Dictionary.KeyCollection<object, byte>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x225278C Offset: 0x225278C VA: 0x225278C
	|-Dictionary.KeyCollection<object, Decimal>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x225316C Offset: 0x225316C VA: 0x225316C
	|-Dictionary.KeyCollection<object, double>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x2253B4C Offset: 0x2253B4C VA: 0x2253B4C
	|-Dictionary.KeyCollection<object, short>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x225452C Offset: 0x225452C VA: 0x225452C
	|-Dictionary.KeyCollection<object, int>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x2254F0C Offset: 0x2254F0C VA: 0x2254F0C
	|-Dictionary.KeyCollection<object, Int32Enum>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x22558EC Offset: 0x22558EC VA: 0x22558EC
	|-Dictionary.KeyCollection<object, object>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x22562CC Offset: 0x22562CC VA: 0x22562CC
	|-Dictionary.KeyCollection<object, ResourceLocator>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x2256CAC Offset: 0x2256CAC VA: 0x2256CAC
	|-Dictionary.KeyCollection<object, float>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x225768C Offset: 0x225768C VA: 0x225768C
	|-Dictionary.KeyCollection<object, uint>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x225806C Offset: 0x225806C VA: 0x225806C
	|-Dictionary.KeyCollection<object, UInt32Enum>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x2258A4C Offset: 0x2258A4C VA: 0x2258A4C
	|-Dictionary.KeyCollection<object, Playable>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x2259428 Offset: 0x2259428 VA: 0x2259428
	|-Dictionary.KeyCollection<HandleRef, object>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x2259E3C Offset: 0x2259E3C VA: 0x2259E3C
	|-Dictionary.KeyCollection<float, int>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x225A858 Offset: 0x225A858 VA: 0x225A858
	|-Dictionary.KeyCollection<uint, int>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x225B274 Offset: 0x225B274 VA: 0x225B274
	|-Dictionary.KeyCollection<uint, object>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x225BC8C Offset: 0x225BC8C VA: 0x225BC8C
	|-Dictionary.KeyCollection<ValueTuple<object, int>, object>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x225C6A0 Offset: 0x225C6A0 VA: 0x225C6A0
	|-Dictionary.KeyCollection<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x225D0BC Offset: 0x225D0BC VA: 0x225D0BC
	|-Dictionary.KeyCollection<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x225DAE4 Offset: 0x225DAE4 VA: 0x225DAE4
	|-Dictionary.KeyCollection<Vector3, HalfEdgeMesh.Vertex>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x225E50C Offset: 0x225E50C VA: 0x225E50C
	|-Dictionary.KeyCollection<Vector3, Vector3>.System.Collections.Generic.ICollection<TKey>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 10
	private bool System.Collections.Generic.ICollection<TKey>.Remove(TKey item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x17EB490 Offset: 0x17EB490 VA: 0x17EB490
	|-Dictionary.KeyCollection<ChartSparseDataSource.KeyElement, double>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x17EBE58 Offset: 0x17EBE58 VA: 0x17EBE58
	|-Dictionary.KeyCollection<ChartItemIndex, object>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x17EC834 Offset: 0x17EC834 VA: 0x17EC834
	|-Dictionary.KeyCollection<DoubleVector3, KeyValuePair<object, object>>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x243B39C Offset: 0x243B39C VA: 0x243B39C
	|-Dictionary.KeyCollection<CompStatsInfo, object>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x243BDB4 Offset: 0x243BDB4 VA: 0x243BDB4
	|-Dictionary.KeyCollection<XPathNodeRef, XPathNodeRef>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x243C7C4 Offset: 0x243C7C4 VA: 0x243C7C4
	|-Dictionary.KeyCollection<BSYMMGR.TypeArrayKey, object>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x243D1D4 Offset: 0x243D1D4 VA: 0x243D1D4
	|-Dictionary.KeyCollection<KeyPair<object, object>, object>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x243DBE8 Offset: 0x243DBE8 VA: 0x243DBE8
	|-Dictionary.KeyCollection<byte, CupWeekNumInfo>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x243E604 Offset: 0x243E604 VA: 0x243E604
	|-Dictionary.KeyCollection<byte, bool>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x243F020 Offset: 0x243F020 VA: 0x243F020
	|-Dictionary.KeyCollection<byte, byte>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x243FA3C Offset: 0x243FA3C VA: 0x243FA3C
	|-Dictionary.KeyCollection<byte, int>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x2440458 Offset: 0x2440458 VA: 0x2440458
	|-Dictionary.KeyCollection<byte, object>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x2440E74 Offset: 0x2440E74 VA: 0x2440E74
	|-Dictionary.KeyCollection<byte, float>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x244188C Offset: 0x244188C VA: 0x244188C
	|-Dictionary.KeyCollection<KeyValuePair<object, object>, object>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x24422A0 Offset: 0x24422A0 VA: 0x24422A0
	|-Dictionary.KeyCollection<DateTime, int>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x2442CBC Offset: 0x2442CBC VA: 0x2442CBC
	|-Dictionary.KeyCollection<double, object>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x24436D4 Offset: 0x24436D4 VA: 0x24436D4
	|-Dictionary.KeyCollection<Guid, object>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x24440E8 Offset: 0x24440E8 VA: 0x24440E8
	|-Dictionary.KeyCollection<short, byte>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x2444B04 Offset: 0x2444B04 VA: 0x2444B04
	|-Dictionary.KeyCollection<short, DateTime>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x2445520 Offset: 0x2445520 VA: 0x2445520
	|-Dictionary.KeyCollection<short, double>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x2445F3C Offset: 0x2445F3C VA: 0x2445F3C
	|-Dictionary.KeyCollection<short, short>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x2446958 Offset: 0x2446958 VA: 0x2446958
	|-Dictionary.KeyCollection<short, object>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x2447374 Offset: 0x2447374 VA: 0x2447374
	|-Dictionary.KeyCollection<short, float>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x2447D90 Offset: 0x2447D90 VA: 0x2447D90
	|-Dictionary.KeyCollection<int, bool>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x24487AC Offset: 0x24487AC VA: 0x24487AC
	|-Dictionary.KeyCollection<int, byte>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x24491C8 Offset: 0x24491C8 VA: 0x24491C8
	|-Dictionary.KeyCollection<int, char>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x2449BE4 Offset: 0x2449BE4 VA: 0x2449BE4
	|-Dictionary.KeyCollection<int, KeyValuePair<object, float>>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x244A600 Offset: 0x244A600 VA: 0x244A600
	|-Dictionary.KeyCollection<int, DateTime>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x244B01C Offset: 0x244B01C VA: 0x244B01C
	|-Dictionary.KeyCollection<int, double>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x244BA38 Offset: 0x244BA38 VA: 0x244BA38
	|-Dictionary.KeyCollection<int, short>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x244C454 Offset: 0x244C454 VA: 0x244C454
	|-Dictionary.KeyCollection<int, int>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x244CE70 Offset: 0x244CE70 VA: 0x244CE70
	|-Dictionary.KeyCollection<int, Int32Enum>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x244D88C Offset: 0x244D88C VA: 0x244D88C
	|-Dictionary.KeyCollection<int, long>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x244E2A8 Offset: 0x244E2A8 VA: 0x244E2A8
	|-Dictionary.KeyCollection<int, IntPtr>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x244ECC4 Offset: 0x244ECC4 VA: 0x244ECC4
	|-Dictionary.KeyCollection<int, object>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x244F6E0 Offset: 0x244F6E0 VA: 0x244F6E0
	|-Dictionary.KeyCollection<int, float>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x24500FC Offset: 0x24500FC VA: 0x24500FC
	|-Dictionary.KeyCollection<int, Vector3>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x2450B18 Offset: 0x2450B18 VA: 0x2450B18
	|-Dictionary.KeyCollection<Int32Enum, bool>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x224A5B0 Offset: 0x224A5B0 VA: 0x224A5B0
	|-Dictionary.KeyCollection<Int32Enum, double>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x224AFCC Offset: 0x224AFCC VA: 0x224AFCC
	|-Dictionary.KeyCollection<Int32Enum, int>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x224B9E8 Offset: 0x224B9E8 VA: 0x224B9E8
	|-Dictionary.KeyCollection<Int32Enum, Int32Enum>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x224C404 Offset: 0x224C404 VA: 0x224C404
	|-Dictionary.KeyCollection<Int32Enum, object>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x224CE20 Offset: 0x224CE20 VA: 0x224CE20
	|-Dictionary.KeyCollection<Int32Enum, float>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x224D83C Offset: 0x224D83C VA: 0x224D83C
	|-Dictionary.KeyCollection<long, object>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x224E258 Offset: 0x224E258 VA: 0x224E258
	|-Dictionary.KeyCollection<IntPtr, object>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x224EC74 Offset: 0x224EC74 VA: 0x224EC74
	|-Dictionary.KeyCollection<object, ES2Header>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x224F654 Offset: 0x224F654 VA: 0x224F654
	|-Dictionary.KeyCollection<object, ES2Tag>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x2250034 Offset: 0x2250034 VA: 0x2250034
	|-Dictionary.KeyCollection<object, XPathNodeRef>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x2250A14 Offset: 0x2250A14 VA: 0x2250A14
	|-Dictionary.KeyCollection<object, SQLiteConnection.IndexInfo>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x22513F4 Offset: 0x22513F4 VA: 0x22513F4
	|-Dictionary.KeyCollection<object, bool>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x2251DD4 Offset: 0x2251DD4 VA: 0x2251DD4
	|-Dictionary.KeyCollection<object, byte>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x22527B4 Offset: 0x22527B4 VA: 0x22527B4
	|-Dictionary.KeyCollection<object, Decimal>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x2253194 Offset: 0x2253194 VA: 0x2253194
	|-Dictionary.KeyCollection<object, double>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x2253B74 Offset: 0x2253B74 VA: 0x2253B74
	|-Dictionary.KeyCollection<object, short>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x2254554 Offset: 0x2254554 VA: 0x2254554
	|-Dictionary.KeyCollection<object, int>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x2254F34 Offset: 0x2254F34 VA: 0x2254F34
	|-Dictionary.KeyCollection<object, Int32Enum>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x2255914 Offset: 0x2255914 VA: 0x2255914
	|-Dictionary.KeyCollection<object, object>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x22562F4 Offset: 0x22562F4 VA: 0x22562F4
	|-Dictionary.KeyCollection<object, ResourceLocator>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x2256CD4 Offset: 0x2256CD4 VA: 0x2256CD4
	|-Dictionary.KeyCollection<object, float>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x22576B4 Offset: 0x22576B4 VA: 0x22576B4
	|-Dictionary.KeyCollection<object, uint>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x2258094 Offset: 0x2258094 VA: 0x2258094
	|-Dictionary.KeyCollection<object, UInt32Enum>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x2258A74 Offset: 0x2258A74 VA: 0x2258A74
	|-Dictionary.KeyCollection<object, Playable>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x2259450 Offset: 0x2259450 VA: 0x2259450
	|-Dictionary.KeyCollection<HandleRef, object>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x2259E64 Offset: 0x2259E64 VA: 0x2259E64
	|-Dictionary.KeyCollection<float, int>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x225A880 Offset: 0x225A880 VA: 0x225A880
	|-Dictionary.KeyCollection<uint, int>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x225B29C Offset: 0x225B29C VA: 0x225B29C
	|-Dictionary.KeyCollection<uint, object>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x225BCB4 Offset: 0x225BCB4 VA: 0x225BCB4
	|-Dictionary.KeyCollection<ValueTuple<object, int>, object>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x225C6C8 Offset: 0x225C6C8 VA: 0x225C6C8
	|-Dictionary.KeyCollection<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x225D0E4 Offset: 0x225D0E4 VA: 0x225D0E4
	|-Dictionary.KeyCollection<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x225DB0C Offset: 0x225DB0C VA: 0x225DB0C
	|-Dictionary.KeyCollection<Vector3, HalfEdgeMesh.Vertex>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x225E534 Offset: 0x225E534 VA: 0x225E534
	|-Dictionary.KeyCollection<Vector3, Vector3>.System.Collections.Generic.ICollection<TKey>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 11
	private IEnumerator<TKey> System.Collections.Generic.IEnumerable<TKey>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x17EB4FC Offset: 0x17EB4FC VA: 0x17EB4FC
	|-Dictionary.KeyCollection<ChartSparseDataSource.KeyElement, double>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x17EBEC4 Offset: 0x17EBEC4 VA: 0x17EBEC4
	|-Dictionary.KeyCollection<ChartItemIndex, object>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x17EC8A0 Offset: 0x17EC8A0 VA: 0x17EC8A0
	|-Dictionary.KeyCollection<DoubleVector3, KeyValuePair<object, object>>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x243B408 Offset: 0x243B408 VA: 0x243B408
	|-Dictionary.KeyCollection<CompStatsInfo, object>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x243BE20 Offset: 0x243BE20 VA: 0x243BE20
	|-Dictionary.KeyCollection<XPathNodeRef, XPathNodeRef>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x243C830 Offset: 0x243C830 VA: 0x243C830
	|-Dictionary.KeyCollection<BSYMMGR.TypeArrayKey, object>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x243D240 Offset: 0x243D240 VA: 0x243D240
	|-Dictionary.KeyCollection<KeyPair<object, object>, object>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x243DC54 Offset: 0x243DC54 VA: 0x243DC54
	|-Dictionary.KeyCollection<byte, CupWeekNumInfo>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x243E670 Offset: 0x243E670 VA: 0x243E670
	|-Dictionary.KeyCollection<byte, bool>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x243F08C Offset: 0x243F08C VA: 0x243F08C
	|-Dictionary.KeyCollection<byte, byte>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x243FAA8 Offset: 0x243FAA8 VA: 0x243FAA8
	|-Dictionary.KeyCollection<byte, int>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x24404C4 Offset: 0x24404C4 VA: 0x24404C4
	|-Dictionary.KeyCollection<byte, object>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x2440EE0 Offset: 0x2440EE0 VA: 0x2440EE0
	|-Dictionary.KeyCollection<byte, float>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x24418F8 Offset: 0x24418F8 VA: 0x24418F8
	|-Dictionary.KeyCollection<KeyValuePair<object, object>, object>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x244230C Offset: 0x244230C VA: 0x244230C
	|-Dictionary.KeyCollection<DateTime, int>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x2442D28 Offset: 0x2442D28 VA: 0x2442D28
	|-Dictionary.KeyCollection<double, object>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x2443740 Offset: 0x2443740 VA: 0x2443740
	|-Dictionary.KeyCollection<Guid, object>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x2444154 Offset: 0x2444154 VA: 0x2444154
	|-Dictionary.KeyCollection<short, byte>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x2444B70 Offset: 0x2444B70 VA: 0x2444B70
	|-Dictionary.KeyCollection<short, DateTime>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x244558C Offset: 0x244558C VA: 0x244558C
	|-Dictionary.KeyCollection<short, double>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x2445FA8 Offset: 0x2445FA8 VA: 0x2445FA8
	|-Dictionary.KeyCollection<short, short>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x24469C4 Offset: 0x24469C4 VA: 0x24469C4
	|-Dictionary.KeyCollection<short, object>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x24473E0 Offset: 0x24473E0 VA: 0x24473E0
	|-Dictionary.KeyCollection<short, float>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x2447DFC Offset: 0x2447DFC VA: 0x2447DFC
	|-Dictionary.KeyCollection<int, bool>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x2448818 Offset: 0x2448818 VA: 0x2448818
	|-Dictionary.KeyCollection<int, byte>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x2449234 Offset: 0x2449234 VA: 0x2449234
	|-Dictionary.KeyCollection<int, char>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x2449C50 Offset: 0x2449C50 VA: 0x2449C50
	|-Dictionary.KeyCollection<int, KeyValuePair<object, float>>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x244A66C Offset: 0x244A66C VA: 0x244A66C
	|-Dictionary.KeyCollection<int, DateTime>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x244B088 Offset: 0x244B088 VA: 0x244B088
	|-Dictionary.KeyCollection<int, double>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x244BAA4 Offset: 0x244BAA4 VA: 0x244BAA4
	|-Dictionary.KeyCollection<int, short>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x244C4C0 Offset: 0x244C4C0 VA: 0x244C4C0
	|-Dictionary.KeyCollection<int, int>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x244CEDC Offset: 0x244CEDC VA: 0x244CEDC
	|-Dictionary.KeyCollection<int, Int32Enum>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x244D8F8 Offset: 0x244D8F8 VA: 0x244D8F8
	|-Dictionary.KeyCollection<int, long>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x244E314 Offset: 0x244E314 VA: 0x244E314
	|-Dictionary.KeyCollection<int, IntPtr>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x244ED30 Offset: 0x244ED30 VA: 0x244ED30
	|-Dictionary.KeyCollection<int, object>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x244F74C Offset: 0x244F74C VA: 0x244F74C
	|-Dictionary.KeyCollection<int, float>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x2450168 Offset: 0x2450168 VA: 0x2450168
	|-Dictionary.KeyCollection<int, Vector3>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x2450B84 Offset: 0x2450B84 VA: 0x2450B84
	|-Dictionary.KeyCollection<Int32Enum, bool>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x224A61C Offset: 0x224A61C VA: 0x224A61C
	|-Dictionary.KeyCollection<Int32Enum, double>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x224B038 Offset: 0x224B038 VA: 0x224B038
	|-Dictionary.KeyCollection<Int32Enum, int>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x224BA54 Offset: 0x224BA54 VA: 0x224BA54
	|-Dictionary.KeyCollection<Int32Enum, Int32Enum>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x224C470 Offset: 0x224C470 VA: 0x224C470
	|-Dictionary.KeyCollection<Int32Enum, object>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x224CE8C Offset: 0x224CE8C VA: 0x224CE8C
	|-Dictionary.KeyCollection<Int32Enum, float>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x224D8A8 Offset: 0x224D8A8 VA: 0x224D8A8
	|-Dictionary.KeyCollection<long, object>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x224E2C4 Offset: 0x224E2C4 VA: 0x224E2C4
	|-Dictionary.KeyCollection<IntPtr, object>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x224ECE0 Offset: 0x224ECE0 VA: 0x224ECE0
	|-Dictionary.KeyCollection<object, ES2Header>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x224F6C0 Offset: 0x224F6C0 VA: 0x224F6C0
	|-Dictionary.KeyCollection<object, ES2Tag>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x22500A0 Offset: 0x22500A0 VA: 0x22500A0
	|-Dictionary.KeyCollection<object, XPathNodeRef>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x2250A80 Offset: 0x2250A80 VA: 0x2250A80
	|-Dictionary.KeyCollection<object, SQLiteConnection.IndexInfo>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x2251460 Offset: 0x2251460 VA: 0x2251460
	|-Dictionary.KeyCollection<object, bool>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x2251E40 Offset: 0x2251E40 VA: 0x2251E40
	|-Dictionary.KeyCollection<object, byte>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x2252820 Offset: 0x2252820 VA: 0x2252820
	|-Dictionary.KeyCollection<object, Decimal>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x2253200 Offset: 0x2253200 VA: 0x2253200
	|-Dictionary.KeyCollection<object, double>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x2253BE0 Offset: 0x2253BE0 VA: 0x2253BE0
	|-Dictionary.KeyCollection<object, short>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x22545C0 Offset: 0x22545C0 VA: 0x22545C0
	|-Dictionary.KeyCollection<object, int>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x2254FA0 Offset: 0x2254FA0 VA: 0x2254FA0
	|-Dictionary.KeyCollection<object, Int32Enum>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x2255980 Offset: 0x2255980 VA: 0x2255980
	|-Dictionary.KeyCollection<object, object>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x2256360 Offset: 0x2256360 VA: 0x2256360
	|-Dictionary.KeyCollection<object, ResourceLocator>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x2256D40 Offset: 0x2256D40 VA: 0x2256D40
	|-Dictionary.KeyCollection<object, float>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x2257720 Offset: 0x2257720 VA: 0x2257720
	|-Dictionary.KeyCollection<object, uint>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x2258100 Offset: 0x2258100 VA: 0x2258100
	|-Dictionary.KeyCollection<object, UInt32Enum>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x2258AE0 Offset: 0x2258AE0 VA: 0x2258AE0
	|-Dictionary.KeyCollection<object, Playable>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x22594BC Offset: 0x22594BC VA: 0x22594BC
	|-Dictionary.KeyCollection<HandleRef, object>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x2259ED0 Offset: 0x2259ED0 VA: 0x2259ED0
	|-Dictionary.KeyCollection<float, int>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x225A8EC Offset: 0x225A8EC VA: 0x225A8EC
	|-Dictionary.KeyCollection<uint, int>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x225B308 Offset: 0x225B308 VA: 0x225B308
	|-Dictionary.KeyCollection<uint, object>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x225BD20 Offset: 0x225BD20 VA: 0x225BD20
	|-Dictionary.KeyCollection<ValueTuple<object, int>, object>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x225C734 Offset: 0x225C734 VA: 0x225C734
	|-Dictionary.KeyCollection<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x225D150 Offset: 0x225D150 VA: 0x225D150
	|-Dictionary.KeyCollection<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x225DB78 Offset: 0x225DB78 VA: 0x225DB78
	|-Dictionary.KeyCollection<Vector3, HalfEdgeMesh.Vertex>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x225E5A0 Offset: 0x225E5A0 VA: 0x225E5A0
	|-Dictionary.KeyCollection<Vector3, Vector3>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 12
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x17EB560 Offset: 0x17EB560 VA: 0x17EB560
	|-Dictionary.KeyCollection<ChartSparseDataSource.KeyElement, double>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x17EBF28 Offset: 0x17EBF28 VA: 0x17EBF28
	|-Dictionary.KeyCollection<ChartItemIndex, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x17EC908 Offset: 0x17EC908 VA: 0x17EC908
	|-Dictionary.KeyCollection<DoubleVector3, KeyValuePair<object, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x243B480 Offset: 0x243B480 VA: 0x243B480
	|-Dictionary.KeyCollection<CompStatsInfo, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x243BE94 Offset: 0x243BE94 VA: 0x243BE94
	|-Dictionary.KeyCollection<XPathNodeRef, XPathNodeRef>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x243C8A4 Offset: 0x243C8A4 VA: 0x243C8A4
	|-Dictionary.KeyCollection<BSYMMGR.TypeArrayKey, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x243D2B4 Offset: 0x243D2B4 VA: 0x243D2B4
	|-Dictionary.KeyCollection<KeyPair<object, object>, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x243DCCC Offset: 0x243DCCC VA: 0x243DCCC
	|-Dictionary.KeyCollection<byte, CupWeekNumInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x243E6E8 Offset: 0x243E6E8 VA: 0x243E6E8
	|-Dictionary.KeyCollection<byte, bool>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x243F104 Offset: 0x243F104 VA: 0x243F104
	|-Dictionary.KeyCollection<byte, byte>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x243FB20 Offset: 0x243FB20 VA: 0x243FB20
	|-Dictionary.KeyCollection<byte, int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x244053C Offset: 0x244053C VA: 0x244053C
	|-Dictionary.KeyCollection<byte, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2440F58 Offset: 0x2440F58 VA: 0x2440F58
	|-Dictionary.KeyCollection<byte, float>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x244196C Offset: 0x244196C VA: 0x244196C
	|-Dictionary.KeyCollection<KeyValuePair<object, object>, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2442384 Offset: 0x2442384 VA: 0x2442384
	|-Dictionary.KeyCollection<DateTime, int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2442DA0 Offset: 0x2442DA0 VA: 0x2442DA0
	|-Dictionary.KeyCollection<double, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x24437B4 Offset: 0x24437B4 VA: 0x24437B4
	|-Dictionary.KeyCollection<Guid, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x24441CC Offset: 0x24441CC VA: 0x24441CC
	|-Dictionary.KeyCollection<short, byte>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2444BE8 Offset: 0x2444BE8 VA: 0x2444BE8
	|-Dictionary.KeyCollection<short, DateTime>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2445604 Offset: 0x2445604 VA: 0x2445604
	|-Dictionary.KeyCollection<short, double>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2446020 Offset: 0x2446020 VA: 0x2446020
	|-Dictionary.KeyCollection<short, short>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2446A3C Offset: 0x2446A3C VA: 0x2446A3C
	|-Dictionary.KeyCollection<short, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2447458 Offset: 0x2447458 VA: 0x2447458
	|-Dictionary.KeyCollection<short, float>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2447E74 Offset: 0x2447E74 VA: 0x2447E74
	|-Dictionary.KeyCollection<int, bool>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2448890 Offset: 0x2448890 VA: 0x2448890
	|-Dictionary.KeyCollection<int, byte>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x24492AC Offset: 0x24492AC VA: 0x24492AC
	|-Dictionary.KeyCollection<int, char>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2449CC8 Offset: 0x2449CC8 VA: 0x2449CC8
	|-Dictionary.KeyCollection<int, KeyValuePair<object, float>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x244A6E4 Offset: 0x244A6E4 VA: 0x244A6E4
	|-Dictionary.KeyCollection<int, DateTime>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x244B100 Offset: 0x244B100 VA: 0x244B100
	|-Dictionary.KeyCollection<int, double>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x244BB1C Offset: 0x244BB1C VA: 0x244BB1C
	|-Dictionary.KeyCollection<int, short>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x244C538 Offset: 0x244C538 VA: 0x244C538
	|-Dictionary.KeyCollection<int, int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x244CF54 Offset: 0x244CF54 VA: 0x244CF54
	|-Dictionary.KeyCollection<int, Int32Enum>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x244D970 Offset: 0x244D970 VA: 0x244D970
	|-Dictionary.KeyCollection<int, long>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x244E38C Offset: 0x244E38C VA: 0x244E38C
	|-Dictionary.KeyCollection<int, IntPtr>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x244EDA8 Offset: 0x244EDA8 VA: 0x244EDA8
	|-Dictionary.KeyCollection<int, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x244F7C4 Offset: 0x244F7C4 VA: 0x244F7C4
	|-Dictionary.KeyCollection<int, float>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x24501E0 Offset: 0x24501E0 VA: 0x24501E0
	|-Dictionary.KeyCollection<int, Vector3>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2450BFC Offset: 0x2450BFC VA: 0x2450BFC
	|-Dictionary.KeyCollection<Int32Enum, bool>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x224A694 Offset: 0x224A694 VA: 0x224A694
	|-Dictionary.KeyCollection<Int32Enum, double>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x224B0B0 Offset: 0x224B0B0 VA: 0x224B0B0
	|-Dictionary.KeyCollection<Int32Enum, int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x224BACC Offset: 0x224BACC VA: 0x224BACC
	|-Dictionary.KeyCollection<Int32Enum, Int32Enum>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x224C4E8 Offset: 0x224C4E8 VA: 0x224C4E8
	|-Dictionary.KeyCollection<Int32Enum, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x224CF04 Offset: 0x224CF04 VA: 0x224CF04
	|-Dictionary.KeyCollection<Int32Enum, float>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x224D920 Offset: 0x224D920 VA: 0x224D920
	|-Dictionary.KeyCollection<long, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x224E33C Offset: 0x224E33C VA: 0x224E33C
	|-Dictionary.KeyCollection<IntPtr, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x224ED58 Offset: 0x224ED58 VA: 0x224ED58
	|-Dictionary.KeyCollection<object, ES2Header>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x224F738 Offset: 0x224F738 VA: 0x224F738
	|-Dictionary.KeyCollection<object, ES2Tag>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2250118 Offset: 0x2250118 VA: 0x2250118
	|-Dictionary.KeyCollection<object, XPathNodeRef>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2250AF8 Offset: 0x2250AF8 VA: 0x2250AF8
	|-Dictionary.KeyCollection<object, SQLiteConnection.IndexInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x22514D8 Offset: 0x22514D8 VA: 0x22514D8
	|-Dictionary.KeyCollection<object, bool>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2251EB8 Offset: 0x2251EB8 VA: 0x2251EB8
	|-Dictionary.KeyCollection<object, byte>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2252898 Offset: 0x2252898 VA: 0x2252898
	|-Dictionary.KeyCollection<object, Decimal>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2253278 Offset: 0x2253278 VA: 0x2253278
	|-Dictionary.KeyCollection<object, double>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2253C58 Offset: 0x2253C58 VA: 0x2253C58
	|-Dictionary.KeyCollection<object, short>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2254638 Offset: 0x2254638 VA: 0x2254638
	|-Dictionary.KeyCollection<object, int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2255018 Offset: 0x2255018 VA: 0x2255018
	|-Dictionary.KeyCollection<object, Int32Enum>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x22559F8 Offset: 0x22559F8 VA: 0x22559F8
	|-Dictionary.KeyCollection<object, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x22563D8 Offset: 0x22563D8 VA: 0x22563D8
	|-Dictionary.KeyCollection<object, ResourceLocator>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2256DB8 Offset: 0x2256DB8 VA: 0x2256DB8
	|-Dictionary.KeyCollection<object, float>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2257798 Offset: 0x2257798 VA: 0x2257798
	|-Dictionary.KeyCollection<object, uint>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2258178 Offset: 0x2258178 VA: 0x2258178
	|-Dictionary.KeyCollection<object, UInt32Enum>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2258B58 Offset: 0x2258B58 VA: 0x2258B58
	|-Dictionary.KeyCollection<object, Playable>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2259530 Offset: 0x2259530 VA: 0x2259530
	|-Dictionary.KeyCollection<HandleRef, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2259F48 Offset: 0x2259F48 VA: 0x2259F48
	|-Dictionary.KeyCollection<float, int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x225A964 Offset: 0x225A964 VA: 0x225A964
	|-Dictionary.KeyCollection<uint, int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x225B380 Offset: 0x225B380 VA: 0x225B380
	|-Dictionary.KeyCollection<uint, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x225BD94 Offset: 0x225BD94 VA: 0x225BD94
	|-Dictionary.KeyCollection<ValueTuple<object, int>, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x225C7AC Offset: 0x225C7AC VA: 0x225C7AC
	|-Dictionary.KeyCollection<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x225D1C8 Offset: 0x225D1C8 VA: 0x225D1C8
	|-Dictionary.KeyCollection<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x225DBEC Offset: 0x225DBEC VA: 0x225DBEC
	|-Dictionary.KeyCollection<Vector3, HalfEdgeMesh.Vertex>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x225E614 Offset: 0x225E614 VA: 0x225E614
	|-Dictionary.KeyCollection<Vector3, Vector3>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 13
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x17EB5C4 Offset: 0x17EB5C4 VA: 0x17EB5C4
	|-Dictionary.KeyCollection<ChartSparseDataSource.KeyElement, double>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x17EBF8C Offset: 0x17EBF8C VA: 0x17EBF8C
	|-Dictionary.KeyCollection<ChartItemIndex, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x17EC970 Offset: 0x17EC970 VA: 0x17EC970
	|-Dictionary.KeyCollection<DoubleVector3, KeyValuePair<object, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x243B4F8 Offset: 0x243B4F8 VA: 0x243B4F8
	|-Dictionary.KeyCollection<CompStatsInfo, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x243BF08 Offset: 0x243BF08 VA: 0x243BF08
	|-Dictionary.KeyCollection<XPathNodeRef, XPathNodeRef>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x243C918 Offset: 0x243C918 VA: 0x243C918
	|-Dictionary.KeyCollection<BSYMMGR.TypeArrayKey, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x243D328 Offset: 0x243D328 VA: 0x243D328
	|-Dictionary.KeyCollection<KeyPair<object, object>, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x243DD44 Offset: 0x243DD44 VA: 0x243DD44
	|-Dictionary.KeyCollection<byte, CupWeekNumInfo>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x243E760 Offset: 0x243E760 VA: 0x243E760
	|-Dictionary.KeyCollection<byte, bool>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x243F17C Offset: 0x243F17C VA: 0x243F17C
	|-Dictionary.KeyCollection<byte, byte>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x243FB98 Offset: 0x243FB98 VA: 0x243FB98
	|-Dictionary.KeyCollection<byte, int>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x24405B4 Offset: 0x24405B4 VA: 0x24405B4
	|-Dictionary.KeyCollection<byte, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2440FD0 Offset: 0x2440FD0 VA: 0x2440FD0
	|-Dictionary.KeyCollection<byte, float>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x24419E0 Offset: 0x24419E0 VA: 0x24419E0
	|-Dictionary.KeyCollection<KeyValuePair<object, object>, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x24423FC Offset: 0x24423FC VA: 0x24423FC
	|-Dictionary.KeyCollection<DateTime, int>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2442E18 Offset: 0x2442E18 VA: 0x2442E18
	|-Dictionary.KeyCollection<double, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2443828 Offset: 0x2443828 VA: 0x2443828
	|-Dictionary.KeyCollection<Guid, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2444244 Offset: 0x2444244 VA: 0x2444244
	|-Dictionary.KeyCollection<short, byte>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2444C60 Offset: 0x2444C60 VA: 0x2444C60
	|-Dictionary.KeyCollection<short, DateTime>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x244567C Offset: 0x244567C VA: 0x244567C
	|-Dictionary.KeyCollection<short, double>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2446098 Offset: 0x2446098 VA: 0x2446098
	|-Dictionary.KeyCollection<short, short>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2446AB4 Offset: 0x2446AB4 VA: 0x2446AB4
	|-Dictionary.KeyCollection<short, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x24474D0 Offset: 0x24474D0 VA: 0x24474D0
	|-Dictionary.KeyCollection<short, float>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2447EEC Offset: 0x2447EEC VA: 0x2447EEC
	|-Dictionary.KeyCollection<int, bool>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2448908 Offset: 0x2448908 VA: 0x2448908
	|-Dictionary.KeyCollection<int, byte>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2449324 Offset: 0x2449324 VA: 0x2449324
	|-Dictionary.KeyCollection<int, char>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2449D40 Offset: 0x2449D40 VA: 0x2449D40
	|-Dictionary.KeyCollection<int, KeyValuePair<object, float>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x244A75C Offset: 0x244A75C VA: 0x244A75C
	|-Dictionary.KeyCollection<int, DateTime>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x244B178 Offset: 0x244B178 VA: 0x244B178
	|-Dictionary.KeyCollection<int, double>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x244BB94 Offset: 0x244BB94 VA: 0x244BB94
	|-Dictionary.KeyCollection<int, short>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x244C5B0 Offset: 0x244C5B0 VA: 0x244C5B0
	|-Dictionary.KeyCollection<int, int>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x244CFCC Offset: 0x244CFCC VA: 0x244CFCC
	|-Dictionary.KeyCollection<int, Int32Enum>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x244D9E8 Offset: 0x244D9E8 VA: 0x244D9E8
	|-Dictionary.KeyCollection<int, long>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x244E404 Offset: 0x244E404 VA: 0x244E404
	|-Dictionary.KeyCollection<int, IntPtr>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x244EE20 Offset: 0x244EE20 VA: 0x244EE20
	|-Dictionary.KeyCollection<int, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x244F83C Offset: 0x244F83C VA: 0x244F83C
	|-Dictionary.KeyCollection<int, float>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2450258 Offset: 0x2450258 VA: 0x2450258
	|-Dictionary.KeyCollection<int, Vector3>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2450C74 Offset: 0x2450C74 VA: 0x2450C74
	|-Dictionary.KeyCollection<Int32Enum, bool>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x224A70C Offset: 0x224A70C VA: 0x224A70C
	|-Dictionary.KeyCollection<Int32Enum, double>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x224B128 Offset: 0x224B128 VA: 0x224B128
	|-Dictionary.KeyCollection<Int32Enum, int>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x224BB44 Offset: 0x224BB44 VA: 0x224BB44
	|-Dictionary.KeyCollection<Int32Enum, Int32Enum>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x224C560 Offset: 0x224C560 VA: 0x224C560
	|-Dictionary.KeyCollection<Int32Enum, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x224CF7C Offset: 0x224CF7C VA: 0x224CF7C
	|-Dictionary.KeyCollection<Int32Enum, float>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x224D998 Offset: 0x224D998 VA: 0x224D998
	|-Dictionary.KeyCollection<long, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x224E3B4 Offset: 0x224E3B4 VA: 0x224E3B4
	|-Dictionary.KeyCollection<IntPtr, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x224EDD0 Offset: 0x224EDD0 VA: 0x224EDD0
	|-Dictionary.KeyCollection<object, ES2Header>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x224F7B0 Offset: 0x224F7B0 VA: 0x224F7B0
	|-Dictionary.KeyCollection<object, ES2Tag>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2250190 Offset: 0x2250190 VA: 0x2250190
	|-Dictionary.KeyCollection<object, XPathNodeRef>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2250B70 Offset: 0x2250B70 VA: 0x2250B70
	|-Dictionary.KeyCollection<object, SQLiteConnection.IndexInfo>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2251550 Offset: 0x2251550 VA: 0x2251550
	|-Dictionary.KeyCollection<object, bool>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2251F30 Offset: 0x2251F30 VA: 0x2251F30
	|-Dictionary.KeyCollection<object, byte>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2252910 Offset: 0x2252910 VA: 0x2252910
	|-Dictionary.KeyCollection<object, Decimal>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x22532F0 Offset: 0x22532F0 VA: 0x22532F0
	|-Dictionary.KeyCollection<object, double>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2253CD0 Offset: 0x2253CD0 VA: 0x2253CD0
	|-Dictionary.KeyCollection<object, short>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x22546B0 Offset: 0x22546B0 VA: 0x22546B0
	|-Dictionary.KeyCollection<object, int>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2255090 Offset: 0x2255090 VA: 0x2255090
	|-Dictionary.KeyCollection<object, Int32Enum>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2255A70 Offset: 0x2255A70 VA: 0x2255A70
	|-Dictionary.KeyCollection<object, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2256450 Offset: 0x2256450 VA: 0x2256450
	|-Dictionary.KeyCollection<object, ResourceLocator>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2256E30 Offset: 0x2256E30 VA: 0x2256E30
	|-Dictionary.KeyCollection<object, float>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2257810 Offset: 0x2257810 VA: 0x2257810
	|-Dictionary.KeyCollection<object, uint>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x22581F0 Offset: 0x22581F0 VA: 0x22581F0
	|-Dictionary.KeyCollection<object, UInt32Enum>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2258BD0 Offset: 0x2258BD0 VA: 0x2258BD0
	|-Dictionary.KeyCollection<object, Playable>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x22595A4 Offset: 0x22595A4 VA: 0x22595A4
	|-Dictionary.KeyCollection<HandleRef, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2259FC0 Offset: 0x2259FC0 VA: 0x2259FC0
	|-Dictionary.KeyCollection<float, int>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x225A9DC Offset: 0x225A9DC VA: 0x225A9DC
	|-Dictionary.KeyCollection<uint, int>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x225B3F8 Offset: 0x225B3F8 VA: 0x225B3F8
	|-Dictionary.KeyCollection<uint, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x225BE08 Offset: 0x225BE08 VA: 0x225BE08
	|-Dictionary.KeyCollection<ValueTuple<object, int>, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x225C824 Offset: 0x225C824 VA: 0x225C824
	|-Dictionary.KeyCollection<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x225D240 Offset: 0x225D240 VA: 0x225D240
	|-Dictionary.KeyCollection<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x225DC60 Offset: 0x225DC60 VA: 0x225DC60
	|-Dictionary.KeyCollection<Vector3, HalfEdgeMesh.Vertex>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x225E688 Offset: 0x225E688 VA: 0x225E688
	|-Dictionary.KeyCollection<Vector3, Vector3>.System.Collections.ICollection.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 15
	private object System.Collections.ICollection.get_SyncRoot() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x17EB9C4 Offset: 0x17EB9C4 VA: 0x17EB9C4
	|-Dictionary.KeyCollection<ChartSparseDataSource.KeyElement, double>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x17EC38C Offset: 0x17EC38C VA: 0x17EC38C
	|-Dictionary.KeyCollection<ChartItemIndex, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x17ECD78 Offset: 0x17ECD78 VA: 0x17ECD78
	|-Dictionary.KeyCollection<DoubleVector3, KeyValuePair<object, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x243B8F8 Offset: 0x243B8F8 VA: 0x243B8F8
	|-Dictionary.KeyCollection<CompStatsInfo, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x243C308 Offset: 0x243C308 VA: 0x243C308
	|-Dictionary.KeyCollection<XPathNodeRef, XPathNodeRef>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x243CD18 Offset: 0x243CD18 VA: 0x243CD18
	|-Dictionary.KeyCollection<BSYMMGR.TypeArrayKey, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x243D728 Offset: 0x243D728 VA: 0x243D728
	|-Dictionary.KeyCollection<KeyPair<object, object>, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x243E144 Offset: 0x243E144 VA: 0x243E144
	|-Dictionary.KeyCollection<byte, CupWeekNumInfo>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x243EB60 Offset: 0x243EB60 VA: 0x243EB60
	|-Dictionary.KeyCollection<byte, bool>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x243F57C Offset: 0x243F57C VA: 0x243F57C
	|-Dictionary.KeyCollection<byte, byte>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x243FF98 Offset: 0x243FF98 VA: 0x243FF98
	|-Dictionary.KeyCollection<byte, int>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x24409B4 Offset: 0x24409B4 VA: 0x24409B4
	|-Dictionary.KeyCollection<byte, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x24413D0 Offset: 0x24413D0 VA: 0x24413D0
	|-Dictionary.KeyCollection<byte, float>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2441DE0 Offset: 0x2441DE0 VA: 0x2441DE0
	|-Dictionary.KeyCollection<KeyValuePair<object, object>, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x24427FC Offset: 0x24427FC VA: 0x24427FC
	|-Dictionary.KeyCollection<DateTime, int>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2443218 Offset: 0x2443218 VA: 0x2443218
	|-Dictionary.KeyCollection<double, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2443C28 Offset: 0x2443C28 VA: 0x2443C28
	|-Dictionary.KeyCollection<Guid, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2444644 Offset: 0x2444644 VA: 0x2444644
	|-Dictionary.KeyCollection<short, byte>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2445060 Offset: 0x2445060 VA: 0x2445060
	|-Dictionary.KeyCollection<short, DateTime>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2445A7C Offset: 0x2445A7C VA: 0x2445A7C
	|-Dictionary.KeyCollection<short, double>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2446498 Offset: 0x2446498 VA: 0x2446498
	|-Dictionary.KeyCollection<short, short>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2446EB4 Offset: 0x2446EB4 VA: 0x2446EB4
	|-Dictionary.KeyCollection<short, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x24478D0 Offset: 0x24478D0 VA: 0x24478D0
	|-Dictionary.KeyCollection<short, float>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x24482EC Offset: 0x24482EC VA: 0x24482EC
	|-Dictionary.KeyCollection<int, bool>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2448D08 Offset: 0x2448D08 VA: 0x2448D08
	|-Dictionary.KeyCollection<int, byte>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2449724 Offset: 0x2449724 VA: 0x2449724
	|-Dictionary.KeyCollection<int, char>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x244A140 Offset: 0x244A140 VA: 0x244A140
	|-Dictionary.KeyCollection<int, KeyValuePair<object, float>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x244AB5C Offset: 0x244AB5C VA: 0x244AB5C
	|-Dictionary.KeyCollection<int, DateTime>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x244B578 Offset: 0x244B578 VA: 0x244B578
	|-Dictionary.KeyCollection<int, double>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x244BF94 Offset: 0x244BF94 VA: 0x244BF94
	|-Dictionary.KeyCollection<int, short>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x244C9B0 Offset: 0x244C9B0 VA: 0x244C9B0
	|-Dictionary.KeyCollection<int, int>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x244D3CC Offset: 0x244D3CC VA: 0x244D3CC
	|-Dictionary.KeyCollection<int, Int32Enum>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x244DDE8 Offset: 0x244DDE8 VA: 0x244DDE8
	|-Dictionary.KeyCollection<int, long>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x244E804 Offset: 0x244E804 VA: 0x244E804
	|-Dictionary.KeyCollection<int, IntPtr>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x244F220 Offset: 0x244F220 VA: 0x244F220
	|-Dictionary.KeyCollection<int, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x244FC3C Offset: 0x244FC3C VA: 0x244FC3C
	|-Dictionary.KeyCollection<int, float>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2450658 Offset: 0x2450658 VA: 0x2450658
	|-Dictionary.KeyCollection<int, Vector3>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2451074 Offset: 0x2451074 VA: 0x2451074
	|-Dictionary.KeyCollection<Int32Enum, bool>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x224AB0C Offset: 0x224AB0C VA: 0x224AB0C
	|-Dictionary.KeyCollection<Int32Enum, double>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x224B528 Offset: 0x224B528 VA: 0x224B528
	|-Dictionary.KeyCollection<Int32Enum, int>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x224BF44 Offset: 0x224BF44 VA: 0x224BF44
	|-Dictionary.KeyCollection<Int32Enum, Int32Enum>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x224C960 Offset: 0x224C960 VA: 0x224C960
	|-Dictionary.KeyCollection<Int32Enum, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x224D37C Offset: 0x224D37C VA: 0x224D37C
	|-Dictionary.KeyCollection<Int32Enum, float>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x224DD98 Offset: 0x224DD98 VA: 0x224DD98
	|-Dictionary.KeyCollection<long, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x224E7B4 Offset: 0x224E7B4 VA: 0x224E7B4
	|-Dictionary.KeyCollection<IntPtr, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x224F194 Offset: 0x224F194 VA: 0x224F194
	|-Dictionary.KeyCollection<object, ES2Header>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x224FB74 Offset: 0x224FB74 VA: 0x224FB74
	|-Dictionary.KeyCollection<object, ES2Tag>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2250554 Offset: 0x2250554 VA: 0x2250554
	|-Dictionary.KeyCollection<object, XPathNodeRef>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2250F34 Offset: 0x2250F34 VA: 0x2250F34
	|-Dictionary.KeyCollection<object, SQLiteConnection.IndexInfo>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2251914 Offset: 0x2251914 VA: 0x2251914
	|-Dictionary.KeyCollection<object, bool>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x22522F4 Offset: 0x22522F4 VA: 0x22522F4
	|-Dictionary.KeyCollection<object, byte>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2252CD4 Offset: 0x2252CD4 VA: 0x2252CD4
	|-Dictionary.KeyCollection<object, Decimal>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x22536B4 Offset: 0x22536B4 VA: 0x22536B4
	|-Dictionary.KeyCollection<object, double>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2254094 Offset: 0x2254094 VA: 0x2254094
	|-Dictionary.KeyCollection<object, short>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2254A74 Offset: 0x2254A74 VA: 0x2254A74
	|-Dictionary.KeyCollection<object, int>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2255454 Offset: 0x2255454 VA: 0x2255454
	|-Dictionary.KeyCollection<object, Int32Enum>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2255E34 Offset: 0x2255E34 VA: 0x2255E34
	|-Dictionary.KeyCollection<object, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2256814 Offset: 0x2256814 VA: 0x2256814
	|-Dictionary.KeyCollection<object, ResourceLocator>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x22571F4 Offset: 0x22571F4 VA: 0x22571F4
	|-Dictionary.KeyCollection<object, float>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2257BD4 Offset: 0x2257BD4 VA: 0x2257BD4
	|-Dictionary.KeyCollection<object, uint>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x22585B4 Offset: 0x22585B4 VA: 0x22585B4
	|-Dictionary.KeyCollection<object, UInt32Enum>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2258F94 Offset: 0x2258F94 VA: 0x2258F94
	|-Dictionary.KeyCollection<object, Playable>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x22599A4 Offset: 0x22599A4 VA: 0x22599A4
	|-Dictionary.KeyCollection<HandleRef, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x225A3C0 Offset: 0x225A3C0 VA: 0x225A3C0
	|-Dictionary.KeyCollection<float, int>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x225ADDC Offset: 0x225ADDC VA: 0x225ADDC
	|-Dictionary.KeyCollection<uint, int>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x225B7F8 Offset: 0x225B7F8 VA: 0x225B7F8
	|-Dictionary.KeyCollection<uint, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x225C208 Offset: 0x225C208 VA: 0x225C208
	|-Dictionary.KeyCollection<ValueTuple<object, int>, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x225CC24 Offset: 0x225CC24 VA: 0x225CC24
	|-Dictionary.KeyCollection<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x225D640 Offset: 0x225D640 VA: 0x225D640
	|-Dictionary.KeyCollection<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x225E068 Offset: 0x225E068 VA: 0x225E068
	|-Dictionary.KeyCollection<Vector3, HalfEdgeMesh.Vertex>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x225EA90 Offset: 0x225EA90 VA: 0x225EA90
	|-Dictionary.KeyCollection<Vector3, Vector3>.System.Collections.ICollection.get_SyncRoot
	*/
}

// Namespace: 
[Serializable]
