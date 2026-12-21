// namespace: (global)
// kind: class
// source: dump.cs lines 134108-136986

public sealed class Dictionary.ValueCollection<TKey, TValue> : ICollection<TValue>, IEnumerable<TValue>, IEnumerable, ICollection, IReadOnlyCollection<TValue> // TypeDefIndex: 1488
{
	// Fields
	private Dictionary<TKey, TValue> dictionary; // 0x0

	// Properties
	public int Count { get; }
	private bool System.Collections.Generic.ICollection<TValue>.IsReadOnly { get; }
	private object System.Collections.ICollection.SyncRoot { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(Dictionary<TKey, TValue> dictionary) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x180D640 Offset: 0x180D640 VA: 0x180D640
	|-Dictionary.ValueCollection<ChartSparseDataSource.KeyElement, double>..ctor
	|
	|-RVA: 0x180E05C Offset: 0x180E05C VA: 0x180E05C
	|-Dictionary.ValueCollection<ChartItemIndex, object>..ctor
	|
	|-RVA: 0x180EA3C Offset: 0x180EA3C VA: 0x180EA3C
	|-Dictionary.ValueCollection<DoubleVector3, KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x180F44C Offset: 0x180F44C VA: 0x180F44C
	|-Dictionary.ValueCollection<CompStatsInfo, object>..ctor
	|
	|-RVA: 0x180FE2C Offset: 0x180FE2C VA: 0x180FE2C
	|-Dictionary.ValueCollection<XPathNodeRef, XPathNodeRef>..ctor
	|
	|-RVA: 0x181083C Offset: 0x181083C VA: 0x181083C
	|-Dictionary.ValueCollection<BSYMMGR.TypeArrayKey, object>..ctor
	|
	|-RVA: 0x18111C8 Offset: 0x18111C8 VA: 0x18111C8
	|-Dictionary.ValueCollection<KeyPair<object, object>, object>..ctor
	|
	|-RVA: 0x1811B54 Offset: 0x1811B54 VA: 0x1811B54
	|-Dictionary.ValueCollection<byte, CupWeekNumInfo>..ctor
	|
	|-RVA: 0x2452128 Offset: 0x2452128 VA: 0x2452128
	|-Dictionary.ValueCollection<byte, bool>..ctor
	|
	|-RVA: 0x2452B48 Offset: 0x2452B48 VA: 0x2452B48
	|-Dictionary.ValueCollection<byte, byte>..ctor
	|
	|-RVA: 0x2453564 Offset: 0x2453564 VA: 0x2453564
	|-Dictionary.ValueCollection<byte, int>..ctor
	|
	|-RVA: 0x2453F80 Offset: 0x2453F80 VA: 0x2453F80
	|-Dictionary.ValueCollection<byte, object>..ctor
	|
	|-RVA: 0x2454960 Offset: 0x2454960 VA: 0x2454960
	|-Dictionary.ValueCollection<byte, float>..ctor
	|
	|-RVA: 0x245537C Offset: 0x245537C VA: 0x245537C
	|-Dictionary.ValueCollection<KeyValuePair<object, object>, object>..ctor
	|
	|-RVA: 0x2455D5C Offset: 0x2455D5C VA: 0x2455D5C
	|-Dictionary.ValueCollection<DateTime, int>..ctor
	|
	|-RVA: 0x2456778 Offset: 0x2456778 VA: 0x2456778
	|-Dictionary.ValueCollection<double, object>..ctor
	|
	|-RVA: 0x2457158 Offset: 0x2457158 VA: 0x2457158
	|-Dictionary.ValueCollection<Guid, object>..ctor
	|
	|-RVA: 0x2457B38 Offset: 0x2457B38 VA: 0x2457B38
	|-Dictionary.ValueCollection<short, byte>..ctor
	|
	|-RVA: 0x2458554 Offset: 0x2458554 VA: 0x2458554
	|-Dictionary.ValueCollection<short, DateTime>..ctor
	|
	|-RVA: 0x2458F70 Offset: 0x2458F70 VA: 0x2458F70
	|-Dictionary.ValueCollection<short, double>..ctor
	|
	|-RVA: 0x245998C Offset: 0x245998C VA: 0x245998C
	|-Dictionary.ValueCollection<short, short>..ctor
	|
	|-RVA: 0x245A3A8 Offset: 0x245A3A8 VA: 0x245A3A8
	|-Dictionary.ValueCollection<short, object>..ctor
	|
	|-RVA: 0x245AD88 Offset: 0x245AD88 VA: 0x245AD88
	|-Dictionary.ValueCollection<short, float>..ctor
	|
	|-RVA: 0x245B7A4 Offset: 0x245B7A4 VA: 0x245B7A4
	|-Dictionary.ValueCollection<int, bool>..ctor
	|
	|-RVA: 0x245C1C4 Offset: 0x245C1C4 VA: 0x245C1C4
	|-Dictionary.ValueCollection<int, byte>..ctor
	|
	|-RVA: 0x245CBE0 Offset: 0x245CBE0 VA: 0x245CBE0
	|-Dictionary.ValueCollection<int, char>..ctor
	|
	|-RVA: 0x245D5FC Offset: 0x245D5FC VA: 0x245D5FC
	|-Dictionary.ValueCollection<int, KeyValuePair<object, float>>..ctor
	|
	|-RVA: 0x245E00C Offset: 0x245E00C VA: 0x245E00C
	|-Dictionary.ValueCollection<int, DateTime>..ctor
	|
	|-RVA: 0x245EA28 Offset: 0x245EA28 VA: 0x245EA28
	|-Dictionary.ValueCollection<int, double>..ctor
	|
	|-RVA: 0x245F444 Offset: 0x245F444 VA: 0x245F444
	|-Dictionary.ValueCollection<int, short>..ctor
	|
	|-RVA: 0x245FE60 Offset: 0x245FE60 VA: 0x245FE60
	|-Dictionary.ValueCollection<int, int>..ctor
	|
	|-RVA: 0x246087C Offset: 0x246087C VA: 0x246087C
	|-Dictionary.ValueCollection<int, Int32Enum>..ctor
	|
	|-RVA: 0x2461298 Offset: 0x2461298 VA: 0x2461298
	|-Dictionary.ValueCollection<int, long>..ctor
	|
	|-RVA: 0x2461CB4 Offset: 0x2461CB4 VA: 0x2461CB4
	|-Dictionary.ValueCollection<int, IntPtr>..ctor
	|
	|-RVA: 0x24626D0 Offset: 0x24626D0 VA: 0x24626D0
	|-Dictionary.ValueCollection<int, object>..ctor
	|
	|-RVA: 0x24630B0 Offset: 0x24630B0 VA: 0x24630B0
	|-Dictionary.ValueCollection<int, float>..ctor
	|
	|-RVA: 0x2463ACC Offset: 0x2463ACC VA: 0x2463ACC
	|-Dictionary.ValueCollection<int, Vector3>..ctor
	|
	|-RVA: 0x24644F4 Offset: 0x24644F4 VA: 0x24644F4
	|-Dictionary.ValueCollection<Int32Enum, bool>..ctor
	|
	|-RVA: 0x2464F14 Offset: 0x2464F14 VA: 0x2464F14
	|-Dictionary.ValueCollection<Int32Enum, double>..ctor
	|
	|-RVA: 0x2465930 Offset: 0x2465930 VA: 0x2465930
	|-Dictionary.ValueCollection<Int32Enum, int>..ctor
	|
	|-RVA: 0x246634C Offset: 0x246634C VA: 0x246634C
	|-Dictionary.ValueCollection<Int32Enum, Int32Enum>..ctor
	|
	|-RVA: 0x2466D68 Offset: 0x2466D68 VA: 0x2466D68
	|-Dictionary.ValueCollection<Int32Enum, object>..ctor
	|
	|-RVA: 0x2467748 Offset: 0x2467748 VA: 0x2467748
	|-Dictionary.ValueCollection<Int32Enum, float>..ctor
	|
	|-RVA: 0x21BA1B4 Offset: 0x21BA1B4 VA: 0x21BA1B4
	|-Dictionary.ValueCollection<long, object>..ctor
	|
	|-RVA: 0x21BAB94 Offset: 0x21BAB94 VA: 0x21BAB94
	|-Dictionary.ValueCollection<IntPtr, object>..ctor
	|
	|-RVA: 0x21BB574 Offset: 0x21BB574 VA: 0x21BB574
	|-Dictionary.ValueCollection<object, ES2Header>..ctor
	|
	|-RVA: 0x21BC020 Offset: 0x21BC020 VA: 0x21BC020
	|-Dictionary.ValueCollection<object, ES2Tag>..ctor
	|
	|-RVA: 0x21BCAF0 Offset: 0x21BCAF0 VA: 0x21BCAF0
	|-Dictionary.ValueCollection<object, XPathNodeRef>..ctor
	|
	|-RVA: 0x21BD500 Offset: 0x21BD500 VA: 0x21BD500
	|-Dictionary.ValueCollection<object, SQLiteConnection.IndexInfo>..ctor
	|
	|-RVA: 0x21BDF74 Offset: 0x21BDF74 VA: 0x21BDF74
	|-Dictionary.ValueCollection<object, bool>..ctor
	|
	|-RVA: 0x21BE994 Offset: 0x21BE994 VA: 0x21BE994
	|-Dictionary.ValueCollection<object, byte>..ctor
	|
	|-RVA: 0x21BF3B0 Offset: 0x21BF3B0 VA: 0x21BF3B0
	|-Dictionary.ValueCollection<object, Decimal>..ctor
	|
	|-RVA: 0x21BFDC0 Offset: 0x21BFDC0 VA: 0x21BFDC0
	|-Dictionary.ValueCollection<object, double>..ctor
	|
	|-RVA: 0x21C07DC Offset: 0x21C07DC VA: 0x21C07DC
	|-Dictionary.ValueCollection<object, short>..ctor
	|
	|-RVA: 0x21C11F8 Offset: 0x21C11F8 VA: 0x21C11F8
	|-Dictionary.ValueCollection<object, int>..ctor
	|
	|-RVA: 0x21C1C14 Offset: 0x21C1C14 VA: 0x21C1C14
	|-Dictionary.ValueCollection<object, Int32Enum>..ctor
	|
	|-RVA: 0x21C2630 Offset: 0x21C2630 VA: 0x21C2630
	|-Dictionary.ValueCollection<object, object>..ctor
	|
	|-RVA: 0x21C3010 Offset: 0x21C3010 VA: 0x21C3010
	|-Dictionary.ValueCollection<object, ResourceLocator>..ctor
	|
	|-RVA: 0x21C3A20 Offset: 0x21C3A20 VA: 0x21C3A20
	|-Dictionary.ValueCollection<object, float>..ctor
	|
	|-RVA: 0x21C443C Offset: 0x21C443C VA: 0x21C443C
	|-Dictionary.ValueCollection<object, uint>..ctor
	|
	|-RVA: 0x21C4E58 Offset: 0x21C4E58 VA: 0x21C4E58
	|-Dictionary.ValueCollection<object, UInt32Enum>..ctor
	|
	|-RVA: 0x21C5874 Offset: 0x21C5874 VA: 0x21C5874
	|-Dictionary.ValueCollection<object, Playable>..ctor
	|
	|-RVA: 0x21C6284 Offset: 0x21C6284 VA: 0x21C6284
	|-Dictionary.ValueCollection<HandleRef, object>..ctor
	|
	|-RVA: 0x21C6C64 Offset: 0x21C6C64 VA: 0x21C6C64
	|-Dictionary.ValueCollection<float, int>..ctor
	|
	|-RVA: 0x21C7680 Offset: 0x21C7680 VA: 0x21C7680
	|-Dictionary.ValueCollection<uint, int>..ctor
	|
	|-RVA: 0x21C809C Offset: 0x21C809C VA: 0x21C809C
	|-Dictionary.ValueCollection<uint, object>..ctor
	|
	|-RVA: 0x21C8A7C Offset: 0x21C8A7C VA: 0x21C8A7C
	|-Dictionary.ValueCollection<ValueTuple<object, int>, object>..ctor
	|
	|-RVA: 0x21C945C Offset: 0x21C945C VA: 0x21C945C
	|-Dictionary.ValueCollection<TerrainUtility.TerrainMap.TileCoord, object>..ctor
	|
	|-RVA: 0x21C9E3C Offset: 0x21C9E3C VA: 0x21C9E3C
	|-Dictionary.ValueCollection<Vector2Int, HalfEdgeMesh.HalfEdge>..ctor
	|
	|-RVA: 0x21CA8E8 Offset: 0x21CA8E8 VA: 0x21CA8E8
	|-Dictionary.ValueCollection<Vector3, HalfEdgeMesh.Vertex>..ctor
	|
	|-RVA: 0x21CB394 Offset: 0x21CB394 VA: 0x21CB394
	|-Dictionary.ValueCollection<Vector3, Vector3>..ctor
	*/

