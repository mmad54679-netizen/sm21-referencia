// namespace: (global)
// kind: struct
// source: dump.cs lines 127563-129758

public struct Dictionary.Enumerator<TKey, TValue> : IEnumerator<KeyValuePair<TKey, TValue>>, IDisposable, IEnumerator, IDictionaryEnumerator // TypeDefIndex: 1485
{
	// Fields
	private Dictionary<TKey, TValue> dictionary; // 0x0
	private int version; // 0x0
	private int index; // 0x0
	private KeyValuePair<TKey, TValue> current; // 0x0
	private int getEnumeratorRetType; // 0x0

	// Properties
	public KeyValuePair<TKey, TValue> Current { get; }
	private object System.Collections.IEnumerator.Current { get; }
	private DictionaryEntry System.Collections.IDictionaryEnumerator.Entry { get; }
	private object System.Collections.IDictionaryEnumerator.Key { get; }
	private object System.Collections.IDictionaryEnumerator.Value { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(Dictionary<TKey, TValue> dictionary, int getEnumeratorRetType) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF40E04 Offset: 0xF40E04 VA: 0xF40E04
	|-Dictionary.Enumerator<ChartSparseDataSource.KeyElement, double>..ctor
	|
	|-RVA: 0xF40E78 Offset: 0xF40E78 VA: 0xF40E78
	|-Dictionary.Enumerator<ChartItemIndex, object>..ctor
	|
	|-RVA: 0xF40EE0 Offset: 0xF40EE0 VA: 0xF40EE0
	|-Dictionary.Enumerator<DoubleVector3, KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0xF40F58 Offset: 0xF40F58 VA: 0xF40F58
	|-Dictionary.Enumerator<CompStatsInfo, object>..ctor
	|
	|-RVA: 0xF40FC0 Offset: 0xF40FC0 VA: 0xF40FC0
	|-Dictionary.Enumerator<XPathNodeRef, XPathNodeRef>..ctor
	|
	|-RVA: 0xF4102C Offset: 0xF4102C VA: 0xF4102C
	|-Dictionary.Enumerator<BSYMMGR.TypeArrayKey, object>..ctor
	|
	|-RVA: 0xF410A0 Offset: 0xF410A0 VA: 0xF410A0
	|-Dictionary.Enumerator<KeyPair<object, object>, object>..ctor
	|
	|-RVA: 0xF41114 Offset: 0xF41114 VA: 0xF41114
	|-Dictionary.Enumerator<byte, CupWeekNumInfo>..ctor
	|
	|-RVA: 0xF41188 Offset: 0xF41188 VA: 0xF41188
	|-Dictionary.Enumerator<byte, bool>..ctor
	|
	|-RVA: 0xF411EC Offset: 0xF411EC VA: 0xF411EC
	|-Dictionary.Enumerator<byte, byte>..ctor
	|
	|-RVA: 0xF41250 Offset: 0xF41250 VA: 0xF41250
	|-Dictionary.Enumerator<byte, int>..ctor
	|
	|-RVA: 0xF412B4 Offset: 0xF412B4 VA: 0xF412B4
	|-Dictionary.Enumerator<byte, object>..ctor
	|
	|-RVA: 0xF4131C Offset: 0xF4131C VA: 0xF4131C
	|-Dictionary.Enumerator<byte, float>..ctor
	|
	|-RVA: 0xF41380 Offset: 0xF41380 VA: 0xF41380
	|-Dictionary.Enumerator<KeyValuePair<object, object>, object>..ctor
	|
	|-RVA: 0xF413F4 Offset: 0xF413F4 VA: 0xF413F4
	|-Dictionary.Enumerator<DateTime, int>..ctor
	|
	|-RVA: 0xF4145C Offset: 0xF4145C VA: 0xF4145C
	|-Dictionary.Enumerator<double, object>..ctor
	|
	|-RVA: 0xF414C4 Offset: 0xF414C4 VA: 0xF414C4
	|-Dictionary.Enumerator<Guid, object>..ctor
	|
	|-RVA: 0xF41538 Offset: 0xF41538 VA: 0xF41538
	|-Dictionary.Enumerator<short, byte>..ctor
	|
	|-RVA: 0xF41598 Offset: 0xF41598 VA: 0xF41598
	|-Dictionary.Enumerator<short, DateTime>..ctor
	|
	|-RVA: 0xF41600 Offset: 0xF41600 VA: 0xF41600
	|-Dictionary.Enumerator<short, double>..ctor
	|
	|-RVA: 0xF41668 Offset: 0xF41668 VA: 0xF41668
	|-Dictionary.Enumerator<short, short>..ctor
	|
	|-RVA: 0xF416C8 Offset: 0xF416C8 VA: 0xF416C8
	|-Dictionary.Enumerator<short, object>..ctor
	|
	|-RVA: 0xF41730 Offset: 0xF41730 VA: 0xF41730
	|-Dictionary.Enumerator<short, float>..ctor
	|
	|-RVA: 0xF41794 Offset: 0xF41794 VA: 0xF41794
	|-Dictionary.Enumerator<int, bool>..ctor
	|
	|-RVA: 0xF417F8 Offset: 0xF417F8 VA: 0xF417F8
	|-Dictionary.Enumerator<int, byte>..ctor
	|
	|-RVA: 0xF4185C Offset: 0xF4185C VA: 0xF4185C
	|-Dictionary.Enumerator<int, char>..ctor
	|
	|-RVA: 0xF418C0 Offset: 0xF418C0 VA: 0xF418C0
	|-Dictionary.Enumerator<int, KeyValuePair<object, float>>..ctor
	|
	|-RVA: 0xF41934 Offset: 0xF41934 VA: 0xF41934
	|-Dictionary.Enumerator<int, DateTime>..ctor
	|
	|-RVA: 0xF39C94 Offset: 0xF39C94 VA: 0xF39C94
	|-Dictionary.Enumerator<int, double>..ctor
	|
	|-RVA: 0xF39CFC Offset: 0xF39CFC VA: 0xF39CFC
	|-Dictionary.Enumerator<int, short>..ctor
	|
	|-RVA: 0xF39D60 Offset: 0xF39D60 VA: 0xF39D60
	|-Dictionary.Enumerator<int, int>..ctor
	|
	|-RVA: 0xF39DC4 Offset: 0xF39DC4 VA: 0xF39DC4
	|-Dictionary.Enumerator<int, Int32Enum>..ctor
	|
	|-RVA: 0xF39E28 Offset: 0xF39E28 VA: 0xF39E28
	|-Dictionary.Enumerator<int, long>..ctor
	|
	|-RVA: 0xF39E90 Offset: 0xF39E90 VA: 0xF39E90
	|-Dictionary.Enumerator<int, IntPtr>..ctor
	|
	|-RVA: 0xF39EF8 Offset: 0xF39EF8 VA: 0xF39EF8
	|-Dictionary.Enumerator<int, object>..ctor
	|
	|-RVA: 0xF39F60 Offset: 0xF39F60 VA: 0xF39F60
	|-Dictionary.Enumerator<int, float>..ctor
	|
	|-RVA: 0xF39FC4 Offset: 0xF39FC4 VA: 0xF39FC4
	|-Dictionary.Enumerator<int, Vector3>..ctor
	|
	|-RVA: 0xF3A02C Offset: 0xF3A02C VA: 0xF3A02C
	|-Dictionary.Enumerator<Int32Enum, bool>..ctor
	|
	|-RVA: 0xF3A090 Offset: 0xF3A090 VA: 0xF3A090
	|-Dictionary.Enumerator<Int32Enum, double>..ctor
	|
	|-RVA: 0xF3A0F8 Offset: 0xF3A0F8 VA: 0xF3A0F8
	|-Dictionary.Enumerator<Int32Enum, int>..ctor
	|
	|-RVA: 0xF3A15C Offset: 0xF3A15C VA: 0xF3A15C
	|-Dictionary.Enumerator<Int32Enum, Int32Enum>..ctor
	|
	|-RVA: 0xF3A1C0 Offset: 0xF3A1C0 VA: 0xF3A1C0
	|-Dictionary.Enumerator<Int32Enum, object>..ctor
	|
	|-RVA: 0xF3A228 Offset: 0xF3A228 VA: 0xF3A228
	|-Dictionary.Enumerator<Int32Enum, float>..ctor
	|
	|-RVA: 0xF3A28C Offset: 0xF3A28C VA: 0xF3A28C
	|-Dictionary.Enumerator<long, object>..ctor
	|
	|-RVA: 0xF3A2F4 Offset: 0xF3A2F4 VA: 0xF3A2F4
	|-Dictionary.Enumerator<IntPtr, object>..ctor
	|
	|-RVA: 0xF3A35C Offset: 0xF3A35C VA: 0xF3A35C
	|-Dictionary.Enumerator<object, ES2Header>..ctor
	|
	|-RVA: 0xF3A3C8 Offset: 0xF3A3C8 VA: 0xF3A3C8
	|-Dictionary.Enumerator<object, ES2Tag>..ctor
	|
	|-RVA: 0xF3A440 Offset: 0xF3A440 VA: 0xF3A440
	|-Dictionary.Enumerator<object, XPathNodeRef>..ctor
	|
	|-RVA: 0xF3A4B4 Offset: 0xF3A4B4 VA: 0xF3A4B4
	|-Dictionary.Enumerator<object, SQLiteConnection.IndexInfo>..ctor
	|
	|-RVA: 0xF3A52C Offset: 0xF3A52C VA: 0xF3A52C
	|-Dictionary.Enumerator<object, bool>..ctor
	|
	|-RVA: 0xF3A594 Offset: 0xF3A594 VA: 0xF3A594
	|-Dictionary.Enumerator<object, byte>..ctor
	|
	|-RVA: 0xF3A5FC Offset: 0xF3A5FC VA: 0xF3A5FC
	|-Dictionary.Enumerator<object, Decimal>..ctor
	|
	|-RVA: 0xF3A670 Offset: 0xF3A670 VA: 0xF3A670
	|-Dictionary.Enumerator<object, double>..ctor
	|
	|-RVA: 0xF3A6D8 Offset: 0xF3A6D8 VA: 0xF3A6D8
	|-Dictionary.Enumerator<object, short>..ctor
	|
	|-RVA: 0xF3A740 Offset: 0xF3A740 VA: 0xF3A740
	|-Dictionary.Enumerator<object, int>..ctor
	|
	|-RVA: 0xF3A7A8 Offset: 0xF3A7A8 VA: 0xF3A7A8
	|-Dictionary.Enumerator<object, Int32Enum>..ctor
	|
	|-RVA: 0xF3A810 Offset: 0xF3A810 VA: 0xF3A810
	|-Dictionary.Enumerator<object, object>..ctor
	|
	|-RVA: 0xF3A878 Offset: 0xF3A878 VA: 0xF3A878
	|-Dictionary.Enumerator<object, ResourceLocator>..ctor
	|
	|-RVA: 0xF3A8EC Offset: 0xF3A8EC VA: 0xF3A8EC
	|-Dictionary.Enumerator<object, float>..ctor
	|
	|-RVA: 0xF3A954 Offset: 0xF3A954 VA: 0xF3A954
	|-Dictionary.Enumerator<object, uint>..ctor
	|
	|-RVA: 0xF3A9BC Offset: 0xF3A9BC VA: 0xF3A9BC
	|-Dictionary.Enumerator<object, UInt32Enum>..ctor
	|
	|-RVA: 0xF3AA24 Offset: 0xF3AA24 VA: 0xF3AA24
	|-Dictionary.Enumerator<object, Playable>..ctor
	|
	|-RVA: 0xF3AA98 Offset: 0xF3AA98 VA: 0xF3AA98
	|-Dictionary.Enumerator<HandleRef, object>..ctor
	|
	|-RVA: 0xF3AB0C Offset: 0xF3AB0C VA: 0xF3AB0C
	|-Dictionary.Enumerator<float, int>..ctor
	|
	|-RVA: 0xF3AB70 Offset: 0xF3AB70 VA: 0xF3AB70
	|-Dictionary.Enumerator<uint, int>..ctor
	|
	|-RVA: 0xF3ABD4 Offset: 0xF3ABD4 VA: 0xF3ABD4
	|-Dictionary.Enumerator<uint, object>..ctor
	|
	|-RVA: 0xF3AC3C Offset: 0xF3AC3C VA: 0xF3AC3C
	|-Dictionary.Enumerator<ValueTuple<object, int>, object>..ctor
	|
	|-RVA: 0xF3ACB0 Offset: 0xF3ACB0 VA: 0xF3ACB0
	|-Dictionary.Enumerator<TerrainUtility.TerrainMap.TileCoord, object>..ctor
	|
	|-RVA: 0xF32B9C Offset: 0xF32B9C VA: 0xF32B9C
	|-Dictionary.Enumerator<Vector2Int, HalfEdgeMesh.HalfEdge>..ctor
	|
	|-RVA: 0xF32C08 Offset: 0xF32C08 VA: 0xF32C08
	|-Dictionary.Enumerator<Vector3, HalfEdgeMesh.Vertex>..ctor
	|
	|-RVA: 0xF32C74 Offset: 0xF32C74 VA: 0xF32C74
	|-Dictionary.Enumerator<Vector3, Vector3>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF40E30 Offset: 0xF40E30 VA: 0xF40E30
	|-Dictionary.Enumerator<ChartSparseDataSource.KeyElement, double>.MoveNext
	|
	|-RVA: 0xF40EA0 Offset: 0xF40EA0 VA: 0xF40EA0
	|-Dictionary.Enumerator<ChartItemIndex, object>.MoveNext
	|
	|-RVA: 0xF40F10 Offset: 0xF40F10 VA: 0xF40F10
	|-Dictionary.Enumerator<DoubleVector3, KeyValuePair<object, object>>.MoveNext
	|
	|-RVA: 0xF3A838 Offset: 0xF3A838 VA: 0xF3A838
	|-Dictionary.Enumerator<ICinemachineCamera, object>.MoveNext
	|-Dictionary.Enumerator<ObiDistanceField, ObiDistanceFieldHandle>.MoveNext
	|-Dictionary.Enumerator<object, object>.MoveNext
	|-Dictionary.Enumerator<string, DailyLoginRewardsContents>.MoveNext
	|-Dictionary.Enumerator<string, ES2AutoSave>.MoveNext
	|-Dictionary.Enumerator<string, ES2CachedFile>.MoveNext
	|-Dictionary.Enumerator<string, Fixture>.MoveNext
	|-Dictionary.Enumerator<string, SeasonHistory>.MoveNext
	|-Dictionary.Enumerator<string, JSONNode>.MoveNext
	|-Dictionary.Enumerator<string, Dictionary<string, object>>.MoveNext
	|-Dictionary.Enumerator<string, Index>.MoveNext
	|-Dictionary.Enumerator<string, HttpHeaders.HeaderBucket>.MoveNext
	|-Dictionary.Enumerator<string, object>.MoveNext
	|-Dictionary.Enumerator<string, string>.MoveNext
	|-Dictionary.Enumerator<string, JSONNode>.MoveNext
	|-Dictionary.Enumerator<string, Sprite>.MoveNext
	|-Dictionary.Enumerator<string, Transform>.MoveNext
	|-Dictionary.Enumerator<string, cTeam>.MoveNext
	|-Dictionary.Enumerator<Type, ES2Type>.MoveNext
	|-Dictionary.Enumerator<Type, VolumeComponent>.MoveNext
	|-Dictionary.Enumerator<XmlQualifiedName, SchemaElementDecl>.MoveNext
	|-Dictionary.Enumerator<EdgeCollider2D, ObiEdgeMeshHandle>.MoveNext
	|-Dictionary.Enumerator<Mesh, ObiTriangleMeshHandle>.MoveNext
	|-Dictionary.Enumerator<TerrainData, ObiHeightFieldHandle>.MoveNext
	|-Dictionary.Enumerator<Transform, UpdateTracker.UpdateStatus>.MoveNext
	|-Dictionary.Enumerator<Transform, ES2AutoSave>.MoveNext
	|
	|-RVA: 0xF40F80 Offset: 0xF40F80 VA: 0xF40F80
	|-Dictionary.Enumerator<CompStatsInfo, object>.MoveNext
	|
	|-RVA: 0xF3A1E8 Offset: 0xF3A1E8 VA: 0xF3A1E8
	|-Dictionary.Enumerator<GroupedGKAttributes, byte[]>.MoveNext
	|-Dictionary.Enumerator<GroupedOutfieldAttributes, byte[]>.MoveNext
	|-Dictionary.Enumerator<Int32Enum, object>.MoveNext
	|-Dictionary.Enumerator<SystemLanguage, string>.MoveNext
	|
	|-RVA: 0xF40FEC Offset: 0xF40FEC VA: 0xF40FEC
	|-Dictionary.Enumerator<XPathNodeRef, XPathNodeRef>.MoveNext
	|
	|-RVA: 0xF41058 Offset: 0xF41058 VA: 0xF41058
	|-Dictionary.Enumerator<BSYMMGR.TypeArrayKey, object>.MoveNext
	|
	|-RVA: 0xF410CC Offset: 0xF410CC VA: 0xF410CC
	|-Dictionary.Enumerator<KeyPair<object, object>, object>.MoveNext
	|
	|-RVA: 0xF3A7D0 Offset: 0xF3A7D0 VA: 0xF3A7D0
	|-Dictionary.Enumerator<JsonProperty, JsonSerializerInternalReader.PropertyPresence>.MoveNext
	|-Dictionary.Enumerator<object, Int32Enum>.MoveNext
	|
	|-RVA: 0xF41140 Offset: 0xF41140 VA: 0xF41140
	|-Dictionary.Enumerator<byte, CupWeekNumInfo>.MoveNext
	|
	|-RVA: 0xF411B0 Offset: 0xF411B0 VA: 0xF411B0
	|-Dictionary.Enumerator<byte, bool>.MoveNext
	|
	|-RVA: 0xF41214 Offset: 0xF41214 VA: 0xF41214
	|-Dictionary.Enumerator<byte, byte>.MoveNext
	|
	|-RVA: 0xF41278 Offset: 0xF41278 VA: 0xF41278
	|-Dictionary.Enumerator<byte, int>.MoveNext
	|
	|-RVA: 0xF412DC Offset: 0xF412DC VA: 0xF412DC
	|-Dictionary.Enumerator<byte, object>.MoveNext
	|
	|-RVA: 0xF41344 Offset: 0xF41344 VA: 0xF41344
	|-Dictionary.Enumerator<byte, float>.MoveNext
	|
	|-RVA: 0xF413AC Offset: 0xF413AC VA: 0xF413AC
	|-Dictionary.Enumerator<KeyValuePair<object, object>, object>.MoveNext
	|-Dictionary.Enumerator<KeyValuePair<Type, XmlRootAttribute>, XmlSerializer>.MoveNext
	|
	|-RVA: 0xF4141C Offset: 0xF4141C VA: 0xF4141C
	|-Dictionary.Enumerator<DateTime, int>.MoveNext
	|
	|-RVA: 0xF41484 Offset: 0xF41484 VA: 0xF41484
	|-Dictionary.Enumerator<double, object>.MoveNext
	|
	|-RVA: 0xF414F0 Offset: 0xF414F0 VA: 0xF414F0
	|-Dictionary.Enumerator<Guid, object>.MoveNext
	|
	|-RVA: 0xF416F0 Offset: 0xF416F0 VA: 0xF416F0
	|-Dictionary.Enumerator<short, CareerEntry>.MoveNext
	|-Dictionary.Enumerator<short, Club>.MoveNext
	|-Dictionary.Enumerator<short, StadiumStaticData.StadiumBuilding>.MoveNext
	|-Dictionary.Enumerator<short, List<short>>.MoveNext
	|-Dictionary.Enumerator<short, object>.MoveNext
	|-Dictionary.Enumerator<short, TrophyList>.MoveNext
	|
	|-RVA: 0xF4155C Offset: 0xF4155C VA: 0xF4155C
	|-Dictionary.Enumerator<short, byte>.MoveNext
	|
	|-RVA: 0xF415C0 Offset: 0xF415C0 VA: 0xF415C0
	|-Dictionary.Enumerator<short, DateTime>.MoveNext
	|
	|-RVA: 0xF41628 Offset: 0xF41628 VA: 0xF41628
	|-Dictionary.Enumerator<short, double>.MoveNext
	|
	|-RVA: 0xF4168C Offset: 0xF4168C VA: 0xF4168C
	|-Dictionary.Enumerator<short, short>.MoveNext
	|
	|-RVA: 0xF41758 Offset: 0xF41758 VA: 0xF41758
	|-Dictionary.Enumerator<short, float>.MoveNext
	|
	|-RVA: 0xF39F20 Offset: 0xF39F20 VA: 0xF39F20
	|-Dictionary.Enumerator<int, ContinentalComp>.MoveNext
	|-Dictionary.Enumerator<int, CountryData>.MoveNext
	|-Dictionary.Enumerator<int, CupData>.MoveNext
	|-Dictionary.Enumerator<int, CustomFormation>.MoveNext
	|-Dictionary.Enumerator<int, FacilityTree>.MoveNext
	|-Dictionary.Enumerator<int, FreeAgent>.MoveNext
	|-Dictionary.Enumerator<int, InjuredPlayer>.MoveNext
	|-Dictionary.Enumerator<int, LeagueData>.MoveNext
	|-Dictionary.Enumerator<int, PlayerData>.MoveNext
	|-Dictionary.Enumerator<int, PlayerForBestTeamList>.MoveNext
	|-Dictionary.Enumerator<int, PlayerTrainingAttributeReportList>.MoveNext
	|-Dictionary.Enumerator<int, SaveMetadata>.MoveNext
	|-Dictionary.Enumerator<int, Scout>.MoveNext
	|-Dictionary.Enumerator<int, StatContainer>.MoveNext
	|-Dictionary.Enumerator<int, List<FixtureSet>>.MoveNext
	|-Dictionary.Enumerator<int, List<InjuredPlayer>>.MoveNext
	|-Dictionary.Enumerator<int, List<Volume>>.MoveNext
	|-Dictionary.Enumerator<int, Stack<RTHandle>>.MoveNext
	|-Dictionary.Enumerator<int, int[]>.MoveNext
	|-Dictionary.Enumerator<int, object>.MoveNext
	|-Dictionary.Enumerator<int, PointerEventData>.MoveNext
	|-Dictionary.Enumerator<int, TerrainUtility.TerrainMap>.MoveNext
	|-Dictionary.Enumerator<int, GameObject>.MoveNext
	|-Dictionary.Enumerator<int, RTHandle[]>.MoveNext
	|-Dictionary.Enumerator<int, Transform>.MoveNext
	|-Dictionary.Enumerator<int, Dropdown>.MoveNext
	|-Dictionary.Enumerator<int, UserManagerLevel>.MoveNext
	|-Dictionary.Enumerator<int, cCollisionPair>.MoveNext
	|-Dictionary.Enumerator<int, cInjuries.cInjuredPart>.MoveNext
	|-Dictionary.Enumerator<int, cPlayer>.MoveNext
	|-Dictionary.Enumerator<int, v3d>.MoveNext
	|
	|-RVA: 0xF417BC Offset: 0xF417BC VA: 0xF417BC
	|-Dictionary.Enumerator<int, bool>.MoveNext
	|
	|-RVA: 0xF41820 Offset: 0xF41820 VA: 0xF41820
	|-Dictionary.Enumerator<int, byte>.MoveNext
	|
	|-RVA: 0xF41884 Offset: 0xF41884 VA: 0xF41884
	|-Dictionary.Enumerator<int, char>.MoveNext
	|
	|-RVA: 0xF418EC Offset: 0xF418EC VA: 0xF418EC
	|-Dictionary.Enumerator<int, KeyValuePair<object, float>>.MoveNext
	|
	|-RVA: 0xF4195C Offset: 0xF4195C VA: 0xF4195C
	|-Dictionary.Enumerator<int, DateTime>.MoveNext
	|
	|-RVA: 0xF39CBC Offset: 0xF39CBC VA: 0xF39CBC
	|-Dictionary.Enumerator<int, double>.MoveNext
	|
	|-RVA: 0xF39D24 Offset: 0xF39D24 VA: 0xF39D24
	|-Dictionary.Enumerator<int, short>.MoveNext
	|
	|-RVA: 0xF39D88 Offset: 0xF39D88 VA: 0xF39D88
	|-Dictionary.Enumerator<int, int>.MoveNext
	|
	|-RVA: 0xF39DEC Offset: 0xF39DEC VA: 0xF39DEC
	|-Dictionary.Enumerator<int, Int32Enum>.MoveNext
	|-Dictionary.Enumerator<int, ePlayerSquadStatus>.MoveNext
	|
	|-RVA: 0xF39E50 Offset: 0xF39E50 VA: 0xF39E50
	|-Dictionary.Enumerator<int, long>.MoveNext
	|
	|-RVA: 0xF39EB8 Offset: 0xF39EB8 VA: 0xF39EB8
	|-Dictionary.Enumerator<int, IntPtr>.MoveNext
	|
	|-RVA: 0xF39F88 Offset: 0xF39F88 VA: 0xF39F88
	|-Dictionary.Enumerator<int, float>.MoveNext
	|
	|-RVA: 0xF39FEC Offset: 0xF39FEC VA: 0xF39FEC
	|-Dictionary.Enumerator<int, Vector3>.MoveNext
	|
	|-RVA: 0xF3A054 Offset: 0xF3A054 VA: 0xF3A054
	|-Dictionary.Enumerator<Int32Enum, bool>.MoveNext
	|
	|-RVA: 0xF3A0B8 Offset: 0xF3A0B8 VA: 0xF3A0B8
	|-Dictionary.Enumerator<Int32Enum, double>.MoveNext
	|
	|-RVA: 0xF3A120 Offset: 0xF3A120 VA: 0xF3A120
	|-Dictionary.Enumerator<Int32Enum, int>.MoveNext
	|
	|-RVA: 0xF3A184 Offset: 0xF3A184 VA: 0xF3A184
	|-Dictionary.Enumerator<Int32Enum, Int32Enum>.MoveNext
	|
	|-RVA: 0xF3A250 Offset: 0xF3A250 VA: 0xF3A250
	|-Dictionary.Enumerator<Int32Enum, float>.MoveNext
	|-Dictionary.Enumerator<cSoccerEngine.backgroundFlourishTypes, float>.MoveNext
	|-Dictionary.Enumerator<cSoccerEngine.celebTypes, float>.MoveNext
	|-Dictionary.Enumerator<cSoccerEngine.flourishTypes, float>.MoveNext
	|
	|-RVA: 0xF3A2B4 Offset: 0xF3A2B4 VA: 0xF3A2B4
	|-Dictionary.Enumerator<long, object>.MoveNext
	|
	|-RVA: 0xF3A31C Offset: 0xF3A31C VA: 0xF3A31C
	|-Dictionary.Enumerator<IntPtr, object>.MoveNext
	|
	|-RVA: 0xF3A388 Offset: 0xF3A388 VA: 0xF3A388
	|-Dictionary.Enumerator<object, ES2Header>.MoveNext
	|
	|-RVA: 0xF3A3F8 Offset: 0xF3A3F8 VA: 0xF3A3F8
	|-Dictionary.Enumerator<object, ES2Tag>.MoveNext
	|-Dictionary.Enumerator<string, ES2Tag>.MoveNext
	|
	|-RVA: 0xF3A46C Offset: 0xF3A46C VA: 0xF3A46C
	|-Dictionary.Enumerator<object, XPathNodeRef>.MoveNext
	|
	|-RVA: 0xF3A4E4 Offset: 0xF3A4E4 VA: 0xF3A4E4
	|-Dictionary.Enumerator<object, SQLiteConnection.IndexInfo>.MoveNext
	|
	|-RVA: 0xF3A554 Offset: 0xF3A554 VA: 0xF3A554
	|-Dictionary.Enumerator<object, bool>.MoveNext
	|
	|-RVA: 0xF3A5BC Offset: 0xF3A5BC VA: 0xF3A5BC
	|-Dictionary.Enumerator<object, byte>.MoveNext
	|
	|-RVA: 0xF3A628 Offset: 0xF3A628 VA: 0xF3A628
	|-Dictionary.Enumerator<object, Decimal>.MoveNext
	|
	|-RVA: 0xF3A698 Offset: 0xF3A698 VA: 0xF3A698
	|-Dictionary.Enumerator<object, double>.MoveNext
	|
	|-RVA: 0xF3A700 Offset: 0xF3A700 VA: 0xF3A700
	|-Dictionary.Enumerator<object, short>.MoveNext
	|
	|-RVA: 0xF3A768 Offset: 0xF3A768 VA: 0xF3A768
	|-Dictionary.Enumerator<object, int>.MoveNext
	|
	|-RVA: 0xF3A8A4 Offset: 0xF3A8A4 VA: 0xF3A8A4
	|-Dictionary.Enumerator<object, ResourceLocator>.MoveNext
	|
	|-RVA: 0xF3A914 Offset: 0xF3A914 VA: 0xF3A914
	|-Dictionary.Enumerator<object, float>.MoveNext
	|
	|-RVA: 0xF3A97C Offset: 0xF3A97C VA: 0xF3A97C
	|-Dictionary.Enumerator<object, uint>.MoveNext
	|
	|-RVA: 0xF3A9E4 Offset: 0xF3A9E4 VA: 0xF3A9E4
	|-Dictionary.Enumerator<object, UInt32Enum>.MoveNext
	|
	|-RVA: 0xF3AA50 Offset: 0xF3AA50 VA: 0xF3AA50
	|-Dictionary.Enumerator<object, Playable>.MoveNext
	|
	|-RVA: 0xF3AAC4 Offset: 0xF3AAC4 VA: 0xF3AAC4
	|-Dictionary.Enumerator<HandleRef, object>.MoveNext
	|
	|-RVA: 0xF3AB34 Offset: 0xF3AB34 VA: 0xF3AB34
	|-Dictionary.Enumerator<float, int>.MoveNext
	|
	|-RVA: 0xF3AB98 Offset: 0xF3AB98 VA: 0xF3AB98
	|-Dictionary.Enumerator<uint, int>.MoveNext
	|
	|-RVA: 0xF3ABFC Offset: 0xF3ABFC VA: 0xF3ABFC
	|-Dictionary.Enumerator<uint, object>.MoveNext
	|
	|-RVA: 0xF3AC68 Offset: 0xF3AC68 VA: 0xF3AC68
	|-Dictionary.Enumerator<ValueTuple<object, int>, object>.MoveNext
	|
	|-RVA: 0xF3ACD8 Offset: 0xF3ACD8 VA: 0xF3ACD8
	|-Dictionary.Enumerator<TerrainUtility.TerrainMap.TileCoord, object>.MoveNext
	|-Dictionary.Enumerator<TerrainUtility.TerrainMap.TileCoord, Terrain>.MoveNext
	|
	|-RVA: 0xF32BC8 Offset: 0xF32BC8 VA: 0xF32BC8
	|-Dictionary.Enumerator<Vector2Int, HalfEdgeMesh.HalfEdge>.MoveNext
	|
	|-RVA: 0xF32C34 Offset: 0xF32C34 VA: 0xF32C34
	|-Dictionary.Enumerator<Vector3, HalfEdgeMesh.Vertex>.MoveNext
	|
	|-RVA: 0xF32CA0 Offset: 0xF32CA0 VA: 0xF32CA0
	|-Dictionary.Enumerator<Vector3, Vector3>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public KeyValuePair<TKey, TValue> get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF40E38 Offset: 0xF40E38 VA: 0xF40E38
	|-Dictionary.Enumerator<ChartSparseDataSource.KeyElement, double>.get_Current
	|
	|-RVA: 0xF3A840 Offset: 0xF3A840 VA: 0xF3A840
	|-Dictionary.Enumerator<ICinemachineCamera, object>.get_Current
	|-Dictionary.Enumerator<ObiDistanceField, ObiDistanceFieldHandle>.get_Current
	|-Dictionary.Enumerator<string, DailyLoginRewardsContents>.get_Current
	|-Dictionary.Enumerator<string, ES2AutoSave>.get_Current
	|-Dictionary.Enumerator<string, ES2CachedFile>.get_Current
	|-Dictionary.Enumerator<string, Fixture>.get_Current
	|-Dictionary.Enumerator<string, SeasonHistory>.get_Current
	|-Dictionary.Enumerator<string, JSONNode>.get_Current
	|-Dictionary.Enumerator<string, Dictionary<string, object>>.get_Current
	|-Dictionary.Enumerator<string, Index>.get_Current
	|-Dictionary.Enumerator<string, HttpHeaders.HeaderBucket>.get_Current
	|-Dictionary.Enumerator<string, object>.get_Current
	|-Dictionary.Enumerator<string, JSONNode>.get_Current
	|-Dictionary.Enumerator<string, Sprite>.get_Current
	|-Dictionary.Enumerator<string, Transform>.get_Current
	|-Dictionary.Enumerator<string, cTeam>.get_Current
	|-Dictionary.Enumerator<Type, ES2Type>.get_Current
	|-Dictionary.Enumerator<Type, VolumeComponent>.get_Current
	|-Dictionary.Enumerator<XmlQualifiedName, SchemaElementDecl>.get_Current
	|-Dictionary.Enumerator<EdgeCollider2D, ObiEdgeMeshHandle>.get_Current
	|-Dictionary.Enumerator<Mesh, ObiTriangleMeshHandle>.get_Current
	|-Dictionary.Enumerator<TerrainData, ObiHeightFieldHandle>.get_Current
	|-Dictionary.Enumerator<Transform, UpdateTracker.UpdateStatus>.get_Current
	|-Dictionary.Enumerator<Transform, ES2AutoSave>.get_Current
	|-Dictionary.Enumerator<object, object>.get_Current
	|-Dictionary.Enumerator<string, string>.get_Current
	|
	|-RVA: 0xF3A1F0 Offset: 0xF3A1F0 VA: 0xF3A1F0
	|-Dictionary.Enumerator<GroupedGKAttributes, byte[]>.get_Current
	|-Dictionary.Enumerator<GroupedOutfieldAttributes, byte[]>.get_Current
	|-Dictionary.Enumerator<SystemLanguage, string>.get_Current
	|-Dictionary.Enumerator<Int32Enum, object>.get_Current
	|
	|-RVA: 0xF3A7D8 Offset: 0xF3A7D8 VA: 0xF3A7D8
	|-Dictionary.Enumerator<JsonProperty, JsonSerializerInternalReader.PropertyPresence>.get_Current
	|-Dictionary.Enumerator<object, Int32Enum>.get_Current
	|
	|-RVA: 0xF4121C Offset: 0xF4121C VA: 0xF4121C
	|-Dictionary.Enumerator<byte, byte>.get_Current
	|
	|-RVA: 0xF413B4 Offset: 0xF413B4 VA: 0xF413B4
	|-Dictionary.Enumerator<KeyValuePair<Type, XmlRootAttribute>, XmlSerializer>.get_Current
	|-Dictionary.Enumerator<KeyValuePair<object, object>, object>.get_Current
	|
	|-RVA: 0xF416F8 Offset: 0xF416F8 VA: 0xF416F8
	|-Dictionary.Enumerator<short, CareerEntry>.get_Current
	|-Dictionary.Enumerator<short, Club>.get_Current
	|-Dictionary.Enumerator<short, StadiumStaticData.StadiumBuilding>.get_Current
	|-Dictionary.Enumerator<short, List<short>>.get_Current
	|-Dictionary.Enumerator<short, TrophyList>.get_Current
	|-Dictionary.Enumerator<short, object>.get_Current
	|
	|-RVA: 0xF41694 Offset: 0xF41694 VA: 0xF41694
	|-Dictionary.Enumerator<short, short>.get_Current
	|
	|-RVA: 0xF39F28 Offset: 0xF39F28 VA: 0xF39F28
	|-Dictionary.Enumerator<int, ContinentalComp>.get_Current
	|-Dictionary.Enumerator<int, CountryData>.get_Current
	|-Dictionary.Enumerator<int, CupData>.get_Current
	|-Dictionary.Enumerator<int, CustomFormation>.get_Current
	|-Dictionary.Enumerator<int, FacilityTree>.get_Current
	|-Dictionary.Enumerator<int, FreeAgent>.get_Current
	|-Dictionary.Enumerator<int, InjuredPlayer>.get_Current
	|-Dictionary.Enumerator<int, LeagueData>.get_Current
	|-Dictionary.Enumerator<int, PlayerData>.get_Current
	|-Dictionary.Enumerator<int, PlayerForBestTeamList>.get_Current
	|-Dictionary.Enumerator<int, PlayerTrainingAttributeReportList>.get_Current
	|-Dictionary.Enumerator<int, SaveMetadata>.get_Current
	|-Dictionary.Enumerator<int, Scout>.get_Current
	|-Dictionary.Enumerator<int, StatContainer>.get_Current
	|-Dictionary.Enumerator<int, List<FixtureSet>>.get_Current
	|-Dictionary.Enumerator<int, List<InjuredPlayer>>.get_Current
	|-Dictionary.Enumerator<int, List<Volume>>.get_Current
	|-Dictionary.Enumerator<int, Stack<RTHandle>>.get_Current
	|-Dictionary.Enumerator<int, int[]>.get_Current
	|-Dictionary.Enumerator<int, PointerEventData>.get_Current
	|-Dictionary.Enumerator<int, TerrainUtility.TerrainMap>.get_Current
	|-Dictionary.Enumerator<int, GameObject>.get_Current
	|-Dictionary.Enumerator<int, RTHandle[]>.get_Current
	|-Dictionary.Enumerator<int, Transform>.get_Current
	|-Dictionary.Enumerator<int, Dropdown>.get_Current
	|-Dictionary.Enumerator<int, UserManagerLevel>.get_Current
	|-Dictionary.Enumerator<int, cCollisionPair>.get_Current
	|-Dictionary.Enumerator<int, cInjuries.cInjuredPart>.get_Current
	|-Dictionary.Enumerator<int, cPlayer>.get_Current
	|-Dictionary.Enumerator<int, v3d>.get_Current
	|-Dictionary.Enumerator<int, object>.get_Current
	|
	|-RVA: 0xF39D90 Offset: 0xF39D90 VA: 0xF39D90
	|-Dictionary.Enumerator<int, int>.get_Current
	|
	|-RVA: 0xF39DF4 Offset: 0xF39DF4 VA: 0xF39DF4
	|-Dictionary.Enumerator<int, ePlayerSquadStatus>.get_Current
	|-Dictionary.Enumerator<int, Int32Enum>.get_Current
	|
	|-RVA: 0xF3AB3C Offset: 0xF3AB3C VA: 0xF3AB3C
	|-Dictionary.Enumerator<float, int>.get_Current
	|
	|-RVA: 0xF3A400 Offset: 0xF3A400 VA: 0xF3A400
	|-Dictionary.Enumerator<string, ES2Tag>.get_Current
	|-Dictionary.Enumerator<object, ES2Tag>.get_Current
	|
	|-RVA: 0xF3ACE0 Offset: 0xF3ACE0 VA: 0xF3ACE0
	|-Dictionary.Enumerator<TerrainUtility.TerrainMap.TileCoord, Terrain>.get_Current
	|-Dictionary.Enumerator<TerrainUtility.TerrainMap.TileCoord, object>.get_Current
	|
	|-RVA: 0xF32BD0 Offset: 0xF32BD0 VA: 0xF32BD0
	|-Dictionary.Enumerator<Vector2Int, HalfEdgeMesh.HalfEdge>.get_Current
	|
	|-RVA: 0xF3A258 Offset: 0xF3A258 VA: 0xF3A258
	|-Dictionary.Enumerator<cSoccerEngine.backgroundFlourishTypes, float>.get_Current
	|-Dictionary.Enumerator<cSoccerEngine.celebTypes, float>.get_Current
	|-Dictionary.Enumerator<cSoccerEngine.flourishTypes, float>.get_Current
	|-Dictionary.Enumerator<Int32Enum, float>.get_Current
	|
	|-RVA: 0xF40EA8 Offset: 0xF40EA8 VA: 0xF40EA8
	|-Dictionary.Enumerator<ChartItemIndex, object>.get_Current
	|
	|-RVA: 0xF40F18 Offset: 0xF40F18 VA: 0xF40F18
	|-Dictionary.Enumerator<DoubleVector3, KeyValuePair<object, object>>.get_Current
	|
	|-RVA: 0xF40F88 Offset: 0xF40F88 VA: 0xF40F88
	|-Dictionary.Enumerator<CompStatsInfo, object>.get_Current
	|
	|-RVA: 0xF40FF4 Offset: 0xF40FF4 VA: 0xF40FF4
	|-Dictionary.Enumerator<XPathNodeRef, XPathNodeRef>.get_Current
	|
	|-RVA: 0xF41060 Offset: 0xF41060 VA: 0xF41060
	|-Dictionary.Enumerator<BSYMMGR.TypeArrayKey, object>.get_Current
	|
	|-RVA: 0xF410D4 Offset: 0xF410D4 VA: 0xF410D4
	|-Dictionary.Enumerator<KeyPair<object, object>, object>.get_Current
	|
	|-RVA: 0xF41148 Offset: 0xF41148 VA: 0xF41148
	|-Dictionary.Enumerator<byte, CupWeekNumInfo>.get_Current
	|
	|-RVA: 0xF411B8 Offset: 0xF411B8 VA: 0xF411B8
	|-Dictionary.Enumerator<byte, bool>.get_Current
	|
	|-RVA: 0xF41280 Offset: 0xF41280 VA: 0xF41280
	|-Dictionary.Enumerator<byte, int>.get_Current
	|
	|-RVA: 0xF412E4 Offset: 0xF412E4 VA: 0xF412E4
	|-Dictionary.Enumerator<byte, object>.get_Current
	|
	|-RVA: 0xF4134C Offset: 0xF4134C VA: 0xF4134C
	|-Dictionary.Enumerator<byte, float>.get_Current
	|
	|-RVA: 0xF41424 Offset: 0xF41424 VA: 0xF41424
	|-Dictionary.Enumerator<DateTime, int>.get_Current
	|
	|-RVA: 0xF4148C Offset: 0xF4148C VA: 0xF4148C
	|-Dictionary.Enumerator<double, object>.get_Current
	|
	|-RVA: 0xF414F8 Offset: 0xF414F8 VA: 0xF414F8
	|-Dictionary.Enumerator<Guid, object>.get_Current
	|
	|-RVA: 0xF41564 Offset: 0xF41564 VA: 0xF41564
	|-Dictionary.Enumerator<short, byte>.get_Current
	|
	|-RVA: 0xF415C8 Offset: 0xF415C8 VA: 0xF415C8
	|-Dictionary.Enumerator<short, DateTime>.get_Current
	|
	|-RVA: 0xF41630 Offset: 0xF41630 VA: 0xF41630
	|-Dictionary.Enumerator<short, double>.get_Current
	|
	|-RVA: 0xF41760 Offset: 0xF41760 VA: 0xF41760
	|-Dictionary.Enumerator<short, float>.get_Current
	|
	|-RVA: 0xF417C4 Offset: 0xF417C4 VA: 0xF417C4
	|-Dictionary.Enumerator<int, bool>.get_Current
	|
	|-RVA: 0xF41828 Offset: 0xF41828 VA: 0xF41828
	|-Dictionary.Enumerator<int, byte>.get_Current
	|
	|-RVA: 0xF4188C Offset: 0xF4188C VA: 0xF4188C
	|-Dictionary.Enumerator<int, char>.get_Current
	|
	|-RVA: 0xF418F4 Offset: 0xF418F4 VA: 0xF418F4
	|-Dictionary.Enumerator<int, KeyValuePair<object, float>>.get_Current
	|
	|-RVA: 0xF41964 Offset: 0xF41964 VA: 0xF41964
	|-Dictionary.Enumerator<int, DateTime>.get_Current
	|
	|-RVA: 0xF39CC4 Offset: 0xF39CC4 VA: 0xF39CC4
	|-Dictionary.Enumerator<int, double>.get_Current
	|
	|-RVA: 0xF39D2C Offset: 0xF39D2C VA: 0xF39D2C
	|-Dictionary.Enumerator<int, short>.get_Current
	|
	|-RVA: 0xF39E58 Offset: 0xF39E58 VA: 0xF39E58
	|-Dictionary.Enumerator<int, long>.get_Current
	|
	|-RVA: 0xF39EC0 Offset: 0xF39EC0 VA: 0xF39EC0
	|-Dictionary.Enumerator<int, IntPtr>.get_Current
	|
	|-RVA: 0xF39F90 Offset: 0xF39F90 VA: 0xF39F90
	|-Dictionary.Enumerator<int, float>.get_Current
	|
	|-RVA: 0xF39FF4 Offset: 0xF39FF4 VA: 0xF39FF4
	|-Dictionary.Enumerator<int, Vector3>.get_Current
	|
	|-RVA: 0xF3A05C Offset: 0xF3A05C VA: 0xF3A05C
	|-Dictionary.Enumerator<Int32Enum, bool>.get_Current
	|
	|-RVA: 0xF3A0C0 Offset: 0xF3A0C0 VA: 0xF3A0C0
	|-Dictionary.Enumerator<Int32Enum, double>.get_Current
	|
	|-RVA: 0xF3A128 Offset: 0xF3A128 VA: 0xF3A128
	|-Dictionary.Enumerator<Int32Enum, int>.get_Current
	|
	|-RVA: 0xF3A18C Offset: 0xF3A18C VA: 0xF3A18C
	|-Dictionary.Enumerator<Int32Enum, Int32Enum>.get_Current
	|
	|-RVA: 0xF3A2BC Offset: 0xF3A2BC VA: 0xF3A2BC
	|-Dictionary.Enumerator<long, object>.get_Current
	|
	|-RVA: 0xF3A324 Offset: 0xF3A324 VA: 0xF3A324
	|-Dictionary.Enumerator<IntPtr, object>.get_Current
	|
	|-RVA: 0xF3A390 Offset: 0xF3A390 VA: 0xF3A390
	|-Dictionary.Enumerator<object, ES2Header>.get_Current
	|
	|-RVA: 0xF3A474 Offset: 0xF3A474 VA: 0xF3A474
	|-Dictionary.Enumerator<object, XPathNodeRef>.get_Current
	|
	|-RVA: 0xF3A4EC Offset: 0xF3A4EC VA: 0xF3A4EC
	|-Dictionary.Enumerator<object, SQLiteConnection.IndexInfo>.get_Current
	|
	|-RVA: 0xF3A55C Offset: 0xF3A55C VA: 0xF3A55C
	|-Dictionary.Enumerator<object, bool>.get_Current
	|
	|-RVA: 0xF3A5C4 Offset: 0xF3A5C4 VA: 0xF3A5C4
	|-Dictionary.Enumerator<object, byte>.get_Current
	|
	|-RVA: 0xF3A630 Offset: 0xF3A630 VA: 0xF3A630
	|-Dictionary.Enumerator<object, Decimal>.get_Current
	|
	|-RVA: 0xF3A6A0 Offset: 0xF3A6A0 VA: 0xF3A6A0
	|-Dictionary.Enumerator<object, double>.get_Current
	|
	|-RVA: 0xF3A708 Offset: 0xF3A708 VA: 0xF3A708
	|-Dictionary.Enumerator<object, short>.get_Current
	|
	|-RVA: 0xF3A770 Offset: 0xF3A770 VA: 0xF3A770
	|-Dictionary.Enumerator<object, int>.get_Current
	|
	|-RVA: 0xF3A8AC Offset: 0xF3A8AC VA: 0xF3A8AC
	|-Dictionary.Enumerator<object, ResourceLocator>.get_Current
	|
	|-RVA: 0xF3A91C Offset: 0xF3A91C VA: 0xF3A91C
	|-Dictionary.Enumerator<object, float>.get_Current
	|
	|-RVA: 0xF3A984 Offset: 0xF3A984 VA: 0xF3A984
	|-Dictionary.Enumerator<object, uint>.get_Current
	|
	|-RVA: 0xF3A9EC Offset: 0xF3A9EC VA: 0xF3A9EC
	|-Dictionary.Enumerator<object, UInt32Enum>.get_Current
	|
	|-RVA: 0xF3AA58 Offset: 0xF3AA58 VA: 0xF3AA58
	|-Dictionary.Enumerator<object, Playable>.get_Current
	|
	|-RVA: 0xF3AACC Offset: 0xF3AACC VA: 0xF3AACC
	|-Dictionary.Enumerator<HandleRef, object>.get_Current
	|
	|-RVA: 0xF3ABA0 Offset: 0xF3ABA0 VA: 0xF3ABA0
	|-Dictionary.Enumerator<uint, int>.get_Current
	|
	|-RVA: 0xF3AC04 Offset: 0xF3AC04 VA: 0xF3AC04
	|-Dictionary.Enumerator<uint, object>.get_Current
	|
	|-RVA: 0xF3AC70 Offset: 0xF3AC70 VA: 0xF3AC70
	|-Dictionary.Enumerator<ValueTuple<object, int>, object>.get_Current
	|
	|-RVA: 0xF32C3C Offset: 0xF32C3C VA: 0xF32C3C
	|-Dictionary.Enumerator<Vector3, HalfEdgeMesh.Vertex>.get_Current
	|
	|-RVA: 0xF32CA8 Offset: 0xF32CA8 VA: 0xF32CA8
	|-Dictionary.Enumerator<Vector3, Vector3>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF40E4C Offset: 0xF40E4C VA: 0xF40E4C
	|-Dictionary.Enumerator<ChartSparseDataSource.KeyElement, double>.Dispose
	|
	|-RVA: 0xF40EB4 Offset: 0xF40EB4 VA: 0xF40EB4
	|-Dictionary.Enumerator<ChartItemIndex, object>.Dispose
	|
	|-RVA: 0xF40F2C Offset: 0xF40F2C VA: 0xF40F2C
	|-Dictionary.Enumerator<DoubleVector3, KeyValuePair<object, object>>.Dispose
	|
	|-RVA: 0xF40F94 Offset: 0xF40F94 VA: 0xF40F94
	|-Dictionary.Enumerator<CompStatsInfo, object>.Dispose
	|
	|-RVA: 0xF3A1FC Offset: 0xF3A1FC VA: 0xF3A1FC
	|-Dictionary.Enumerator<GroupedGKAttributes, byte[]>.Dispose
	|-Dictionary.Enumerator<GroupedOutfieldAttributes, byte[]>.Dispose
	|-Dictionary.Enumerator<Int32Enum, object>.Dispose
	|-Dictionary.Enumerator<SystemLanguage, string>.Dispose
	|
	|-RVA: 0xF41000 Offset: 0xF41000 VA: 0xF41000
	|-Dictionary.Enumerator<XPathNodeRef, XPathNodeRef>.Dispose
	|
	|-RVA: 0xF41074 Offset: 0xF41074 VA: 0xF41074
	|-Dictionary.Enumerator<BSYMMGR.TypeArrayKey, object>.Dispose
	|
	|-RVA: 0xF410E8 Offset: 0xF410E8 VA: 0xF410E8
	|-Dictionary.Enumerator<KeyPair<object, object>, object>.Dispose
	|
	|-RVA: 0xF3A7E4 Offset: 0xF3A7E4 VA: 0xF3A7E4
	|-Dictionary.Enumerator<JsonProperty, JsonSerializerInternalReader.PropertyPresence>.Dispose
	|-Dictionary.Enumerator<object, Int32Enum>.Dispose
	|
	|-RVA: 0xF3A84C Offset: 0xF3A84C VA: 0xF3A84C
	|-Dictionary.Enumerator<ObiDistanceField, ObiDistanceFieldHandle>.Dispose
	|-Dictionary.Enumerator<object, object>.Dispose
	|-Dictionary.Enumerator<string, DailyLoginRewardsContents>.Dispose
	|-Dictionary.Enumerator<string, ES2AutoSave>.Dispose
	|-Dictionary.Enumerator<string, ES2CachedFile>.Dispose
	|-Dictionary.Enumerator<string, Fixture>.Dispose
	|-Dictionary.Enumerator<string, SeasonHistory>.Dispose
	|-Dictionary.Enumerator<string, JSONNode>.Dispose
	|-Dictionary.Enumerator<string, Dictionary<string, object>>.Dispose
	|-Dictionary.Enumerator<string, Index>.Dispose
	|-Dictionary.Enumerator<string, HttpHeaders.HeaderBucket>.Dispose
	|-Dictionary.Enumerator<string, object>.Dispose
	|-Dictionary.Enumerator<string, string>.Dispose
	|-Dictionary.Enumerator<string, JSONNode>.Dispose
	|-Dictionary.Enumerator<string, Sprite>.Dispose
	|-Dictionary.Enumerator<string, Transform>.Dispose
	|-Dictionary.Enumerator<string, cTeam>.Dispose
	|-Dictionary.Enumerator<Type, ES2Type>.Dispose
	|-Dictionary.Enumerator<Type, VolumeComponent>.Dispose
	|-Dictionary.Enumerator<XmlQualifiedName, SchemaElementDecl>.Dispose
	|-Dictionary.Enumerator<EdgeCollider2D, ObiEdgeMeshHandle>.Dispose
	|-Dictionary.Enumerator<Mesh, ObiTriangleMeshHandle>.Dispose
	|-Dictionary.Enumerator<TerrainData, ObiHeightFieldHandle>.Dispose
	|-Dictionary.Enumerator<Transform, ES2AutoSave>.Dispose
	|
	|-RVA: 0xF4115C Offset: 0xF4115C VA: 0xF4115C
	|-Dictionary.Enumerator<byte, CupWeekNumInfo>.Dispose
	|
	|-RVA: 0xF411C0 Offset: 0xF411C0 VA: 0xF411C0
	|-Dictionary.Enumerator<byte, bool>.Dispose
	|
	|-RVA: 0xF41224 Offset: 0xF41224 VA: 0xF41224
	|-Dictionary.Enumerator<byte, byte>.Dispose
	|
	|-RVA: 0xF41288 Offset: 0xF41288 VA: 0xF41288
	|-Dictionary.Enumerator<byte, int>.Dispose
	|
	|-RVA: 0xF412F0 Offset: 0xF412F0 VA: 0xF412F0
	|-Dictionary.Enumerator<byte, object>.Dispose
	|
	|-RVA: 0xF41354 Offset: 0xF41354 VA: 0xF41354
	|-Dictionary.Enumerator<byte, float>.Dispose
	|
	|-RVA: 0xF413C8 Offset: 0xF413C8 VA: 0xF413C8
	|-Dictionary.Enumerator<KeyValuePair<object, object>, object>.Dispose
	|-Dictionary.Enumerator<KeyValuePair<Type, XmlRootAttribute>, XmlSerializer>.Dispose
	|
	|-RVA: 0xF41430 Offset: 0xF41430 VA: 0xF41430
	|-Dictionary.Enumerator<DateTime, int>.Dispose
	|
	|-RVA: 0xF41498 Offset: 0xF41498 VA: 0xF41498
	|-Dictionary.Enumerator<double, object>.Dispose
	|
	|-RVA: 0xF4150C Offset: 0xF4150C VA: 0xF4150C
	|-Dictionary.Enumerator<Guid, object>.Dispose
	|
	|-RVA: 0xF41704 Offset: 0xF41704 VA: 0xF41704
	|-Dictionary.Enumerator<short, CareerEntry>.Dispose
	|-Dictionary.Enumerator<short, Club>.Dispose
	|-Dictionary.Enumerator<short, StadiumStaticData.StadiumBuilding>.Dispose
	|-Dictionary.Enumerator<short, List<short>>.Dispose
	|-Dictionary.Enumerator<short, object>.Dispose
	|-Dictionary.Enumerator<short, TrophyList>.Dispose
	|
	|-RVA: 0xF4156C Offset: 0xF4156C VA: 0xF4156C
	|-Dictionary.Enumerator<short, byte>.Dispose
	|
	|-RVA: 0xF415D4 Offset: 0xF415D4 VA: 0xF415D4
	|-Dictionary.Enumerator<short, DateTime>.Dispose
	|
	|-RVA: 0xF4163C Offset: 0xF4163C VA: 0xF4163C
	|-Dictionary.Enumerator<short, double>.Dispose
	|
	|-RVA: 0xF4169C Offset: 0xF4169C VA: 0xF4169C
	|-Dictionary.Enumerator<short, short>.Dispose
	|
	|-RVA: 0xF41768 Offset: 0xF41768 VA: 0xF41768
	|-Dictionary.Enumerator<short, float>.Dispose
	|
	|-RVA: 0xF39F34 Offset: 0xF39F34 VA: 0xF39F34
	|-Dictionary.Enumerator<int, ContinentalComp>.Dispose
	|-Dictionary.Enumerator<int, CountryData>.Dispose
	|-Dictionary.Enumerator<int, CupData>.Dispose
	|-Dictionary.Enumerator<int, CustomFormation>.Dispose
	|-Dictionary.Enumerator<int, FacilityTree>.Dispose
	|-Dictionary.Enumerator<int, FreeAgent>.Dispose
	|-Dictionary.Enumerator<int, InjuredPlayer>.Dispose
	|-Dictionary.Enumerator<int, LeagueData>.Dispose
	|-Dictionary.Enumerator<int, PlayerData>.Dispose
	|-Dictionary.Enumerator<int, PlayerForBestTeamList>.Dispose
	|-Dictionary.Enumerator<int, PlayerTrainingAttributeReportList>.Dispose
	|-Dictionary.Enumerator<int, SaveMetadata>.Dispose
	|-Dictionary.Enumerator<int, Scout>.Dispose
	|-Dictionary.Enumerator<int, StatContainer>.Dispose
	|-Dictionary.Enumerator<int, List<FixtureSet>>.Dispose
	|-Dictionary.Enumerator<int, List<InjuredPlayer>>.Dispose
	|-Dictionary.Enumerator<int, List<Volume>>.Dispose
	|-Dictionary.Enumerator<int, Stack<RTHandle>>.Dispose
	|-Dictionary.Enumerator<int, int[]>.Dispose
	|-Dictionary.Enumerator<int, object>.Dispose
	|-Dictionary.Enumerator<int, PointerEventData>.Dispose
	|-Dictionary.Enumerator<int, TerrainUtility.TerrainMap>.Dispose
	|-Dictionary.Enumerator<int, GameObject>.Dispose
	|-Dictionary.Enumerator<int, RTHandle[]>.Dispose
	|-Dictionary.Enumerator<int, Transform>.Dispose
	|-Dictionary.Enumerator<int, Dropdown>.Dispose
	|-Dictionary.Enumerator<int, UserManagerLevel>.Dispose
	|-Dictionary.Enumerator<int, cCollisionPair>.Dispose
	|-Dictionary.Enumerator<int, cInjuries.cInjuredPart>.Dispose
	|-Dictionary.Enumerator<int, cPlayer>.Dispose
	|-Dictionary.Enumerator<int, v3d>.Dispose
	|
	|-RVA: 0xF417CC Offset: 0xF417CC VA: 0xF417CC
	|-Dictionary.Enumerator<int, bool>.Dispose
	|
	|-RVA: 0xF41830 Offset: 0xF41830 VA: 0xF41830
	|-Dictionary.Enumerator<int, byte>.Dispose
	|
	|-RVA: 0xF41894 Offset: 0xF41894 VA: 0xF41894
	|-Dictionary.Enumerator<int, char>.Dispose
	|
	|-RVA: 0xF41908 Offset: 0xF41908 VA: 0xF41908
	|-Dictionary.Enumerator<int, KeyValuePair<object, float>>.Dispose
	|
	|-RVA: 0xF41970 Offset: 0xF41970 VA: 0xF41970
	|-Dictionary.Enumerator<int, DateTime>.Dispose
	|
	|-RVA: 0xF39CD0 Offset: 0xF39CD0 VA: 0xF39CD0
	|-Dictionary.Enumerator<int, double>.Dispose
	|
	|-RVA: 0xF39D34 Offset: 0xF39D34 VA: 0xF39D34
	|-Dictionary.Enumerator<int, short>.Dispose
	|
	|-RVA: 0xF39D98 Offset: 0xF39D98 VA: 0xF39D98
	|-Dictionary.Enumerator<int, int>.Dispose
	|
	|-RVA: 0xF39DFC Offset: 0xF39DFC VA: 0xF39DFC
	|-Dictionary.Enumerator<int, Int32Enum>.Dispose
	|-Dictionary.Enumerator<int, ePlayerSquadStatus>.Dispose
	|
	|-RVA: 0xF39E64 Offset: 0xF39E64 VA: 0xF39E64
	|-Dictionary.Enumerator<int, long>.Dispose
	|
	|-RVA: 0xF39ECC Offset: 0xF39ECC VA: 0xF39ECC
	|-Dictionary.Enumerator<int, IntPtr>.Dispose
	|
	|-RVA: 0xF39F98 Offset: 0xF39F98 VA: 0xF39F98
	|-Dictionary.Enumerator<int, float>.Dispose
	|
	|-RVA: 0xF3A000 Offset: 0xF3A000 VA: 0xF3A000
	|-Dictionary.Enumerator<int, Vector3>.Dispose
	|
	|-RVA: 0xF3A064 Offset: 0xF3A064 VA: 0xF3A064
	|-Dictionary.Enumerator<Int32Enum, bool>.Dispose
	|
	|-RVA: 0xF3A0CC Offset: 0xF3A0CC VA: 0xF3A0CC
	|-Dictionary.Enumerator<Int32Enum, double>.Dispose
	|
	|-RVA: 0xF3A130 Offset: 0xF3A130 VA: 0xF3A130
	|-Dictionary.Enumerator<Int32Enum, int>.Dispose
	|
	|-RVA: 0xF3A194 Offset: 0xF3A194 VA: 0xF3A194
	|-Dictionary.Enumerator<Int32Enum, Int32Enum>.Dispose
	|
	|-RVA: 0xF3A260 Offset: 0xF3A260 VA: 0xF3A260
	|-Dictionary.Enumerator<Int32Enum, float>.Dispose
	|-Dictionary.Enumerator<cSoccerEngine.backgroundFlourishTypes, float>.Dispose
	|-Dictionary.Enumerator<cSoccerEngine.celebTypes, float>.Dispose
	|-Dictionary.Enumerator<cSoccerEngine.flourishTypes, float>.Dispose
	|
	|-RVA: 0xF3A2C8 Offset: 0xF3A2C8 VA: 0xF3A2C8
	|-Dictionary.Enumerator<long, object>.Dispose
	|
	|-RVA: 0xF3A330 Offset: 0xF3A330 VA: 0xF3A330
	|-Dictionary.Enumerator<IntPtr, object>.Dispose
	|
	|-RVA: 0xF3A39C Offset: 0xF3A39C VA: 0xF3A39C
	|-Dictionary.Enumerator<object, ES2Header>.Dispose
	|
	|-RVA: 0xF3A414 Offset: 0xF3A414 VA: 0xF3A414
	|-Dictionary.Enumerator<object, ES2Tag>.Dispose
	|-Dictionary.Enumerator<string, ES2Tag>.Dispose
	|
	|-RVA: 0xF3A488 Offset: 0xF3A488 VA: 0xF3A488
	|-Dictionary.Enumerator<object, XPathNodeRef>.Dispose
	|
	|-RVA: 0xF3A500 Offset: 0xF3A500 VA: 0xF3A500
	|-Dictionary.Enumerator<object, SQLiteConnection.IndexInfo>.Dispose
	|
	|-RVA: 0xF3A568 Offset: 0xF3A568 VA: 0xF3A568
	|-Dictionary.Enumerator<object, bool>.Dispose
	|
	|-RVA: 0xF3A5D0 Offset: 0xF3A5D0 VA: 0xF3A5D0
	|-Dictionary.Enumerator<object, byte>.Dispose
	|
	|-RVA: 0xF3A644 Offset: 0xF3A644 VA: 0xF3A644
	|-Dictionary.Enumerator<object, Decimal>.Dispose
	|
	|-RVA: 0xF3A6AC Offset: 0xF3A6AC VA: 0xF3A6AC
	|-Dictionary.Enumerator<object, double>.Dispose
	|
	|-RVA: 0xF3A714 Offset: 0xF3A714 VA: 0xF3A714
	|-Dictionary.Enumerator<object, short>.Dispose
	|
	|-RVA: 0xF3A77C Offset: 0xF3A77C VA: 0xF3A77C
	|-Dictionary.Enumerator<object, int>.Dispose
	|
	|-RVA: 0xF3A8C0 Offset: 0xF3A8C0 VA: 0xF3A8C0
	|-Dictionary.Enumerator<object, ResourceLocator>.Dispose
	|
	|-RVA: 0xF3A928 Offset: 0xF3A928 VA: 0xF3A928
	|-Dictionary.Enumerator<object, float>.Dispose
	|
	|-RVA: 0xF3A990 Offset: 0xF3A990 VA: 0xF3A990
	|-Dictionary.Enumerator<object, uint>.Dispose
	|
	|-RVA: 0xF3A9F8 Offset: 0xF3A9F8 VA: 0xF3A9F8
	|-Dictionary.Enumerator<object, UInt32Enum>.Dispose
	|
	|-RVA: 0xF3AA6C Offset: 0xF3AA6C VA: 0xF3AA6C
	|-Dictionary.Enumerator<object, Playable>.Dispose
	|
	|-RVA: 0xF3AAE0 Offset: 0xF3AAE0 VA: 0xF3AAE0
	|-Dictionary.Enumerator<HandleRef, object>.Dispose
	|
	|-RVA: 0xF3AB44 Offset: 0xF3AB44 VA: 0xF3AB44
	|-Dictionary.Enumerator<float, int>.Dispose
	|
	|-RVA: 0xF3ABA8 Offset: 0xF3ABA8 VA: 0xF3ABA8
	|-Dictionary.Enumerator<uint, int>.Dispose
	|
	|-RVA: 0xF3AC10 Offset: 0xF3AC10 VA: 0xF3AC10
	|-Dictionary.Enumerator<uint, object>.Dispose
	|
	|-RVA: 0xF3AC84 Offset: 0xF3AC84 VA: 0xF3AC84
	|-Dictionary.Enumerator<ValueTuple<object, int>, object>.Dispose
	|
	|-RVA: 0xF3ACEC Offset: 0xF3ACEC VA: 0xF3ACEC
	|-Dictionary.Enumerator<TerrainUtility.TerrainMap.TileCoord, object>.Dispose
	|-Dictionary.Enumerator<TerrainUtility.TerrainMap.TileCoord, Terrain>.Dispose
	|
	|-RVA: 0xF32BDC Offset: 0xF32BDC VA: 0xF32BDC
	|-Dictionary.Enumerator<Vector2Int, HalfEdgeMesh.HalfEdge>.Dispose
	|
	|-RVA: 0xF32C48 Offset: 0xF32C48 VA: 0xF32C48
	|-Dictionary.Enumerator<Vector3, HalfEdgeMesh.Vertex>.Dispose
	|
	|-RVA: 0xF32CBC Offset: 0xF32CBC VA: 0xF32CBC
	|-Dictionary.Enumerator<Vector3, Vector3>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF40E50 Offset: 0xF40E50 VA: 0xF40E50
	|-Dictionary.Enumerator<ChartSparseDataSource.KeyElement, double>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF40EB8 Offset: 0xF40EB8 VA: 0xF40EB8
	|-Dictionary.Enumerator<ChartItemIndex, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF40F30 Offset: 0xF40F30 VA: 0xF40F30
	|-Dictionary.Enumerator<DoubleVector3, KeyValuePair<object, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF40F98 Offset: 0xF40F98 VA: 0xF40F98
	|-Dictionary.Enumerator<CompStatsInfo, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF41004 Offset: 0xF41004 VA: 0xF41004
	|-Dictionary.Enumerator<XPathNodeRef, XPathNodeRef>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF41078 Offset: 0xF41078 VA: 0xF41078
	|-Dictionary.Enumerator<BSYMMGR.TypeArrayKey, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF410EC Offset: 0xF410EC VA: 0xF410EC
	|-Dictionary.Enumerator<KeyPair<object, object>, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF41160 Offset: 0xF41160 VA: 0xF41160
	|-Dictionary.Enumerator<byte, CupWeekNumInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF411C4 Offset: 0xF411C4 VA: 0xF411C4
	|-Dictionary.Enumerator<byte, bool>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF41228 Offset: 0xF41228 VA: 0xF41228
	|-Dictionary.Enumerator<byte, byte>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4128C Offset: 0xF4128C VA: 0xF4128C
	|-Dictionary.Enumerator<byte, int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF412F4 Offset: 0xF412F4 VA: 0xF412F4
	|-Dictionary.Enumerator<byte, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF41358 Offset: 0xF41358 VA: 0xF41358
	|-Dictionary.Enumerator<byte, float>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF413CC Offset: 0xF413CC VA: 0xF413CC
	|-Dictionary.Enumerator<KeyValuePair<object, object>, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF41434 Offset: 0xF41434 VA: 0xF41434
	|-Dictionary.Enumerator<DateTime, int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4149C Offset: 0xF4149C VA: 0xF4149C
	|-Dictionary.Enumerator<double, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF41510 Offset: 0xF41510 VA: 0xF41510
	|-Dictionary.Enumerator<Guid, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF41570 Offset: 0xF41570 VA: 0xF41570
	|-Dictionary.Enumerator<short, byte>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF415D8 Offset: 0xF415D8 VA: 0xF415D8
	|-Dictionary.Enumerator<short, DateTime>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF41640 Offset: 0xF41640 VA: 0xF41640
	|-Dictionary.Enumerator<short, double>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF416A0 Offset: 0xF416A0 VA: 0xF416A0
	|-Dictionary.Enumerator<short, short>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF41708 Offset: 0xF41708 VA: 0xF41708
	|-Dictionary.Enumerator<short, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4176C Offset: 0xF4176C VA: 0xF4176C
	|-Dictionary.Enumerator<short, float>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF417D0 Offset: 0xF417D0 VA: 0xF417D0
	|-Dictionary.Enumerator<int, bool>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF41834 Offset: 0xF41834 VA: 0xF41834
	|-Dictionary.Enumerator<int, byte>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF41898 Offset: 0xF41898 VA: 0xF41898
	|-Dictionary.Enumerator<int, char>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4190C Offset: 0xF4190C VA: 0xF4190C
	|-Dictionary.Enumerator<int, KeyValuePair<object, float>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF41974 Offset: 0xF41974 VA: 0xF41974
	|-Dictionary.Enumerator<int, DateTime>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF39CD4 Offset: 0xF39CD4 VA: 0xF39CD4
	|-Dictionary.Enumerator<int, double>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF39D38 Offset: 0xF39D38 VA: 0xF39D38
	|-Dictionary.Enumerator<int, short>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF39D9C Offset: 0xF39D9C VA: 0xF39D9C
	|-Dictionary.Enumerator<int, int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF39E00 Offset: 0xF39E00 VA: 0xF39E00
	|-Dictionary.Enumerator<int, Int32Enum>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF39E68 Offset: 0xF39E68 VA: 0xF39E68
	|-Dictionary.Enumerator<int, long>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF39ED0 Offset: 0xF39ED0 VA: 0xF39ED0
	|-Dictionary.Enumerator<int, IntPtr>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF39F38 Offset: 0xF39F38 VA: 0xF39F38
	|-Dictionary.Enumerator<int, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF39F9C Offset: 0xF39F9C VA: 0xF39F9C
	|-Dictionary.Enumerator<int, float>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3A004 Offset: 0xF3A004 VA: 0xF3A004
	|-Dictionary.Enumerator<int, Vector3>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3A068 Offset: 0xF3A068 VA: 0xF3A068
	|-Dictionary.Enumerator<Int32Enum, bool>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3A0D0 Offset: 0xF3A0D0 VA: 0xF3A0D0
	|-Dictionary.Enumerator<Int32Enum, double>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3A134 Offset: 0xF3A134 VA: 0xF3A134
	|-Dictionary.Enumerator<Int32Enum, int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3A198 Offset: 0xF3A198 VA: 0xF3A198
	|-Dictionary.Enumerator<Int32Enum, Int32Enum>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3A200 Offset: 0xF3A200 VA: 0xF3A200
	|-Dictionary.Enumerator<Int32Enum, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3A264 Offset: 0xF3A264 VA: 0xF3A264
	|-Dictionary.Enumerator<Int32Enum, float>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3A2CC Offset: 0xF3A2CC VA: 0xF3A2CC
	|-Dictionary.Enumerator<long, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3A334 Offset: 0xF3A334 VA: 0xF3A334
	|-Dictionary.Enumerator<IntPtr, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3A3A0 Offset: 0xF3A3A0 VA: 0xF3A3A0
	|-Dictionary.Enumerator<object, ES2Header>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3A418 Offset: 0xF3A418 VA: 0xF3A418
	|-Dictionary.Enumerator<object, ES2Tag>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3A48C Offset: 0xF3A48C VA: 0xF3A48C
	|-Dictionary.Enumerator<object, XPathNodeRef>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3A504 Offset: 0xF3A504 VA: 0xF3A504
	|-Dictionary.Enumerator<object, SQLiteConnection.IndexInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3A56C Offset: 0xF3A56C VA: 0xF3A56C
	|-Dictionary.Enumerator<object, bool>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3A5D4 Offset: 0xF3A5D4 VA: 0xF3A5D4
	|-Dictionary.Enumerator<object, byte>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3A648 Offset: 0xF3A648 VA: 0xF3A648
	|-Dictionary.Enumerator<object, Decimal>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3A6B0 Offset: 0xF3A6B0 VA: 0xF3A6B0
	|-Dictionary.Enumerator<object, double>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3A718 Offset: 0xF3A718 VA: 0xF3A718
	|-Dictionary.Enumerator<object, short>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3A780 Offset: 0xF3A780 VA: 0xF3A780
	|-Dictionary.Enumerator<object, int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3A7E8 Offset: 0xF3A7E8 VA: 0xF3A7E8
	|-Dictionary.Enumerator<object, Int32Enum>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3A850 Offset: 0xF3A850 VA: 0xF3A850
	|-Dictionary.Enumerator<object, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3A8C4 Offset: 0xF3A8C4 VA: 0xF3A8C4
	|-Dictionary.Enumerator<object, ResourceLocator>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3A92C Offset: 0xF3A92C VA: 0xF3A92C
	|-Dictionary.Enumerator<object, float>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3A994 Offset: 0xF3A994 VA: 0xF3A994
	|-Dictionary.Enumerator<object, uint>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3A9FC Offset: 0xF3A9FC VA: 0xF3A9FC
	|-Dictionary.Enumerator<object, UInt32Enum>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3AA70 Offset: 0xF3AA70 VA: 0xF3AA70
	|-Dictionary.Enumerator<object, Playable>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3AAE4 Offset: 0xF3AAE4 VA: 0xF3AAE4
	|-Dictionary.Enumerator<HandleRef, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3AB48 Offset: 0xF3AB48 VA: 0xF3AB48
	|-Dictionary.Enumerator<float, int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3ABAC Offset: 0xF3ABAC VA: 0xF3ABAC
	|-Dictionary.Enumerator<uint, int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3AC14 Offset: 0xF3AC14 VA: 0xF3AC14
	|-Dictionary.Enumerator<uint, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3AC88 Offset: 0xF3AC88 VA: 0xF3AC88
	|-Dictionary.Enumerator<ValueTuple<object, int>, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3ACF0 Offset: 0xF3ACF0 VA: 0xF3ACF0
	|-Dictionary.Enumerator<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF32BE0 Offset: 0xF32BE0 VA: 0xF32BE0
	|-Dictionary.Enumerator<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF32C4C Offset: 0xF32C4C VA: 0xF32C4C
	|-Dictionary.Enumerator<Vector3, HalfEdgeMesh.Vertex>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF32CC0 Offset: 0xF32CC0 VA: 0xF32CC0
	|-Dictionary.Enumerator<Vector3, Vector3>.System.Collections.IEnumerator.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF40E58 Offset: 0xF40E58 VA: 0xF40E58
	|-Dictionary.Enumerator<ChartSparseDataSource.KeyElement, double>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF40EC0 Offset: 0xF40EC0 VA: 0xF40EC0
	|-Dictionary.Enumerator<ChartItemIndex, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF40F38 Offset: 0xF40F38 VA: 0xF40F38
	|-Dictionary.Enumerator<DoubleVector3, KeyValuePair<object, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF40FA0 Offset: 0xF40FA0 VA: 0xF40FA0
	|-Dictionary.Enumerator<CompStatsInfo, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF4100C Offset: 0xF4100C VA: 0xF4100C
	|-Dictionary.Enumerator<XPathNodeRef, XPathNodeRef>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF41080 Offset: 0xF41080 VA: 0xF41080
	|-Dictionary.Enumerator<BSYMMGR.TypeArrayKey, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF410F4 Offset: 0xF410F4 VA: 0xF410F4
	|-Dictionary.Enumerator<KeyPair<object, object>, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF41168 Offset: 0xF41168 VA: 0xF41168
	|-Dictionary.Enumerator<byte, CupWeekNumInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF411CC Offset: 0xF411CC VA: 0xF411CC
	|-Dictionary.Enumerator<byte, bool>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF41230 Offset: 0xF41230 VA: 0xF41230
	|-Dictionary.Enumerator<byte, byte>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF41294 Offset: 0xF41294 VA: 0xF41294
	|-Dictionary.Enumerator<byte, int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF412FC Offset: 0xF412FC VA: 0xF412FC
	|-Dictionary.Enumerator<byte, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF41360 Offset: 0xF41360 VA: 0xF41360
	|-Dictionary.Enumerator<byte, float>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF413D4 Offset: 0xF413D4 VA: 0xF413D4
	|-Dictionary.Enumerator<KeyValuePair<object, object>, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF4143C Offset: 0xF4143C VA: 0xF4143C
	|-Dictionary.Enumerator<DateTime, int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF414A4 Offset: 0xF414A4 VA: 0xF414A4
	|-Dictionary.Enumerator<double, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF41518 Offset: 0xF41518 VA: 0xF41518
	|-Dictionary.Enumerator<Guid, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF41578 Offset: 0xF41578 VA: 0xF41578
	|-Dictionary.Enumerator<short, byte>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF415E0 Offset: 0xF415E0 VA: 0xF415E0
	|-Dictionary.Enumerator<short, DateTime>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF41648 Offset: 0xF41648 VA: 0xF41648
	|-Dictionary.Enumerator<short, double>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF416A8 Offset: 0xF416A8 VA: 0xF416A8
	|-Dictionary.Enumerator<short, short>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF41710 Offset: 0xF41710 VA: 0xF41710
	|-Dictionary.Enumerator<short, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF41774 Offset: 0xF41774 VA: 0xF41774
	|-Dictionary.Enumerator<short, float>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF417D8 Offset: 0xF417D8 VA: 0xF417D8
	|-Dictionary.Enumerator<int, bool>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF4183C Offset: 0xF4183C VA: 0xF4183C
	|-Dictionary.Enumerator<int, byte>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF418A0 Offset: 0xF418A0 VA: 0xF418A0
	|-Dictionary.Enumerator<int, char>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF41914 Offset: 0xF41914 VA: 0xF41914
	|-Dictionary.Enumerator<int, KeyValuePair<object, float>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF4197C Offset: 0xF4197C VA: 0xF4197C
	|-Dictionary.Enumerator<int, DateTime>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF39CDC Offset: 0xF39CDC VA: 0xF39CDC
	|-Dictionary.Enumerator<int, double>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF39D40 Offset: 0xF39D40 VA: 0xF39D40
	|-Dictionary.Enumerator<int, short>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF39DA4 Offset: 0xF39DA4 VA: 0xF39DA4
	|-Dictionary.Enumerator<int, int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF39E08 Offset: 0xF39E08 VA: 0xF39E08
	|-Dictionary.Enumerator<int, Int32Enum>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF39E70 Offset: 0xF39E70 VA: 0xF39E70
	|-Dictionary.Enumerator<int, long>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF39ED8 Offset: 0xF39ED8 VA: 0xF39ED8
	|-Dictionary.Enumerator<int, IntPtr>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF39F40 Offset: 0xF39F40 VA: 0xF39F40
	|-Dictionary.Enumerator<int, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF39FA4 Offset: 0xF39FA4 VA: 0xF39FA4
	|-Dictionary.Enumerator<int, float>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3A00C Offset: 0xF3A00C VA: 0xF3A00C
	|-Dictionary.Enumerator<int, Vector3>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3A070 Offset: 0xF3A070 VA: 0xF3A070
	|-Dictionary.Enumerator<Int32Enum, bool>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3A0D8 Offset: 0xF3A0D8 VA: 0xF3A0D8
	|-Dictionary.Enumerator<Int32Enum, double>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3A13C Offset: 0xF3A13C VA: 0xF3A13C
	|-Dictionary.Enumerator<Int32Enum, int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3A1A0 Offset: 0xF3A1A0 VA: 0xF3A1A0
	|-Dictionary.Enumerator<Int32Enum, Int32Enum>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3A208 Offset: 0xF3A208 VA: 0xF3A208
	|-Dictionary.Enumerator<Int32Enum, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3A26C Offset: 0xF3A26C VA: 0xF3A26C
	|-Dictionary.Enumerator<Int32Enum, float>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3A2D4 Offset: 0xF3A2D4 VA: 0xF3A2D4
	|-Dictionary.Enumerator<long, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3A33C Offset: 0xF3A33C VA: 0xF3A33C
	|-Dictionary.Enumerator<IntPtr, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3A3A8 Offset: 0xF3A3A8 VA: 0xF3A3A8
	|-Dictionary.Enumerator<object, ES2Header>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3A420 Offset: 0xF3A420 VA: 0xF3A420
	|-Dictionary.Enumerator<object, ES2Tag>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3A494 Offset: 0xF3A494 VA: 0xF3A494
	|-Dictionary.Enumerator<object, XPathNodeRef>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3A50C Offset: 0xF3A50C VA: 0xF3A50C
	|-Dictionary.Enumerator<object, SQLiteConnection.IndexInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3A574 Offset: 0xF3A574 VA: 0xF3A574
	|-Dictionary.Enumerator<object, bool>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3A5DC Offset: 0xF3A5DC VA: 0xF3A5DC
	|-Dictionary.Enumerator<object, byte>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3A650 Offset: 0xF3A650 VA: 0xF3A650
	|-Dictionary.Enumerator<object, Decimal>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3A6B8 Offset: 0xF3A6B8 VA: 0xF3A6B8
	|-Dictionary.Enumerator<object, double>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3A720 Offset: 0xF3A720 VA: 0xF3A720
	|-Dictionary.Enumerator<object, short>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3A788 Offset: 0xF3A788 VA: 0xF3A788
	|-Dictionary.Enumerator<object, int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3A7F0 Offset: 0xF3A7F0 VA: 0xF3A7F0
	|-Dictionary.Enumerator<object, Int32Enum>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3A858 Offset: 0xF3A858 VA: 0xF3A858
	|-Dictionary.Enumerator<object, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3A8CC Offset: 0xF3A8CC VA: 0xF3A8CC
	|-Dictionary.Enumerator<object, ResourceLocator>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3A934 Offset: 0xF3A934 VA: 0xF3A934
	|-Dictionary.Enumerator<object, float>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3A99C Offset: 0xF3A99C VA: 0xF3A99C
	|-Dictionary.Enumerator<object, uint>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3AA04 Offset: 0xF3AA04 VA: 0xF3AA04
	|-Dictionary.Enumerator<object, UInt32Enum>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3AA78 Offset: 0xF3AA78 VA: 0xF3AA78
	|-Dictionary.Enumerator<object, Playable>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3AAEC Offset: 0xF3AAEC VA: 0xF3AAEC
	|-Dictionary.Enumerator<HandleRef, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3AB50 Offset: 0xF3AB50 VA: 0xF3AB50
	|-Dictionary.Enumerator<float, int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3ABB4 Offset: 0xF3ABB4 VA: 0xF3ABB4
	|-Dictionary.Enumerator<uint, int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3AC1C Offset: 0xF3AC1C VA: 0xF3AC1C
	|-Dictionary.Enumerator<uint, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3AC90 Offset: 0xF3AC90 VA: 0xF3AC90
	|-Dictionary.Enumerator<ValueTuple<object, int>, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3ACF8 Offset: 0xF3ACF8 VA: 0xF3ACF8
	|-Dictionary.Enumerator<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF32BE8 Offset: 0xF32BE8 VA: 0xF32BE8
	|-Dictionary.Enumerator<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF32C54 Offset: 0xF32C54 VA: 0xF32C54
	|-Dictionary.Enumerator<Vector3, HalfEdgeMesh.Vertex>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF32CC8 Offset: 0xF32CC8 VA: 0xF32CC8
	|-Dictionary.Enumerator<Vector3, Vector3>.System.Collections.IEnumerator.Reset
	*/

