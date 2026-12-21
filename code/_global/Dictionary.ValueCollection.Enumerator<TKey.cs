// namespace: (global)
// kind: struct
// source: dump.cs lines 136987-138391

public struct Dictionary.ValueCollection.Enumerator<TKey, TValue> : IEnumerator<TValue>, IDisposable, IEnumerator // TypeDefIndex: 1489
{
	// Fields
	private Dictionary<TKey, TValue> dictionary; // 0x0
	private int index; // 0x0
	private int version; // 0x0
	private TValue currentValue; // 0x0

	// Properties
	public TValue Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(Dictionary<TKey, TValue> dictionary) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF52E4C Offset: 0xF52E4C VA: 0xF52E4C
	|-Dictionary.ValueCollection.Enumerator<ChartSparseDataSource.KeyElement, double>..ctor
	|
	|-RVA: 0xF52E94 Offset: 0xF52E94 VA: 0xF52E94
	|-Dictionary.ValueCollection.Enumerator<ChartItemIndex, object>..ctor
	|
	|-RVA: 0xF52EDC Offset: 0xF52EDC VA: 0xF52EDC
	|-Dictionary.ValueCollection.Enumerator<DoubleVector3, KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0xF52F28 Offset: 0xF52F28 VA: 0xF52F28
	|-Dictionary.ValueCollection.Enumerator<CompStatsInfo, object>..ctor
	|
	|-RVA: 0xF52F70 Offset: 0xF52F70 VA: 0xF52F70
	|-Dictionary.ValueCollection.Enumerator<XPathNodeRef, XPathNodeRef>..ctor
	|
	|-RVA: 0xF34118 Offset: 0xF34118 VA: 0xF34118
	|-Dictionary.ValueCollection.Enumerator<BSYMMGR.TypeArrayKey, object>..ctor
	|
	|-RVA: 0xF34160 Offset: 0xF34160 VA: 0xF34160
	|-Dictionary.ValueCollection.Enumerator<KeyPair<object, object>, object>..ctor
	|
	|-RVA: 0xF341A8 Offset: 0xF341A8 VA: 0xF341A8
	|-Dictionary.ValueCollection.Enumerator<byte, CupWeekNumInfo>..ctor
	|
	|-RVA: 0xF341F4 Offset: 0xF341F4 VA: 0xF341F4
	|-Dictionary.ValueCollection.Enumerator<byte, bool>..ctor
	|
	|-RVA: 0xF3423C Offset: 0xF3423C VA: 0xF3423C
	|-Dictionary.ValueCollection.Enumerator<byte, byte>..ctor
	|
	|-RVA: 0xF34284 Offset: 0xF34284 VA: 0xF34284
	|-Dictionary.ValueCollection.Enumerator<byte, int>..ctor
	|
	|-RVA: 0xF342CC Offset: 0xF342CC VA: 0xF342CC
	|-Dictionary.ValueCollection.Enumerator<byte, object>..ctor
	|
	|-RVA: 0xF34314 Offset: 0xF34314 VA: 0xF34314
	|-Dictionary.ValueCollection.Enumerator<byte, float>..ctor
	|
	|-RVA: 0xF3435C Offset: 0xF3435C VA: 0xF3435C
	|-Dictionary.ValueCollection.Enumerator<KeyValuePair<object, object>, object>..ctor
	|
	|-RVA: 0xF343A4 Offset: 0xF343A4 VA: 0xF343A4
	|-Dictionary.ValueCollection.Enumerator<DateTime, int>..ctor
	|
	|-RVA: 0xF343EC Offset: 0xF343EC VA: 0xF343EC
	|-Dictionary.ValueCollection.Enumerator<double, object>..ctor
	|
	|-RVA: 0xF34434 Offset: 0xF34434 VA: 0xF34434
	|-Dictionary.ValueCollection.Enumerator<Guid, object>..ctor
	|
	|-RVA: 0xF3447C Offset: 0xF3447C VA: 0xF3447C
	|-Dictionary.ValueCollection.Enumerator<short, byte>..ctor
	|
	|-RVA: 0xF344C4 Offset: 0xF344C4 VA: 0xF344C4
	|-Dictionary.ValueCollection.Enumerator<short, DateTime>..ctor
	|
	|-RVA: 0xF3450C Offset: 0xF3450C VA: 0xF3450C
	|-Dictionary.ValueCollection.Enumerator<short, double>..ctor
	|
	|-RVA: 0xF34554 Offset: 0xF34554 VA: 0xF34554
	|-Dictionary.ValueCollection.Enumerator<short, short>..ctor
	|
	|-RVA: 0xF3459C Offset: 0xF3459C VA: 0xF3459C
	|-Dictionary.ValueCollection.Enumerator<short, object>..ctor
	|
	|-RVA: 0xF345E4 Offset: 0xF345E4 VA: 0xF345E4
	|-Dictionary.ValueCollection.Enumerator<short, float>..ctor
	|
	|-RVA: 0xF3462C Offset: 0xF3462C VA: 0xF3462C
	|-Dictionary.ValueCollection.Enumerator<int, bool>..ctor
	|
	|-RVA: 0xF34674 Offset: 0xF34674 VA: 0xF34674
	|-Dictionary.ValueCollection.Enumerator<int, byte>..ctor
	|
	|-RVA: 0xF346BC Offset: 0xF346BC VA: 0xF346BC
	|-Dictionary.ValueCollection.Enumerator<int, char>..ctor
	|
	|-RVA: 0xF34704 Offset: 0xF34704 VA: 0xF34704
	|-Dictionary.ValueCollection.Enumerator<int, KeyValuePair<object, float>>..ctor
	|
	|-RVA: 0xF34750 Offset: 0xF34750 VA: 0xF34750
	|-Dictionary.ValueCollection.Enumerator<int, DateTime>..ctor
	|
	|-RVA: 0xF34798 Offset: 0xF34798 VA: 0xF34798
	|-Dictionary.ValueCollection.Enumerator<int, double>..ctor
	|
	|-RVA: 0xF347E0 Offset: 0xF347E0 VA: 0xF347E0
	|-Dictionary.ValueCollection.Enumerator<int, short>..ctor
	|
	|-RVA: 0xF34828 Offset: 0xF34828 VA: 0xF34828
	|-Dictionary.ValueCollection.Enumerator<int, int>..ctor
	|
	|-RVA: 0xF34870 Offset: 0xF34870 VA: 0xF34870
	|-Dictionary.ValueCollection.Enumerator<int, Int32Enum>..ctor
	|
	|-RVA: 0xF348B8 Offset: 0xF348B8 VA: 0xF348B8
	|-Dictionary.ValueCollection.Enumerator<int, long>..ctor
	|
	|-RVA: 0xF34900 Offset: 0xF34900 VA: 0xF34900
	|-Dictionary.ValueCollection.Enumerator<int, IntPtr>..ctor
	|
	|-RVA: 0xF34948 Offset: 0xF34948 VA: 0xF34948
	|-Dictionary.ValueCollection.Enumerator<int, object>..ctor
	|
	|-RVA: 0xF34990 Offset: 0xF34990 VA: 0xF34990
	|-Dictionary.ValueCollection.Enumerator<int, float>..ctor
	|
	|-RVA: 0xF349D8 Offset: 0xF349D8 VA: 0xF349D8
	|-Dictionary.ValueCollection.Enumerator<int, Vector3>..ctor
	|
	|-RVA: 0xF34A28 Offset: 0xF34A28 VA: 0xF34A28
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, bool>..ctor
	|
	|-RVA: 0xF34A70 Offset: 0xF34A70 VA: 0xF34A70
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, double>..ctor
	|
	|-RVA: 0xF34AB8 Offset: 0xF34AB8 VA: 0xF34AB8
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, int>..ctor
	|
	|-RVA: 0xF34B00 Offset: 0xF34B00 VA: 0xF34B00
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, Int32Enum>..ctor
	|
	|-RVA: 0xF34B48 Offset: 0xF34B48 VA: 0xF34B48
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, object>..ctor
	|
	|-RVA: 0xF34B90 Offset: 0xF34B90 VA: 0xF34B90
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, float>..ctor
	|
	|-RVA: 0xF34BD8 Offset: 0xF34BD8 VA: 0xF34BD8
	|-Dictionary.ValueCollection.Enumerator<long, object>..ctor
	|
	|-RVA: 0xF34C20 Offset: 0xF34C20 VA: 0xF34C20
	|-Dictionary.ValueCollection.Enumerator<IntPtr, object>..ctor
	|
	|-RVA: 0xF34C68 Offset: 0xF34C68 VA: 0xF34C68
	|-Dictionary.ValueCollection.Enumerator<object, ES2Header>..ctor
	|
	|-RVA: 0xF34CC0 Offset: 0xF34CC0 VA: 0xF34CC0
	|-Dictionary.ValueCollection.Enumerator<object, ES2Tag>..ctor
	|
	|-RVA: 0xF34D1C Offset: 0xF34D1C VA: 0xF34D1C
	|-Dictionary.ValueCollection.Enumerator<object, XPathNodeRef>..ctor
	|
	|-RVA: 0xF34D68 Offset: 0xF34D68 VA: 0xF34D68
	|-Dictionary.ValueCollection.Enumerator<object, SQLiteConnection.IndexInfo>..ctor
	|
	|-RVA: 0xF34DB8 Offset: 0xF34DB8 VA: 0xF34DB8
	|-Dictionary.ValueCollection.Enumerator<object, bool>..ctor
	|
	|-RVA: 0xF34E00 Offset: 0xF34E00 VA: 0xF34E00
	|-Dictionary.ValueCollection.Enumerator<object, byte>..ctor
	|
	|-RVA: 0xF34E48 Offset: 0xF34E48 VA: 0xF34E48
	|-Dictionary.ValueCollection.Enumerator<object, Decimal>..ctor
	|
	|-RVA: 0xF34E94 Offset: 0xF34E94 VA: 0xF34E94
	|-Dictionary.ValueCollection.Enumerator<object, double>..ctor
	|
	|-RVA: 0xF34EDC Offset: 0xF34EDC VA: 0xF34EDC
	|-Dictionary.ValueCollection.Enumerator<object, short>..ctor
	|
	|-RVA: 0xF34F24 Offset: 0xF34F24 VA: 0xF34F24
	|-Dictionary.ValueCollection.Enumerator<object, int>..ctor
	|
	|-RVA: 0xF34F6C Offset: 0xF34F6C VA: 0xF34F6C
	|-Dictionary.ValueCollection.Enumerator<object, Int32Enum>..ctor
	|
	|-RVA: 0xF34FB4 Offset: 0xF34FB4 VA: 0xF34FB4
	|-Dictionary.ValueCollection.Enumerator<object, object>..ctor
	|
	|-RVA: 0xF34FFC Offset: 0xF34FFC VA: 0xF34FFC
	|-Dictionary.ValueCollection.Enumerator<object, ResourceLocator>..ctor
	|
	|-RVA: 0xF35048 Offset: 0xF35048 VA: 0xF35048
	|-Dictionary.ValueCollection.Enumerator<object, float>..ctor
	|
	|-RVA: 0xF35090 Offset: 0xF35090 VA: 0xF35090
	|-Dictionary.ValueCollection.Enumerator<object, uint>..ctor
	|
	|-RVA: 0xF350D8 Offset: 0xF350D8 VA: 0xF350D8
	|-Dictionary.ValueCollection.Enumerator<object, UInt32Enum>..ctor
	|
	|-RVA: 0xF35120 Offset: 0xF35120 VA: 0xF35120
	|-Dictionary.ValueCollection.Enumerator<object, Playable>..ctor
	|
	|-RVA: 0xF3516C Offset: 0xF3516C VA: 0xF3516C
	|-Dictionary.ValueCollection.Enumerator<HandleRef, object>..ctor
	|
	|-RVA: 0xF351B4 Offset: 0xF351B4 VA: 0xF351B4
	|-Dictionary.ValueCollection.Enumerator<float, int>..ctor
	|
	|-RVA: 0xF351FC Offset: 0xF351FC VA: 0xF351FC
	|-Dictionary.ValueCollection.Enumerator<uint, int>..ctor
	|
	|-RVA: 0xF35244 Offset: 0xF35244 VA: 0xF35244
	|-Dictionary.ValueCollection.Enumerator<uint, object>..ctor
	|
	|-RVA: 0xF3528C Offset: 0xF3528C VA: 0xF3528C
	|-Dictionary.ValueCollection.Enumerator<ValueTuple<object, int>, object>..ctor
	|
	|-RVA: 0xF352D4 Offset: 0xF352D4 VA: 0xF352D4
	|-Dictionary.ValueCollection.Enumerator<TerrainUtility.TerrainMap.TileCoord, object>..ctor
	|
	|-RVA: 0xF3531C Offset: 0xF3531C VA: 0xF3531C
	|-Dictionary.ValueCollection.Enumerator<Vector2Int, HalfEdgeMesh.HalfEdge>..ctor
	|
	|-RVA: 0xF35374 Offset: 0xF35374 VA: 0xF35374
	|-Dictionary.ValueCollection.Enumerator<Vector3, HalfEdgeMesh.Vertex>..ctor
	|
	|-RVA: 0xF353CC Offset: 0xF353CC VA: 0xF353CC
	|-Dictionary.ValueCollection.Enumerator<Vector3, Vector3>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF52E70 Offset: 0xF52E70 VA: 0xF52E70
	|-Dictionary.ValueCollection.Enumerator<ChartSparseDataSource.KeyElement, double>.Dispose
	|
	|-RVA: 0xF52EB8 Offset: 0xF52EB8 VA: 0xF52EB8
	|-Dictionary.ValueCollection.Enumerator<ChartItemIndex, BarChart.BarObject>.Dispose
	|-Dictionary.ValueCollection.Enumerator<ChartItemIndex, object>.Dispose
	|
	|-RVA: 0xF52F00 Offset: 0xF52F00 VA: 0xF52F00
	|-Dictionary.ValueCollection.Enumerator<DoubleVector3, KeyValuePair<object, object>>.Dispose
	|
	|-RVA: 0xF52F4C Offset: 0xF52F4C VA: 0xF52F4C
	|-Dictionary.ValueCollection.Enumerator<CompStatsInfo, object>.Dispose
	|
	|-RVA: 0xF34B6C Offset: 0xF34B6C VA: 0xF34B6C
	|-Dictionary.ValueCollection.Enumerator<ConcernType, ConcernsTrigger>.Dispose
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, object>.Dispose
	|
	|-RVA: 0xF52F94 Offset: 0xF52F94 VA: 0xF52F94
	|-Dictionary.ValueCollection.Enumerator<XPathNodeRef, XPathNodeRef>.Dispose
	|
	|-RVA: 0xF3413C Offset: 0xF3413C VA: 0xF3413C
	|-Dictionary.ValueCollection.Enumerator<BSYMMGR.TypeArrayKey, object>.Dispose
	|
	|-RVA: 0xF34184 Offset: 0xF34184 VA: 0xF34184
	|-Dictionary.ValueCollection.Enumerator<KeyPair<object, object>, object>.Dispose
	|
	|-RVA: 0xF341CC Offset: 0xF341CC VA: 0xF341CC
	|-Dictionary.ValueCollection.Enumerator<byte, CupWeekNumInfo>.Dispose
	|
	|-RVA: 0xF34218 Offset: 0xF34218 VA: 0xF34218
	|-Dictionary.ValueCollection.Enumerator<byte, bool>.Dispose
	|
	|-RVA: 0xF34260 Offset: 0xF34260 VA: 0xF34260
	|-Dictionary.ValueCollection.Enumerator<byte, byte>.Dispose
	|
	|-RVA: 0xF342A8 Offset: 0xF342A8 VA: 0xF342A8
	|-Dictionary.ValueCollection.Enumerator<byte, int>.Dispose
	|
	|-RVA: 0xF342F0 Offset: 0xF342F0 VA: 0xF342F0
	|-Dictionary.ValueCollection.Enumerator<byte, object>.Dispose
	|
	|-RVA: 0xF34338 Offset: 0xF34338 VA: 0xF34338
	|-Dictionary.ValueCollection.Enumerator<byte, float>.Dispose
	|
	|-RVA: 0xF34380 Offset: 0xF34380 VA: 0xF34380
	|-Dictionary.ValueCollection.Enumerator<KeyValuePair<object, object>, object>.Dispose
	|
	|-RVA: 0xF343C8 Offset: 0xF343C8 VA: 0xF343C8
	|-Dictionary.ValueCollection.Enumerator<DateTime, int>.Dispose
	|
	|-RVA: 0xF34410 Offset: 0xF34410 VA: 0xF34410
	|-Dictionary.ValueCollection.Enumerator<double, object>.Dispose
	|
	|-RVA: 0xF34458 Offset: 0xF34458 VA: 0xF34458
	|-Dictionary.ValueCollection.Enumerator<Guid, object>.Dispose
	|
	|-RVA: 0xF345C0 Offset: 0xF345C0 VA: 0xF345C0
	|-Dictionary.ValueCollection.Enumerator<short, Club>.Dispose
	|-Dictionary.ValueCollection.Enumerator<short, PlayerSquad>.Dispose
	|-Dictionary.ValueCollection.Enumerator<short, List<TransferWindow>>.Dispose
	|-Dictionary.ValueCollection.Enumerator<short, object>.Dispose
	|
	|-RVA: 0xF344A0 Offset: 0xF344A0 VA: 0xF344A0
	|-Dictionary.ValueCollection.Enumerator<short, byte>.Dispose
	|
	|-RVA: 0xF344E8 Offset: 0xF344E8 VA: 0xF344E8
	|-Dictionary.ValueCollection.Enumerator<short, DateTime>.Dispose
	|
	|-RVA: 0xF34530 Offset: 0xF34530 VA: 0xF34530
	|-Dictionary.ValueCollection.Enumerator<short, double>.Dispose
	|
	|-RVA: 0xF34578 Offset: 0xF34578 VA: 0xF34578
	|-Dictionary.ValueCollection.Enumerator<short, short>.Dispose
	|
	|-RVA: 0xF34608 Offset: 0xF34608 VA: 0xF34608
	|-Dictionary.ValueCollection.Enumerator<short, float>.Dispose
	|
	|-RVA: 0xF3496C Offset: 0xF3496C VA: 0xF3496C
	|-Dictionary.ValueCollection.Enumerator<int, ContinentalComp>.Dispose
	|-Dictionary.ValueCollection.Enumerator<int, CountryData>.Dispose
	|-Dictionary.ValueCollection.Enumerator<int, CupData>.Dispose
	|-Dictionary.ValueCollection.Enumerator<int, LeagueData>.Dispose
	|-Dictionary.ValueCollection.Enumerator<int, ManagerData>.Dispose
	|-Dictionary.ValueCollection.Enumerator<int, PlayerData>.Dispose
	|-Dictionary.ValueCollection.Enumerator<int, object>.Dispose
	|-Dictionary.ValueCollection.Enumerator<int, PointerEventData>.Dispose
	|-Dictionary.ValueCollection.Enumerator<int, cPlayer>.Dispose
	|
	|-RVA: 0xF34650 Offset: 0xF34650 VA: 0xF34650
	|-Dictionary.ValueCollection.Enumerator<int, bool>.Dispose
	|
	|-RVA: 0xF34698 Offset: 0xF34698 VA: 0xF34698
	|-Dictionary.ValueCollection.Enumerator<int, byte>.Dispose
	|
	|-RVA: 0xF346E0 Offset: 0xF346E0 VA: 0xF346E0
	|-Dictionary.ValueCollection.Enumerator<int, char>.Dispose
	|
	|-RVA: 0xF34728 Offset: 0xF34728 VA: 0xF34728
	|-Dictionary.ValueCollection.Enumerator<int, KeyValuePair<object, float>>.Dispose
	|-Dictionary.ValueCollection.Enumerator<int, KeyValuePair<string, float>>.Dispose
	|
	|-RVA: 0xF34774 Offset: 0xF34774 VA: 0xF34774
	|-Dictionary.ValueCollection.Enumerator<int, DateTime>.Dispose
	|
	|-RVA: 0xF347BC Offset: 0xF347BC VA: 0xF347BC
	|-Dictionary.ValueCollection.Enumerator<int, double>.Dispose
	|
	|-RVA: 0xF34804 Offset: 0xF34804 VA: 0xF34804
	|-Dictionary.ValueCollection.Enumerator<int, short>.Dispose
	|
	|-RVA: 0xF3484C Offset: 0xF3484C VA: 0xF3484C
	|-Dictionary.ValueCollection.Enumerator<int, int>.Dispose
	|
	|-RVA: 0xF34894 Offset: 0xF34894 VA: 0xF34894
	|-Dictionary.ValueCollection.Enumerator<int, Int32Enum>.Dispose
	|
	|-RVA: 0xF348DC Offset: 0xF348DC VA: 0xF348DC
	|-Dictionary.ValueCollection.Enumerator<int, long>.Dispose
	|
	|-RVA: 0xF34924 Offset: 0xF34924 VA: 0xF34924
	|-Dictionary.ValueCollection.Enumerator<int, IntPtr>.Dispose
	|
	|-RVA: 0xF349B4 Offset: 0xF349B4 VA: 0xF349B4
	|-Dictionary.ValueCollection.Enumerator<int, float>.Dispose
	|
	|-RVA: 0xF34A00 Offset: 0xF34A00 VA: 0xF34A00
	|-Dictionary.ValueCollection.Enumerator<int, Vector3>.Dispose
	|
	|-RVA: 0xF34A4C Offset: 0xF34A4C VA: 0xF34A4C
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, bool>.Dispose
	|
	|-RVA: 0xF34A94 Offset: 0xF34A94 VA: 0xF34A94
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, double>.Dispose
	|
	|-RVA: 0xF34ADC Offset: 0xF34ADC VA: 0xF34ADC
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, int>.Dispose
	|
	|-RVA: 0xF34B24 Offset: 0xF34B24 VA: 0xF34B24
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, Int32Enum>.Dispose
	|
	|-RVA: 0xF34BB4 Offset: 0xF34BB4 VA: 0xF34BB4
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, float>.Dispose
	|
	|-RVA: 0xF34BFC Offset: 0xF34BFC VA: 0xF34BFC
	|-Dictionary.ValueCollection.Enumerator<long, object>.Dispose
	|
	|-RVA: 0xF34C44 Offset: 0xF34C44 VA: 0xF34C44
	|-Dictionary.ValueCollection.Enumerator<IntPtr, object>.Dispose
	|
	|-RVA: 0xF34C90 Offset: 0xF34C90 VA: 0xF34C90
	|-Dictionary.ValueCollection.Enumerator<object, ES2Header>.Dispose
	|
	|-RVA: 0xF34CEC Offset: 0xF34CEC VA: 0xF34CEC
	|-Dictionary.ValueCollection.Enumerator<object, ES2Tag>.Dispose
	|
	|-RVA: 0xF34D40 Offset: 0xF34D40 VA: 0xF34D40
	|-Dictionary.ValueCollection.Enumerator<object, XPathNodeRef>.Dispose
	|
	|-RVA: 0xF34D90 Offset: 0xF34D90 VA: 0xF34D90
	|-Dictionary.ValueCollection.Enumerator<object, SQLiteConnection.IndexInfo>.Dispose
	|
	|-RVA: 0xF34DDC Offset: 0xF34DDC VA: 0xF34DDC
	|-Dictionary.ValueCollection.Enumerator<object, bool>.Dispose
	|
	|-RVA: 0xF34E24 Offset: 0xF34E24 VA: 0xF34E24
	|-Dictionary.ValueCollection.Enumerator<object, byte>.Dispose
	|
	|-RVA: 0xF34E6C Offset: 0xF34E6C VA: 0xF34E6C
	|-Dictionary.ValueCollection.Enumerator<object, Decimal>.Dispose
	|
	|-RVA: 0xF34EB8 Offset: 0xF34EB8 VA: 0xF34EB8
	|-Dictionary.ValueCollection.Enumerator<object, double>.Dispose
	|
	|-RVA: 0xF34F00 Offset: 0xF34F00 VA: 0xF34F00
	|-Dictionary.ValueCollection.Enumerator<object, short>.Dispose
	|
	|-RVA: 0xF34F48 Offset: 0xF34F48 VA: 0xF34F48
	|-Dictionary.ValueCollection.Enumerator<object, int>.Dispose
	|
	|-RVA: 0xF34F90 Offset: 0xF34F90 VA: 0xF34F90
	|-Dictionary.ValueCollection.Enumerator<object, Int32Enum>.Dispose
	|
	|-RVA: 0xF34FD8 Offset: 0xF34FD8 VA: 0xF34FD8
	|-Dictionary.ValueCollection.Enumerator<object, object>.Dispose
	|-Dictionary.ValueCollection.Enumerator<string, BillboardText>.Dispose
	|-Dictionary.ValueCollection.Enumerator<string, BaseScrollableCategoryData>.Dispose
	|-Dictionary.ValueCollection.Enumerator<string, Participant>.Dispose
	|-Dictionary.ValueCollection.Enumerator<string, MultiplayerParticipant>.Dispose
	|-Dictionary.ValueCollection.Enumerator<string, GraphAnimation.InnerAnimation>.Dispose
	|-Dictionary.ValueCollection.Enumerator<string, TableMapping>.Dispose
	|-Dictionary.ValueCollection.Enumerator<string, Dictionary<int, BillboardText>>.Dispose
	|-Dictionary.ValueCollection.Enumerator<string, DtdParser.UndeclaredNotation>.Dispose
	|-Dictionary.ValueCollection.Enumerator<string, SchemaNotation>.Dispose
	|-Dictionary.ValueCollection.Enumerator<string, XmlSqlBinaryReader.NamespaceDecl>.Dispose
	|-Dictionary.ValueCollection.Enumerator<XmlQualifiedName, SchemaAttDef>.Dispose
	|-Dictionary.ValueCollection.Enumerator<XmlQualifiedName, SchemaElementDecl>.Dispose
	|-Dictionary.ValueCollection.Enumerator<XmlQualifiedName, SchemaEntity>.Dispose
	|
	|-RVA: 0xF35020 Offset: 0xF35020 VA: 0xF35020
	|-Dictionary.ValueCollection.Enumerator<object, ResourceLocator>.Dispose
	|
	|-RVA: 0xF3506C Offset: 0xF3506C VA: 0xF3506C
	|-Dictionary.ValueCollection.Enumerator<object, float>.Dispose
	|
	|-RVA: 0xF350B4 Offset: 0xF350B4 VA: 0xF350B4
	|-Dictionary.ValueCollection.Enumerator<object, uint>.Dispose
	|
	|-RVA: 0xF350FC Offset: 0xF350FC VA: 0xF350FC
	|-Dictionary.ValueCollection.Enumerator<object, UInt32Enum>.Dispose
	|
	|-RVA: 0xF35144 Offset: 0xF35144 VA: 0xF35144
	|-Dictionary.ValueCollection.Enumerator<object, Playable>.Dispose
	|
	|-RVA: 0xF35190 Offset: 0xF35190 VA: 0xF35190
	|-Dictionary.ValueCollection.Enumerator<HandleRef, object>.Dispose
	|
	|-RVA: 0xF351D8 Offset: 0xF351D8 VA: 0xF351D8
	|-Dictionary.ValueCollection.Enumerator<float, int>.Dispose
	|
	|-RVA: 0xF35220 Offset: 0xF35220 VA: 0xF35220
	|-Dictionary.ValueCollection.Enumerator<uint, int>.Dispose
	|
	|-RVA: 0xF35268 Offset: 0xF35268 VA: 0xF35268
	|-Dictionary.ValueCollection.Enumerator<uint, object>.Dispose
	|
	|-RVA: 0xF352B0 Offset: 0xF352B0 VA: 0xF352B0
	|-Dictionary.ValueCollection.Enumerator<ValueTuple<object, int>, object>.Dispose
	|
	|-RVA: 0xF352F8 Offset: 0xF352F8 VA: 0xF352F8
	|-Dictionary.ValueCollection.Enumerator<TerrainUtility.TerrainMap.TileCoord, object>.Dispose
	|
	|-RVA: 0xF35344 Offset: 0xF35344 VA: 0xF35344
	|-Dictionary.ValueCollection.Enumerator<Vector2Int, HalfEdgeMesh.HalfEdge>.Dispose
	|
	|-RVA: 0xF3539C Offset: 0xF3539C VA: 0xF3539C
	|-Dictionary.ValueCollection.Enumerator<Vector3, HalfEdgeMesh.Vertex>.Dispose
	|
	|-RVA: 0xF353F4 Offset: 0xF353F4 VA: 0xF353F4
	|-Dictionary.ValueCollection.Enumerator<Vector3, Vector3>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF52E74 Offset: 0xF52E74 VA: 0xF52E74
	|-Dictionary.ValueCollection.Enumerator<ChartSparseDataSource.KeyElement, double>.MoveNext
	|
	|-RVA: 0xF52EBC Offset: 0xF52EBC VA: 0xF52EBC
	|-Dictionary.ValueCollection.Enumerator<ChartItemIndex, BarChart.BarObject>.MoveNext
	|-Dictionary.ValueCollection.Enumerator<ChartItemIndex, object>.MoveNext
	|
	|-RVA: 0xF52F04 Offset: 0xF52F04 VA: 0xF52F04
	|-Dictionary.ValueCollection.Enumerator<DoubleVector3, KeyValuePair<object, object>>.MoveNext
	|
	|-RVA: 0xF52F50 Offset: 0xF52F50 VA: 0xF52F50
	|-Dictionary.ValueCollection.Enumerator<CompStatsInfo, object>.MoveNext
	|
	|-RVA: 0xF34B70 Offset: 0xF34B70 VA: 0xF34B70
	|-Dictionary.ValueCollection.Enumerator<ConcernType, ConcernsTrigger>.MoveNext
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, object>.MoveNext
	|
	|-RVA: 0xF52F98 Offset: 0xF52F98 VA: 0xF52F98
	|-Dictionary.ValueCollection.Enumerator<XPathNodeRef, XPathNodeRef>.MoveNext
	|
	|-RVA: 0xF34140 Offset: 0xF34140 VA: 0xF34140
	|-Dictionary.ValueCollection.Enumerator<BSYMMGR.TypeArrayKey, object>.MoveNext
	|
	|-RVA: 0xF34188 Offset: 0xF34188 VA: 0xF34188
	|-Dictionary.ValueCollection.Enumerator<KeyPair<object, object>, object>.MoveNext
	|
	|-RVA: 0xF341D0 Offset: 0xF341D0 VA: 0xF341D0
	|-Dictionary.ValueCollection.Enumerator<byte, CupWeekNumInfo>.MoveNext
	|
	|-RVA: 0xF3421C Offset: 0xF3421C VA: 0xF3421C
	|-Dictionary.ValueCollection.Enumerator<byte, bool>.MoveNext
	|
	|-RVA: 0xF34264 Offset: 0xF34264 VA: 0xF34264
	|-Dictionary.ValueCollection.Enumerator<byte, byte>.MoveNext
	|
	|-RVA: 0xF342AC Offset: 0xF342AC VA: 0xF342AC
	|-Dictionary.ValueCollection.Enumerator<byte, int>.MoveNext
	|
	|-RVA: 0xF342F4 Offset: 0xF342F4 VA: 0xF342F4
	|-Dictionary.ValueCollection.Enumerator<byte, object>.MoveNext
	|
	|-RVA: 0xF3433C Offset: 0xF3433C VA: 0xF3433C
	|-Dictionary.ValueCollection.Enumerator<byte, float>.MoveNext
	|
	|-RVA: 0xF34384 Offset: 0xF34384 VA: 0xF34384
	|-Dictionary.ValueCollection.Enumerator<KeyValuePair<object, object>, object>.MoveNext
	|
	|-RVA: 0xF343CC Offset: 0xF343CC VA: 0xF343CC
	|-Dictionary.ValueCollection.Enumerator<DateTime, int>.MoveNext
	|
	|-RVA: 0xF34414 Offset: 0xF34414 VA: 0xF34414
	|-Dictionary.ValueCollection.Enumerator<double, object>.MoveNext
	|
	|-RVA: 0xF3445C Offset: 0xF3445C VA: 0xF3445C
	|-Dictionary.ValueCollection.Enumerator<Guid, object>.MoveNext
	|
	|-RVA: 0xF345C4 Offset: 0xF345C4 VA: 0xF345C4
	|-Dictionary.ValueCollection.Enumerator<short, Club>.MoveNext
	|-Dictionary.ValueCollection.Enumerator<short, PlayerSquad>.MoveNext
	|-Dictionary.ValueCollection.Enumerator<short, List<TransferWindow>>.MoveNext
	|-Dictionary.ValueCollection.Enumerator<short, object>.MoveNext
	|
	|-RVA: 0xF344A4 Offset: 0xF344A4 VA: 0xF344A4
	|-Dictionary.ValueCollection.Enumerator<short, byte>.MoveNext
	|
	|-RVA: 0xF344EC Offset: 0xF344EC VA: 0xF344EC
	|-Dictionary.ValueCollection.Enumerator<short, DateTime>.MoveNext
	|
	|-RVA: 0xF34534 Offset: 0xF34534 VA: 0xF34534
	|-Dictionary.ValueCollection.Enumerator<short, double>.MoveNext
	|
	|-RVA: 0xF3457C Offset: 0xF3457C VA: 0xF3457C
	|-Dictionary.ValueCollection.Enumerator<short, short>.MoveNext
	|
	|-RVA: 0xF3460C Offset: 0xF3460C VA: 0xF3460C
	|-Dictionary.ValueCollection.Enumerator<short, float>.MoveNext
	|
	|-RVA: 0xF34970 Offset: 0xF34970 VA: 0xF34970
	|-Dictionary.ValueCollection.Enumerator<int, ContinentalComp>.MoveNext
	|-Dictionary.ValueCollection.Enumerator<int, CountryData>.MoveNext
	|-Dictionary.ValueCollection.Enumerator<int, CupData>.MoveNext
	|-Dictionary.ValueCollection.Enumerator<int, LeagueData>.MoveNext
	|-Dictionary.ValueCollection.Enumerator<int, ManagerData>.MoveNext
	|-Dictionary.ValueCollection.Enumerator<int, PlayerData>.MoveNext
	|-Dictionary.ValueCollection.Enumerator<int, object>.MoveNext
	|-Dictionary.ValueCollection.Enumerator<int, PointerEventData>.MoveNext
	|-Dictionary.ValueCollection.Enumerator<int, cPlayer>.MoveNext
	|
	|-RVA: 0xF34654 Offset: 0xF34654 VA: 0xF34654
	|-Dictionary.ValueCollection.Enumerator<int, bool>.MoveNext
	|
	|-RVA: 0xF3469C Offset: 0xF3469C VA: 0xF3469C
	|-Dictionary.ValueCollection.Enumerator<int, byte>.MoveNext
	|
	|-RVA: 0xF346E4 Offset: 0xF346E4 VA: 0xF346E4
	|-Dictionary.ValueCollection.Enumerator<int, char>.MoveNext
	|
	|-RVA: 0xF3472C Offset: 0xF3472C VA: 0xF3472C
	|-Dictionary.ValueCollection.Enumerator<int, KeyValuePair<object, float>>.MoveNext
	|-Dictionary.ValueCollection.Enumerator<int, KeyValuePair<string, float>>.MoveNext
	|
	|-RVA: 0xF34778 Offset: 0xF34778 VA: 0xF34778
	|-Dictionary.ValueCollection.Enumerator<int, DateTime>.MoveNext
	|
	|-RVA: 0xF347C0 Offset: 0xF347C0 VA: 0xF347C0
	|-Dictionary.ValueCollection.Enumerator<int, double>.MoveNext
	|
	|-RVA: 0xF34808 Offset: 0xF34808 VA: 0xF34808
	|-Dictionary.ValueCollection.Enumerator<int, short>.MoveNext
	|
	|-RVA: 0xF34850 Offset: 0xF34850 VA: 0xF34850
	|-Dictionary.ValueCollection.Enumerator<int, int>.MoveNext
	|
	|-RVA: 0xF34898 Offset: 0xF34898 VA: 0xF34898
	|-Dictionary.ValueCollection.Enumerator<int, Int32Enum>.MoveNext
	|
	|-RVA: 0xF348E0 Offset: 0xF348E0 VA: 0xF348E0
	|-Dictionary.ValueCollection.Enumerator<int, long>.MoveNext
	|
	|-RVA: 0xF34928 Offset: 0xF34928 VA: 0xF34928
	|-Dictionary.ValueCollection.Enumerator<int, IntPtr>.MoveNext
	|
	|-RVA: 0xF349B8 Offset: 0xF349B8 VA: 0xF349B8
	|-Dictionary.ValueCollection.Enumerator<int, float>.MoveNext
	|
	|-RVA: 0xF34A04 Offset: 0xF34A04 VA: 0xF34A04
	|-Dictionary.ValueCollection.Enumerator<int, Vector3>.MoveNext
	|
	|-RVA: 0xF34A50 Offset: 0xF34A50 VA: 0xF34A50
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, bool>.MoveNext
	|
	|-RVA: 0xF34A98 Offset: 0xF34A98 VA: 0xF34A98
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, double>.MoveNext
	|
	|-RVA: 0xF34AE0 Offset: 0xF34AE0 VA: 0xF34AE0
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, int>.MoveNext
	|
	|-RVA: 0xF34B28 Offset: 0xF34B28 VA: 0xF34B28
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, Int32Enum>.MoveNext
	|
	|-RVA: 0xF34BB8 Offset: 0xF34BB8 VA: 0xF34BB8
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, float>.MoveNext
	|
	|-RVA: 0xF34C00 Offset: 0xF34C00 VA: 0xF34C00
	|-Dictionary.ValueCollection.Enumerator<long, object>.MoveNext
	|
	|-RVA: 0xF34C48 Offset: 0xF34C48 VA: 0xF34C48
	|-Dictionary.ValueCollection.Enumerator<IntPtr, object>.MoveNext
	|
	|-RVA: 0xF34C94 Offset: 0xF34C94 VA: 0xF34C94
	|-Dictionary.ValueCollection.Enumerator<object, ES2Header>.MoveNext
	|
	|-RVA: 0xF34CF0 Offset: 0xF34CF0 VA: 0xF34CF0
	|-Dictionary.ValueCollection.Enumerator<object, ES2Tag>.MoveNext
	|
	|-RVA: 0xF34D44 Offset: 0xF34D44 VA: 0xF34D44
	|-Dictionary.ValueCollection.Enumerator<object, XPathNodeRef>.MoveNext
	|
	|-RVA: 0xF34D94 Offset: 0xF34D94 VA: 0xF34D94
	|-Dictionary.ValueCollection.Enumerator<object, SQLiteConnection.IndexInfo>.MoveNext
	|
	|-RVA: 0xF34DE0 Offset: 0xF34DE0 VA: 0xF34DE0
	|-Dictionary.ValueCollection.Enumerator<object, bool>.MoveNext
	|
	|-RVA: 0xF34E28 Offset: 0xF34E28 VA: 0xF34E28
	|-Dictionary.ValueCollection.Enumerator<object, byte>.MoveNext
	|
	|-RVA: 0xF34E70 Offset: 0xF34E70 VA: 0xF34E70
	|-Dictionary.ValueCollection.Enumerator<object, Decimal>.MoveNext
	|
	|-RVA: 0xF34EBC Offset: 0xF34EBC VA: 0xF34EBC
	|-Dictionary.ValueCollection.Enumerator<object, double>.MoveNext
	|
	|-RVA: 0xF34F04 Offset: 0xF34F04 VA: 0xF34F04
	|-Dictionary.ValueCollection.Enumerator<object, short>.MoveNext
	|
	|-RVA: 0xF34F4C Offset: 0xF34F4C VA: 0xF34F4C
	|-Dictionary.ValueCollection.Enumerator<object, int>.MoveNext
	|
	|-RVA: 0xF34F94 Offset: 0xF34F94 VA: 0xF34F94
	|-Dictionary.ValueCollection.Enumerator<object, Int32Enum>.MoveNext
	|
	|-RVA: 0xF34FDC Offset: 0xF34FDC VA: 0xF34FDC
	|-Dictionary.ValueCollection.Enumerator<object, object>.MoveNext
	|-Dictionary.ValueCollection.Enumerator<string, BillboardText>.MoveNext
	|-Dictionary.ValueCollection.Enumerator<string, BaseScrollableCategoryData>.MoveNext
	|-Dictionary.ValueCollection.Enumerator<string, Participant>.MoveNext
	|-Dictionary.ValueCollection.Enumerator<string, MultiplayerParticipant>.MoveNext
	|-Dictionary.ValueCollection.Enumerator<string, GraphAnimation.InnerAnimation>.MoveNext
	|-Dictionary.ValueCollection.Enumerator<string, TableMapping>.MoveNext
	|-Dictionary.ValueCollection.Enumerator<string, Dictionary<int, BillboardText>>.MoveNext
	|-Dictionary.ValueCollection.Enumerator<string, DtdParser.UndeclaredNotation>.MoveNext
	|-Dictionary.ValueCollection.Enumerator<string, SchemaNotation>.MoveNext
	|-Dictionary.ValueCollection.Enumerator<string, XmlSqlBinaryReader.NamespaceDecl>.MoveNext
	|-Dictionary.ValueCollection.Enumerator<XmlQualifiedName, SchemaAttDef>.MoveNext
	|-Dictionary.ValueCollection.Enumerator<XmlQualifiedName, SchemaElementDecl>.MoveNext
	|-Dictionary.ValueCollection.Enumerator<XmlQualifiedName, SchemaEntity>.MoveNext
	|
	|-RVA: 0xF35024 Offset: 0xF35024 VA: 0xF35024
	|-Dictionary.ValueCollection.Enumerator<object, ResourceLocator>.MoveNext
	|
	|-RVA: 0xF35070 Offset: 0xF35070 VA: 0xF35070
	|-Dictionary.ValueCollection.Enumerator<object, float>.MoveNext
	|
	|-RVA: 0xF350B8 Offset: 0xF350B8 VA: 0xF350B8
	|-Dictionary.ValueCollection.Enumerator<object, uint>.MoveNext
	|
	|-RVA: 0xF35100 Offset: 0xF35100 VA: 0xF35100
	|-Dictionary.ValueCollection.Enumerator<object, UInt32Enum>.MoveNext
	|
	|-RVA: 0xF35148 Offset: 0xF35148 VA: 0xF35148
	|-Dictionary.ValueCollection.Enumerator<object, Playable>.MoveNext
	|
	|-RVA: 0xF35194 Offset: 0xF35194 VA: 0xF35194
	|-Dictionary.ValueCollection.Enumerator<HandleRef, object>.MoveNext
	|
	|-RVA: 0xF351DC Offset: 0xF351DC VA: 0xF351DC
	|-Dictionary.ValueCollection.Enumerator<float, int>.MoveNext
	|
	|-RVA: 0xF35224 Offset: 0xF35224 VA: 0xF35224
	|-Dictionary.ValueCollection.Enumerator<uint, int>.MoveNext
	|
	|-RVA: 0xF3526C Offset: 0xF3526C VA: 0xF3526C
	|-Dictionary.ValueCollection.Enumerator<uint, object>.MoveNext
	|
	|-RVA: 0xF352B4 Offset: 0xF352B4 VA: 0xF352B4
	|-Dictionary.ValueCollection.Enumerator<ValueTuple<object, int>, object>.MoveNext
	|
	|-RVA: 0xF352FC Offset: 0xF352FC VA: 0xF352FC
	|-Dictionary.ValueCollection.Enumerator<TerrainUtility.TerrainMap.TileCoord, object>.MoveNext
	|
	|-RVA: 0xF35348 Offset: 0xF35348 VA: 0xF35348
	|-Dictionary.ValueCollection.Enumerator<Vector2Int, HalfEdgeMesh.HalfEdge>.MoveNext
	|
	|-RVA: 0xF353A0 Offset: 0xF353A0 VA: 0xF353A0
	|-Dictionary.ValueCollection.Enumerator<Vector3, HalfEdgeMesh.Vertex>.MoveNext
	|
	|-RVA: 0xF353F8 Offset: 0xF353F8 VA: 0xF353F8
	|-Dictionary.ValueCollection.Enumerator<Vector3, Vector3>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public TValue get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF52EC4 Offset: 0xF52EC4 VA: 0xF52EC4
	|-Dictionary.ValueCollection.Enumerator<ChartItemIndex, BarChart.BarObject>.get_Current
	|-Dictionary.ValueCollection.Enumerator<ChartItemIndex, object>.get_Current
	|
	|-RVA: 0xF34B78 Offset: 0xF34B78 VA: 0xF34B78
	|-Dictionary.ValueCollection.Enumerator<ConcernType, ConcernsTrigger>.get_Current
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, object>.get_Current
	|
	|-RVA: 0xF3426C Offset: 0xF3426C VA: 0xF3426C
	|-Dictionary.ValueCollection.Enumerator<byte, byte>.get_Current
	|
	|-RVA: 0xF345CC Offset: 0xF345CC VA: 0xF345CC
	|-Dictionary.ValueCollection.Enumerator<short, Club>.get_Current
	|-Dictionary.ValueCollection.Enumerator<short, PlayerSquad>.get_Current
	|-Dictionary.ValueCollection.Enumerator<short, List<TransferWindow>>.get_Current
	|-Dictionary.ValueCollection.Enumerator<short, object>.get_Current
	|
	|-RVA: 0xF34978 Offset: 0xF34978 VA: 0xF34978
	|-Dictionary.ValueCollection.Enumerator<int, ContinentalComp>.get_Current
	|-Dictionary.ValueCollection.Enumerator<int, CountryData>.get_Current
	|-Dictionary.ValueCollection.Enumerator<int, CupData>.get_Current
	|-Dictionary.ValueCollection.Enumerator<int, LeagueData>.get_Current
	|-Dictionary.ValueCollection.Enumerator<int, ManagerData>.get_Current
	|-Dictionary.ValueCollection.Enumerator<int, PlayerData>.get_Current
	|-Dictionary.ValueCollection.Enumerator<int, PointerEventData>.get_Current
	|-Dictionary.ValueCollection.Enumerator<int, cPlayer>.get_Current
	|-Dictionary.ValueCollection.Enumerator<int, object>.get_Current
	|
	|-RVA: 0xF34734 Offset: 0xF34734 VA: 0xF34734
	|-Dictionary.ValueCollection.Enumerator<int, KeyValuePair<string, float>>.get_Current
	|-Dictionary.ValueCollection.Enumerator<int, KeyValuePair<object, float>>.get_Current
	|
	|-RVA: 0xF34930 Offset: 0xF34930 VA: 0xF34930
	|-Dictionary.ValueCollection.Enumerator<int, IntPtr>.get_Current
	|
	|-RVA: 0xF34FE4 Offset: 0xF34FE4 VA: 0xF34FE4
	|-Dictionary.ValueCollection.Enumerator<string, BillboardText>.get_Current
	|-Dictionary.ValueCollection.Enumerator<string, BaseScrollableCategoryData>.get_Current
	|-Dictionary.ValueCollection.Enumerator<string, Participant>.get_Current
	|-Dictionary.ValueCollection.Enumerator<string, MultiplayerParticipant>.get_Current
	|-Dictionary.ValueCollection.Enumerator<string, GraphAnimation.InnerAnimation>.get_Current
	|-Dictionary.ValueCollection.Enumerator<string, TableMapping>.get_Current
	|-Dictionary.ValueCollection.Enumerator<string, Dictionary<int, BillboardText>>.get_Current
	|-Dictionary.ValueCollection.Enumerator<string, DtdParser.UndeclaredNotation>.get_Current
	|-Dictionary.ValueCollection.Enumerator<string, SchemaNotation>.get_Current
	|-Dictionary.ValueCollection.Enumerator<string, XmlSqlBinaryReader.NamespaceDecl>.get_Current
	|-Dictionary.ValueCollection.Enumerator<XmlQualifiedName, SchemaAttDef>.get_Current
	|-Dictionary.ValueCollection.Enumerator<XmlQualifiedName, SchemaElementDecl>.get_Current
	|-Dictionary.ValueCollection.Enumerator<XmlQualifiedName, SchemaEntity>.get_Current
	|-Dictionary.ValueCollection.Enumerator<object, object>.get_Current
	|
	|-RVA: 0xF52E7C Offset: 0xF52E7C VA: 0xF52E7C
	|-Dictionary.ValueCollection.Enumerator<ChartSparseDataSource.KeyElement, double>.get_Current
	|
	|-RVA: 0xF52F0C Offset: 0xF52F0C VA: 0xF52F0C
	|-Dictionary.ValueCollection.Enumerator<DoubleVector3, KeyValuePair<object, object>>.get_Current
	|
	|-RVA: 0xF52F58 Offset: 0xF52F58 VA: 0xF52F58
	|-Dictionary.ValueCollection.Enumerator<CompStatsInfo, object>.get_Current
	|
	|-RVA: 0xF52FA0 Offset: 0xF52FA0 VA: 0xF52FA0
	|-Dictionary.ValueCollection.Enumerator<XPathNodeRef, XPathNodeRef>.get_Current
	|
	|-RVA: 0xF34148 Offset: 0xF34148 VA: 0xF34148
	|-Dictionary.ValueCollection.Enumerator<BSYMMGR.TypeArrayKey, object>.get_Current
	|
	|-RVA: 0xF34190 Offset: 0xF34190 VA: 0xF34190
	|-Dictionary.ValueCollection.Enumerator<KeyPair<object, object>, object>.get_Current
	|
	|-RVA: 0xF341D8 Offset: 0xF341D8 VA: 0xF341D8
	|-Dictionary.ValueCollection.Enumerator<byte, CupWeekNumInfo>.get_Current
	|
	|-RVA: 0xF34224 Offset: 0xF34224 VA: 0xF34224
	|-Dictionary.ValueCollection.Enumerator<byte, bool>.get_Current
	|
	|-RVA: 0xF342B4 Offset: 0xF342B4 VA: 0xF342B4
	|-Dictionary.ValueCollection.Enumerator<byte, int>.get_Current
	|
	|-RVA: 0xF342FC Offset: 0xF342FC VA: 0xF342FC
	|-Dictionary.ValueCollection.Enumerator<byte, object>.get_Current
	|
	|-RVA: 0xF34344 Offset: 0xF34344 VA: 0xF34344
	|-Dictionary.ValueCollection.Enumerator<byte, float>.get_Current
	|
	|-RVA: 0xF3438C Offset: 0xF3438C VA: 0xF3438C
	|-Dictionary.ValueCollection.Enumerator<KeyValuePair<object, object>, object>.get_Current
	|
	|-RVA: 0xF343D4 Offset: 0xF343D4 VA: 0xF343D4
	|-Dictionary.ValueCollection.Enumerator<DateTime, int>.get_Current
	|
	|-RVA: 0xF3441C Offset: 0xF3441C VA: 0xF3441C
	|-Dictionary.ValueCollection.Enumerator<double, object>.get_Current
	|
	|-RVA: 0xF34464 Offset: 0xF34464 VA: 0xF34464
	|-Dictionary.ValueCollection.Enumerator<Guid, object>.get_Current
	|
	|-RVA: 0xF344AC Offset: 0xF344AC VA: 0xF344AC
	|-Dictionary.ValueCollection.Enumerator<short, byte>.get_Current
	|
	|-RVA: 0xF344F4 Offset: 0xF344F4 VA: 0xF344F4
	|-Dictionary.ValueCollection.Enumerator<short, DateTime>.get_Current
	|
	|-RVA: 0xF3453C Offset: 0xF3453C VA: 0xF3453C
	|-Dictionary.ValueCollection.Enumerator<short, double>.get_Current
	|
	|-RVA: 0xF34584 Offset: 0xF34584 VA: 0xF34584
	|-Dictionary.ValueCollection.Enumerator<short, short>.get_Current
	|
	|-RVA: 0xF34614 Offset: 0xF34614 VA: 0xF34614
	|-Dictionary.ValueCollection.Enumerator<short, float>.get_Current
	|
	|-RVA: 0xF3465C Offset: 0xF3465C VA: 0xF3465C
	|-Dictionary.ValueCollection.Enumerator<int, bool>.get_Current
	|
	|-RVA: 0xF346A4 Offset: 0xF346A4 VA: 0xF346A4
	|-Dictionary.ValueCollection.Enumerator<int, byte>.get_Current
	|
	|-RVA: 0xF346EC Offset: 0xF346EC VA: 0xF346EC
	|-Dictionary.ValueCollection.Enumerator<int, char>.get_Current
	|
	|-RVA: 0xF34780 Offset: 0xF34780 VA: 0xF34780
	|-Dictionary.ValueCollection.Enumerator<int, DateTime>.get_Current
	|
	|-RVA: 0xF347C8 Offset: 0xF347C8 VA: 0xF347C8
	|-Dictionary.ValueCollection.Enumerator<int, double>.get_Current
	|
	|-RVA: 0xF34810 Offset: 0xF34810 VA: 0xF34810
	|-Dictionary.ValueCollection.Enumerator<int, short>.get_Current
	|
	|-RVA: 0xF34858 Offset: 0xF34858 VA: 0xF34858
	|-Dictionary.ValueCollection.Enumerator<int, int>.get_Current
	|
	|-RVA: 0xF348A0 Offset: 0xF348A0 VA: 0xF348A0
	|-Dictionary.ValueCollection.Enumerator<int, Int32Enum>.get_Current
	|
	|-RVA: 0xF348E8 Offset: 0xF348E8 VA: 0xF348E8
	|-Dictionary.ValueCollection.Enumerator<int, long>.get_Current
	|
	|-RVA: 0xF349C0 Offset: 0xF349C0 VA: 0xF349C0
	|-Dictionary.ValueCollection.Enumerator<int, float>.get_Current
	|
	|-RVA: 0xF34A0C Offset: 0xF34A0C VA: 0xF34A0C
	|-Dictionary.ValueCollection.Enumerator<int, Vector3>.get_Current
	|
	|-RVA: 0xF34A58 Offset: 0xF34A58 VA: 0xF34A58
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, bool>.get_Current
	|
	|-RVA: 0xF34AA0 Offset: 0xF34AA0 VA: 0xF34AA0
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, double>.get_Current
	|
	|-RVA: 0xF34AE8 Offset: 0xF34AE8 VA: 0xF34AE8
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, int>.get_Current
	|
	|-RVA: 0xF34B30 Offset: 0xF34B30 VA: 0xF34B30
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, Int32Enum>.get_Current
	|
	|-RVA: 0xF34BC0 Offset: 0xF34BC0 VA: 0xF34BC0
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, float>.get_Current
	|
	|-RVA: 0xF34C08 Offset: 0xF34C08 VA: 0xF34C08
	|-Dictionary.ValueCollection.Enumerator<long, object>.get_Current
	|
	|-RVA: 0xF34C50 Offset: 0xF34C50 VA: 0xF34C50
	|-Dictionary.ValueCollection.Enumerator<IntPtr, object>.get_Current
	|
	|-RVA: 0xF34C9C Offset: 0xF34C9C VA: 0xF34C9C
	|-Dictionary.ValueCollection.Enumerator<object, ES2Header>.get_Current
	|
	|-RVA: 0xF34CF8 Offset: 0xF34CF8 VA: 0xF34CF8
	|-Dictionary.ValueCollection.Enumerator<object, ES2Tag>.get_Current
	|
	|-RVA: 0xF34D4C Offset: 0xF34D4C VA: 0xF34D4C
	|-Dictionary.ValueCollection.Enumerator<object, XPathNodeRef>.get_Current
	|
	|-RVA: 0xF34D9C Offset: 0xF34D9C VA: 0xF34D9C
	|-Dictionary.ValueCollection.Enumerator<object, SQLiteConnection.IndexInfo>.get_Current
	|
	|-RVA: 0xF34DE8 Offset: 0xF34DE8 VA: 0xF34DE8
	|-Dictionary.ValueCollection.Enumerator<object, bool>.get_Current
	|
	|-RVA: 0xF34E30 Offset: 0xF34E30 VA: 0xF34E30
	|-Dictionary.ValueCollection.Enumerator<object, byte>.get_Current
	|
	|-RVA: 0xF34E78 Offset: 0xF34E78 VA: 0xF34E78
	|-Dictionary.ValueCollection.Enumerator<object, Decimal>.get_Current
	|
	|-RVA: 0xF34EC4 Offset: 0xF34EC4 VA: 0xF34EC4
	|-Dictionary.ValueCollection.Enumerator<object, double>.get_Current
	|
	|-RVA: 0xF34F0C Offset: 0xF34F0C VA: 0xF34F0C
	|-Dictionary.ValueCollection.Enumerator<object, short>.get_Current
	|
	|-RVA: 0xF34F54 Offset: 0xF34F54 VA: 0xF34F54
	|-Dictionary.ValueCollection.Enumerator<object, int>.get_Current
	|
	|-RVA: 0xF34F9C Offset: 0xF34F9C VA: 0xF34F9C
	|-Dictionary.ValueCollection.Enumerator<object, Int32Enum>.get_Current
	|
	|-RVA: 0xF3502C Offset: 0xF3502C VA: 0xF3502C
	|-Dictionary.ValueCollection.Enumerator<object, ResourceLocator>.get_Current
	|
	|-RVA: 0xF35078 Offset: 0xF35078 VA: 0xF35078
	|-Dictionary.ValueCollection.Enumerator<object, float>.get_Current
	|
	|-RVA: 0xF350C0 Offset: 0xF350C0 VA: 0xF350C0
	|-Dictionary.ValueCollection.Enumerator<object, uint>.get_Current
	|
	|-RVA: 0xF35108 Offset: 0xF35108 VA: 0xF35108
	|-Dictionary.ValueCollection.Enumerator<object, UInt32Enum>.get_Current
	|
	|-RVA: 0xF35150 Offset: 0xF35150 VA: 0xF35150
	|-Dictionary.ValueCollection.Enumerator<object, Playable>.get_Current
	|
	|-RVA: 0xF3519C Offset: 0xF3519C VA: 0xF3519C
	|-Dictionary.ValueCollection.Enumerator<HandleRef, object>.get_Current
	|
	|-RVA: 0xF351E4 Offset: 0xF351E4 VA: 0xF351E4
	|-Dictionary.ValueCollection.Enumerator<float, int>.get_Current
	|
	|-RVA: 0xF3522C Offset: 0xF3522C VA: 0xF3522C
	|-Dictionary.ValueCollection.Enumerator<uint, int>.get_Current
	|
	|-RVA: 0xF35274 Offset: 0xF35274 VA: 0xF35274
	|-Dictionary.ValueCollection.Enumerator<uint, object>.get_Current
	|
	|-RVA: 0xF352BC Offset: 0xF352BC VA: 0xF352BC
	|-Dictionary.ValueCollection.Enumerator<ValueTuple<object, int>, object>.get_Current
	|
	|-RVA: 0xF35304 Offset: 0xF35304 VA: 0xF35304
	|-Dictionary.ValueCollection.Enumerator<TerrainUtility.TerrainMap.TileCoord, object>.get_Current
	|
	|-RVA: 0xF35350 Offset: 0xF35350 VA: 0xF35350
	|-Dictionary.ValueCollection.Enumerator<Vector2Int, HalfEdgeMesh.HalfEdge>.get_Current
	|
	|-RVA: 0xF353A8 Offset: 0xF353A8 VA: 0xF353A8
	|-Dictionary.ValueCollection.Enumerator<Vector3, HalfEdgeMesh.Vertex>.get_Current
	|
	|-RVA: 0xF35400 Offset: 0xF35400 VA: 0xF35400
	|-Dictionary.ValueCollection.Enumerator<Vector3, Vector3>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF52E84 Offset: 0xF52E84 VA: 0xF52E84
	|-Dictionary.ValueCollection.Enumerator<ChartSparseDataSource.KeyElement, double>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF52ECC Offset: 0xF52ECC VA: 0xF52ECC
	|-Dictionary.ValueCollection.Enumerator<ChartItemIndex, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF52F18 Offset: 0xF52F18 VA: 0xF52F18
	|-Dictionary.ValueCollection.Enumerator<DoubleVector3, KeyValuePair<object, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF52F60 Offset: 0xF52F60 VA: 0xF52F60
	|-Dictionary.ValueCollection.Enumerator<CompStatsInfo, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF52FAC Offset: 0xF52FAC VA: 0xF52FAC
	|-Dictionary.ValueCollection.Enumerator<XPathNodeRef, XPathNodeRef>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34150 Offset: 0xF34150 VA: 0xF34150
	|-Dictionary.ValueCollection.Enumerator<BSYMMGR.TypeArrayKey, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34198 Offset: 0xF34198 VA: 0xF34198
	|-Dictionary.ValueCollection.Enumerator<KeyPair<object, object>, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF341E4 Offset: 0xF341E4 VA: 0xF341E4
	|-Dictionary.ValueCollection.Enumerator<byte, CupWeekNumInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3422C Offset: 0xF3422C VA: 0xF3422C
	|-Dictionary.ValueCollection.Enumerator<byte, bool>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34274 Offset: 0xF34274 VA: 0xF34274
	|-Dictionary.ValueCollection.Enumerator<byte, byte>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF342BC Offset: 0xF342BC VA: 0xF342BC
	|-Dictionary.ValueCollection.Enumerator<byte, int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34304 Offset: 0xF34304 VA: 0xF34304
	|-Dictionary.ValueCollection.Enumerator<byte, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3434C Offset: 0xF3434C VA: 0xF3434C
	|-Dictionary.ValueCollection.Enumerator<byte, float>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34394 Offset: 0xF34394 VA: 0xF34394
	|-Dictionary.ValueCollection.Enumerator<KeyValuePair<object, object>, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF343DC Offset: 0xF343DC VA: 0xF343DC
	|-Dictionary.ValueCollection.Enumerator<DateTime, int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34424 Offset: 0xF34424 VA: 0xF34424
	|-Dictionary.ValueCollection.Enumerator<double, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3446C Offset: 0xF3446C VA: 0xF3446C
	|-Dictionary.ValueCollection.Enumerator<Guid, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF344B4 Offset: 0xF344B4 VA: 0xF344B4
	|-Dictionary.ValueCollection.Enumerator<short, byte>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF344FC Offset: 0xF344FC VA: 0xF344FC
	|-Dictionary.ValueCollection.Enumerator<short, DateTime>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34544 Offset: 0xF34544 VA: 0xF34544
	|-Dictionary.ValueCollection.Enumerator<short, double>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3458C Offset: 0xF3458C VA: 0xF3458C
	|-Dictionary.ValueCollection.Enumerator<short, short>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF345D4 Offset: 0xF345D4 VA: 0xF345D4
	|-Dictionary.ValueCollection.Enumerator<short, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3461C Offset: 0xF3461C VA: 0xF3461C
	|-Dictionary.ValueCollection.Enumerator<short, float>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34664 Offset: 0xF34664 VA: 0xF34664
	|-Dictionary.ValueCollection.Enumerator<int, bool>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF346AC Offset: 0xF346AC VA: 0xF346AC
	|-Dictionary.ValueCollection.Enumerator<int, byte>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF346F4 Offset: 0xF346F4 VA: 0xF346F4
	|-Dictionary.ValueCollection.Enumerator<int, char>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34740 Offset: 0xF34740 VA: 0xF34740
	|-Dictionary.ValueCollection.Enumerator<int, KeyValuePair<object, float>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34788 Offset: 0xF34788 VA: 0xF34788
	|-Dictionary.ValueCollection.Enumerator<int, DateTime>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF347D0 Offset: 0xF347D0 VA: 0xF347D0
	|-Dictionary.ValueCollection.Enumerator<int, double>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34818 Offset: 0xF34818 VA: 0xF34818
	|-Dictionary.ValueCollection.Enumerator<int, short>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34860 Offset: 0xF34860 VA: 0xF34860
	|-Dictionary.ValueCollection.Enumerator<int, int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF348A8 Offset: 0xF348A8 VA: 0xF348A8
	|-Dictionary.ValueCollection.Enumerator<int, Int32Enum>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF348F0 Offset: 0xF348F0 VA: 0xF348F0
	|-Dictionary.ValueCollection.Enumerator<int, long>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34938 Offset: 0xF34938 VA: 0xF34938
	|-Dictionary.ValueCollection.Enumerator<int, IntPtr>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34980 Offset: 0xF34980 VA: 0xF34980
	|-Dictionary.ValueCollection.Enumerator<int, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF349C8 Offset: 0xF349C8 VA: 0xF349C8
	|-Dictionary.ValueCollection.Enumerator<int, float>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34A18 Offset: 0xF34A18 VA: 0xF34A18
	|-Dictionary.ValueCollection.Enumerator<int, Vector3>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34A60 Offset: 0xF34A60 VA: 0xF34A60
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, bool>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34AA8 Offset: 0xF34AA8 VA: 0xF34AA8
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, double>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34AF0 Offset: 0xF34AF0 VA: 0xF34AF0
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34B38 Offset: 0xF34B38 VA: 0xF34B38
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, Int32Enum>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34B80 Offset: 0xF34B80 VA: 0xF34B80
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34BC8 Offset: 0xF34BC8 VA: 0xF34BC8
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, float>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34C10 Offset: 0xF34C10 VA: 0xF34C10
	|-Dictionary.ValueCollection.Enumerator<long, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34C58 Offset: 0xF34C58 VA: 0xF34C58
	|-Dictionary.ValueCollection.Enumerator<IntPtr, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34CB0 Offset: 0xF34CB0 VA: 0xF34CB0
	|-Dictionary.ValueCollection.Enumerator<object, ES2Header>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34D0C Offset: 0xF34D0C VA: 0xF34D0C
	|-Dictionary.ValueCollection.Enumerator<object, ES2Tag>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34D58 Offset: 0xF34D58 VA: 0xF34D58
	|-Dictionary.ValueCollection.Enumerator<object, XPathNodeRef>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34DA8 Offset: 0xF34DA8 VA: 0xF34DA8
	|-Dictionary.ValueCollection.Enumerator<object, SQLiteConnection.IndexInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34DF0 Offset: 0xF34DF0 VA: 0xF34DF0
	|-Dictionary.ValueCollection.Enumerator<object, bool>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34E38 Offset: 0xF34E38 VA: 0xF34E38
	|-Dictionary.ValueCollection.Enumerator<object, byte>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34E84 Offset: 0xF34E84 VA: 0xF34E84
	|-Dictionary.ValueCollection.Enumerator<object, Decimal>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34ECC Offset: 0xF34ECC VA: 0xF34ECC
	|-Dictionary.ValueCollection.Enumerator<object, double>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34F14 Offset: 0xF34F14 VA: 0xF34F14
	|-Dictionary.ValueCollection.Enumerator<object, short>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34F5C Offset: 0xF34F5C VA: 0xF34F5C
	|-Dictionary.ValueCollection.Enumerator<object, int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34FA4 Offset: 0xF34FA4 VA: 0xF34FA4
	|-Dictionary.ValueCollection.Enumerator<object, Int32Enum>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF34FEC Offset: 0xF34FEC VA: 0xF34FEC
	|-Dictionary.ValueCollection.Enumerator<object, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF35038 Offset: 0xF35038 VA: 0xF35038
	|-Dictionary.ValueCollection.Enumerator<object, ResourceLocator>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF35080 Offset: 0xF35080 VA: 0xF35080
	|-Dictionary.ValueCollection.Enumerator<object, float>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF350C8 Offset: 0xF350C8 VA: 0xF350C8
	|-Dictionary.ValueCollection.Enumerator<object, uint>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF35110 Offset: 0xF35110 VA: 0xF35110
	|-Dictionary.ValueCollection.Enumerator<object, UInt32Enum>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3515C Offset: 0xF3515C VA: 0xF3515C
	|-Dictionary.ValueCollection.Enumerator<object, Playable>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF351A4 Offset: 0xF351A4 VA: 0xF351A4
	|-Dictionary.ValueCollection.Enumerator<HandleRef, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF351EC Offset: 0xF351EC VA: 0xF351EC
	|-Dictionary.ValueCollection.Enumerator<float, int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF35234 Offset: 0xF35234 VA: 0xF35234
	|-Dictionary.ValueCollection.Enumerator<uint, int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3527C Offset: 0xF3527C VA: 0xF3527C
	|-Dictionary.ValueCollection.Enumerator<uint, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF352C4 Offset: 0xF352C4 VA: 0xF352C4
	|-Dictionary.ValueCollection.Enumerator<ValueTuple<object, int>, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3530C Offset: 0xF3530C VA: 0xF3530C
	|-Dictionary.ValueCollection.Enumerator<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF35364 Offset: 0xF35364 VA: 0xF35364
	|-Dictionary.ValueCollection.Enumerator<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF353BC Offset: 0xF353BC VA: 0xF353BC
	|-Dictionary.ValueCollection.Enumerator<Vector3, HalfEdgeMesh.Vertex>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3540C Offset: 0xF3540C VA: 0xF3540C
	|-Dictionary.ValueCollection.Enumerator<Vector3, Vector3>.System.Collections.IEnumerator.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF52E8C Offset: 0xF52E8C VA: 0xF52E8C
	|-Dictionary.ValueCollection.Enumerator<ChartSparseDataSource.KeyElement, double>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF52ED4 Offset: 0xF52ED4 VA: 0xF52ED4
	|-Dictionary.ValueCollection.Enumerator<ChartItemIndex, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF52F20 Offset: 0xF52F20 VA: 0xF52F20
	|-Dictionary.ValueCollection.Enumerator<DoubleVector3, KeyValuePair<object, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF52F68 Offset: 0xF52F68 VA: 0xF52F68
	|-Dictionary.ValueCollection.Enumerator<CompStatsInfo, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF52FB4 Offset: 0xF52FB4 VA: 0xF52FB4
	|-Dictionary.ValueCollection.Enumerator<XPathNodeRef, XPathNodeRef>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34158 Offset: 0xF34158 VA: 0xF34158
	|-Dictionary.ValueCollection.Enumerator<BSYMMGR.TypeArrayKey, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF341A0 Offset: 0xF341A0 VA: 0xF341A0
	|-Dictionary.ValueCollection.Enumerator<KeyPair<object, object>, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF341EC Offset: 0xF341EC VA: 0xF341EC
	|-Dictionary.ValueCollection.Enumerator<byte, CupWeekNumInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34234 Offset: 0xF34234 VA: 0xF34234
	|-Dictionary.ValueCollection.Enumerator<byte, bool>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3427C Offset: 0xF3427C VA: 0xF3427C
	|-Dictionary.ValueCollection.Enumerator<byte, byte>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF342C4 Offset: 0xF342C4 VA: 0xF342C4
	|-Dictionary.ValueCollection.Enumerator<byte, int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3430C Offset: 0xF3430C VA: 0xF3430C
	|-Dictionary.ValueCollection.Enumerator<byte, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34354 Offset: 0xF34354 VA: 0xF34354
	|-Dictionary.ValueCollection.Enumerator<byte, float>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3439C Offset: 0xF3439C VA: 0xF3439C
	|-Dictionary.ValueCollection.Enumerator<KeyValuePair<object, object>, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF343E4 Offset: 0xF343E4 VA: 0xF343E4
	|-Dictionary.ValueCollection.Enumerator<DateTime, int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3442C Offset: 0xF3442C VA: 0xF3442C
	|-Dictionary.ValueCollection.Enumerator<double, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34474 Offset: 0xF34474 VA: 0xF34474
	|-Dictionary.ValueCollection.Enumerator<Guid, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF344BC Offset: 0xF344BC VA: 0xF344BC
	|-Dictionary.ValueCollection.Enumerator<short, byte>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34504 Offset: 0xF34504 VA: 0xF34504
	|-Dictionary.ValueCollection.Enumerator<short, DateTime>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3454C Offset: 0xF3454C VA: 0xF3454C
	|-Dictionary.ValueCollection.Enumerator<short, double>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34594 Offset: 0xF34594 VA: 0xF34594
	|-Dictionary.ValueCollection.Enumerator<short, short>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF345DC Offset: 0xF345DC VA: 0xF345DC
	|-Dictionary.ValueCollection.Enumerator<short, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34624 Offset: 0xF34624 VA: 0xF34624
	|-Dictionary.ValueCollection.Enumerator<short, float>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3466C Offset: 0xF3466C VA: 0xF3466C
	|-Dictionary.ValueCollection.Enumerator<int, bool>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF346B4 Offset: 0xF346B4 VA: 0xF346B4
	|-Dictionary.ValueCollection.Enumerator<int, byte>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF346FC Offset: 0xF346FC VA: 0xF346FC
	|-Dictionary.ValueCollection.Enumerator<int, char>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34748 Offset: 0xF34748 VA: 0xF34748
	|-Dictionary.ValueCollection.Enumerator<int, KeyValuePair<object, float>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34790 Offset: 0xF34790 VA: 0xF34790
	|-Dictionary.ValueCollection.Enumerator<int, DateTime>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF347D8 Offset: 0xF347D8 VA: 0xF347D8
	|-Dictionary.ValueCollection.Enumerator<int, double>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34820 Offset: 0xF34820 VA: 0xF34820
	|-Dictionary.ValueCollection.Enumerator<int, short>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34868 Offset: 0xF34868 VA: 0xF34868
	|-Dictionary.ValueCollection.Enumerator<int, int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF348B0 Offset: 0xF348B0 VA: 0xF348B0
	|-Dictionary.ValueCollection.Enumerator<int, Int32Enum>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF348F8 Offset: 0xF348F8 VA: 0xF348F8
	|-Dictionary.ValueCollection.Enumerator<int, long>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34940 Offset: 0xF34940 VA: 0xF34940
	|-Dictionary.ValueCollection.Enumerator<int, IntPtr>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34988 Offset: 0xF34988 VA: 0xF34988
	|-Dictionary.ValueCollection.Enumerator<int, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF349D0 Offset: 0xF349D0 VA: 0xF349D0
	|-Dictionary.ValueCollection.Enumerator<int, float>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34A20 Offset: 0xF34A20 VA: 0xF34A20
	|-Dictionary.ValueCollection.Enumerator<int, Vector3>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34A68 Offset: 0xF34A68 VA: 0xF34A68
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, bool>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34AB0 Offset: 0xF34AB0 VA: 0xF34AB0
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, double>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34AF8 Offset: 0xF34AF8 VA: 0xF34AF8
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34B40 Offset: 0xF34B40 VA: 0xF34B40
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, Int32Enum>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34B88 Offset: 0xF34B88 VA: 0xF34B88
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34BD0 Offset: 0xF34BD0 VA: 0xF34BD0
	|-Dictionary.ValueCollection.Enumerator<Int32Enum, float>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34C18 Offset: 0xF34C18 VA: 0xF34C18
	|-Dictionary.ValueCollection.Enumerator<long, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34C60 Offset: 0xF34C60 VA: 0xF34C60
	|-Dictionary.ValueCollection.Enumerator<IntPtr, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34CB8 Offset: 0xF34CB8 VA: 0xF34CB8
	|-Dictionary.ValueCollection.Enumerator<object, ES2Header>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34D14 Offset: 0xF34D14 VA: 0xF34D14
	|-Dictionary.ValueCollection.Enumerator<object, ES2Tag>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34D60 Offset: 0xF34D60 VA: 0xF34D60
	|-Dictionary.ValueCollection.Enumerator<object, XPathNodeRef>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34DB0 Offset: 0xF34DB0 VA: 0xF34DB0
	|-Dictionary.ValueCollection.Enumerator<object, SQLiteConnection.IndexInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34DF8 Offset: 0xF34DF8 VA: 0xF34DF8
	|-Dictionary.ValueCollection.Enumerator<object, bool>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34E40 Offset: 0xF34E40 VA: 0xF34E40
	|-Dictionary.ValueCollection.Enumerator<object, byte>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34E8C Offset: 0xF34E8C VA: 0xF34E8C
	|-Dictionary.ValueCollection.Enumerator<object, Decimal>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34ED4 Offset: 0xF34ED4 VA: 0xF34ED4
	|-Dictionary.ValueCollection.Enumerator<object, double>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34F1C Offset: 0xF34F1C VA: 0xF34F1C
	|-Dictionary.ValueCollection.Enumerator<object, short>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34F64 Offset: 0xF34F64 VA: 0xF34F64
	|-Dictionary.ValueCollection.Enumerator<object, int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34FAC Offset: 0xF34FAC VA: 0xF34FAC
	|-Dictionary.ValueCollection.Enumerator<object, Int32Enum>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF34FF4 Offset: 0xF34FF4 VA: 0xF34FF4
	|-Dictionary.ValueCollection.Enumerator<object, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35040 Offset: 0xF35040 VA: 0xF35040
	|-Dictionary.ValueCollection.Enumerator<object, ResourceLocator>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35088 Offset: 0xF35088 VA: 0xF35088
	|-Dictionary.ValueCollection.Enumerator<object, float>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF350D0 Offset: 0xF350D0 VA: 0xF350D0
	|-Dictionary.ValueCollection.Enumerator<object, uint>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35118 Offset: 0xF35118 VA: 0xF35118
	|-Dictionary.ValueCollection.Enumerator<object, UInt32Enum>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35164 Offset: 0xF35164 VA: 0xF35164
	|-Dictionary.ValueCollection.Enumerator<object, Playable>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF351AC Offset: 0xF351AC VA: 0xF351AC
	|-Dictionary.ValueCollection.Enumerator<HandleRef, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF351F4 Offset: 0xF351F4 VA: 0xF351F4
	|-Dictionary.ValueCollection.Enumerator<float, int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3523C Offset: 0xF3523C VA: 0xF3523C
	|-Dictionary.ValueCollection.Enumerator<uint, int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35284 Offset: 0xF35284 VA: 0xF35284
	|-Dictionary.ValueCollection.Enumerator<uint, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF352CC Offset: 0xF352CC VA: 0xF352CC
	|-Dictionary.ValueCollection.Enumerator<ValueTuple<object, int>, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35314 Offset: 0xF35314 VA: 0xF35314
	|-Dictionary.ValueCollection.Enumerator<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3536C Offset: 0xF3536C VA: 0xF3536C
	|-Dictionary.ValueCollection.Enumerator<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF353C4 Offset: 0xF353C4 VA: 0xF353C4
	|-Dictionary.ValueCollection.Enumerator<Vector3, HalfEdgeMesh.Vertex>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35414 Offset: 0xF35414 VA: 0xF35414
	|-Dictionary.ValueCollection.Enumerator<Vector3, Vector3>.System.Collections.IEnumerator.Reset
	*/
}

// Namespace: System.Collections.Generic