	// RVA: -1 Offset: -1
	public Dictionary.ValueCollection.Enumerator<TKey, TValue> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x180E100 Offset: 0x180E100 VA: 0x180E100
	|-Dictionary.ValueCollection<ChartItemIndex, BarChart.BarObject>.GetEnumerator
	|-Dictionary.ValueCollection<ChartItemIndex, object>.GetEnumerator
	|
	|-RVA: 0x2466E0C Offset: 0x2466E0C VA: 0x2466E0C
	|-Dictionary.ValueCollection<ConcernType, ConcernsTrigger>.GetEnumerator
	|-Dictionary.ValueCollection<Int32Enum, object>.GetEnumerator
	|
	|-RVA: 0x2452BEC Offset: 0x2452BEC VA: 0x2452BEC
	|-Dictionary.ValueCollection<byte, byte>.GetEnumerator
	|
	|-RVA: 0x245A44C Offset: 0x245A44C VA: 0x245A44C
	|-Dictionary.ValueCollection<short, Club>.GetEnumerator
	|-Dictionary.ValueCollection<short, PlayerSquad>.GetEnumerator
	|-Dictionary.ValueCollection<short, List<TransferWindow>>.GetEnumerator
	|-Dictionary.ValueCollection<short, object>.GetEnumerator
	|
	|-RVA: 0x2462774 Offset: 0x2462774 VA: 0x2462774
	|-Dictionary.ValueCollection<int, ContinentalComp>.GetEnumerator
	|-Dictionary.ValueCollection<int, CountryData>.GetEnumerator
	|-Dictionary.ValueCollection<int, CupData>.GetEnumerator
	|-Dictionary.ValueCollection<int, LeagueData>.GetEnumerator
	|-Dictionary.ValueCollection<int, ManagerData>.GetEnumerator
	|-Dictionary.ValueCollection<int, PlayerData>.GetEnumerator
	|-Dictionary.ValueCollection<int, PointerEventData>.GetEnumerator
	|-Dictionary.ValueCollection<int, cPlayer>.GetEnumerator
	|-Dictionary.ValueCollection<int, object>.GetEnumerator
	|
	|-RVA: 0x245D6A0 Offset: 0x245D6A0 VA: 0x245D6A0
	|-Dictionary.ValueCollection<int, KeyValuePair<string, float>>.GetEnumerator
	|-Dictionary.ValueCollection<int, KeyValuePair<object, float>>.GetEnumerator
	|
	|-RVA: 0x2461D58 Offset: 0x2461D58 VA: 0x2461D58
	|-Dictionary.ValueCollection<int, IntPtr>.GetEnumerator
	|
	|-RVA: 0x21C26D4 Offset: 0x21C26D4 VA: 0x21C26D4
	|-Dictionary.ValueCollection<string, BillboardText>.GetEnumerator
	|-Dictionary.ValueCollection<string, BaseScrollableCategoryData>.GetEnumerator
	|-Dictionary.ValueCollection<string, Participant>.GetEnumerator
	|-Dictionary.ValueCollection<string, MultiplayerParticipant>.GetEnumerator
	|-Dictionary.ValueCollection<string, GraphAnimation.InnerAnimation>.GetEnumerator
	|-Dictionary.ValueCollection<string, TableMapping>.GetEnumerator
	|-Dictionary.ValueCollection<string, Dictionary<int, BillboardText>>.GetEnumerator
	|-Dictionary.ValueCollection<string, DtdParser.UndeclaredNotation>.GetEnumerator
	|-Dictionary.ValueCollection<string, SchemaNotation>.GetEnumerator
	|-Dictionary.ValueCollection<string, XmlSqlBinaryReader.NamespaceDecl>.GetEnumerator
	|-Dictionary.ValueCollection<string, GUIStyle>.GetEnumerator
	|-Dictionary.ValueCollection<XmlQualifiedName, SchemaAttDef>.GetEnumerator
	|-Dictionary.ValueCollection<XmlQualifiedName, SchemaElementDecl>.GetEnumerator
	|-Dictionary.ValueCollection<XmlQualifiedName, SchemaEntity>.GetEnumerator
	|-Dictionary.ValueCollection<object, object>.GetEnumerator
	|
	|-RVA: 0x180D6E4 Offset: 0x180D6E4 VA: 0x180D6E4
	|-Dictionary.ValueCollection<ChartSparseDataSource.KeyElement, double>.GetEnumerator
	|
	|-RVA: 0x180EAE0 Offset: 0x180EAE0 VA: 0x180EAE0
	|-Dictionary.ValueCollection<DoubleVector3, KeyValuePair<object, object>>.GetEnumerator
	|
	|-RVA: 0x180F4F0 Offset: 0x180F4F0 VA: 0x180F4F0
	|-Dictionary.ValueCollection<CompStatsInfo, object>.GetEnumerator
	|
	|-RVA: 0x180FED0 Offset: 0x180FED0 VA: 0x180FED0
	|-Dictionary.ValueCollection<XPathNodeRef, XPathNodeRef>.GetEnumerator
	|
	|-RVA: 0x18108E0 Offset: 0x18108E0 VA: 0x18108E0
	|-Dictionary.ValueCollection<BSYMMGR.TypeArrayKey, object>.GetEnumerator
	|
	|-RVA: 0x181126C Offset: 0x181126C VA: 0x181126C
	|-Dictionary.ValueCollection<KeyPair<object, object>, object>.GetEnumerator
	|
	|-RVA: 0x1811BF8 Offset: 0x1811BF8 VA: 0x1811BF8
	|-Dictionary.ValueCollection<byte, CupWeekNumInfo>.GetEnumerator
	|
	|-RVA: 0x24521CC Offset: 0x24521CC VA: 0x24521CC
	|-Dictionary.ValueCollection<byte, bool>.GetEnumerator
	|
	|-RVA: 0x2453608 Offset: 0x2453608 VA: 0x2453608
	|-Dictionary.ValueCollection<byte, int>.GetEnumerator
	|
	|-RVA: 0x2454024 Offset: 0x2454024 VA: 0x2454024
	|-Dictionary.ValueCollection<byte, object>.GetEnumerator
	|
	|-RVA: 0x2454A04 Offset: 0x2454A04 VA: 0x2454A04
	|-Dictionary.ValueCollection<byte, float>.GetEnumerator
	|
	|-RVA: 0x2455420 Offset: 0x2455420 VA: 0x2455420
	|-Dictionary.ValueCollection<KeyValuePair<object, object>, object>.GetEnumerator
	|
	|-RVA: 0x2455E00 Offset: 0x2455E00 VA: 0x2455E00
	|-Dictionary.ValueCollection<DateTime, int>.GetEnumerator
	|
	|-RVA: 0x245681C Offset: 0x245681C VA: 0x245681C
	|-Dictionary.ValueCollection<double, object>.GetEnumerator
	|
	|-RVA: 0x24571FC Offset: 0x24571FC VA: 0x24571FC
	|-Dictionary.ValueCollection<Guid, object>.GetEnumerator
	|
	|-RVA: 0x2457BDC Offset: 0x2457BDC VA: 0x2457BDC
	|-Dictionary.ValueCollection<short, byte>.GetEnumerator
	|
	|-RVA: 0x24585F8 Offset: 0x24585F8 VA: 0x24585F8
	|-Dictionary.ValueCollection<short, DateTime>.GetEnumerator
	|
	|-RVA: 0x2459014 Offset: 0x2459014 VA: 0x2459014
	|-Dictionary.ValueCollection<short, double>.GetEnumerator
	|
	|-RVA: 0x2459A30 Offset: 0x2459A30 VA: 0x2459A30
	|-Dictionary.ValueCollection<short, short>.GetEnumerator
	|
	|-RVA: 0x245AE2C Offset: 0x245AE2C VA: 0x245AE2C
	|-Dictionary.ValueCollection<short, float>.GetEnumerator
	|
	|-RVA: 0x245B848 Offset: 0x245B848 VA: 0x245B848
	|-Dictionary.ValueCollection<int, bool>.GetEnumerator
	|
	|-RVA: 0x245C268 Offset: 0x245C268 VA: 0x245C268
	|-Dictionary.ValueCollection<int, byte>.GetEnumerator
	|
	|-RVA: 0x245CC84 Offset: 0x245CC84 VA: 0x245CC84
	|-Dictionary.ValueCollection<int, char>.GetEnumerator
	|
	|-RVA: 0x245E0B0 Offset: 0x245E0B0 VA: 0x245E0B0
	|-Dictionary.ValueCollection<int, DateTime>.GetEnumerator
	|
	|-RVA: 0x245EACC Offset: 0x245EACC VA: 0x245EACC
	|-Dictionary.ValueCollection<int, double>.GetEnumerator
	|
	|-RVA: 0x245F4E8 Offset: 0x245F4E8 VA: 0x245F4E8
	|-Dictionary.ValueCollection<int, short>.GetEnumerator
	|
	|-RVA: 0x245FF04 Offset: 0x245FF04 VA: 0x245FF04
	|-Dictionary.ValueCollection<int, int>.GetEnumerator
	|
	|-RVA: 0x2460920 Offset: 0x2460920 VA: 0x2460920
	|-Dictionary.ValueCollection<int, Int32Enum>.GetEnumerator
	|
	|-RVA: 0x246133C Offset: 0x246133C VA: 0x246133C
	|-Dictionary.ValueCollection<int, long>.GetEnumerator
	|
	|-RVA: 0x2463154 Offset: 0x2463154 VA: 0x2463154
	|-Dictionary.ValueCollection<int, float>.GetEnumerator
	|
	|-RVA: 0x2463B70 Offset: 0x2463B70 VA: 0x2463B70
	|-Dictionary.ValueCollection<int, Vector3>.GetEnumerator
	|
	|-RVA: 0x2464598 Offset: 0x2464598 VA: 0x2464598
	|-Dictionary.ValueCollection<Int32Enum, bool>.GetEnumerator
	|
	|-RVA: 0x2464FB8 Offset: 0x2464FB8 VA: 0x2464FB8
	|-Dictionary.ValueCollection<Int32Enum, double>.GetEnumerator
	|
	|-RVA: 0x24659D4 Offset: 0x24659D4 VA: 0x24659D4
	|-Dictionary.ValueCollection<Int32Enum, int>.GetEnumerator
	|
	|-RVA: 0x24663F0 Offset: 0x24663F0 VA: 0x24663F0
	|-Dictionary.ValueCollection<Int32Enum, Int32Enum>.GetEnumerator
	|
	|-RVA: 0x24677EC Offset: 0x24677EC VA: 0x24677EC
	|-Dictionary.ValueCollection<Int32Enum, float>.GetEnumerator
	|
	|-RVA: 0x21BA258 Offset: 0x21BA258 VA: 0x21BA258
	|-Dictionary.ValueCollection<long, object>.GetEnumerator
	|
	|-RVA: 0x21BAC38 Offset: 0x21BAC38 VA: 0x21BAC38
	|-Dictionary.ValueCollection<IntPtr, object>.GetEnumerator
	|
	|-RVA: 0x21BB618 Offset: 0x21BB618 VA: 0x21BB618
	|-Dictionary.ValueCollection<object, ES2Header>.GetEnumerator
	|
	|-RVA: 0x21BC0C4 Offset: 0x21BC0C4 VA: 0x21BC0C4
	|-Dictionary.ValueCollection<object, ES2Tag>.GetEnumerator
	|
	|-RVA: 0x21BCB94 Offset: 0x21BCB94 VA: 0x21BCB94
	|-Dictionary.ValueCollection<object, XPathNodeRef>.GetEnumerator
	|
	|-RVA: 0x21BD5A4 Offset: 0x21BD5A4 VA: 0x21BD5A4
	|-Dictionary.ValueCollection<object, SQLiteConnection.IndexInfo>.GetEnumerator
	|
	|-RVA: 0x21BE018 Offset: 0x21BE018 VA: 0x21BE018
	|-Dictionary.ValueCollection<object, bool>.GetEnumerator
	|
	|-RVA: 0x21BEA38 Offset: 0x21BEA38 VA: 0x21BEA38
	|-Dictionary.ValueCollection<object, byte>.GetEnumerator
	|
	|-RVA: 0x21BF454 Offset: 0x21BF454 VA: 0x21BF454
	|-Dictionary.ValueCollection<object, Decimal>.GetEnumerator
	|
	|-RVA: 0x21BFE64 Offset: 0x21BFE64 VA: 0x21BFE64
	|-Dictionary.ValueCollection<object, double>.GetEnumerator
	|
	|-RVA: 0x21C0880 Offset: 0x21C0880 VA: 0x21C0880
	|-Dictionary.ValueCollection<object, short>.GetEnumerator
	|
	|-RVA: 0x21C129C Offset: 0x21C129C VA: 0x21C129C
	|-Dictionary.ValueCollection<object, int>.GetEnumerator
	|
	|-RVA: 0x21C1CB8 Offset: 0x21C1CB8 VA: 0x21C1CB8
	|-Dictionary.ValueCollection<object, Int32Enum>.GetEnumerator
	|
	|-RVA: 0x21C30B4 Offset: 0x21C30B4 VA: 0x21C30B4
	|-Dictionary.ValueCollection<object, ResourceLocator>.GetEnumerator
	|
	|-RVA: 0x21C3AC4 Offset: 0x21C3AC4 VA: 0x21C3AC4
	|-Dictionary.ValueCollection<object, float>.GetEnumerator
	|
	|-RVA: 0x21C44E0 Offset: 0x21C44E0 VA: 0x21C44E0
	|-Dictionary.ValueCollection<object, uint>.GetEnumerator
	|
	|-RVA: 0x21C4EFC Offset: 0x21C4EFC VA: 0x21C4EFC
	|-Dictionary.ValueCollection<object, UInt32Enum>.GetEnumerator
	|
	|-RVA: 0x21C5918 Offset: 0x21C5918 VA: 0x21C5918
	|-Dictionary.ValueCollection<object, Playable>.GetEnumerator
	|
	|-RVA: 0x21C6328 Offset: 0x21C6328 VA: 0x21C6328
	|-Dictionary.ValueCollection<HandleRef, object>.GetEnumerator
	|
	|-RVA: 0x21C6D08 Offset: 0x21C6D08 VA: 0x21C6D08
	|-Dictionary.ValueCollection<float, int>.GetEnumerator
	|
	|-RVA: 0x21C7724 Offset: 0x21C7724 VA: 0x21C7724
	|-Dictionary.ValueCollection<uint, int>.GetEnumerator
	|
	|-RVA: 0x21C8140 Offset: 0x21C8140 VA: 0x21C8140
	|-Dictionary.ValueCollection<uint, object>.GetEnumerator
	|
	|-RVA: 0x21C8B20 Offset: 0x21C8B20 VA: 0x21C8B20
	|-Dictionary.ValueCollection<ValueTuple<object, int>, object>.GetEnumerator
	|
	|-RVA: 0x21C9500 Offset: 0x21C9500 VA: 0x21C9500
	|-Dictionary.ValueCollection<TerrainUtility.TerrainMap.TileCoord, object>.GetEnumerator
	|
	|-RVA: 0x21C9EE0 Offset: 0x21C9EE0 VA: 0x21C9EE0
	|-Dictionary.ValueCollection<Vector2Int, HalfEdgeMesh.HalfEdge>.GetEnumerator
	|
	|-RVA: 0x21CA98C Offset: 0x21CA98C VA: 0x21CA98C
	|-Dictionary.ValueCollection<Vector3, HalfEdgeMesh.Vertex>.GetEnumerator
	|
	|-RVA: 0x21CB438 Offset: 0x21CB438 VA: 0x21CB438
	|-Dictionary.ValueCollection<Vector3, Vector3>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public void CopyTo(TValue[] array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x180D738 Offset: 0x180D738 VA: 0x180D738
	|-Dictionary.ValueCollection<ChartSparseDataSource.KeyElement, double>.CopyTo
	|
	|-RVA: 0x180E154 Offset: 0x180E154 VA: 0x180E154
	|-Dictionary.ValueCollection<ChartItemIndex, object>.CopyTo
	|
	|-RVA: 0x180EB30 Offset: 0x180EB30 VA: 0x180EB30
	|-Dictionary.ValueCollection<DoubleVector3, KeyValuePair<object, object>>.CopyTo
	|
	|-RVA: 0x180F544 Offset: 0x180F544 VA: 0x180F544
	|-Dictionary.ValueCollection<CompStatsInfo, object>.CopyTo
	|
	|-RVA: 0x180FF20 Offset: 0x180FF20 VA: 0x180FF20
	|-Dictionary.ValueCollection<XPathNodeRef, XPathNodeRef>.CopyTo
	|
	|-RVA: 0x1810908 Offset: 0x1810908 VA: 0x1810908
	|-Dictionary.ValueCollection<BSYMMGR.TypeArrayKey, object>.CopyTo
	|
	|-RVA: 0x1811294 Offset: 0x1811294 VA: 0x1811294
	|-Dictionary.ValueCollection<KeyPair<object, object>, object>.CopyTo
	|
	|-RVA: 0x1811C20 Offset: 0x1811C20 VA: 0x1811C20
	|-Dictionary.ValueCollection<byte, CupWeekNumInfo>.CopyTo
	|
	|-RVA: 0x2452220 Offset: 0x2452220 VA: 0x2452220
	|-Dictionary.ValueCollection<byte, bool>.CopyTo
	|
	|-RVA: 0x2452C40 Offset: 0x2452C40 VA: 0x2452C40
	|-Dictionary.ValueCollection<byte, byte>.CopyTo
	|
	|-RVA: 0x245365C Offset: 0x245365C VA: 0x245365C
	|-Dictionary.ValueCollection<byte, int>.CopyTo
	|
	|-RVA: 0x2454078 Offset: 0x2454078 VA: 0x2454078
	|-Dictionary.ValueCollection<byte, object>.CopyTo
	|
	|-RVA: 0x2454A58 Offset: 0x2454A58 VA: 0x2454A58
	|-Dictionary.ValueCollection<byte, float>.CopyTo
	|
	|-RVA: 0x2455474 Offset: 0x2455474 VA: 0x2455474
	|-Dictionary.ValueCollection<KeyValuePair<object, object>, object>.CopyTo
	|
	|-RVA: 0x2455E54 Offset: 0x2455E54 VA: 0x2455E54
	|-Dictionary.ValueCollection<DateTime, int>.CopyTo
	|
	|-RVA: 0x2456870 Offset: 0x2456870 VA: 0x2456870
	|-Dictionary.ValueCollection<double, object>.CopyTo
	|
	|-RVA: 0x2457250 Offset: 0x2457250 VA: 0x2457250
	|-Dictionary.ValueCollection<Guid, object>.CopyTo
	|
	|-RVA: 0x2457C30 Offset: 0x2457C30 VA: 0x2457C30
	|-Dictionary.ValueCollection<short, byte>.CopyTo
	|
	|-RVA: 0x245864C Offset: 0x245864C VA: 0x245864C
	|-Dictionary.ValueCollection<short, DateTime>.CopyTo
	|
	|-RVA: 0x2459068 Offset: 0x2459068 VA: 0x2459068
	|-Dictionary.ValueCollection<short, double>.CopyTo
	|
	|-RVA: 0x2459A84 Offset: 0x2459A84 VA: 0x2459A84
	|-Dictionary.ValueCollection<short, short>.CopyTo
	|
	|-RVA: 0x245A4A0 Offset: 0x245A4A0 VA: 0x245A4A0
	|-Dictionary.ValueCollection<short, object>.CopyTo
	|
	|-RVA: 0x245AE80 Offset: 0x245AE80 VA: 0x245AE80
	|-Dictionary.ValueCollection<short, float>.CopyTo
	|
	|-RVA: 0x245B89C Offset: 0x245B89C VA: 0x245B89C
	|-Dictionary.ValueCollection<int, bool>.CopyTo
	|
	|-RVA: 0x245C2BC Offset: 0x245C2BC VA: 0x245C2BC
	|-Dictionary.ValueCollection<int, byte>.CopyTo
	|
	|-RVA: 0x245CCD8 Offset: 0x245CCD8 VA: 0x245CCD8
	|-Dictionary.ValueCollection<int, char>.CopyTo
	|
	|-RVA: 0x245D6F0 Offset: 0x245D6F0 VA: 0x245D6F0
	|-Dictionary.ValueCollection<int, KeyValuePair<object, float>>.CopyTo
	|
	|-RVA: 0x245E104 Offset: 0x245E104 VA: 0x245E104
	|-Dictionary.ValueCollection<int, DateTime>.CopyTo
	|
	|-RVA: 0x245EB20 Offset: 0x245EB20 VA: 0x245EB20
	|-Dictionary.ValueCollection<int, double>.CopyTo
	|
	|-RVA: 0x245F53C Offset: 0x245F53C VA: 0x245F53C
	|-Dictionary.ValueCollection<int, short>.CopyTo
	|
	|-RVA: 0x245FF58 Offset: 0x245FF58 VA: 0x245FF58
	|-Dictionary.ValueCollection<int, int>.CopyTo
	|
	|-RVA: 0x2460974 Offset: 0x2460974 VA: 0x2460974
	|-Dictionary.ValueCollection<int, Int32Enum>.CopyTo
	|
	|-RVA: 0x2461390 Offset: 0x2461390 VA: 0x2461390
	|-Dictionary.ValueCollection<int, long>.CopyTo
	|
	|-RVA: 0x2461DAC Offset: 0x2461DAC VA: 0x2461DAC
	|-Dictionary.ValueCollection<int, IntPtr>.CopyTo
	|
	|-RVA: 0x24627C8 Offset: 0x24627C8 VA: 0x24627C8
	|-Dictionary.ValueCollection<int, object>.CopyTo
	|
	|-RVA: 0x24631A8 Offset: 0x24631A8 VA: 0x24631A8
	|-Dictionary.ValueCollection<int, float>.CopyTo
	|
	|-RVA: 0x2463BC0 Offset: 0x2463BC0 VA: 0x2463BC0
	|-Dictionary.ValueCollection<int, Vector3>.CopyTo
	|
	|-RVA: 0x24645EC Offset: 0x24645EC VA: 0x24645EC
	|-Dictionary.ValueCollection<Int32Enum, bool>.CopyTo
	|
	|-RVA: 0x246500C Offset: 0x246500C VA: 0x246500C
	|-Dictionary.ValueCollection<Int32Enum, double>.CopyTo
	|
	|-RVA: 0x2465A28 Offset: 0x2465A28 VA: 0x2465A28
	|-Dictionary.ValueCollection<Int32Enum, int>.CopyTo
	|
	|-RVA: 0x2466444 Offset: 0x2466444 VA: 0x2466444
	|-Dictionary.ValueCollection<Int32Enum, Int32Enum>.CopyTo
	|
	|-RVA: 0x2466E60 Offset: 0x2466E60 VA: 0x2466E60
	|-Dictionary.ValueCollection<Int32Enum, object>.CopyTo
	|
	|-RVA: 0x2467840 Offset: 0x2467840 VA: 0x2467840
	|-Dictionary.ValueCollection<Int32Enum, float>.CopyTo
	|
	|-RVA: 0x21BA2AC Offset: 0x21BA2AC VA: 0x21BA2AC
	|-Dictionary.ValueCollection<long, object>.CopyTo
	|
	|-RVA: 0x21BAC8C Offset: 0x21BAC8C VA: 0x21BAC8C
	|-Dictionary.ValueCollection<IntPtr, object>.CopyTo
	|
	|-RVA: 0x21BB678 Offset: 0x21BB678 VA: 0x21BB678
	|-Dictionary.ValueCollection<object, ES2Header>.CopyTo
	|
	|-RVA: 0x21BC130 Offset: 0x21BC130 VA: 0x21BC130
	|-Dictionary.ValueCollection<object, ES2Tag>.CopyTo
	|
	|-RVA: 0x21BCBE4 Offset: 0x21BCBE4 VA: 0x21BCBE4
	|-Dictionary.ValueCollection<object, XPathNodeRef>.CopyTo
	|
	|-RVA: 0x21BD600 Offset: 0x21BD600 VA: 0x21BD600
	|-Dictionary.ValueCollection<object, SQLiteConnection.IndexInfo>.CopyTo
	|
	|-RVA: 0x21BE06C Offset: 0x21BE06C VA: 0x21BE06C
	|-Dictionary.ValueCollection<object, bool>.CopyTo
	|
	|-RVA: 0x21BEA8C Offset: 0x21BEA8C VA: 0x21BEA8C
	|-Dictionary.ValueCollection<object, byte>.CopyTo
	|
	|-RVA: 0x21BF4A4 Offset: 0x21BF4A4 VA: 0x21BF4A4
	|-Dictionary.ValueCollection<object, Decimal>.CopyTo
	|
	|-RVA: 0x21BFEB8 Offset: 0x21BFEB8 VA: 0x21BFEB8
	|-Dictionary.ValueCollection<object, double>.CopyTo
	|
	|-RVA: 0x21C08D4 Offset: 0x21C08D4 VA: 0x21C08D4
	|-Dictionary.ValueCollection<object, short>.CopyTo
	|
	|-RVA: 0x21C12F0 Offset: 0x21C12F0 VA: 0x21C12F0
	|-Dictionary.ValueCollection<object, int>.CopyTo
	|
	|-RVA: 0x21C1D0C Offset: 0x21C1D0C VA: 0x21C1D0C
	|-Dictionary.ValueCollection<object, Int32Enum>.CopyTo
	|
	|-RVA: 0x21C2728 Offset: 0x21C2728 VA: 0x21C2728
	|-Dictionary.ValueCollection<object, object>.CopyTo
	|-Dictionary.ValueCollection<string, PropertyDescriptor>.CopyTo
	|
	|-RVA: 0x21C3104 Offset: 0x21C3104 VA: 0x21C3104
	|-Dictionary.ValueCollection<object, ResourceLocator>.CopyTo
	|
	|-RVA: 0x21C3B18 Offset: 0x21C3B18 VA: 0x21C3B18
	|-Dictionary.ValueCollection<object, float>.CopyTo
	|
	|-RVA: 0x21C4534 Offset: 0x21C4534 VA: 0x21C4534
	|-Dictionary.ValueCollection<object, uint>.CopyTo
	|
	|-RVA: 0x21C4F50 Offset: 0x21C4F50 VA: 0x21C4F50
	|-Dictionary.ValueCollection<object, UInt32Enum>.CopyTo
	|
	|-RVA: 0x21C5968 Offset: 0x21C5968 VA: 0x21C5968
	|-Dictionary.ValueCollection<object, Playable>.CopyTo
	|
	|-RVA: 0x21C637C Offset: 0x21C637C VA: 0x21C637C
	|-Dictionary.ValueCollection<HandleRef, object>.CopyTo
	|
	|-RVA: 0x21C6D5C Offset: 0x21C6D5C VA: 0x21C6D5C
	|-Dictionary.ValueCollection<float, int>.CopyTo
	|
	|-RVA: 0x21C7778 Offset: 0x21C7778 VA: 0x21C7778
	|-Dictionary.ValueCollection<uint, int>.CopyTo
	|
	|-RVA: 0x21C8194 Offset: 0x21C8194 VA: 0x21C8194
	|-Dictionary.ValueCollection<uint, object>.CopyTo
	|
	|-RVA: 0x21C8B74 Offset: 0x21C8B74 VA: 0x21C8B74
	|-Dictionary.ValueCollection<ValueTuple<object, int>, object>.CopyTo
	|
	|-RVA: 0x21C9554 Offset: 0x21C9554 VA: 0x21C9554
	|-Dictionary.ValueCollection<TerrainUtility.TerrainMap.TileCoord, object>.CopyTo
	|
	|-RVA: 0x21C9F40 Offset: 0x21C9F40 VA: 0x21C9F40
	|-Dictionary.ValueCollection<Vector2Int, HalfEdgeMesh.HalfEdge>.CopyTo
	|
	|-RVA: 0x21CA9EC Offset: 0x21CA9EC VA: 0x21CA9EC
	|-Dictionary.ValueCollection<Vector3, HalfEdgeMesh.Vertex>.CopyTo
	|
	|-RVA: 0x21CB488 Offset: 0x21CB488 VA: 0x21CB488
	|-Dictionary.ValueCollection<Vector3, Vector3>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 16
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x180D91C Offset: 0x180D91C VA: 0x180D91C
	|-Dictionary.ValueCollection<ChartSparseDataSource.KeyElement, double>.get_Count
	|
	|-RVA: 0x180E338 Offset: 0x180E338 VA: 0x180E338
	|-Dictionary.ValueCollection<ChartItemIndex, object>.get_Count
	|
	|-RVA: 0x180ED14 Offset: 0x180ED14 VA: 0x180ED14
	|-Dictionary.ValueCollection<DoubleVector3, KeyValuePair<object, object>>.get_Count
	|
	|-RVA: 0x180F728 Offset: 0x180F728 VA: 0x180F728
	|-Dictionary.ValueCollection<CompStatsInfo, object>.get_Count
	|
	|-RVA: 0x1810104 Offset: 0x1810104 VA: 0x1810104
	|-Dictionary.ValueCollection<XPathNodeRef, XPathNodeRef>.get_Count
	|
	|-RVA: 0x1810AEC Offset: 0x1810AEC VA: 0x1810AEC
	|-Dictionary.ValueCollection<BSYMMGR.TypeArrayKey, object>.get_Count
	|
	|-RVA: 0x1811478 Offset: 0x1811478 VA: 0x1811478
	|-Dictionary.ValueCollection<KeyPair<object, object>, object>.get_Count
	|
	|-RVA: 0x1811E04 Offset: 0x1811E04 VA: 0x1811E04
	|-Dictionary.ValueCollection<byte, CupWeekNumInfo>.get_Count
	|
	|-RVA: 0x2452404 Offset: 0x2452404 VA: 0x2452404
	|-Dictionary.ValueCollection<byte, bool>.get_Count
	|
	|-RVA: 0x2452E24 Offset: 0x2452E24 VA: 0x2452E24
	|-Dictionary.ValueCollection<byte, byte>.get_Count
	|
	|-RVA: 0x2453840 Offset: 0x2453840 VA: 0x2453840
	|-Dictionary.ValueCollection<byte, int>.get_Count
	|
	|-RVA: 0x245425C Offset: 0x245425C VA: 0x245425C
	|-Dictionary.ValueCollection<byte, object>.get_Count
	|
	|-RVA: 0x2454C3C Offset: 0x2454C3C VA: 0x2454C3C
	|-Dictionary.ValueCollection<byte, float>.get_Count
	|
	|-RVA: 0x2455658 Offset: 0x2455658 VA: 0x2455658
	|-Dictionary.ValueCollection<KeyValuePair<object, object>, object>.get_Count
	|
	|-RVA: 0x2456038 Offset: 0x2456038 VA: 0x2456038
	|-Dictionary.ValueCollection<DateTime, int>.get_Count
	|
	|-RVA: 0x2456A54 Offset: 0x2456A54 VA: 0x2456A54
	|-Dictionary.ValueCollection<double, object>.get_Count
	|
	|-RVA: 0x2457434 Offset: 0x2457434 VA: 0x2457434
	|-Dictionary.ValueCollection<Guid, object>.get_Count
	|
	|-RVA: 0x2457E14 Offset: 0x2457E14 VA: 0x2457E14
	|-Dictionary.ValueCollection<short, byte>.get_Count
	|
	|-RVA: 0x2458830 Offset: 0x2458830 VA: 0x2458830
	|-Dictionary.ValueCollection<short, DateTime>.get_Count
	|
	|-RVA: 0x245924C Offset: 0x245924C VA: 0x245924C
	|-Dictionary.ValueCollection<short, double>.get_Count
	|
	|-RVA: 0x2459C68 Offset: 0x2459C68 VA: 0x2459C68
	|-Dictionary.ValueCollection<short, short>.get_Count
	|
	|-RVA: 0x245A684 Offset: 0x245A684 VA: 0x245A684
	|-Dictionary.ValueCollection<short, object>.get_Count
	|
	|-RVA: 0x245B064 Offset: 0x245B064 VA: 0x245B064
	|-Dictionary.ValueCollection<short, float>.get_Count
	|
	|-RVA: 0x245BA80 Offset: 0x245BA80 VA: 0x245BA80
	|-Dictionary.ValueCollection<int, bool>.get_Count
	|
	|-RVA: 0x245C4A0 Offset: 0x245C4A0 VA: 0x245C4A0
	|-Dictionary.ValueCollection<int, byte>.get_Count
	|
	|-RVA: 0x245CEBC Offset: 0x245CEBC VA: 0x245CEBC
	|-Dictionary.ValueCollection<int, char>.get_Count
	|
	|-RVA: 0x245D8D4 Offset: 0x245D8D4 VA: 0x245D8D4
	|-Dictionary.ValueCollection<int, KeyValuePair<object, float>>.get_Count
	|
	|-RVA: 0x245E2E8 Offset: 0x245E2E8 VA: 0x245E2E8
	|-Dictionary.ValueCollection<int, DateTime>.get_Count
	|
	|-RVA: 0x245ED04 Offset: 0x245ED04 VA: 0x245ED04
	|-Dictionary.ValueCollection<int, double>.get_Count
	|
	|-RVA: 0x245F720 Offset: 0x245F720 VA: 0x245F720
	|-Dictionary.ValueCollection<int, short>.get_Count
	|
	|-RVA: 0x246013C Offset: 0x246013C VA: 0x246013C
	|-Dictionary.ValueCollection<int, int>.get_Count
	|
	|-RVA: 0x2460B58 Offset: 0x2460B58 VA: 0x2460B58
	|-Dictionary.ValueCollection<int, Int32Enum>.get_Count
	|
	|-RVA: 0x2461574 Offset: 0x2461574 VA: 0x2461574
	|-Dictionary.ValueCollection<int, long>.get_Count
	|
	|-RVA: 0x2461F90 Offset: 0x2461F90 VA: 0x2461F90
	|-Dictionary.ValueCollection<int, IntPtr>.get_Count
	|
	|-RVA: 0x24629AC Offset: 0x24629AC VA: 0x24629AC
	|-Dictionary.ValueCollection<int, object>.get_Count
	|
	|-RVA: 0x246338C Offset: 0x246338C VA: 0x246338C
	|-Dictionary.ValueCollection<int, float>.get_Count
	|
	|-RVA: 0x2463DB4 Offset: 0x2463DB4 VA: 0x2463DB4
	|-Dictionary.ValueCollection<int, Vector3>.get_Count
	|
	|-RVA: 0x24647D0 Offset: 0x24647D0 VA: 0x24647D0
	|-Dictionary.ValueCollection<Int32Enum, bool>.get_Count
	|
	|-RVA: 0x24651F0 Offset: 0x24651F0 VA: 0x24651F0
	|-Dictionary.ValueCollection<Int32Enum, double>.get_Count
	|
	|-RVA: 0x2465C0C Offset: 0x2465C0C VA: 0x2465C0C
	|-Dictionary.ValueCollection<Int32Enum, int>.get_Count
	|
	|-RVA: 0x2466628 Offset: 0x2466628 VA: 0x2466628
	|-Dictionary.ValueCollection<Int32Enum, Int32Enum>.get_Count
	|
	|-RVA: 0x2467044 Offset: 0x2467044 VA: 0x2467044
	|-Dictionary.ValueCollection<Int32Enum, object>.get_Count
	|
	|-RVA: 0x2467A24 Offset: 0x2467A24 VA: 0x2467A24
	|-Dictionary.ValueCollection<Int32Enum, float>.get_Count
	|
	|-RVA: 0x21BA490 Offset: 0x21BA490 VA: 0x21BA490
	|-Dictionary.ValueCollection<long, object>.get_Count
	|
	|-RVA: 0x21BAE70 Offset: 0x21BAE70 VA: 0x21BAE70
	|-Dictionary.ValueCollection<IntPtr, object>.get_Count
	|
	|-RVA: 0x21BB884 Offset: 0x21BB884 VA: 0x21BB884
	|-Dictionary.ValueCollection<object, ES2Header>.get_Count
	|
	|-RVA: 0x21BC33C Offset: 0x21BC33C VA: 0x21BC33C
	|-Dictionary.ValueCollection<object, ES2Tag>.get_Count
	|
	|-RVA: 0x21BCDC8 Offset: 0x21BCDC8 VA: 0x21BCDC8
	|-Dictionary.ValueCollection<object, XPathNodeRef>.get_Count
	|
	|-RVA: 0x21BD7F8 Offset: 0x21BD7F8 VA: 0x21BD7F8
	|-Dictionary.ValueCollection<object, SQLiteConnection.IndexInfo>.get_Count
	|
	|-RVA: 0x21BE250 Offset: 0x21BE250 VA: 0x21BE250
	|-Dictionary.ValueCollection<object, bool>.get_Count
	|
	|-RVA: 0x21BEC70 Offset: 0x21BEC70 VA: 0x21BEC70
	|-Dictionary.ValueCollection<object, byte>.get_Count
	|
	|-RVA: 0x21BF688 Offset: 0x21BF688 VA: 0x21BF688
	|-Dictionary.ValueCollection<object, Decimal>.get_Count
	|
	|-RVA: 0x21C009C Offset: 0x21C009C VA: 0x21C009C
	|-Dictionary.ValueCollection<object, double>.get_Count
	|
	|-RVA: 0x21C0AB8 Offset: 0x21C0AB8 VA: 0x21C0AB8
	|-Dictionary.ValueCollection<object, short>.get_Count
	|
	|-RVA: 0x21C14D4 Offset: 0x21C14D4 VA: 0x21C14D4
	|-Dictionary.ValueCollection<object, int>.get_Count
	|
	|-RVA: 0x21C1EF0 Offset: 0x21C1EF0 VA: 0x21C1EF0
	|-Dictionary.ValueCollection<object, Int32Enum>.get_Count
	|
	|-RVA: 0x21C290C Offset: 0x21C290C VA: 0x21C290C
	|-Dictionary.ValueCollection<object, object>.get_Count
	|-Dictionary.ValueCollection<string, CareerEntryList>.get_Count
	|
	|-RVA: 0x21C32E8 Offset: 0x21C32E8 VA: 0x21C32E8
	|-Dictionary.ValueCollection<object, ResourceLocator>.get_Count
	|
	|-RVA: 0x21C3CFC Offset: 0x21C3CFC VA: 0x21C3CFC
	|-Dictionary.ValueCollection<object, float>.get_Count
	|
	|-RVA: 0x21C4718 Offset: 0x21C4718 VA: 0x21C4718
	|-Dictionary.ValueCollection<object, uint>.get_Count
	|
	|-RVA: 0x21C5134 Offset: 0x21C5134 VA: 0x21C5134
	|-Dictionary.ValueCollection<object, UInt32Enum>.get_Count
	|
	|-RVA: 0x21C5B4C Offset: 0x21C5B4C VA: 0x21C5B4C
	|-Dictionary.ValueCollection<object, Playable>.get_Count
	|
	|-RVA: 0x21C6560 Offset: 0x21C6560 VA: 0x21C6560
	|-Dictionary.ValueCollection<HandleRef, object>.get_Count
	|
	|-RVA: 0x21C6F40 Offset: 0x21C6F40 VA: 0x21C6F40
	|-Dictionary.ValueCollection<float, int>.get_Count
	|
	|-RVA: 0x21C795C Offset: 0x21C795C VA: 0x21C795C
	|-Dictionary.ValueCollection<uint, int>.get_Count
	|
	|-RVA: 0x21C8378 Offset: 0x21C8378 VA: 0x21C8378
	|-Dictionary.ValueCollection<uint, object>.get_Count
	|
	|-RVA: 0x21C8D58 Offset: 0x21C8D58 VA: 0x21C8D58
	|-Dictionary.ValueCollection<ValueTuple<object, int>, object>.get_Count
	|
	|-RVA: 0x21C9738 Offset: 0x21C9738 VA: 0x21C9738
	|-Dictionary.ValueCollection<TerrainUtility.TerrainMap.TileCoord, object>.get_Count
	|
	|-RVA: 0x21CA14C Offset: 0x21CA14C VA: 0x21CA14C
	|-Dictionary.ValueCollection<Vector2Int, HalfEdgeMesh.HalfEdge>.get_Count
	|
	|-RVA: 0x21CABF8 Offset: 0x21CABF8 VA: 0x21CABF8
	|-Dictionary.ValueCollection<Vector3, HalfEdgeMesh.Vertex>.get_Count
	|
	|-RVA: 0x21CB67C Offset: 0x21CB67C VA: 0x21CB67C
	|-Dictionary.ValueCollection<Vector3, Vector3>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private bool System.Collections.Generic.ICollection<TValue>.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x180D944 Offset: 0x180D944 VA: 0x180D944
	|-Dictionary.ValueCollection<ChartSparseDataSource.KeyElement, double>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x180E360 Offset: 0x180E360 VA: 0x180E360
	|-Dictionary.ValueCollection<ChartItemIndex, object>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x180ED3C Offset: 0x180ED3C VA: 0x180ED3C
	|-Dictionary.ValueCollection<DoubleVector3, KeyValuePair<object, object>>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x180F750 Offset: 0x180F750 VA: 0x180F750
	|-Dictionary.ValueCollection<CompStatsInfo, object>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x181012C Offset: 0x181012C VA: 0x181012C
	|-Dictionary.ValueCollection<XPathNodeRef, XPathNodeRef>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x1810B14 Offset: 0x1810B14 VA: 0x1810B14
	|-Dictionary.ValueCollection<BSYMMGR.TypeArrayKey, object>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x18114A0 Offset: 0x18114A0 VA: 0x18114A0
	|-Dictionary.ValueCollection<KeyPair<object, object>, object>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x1811E2C Offset: 0x1811E2C VA: 0x1811E2C
	|-Dictionary.ValueCollection<byte, CupWeekNumInfo>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x245242C Offset: 0x245242C VA: 0x245242C
	|-Dictionary.ValueCollection<byte, bool>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x2452E4C Offset: 0x2452E4C VA: 0x2452E4C
	|-Dictionary.ValueCollection<byte, byte>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x2453868 Offset: 0x2453868 VA: 0x2453868
	|-Dictionary.ValueCollection<byte, int>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x2454284 Offset: 0x2454284 VA: 0x2454284
	|-Dictionary.ValueCollection<byte, object>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x2454C64 Offset: 0x2454C64 VA: 0x2454C64
	|-Dictionary.ValueCollection<byte, float>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x2455680 Offset: 0x2455680 VA: 0x2455680
	|-Dictionary.ValueCollection<KeyValuePair<object, object>, object>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x2456060 Offset: 0x2456060 VA: 0x2456060
	|-Dictionary.ValueCollection<DateTime, int>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x2456A7C Offset: 0x2456A7C VA: 0x2456A7C
	|-Dictionary.ValueCollection<double, object>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x245745C Offset: 0x245745C VA: 0x245745C
	|-Dictionary.ValueCollection<Guid, object>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x2457E3C Offset: 0x2457E3C VA: 0x2457E3C
	|-Dictionary.ValueCollection<short, byte>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x2458858 Offset: 0x2458858 VA: 0x2458858
	|-Dictionary.ValueCollection<short, DateTime>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x2459274 Offset: 0x2459274 VA: 0x2459274
	|-Dictionary.ValueCollection<short, double>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x2459C90 Offset: 0x2459C90 VA: 0x2459C90
	|-Dictionary.ValueCollection<short, short>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x245A6AC Offset: 0x245A6AC VA: 0x245A6AC
	|-Dictionary.ValueCollection<short, object>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x245B08C Offset: 0x245B08C VA: 0x245B08C
	|-Dictionary.ValueCollection<short, float>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x245BAA8 Offset: 0x245BAA8 VA: 0x245BAA8
	|-Dictionary.ValueCollection<int, bool>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x245C4C8 Offset: 0x245C4C8 VA: 0x245C4C8
	|-Dictionary.ValueCollection<int, byte>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x245CEE4 Offset: 0x245CEE4 VA: 0x245CEE4
	|-Dictionary.ValueCollection<int, char>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x245D8FC Offset: 0x245D8FC VA: 0x245D8FC
	|-Dictionary.ValueCollection<int, KeyValuePair<object, float>>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x245E310 Offset: 0x245E310 VA: 0x245E310
	|-Dictionary.ValueCollection<int, DateTime>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x245ED2C Offset: 0x245ED2C VA: 0x245ED2C
	|-Dictionary.ValueCollection<int, double>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x245F748 Offset: 0x245F748 VA: 0x245F748
	|-Dictionary.ValueCollection<int, short>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x2460164 Offset: 0x2460164 VA: 0x2460164
	|-Dictionary.ValueCollection<int, int>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x2460B80 Offset: 0x2460B80 VA: 0x2460B80
	|-Dictionary.ValueCollection<int, Int32Enum>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x246159C Offset: 0x246159C VA: 0x246159C
	|-Dictionary.ValueCollection<int, long>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x2461FB8 Offset: 0x2461FB8 VA: 0x2461FB8
	|-Dictionary.ValueCollection<int, IntPtr>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x24629D4 Offset: 0x24629D4 VA: 0x24629D4
	|-Dictionary.ValueCollection<int, object>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x24633B4 Offset: 0x24633B4 VA: 0x24633B4
	|-Dictionary.ValueCollection<int, float>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x2463DDC Offset: 0x2463DDC VA: 0x2463DDC
	|-Dictionary.ValueCollection<int, Vector3>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x24647F8 Offset: 0x24647F8 VA: 0x24647F8
	|-Dictionary.ValueCollection<Int32Enum, bool>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x2465218 Offset: 0x2465218 VA: 0x2465218
	|-Dictionary.ValueCollection<Int32Enum, double>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x2465C34 Offset: 0x2465C34 VA: 0x2465C34
	|-Dictionary.ValueCollection<Int32Enum, int>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x2466650 Offset: 0x2466650 VA: 0x2466650
	|-Dictionary.ValueCollection<Int32Enum, Int32Enum>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x246706C Offset: 0x246706C VA: 0x246706C
	|-Dictionary.ValueCollection<Int32Enum, object>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x2467A4C Offset: 0x2467A4C VA: 0x2467A4C
	|-Dictionary.ValueCollection<Int32Enum, float>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x21BA4B8 Offset: 0x21BA4B8 VA: 0x21BA4B8
	|-Dictionary.ValueCollection<long, object>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x21BAE98 Offset: 0x21BAE98 VA: 0x21BAE98
	|-Dictionary.ValueCollection<IntPtr, object>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x21BB8AC Offset: 0x21BB8AC VA: 0x21BB8AC
	|-Dictionary.ValueCollection<object, ES2Header>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x21BC364 Offset: 0x21BC364 VA: 0x21BC364
	|-Dictionary.ValueCollection<object, ES2Tag>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x21BCDF0 Offset: 0x21BCDF0 VA: 0x21BCDF0
	|-Dictionary.ValueCollection<object, XPathNodeRef>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x21BD820 Offset: 0x21BD820 VA: 0x21BD820
	|-Dictionary.ValueCollection<object, SQLiteConnection.IndexInfo>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x21BE278 Offset: 0x21BE278 VA: 0x21BE278
	|-Dictionary.ValueCollection<object, bool>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x21BEC98 Offset: 0x21BEC98 VA: 0x21BEC98
	|-Dictionary.ValueCollection<object, byte>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x21BF6B0 Offset: 0x21BF6B0 VA: 0x21BF6B0
	|-Dictionary.ValueCollection<object, Decimal>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x21C00C4 Offset: 0x21C00C4 VA: 0x21C00C4
	|-Dictionary.ValueCollection<object, double>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x21C0AE0 Offset: 0x21C0AE0 VA: 0x21C0AE0
	|-Dictionary.ValueCollection<object, short>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x21C14FC Offset: 0x21C14FC VA: 0x21C14FC
	|-Dictionary.ValueCollection<object, int>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x21C1F18 Offset: 0x21C1F18 VA: 0x21C1F18
	|-Dictionary.ValueCollection<object, Int32Enum>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x21C2934 Offset: 0x21C2934 VA: 0x21C2934
	|-Dictionary.ValueCollection<object, object>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x21C3310 Offset: 0x21C3310 VA: 0x21C3310
	|-Dictionary.ValueCollection<object, ResourceLocator>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x21C3D24 Offset: 0x21C3D24 VA: 0x21C3D24
	|-Dictionary.ValueCollection<object, float>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x21C4740 Offset: 0x21C4740 VA: 0x21C4740
	|-Dictionary.ValueCollection<object, uint>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x21C515C Offset: 0x21C515C VA: 0x21C515C
	|-Dictionary.ValueCollection<object, UInt32Enum>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x21C5B74 Offset: 0x21C5B74 VA: 0x21C5B74
	|-Dictionary.ValueCollection<object, Playable>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x21C6588 Offset: 0x21C6588 VA: 0x21C6588
	|-Dictionary.ValueCollection<HandleRef, object>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x21C6F68 Offset: 0x21C6F68 VA: 0x21C6F68
	|-Dictionary.ValueCollection<float, int>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x21C7984 Offset: 0x21C7984 VA: 0x21C7984
	|-Dictionary.ValueCollection<uint, int>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x21C83A0 Offset: 0x21C83A0 VA: 0x21C83A0
	|-Dictionary.ValueCollection<uint, object>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x21C8D80 Offset: 0x21C8D80 VA: 0x21C8D80
	|-Dictionary.ValueCollection<ValueTuple<object, int>, object>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x21C9760 Offset: 0x21C9760 VA: 0x21C9760
	|-Dictionary.ValueCollection<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x21CA174 Offset: 0x21CA174 VA: 0x21CA174
	|-Dictionary.ValueCollection<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x21CAC20 Offset: 0x21CAC20 VA: 0x21CAC20
	|-Dictionary.ValueCollection<Vector3, HalfEdgeMesh.Vertex>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x21CB6A4 Offset: 0x21CB6A4 VA: 0x21CB6A4
	|-Dictionary.ValueCollection<Vector3, Vector3>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private void System.Collections.Generic.ICollection<TValue>.Add(TValue item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x180D94C Offset: 0x180D94C VA: 0x180D94C
	|-Dictionary.ValueCollection<ChartSparseDataSource.KeyElement, double>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x180E368 Offset: 0x180E368 VA: 0x180E368
	|-Dictionary.ValueCollection<ChartItemIndex, object>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x180ED44 Offset: 0x180ED44 VA: 0x180ED44
	|-Dictionary.ValueCollection<DoubleVector3, KeyValuePair<object, object>>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x180F758 Offset: 0x180F758 VA: 0x180F758
	|-Dictionary.ValueCollection<CompStatsInfo, object>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x1810134 Offset: 0x1810134 VA: 0x1810134
	|-Dictionary.ValueCollection<XPathNodeRef, XPathNodeRef>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x1810B1C Offset: 0x1810B1C VA: 0x1810B1C
	|-Dictionary.ValueCollection<BSYMMGR.TypeArrayKey, object>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x18114A8 Offset: 0x18114A8 VA: 0x18114A8
	|-Dictionary.ValueCollection<KeyPair<object, object>, object>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x1811E34 Offset: 0x1811E34 VA: 0x1811E34
	|-Dictionary.ValueCollection<byte, CupWeekNumInfo>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x2452434 Offset: 0x2452434 VA: 0x2452434
	|-Dictionary.ValueCollection<byte, bool>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x2452E54 Offset: 0x2452E54 VA: 0x2452E54
	|-Dictionary.ValueCollection<byte, byte>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x2453870 Offset: 0x2453870 VA: 0x2453870
	|-Dictionary.ValueCollection<byte, int>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x245428C Offset: 0x245428C VA: 0x245428C
	|-Dictionary.ValueCollection<byte, object>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x2454C6C Offset: 0x2454C6C VA: 0x2454C6C
	|-Dictionary.ValueCollection<byte, float>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x2455688 Offset: 0x2455688 VA: 0x2455688
	|-Dictionary.ValueCollection<KeyValuePair<object, object>, object>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x2456068 Offset: 0x2456068 VA: 0x2456068
	|-Dictionary.ValueCollection<DateTime, int>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x2456A84 Offset: 0x2456A84 VA: 0x2456A84
	|-Dictionary.ValueCollection<double, object>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x2457464 Offset: 0x2457464 VA: 0x2457464
	|-Dictionary.ValueCollection<Guid, object>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x2457E44 Offset: 0x2457E44 VA: 0x2457E44
	|-Dictionary.ValueCollection<short, byte>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x2458860 Offset: 0x2458860 VA: 0x2458860
	|-Dictionary.ValueCollection<short, DateTime>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x245927C Offset: 0x245927C VA: 0x245927C
	|-Dictionary.ValueCollection<short, double>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x2459C98 Offset: 0x2459C98 VA: 0x2459C98
	|-Dictionary.ValueCollection<short, short>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x245A6B4 Offset: 0x245A6B4 VA: 0x245A6B4
	|-Dictionary.ValueCollection<short, object>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x245B094 Offset: 0x245B094 VA: 0x245B094
	|-Dictionary.ValueCollection<short, float>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x245BAB0 Offset: 0x245BAB0 VA: 0x245BAB0
	|-Dictionary.ValueCollection<int, bool>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x245C4D0 Offset: 0x245C4D0 VA: 0x245C4D0
	|-Dictionary.ValueCollection<int, byte>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x245CEEC Offset: 0x245CEEC VA: 0x245CEEC
	|-Dictionary.ValueCollection<int, char>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x245D904 Offset: 0x245D904 VA: 0x245D904
	|-Dictionary.ValueCollection<int, KeyValuePair<object, float>>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x245E318 Offset: 0x245E318 VA: 0x245E318
	|-Dictionary.ValueCollection<int, DateTime>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x245ED34 Offset: 0x245ED34 VA: 0x245ED34
	|-Dictionary.ValueCollection<int, double>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x245F750 Offset: 0x245F750 VA: 0x245F750
	|-Dictionary.ValueCollection<int, short>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x246016C Offset: 0x246016C VA: 0x246016C
	|-Dictionary.ValueCollection<int, int>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x2460B88 Offset: 0x2460B88 VA: 0x2460B88
	|-Dictionary.ValueCollection<int, Int32Enum>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x24615A4 Offset: 0x24615A4 VA: 0x24615A4
	|-Dictionary.ValueCollection<int, long>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x2461FC0 Offset: 0x2461FC0 VA: 0x2461FC0
	|-Dictionary.ValueCollection<int, IntPtr>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x24629DC Offset: 0x24629DC VA: 0x24629DC
	|-Dictionary.ValueCollection<int, object>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x24633BC Offset: 0x24633BC VA: 0x24633BC
	|-Dictionary.ValueCollection<int, float>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x2463DE4 Offset: 0x2463DE4 VA: 0x2463DE4
	|-Dictionary.ValueCollection<int, Vector3>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x2464800 Offset: 0x2464800 VA: 0x2464800
	|-Dictionary.ValueCollection<Int32Enum, bool>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x2465220 Offset: 0x2465220 VA: 0x2465220
	|-Dictionary.ValueCollection<Int32Enum, double>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x2465C3C Offset: 0x2465C3C VA: 0x2465C3C
	|-Dictionary.ValueCollection<Int32Enum, int>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x2466658 Offset: 0x2466658 VA: 0x2466658
	|-Dictionary.ValueCollection<Int32Enum, Int32Enum>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x2467074 Offset: 0x2467074 VA: 0x2467074
	|-Dictionary.ValueCollection<Int32Enum, object>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x2467A54 Offset: 0x2467A54 VA: 0x2467A54
	|-Dictionary.ValueCollection<Int32Enum, float>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x21BA4C0 Offset: 0x21BA4C0 VA: 0x21BA4C0
	|-Dictionary.ValueCollection<long, object>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x21BAEA0 Offset: 0x21BAEA0 VA: 0x21BAEA0
	|-Dictionary.ValueCollection<IntPtr, object>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x21BB8B4 Offset: 0x21BB8B4 VA: 0x21BB8B4
	|-Dictionary.ValueCollection<object, ES2Header>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x21BC36C Offset: 0x21BC36C VA: 0x21BC36C
	|-Dictionary.ValueCollection<object, ES2Tag>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x21BCDF8 Offset: 0x21BCDF8 VA: 0x21BCDF8
	|-Dictionary.ValueCollection<object, XPathNodeRef>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x21BD828 Offset: 0x21BD828 VA: 0x21BD828
	|-Dictionary.ValueCollection<object, SQLiteConnection.IndexInfo>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x21BE280 Offset: 0x21BE280 VA: 0x21BE280
	|-Dictionary.ValueCollection<object, bool>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x21BECA0 Offset: 0x21BECA0 VA: 0x21BECA0
	|-Dictionary.ValueCollection<object, byte>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x21BF6B8 Offset: 0x21BF6B8 VA: 0x21BF6B8
	|-Dictionary.ValueCollection<object, Decimal>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x21C00CC Offset: 0x21C00CC VA: 0x21C00CC
	|-Dictionary.ValueCollection<object, double>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x21C0AE8 Offset: 0x21C0AE8 VA: 0x21C0AE8
	|-Dictionary.ValueCollection<object, short>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x21C1504 Offset: 0x21C1504 VA: 0x21C1504
	|-Dictionary.ValueCollection<object, int>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x21C1F20 Offset: 0x21C1F20 VA: 0x21C1F20
	|-Dictionary.ValueCollection<object, Int32Enum>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x21C293C Offset: 0x21C293C VA: 0x21C293C
	|-Dictionary.ValueCollection<object, object>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x21C3318 Offset: 0x21C3318 VA: 0x21C3318
	|-Dictionary.ValueCollection<object, ResourceLocator>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x21C3D2C Offset: 0x21C3D2C VA: 0x21C3D2C
	|-Dictionary.ValueCollection<object, float>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x21C4748 Offset: 0x21C4748 VA: 0x21C4748
	|-Dictionary.ValueCollection<object, uint>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x21C5164 Offset: 0x21C5164 VA: 0x21C5164
	|-Dictionary.ValueCollection<object, UInt32Enum>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x21C5B7C Offset: 0x21C5B7C VA: 0x21C5B7C
	|-Dictionary.ValueCollection<object, Playable>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x21C6590 Offset: 0x21C6590 VA: 0x21C6590
	|-Dictionary.ValueCollection<HandleRef, object>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x21C6F70 Offset: 0x21C6F70 VA: 0x21C6F70
	|-Dictionary.ValueCollection<float, int>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x21C798C Offset: 0x21C798C VA: 0x21C798C
	|-Dictionary.ValueCollection<uint, int>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x21C83A8 Offset: 0x21C83A8 VA: 0x21C83A8
	|-Dictionary.ValueCollection<uint, object>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x21C8D88 Offset: 0x21C8D88 VA: 0x21C8D88
	|-Dictionary.ValueCollection<ValueTuple<object, int>, object>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x21C9768 Offset: 0x21C9768 VA: 0x21C9768
	|-Dictionary.ValueCollection<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x21CA17C Offset: 0x21CA17C VA: 0x21CA17C
	|-Dictionary.ValueCollection<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x21CAC28 Offset: 0x21CAC28 VA: 0x21CAC28
	|-Dictionary.ValueCollection<Vector3, HalfEdgeMesh.Vertex>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x21CB6AC Offset: 0x21CB6AC VA: 0x21CB6AC
	|-Dictionary.ValueCollection<Vector3, Vector3>.System.Collections.Generic.ICollection<TValue>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 10
	private bool System.Collections.Generic.ICollection<TValue>.Remove(TValue item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x180D9B8 Offset: 0x180D9B8 VA: 0x180D9B8
	|-Dictionary.ValueCollection<ChartSparseDataSource.KeyElement, double>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x180E3D4 Offset: 0x180E3D4 VA: 0x180E3D4
	|-Dictionary.ValueCollection<ChartItemIndex, object>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x180EDB0 Offset: 0x180EDB0 VA: 0x180EDB0
	|-Dictionary.ValueCollection<DoubleVector3, KeyValuePair<object, object>>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x180F7C4 Offset: 0x180F7C4 VA: 0x180F7C4
	|-Dictionary.ValueCollection<CompStatsInfo, object>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x18101A0 Offset: 0x18101A0 VA: 0x18101A0
	|-Dictionary.ValueCollection<XPathNodeRef, XPathNodeRef>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x1810B88 Offset: 0x1810B88 VA: 0x1810B88
	|-Dictionary.ValueCollection<BSYMMGR.TypeArrayKey, object>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x1811514 Offset: 0x1811514 VA: 0x1811514
	|-Dictionary.ValueCollection<KeyPair<object, object>, object>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x1811EA0 Offset: 0x1811EA0 VA: 0x1811EA0
	|-Dictionary.ValueCollection<byte, CupWeekNumInfo>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x24524A0 Offset: 0x24524A0 VA: 0x24524A0
	|-Dictionary.ValueCollection<byte, bool>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x2452EC0 Offset: 0x2452EC0 VA: 0x2452EC0
	|-Dictionary.ValueCollection<byte, byte>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x24538DC Offset: 0x24538DC VA: 0x24538DC
	|-Dictionary.ValueCollection<byte, int>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x24542F8 Offset: 0x24542F8 VA: 0x24542F8
	|-Dictionary.ValueCollection<byte, object>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x2454CD8 Offset: 0x2454CD8 VA: 0x2454CD8
	|-Dictionary.ValueCollection<byte, float>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x24556F4 Offset: 0x24556F4 VA: 0x24556F4
	|-Dictionary.ValueCollection<KeyValuePair<object, object>, object>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x24560D4 Offset: 0x24560D4 VA: 0x24560D4
	|-Dictionary.ValueCollection<DateTime, int>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x2456AF0 Offset: 0x2456AF0 VA: 0x2456AF0
	|-Dictionary.ValueCollection<double, object>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x24574D0 Offset: 0x24574D0 VA: 0x24574D0
	|-Dictionary.ValueCollection<Guid, object>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x2457EB0 Offset: 0x2457EB0 VA: 0x2457EB0
	|-Dictionary.ValueCollection<short, byte>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x24588CC Offset: 0x24588CC VA: 0x24588CC
	|-Dictionary.ValueCollection<short, DateTime>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x24592E8 Offset: 0x24592E8 VA: 0x24592E8
	|-Dictionary.ValueCollection<short, double>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x2459D04 Offset: 0x2459D04 VA: 0x2459D04
	|-Dictionary.ValueCollection<short, short>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x245A720 Offset: 0x245A720 VA: 0x245A720
	|-Dictionary.ValueCollection<short, object>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x245B100 Offset: 0x245B100 VA: 0x245B100
	|-Dictionary.ValueCollection<short, float>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x245BB1C Offset: 0x245BB1C VA: 0x245BB1C
	|-Dictionary.ValueCollection<int, bool>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x245C53C Offset: 0x245C53C VA: 0x245C53C
	|-Dictionary.ValueCollection<int, byte>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x245CF58 Offset: 0x245CF58 VA: 0x245CF58
	|-Dictionary.ValueCollection<int, char>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x245D970 Offset: 0x245D970 VA: 0x245D970
	|-Dictionary.ValueCollection<int, KeyValuePair<object, float>>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x245E384 Offset: 0x245E384 VA: 0x245E384
	|-Dictionary.ValueCollection<int, DateTime>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x245EDA0 Offset: 0x245EDA0 VA: 0x245EDA0
	|-Dictionary.ValueCollection<int, double>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x245F7BC Offset: 0x245F7BC VA: 0x245F7BC
	|-Dictionary.ValueCollection<int, short>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x24601D8 Offset: 0x24601D8 VA: 0x24601D8
	|-Dictionary.ValueCollection<int, int>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x2460BF4 Offset: 0x2460BF4 VA: 0x2460BF4
	|-Dictionary.ValueCollection<int, Int32Enum>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x2461610 Offset: 0x2461610 VA: 0x2461610
	|-Dictionary.ValueCollection<int, long>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x246202C Offset: 0x246202C VA: 0x246202C
	|-Dictionary.ValueCollection<int, IntPtr>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x2462A48 Offset: 0x2462A48 VA: 0x2462A48
	|-Dictionary.ValueCollection<int, object>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x2463428 Offset: 0x2463428 VA: 0x2463428
	|-Dictionary.ValueCollection<int, float>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x2463E50 Offset: 0x2463E50 VA: 0x2463E50
	|-Dictionary.ValueCollection<int, Vector3>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x246486C Offset: 0x246486C VA: 0x246486C
	|-Dictionary.ValueCollection<Int32Enum, bool>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x246528C Offset: 0x246528C VA: 0x246528C
	|-Dictionary.ValueCollection<Int32Enum, double>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x2465CA8 Offset: 0x2465CA8 VA: 0x2465CA8
	|-Dictionary.ValueCollection<Int32Enum, int>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x24666C4 Offset: 0x24666C4 VA: 0x24666C4
	|-Dictionary.ValueCollection<Int32Enum, Int32Enum>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x24670E0 Offset: 0x24670E0 VA: 0x24670E0
	|-Dictionary.ValueCollection<Int32Enum, object>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x2467AC0 Offset: 0x2467AC0 VA: 0x2467AC0
	|-Dictionary.ValueCollection<Int32Enum, float>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x21BA52C Offset: 0x21BA52C VA: 0x21BA52C
	|-Dictionary.ValueCollection<long, object>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x21BAF0C Offset: 0x21BAF0C VA: 0x21BAF0C
	|-Dictionary.ValueCollection<IntPtr, object>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x21BB920 Offset: 0x21BB920 VA: 0x21BB920
	|-Dictionary.ValueCollection<object, ES2Header>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x21BC3D8 Offset: 0x21BC3D8 VA: 0x21BC3D8
	|-Dictionary.ValueCollection<object, ES2Tag>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x21BCE64 Offset: 0x21BCE64 VA: 0x21BCE64
	|-Dictionary.ValueCollection<object, XPathNodeRef>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x21BD894 Offset: 0x21BD894 VA: 0x21BD894
	|-Dictionary.ValueCollection<object, SQLiteConnection.IndexInfo>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x21BE2EC Offset: 0x21BE2EC VA: 0x21BE2EC
	|-Dictionary.ValueCollection<object, bool>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x21BED0C Offset: 0x21BED0C VA: 0x21BED0C
	|-Dictionary.ValueCollection<object, byte>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x21BF724 Offset: 0x21BF724 VA: 0x21BF724
	|-Dictionary.ValueCollection<object, Decimal>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x21C0138 Offset: 0x21C0138 VA: 0x21C0138
	|-Dictionary.ValueCollection<object, double>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x21C0B54 Offset: 0x21C0B54 VA: 0x21C0B54
	|-Dictionary.ValueCollection<object, short>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x21C1570 Offset: 0x21C1570 VA: 0x21C1570
	|-Dictionary.ValueCollection<object, int>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x21C1F8C Offset: 0x21C1F8C VA: 0x21C1F8C
	|-Dictionary.ValueCollection<object, Int32Enum>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x21C29A8 Offset: 0x21C29A8 VA: 0x21C29A8
	|-Dictionary.ValueCollection<object, object>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x21C3384 Offset: 0x21C3384 VA: 0x21C3384
	|-Dictionary.ValueCollection<object, ResourceLocator>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x21C3D98 Offset: 0x21C3D98 VA: 0x21C3D98
	|-Dictionary.ValueCollection<object, float>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x21C47B4 Offset: 0x21C47B4 VA: 0x21C47B4
	|-Dictionary.ValueCollection<object, uint>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x21C51D0 Offset: 0x21C51D0 VA: 0x21C51D0
	|-Dictionary.ValueCollection<object, UInt32Enum>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x21C5BE8 Offset: 0x21C5BE8 VA: 0x21C5BE8
	|-Dictionary.ValueCollection<object, Playable>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x21C65FC Offset: 0x21C65FC VA: 0x21C65FC
	|-Dictionary.ValueCollection<HandleRef, object>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x21C6FDC Offset: 0x21C6FDC VA: 0x21C6FDC
	|-Dictionary.ValueCollection<float, int>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x21C79F8 Offset: 0x21C79F8 VA: 0x21C79F8
	|-Dictionary.ValueCollection<uint, int>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x21C8414 Offset: 0x21C8414 VA: 0x21C8414
	|-Dictionary.ValueCollection<uint, object>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x21C8DF4 Offset: 0x21C8DF4 VA: 0x21C8DF4
	|-Dictionary.ValueCollection<ValueTuple<object, int>, object>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x21C97D4 Offset: 0x21C97D4 VA: 0x21C97D4
	|-Dictionary.ValueCollection<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x21CA1E8 Offset: 0x21CA1E8 VA: 0x21CA1E8
	|-Dictionary.ValueCollection<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x21CAC94 Offset: 0x21CAC94 VA: 0x21CAC94
	|-Dictionary.ValueCollection<Vector3, HalfEdgeMesh.Vertex>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x21CB718 Offset: 0x21CB718 VA: 0x21CB718
	|-Dictionary.ValueCollection<Vector3, Vector3>.System.Collections.Generic.ICollection<TValue>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private void System.Collections.Generic.ICollection<TValue>.Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x180DA24 Offset: 0x180DA24 VA: 0x180DA24
	|-Dictionary.ValueCollection<ChartSparseDataSource.KeyElement, double>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x180E440 Offset: 0x180E440 VA: 0x180E440
	|-Dictionary.ValueCollection<ChartItemIndex, object>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x180EE1C Offset: 0x180EE1C VA: 0x180EE1C
	|-Dictionary.ValueCollection<DoubleVector3, KeyValuePair<object, object>>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x180F830 Offset: 0x180F830 VA: 0x180F830
	|-Dictionary.ValueCollection<CompStatsInfo, object>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x181020C Offset: 0x181020C VA: 0x181020C
	|-Dictionary.ValueCollection<XPathNodeRef, XPathNodeRef>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x1810BF4 Offset: 0x1810BF4 VA: 0x1810BF4
	|-Dictionary.ValueCollection<BSYMMGR.TypeArrayKey, object>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x1811580 Offset: 0x1811580 VA: 0x1811580
	|-Dictionary.ValueCollection<KeyPair<object, object>, object>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x1811F0C Offset: 0x1811F0C VA: 0x1811F0C
	|-Dictionary.ValueCollection<byte, CupWeekNumInfo>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x245250C Offset: 0x245250C VA: 0x245250C
	|-Dictionary.ValueCollection<byte, bool>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x2452F2C Offset: 0x2452F2C VA: 0x2452F2C
	|-Dictionary.ValueCollection<byte, byte>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x2453948 Offset: 0x2453948 VA: 0x2453948
	|-Dictionary.ValueCollection<byte, int>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x2454364 Offset: 0x2454364 VA: 0x2454364
	|-Dictionary.ValueCollection<byte, object>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x2454D44 Offset: 0x2454D44 VA: 0x2454D44
	|-Dictionary.ValueCollection<byte, float>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x2455760 Offset: 0x2455760 VA: 0x2455760
	|-Dictionary.ValueCollection<KeyValuePair<object, object>, object>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x2456140 Offset: 0x2456140 VA: 0x2456140
	|-Dictionary.ValueCollection<DateTime, int>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x2456B5C Offset: 0x2456B5C VA: 0x2456B5C
	|-Dictionary.ValueCollection<double, object>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x245753C Offset: 0x245753C VA: 0x245753C
	|-Dictionary.ValueCollection<Guid, object>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x2457F1C Offset: 0x2457F1C VA: 0x2457F1C
	|-Dictionary.ValueCollection<short, byte>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x2458938 Offset: 0x2458938 VA: 0x2458938
	|-Dictionary.ValueCollection<short, DateTime>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x2459354 Offset: 0x2459354 VA: 0x2459354
	|-Dictionary.ValueCollection<short, double>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x2459D70 Offset: 0x2459D70 VA: 0x2459D70
	|-Dictionary.ValueCollection<short, short>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x245A78C Offset: 0x245A78C VA: 0x245A78C
	|-Dictionary.ValueCollection<short, object>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x245B16C Offset: 0x245B16C VA: 0x245B16C
	|-Dictionary.ValueCollection<short, float>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x245BB88 Offset: 0x245BB88 VA: 0x245BB88
	|-Dictionary.ValueCollection<int, bool>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x245C5A8 Offset: 0x245C5A8 VA: 0x245C5A8
	|-Dictionary.ValueCollection<int, byte>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x245CFC4 Offset: 0x245CFC4 VA: 0x245CFC4
	|-Dictionary.ValueCollection<int, char>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x245D9DC Offset: 0x245D9DC VA: 0x245D9DC
	|-Dictionary.ValueCollection<int, KeyValuePair<object, float>>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x245E3F0 Offset: 0x245E3F0 VA: 0x245E3F0
	|-Dictionary.ValueCollection<int, DateTime>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x245EE0C Offset: 0x245EE0C VA: 0x245EE0C
	|-Dictionary.ValueCollection<int, double>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x245F828 Offset: 0x245F828 VA: 0x245F828
	|-Dictionary.ValueCollection<int, short>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x2460244 Offset: 0x2460244 VA: 0x2460244
	|-Dictionary.ValueCollection<int, int>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x2460C60 Offset: 0x2460C60 VA: 0x2460C60
	|-Dictionary.ValueCollection<int, Int32Enum>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x246167C Offset: 0x246167C VA: 0x246167C
	|-Dictionary.ValueCollection<int, long>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x2462098 Offset: 0x2462098 VA: 0x2462098
	|-Dictionary.ValueCollection<int, IntPtr>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x2462AB4 Offset: 0x2462AB4 VA: 0x2462AB4
	|-Dictionary.ValueCollection<int, object>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x2463494 Offset: 0x2463494 VA: 0x2463494
	|-Dictionary.ValueCollection<int, float>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x2463EBC Offset: 0x2463EBC VA: 0x2463EBC
	|-Dictionary.ValueCollection<int, Vector3>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x24648D8 Offset: 0x24648D8 VA: 0x24648D8
	|-Dictionary.ValueCollection<Int32Enum, bool>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x24652F8 Offset: 0x24652F8 VA: 0x24652F8
	|-Dictionary.ValueCollection<Int32Enum, double>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x2465D14 Offset: 0x2465D14 VA: 0x2465D14
	|-Dictionary.ValueCollection<Int32Enum, int>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x2466730 Offset: 0x2466730 VA: 0x2466730
	|-Dictionary.ValueCollection<Int32Enum, Int32Enum>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x246714C Offset: 0x246714C VA: 0x246714C
	|-Dictionary.ValueCollection<Int32Enum, object>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x2467B2C Offset: 0x2467B2C VA: 0x2467B2C
	|-Dictionary.ValueCollection<Int32Enum, float>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x21BA598 Offset: 0x21BA598 VA: 0x21BA598
	|-Dictionary.ValueCollection<long, object>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x21BAF78 Offset: 0x21BAF78 VA: 0x21BAF78
	|-Dictionary.ValueCollection<IntPtr, object>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x21BB98C Offset: 0x21BB98C VA: 0x21BB98C
	|-Dictionary.ValueCollection<object, ES2Header>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x21BC444 Offset: 0x21BC444 VA: 0x21BC444
	|-Dictionary.ValueCollection<object, ES2Tag>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x21BCED0 Offset: 0x21BCED0 VA: 0x21BCED0
	|-Dictionary.ValueCollection<object, XPathNodeRef>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x21BD900 Offset: 0x21BD900 VA: 0x21BD900
	|-Dictionary.ValueCollection<object, SQLiteConnection.IndexInfo>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x21BE358 Offset: 0x21BE358 VA: 0x21BE358
	|-Dictionary.ValueCollection<object, bool>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x21BED78 Offset: 0x21BED78 VA: 0x21BED78
	|-Dictionary.ValueCollection<object, byte>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x21BF790 Offset: 0x21BF790 VA: 0x21BF790
	|-Dictionary.ValueCollection<object, Decimal>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x21C01A4 Offset: 0x21C01A4 VA: 0x21C01A4
	|-Dictionary.ValueCollection<object, double>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x21C0BC0 Offset: 0x21C0BC0 VA: 0x21C0BC0
	|-Dictionary.ValueCollection<object, short>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x21C15DC Offset: 0x21C15DC VA: 0x21C15DC
	|-Dictionary.ValueCollection<object, int>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x21C1FF8 Offset: 0x21C1FF8 VA: 0x21C1FF8
	|-Dictionary.ValueCollection<object, Int32Enum>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x21C2A14 Offset: 0x21C2A14 VA: 0x21C2A14
	|-Dictionary.ValueCollection<object, object>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x21C33F0 Offset: 0x21C33F0 VA: 0x21C33F0
	|-Dictionary.ValueCollection<object, ResourceLocator>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x21C3E04 Offset: 0x21C3E04 VA: 0x21C3E04
	|-Dictionary.ValueCollection<object, float>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x21C4820 Offset: 0x21C4820 VA: 0x21C4820
	|-Dictionary.ValueCollection<object, uint>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x21C523C Offset: 0x21C523C VA: 0x21C523C
	|-Dictionary.ValueCollection<object, UInt32Enum>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x21C5C54 Offset: 0x21C5C54 VA: 0x21C5C54
	|-Dictionary.ValueCollection<object, Playable>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x21C6668 Offset: 0x21C6668 VA: 0x21C6668
	|-Dictionary.ValueCollection<HandleRef, object>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x21C7048 Offset: 0x21C7048 VA: 0x21C7048
	|-Dictionary.ValueCollection<float, int>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x21C7A64 Offset: 0x21C7A64 VA: 0x21C7A64
	|-Dictionary.ValueCollection<uint, int>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x21C8480 Offset: 0x21C8480 VA: 0x21C8480
	|-Dictionary.ValueCollection<uint, object>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x21C8E60 Offset: 0x21C8E60 VA: 0x21C8E60
	|-Dictionary.ValueCollection<ValueTuple<object, int>, object>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x21C9840 Offset: 0x21C9840 VA: 0x21C9840
	|-Dictionary.ValueCollection<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x21CA254 Offset: 0x21CA254 VA: 0x21CA254
	|-Dictionary.ValueCollection<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x21CAD00 Offset: 0x21CAD00 VA: 0x21CAD00
	|-Dictionary.ValueCollection<Vector3, HalfEdgeMesh.Vertex>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x21CB784 Offset: 0x21CB784 VA: 0x21CB784
	|-Dictionary.ValueCollection<Vector3, Vector3>.System.Collections.Generic.ICollection<TValue>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private bool System.Collections.Generic.ICollection<TValue>.Contains(TValue item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x180DA90 Offset: 0x180DA90 VA: 0x180DA90
	|-Dictionary.ValueCollection<ChartSparseDataSource.KeyElement, double>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x180E4AC Offset: 0x180E4AC VA: 0x180E4AC
	|-Dictionary.ValueCollection<ChartItemIndex, object>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x180EE88 Offset: 0x180EE88 VA: 0x180EE88
	|-Dictionary.ValueCollection<DoubleVector3, KeyValuePair<object, object>>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x180F89C Offset: 0x180F89C VA: 0x180F89C
	|-Dictionary.ValueCollection<CompStatsInfo, object>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x1810278 Offset: 0x1810278 VA: 0x1810278
	|-Dictionary.ValueCollection<XPathNodeRef, XPathNodeRef>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x1810C60 Offset: 0x1810C60 VA: 0x1810C60
	|-Dictionary.ValueCollection<BSYMMGR.TypeArrayKey, object>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x18115EC Offset: 0x18115EC VA: 0x18115EC
	|-Dictionary.ValueCollection<KeyPair<object, object>, object>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x1811F78 Offset: 0x1811F78 VA: 0x1811F78
	|-Dictionary.ValueCollection<byte, CupWeekNumInfo>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x2452578 Offset: 0x2452578 VA: 0x2452578
	|-Dictionary.ValueCollection<byte, bool>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x2452F98 Offset: 0x2452F98 VA: 0x2452F98
	|-Dictionary.ValueCollection<byte, byte>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x24539B4 Offset: 0x24539B4 VA: 0x24539B4
	|-Dictionary.ValueCollection<byte, int>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x24543D0 Offset: 0x24543D0 VA: 0x24543D0
	|-Dictionary.ValueCollection<byte, object>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x2454DB0 Offset: 0x2454DB0 VA: 0x2454DB0
	|-Dictionary.ValueCollection<byte, float>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x24557CC Offset: 0x24557CC VA: 0x24557CC
	|-Dictionary.ValueCollection<KeyValuePair<object, object>, object>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x24561AC Offset: 0x24561AC VA: 0x24561AC
	|-Dictionary.ValueCollection<DateTime, int>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x2456BC8 Offset: 0x2456BC8 VA: 0x2456BC8
	|-Dictionary.ValueCollection<double, object>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x24575A8 Offset: 0x24575A8 VA: 0x24575A8
	|-Dictionary.ValueCollection<Guid, object>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x2457F88 Offset: 0x2457F88 VA: 0x2457F88
	|-Dictionary.ValueCollection<short, byte>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x24589A4 Offset: 0x24589A4 VA: 0x24589A4
	|-Dictionary.ValueCollection<short, DateTime>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x24593C0 Offset: 0x24593C0 VA: 0x24593C0
	|-Dictionary.ValueCollection<short, double>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x2459DDC Offset: 0x2459DDC VA: 0x2459DDC
	|-Dictionary.ValueCollection<short, short>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x245A7F8 Offset: 0x245A7F8 VA: 0x245A7F8
	|-Dictionary.ValueCollection<short, object>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x245B1D8 Offset: 0x245B1D8 VA: 0x245B1D8
	|-Dictionary.ValueCollection<short, float>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x245BBF4 Offset: 0x245BBF4 VA: 0x245BBF4
	|-Dictionary.ValueCollection<int, bool>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x245C614 Offset: 0x245C614 VA: 0x245C614
	|-Dictionary.ValueCollection<int, byte>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x245D030 Offset: 0x245D030 VA: 0x245D030
	|-Dictionary.ValueCollection<int, char>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x245DA48 Offset: 0x245DA48 VA: 0x245DA48
	|-Dictionary.ValueCollection<int, KeyValuePair<object, float>>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x245E45C Offset: 0x245E45C VA: 0x245E45C
	|-Dictionary.ValueCollection<int, DateTime>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x245EE78 Offset: 0x245EE78 VA: 0x245EE78
	|-Dictionary.ValueCollection<int, double>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x245F894 Offset: 0x245F894 VA: 0x245F894
	|-Dictionary.ValueCollection<int, short>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x24602B0 Offset: 0x24602B0 VA: 0x24602B0
	|-Dictionary.ValueCollection<int, int>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x2460CCC Offset: 0x2460CCC VA: 0x2460CCC
	|-Dictionary.ValueCollection<int, Int32Enum>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x24616E8 Offset: 0x24616E8 VA: 0x24616E8
	|-Dictionary.ValueCollection<int, long>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x2462104 Offset: 0x2462104 VA: 0x2462104
	|-Dictionary.ValueCollection<int, IntPtr>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x2462B20 Offset: 0x2462B20 VA: 0x2462B20
	|-Dictionary.ValueCollection<int, object>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x2463500 Offset: 0x2463500 VA: 0x2463500
	|-Dictionary.ValueCollection<int, float>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x2463F28 Offset: 0x2463F28 VA: 0x2463F28
	|-Dictionary.ValueCollection<int, Vector3>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x2464944 Offset: 0x2464944 VA: 0x2464944
	|-Dictionary.ValueCollection<Int32Enum, bool>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x2465364 Offset: 0x2465364 VA: 0x2465364
	|-Dictionary.ValueCollection<Int32Enum, double>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x2465D80 Offset: 0x2465D80 VA: 0x2465D80
	|-Dictionary.ValueCollection<Int32Enum, int>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x246679C Offset: 0x246679C VA: 0x246679C
	|-Dictionary.ValueCollection<Int32Enum, Int32Enum>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x24671B8 Offset: 0x24671B8 VA: 0x24671B8
	|-Dictionary.ValueCollection<Int32Enum, object>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x2467B98 Offset: 0x2467B98 VA: 0x2467B98
	|-Dictionary.ValueCollection<Int32Enum, float>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x21BA604 Offset: 0x21BA604 VA: 0x21BA604
	|-Dictionary.ValueCollection<long, object>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x21BAFE4 Offset: 0x21BAFE4 VA: 0x21BAFE4
	|-Dictionary.ValueCollection<IntPtr, object>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x21BB9F8 Offset: 0x21BB9F8 VA: 0x21BB9F8
	|-Dictionary.ValueCollection<object, ES2Header>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x21BC4B0 Offset: 0x21BC4B0 VA: 0x21BC4B0
	|-Dictionary.ValueCollection<object, ES2Tag>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x21BCF3C Offset: 0x21BCF3C VA: 0x21BCF3C
	|-Dictionary.ValueCollection<object, XPathNodeRef>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x21BD96C Offset: 0x21BD96C VA: 0x21BD96C
	|-Dictionary.ValueCollection<object, SQLiteConnection.IndexInfo>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x21BE3C4 Offset: 0x21BE3C4 VA: 0x21BE3C4
	|-Dictionary.ValueCollection<object, bool>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x21BEDE4 Offset: 0x21BEDE4 VA: 0x21BEDE4
	|-Dictionary.ValueCollection<object, byte>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x21BF7FC Offset: 0x21BF7FC VA: 0x21BF7FC
	|-Dictionary.ValueCollection<object, Decimal>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x21C0210 Offset: 0x21C0210 VA: 0x21C0210
	|-Dictionary.ValueCollection<object, double>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x21C0C2C Offset: 0x21C0C2C VA: 0x21C0C2C
	|-Dictionary.ValueCollection<object, short>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x21C1648 Offset: 0x21C1648 VA: 0x21C1648
	|-Dictionary.ValueCollection<object, int>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x21C2064 Offset: 0x21C2064 VA: 0x21C2064
	|-Dictionary.ValueCollection<object, Int32Enum>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x21C2A80 Offset: 0x21C2A80 VA: 0x21C2A80
	|-Dictionary.ValueCollection<object, object>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x21C345C Offset: 0x21C345C VA: 0x21C345C
	|-Dictionary.ValueCollection<object, ResourceLocator>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x21C3E70 Offset: 0x21C3E70 VA: 0x21C3E70
	|-Dictionary.ValueCollection<object, float>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x21C488C Offset: 0x21C488C VA: 0x21C488C
	|-Dictionary.ValueCollection<object, uint>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x21C52A8 Offset: 0x21C52A8 VA: 0x21C52A8
	|-Dictionary.ValueCollection<object, UInt32Enum>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x21C5CC0 Offset: 0x21C5CC0 VA: 0x21C5CC0
	|-Dictionary.ValueCollection<object, Playable>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x21C66D4 Offset: 0x21C66D4 VA: 0x21C66D4
	|-Dictionary.ValueCollection<HandleRef, object>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x21C70B4 Offset: 0x21C70B4 VA: 0x21C70B4
	|-Dictionary.ValueCollection<float, int>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x21C7AD0 Offset: 0x21C7AD0 VA: 0x21C7AD0
	|-Dictionary.ValueCollection<uint, int>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x21C84EC Offset: 0x21C84EC VA: 0x21C84EC
	|-Dictionary.ValueCollection<uint, object>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x21C8ECC Offset: 0x21C8ECC VA: 0x21C8ECC
	|-Dictionary.ValueCollection<ValueTuple<object, int>, object>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x21C98AC Offset: 0x21C98AC VA: 0x21C98AC
	|-Dictionary.ValueCollection<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x21CA2C0 Offset: 0x21CA2C0 VA: 0x21CA2C0
	|-Dictionary.ValueCollection<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x21CAD6C Offset: 0x21CAD6C VA: 0x21CAD6C
	|-Dictionary.ValueCollection<Vector3, HalfEdgeMesh.Vertex>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x21CB7F0 Offset: 0x21CB7F0 VA: 0x21CB7F0
	|-Dictionary.ValueCollection<Vector3, Vector3>.System.Collections.Generic.ICollection<TValue>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 11
	private IEnumerator<TValue> System.Collections.Generic.IEnumerable<TValue>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x180DAB8 Offset: 0x180DAB8 VA: 0x180DAB8
	|-Dictionary.ValueCollection<ChartSparseDataSource.KeyElement, double>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x180E4D4 Offset: 0x180E4D4 VA: 0x180E4D4
	|-Dictionary.ValueCollection<ChartItemIndex, object>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x180EEB0 Offset: 0x180EEB0 VA: 0x180EEB0
	|-Dictionary.ValueCollection<DoubleVector3, KeyValuePair<object, object>>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x180F8C4 Offset: 0x180F8C4 VA: 0x180F8C4
	|-Dictionary.ValueCollection<CompStatsInfo, object>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x18102A0 Offset: 0x18102A0 VA: 0x18102A0
	|-Dictionary.ValueCollection<XPathNodeRef, XPathNodeRef>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x1810C88 Offset: 0x1810C88 VA: 0x1810C88
	|-Dictionary.ValueCollection<BSYMMGR.TypeArrayKey, object>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x1811614 Offset: 0x1811614 VA: 0x1811614
	|-Dictionary.ValueCollection<KeyPair<object, object>, object>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x1811FA0 Offset: 0x1811FA0 VA: 0x1811FA0
	|-Dictionary.ValueCollection<byte, CupWeekNumInfo>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x24525A4 Offset: 0x24525A4 VA: 0x24525A4
	|-Dictionary.ValueCollection<byte, bool>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x2452FC0 Offset: 0x2452FC0 VA: 0x2452FC0
	|-Dictionary.ValueCollection<byte, byte>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x24539DC Offset: 0x24539DC VA: 0x24539DC
	|-Dictionary.ValueCollection<byte, int>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x24543F8 Offset: 0x24543F8 VA: 0x24543F8
	|-Dictionary.ValueCollection<byte, object>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x2454DD8 Offset: 0x2454DD8 VA: 0x2454DD8
	|-Dictionary.ValueCollection<byte, float>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x24557F4 Offset: 0x24557F4 VA: 0x24557F4
	|-Dictionary.ValueCollection<KeyValuePair<object, object>, object>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x24561D4 Offset: 0x24561D4 VA: 0x24561D4
	|-Dictionary.ValueCollection<DateTime, int>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x2456BF0 Offset: 0x2456BF0 VA: 0x2456BF0
	|-Dictionary.ValueCollection<double, object>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x24575D0 Offset: 0x24575D0 VA: 0x24575D0
	|-Dictionary.ValueCollection<Guid, object>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x2457FB0 Offset: 0x2457FB0 VA: 0x2457FB0
	|-Dictionary.ValueCollection<short, byte>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x24589CC Offset: 0x24589CC VA: 0x24589CC
	|-Dictionary.ValueCollection<short, DateTime>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x24593E8 Offset: 0x24593E8 VA: 0x24593E8
	|-Dictionary.ValueCollection<short, double>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x2459E04 Offset: 0x2459E04 VA: 0x2459E04
	|-Dictionary.ValueCollection<short, short>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x245A820 Offset: 0x245A820 VA: 0x245A820
	|-Dictionary.ValueCollection<short, object>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x245B200 Offset: 0x245B200 VA: 0x245B200
	|-Dictionary.ValueCollection<short, float>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x245BC20 Offset: 0x245BC20 VA: 0x245BC20
	|-Dictionary.ValueCollection<int, bool>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x245C63C Offset: 0x245C63C VA: 0x245C63C
	|-Dictionary.ValueCollection<int, byte>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x245D058 Offset: 0x245D058 VA: 0x245D058
	|-Dictionary.ValueCollection<int, char>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x245DA70 Offset: 0x245DA70 VA: 0x245DA70
	|-Dictionary.ValueCollection<int, KeyValuePair<object, float>>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x245E484 Offset: 0x245E484 VA: 0x245E484
	|-Dictionary.ValueCollection<int, DateTime>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x245EEA0 Offset: 0x245EEA0 VA: 0x245EEA0
	|-Dictionary.ValueCollection<int, double>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x245F8BC Offset: 0x245F8BC VA: 0x245F8BC
	|-Dictionary.ValueCollection<int, short>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x24602D8 Offset: 0x24602D8 VA: 0x24602D8
	|-Dictionary.ValueCollection<int, int>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x2460CF4 Offset: 0x2460CF4 VA: 0x2460CF4
	|-Dictionary.ValueCollection<int, Int32Enum>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x2461710 Offset: 0x2461710 VA: 0x2461710
	|-Dictionary.ValueCollection<int, long>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x246212C Offset: 0x246212C VA: 0x246212C
	|-Dictionary.ValueCollection<int, IntPtr>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x2462B48 Offset: 0x2462B48 VA: 0x2462B48
	|-Dictionary.ValueCollection<int, object>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x2463528 Offset: 0x2463528 VA: 0x2463528
	|-Dictionary.ValueCollection<int, float>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x2463F50 Offset: 0x2463F50 VA: 0x2463F50
	|-Dictionary.ValueCollection<int, Vector3>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x2464970 Offset: 0x2464970 VA: 0x2464970
	|-Dictionary.ValueCollection<Int32Enum, bool>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x246538C Offset: 0x246538C VA: 0x246538C
	|-Dictionary.ValueCollection<Int32Enum, double>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x2465DA8 Offset: 0x2465DA8 VA: 0x2465DA8
	|-Dictionary.ValueCollection<Int32Enum, int>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x24667C4 Offset: 0x24667C4 VA: 0x24667C4
	|-Dictionary.ValueCollection<Int32Enum, Int32Enum>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x24671E0 Offset: 0x24671E0 VA: 0x24671E0
	|-Dictionary.ValueCollection<Int32Enum, object>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x2467BC0 Offset: 0x2467BC0 VA: 0x2467BC0
	|-Dictionary.ValueCollection<Int32Enum, float>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x21BA62C Offset: 0x21BA62C VA: 0x21BA62C
	|-Dictionary.ValueCollection<long, object>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x21BB00C Offset: 0x21BB00C VA: 0x21BB00C
	|-Dictionary.ValueCollection<IntPtr, object>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x21BBA5C Offset: 0x21BBA5C VA: 0x21BBA5C
	|-Dictionary.ValueCollection<object, ES2Header>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x21BC514 Offset: 0x21BC514 VA: 0x21BC514
	|-Dictionary.ValueCollection<object, ES2Tag>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x21BCF64 Offset: 0x21BCF64 VA: 0x21BCF64
	|-Dictionary.ValueCollection<object, XPathNodeRef>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x21BD9C0 Offset: 0x21BD9C0 VA: 0x21BD9C0
	|-Dictionary.ValueCollection<object, SQLiteConnection.IndexInfo>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x21BE3F0 Offset: 0x21BE3F0 VA: 0x21BE3F0
	|-Dictionary.ValueCollection<object, bool>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x21BEE0C Offset: 0x21BEE0C VA: 0x21BEE0C
	|-Dictionary.ValueCollection<object, byte>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x21BF824 Offset: 0x21BF824 VA: 0x21BF824
	|-Dictionary.ValueCollection<object, Decimal>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x21C0238 Offset: 0x21C0238 VA: 0x21C0238
	|-Dictionary.ValueCollection<object, double>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x21C0C54 Offset: 0x21C0C54 VA: 0x21C0C54
	|-Dictionary.ValueCollection<object, short>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x21C1670 Offset: 0x21C1670 VA: 0x21C1670
	|-Dictionary.ValueCollection<object, int>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x21C208C Offset: 0x21C208C VA: 0x21C208C
	|-Dictionary.ValueCollection<object, Int32Enum>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x21C2AA8 Offset: 0x21C2AA8 VA: 0x21C2AA8
	|-Dictionary.ValueCollection<object, object>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x21C3484 Offset: 0x21C3484 VA: 0x21C3484
	|-Dictionary.ValueCollection<object, ResourceLocator>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x21C3E98 Offset: 0x21C3E98 VA: 0x21C3E98
	|-Dictionary.ValueCollection<object, float>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x21C48B4 Offset: 0x21C48B4 VA: 0x21C48B4
	|-Dictionary.ValueCollection<object, uint>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x21C52D0 Offset: 0x21C52D0 VA: 0x21C52D0
	|-Dictionary.ValueCollection<object, UInt32Enum>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x21C5CE8 Offset: 0x21C5CE8 VA: 0x21C5CE8
	|-Dictionary.ValueCollection<object, Playable>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x21C66FC Offset: 0x21C66FC VA: 0x21C66FC
	|-Dictionary.ValueCollection<HandleRef, object>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x21C70DC Offset: 0x21C70DC VA: 0x21C70DC
	|-Dictionary.ValueCollection<float, int>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x21C7AF8 Offset: 0x21C7AF8 VA: 0x21C7AF8
	|-Dictionary.ValueCollection<uint, int>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x21C8514 Offset: 0x21C8514 VA: 0x21C8514
	|-Dictionary.ValueCollection<uint, object>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x21C8EF4 Offset: 0x21C8EF4 VA: 0x21C8EF4
	|-Dictionary.ValueCollection<ValueTuple<object, int>, object>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x21C98D4 Offset: 0x21C98D4 VA: 0x21C98D4
	|-Dictionary.ValueCollection<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x21CA324 Offset: 0x21CA324 VA: 0x21CA324
	|-Dictionary.ValueCollection<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x21CADD0 Offset: 0x21CADD0 VA: 0x21CADD0
	|-Dictionary.ValueCollection<Vector3, HalfEdgeMesh.Vertex>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x21CB818 Offset: 0x21CB818 VA: 0x21CB818
	|-Dictionary.ValueCollection<Vector3, Vector3>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 12
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x180DB30 Offset: 0x180DB30 VA: 0x180DB30
	|-Dictionary.ValueCollection<ChartSparseDataSource.KeyElement, double>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x180E54C Offset: 0x180E54C VA: 0x180E54C
	|-Dictionary.ValueCollection<ChartItemIndex, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x180EF24 Offset: 0x180EF24 VA: 0x180EF24
	|-Dictionary.ValueCollection<DoubleVector3, KeyValuePair<object, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x180F93C Offset: 0x180F93C VA: 0x180F93C
	|-Dictionary.ValueCollection<CompStatsInfo, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x1810314 Offset: 0x1810314 VA: 0x1810314
	|-Dictionary.ValueCollection<XPathNodeRef, XPathNodeRef>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x1810CEC Offset: 0x1810CEC VA: 0x1810CEC
	|-Dictionary.ValueCollection<BSYMMGR.TypeArrayKey, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x1811678 Offset: 0x1811678 VA: 0x1811678
	|-Dictionary.ValueCollection<KeyPair<object, object>, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x1812004 Offset: 0x1812004 VA: 0x1812004
	|-Dictionary.ValueCollection<byte, CupWeekNumInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x245261C Offset: 0x245261C VA: 0x245261C
	|-Dictionary.ValueCollection<byte, bool>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2453038 Offset: 0x2453038 VA: 0x2453038
	|-Dictionary.ValueCollection<byte, byte>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2453A54 Offset: 0x2453A54 VA: 0x2453A54
	|-Dictionary.ValueCollection<byte, int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2454470 Offset: 0x2454470 VA: 0x2454470
	|-Dictionary.ValueCollection<byte, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2454E50 Offset: 0x2454E50 VA: 0x2454E50
	|-Dictionary.ValueCollection<byte, float>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x245586C Offset: 0x245586C VA: 0x245586C
	|-Dictionary.ValueCollection<KeyValuePair<object, object>, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x245624C Offset: 0x245624C VA: 0x245624C
	|-Dictionary.ValueCollection<DateTime, int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2456C68 Offset: 0x2456C68 VA: 0x2456C68
	|-Dictionary.ValueCollection<double, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2457648 Offset: 0x2457648 VA: 0x2457648
	|-Dictionary.ValueCollection<Guid, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2458028 Offset: 0x2458028 VA: 0x2458028
	|-Dictionary.ValueCollection<short, byte>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2458A44 Offset: 0x2458A44 VA: 0x2458A44
	|-Dictionary.ValueCollection<short, DateTime>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2459460 Offset: 0x2459460 VA: 0x2459460
	|-Dictionary.ValueCollection<short, double>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2459E7C Offset: 0x2459E7C VA: 0x2459E7C
	|-Dictionary.ValueCollection<short, short>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x245A898 Offset: 0x245A898 VA: 0x245A898
	|-Dictionary.ValueCollection<short, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x245B278 Offset: 0x245B278 VA: 0x245B278
	|-Dictionary.ValueCollection<short, float>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x245BC98 Offset: 0x245BC98 VA: 0x245BC98
	|-Dictionary.ValueCollection<int, bool>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x245C6B4 Offset: 0x245C6B4 VA: 0x245C6B4
	|-Dictionary.ValueCollection<int, byte>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x245D0D0 Offset: 0x245D0D0 VA: 0x245D0D0
	|-Dictionary.ValueCollection<int, char>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x245DAE4 Offset: 0x245DAE4 VA: 0x245DAE4
	|-Dictionary.ValueCollection<int, KeyValuePair<object, float>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x245E4FC Offset: 0x245E4FC VA: 0x245E4FC
	|-Dictionary.ValueCollection<int, DateTime>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x245EF18 Offset: 0x245EF18 VA: 0x245EF18
	|-Dictionary.ValueCollection<int, double>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x245F934 Offset: 0x245F934 VA: 0x245F934
	|-Dictionary.ValueCollection<int, short>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2460350 Offset: 0x2460350 VA: 0x2460350
	|-Dictionary.ValueCollection<int, int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2460D6C Offset: 0x2460D6C VA: 0x2460D6C
	|-Dictionary.ValueCollection<int, Int32Enum>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2461788 Offset: 0x2461788 VA: 0x2461788
	|-Dictionary.ValueCollection<int, long>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x24621A4 Offset: 0x24621A4 VA: 0x24621A4
	|-Dictionary.ValueCollection<int, IntPtr>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2462BC0 Offset: 0x2462BC0 VA: 0x2462BC0
	|-Dictionary.ValueCollection<int, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x24635A0 Offset: 0x24635A0 VA: 0x24635A0
	|-Dictionary.ValueCollection<int, float>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2463FC4 Offset: 0x2463FC4 VA: 0x2463FC4
	|-Dictionary.ValueCollection<int, Vector3>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x24649E8 Offset: 0x24649E8 VA: 0x24649E8
	|-Dictionary.ValueCollection<Int32Enum, bool>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2465404 Offset: 0x2465404 VA: 0x2465404
	|-Dictionary.ValueCollection<Int32Enum, double>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2465E20 Offset: 0x2465E20 VA: 0x2465E20
	|-Dictionary.ValueCollection<Int32Enum, int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x246683C Offset: 0x246683C VA: 0x246683C
	|-Dictionary.ValueCollection<Int32Enum, Int32Enum>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2467258 Offset: 0x2467258 VA: 0x2467258
	|-Dictionary.ValueCollection<Int32Enum, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2467C38 Offset: 0x2467C38 VA: 0x2467C38
	|-Dictionary.ValueCollection<Int32Enum, float>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x21BA6A4 Offset: 0x21BA6A4 VA: 0x21BA6A4
	|-Dictionary.ValueCollection<long, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x21BB084 Offset: 0x21BB084 VA: 0x21BB084
	|-Dictionary.ValueCollection<IntPtr, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x21BBAE0 Offset: 0x21BBAE0 VA: 0x21BBAE0
	|-Dictionary.ValueCollection<object, ES2Header>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x21BC5A4 Offset: 0x21BC5A4 VA: 0x21BC5A4
	|-Dictionary.ValueCollection<object, ES2Tag>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x21BCFD8 Offset: 0x21BCFD8 VA: 0x21BCFD8
	|-Dictionary.ValueCollection<object, XPathNodeRef>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x21BDA40 Offset: 0x21BDA40 VA: 0x21BDA40
	|-Dictionary.ValueCollection<object, SQLiteConnection.IndexInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x21BE468 Offset: 0x21BE468 VA: 0x21BE468
	|-Dictionary.ValueCollection<object, bool>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x21BEE84 Offset: 0x21BEE84 VA: 0x21BEE84
	|-Dictionary.ValueCollection<object, byte>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x21BF898 Offset: 0x21BF898 VA: 0x21BF898
	|-Dictionary.ValueCollection<object, Decimal>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x21C02B0 Offset: 0x21C02B0 VA: 0x21C02B0
	|-Dictionary.ValueCollection<object, double>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x21C0CCC Offset: 0x21C0CCC VA: 0x21C0CCC
	|-Dictionary.ValueCollection<object, short>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x21C16E8 Offset: 0x21C16E8 VA: 0x21C16E8
	|-Dictionary.ValueCollection<object, int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x21C2104 Offset: 0x21C2104 VA: 0x21C2104
	|-Dictionary.ValueCollection<object, Int32Enum>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x21C2B20 Offset: 0x21C2B20 VA: 0x21C2B20
	|-Dictionary.ValueCollection<object, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x21C34F8 Offset: 0x21C34F8 VA: 0x21C34F8
	|-Dictionary.ValueCollection<object, ResourceLocator>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x21C3F10 Offset: 0x21C3F10 VA: 0x21C3F10
	|-Dictionary.ValueCollection<object, float>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x21C492C Offset: 0x21C492C VA: 0x21C492C
	|-Dictionary.ValueCollection<object, uint>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x21C5348 Offset: 0x21C5348 VA: 0x21C5348
	|-Dictionary.ValueCollection<object, UInt32Enum>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x21C5D5C Offset: 0x21C5D5C VA: 0x21C5D5C
	|-Dictionary.ValueCollection<object, Playable>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x21C6774 Offset: 0x21C6774 VA: 0x21C6774
	|-Dictionary.ValueCollection<HandleRef, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x21C7154 Offset: 0x21C7154 VA: 0x21C7154
	|-Dictionary.ValueCollection<float, int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x21C7B70 Offset: 0x21C7B70 VA: 0x21C7B70
	|-Dictionary.ValueCollection<uint, int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x21C858C Offset: 0x21C858C VA: 0x21C858C
	|-Dictionary.ValueCollection<uint, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x21C8F6C Offset: 0x21C8F6C VA: 0x21C8F6C
	|-Dictionary.ValueCollection<ValueTuple<object, int>, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x21C994C Offset: 0x21C994C VA: 0x21C994C
	|-Dictionary.ValueCollection<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x21CA3A8 Offset: 0x21CA3A8 VA: 0x21CA3A8
	|-Dictionary.ValueCollection<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x21CAE54 Offset: 0x21CAE54 VA: 0x21CAE54
	|-Dictionary.ValueCollection<Vector3, HalfEdgeMesh.Vertex>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x21CB88C Offset: 0x21CB88C VA: 0x21CB88C
	|-Dictionary.ValueCollection<Vector3, Vector3>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 13
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x180DBA8 Offset: 0x180DBA8 VA: 0x180DBA8
	|-Dictionary.ValueCollection<ChartSparseDataSource.KeyElement, double>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x180E5C4 Offset: 0x180E5C4 VA: 0x180E5C4
	|-Dictionary.ValueCollection<ChartItemIndex, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x180EF98 Offset: 0x180EF98 VA: 0x180EF98
	|-Dictionary.ValueCollection<DoubleVector3, KeyValuePair<object, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x180F9B4 Offset: 0x180F9B4 VA: 0x180F9B4
	|-Dictionary.ValueCollection<CompStatsInfo, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x1810388 Offset: 0x1810388 VA: 0x1810388
	|-Dictionary.ValueCollection<XPathNodeRef, XPathNodeRef>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x1810D50 Offset: 0x1810D50 VA: 0x1810D50
	|-Dictionary.ValueCollection<BSYMMGR.TypeArrayKey, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x18116DC Offset: 0x18116DC VA: 0x18116DC
	|-Dictionary.ValueCollection<KeyPair<object, object>, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x1812068 Offset: 0x1812068 VA: 0x1812068
	|-Dictionary.ValueCollection<byte, CupWeekNumInfo>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2452694 Offset: 0x2452694 VA: 0x2452694
	|-Dictionary.ValueCollection<byte, bool>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x24530B0 Offset: 0x24530B0 VA: 0x24530B0
	|-Dictionary.ValueCollection<byte, byte>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2453ACC Offset: 0x2453ACC VA: 0x2453ACC
	|-Dictionary.ValueCollection<byte, int>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x24544E8 Offset: 0x24544E8 VA: 0x24544E8
	|-Dictionary.ValueCollection<byte, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2454EC8 Offset: 0x2454EC8 VA: 0x2454EC8
	|-Dictionary.ValueCollection<byte, float>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x24558E4 Offset: 0x24558E4 VA: 0x24558E4
	|-Dictionary.ValueCollection<KeyValuePair<object, object>, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x24562C4 Offset: 0x24562C4 VA: 0x24562C4
	|-Dictionary.ValueCollection<DateTime, int>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2456CE0 Offset: 0x2456CE0 VA: 0x2456CE0
	|-Dictionary.ValueCollection<double, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x24576C0 Offset: 0x24576C0 VA: 0x24576C0
	|-Dictionary.ValueCollection<Guid, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x24580A0 Offset: 0x24580A0 VA: 0x24580A0
	|-Dictionary.ValueCollection<short, byte>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2458ABC Offset: 0x2458ABC VA: 0x2458ABC
	|-Dictionary.ValueCollection<short, DateTime>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x24594D8 Offset: 0x24594D8 VA: 0x24594D8
	|-Dictionary.ValueCollection<short, double>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2459EF4 Offset: 0x2459EF4 VA: 0x2459EF4
	|-Dictionary.ValueCollection<short, short>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x245A910 Offset: 0x245A910 VA: 0x245A910
	|-Dictionary.ValueCollection<short, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x245B2F0 Offset: 0x245B2F0 VA: 0x245B2F0
	|-Dictionary.ValueCollection<short, float>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x245BD10 Offset: 0x245BD10 VA: 0x245BD10
	|-Dictionary.ValueCollection<int, bool>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x245C72C Offset: 0x245C72C VA: 0x245C72C
	|-Dictionary.ValueCollection<int, byte>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x245D148 Offset: 0x245D148 VA: 0x245D148
	|-Dictionary.ValueCollection<int, char>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x245DB58 Offset: 0x245DB58 VA: 0x245DB58
	|-Dictionary.ValueCollection<int, KeyValuePair<object, float>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x245E574 Offset: 0x245E574 VA: 0x245E574
	|-Dictionary.ValueCollection<int, DateTime>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x245EF90 Offset: 0x245EF90 VA: 0x245EF90
	|-Dictionary.ValueCollection<int, double>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x245F9AC Offset: 0x245F9AC VA: 0x245F9AC
	|-Dictionary.ValueCollection<int, short>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x24603C8 Offset: 0x24603C8 VA: 0x24603C8
	|-Dictionary.ValueCollection<int, int>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2460DE4 Offset: 0x2460DE4 VA: 0x2460DE4
	|-Dictionary.ValueCollection<int, Int32Enum>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2461800 Offset: 0x2461800 VA: 0x2461800
	|-Dictionary.ValueCollection<int, long>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x246221C Offset: 0x246221C VA: 0x246221C
	|-Dictionary.ValueCollection<int, IntPtr>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2462C38 Offset: 0x2462C38 VA: 0x2462C38
	|-Dictionary.ValueCollection<int, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2463618 Offset: 0x2463618 VA: 0x2463618
	|-Dictionary.ValueCollection<int, float>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2464038 Offset: 0x2464038 VA: 0x2464038
	|-Dictionary.ValueCollection<int, Vector3>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2464A60 Offset: 0x2464A60 VA: 0x2464A60
	|-Dictionary.ValueCollection<Int32Enum, bool>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x246547C Offset: 0x246547C VA: 0x246547C
	|-Dictionary.ValueCollection<Int32Enum, double>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2465E98 Offset: 0x2465E98 VA: 0x2465E98
	|-Dictionary.ValueCollection<Int32Enum, int>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x24668B4 Offset: 0x24668B4 VA: 0x24668B4
	|-Dictionary.ValueCollection<Int32Enum, Int32Enum>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x24672D0 Offset: 0x24672D0 VA: 0x24672D0
	|-Dictionary.ValueCollection<Int32Enum, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2467CB0 Offset: 0x2467CB0 VA: 0x2467CB0
	|-Dictionary.ValueCollection<Int32Enum, float>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x21BA71C Offset: 0x21BA71C VA: 0x21BA71C
	|-Dictionary.ValueCollection<long, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x21BB0FC Offset: 0x21BB0FC VA: 0x21BB0FC
	|-Dictionary.ValueCollection<IntPtr, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x21BBB64 Offset: 0x21BBB64 VA: 0x21BBB64
	|-Dictionary.ValueCollection<object, ES2Header>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x21BC634 Offset: 0x21BC634 VA: 0x21BC634
	|-Dictionary.ValueCollection<object, ES2Tag>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x21BD04C Offset: 0x21BD04C VA: 0x21BD04C
	|-Dictionary.ValueCollection<object, XPathNodeRef>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x21BDAC0 Offset: 0x21BDAC0 VA: 0x21BDAC0
	|-Dictionary.ValueCollection<object, SQLiteConnection.IndexInfo>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x21BE4E0 Offset: 0x21BE4E0 VA: 0x21BE4E0
	|-Dictionary.ValueCollection<object, bool>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x21BEEFC Offset: 0x21BEEFC VA: 0x21BEEFC
	|-Dictionary.ValueCollection<object, byte>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x21BF90C Offset: 0x21BF90C VA: 0x21BF90C
	|-Dictionary.ValueCollection<object, Decimal>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x21C0328 Offset: 0x21C0328 VA: 0x21C0328
	|-Dictionary.ValueCollection<object, double>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x21C0D44 Offset: 0x21C0D44 VA: 0x21C0D44
	|-Dictionary.ValueCollection<object, short>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x21C1760 Offset: 0x21C1760 VA: 0x21C1760
	|-Dictionary.ValueCollection<object, int>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x21C217C Offset: 0x21C217C VA: 0x21C217C
	|-Dictionary.ValueCollection<object, Int32Enum>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x21C2B98 Offset: 0x21C2B98 VA: 0x21C2B98
	|-Dictionary.ValueCollection<object, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x21C356C Offset: 0x21C356C VA: 0x21C356C
	|-Dictionary.ValueCollection<object, ResourceLocator>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x21C3F88 Offset: 0x21C3F88 VA: 0x21C3F88
	|-Dictionary.ValueCollection<object, float>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x21C49A4 Offset: 0x21C49A4 VA: 0x21C49A4
	|-Dictionary.ValueCollection<object, uint>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x21C53C0 Offset: 0x21C53C0 VA: 0x21C53C0
	|-Dictionary.ValueCollection<object, UInt32Enum>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x21C5DD0 Offset: 0x21C5DD0 VA: 0x21C5DD0
	|-Dictionary.ValueCollection<object, Playable>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x21C67EC Offset: 0x21C67EC VA: 0x21C67EC
	|-Dictionary.ValueCollection<HandleRef, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x21C71CC Offset: 0x21C71CC VA: 0x21C71CC
	|-Dictionary.ValueCollection<float, int>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x21C7BE8 Offset: 0x21C7BE8 VA: 0x21C7BE8
	|-Dictionary.ValueCollection<uint, int>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x21C8604 Offset: 0x21C8604 VA: 0x21C8604
	|-Dictionary.ValueCollection<uint, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x21C8FE4 Offset: 0x21C8FE4 VA: 0x21C8FE4
	|-Dictionary.ValueCollection<ValueTuple<object, int>, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x21C99C4 Offset: 0x21C99C4 VA: 0x21C99C4
	|-Dictionary.ValueCollection<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x21CA42C Offset: 0x21CA42C VA: 0x21CA42C
	|-Dictionary.ValueCollection<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x21CAED8 Offset: 0x21CAED8 VA: 0x21CAED8
	|-Dictionary.ValueCollection<Vector3, HalfEdgeMesh.Vertex>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x21CB900 Offset: 0x21CB900 VA: 0x21CB900
	|-Dictionary.ValueCollection<Vector3, Vector3>.System.Collections.ICollection.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 15
	private object System.Collections.ICollection.get_SyncRoot() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x180DFA8 Offset: 0x180DFA8 VA: 0x180DFA8
	|-Dictionary.ValueCollection<ChartSparseDataSource.KeyElement, double>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x180E988 Offset: 0x180E988 VA: 0x180E988
	|-Dictionary.ValueCollection<ChartItemIndex, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x180F398 Offset: 0x180F398 VA: 0x180F398
	|-Dictionary.ValueCollection<DoubleVector3, KeyValuePair<object, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x180FD78 Offset: 0x180FD78 VA: 0x180FD78
	|-Dictionary.ValueCollection<CompStatsInfo, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x1810788 Offset: 0x1810788 VA: 0x1810788
	|-Dictionary.ValueCollection<XPathNodeRef, XPathNodeRef>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x1811114 Offset: 0x1811114 VA: 0x1811114
	|-Dictionary.ValueCollection<BSYMMGR.TypeArrayKey, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x1811AA0 Offset: 0x1811AA0 VA: 0x1811AA0
	|-Dictionary.ValueCollection<KeyPair<object, object>, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x1812468 Offset: 0x1812468 VA: 0x1812468
	|-Dictionary.ValueCollection<byte, CupWeekNumInfo>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2452A94 Offset: 0x2452A94 VA: 0x2452A94
	|-Dictionary.ValueCollection<byte, bool>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x24534B0 Offset: 0x24534B0 VA: 0x24534B0
	|-Dictionary.ValueCollection<byte, byte>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2453ECC Offset: 0x2453ECC VA: 0x2453ECC
	|-Dictionary.ValueCollection<byte, int>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x24548AC Offset: 0x24548AC VA: 0x24548AC
	|-Dictionary.ValueCollection<byte, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x24552C8 Offset: 0x24552C8 VA: 0x24552C8
	|-Dictionary.ValueCollection<byte, float>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2455CA8 Offset: 0x2455CA8 VA: 0x2455CA8
	|-Dictionary.ValueCollection<KeyValuePair<object, object>, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x24566C4 Offset: 0x24566C4 VA: 0x24566C4
	|-Dictionary.ValueCollection<DateTime, int>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x24570A4 Offset: 0x24570A4 VA: 0x24570A4
	|-Dictionary.ValueCollection<double, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2457A84 Offset: 0x2457A84 VA: 0x2457A84
	|-Dictionary.ValueCollection<Guid, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x24584A0 Offset: 0x24584A0 VA: 0x24584A0
	|-Dictionary.ValueCollection<short, byte>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2458EBC Offset: 0x2458EBC VA: 0x2458EBC
	|-Dictionary.ValueCollection<short, DateTime>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x24598D8 Offset: 0x24598D8 VA: 0x24598D8
	|-Dictionary.ValueCollection<short, double>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x245A2F4 Offset: 0x245A2F4 VA: 0x245A2F4
	|-Dictionary.ValueCollection<short, short>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x245ACD4 Offset: 0x245ACD4 VA: 0x245ACD4
	|-Dictionary.ValueCollection<short, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x245B6F0 Offset: 0x245B6F0 VA: 0x245B6F0
	|-Dictionary.ValueCollection<short, float>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x245C110 Offset: 0x245C110 VA: 0x245C110
	|-Dictionary.ValueCollection<int, bool>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x245CB2C Offset: 0x245CB2C VA: 0x245CB2C
	|-Dictionary.ValueCollection<int, byte>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x245D548 Offset: 0x245D548 VA: 0x245D548
	|-Dictionary.ValueCollection<int, char>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x245DF58 Offset: 0x245DF58 VA: 0x245DF58
	|-Dictionary.ValueCollection<int, KeyValuePair<object, float>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x245E974 Offset: 0x245E974 VA: 0x245E974
	|-Dictionary.ValueCollection<int, DateTime>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x245F390 Offset: 0x245F390 VA: 0x245F390
	|-Dictionary.ValueCollection<int, double>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x245FDAC Offset: 0x245FDAC VA: 0x245FDAC
	|-Dictionary.ValueCollection<int, short>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x24607C8 Offset: 0x24607C8 VA: 0x24607C8
	|-Dictionary.ValueCollection<int, int>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x24611E4 Offset: 0x24611E4 VA: 0x24611E4
	|-Dictionary.ValueCollection<int, Int32Enum>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2461C00 Offset: 0x2461C00 VA: 0x2461C00
	|-Dictionary.ValueCollection<int, long>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x246261C Offset: 0x246261C VA: 0x246261C
	|-Dictionary.ValueCollection<int, IntPtr>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2462FFC Offset: 0x2462FFC VA: 0x2462FFC
	|-Dictionary.ValueCollection<int, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2463A18 Offset: 0x2463A18 VA: 0x2463A18
	|-Dictionary.ValueCollection<int, float>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2464440 Offset: 0x2464440 VA: 0x2464440
	|-Dictionary.ValueCollection<int, Vector3>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2464E60 Offset: 0x2464E60 VA: 0x2464E60
	|-Dictionary.ValueCollection<Int32Enum, bool>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x246587C Offset: 0x246587C VA: 0x246587C
	|-Dictionary.ValueCollection<Int32Enum, double>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2466298 Offset: 0x2466298 VA: 0x2466298
	|-Dictionary.ValueCollection<Int32Enum, int>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2466CB4 Offset: 0x2466CB4 VA: 0x2466CB4
	|-Dictionary.ValueCollection<Int32Enum, Int32Enum>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2467694 Offset: 0x2467694 VA: 0x2467694
	|-Dictionary.ValueCollection<Int32Enum, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x24680B0 Offset: 0x24680B0 VA: 0x24680B0
	|-Dictionary.ValueCollection<Int32Enum, float>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x21BAAE0 Offset: 0x21BAAE0 VA: 0x21BAAE0
	|-Dictionary.ValueCollection<long, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x21BB4C0 Offset: 0x21BB4C0 VA: 0x21BB4C0
	|-Dictionary.ValueCollection<IntPtr, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x21BBF6C Offset: 0x21BBF6C VA: 0x21BBF6C
	|-Dictionary.ValueCollection<object, ES2Header>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x21BCA3C Offset: 0x21BCA3C VA: 0x21BCA3C
	|-Dictionary.ValueCollection<object, ES2Tag>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x21BD44C Offset: 0x21BD44C VA: 0x21BD44C
	|-Dictionary.ValueCollection<object, XPathNodeRef>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x21BDEC0 Offset: 0x21BDEC0 VA: 0x21BDEC0
	|-Dictionary.ValueCollection<object, SQLiteConnection.IndexInfo>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x21BE8E0 Offset: 0x21BE8E0 VA: 0x21BE8E0
	|-Dictionary.ValueCollection<object, bool>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x21BF2FC Offset: 0x21BF2FC VA: 0x21BF2FC
	|-Dictionary.ValueCollection<object, byte>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x21BFD0C Offset: 0x21BFD0C VA: 0x21BFD0C
	|-Dictionary.ValueCollection<object, Decimal>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x21C0728 Offset: 0x21C0728 VA: 0x21C0728
	|-Dictionary.ValueCollection<object, double>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x21C1144 Offset: 0x21C1144 VA: 0x21C1144
	|-Dictionary.ValueCollection<object, short>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x21C1B60 Offset: 0x21C1B60 VA: 0x21C1B60
	|-Dictionary.ValueCollection<object, int>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x21C257C Offset: 0x21C257C VA: 0x21C257C
	|-Dictionary.ValueCollection<object, Int32Enum>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x21C2F5C Offset: 0x21C2F5C VA: 0x21C2F5C
	|-Dictionary.ValueCollection<object, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x21C396C Offset: 0x21C396C VA: 0x21C396C
	|-Dictionary.ValueCollection<object, ResourceLocator>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x21C4388 Offset: 0x21C4388 VA: 0x21C4388
	|-Dictionary.ValueCollection<object, float>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x21C4DA4 Offset: 0x21C4DA4 VA: 0x21C4DA4
	|-Dictionary.ValueCollection<object, uint>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x21C57C0 Offset: 0x21C57C0 VA: 0x21C57C0
	|-Dictionary.ValueCollection<object, UInt32Enum>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x21C61D0 Offset: 0x21C61D0 VA: 0x21C61D0
	|-Dictionary.ValueCollection<object, Playable>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x21C6BB0 Offset: 0x21C6BB0 VA: 0x21C6BB0
	|-Dictionary.ValueCollection<HandleRef, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x21C75CC Offset: 0x21C75CC VA: 0x21C75CC
	|-Dictionary.ValueCollection<float, int>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x21C7FE8 Offset: 0x21C7FE8 VA: 0x21C7FE8
	|-Dictionary.ValueCollection<uint, int>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x21C89C8 Offset: 0x21C89C8 VA: 0x21C89C8
	|-Dictionary.ValueCollection<uint, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x21C93A8 Offset: 0x21C93A8 VA: 0x21C93A8
	|-Dictionary.ValueCollection<ValueTuple<object, int>, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x21C9D88 Offset: 0x21C9D88 VA: 0x21C9D88
	|-Dictionary.ValueCollection<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x21CA834 Offset: 0x21CA834 VA: 0x21CA834
	|-Dictionary.ValueCollection<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x21CB2E0 Offset: 0x21CB2E0 VA: 0x21CB2E0
	|-Dictionary.ValueCollection<Vector3, HalfEdgeMesh.Vertex>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x21CBD08 Offset: 0x21CBD08 VA: 0x21CBD08
	|-Dictionary.ValueCollection<Vector3, Vector3>.System.Collections.ICollection.get_SyncRoot
	*/
}

// Namespace: 
[Serializable]