	// RVA: -1 Offset: -1 Slot: 11
	private DictionaryEntry System.Collections.IDictionaryEnumerator.get_Entry() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF40E60 Offset: 0xF40E60 VA: 0xF40E60
	|-Dictionary.Enumerator<ChartSparseDataSource.KeyElement, double>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF40EC8 Offset: 0xF40EC8 VA: 0xF40EC8
	|-Dictionary.Enumerator<ChartItemIndex, object>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF40F40 Offset: 0xF40F40 VA: 0xF40F40
	|-Dictionary.Enumerator<DoubleVector3, KeyValuePair<object, object>>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF40FA8 Offset: 0xF40FA8 VA: 0xF40FA8
	|-Dictionary.Enumerator<CompStatsInfo, object>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF41014 Offset: 0xF41014 VA: 0xF41014
	|-Dictionary.Enumerator<XPathNodeRef, XPathNodeRef>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF41088 Offset: 0xF41088 VA: 0xF41088
	|-Dictionary.Enumerator<BSYMMGR.TypeArrayKey, object>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF410FC Offset: 0xF410FC VA: 0xF410FC
	|-Dictionary.Enumerator<KeyPair<object, object>, object>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF41170 Offset: 0xF41170 VA: 0xF41170
	|-Dictionary.Enumerator<byte, CupWeekNumInfo>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF411D4 Offset: 0xF411D4 VA: 0xF411D4
	|-Dictionary.Enumerator<byte, bool>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF41238 Offset: 0xF41238 VA: 0xF41238
	|-Dictionary.Enumerator<byte, byte>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF4129C Offset: 0xF4129C VA: 0xF4129C
	|-Dictionary.Enumerator<byte, int>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF41304 Offset: 0xF41304 VA: 0xF41304
	|-Dictionary.Enumerator<byte, object>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF41368 Offset: 0xF41368 VA: 0xF41368
	|-Dictionary.Enumerator<byte, float>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF413DC Offset: 0xF413DC VA: 0xF413DC
	|-Dictionary.Enumerator<KeyValuePair<object, object>, object>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF41444 Offset: 0xF41444 VA: 0xF41444
	|-Dictionary.Enumerator<DateTime, int>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF414AC Offset: 0xF414AC VA: 0xF414AC
	|-Dictionary.Enumerator<double, object>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF41520 Offset: 0xF41520 VA: 0xF41520
	|-Dictionary.Enumerator<Guid, object>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF41580 Offset: 0xF41580 VA: 0xF41580
	|-Dictionary.Enumerator<short, byte>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF415E8 Offset: 0xF415E8 VA: 0xF415E8
	|-Dictionary.Enumerator<short, DateTime>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF41650 Offset: 0xF41650 VA: 0xF41650
	|-Dictionary.Enumerator<short, double>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF416B0 Offset: 0xF416B0 VA: 0xF416B0
	|-Dictionary.Enumerator<short, short>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF41718 Offset: 0xF41718 VA: 0xF41718
	|-Dictionary.Enumerator<short, object>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF4177C Offset: 0xF4177C VA: 0xF4177C
	|-Dictionary.Enumerator<short, float>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF417E0 Offset: 0xF417E0 VA: 0xF417E0
	|-Dictionary.Enumerator<int, bool>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF41844 Offset: 0xF41844 VA: 0xF41844
	|-Dictionary.Enumerator<int, byte>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF418A8 Offset: 0xF418A8 VA: 0xF418A8
	|-Dictionary.Enumerator<int, char>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF4191C Offset: 0xF4191C VA: 0xF4191C
	|-Dictionary.Enumerator<int, KeyValuePair<object, float>>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF41984 Offset: 0xF41984 VA: 0xF41984
	|-Dictionary.Enumerator<int, DateTime>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF39CE4 Offset: 0xF39CE4 VA: 0xF39CE4
	|-Dictionary.Enumerator<int, double>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF39D48 Offset: 0xF39D48 VA: 0xF39D48
	|-Dictionary.Enumerator<int, short>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF39DAC Offset: 0xF39DAC VA: 0xF39DAC
	|-Dictionary.Enumerator<int, int>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF39E10 Offset: 0xF39E10 VA: 0xF39E10
	|-Dictionary.Enumerator<int, Int32Enum>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF39E78 Offset: 0xF39E78 VA: 0xF39E78
	|-Dictionary.Enumerator<int, long>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF39EE0 Offset: 0xF39EE0 VA: 0xF39EE0
	|-Dictionary.Enumerator<int, IntPtr>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF39F48 Offset: 0xF39F48 VA: 0xF39F48
	|-Dictionary.Enumerator<int, object>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF39FAC Offset: 0xF39FAC VA: 0xF39FAC
	|-Dictionary.Enumerator<int, float>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF3A014 Offset: 0xF3A014 VA: 0xF3A014
	|-Dictionary.Enumerator<int, Vector3>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF3A078 Offset: 0xF3A078 VA: 0xF3A078
	|-Dictionary.Enumerator<Int32Enum, bool>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF3A0E0 Offset: 0xF3A0E0 VA: 0xF3A0E0
	|-Dictionary.Enumerator<Int32Enum, double>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF3A144 Offset: 0xF3A144 VA: 0xF3A144
	|-Dictionary.Enumerator<Int32Enum, int>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF3A1A8 Offset: 0xF3A1A8 VA: 0xF3A1A8
	|-Dictionary.Enumerator<Int32Enum, Int32Enum>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF3A210 Offset: 0xF3A210 VA: 0xF3A210
	|-Dictionary.Enumerator<Int32Enum, object>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF3A274 Offset: 0xF3A274 VA: 0xF3A274
	|-Dictionary.Enumerator<Int32Enum, float>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF3A2DC Offset: 0xF3A2DC VA: 0xF3A2DC
	|-Dictionary.Enumerator<long, object>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF3A344 Offset: 0xF3A344 VA: 0xF3A344
	|-Dictionary.Enumerator<IntPtr, object>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF3A3B0 Offset: 0xF3A3B0 VA: 0xF3A3B0
	|-Dictionary.Enumerator<object, ES2Header>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF3A428 Offset: 0xF3A428 VA: 0xF3A428
	|-Dictionary.Enumerator<object, ES2Tag>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF3A49C Offset: 0xF3A49C VA: 0xF3A49C
	|-Dictionary.Enumerator<object, XPathNodeRef>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF3A514 Offset: 0xF3A514 VA: 0xF3A514
	|-Dictionary.Enumerator<object, SQLiteConnection.IndexInfo>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF3A57C Offset: 0xF3A57C VA: 0xF3A57C
	|-Dictionary.Enumerator<object, bool>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF3A5E4 Offset: 0xF3A5E4 VA: 0xF3A5E4
	|-Dictionary.Enumerator<object, byte>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF3A658 Offset: 0xF3A658 VA: 0xF3A658
	|-Dictionary.Enumerator<object, Decimal>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF3A6C0 Offset: 0xF3A6C0 VA: 0xF3A6C0
	|-Dictionary.Enumerator<object, double>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF3A728 Offset: 0xF3A728 VA: 0xF3A728
	|-Dictionary.Enumerator<object, short>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF3A790 Offset: 0xF3A790 VA: 0xF3A790
	|-Dictionary.Enumerator<object, int>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF3A7F8 Offset: 0xF3A7F8 VA: 0xF3A7F8
	|-Dictionary.Enumerator<object, Int32Enum>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF3A860 Offset: 0xF3A860 VA: 0xF3A860
	|-Dictionary.Enumerator<object, object>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF3A8D4 Offset: 0xF3A8D4 VA: 0xF3A8D4
	|-Dictionary.Enumerator<object, ResourceLocator>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF3A93C Offset: 0xF3A93C VA: 0xF3A93C
	|-Dictionary.Enumerator<object, float>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF3A9A4 Offset: 0xF3A9A4 VA: 0xF3A9A4
	|-Dictionary.Enumerator<object, uint>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF3AA0C Offset: 0xF3AA0C VA: 0xF3AA0C
	|-Dictionary.Enumerator<object, UInt32Enum>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF3AA80 Offset: 0xF3AA80 VA: 0xF3AA80
	|-Dictionary.Enumerator<object, Playable>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF3AAF4 Offset: 0xF3AAF4 VA: 0xF3AAF4
	|-Dictionary.Enumerator<HandleRef, object>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF3AB58 Offset: 0xF3AB58 VA: 0xF3AB58
	|-Dictionary.Enumerator<float, int>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF3ABBC Offset: 0xF3ABBC VA: 0xF3ABBC
	|-Dictionary.Enumerator<uint, int>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF3AC24 Offset: 0xF3AC24 VA: 0xF3AC24
	|-Dictionary.Enumerator<uint, object>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF3AC98 Offset: 0xF3AC98 VA: 0xF3AC98
	|-Dictionary.Enumerator<ValueTuple<object, int>, object>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF3AD00 Offset: 0xF3AD00 VA: 0xF3AD00
	|-Dictionary.Enumerator<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF32BF0 Offset: 0xF32BF0 VA: 0xF32BF0
	|-Dictionary.Enumerator<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF32C5C Offset: 0xF32C5C VA: 0xF32C5C
	|-Dictionary.Enumerator<Vector3, HalfEdgeMesh.Vertex>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0xF32CD0 Offset: 0xF32CD0 VA: 0xF32CD0
	|-Dictionary.Enumerator<Vector3, Vector3>.System.Collections.IDictionaryEnumerator.get_Entry
	*/

