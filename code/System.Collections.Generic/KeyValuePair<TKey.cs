// namespace: System.Collections.Generic
// kind: struct
// source: dump.cs lines 110276-111384

public struct KeyValuePair<TKey, TValue> // TypeDefIndex: 1478
{
	// Fields
	private TKey key; // 0x0
	private TValue value; // 0x0

	// Properties
	public TKey Key { get; }
	public TValue Value { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF377C0 Offset: 0xF377C0 VA: 0xF377C0
	|-KeyValuePair<ChartSparseDataSource.KeyElement, double>..ctor
	|
	|-RVA: 0xF377E8 Offset: 0xF377E8 VA: 0xF377E8
	|-KeyValuePair<ChartItemIndex, object>..ctor
	|
	|-RVA: 0xF37808 Offset: 0xF37808 VA: 0xF37808
	|-KeyValuePair<DoubleVector3, KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0xF37838 Offset: 0xF37838 VA: 0xF37838
	|-KeyValuePair<CompStatsInfo, object>..ctor
	|
	|-RVA: 0xF380D8 Offset: 0xF380D8 VA: 0xF380D8
	|-KeyValuePair<Variant, Variant>..ctor
	|-KeyValuePair<object, object>..ctor
	|-KeyValuePair<string, CandleChartData.CategoryData>..ctor
	|-KeyValuePair<string, GraphData.CategoryData>..ctor
	|-KeyValuePair<string, JToken>..ctor
	|-KeyValuePair<string, JSONNode>..ctor
	|-KeyValuePair<string, IEnumerable<string>>..ctor
	|-KeyValuePair<string, object>..ctor
	|-KeyValuePair<string, string>..ctor
	|-KeyValuePair<Type, XmlRootAttribute>..ctor
	|
	|-RVA: 0xF37858 Offset: 0xF37858 VA: 0xF37858
	|-KeyValuePair<XPathNodeRef, XPathNodeRef>..ctor
	|
	|-RVA: 0xF37884 Offset: 0xF37884 VA: 0xF37884
	|-KeyValuePair<BSYMMGR.TypeArrayKey, object>..ctor
	|
	|-RVA: 0xF378AC Offset: 0xF378AC VA: 0xF378AC
	|-KeyValuePair<KeyPair<object, object>, object>..ctor
	|
	|-RVA: 0xF378D4 Offset: 0xF378D4 VA: 0xF378D4
	|-KeyValuePair<StructMultiKey<object, object>, object>..ctor
	|
	|-RVA: 0xF38120 Offset: 0xF38120 VA: 0xF38120
	|-KeyValuePair<Action, float>..ctor
	|-KeyValuePair<object, float>..ctor
	|-KeyValuePair<string, float>..ctor
	|
	|-RVA: 0xF378FC Offset: 0xF378FC VA: 0xF378FC
	|-KeyValuePair<bool, Constants.eScreenGroup>..ctor
	|-KeyValuePair<bool, Int32Enum>..ctor
	|
	|-RVA: 0xF37924 Offset: 0xF37924 VA: 0xF37924
	|-KeyValuePair<bool, object>..ctor
	|-KeyValuePair<bool, Material>..ctor
	|
	|-RVA: 0xF3794C Offset: 0xF3794C VA: 0xF3794C
	|-KeyValuePair<byte, CupWeekNumInfo>..ctor
	|
	|-RVA: 0xF37974 Offset: 0xF37974 VA: 0xF37974
	|-KeyValuePair<byte, bool>..ctor
	|
	|-RVA: 0xF3799C Offset: 0xF3799C VA: 0xF3799C
	|-KeyValuePair<byte, byte>..ctor
	|
	|-RVA: 0xF379C0 Offset: 0xF379C0 VA: 0xF379C0
	|-KeyValuePair<byte, int>..ctor
	|
	|-RVA: 0xF379E4 Offset: 0xF379E4 VA: 0xF379E4
	|-KeyValuePair<byte, object>..ctor
	|
	|-RVA: 0xF37A08 Offset: 0xF37A08 VA: 0xF37A08
	|-KeyValuePair<byte, float>..ctor
	|
	|-RVA: 0xF37A2C Offset: 0xF37A2C VA: 0xF37A2C
	|-KeyValuePair<KeyValuePair<object, object>, object>..ctor
	|
	|-RVA: 0xF37A54 Offset: 0xF37A54 VA: 0xF37A54
	|-KeyValuePair<DateTime, int>..ctor
	|
	|-RVA: 0xF37A78 Offset: 0xF37A78 VA: 0xF37A78
	|-KeyValuePair<DateTime, object>..ctor
	|-KeyValuePair<DateTime, TimeType>..ctor
	|
	|-RVA: 0xF37A98 Offset: 0xF37A98 VA: 0xF37A98
	|-KeyValuePair<double, object>..ctor
	|
	|-RVA: 0xF37ABC Offset: 0xF37ABC VA: 0xF37ABC
	|-KeyValuePair<Guid, object>..ctor
	|
	|-RVA: 0xF37AE4 Offset: 0xF37AE4 VA: 0xF37AE4
	|-KeyValuePair<short, byte>..ctor
	|
	|-RVA: 0xF37B08 Offset: 0xF37B08 VA: 0xF37B08
	|-KeyValuePair<short, DateTime>..ctor
	|
	|-RVA: 0xF37B2C Offset: 0xF37B2C VA: 0xF37B2C
	|-KeyValuePair<short, double>..ctor
	|
	|-RVA: 0xF37B50 Offset: 0xF37B50 VA: 0xF37B50
	|-KeyValuePair<short, short>..ctor
	|
	|-RVA: 0xF37B74 Offset: 0xF37B74 VA: 0xF37B74
	|-KeyValuePair<short, object>..ctor
	|
	|-RVA: 0xF37B98 Offset: 0xF37B98 VA: 0xF37B98
	|-KeyValuePair<short, float>..ctor
	|
	|-RVA: 0xF37BBC Offset: 0xF37BBC VA: 0xF37BBC
	|-KeyValuePair<int, bool>..ctor
	|
	|-RVA: 0xF37BE4 Offset: 0xF37BE4 VA: 0xF37BE4
	|-KeyValuePair<int, byte>..ctor
	|
	|-RVA: 0xF37C08 Offset: 0xF37C08 VA: 0xF37C08
	|-KeyValuePair<int, char>..ctor
	|
	|-RVA: 0xF37C2C Offset: 0xF37C2C VA: 0xF37C2C
	|-KeyValuePair<int, KeyValuePair<object, float>>..ctor
	|
	|-RVA: 0xF37C54 Offset: 0xF37C54 VA: 0xF37C54
	|-KeyValuePair<int, DateTime>..ctor
	|
	|-RVA: 0xF37C78 Offset: 0xF37C78 VA: 0xF37C78
	|-KeyValuePair<int, double>..ctor
	|
	|-RVA: 0xF37C9C Offset: 0xF37C9C VA: 0xF37C9C
	|-KeyValuePair<int, short>..ctor
	|
	|-RVA: 0xF37CC0 Offset: 0xF37CC0 VA: 0xF37CC0
	|-KeyValuePair<int, int>..ctor
	|
	|-RVA: 0xF37CE0 Offset: 0xF37CE0 VA: 0xF37CE0
	|-KeyValuePair<int, Int32Enum>..ctor
	|
	|-RVA: 0xF37D00 Offset: 0xF37D00 VA: 0xF37D00
	|-KeyValuePair<int, long>..ctor
	|
	|-RVA: 0xF37D24 Offset: 0xF37D24 VA: 0xF37D24
	|-KeyValuePair<int, IntPtr>..ctor
	|
	|-RVA: 0xF37D48 Offset: 0xF37D48 VA: 0xF37D48
	|-KeyValuePair<int, object>..ctor
	|
	|-RVA: 0xF37D6C Offset: 0xF37D6C VA: 0xF37D6C
	|-KeyValuePair<int, float>..ctor
	|
	|-RVA: 0xF37D90 Offset: 0xF37D90 VA: 0xF37D90
	|-KeyValuePair<int, Vector3>..ctor
	|
	|-RVA: 0xF37DBC Offset: 0xF37DBC VA: 0xF37DBC
	|-KeyValuePair<Int32Enum, bool>..ctor
	|
	|-RVA: 0xF37DE4 Offset: 0xF37DE4 VA: 0xF37DE4
	|-KeyValuePair<Int32Enum, double>..ctor
	|
	|-RVA: 0xF37E08 Offset: 0xF37E08 VA: 0xF37E08
	|-KeyValuePair<Int32Enum, int>..ctor
	|
	|-RVA: 0xF37E28 Offset: 0xF37E28 VA: 0xF37E28
	|-KeyValuePair<Int32Enum, Int32Enum>..ctor
	|
	|-RVA: 0xF37E48 Offset: 0xF37E48 VA: 0xF37E48
	|-KeyValuePair<Int32Enum, object>..ctor
	|
	|-RVA: 0xF37E6C Offset: 0xF37E6C VA: 0xF37E6C
	|-KeyValuePair<Int32Enum, float>..ctor
	|
	|-RVA: 0xF37E90 Offset: 0xF37E90 VA: 0xF37E90
	|-KeyValuePair<long, object>..ctor
	|
	|-RVA: 0xF37EB0 Offset: 0xF37EB0 VA: 0xF37EB0
	|-KeyValuePair<IntPtr, object>..ctor
	|
	|-RVA: 0xF37ED0 Offset: 0xF37ED0 VA: 0xF37ED0
	|-KeyValuePair<object, ES2Header>..ctor
	|
	|-RVA: 0xF37F1C Offset: 0xF37F1C VA: 0xF37F1C
	|-KeyValuePair<object, ES2Tag>..ctor
	|
	|-RVA: 0xF37F70 Offset: 0xF37F70 VA: 0xF37F70
	|-KeyValuePair<object, XPathNodeRef>..ctor
	|
	|-RVA: 0xF37F98 Offset: 0xF37F98 VA: 0xF37F98
	|-KeyValuePair<object, SQLiteConnection.IndexInfo>..ctor
	|
	|-RVA: 0xF37FD4 Offset: 0xF37FD4 VA: 0xF37FD4
	|-KeyValuePair<object, bool>..ctor
	|
	|-RVA: 0xF37FFC Offset: 0xF37FFC VA: 0xF37FFC
	|-KeyValuePair<object, byte>..ctor
	|
	|-RVA: 0xF38020 Offset: 0xF38020 VA: 0xF38020
	|-KeyValuePair<object, Decimal>..ctor
	|
	|-RVA: 0xF38048 Offset: 0xF38048 VA: 0xF38048
	|-KeyValuePair<object, double>..ctor
	|
	|-RVA: 0xF3806C Offset: 0xF3806C VA: 0xF3806C
	|-KeyValuePair<object, short>..ctor
	|
	|-RVA: 0xF38090 Offset: 0xF38090 VA: 0xF38090
	|-KeyValuePair<object, int>..ctor
	|
	|-RVA: 0xF380B4 Offset: 0xF380B4 VA: 0xF380B4
	|-KeyValuePair<object, Int32Enum>..ctor
	|
	|-RVA: 0xF380F8 Offset: 0xF380F8 VA: 0xF380F8
	|-KeyValuePair<object, ResourceLocator>..ctor
	|
	|-RVA: 0xF38144 Offset: 0xF38144 VA: 0xF38144
	|-KeyValuePair<object, uint>..ctor
	|
	|-RVA: 0xF38168 Offset: 0xF38168 VA: 0xF38168
	|-KeyValuePair<object, UInt32Enum>..ctor
	|
	|-RVA: 0xF3818C Offset: 0xF3818C VA: 0xF3818C
	|-KeyValuePair<object, Playable>..ctor
	|
	|-RVA: 0xF381B4 Offset: 0xF381B4 VA: 0xF381B4
	|-KeyValuePair<HandleRef, object>..ctor
	|
	|-RVA: 0xF381DC Offset: 0xF381DC VA: 0xF381DC
	|-KeyValuePair<float, int>..ctor
	|
	|-RVA: 0xF38200 Offset: 0xF38200 VA: 0xF38200
	|-KeyValuePair<uint, int>..ctor
	|
	|-RVA: 0xF38220 Offset: 0xF38220 VA: 0xF38220
	|-KeyValuePair<uint, object>..ctor
	|
	|-RVA: 0xF38244 Offset: 0xF38244 VA: 0xF38244
	|-KeyValuePair<ValueTuple<object, int>, object>..ctor
	|
	|-RVA: 0xF3826C Offset: 0xF3826C VA: 0xF3826C
	|-KeyValuePair<TerrainUtility.TerrainMap.TileCoord, object>..ctor
	|
	|-RVA: 0xF3828C Offset: 0xF3828C VA: 0xF3828C
	|-KeyValuePair<Vector2Int, HalfEdgeMesh.HalfEdge>..ctor
	|
	|-RVA: 0xF382D8 Offset: 0xF382D8 VA: 0xF382D8
	|-KeyValuePair<Vector3, HalfEdgeMesh.Vertex>..ctor
	|
	|-RVA: 0xF38330 Offset: 0xF38330 VA: 0xF38330
	|-KeyValuePair<Vector3, Vector3>..ctor
	*/

	// RVA: -1 Offset: -1
	public TKey get_Key() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF377CC Offset: 0xF377CC VA: 0xF377CC
	|-KeyValuePair<ChartSparseDataSource.KeyElement, double>.get_Key
	|
	|-RVA: 0xF380E0 Offset: 0xF380E0 VA: 0xF380E0
	|-KeyValuePair<Variant, Variant>.get_Key
	|-KeyValuePair<object, Action<object>>.get_Key
	|-KeyValuePair<string, BaseScrollableCategoryData>.get_Key
	|-KeyValuePair<string, CandleChartData.CategoryData>.get_Key
	|-KeyValuePair<string, GraphData.CategoryData>.get_Key
	|-KeyValuePair<string, DailyLoginRewardsContents>.get_Key
	|-KeyValuePair<string, ES2AutoSave>.get_Key
	|-KeyValuePair<string, ES2CachedFile>.get_Key
	|-KeyValuePair<string, JToken>.get_Key
	|-KeyValuePair<string, SeasonHistory>.get_Key
	|-KeyValuePair<string, JSONNode>.get_Key
	|-KeyValuePair<string, Dictionary<string, object>>.get_Key
	|-KeyValuePair<string, IEnumerable<string>>.get_Key
	|-KeyValuePair<string, HttpHeaders.HeaderBucket>.get_Key
	|-KeyValuePair<string, object>.get_Key
	|-KeyValuePair<string, string>.get_Key
	|-KeyValuePair<string, JSONNode>.get_Key
	|-KeyValuePair<string, Sprite>.get_Key
	|-KeyValuePair<Type, ES2Type>.get_Key
	|-KeyValuePair<Type, XmlRootAttribute>.get_Key
	|-KeyValuePair<Type, VolumeComponent>.get_Key
	|-KeyValuePair<XmlQualifiedName, SchemaElementDecl>.get_Key
	|-KeyValuePair<Transform, UpdateTracker.UpdateStatus>.get_Key
	|-KeyValuePair<Transform, ES2AutoSave>.get_Key
	|-KeyValuePair<object, object>.get_Key
	|
	|-RVA: 0xF37E54 Offset: 0xF37E54 VA: 0xF37E54
	|-KeyValuePair<GroupedGKAttributes, byte[]>.get_Key
	|-KeyValuePair<GroupedOutfieldAttributes, byte[]>.get_Key
	|-KeyValuePair<ManagerType, List<UsersManagerTraits>>.get_Key
	|-KeyValuePair<SystemLanguage, string>.get_Key
	|-KeyValuePair<Int32Enum, object>.get_Key
	|
	|-RVA: 0xF380C0 Offset: 0xF380C0 VA: 0xF380C0
	|-KeyValuePair<JsonProperty, JsonSerializerInternalReader.PropertyPresence>.get_Key
	|-KeyValuePair<object, Int32Enum>.get_Key
	|
	|-RVA: 0xF3812C Offset: 0xF3812C VA: 0xF3812C
	|-KeyValuePair<Action, float>.get_Key
	|-KeyValuePair<string, float>.get_Key
	|-KeyValuePair<object, float>.get_Key
	|
	|-RVA: 0xF3790C Offset: 0xF3790C VA: 0xF3790C
	|-KeyValuePair<bool, Constants.eScreenGroup>.get_Key
	|-KeyValuePair<bool, Int32Enum>.get_Key
	|
	|-RVA: 0xF37934 Offset: 0xF37934 VA: 0xF37934
	|-KeyValuePair<bool, Material>.get_Key
	|-KeyValuePair<bool, object>.get_Key
	|
	|-RVA: 0xF379A8 Offset: 0xF379A8 VA: 0xF379A8
	|-KeyValuePair<byte, byte>.get_Key
	|
	|-RVA: 0xF379CC Offset: 0xF379CC VA: 0xF379CC
	|-KeyValuePair<byte, int>.get_Key
	|
	|-RVA: 0xF37A14 Offset: 0xF37A14 VA: 0xF37A14
	|-KeyValuePair<byte, float>.get_Key
	|
	|-RVA: 0xF379F0 Offset: 0xF379F0 VA: 0xF379F0
	|-KeyValuePair<byte, string>.get_Key
	|-KeyValuePair<byte, object>.get_Key
	|
	|-RVA: 0xF37A38 Offset: 0xF37A38 VA: 0xF37A38
	|-KeyValuePair<KeyValuePair<Type, XmlRootAttribute>, XmlSerializer>.get_Key
	|-KeyValuePair<KeyValuePair<object, object>, object>.get_Key
	|
	|-RVA: 0xF37A60 Offset: 0xF37A60 VA: 0xF37A60
	|-KeyValuePair<DateTime, int>.get_Key
	|
	|-RVA: 0xF37B80 Offset: 0xF37B80 VA: 0xF37B80
	|-KeyValuePair<short, CareerEntry>.get_Key
	|-KeyValuePair<short, Club>.get_Key
	|-KeyValuePair<short, StadiumStaticData.StadiumBuilding>.get_Key
	|-KeyValuePair<short, List<short>>.get_Key
	|-KeyValuePair<short, string>.get_Key
	|-KeyValuePair<short, TrophyList>.get_Key
	|-KeyValuePair<short, object>.get_Key
	|
	|-RVA: 0xF37B38 Offset: 0xF37B38 VA: 0xF37B38
	|-KeyValuePair<short, double>.get_Key
	|
	|-RVA: 0xF37B5C Offset: 0xF37B5C VA: 0xF37B5C
	|-KeyValuePair<short, short>.get_Key
	|
	|-RVA: 0xF37BA4 Offset: 0xF37BA4 VA: 0xF37BA4
	|-KeyValuePair<short, float>.get_Key
	|
	|-RVA: 0xF37D54 Offset: 0xF37D54 VA: 0xF37D54
	|-KeyValuePair<int, ContinentalComp>.get_Key
	|-KeyValuePair<int, CountryData>.get_Key
	|-KeyValuePair<int, CupData>.get_Key
	|-KeyValuePair<int, CustomFormation>.get_Key
	|-KeyValuePair<int, FacilityTree>.get_Key
	|-KeyValuePair<int, InjuredPlayer>.get_Key
	|-KeyValuePair<int, LeagueData>.get_Key
	|-KeyValuePair<int, PlayerData>.get_Key
	|-KeyValuePair<int, SaveMetadata>.get_Key
	|-KeyValuePair<int, StatContainer>.get_Key
	|-KeyValuePair<int, List<FixtureSet>>.get_Key
	|-KeyValuePair<int, List<InjuredPlayer>>.get_Key
	|-KeyValuePair<int, List<int>>.get_Key
	|-KeyValuePair<int, List<Volume>>.get_Key
	|-KeyValuePair<int, int[]>.get_Key
	|-KeyValuePair<int, string>.get_Key
	|-KeyValuePair<int, Tuple<int, int>>.get_Key
	|-KeyValuePair<int, PointerEventData>.get_Key
	|-KeyValuePair<int, TerrainUtility.TerrainMap>.get_Key
	|-KeyValuePair<int, GameObject>.get_Key
	|-KeyValuePair<int, cCollisionPair>.get_Key
	|-KeyValuePair<int, cInjuries.cInjuredPart>.get_Key
	|-KeyValuePair<int, cPlayer>.get_Key
	|-KeyValuePair<int, v3d>.get_Key
	|-KeyValuePair<int, object>.get_Key
	|
	|-RVA: 0xF37BCC Offset: 0xF37BCC VA: 0xF37BCC
	|-KeyValuePair<int, bool>.get_Key
	|
	|-RVA: 0xF37BF0 Offset: 0xF37BF0 VA: 0xF37BF0
	|-KeyValuePair<int, byte>.get_Key
	|
	|-RVA: 0xF37C84 Offset: 0xF37C84 VA: 0xF37C84
	|-KeyValuePair<int, double>.get_Key
	|
	|-RVA: 0xF37CC8 Offset: 0xF37CC8 VA: 0xF37CC8
	|-KeyValuePair<int, int>.get_Key
	|
	|-RVA: 0xF37D78 Offset: 0xF37D78 VA: 0xF37D78
	|-KeyValuePair<int, float>.get_Key
	|
	|-RVA: 0xF37CE8 Offset: 0xF37CE8 VA: 0xF37CE8
	|-KeyValuePair<int, ePlayerSquadStatus>.get_Key
	|-KeyValuePair<int, Int32Enum>.get_Key
	|
	|-RVA: 0xF381E8 Offset: 0xF381E8 VA: 0xF381E8
	|-KeyValuePair<float, int>.get_Key
	|
	|-RVA: 0xF38274 Offset: 0xF38274 VA: 0xF38274
	|-KeyValuePair<TerrainUtility.TerrainMap.TileCoord, Terrain>.get_Key
	|-KeyValuePair<TerrainUtility.TerrainMap.TileCoord, object>.get_Key
	|
	|-RVA: 0xF382B4 Offset: 0xF382B4 VA: 0xF382B4
	|-KeyValuePair<Vector2Int, HalfEdgeMesh.HalfEdge>.get_Key
	|
	|-RVA: 0xF37E78 Offset: 0xF37E78 VA: 0xF37E78
	|-KeyValuePair<cSoccerEngine.backgroundFlourishTypes, float>.get_Key
	|-KeyValuePair<cSoccerEngine.celebTypes, float>.get_Key
	|-KeyValuePair<cSoccerEngine.flourishTypes, float>.get_Key
	|-KeyValuePair<Int32Enum, float>.get_Key
	|
	|-RVA: 0xF377F0 Offset: 0xF377F0 VA: 0xF377F0
	|-KeyValuePair<ChartItemIndex, object>.get_Key
	|
	|-RVA: 0xF37818 Offset: 0xF37818 VA: 0xF37818
	|-KeyValuePair<DoubleVector3, KeyValuePair<object, object>>.get_Key
	|
	|-RVA: 0xF37840 Offset: 0xF37840 VA: 0xF37840
	|-KeyValuePair<CompStatsInfo, object>.get_Key
	|
	|-RVA: 0xF37864 Offset: 0xF37864 VA: 0xF37864
	|-KeyValuePair<XPathNodeRef, XPathNodeRef>.get_Key
	|
	|-RVA: 0xF37890 Offset: 0xF37890 VA: 0xF37890
	|-KeyValuePair<BSYMMGR.TypeArrayKey, object>.get_Key
	|
	|-RVA: 0xF378B8 Offset: 0xF378B8 VA: 0xF378B8
	|-KeyValuePair<KeyPair<object, object>, object>.get_Key
	|
	|-RVA: 0xF378E0 Offset: 0xF378E0 VA: 0xF378E0
	|-KeyValuePair<StructMultiKey<object, object>, object>.get_Key
	|
	|-RVA: 0xF37958 Offset: 0xF37958 VA: 0xF37958
	|-KeyValuePair<byte, CupWeekNumInfo>.get_Key
	|
	|-RVA: 0xF37984 Offset: 0xF37984 VA: 0xF37984
	|-KeyValuePair<byte, bool>.get_Key
	|
	|-RVA: 0xF37A80 Offset: 0xF37A80 VA: 0xF37A80
	|-KeyValuePair<DateTime, object>.get_Key
	|-KeyValuePair<DateTime, TimeType>.get_Key
	|
	|-RVA: 0xF37AA4 Offset: 0xF37AA4 VA: 0xF37AA4
	|-KeyValuePair<double, object>.get_Key
	|
	|-RVA: 0xF37AC8 Offset: 0xF37AC8 VA: 0xF37AC8
	|-KeyValuePair<Guid, object>.get_Key
	|
	|-RVA: 0xF37AF0 Offset: 0xF37AF0 VA: 0xF37AF0
	|-KeyValuePair<short, byte>.get_Key
	|
	|-RVA: 0xF37B14 Offset: 0xF37B14 VA: 0xF37B14
	|-KeyValuePair<short, DateTime>.get_Key
	|
	|-RVA: 0xF37C14 Offset: 0xF37C14 VA: 0xF37C14
	|-KeyValuePair<int, char>.get_Key
	|
	|-RVA: 0xF37C38 Offset: 0xF37C38 VA: 0xF37C38
	|-KeyValuePair<int, KeyValuePair<object, float>>.get_Key
	|
	|-RVA: 0xF37C60 Offset: 0xF37C60 VA: 0xF37C60
	|-KeyValuePair<int, DateTime>.get_Key
	|
	|-RVA: 0xF37CA8 Offset: 0xF37CA8 VA: 0xF37CA8
	|-KeyValuePair<int, short>.get_Key
	|
	|-RVA: 0xF37D0C Offset: 0xF37D0C VA: 0xF37D0C
	|-KeyValuePair<int, long>.get_Key
	|
	|-RVA: 0xF37D30 Offset: 0xF37D30 VA: 0xF37D30
	|-KeyValuePair<int, IntPtr>.get_Key
	|
	|-RVA: 0xF37DA0 Offset: 0xF37DA0 VA: 0xF37DA0
	|-KeyValuePair<int, Vector3>.get_Key
	|
	|-RVA: 0xF37DCC Offset: 0xF37DCC VA: 0xF37DCC
	|-KeyValuePair<Int32Enum, bool>.get_Key
	|
	|-RVA: 0xF37DF0 Offset: 0xF37DF0 VA: 0xF37DF0
	|-KeyValuePair<Int32Enum, double>.get_Key
	|
	|-RVA: 0xF37E10 Offset: 0xF37E10 VA: 0xF37E10
	|-KeyValuePair<Int32Enum, int>.get_Key
	|
	|-RVA: 0xF37E30 Offset: 0xF37E30 VA: 0xF37E30
	|-KeyValuePair<Int32Enum, Int32Enum>.get_Key
	|
	|-RVA: 0xF37E98 Offset: 0xF37E98 VA: 0xF37E98
	|-KeyValuePair<long, object>.get_Key
	|
	|-RVA: 0xF37EB8 Offset: 0xF37EB8 VA: 0xF37EB8
	|-KeyValuePair<IntPtr, object>.get_Key
	|
	|-RVA: 0xF37EF8 Offset: 0xF37EF8 VA: 0xF37EF8
	|-KeyValuePair<object, ES2Header>.get_Key
	|
	|-RVA: 0xF37F48 Offset: 0xF37F48 VA: 0xF37F48
	|-KeyValuePair<object, ES2Tag>.get_Key
	|
	|-RVA: 0xF37F7C Offset: 0xF37F7C VA: 0xF37F7C
	|-KeyValuePair<object, XPathNodeRef>.get_Key
	|
	|-RVA: 0xF37FB4 Offset: 0xF37FB4 VA: 0xF37FB4
	|-KeyValuePair<object, SQLiteConnection.IndexInfo>.get_Key
	|
	|-RVA: 0xF37FE4 Offset: 0xF37FE4 VA: 0xF37FE4
	|-KeyValuePair<object, bool>.get_Key
	|
	|-RVA: 0xF38008 Offset: 0xF38008 VA: 0xF38008
	|-KeyValuePair<object, byte>.get_Key
	|
	|-RVA: 0xF3802C Offset: 0xF3802C VA: 0xF3802C
	|-KeyValuePair<object, Decimal>.get_Key
	|
	|-RVA: 0xF38054 Offset: 0xF38054 VA: 0xF38054
	|-KeyValuePair<object, double>.get_Key
	|
	|-RVA: 0xF38078 Offset: 0xF38078 VA: 0xF38078
	|-KeyValuePair<object, short>.get_Key
	|
	|-RVA: 0xF3809C Offset: 0xF3809C VA: 0xF3809C
	|-KeyValuePair<object, int>.get_Key
	|
	|-RVA: 0xF38104 Offset: 0xF38104 VA: 0xF38104
	|-KeyValuePair<object, ResourceLocator>.get_Key
	|
	|-RVA: 0xF38150 Offset: 0xF38150 VA: 0xF38150
	|-KeyValuePair<object, uint>.get_Key
	|
	|-RVA: 0xF38174 Offset: 0xF38174 VA: 0xF38174
	|-KeyValuePair<object, UInt32Enum>.get_Key
	|
	|-RVA: 0xF38198 Offset: 0xF38198 VA: 0xF38198
	|-KeyValuePair<object, Playable>.get_Key
	|
	|-RVA: 0xF381C0 Offset: 0xF381C0 VA: 0xF381C0
	|-KeyValuePair<HandleRef, object>.get_Key
	|
	|-RVA: 0xF38208 Offset: 0xF38208 VA: 0xF38208
	|-KeyValuePair<uint, int>.get_Key
	|
	|-RVA: 0xF3822C Offset: 0xF3822C VA: 0xF3822C
	|-KeyValuePair<uint, object>.get_Key
	|
	|-RVA: 0xF38250 Offset: 0xF38250 VA: 0xF38250
	|-KeyValuePair<ValueTuple<object, int>, object>.get_Key
	|
	|-RVA: 0xF38308 Offset: 0xF38308 VA: 0xF38308
	|-KeyValuePair<Vector3, HalfEdgeMesh.Vertex>.get_Key
	|
	|-RVA: 0xF38340 Offset: 0xF38340 VA: 0xF38340
	|-KeyValuePair<Vector3, Vector3>.get_Key
	*/

	// RVA: -1 Offset: -1
	public TValue get_Value() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF377D8 Offset: 0xF377D8 VA: 0xF377D8
	|-KeyValuePair<ChartSparseDataSource.KeyElement, double>.get_Value
	|
	|-RVA: 0xF380E8 Offset: 0xF380E8 VA: 0xF380E8
	|-KeyValuePair<ICinemachineCamera, object>.get_Value
	|-KeyValuePair<Variant, Variant>.get_Value
	|-KeyValuePair<ObiDistanceField, ObiDistanceFieldHandle>.get_Value
	|-KeyValuePair<LabelTarget, LabelInfo>.get_Value
	|-KeyValuePair<object, Action<object>>.get_Value
	|-KeyValuePair<string, CareerEntryList>.get_Value
	|-KeyValuePair<string, BaseScrollableCategoryData>.get_Value
	|-KeyValuePair<string, CandleChartData.CategoryData>.get_Value
	|-KeyValuePair<string, GraphData.CategoryData>.get_Value
	|-KeyValuePair<string, DailyLoginRewardsContents>.get_Value
	|-KeyValuePair<string, ES2AutoSave>.get_Value
	|-KeyValuePair<string, ES2CachedFile>.get_Value
	|-KeyValuePair<string, Fixture>.get_Value
	|-KeyValuePair<string, JToken>.get_Value
	|-KeyValuePair<string, SeasonHistory>.get_Value
	|-KeyValuePair<string, JSONNode>.get_Value
	|-KeyValuePair<string, Dictionary<string, object>>.get_Value
	|-KeyValuePair<string, IEnumerable<string>>.get_Value
	|-KeyValuePair<string, Index>.get_Value
	|-KeyValuePair<string, object>.get_Value
	|-KeyValuePair<string, JSONNode>.get_Value
	|-KeyValuePair<string, Sprite>.get_Value
	|-KeyValuePair<string, Transform>.get_Value
	|-KeyValuePair<string, cTeam>.get_Value
	|-KeyValuePair<Type, ES2Type>.get_Value
	|-KeyValuePair<Type, XmlRootAttribute>.get_Value
	|-KeyValuePair<Type, VolumeComponent>.get_Value
	|-KeyValuePair<XmlQualifiedName, SchemaElementDecl>.get_Value
	|-KeyValuePair<EdgeCollider2D, ObiEdgeMeshHandle>.get_Value
	|-KeyValuePair<Mesh, ObiTriangleMeshHandle>.get_Value
	|-KeyValuePair<TerrainData, ObiHeightFieldHandle>.get_Value
	|-KeyValuePair<Transform, UpdateTracker.UpdateStatus>.get_Value
	|-KeyValuePair<Transform, ES2AutoSave>.get_Value
	|-KeyValuePair<object, object>.get_Value
	|-KeyValuePair<string, string>.get_Value
	|
	|-RVA: 0xF37E5C Offset: 0xF37E5C VA: 0xF37E5C
	|-KeyValuePair<GroupedGKAttributes, byte[]>.get_Value
	|-KeyValuePair<GroupedOutfieldAttributes, byte[]>.get_Value
	|-KeyValuePair<ManagerType, List<UsersManagerTraits>>.get_Value
	|-KeyValuePair<SystemLanguage, string>.get_Value
	|-KeyValuePair<Int32Enum, object>.get_Value
	|
	|-RVA: 0xF380C8 Offset: 0xF380C8 VA: 0xF380C8
	|-KeyValuePair<JsonProperty, JsonSerializerInternalReader.PropertyPresence>.get_Value
	|-KeyValuePair<object, Int32Enum>.get_Value
	|
	|-RVA: 0xF38134 Offset: 0xF38134 VA: 0xF38134
	|-KeyValuePair<Action, float>.get_Value
	|-KeyValuePair<string, float>.get_Value
	|-KeyValuePair<object, float>.get_Value
	|
	|-RVA: 0xF37914 Offset: 0xF37914 VA: 0xF37914
	|-KeyValuePair<bool, Constants.eScreenGroup>.get_Value
	|-KeyValuePair<bool, Int32Enum>.get_Value
	|
	|-RVA: 0xF3793C Offset: 0xF3793C VA: 0xF3793C
	|-KeyValuePair<bool, Material>.get_Value
	|-KeyValuePair<bool, object>.get_Value
	|
	|-RVA: 0xF379B0 Offset: 0xF379B0 VA: 0xF379B0
	|-KeyValuePair<byte, byte>.get_Value
	|
	|-RVA: 0xF37A44 Offset: 0xF37A44 VA: 0xF37A44
	|-KeyValuePair<KeyValuePair<Type, XmlRootAttribute>, XmlSerializer>.get_Value
	|-KeyValuePair<KeyValuePair<object, object>, object>.get_Value
	|
	|-RVA: 0xF37A68 Offset: 0xF37A68 VA: 0xF37A68
	|-KeyValuePair<DateTime, int>.get_Value
	|
	|-RVA: 0xF37B88 Offset: 0xF37B88 VA: 0xF37B88
	|-KeyValuePair<short, CareerEntry>.get_Value
	|-KeyValuePair<short, Club>.get_Value
	|-KeyValuePair<short, StadiumStaticData.StadiumBuilding>.get_Value
	|-KeyValuePair<short, List<short>>.get_Value
	|-KeyValuePair<short, string>.get_Value
	|-KeyValuePair<short, TrophyList>.get_Value
	|-KeyValuePair<short, object>.get_Value
	|
	|-RVA: 0xF37B40 Offset: 0xF37B40 VA: 0xF37B40
	|-KeyValuePair<short, double>.get_Value
	|
	|-RVA: 0xF37B64 Offset: 0xF37B64 VA: 0xF37B64
	|-KeyValuePair<short, short>.get_Value
	|
	|-RVA: 0xF37BAC Offset: 0xF37BAC VA: 0xF37BAC
	|-KeyValuePair<short, float>.get_Value
	|
	|-RVA: 0xF37D5C Offset: 0xF37D5C VA: 0xF37D5C
	|-KeyValuePair<int, ContinentalComp>.get_Value
	|-KeyValuePair<int, CountryData>.get_Value
	|-KeyValuePair<int, CupData>.get_Value
	|-KeyValuePair<int, CustomFormation>.get_Value
	|-KeyValuePair<int, FacilityTree>.get_Value
	|-KeyValuePair<int, FreeAgent>.get_Value
	|-KeyValuePair<int, InjuredPlayer>.get_Value
	|-KeyValuePair<int, LeagueData>.get_Value
	|-KeyValuePair<int, PlayerData>.get_Value
	|-KeyValuePair<int, PlayerForBestTeamList>.get_Value
	|-KeyValuePair<int, PlayerTrainingAttributeReportList>.get_Value
	|-KeyValuePair<int, SaveMetadata>.get_Value
	|-KeyValuePair<int, Scout>.get_Value
	|-KeyValuePair<int, StatContainer>.get_Value
	|-KeyValuePair<int, List<FixtureSet>>.get_Value
	|-KeyValuePair<int, List<InjuredPlayer>>.get_Value
	|-KeyValuePair<int, List<int>>.get_Value
	|-KeyValuePair<int, List<Volume>>.get_Value
	|-KeyValuePair<int, Stack<RTHandle>>.get_Value
	|-KeyValuePair<int, int[]>.get_Value
	|-KeyValuePair<int, string>.get_Value
	|-KeyValuePair<int, Tuple<int, int>>.get_Value
	|-KeyValuePair<int, PointerEventData>.get_Value
	|-KeyValuePair<int, TerrainUtility.TerrainMap>.get_Value
	|-KeyValuePair<int, GameObject>.get_Value
	|-KeyValuePair<int, RTHandle[]>.get_Value
	|-KeyValuePair<int, Transform>.get_Value
	|-KeyValuePair<int, Dropdown>.get_Value
	|-KeyValuePair<int, UserManagerLevel>.get_Value
	|-KeyValuePair<int, cCollisionPair>.get_Value
	|-KeyValuePair<int, cInjuries.cInjuredPart>.get_Value
	|-KeyValuePair<int, cPlayer>.get_Value
	|-KeyValuePair<int, v3d>.get_Value
	|-KeyValuePair<int, object>.get_Value
	|
	|-RVA: 0xF37BF8 Offset: 0xF37BF8 VA: 0xF37BF8
	|-KeyValuePair<int, byte>.get_Value
	|
	|-RVA: 0xF37C8C Offset: 0xF37C8C VA: 0xF37C8C
	|-KeyValuePair<int, double>.get_Value
	|
	|-RVA: 0xF37CB0 Offset: 0xF37CB0 VA: 0xF37CB0
	|-KeyValuePair<int, short>.get_Value
	|
	|-RVA: 0xF37CD0 Offset: 0xF37CD0 VA: 0xF37CD0
	|-KeyValuePair<int, int>.get_Value
	|
	|-RVA: 0xF37D80 Offset: 0xF37D80 VA: 0xF37D80
	|-KeyValuePair<int, float>.get_Value
	|
	|-RVA: 0xF37CF0 Offset: 0xF37CF0 VA: 0xF37CF0
	|-KeyValuePair<int, ePlayerSquadStatus>.get_Value
	|-KeyValuePair<int, Int32Enum>.get_Value
	|
	|-RVA: 0xF381F0 Offset: 0xF381F0 VA: 0xF381F0
	|-KeyValuePair<float, int>.get_Value
	|
	|-RVA: 0xF37F50 Offset: 0xF37F50 VA: 0xF37F50
	|-KeyValuePair<string, ES2Tag>.get_Value
	|-KeyValuePair<object, ES2Tag>.get_Value
	|
	|-RVA: 0xF382BC Offset: 0xF382BC VA: 0xF382BC
	|-KeyValuePair<Vector2Int, HalfEdgeMesh.HalfEdge>.get_Value
	|
	|-RVA: 0xF37E80 Offset: 0xF37E80 VA: 0xF37E80
	|-KeyValuePair<cSoccerEngine.backgroundFlourishTypes, float>.get_Value
	|-KeyValuePair<cSoccerEngine.celebTypes, float>.get_Value
	|-KeyValuePair<cSoccerEngine.flourishTypes, float>.get_Value
	|-KeyValuePair<Int32Enum, float>.get_Value
	|
	|-RVA: 0xF377F8 Offset: 0xF377F8 VA: 0xF377F8
	|-KeyValuePair<ChartItemIndex, object>.get_Value
	|
	|-RVA: 0xF37824 Offset: 0xF37824 VA: 0xF37824
	|-KeyValuePair<DoubleVector3, KeyValuePair<object, object>>.get_Value
	|
	|-RVA: 0xF37848 Offset: 0xF37848 VA: 0xF37848
	|-KeyValuePair<CompStatsInfo, object>.get_Value
	|
	|-RVA: 0xF37870 Offset: 0xF37870 VA: 0xF37870
	|-KeyValuePair<XPathNodeRef, XPathNodeRef>.get_Value
	|
	|-RVA: 0xF3789C Offset: 0xF3789C VA: 0xF3789C
	|-KeyValuePair<BSYMMGR.TypeArrayKey, object>.get_Value
	|
	|-RVA: 0xF378C4 Offset: 0xF378C4 VA: 0xF378C4
	|-KeyValuePair<KeyPair<object, object>, object>.get_Value
	|
	|-RVA: 0xF378EC Offset: 0xF378EC VA: 0xF378EC
	|-KeyValuePair<StructMultiKey<object, object>, object>.get_Value
	|
	|-RVA: 0xF37960 Offset: 0xF37960 VA: 0xF37960
	|-KeyValuePair<byte, CupWeekNumInfo>.get_Value
	|
	|-RVA: 0xF3798C Offset: 0xF3798C VA: 0xF3798C
	|-KeyValuePair<byte, bool>.get_Value
	|
	|-RVA: 0xF379D4 Offset: 0xF379D4 VA: 0xF379D4
	|-KeyValuePair<byte, int>.get_Value
	|
	|-RVA: 0xF379F8 Offset: 0xF379F8 VA: 0xF379F8
	|-KeyValuePair<byte, object>.get_Value
	|
	|-RVA: 0xF37A1C Offset: 0xF37A1C VA: 0xF37A1C
	|-KeyValuePair<byte, float>.get_Value
	|
	|-RVA: 0xF37A88 Offset: 0xF37A88 VA: 0xF37A88
	|-KeyValuePair<DateTime, object>.get_Value
	|-KeyValuePair<DateTime, TimeType>.get_Value
	|
	|-RVA: 0xF37AAC Offset: 0xF37AAC VA: 0xF37AAC
	|-KeyValuePair<double, object>.get_Value
	|
	|-RVA: 0xF37AD4 Offset: 0xF37AD4 VA: 0xF37AD4
	|-KeyValuePair<Guid, object>.get_Value
	|
	|-RVA: 0xF37AF8 Offset: 0xF37AF8 VA: 0xF37AF8
	|-KeyValuePair<short, byte>.get_Value
	|
	|-RVA: 0xF37B1C Offset: 0xF37B1C VA: 0xF37B1C
	|-KeyValuePair<short, DateTime>.get_Value
	|
	|-RVA: 0xF37BD4 Offset: 0xF37BD4 VA: 0xF37BD4
	|-KeyValuePair<int, bool>.get_Value
	|
	|-RVA: 0xF37C1C Offset: 0xF37C1C VA: 0xF37C1C
	|-KeyValuePair<int, char>.get_Value
	|
	|-RVA: 0xF37C40 Offset: 0xF37C40 VA: 0xF37C40
	|-KeyValuePair<int, KeyValuePair<object, float>>.get_Value
	|
	|-RVA: 0xF37C68 Offset: 0xF37C68 VA: 0xF37C68
	|-KeyValuePair<int, DateTime>.get_Value
	|
	|-RVA: 0xF37D14 Offset: 0xF37D14 VA: 0xF37D14
	|-KeyValuePair<int, long>.get_Value
	|
	|-RVA: 0xF37D38 Offset: 0xF37D38 VA: 0xF37D38
	|-KeyValuePair<int, IntPtr>.get_Value
	|
	|-RVA: 0xF37DA8 Offset: 0xF37DA8 VA: 0xF37DA8
	|-KeyValuePair<int, Vector3>.get_Value
	|
	|-RVA: 0xF37DD4 Offset: 0xF37DD4 VA: 0xF37DD4
	|-KeyValuePair<Int32Enum, bool>.get_Value
	|
	|-RVA: 0xF37DF8 Offset: 0xF37DF8 VA: 0xF37DF8
	|-KeyValuePair<Int32Enum, double>.get_Value
	|
	|-RVA: 0xF37E18 Offset: 0xF37E18 VA: 0xF37E18
	|-KeyValuePair<Int32Enum, int>.get_Value
	|
	|-RVA: 0xF37E38 Offset: 0xF37E38 VA: 0xF37E38
	|-KeyValuePair<Int32Enum, Int32Enum>.get_Value
	|
	|-RVA: 0xF37EA0 Offset: 0xF37EA0 VA: 0xF37EA0
	|-KeyValuePair<long, object>.get_Value
	|
	|-RVA: 0xF37EC0 Offset: 0xF37EC0 VA: 0xF37EC0
	|-KeyValuePair<IntPtr, object>.get_Value
	|
	|-RVA: 0xF37F00 Offset: 0xF37F00 VA: 0xF37F00
	|-KeyValuePair<object, ES2Header>.get_Value
	|
	|-RVA: 0xF37F84 Offset: 0xF37F84 VA: 0xF37F84
	|-KeyValuePair<object, XPathNodeRef>.get_Value
	|
	|-RVA: 0xF37FBC Offset: 0xF37FBC VA: 0xF37FBC
	|-KeyValuePair<object, SQLiteConnection.IndexInfo>.get_Value
	|
	|-RVA: 0xF37FEC Offset: 0xF37FEC VA: 0xF37FEC
	|-KeyValuePair<object, bool>.get_Value
	|
	|-RVA: 0xF38010 Offset: 0xF38010 VA: 0xF38010
	|-KeyValuePair<object, byte>.get_Value
	|
	|-RVA: 0xF38034 Offset: 0xF38034 VA: 0xF38034
	|-KeyValuePair<object, Decimal>.get_Value
	|
	|-RVA: 0xF3805C Offset: 0xF3805C VA: 0xF3805C
	|-KeyValuePair<object, double>.get_Value
	|
	|-RVA: 0xF38080 Offset: 0xF38080 VA: 0xF38080
	|-KeyValuePair<object, short>.get_Value
	|
	|-RVA: 0xF380A4 Offset: 0xF380A4 VA: 0xF380A4
	|-KeyValuePair<object, int>.get_Value
	|
	|-RVA: 0xF3810C Offset: 0xF3810C VA: 0xF3810C
	|-KeyValuePair<object, ResourceLocator>.get_Value
	|
	|-RVA: 0xF38158 Offset: 0xF38158 VA: 0xF38158
	|-KeyValuePair<object, uint>.get_Value
	|
	|-RVA: 0xF3817C Offset: 0xF3817C VA: 0xF3817C
	|-KeyValuePair<object, UInt32Enum>.get_Value
	|
	|-RVA: 0xF381A0 Offset: 0xF381A0 VA: 0xF381A0
	|-KeyValuePair<object, Playable>.get_Value
	|
	|-RVA: 0xF381CC Offset: 0xF381CC VA: 0xF381CC
	|-KeyValuePair<HandleRef, object>.get_Value
	|
	|-RVA: 0xF38210 Offset: 0xF38210 VA: 0xF38210
	|-KeyValuePair<uint, int>.get_Value
	|
	|-RVA: 0xF38234 Offset: 0xF38234 VA: 0xF38234
	|-KeyValuePair<uint, object>.get_Value
	|
	|-RVA: 0xF3825C Offset: 0xF3825C VA: 0xF3825C
	|-KeyValuePair<ValueTuple<object, int>, object>.get_Value
	|
	|-RVA: 0xF3827C Offset: 0xF3827C VA: 0xF3827C
	|-KeyValuePair<TerrainUtility.TerrainMap.TileCoord, object>.get_Value
	|
	|-RVA: 0xF38314 Offset: 0xF38314 VA: 0xF38314
	|-KeyValuePair<Vector3, HalfEdgeMesh.Vertex>.get_Value
	|
	|-RVA: 0xF3834C Offset: 0xF3834C VA: 0xF3834C
	|-KeyValuePair<Vector3, Vector3>.get_Value
	*/

	// RVA: -1 Offset: -1 Slot: 3
	public override string ToString() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF377E0 Offset: 0xF377E0 VA: 0xF377E0
	|-KeyValuePair<ChartSparseDataSource.KeyElement, double>.ToString
	|
	|-RVA: 0xF37800 Offset: 0xF37800 VA: 0xF37800
	|-KeyValuePair<ChartItemIndex, object>.ToString
	|
	|-RVA: 0xF37830 Offset: 0xF37830 VA: 0xF37830
	|-KeyValuePair<DoubleVector3, KeyValuePair<object, object>>.ToString
	|
	|-RVA: 0xF37850 Offset: 0xF37850 VA: 0xF37850
	|-KeyValuePair<CompStatsInfo, object>.ToString
	|
	|-RVA: 0xF3787C Offset: 0xF3787C VA: 0xF3787C
	|-KeyValuePair<XPathNodeRef, XPathNodeRef>.ToString
	|
	|-RVA: 0xF378A4 Offset: 0xF378A4 VA: 0xF378A4
	|-KeyValuePair<BSYMMGR.TypeArrayKey, object>.ToString
	|
	|-RVA: 0xF378CC Offset: 0xF378CC VA: 0xF378CC
	|-KeyValuePair<KeyPair<object, object>, object>.ToString
	|
	|-RVA: 0xF378F4 Offset: 0xF378F4 VA: 0xF378F4
	|-KeyValuePair<StructMultiKey<object, object>, object>.ToString
	|
	|-RVA: 0xF3791C Offset: 0xF3791C VA: 0xF3791C
	|-KeyValuePair<bool, Int32Enum>.ToString
	|
	|-RVA: 0xF37944 Offset: 0xF37944 VA: 0xF37944
	|-KeyValuePair<bool, object>.ToString
	|
	|-RVA: 0xF3796C Offset: 0xF3796C VA: 0xF3796C
	|-KeyValuePair<byte, CupWeekNumInfo>.ToString
	|
	|-RVA: 0xF37994 Offset: 0xF37994 VA: 0xF37994
	|-KeyValuePair<byte, bool>.ToString
	|
	|-RVA: 0xF379B8 Offset: 0xF379B8 VA: 0xF379B8
	|-KeyValuePair<byte, byte>.ToString
	|
	|-RVA: 0xF379DC Offset: 0xF379DC VA: 0xF379DC
	|-KeyValuePair<byte, int>.ToString
	|
	|-RVA: 0xF37A00 Offset: 0xF37A00 VA: 0xF37A00
	|-KeyValuePair<byte, object>.ToString
	|
	|-RVA: 0xF37A24 Offset: 0xF37A24 VA: 0xF37A24
	|-KeyValuePair<byte, float>.ToString
	|
	|-RVA: 0xF37A4C Offset: 0xF37A4C VA: 0xF37A4C
	|-KeyValuePair<KeyValuePair<object, object>, object>.ToString
	|
	|-RVA: 0xF37A70 Offset: 0xF37A70 VA: 0xF37A70
	|-KeyValuePair<DateTime, int>.ToString
	|
	|-RVA: 0xF37A90 Offset: 0xF37A90 VA: 0xF37A90
	|-KeyValuePair<DateTime, object>.ToString
	|
	|-RVA: 0xF37AB4 Offset: 0xF37AB4 VA: 0xF37AB4
	|-KeyValuePair<double, object>.ToString
	|
	|-RVA: 0xF37ADC Offset: 0xF37ADC VA: 0xF37ADC
	|-KeyValuePair<Guid, object>.ToString
	|
	|-RVA: 0xF37B00 Offset: 0xF37B00 VA: 0xF37B00
	|-KeyValuePair<short, byte>.ToString
	|
	|-RVA: 0xF37B24 Offset: 0xF37B24 VA: 0xF37B24
	|-KeyValuePair<short, DateTime>.ToString
	|
	|-RVA: 0xF37B48 Offset: 0xF37B48 VA: 0xF37B48
	|-KeyValuePair<short, double>.ToString
	|
	|-RVA: 0xF37B6C Offset: 0xF37B6C VA: 0xF37B6C
	|-KeyValuePair<short, short>.ToString
	|
	|-RVA: 0xF37B90 Offset: 0xF37B90 VA: 0xF37B90
	|-KeyValuePair<short, object>.ToString
	|
	|-RVA: 0xF37BB4 Offset: 0xF37BB4 VA: 0xF37BB4
	|-KeyValuePair<short, float>.ToString
	|
	|-RVA: 0xF37BDC Offset: 0xF37BDC VA: 0xF37BDC
	|-KeyValuePair<int, bool>.ToString
	|
	|-RVA: 0xF37C00 Offset: 0xF37C00 VA: 0xF37C00
	|-KeyValuePair<int, byte>.ToString
	|
	|-RVA: 0xF37C24 Offset: 0xF37C24 VA: 0xF37C24
	|-KeyValuePair<int, char>.ToString
	|
	|-RVA: 0xF37C4C Offset: 0xF37C4C VA: 0xF37C4C
	|-KeyValuePair<int, KeyValuePair<object, float>>.ToString
	|
	|-RVA: 0xF37C70 Offset: 0xF37C70 VA: 0xF37C70
	|-KeyValuePair<int, DateTime>.ToString
	|
	|-RVA: 0xF37C94 Offset: 0xF37C94 VA: 0xF37C94
	|-KeyValuePair<int, double>.ToString
	|
	|-RVA: 0xF37CB8 Offset: 0xF37CB8 VA: 0xF37CB8
	|-KeyValuePair<int, short>.ToString
	|
	|-RVA: 0xF37CD8 Offset: 0xF37CD8 VA: 0xF37CD8
	|-KeyValuePair<int, int>.ToString
	|
	|-RVA: 0xF37CF8 Offset: 0xF37CF8 VA: 0xF37CF8
	|-KeyValuePair<int, Int32Enum>.ToString
	|
	|-RVA: 0xF37D1C Offset: 0xF37D1C VA: 0xF37D1C
	|-KeyValuePair<int, long>.ToString
	|
	|-RVA: 0xF37D40 Offset: 0xF37D40 VA: 0xF37D40
	|-KeyValuePair<int, IntPtr>.ToString
	|
	|-RVA: 0xF37D64 Offset: 0xF37D64 VA: 0xF37D64
	|-KeyValuePair<int, object>.ToString
	|-KeyValuePair<int, PointerEventData>.ToString
	|
	|-RVA: 0xF37D88 Offset: 0xF37D88 VA: 0xF37D88
	|-KeyValuePair<int, float>.ToString
	|
	|-RVA: 0xF37DB4 Offset: 0xF37DB4 VA: 0xF37DB4
	|-KeyValuePair<int, Vector3>.ToString
	|
	|-RVA: 0xF37DDC Offset: 0xF37DDC VA: 0xF37DDC
	|-KeyValuePair<Int32Enum, bool>.ToString
	|
	|-RVA: 0xF37E00 Offset: 0xF37E00 VA: 0xF37E00
	|-KeyValuePair<Int32Enum, double>.ToString
	|
	|-RVA: 0xF37E20 Offset: 0xF37E20 VA: 0xF37E20
	|-KeyValuePair<Int32Enum, int>.ToString
	|
	|-RVA: 0xF37E40 Offset: 0xF37E40 VA: 0xF37E40
	|-KeyValuePair<Int32Enum, Int32Enum>.ToString
	|
	|-RVA: 0xF37E64 Offset: 0xF37E64 VA: 0xF37E64
	|-KeyValuePair<Int32Enum, object>.ToString
	|
	|-RVA: 0xF37E88 Offset: 0xF37E88 VA: 0xF37E88
	|-KeyValuePair<Int32Enum, float>.ToString
	|
	|-RVA: 0xF37EA8 Offset: 0xF37EA8 VA: 0xF37EA8
	|-KeyValuePair<long, object>.ToString
	|
	|-RVA: 0xF37EC8 Offset: 0xF37EC8 VA: 0xF37EC8
	|-KeyValuePair<IntPtr, object>.ToString
	|
	|-RVA: 0xF37F14 Offset: 0xF37F14 VA: 0xF37F14
	|-KeyValuePair<object, ES2Header>.ToString
	|
	|-RVA: 0xF37F68 Offset: 0xF37F68 VA: 0xF37F68
	|-KeyValuePair<object, ES2Tag>.ToString
	|
	|-RVA: 0xF37F90 Offset: 0xF37F90 VA: 0xF37F90
	|-KeyValuePair<object, XPathNodeRef>.ToString
	|
	|-RVA: 0xF37FCC Offset: 0xF37FCC VA: 0xF37FCC
	|-KeyValuePair<object, SQLiteConnection.IndexInfo>.ToString
	|
	|-RVA: 0xF37FF4 Offset: 0xF37FF4 VA: 0xF37FF4
	|-KeyValuePair<object, bool>.ToString
	|
	|-RVA: 0xF38018 Offset: 0xF38018 VA: 0xF38018
	|-KeyValuePair<object, byte>.ToString
	|
	|-RVA: 0xF38040 Offset: 0xF38040 VA: 0xF38040
	|-KeyValuePair<object, Decimal>.ToString
	|
	|-RVA: 0xF38064 Offset: 0xF38064 VA: 0xF38064
	|-KeyValuePair<object, double>.ToString
	|
	|-RVA: 0xF38088 Offset: 0xF38088 VA: 0xF38088
	|-KeyValuePair<object, short>.ToString
	|
	|-RVA: 0xF380AC Offset: 0xF380AC VA: 0xF380AC
	|-KeyValuePair<object, int>.ToString
	|
	|-RVA: 0xF380D0 Offset: 0xF380D0 VA: 0xF380D0
	|-KeyValuePair<object, Int32Enum>.ToString
	|
	|-RVA: 0xF380F0 Offset: 0xF380F0 VA: 0xF380F0
	|-KeyValuePair<object, object>.ToString
	|
	|-RVA: 0xF38118 Offset: 0xF38118 VA: 0xF38118
	|-KeyValuePair<object, ResourceLocator>.ToString
	|
	|-RVA: 0xF3813C Offset: 0xF3813C VA: 0xF3813C
	|-KeyValuePair<object, float>.ToString
	|
	|-RVA: 0xF38160 Offset: 0xF38160 VA: 0xF38160
	|-KeyValuePair<object, uint>.ToString
	|
	|-RVA: 0xF38184 Offset: 0xF38184 VA: 0xF38184
	|-KeyValuePair<object, UInt32Enum>.ToString
	|
	|-RVA: 0xF381AC Offset: 0xF381AC VA: 0xF381AC
	|-KeyValuePair<object, Playable>.ToString
	|
	|-RVA: 0xF381D4 Offset: 0xF381D4 VA: 0xF381D4
	|-KeyValuePair<HandleRef, object>.ToString
	|
	|-RVA: 0xF381F8 Offset: 0xF381F8 VA: 0xF381F8
	|-KeyValuePair<float, int>.ToString
	|
	|-RVA: 0xF38218 Offset: 0xF38218 VA: 0xF38218
	|-KeyValuePair<uint, int>.ToString
	|
	|-RVA: 0xF3823C Offset: 0xF3823C VA: 0xF3823C
	|-KeyValuePair<uint, object>.ToString
	|
	|-RVA: 0xF38264 Offset: 0xF38264 VA: 0xF38264
	|-KeyValuePair<ValueTuple<object, int>, object>.ToString
	|
	|-RVA: 0xF38284 Offset: 0xF38284 VA: 0xF38284
	|-KeyValuePair<TerrainUtility.TerrainMap.TileCoord, object>.ToString
	|
	|-RVA: 0xF382D0 Offset: 0xF382D0 VA: 0xF382D0
	|-KeyValuePair<Vector2Int, HalfEdgeMesh.HalfEdge>.ToString
	|
	|-RVA: 0xF38328 Offset: 0xF38328 VA: 0xF38328
	|-KeyValuePair<Vector3, HalfEdgeMesh.Vertex>.ToString
	|
	|-RVA: 0xF38358 Offset: 0xF38358 VA: 0xF38358
	|-KeyValuePair<Vector3, Vector3>.ToString
	*/
}

// Namespace: System.Collections.Generic