	// RVA: -1 Offset: -1 Slot: 9
	private object System.Collections.IDictionaryEnumerator.get_Key() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF40E68 Offset: 0xF40E68 VA: 0xF40E68
	|-Dictionary.Enumerator<ChartSparseDataSource.KeyElement, double>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF40ED0 Offset: 0xF40ED0 VA: 0xF40ED0
	|-Dictionary.Enumerator<ChartItemIndex, object>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF40F48 Offset: 0xF40F48 VA: 0xF40F48
	|-Dictionary.Enumerator<DoubleVector3, KeyValuePair<object, object>>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF40FB0 Offset: 0xF40FB0 VA: 0xF40FB0
	|-Dictionary.Enumerator<CompStatsInfo, object>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF4101C Offset: 0xF4101C VA: 0xF4101C
	|-Dictionary.Enumerator<XPathNodeRef, XPathNodeRef>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF41090 Offset: 0xF41090 VA: 0xF41090
	|-Dictionary.Enumerator<BSYMMGR.TypeArrayKey, object>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF41104 Offset: 0xF41104 VA: 0xF41104
	|-Dictionary.Enumerator<KeyPair<object, object>, object>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF41178 Offset: 0xF41178 VA: 0xF41178
	|-Dictionary.Enumerator<byte, CupWeekNumInfo>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF411DC Offset: 0xF411DC VA: 0xF411DC
	|-Dictionary.Enumerator<byte, bool>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF41240 Offset: 0xF41240 VA: 0xF41240
	|-Dictionary.Enumerator<byte, byte>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF412A4 Offset: 0xF412A4 VA: 0xF412A4
	|-Dictionary.Enumerator<byte, int>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF4130C Offset: 0xF4130C VA: 0xF4130C
	|-Dictionary.Enumerator<byte, object>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF41370 Offset: 0xF41370 VA: 0xF41370
	|-Dictionary.Enumerator<byte, float>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF413E4 Offset: 0xF413E4 VA: 0xF413E4
	|-Dictionary.Enumerator<KeyValuePair<object, object>, object>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF4144C Offset: 0xF4144C VA: 0xF4144C
	|-Dictionary.Enumerator<DateTime, int>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF414B4 Offset: 0xF414B4 VA: 0xF414B4
	|-Dictionary.Enumerator<double, object>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF41528 Offset: 0xF41528 VA: 0xF41528
	|-Dictionary.Enumerator<Guid, object>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF41588 Offset: 0xF41588 VA: 0xF41588
	|-Dictionary.Enumerator<short, byte>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF415F0 Offset: 0xF415F0 VA: 0xF415F0
	|-Dictionary.Enumerator<short, DateTime>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF41658 Offset: 0xF41658 VA: 0xF41658
	|-Dictionary.Enumerator<short, double>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF416B8 Offset: 0xF416B8 VA: 0xF416B8
	|-Dictionary.Enumerator<short, short>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF41720 Offset: 0xF41720 VA: 0xF41720
	|-Dictionary.Enumerator<short, object>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF41784 Offset: 0xF41784 VA: 0xF41784
	|-Dictionary.Enumerator<short, float>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF417E8 Offset: 0xF417E8 VA: 0xF417E8
	|-Dictionary.Enumerator<int, bool>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF4184C Offset: 0xF4184C VA: 0xF4184C
	|-Dictionary.Enumerator<int, byte>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF418B0 Offset: 0xF418B0 VA: 0xF418B0
	|-Dictionary.Enumerator<int, char>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF41924 Offset: 0xF41924 VA: 0xF41924
	|-Dictionary.Enumerator<int, KeyValuePair<object, float>>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF4198C Offset: 0xF4198C VA: 0xF4198C
	|-Dictionary.Enumerator<int, DateTime>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF39CEC Offset: 0xF39CEC VA: 0xF39CEC
	|-Dictionary.Enumerator<int, double>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF39D50 Offset: 0xF39D50 VA: 0xF39D50
	|-Dictionary.Enumerator<int, short>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF39DB4 Offset: 0xF39DB4 VA: 0xF39DB4
	|-Dictionary.Enumerator<int, int>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF39E18 Offset: 0xF39E18 VA: 0xF39E18
	|-Dictionary.Enumerator<int, Int32Enum>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF39E80 Offset: 0xF39E80 VA: 0xF39E80
	|-Dictionary.Enumerator<int, long>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF39EE8 Offset: 0xF39EE8 VA: 0xF39EE8
	|-Dictionary.Enumerator<int, IntPtr>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF39F50 Offset: 0xF39F50 VA: 0xF39F50
	|-Dictionary.Enumerator<int, object>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF39FB4 Offset: 0xF39FB4 VA: 0xF39FB4
	|-Dictionary.Enumerator<int, float>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF3A01C Offset: 0xF3A01C VA: 0xF3A01C
	|-Dictionary.Enumerator<int, Vector3>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF3A080 Offset: 0xF3A080 VA: 0xF3A080
	|-Dictionary.Enumerator<Int32Enum, bool>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF3A0E8 Offset: 0xF3A0E8 VA: 0xF3A0E8
	|-Dictionary.Enumerator<Int32Enum, double>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF3A14C Offset: 0xF3A14C VA: 0xF3A14C
	|-Dictionary.Enumerator<Int32Enum, int>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF3A1B0 Offset: 0xF3A1B0 VA: 0xF3A1B0
	|-Dictionary.Enumerator<Int32Enum, Int32Enum>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF3A218 Offset: 0xF3A218 VA: 0xF3A218
	|-Dictionary.Enumerator<Int32Enum, object>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF3A27C Offset: 0xF3A27C VA: 0xF3A27C
	|-Dictionary.Enumerator<Int32Enum, float>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF3A2E4 Offset: 0xF3A2E4 VA: 0xF3A2E4
	|-Dictionary.Enumerator<long, object>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF3A34C Offset: 0xF3A34C VA: 0xF3A34C
	|-Dictionary.Enumerator<IntPtr, object>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF3A3B8 Offset: 0xF3A3B8 VA: 0xF3A3B8
	|-Dictionary.Enumerator<object, ES2Header>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF3A430 Offset: 0xF3A430 VA: 0xF3A430
	|-Dictionary.Enumerator<object, ES2Tag>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF3A4A4 Offset: 0xF3A4A4 VA: 0xF3A4A4
	|-Dictionary.Enumerator<object, XPathNodeRef>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF3A51C Offset: 0xF3A51C VA: 0xF3A51C
	|-Dictionary.Enumerator<object, SQLiteConnection.IndexInfo>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF3A584 Offset: 0xF3A584 VA: 0xF3A584
	|-Dictionary.Enumerator<object, bool>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF3A5EC Offset: 0xF3A5EC VA: 0xF3A5EC
	|-Dictionary.Enumerator<object, byte>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF3A660 Offset: 0xF3A660 VA: 0xF3A660
	|-Dictionary.Enumerator<object, Decimal>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF3A6C8 Offset: 0xF3A6C8 VA: 0xF3A6C8
	|-Dictionary.Enumerator<object, double>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF3A730 Offset: 0xF3A730 VA: 0xF3A730
	|-Dictionary.Enumerator<object, short>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF3A798 Offset: 0xF3A798 VA: 0xF3A798
	|-Dictionary.Enumerator<object, int>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF3A800 Offset: 0xF3A800 VA: 0xF3A800
	|-Dictionary.Enumerator<object, Int32Enum>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF3A868 Offset: 0xF3A868 VA: 0xF3A868
	|-Dictionary.Enumerator<object, object>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF3A8DC Offset: 0xF3A8DC VA: 0xF3A8DC
	|-Dictionary.Enumerator<object, ResourceLocator>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF3A944 Offset: 0xF3A944 VA: 0xF3A944
	|-Dictionary.Enumerator<object, float>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF3A9AC Offset: 0xF3A9AC VA: 0xF3A9AC
	|-Dictionary.Enumerator<object, uint>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF3AA14 Offset: 0xF3AA14 VA: 0xF3AA14
	|-Dictionary.Enumerator<object, UInt32Enum>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF3AA88 Offset: 0xF3AA88 VA: 0xF3AA88
	|-Dictionary.Enumerator<object, Playable>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF3AAFC Offset: 0xF3AAFC VA: 0xF3AAFC
	|-Dictionary.Enumerator<HandleRef, object>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF3AB60 Offset: 0xF3AB60 VA: 0xF3AB60
	|-Dictionary.Enumerator<float, int>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF3ABC4 Offset: 0xF3ABC4 VA: 0xF3ABC4
	|-Dictionary.Enumerator<uint, int>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF3AC2C Offset: 0xF3AC2C VA: 0xF3AC2C
	|-Dictionary.Enumerator<uint, object>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF3ACA0 Offset: 0xF3ACA0 VA: 0xF3ACA0
	|-Dictionary.Enumerator<ValueTuple<object, int>, object>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF3AD08 Offset: 0xF3AD08 VA: 0xF3AD08
	|-Dictionary.Enumerator<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF32BF8 Offset: 0xF32BF8 VA: 0xF32BF8
	|-Dictionary.Enumerator<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF32C64 Offset: 0xF32C64 VA: 0xF32C64
	|-Dictionary.Enumerator<Vector3, HalfEdgeMesh.Vertex>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0xF32CD8 Offset: 0xF32CD8 VA: 0xF32CD8
	|-Dictionary.Enumerator<Vector3, Vector3>.System.Collections.IDictionaryEnumerator.get_Key
	*/

	// RVA: -1 Offset: -1 Slot: 10
	private object System.Collections.IDictionaryEnumerator.get_Value() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF40E70 Offset: 0xF40E70 VA: 0xF40E70
	|-Dictionary.Enumerator<ChartSparseDataSource.KeyElement, double>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF40ED8 Offset: 0xF40ED8 VA: 0xF40ED8
	|-Dictionary.Enumerator<ChartItemIndex, object>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF40F50 Offset: 0xF40F50 VA: 0xF40F50
	|-Dictionary.Enumerator<DoubleVector3, KeyValuePair<object, object>>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF40FB8 Offset: 0xF40FB8 VA: 0xF40FB8
	|-Dictionary.Enumerator<CompStatsInfo, object>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF41024 Offset: 0xF41024 VA: 0xF41024
	|-Dictionary.Enumerator<XPathNodeRef, XPathNodeRef>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF41098 Offset: 0xF41098 VA: 0xF41098
	|-Dictionary.Enumerator<BSYMMGR.TypeArrayKey, object>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF4110C Offset: 0xF4110C VA: 0xF4110C
	|-Dictionary.Enumerator<KeyPair<object, object>, object>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF41180 Offset: 0xF41180 VA: 0xF41180
	|-Dictionary.Enumerator<byte, CupWeekNumInfo>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF411E4 Offset: 0xF411E4 VA: 0xF411E4
	|-Dictionary.Enumerator<byte, bool>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF41248 Offset: 0xF41248 VA: 0xF41248
	|-Dictionary.Enumerator<byte, byte>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF412AC Offset: 0xF412AC VA: 0xF412AC
	|-Dictionary.Enumerator<byte, int>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF41314 Offset: 0xF41314 VA: 0xF41314
	|-Dictionary.Enumerator<byte, object>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF41378 Offset: 0xF41378 VA: 0xF41378
	|-Dictionary.Enumerator<byte, float>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF413EC Offset: 0xF413EC VA: 0xF413EC
	|-Dictionary.Enumerator<KeyValuePair<object, object>, object>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF41454 Offset: 0xF41454 VA: 0xF41454
	|-Dictionary.Enumerator<DateTime, int>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF414BC Offset: 0xF414BC VA: 0xF414BC
	|-Dictionary.Enumerator<double, object>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF41530 Offset: 0xF41530 VA: 0xF41530
	|-Dictionary.Enumerator<Guid, object>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF41590 Offset: 0xF41590 VA: 0xF41590
	|-Dictionary.Enumerator<short, byte>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF415F8 Offset: 0xF415F8 VA: 0xF415F8
	|-Dictionary.Enumerator<short, DateTime>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF41660 Offset: 0xF41660 VA: 0xF41660
	|-Dictionary.Enumerator<short, double>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF416C0 Offset: 0xF416C0 VA: 0xF416C0
	|-Dictionary.Enumerator<short, short>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF41728 Offset: 0xF41728 VA: 0xF41728
	|-Dictionary.Enumerator<short, object>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF4178C Offset: 0xF4178C VA: 0xF4178C
	|-Dictionary.Enumerator<short, float>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF417F0 Offset: 0xF417F0 VA: 0xF417F0
	|-Dictionary.Enumerator<int, bool>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF41854 Offset: 0xF41854 VA: 0xF41854
	|-Dictionary.Enumerator<int, byte>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF418B8 Offset: 0xF418B8 VA: 0xF418B8
	|-Dictionary.Enumerator<int, char>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF4192C Offset: 0xF4192C VA: 0xF4192C
	|-Dictionary.Enumerator<int, KeyValuePair<object, float>>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF41994 Offset: 0xF41994 VA: 0xF41994
	|-Dictionary.Enumerator<int, DateTime>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF39CF4 Offset: 0xF39CF4 VA: 0xF39CF4
	|-Dictionary.Enumerator<int, double>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF39D58 Offset: 0xF39D58 VA: 0xF39D58
	|-Dictionary.Enumerator<int, short>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF39DBC Offset: 0xF39DBC VA: 0xF39DBC
	|-Dictionary.Enumerator<int, int>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF39E20 Offset: 0xF39E20 VA: 0xF39E20
	|-Dictionary.Enumerator<int, Int32Enum>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF39E88 Offset: 0xF39E88 VA: 0xF39E88
	|-Dictionary.Enumerator<int, long>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF39EF0 Offset: 0xF39EF0 VA: 0xF39EF0
	|-Dictionary.Enumerator<int, IntPtr>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF39F58 Offset: 0xF39F58 VA: 0xF39F58
	|-Dictionary.Enumerator<int, object>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF39FBC Offset: 0xF39FBC VA: 0xF39FBC
	|-Dictionary.Enumerator<int, float>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF3A024 Offset: 0xF3A024 VA: 0xF3A024
	|-Dictionary.Enumerator<int, Vector3>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF3A088 Offset: 0xF3A088 VA: 0xF3A088
	|-Dictionary.Enumerator<Int32Enum, bool>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF3A0F0 Offset: 0xF3A0F0 VA: 0xF3A0F0
	|-Dictionary.Enumerator<Int32Enum, double>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF3A154 Offset: 0xF3A154 VA: 0xF3A154
	|-Dictionary.Enumerator<Int32Enum, int>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF3A1B8 Offset: 0xF3A1B8 VA: 0xF3A1B8
	|-Dictionary.Enumerator<Int32Enum, Int32Enum>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF3A220 Offset: 0xF3A220 VA: 0xF3A220
	|-Dictionary.Enumerator<Int32Enum, object>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF3A284 Offset: 0xF3A284 VA: 0xF3A284
	|-Dictionary.Enumerator<Int32Enum, float>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF3A2EC Offset: 0xF3A2EC VA: 0xF3A2EC
	|-Dictionary.Enumerator<long, object>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF3A354 Offset: 0xF3A354 VA: 0xF3A354
	|-Dictionary.Enumerator<IntPtr, object>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF3A3C0 Offset: 0xF3A3C0 VA: 0xF3A3C0
	|-Dictionary.Enumerator<object, ES2Header>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF3A438 Offset: 0xF3A438 VA: 0xF3A438
	|-Dictionary.Enumerator<object, ES2Tag>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF3A4AC Offset: 0xF3A4AC VA: 0xF3A4AC
	|-Dictionary.Enumerator<object, XPathNodeRef>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF3A524 Offset: 0xF3A524 VA: 0xF3A524
	|-Dictionary.Enumerator<object, SQLiteConnection.IndexInfo>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF3A58C Offset: 0xF3A58C VA: 0xF3A58C
	|-Dictionary.Enumerator<object, bool>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF3A5F4 Offset: 0xF3A5F4 VA: 0xF3A5F4
	|-Dictionary.Enumerator<object, byte>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF3A668 Offset: 0xF3A668 VA: 0xF3A668
	|-Dictionary.Enumerator<object, Decimal>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF3A6D0 Offset: 0xF3A6D0 VA: 0xF3A6D0
	|-Dictionary.Enumerator<object, double>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF3A738 Offset: 0xF3A738 VA: 0xF3A738
	|-Dictionary.Enumerator<object, short>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF3A7A0 Offset: 0xF3A7A0 VA: 0xF3A7A0
	|-Dictionary.Enumerator<object, int>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF3A808 Offset: 0xF3A808 VA: 0xF3A808
	|-Dictionary.Enumerator<object, Int32Enum>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF3A870 Offset: 0xF3A870 VA: 0xF3A870
	|-Dictionary.Enumerator<object, object>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF3A8E4 Offset: 0xF3A8E4 VA: 0xF3A8E4
	|-Dictionary.Enumerator<object, ResourceLocator>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF3A94C Offset: 0xF3A94C VA: 0xF3A94C
	|-Dictionary.Enumerator<object, float>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF3A9B4 Offset: 0xF3A9B4 VA: 0xF3A9B4
	|-Dictionary.Enumerator<object, uint>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF3AA1C Offset: 0xF3AA1C VA: 0xF3AA1C
	|-Dictionary.Enumerator<object, UInt32Enum>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF3AA90 Offset: 0xF3AA90 VA: 0xF3AA90
	|-Dictionary.Enumerator<object, Playable>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF3AB04 Offset: 0xF3AB04 VA: 0xF3AB04
	|-Dictionary.Enumerator<HandleRef, object>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF3AB68 Offset: 0xF3AB68 VA: 0xF3AB68
	|-Dictionary.Enumerator<float, int>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF3ABCC Offset: 0xF3ABCC VA: 0xF3ABCC
	|-Dictionary.Enumerator<uint, int>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF3AC34 Offset: 0xF3AC34 VA: 0xF3AC34
	|-Dictionary.Enumerator<uint, object>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF3ACA8 Offset: 0xF3ACA8 VA: 0xF3ACA8
	|-Dictionary.Enumerator<ValueTuple<object, int>, object>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF3AD10 Offset: 0xF3AD10 VA: 0xF3AD10
	|-Dictionary.Enumerator<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF32C00 Offset: 0xF32C00 VA: 0xF32C00
	|-Dictionary.Enumerator<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF32C6C Offset: 0xF32C6C VA: 0xF32C6C
	|-Dictionary.Enumerator<Vector3, HalfEdgeMesh.Vertex>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0xF32CE0 Offset: 0xF32CE0 VA: 0xF32CE0
	|-Dictionary.Enumerator<Vector3, Vector3>.System.Collections.IDictionaryEnumerator.get_Value
	*/
}

// Namespace: 
[DebuggerDisplayAttribute] // RVA: 0xD95320 Offset: 0xD95320 VA: 0xD95320
[DebuggerTypeProxyAttribute] // RVA: 0xD95320 Offset: 0xD95320 VA: 0xD95320
[Serializable]
