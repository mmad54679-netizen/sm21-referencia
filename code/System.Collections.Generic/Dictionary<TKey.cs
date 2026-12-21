// namespace: System.Collections.Generic
// kind: class
// source: dump.cs lines 114969-127551

public class Dictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IDictionary, ICollection, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair<TKey, TValue>>, ISerializable, IDeserializationCallback // TypeDefIndex: 1483
{
	// Fields
	private int[] buckets; // 0x0
	private Dictionary.Entry<TKey, TValue>[] entries; // 0x0
	private int count; // 0x0
	private int version; // 0x0
	private int freeList; // 0x0
	private int freeCount; // 0x0
	private IEqualityComparer<TKey> comparer; // 0x0
	private Dictionary.KeyCollection<TKey, TValue> keys; // 0x0
	private Dictionary.ValueCollection<TKey, TValue> values; // 0x0
	private object _syncRoot; // 0x0
	private const string VersionName = "Version";
	private const string HashSizeName = "HashSize";
	private const string KeyValuePairsName = "KeyValuePairs";
	private const string ComparerName = "Comparer";

	// Properties
	public int Count { get; }
	public Dictionary.KeyCollection<TKey, TValue> Keys { get; }
	private ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.Keys { get; }
	private IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Keys { get; }
	public Dictionary.ValueCollection<TKey, TValue> Values { get; }
	private ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.Values { get; }
	private IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Values { get; }
	public TValue Item { get; set; }
	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IsReadOnly { get; }
	private object System.Collections.ICollection.SyncRoot { get; }
	private bool System.Collections.IDictionary.IsReadOnly { get; }
	private ICollection System.Collections.IDictionary.Keys { get; }
	private ICollection System.Collections.IDictionary.Values { get; }
	private object System.Collections.IDictionary.Item { get; set; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x264E2A0 Offset: 0x264E2A0 VA: 0x264E2A0
	|-Dictionary<BalanceType, List<double>>..ctor
	|-Dictionary<ClubProfileScreen.ClubTabs, GameObject>..ctor
	|-Dictionary<ClubTransfersScreen.ClubTransfersTabs, GameObject>..ctor
	|-Dictionary<ConcernType, ConcernsTrigger>..ctor
	|-Dictionary<DebugDataTool.Tabs, string>..ctor
	|-Dictionary<FinanceScreen.FinanceTabs, GameObject>..ctor
	|-Dictionary<GraphDataFiller.DataType, GraphDataFiller.CategoryLoader>..ctor
	|-Dictionary<GraphDataFiller.VectorFormat, GraphDataFiller.VectorFormatData>..ctor
	|-Dictionary<GroupedGKAttributes, byte[]>..ctor
	|-Dictionary<GroupedOutfieldAttributes, byte[]>..ctor
	|-Dictionary<LeagueTableScreen.ViewOption, string>..ctor
	|-Dictionary<MatchReportScreen.MatchReportTabs, GameObject>..ctor
	|-Dictionary<MatchReportScreen.MatchReportTabs, Button>..ctor
	|-Dictionary<MenuSideBar.SecondSideBars, GameObject>..ctor
	|-Dictionary<PlayerCardType, GameObject>..ctor
	|-Dictionary<PlayerProfileContractScreen.ContractScreens, GameObject>..ctor
	|-Dictionary<PlayerProfileScreen.BonusActions, GameObject>..ctor
	|-Dictionary<PlayerProfileScreen.PlayerActions, GameObject>..ctor
	|-Dictionary<PlayerProfileScreen.PlayerTabs, GameObject>..ctor
	|-Dictionary<ScoutAssignmentTypes, ScoutAssignmentTypeDefaults>..ctor
	|-Dictionary<SeController.PitchPlayerType, Material>..ctor
	|-Dictionary<SquadReportController.SquadTab, GameObject>..ctor
	|-Dictionary<Int32Enum, object>..ctor
	|-Dictionary<Tactics.PlayerRoles, List<Vector2>>..ctor
	|-Dictionary<Tactics.TacticalPos, Tactics.PlayerRoles[]>..ctor
	|-Dictionary<AppStore, string>..ctor
	|-Dictionary<SystemLanguage, string>..ctor
	|-Dictionary<WorldNewsScreen.NewsFeedTabs, Transform>..ctor
	|
	|-RVA: 0x2769620 Offset: 0x2769620 VA: 0x2769620
	|-Dictionary<BalanceType, double>..ctor
	|-Dictionary<Int32Enum, double>..ctor
	|
	|-RVA: 0x21CBDBC Offset: 0x21CBDBC VA: 0x21CBDBC
	|-Dictionary<ChartSparseDataSource.KeyElement, double>..ctor
	|
	|-RVA: 0x21CF7F8 Offset: 0x21CF7F8 VA: 0x21CF7F8
	|-Dictionary<ChartItemIndex, BarChart.BarObject>..ctor
	|-Dictionary<ChartItemIndex, object>..ctor
	|
	|-RVA: 0x272EB4C Offset: 0x272EB4C VA: 0x272EB4C
	|-Dictionary<ChartDataItemBase, int>..ctor
	|-Dictionary<CinemachineVirtualCameraBase, int>..ctor
	|-Dictionary<ParameterExpression, int>..ctor
	|-Dictionary<object, int>..ctor
	|-Dictionary<string, int>..ctor
	|-Dictionary<XmlQualifiedName, int>..ctor
	|-Dictionary<Graphic, int>..ctor
	|-Dictionary<ICanvasElement, int>..ctor
	|-Dictionary<IClipper, int>..ctor
	|
	|-RVA: 0x282F878 Offset: 0x282F878 VA: 0x282F878
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x2735FF4 Offset: 0x2735FF4 VA: 0x2735FF4
	|-Dictionary<CinemachineVirtualCameraBase, CinemachineCore.UpdateStatus>..ctor
	|-Dictionary<ICinemachineCamera, object>..ctor
	|-Dictionary<FirebaseAuth, PhoneAuthProvider>..ctor
	|-Dictionary<CType, NullableType>..ctor
	|-Dictionary<CType, PointerType>..ctor
	|-Dictionary<ExprCall, Expression>..ctor
	|-Dictionary<SYMTBL.Key, Symbol>..ctor
	|-Dictionary<TypeParameterSymbol, TypeParameterType>..ctor
	|-Dictionary<Name, ErrorType>..ctor
	|-Dictionary<ObiDistanceField, ObiDistanceFieldHandle>..ctor
	|-Dictionary<Action, LinkedListNode<Action>>..ctor
	|-Dictionary<DataTable, List<DataTable>>..ctor
	|-Dictionary<ParameterExpression, LocalVariable>..ctor
	|-Dictionary<object, object>..ctor
	|-Dictionary<Assembly, Type[]>..ctor
	|-Dictionary<FieldInfo, Instruction>..ctor
	|-Dictionary<string, BillboardText>..ctor
	|-Dictionary<string, Cache>..ctor
	|-Dictionary<string, CareerEntryList>..ctor
	|-Dictionary<string, BaseScrollableCategoryData>..ctor
	|-Dictionary<string, CanvasCandleChart.CategoryObject>..ctor
	|-Dictionary<string, GraphChart.CategoryObject>..ctor
	|-Dictionary<string, MixedSeriesData.CategoryChartView>..ctor
	|-Dictionary<string, PieChart.PieObject>..ctor
	|-Dictionary<string, ES2AutoSave>..ctor
	|-Dictionary<string, ES2CachedFile>..ctor
	|-Dictionary<string, FirebaseUser>..ctor
	|-Dictionary<string, FirebaseApp>..ctor
	|-Dictionary<string, Fixture>..ctor
	|-Dictionary<string, GraphAnimation.InnerAnimation>..ctor
	|-Dictionary<string, ReflectionMember>..ctor
	|-Dictionary<string, TableMapping>..ctor
	|-Dictionary<string, SeasonHistory>..ctor
	|-Dictionary<string, SeasonStatsContainer>..ctor
	|-Dictionary<string, JSONNode>..ctor
	|-Dictionary<string, Dictionary<int, BillboardText>>..ctor
	|-Dictionary<string, Dictionary<string, object>>..ctor
	|-Dictionary<string, List<BillboardText>>..ctor
	|-Dictionary<string, List<double>>..ctor
	|-Dictionary<string, List<string>>..ctor
	|-Dictionary<string, DataColumn>..ctor
	|-Dictionary<string, CultureInfo>..ctor
	|-Dictionary<string, ZipArchiveEntry>..ctor
	|-Dictionary<string, int[]>..ctor
	|-Dictionary<string, LocalDataStoreSlot>..ctor
	|-Dictionary<string, WebConnectionGroup>..ctor
	|-Dictionary<string, object>..ctor
	|-Dictionary<string, ResourceSet>..ctor
	|-Dictionary<string, string>..ctor
	|-Dictionary<string, Tuple<Guid, string>>..ctor
	|-Dictionary<string, Type>..ctor
	|-Dictionary<string, DtdParser.UndeclaredNotation>..ctor
	|-Dictionary<string, SchemaNotation>..ctor
	|-Dictionary<string, JSONNode>..ctor
	|-Dictionary<string, Color32[]>..ctor
	|-Dictionary<string, GameObject>..ctor
	|-Dictionary<string, Material>..ctor
	|-Dictionary<string, Sprite>..ctor
	|-Dictionary<string, Transform>..ctor
	|-Dictionary<string, WeatherStaticData.WeatherPattern>..ctor
	|-Dictionary<string, cSquad.cPendingRes>..ctor
	|-Dictionary<string, cSquad>..ctor
	|-Dictionary<string, cTeam>..ctor
	|-Dictionary<string, cTeamState>..ctor
	|-Dictionary<string, cTeamStats>..ctor
	|-Dictionary<IAsyncLocal, object>..ctor
	|-Dictionary<Thread, StackTrace>..ctor
	|-Dictionary<Type, ES2Type>..ctor
	|-Dictionary<Type, AttributeUsageAttribute>..ctor
	|-Dictionary<Type, DelegateHelpers.TypeInfo>..ctor
	|-Dictionary<Type, object>..ctor
	|-Dictionary<Type, TypeInformation>..ctor
	|-Dictionary<Type, IStoreConfiguration>..ctor
	|-Dictionary<Type, IStoreExtension>..ctor
	|-Dictionary<Type, VolumeComponent>..ctor
	|-Dictionary<Type, TrackBindingTypeAttribute>..ctor
	|-Dictionary<Type, Transform>..ctor
	|-Dictionary<IDtdEntityInfo, IDtdEntityInfo>..ctor
	|-Dictionary<XmlQualifiedName, SchemaAttDef>..ctor
	|-Dictionary<XmlQualifiedName, SchemaElementDecl>..ctor
	|-Dictionary<XmlQualifiedName, SchemaEntity>..ctor
	|-Dictionary<XmlQualifiedName, XmlSchemaObject>..ctor
	|-Dictionary<XmlQualifiedName, XmlQualifiedName>..ctor
	|-Dictionary<AnimationClip, List<CinemachineStateDrivenCamera.HashPair>>..ctor
	|-Dictionary<Camera, HashSet<Action<RenderTargetIdentifier, CommandBuffer>>>..ctor
	|-Dictionary<Canvas, IndexedSet<Graphic>>..ctor
	|-Dictionary<EdgeCollider2D, ObiEdgeMeshHandle>..ctor
	|-Dictionary<Font, HashSet<Text>>..ctor
	|-Dictionary<Mesh, ObiTriangleMeshHandle>..ctor
	|-Dictionary<TerrainData, ObiHeightFieldHandle>..ctor
	|-Dictionary<Transform, UpdateTracker.UpdateStatus>..ctor
	|-Dictionary<Transform, ES2AutoSave>..ctor
	|-Dictionary<cPlayer, Transform>..ctor
	|
	|-RVA: 0x2765CF0 Offset: 0x2765CF0 VA: 0x2765CF0
	|-Dictionary<ClubTransfersScreen.ClubTransfersTabs, bool>..ctor
	|-Dictionary<Int32Enum, bool>..ctor
	|-Dictionary<GraphicsFormat, bool>..ctor
	|-Dictionary<RenderTextureFormat, bool>..ctor
	|
	|-RVA: 0x28333EC Offset: 0x28333EC VA: 0x28333EC
	|-Dictionary<CompStatsInfo, CompetitionStatsContainer>..ctor
	|-Dictionary<CompStatsInfo, object>..ctor
	|
	|-RVA: 0x2770918 Offset: 0x2770918 VA: 0x2770918
	|-Dictionary<Types.ParticipantStatus, Participant.ParticipantStatus>..ctor
	|-Dictionary<Int32Enum, Int32Enum>..ctor
	|
	|-RVA: 0x2836D70 Offset: 0x2836D70 VA: 0x2836D70
	|-Dictionary<XPathNodeRef, XPathNodeRef>..ctor
	|
	|-RVA: 0x283A850 Offset: 0x283A850 VA: 0x283A850
	|-Dictionary<BSYMMGR.TypeArrayKey, TypeArray>..ctor
	|-Dictionary<BSYMMGR.TypeArrayKey, object>..ctor
	|
	|-RVA: 0x283E220 Offset: 0x283E220 VA: 0x283E220
	|-Dictionary<KeyPair<AggregateSymbol, Name>, AggregateType>..ctor
	|-Dictionary<KeyPair<CType, Name>, ArrayType>..ctor
	|-Dictionary<KeyPair<CType, Name>, ParameterModifierType>..ctor
	|-Dictionary<KeyPair<object, object>, object>..ctor
	|
	|-RVA: 0x276D020 Offset: 0x276D020 VA: 0x276D020
	|-Dictionary<RGYBCompatibility, int>..ctor
	|-Dictionary<ScoutStartAssignmentModal.ScoutAssignmentParameter, int>..ctor
	|-Dictionary<Int32Enum, int>..ctor
	|-Dictionary<Training.TrainingSession, int>..ctor
	|-Dictionary<ePlayerSquadStatus, int>..ctor
	|
	|-RVA: 0x2841BF0 Offset: 0x2841BF0 VA: 0x2841BF0
	|-Dictionary<byte, CupWeekNumInfo>..ctor
	|
	|-RVA: 0x28455AC Offset: 0x28455AC VA: 0x28455AC
	|-Dictionary<byte, bool>..ctor
	|
	|-RVA: 0x26E66F8 Offset: 0x26E66F8 VA: 0x26E66F8
	|-Dictionary<byte, byte>..ctor
	|
	|-RVA: 0x26ED9B4 Offset: 0x26ED9B4 VA: 0x26ED9B4
	|-Dictionary<byte, byte[,][]>..ctor
	|-Dictionary<byte, List<string>>..ctor
	|-Dictionary<byte, object>..ctor
	|-Dictionary<byte, string>..ctor
	|
	|-RVA: 0x26EA0AC Offset: 0x26EA0AC VA: 0x26EA0AC
	|-Dictionary<byte, int>..ctor
	|
	|-RVA: 0x26F1348 Offset: 0x26F1348 VA: 0x26F1348
	|-Dictionary<byte, float>..ctor
	|
	|-RVA: 0x26F4C5C Offset: 0x26F4C5C VA: 0x26F4C5C
	|-Dictionary<KeyValuePair<object, object>, object>..ctor
	|
	|-RVA: 0x26F862C Offset: 0x26F862C VA: 0x26F862C
	|-Dictionary<DateTime, int>..ctor
	|
	|-RVA: 0x26FC02C Offset: 0x26FC02C VA: 0x26FC02C
	|-Dictionary<double, object>..ctor
	|-Dictionary<double, string>..ctor
	|
	|-RVA: 0x26FF9A4 Offset: 0x26FF9A4 VA: 0x26FF9A4
	|-Dictionary<Guid, MonoTlsProvider>..ctor
	|-Dictionary<Guid, object>..ctor
	|
	|-RVA: 0x2783974 Offset: 0x2783974 VA: 0x2783974
	|-Dictionary<short, CareerEntry>..ctor
	|-Dictionary<short, Club>..ctor
	|-Dictionary<short, IntValueCache>..ctor
	|-Dictionary<short, LeagueTableScreen.DetailedStat>..ctor
	|-Dictionary<short, ListInt>..ctor
	|-Dictionary<short, PlayerSquad>..ctor
	|-Dictionary<short, PromoAdvertInteraction>..ctor
	|-Dictionary<short, SquadProfile>..ctor
	|-Dictionary<short, StadiumStaticData.StadiumBuilding>..ctor
	|-Dictionary<short, StatContainer>..ctor
	|-Dictionary<short, List<short>>..ctor
	|-Dictionary<short, List<int>>..ctor
	|-Dictionary<short, List<string>>..ctor
	|-Dictionary<short, List<TransferWindow>>..ctor
	|-Dictionary<short, object>..ctor
	|-Dictionary<short, string>..ctor
	|-Dictionary<short, TrophyList>..ctor
	|
	|-RVA: 0x2775210 Offset: 0x2775210 VA: 0x2775210
	|-Dictionary<short, byte>..ctor
	|
	|-RVA: 0x2778BC4 Offset: 0x2778BC4 VA: 0x2778BC4
	|-Dictionary<short, DateTime>..ctor
	|
	|-RVA: 0x277C5C0 Offset: 0x277C5C0 VA: 0x277C5C0
	|-Dictionary<short, double>..ctor
	|
	|-RVA: 0x277FFC0 Offset: 0x277FFC0 VA: 0x277FFC0
	|-Dictionary<short, short>..ctor
	|
	|-RVA: 0x2787308 Offset: 0x2787308 VA: 0x2787308
	|-Dictionary<short, float>..ctor
	|
	|-RVA: 0x275AF74 Offset: 0x275AF74 VA: 0x275AF74
	|-Dictionary<int, ArrayInt>..ctor
	|-Dictionary<int, Association>..ctor
	|-Dictionary<int, AssociationSeasonLogList>..ctor
	|-Dictionary<int, AwardsContainer>..ctor
	|-Dictionary<int, BestPlayer>..ctor
	|-Dictionary<int, Club>..ctor
	|-Dictionary<int, CoachReport>..ctor
	|-Dictionary<int, ContinentalComp>..ctor
	|-Dictionary<int, CountryData>..ctor
	|-Dictionary<int, CupData>..ctor
	|-Dictionary<int, CustomFormation>..ctor
	|-Dictionary<int, FacilityTree>..ctor
	|-Dictionary<int, Future_Credential.Action>..ctor
	|-Dictionary<int, Future_FetchProvidersResult.Action>..ctor
	|-Dictionary<int, Future_SignInResult.Action>..ctor
	|-Dictionary<int, Future_User.Action>..ctor
	|-Dictionary<int, PhoneAuthProvider.PhoneAuthDelegates>..ctor
	|-Dictionary<int, FutureString.Action>..ctor
	|-Dictionary<int, FutureVoid.Action>..ctor
	|-Dictionary<int, FormationHelper>..ctor
	|-Dictionary<int, FreeAgent>..ctor
	|-Dictionary<int, InjuredPlayer>..ctor
	|-Dictionary<int, LeagueData>..ctor
	|-Dictionary<int, LeagueFinances>..ctor
	|-Dictionary<int, ListInt>..ctor
	|-Dictionary<int, ManagedAttributesList>..ctor
	|-Dictionary<int, ManagedRatingList>..ctor
	|-Dictionary<int, ManagerData>..ctor
	|-Dictionary<int, ManagerLevelReward>..ctor
	|-Dictionary<int, MatchBanHistoryArray>..ctor
	|-Dictionary<int, MatchReportPlayer>..ctor
	|-Dictionary<int, PlayerCareerStats>..ctor
	|-Dictionary<int, PlayerData>..ctor
	|-Dictionary<int, PlayerForBestTeamList>..ctor
	|-Dictionary<int, PlayerShortlist>..ctor
	|-Dictionary<int, PlayerStatusInfo>..ctor
	|-Dictionary<int, PlayerTrainingAttributeReportList>..ctor
	|-Dictionary<int, SaveMetadata>..ctor
	|-Dictionary<int, Scout>..ctor
	|-Dictionary<int, ScoutedAttributesPlayer>..ctor
	|-Dictionary<int, SeFixtureInfo.SePlayerInfo>..ctor
	|-Dictionary<int, StadiumBuildTimes>..ctor
	|-Dictionary<int, StadiumCapacities>..ctor
	|-Dictionary<int, StadiumData>..ctor
	|-Dictionary<int, Staff>..ctor
	|-Dictionary<int, StatContainer>..ctor
	|-Dictionary<int, byte[]>..ctor
	|-Dictionary<int, Dictionary<string, string>>..ctor
	|-Dictionary<int, List<FixtureSet>>..ctor
	|-Dictionary<int, List<InjuredPlayer>>..ctor
	|-Dictionary<int, List<short>>..ctor
	|-Dictionary<int, List<int>>..ctor
	|-Dictionary<int, List<float>>..ctor
	|-Dictionary<int, List<string>>..ctor
	|-Dictionary<int, List<WeakReference>>..ctor
	|-Dictionary<int, List<Volume>>..ctor
	|-Dictionary<int, Stack<RTHandle>>..ctor
	|-Dictionary<int, double[]>..ctor
	|-Dictionary<int, CultureInfo>..ctor
	|-Dictionary<int, int[]>..ctor
	|-Dictionary<int, object>..ctor
	|-Dictionary<int, float[]>..ctor
	|-Dictionary<int, string>..ctor
	|-Dictionary<int, string[]>..ctor
	|-Dictionary<int, ManualResetEvent>..ctor
	|-Dictionary<int, Task>..ctor
	|-Dictionary<int, Tuple<int, int>>..ctor
	|-Dictionary<int, TMP_ColorGradient>..ctor
	|-Dictionary<int, TMP_FontAsset>..ctor
	|-Dictionary<int, TMP_SpriteAsset>..ctor
	|-Dictionary<int, TMP_Style>..ctor
	|-Dictionary<int, TrainingPlayer>..ctor
	|-Dictionary<int, Transfer>..ctor
	|-Dictionary<int, PointerEventData>..ctor
	|-Dictionary<int, TerrainUtility.TerrainMap>..ctor
	|-Dictionary<int, GUILayoutUtility.LayoutCache>..ctor
	|-Dictionary<int, GameObject>..ctor
	|-Dictionary<int, Material>..ctor
	|-Dictionary<int, RTHandle[]>..ctor
	|-Dictionary<int, Sprite>..ctor
	|-Dictionary<int, Transform>..ctor
	|-Dictionary<int, Dropdown>..ctor
	|-Dictionary<int, Slider>..ctor
	|-Dictionary<int, Text>..ctor
	|-Dictionary<int, Toggle>..ctor
	|-Dictionary<int, WeeklyActivity>..ctor
	|-Dictionary<int, YouthPredictedRatings>..ctor
	|-Dictionary<int, cCollisionPair>..ctor
	|-Dictionary<int, cInjuries.cInjuredPart>..ctor
	|-Dictionary<int, cPlayer>..ctor
	|-Dictionary<int, v3d>..ctor
	|
	|-RVA: 0x278AC1C Offset: 0x278AC1C VA: 0x278AC1C
	|-Dictionary<int, bool>..ctor
	|
	|-RVA: 0x278E54C Offset: 0x278E54C VA: 0x278E54C
	|-Dictionary<int, byte>..ctor
	|
	|-RVA: 0x273A9CC Offset: 0x273A9CC VA: 0x273A9CC
	|-Dictionary<int, char>..ctor
	|
	|-RVA: 0x273E2D0 Offset: 0x273E2D0 VA: 0x273E2D0
	|-Dictionary<int, KeyValuePair<object, float>>..ctor
	|-Dictionary<int, KeyValuePair<string, float>>..ctor
	|
	|-RVA: 0x2741C8C Offset: 0x2741C8C VA: 0x2741C8C
	|-Dictionary<int, DateTime>..ctor
	|
	|-RVA: 0x2745688 Offset: 0x2745688 VA: 0x2745688
	|-Dictionary<int, double>..ctor
	|
	|-RVA: 0x2749088 Offset: 0x2749088 VA: 0x2749088
	|-Dictionary<int, short>..ctor
	|
	|-RVA: 0x274C98C Offset: 0x274C98C VA: 0x274C98C
	|-Dictionary<int, int>..ctor
	|
	|-RVA: 0x2750284 Offset: 0x2750284 VA: 0x2750284
	|-Dictionary<int, Int32Enum>..ctor
	|-Dictionary<int, ePlayerSquadStatus>..ctor
	|
	|-RVA: 0x2753B7C Offset: 0x2753B7C VA: 0x2753B7C
	|-Dictionary<int, long>..ctor
	|
	|-RVA: 0x2757578 Offset: 0x2757578 VA: 0x2757578
	|-Dictionary<int, IntPtr>..ctor
	|
	|-RVA: 0x275E908 Offset: 0x275E908 VA: 0x275E908
	|-Dictionary<int, float>..ctor
	|
	|-RVA: 0x276221C Offset: 0x276221C VA: 0x276221C
	|-Dictionary<int, Vector3>..ctor
	|
	|-RVA: 0x2651C34 Offset: 0x2651C34 VA: 0x2651C34
	|-Dictionary<Int32Enum, float>..ctor
	|-Dictionary<cSoccerEngine.backgroundFlourishTypes, float>..ctor
	|-Dictionary<cSoccerEngine.celebTypes, float>..ctor
	|-Dictionary<cSoccerEngine.flourishTypes, float>..ctor
	|
	|-RVA: 0x2655548 Offset: 0x2655548 VA: 0x2655548
	|-Dictionary<long, object>..ctor
	|-Dictionary<long, TMP_GlyphPairAdjustmentRecord>..ctor
	|-Dictionary<long, TMP_MaterialManager.FallbackMaterial>..ctor
	|
	|-RVA: 0x2658ECC Offset: 0x2658ECC VA: 0x2658ECC
	|-Dictionary<IntPtr, FirebaseAuth>..ctor
	|-Dictionary<IntPtr, FirebaseApp>..ctor
	|-Dictionary<IntPtr, object>..ctor
	|
	|-RVA: 0x265C850 Offset: 0x265C850 VA: 0x265C850
	|-Dictionary<object, ES2Header>..ctor
	|-Dictionary<string, ES2Header>..ctor
	|
	|-RVA: 0x2660618 Offset: 0x2660618 VA: 0x2660618
	|-Dictionary<object, ES2Tag>..ctor
	|-Dictionary<string, ES2Tag>..ctor
	|
	|-RVA: 0x2664410 Offset: 0x2664410 VA: 0x2664410
	|-Dictionary<object, XPathNodeRef>..ctor
	|
	|-RVA: 0x2667E2C Offset: 0x2667E2C VA: 0x2667E2C
	|-Dictionary<object, SQLiteConnection.IndexInfo>..ctor
	|-Dictionary<string, SQLiteConnection.IndexInfo>..ctor
	|
	|-RVA: 0x271C7BC Offset: 0x271C7BC VA: 0x271C7BC
	|-Dictionary<object, bool>..ctor
	|-Dictionary<string, bool>..ctor
	|-Dictionary<Tuple<Assembly, Assembly>, bool>..ctor
	|
	|-RVA: 0x2720238 Offset: 0x2720238 VA: 0x2720238
	|-Dictionary<object, byte>..ctor
	|-Dictionary<string, byte>..ctor
	|
	|-RVA: 0x2723C8C Offset: 0x2723C8C VA: 0x2723C8C
	|-Dictionary<object, Decimal>..ctor
	|-Dictionary<string, Decimal>..ctor
	|
	|-RVA: 0x27276A8 Offset: 0x27276A8 VA: 0x27276A8
	|-Dictionary<object, double>..ctor
	|-Dictionary<string, double>..ctor
	|
	|-RVA: 0x272B0F8 Offset: 0x272B0F8 VA: 0x272B0F8
	|-Dictionary<object, short>..ctor
	|-Dictionary<string, short>..ctor
	|
	|-RVA: 0x27325A0 Offset: 0x27325A0 VA: 0x27325A0
	|-Dictionary<object, Int32Enum>..ctor
	|-Dictionary<string, MatchOutcome.ParticipantResult>..ctor
	|-Dictionary<Type, ReadType>..ctor
	|-Dictionary<Type, PrimitiveTypeCode>..ctor
	|-Dictionary<Event, TextEditor.TextEditOp>..ctor
	|
	|-RVA: 0x26A17F0 Offset: 0x26A17F0 VA: 0x26A17F0
	|-Dictionary<object, ResourceLocator>..ctor
	|
	|-RVA: 0x26A520C Offset: 0x26A520C VA: 0x26A520C
	|-Dictionary<object, float>..ctor
	|-Dictionary<string, float>..ctor
	|-Dictionary<Object, float>..ctor
	|
	|-RVA: 0x26A8C60 Offset: 0x26A8C60 VA: 0x26A8C60
	|-Dictionary<object, uint>..ctor
	|-Dictionary<string, uint>..ctor
	|
	|-RVA: 0x26AC6B4 Offset: 0x26AC6B4 VA: 0x26AC6B4
	|-Dictionary<object, UInt32Enum>..ctor
	|
	|-RVA: 0x26B0108 Offset: 0x26B0108 VA: 0x26B0108
	|-Dictionary<object, Playable>..ctor
	|-Dictionary<TrackAsset, Playable>..ctor
	|
	|-RVA: 0x26B3B24 Offset: 0x26B3B24 VA: 0x26B3B24
	|-Dictionary<HandleRef, BaseReferenceHolder>..ctor
	|-Dictionary<HandleRef, object>..ctor
	|
	|-RVA: 0x26B74F4 Offset: 0x26B74F4 VA: 0x26B74F4
	|-Dictionary<float, int>..ctor
	|
	|-RVA: 0x26BAE14 Offset: 0x26BAE14 VA: 0x26BAE14
	|-Dictionary<uint, int>..ctor
	|
	|-RVA: 0x285B6A4 Offset: 0x285B6A4 VA: 0x285B6A4
	|-Dictionary<uint, object>..ctor
	|-Dictionary<uint, TMP_Character>..ctor
	|-Dictionary<uint, Glyph>..ctor
	|
	|-RVA: 0x285F038 Offset: 0x285F038 VA: 0x285F038
	|-Dictionary<ValueTuple<object, int>, object>..ctor
	|-Dictionary<ValueTuple<Type, int>, Stack<object>>..ctor
	|
	|-RVA: 0x2862A08 Offset: 0x2862A08 VA: 0x2862A08
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>..ctor
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, Terrain>..ctor
	|
	|-RVA: 0x286638C Offset: 0x286638C VA: 0x286638C
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>..ctor
	|
	|-RVA: 0x286A100 Offset: 0x286A100 VA: 0x286A100
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>..ctor
	|
	|-RVA: 0x286DF78 Offset: 0x286DF78 VA: 0x286DF78
	|-Dictionary<Vector3, Vector3>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(int capacity) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CBDE8 Offset: 0x21CBDE8 VA: 0x21CBDE8
	|-Dictionary<ChartSparseDataSource.KeyElement, double>..ctor
	|
	|-RVA: 0x21CF824 Offset: 0x21CF824 VA: 0x21CF824
	|-Dictionary<ChartItemIndex, object>..ctor
	|
	|-RVA: 0x282F8A4 Offset: 0x282F8A4 VA: 0x282F8A4
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x2833418 Offset: 0x2833418 VA: 0x2833418
	|-Dictionary<CompStatsInfo, object>..ctor
	|
	|-RVA: 0x2836D9C Offset: 0x2836D9C VA: 0x2836D9C
	|-Dictionary<XPathNodeRef, XPathNodeRef>..ctor
	|
	|-RVA: 0x283A87C Offset: 0x283A87C VA: 0x283A87C
	|-Dictionary<BSYMMGR.TypeArrayKey, object>..ctor
	|
	|-RVA: 0x283E24C Offset: 0x283E24C VA: 0x283E24C
	|-Dictionary<KeyPair<object, object>, object>..ctor
	|
	|-RVA: 0x2736020 Offset: 0x2736020 VA: 0x2736020
	|-Dictionary<Name, string>..ctor
	|-Dictionary<object, object>..ctor
	|-Dictionary<string, PropertyDescriptor>..ctor
	|-Dictionary<string, string>..ctor
	|-Dictionary<string, UriParser>..ctor
	|-Dictionary<Type, MonoCustomAttrs.AttributeInfo>..ctor
	|
	|-RVA: 0x2841C1C Offset: 0x2841C1C VA: 0x2841C1C
	|-Dictionary<byte, CupWeekNumInfo>..ctor
	|
	|-RVA: 0x28455D8 Offset: 0x28455D8 VA: 0x28455D8
	|-Dictionary<byte, bool>..ctor
	|
	|-RVA: 0x26E6724 Offset: 0x26E6724 VA: 0x26E6724
	|-Dictionary<byte, byte>..ctor
	|
	|-RVA: 0x26EA0D8 Offset: 0x26EA0D8 VA: 0x26EA0D8
	|-Dictionary<byte, int>..ctor
	|
	|-RVA: 0x26ED9E0 Offset: 0x26ED9E0 VA: 0x26ED9E0
	|-Dictionary<byte, object>..ctor
	|
	|-RVA: 0x26F1374 Offset: 0x26F1374 VA: 0x26F1374
	|-Dictionary<byte, float>..ctor
	|
	|-RVA: 0x26F4C88 Offset: 0x26F4C88 VA: 0x26F4C88
	|-Dictionary<KeyValuePair<object, object>, object>..ctor
	|
	|-RVA: 0x26F8658 Offset: 0x26F8658 VA: 0x26F8658
	|-Dictionary<DateTime, int>..ctor
	|
	|-RVA: 0x26FC058 Offset: 0x26FC058 VA: 0x26FC058
	|-Dictionary<double, object>..ctor
	|
	|-RVA: 0x26FF9D0 Offset: 0x26FF9D0 VA: 0x26FF9D0
	|-Dictionary<Guid, object>..ctor
	|
	|-RVA: 0x277523C Offset: 0x277523C VA: 0x277523C
	|-Dictionary<short, byte>..ctor
	|
	|-RVA: 0x2778BF0 Offset: 0x2778BF0 VA: 0x2778BF0
	|-Dictionary<short, DateTime>..ctor
	|
	|-RVA: 0x277C5EC Offset: 0x277C5EC VA: 0x277C5EC
	|-Dictionary<short, double>..ctor
	|
	|-RVA: 0x277FFEC Offset: 0x277FFEC VA: 0x277FFEC
	|-Dictionary<short, short>..ctor
	|
	|-RVA: 0x27839A0 Offset: 0x27839A0 VA: 0x27839A0
	|-Dictionary<short, object>..ctor
	|
	|-RVA: 0x2787334 Offset: 0x2787334 VA: 0x2787334
	|-Dictionary<short, float>..ctor
	|
	|-RVA: 0x278AC48 Offset: 0x278AC48 VA: 0x278AC48
	|-Dictionary<int, bool>..ctor
	|
	|-RVA: 0x278E578 Offset: 0x278E578 VA: 0x278E578
	|-Dictionary<int, byte>..ctor
	|
	|-RVA: 0x273A9F8 Offset: 0x273A9F8 VA: 0x273A9F8
	|-Dictionary<int, char>..ctor
	|
	|-RVA: 0x273E2FC Offset: 0x273E2FC VA: 0x273E2FC
	|-Dictionary<int, KeyValuePair<object, float>>..ctor
	|
	|-RVA: 0x2741CB8 Offset: 0x2741CB8 VA: 0x2741CB8
	|-Dictionary<int, DateTime>..ctor
	|
	|-RVA: 0x27456B4 Offset: 0x27456B4 VA: 0x27456B4
	|-Dictionary<int, double>..ctor
	|
	|-RVA: 0x27490B4 Offset: 0x27490B4 VA: 0x27490B4
	|-Dictionary<int, short>..ctor
	|
	|-RVA: 0x274C9B8 Offset: 0x274C9B8 VA: 0x274C9B8
	|-Dictionary<int, int>..ctor
	|
	|-RVA: 0x27502B0 Offset: 0x27502B0 VA: 0x27502B0
	|-Dictionary<int, Int32Enum>..ctor
	|
	|-RVA: 0x2753BA8 Offset: 0x2753BA8 VA: 0x2753BA8
	|-Dictionary<int, long>..ctor
	|
	|-RVA: 0x27575A4 Offset: 0x27575A4 VA: 0x27575A4
	|-Dictionary<int, IntPtr>..ctor
	|
	|-RVA: 0x275AFA0 Offset: 0x275AFA0 VA: 0x275AFA0
	|-Dictionary<int, object>..ctor
	|-Dictionary<int, TimeType>..ctor
	|
	|-RVA: 0x275E934 Offset: 0x275E934 VA: 0x275E934
	|-Dictionary<int, float>..ctor
	|
	|-RVA: 0x2762248 Offset: 0x2762248 VA: 0x2762248
	|-Dictionary<int, Vector3>..ctor
	|
	|-RVA: 0x2765D1C Offset: 0x2765D1C VA: 0x2765D1C
	|-Dictionary<Int32Enum, bool>..ctor
	|
	|-RVA: 0x276964C Offset: 0x276964C VA: 0x276964C
	|-Dictionary<Int32Enum, double>..ctor
	|
	|-RVA: 0x276D04C Offset: 0x276D04C VA: 0x276D04C
	|-Dictionary<Int32Enum, int>..ctor
	|
	|-RVA: 0x2770944 Offset: 0x2770944 VA: 0x2770944
	|-Dictionary<Int32Enum, Int32Enum>..ctor
	|
	|-RVA: 0x264E2CC Offset: 0x264E2CC VA: 0x264E2CC
	|-Dictionary<Int32Enum, object>..ctor
	|
	|-RVA: 0x2651C60 Offset: 0x2651C60 VA: 0x2651C60
	|-Dictionary<Int32Enum, float>..ctor
	|
	|-RVA: 0x2655574 Offset: 0x2655574 VA: 0x2655574
	|-Dictionary<long, object>..ctor
	|
	|-RVA: 0x2658EF8 Offset: 0x2658EF8 VA: 0x2658EF8
	|-Dictionary<IntPtr, object>..ctor
	|
	|-RVA: 0x265C87C Offset: 0x265C87C VA: 0x265C87C
	|-Dictionary<object, ES2Header>..ctor
	|
	|-RVA: 0x2660644 Offset: 0x2660644 VA: 0x2660644
	|-Dictionary<object, ES2Tag>..ctor
	|
	|-RVA: 0x266443C Offset: 0x266443C VA: 0x266443C
	|-Dictionary<object, XPathNodeRef>..ctor
	|
	|-RVA: 0x2667E58 Offset: 0x2667E58 VA: 0x2667E58
	|-Dictionary<object, SQLiteConnection.IndexInfo>..ctor
	|
	|-RVA: 0x271C7E8 Offset: 0x271C7E8 VA: 0x271C7E8
	|-Dictionary<object, bool>..ctor
	|
	|-RVA: 0x2720264 Offset: 0x2720264 VA: 0x2720264
	|-Dictionary<object, byte>..ctor
	|
	|-RVA: 0x2723CB8 Offset: 0x2723CB8 VA: 0x2723CB8
	|-Dictionary<object, Decimal>..ctor
	|
	|-RVA: 0x27276D4 Offset: 0x27276D4 VA: 0x27276D4
	|-Dictionary<object, double>..ctor
	|
	|-RVA: 0x272B124 Offset: 0x272B124 VA: 0x272B124
	|-Dictionary<object, short>..ctor
	|
	|-RVA: 0x272EB78 Offset: 0x272EB78 VA: 0x272EB78
	|-Dictionary<object, int>..ctor
	|-Dictionary<string, int>..ctor
	|
	|-RVA: 0x27325CC Offset: 0x27325CC VA: 0x27325CC
	|-Dictionary<object, Int32Enum>..ctor
	|
	|-RVA: 0x26A181C Offset: 0x26A181C VA: 0x26A181C
	|-Dictionary<object, ResourceLocator>..ctor
	|
	|-RVA: 0x26A5238 Offset: 0x26A5238 VA: 0x26A5238
	|-Dictionary<object, float>..ctor
	|
	|-RVA: 0x26A8C8C Offset: 0x26A8C8C VA: 0x26A8C8C
	|-Dictionary<object, uint>..ctor
	|
	|-RVA: 0x26AC6E0 Offset: 0x26AC6E0 VA: 0x26AC6E0
	|-Dictionary<object, UInt32Enum>..ctor
	|-Dictionary<string, PredefinedType>..ctor
	|
	|-RVA: 0x26B0134 Offset: 0x26B0134 VA: 0x26B0134
	|-Dictionary<object, Playable>..ctor
	|
	|-RVA: 0x26B3B50 Offset: 0x26B3B50 VA: 0x26B3B50
	|-Dictionary<HandleRef, object>..ctor
	|
	|-RVA: 0x26B7520 Offset: 0x26B7520 VA: 0x26B7520
	|-Dictionary<float, int>..ctor
	|
	|-RVA: 0x26BAE40 Offset: 0x26BAE40 VA: 0x26BAE40
	|-Dictionary<uint, int>..ctor
	|
	|-RVA: 0x285B6D0 Offset: 0x285B6D0 VA: 0x285B6D0
	|-Dictionary<uint, object>..ctor
	|
	|-RVA: 0x285F064 Offset: 0x285F064 VA: 0x285F064
	|-Dictionary<ValueTuple<object, int>, object>..ctor
	|
	|-RVA: 0x2862A34 Offset: 0x2862A34 VA: 0x2862A34
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>..ctor
	|
	|-RVA: 0x28663B8 Offset: 0x28663B8 VA: 0x28663B8
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>..ctor
	|
	|-RVA: 0x286A12C Offset: 0x286A12C VA: 0x286A12C
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>..ctor
	|
	|-RVA: 0x286DFA4 Offset: 0x286DFA4 VA: 0x286DFA4
	|-Dictionary<Vector3, Vector3>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(IEqualityComparer<TKey> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CBE10 Offset: 0x21CBE10 VA: 0x21CBE10
	|-Dictionary<ChartSparseDataSource.KeyElement, double>..ctor
	|
	|-RVA: 0x21CF84C Offset: 0x21CF84C VA: 0x21CF84C
	|-Dictionary<ChartItemIndex, object>..ctor
	|
	|-RVA: 0x282F8CC Offset: 0x282F8CC VA: 0x282F8CC
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>..ctor
	|-Dictionary<DoubleVector3, KeyValuePair<string, string>>..ctor
	|
	|-RVA: 0x2833440 Offset: 0x2833440 VA: 0x2833440
	|-Dictionary<CompStatsInfo, object>..ctor
	|
	|-RVA: 0x2836DC4 Offset: 0x2836DC4 VA: 0x2836DC4
	|-Dictionary<XPathNodeRef, XPathNodeRef>..ctor
	|
	|-RVA: 0x283A8A4 Offset: 0x283A8A4 VA: 0x283A8A4
	|-Dictionary<BSYMMGR.TypeArrayKey, object>..ctor
	|
	|-RVA: 0x283E274 Offset: 0x283E274 VA: 0x283E274
	|-Dictionary<KeyPair<object, object>, object>..ctor
	|
	|-RVA: 0x2841C44 Offset: 0x2841C44 VA: 0x2841C44
	|-Dictionary<byte, CupWeekNumInfo>..ctor
	|
	|-RVA: 0x2845600 Offset: 0x2845600 VA: 0x2845600
	|-Dictionary<byte, bool>..ctor
	|
	|-RVA: 0x26E674C Offset: 0x26E674C VA: 0x26E674C
	|-Dictionary<byte, byte>..ctor
	|
	|-RVA: 0x26EA100 Offset: 0x26EA100 VA: 0x26EA100
	|-Dictionary<byte, int>..ctor
	|
	|-RVA: 0x26EDA08 Offset: 0x26EDA08 VA: 0x26EDA08
	|-Dictionary<byte, object>..ctor
	|
	|-RVA: 0x26F139C Offset: 0x26F139C VA: 0x26F139C
	|-Dictionary<byte, float>..ctor
	|
	|-RVA: 0x26F4CB0 Offset: 0x26F4CB0 VA: 0x26F4CB0
	|-Dictionary<KeyValuePair<object, object>, object>..ctor
	|-Dictionary<KeyValuePair<Type, XmlRootAttribute>, XmlSerializer>..ctor
	|
	|-RVA: 0x2736048 Offset: 0x2736048 VA: 0x2736048
	|-Dictionary<DataRow, DataRowView>..ctor
	|-Dictionary<object, object>..ctor
	|-Dictionary<string, SimpleCollator>..ctor
	|-Dictionary<string, JToken>..ctor
	|-Dictionary<string, HeaderInfo>..ctor
	|-Dictionary<string, HttpHeaders.HeaderBucket>..ctor
	|-Dictionary<string, string>..ctor
	|-Dictionary<string, XmlSqlBinaryReader.NamespaceDecl>..ctor
	|-Dictionary<string, GUIStyle>..ctor
	|
	|-RVA: 0x26F8680 Offset: 0x26F8680 VA: 0x26F8680
	|-Dictionary<DateTime, int>..ctor
	|
	|-RVA: 0x26FC080 Offset: 0x26FC080 VA: 0x26FC080
	|-Dictionary<double, object>..ctor
	|-Dictionary<double, string>..ctor
	|
	|-RVA: 0x26FF9F8 Offset: 0x26FF9F8 VA: 0x26FF9F8
	|-Dictionary<Guid, object>..ctor
	|
	|-RVA: 0x2775264 Offset: 0x2775264 VA: 0x2775264
	|-Dictionary<short, byte>..ctor
	|
	|-RVA: 0x2778C18 Offset: 0x2778C18 VA: 0x2778C18
	|-Dictionary<short, DateTime>..ctor
	|
	|-RVA: 0x277C614 Offset: 0x277C614 VA: 0x277C614
	|-Dictionary<short, double>..ctor
	|
	|-RVA: 0x2780014 Offset: 0x2780014 VA: 0x2780014
	|-Dictionary<short, short>..ctor
	|
	|-RVA: 0x27839C8 Offset: 0x27839C8 VA: 0x27839C8
	|-Dictionary<short, object>..ctor
	|
	|-RVA: 0x278735C Offset: 0x278735C VA: 0x278735C
	|-Dictionary<short, float>..ctor
	|
	|-RVA: 0x275AFC8 Offset: 0x275AFC8 VA: 0x275AFC8
	|-Dictionary<int, BillboardText>..ctor
	|-Dictionary<int, object>..ctor
	|
	|-RVA: 0x278AC70 Offset: 0x278AC70 VA: 0x278AC70
	|-Dictionary<int, bool>..ctor
	|
	|-RVA: 0x278E5A0 Offset: 0x278E5A0 VA: 0x278E5A0
	|-Dictionary<int, byte>..ctor
	|
	|-RVA: 0x273AA20 Offset: 0x273AA20 VA: 0x273AA20
	|-Dictionary<int, char>..ctor
	|
	|-RVA: 0x273E324 Offset: 0x273E324 VA: 0x273E324
	|-Dictionary<int, KeyValuePair<object, float>>..ctor
	|
	|-RVA: 0x2741CE0 Offset: 0x2741CE0 VA: 0x2741CE0
	|-Dictionary<int, DateTime>..ctor
	|
	|-RVA: 0x27456DC Offset: 0x27456DC VA: 0x27456DC
	|-Dictionary<int, double>..ctor
	|
	|-RVA: 0x27490DC Offset: 0x27490DC VA: 0x27490DC
	|-Dictionary<int, short>..ctor
	|
	|-RVA: 0x274C9E0 Offset: 0x274C9E0 VA: 0x274C9E0
	|-Dictionary<int, int>..ctor
	|
	|-RVA: 0x27502D8 Offset: 0x27502D8 VA: 0x27502D8
	|-Dictionary<int, Int32Enum>..ctor
	|
	|-RVA: 0x2753BD0 Offset: 0x2753BD0 VA: 0x2753BD0
	|-Dictionary<int, long>..ctor
	|
	|-RVA: 0x27575CC Offset: 0x27575CC VA: 0x27575CC
	|-Dictionary<int, IntPtr>..ctor
	|
	|-RVA: 0x275E95C Offset: 0x275E95C VA: 0x275E95C
	|-Dictionary<int, float>..ctor
	|
	|-RVA: 0x2762270 Offset: 0x2762270 VA: 0x2762270
	|-Dictionary<int, Vector3>..ctor
	|
	|-RVA: 0x2765D44 Offset: 0x2765D44 VA: 0x2765D44
	|-Dictionary<Int32Enum, bool>..ctor
	|
	|-RVA: 0x2769674 Offset: 0x2769674 VA: 0x2769674
	|-Dictionary<Int32Enum, double>..ctor
	|
	|-RVA: 0x276D074 Offset: 0x276D074 VA: 0x276D074
	|-Dictionary<Int32Enum, int>..ctor
	|
	|-RVA: 0x277096C Offset: 0x277096C VA: 0x277096C
	|-Dictionary<Int32Enum, Int32Enum>..ctor
	|
	|-RVA: 0x264E2F4 Offset: 0x264E2F4 VA: 0x264E2F4
	|-Dictionary<Int32Enum, object>..ctor
	|
	|-RVA: 0x2651C88 Offset: 0x2651C88 VA: 0x2651C88
	|-Dictionary<Int32Enum, float>..ctor
	|
	|-RVA: 0x265559C Offset: 0x265559C VA: 0x265559C
	|-Dictionary<long, object>..ctor
	|
	|-RVA: 0x2658F20 Offset: 0x2658F20 VA: 0x2658F20
	|-Dictionary<IntPtr, object>..ctor
	|
	|-RVA: 0x265C8A4 Offset: 0x265C8A4 VA: 0x265C8A4
	|-Dictionary<object, ES2Header>..ctor
	|
	|-RVA: 0x266066C Offset: 0x266066C VA: 0x266066C
	|-Dictionary<object, ES2Tag>..ctor
	|
	|-RVA: 0x2664464 Offset: 0x2664464 VA: 0x2664464
	|-Dictionary<object, XPathNodeRef>..ctor
	|
	|-RVA: 0x2667E80 Offset: 0x2667E80 VA: 0x2667E80
	|-Dictionary<object, SQLiteConnection.IndexInfo>..ctor
	|
	|-RVA: 0x271C810 Offset: 0x271C810 VA: 0x271C810
	|-Dictionary<object, bool>..ctor
	|
	|-RVA: 0x272028C Offset: 0x272028C VA: 0x272028C
	|-Dictionary<object, byte>..ctor
	|
	|-RVA: 0x2723CE0 Offset: 0x2723CE0 VA: 0x2723CE0
	|-Dictionary<object, Decimal>..ctor
	|
	|-RVA: 0x27276FC Offset: 0x27276FC VA: 0x27276FC
	|-Dictionary<object, double>..ctor
	|
	|-RVA: 0x272B14C Offset: 0x272B14C VA: 0x272B14C
	|-Dictionary<object, short>..ctor
	|
	|-RVA: 0x272EBA0 Offset: 0x272EBA0 VA: 0x272EBA0
	|-Dictionary<object, int>..ctor
	|-Dictionary<string, int>..ctor
	|
	|-RVA: 0x27325F4 Offset: 0x27325F4 VA: 0x27325F4
	|-Dictionary<object, Int32Enum>..ctor
	|
	|-RVA: 0x26A1844 Offset: 0x26A1844 VA: 0x26A1844
	|-Dictionary<object, ResourceLocator>..ctor
	|-Dictionary<string, ResourceLocator>..ctor
	|
	|-RVA: 0x26A5260 Offset: 0x26A5260 VA: 0x26A5260
	|-Dictionary<object, float>..ctor
	|
	|-RVA: 0x26A8CB4 Offset: 0x26A8CB4 VA: 0x26A8CB4
	|-Dictionary<object, uint>..ctor
	|
	|-RVA: 0x26AC708 Offset: 0x26AC708 VA: 0x26AC708
	|-Dictionary<object, UInt32Enum>..ctor
	|
	|-RVA: 0x26B015C Offset: 0x26B015C VA: 0x26B015C
	|-Dictionary<object, Playable>..ctor
	|
	|-RVA: 0x26B3B78 Offset: 0x26B3B78 VA: 0x26B3B78
	|-Dictionary<HandleRef, object>..ctor
	|
	|-RVA: 0x26B7548 Offset: 0x26B7548 VA: 0x26B7548
	|-Dictionary<float, int>..ctor
	|
	|-RVA: 0x26BAE68 Offset: 0x26BAE68 VA: 0x26BAE68
	|-Dictionary<uint, int>..ctor
	|
	|-RVA: 0x285B6F8 Offset: 0x285B6F8 VA: 0x285B6F8
	|-Dictionary<uint, object>..ctor
	|
	|-RVA: 0x285F08C Offset: 0x285F08C VA: 0x285F08C
	|-Dictionary<ValueTuple<object, int>, object>..ctor
	|
	|-RVA: 0x2862A5C Offset: 0x2862A5C VA: 0x2862A5C
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>..ctor
	|
	|-RVA: 0x28663E0 Offset: 0x28663E0 VA: 0x28663E0
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>..ctor
	|
	|-RVA: 0x286A154 Offset: 0x286A154 VA: 0x286A154
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>..ctor
	|
	|-RVA: 0x286DFCC Offset: 0x286DFCC VA: 0x286DFCC
	|-Dictionary<Vector3, Vector3>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(int capacity, IEqualityComparer<TKey> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CBE40 Offset: 0x21CBE40 VA: 0x21CBE40
	|-Dictionary<ChartSparseDataSource.KeyElement, double>..ctor
	|
	|-RVA: 0x21CF87C Offset: 0x21CF87C VA: 0x21CF87C
	|-Dictionary<ChartItemIndex, object>..ctor
	|
	|-RVA: 0x282F8FC Offset: 0x282F8FC VA: 0x282F8FC
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x2833470 Offset: 0x2833470 VA: 0x2833470
	|-Dictionary<CompStatsInfo, object>..ctor
	|
	|-RVA: 0x2836DF4 Offset: 0x2836DF4 VA: 0x2836DF4
	|-Dictionary<XPathNodeRef, XPathNodeRef>..ctor
	|
	|-RVA: 0x283A8D4 Offset: 0x283A8D4 VA: 0x283A8D4
	|-Dictionary<BSYMMGR.TypeArrayKey, object>..ctor
	|
	|-RVA: 0x283E2A4 Offset: 0x283E2A4 VA: 0x283E2A4
	|-Dictionary<KeyPair<object, object>, object>..ctor
	|
	|-RVA: 0x2841C74 Offset: 0x2841C74 VA: 0x2841C74
	|-Dictionary<byte, CupWeekNumInfo>..ctor
	|
	|-RVA: 0x2845630 Offset: 0x2845630 VA: 0x2845630
	|-Dictionary<byte, bool>..ctor
	|
	|-RVA: 0x26E677C Offset: 0x26E677C VA: 0x26E677C
	|-Dictionary<byte, byte>..ctor
	|
	|-RVA: 0x26EA130 Offset: 0x26EA130 VA: 0x26EA130
	|-Dictionary<byte, int>..ctor
	|
	|-RVA: 0x26EDA38 Offset: 0x26EDA38 VA: 0x26EDA38
	|-Dictionary<byte, object>..ctor
	|
	|-RVA: 0x26F13CC Offset: 0x26F13CC VA: 0x26F13CC
	|-Dictionary<byte, float>..ctor
	|
	|-RVA: 0x26F4CE0 Offset: 0x26F4CE0 VA: 0x26F4CE0
	|-Dictionary<KeyValuePair<object, object>, object>..ctor
	|-Dictionary<KeyValuePair<Type, XmlRootAttribute>, XmlSerializer>..ctor
	|
	|-RVA: 0x2736078 Offset: 0x2736078 VA: 0x2736078
	|-Dictionary<DataRow, DataRowView>..ctor
	|-Dictionary<object, object>..ctor
	|-Dictionary<string, string>..ctor
	|
	|-RVA: 0x26F86B0 Offset: 0x26F86B0 VA: 0x26F86B0
	|-Dictionary<DateTime, int>..ctor
	|
	|-RVA: 0x26FC0B0 Offset: 0x26FC0B0 VA: 0x26FC0B0
	|-Dictionary<double, object>..ctor
	|
	|-RVA: 0x26FFA28 Offset: 0x26FFA28 VA: 0x26FFA28
	|-Dictionary<Guid, object>..ctor
	|
	|-RVA: 0x2775294 Offset: 0x2775294 VA: 0x2775294
	|-Dictionary<short, byte>..ctor
	|
	|-RVA: 0x2778C48 Offset: 0x2778C48 VA: 0x2778C48
	|-Dictionary<short, DateTime>..ctor
	|
	|-RVA: 0x277C644 Offset: 0x277C644 VA: 0x277C644
	|-Dictionary<short, double>..ctor
	|
	|-RVA: 0x2780044 Offset: 0x2780044 VA: 0x2780044
	|-Dictionary<short, short>..ctor
	|
	|-RVA: 0x27839F8 Offset: 0x27839F8 VA: 0x27839F8
	|-Dictionary<short, object>..ctor
	|
	|-RVA: 0x278738C Offset: 0x278738C VA: 0x278738C
	|-Dictionary<short, float>..ctor
	|
	|-RVA: 0x278ACA0 Offset: 0x278ACA0 VA: 0x278ACA0
	|-Dictionary<int, bool>..ctor
	|
	|-RVA: 0x278E5D0 Offset: 0x278E5D0 VA: 0x278E5D0
	|-Dictionary<int, byte>..ctor
	|
	|-RVA: 0x273AA50 Offset: 0x273AA50 VA: 0x273AA50
	|-Dictionary<int, char>..ctor
	|
	|-RVA: 0x273E354 Offset: 0x273E354 VA: 0x273E354
	|-Dictionary<int, KeyValuePair<object, float>>..ctor
	|
	|-RVA: 0x2741D10 Offset: 0x2741D10 VA: 0x2741D10
	|-Dictionary<int, DateTime>..ctor
	|
	|-RVA: 0x274570C Offset: 0x274570C VA: 0x274570C
	|-Dictionary<int, double>..ctor
	|
	|-RVA: 0x274910C Offset: 0x274910C VA: 0x274910C
	|-Dictionary<int, short>..ctor
	|
	|-RVA: 0x274CA10 Offset: 0x274CA10 VA: 0x274CA10
	|-Dictionary<int, int>..ctor
	|
	|-RVA: 0x2750308 Offset: 0x2750308 VA: 0x2750308
	|-Dictionary<int, Int32Enum>..ctor
	|
	|-RVA: 0x2753C00 Offset: 0x2753C00 VA: 0x2753C00
	|-Dictionary<int, long>..ctor
	|
	|-RVA: 0x27575FC Offset: 0x27575FC VA: 0x27575FC
	|-Dictionary<int, IntPtr>..ctor
	|
	|-RVA: 0x275AFF8 Offset: 0x275AFF8 VA: 0x275AFF8
	|-Dictionary<int, object>..ctor
	|
	|-RVA: 0x275E98C Offset: 0x275E98C VA: 0x275E98C
	|-Dictionary<int, float>..ctor
	|
	|-RVA: 0x27622A0 Offset: 0x27622A0 VA: 0x27622A0
	|-Dictionary<int, Vector3>..ctor
	|
	|-RVA: 0x2765D74 Offset: 0x2765D74 VA: 0x2765D74
	|-Dictionary<Int32Enum, bool>..ctor
	|
	|-RVA: 0x27696A4 Offset: 0x27696A4 VA: 0x27696A4
	|-Dictionary<Int32Enum, double>..ctor
	|
	|-RVA: 0x276D0A4 Offset: 0x276D0A4 VA: 0x276D0A4
	|-Dictionary<Int32Enum, int>..ctor
	|
	|-RVA: 0x277099C Offset: 0x277099C VA: 0x277099C
	|-Dictionary<Int32Enum, Int32Enum>..ctor
	|
	|-RVA: 0x264E324 Offset: 0x264E324 VA: 0x264E324
	|-Dictionary<Int32Enum, object>..ctor
	|
	|-RVA: 0x2651CB8 Offset: 0x2651CB8 VA: 0x2651CB8
	|-Dictionary<Int32Enum, float>..ctor
	|
	|-RVA: 0x26555CC Offset: 0x26555CC VA: 0x26555CC
	|-Dictionary<long, object>..ctor
	|
	|-RVA: 0x2658F50 Offset: 0x2658F50 VA: 0x2658F50
	|-Dictionary<IntPtr, object>..ctor
	|
	|-RVA: 0x265C8D4 Offset: 0x265C8D4 VA: 0x265C8D4
	|-Dictionary<object, ES2Header>..ctor
	|
	|-RVA: 0x266069C Offset: 0x266069C VA: 0x266069C
	|-Dictionary<object, ES2Tag>..ctor
	|
	|-RVA: 0x2664494 Offset: 0x2664494 VA: 0x2664494
	|-Dictionary<object, XPathNodeRef>..ctor
	|
	|-RVA: 0x2667EB0 Offset: 0x2667EB0 VA: 0x2667EB0
	|-Dictionary<object, SQLiteConnection.IndexInfo>..ctor
	|
	|-RVA: 0x271C840 Offset: 0x271C840 VA: 0x271C840
	|-Dictionary<object, bool>..ctor
	|
	|-RVA: 0x27202BC Offset: 0x27202BC VA: 0x27202BC
	|-Dictionary<object, byte>..ctor
	|
	|-RVA: 0x2723D10 Offset: 0x2723D10 VA: 0x2723D10
	|-Dictionary<object, Decimal>..ctor
	|
	|-RVA: 0x272772C Offset: 0x272772C VA: 0x272772C
	|-Dictionary<object, double>..ctor
	|
	|-RVA: 0x272B17C Offset: 0x272B17C VA: 0x272B17C
	|-Dictionary<object, short>..ctor
	|
	|-RVA: 0x272EBD0 Offset: 0x272EBD0 VA: 0x272EBD0
	|-Dictionary<object, int>..ctor
	|
	|-RVA: 0x2732624 Offset: 0x2732624 VA: 0x2732624
	|-Dictionary<object, Int32Enum>..ctor
	|
	|-RVA: 0x26A1874 Offset: 0x26A1874 VA: 0x26A1874
	|-Dictionary<object, ResourceLocator>..ctor
	|
	|-RVA: 0x26A5290 Offset: 0x26A5290 VA: 0x26A5290
	|-Dictionary<object, float>..ctor
	|
	|-RVA: 0x26A8CE4 Offset: 0x26A8CE4 VA: 0x26A8CE4
	|-Dictionary<object, uint>..ctor
	|
	|-RVA: 0x26AC738 Offset: 0x26AC738 VA: 0x26AC738
	|-Dictionary<object, UInt32Enum>..ctor
	|
	|-RVA: 0x26B018C Offset: 0x26B018C VA: 0x26B018C
	|-Dictionary<object, Playable>..ctor
	|
	|-RVA: 0x26B3BA8 Offset: 0x26B3BA8 VA: 0x26B3BA8
	|-Dictionary<HandleRef, object>..ctor
	|
	|-RVA: 0x26B7578 Offset: 0x26B7578 VA: 0x26B7578
	|-Dictionary<float, int>..ctor
	|
	|-RVA: 0x26BAE98 Offset: 0x26BAE98 VA: 0x26BAE98
	|-Dictionary<uint, int>..ctor
	|
	|-RVA: 0x285B728 Offset: 0x285B728 VA: 0x285B728
	|-Dictionary<uint, object>..ctor
	|
	|-RVA: 0x285F0BC Offset: 0x285F0BC VA: 0x285F0BC
	|-Dictionary<ValueTuple<object, int>, object>..ctor
	|
	|-RVA: 0x2862A8C Offset: 0x2862A8C VA: 0x2862A8C
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>..ctor
	|
	|-RVA: 0x2866410 Offset: 0x2866410 VA: 0x2866410
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>..ctor
	|
	|-RVA: 0x286A184 Offset: 0x286A184 VA: 0x286A184
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>..ctor
	|
	|-RVA: 0x286DFFC Offset: 0x286DFFC VA: 0x286DFFC
	|-Dictionary<Vector3, Vector3>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(IDictionary<TKey, TValue> dictionary) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CBF60 Offset: 0x21CBF60 VA: 0x21CBF60
	|-Dictionary<ChartSparseDataSource.KeyElement, double>..ctor
	|
	|-RVA: 0x21CF99C Offset: 0x21CF99C VA: 0x21CF99C
	|-Dictionary<ChartItemIndex, object>..ctor
	|
	|-RVA: 0x282FA1C Offset: 0x282FA1C VA: 0x282FA1C
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x2833590 Offset: 0x2833590 VA: 0x2833590
	|-Dictionary<CompStatsInfo, object>..ctor
	|
	|-RVA: 0x2836F14 Offset: 0x2836F14 VA: 0x2836F14
	|-Dictionary<XPathNodeRef, XPathNodeRef>..ctor
	|
	|-RVA: 0x283A9F4 Offset: 0x283A9F4 VA: 0x283A9F4
	|-Dictionary<BSYMMGR.TypeArrayKey, object>..ctor
	|
	|-RVA: 0x283E3C4 Offset: 0x283E3C4 VA: 0x283E3C4
	|-Dictionary<KeyPair<object, object>, object>..ctor
	|
	|-RVA: 0x2841D94 Offset: 0x2841D94 VA: 0x2841D94
	|-Dictionary<byte, CupWeekNumInfo>..ctor
	|
	|-RVA: 0x2845750 Offset: 0x2845750 VA: 0x2845750
	|-Dictionary<byte, bool>..ctor
	|
	|-RVA: 0x26E689C Offset: 0x26E689C VA: 0x26E689C
	|-Dictionary<byte, byte>..ctor
	|
	|-RVA: 0x26EA250 Offset: 0x26EA250 VA: 0x26EA250
	|-Dictionary<byte, int>..ctor
	|
	|-RVA: 0x26EDB58 Offset: 0x26EDB58 VA: 0x26EDB58
	|-Dictionary<byte, object>..ctor
	|
	|-RVA: 0x26F14EC Offset: 0x26F14EC VA: 0x26F14EC
	|-Dictionary<byte, float>..ctor
	|
	|-RVA: 0x26F4E00 Offset: 0x26F4E00 VA: 0x26F4E00
	|-Dictionary<KeyValuePair<object, object>, object>..ctor
	|
	|-RVA: 0x26F87D0 Offset: 0x26F87D0 VA: 0x26F87D0
	|-Dictionary<DateTime, int>..ctor
	|
	|-RVA: 0x26FC1D0 Offset: 0x26FC1D0 VA: 0x26FC1D0
	|-Dictionary<double, object>..ctor
	|
	|-RVA: 0x26FFB48 Offset: 0x26FFB48 VA: 0x26FFB48
	|-Dictionary<Guid, object>..ctor
	|
	|-RVA: 0x27753B4 Offset: 0x27753B4 VA: 0x27753B4
	|-Dictionary<short, byte>..ctor
	|
	|-RVA: 0x2778D68 Offset: 0x2778D68 VA: 0x2778D68
	|-Dictionary<short, DateTime>..ctor
	|
	|-RVA: 0x277C764 Offset: 0x277C764 VA: 0x277C764
	|-Dictionary<short, double>..ctor
	|
	|-RVA: 0x2780164 Offset: 0x2780164 VA: 0x2780164
	|-Dictionary<short, short>..ctor
	|
	|-RVA: 0x2783B18 Offset: 0x2783B18 VA: 0x2783B18
	|-Dictionary<short, object>..ctor
	|
	|-RVA: 0x27874AC Offset: 0x27874AC VA: 0x27874AC
	|-Dictionary<short, float>..ctor
	|
	|-RVA: 0x278ADC0 Offset: 0x278ADC0 VA: 0x278ADC0
	|-Dictionary<int, bool>..ctor
	|
	|-RVA: 0x278E6F0 Offset: 0x278E6F0 VA: 0x278E6F0
	|-Dictionary<int, byte>..ctor
	|
	|-RVA: 0x273AB70 Offset: 0x273AB70 VA: 0x273AB70
	|-Dictionary<int, char>..ctor
	|
	|-RVA: 0x273E474 Offset: 0x273E474 VA: 0x273E474
	|-Dictionary<int, KeyValuePair<object, float>>..ctor
	|
	|-RVA: 0x2741E30 Offset: 0x2741E30 VA: 0x2741E30
	|-Dictionary<int, DateTime>..ctor
	|
	|-RVA: 0x274582C Offset: 0x274582C VA: 0x274582C
	|-Dictionary<int, double>..ctor
	|
	|-RVA: 0x274922C Offset: 0x274922C VA: 0x274922C
	|-Dictionary<int, short>..ctor
	|
	|-RVA: 0x274CB30 Offset: 0x274CB30 VA: 0x274CB30
	|-Dictionary<int, int>..ctor
	|
	|-RVA: 0x2750428 Offset: 0x2750428 VA: 0x2750428
	|-Dictionary<int, Int32Enum>..ctor
	|
	|-RVA: 0x2753D20 Offset: 0x2753D20 VA: 0x2753D20
	|-Dictionary<int, long>..ctor
	|
	|-RVA: 0x275771C Offset: 0x275771C VA: 0x275771C
	|-Dictionary<int, IntPtr>..ctor
	|
	|-RVA: 0x275B118 Offset: 0x275B118 VA: 0x275B118
	|-Dictionary<int, object>..ctor
	|
	|-RVA: 0x275EAAC Offset: 0x275EAAC VA: 0x275EAAC
	|-Dictionary<int, float>..ctor
	|
	|-RVA: 0x27623C0 Offset: 0x27623C0 VA: 0x27623C0
	|-Dictionary<int, Vector3>..ctor
	|
	|-RVA: 0x2765E94 Offset: 0x2765E94 VA: 0x2765E94
	|-Dictionary<Int32Enum, bool>..ctor
	|
	|-RVA: 0x27697C4 Offset: 0x27697C4 VA: 0x27697C4
	|-Dictionary<Int32Enum, double>..ctor
	|
	|-RVA: 0x276D1C4 Offset: 0x276D1C4 VA: 0x276D1C4
	|-Dictionary<Int32Enum, int>..ctor
	|
	|-RVA: 0x2770ABC Offset: 0x2770ABC VA: 0x2770ABC
	|-Dictionary<Int32Enum, Int32Enum>..ctor
	|
	|-RVA: 0x264E444 Offset: 0x264E444 VA: 0x264E444
	|-Dictionary<Int32Enum, object>..ctor
	|
	|-RVA: 0x2651DD8 Offset: 0x2651DD8 VA: 0x2651DD8
	|-Dictionary<Int32Enum, float>..ctor
	|
	|-RVA: 0x26556EC Offset: 0x26556EC VA: 0x26556EC
	|-Dictionary<long, object>..ctor
	|
	|-RVA: 0x2659070 Offset: 0x2659070 VA: 0x2659070
	|-Dictionary<IntPtr, object>..ctor
	|
	|-RVA: 0x265C9F4 Offset: 0x265C9F4 VA: 0x265C9F4
	|-Dictionary<object, ES2Header>..ctor
	|
	|-RVA: 0x26607BC Offset: 0x26607BC VA: 0x26607BC
	|-Dictionary<object, ES2Tag>..ctor
	|
	|-RVA: 0x26645B4 Offset: 0x26645B4 VA: 0x26645B4
	|-Dictionary<object, XPathNodeRef>..ctor
	|
	|-RVA: 0x2667FD0 Offset: 0x2667FD0 VA: 0x2667FD0
	|-Dictionary<object, SQLiteConnection.IndexInfo>..ctor
	|
	|-RVA: 0x271C960 Offset: 0x271C960 VA: 0x271C960
	|-Dictionary<object, bool>..ctor
	|
	|-RVA: 0x27203DC Offset: 0x27203DC VA: 0x27203DC
	|-Dictionary<object, byte>..ctor
	|
	|-RVA: 0x2723E30 Offset: 0x2723E30 VA: 0x2723E30
	|-Dictionary<object, Decimal>..ctor
	|
	|-RVA: 0x272784C Offset: 0x272784C VA: 0x272784C
	|-Dictionary<object, double>..ctor
	|
	|-RVA: 0x272B29C Offset: 0x272B29C VA: 0x272B29C
	|-Dictionary<object, short>..ctor
	|
	|-RVA: 0x272ECF0 Offset: 0x272ECF0 VA: 0x272ECF0
	|-Dictionary<object, int>..ctor
	|
	|-RVA: 0x2732744 Offset: 0x2732744 VA: 0x2732744
	|-Dictionary<object, Int32Enum>..ctor
	|
	|-RVA: 0x2736198 Offset: 0x2736198 VA: 0x2736198
	|-Dictionary<object, object>..ctor
	|-Dictionary<IAsyncLocal, object>..ctor
	|
	|-RVA: 0x26A1994 Offset: 0x26A1994 VA: 0x26A1994
	|-Dictionary<object, ResourceLocator>..ctor
	|
	|-RVA: 0x26A53B0 Offset: 0x26A53B0 VA: 0x26A53B0
	|-Dictionary<object, float>..ctor
	|
	|-RVA: 0x26A8E04 Offset: 0x26A8E04 VA: 0x26A8E04
	|-Dictionary<object, uint>..ctor
	|
	|-RVA: 0x26AC858 Offset: 0x26AC858 VA: 0x26AC858
	|-Dictionary<object, UInt32Enum>..ctor
	|
	|-RVA: 0x26B02AC Offset: 0x26B02AC VA: 0x26B02AC
	|-Dictionary<object, Playable>..ctor
	|
	|-RVA: 0x26B3CC8 Offset: 0x26B3CC8 VA: 0x26B3CC8
	|-Dictionary<HandleRef, object>..ctor
	|
	|-RVA: 0x26B7698 Offset: 0x26B7698 VA: 0x26B7698
	|-Dictionary<float, int>..ctor
	|
	|-RVA: 0x26BAFB8 Offset: 0x26BAFB8 VA: 0x26BAFB8
	|-Dictionary<uint, int>..ctor
	|
	|-RVA: 0x285B848 Offset: 0x285B848 VA: 0x285B848
	|-Dictionary<uint, object>..ctor
	|
	|-RVA: 0x285F1DC Offset: 0x285F1DC VA: 0x285F1DC
	|-Dictionary<ValueTuple<object, int>, object>..ctor
	|
	|-RVA: 0x2862BAC Offset: 0x2862BAC VA: 0x2862BAC
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>..ctor
	|
	|-RVA: 0x2866530 Offset: 0x2866530 VA: 0x2866530
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>..ctor
	|
	|-RVA: 0x286A2A4 Offset: 0x286A2A4 VA: 0x286A2A4
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>..ctor
	|
	|-RVA: 0x286E11C Offset: 0x286E11C VA: 0x286E11C
	|-Dictionary<Vector3, Vector3>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(IDictionary<TKey, TValue> dictionary, IEqualityComparer<TKey> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CBF88 Offset: 0x21CBF88 VA: 0x21CBF88
	|-Dictionary<ChartSparseDataSource.KeyElement, double>..ctor
	|
	|-RVA: 0x21CF9C4 Offset: 0x21CF9C4 VA: 0x21CF9C4
	|-Dictionary<ChartItemIndex, object>..ctor
	|
	|-RVA: 0x282FA44 Offset: 0x282FA44 VA: 0x282FA44
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x28335B8 Offset: 0x28335B8 VA: 0x28335B8
	|-Dictionary<CompStatsInfo, object>..ctor
	|
	|-RVA: 0x2836F3C Offset: 0x2836F3C VA: 0x2836F3C
	|-Dictionary<XPathNodeRef, XPathNodeRef>..ctor
	|
	|-RVA: 0x283AA1C Offset: 0x283AA1C VA: 0x283AA1C
	|-Dictionary<BSYMMGR.TypeArrayKey, object>..ctor
	|
	|-RVA: 0x283E3EC Offset: 0x283E3EC VA: 0x283E3EC
	|-Dictionary<KeyPair<object, object>, object>..ctor
	|
	|-RVA: 0x2841DBC Offset: 0x2841DBC VA: 0x2841DBC
	|-Dictionary<byte, CupWeekNumInfo>..ctor
	|
	|-RVA: 0x2845778 Offset: 0x2845778 VA: 0x2845778
	|-Dictionary<byte, bool>..ctor
	|
	|-RVA: 0x26E68C4 Offset: 0x26E68C4 VA: 0x26E68C4
	|-Dictionary<byte, byte>..ctor
	|
	|-RVA: 0x26EA278 Offset: 0x26EA278 VA: 0x26EA278
	|-Dictionary<byte, int>..ctor
	|
	|-RVA: 0x26EDB80 Offset: 0x26EDB80 VA: 0x26EDB80
	|-Dictionary<byte, object>..ctor
	|
	|-RVA: 0x26F1514 Offset: 0x26F1514 VA: 0x26F1514
	|-Dictionary<byte, float>..ctor
	|
	|-RVA: 0x26F4E28 Offset: 0x26F4E28 VA: 0x26F4E28
	|-Dictionary<KeyValuePair<object, object>, object>..ctor
	|
	|-RVA: 0x26F87F8 Offset: 0x26F87F8 VA: 0x26F87F8
	|-Dictionary<DateTime, int>..ctor
	|
	|-RVA: 0x26FC1F8 Offset: 0x26FC1F8 VA: 0x26FC1F8
	|-Dictionary<double, object>..ctor
	|
	|-RVA: 0x26FFB70 Offset: 0x26FFB70 VA: 0x26FFB70
	|-Dictionary<Guid, object>..ctor
	|
	|-RVA: 0x27753DC Offset: 0x27753DC VA: 0x27753DC
	|-Dictionary<short, byte>..ctor
	|
	|-RVA: 0x2778D90 Offset: 0x2778D90 VA: 0x2778D90
	|-Dictionary<short, DateTime>..ctor
	|
	|-RVA: 0x277C78C Offset: 0x277C78C VA: 0x277C78C
	|-Dictionary<short, double>..ctor
	|
	|-RVA: 0x278018C Offset: 0x278018C VA: 0x278018C
	|-Dictionary<short, short>..ctor
	|
	|-RVA: 0x2783B40 Offset: 0x2783B40 VA: 0x2783B40
	|-Dictionary<short, object>..ctor
	|
	|-RVA: 0x27874D4 Offset: 0x27874D4 VA: 0x27874D4
	|-Dictionary<short, float>..ctor
	|
	|-RVA: 0x278ADE8 Offset: 0x278ADE8 VA: 0x278ADE8
	|-Dictionary<int, bool>..ctor
	|
	|-RVA: 0x278E718 Offset: 0x278E718 VA: 0x278E718
	|-Dictionary<int, byte>..ctor
	|
	|-RVA: 0x273AB98 Offset: 0x273AB98 VA: 0x273AB98
	|-Dictionary<int, char>..ctor
	|
	|-RVA: 0x273E49C Offset: 0x273E49C VA: 0x273E49C
	|-Dictionary<int, KeyValuePair<object, float>>..ctor
	|
	|-RVA: 0x2741E58 Offset: 0x2741E58 VA: 0x2741E58
	|-Dictionary<int, DateTime>..ctor
	|
	|-RVA: 0x2745854 Offset: 0x2745854 VA: 0x2745854
	|-Dictionary<int, double>..ctor
	|
	|-RVA: 0x2749254 Offset: 0x2749254 VA: 0x2749254
	|-Dictionary<int, short>..ctor
	|
	|-RVA: 0x274CB58 Offset: 0x274CB58 VA: 0x274CB58
	|-Dictionary<int, int>..ctor
	|
	|-RVA: 0x2750450 Offset: 0x2750450 VA: 0x2750450
	|-Dictionary<int, Int32Enum>..ctor
	|
	|-RVA: 0x2753D48 Offset: 0x2753D48 VA: 0x2753D48
	|-Dictionary<int, long>..ctor
	|
	|-RVA: 0x2757744 Offset: 0x2757744 VA: 0x2757744
	|-Dictionary<int, IntPtr>..ctor
	|
	|-RVA: 0x275B140 Offset: 0x275B140 VA: 0x275B140
	|-Dictionary<int, object>..ctor
	|
	|-RVA: 0x275EAD4 Offset: 0x275EAD4 VA: 0x275EAD4
	|-Dictionary<int, float>..ctor
	|
	|-RVA: 0x27623E8 Offset: 0x27623E8 VA: 0x27623E8
	|-Dictionary<int, Vector3>..ctor
	|
	|-RVA: 0x2765EBC Offset: 0x2765EBC VA: 0x2765EBC
	|-Dictionary<Int32Enum, bool>..ctor
	|
	|-RVA: 0x27697EC Offset: 0x27697EC VA: 0x27697EC
	|-Dictionary<Int32Enum, double>..ctor
	|
	|-RVA: 0x276D1EC Offset: 0x276D1EC VA: 0x276D1EC
	|-Dictionary<Int32Enum, int>..ctor
	|
	|-RVA: 0x2770AE4 Offset: 0x2770AE4 VA: 0x2770AE4
	|-Dictionary<Int32Enum, Int32Enum>..ctor
	|
	|-RVA: 0x264E46C Offset: 0x264E46C VA: 0x264E46C
	|-Dictionary<Int32Enum, object>..ctor
	|
	|-RVA: 0x2651E00 Offset: 0x2651E00 VA: 0x2651E00
	|-Dictionary<Int32Enum, float>..ctor
	|
	|-RVA: 0x2655714 Offset: 0x2655714 VA: 0x2655714
	|-Dictionary<long, object>..ctor
	|
	|-RVA: 0x2659098 Offset: 0x2659098 VA: 0x2659098
	|-Dictionary<IntPtr, object>..ctor
	|
	|-RVA: 0x265CA1C Offset: 0x265CA1C VA: 0x265CA1C
	|-Dictionary<object, ES2Header>..ctor
	|
	|-RVA: 0x26607E4 Offset: 0x26607E4 VA: 0x26607E4
	|-Dictionary<object, ES2Tag>..ctor
	|
	|-RVA: 0x26645DC Offset: 0x26645DC VA: 0x26645DC
	|-Dictionary<object, XPathNodeRef>..ctor
	|
	|-RVA: 0x2667FF8 Offset: 0x2667FF8 VA: 0x2667FF8
	|-Dictionary<object, SQLiteConnection.IndexInfo>..ctor
	|
	|-RVA: 0x271C988 Offset: 0x271C988 VA: 0x271C988
	|-Dictionary<object, bool>..ctor
	|
	|-RVA: 0x2720404 Offset: 0x2720404 VA: 0x2720404
	|-Dictionary<object, byte>..ctor
	|
	|-RVA: 0x2723E58 Offset: 0x2723E58 VA: 0x2723E58
	|-Dictionary<object, Decimal>..ctor
	|
	|-RVA: 0x2727874 Offset: 0x2727874 VA: 0x2727874
	|-Dictionary<object, double>..ctor
	|
	|-RVA: 0x272B2C4 Offset: 0x272B2C4 VA: 0x272B2C4
	|-Dictionary<object, short>..ctor
	|
	|-RVA: 0x272ED18 Offset: 0x272ED18 VA: 0x272ED18
	|-Dictionary<object, int>..ctor
	|
	|-RVA: 0x273276C Offset: 0x273276C VA: 0x273276C
	|-Dictionary<object, Int32Enum>..ctor
	|
	|-RVA: 0x27361C0 Offset: 0x27361C0 VA: 0x27361C0
	|-Dictionary<object, object>..ctor
	|
	|-RVA: 0x26A19BC Offset: 0x26A19BC VA: 0x26A19BC
	|-Dictionary<object, ResourceLocator>..ctor
	|
	|-RVA: 0x26A53D8 Offset: 0x26A53D8 VA: 0x26A53D8
	|-Dictionary<object, float>..ctor
	|
	|-RVA: 0x26A8E2C Offset: 0x26A8E2C VA: 0x26A8E2C
	|-Dictionary<object, uint>..ctor
	|
	|-RVA: 0x26AC880 Offset: 0x26AC880 VA: 0x26AC880
	|-Dictionary<object, UInt32Enum>..ctor
	|
	|-RVA: 0x26B02D4 Offset: 0x26B02D4 VA: 0x26B02D4
	|-Dictionary<object, Playable>..ctor
	|
	|-RVA: 0x26B3CF0 Offset: 0x26B3CF0 VA: 0x26B3CF0
	|-Dictionary<HandleRef, object>..ctor
	|
	|-RVA: 0x26B76C0 Offset: 0x26B76C0 VA: 0x26B76C0
	|-Dictionary<float, int>..ctor
	|
	|-RVA: 0x26BAFE0 Offset: 0x26BAFE0 VA: 0x26BAFE0
	|-Dictionary<uint, int>..ctor
	|
	|-RVA: 0x285B870 Offset: 0x285B870 VA: 0x285B870
	|-Dictionary<uint, object>..ctor
	|
	|-RVA: 0x285F204 Offset: 0x285F204 VA: 0x285F204
	|-Dictionary<ValueTuple<object, int>, object>..ctor
	|
	|-RVA: 0x2862BD4 Offset: 0x2862BD4 VA: 0x2862BD4
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>..ctor
	|
	|-RVA: 0x2866558 Offset: 0x2866558 VA: 0x2866558
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>..ctor
	|
	|-RVA: 0x286A2CC Offset: 0x286A2CC VA: 0x286A2CC
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>..ctor
	|
	|-RVA: 0x286E144 Offset: 0x286E144 VA: 0x286E144
	|-Dictionary<Vector3, Vector3>..ctor
	*/

	// RVA: -1 Offset: -1
	protected void .ctor(SerializationInfo info, StreamingContext context) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CC448 Offset: 0x21CC448 VA: 0x21CC448
	|-Dictionary<ChartSparseDataSource.KeyElement, double>..ctor
	|
	|-RVA: 0x21CFE74 Offset: 0x21CFE74 VA: 0x21CFE74
	|-Dictionary<ChartItemIndex, object>..ctor
	|
	|-RVA: 0x282FF0C Offset: 0x282FF0C VA: 0x282FF0C
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x2833A68 Offset: 0x2833A68 VA: 0x2833A68
	|-Dictionary<CompStatsInfo, object>..ctor
	|
	|-RVA: 0x28373FC Offset: 0x28373FC VA: 0x28373FC
	|-Dictionary<XPathNodeRef, XPathNodeRef>..ctor
	|
	|-RVA: 0x283AEDC Offset: 0x283AEDC VA: 0x283AEDC
	|-Dictionary<BSYMMGR.TypeArrayKey, object>..ctor
	|
	|-RVA: 0x283E8AC Offset: 0x283E8AC VA: 0x283E8AC
	|-Dictionary<KeyPair<object, object>, object>..ctor
	|
	|-RVA: 0x284227C Offset: 0x284227C VA: 0x284227C
	|-Dictionary<byte, CupWeekNumInfo>..ctor
	|
	|-RVA: 0x2845C28 Offset: 0x2845C28 VA: 0x2845C28
	|-Dictionary<byte, bool>..ctor
	|
	|-RVA: 0x26E6D70 Offset: 0x26E6D70 VA: 0x26E6D70
	|-Dictionary<byte, byte>..ctor
	|
	|-RVA: 0x26EA724 Offset: 0x26EA724 VA: 0x26EA724
	|-Dictionary<byte, int>..ctor
	|
	|-RVA: 0x26EE034 Offset: 0x26EE034 VA: 0x26EE034
	|-Dictionary<byte, object>..ctor
	|
	|-RVA: 0x26F19C4 Offset: 0x26F19C4 VA: 0x26F19C4
	|-Dictionary<byte, float>..ctor
	|
	|-RVA: 0x26F52E8 Offset: 0x26F52E8 VA: 0x26F52E8
	|-Dictionary<KeyValuePair<object, object>, object>..ctor
	|
	|-RVA: 0x26F8CAC Offset: 0x26F8CAC VA: 0x26F8CAC
	|-Dictionary<DateTime, int>..ctor
	|
	|-RVA: 0x26FC6A0 Offset: 0x26FC6A0 VA: 0x26FC6A0
	|-Dictionary<double, object>..ctor
	|
	|-RVA: 0x2700030 Offset: 0x2700030 VA: 0x2700030
	|-Dictionary<Guid, object>..ctor
	|
	|-RVA: 0x2775888 Offset: 0x2775888 VA: 0x2775888
	|-Dictionary<short, byte>..ctor
	|
	|-RVA: 0x2779244 Offset: 0x2779244 VA: 0x2779244
	|-Dictionary<short, DateTime>..ctor
	|
	|-RVA: 0x277CC3C Offset: 0x277CC3C VA: 0x277CC3C
	|-Dictionary<short, double>..ctor
	|
	|-RVA: 0x2780638 Offset: 0x2780638 VA: 0x2780638
	|-Dictionary<short, short>..ctor
	|
	|-RVA: 0x2783FF4 Offset: 0x2783FF4 VA: 0x2783FF4
	|-Dictionary<short, object>..ctor
	|
	|-RVA: 0x2787984 Offset: 0x2787984 VA: 0x2787984
	|-Dictionary<short, float>..ctor
	|
	|-RVA: 0x278B298 Offset: 0x278B298 VA: 0x278B298
	|-Dictionary<int, bool>..ctor
	|
	|-RVA: 0x278EBC4 Offset: 0x278EBC4 VA: 0x278EBC4
	|-Dictionary<int, byte>..ctor
	|
	|-RVA: 0x273B044 Offset: 0x273B044 VA: 0x273B044
	|-Dictionary<int, char>..ctor
	|
	|-RVA: 0x273E95C Offset: 0x273E95C VA: 0x273E95C
	|-Dictionary<int, KeyValuePair<object, float>>..ctor
	|
	|-RVA: 0x274230C Offset: 0x274230C VA: 0x274230C
	|-Dictionary<int, DateTime>..ctor
	|
	|-RVA: 0x2745D04 Offset: 0x2745D04 VA: 0x2745D04
	|-Dictionary<int, double>..ctor
	|
	|-RVA: 0x2749700 Offset: 0x2749700 VA: 0x2749700
	|-Dictionary<int, short>..ctor
	|
	|-RVA: 0x274D000 Offset: 0x274D000 VA: 0x274D000
	|-Dictionary<int, int>..ctor
	|
	|-RVA: 0x27508F8 Offset: 0x27508F8 VA: 0x27508F8
	|-Dictionary<int, Int32Enum>..ctor
	|
	|-RVA: 0x27541FC Offset: 0x27541FC VA: 0x27541FC
	|-Dictionary<int, long>..ctor
	|
	|-RVA: 0x2757BF8 Offset: 0x2757BF8 VA: 0x2757BF8
	|-Dictionary<int, IntPtr>..ctor
	|
	|-RVA: 0x275B5F4 Offset: 0x275B5F4 VA: 0x275B5F4
	|-Dictionary<int, object>..ctor
	|
	|-RVA: 0x275EF84 Offset: 0x275EF84 VA: 0x275EF84
	|-Dictionary<int, float>..ctor
	|
	|-RVA: 0x27628AC Offset: 0x27628AC VA: 0x27628AC
	|-Dictionary<int, Vector3>..ctor
	|
	|-RVA: 0x276636C Offset: 0x276636C VA: 0x276636C
	|-Dictionary<Int32Enum, bool>..ctor
	|
	|-RVA: 0x2769C9C Offset: 0x2769C9C VA: 0x2769C9C
	|-Dictionary<Int32Enum, double>..ctor
	|
	|-RVA: 0x276D694 Offset: 0x276D694 VA: 0x276D694
	|-Dictionary<Int32Enum, int>..ctor
	|
	|-RVA: 0x2770F8C Offset: 0x2770F8C VA: 0x2770F8C
	|-Dictionary<Int32Enum, Int32Enum>..ctor
	|
	|-RVA: 0x264E920 Offset: 0x264E920 VA: 0x264E920
	|-Dictionary<Int32Enum, object>..ctor
	|
	|-RVA: 0x26522B0 Offset: 0x26522B0 VA: 0x26522B0
	|-Dictionary<Int32Enum, float>..ctor
	|
	|-RVA: 0x2655BC4 Offset: 0x2655BC4 VA: 0x2655BC4
	|-Dictionary<long, object>..ctor
	|
	|-RVA: 0x2659548 Offset: 0x2659548 VA: 0x2659548
	|-Dictionary<IntPtr, object>..ctor
	|
	|-RVA: 0x265CF2C Offset: 0x265CF2C VA: 0x265CF2C
	|-Dictionary<object, ES2Header>..ctor
	|
	|-RVA: 0x2660CFC Offset: 0x2660CFC VA: 0x2660CFC
	|-Dictionary<object, ES2Tag>..ctor
	|
	|-RVA: 0x2664A9C Offset: 0x2664A9C VA: 0x2664A9C
	|-Dictionary<object, XPathNodeRef>..ctor
	|
	|-RVA: 0x26684E8 Offset: 0x26684E8 VA: 0x26684E8
	|-Dictionary<object, SQLiteConnection.IndexInfo>..ctor
	|
	|-RVA: 0x271CE3C Offset: 0x271CE3C VA: 0x271CE3C
	|-Dictionary<object, bool>..ctor
	|
	|-RVA: 0x27208B8 Offset: 0x27208B8 VA: 0x27208B8
	|-Dictionary<object, byte>..ctor
	|
	|-RVA: 0x2724318 Offset: 0x2724318 VA: 0x2724318
	|-Dictionary<object, Decimal>..ctor
	|
	|-RVA: 0x2727D24 Offset: 0x2727D24 VA: 0x2727D24
	|-Dictionary<object, double>..ctor
	|
	|-RVA: 0x272B778 Offset: 0x272B778 VA: 0x272B778
	|-Dictionary<object, short>..ctor
	|
	|-RVA: 0x272F1CC Offset: 0x272F1CC VA: 0x272F1CC
	|-Dictionary<object, int>..ctor
	|
	|-RVA: 0x2732C20 Offset: 0x2732C20 VA: 0x2732C20
	|-Dictionary<object, Int32Enum>..ctor
	|
	|-RVA: 0x2736670 Offset: 0x2736670 VA: 0x2736670
	|-Dictionary<object, object>..ctor
	|
	|-RVA: 0x26A1E7C Offset: 0x26A1E7C VA: 0x26A1E7C
	|-Dictionary<object, ResourceLocator>..ctor
	|
	|-RVA: 0x26A5888 Offset: 0x26A5888 VA: 0x26A5888
	|-Dictionary<object, float>..ctor
	|
	|-RVA: 0x26A92E0 Offset: 0x26A92E0 VA: 0x26A92E0
	|-Dictionary<object, uint>..ctor
	|
	|-RVA: 0x26ACD34 Offset: 0x26ACD34 VA: 0x26ACD34
	|-Dictionary<object, UInt32Enum>..ctor
	|
	|-RVA: 0x26B0794 Offset: 0x26B0794 VA: 0x26B0794
	|-Dictionary<object, Playable>..ctor
	|
	|-RVA: 0x26B41B0 Offset: 0x26B41B0 VA: 0x26B41B0
	|-Dictionary<HandleRef, object>..ctor
	|
	|-RVA: 0x26B7B6C Offset: 0x26B7B6C VA: 0x26B7B6C
	|-Dictionary<float, int>..ctor
	|
	|-RVA: 0x26BB488 Offset: 0x26BB488 VA: 0x26BB488
	|-Dictionary<uint, int>..ctor
	|
	|-RVA: 0x285BD24 Offset: 0x285BD24 VA: 0x285BD24
	|-Dictionary<uint, object>..ctor
	|
	|-RVA: 0x285F6C4 Offset: 0x285F6C4 VA: 0x285F6C4
	|-Dictionary<ValueTuple<object, int>, object>..ctor
	|
	|-RVA: 0x2863084 Offset: 0x2863084 VA: 0x2863084
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>..ctor
	|
	|-RVA: 0x2866A68 Offset: 0x2866A68 VA: 0x2866A68
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>..ctor
	|
	|-RVA: 0x286A7E4 Offset: 0x286A7E4 VA: 0x286A7E4
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>..ctor
	|
	|-RVA: 0x286E610 Offset: 0x286E610 VA: 0x286E610
	|-Dictionary<Vector3, Vector3>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 39
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CC528 Offset: 0x21CC528 VA: 0x21CC528
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.get_Count
	|
	|-RVA: 0x21CFF54 Offset: 0x21CFF54 VA: 0x21CFF54
	|-Dictionary<ChartItemIndex, BarChart.BarObject>.get_Count
	|-Dictionary<ChartItemIndex, object>.get_Count
	|
	|-RVA: 0x282FFEC Offset: 0x282FFEC VA: 0x282FFEC
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.get_Count
	|
	|-RVA: 0x2833B48 Offset: 0x2833B48 VA: 0x2833B48
	|-Dictionary<CompStatsInfo, object>.get_Count
	|
	|-RVA: 0x264EA00 Offset: 0x264EA00 VA: 0x264EA00
	|-Dictionary<DebugDataTool.Tabs, string>.get_Count
	|-Dictionary<GroupedGKAttributes, byte[]>.get_Count
	|-Dictionary<GroupedOutfieldAttributes, byte[]>.get_Count
	|-Dictionary<LeagueTableScreen.ViewOption, string>.get_Count
	|-Dictionary<Int32Enum, object>.get_Count
	|
	|-RVA: 0x28374DC Offset: 0x28374DC VA: 0x28374DC
	|-Dictionary<XPathNodeRef, XPathNodeRef>.get_Count
	|
	|-RVA: 0x283AFBC Offset: 0x283AFBC VA: 0x283AFBC
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.get_Count
	|
	|-RVA: 0x283E98C Offset: 0x283E98C VA: 0x283E98C
	|-Dictionary<KeyPair<object, object>, object>.get_Count
	|
	|-RVA: 0x2736750 Offset: 0x2736750 VA: 0x2736750
	|-Dictionary<ObiDistanceField, ObiDistanceFieldHandle>.get_Count
	|-Dictionary<DataRow, DataRowView>.get_Count
	|-Dictionary<ParameterExpression, LocalVariable>.get_Count
	|-Dictionary<object, object>.get_Count
	|-Dictionary<string, CareerEntryList>.get_Count
	|-Dictionary<string, BaseScrollableCategoryData>.get_Count
	|-Dictionary<string, FirebaseApp>.get_Count
	|-Dictionary<string, JSONNode>.get_Count
	|-Dictionary<string, PropertyDescriptor>.get_Count
	|-Dictionary<string, WebConnectionGroup>.get_Count
	|-Dictionary<string, object>.get_Count
	|-Dictionary<string, string>.get_Count
	|-Dictionary<string, UriParser>.get_Count
	|-Dictionary<string, JSONNode>.get_Count
	|-Dictionary<XmlQualifiedName, XmlSchemaObject>.get_Count
	|-Dictionary<EdgeCollider2D, ObiEdgeMeshHandle>.get_Count
	|-Dictionary<Font, HashSet<Text>>.get_Count
	|-Dictionary<Mesh, ObiTriangleMeshHandle>.get_Count
	|-Dictionary<TerrainData, ObiHeightFieldHandle>.get_Count
	|
	|-RVA: 0x284235C Offset: 0x284235C VA: 0x284235C
	|-Dictionary<byte, CupWeekNumInfo>.get_Count
	|
	|-RVA: 0x2845D08 Offset: 0x2845D08 VA: 0x2845D08
	|-Dictionary<byte, bool>.get_Count
	|
	|-RVA: 0x26E6E50 Offset: 0x26E6E50 VA: 0x26E6E50
	|-Dictionary<byte, byte>.get_Count
	|
	|-RVA: 0x26EA804 Offset: 0x26EA804 VA: 0x26EA804
	|-Dictionary<byte, int>.get_Count
	|
	|-RVA: 0x26EE114 Offset: 0x26EE114 VA: 0x26EE114
	|-Dictionary<byte, object>.get_Count
	|-Dictionary<byte, string>.get_Count
	|
	|-RVA: 0x26F1AA4 Offset: 0x26F1AA4 VA: 0x26F1AA4
	|-Dictionary<byte, float>.get_Count
	|
	|-RVA: 0x26F53C8 Offset: 0x26F53C8 VA: 0x26F53C8
	|-Dictionary<KeyValuePair<object, object>, object>.get_Count
	|-Dictionary<KeyValuePair<Type, XmlRootAttribute>, XmlSerializer>.get_Count
	|
	|-RVA: 0x26F8D8C Offset: 0x26F8D8C VA: 0x26F8D8C
	|-Dictionary<DateTime, int>.get_Count
	|
	|-RVA: 0x26FC780 Offset: 0x26FC780 VA: 0x26FC780
	|-Dictionary<double, object>.get_Count
	|
	|-RVA: 0x2700110 Offset: 0x2700110 VA: 0x2700110
	|-Dictionary<Guid, object>.get_Count
	|
	|-RVA: 0x27840D4 Offset: 0x27840D4 VA: 0x27840D4
	|-Dictionary<short, CareerEntry>.get_Count
	|-Dictionary<short, Club>.get_Count
	|-Dictionary<short, LeagueTableScreen.DetailedStat>.get_Count
	|-Dictionary<short, object>.get_Count
	|-Dictionary<short, string>.get_Count
	|-Dictionary<short, TrophyList>.get_Count
	|
	|-RVA: 0x2775968 Offset: 0x2775968 VA: 0x2775968
	|-Dictionary<short, byte>.get_Count
	|
	|-RVA: 0x2779324 Offset: 0x2779324 VA: 0x2779324
	|-Dictionary<short, DateTime>.get_Count
	|
	|-RVA: 0x277CD1C Offset: 0x277CD1C VA: 0x277CD1C
	|-Dictionary<short, double>.get_Count
	|
	|-RVA: 0x2780718 Offset: 0x2780718 VA: 0x2780718
	|-Dictionary<short, short>.get_Count
	|
	|-RVA: 0x2787A64 Offset: 0x2787A64 VA: 0x2787A64
	|-Dictionary<short, float>.get_Count
	|
	|-RVA: 0x275B6D4 Offset: 0x275B6D4 VA: 0x275B6D4
	|-Dictionary<int, BestPlayer>.get_Count
	|-Dictionary<int, CoachReport>.get_Count
	|-Dictionary<int, CountryData>.get_Count
	|-Dictionary<int, FreeAgent>.get_Count
	|-Dictionary<int, PlayerData>.get_Count
	|-Dictionary<int, SaveMetadata>.get_Count
	|-Dictionary<int, Scout>.get_Count
	|-Dictionary<int, StatContainer>.get_Count
	|-Dictionary<int, List<short>>.get_Count
	|-Dictionary<int, List<int>>.get_Count
	|-Dictionary<int, List<string>>.get_Count
	|-Dictionary<int, object>.get_Count
	|-Dictionary<int, string>.get_Count
	|-Dictionary<int, TimeType>.get_Count
	|-Dictionary<int, Tuple<int, int>>.get_Count
	|-Dictionary<int, TerrainUtility.TerrainMap>.get_Count
	|-Dictionary<int, cPlayer>.get_Count
	|
	|-RVA: 0x278B378 Offset: 0x278B378 VA: 0x278B378
	|-Dictionary<int, bool>.get_Count
	|
	|-RVA: 0x278ECA4 Offset: 0x278ECA4 VA: 0x278ECA4
	|-Dictionary<int, byte>.get_Count
	|
	|-RVA: 0x273B124 Offset: 0x273B124 VA: 0x273B124
	|-Dictionary<int, char>.get_Count
	|
	|-RVA: 0x273EA3C Offset: 0x273EA3C VA: 0x273EA3C
	|-Dictionary<int, KeyValuePair<object, float>>.get_Count
	|
	|-RVA: 0x27423EC Offset: 0x27423EC VA: 0x27423EC
	|-Dictionary<int, DateTime>.get_Count
	|
	|-RVA: 0x2745DE4 Offset: 0x2745DE4 VA: 0x2745DE4
	|-Dictionary<int, double>.get_Count
	|
	|-RVA: 0x27497E0 Offset: 0x27497E0 VA: 0x27497E0
	|-Dictionary<int, short>.get_Count
	|
	|-RVA: 0x274D0E0 Offset: 0x274D0E0 VA: 0x274D0E0
	|-Dictionary<int, int>.get_Count
	|
	|-RVA: 0x27509D8 Offset: 0x27509D8 VA: 0x27509D8
	|-Dictionary<int, Int32Enum>.get_Count
	|
	|-RVA: 0x27542DC Offset: 0x27542DC VA: 0x27542DC
	|-Dictionary<int, long>.get_Count
	|
	|-RVA: 0x2757CD8 Offset: 0x2757CD8 VA: 0x2757CD8
	|-Dictionary<int, IntPtr>.get_Count
	|
	|-RVA: 0x275F064 Offset: 0x275F064 VA: 0x275F064
	|-Dictionary<int, float>.get_Count
	|
	|-RVA: 0x276298C Offset: 0x276298C VA: 0x276298C
	|-Dictionary<int, Vector3>.get_Count
	|
	|-RVA: 0x276644C Offset: 0x276644C VA: 0x276644C
	|-Dictionary<Int32Enum, bool>.get_Count
	|
	|-RVA: 0x2769D7C Offset: 0x2769D7C VA: 0x2769D7C
	|-Dictionary<Int32Enum, double>.get_Count
	|
	|-RVA: 0x276D774 Offset: 0x276D774 VA: 0x276D774
	|-Dictionary<Int32Enum, int>.get_Count
	|
	|-RVA: 0x277106C Offset: 0x277106C VA: 0x277106C
	|-Dictionary<Int32Enum, Int32Enum>.get_Count
	|
	|-RVA: 0x2652390 Offset: 0x2652390 VA: 0x2652390
	|-Dictionary<Int32Enum, float>.get_Count
	|
	|-RVA: 0x2655CA4 Offset: 0x2655CA4 VA: 0x2655CA4
	|-Dictionary<long, object>.get_Count
	|
	|-RVA: 0x2659628 Offset: 0x2659628 VA: 0x2659628
	|-Dictionary<IntPtr, FirebaseApp>.get_Count
	|-Dictionary<IntPtr, object>.get_Count
	|
	|-RVA: 0x265D00C Offset: 0x265D00C VA: 0x265D00C
	|-Dictionary<object, ES2Header>.get_Count
	|
	|-RVA: 0x2660DDC Offset: 0x2660DDC VA: 0x2660DDC
	|-Dictionary<object, ES2Tag>.get_Count
	|
	|-RVA: 0x2664B7C Offset: 0x2664B7C VA: 0x2664B7C
	|-Dictionary<object, XPathNodeRef>.get_Count
	|
	|-RVA: 0x26685C8 Offset: 0x26685C8 VA: 0x26685C8
	|-Dictionary<object, SQLiteConnection.IndexInfo>.get_Count
	|
	|-RVA: 0x271CF1C Offset: 0x271CF1C VA: 0x271CF1C
	|-Dictionary<object, bool>.get_Count
	|
	|-RVA: 0x2720998 Offset: 0x2720998 VA: 0x2720998
	|-Dictionary<object, byte>.get_Count
	|
	|-RVA: 0x27243F8 Offset: 0x27243F8 VA: 0x27243F8
	|-Dictionary<object, Decimal>.get_Count
	|
	|-RVA: 0x2727E04 Offset: 0x2727E04 VA: 0x2727E04
	|-Dictionary<object, double>.get_Count
	|
	|-RVA: 0x272B858 Offset: 0x272B858 VA: 0x272B858
	|-Dictionary<object, short>.get_Count
	|-Dictionary<string, short>.get_Count
	|
	|-RVA: 0x272F2AC Offset: 0x272F2AC VA: 0x272F2AC
	|-Dictionary<object, int>.get_Count
	|-Dictionary<string, int>.get_Count
	|
	|-RVA: 0x2732D00 Offset: 0x2732D00 VA: 0x2732D00
	|-Dictionary<object, Int32Enum>.get_Count
	|
	|-RVA: 0x26A1F5C Offset: 0x26A1F5C VA: 0x26A1F5C
	|-Dictionary<object, ResourceLocator>.get_Count
	|
	|-RVA: 0x26A5968 Offset: 0x26A5968 VA: 0x26A5968
	|-Dictionary<object, float>.get_Count
	|
	|-RVA: 0x26A93C0 Offset: 0x26A93C0 VA: 0x26A93C0
	|-Dictionary<object, uint>.get_Count
	|
	|-RVA: 0x26ACE14 Offset: 0x26ACE14 VA: 0x26ACE14
	|-Dictionary<object, UInt32Enum>.get_Count
	|
	|-RVA: 0x26B0874 Offset: 0x26B0874 VA: 0x26B0874
	|-Dictionary<object, Playable>.get_Count
	|
	|-RVA: 0x26B4290 Offset: 0x26B4290 VA: 0x26B4290
	|-Dictionary<HandleRef, object>.get_Count
	|
	|-RVA: 0x26B7C4C Offset: 0x26B7C4C VA: 0x26B7C4C
	|-Dictionary<float, int>.get_Count
	|
	|-RVA: 0x26BB568 Offset: 0x26BB568 VA: 0x26BB568
	|-Dictionary<uint, int>.get_Count
	|
	|-RVA: 0x285BE04 Offset: 0x285BE04 VA: 0x285BE04
	|-Dictionary<uint, object>.get_Count
	|
	|-RVA: 0x285F7A4 Offset: 0x285F7A4 VA: 0x285F7A4
	|-Dictionary<ValueTuple<object, int>, object>.get_Count
	|
	|-RVA: 0x2863164 Offset: 0x2863164 VA: 0x2863164
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.get_Count
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, Terrain>.get_Count
	|
	|-RVA: 0x2866B48 Offset: 0x2866B48 VA: 0x2866B48
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.get_Count
	|
	|-RVA: 0x286A8C4 Offset: 0x286A8C4 VA: 0x286A8C4
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.get_Count
	|
	|-RVA: 0x286E6F0 Offset: 0x286E6F0 VA: 0x286E6F0
	|-Dictionary<Vector3, Vector3>.get_Count
	*/

	// RVA: -1 Offset: -1
	public Dictionary.KeyCollection<TKey, TValue> get_Keys() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x264EA10 Offset: 0x264EA10 VA: 0x264EA10
	|-Dictionary<ClubTransfersScreen.ClubTransfersTabs, GameObject>.get_Keys
	|-Dictionary<Int32Enum, object>.get_Keys
	|
	|-RVA: 0x2833B58 Offset: 0x2833B58 VA: 0x2833B58
	|-Dictionary<CompStatsInfo, CompetitionStatsContainer>.get_Keys
	|-Dictionary<CompStatsInfo, object>.get_Keys
	|
	|-RVA: 0x26EE124 Offset: 0x26EE124 VA: 0x26EE124
	|-Dictionary<byte, List<string>>.get_Keys
	|-Dictionary<byte, object>.get_Keys
	|
	|-RVA: 0x26EA814 Offset: 0x26EA814 VA: 0x26EA814
	|-Dictionary<byte, int>.get_Keys
	|
	|-RVA: 0x26F8D9C Offset: 0x26F8D9C VA: 0x26F8D9C
	|-Dictionary<DateTime, int>.get_Keys
	|
	|-RVA: 0x26FC790 Offset: 0x26FC790 VA: 0x26FC790
	|-Dictionary<double, string>.get_Keys
	|-Dictionary<double, object>.get_Keys
	|
	|-RVA: 0x27840E4 Offset: 0x27840E4 VA: 0x27840E4
	|-Dictionary<short, CareerEntry>.get_Keys
	|-Dictionary<short, Club>.get_Keys
	|-Dictionary<short, StatContainer>.get_Keys
	|-Dictionary<short, List<short>>.get_Keys
	|-Dictionary<short, List<string>>.get_Keys
	|-Dictionary<short, string>.get_Keys
	|-Dictionary<short, object>.get_Keys
	|
	|-RVA: 0x277CD2C Offset: 0x277CD2C VA: 0x277CD2C
	|-Dictionary<short, double>.get_Keys
	|
	|-RVA: 0x275B6E4 Offset: 0x275B6E4 VA: 0x275B6E4
	|-Dictionary<int, Club>.get_Keys
	|-Dictionary<int, CoachReport>.get_Keys
	|-Dictionary<int, ContinentalComp>.get_Keys
	|-Dictionary<int, CountryData>.get_Keys
	|-Dictionary<int, CupData>.get_Keys
	|-Dictionary<int, FreeAgent>.get_Keys
	|-Dictionary<int, LeagueData>.get_Keys
	|-Dictionary<int, ManagerData>.get_Keys
	|-Dictionary<int, MatchReportPlayer>.get_Keys
	|-Dictionary<int, PlayerCareerStats>.get_Keys
	|-Dictionary<int, PlayerData>.get_Keys
	|-Dictionary<int, PlayerShortlist>.get_Keys
	|-Dictionary<int, PlayerStatusInfo>.get_Keys
	|-Dictionary<int, SaveMetadata>.get_Keys
	|-Dictionary<int, Scout>.get_Keys
	|-Dictionary<int, StadiumData>.get_Keys
	|-Dictionary<int, Staff>.get_Keys
	|-Dictionary<int, List<short>>.get_Keys
	|-Dictionary<int, List<int>>.get_Keys
	|-Dictionary<int, float[]>.get_Keys
	|-Dictionary<int, string>.get_Keys
	|-Dictionary<int, string[]>.get_Keys
	|-Dictionary<int, GameObject>.get_Keys
	|-Dictionary<int, Transform>.get_Keys
	|-Dictionary<int, object>.get_Keys
	|
	|-RVA: 0x278B388 Offset: 0x278B388 VA: 0x278B388
	|-Dictionary<int, bool>.get_Keys
	|
	|-RVA: 0x278ECB4 Offset: 0x278ECB4 VA: 0x278ECB4
	|-Dictionary<int, byte>.get_Keys
	|
	|-RVA: 0x27423FC Offset: 0x27423FC VA: 0x27423FC
	|-Dictionary<int, DateTime>.get_Keys
	|
	|-RVA: 0x274D0F0 Offset: 0x274D0F0 VA: 0x274D0F0
	|-Dictionary<int, int>.get_Keys
	|
	|-RVA: 0x275F074 Offset: 0x275F074 VA: 0x275F074
	|-Dictionary<int, float>.get_Keys
	|
	|-RVA: 0x2736760 Offset: 0x2736760 VA: 0x2736760
	|-Dictionary<ParameterExpression, LocalVariable>.get_Keys
	|-Dictionary<string, CareerEntryList>.get_Keys
	|-Dictionary<string, MultiplayerParticipant>.get_Keys
	|-Dictionary<string, JToken>.get_Keys
	|-Dictionary<string, SeasonStatsContainer>.get_Keys
	|-Dictionary<string, JSONNode>.get_Keys
	|-Dictionary<string, List<double>>.get_Keys
	|-Dictionary<string, object>.get_Keys
	|-Dictionary<string, JSONNode>.get_Keys
	|-Dictionary<object, object>.get_Keys
	|-Dictionary<string, string>.get_Keys
	|
	|-RVA: 0x26685D8 Offset: 0x26685D8 VA: 0x26685D8
	|-Dictionary<string, SQLiteConnection.IndexInfo>.get_Keys
	|-Dictionary<object, SQLiteConnection.IndexInfo>.get_Keys
	|
	|-RVA: 0x271CF2C Offset: 0x271CF2C VA: 0x271CF2C
	|-Dictionary<string, bool>.get_Keys
	|-Dictionary<object, bool>.get_Keys
	|
	|-RVA: 0x27209A8 Offset: 0x27209A8 VA: 0x27209A8
	|-Dictionary<string, byte>.get_Keys
	|-Dictionary<object, byte>.get_Keys
	|
	|-RVA: 0x2727E14 Offset: 0x2727E14 VA: 0x2727E14
	|-Dictionary<string, double>.get_Keys
	|-Dictionary<object, double>.get_Keys
	|
	|-RVA: 0x272B868 Offset: 0x272B868 VA: 0x272B868
	|-Dictionary<string, short>.get_Keys
	|-Dictionary<object, short>.get_Keys
	|
	|-RVA: 0x2863174 Offset: 0x2863174 VA: 0x2863174
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, Terrain>.get_Keys
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.get_Keys
	|
	|-RVA: 0x276D784 Offset: 0x276D784 VA: 0x276D784
	|-Dictionary<ePlayerSquadStatus, int>.get_Keys
	|-Dictionary<Int32Enum, int>.get_Keys
	|
	|-RVA: 0x21CC538 Offset: 0x21CC538 VA: 0x21CC538
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.get_Keys
	|
	|-RVA: 0x21CFF64 Offset: 0x21CFF64 VA: 0x21CFF64
	|-Dictionary<ChartItemIndex, object>.get_Keys
	|
	|-RVA: 0x282FFFC Offset: 0x282FFFC VA: 0x282FFFC
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.get_Keys
	|
	|-RVA: 0x28374EC Offset: 0x28374EC VA: 0x28374EC
	|-Dictionary<XPathNodeRef, XPathNodeRef>.get_Keys
	|
	|-RVA: 0x283AFCC Offset: 0x283AFCC VA: 0x283AFCC
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.get_Keys
	|
	|-RVA: 0x283E99C Offset: 0x283E99C VA: 0x283E99C
	|-Dictionary<KeyPair<object, object>, object>.get_Keys
	|
	|-RVA: 0x284236C Offset: 0x284236C VA: 0x284236C
	|-Dictionary<byte, CupWeekNumInfo>.get_Keys
	|
	|-RVA: 0x2845D18 Offset: 0x2845D18 VA: 0x2845D18
	|-Dictionary<byte, bool>.get_Keys
	|
	|-RVA: 0x26E6E60 Offset: 0x26E6E60 VA: 0x26E6E60
	|-Dictionary<byte, byte>.get_Keys
	|
	|-RVA: 0x26F1AB4 Offset: 0x26F1AB4 VA: 0x26F1AB4
	|-Dictionary<byte, float>.get_Keys
	|
	|-RVA: 0x26F53D8 Offset: 0x26F53D8 VA: 0x26F53D8
	|-Dictionary<KeyValuePair<object, object>, object>.get_Keys
	|
	|-RVA: 0x2700120 Offset: 0x2700120 VA: 0x2700120
	|-Dictionary<Guid, object>.get_Keys
	|
	|-RVA: 0x2775978 Offset: 0x2775978 VA: 0x2775978
	|-Dictionary<short, byte>.get_Keys
	|
	|-RVA: 0x2779334 Offset: 0x2779334 VA: 0x2779334
	|-Dictionary<short, DateTime>.get_Keys
	|
	|-RVA: 0x2780728 Offset: 0x2780728 VA: 0x2780728
	|-Dictionary<short, short>.get_Keys
	|
	|-RVA: 0x2787A74 Offset: 0x2787A74 VA: 0x2787A74
	|-Dictionary<short, float>.get_Keys
	|
	|-RVA: 0x273B134 Offset: 0x273B134 VA: 0x273B134
	|-Dictionary<int, char>.get_Keys
	|
	|-RVA: 0x273EA4C Offset: 0x273EA4C VA: 0x273EA4C
	|-Dictionary<int, KeyValuePair<object, float>>.get_Keys
	|
	|-RVA: 0x2745DF4 Offset: 0x2745DF4 VA: 0x2745DF4
	|-Dictionary<int, double>.get_Keys
	|
	|-RVA: 0x27497F0 Offset: 0x27497F0 VA: 0x27497F0
	|-Dictionary<int, short>.get_Keys
	|
	|-RVA: 0x27509E8 Offset: 0x27509E8 VA: 0x27509E8
	|-Dictionary<int, Int32Enum>.get_Keys
	|
	|-RVA: 0x27542EC Offset: 0x27542EC VA: 0x27542EC
	|-Dictionary<int, long>.get_Keys
	|
	|-RVA: 0x2757CE8 Offset: 0x2757CE8 VA: 0x2757CE8
	|-Dictionary<int, IntPtr>.get_Keys
	|
	|-RVA: 0x276299C Offset: 0x276299C VA: 0x276299C
	|-Dictionary<int, Vector3>.get_Keys
	|
	|-RVA: 0x276645C Offset: 0x276645C VA: 0x276645C
	|-Dictionary<Int32Enum, bool>.get_Keys
	|
	|-RVA: 0x2769D8C Offset: 0x2769D8C VA: 0x2769D8C
	|-Dictionary<Int32Enum, double>.get_Keys
	|
	|-RVA: 0x277107C Offset: 0x277107C VA: 0x277107C
	|-Dictionary<Int32Enum, Int32Enum>.get_Keys
	|
	|-RVA: 0x26523A0 Offset: 0x26523A0 VA: 0x26523A0
	|-Dictionary<Int32Enum, float>.get_Keys
	|
	|-RVA: 0x2655CB4 Offset: 0x2655CB4 VA: 0x2655CB4
	|-Dictionary<long, object>.get_Keys
	|
	|-RVA: 0x2659638 Offset: 0x2659638 VA: 0x2659638
	|-Dictionary<IntPtr, object>.get_Keys
	|
	|-RVA: 0x265D01C Offset: 0x265D01C VA: 0x265D01C
	|-Dictionary<object, ES2Header>.get_Keys
	|
	|-RVA: 0x2660DEC Offset: 0x2660DEC VA: 0x2660DEC
	|-Dictionary<object, ES2Tag>.get_Keys
	|
	|-RVA: 0x2664B8C Offset: 0x2664B8C VA: 0x2664B8C
	|-Dictionary<object, XPathNodeRef>.get_Keys
	|
	|-RVA: 0x2724408 Offset: 0x2724408 VA: 0x2724408
	|-Dictionary<object, Decimal>.get_Keys
	|
	|-RVA: 0x272F2BC Offset: 0x272F2BC VA: 0x272F2BC
	|-Dictionary<object, int>.get_Keys
	|
	|-RVA: 0x2732D10 Offset: 0x2732D10 VA: 0x2732D10
	|-Dictionary<object, Int32Enum>.get_Keys
	|
	|-RVA: 0x26A1F6C Offset: 0x26A1F6C VA: 0x26A1F6C
	|-Dictionary<object, ResourceLocator>.get_Keys
	|
	|-RVA: 0x26A5978 Offset: 0x26A5978 VA: 0x26A5978
	|-Dictionary<object, float>.get_Keys
	|
	|-RVA: 0x26A93D0 Offset: 0x26A93D0 VA: 0x26A93D0
	|-Dictionary<object, uint>.get_Keys
	|
	|-RVA: 0x26ACE24 Offset: 0x26ACE24 VA: 0x26ACE24
	|-Dictionary<object, UInt32Enum>.get_Keys
	|
	|-RVA: 0x26B0884 Offset: 0x26B0884 VA: 0x26B0884
	|-Dictionary<object, Playable>.get_Keys
	|
	|-RVA: 0x26B42A0 Offset: 0x26B42A0 VA: 0x26B42A0
	|-Dictionary<HandleRef, object>.get_Keys
	|
	|-RVA: 0x26B7C5C Offset: 0x26B7C5C VA: 0x26B7C5C
	|-Dictionary<float, int>.get_Keys
	|
	|-RVA: 0x26BB578 Offset: 0x26BB578 VA: 0x26BB578
	|-Dictionary<uint, int>.get_Keys
	|
	|-RVA: 0x285BE14 Offset: 0x285BE14 VA: 0x285BE14
	|-Dictionary<uint, object>.get_Keys
	|
	|-RVA: 0x285F7B4 Offset: 0x285F7B4 VA: 0x285F7B4
	|-Dictionary<ValueTuple<object, int>, object>.get_Keys
	|
	|-RVA: 0x2866B58 Offset: 0x2866B58 VA: 0x2866B58
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.get_Keys
	|
	|-RVA: 0x286A8D4 Offset: 0x286A8D4 VA: 0x286A8D4
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.get_Keys
	|
	|-RVA: 0x286E700 Offset: 0x286E700 VA: 0x286E700
	|-Dictionary<Vector3, Vector3>.get_Keys
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CC5B0 Offset: 0x21CC5B0 VA: 0x21CC5B0
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x21CFFDC Offset: 0x21CFFDC VA: 0x21CFFDC
	|-Dictionary<ChartItemIndex, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2830074 Offset: 0x2830074 VA: 0x2830074
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2833BD0 Offset: 0x2833BD0 VA: 0x2833BD0
	|-Dictionary<CompStatsInfo, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2837564 Offset: 0x2837564 VA: 0x2837564
	|-Dictionary<XPathNodeRef, XPathNodeRef>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x283B044 Offset: 0x283B044 VA: 0x283B044
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x283EA14 Offset: 0x283EA14 VA: 0x283EA14
	|-Dictionary<KeyPair<object, object>, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x28423E4 Offset: 0x28423E4 VA: 0x28423E4
	|-Dictionary<byte, CupWeekNumInfo>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2845D90 Offset: 0x2845D90 VA: 0x2845D90
	|-Dictionary<byte, bool>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x26E6ED8 Offset: 0x26E6ED8 VA: 0x26E6ED8
	|-Dictionary<byte, byte>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x26EA88C Offset: 0x26EA88C VA: 0x26EA88C
	|-Dictionary<byte, int>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x26EE19C Offset: 0x26EE19C VA: 0x26EE19C
	|-Dictionary<byte, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x26F1B2C Offset: 0x26F1B2C VA: 0x26F1B2C
	|-Dictionary<byte, float>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x26F5450 Offset: 0x26F5450 VA: 0x26F5450
	|-Dictionary<KeyValuePair<object, object>, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x26F8E14 Offset: 0x26F8E14 VA: 0x26F8E14
	|-Dictionary<DateTime, int>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x26FC808 Offset: 0x26FC808 VA: 0x26FC808
	|-Dictionary<double, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2700198 Offset: 0x2700198 VA: 0x2700198
	|-Dictionary<Guid, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x27759F0 Offset: 0x27759F0 VA: 0x27759F0
	|-Dictionary<short, byte>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x27793AC Offset: 0x27793AC VA: 0x27793AC
	|-Dictionary<short, DateTime>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x277CDA4 Offset: 0x277CDA4 VA: 0x277CDA4
	|-Dictionary<short, double>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x27807A0 Offset: 0x27807A0 VA: 0x27807A0
	|-Dictionary<short, short>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x278415C Offset: 0x278415C VA: 0x278415C
	|-Dictionary<short, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2787AEC Offset: 0x2787AEC VA: 0x2787AEC
	|-Dictionary<short, float>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x278B400 Offset: 0x278B400 VA: 0x278B400
	|-Dictionary<int, bool>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x278ED2C Offset: 0x278ED2C VA: 0x278ED2C
	|-Dictionary<int, byte>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x273B1AC Offset: 0x273B1AC VA: 0x273B1AC
	|-Dictionary<int, char>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x273EAC4 Offset: 0x273EAC4 VA: 0x273EAC4
	|-Dictionary<int, KeyValuePair<object, float>>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2742474 Offset: 0x2742474 VA: 0x2742474
	|-Dictionary<int, DateTime>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2745E6C Offset: 0x2745E6C VA: 0x2745E6C
	|-Dictionary<int, double>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2749868 Offset: 0x2749868 VA: 0x2749868
	|-Dictionary<int, short>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x274D168 Offset: 0x274D168 VA: 0x274D168
	|-Dictionary<int, int>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2750A60 Offset: 0x2750A60 VA: 0x2750A60
	|-Dictionary<int, Int32Enum>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2754364 Offset: 0x2754364 VA: 0x2754364
	|-Dictionary<int, long>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2757D60 Offset: 0x2757D60 VA: 0x2757D60
	|-Dictionary<int, IntPtr>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x275B75C Offset: 0x275B75C VA: 0x275B75C
	|-Dictionary<int, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|-Dictionary<int, TerrainUtility.TerrainMap>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x275F0EC Offset: 0x275F0EC VA: 0x275F0EC
	|-Dictionary<int, float>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2762A14 Offset: 0x2762A14 VA: 0x2762A14
	|-Dictionary<int, Vector3>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x27664D4 Offset: 0x27664D4 VA: 0x27664D4
	|-Dictionary<Int32Enum, bool>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2769E04 Offset: 0x2769E04 VA: 0x2769E04
	|-Dictionary<Int32Enum, double>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x276D7FC Offset: 0x276D7FC VA: 0x276D7FC
	|-Dictionary<Int32Enum, int>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x27710F4 Offset: 0x27710F4 VA: 0x27710F4
	|-Dictionary<Int32Enum, Int32Enum>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x264EA88 Offset: 0x264EA88 VA: 0x264EA88
	|-Dictionary<Int32Enum, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2652418 Offset: 0x2652418 VA: 0x2652418
	|-Dictionary<Int32Enum, float>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2655D2C Offset: 0x2655D2C VA: 0x2655D2C
	|-Dictionary<long, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x26596B0 Offset: 0x26596B0 VA: 0x26596B0
	|-Dictionary<IntPtr, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x265D094 Offset: 0x265D094 VA: 0x265D094
	|-Dictionary<object, ES2Header>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2660E64 Offset: 0x2660E64 VA: 0x2660E64
	|-Dictionary<object, ES2Tag>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2664C04 Offset: 0x2664C04 VA: 0x2664C04
	|-Dictionary<object, XPathNodeRef>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2668650 Offset: 0x2668650 VA: 0x2668650
	|-Dictionary<object, SQLiteConnection.IndexInfo>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x271CFA4 Offset: 0x271CFA4 VA: 0x271CFA4
	|-Dictionary<object, bool>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2720A20 Offset: 0x2720A20 VA: 0x2720A20
	|-Dictionary<object, byte>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2724480 Offset: 0x2724480 VA: 0x2724480
	|-Dictionary<object, Decimal>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2727E8C Offset: 0x2727E8C VA: 0x2727E8C
	|-Dictionary<object, double>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x272B8E0 Offset: 0x272B8E0 VA: 0x272B8E0
	|-Dictionary<object, short>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x272F334 Offset: 0x272F334 VA: 0x272F334
	|-Dictionary<object, int>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2732D88 Offset: 0x2732D88 VA: 0x2732D88
	|-Dictionary<object, Int32Enum>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x27367D8 Offset: 0x27367D8 VA: 0x27367D8
	|-Dictionary<object, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x26A1FE4 Offset: 0x26A1FE4 VA: 0x26A1FE4
	|-Dictionary<object, ResourceLocator>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x26A59F0 Offset: 0x26A59F0 VA: 0x26A59F0
	|-Dictionary<object, float>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x26A9448 Offset: 0x26A9448 VA: 0x26A9448
	|-Dictionary<object, uint>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x26ACE9C Offset: 0x26ACE9C VA: 0x26ACE9C
	|-Dictionary<object, UInt32Enum>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x26B08FC Offset: 0x26B08FC VA: 0x26B08FC
	|-Dictionary<object, Playable>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x26B4318 Offset: 0x26B4318 VA: 0x26B4318
	|-Dictionary<HandleRef, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x26B7CD4 Offset: 0x26B7CD4 VA: 0x26B7CD4
	|-Dictionary<float, int>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x26BB5F0 Offset: 0x26BB5F0 VA: 0x26BB5F0
	|-Dictionary<uint, int>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x285BE8C Offset: 0x285BE8C VA: 0x285BE8C
	|-Dictionary<uint, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x285F82C Offset: 0x285F82C VA: 0x285F82C
	|-Dictionary<ValueTuple<object, int>, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x28631EC Offset: 0x28631EC VA: 0x28631EC
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2866BD0 Offset: 0x2866BD0 VA: 0x2866BD0
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x286A94C Offset: 0x286A94C VA: 0x286A94C
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x286E778 Offset: 0x286E778 VA: 0x286E778
	|-Dictionary<Vector3, Vector3>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	*/

	// RVA: -1 Offset: -1 Slot: 37
	private IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CC628 Offset: 0x21CC628 VA: 0x21CC628
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x21D0054 Offset: 0x21D0054 VA: 0x21D0054
	|-Dictionary<ChartItemIndex, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x28300EC Offset: 0x28300EC VA: 0x28300EC
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2833C48 Offset: 0x2833C48 VA: 0x2833C48
	|-Dictionary<CompStatsInfo, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x28375DC Offset: 0x28375DC VA: 0x28375DC
	|-Dictionary<XPathNodeRef, XPathNodeRef>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x283B0BC Offset: 0x283B0BC VA: 0x283B0BC
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x283EA8C Offset: 0x283EA8C VA: 0x283EA8C
	|-Dictionary<KeyPair<object, object>, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x284245C Offset: 0x284245C VA: 0x284245C
	|-Dictionary<byte, CupWeekNumInfo>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2845E08 Offset: 0x2845E08 VA: 0x2845E08
	|-Dictionary<byte, bool>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x26E6F50 Offset: 0x26E6F50 VA: 0x26E6F50
	|-Dictionary<byte, byte>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x26EA904 Offset: 0x26EA904 VA: 0x26EA904
	|-Dictionary<byte, int>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x26EE214 Offset: 0x26EE214 VA: 0x26EE214
	|-Dictionary<byte, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x26F1BA4 Offset: 0x26F1BA4 VA: 0x26F1BA4
	|-Dictionary<byte, float>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x26F54C8 Offset: 0x26F54C8 VA: 0x26F54C8
	|-Dictionary<KeyValuePair<object, object>, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x26F8E8C Offset: 0x26F8E8C VA: 0x26F8E8C
	|-Dictionary<DateTime, int>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x26FC880 Offset: 0x26FC880 VA: 0x26FC880
	|-Dictionary<double, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2700210 Offset: 0x2700210 VA: 0x2700210
	|-Dictionary<Guid, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2775A68 Offset: 0x2775A68 VA: 0x2775A68
	|-Dictionary<short, byte>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2779424 Offset: 0x2779424 VA: 0x2779424
	|-Dictionary<short, DateTime>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x277CE1C Offset: 0x277CE1C VA: 0x277CE1C
	|-Dictionary<short, double>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2780818 Offset: 0x2780818 VA: 0x2780818
	|-Dictionary<short, short>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x27841D4 Offset: 0x27841D4 VA: 0x27841D4
	|-Dictionary<short, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2787B64 Offset: 0x2787B64 VA: 0x2787B64
	|-Dictionary<short, float>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x278B478 Offset: 0x278B478 VA: 0x278B478
	|-Dictionary<int, bool>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x278EDA4 Offset: 0x278EDA4 VA: 0x278EDA4
	|-Dictionary<int, byte>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x273B224 Offset: 0x273B224 VA: 0x273B224
	|-Dictionary<int, char>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x273EB3C Offset: 0x273EB3C VA: 0x273EB3C
	|-Dictionary<int, KeyValuePair<object, float>>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x27424EC Offset: 0x27424EC VA: 0x27424EC
	|-Dictionary<int, DateTime>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2745EE4 Offset: 0x2745EE4 VA: 0x2745EE4
	|-Dictionary<int, double>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x27498E0 Offset: 0x27498E0 VA: 0x27498E0
	|-Dictionary<int, short>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x274D1E0 Offset: 0x274D1E0 VA: 0x274D1E0
	|-Dictionary<int, int>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2750AD8 Offset: 0x2750AD8 VA: 0x2750AD8
	|-Dictionary<int, Int32Enum>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x27543DC Offset: 0x27543DC VA: 0x27543DC
	|-Dictionary<int, long>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2757DD8 Offset: 0x2757DD8 VA: 0x2757DD8
	|-Dictionary<int, IntPtr>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x275B7D4 Offset: 0x275B7D4 VA: 0x275B7D4
	|-Dictionary<int, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|-Dictionary<int, TerrainUtility.TerrainMap>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x275F164 Offset: 0x275F164 VA: 0x275F164
	|-Dictionary<int, float>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2762A8C Offset: 0x2762A8C VA: 0x2762A8C
	|-Dictionary<int, Vector3>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x276654C Offset: 0x276654C VA: 0x276654C
	|-Dictionary<Int32Enum, bool>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2769E7C Offset: 0x2769E7C VA: 0x2769E7C
	|-Dictionary<Int32Enum, double>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x276D874 Offset: 0x276D874 VA: 0x276D874
	|-Dictionary<Int32Enum, int>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x277116C Offset: 0x277116C VA: 0x277116C
	|-Dictionary<Int32Enum, Int32Enum>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x264EB00 Offset: 0x264EB00 VA: 0x264EB00
	|-Dictionary<Int32Enum, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2652490 Offset: 0x2652490 VA: 0x2652490
	|-Dictionary<Int32Enum, float>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2655DA4 Offset: 0x2655DA4 VA: 0x2655DA4
	|-Dictionary<long, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2659728 Offset: 0x2659728 VA: 0x2659728
	|-Dictionary<IntPtr, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x265D10C Offset: 0x265D10C VA: 0x265D10C
	|-Dictionary<object, ES2Header>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2660EDC Offset: 0x2660EDC VA: 0x2660EDC
	|-Dictionary<object, ES2Tag>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2664C7C Offset: 0x2664C7C VA: 0x2664C7C
	|-Dictionary<object, XPathNodeRef>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x26686C8 Offset: 0x26686C8 VA: 0x26686C8
	|-Dictionary<object, SQLiteConnection.IndexInfo>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x271D01C Offset: 0x271D01C VA: 0x271D01C
	|-Dictionary<object, bool>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2720A98 Offset: 0x2720A98 VA: 0x2720A98
	|-Dictionary<object, byte>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x27244F8 Offset: 0x27244F8 VA: 0x27244F8
	|-Dictionary<object, Decimal>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2727F04 Offset: 0x2727F04 VA: 0x2727F04
	|-Dictionary<object, double>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x272B958 Offset: 0x272B958 VA: 0x272B958
	|-Dictionary<object, short>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x272F3AC Offset: 0x272F3AC VA: 0x272F3AC
	|-Dictionary<object, int>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2732E00 Offset: 0x2732E00 VA: 0x2732E00
	|-Dictionary<object, Int32Enum>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2736850 Offset: 0x2736850 VA: 0x2736850
	|-Dictionary<object, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x26A205C Offset: 0x26A205C VA: 0x26A205C
	|-Dictionary<object, ResourceLocator>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x26A5A68 Offset: 0x26A5A68 VA: 0x26A5A68
	|-Dictionary<object, float>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x26A94C0 Offset: 0x26A94C0 VA: 0x26A94C0
	|-Dictionary<object, uint>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x26ACF14 Offset: 0x26ACF14 VA: 0x26ACF14
	|-Dictionary<object, UInt32Enum>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x26B0974 Offset: 0x26B0974 VA: 0x26B0974
	|-Dictionary<object, Playable>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x26B4390 Offset: 0x26B4390 VA: 0x26B4390
	|-Dictionary<HandleRef, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x26B7D4C Offset: 0x26B7D4C VA: 0x26B7D4C
	|-Dictionary<float, int>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x26BB668 Offset: 0x26BB668 VA: 0x26BB668
	|-Dictionary<uint, int>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x285BF04 Offset: 0x285BF04 VA: 0x285BF04
	|-Dictionary<uint, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x285F8A4 Offset: 0x285F8A4 VA: 0x285F8A4
	|-Dictionary<ValueTuple<object, int>, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2863264 Offset: 0x2863264 VA: 0x2863264
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x2866C48 Offset: 0x2866C48 VA: 0x2866C48
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x286A9C4 Offset: 0x286A9C4 VA: 0x286A9C4
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x286E7F0 Offset: 0x286E7F0 VA: 0x286E7F0
	|-Dictionary<Vector3, Vector3>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	*/

	// RVA: -1 Offset: -1
	public Dictionary.ValueCollection<TKey, TValue> get_Values() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21D00CC Offset: 0x21D00CC VA: 0x21D00CC
	|-Dictionary<ChartItemIndex, BarChart.BarObject>.get_Values
	|-Dictionary<ChartItemIndex, object>.get_Values
	|
	|-RVA: 0x264EB78 Offset: 0x264EB78 VA: 0x264EB78
	|-Dictionary<ConcernType, ConcernsTrigger>.get_Values
	|-Dictionary<Int32Enum, object>.get_Values
	|
	|-RVA: 0x26E6FC8 Offset: 0x26E6FC8 VA: 0x26E6FC8
	|-Dictionary<byte, byte>.get_Values
	|
	|-RVA: 0x26EA97C Offset: 0x26EA97C VA: 0x26EA97C
	|-Dictionary<byte, int>.get_Values
	|
	|-RVA: 0x26EE28C Offset: 0x26EE28C VA: 0x26EE28C
	|-Dictionary<byte, string>.get_Values
	|-Dictionary<byte, object>.get_Values
	|
	|-RVA: 0x278424C Offset: 0x278424C VA: 0x278424C
	|-Dictionary<short, CareerEntry>.get_Values
	|-Dictionary<short, Club>.get_Values
	|-Dictionary<short, PlayerSquad>.get_Values
	|-Dictionary<short, List<TransferWindow>>.get_Values
	|-Dictionary<short, TrophyList>.get_Values
	|-Dictionary<short, object>.get_Values
	|
	|-RVA: 0x275B84C Offset: 0x275B84C VA: 0x275B84C
	|-Dictionary<int, ContinentalComp>.get_Values
	|-Dictionary<int, CountryData>.get_Values
	|-Dictionary<int, CupData>.get_Values
	|-Dictionary<int, LeagueData>.get_Values
	|-Dictionary<int, ManagerData>.get_Values
	|-Dictionary<int, PlayerData>.get_Values
	|-Dictionary<int, string>.get_Values
	|-Dictionary<int, PointerEventData>.get_Values
	|-Dictionary<int, cPlayer>.get_Values
	|-Dictionary<int, object>.get_Values
	|
	|-RVA: 0x273EBB4 Offset: 0x273EBB4 VA: 0x273EBB4
	|-Dictionary<int, KeyValuePair<string, float>>.get_Values
	|-Dictionary<int, KeyValuePair<object, float>>.get_Values
	|
	|-RVA: 0x2745F5C Offset: 0x2745F5C VA: 0x2745F5C
	|-Dictionary<int, double>.get_Values
	|
	|-RVA: 0x2757E50 Offset: 0x2757E50 VA: 0x2757E50
	|-Dictionary<int, IntPtr>.get_Values
	|
	|-RVA: 0x27368C8 Offset: 0x27368C8 VA: 0x27368C8
	|-Dictionary<string, BillboardText>.get_Values
	|-Dictionary<string, CareerEntryList>.get_Values
	|-Dictionary<string, BaseScrollableCategoryData>.get_Values
	|-Dictionary<string, Participant>.get_Values
	|-Dictionary<string, MultiplayerParticipant>.get_Values
	|-Dictionary<string, GraphAnimation.InnerAnimation>.get_Values
	|-Dictionary<string, TableMapping>.get_Values
	|-Dictionary<string, SeasonHistory>.get_Values
	|-Dictionary<string, Dictionary<int, BillboardText>>.get_Values
	|-Dictionary<string, PropertyDescriptor>.get_Values
	|-Dictionary<string, WebConnectionGroup>.get_Values
	|-Dictionary<string, DtdParser.UndeclaredNotation>.get_Values
	|-Dictionary<string, SchemaNotation>.get_Values
	|-Dictionary<string, XmlSqlBinaryReader.NamespaceDecl>.get_Values
	|-Dictionary<string, GUIStyle>.get_Values
	|-Dictionary<XmlQualifiedName, SchemaAttDef>.get_Values
	|-Dictionary<XmlQualifiedName, SchemaElementDecl>.get_Values
	|-Dictionary<XmlQualifiedName, SchemaEntity>.get_Values
	|-Dictionary<object, object>.get_Values
	|
	|-RVA: 0x21CC6A0 Offset: 0x21CC6A0 VA: 0x21CC6A0
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.get_Values
	|
	|-RVA: 0x2830164 Offset: 0x2830164 VA: 0x2830164
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.get_Values
	|
	|-RVA: 0x2833CC0 Offset: 0x2833CC0 VA: 0x2833CC0
	|-Dictionary<CompStatsInfo, object>.get_Values
	|
	|-RVA: 0x2837654 Offset: 0x2837654 VA: 0x2837654
	|-Dictionary<XPathNodeRef, XPathNodeRef>.get_Values
	|
	|-RVA: 0x283B134 Offset: 0x283B134 VA: 0x283B134
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.get_Values
	|
	|-RVA: 0x283EB04 Offset: 0x283EB04 VA: 0x283EB04
	|-Dictionary<KeyPair<object, object>, object>.get_Values
	|
	|-RVA: 0x28424D4 Offset: 0x28424D4 VA: 0x28424D4
	|-Dictionary<byte, CupWeekNumInfo>.get_Values
	|
	|-RVA: 0x2845E80 Offset: 0x2845E80 VA: 0x2845E80
	|-Dictionary<byte, bool>.get_Values
	|
	|-RVA: 0x26F1C1C Offset: 0x26F1C1C VA: 0x26F1C1C
	|-Dictionary<byte, float>.get_Values
	|
	|-RVA: 0x26F5540 Offset: 0x26F5540 VA: 0x26F5540
	|-Dictionary<KeyValuePair<object, object>, object>.get_Values
	|
	|-RVA: 0x26F8F04 Offset: 0x26F8F04 VA: 0x26F8F04
	|-Dictionary<DateTime, int>.get_Values
	|
	|-RVA: 0x26FC8F8 Offset: 0x26FC8F8 VA: 0x26FC8F8
	|-Dictionary<double, object>.get_Values
	|
	|-RVA: 0x2700288 Offset: 0x2700288 VA: 0x2700288
	|-Dictionary<Guid, object>.get_Values
	|
	|-RVA: 0x2775AE0 Offset: 0x2775AE0 VA: 0x2775AE0
	|-Dictionary<short, byte>.get_Values
	|
	|-RVA: 0x277949C Offset: 0x277949C VA: 0x277949C
	|-Dictionary<short, DateTime>.get_Values
	|
	|-RVA: 0x277CE94 Offset: 0x277CE94 VA: 0x277CE94
	|-Dictionary<short, double>.get_Values
	|
	|-RVA: 0x2780890 Offset: 0x2780890 VA: 0x2780890
	|-Dictionary<short, short>.get_Values
	|
	|-RVA: 0x2787BDC Offset: 0x2787BDC VA: 0x2787BDC
	|-Dictionary<short, float>.get_Values
	|
	|-RVA: 0x278B4F0 Offset: 0x278B4F0 VA: 0x278B4F0
	|-Dictionary<int, bool>.get_Values
	|
	|-RVA: 0x278EE1C Offset: 0x278EE1C VA: 0x278EE1C
	|-Dictionary<int, byte>.get_Values
	|
	|-RVA: 0x273B29C Offset: 0x273B29C VA: 0x273B29C
	|-Dictionary<int, char>.get_Values
	|
	|-RVA: 0x2742564 Offset: 0x2742564 VA: 0x2742564
	|-Dictionary<int, DateTime>.get_Values
	|
	|-RVA: 0x2749958 Offset: 0x2749958 VA: 0x2749958
	|-Dictionary<int, short>.get_Values
	|
	|-RVA: 0x274D258 Offset: 0x274D258 VA: 0x274D258
	|-Dictionary<int, int>.get_Values
	|
	|-RVA: 0x2750B50 Offset: 0x2750B50 VA: 0x2750B50
	|-Dictionary<int, Int32Enum>.get_Values
	|
	|-RVA: 0x2754454 Offset: 0x2754454 VA: 0x2754454
	|-Dictionary<int, long>.get_Values
	|
	|-RVA: 0x275F1DC Offset: 0x275F1DC VA: 0x275F1DC
	|-Dictionary<int, float>.get_Values
	|
	|-RVA: 0x2762B04 Offset: 0x2762B04 VA: 0x2762B04
	|-Dictionary<int, Vector3>.get_Values
	|
	|-RVA: 0x27665C4 Offset: 0x27665C4 VA: 0x27665C4
	|-Dictionary<Int32Enum, bool>.get_Values
	|
	|-RVA: 0x2769EF4 Offset: 0x2769EF4 VA: 0x2769EF4
	|-Dictionary<Int32Enum, double>.get_Values
	|
	|-RVA: 0x276D8EC Offset: 0x276D8EC VA: 0x276D8EC
	|-Dictionary<Int32Enum, int>.get_Values
	|
	|-RVA: 0x27711E4 Offset: 0x27711E4 VA: 0x27711E4
	|-Dictionary<Int32Enum, Int32Enum>.get_Values
	|
	|-RVA: 0x2652508 Offset: 0x2652508 VA: 0x2652508
	|-Dictionary<Int32Enum, float>.get_Values
	|
	|-RVA: 0x2655E1C Offset: 0x2655E1C VA: 0x2655E1C
	|-Dictionary<long, object>.get_Values
	|
	|-RVA: 0x26597A0 Offset: 0x26597A0 VA: 0x26597A0
	|-Dictionary<IntPtr, object>.get_Values
	|
	|-RVA: 0x265D184 Offset: 0x265D184 VA: 0x265D184
	|-Dictionary<object, ES2Header>.get_Values
	|
	|-RVA: 0x2660F54 Offset: 0x2660F54 VA: 0x2660F54
	|-Dictionary<object, ES2Tag>.get_Values
	|
	|-RVA: 0x2664CF4 Offset: 0x2664CF4 VA: 0x2664CF4
	|-Dictionary<object, XPathNodeRef>.get_Values
	|
	|-RVA: 0x2668740 Offset: 0x2668740 VA: 0x2668740
	|-Dictionary<object, SQLiteConnection.IndexInfo>.get_Values
	|
	|-RVA: 0x271D094 Offset: 0x271D094 VA: 0x271D094
	|-Dictionary<object, bool>.get_Values
	|
	|-RVA: 0x2720B10 Offset: 0x2720B10 VA: 0x2720B10
	|-Dictionary<object, byte>.get_Values
	|
	|-RVA: 0x2724570 Offset: 0x2724570 VA: 0x2724570
	|-Dictionary<object, Decimal>.get_Values
	|
	|-RVA: 0x2727F7C Offset: 0x2727F7C VA: 0x2727F7C
	|-Dictionary<object, double>.get_Values
	|
	|-RVA: 0x272B9D0 Offset: 0x272B9D0 VA: 0x272B9D0
	|-Dictionary<object, short>.get_Values
	|
	|-RVA: 0x272F424 Offset: 0x272F424 VA: 0x272F424
	|-Dictionary<object, int>.get_Values
	|
	|-RVA: 0x2732E78 Offset: 0x2732E78 VA: 0x2732E78
	|-Dictionary<object, Int32Enum>.get_Values
	|
	|-RVA: 0x26A20D4 Offset: 0x26A20D4 VA: 0x26A20D4
	|-Dictionary<object, ResourceLocator>.get_Values
	|
	|-RVA: 0x26A5AE0 Offset: 0x26A5AE0 VA: 0x26A5AE0
	|-Dictionary<object, float>.get_Values
	|
	|-RVA: 0x26A9538 Offset: 0x26A9538 VA: 0x26A9538
	|-Dictionary<object, uint>.get_Values
	|
	|-RVA: 0x26ACF8C Offset: 0x26ACF8C VA: 0x26ACF8C
	|-Dictionary<object, UInt32Enum>.get_Values
	|
	|-RVA: 0x26B09EC Offset: 0x26B09EC VA: 0x26B09EC
	|-Dictionary<object, Playable>.get_Values
	|
	|-RVA: 0x26B4408 Offset: 0x26B4408 VA: 0x26B4408
	|-Dictionary<HandleRef, object>.get_Values
	|
	|-RVA: 0x26B7DC4 Offset: 0x26B7DC4 VA: 0x26B7DC4
	|-Dictionary<float, int>.get_Values
	|
	|-RVA: 0x26BB6E0 Offset: 0x26BB6E0 VA: 0x26BB6E0
	|-Dictionary<uint, int>.get_Values
	|
	|-RVA: 0x285BF7C Offset: 0x285BF7C VA: 0x285BF7C
	|-Dictionary<uint, object>.get_Values
	|
	|-RVA: 0x285F91C Offset: 0x285F91C VA: 0x285F91C
	|-Dictionary<ValueTuple<object, int>, object>.get_Values
	|
	|-RVA: 0x28632DC Offset: 0x28632DC VA: 0x28632DC
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.get_Values
	|
	|-RVA: 0x2866CC0 Offset: 0x2866CC0 VA: 0x2866CC0
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.get_Values
	|
	|-RVA: 0x286AA3C Offset: 0x286AA3C VA: 0x286AA3C
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.get_Values
	|
	|-RVA: 0x286E868 Offset: 0x286E868 VA: 0x286E868
	|-Dictionary<Vector3, Vector3>.get_Values
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.get_Values() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CC718 Offset: 0x21CC718 VA: 0x21CC718
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x21D0144 Offset: 0x21D0144 VA: 0x21D0144
	|-Dictionary<ChartItemIndex, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x28301DC Offset: 0x28301DC VA: 0x28301DC
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2833D38 Offset: 0x2833D38 VA: 0x2833D38
	|-Dictionary<CompStatsInfo, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x28376CC Offset: 0x28376CC VA: 0x28376CC
	|-Dictionary<XPathNodeRef, XPathNodeRef>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x283B1AC Offset: 0x283B1AC VA: 0x283B1AC
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x283EB7C Offset: 0x283EB7C VA: 0x283EB7C
	|-Dictionary<KeyPair<object, object>, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x284254C Offset: 0x284254C VA: 0x284254C
	|-Dictionary<byte, CupWeekNumInfo>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2845EF8 Offset: 0x2845EF8 VA: 0x2845EF8
	|-Dictionary<byte, bool>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x26E7040 Offset: 0x26E7040 VA: 0x26E7040
	|-Dictionary<byte, byte>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x26EA9F4 Offset: 0x26EA9F4 VA: 0x26EA9F4
	|-Dictionary<byte, int>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x26EE304 Offset: 0x26EE304 VA: 0x26EE304
	|-Dictionary<byte, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x26F1C94 Offset: 0x26F1C94 VA: 0x26F1C94
	|-Dictionary<byte, float>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x26F55B8 Offset: 0x26F55B8 VA: 0x26F55B8
	|-Dictionary<KeyValuePair<object, object>, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x26F8F7C Offset: 0x26F8F7C VA: 0x26F8F7C
	|-Dictionary<DateTime, int>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x26FC970 Offset: 0x26FC970 VA: 0x26FC970
	|-Dictionary<double, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2700300 Offset: 0x2700300 VA: 0x2700300
	|-Dictionary<Guid, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2775B58 Offset: 0x2775B58 VA: 0x2775B58
	|-Dictionary<short, byte>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2779514 Offset: 0x2779514 VA: 0x2779514
	|-Dictionary<short, DateTime>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x277CF0C Offset: 0x277CF0C VA: 0x277CF0C
	|-Dictionary<short, double>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2780908 Offset: 0x2780908 VA: 0x2780908
	|-Dictionary<short, short>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x27842C4 Offset: 0x27842C4 VA: 0x27842C4
	|-Dictionary<short, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2787C54 Offset: 0x2787C54 VA: 0x2787C54
	|-Dictionary<short, float>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x278B568 Offset: 0x278B568 VA: 0x278B568
	|-Dictionary<int, bool>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x278EE94 Offset: 0x278EE94 VA: 0x278EE94
	|-Dictionary<int, byte>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x273B314 Offset: 0x273B314 VA: 0x273B314
	|-Dictionary<int, char>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x273EC2C Offset: 0x273EC2C VA: 0x273EC2C
	|-Dictionary<int, KeyValuePair<object, float>>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x27425DC Offset: 0x27425DC VA: 0x27425DC
	|-Dictionary<int, DateTime>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2745FD4 Offset: 0x2745FD4 VA: 0x2745FD4
	|-Dictionary<int, double>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x27499D0 Offset: 0x27499D0 VA: 0x27499D0
	|-Dictionary<int, short>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x274D2D0 Offset: 0x274D2D0 VA: 0x274D2D0
	|-Dictionary<int, int>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2750BC8 Offset: 0x2750BC8 VA: 0x2750BC8
	|-Dictionary<int, Int32Enum>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x27544CC Offset: 0x27544CC VA: 0x27544CC
	|-Dictionary<int, long>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2757EC8 Offset: 0x2757EC8 VA: 0x2757EC8
	|-Dictionary<int, IntPtr>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x275B8C4 Offset: 0x275B8C4 VA: 0x275B8C4
	|-Dictionary<int, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|-Dictionary<int, TerrainUtility.TerrainMap>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x275F254 Offset: 0x275F254 VA: 0x275F254
	|-Dictionary<int, float>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2762B7C Offset: 0x2762B7C VA: 0x2762B7C
	|-Dictionary<int, Vector3>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x276663C Offset: 0x276663C VA: 0x276663C
	|-Dictionary<Int32Enum, bool>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2769F6C Offset: 0x2769F6C VA: 0x2769F6C
	|-Dictionary<Int32Enum, double>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x276D964 Offset: 0x276D964 VA: 0x276D964
	|-Dictionary<Int32Enum, int>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x277125C Offset: 0x277125C VA: 0x277125C
	|-Dictionary<Int32Enum, Int32Enum>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x264EBF0 Offset: 0x264EBF0 VA: 0x264EBF0
	|-Dictionary<Int32Enum, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2652580 Offset: 0x2652580 VA: 0x2652580
	|-Dictionary<Int32Enum, float>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2655E94 Offset: 0x2655E94 VA: 0x2655E94
	|-Dictionary<long, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2659818 Offset: 0x2659818 VA: 0x2659818
	|-Dictionary<IntPtr, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x265D1FC Offset: 0x265D1FC VA: 0x265D1FC
	|-Dictionary<object, ES2Header>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2660FCC Offset: 0x2660FCC VA: 0x2660FCC
	|-Dictionary<object, ES2Tag>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2664D6C Offset: 0x2664D6C VA: 0x2664D6C
	|-Dictionary<object, XPathNodeRef>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x26687B8 Offset: 0x26687B8 VA: 0x26687B8
	|-Dictionary<object, SQLiteConnection.IndexInfo>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x271D10C Offset: 0x271D10C VA: 0x271D10C
	|-Dictionary<object, bool>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2720B88 Offset: 0x2720B88 VA: 0x2720B88
	|-Dictionary<object, byte>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x27245E8 Offset: 0x27245E8 VA: 0x27245E8
	|-Dictionary<object, Decimal>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2727FF4 Offset: 0x2727FF4 VA: 0x2727FF4
	|-Dictionary<object, double>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x272BA48 Offset: 0x272BA48 VA: 0x272BA48
	|-Dictionary<object, short>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x272F49C Offset: 0x272F49C VA: 0x272F49C
	|-Dictionary<object, int>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2732EF0 Offset: 0x2732EF0 VA: 0x2732EF0
	|-Dictionary<object, Int32Enum>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2736940 Offset: 0x2736940 VA: 0x2736940
	|-Dictionary<object, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x26A214C Offset: 0x26A214C VA: 0x26A214C
	|-Dictionary<object, ResourceLocator>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x26A5B58 Offset: 0x26A5B58 VA: 0x26A5B58
	|-Dictionary<object, float>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x26A95B0 Offset: 0x26A95B0 VA: 0x26A95B0
	|-Dictionary<object, uint>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x26AD004 Offset: 0x26AD004 VA: 0x26AD004
	|-Dictionary<object, UInt32Enum>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x26B0A64 Offset: 0x26B0A64 VA: 0x26B0A64
	|-Dictionary<object, Playable>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x26B4480 Offset: 0x26B4480 VA: 0x26B4480
	|-Dictionary<HandleRef, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x26B7E3C Offset: 0x26B7E3C VA: 0x26B7E3C
	|-Dictionary<float, int>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x26BB758 Offset: 0x26BB758 VA: 0x26BB758
	|-Dictionary<uint, int>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x285BFF4 Offset: 0x285BFF4 VA: 0x285BFF4
	|-Dictionary<uint, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x285F994 Offset: 0x285F994 VA: 0x285F994
	|-Dictionary<ValueTuple<object, int>, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2863354 Offset: 0x2863354 VA: 0x2863354
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2866D38 Offset: 0x2866D38 VA: 0x2866D38
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x286AAB4 Offset: 0x286AAB4 VA: 0x286AAB4
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x286E8E0 Offset: 0x286E8E0 VA: 0x286E8E0
	|-Dictionary<Vector3, Vector3>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	*/

	// RVA: -1 Offset: -1 Slot: 38
	private IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CC790 Offset: 0x21CC790 VA: 0x21CC790
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x21D01BC Offset: 0x21D01BC VA: 0x21D01BC
	|-Dictionary<ChartItemIndex, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2830254 Offset: 0x2830254 VA: 0x2830254
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2833DB0 Offset: 0x2833DB0 VA: 0x2833DB0
	|-Dictionary<CompStatsInfo, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2837744 Offset: 0x2837744 VA: 0x2837744
	|-Dictionary<XPathNodeRef, XPathNodeRef>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x283B224 Offset: 0x283B224 VA: 0x283B224
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x283EBF4 Offset: 0x283EBF4 VA: 0x283EBF4
	|-Dictionary<KeyPair<object, object>, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x28425C4 Offset: 0x28425C4 VA: 0x28425C4
	|-Dictionary<byte, CupWeekNumInfo>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2845F70 Offset: 0x2845F70 VA: 0x2845F70
	|-Dictionary<byte, bool>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x26E70B8 Offset: 0x26E70B8 VA: 0x26E70B8
	|-Dictionary<byte, byte>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x26EAA6C Offset: 0x26EAA6C VA: 0x26EAA6C
	|-Dictionary<byte, int>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x26EE37C Offset: 0x26EE37C VA: 0x26EE37C
	|-Dictionary<byte, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x26F1D0C Offset: 0x26F1D0C VA: 0x26F1D0C
	|-Dictionary<byte, float>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x26F5630 Offset: 0x26F5630 VA: 0x26F5630
	|-Dictionary<KeyValuePair<object, object>, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x26F8FF4 Offset: 0x26F8FF4 VA: 0x26F8FF4
	|-Dictionary<DateTime, int>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x26FC9E8 Offset: 0x26FC9E8 VA: 0x26FC9E8
	|-Dictionary<double, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2700378 Offset: 0x2700378 VA: 0x2700378
	|-Dictionary<Guid, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2775BD0 Offset: 0x2775BD0 VA: 0x2775BD0
	|-Dictionary<short, byte>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x277958C Offset: 0x277958C VA: 0x277958C
	|-Dictionary<short, DateTime>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x277CF84 Offset: 0x277CF84 VA: 0x277CF84
	|-Dictionary<short, double>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2780980 Offset: 0x2780980 VA: 0x2780980
	|-Dictionary<short, short>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x278433C Offset: 0x278433C VA: 0x278433C
	|-Dictionary<short, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2787CCC Offset: 0x2787CCC VA: 0x2787CCC
	|-Dictionary<short, float>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x278B5E0 Offset: 0x278B5E0 VA: 0x278B5E0
	|-Dictionary<int, bool>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x278EF0C Offset: 0x278EF0C VA: 0x278EF0C
	|-Dictionary<int, byte>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x273B38C Offset: 0x273B38C VA: 0x273B38C
	|-Dictionary<int, char>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x273ECA4 Offset: 0x273ECA4 VA: 0x273ECA4
	|-Dictionary<int, KeyValuePair<object, float>>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2742654 Offset: 0x2742654 VA: 0x2742654
	|-Dictionary<int, DateTime>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x274604C Offset: 0x274604C VA: 0x274604C
	|-Dictionary<int, double>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2749A48 Offset: 0x2749A48 VA: 0x2749A48
	|-Dictionary<int, short>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x274D348 Offset: 0x274D348 VA: 0x274D348
	|-Dictionary<int, int>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2750C40 Offset: 0x2750C40 VA: 0x2750C40
	|-Dictionary<int, Int32Enum>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2754544 Offset: 0x2754544 VA: 0x2754544
	|-Dictionary<int, long>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2757F40 Offset: 0x2757F40 VA: 0x2757F40
	|-Dictionary<int, IntPtr>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x275B93C Offset: 0x275B93C VA: 0x275B93C
	|-Dictionary<int, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|-Dictionary<int, TerrainUtility.TerrainMap>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x275F2CC Offset: 0x275F2CC VA: 0x275F2CC
	|-Dictionary<int, float>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2762BF4 Offset: 0x2762BF4 VA: 0x2762BF4
	|-Dictionary<int, Vector3>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x27666B4 Offset: 0x27666B4 VA: 0x27666B4
	|-Dictionary<Int32Enum, bool>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2769FE4 Offset: 0x2769FE4 VA: 0x2769FE4
	|-Dictionary<Int32Enum, double>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x276D9DC Offset: 0x276D9DC VA: 0x276D9DC
	|-Dictionary<Int32Enum, int>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x27712D4 Offset: 0x27712D4 VA: 0x27712D4
	|-Dictionary<Int32Enum, Int32Enum>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x264EC68 Offset: 0x264EC68 VA: 0x264EC68
	|-Dictionary<Int32Enum, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x26525F8 Offset: 0x26525F8 VA: 0x26525F8
	|-Dictionary<Int32Enum, float>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2655F0C Offset: 0x2655F0C VA: 0x2655F0C
	|-Dictionary<long, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2659890 Offset: 0x2659890 VA: 0x2659890
	|-Dictionary<IntPtr, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x265D274 Offset: 0x265D274 VA: 0x265D274
	|-Dictionary<object, ES2Header>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2661044 Offset: 0x2661044 VA: 0x2661044
	|-Dictionary<object, ES2Tag>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2664DE4 Offset: 0x2664DE4 VA: 0x2664DE4
	|-Dictionary<object, XPathNodeRef>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2668830 Offset: 0x2668830 VA: 0x2668830
	|-Dictionary<object, SQLiteConnection.IndexInfo>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x271D184 Offset: 0x271D184 VA: 0x271D184
	|-Dictionary<object, bool>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2720C00 Offset: 0x2720C00 VA: 0x2720C00
	|-Dictionary<object, byte>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2724660 Offset: 0x2724660 VA: 0x2724660
	|-Dictionary<object, Decimal>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x272806C Offset: 0x272806C VA: 0x272806C
	|-Dictionary<object, double>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x272BAC0 Offset: 0x272BAC0 VA: 0x272BAC0
	|-Dictionary<object, short>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x272F514 Offset: 0x272F514 VA: 0x272F514
	|-Dictionary<object, int>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2732F68 Offset: 0x2732F68 VA: 0x2732F68
	|-Dictionary<object, Int32Enum>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x27369B8 Offset: 0x27369B8 VA: 0x27369B8
	|-Dictionary<object, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x26A21C4 Offset: 0x26A21C4 VA: 0x26A21C4
	|-Dictionary<object, ResourceLocator>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x26A5BD0 Offset: 0x26A5BD0 VA: 0x26A5BD0
	|-Dictionary<object, float>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x26A9628 Offset: 0x26A9628 VA: 0x26A9628
	|-Dictionary<object, uint>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x26AD07C Offset: 0x26AD07C VA: 0x26AD07C
	|-Dictionary<object, UInt32Enum>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x26B0ADC Offset: 0x26B0ADC VA: 0x26B0ADC
	|-Dictionary<object, Playable>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x26B44F8 Offset: 0x26B44F8 VA: 0x26B44F8
	|-Dictionary<HandleRef, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x26B7EB4 Offset: 0x26B7EB4 VA: 0x26B7EB4
	|-Dictionary<float, int>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x26BB7D0 Offset: 0x26BB7D0 VA: 0x26BB7D0
	|-Dictionary<uint, int>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x285C06C Offset: 0x285C06C VA: 0x285C06C
	|-Dictionary<uint, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x285FA0C Offset: 0x285FA0C VA: 0x285FA0C
	|-Dictionary<ValueTuple<object, int>, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x28633CC Offset: 0x28633CC VA: 0x28633CC
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x2866DB0 Offset: 0x2866DB0 VA: 0x2866DB0
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x286AB2C Offset: 0x286AB2C VA: 0x286AB2C
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x286E958 Offset: 0x286E958 VA: 0x286E958
	|-Dictionary<Vector3, Vector3>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	*/

	// RVA: -1 Offset: -1 Slot: 36
	public TValue get_Item(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x264ECE0 Offset: 0x264ECE0 VA: 0x264ECE0
	|-Dictionary<BalanceType, List<double>>.get_Item
	|-Dictionary<ClubProfileScreen.ClubTabs, GameObject>.get_Item
	|-Dictionary<ClubTransfersScreen.ClubTransfersTabs, GameObject>.get_Item
	|-Dictionary<ConcernType, ConcernsTrigger>.get_Item
	|-Dictionary<DebugDataTool.Tabs, string>.get_Item
	|-Dictionary<FinanceScreen.FinanceTabs, GameObject>.get_Item
	|-Dictionary<GraphDataFiller.DataType, GraphDataFiller.CategoryLoader>.get_Item
	|-Dictionary<GraphDataFiller.VectorFormat, GraphDataFiller.VectorFormatData>.get_Item
	|-Dictionary<LeagueTableScreen.ViewOption, string>.get_Item
	|-Dictionary<MatchReportScreen.MatchReportTabs, GameObject>.get_Item
	|-Dictionary<MatchReportScreen.MatchReportTabs, Button>.get_Item
	|-Dictionary<MenuSideBar.SecondSideBars, GameObject>.get_Item
	|-Dictionary<PlayerCardType, GameObject>.get_Item
	|-Dictionary<PlayerProfileContractScreen.ContractScreens, GameObject>.get_Item
	|-Dictionary<PlayerProfileScreen.BonusActions, GameObject>.get_Item
	|-Dictionary<PlayerProfileScreen.PlayerActions, GameObject>.get_Item
	|-Dictionary<PlayerProfileScreen.PlayerTabs, GameObject>.get_Item
	|-Dictionary<ScoutAssignmentTypes, ScoutAssignmentTypeDefaults>.get_Item
	|-Dictionary<SeController.PitchPlayerType, Material>.get_Item
	|-Dictionary<SquadReportController.SquadTab, GameObject>.get_Item
	|-Dictionary<Tactics.PlayerRoles, List<Vector2>>.get_Item
	|-Dictionary<Tactics.TacticalPos, Tactics.PlayerRoles[]>.get_Item
	|-Dictionary<AppStore, string>.get_Item
	|-Dictionary<SystemLanguage, string>.get_Item
	|-Dictionary<WorldNewsScreen.NewsFeedTabs, Transform>.get_Item
	|-Dictionary<Int32Enum, object>.get_Item
	|
	|-RVA: 0x276A05C Offset: 0x276A05C VA: 0x276A05C
	|-Dictionary<BalanceType, double>.get_Item
	|-Dictionary<Int32Enum, double>.get_Item
	|
	|-RVA: 0x276672C Offset: 0x276672C VA: 0x276672C
	|-Dictionary<ClubTransfersScreen.ClubTransfersTabs, bool>.get_Item
	|-Dictionary<Int32Enum, bool>.get_Item
	|
	|-RVA: 0x2833E28 Offset: 0x2833E28 VA: 0x2833E28
	|-Dictionary<CompStatsInfo, CompetitionStatsContainer>.get_Item
	|-Dictionary<CompStatsInfo, object>.get_Item
	|
	|-RVA: 0x277134C Offset: 0x277134C VA: 0x277134C
	|-Dictionary<Types.ParticipantStatus, Participant.ParticipantStatus>.get_Item
	|-Dictionary<Int32Enum, Int32Enum>.get_Item
	|
	|-RVA: 0x28377BC Offset: 0x28377BC VA: 0x28377BC
	|-Dictionary<XPathNodeRef, XPathNodeRef>.get_Item
	|
	|-RVA: 0x2736A30 Offset: 0x2736A30 VA: 0x2736A30
	|-Dictionary<ExprCall, Expression>.get_Item
	|-Dictionary<Name, string>.get_Item
	|-Dictionary<DataRow, DataRowView>.get_Item
	|-Dictionary<DataTable, List<DataTable>>.get_Item
	|-Dictionary<string, Cache>.get_Item
	|-Dictionary<string, CareerEntryList>.get_Item
	|-Dictionary<string, BaseScrollableCategoryData>.get_Item
	|-Dictionary<string, Fixture>.get_Item
	|-Dictionary<string, Participant>.get_Item
	|-Dictionary<string, MultiplayerParticipant>.get_Item
	|-Dictionary<string, Reporter.Log>.get_Item
	|-Dictionary<string, SeasonHistory>.get_Item
	|-Dictionary<string, SeasonStatsContainer>.get_Item
	|-Dictionary<string, JSONNode>.get_Item
	|-Dictionary<string, Dictionary<string, object>>.get_Item
	|-Dictionary<string, List<double>>.get_Item
	|-Dictionary<string, DataColumn>.get_Item
	|-Dictionary<string, HeaderInfo>.get_Item
	|-Dictionary<string, HttpHeaders.HeaderBucket>.get_Item
	|-Dictionary<string, object>.get_Item
	|-Dictionary<string, Type>.get_Item
	|-Dictionary<string, JSONNode>.get_Item
	|-Dictionary<string, Color32[]>.get_Item
	|-Dictionary<string, GameObject>.get_Item
	|-Dictionary<string, Material>.get_Item
	|-Dictionary<string, Sprite>.get_Item
	|-Dictionary<string, Transform>.get_Item
	|-Dictionary<string, WeatherStaticData.WeatherPattern>.get_Item
	|-Dictionary<string, cSquad.cPendingRes>.get_Item
	|-Dictionary<string, cSquad>.get_Item
	|-Dictionary<string, cTeam>.get_Item
	|-Dictionary<string, cTeamState>.get_Item
	|-Dictionary<string, cTeamStats>.get_Item
	|-Dictionary<Thread, StackTrace>.get_Item
	|-Dictionary<cPlayer, Transform>.get_Item
	|-Dictionary<object, object>.get_Item
	|-Dictionary<string, string>.get_Item
	|
	|-RVA: 0x276DA54 Offset: 0x276DA54 VA: 0x276DA54
	|-Dictionary<RGYBCompatibility, int>.get_Item
	|-Dictionary<ScoutStartAssignmentModal.ScoutAssignmentParameter, int>.get_Item
	|-Dictionary<Training.TrainingSession, int>.get_Item
	|-Dictionary<ePlayerSquadStatus, int>.get_Item
	|-Dictionary<Int32Enum, int>.get_Item
	|
	|-RVA: 0x284263C Offset: 0x284263C VA: 0x284263C
	|-Dictionary<byte, CupWeekNumInfo>.get_Item
	|
	|-RVA: 0x2845FE8 Offset: 0x2845FE8 VA: 0x2845FE8
	|-Dictionary<byte, bool>.get_Item
	|
	|-RVA: 0x26E7130 Offset: 0x26E7130 VA: 0x26E7130
	|-Dictionary<byte, byte>.get_Item
	|
	|-RVA: 0x26EE3F4 Offset: 0x26EE3F4 VA: 0x26EE3F4
	|-Dictionary<byte, byte[,][]>.get_Item
	|-Dictionary<byte, List<string>>.get_Item
	|-Dictionary<byte, string>.get_Item
	|-Dictionary<byte, object>.get_Item
	|
	|-RVA: 0x26EAAE4 Offset: 0x26EAAE4 VA: 0x26EAAE4
	|-Dictionary<byte, int>.get_Item
	|
	|-RVA: 0x26F1D84 Offset: 0x26F1D84 VA: 0x26F1D84
	|-Dictionary<byte, float>.get_Item
	|
	|-RVA: 0x26F906C Offset: 0x26F906C VA: 0x26F906C
	|-Dictionary<DateTime, int>.get_Item
	|
	|-RVA: 0x27843B4 Offset: 0x27843B4 VA: 0x27843B4
	|-Dictionary<short, CareerEntry>.get_Item
	|-Dictionary<short, Club>.get_Item
	|-Dictionary<short, LeagueTableScreen.DetailedStat>.get_Item
	|-Dictionary<short, ListInt>.get_Item
	|-Dictionary<short, PlayerSquad>.get_Item
	|-Dictionary<short, PromoAdvertInteraction>.get_Item
	|-Dictionary<short, StadiumStaticData.StadiumBuilding>.get_Item
	|-Dictionary<short, StatContainer>.get_Item
	|-Dictionary<short, List<short>>.get_Item
	|-Dictionary<short, List<int>>.get_Item
	|-Dictionary<short, List<string>>.get_Item
	|-Dictionary<short, List<TransferWindow>>.get_Item
	|-Dictionary<short, string>.get_Item
	|-Dictionary<short, TrophyList>.get_Item
	|-Dictionary<short, object>.get_Item
	|
	|-RVA: 0x2775C48 Offset: 0x2775C48 VA: 0x2775C48
	|-Dictionary<short, byte>.get_Item
	|
	|-RVA: 0x2779604 Offset: 0x2779604 VA: 0x2779604
	|-Dictionary<short, DateTime>.get_Item
	|
	|-RVA: 0x277CFFC Offset: 0x277CFFC VA: 0x277CFFC
	|-Dictionary<short, double>.get_Item
	|
	|-RVA: 0x27809F8 Offset: 0x27809F8 VA: 0x27809F8
	|-Dictionary<short, short>.get_Item
	|
	|-RVA: 0x275B9B4 Offset: 0x275B9B4 VA: 0x275B9B4
	|-Dictionary<int, ArrayInt>.get_Item
	|-Dictionary<int, Association>.get_Item
	|-Dictionary<int, AssociationSeasonLogList>.get_Item
	|-Dictionary<int, AwardsContainer>.get_Item
	|-Dictionary<int, BestPlayer>.get_Item
	|-Dictionary<int, Club>.get_Item
	|-Dictionary<int, CoachReport>.get_Item
	|-Dictionary<int, ContinentalComp>.get_Item
	|-Dictionary<int, CountryData>.get_Item
	|-Dictionary<int, CupData>.get_Item
	|-Dictionary<int, CustomFormation>.get_Item
	|-Dictionary<int, FacilityTree>.get_Item
	|-Dictionary<int, FormationHelper>.get_Item
	|-Dictionary<int, FreeAgent>.get_Item
	|-Dictionary<int, InjuredPlayer>.get_Item
	|-Dictionary<int, LeagueData>.get_Item
	|-Dictionary<int, LeagueFinances>.get_Item
	|-Dictionary<int, ListInt>.get_Item
	|-Dictionary<int, ManagedRatingList>.get_Item
	|-Dictionary<int, ManagerData>.get_Item
	|-Dictionary<int, MatchReportPlayer>.get_Item
	|-Dictionary<int, PlayerCareerStats>.get_Item
	|-Dictionary<int, PlayerData>.get_Item
	|-Dictionary<int, PlayerForBestTeamList>.get_Item
	|-Dictionary<int, PlayerStatusInfo>.get_Item
	|-Dictionary<int, SaveMetadata>.get_Item
	|-Dictionary<int, Scout>.get_Item
	|-Dictionary<int, ScoutedAttributesPlayer>.get_Item
	|-Dictionary<int, SeFixtureInfo.SePlayerInfo>.get_Item
	|-Dictionary<int, StadiumCapacities>.get_Item
	|-Dictionary<int, StadiumData>.get_Item
	|-Dictionary<int, Staff>.get_Item
	|-Dictionary<int, byte[]>.get_Item
	|-Dictionary<int, List<FixtureSet>>.get_Item
	|-Dictionary<int, List<InjuredPlayer>>.get_Item
	|-Dictionary<int, List<short>>.get_Item
	|-Dictionary<int, List<int>>.get_Item
	|-Dictionary<int, List<float>>.get_Item
	|-Dictionary<int, List<string>>.get_Item
	|-Dictionary<int, double[]>.get_Item
	|-Dictionary<int, int[]>.get_Item
	|-Dictionary<int, float[]>.get_Item
	|-Dictionary<int, string[]>.get_Item
	|-Dictionary<int, TMP_Style>.get_Item
	|-Dictionary<int, TrainingPlayer>.get_Item
	|-Dictionary<int, Transfer>.get_Item
	|-Dictionary<int, GameObject>.get_Item
	|-Dictionary<int, Material>.get_Item
	|-Dictionary<int, RTHandle[]>.get_Item
	|-Dictionary<int, Sprite>.get_Item
	|-Dictionary<int, Transform>.get_Item
	|-Dictionary<int, Dropdown>.get_Item
	|-Dictionary<int, Slider>.get_Item
	|-Dictionary<int, Text>.get_Item
	|-Dictionary<int, Toggle>.get_Item
	|-Dictionary<int, UserManagerLevel>.get_Item
	|-Dictionary<int, WeeklyActivity>.get_Item
	|-Dictionary<int, YouthPredictedRatings>.get_Item
	|-Dictionary<int, cCollisionPair>.get_Item
	|-Dictionary<int, cInjuries.cInjuredPart>.get_Item
	|-Dictionary<int, cPlayer>.get_Item
	|-Dictionary<int, v2d>.get_Item
	|-Dictionary<int, v3d>.get_Item
	|-Dictionary<int, object>.get_Item
	|-Dictionary<int, string>.get_Item
	|-Dictionary<int, TimeType>.get_Item
	|-Dictionary<int, TerrainUtility.TerrainMap>.get_Item
	|
	|-RVA: 0x278B658 Offset: 0x278B658 VA: 0x278B658
	|-Dictionary<int, bool>.get_Item
	|
	|-RVA: 0x278EF84 Offset: 0x278EF84 VA: 0x278EF84
	|-Dictionary<int, byte>.get_Item
	|
	|-RVA: 0x27426CC Offset: 0x27426CC VA: 0x27426CC
	|-Dictionary<int, DateTime>.get_Item
	|
	|-RVA: 0x2749AC0 Offset: 0x2749AC0 VA: 0x2749AC0
	|-Dictionary<int, short>.get_Item
	|
	|-RVA: 0x274D3C0 Offset: 0x274D3C0 VA: 0x274D3C0
	|-Dictionary<int, int>.get_Item
	|
	|-RVA: 0x275F344 Offset: 0x275F344 VA: 0x275F344
	|-Dictionary<int, float>.get_Item
	|
	|-RVA: 0x2762C6C Offset: 0x2762C6C VA: 0x2762C6C
	|-Dictionary<int, Vector3>.get_Item
	|
	|-RVA: 0x2750CB8 Offset: 0x2750CB8 VA: 0x2750CB8
	|-Dictionary<int, ePlayerSquadStatus>.get_Item
	|-Dictionary<int, Int32Enum>.get_Item
	|
	|-RVA: 0x272F58C Offset: 0x272F58C VA: 0x272F58C
	|-Dictionary<ParameterExpression, int>.get_Item
	|-Dictionary<string, int>.get_Item
	|-Dictionary<object, int>.get_Item
	|
	|-RVA: 0x26610BC Offset: 0x26610BC VA: 0x26610BC
	|-Dictionary<string, ES2Tag>.get_Item
	|-Dictionary<object, ES2Tag>.get_Item
	|
	|-RVA: 0x2732FE0 Offset: 0x2732FE0 VA: 0x2732FE0
	|-Dictionary<string, MatchOutcome.ParticipantResult>.get_Item
	|-Dictionary<Event, TextEditor.TextEditOp>.get_Item
	|-Dictionary<object, Int32Enum>.get_Item
	|
	|-RVA: 0x2664E5C Offset: 0x2664E5C VA: 0x2664E5C
	|-Dictionary<string, XPathNodeRef>.get_Item
	|-Dictionary<object, XPathNodeRef>.get_Item
	|
	|-RVA: 0x26688A8 Offset: 0x26688A8 VA: 0x26688A8
	|-Dictionary<string, SQLiteConnection.IndexInfo>.get_Item
	|-Dictionary<object, SQLiteConnection.IndexInfo>.get_Item
	|
	|-RVA: 0x2720C78 Offset: 0x2720C78 VA: 0x2720C78
	|-Dictionary<string, byte>.get_Item
	|-Dictionary<object, byte>.get_Item
	|
	|-RVA: 0x27280E4 Offset: 0x27280E4 VA: 0x27280E4
	|-Dictionary<string, double>.get_Item
	|-Dictionary<object, double>.get_Item
	|
	|-RVA: 0x272BB38 Offset: 0x272BB38 VA: 0x272BB38
	|-Dictionary<string, short>.get_Item
	|-Dictionary<object, short>.get_Item
	|
	|-RVA: 0x26A5C48 Offset: 0x26A5C48 VA: 0x26A5C48
	|-Dictionary<string, float>.get_Item
	|-Dictionary<object, float>.get_Item
	|
	|-RVA: 0x26A96A0 Offset: 0x26A96A0 VA: 0x26A96A0
	|-Dictionary<string, uint>.get_Item
	|-Dictionary<object, uint>.get_Item
	|
	|-RVA: 0x285C0E4 Offset: 0x285C0E4 VA: 0x285C0E4
	|-Dictionary<uint, TMP_Character>.get_Item
	|-Dictionary<uint, Glyph>.get_Item
	|-Dictionary<uint, object>.get_Item
	|
	|-RVA: 0x286E9D0 Offset: 0x286E9D0 VA: 0x286E9D0
	|-Dictionary<Vector3, Vector3>.get_Item
	|
	|-RVA: 0x21CC808 Offset: 0x21CC808 VA: 0x21CC808
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.get_Item
	|
	|-RVA: 0x21D0234 Offset: 0x21D0234 VA: 0x21D0234
	|-Dictionary<ChartItemIndex, object>.get_Item
	|
	|-RVA: 0x28302CC Offset: 0x28302CC VA: 0x28302CC
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.get_Item
	|
	|-RVA: 0x283B29C Offset: 0x283B29C VA: 0x283B29C
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.get_Item
	|
	|-RVA: 0x283EC6C Offset: 0x283EC6C VA: 0x283EC6C
	|-Dictionary<KeyPair<object, object>, object>.get_Item
	|
	|-RVA: 0x26F56A8 Offset: 0x26F56A8 VA: 0x26F56A8
	|-Dictionary<KeyValuePair<object, object>, object>.get_Item
	|
	|-RVA: 0x26FCA60 Offset: 0x26FCA60 VA: 0x26FCA60
	|-Dictionary<double, object>.get_Item
	|
	|-RVA: 0x27003F0 Offset: 0x27003F0 VA: 0x27003F0
	|-Dictionary<Guid, object>.get_Item
	|
	|-RVA: 0x2787D44 Offset: 0x2787D44 VA: 0x2787D44
	|-Dictionary<short, float>.get_Item
	|
	|-RVA: 0x273B404 Offset: 0x273B404 VA: 0x273B404
	|-Dictionary<int, char>.get_Item
	|
	|-RVA: 0x273ED1C Offset: 0x273ED1C VA: 0x273ED1C
	|-Dictionary<int, KeyValuePair<object, float>>.get_Item
	|
	|-RVA: 0x27460C4 Offset: 0x27460C4 VA: 0x27460C4
	|-Dictionary<int, double>.get_Item
	|
	|-RVA: 0x27545BC Offset: 0x27545BC VA: 0x27545BC
	|-Dictionary<int, long>.get_Item
	|
	|-RVA: 0x2757FB8 Offset: 0x2757FB8 VA: 0x2757FB8
	|-Dictionary<int, IntPtr>.get_Item
	|
	|-RVA: 0x2652670 Offset: 0x2652670 VA: 0x2652670
	|-Dictionary<Int32Enum, float>.get_Item
	|
	|-RVA: 0x2655F84 Offset: 0x2655F84 VA: 0x2655F84
	|-Dictionary<long, object>.get_Item
	|
	|-RVA: 0x2659908 Offset: 0x2659908 VA: 0x2659908
	|-Dictionary<IntPtr, object>.get_Item
	|
	|-RVA: 0x265D2EC Offset: 0x265D2EC VA: 0x265D2EC
	|-Dictionary<object, ES2Header>.get_Item
	|
	|-RVA: 0x271D1FC Offset: 0x271D1FC VA: 0x271D1FC
	|-Dictionary<object, bool>.get_Item
	|
	|-RVA: 0x27246D8 Offset: 0x27246D8 VA: 0x27246D8
	|-Dictionary<object, Decimal>.get_Item
	|
	|-RVA: 0x26A223C Offset: 0x26A223C VA: 0x26A223C
	|-Dictionary<object, ResourceLocator>.get_Item
	|
	|-RVA: 0x26AD0F4 Offset: 0x26AD0F4 VA: 0x26AD0F4
	|-Dictionary<object, UInt32Enum>.get_Item
	|
	|-RVA: 0x26B0B54 Offset: 0x26B0B54 VA: 0x26B0B54
	|-Dictionary<object, Playable>.get_Item
	|
	|-RVA: 0x26B4570 Offset: 0x26B4570 VA: 0x26B4570
	|-Dictionary<HandleRef, object>.get_Item
	|
	|-RVA: 0x26B7F2C Offset: 0x26B7F2C VA: 0x26B7F2C
	|-Dictionary<float, int>.get_Item
	|
	|-RVA: 0x26BB848 Offset: 0x26BB848 VA: 0x26BB848
	|-Dictionary<uint, int>.get_Item
	|
	|-RVA: 0x285FA84 Offset: 0x285FA84 VA: 0x285FA84
	|-Dictionary<ValueTuple<object, int>, object>.get_Item
	|
	|-RVA: 0x2863444 Offset: 0x2863444 VA: 0x2863444
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.get_Item
	|
	|-RVA: 0x2866E28 Offset: 0x2866E28 VA: 0x2866E28
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.get_Item
	|
	|-RVA: 0x286ABA4 Offset: 0x286ABA4 VA: 0x286ABA4
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void set_Item(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CC8EC Offset: 0x21CC8EC VA: 0x21CC8EC
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.set_Item
	|
	|-RVA: 0x21D0308 Offset: 0x21D0308 VA: 0x21D0308
	|-Dictionary<ChartItemIndex, object>.set_Item
	|
	|-RVA: 0x28303C0 Offset: 0x28303C0 VA: 0x28303C0
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.set_Item
	|-Dictionary<DoubleVector3, KeyValuePair<string, string>>.set_Item
	|
	|-RVA: 0x2736B04 Offset: 0x2736B04 VA: 0x2736B04
	|-Dictionary<ICinemachineCamera, object>.set_Item
	|-Dictionary<Action, LinkedListNode<Action>>.set_Item
	|-Dictionary<ParameterExpression, LocalVariable>.set_Item
	|-Dictionary<object, object>.set_Item
	|-Dictionary<Assembly, Type[]>.set_Item
	|-Dictionary<string, BillboardText>.set_Item
	|-Dictionary<string, CanvasCandleChart.CategoryObject>.set_Item
	|-Dictionary<string, GraphChart.CategoryObject>.set_Item
	|-Dictionary<string, ES2AutoSave>.set_Item
	|-Dictionary<string, ES2CachedFile>.set_Item
	|-Dictionary<string, FirebaseUser>.set_Item
	|-Dictionary<string, FirebaseApp>.set_Item
	|-Dictionary<string, GraphAnimation.InnerAnimation>.set_Item
	|-Dictionary<string, SimpleCollator>.set_Item
	|-Dictionary<string, JToken>.set_Item
	|-Dictionary<string, Reporter.Log>.set_Item
	|-Dictionary<string, TableMapping>.set_Item
	|-Dictionary<string, JSONNode>.set_Item
	|-Dictionary<string, CultureInfo>.set_Item
	|-Dictionary<string, HttpHeaders.HeaderBucket>.set_Item
	|-Dictionary<string, object>.set_Item
	|-Dictionary<string, string>.set_Item
	|-Dictionary<string, Type>.set_Item
	|-Dictionary<string, UriParser>.set_Item
	|-Dictionary<string, XmlSqlBinaryReader.NamespaceDecl>.set_Item
	|-Dictionary<string, JSONNode>.set_Item
	|-Dictionary<string, Color32[]>.set_Item
	|-Dictionary<string, GUIStyle>.set_Item
	|-Dictionary<string, Sprite>.set_Item
	|-Dictionary<string, Transform>.set_Item
	|-Dictionary<string, cSquad.cPendingRes>.set_Item
	|-Dictionary<string, cTeamState>.set_Item
	|-Dictionary<IAsyncLocal, object>.set_Item
	|-Dictionary<Type, ES2Type>.set_Item
	|-Dictionary<Type, AttributeUsageAttribute>.set_Item
	|-Dictionary<Type, DelegateHelpers.TypeInfo>.set_Item
	|-Dictionary<Type, object>.set_Item
	|-Dictionary<Type, IStoreConfiguration>.set_Item
	|-Dictionary<Type, IStoreExtension>.set_Item
	|-Dictionary<XmlQualifiedName, XmlSchemaObject>.set_Item
	|-Dictionary<AnimationClip, List<CinemachineStateDrivenCamera.HashPair>>.set_Item
	|-Dictionary<Transform, ES2AutoSave>.set_Item
	|
	|-RVA: 0x264EDB4 Offset: 0x264EDB4 VA: 0x264EDB4
	|-Dictionary<ClubProfileScreen.ClubTabs, GameObject>.set_Item
	|-Dictionary<FinanceScreen.FinanceTabs, GameObject>.set_Item
	|-Dictionary<GraphDataFiller.DataType, GraphDataFiller.CategoryLoader>.set_Item
	|-Dictionary<GraphDataFiller.VectorFormat, GraphDataFiller.VectorFormatData>.set_Item
	|-Dictionary<PlayerProfileContractScreen.ContractScreens, GameObject>.set_Item
	|-Dictionary<PlayerProfileScreen.BonusActions, GameObject>.set_Item
	|-Dictionary<PlayerProfileScreen.PlayerActions, GameObject>.set_Item
	|-Dictionary<PlayerProfileScreen.PlayerTabs, GameObject>.set_Item
	|-Dictionary<SquadReportController.SquadTab, GameObject>.set_Item
	|-Dictionary<Int32Enum, object>.set_Item
	|-Dictionary<WorldNewsScreen.NewsFeedTabs, Transform>.set_Item
	|
	|-RVA: 0x27667FC Offset: 0x27667FC VA: 0x27667FC
	|-Dictionary<ClubTransfersScreen.ClubTransfersTabs, bool>.set_Item
	|-Dictionary<Int32Enum, bool>.set_Item
	|
	|-RVA: 0x2833EFC Offset: 0x2833EFC VA: 0x2833EFC
	|-Dictionary<CompStatsInfo, object>.set_Item
	|
	|-RVA: 0x28378A0 Offset: 0x28378A0 VA: 0x28378A0
	|-Dictionary<XPathNodeRef, XPathNodeRef>.set_Item
	|
	|-RVA: 0x283B380 Offset: 0x283B380 VA: 0x283B380
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.set_Item
	|
	|-RVA: 0x283ED50 Offset: 0x283ED50 VA: 0x283ED50
	|-Dictionary<KeyPair<object, object>, object>.set_Item
	|
	|-RVA: 0x27330B4 Offset: 0x27330B4 VA: 0x27330B4
	|-Dictionary<JsonProperty, JsonSerializerInternalReader.PropertyPresence>.set_Item
	|-Dictionary<object, Int32Enum>.set_Item
	|-Dictionary<string, MatchOutcome.ParticipantResult>.set_Item
	|-Dictionary<Type, ReadType>.set_Item
	|-Dictionary<Event, TextEditor.TextEditOp>.set_Item
	|
	|-RVA: 0x2842710 Offset: 0x2842710 VA: 0x2842710
	|-Dictionary<byte, CupWeekNumInfo>.set_Item
	|
	|-RVA: 0x28460BC Offset: 0x28460BC VA: 0x28460BC
	|-Dictionary<byte, bool>.set_Item
	|
	|-RVA: 0x26E7204 Offset: 0x26E7204 VA: 0x26E7204
	|-Dictionary<byte, byte>.set_Item
	|
	|-RVA: 0x26EABB4 Offset: 0x26EABB4 VA: 0x26EABB4
	|-Dictionary<byte, int>.set_Item
	|
	|-RVA: 0x26EE4C8 Offset: 0x26EE4C8 VA: 0x26EE4C8
	|-Dictionary<byte, object>.set_Item
	|
	|-RVA: 0x26F1E54 Offset: 0x26F1E54 VA: 0x26F1E54
	|-Dictionary<byte, float>.set_Item
	|
	|-RVA: 0x26F578C Offset: 0x26F578C VA: 0x26F578C
	|-Dictionary<KeyValuePair<object, object>, object>.set_Item
	|
	|-RVA: 0x26F9140 Offset: 0x26F9140 VA: 0x26F9140
	|-Dictionary<DateTime, int>.set_Item
	|
	|-RVA: 0x26FCB3C Offset: 0x26FCB3C VA: 0x26FCB3C
	|-Dictionary<double, object>.set_Item
	|-Dictionary<double, string>.set_Item
	|
	|-RVA: 0x27004D4 Offset: 0x27004D4 VA: 0x27004D4
	|-Dictionary<Guid, object>.set_Item
	|
	|-RVA: 0x2784488 Offset: 0x2784488 VA: 0x2784488
	|-Dictionary<short, Club>.set_Item
	|-Dictionary<short, ListInt>.set_Item
	|-Dictionary<short, PlayerSquad>.set_Item
	|-Dictionary<short, List<short>>.set_Item
	|-Dictionary<short, object>.set_Item
	|
	|-RVA: 0x2775D1C Offset: 0x2775D1C VA: 0x2775D1C
	|-Dictionary<short, byte>.set_Item
	|
	|-RVA: 0x27796D8 Offset: 0x27796D8 VA: 0x27796D8
	|-Dictionary<short, DateTime>.set_Item
	|
	|-RVA: 0x277D0D0 Offset: 0x277D0D0 VA: 0x277D0D0
	|-Dictionary<short, double>.set_Item
	|
	|-RVA: 0x2780ACC Offset: 0x2780ACC VA: 0x2780ACC
	|-Dictionary<short, short>.set_Item
	|
	|-RVA: 0x2787E14 Offset: 0x2787E14 VA: 0x2787E14
	|-Dictionary<short, float>.set_Item
	|
	|-RVA: 0x275BA88 Offset: 0x275BA88 VA: 0x275BA88
	|-Dictionary<int, ArrayInt>.set_Item
	|-Dictionary<int, Association>.set_Item
	|-Dictionary<int, BestPlayer>.set_Item
	|-Dictionary<int, CoachReport>.set_Item
	|-Dictionary<int, ContinentalComp>.set_Item
	|-Dictionary<int, CountryData>.set_Item
	|-Dictionary<int, Future_Credential.Action>.set_Item
	|-Dictionary<int, Future_FetchProvidersResult.Action>.set_Item
	|-Dictionary<int, Future_SignInResult.Action>.set_Item
	|-Dictionary<int, Future_User.Action>.set_Item
	|-Dictionary<int, PhoneAuthProvider.PhoneAuthDelegates>.set_Item
	|-Dictionary<int, FutureString.Action>.set_Item
	|-Dictionary<int, FutureVoid.Action>.set_Item
	|-Dictionary<int, FormationHelper>.set_Item
	|-Dictionary<int, InjuredPlayer>.set_Item
	|-Dictionary<int, LeagueData>.set_Item
	|-Dictionary<int, ManagerData>.set_Item
	|-Dictionary<int, MatchReportPlayer>.set_Item
	|-Dictionary<int, PlayerData>.set_Item
	|-Dictionary<int, PlayerForBestTeamList>.set_Item
	|-Dictionary<int, Scout>.set_Item
	|-Dictionary<int, ScoutedAttributesPlayer>.set_Item
	|-Dictionary<int, StadiumData>.set_Item
	|-Dictionary<int, List<InjuredPlayer>>.set_Item
	|-Dictionary<int, List<short>>.set_Item
	|-Dictionary<int, List<int>>.set_Item
	|-Dictionary<int, List<float>>.set_Item
	|-Dictionary<int, List<WeakReference>>.set_Item
	|-Dictionary<int, CultureInfo>.set_Item
	|-Dictionary<int, object>.set_Item
	|-Dictionary<int, float[]>.set_Item
	|-Dictionary<int, string>.set_Item
	|-Dictionary<int, ManualResetEvent>.set_Item
	|-Dictionary<int, Task>.set_Item
	|-Dictionary<int, TrainingPlayer>.set_Item
	|-Dictionary<int, TerrainUtility.TerrainMap>.set_Item
	|-Dictionary<int, GUILayoutUtility.LayoutCache>.set_Item
	|-Dictionary<int, Sprite>.set_Item
	|-Dictionary<int, Text>.set_Item
	|-Dictionary<int, cPlayer>.set_Item
	|
	|-RVA: 0x278B728 Offset: 0x278B728 VA: 0x278B728
	|-Dictionary<int, bool>.set_Item
	|
	|-RVA: 0x278F054 Offset: 0x278F054 VA: 0x278F054
	|-Dictionary<int, byte>.set_Item
	|
	|-RVA: 0x273B4D4 Offset: 0x273B4D4 VA: 0x273B4D4
	|-Dictionary<int, char>.set_Item
	|
	|-RVA: 0x273EDF0 Offset: 0x273EDF0 VA: 0x273EDF0
	|-Dictionary<int, KeyValuePair<object, float>>.set_Item
	|
	|-RVA: 0x27427A0 Offset: 0x27427A0 VA: 0x27427A0
	|-Dictionary<int, DateTime>.set_Item
	|
	|-RVA: 0x2746198 Offset: 0x2746198 VA: 0x2746198
	|-Dictionary<int, double>.set_Item
	|
	|-RVA: 0x2749B90 Offset: 0x2749B90 VA: 0x2749B90
	|-Dictionary<int, short>.set_Item
	|
	|-RVA: 0x274D490 Offset: 0x274D490 VA: 0x274D490
	|-Dictionary<int, int>.set_Item
	|
	|-RVA: 0x2750D88 Offset: 0x2750D88 VA: 0x2750D88
	|-Dictionary<int, Int32Enum>.set_Item
	|-Dictionary<int, ePlayerSquadStatus>.set_Item
	|
	|-RVA: 0x2754690 Offset: 0x2754690 VA: 0x2754690
	|-Dictionary<int, long>.set_Item
	|
	|-RVA: 0x275808C Offset: 0x275808C VA: 0x275808C
	|-Dictionary<int, IntPtr>.set_Item
	|
	|-RVA: 0x275F414 Offset: 0x275F414 VA: 0x275F414
	|-Dictionary<int, float>.set_Item
	|
	|-RVA: 0x2762D44 Offset: 0x2762D44 VA: 0x2762D44
	|-Dictionary<int, Vector3>.set_Item
	|
	|-RVA: 0x276A130 Offset: 0x276A130 VA: 0x276A130
	|-Dictionary<Int32Enum, double>.set_Item
	|
	|-RVA: 0x276DB24 Offset: 0x276DB24 VA: 0x276DB24
	|-Dictionary<Int32Enum, int>.set_Item
	|
	|-RVA: 0x277141C Offset: 0x277141C VA: 0x277141C
	|-Dictionary<Int32Enum, Int32Enum>.set_Item
	|
	|-RVA: 0x2652740 Offset: 0x2652740 VA: 0x2652740
	|-Dictionary<Int32Enum, float>.set_Item
	|
	|-RVA: 0x2656058 Offset: 0x2656058 VA: 0x2656058
	|-Dictionary<long, object>.set_Item
	|
	|-RVA: 0x26599DC Offset: 0x26599DC VA: 0x26599DC
	|-Dictionary<IntPtr, FirebaseAuth>.set_Item
	|-Dictionary<IntPtr, FirebaseApp>.set_Item
	|-Dictionary<IntPtr, object>.set_Item
	|
	|-RVA: 0x272F660 Offset: 0x272F660 VA: 0x272F660
	|-Dictionary<ParameterExpression, int>.set_Item
	|-Dictionary<object, int>.set_Item
	|-Dictionary<string, int>.set_Item
	|-Dictionary<XmlQualifiedName, int>.set_Item
	|
	|-RVA: 0x265D3D8 Offset: 0x265D3D8 VA: 0x265D3D8
	|-Dictionary<object, ES2Header>.set_Item
	|-Dictionary<string, ES2Header>.set_Item
	|
	|-RVA: 0x26611A8 Offset: 0x26611A8 VA: 0x26611A8
	|-Dictionary<object, ES2Tag>.set_Item
	|-Dictionary<string, ES2Tag>.set_Item
	|
	|-RVA: 0x2664F30 Offset: 0x2664F30 VA: 0x2664F30
	|-Dictionary<object, XPathNodeRef>.set_Item
	|
	|-RVA: 0x266898C Offset: 0x266898C VA: 0x266898C
	|-Dictionary<object, SQLiteConnection.IndexInfo>.set_Item
	|
	|-RVA: 0x271D2D0 Offset: 0x271D2D0 VA: 0x271D2D0
	|-Dictionary<object, bool>.set_Item
	|-Dictionary<string, bool>.set_Item
	|-Dictionary<Tuple<Assembly, Assembly>, bool>.set_Item
	|
	|-RVA: 0x2720D4C Offset: 0x2720D4C VA: 0x2720D4C
	|-Dictionary<object, byte>.set_Item
	|
	|-RVA: 0x27247AC Offset: 0x27247AC VA: 0x27247AC
	|-Dictionary<object, Decimal>.set_Item
	|
	|-RVA: 0x27281B8 Offset: 0x27281B8 VA: 0x27281B8
	|-Dictionary<object, double>.set_Item
	|
	|-RVA: 0x272BC0C Offset: 0x272BC0C VA: 0x272BC0C
	|-Dictionary<object, short>.set_Item
	|-Dictionary<string, short>.set_Item
	|
	|-RVA: 0x26A2310 Offset: 0x26A2310 VA: 0x26A2310
	|-Dictionary<object, ResourceLocator>.set_Item
	|-Dictionary<string, ResourceLocator>.set_Item
	|
	|-RVA: 0x26A5D1C Offset: 0x26A5D1C VA: 0x26A5D1C
	|-Dictionary<object, float>.set_Item
	|
	|-RVA: 0x26A9774 Offset: 0x26A9774 VA: 0x26A9774
	|-Dictionary<object, uint>.set_Item
	|-Dictionary<string, uint>.set_Item
	|
	|-RVA: 0x26AD1C8 Offset: 0x26AD1C8 VA: 0x26AD1C8
	|-Dictionary<object, UInt32Enum>.set_Item
	|
	|-RVA: 0x26B0C28 Offset: 0x26B0C28 VA: 0x26B0C28
	|-Dictionary<object, Playable>.set_Item
	|-Dictionary<TrackAsset, Playable>.set_Item
	|
	|-RVA: 0x26B4654 Offset: 0x26B4654 VA: 0x26B4654
	|-Dictionary<HandleRef, BaseReferenceHolder>.set_Item
	|-Dictionary<HandleRef, object>.set_Item
	|
	|-RVA: 0x26B8004 Offset: 0x26B8004 VA: 0x26B8004
	|-Dictionary<float, int>.set_Item
	|
	|-RVA: 0x26BB918 Offset: 0x26BB918 VA: 0x26BB918
	|-Dictionary<uint, int>.set_Item
	|
	|-RVA: 0x285C1B8 Offset: 0x285C1B8 VA: 0x285C1B8
	|-Dictionary<uint, object>.set_Item
	|
	|-RVA: 0x285FB68 Offset: 0x285FB68 VA: 0x285FB68
	|-Dictionary<ValueTuple<object, int>, object>.set_Item
	|
	|-RVA: 0x2863518 Offset: 0x2863518 VA: 0x2863518
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.set_Item
	|
	|-RVA: 0x2866F14 Offset: 0x2866F14 VA: 0x2866F14
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.set_Item
	|
	|-RVA: 0x286ACA8 Offset: 0x286ACA8 VA: 0x286ACA8
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.set_Item
	|
	|-RVA: 0x286EAC8 Offset: 0x286EAC8 VA: 0x286EAC8
	|-Dictionary<Vector3, Vector3>.set_Item
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public void Add(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x264EDDC Offset: 0x264EDDC VA: 0x264EDDC
	|-Dictionary<BalanceType, List<double>>.Add
	|-Dictionary<ClubTransfersScreen.ClubTransfersTabs, GameObject>.Add
	|-Dictionary<ConcernType, ConcernsTrigger>.Add
	|-Dictionary<DebugDataTool.Tabs, string>.Add
	|-Dictionary<GroupedGKAttributes, byte[]>.Add
	|-Dictionary<GroupedOutfieldAttributes, byte[]>.Add
	|-Dictionary<LeagueTableScreen.ViewOption, string>.Add
	|-Dictionary<MatchReportScreen.MatchReportTabs, GameObject>.Add
	|-Dictionary<MatchReportScreen.MatchReportTabs, Button>.Add
	|-Dictionary<PlayerCardType, GameObject>.Add
	|-Dictionary<ScoutAssignmentTypes, ScoutAssignmentTypeDefaults>.Add
	|-Dictionary<SeController.PitchPlayerType, Material>.Add
	|-Dictionary<Int32Enum, object>.Add
	|-Dictionary<Tactics.PlayerRoles, List<Vector2>>.Add
	|-Dictionary<Tactics.TacticalPos, Tactics.PlayerRoles[]>.Add
	|-Dictionary<AppStore, string>.Add
	|-Dictionary<SystemLanguage, string>.Add
	|
	|-RVA: 0x276A158 Offset: 0x276A158 VA: 0x276A158
	|-Dictionary<BalanceType, double>.Add
	|-Dictionary<Int32Enum, double>.Add
	|
	|-RVA: 0x21CC914 Offset: 0x21CC914 VA: 0x21CC914
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.Add
	|
	|-RVA: 0x21D0330 Offset: 0x21D0330 VA: 0x21D0330
	|-Dictionary<ChartItemIndex, BarChart.BarObject>.Add
	|-Dictionary<ChartItemIndex, object>.Add
	|
	|-RVA: 0x272F688 Offset: 0x272F688 VA: 0x272F688
	|-Dictionary<ChartDataItemBase, int>.Add
	|-Dictionary<CinemachineVirtualCameraBase, int>.Add
	|-Dictionary<object, int>.Add
	|-Dictionary<string, int>.Add
	|
	|-RVA: 0x28303E8 Offset: 0x28303E8 VA: 0x28303E8
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.Add
	|
	|-RVA: 0x2736B2C Offset: 0x2736B2C VA: 0x2736B2C
	|-Dictionary<CinemachineVirtualCameraBase, CinemachineCore.UpdateStatus>.Add
	|-Dictionary<FirebaseAuth, PhoneAuthProvider>.Add
	|-Dictionary<CType, NullableType>.Add
	|-Dictionary<CType, PointerType>.Add
	|-Dictionary<ExprCall, Expression>.Add
	|-Dictionary<SYMTBL.Key, Symbol>.Add
	|-Dictionary<TypeParameterSymbol, TypeParameterType>.Add
	|-Dictionary<Name, ErrorType>.Add
	|-Dictionary<Name, string>.Add
	|-Dictionary<ObiDistanceField, ObiDistanceFieldHandle>.Add
	|-Dictionary<DataRow, DataRowView>.Add
	|-Dictionary<DataTable, List<DataTable>>.Add
	|-Dictionary<ParameterExpression, LocalVariable>.Add
	|-Dictionary<object, object>.Add
	|-Dictionary<FieldInfo, Instruction>.Add
	|-Dictionary<string, Cache>.Add
	|-Dictionary<string, CareerEntryList>.Add
	|-Dictionary<string, BaseScrollableCategoryData>.Add
	|-Dictionary<string, MixedSeriesData.CategoryChartView>.Add
	|-Dictionary<string, PieChart.PieObject>.Add
	|-Dictionary<string, Fixture>.Add
	|-Dictionary<string, TableMapping>.Add
	|-Dictionary<string, SeasonHistory>.Add
	|-Dictionary<string, SeasonStatsContainer>.Add
	|-Dictionary<string, JSONNode>.Add
	|-Dictionary<string, Dictionary<int, BillboardText>>.Add
	|-Dictionary<string, Dictionary<string, object>>.Add
	|-Dictionary<string, List<BillboardText>>.Add
	|-Dictionary<string, List<double>>.Add
	|-Dictionary<string, List<string>>.Add
	|-Dictionary<string, PropertyDescriptor>.Add
	|-Dictionary<string, DataColumn>.Add
	|-Dictionary<string, ZipArchiveEntry>.Add
	|-Dictionary<string, LocalDataStoreSlot>.Add
	|-Dictionary<string, HeaderInfo>.Add
	|-Dictionary<string, HttpHeaders.HeaderBucket>.Add
	|-Dictionary<string, WebConnectionGroup>.Add
	|-Dictionary<string, object>.Add
	|-Dictionary<string, string>.Add
	|-Dictionary<string, Tuple<Guid, string>>.Add
	|-Dictionary<string, DtdParser.UndeclaredNotation>.Add
	|-Dictionary<string, SchemaNotation>.Add
	|-Dictionary<string, XmlSqlBinaryReader.NamespaceDecl>.Add
	|-Dictionary<string, JSONNode>.Add
	|-Dictionary<string, GameObject>.Add
	|-Dictionary<string, Material>.Add
	|-Dictionary<string, Sprite>.Add
	|-Dictionary<string, Transform>.Add
	|-Dictionary<string, WeatherStaticData.WeatherPattern>.Add
	|-Dictionary<string, cSquad>.Add
	|-Dictionary<string, cTeam>.Add
	|-Dictionary<string, cTeamStats>.Add
	|-Dictionary<Thread, StackTrace>.Add
	|-Dictionary<Type, MonoCustomAttrs.AttributeInfo>.Add
	|-Dictionary<Type, TypeInformation>.Add
	|-Dictionary<Type, VolumeComponent>.Add
	|-Dictionary<Type, TrackBindingTypeAttribute>.Add
	|-Dictionary<Type, Transform>.Add
	|-Dictionary<IDtdEntityInfo, IDtdEntityInfo>.Add
	|-Dictionary<XmlQualifiedName, SchemaAttDef>.Add
	|-Dictionary<XmlQualifiedName, SchemaElementDecl>.Add
	|-Dictionary<XmlQualifiedName, SchemaEntity>.Add
	|-Dictionary<XmlQualifiedName, XmlSchemaObject>.Add
	|-Dictionary<XmlQualifiedName, XmlQualifiedName>.Add
	|-Dictionary<Camera, HashSet<Action<RenderTargetIdentifier, CommandBuffer>>>.Add
	|-Dictionary<Canvas, IndexedSet<Graphic>>.Add
	|-Dictionary<EdgeCollider2D, ObiEdgeMeshHandle>.Add
	|-Dictionary<Font, HashSet<Text>>.Add
	|-Dictionary<Mesh, ObiTriangleMeshHandle>.Add
	|-Dictionary<TerrainData, ObiHeightFieldHandle>.Add
	|-Dictionary<Transform, UpdateTracker.UpdateStatus>.Add
	|-Dictionary<cPlayer, Transform>.Add
	|
	|-RVA: 0x2766828 Offset: 0x2766828 VA: 0x2766828
	|-Dictionary<ClubTransfersScreen.ClubTransfersTabs, bool>.Add
	|-Dictionary<Int32Enum, bool>.Add
	|-Dictionary<GraphicsFormat, bool>.Add
	|-Dictionary<RenderTextureFormat, bool>.Add
	|
	|-RVA: 0x2833F24 Offset: 0x2833F24 VA: 0x2833F24
	|-Dictionary<CompStatsInfo, CompetitionStatsContainer>.Add
	|-Dictionary<CompStatsInfo, object>.Add
	|
	|-RVA: 0x2771444 Offset: 0x2771444 VA: 0x2771444
	|-Dictionary<Types.ParticipantStatus, Participant.ParticipantStatus>.Add
	|-Dictionary<Int32Enum, Int32Enum>.Add
	|
	|-RVA: 0x28378C8 Offset: 0x28378C8 VA: 0x28378C8
	|-Dictionary<XPathNodeRef, XPathNodeRef>.Add
	|
	|-RVA: 0x283B3A8 Offset: 0x283B3A8 VA: 0x283B3A8
	|-Dictionary<BSYMMGR.TypeArrayKey, TypeArray>.Add
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.Add
	|
	|-RVA: 0x283ED78 Offset: 0x283ED78 VA: 0x283ED78
	|-Dictionary<KeyPair<AggregateSymbol, Name>, AggregateType>.Add
	|-Dictionary<KeyPair<CType, Name>, ArrayType>.Add
	|-Dictionary<KeyPair<CType, Name>, ParameterModifierType>.Add
	|-Dictionary<KeyPair<object, object>, object>.Add
	|
	|-RVA: 0x276DB4C Offset: 0x276DB4C VA: 0x276DB4C
	|-Dictionary<RGYBCompatibility, int>.Add
	|-Dictionary<ScoutStartAssignmentModal.ScoutAssignmentParameter, int>.Add
	|-Dictionary<Int32Enum, int>.Add
	|-Dictionary<Training.TrainingSession, int>.Add
	|-Dictionary<ePlayerSquadStatus, int>.Add
	|
	|-RVA: 0x2842738 Offset: 0x2842738 VA: 0x2842738
	|-Dictionary<byte, CupWeekNumInfo>.Add
	|
	|-RVA: 0x28460E8 Offset: 0x28460E8 VA: 0x28460E8
	|-Dictionary<byte, bool>.Add
	|
	|-RVA: 0x26E722C Offset: 0x26E722C VA: 0x26E722C
	|-Dictionary<byte, byte>.Add
	|
	|-RVA: 0x26EE4F0 Offset: 0x26EE4F0 VA: 0x26EE4F0
	|-Dictionary<byte, byte[,][]>.Add
	|-Dictionary<byte, List<string>>.Add
	|-Dictionary<byte, object>.Add
	|-Dictionary<byte, string>.Add
	|
	|-RVA: 0x26EABDC Offset: 0x26EABDC VA: 0x26EABDC
	|-Dictionary<byte, int>.Add
	|
	|-RVA: 0x26F1E7C Offset: 0x26F1E7C VA: 0x26F1E7C
	|-Dictionary<byte, float>.Add
	|
	|-RVA: 0x26F57B4 Offset: 0x26F57B4 VA: 0x26F57B4
	|-Dictionary<KeyValuePair<object, object>, object>.Add
	|-Dictionary<KeyValuePair<Type, XmlRootAttribute>, XmlSerializer>.Add
	|
	|-RVA: 0x26F9168 Offset: 0x26F9168 VA: 0x26F9168
	|-Dictionary<DateTime, int>.Add
	|
	|-RVA: 0x26FCB64 Offset: 0x26FCB64 VA: 0x26FCB64
	|-Dictionary<double, object>.Add
	|-Dictionary<double, string>.Add
	|
	|-RVA: 0x27004FC Offset: 0x27004FC VA: 0x27004FC
	|-Dictionary<Guid, MonoTlsProvider>.Add
	|-Dictionary<Guid, object>.Add
	|
	|-RVA: 0x27844B0 Offset: 0x27844B0 VA: 0x27844B0
	|-Dictionary<short, CareerEntry>.Add
	|-Dictionary<short, IntValueCache>.Add
	|-Dictionary<short, LeagueTableScreen.DetailedStat>.Add
	|-Dictionary<short, PlayerSquad>.Add
	|-Dictionary<short, PromoAdvertInteraction>.Add
	|-Dictionary<short, SquadProfile>.Add
	|-Dictionary<short, StadiumStaticData.StadiumBuilding>.Add
	|-Dictionary<short, StatContainer>.Add
	|-Dictionary<short, List<short>>.Add
	|-Dictionary<short, List<int>>.Add
	|-Dictionary<short, List<string>>.Add
	|-Dictionary<short, List<TransferWindow>>.Add
	|-Dictionary<short, object>.Add
	|-Dictionary<short, string>.Add
	|-Dictionary<short, TrophyList>.Add
	|
	|-RVA: 0x2775D44 Offset: 0x2775D44 VA: 0x2775D44
	|-Dictionary<short, byte>.Add
	|
	|-RVA: 0x2779700 Offset: 0x2779700 VA: 0x2779700
	|-Dictionary<short, DateTime>.Add
	|
	|-RVA: 0x277D0F8 Offset: 0x277D0F8 VA: 0x277D0F8
	|-Dictionary<short, double>.Add
	|
	|-RVA: 0x2780AF4 Offset: 0x2780AF4 VA: 0x2780AF4
	|-Dictionary<short, short>.Add
	|
	|-RVA: 0x2787E3C Offset: 0x2787E3C VA: 0x2787E3C
	|-Dictionary<short, float>.Add
	|
	|-RVA: 0x275BAB0 Offset: 0x275BAB0 VA: 0x275BAB0
	|-Dictionary<int, AssociationSeasonLogList>.Add
	|-Dictionary<int, AwardsContainer>.Add
	|-Dictionary<int, BestPlayer>.Add
	|-Dictionary<int, BillboardText>.Add
	|-Dictionary<int, Club>.Add
	|-Dictionary<int, CoachReport>.Add
	|-Dictionary<int, ContinentalComp>.Add
	|-Dictionary<int, CupData>.Add
	|-Dictionary<int, CustomFormation>.Add
	|-Dictionary<int, FacilityTree>.Add
	|-Dictionary<int, FreeAgent>.Add
	|-Dictionary<int, LeagueData>.Add
	|-Dictionary<int, LeagueFinances>.Add
	|-Dictionary<int, ListInt>.Add
	|-Dictionary<int, ManagerData>.Add
	|-Dictionary<int, ManagerLevelReward>.Add
	|-Dictionary<int, PlayerCareerStats>.Add
	|-Dictionary<int, PlayerData>.Add
	|-Dictionary<int, PlayerForBestTeamList>.Add
	|-Dictionary<int, PlayerShortlist>.Add
	|-Dictionary<int, PlayerStatusInfo>.Add
	|-Dictionary<int, SaveMetadata>.Add
	|-Dictionary<int, SeFixtureInfo.SePlayerInfo>.Add
	|-Dictionary<int, StadiumBuildTimes>.Add
	|-Dictionary<int, StadiumCapacities>.Add
	|-Dictionary<int, Staff>.Add
	|-Dictionary<int, StatContainer>.Add
	|-Dictionary<int, byte[]>.Add
	|-Dictionary<int, List<FixtureSet>>.Add
	|-Dictionary<int, List<short>>.Add
	|-Dictionary<int, List<int>>.Add
	|-Dictionary<int, List<string>>.Add
	|-Dictionary<int, List<Volume>>.Add
	|-Dictionary<int, Stack<RTHandle>>.Add
	|-Dictionary<int, double[]>.Add
	|-Dictionary<int, int[]>.Add
	|-Dictionary<int, object>.Add
	|-Dictionary<int, float[]>.Add
	|-Dictionary<int, string>.Add
	|-Dictionary<int, string[]>.Add
	|-Dictionary<int, TimeType>.Add
	|-Dictionary<int, Tuple<int, int>>.Add
	|-Dictionary<int, TMP_ColorGradient>.Add
	|-Dictionary<int, TMP_FontAsset>.Add
	|-Dictionary<int, TMP_SpriteAsset>.Add
	|-Dictionary<int, TMP_Style>.Add
	|-Dictionary<int, Transfer>.Add
	|-Dictionary<int, PointerEventData>.Add
	|-Dictionary<int, TerrainUtility.TerrainMap>.Add
	|-Dictionary<int, GameObject>.Add
	|-Dictionary<int, Material>.Add
	|-Dictionary<int, RTHandle[]>.Add
	|-Dictionary<int, Sprite>.Add
	|-Dictionary<int, Transform>.Add
	|-Dictionary<int, Dropdown>.Add
	|-Dictionary<int, Slider>.Add
	|-Dictionary<int, Toggle>.Add
	|-Dictionary<int, WeeklyActivity>.Add
	|-Dictionary<int, YouthPredictedRatings>.Add
	|-Dictionary<int, cCollisionPair>.Add
	|-Dictionary<int, cInjuries.cInjuredPart>.Add
	|-Dictionary<int, cPlayer>.Add
	|-Dictionary<int, v3d>.Add
	|
	|-RVA: 0x278B754 Offset: 0x278B754 VA: 0x278B754
	|-Dictionary<int, bool>.Add
	|
	|-RVA: 0x278F07C Offset: 0x278F07C VA: 0x278F07C
	|-Dictionary<int, byte>.Add
	|
	|-RVA: 0x273B4FC Offset: 0x273B4FC VA: 0x273B4FC
	|-Dictionary<int, char>.Add
	|
	|-RVA: 0x273EE18 Offset: 0x273EE18 VA: 0x273EE18
	|-Dictionary<int, KeyValuePair<object, float>>.Add
	|-Dictionary<int, KeyValuePair<string, float>>.Add
	|
	|-RVA: 0x27427C8 Offset: 0x27427C8 VA: 0x27427C8
	|-Dictionary<int, DateTime>.Add
	|
	|-RVA: 0x27461C0 Offset: 0x27461C0 VA: 0x27461C0
	|-Dictionary<int, double>.Add
	|
	|-RVA: 0x2749BB8 Offset: 0x2749BB8 VA: 0x2749BB8
	|-Dictionary<int, short>.Add
	|
	|-RVA: 0x274D4B8 Offset: 0x274D4B8 VA: 0x274D4B8
	|-Dictionary<int, int>.Add
	|
	|-RVA: 0x2750DB0 Offset: 0x2750DB0 VA: 0x2750DB0
	|-Dictionary<int, Int32Enum>.Add
	|
	|-RVA: 0x27546B8 Offset: 0x27546B8 VA: 0x27546B8
	|-Dictionary<int, long>.Add
	|
	|-RVA: 0x27580B4 Offset: 0x27580B4 VA: 0x27580B4
	|-Dictionary<int, IntPtr>.Add
	|
	|-RVA: 0x275F43C Offset: 0x275F43C VA: 0x275F43C
	|-Dictionary<int, float>.Add
	|
	|-RVA: 0x2762D6C Offset: 0x2762D6C VA: 0x2762D6C
	|-Dictionary<int, Vector3>.Add
	|
	|-RVA: 0x2652768 Offset: 0x2652768 VA: 0x2652768
	|-Dictionary<Int32Enum, float>.Add
	|-Dictionary<cSoccerEngine.backgroundFlourishTypes, float>.Add
	|-Dictionary<cSoccerEngine.celebTypes, float>.Add
	|-Dictionary<cSoccerEngine.flourishTypes, float>.Add
	|
	|-RVA: 0x2656080 Offset: 0x2656080 VA: 0x2656080
	|-Dictionary<long, object>.Add
	|-Dictionary<long, TMP_GlyphPairAdjustmentRecord>.Add
	|-Dictionary<long, TMP_MaterialManager.FallbackMaterial>.Add
	|
	|-RVA: 0x2659A04 Offset: 0x2659A04 VA: 0x2659A04
	|-Dictionary<IntPtr, object>.Add
	|
	|-RVA: 0x265D438 Offset: 0x265D438 VA: 0x265D438
	|-Dictionary<object, ES2Header>.Add
	|
	|-RVA: 0x2661208 Offset: 0x2661208 VA: 0x2661208
	|-Dictionary<object, ES2Tag>.Add
	|
	|-RVA: 0x2664F58 Offset: 0x2664F58 VA: 0x2664F58
	|-Dictionary<object, XPathNodeRef>.Add
	|
	|-RVA: 0x26689DC Offset: 0x26689DC VA: 0x26689DC
	|-Dictionary<object, SQLiteConnection.IndexInfo>.Add
	|-Dictionary<string, SQLiteConnection.IndexInfo>.Add
	|
	|-RVA: 0x271D2FC Offset: 0x271D2FC VA: 0x271D2FC
	|-Dictionary<object, bool>.Add
	|-Dictionary<string, bool>.Add
	|
	|-RVA: 0x2720D74 Offset: 0x2720D74 VA: 0x2720D74
	|-Dictionary<object, byte>.Add
	|-Dictionary<string, byte>.Add
	|
	|-RVA: 0x27247D4 Offset: 0x27247D4 VA: 0x27247D4
	|-Dictionary<object, Decimal>.Add
	|-Dictionary<string, Decimal>.Add
	|
	|-RVA: 0x27281E0 Offset: 0x27281E0 VA: 0x27281E0
	|-Dictionary<object, double>.Add
	|-Dictionary<string, double>.Add
	|
	|-RVA: 0x272BC34 Offset: 0x272BC34 VA: 0x272BC34
	|-Dictionary<object, short>.Add
	|
	|-RVA: 0x27330DC Offset: 0x27330DC VA: 0x27330DC
	|-Dictionary<object, Int32Enum>.Add
	|-Dictionary<Type, PrimitiveTypeCode>.Add
	|
	|-RVA: 0x26A2338 Offset: 0x26A2338 VA: 0x26A2338
	|-Dictionary<object, ResourceLocator>.Add
	|-Dictionary<string, ResourceLocator>.Add
	|
	|-RVA: 0x26A5D44 Offset: 0x26A5D44 VA: 0x26A5D44
	|-Dictionary<object, float>.Add
	|-Dictionary<string, float>.Add
	|-Dictionary<Object, float>.Add
	|
	|-RVA: 0x26A979C Offset: 0x26A979C VA: 0x26A979C
	|-Dictionary<object, uint>.Add
	|
	|-RVA: 0x26AD1F0 Offset: 0x26AD1F0 VA: 0x26AD1F0
	|-Dictionary<object, UInt32Enum>.Add
	|-Dictionary<string, PredefinedType>.Add
	|
	|-RVA: 0x26B0C50 Offset: 0x26B0C50 VA: 0x26B0C50
	|-Dictionary<object, Playable>.Add
	|
	|-RVA: 0x26B467C Offset: 0x26B467C VA: 0x26B467C
	|-Dictionary<HandleRef, object>.Add
	|
	|-RVA: 0x26B802C Offset: 0x26B802C VA: 0x26B802C
	|-Dictionary<float, int>.Add
	|
	|-RVA: 0x26BB940 Offset: 0x26BB940 VA: 0x26BB940
	|-Dictionary<uint, int>.Add
	|
	|-RVA: 0x285C1E0 Offset: 0x285C1E0 VA: 0x285C1E0
	|-Dictionary<uint, object>.Add
	|-Dictionary<uint, TMP_Character>.Add
	|-Dictionary<uint, Glyph>.Add
	|
	|-RVA: 0x285FB90 Offset: 0x285FB90 VA: 0x285FB90
	|-Dictionary<ValueTuple<object, int>, object>.Add
	|-Dictionary<ValueTuple<Type, int>, Stack<object>>.Add
	|
	|-RVA: 0x2863540 Offset: 0x2863540 VA: 0x2863540
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.Add
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, Terrain>.Add
	|
	|-RVA: 0x2866F74 Offset: 0x2866F74 VA: 0x2866F74
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.Add
	|
	|-RVA: 0x286AD08 Offset: 0x286AD08 VA: 0x286AD08
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.Add
	|
	|-RVA: 0x286EAF0 Offset: 0x286EAF0 VA: 0x286EAF0
	|-Dictionary<Vector3, Vector3>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 14
	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add(KeyValuePair<TKey, TValue> keyValuePair) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CC93C Offset: 0x21CC93C VA: 0x21CC93C
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x21D0358 Offset: 0x21D0358 VA: 0x21D0358
	|-Dictionary<ChartItemIndex, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x2830410 Offset: 0x2830410 VA: 0x2830410
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x2833F4C Offset: 0x2833F4C VA: 0x2833F4C
	|-Dictionary<CompStatsInfo, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x28378F0 Offset: 0x28378F0 VA: 0x28378F0
	|-Dictionary<XPathNodeRef, XPathNodeRef>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x283B3D0 Offset: 0x283B3D0 VA: 0x283B3D0
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x283EDA0 Offset: 0x283EDA0 VA: 0x283EDA0
	|-Dictionary<KeyPair<object, object>, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x2842760 Offset: 0x2842760 VA: 0x2842760
	|-Dictionary<byte, CupWeekNumInfo>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x2846114 Offset: 0x2846114 VA: 0x2846114
	|-Dictionary<byte, bool>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x26E7254 Offset: 0x26E7254 VA: 0x26E7254
	|-Dictionary<byte, byte>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x26EAC04 Offset: 0x26EAC04 VA: 0x26EAC04
	|-Dictionary<byte, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x26EE518 Offset: 0x26EE518 VA: 0x26EE518
	|-Dictionary<byte, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x26F1EA4 Offset: 0x26F1EA4 VA: 0x26F1EA4
	|-Dictionary<byte, float>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x26F57DC Offset: 0x26F57DC VA: 0x26F57DC
	|-Dictionary<KeyValuePair<object, object>, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x26F9190 Offset: 0x26F9190 VA: 0x26F9190
	|-Dictionary<DateTime, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x26FCB8C Offset: 0x26FCB8C VA: 0x26FCB8C
	|-Dictionary<double, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x2700524 Offset: 0x2700524 VA: 0x2700524
	|-Dictionary<Guid, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x2775D6C Offset: 0x2775D6C VA: 0x2775D6C
	|-Dictionary<short, byte>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x2779728 Offset: 0x2779728 VA: 0x2779728
	|-Dictionary<short, DateTime>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x277D120 Offset: 0x277D120 VA: 0x277D120
	|-Dictionary<short, double>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x2780B1C Offset: 0x2780B1C VA: 0x2780B1C
	|-Dictionary<short, short>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x27844D8 Offset: 0x27844D8 VA: 0x27844D8
	|-Dictionary<short, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x2787E64 Offset: 0x2787E64 VA: 0x2787E64
	|-Dictionary<short, float>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x278B780 Offset: 0x278B780 VA: 0x278B780
	|-Dictionary<int, bool>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x278F0A4 Offset: 0x278F0A4 VA: 0x278F0A4
	|-Dictionary<int, byte>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x273B524 Offset: 0x273B524 VA: 0x273B524
	|-Dictionary<int, char>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x273EE40 Offset: 0x273EE40 VA: 0x273EE40
	|-Dictionary<int, KeyValuePair<object, float>>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x27427F0 Offset: 0x27427F0 VA: 0x27427F0
	|-Dictionary<int, DateTime>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x27461E8 Offset: 0x27461E8 VA: 0x27461E8
	|-Dictionary<int, double>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x2749BE0 Offset: 0x2749BE0 VA: 0x2749BE0
	|-Dictionary<int, short>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x274D4E0 Offset: 0x274D4E0 VA: 0x274D4E0
	|-Dictionary<int, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x2750DD8 Offset: 0x2750DD8 VA: 0x2750DD8
	|-Dictionary<int, Int32Enum>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x27546E0 Offset: 0x27546E0 VA: 0x27546E0
	|-Dictionary<int, long>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x27580DC Offset: 0x27580DC VA: 0x27580DC
	|-Dictionary<int, IntPtr>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x275BAD8 Offset: 0x275BAD8 VA: 0x275BAD8
	|-Dictionary<int, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|-Dictionary<int, TerrainUtility.TerrainMap>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x275F464 Offset: 0x275F464 VA: 0x275F464
	|-Dictionary<int, float>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x2762D94 Offset: 0x2762D94 VA: 0x2762D94
	|-Dictionary<int, Vector3>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x2766854 Offset: 0x2766854 VA: 0x2766854
	|-Dictionary<Int32Enum, bool>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x276A180 Offset: 0x276A180 VA: 0x276A180
	|-Dictionary<Int32Enum, double>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x276DB74 Offset: 0x276DB74 VA: 0x276DB74
	|-Dictionary<Int32Enum, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x277146C Offset: 0x277146C VA: 0x277146C
	|-Dictionary<Int32Enum, Int32Enum>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x264EE04 Offset: 0x264EE04 VA: 0x264EE04
	|-Dictionary<Int32Enum, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x2652790 Offset: 0x2652790 VA: 0x2652790
	|-Dictionary<Int32Enum, float>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x26560A8 Offset: 0x26560A8 VA: 0x26560A8
	|-Dictionary<long, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x2659A2C Offset: 0x2659A2C VA: 0x2659A2C
	|-Dictionary<IntPtr, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x265D498 Offset: 0x265D498 VA: 0x265D498
	|-Dictionary<object, ES2Header>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x2661268 Offset: 0x2661268 VA: 0x2661268
	|-Dictionary<object, ES2Tag>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x2664F80 Offset: 0x2664F80 VA: 0x2664F80
	|-Dictionary<object, XPathNodeRef>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x2668A2C Offset: 0x2668A2C VA: 0x2668A2C
	|-Dictionary<object, SQLiteConnection.IndexInfo>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x271D328 Offset: 0x271D328 VA: 0x271D328
	|-Dictionary<object, bool>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x2720D9C Offset: 0x2720D9C VA: 0x2720D9C
	|-Dictionary<object, byte>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x27247FC Offset: 0x27247FC VA: 0x27247FC
	|-Dictionary<object, Decimal>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x2728208 Offset: 0x2728208 VA: 0x2728208
	|-Dictionary<object, double>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x272BC5C Offset: 0x272BC5C VA: 0x272BC5C
	|-Dictionary<object, short>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x272F6B0 Offset: 0x272F6B0 VA: 0x272F6B0
	|-Dictionary<object, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x2733104 Offset: 0x2733104 VA: 0x2733104
	|-Dictionary<object, Int32Enum>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x2736B54 Offset: 0x2736B54 VA: 0x2736B54
	|-Dictionary<object, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x26A2360 Offset: 0x26A2360 VA: 0x26A2360
	|-Dictionary<object, ResourceLocator>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x26A5D6C Offset: 0x26A5D6C VA: 0x26A5D6C
	|-Dictionary<object, float>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x26A97C4 Offset: 0x26A97C4 VA: 0x26A97C4
	|-Dictionary<object, uint>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x26AD218 Offset: 0x26AD218 VA: 0x26AD218
	|-Dictionary<object, UInt32Enum>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x26B0C78 Offset: 0x26B0C78 VA: 0x26B0C78
	|-Dictionary<object, Playable>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x26B46A4 Offset: 0x26B46A4 VA: 0x26B46A4
	|-Dictionary<HandleRef, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x26B8054 Offset: 0x26B8054 VA: 0x26B8054
	|-Dictionary<float, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x26BB968 Offset: 0x26BB968 VA: 0x26BB968
	|-Dictionary<uint, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x285C208 Offset: 0x285C208 VA: 0x285C208
	|-Dictionary<uint, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x285FBB8 Offset: 0x285FBB8 VA: 0x285FBB8
	|-Dictionary<ValueTuple<object, int>, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x2863568 Offset: 0x2863568 VA: 0x2863568
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x2866FD4 Offset: 0x2866FD4 VA: 0x2866FD4
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x286AD68 Offset: 0x286AD68 VA: 0x286AD68
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x286EB18 Offset: 0x286EB18 VA: 0x286EB18
	|-Dictionary<Vector3, Vector3>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 16
	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains(KeyValuePair<TKey, TValue> keyValuePair) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CC96C Offset: 0x21CC96C VA: 0x21CC96C
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x21D037C Offset: 0x21D037C VA: 0x21D037C
	|-Dictionary<ChartItemIndex, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x2830444 Offset: 0x2830444 VA: 0x2830444
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x2833F70 Offset: 0x2833F70 VA: 0x2833F70
	|-Dictionary<CompStatsInfo, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x2837920 Offset: 0x2837920 VA: 0x2837920
	|-Dictionary<XPathNodeRef, XPathNodeRef>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x283B400 Offset: 0x283B400 VA: 0x283B400
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x283EDD0 Offset: 0x283EDD0 VA: 0x283EDD0
	|-Dictionary<KeyPair<object, object>, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x284278C Offset: 0x284278C VA: 0x284278C
	|-Dictionary<byte, CupWeekNumInfo>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x2846140 Offset: 0x2846140 VA: 0x2846140
	|-Dictionary<byte, bool>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x26E727C Offset: 0x26E727C VA: 0x26E727C
	|-Dictionary<byte, byte>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x26EAC2C Offset: 0x26EAC2C VA: 0x26EAC2C
	|-Dictionary<byte, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x26EE53C Offset: 0x26EE53C VA: 0x26EE53C
	|-Dictionary<byte, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x26F1ED0 Offset: 0x26F1ED0 VA: 0x26F1ED0
	|-Dictionary<byte, float>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x26F580C Offset: 0x26F580C VA: 0x26F580C
	|-Dictionary<KeyValuePair<object, object>, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x26F91B4 Offset: 0x26F91B4 VA: 0x26F91B4
	|-Dictionary<DateTime, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x26FCBBC Offset: 0x26FCBBC VA: 0x26FCBBC
	|-Dictionary<double, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x2700554 Offset: 0x2700554 VA: 0x2700554
	|-Dictionary<Guid, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x2775D94 Offset: 0x2775D94 VA: 0x2775D94
	|-Dictionary<short, byte>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x277974C Offset: 0x277974C VA: 0x277974C
	|-Dictionary<short, DateTime>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x277D14C Offset: 0x277D14C VA: 0x277D14C
	|-Dictionary<short, double>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x2780B44 Offset: 0x2780B44 VA: 0x2780B44
	|-Dictionary<short, short>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x27844FC Offset: 0x27844FC VA: 0x27844FC
	|-Dictionary<short, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x2787E90 Offset: 0x2787E90 VA: 0x2787E90
	|-Dictionary<short, float>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x278B7AC Offset: 0x278B7AC VA: 0x278B7AC
	|-Dictionary<int, bool>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x278F0CC Offset: 0x278F0CC VA: 0x278F0CC
	|-Dictionary<int, byte>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x273B54C Offset: 0x273B54C VA: 0x273B54C
	|-Dictionary<int, char>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x273EE6C Offset: 0x273EE6C VA: 0x273EE6C
	|-Dictionary<int, KeyValuePair<object, float>>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x2742814 Offset: 0x2742814 VA: 0x2742814
	|-Dictionary<int, DateTime>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x2746214 Offset: 0x2746214 VA: 0x2746214
	|-Dictionary<int, double>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x2749C08 Offset: 0x2749C08 VA: 0x2749C08
	|-Dictionary<int, short>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x274D508 Offset: 0x274D508 VA: 0x274D508
	|-Dictionary<int, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x2750E00 Offset: 0x2750E00 VA: 0x2750E00
	|-Dictionary<int, Int32Enum>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x2754704 Offset: 0x2754704 VA: 0x2754704
	|-Dictionary<int, long>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x2758100 Offset: 0x2758100 VA: 0x2758100
	|-Dictionary<int, IntPtr>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x275BAFC Offset: 0x275BAFC VA: 0x275BAFC
	|-Dictionary<int, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|-Dictionary<int, TerrainUtility.TerrainMap>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x275F490 Offset: 0x275F490 VA: 0x275F490
	|-Dictionary<int, float>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x2762DD0 Offset: 0x2762DD0 VA: 0x2762DD0
	|-Dictionary<int, Vector3>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x2766880 Offset: 0x2766880 VA: 0x2766880
	|-Dictionary<Int32Enum, bool>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x276A1AC Offset: 0x276A1AC VA: 0x276A1AC
	|-Dictionary<Int32Enum, double>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x276DB9C Offset: 0x276DB9C VA: 0x276DB9C
	|-Dictionary<Int32Enum, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x2771494 Offset: 0x2771494 VA: 0x2771494
	|-Dictionary<Int32Enum, Int32Enum>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x264EE28 Offset: 0x264EE28 VA: 0x264EE28
	|-Dictionary<Int32Enum, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x26527BC Offset: 0x26527BC VA: 0x26527BC
	|-Dictionary<Int32Enum, float>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x26560CC Offset: 0x26560CC VA: 0x26560CC
	|-Dictionary<long, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x2659A50 Offset: 0x2659A50 VA: 0x2659A50
	|-Dictionary<IntPtr, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x265D4F8 Offset: 0x265D4F8 VA: 0x265D4F8
	|-Dictionary<object, ES2Header>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x26612CC Offset: 0x26612CC VA: 0x26612CC
	|-Dictionary<object, ES2Tag>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x2664FB0 Offset: 0x2664FB0 VA: 0x2664FB0
	|-Dictionary<object, XPathNodeRef>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x2668A80 Offset: 0x2668A80 VA: 0x2668A80
	|-Dictionary<object, SQLiteConnection.IndexInfo>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x271D354 Offset: 0x271D354 VA: 0x271D354
	|-Dictionary<object, bool>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x2720DC0 Offset: 0x2720DC0 VA: 0x2720DC0
	|-Dictionary<object, byte>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x272482C Offset: 0x272482C VA: 0x272482C
	|-Dictionary<object, Decimal>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x2728234 Offset: 0x2728234 VA: 0x2728234
	|-Dictionary<object, double>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x272BC80 Offset: 0x272BC80 VA: 0x272BC80
	|-Dictionary<object, short>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x272F6D4 Offset: 0x272F6D4 VA: 0x272F6D4
	|-Dictionary<object, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x2733128 Offset: 0x2733128 VA: 0x2733128
	|-Dictionary<object, Int32Enum>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x2736B78 Offset: 0x2736B78 VA: 0x2736B78
	|-Dictionary<object, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x26A2390 Offset: 0x26A2390 VA: 0x26A2390
	|-Dictionary<object, ResourceLocator>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x26A5D98 Offset: 0x26A5D98 VA: 0x26A5D98
	|-Dictionary<object, float>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x26A97E8 Offset: 0x26A97E8 VA: 0x26A97E8
	|-Dictionary<object, uint>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x26AD23C Offset: 0x26AD23C VA: 0x26AD23C
	|-Dictionary<object, UInt32Enum>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x26B0CA8 Offset: 0x26B0CA8 VA: 0x26B0CA8
	|-Dictionary<object, Playable>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x26B46D4 Offset: 0x26B46D4 VA: 0x26B46D4
	|-Dictionary<HandleRef, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x26B8084 Offset: 0x26B8084 VA: 0x26B8084
	|-Dictionary<float, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x26BB990 Offset: 0x26BB990 VA: 0x26BB990
	|-Dictionary<uint, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x285C22C Offset: 0x285C22C VA: 0x285C22C
	|-Dictionary<uint, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x285FBE8 Offset: 0x285FBE8 VA: 0x285FBE8
	|-Dictionary<ValueTuple<object, int>, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x286358C Offset: 0x286358C VA: 0x286358C
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x2867034 Offset: 0x2867034 VA: 0x2867034
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x286ADCC Offset: 0x286ADCC VA: 0x286ADCC
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x286EB4C Offset: 0x286EB4C VA: 0x286EB4C
	|-Dictionary<Vector3, Vector3>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 18
	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove(KeyValuePair<TKey, TValue> keyValuePair) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CCA28 Offset: 0x21CCA28 VA: 0x21CCA28
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x21D0430 Offset: 0x21D0430 VA: 0x21D0430
	|-Dictionary<ChartItemIndex, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x2830504 Offset: 0x2830504 VA: 0x2830504
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x2834024 Offset: 0x2834024 VA: 0x2834024
	|-Dictionary<CompStatsInfo, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x28379E0 Offset: 0x28379E0 VA: 0x28379E0
	|-Dictionary<XPathNodeRef, XPathNodeRef>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x283B4BC Offset: 0x283B4BC VA: 0x283B4BC
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x283EE8C Offset: 0x283EE8C VA: 0x283EE8C
	|-Dictionary<KeyPair<object, object>, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x2842844 Offset: 0x2842844 VA: 0x2842844
	|-Dictionary<byte, CupWeekNumInfo>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x28461F8 Offset: 0x28461F8 VA: 0x28461F8
	|-Dictionary<byte, bool>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x26E7330 Offset: 0x26E7330 VA: 0x26E7330
	|-Dictionary<byte, byte>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x26EACDC Offset: 0x26EACDC VA: 0x26EACDC
	|-Dictionary<byte, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x26EE5F0 Offset: 0x26EE5F0 VA: 0x26EE5F0
	|-Dictionary<byte, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x26F1F84 Offset: 0x26F1F84 VA: 0x26F1F84
	|-Dictionary<byte, float>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x26F58C8 Offset: 0x26F58C8 VA: 0x26F58C8
	|-Dictionary<KeyValuePair<object, object>, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x26F9268 Offset: 0x26F9268 VA: 0x26F9268
	|-Dictionary<DateTime, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x26FCC78 Offset: 0x26FCC78 VA: 0x26FCC78
	|-Dictionary<double, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x2700610 Offset: 0x2700610 VA: 0x2700610
	|-Dictionary<Guid, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x2775E48 Offset: 0x2775E48 VA: 0x2775E48
	|-Dictionary<short, byte>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x2779800 Offset: 0x2779800 VA: 0x2779800
	|-Dictionary<short, DateTime>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x277D200 Offset: 0x277D200 VA: 0x277D200
	|-Dictionary<short, double>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x2780BF8 Offset: 0x2780BF8 VA: 0x2780BF8
	|-Dictionary<short, short>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x27845B0 Offset: 0x27845B0 VA: 0x27845B0
	|-Dictionary<short, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x2787F44 Offset: 0x2787F44 VA: 0x2787F44
	|-Dictionary<short, float>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x278B860 Offset: 0x278B860 VA: 0x278B860
	|-Dictionary<int, bool>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x278F17C Offset: 0x278F17C VA: 0x278F17C
	|-Dictionary<int, byte>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x273B5FC Offset: 0x273B5FC VA: 0x273B5FC
	|-Dictionary<int, char>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x273EF24 Offset: 0x273EF24 VA: 0x273EF24
	|-Dictionary<int, KeyValuePair<object, float>>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x27428C8 Offset: 0x27428C8 VA: 0x27428C8
	|-Dictionary<int, DateTime>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x27462C8 Offset: 0x27462C8 VA: 0x27462C8
	|-Dictionary<int, double>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x2749CB8 Offset: 0x2749CB8 VA: 0x2749CB8
	|-Dictionary<int, short>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x274D5B8 Offset: 0x274D5B8 VA: 0x274D5B8
	|-Dictionary<int, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x2750EB0 Offset: 0x2750EB0 VA: 0x2750EB0
	|-Dictionary<int, Int32Enum>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x27547B8 Offset: 0x27547B8 VA: 0x27547B8
	|-Dictionary<int, long>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x27581B4 Offset: 0x27581B4 VA: 0x27581B4
	|-Dictionary<int, IntPtr>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x275BBB0 Offset: 0x275BBB0 VA: 0x275BBB0
	|-Dictionary<int, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|-Dictionary<int, TerrainUtility.TerrainMap>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x275F544 Offset: 0x275F544 VA: 0x275F544
	|-Dictionary<int, float>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x2762EA8 Offset: 0x2762EA8 VA: 0x2762EA8
	|-Dictionary<int, Vector3>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x2766934 Offset: 0x2766934 VA: 0x2766934
	|-Dictionary<Int32Enum, bool>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x276A260 Offset: 0x276A260 VA: 0x276A260
	|-Dictionary<Int32Enum, double>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x276DC4C Offset: 0x276DC4C VA: 0x276DC4C
	|-Dictionary<Int32Enum, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x2771544 Offset: 0x2771544 VA: 0x2771544
	|-Dictionary<Int32Enum, Int32Enum>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x264EEDC Offset: 0x264EEDC VA: 0x264EEDC
	|-Dictionary<Int32Enum, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x2652870 Offset: 0x2652870 VA: 0x2652870
	|-Dictionary<Int32Enum, float>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x2656180 Offset: 0x2656180 VA: 0x2656180
	|-Dictionary<long, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x2659B04 Offset: 0x2659B04 VA: 0x2659B04
	|-Dictionary<IntPtr, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x265D5FC Offset: 0x265D5FC VA: 0x265D5FC
	|-Dictionary<object, ES2Header>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x26613D4 Offset: 0x26613D4 VA: 0x26613D4
	|-Dictionary<object, ES2Tag>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x2665068 Offset: 0x2665068 VA: 0x2665068
	|-Dictionary<object, XPathNodeRef>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x2668B68 Offset: 0x2668B68 VA: 0x2668B68
	|-Dictionary<object, SQLiteConnection.IndexInfo>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x271D40C Offset: 0x271D40C VA: 0x271D40C
	|-Dictionary<object, bool>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x2720E74 Offset: 0x2720E74 VA: 0x2720E74
	|-Dictionary<object, byte>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x27248E4 Offset: 0x27248E4 VA: 0x27248E4
	|-Dictionary<object, Decimal>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x27282E8 Offset: 0x27282E8 VA: 0x27282E8
	|-Dictionary<object, double>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x272BD34 Offset: 0x272BD34 VA: 0x272BD34
	|-Dictionary<object, short>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x272F788 Offset: 0x272F788 VA: 0x272F788
	|-Dictionary<object, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x27331DC Offset: 0x27331DC VA: 0x27331DC
	|-Dictionary<object, Int32Enum>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x2736C2C Offset: 0x2736C2C VA: 0x2736C2C
	|-Dictionary<object, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x26A2448 Offset: 0x26A2448 VA: 0x26A2448
	|-Dictionary<object, ResourceLocator>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x26A5E4C Offset: 0x26A5E4C VA: 0x26A5E4C
	|-Dictionary<object, float>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x26A989C Offset: 0x26A989C VA: 0x26A989C
	|-Dictionary<object, uint>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x26AD2F0 Offset: 0x26AD2F0 VA: 0x26AD2F0
	|-Dictionary<object, UInt32Enum>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x26B0D60 Offset: 0x26B0D60 VA: 0x26B0D60
	|-Dictionary<object, Playable>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x26B4790 Offset: 0x26B4790 VA: 0x26B4790
	|-Dictionary<HandleRef, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x26B8138 Offset: 0x26B8138 VA: 0x26B8138
	|-Dictionary<float, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x26BBA40 Offset: 0x26BBA40 VA: 0x26BBA40
	|-Dictionary<uint, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x285C2E0 Offset: 0x285C2E0 VA: 0x285C2E0
	|-Dictionary<uint, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x285FCA4 Offset: 0x285FCA4 VA: 0x285FCA4
	|-Dictionary<ValueTuple<object, int>, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x2863640 Offset: 0x2863640 VA: 0x2863640
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x2867138 Offset: 0x2867138 VA: 0x2867138
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x286AED4 Offset: 0x286AED4 VA: 0x286AED4
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x286EC10 Offset: 0x286EC10 VA: 0x286EC10
	|-Dictionary<Vector3, Vector3>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 27
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x264EFB8 Offset: 0x264EFB8 VA: 0x264EFB8
	|-Dictionary<BalanceType, List<double>>.Clear
	|-Dictionary<Int32Enum, object>.Clear
	|
	|-RVA: 0x21CCB00 Offset: 0x21CCB00 VA: 0x21CCB00
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.Clear
	|
	|-RVA: 0x21D050C Offset: 0x21D050C VA: 0x21D050C
	|-Dictionary<ChartItemIndex, BarChart.BarObject>.Clear
	|-Dictionary<ChartItemIndex, object>.Clear
	|
	|-RVA: 0x272F864 Offset: 0x272F864 VA: 0x272F864
	|-Dictionary<ChartDataItemBase, int>.Clear
	|-Dictionary<object, int>.Clear
	|-Dictionary<string, int>.Clear
	|
	|-RVA: 0x28305E4 Offset: 0x28305E4 VA: 0x28305E4
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.Clear
	|
	|-RVA: 0x2834100 Offset: 0x2834100 VA: 0x2834100
	|-Dictionary<CompStatsInfo, object>.Clear
	|
	|-RVA: 0x2837ABC Offset: 0x2837ABC VA: 0x2837ABC
	|-Dictionary<XPathNodeRef, XPathNodeRef>.Clear
	|
	|-RVA: 0x283B594 Offset: 0x283B594 VA: 0x283B594
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.Clear
	|
	|-RVA: 0x283EF64 Offset: 0x283EF64 VA: 0x283EF64
	|-Dictionary<KeyPair<object, object>, object>.Clear
	|
	|-RVA: 0x2842918 Offset: 0x2842918 VA: 0x2842918
	|-Dictionary<byte, CupWeekNumInfo>.Clear
	|
	|-RVA: 0x28462CC Offset: 0x28462CC VA: 0x28462CC
	|-Dictionary<byte, bool>.Clear
	|
	|-RVA: 0x26E7400 Offset: 0x26E7400 VA: 0x26E7400
	|-Dictionary<byte, byte>.Clear
	|
	|-RVA: 0x26EADA8 Offset: 0x26EADA8 VA: 0x26EADA8
	|-Dictionary<byte, int>.Clear
	|
	|-RVA: 0x26EE6CC Offset: 0x26EE6CC VA: 0x26EE6CC
	|-Dictionary<byte, object>.Clear
	|
	|-RVA: 0x26F2054 Offset: 0x26F2054 VA: 0x26F2054
	|-Dictionary<byte, float>.Clear
	|
	|-RVA: 0x26F59A0 Offset: 0x26F59A0 VA: 0x26F59A0
	|-Dictionary<KeyValuePair<object, object>, object>.Clear
	|
	|-RVA: 0x2736D08 Offset: 0x2736D08 VA: 0x2736D08
	|-Dictionary<DataRow, DataRowView>.Clear
	|-Dictionary<object, object>.Clear
	|-Dictionary<string, BillboardText>.Clear
	|-Dictionary<string, BaseScrollableCategoryData>.Clear
	|-Dictionary<string, CanvasCandleChart.CategoryObject>.Clear
	|-Dictionary<string, GraphChart.CategoryObject>.Clear
	|-Dictionary<string, PieChart.PieObject>.Clear
	|-Dictionary<string, Fixture>.Clear
	|-Dictionary<string, JToken>.Clear
	|-Dictionary<string, Dictionary<int, BillboardText>>.Clear
	|-Dictionary<string, Dictionary<string, Reporter.Log>>.Clear
	|-Dictionary<string, List<BillboardText>>.Clear
	|-Dictionary<string, List<double>>.Clear
	|-Dictionary<string, object>.Clear
	|-Dictionary<string, string>.Clear
	|-Dictionary<string, Material>.Clear
	|-Dictionary<string, Transform>.Clear
	|-Dictionary<Type, VolumeComponent>.Clear
	|-Dictionary<Type, Transform>.Clear
	|-Dictionary<XmlQualifiedName, XmlSchemaObject>.Clear
	|-Dictionary<Transform, UpdateTracker.UpdateStatus>.Clear
	|
	|-RVA: 0x26F9344 Offset: 0x26F9344 VA: 0x26F9344
	|-Dictionary<DateTime, int>.Clear
	|
	|-RVA: 0x26FCD5C Offset: 0x26FCD5C VA: 0x26FCD5C
	|-Dictionary<double, object>.Clear
	|-Dictionary<double, string>.Clear
	|
	|-RVA: 0x27006E8 Offset: 0x27006E8 VA: 0x27006E8
	|-Dictionary<Guid, object>.Clear
	|
	|-RVA: 0x278468C Offset: 0x278468C VA: 0x278468C
	|-Dictionary<short, Club>.Clear
	|-Dictionary<short, LeagueTableScreen.DetailedStat>.Clear
	|-Dictionary<short, List<TransferWindow>>.Clear
	|-Dictionary<short, object>.Clear
	|
	|-RVA: 0x2775F18 Offset: 0x2775F18 VA: 0x2775F18
	|-Dictionary<short, byte>.Clear
	|
	|-RVA: 0x27798DC Offset: 0x27798DC VA: 0x27798DC
	|-Dictionary<short, DateTime>.Clear
	|
	|-RVA: 0x277D2DC Offset: 0x277D2DC VA: 0x277D2DC
	|-Dictionary<short, double>.Clear
	|
	|-RVA: 0x2780CC8 Offset: 0x2780CC8 VA: 0x2780CC8
	|-Dictionary<short, short>.Clear
	|
	|-RVA: 0x2788014 Offset: 0x2788014 VA: 0x2788014
	|-Dictionary<short, float>.Clear
	|
	|-RVA: 0x275BC8C Offset: 0x275BC8C VA: 0x275BC8C
	|-Dictionary<int, BillboardText>.Clear
	|-Dictionary<int, Club>.Clear
	|-Dictionary<int, LeagueData>.Clear
	|-Dictionary<int, PlayerData>.Clear
	|-Dictionary<int, PlayerShortlist>.Clear
	|-Dictionary<int, StatContainer>.Clear
	|-Dictionary<int, List<InjuredPlayer>>.Clear
	|-Dictionary<int, List<short>>.Clear
	|-Dictionary<int, List<int>>.Clear
	|-Dictionary<int, object>.Clear
	|-Dictionary<int, string>.Clear
	|-Dictionary<int, TMP_Style>.Clear
	|-Dictionary<int, Transfer>.Clear
	|-Dictionary<int, PointerEventData>.Clear
	|-Dictionary<int, TerrainUtility.TerrainMap>.Clear
	|-Dictionary<int, GameObject>.Clear
	|-Dictionary<int, Material>.Clear
	|-Dictionary<int, RTHandle[]>.Clear
	|-Dictionary<int, Transform>.Clear
	|
	|-RVA: 0x278B930 Offset: 0x278B930 VA: 0x278B930
	|-Dictionary<int, bool>.Clear
	|
	|-RVA: 0x278F248 Offset: 0x278F248 VA: 0x278F248
	|-Dictionary<int, byte>.Clear
	|
	|-RVA: 0x273B6C8 Offset: 0x273B6C8 VA: 0x273B6C8
	|-Dictionary<int, char>.Clear
	|
	|-RVA: 0x273EFF8 Offset: 0x273EFF8 VA: 0x273EFF8
	|-Dictionary<int, KeyValuePair<object, float>>.Clear
	|
	|-RVA: 0x27429A4 Offset: 0x27429A4 VA: 0x27429A4
	|-Dictionary<int, DateTime>.Clear
	|
	|-RVA: 0x27463A4 Offset: 0x27463A4 VA: 0x27463A4
	|-Dictionary<int, double>.Clear
	|
	|-RVA: 0x2749D84 Offset: 0x2749D84 VA: 0x2749D84
	|-Dictionary<int, short>.Clear
	|
	|-RVA: 0x274D684 Offset: 0x274D684 VA: 0x274D684
	|-Dictionary<int, int>.Clear
	|
	|-RVA: 0x2750F7C Offset: 0x2750F7C VA: 0x2750F7C
	|-Dictionary<int, Int32Enum>.Clear
	|
	|-RVA: 0x2754894 Offset: 0x2754894 VA: 0x2754894
	|-Dictionary<int, long>.Clear
	|
	|-RVA: 0x2758290 Offset: 0x2758290 VA: 0x2758290
	|-Dictionary<int, IntPtr>.Clear
	|
	|-RVA: 0x275F614 Offset: 0x275F614 VA: 0x275F614
	|-Dictionary<int, float>.Clear
	|
	|-RVA: 0x2762F9C Offset: 0x2762F9C VA: 0x2762F9C
	|-Dictionary<int, Vector3>.Clear
	|
	|-RVA: 0x2766A04 Offset: 0x2766A04 VA: 0x2766A04
	|-Dictionary<Int32Enum, bool>.Clear
	|-Dictionary<GraphicsFormat, bool>.Clear
	|-Dictionary<RenderTextureFormat, bool>.Clear
	|
	|-RVA: 0x276A33C Offset: 0x276A33C VA: 0x276A33C
	|-Dictionary<Int32Enum, double>.Clear
	|
	|-RVA: 0x276DD18 Offset: 0x276DD18 VA: 0x276DD18
	|-Dictionary<Int32Enum, int>.Clear
	|
	|-RVA: 0x2771610 Offset: 0x2771610 VA: 0x2771610
	|-Dictionary<Int32Enum, Int32Enum>.Clear
	|
	|-RVA: 0x2652940 Offset: 0x2652940 VA: 0x2652940
	|-Dictionary<Int32Enum, float>.Clear
	|
	|-RVA: 0x265625C Offset: 0x265625C VA: 0x265625C
	|-Dictionary<long, object>.Clear
	|-Dictionary<long, TMP_GlyphPairAdjustmentRecord>.Clear
	|
	|-RVA: 0x2659BE0 Offset: 0x2659BE0 VA: 0x2659BE0
	|-Dictionary<IntPtr, object>.Clear
	|
	|-RVA: 0x265D71C Offset: 0x265D71C VA: 0x265D71C
	|-Dictionary<object, ES2Header>.Clear
	|
	|-RVA: 0x26614F8 Offset: 0x26614F8 VA: 0x26614F8
	|-Dictionary<object, ES2Tag>.Clear
	|
	|-RVA: 0x266513C Offset: 0x266513C VA: 0x266513C
	|-Dictionary<object, XPathNodeRef>.Clear
	|
	|-RVA: 0x2668C6C Offset: 0x2668C6C VA: 0x2668C6C
	|-Dictionary<object, SQLiteConnection.IndexInfo>.Clear
	|
	|-RVA: 0x271D4EC Offset: 0x271D4EC VA: 0x271D4EC
	|-Dictionary<object, bool>.Clear
	|
	|-RVA: 0x2720F50 Offset: 0x2720F50 VA: 0x2720F50
	|-Dictionary<object, byte>.Clear
	|
	|-RVA: 0x27249B8 Offset: 0x27249B8 VA: 0x27249B8
	|-Dictionary<object, Decimal>.Clear
	|
	|-RVA: 0x27283C4 Offset: 0x27283C4 VA: 0x27283C4
	|-Dictionary<object, double>.Clear
	|-Dictionary<string, double>.Clear
	|
	|-RVA: 0x272BE10 Offset: 0x272BE10 VA: 0x272BE10
	|-Dictionary<object, short>.Clear
	|
	|-RVA: 0x27332B8 Offset: 0x27332B8 VA: 0x27332B8
	|-Dictionary<object, Int32Enum>.Clear
	|
	|-RVA: 0x26A251C Offset: 0x26A251C VA: 0x26A251C
	|-Dictionary<object, ResourceLocator>.Clear
	|
	|-RVA: 0x26A5F28 Offset: 0x26A5F28 VA: 0x26A5F28
	|-Dictionary<object, float>.Clear
	|
	|-RVA: 0x26A9978 Offset: 0x26A9978 VA: 0x26A9978
	|-Dictionary<object, uint>.Clear
	|
	|-RVA: 0x26AD3CC Offset: 0x26AD3CC VA: 0x26AD3CC
	|-Dictionary<object, UInt32Enum>.Clear
	|
	|-RVA: 0x26B0E34 Offset: 0x26B0E34 VA: 0x26B0E34
	|-Dictionary<object, Playable>.Clear
	|-Dictionary<TrackAsset, Playable>.Clear
	|
	|-RVA: 0x26B4868 Offset: 0x26B4868 VA: 0x26B4868
	|-Dictionary<HandleRef, object>.Clear
	|
	|-RVA: 0x26B8214 Offset: 0x26B8214 VA: 0x26B8214
	|-Dictionary<float, int>.Clear
	|
	|-RVA: 0x26BBB0C Offset: 0x26BBB0C VA: 0x26BBB0C
	|-Dictionary<uint, int>.Clear
	|
	|-RVA: 0x285C3BC Offset: 0x285C3BC VA: 0x285C3BC
	|-Dictionary<uint, object>.Clear
	|-Dictionary<uint, TMP_Character>.Clear
	|-Dictionary<uint, Glyph>.Clear
	|
	|-RVA: 0x285FD7C Offset: 0x285FD7C VA: 0x285FD7C
	|-Dictionary<ValueTuple<object, int>, object>.Clear
	|
	|-RVA: 0x286371C Offset: 0x286371C VA: 0x286371C
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.Clear
	|
	|-RVA: 0x2867258 Offset: 0x2867258 VA: 0x2867258
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.Clear
	|
	|-RVA: 0x286AFFC Offset: 0x286AFFC VA: 0x286AFFC
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.Clear
	|
	|-RVA: 0x286ECF4 Offset: 0x286ECF4 VA: 0x286ECF4
	|-Dictionary<Vector3, Vector3>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 34
	public bool ContainsKey(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CCB98 Offset: 0x21CCB98 VA: 0x21CCB98
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.ContainsKey
	|
	|-RVA: 0x21D05A4 Offset: 0x21D05A4 VA: 0x21D05A4
	|-Dictionary<ChartItemIndex, object>.ContainsKey
	|
	|-RVA: 0x283067C Offset: 0x283067C VA: 0x283067C
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.ContainsKey
	|
	|-RVA: 0x264F050 Offset: 0x264F050 VA: 0x264F050
	|-Dictionary<ClubProfileScreen.ClubTabs, GameObject>.ContainsKey
	|-Dictionary<ConcernType, ConcernsTrigger>.ContainsKey
	|-Dictionary<MatchReportScreen.MatchReportTabs, GameObject>.ContainsKey
	|-Dictionary<MatchReportScreen.MatchReportTabs, Button>.ContainsKey
	|-Dictionary<PlayerCardType, GameObject>.ContainsKey
	|-Dictionary<PlayerProfileScreen.PlayerTabs, GameObject>.ContainsKey
	|-Dictionary<SeController.PitchPlayerType, Material>.ContainsKey
	|-Dictionary<SquadReportController.SquadTab, GameObject>.ContainsKey
	|-Dictionary<Int32Enum, object>.ContainsKey
	|-Dictionary<SystemLanguage, string>.ContainsKey
	|
	|-RVA: 0x2834198 Offset: 0x2834198 VA: 0x2834198
	|-Dictionary<CompStatsInfo, CompetitionStatsContainer>.ContainsKey
	|-Dictionary<CompStatsInfo, object>.ContainsKey
	|
	|-RVA: 0x2837B54 Offset: 0x2837B54 VA: 0x2837B54
	|-Dictionary<XPathNodeRef, XPathNodeRef>.ContainsKey
	|
	|-RVA: 0x283B62C Offset: 0x283B62C VA: 0x283B62C
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.ContainsKey
	|
	|-RVA: 0x283EFFC Offset: 0x283EFFC VA: 0x283EFFC
	|-Dictionary<KeyPair<object, object>, object>.ContainsKey
	|
	|-RVA: 0x2736DA0 Offset: 0x2736DA0 VA: 0x2736DA0
	|-Dictionary<Action, LinkedListNode<Action>>.ContainsKey
	|-Dictionary<DataRow, DataRowView>.ContainsKey
	|-Dictionary<DataTable, List<DataTable>>.ContainsKey
	|-Dictionary<object, object>.ContainsKey
	|-Dictionary<string, BillboardText>.ContainsKey
	|-Dictionary<string, Cache>.ContainsKey
	|-Dictionary<string, CareerEntryList>.ContainsKey
	|-Dictionary<string, BaseScrollableCategoryData>.ContainsKey
	|-Dictionary<string, Fixture>.ContainsKey
	|-Dictionary<string, Participant>.ContainsKey
	|-Dictionary<string, MultiplayerParticipant>.ContainsKey
	|-Dictionary<string, JToken>.ContainsKey
	|-Dictionary<string, SeasonHistory>.ContainsKey
	|-Dictionary<string, SeasonStatsContainer>.ContainsKey
	|-Dictionary<string, JSONNode>.ContainsKey
	|-Dictionary<string, Dictionary<string, object>>.ContainsKey
	|-Dictionary<string, PropertyDescriptor>.ContainsKey
	|-Dictionary<string, DataColumn>.ContainsKey
	|-Dictionary<string, ZipArchiveEntry>.ContainsKey
	|-Dictionary<string, WebConnectionGroup>.ContainsKey
	|-Dictionary<string, object>.ContainsKey
	|-Dictionary<string, string>.ContainsKey
	|-Dictionary<string, Type>.ContainsKey
	|-Dictionary<string, SchemaNotation>.ContainsKey
	|-Dictionary<string, JSONNode>.ContainsKey
	|-Dictionary<string, GameObject>.ContainsKey
	|-Dictionary<string, Material>.ContainsKey
	|-Dictionary<string, Sprite>.ContainsKey
	|-Dictionary<string, Transform>.ContainsKey
	|-Dictionary<string, WeatherStaticData.WeatherPattern>.ContainsKey
	|-Dictionary<string, cSquad.cPendingRes>.ContainsKey
	|-Dictionary<string, cTeam>.ContainsKey
	|-Dictionary<IDtdEntityInfo, IDtdEntityInfo>.ContainsKey
	|-Dictionary<XmlQualifiedName, SchemaAttDef>.ContainsKey
	|-Dictionary<XmlQualifiedName, SchemaElementDecl>.ContainsKey
	|-Dictionary<XmlQualifiedName, SchemaEntity>.ContainsKey
	|-Dictionary<XmlQualifiedName, XmlSchemaObject>.ContainsKey
	|-Dictionary<XmlQualifiedName, XmlQualifiedName>.ContainsKey
	|-Dictionary<cPlayer, Transform>.ContainsKey
	|
	|-RVA: 0x28429B0 Offset: 0x28429B0 VA: 0x28429B0
	|-Dictionary<byte, CupWeekNumInfo>.ContainsKey
	|
	|-RVA: 0x2846364 Offset: 0x2846364 VA: 0x2846364
	|-Dictionary<byte, bool>.ContainsKey
	|
	|-RVA: 0x26E7498 Offset: 0x26E7498 VA: 0x26E7498
	|-Dictionary<byte, byte>.ContainsKey
	|
	|-RVA: 0x26EAE40 Offset: 0x26EAE40 VA: 0x26EAE40
	|-Dictionary<byte, int>.ContainsKey
	|
	|-RVA: 0x26EE764 Offset: 0x26EE764 VA: 0x26EE764
	|-Dictionary<byte, object>.ContainsKey
	|-Dictionary<byte, string>.ContainsKey
	|
	|-RVA: 0x26F20EC Offset: 0x26F20EC VA: 0x26F20EC
	|-Dictionary<byte, float>.ContainsKey
	|
	|-RVA: 0x26F5A38 Offset: 0x26F5A38 VA: 0x26F5A38
	|-Dictionary<KeyValuePair<object, object>, object>.ContainsKey
	|
	|-RVA: 0x26F93DC Offset: 0x26F93DC VA: 0x26F93DC
	|-Dictionary<DateTime, int>.ContainsKey
	|
	|-RVA: 0x26FCDF4 Offset: 0x26FCDF4 VA: 0x26FCDF4
	|-Dictionary<double, object>.ContainsKey
	|
	|-RVA: 0x2700780 Offset: 0x2700780 VA: 0x2700780
	|-Dictionary<Guid, MonoTlsProvider>.ContainsKey
	|-Dictionary<Guid, object>.ContainsKey
	|
	|-RVA: 0x2784724 Offset: 0x2784724 VA: 0x2784724
	|-Dictionary<short, CareerEntry>.ContainsKey
	|-Dictionary<short, Club>.ContainsKey
	|-Dictionary<short, LeagueTableScreen.DetailedStat>.ContainsKey
	|-Dictionary<short, ListInt>.ContainsKey
	|-Dictionary<short, PlayerSquad>.ContainsKey
	|-Dictionary<short, PromoAdvertInteraction>.ContainsKey
	|-Dictionary<short, StadiumStaticData.StadiumBuilding>.ContainsKey
	|-Dictionary<short, StatContainer>.ContainsKey
	|-Dictionary<short, List<short>>.ContainsKey
	|-Dictionary<short, List<TransferWindow>>.ContainsKey
	|-Dictionary<short, object>.ContainsKey
	|-Dictionary<short, TrophyList>.ContainsKey
	|
	|-RVA: 0x2775FB0 Offset: 0x2775FB0 VA: 0x2775FB0
	|-Dictionary<short, byte>.ContainsKey
	|
	|-RVA: 0x2779974 Offset: 0x2779974 VA: 0x2779974
	|-Dictionary<short, DateTime>.ContainsKey
	|
	|-RVA: 0x277D374 Offset: 0x277D374 VA: 0x277D374
	|-Dictionary<short, double>.ContainsKey
	|
	|-RVA: 0x2780D60 Offset: 0x2780D60 VA: 0x2780D60
	|-Dictionary<short, short>.ContainsKey
	|
	|-RVA: 0x27880AC Offset: 0x27880AC VA: 0x27880AC
	|-Dictionary<short, float>.ContainsKey
	|
	|-RVA: 0x275BD24 Offset: 0x275BD24 VA: 0x275BD24
	|-Dictionary<int, Association>.ContainsKey
	|-Dictionary<int, AssociationSeasonLogList>.ContainsKey
	|-Dictionary<int, AwardsContainer>.ContainsKey
	|-Dictionary<int, BestPlayer>.ContainsKey
	|-Dictionary<int, CoachReport>.ContainsKey
	|-Dictionary<int, ContinentalComp>.ContainsKey
	|-Dictionary<int, CountryData>.ContainsKey
	|-Dictionary<int, CupData>.ContainsKey
	|-Dictionary<int, CustomFormation>.ContainsKey
	|-Dictionary<int, FormationHelper>.ContainsKey
	|-Dictionary<int, FreeAgent>.ContainsKey
	|-Dictionary<int, InjuredPlayer>.ContainsKey
	|-Dictionary<int, LeagueData>.ContainsKey
	|-Dictionary<int, LeagueFinances>.ContainsKey
	|-Dictionary<int, ListInt>.ContainsKey
	|-Dictionary<int, ManagerData>.ContainsKey
	|-Dictionary<int, MatchReportPlayer>.ContainsKey
	|-Dictionary<int, PlayerCareerStats>.ContainsKey
	|-Dictionary<int, PlayerData>.ContainsKey
	|-Dictionary<int, PlayerForBestTeamList>.ContainsKey
	|-Dictionary<int, PlayerShortlist>.ContainsKey
	|-Dictionary<int, PlayerStatusInfo>.ContainsKey
	|-Dictionary<int, SaveMetadata>.ContainsKey
	|-Dictionary<int, Scout>.ContainsKey
	|-Dictionary<int, ScoutedAttributesPlayer>.ContainsKey
	|-Dictionary<int, StadiumData>.ContainsKey
	|-Dictionary<int, Staff>.ContainsKey
	|-Dictionary<int, StatContainer>.ContainsKey
	|-Dictionary<int, List<FixtureSet>>.ContainsKey
	|-Dictionary<int, List<InjuredPlayer>>.ContainsKey
	|-Dictionary<int, List<short>>.ContainsKey
	|-Dictionary<int, List<int>>.ContainsKey
	|-Dictionary<int, object>.ContainsKey
	|-Dictionary<int, string>.ContainsKey
	|-Dictionary<int, string[]>.ContainsKey
	|-Dictionary<int, TMP_ColorGradient>.ContainsKey
	|-Dictionary<int, TMP_FontAsset>.ContainsKey
	|-Dictionary<int, TMP_SpriteAsset>.ContainsKey
	|-Dictionary<int, TMP_Style>.ContainsKey
	|-Dictionary<int, TrainingPlayer>.ContainsKey
	|-Dictionary<int, Transfer>.ContainsKey
	|-Dictionary<int, TerrainUtility.TerrainMap>.ContainsKey
	|-Dictionary<int, GameObject>.ContainsKey
	|-Dictionary<int, Material>.ContainsKey
	|-Dictionary<int, RTHandle[]>.ContainsKey
	|-Dictionary<int, Sprite>.ContainsKey
	|-Dictionary<int, Transform>.ContainsKey
	|-Dictionary<int, Dropdown>.ContainsKey
	|-Dictionary<int, Slider>.ContainsKey
	|-Dictionary<int, Toggle>.ContainsKey
	|-Dictionary<int, UserManagerLevel>.ContainsKey
	|-Dictionary<int, WeeklyActivity>.ContainsKey
	|-Dictionary<int, YouthPredictedRatings>.ContainsKey
	|-Dictionary<int, cCollisionPair>.ContainsKey
	|-Dictionary<int, cInjuries.cInjuredPart>.ContainsKey
	|-Dictionary<int, cPlayer>.ContainsKey
	|-Dictionary<int, v2d>.ContainsKey
	|-Dictionary<int, v3d>.ContainsKey
	|
	|-RVA: 0x278B9C8 Offset: 0x278B9C8 VA: 0x278B9C8
	|-Dictionary<int, bool>.ContainsKey
	|
	|-RVA: 0x278F2E0 Offset: 0x278F2E0 VA: 0x278F2E0
	|-Dictionary<int, byte>.ContainsKey
	|
	|-RVA: 0x273B760 Offset: 0x273B760 VA: 0x273B760
	|-Dictionary<int, char>.ContainsKey
	|
	|-RVA: 0x273F090 Offset: 0x273F090 VA: 0x273F090
	|-Dictionary<int, KeyValuePair<object, float>>.ContainsKey
	|
	|-RVA: 0x2742A3C Offset: 0x2742A3C VA: 0x2742A3C
	|-Dictionary<int, DateTime>.ContainsKey
	|
	|-RVA: 0x274643C Offset: 0x274643C VA: 0x274643C
	|-Dictionary<int, double>.ContainsKey
	|
	|-RVA: 0x2749E1C Offset: 0x2749E1C VA: 0x2749E1C
	|-Dictionary<int, short>.ContainsKey
	|
	|-RVA: 0x274D71C Offset: 0x274D71C VA: 0x274D71C
	|-Dictionary<int, int>.ContainsKey
	|
	|-RVA: 0x2751014 Offset: 0x2751014 VA: 0x2751014
	|-Dictionary<int, Int32Enum>.ContainsKey
	|-Dictionary<int, ePlayerSquadStatus>.ContainsKey
	|
	|-RVA: 0x275492C Offset: 0x275492C VA: 0x275492C
	|-Dictionary<int, long>.ContainsKey
	|
	|-RVA: 0x2758328 Offset: 0x2758328 VA: 0x2758328
	|-Dictionary<int, IntPtr>.ContainsKey
	|
	|-RVA: 0x275F6AC Offset: 0x275F6AC VA: 0x275F6AC
	|-Dictionary<int, float>.ContainsKey
	|
	|-RVA: 0x2763034 Offset: 0x2763034 VA: 0x2763034
	|-Dictionary<int, Vector3>.ContainsKey
	|
	|-RVA: 0x2766A9C Offset: 0x2766A9C VA: 0x2766A9C
	|-Dictionary<Int32Enum, bool>.ContainsKey
	|
	|-RVA: 0x276A3D4 Offset: 0x276A3D4 VA: 0x276A3D4
	|-Dictionary<Int32Enum, double>.ContainsKey
	|
	|-RVA: 0x276DDB0 Offset: 0x276DDB0 VA: 0x276DDB0
	|-Dictionary<Int32Enum, int>.ContainsKey
	|-Dictionary<Training.TrainingSession, int>.ContainsKey
	|
	|-RVA: 0x27716A8 Offset: 0x27716A8 VA: 0x27716A8
	|-Dictionary<Int32Enum, Int32Enum>.ContainsKey
	|
	|-RVA: 0x26529D8 Offset: 0x26529D8 VA: 0x26529D8
	|-Dictionary<Int32Enum, float>.ContainsKey
	|
	|-RVA: 0x26562F4 Offset: 0x26562F4 VA: 0x26562F4
	|-Dictionary<long, object>.ContainsKey
	|-Dictionary<long, TMP_GlyphPairAdjustmentRecord>.ContainsKey
	|
	|-RVA: 0x2659C78 Offset: 0x2659C78 VA: 0x2659C78
	|-Dictionary<IntPtr, object>.ContainsKey
	|
	|-RVA: 0x272F8FC Offset: 0x272F8FC VA: 0x272F8FC
	|-Dictionary<ParameterExpression, int>.ContainsKey
	|-Dictionary<object, int>.ContainsKey
	|-Dictionary<string, int>.ContainsKey
	|-Dictionary<XmlQualifiedName, int>.ContainsKey
	|
	|-RVA: 0x265D7B4 Offset: 0x265D7B4 VA: 0x265D7B4
	|-Dictionary<object, ES2Header>.ContainsKey
	|
	|-RVA: 0x2661590 Offset: 0x2661590 VA: 0x2661590
	|-Dictionary<object, ES2Tag>.ContainsKey
	|
	|-RVA: 0x26651D4 Offset: 0x26651D4 VA: 0x26651D4
	|-Dictionary<object, XPathNodeRef>.ContainsKey
	|-Dictionary<string, XPathNodeRef>.ContainsKey
	|
	|-RVA: 0x2668D04 Offset: 0x2668D04 VA: 0x2668D04
	|-Dictionary<object, SQLiteConnection.IndexInfo>.ContainsKey
	|
	|-RVA: 0x271D584 Offset: 0x271D584 VA: 0x271D584
	|-Dictionary<object, bool>.ContainsKey
	|-Dictionary<string, bool>.ContainsKey
	|
	|-RVA: 0x2720FE8 Offset: 0x2720FE8 VA: 0x2720FE8
	|-Dictionary<object, byte>.ContainsKey
	|
	|-RVA: 0x2724A50 Offset: 0x2724A50 VA: 0x2724A50
	|-Dictionary<object, Decimal>.ContainsKey
	|
	|-RVA: 0x272845C Offset: 0x272845C VA: 0x272845C
	|-Dictionary<object, double>.ContainsKey
	|
	|-RVA: 0x272BEA8 Offset: 0x272BEA8 VA: 0x272BEA8
	|-Dictionary<object, short>.ContainsKey
	|-Dictionary<string, short>.ContainsKey
	|
	|-RVA: 0x2733350 Offset: 0x2733350 VA: 0x2733350
	|-Dictionary<object, Int32Enum>.ContainsKey
	|-Dictionary<string, MatchOutcome.ParticipantResult>.ContainsKey
	|-Dictionary<Event, TextEditor.TextEditOp>.ContainsKey
	|
	|-RVA: 0x26A25B4 Offset: 0x26A25B4 VA: 0x26A25B4
	|-Dictionary<object, ResourceLocator>.ContainsKey
	|
	|-RVA: 0x26A5FC0 Offset: 0x26A5FC0 VA: 0x26A5FC0
	|-Dictionary<object, float>.ContainsKey
	|-Dictionary<string, float>.ContainsKey
	|
	|-RVA: 0x26A9A10 Offset: 0x26A9A10 VA: 0x26A9A10
	|-Dictionary<object, uint>.ContainsKey
	|-Dictionary<string, uint>.ContainsKey
	|
	|-RVA: 0x26AD464 Offset: 0x26AD464 VA: 0x26AD464
	|-Dictionary<object, UInt32Enum>.ContainsKey
	|
	|-RVA: 0x26B0ECC Offset: 0x26B0ECC VA: 0x26B0ECC
	|-Dictionary<object, Playable>.ContainsKey
	|-Dictionary<TrackAsset, Playable>.ContainsKey
	|
	|-RVA: 0x26B4900 Offset: 0x26B4900 VA: 0x26B4900
	|-Dictionary<HandleRef, BaseReferenceHolder>.ContainsKey
	|-Dictionary<HandleRef, object>.ContainsKey
	|
	|-RVA: 0x26B82AC Offset: 0x26B82AC VA: 0x26B82AC
	|-Dictionary<float, int>.ContainsKey
	|
	|-RVA: 0x26BBBA4 Offset: 0x26BBBA4 VA: 0x26BBBA4
	|-Dictionary<uint, int>.ContainsKey
	|
	|-RVA: 0x285C454 Offset: 0x285C454 VA: 0x285C454
	|-Dictionary<uint, object>.ContainsKey
	|-Dictionary<uint, TMP_Character>.ContainsKey
	|-Dictionary<uint, Glyph>.ContainsKey
	|
	|-RVA: 0x285FE14 Offset: 0x285FE14 VA: 0x285FE14
	|-Dictionary<ValueTuple<object, int>, object>.ContainsKey
	|
	|-RVA: 0x28637B4 Offset: 0x28637B4 VA: 0x28637B4
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.ContainsKey
	|
	|-RVA: 0x28672F0 Offset: 0x28672F0 VA: 0x28672F0
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.ContainsKey
	|
	|-RVA: 0x286B094 Offset: 0x286B094 VA: 0x286B094
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.ContainsKey
	|
	|-RVA: 0x286ED8C Offset: 0x286ED8C VA: 0x286ED8C
	|-Dictionary<Vector3, Vector3>.ContainsKey
	*/

	// RVA: -1 Offset: -1
	public bool ContainsValue(TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CCBCC Offset: 0x21CCBCC VA: 0x21CCBCC
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.ContainsValue
	|
	|-RVA: 0x21D05D8 Offset: 0x21D05D8 VA: 0x21D05D8
	|-Dictionary<ChartItemIndex, object>.ContainsValue
	|
	|-RVA: 0x28306B0 Offset: 0x28306B0 VA: 0x28306B0
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.ContainsValue
	|
	|-RVA: 0x28341CC Offset: 0x28341CC VA: 0x28341CC
	|-Dictionary<CompStatsInfo, object>.ContainsValue
	|
	|-RVA: 0x2837B88 Offset: 0x2837B88 VA: 0x2837B88
	|-Dictionary<XPathNodeRef, XPathNodeRef>.ContainsValue
	|
	|-RVA: 0x283B660 Offset: 0x283B660 VA: 0x283B660
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.ContainsValue
	|
	|-RVA: 0x283F030 Offset: 0x283F030 VA: 0x283F030
	|-Dictionary<KeyPair<object, object>, object>.ContainsValue
	|
	|-RVA: 0x28429E4 Offset: 0x28429E4 VA: 0x28429E4
	|-Dictionary<byte, CupWeekNumInfo>.ContainsValue
	|
	|-RVA: 0x2846398 Offset: 0x2846398 VA: 0x2846398
	|-Dictionary<byte, bool>.ContainsValue
	|
	|-RVA: 0x26E74CC Offset: 0x26E74CC VA: 0x26E74CC
	|-Dictionary<byte, byte>.ContainsValue
	|
	|-RVA: 0x26EAE74 Offset: 0x26EAE74 VA: 0x26EAE74
	|-Dictionary<byte, int>.ContainsValue
	|
	|-RVA: 0x26EE798 Offset: 0x26EE798 VA: 0x26EE798
	|-Dictionary<byte, object>.ContainsValue
	|
	|-RVA: 0x26F2120 Offset: 0x26F2120 VA: 0x26F2120
	|-Dictionary<byte, float>.ContainsValue
	|
	|-RVA: 0x26F5A6C Offset: 0x26F5A6C VA: 0x26F5A6C
	|-Dictionary<KeyValuePair<object, object>, object>.ContainsValue
	|
	|-RVA: 0x26F9410 Offset: 0x26F9410 VA: 0x26F9410
	|-Dictionary<DateTime, int>.ContainsValue
	|
	|-RVA: 0x26FCE28 Offset: 0x26FCE28 VA: 0x26FCE28
	|-Dictionary<double, object>.ContainsValue
	|
	|-RVA: 0x27007B4 Offset: 0x27007B4 VA: 0x27007B4
	|-Dictionary<Guid, object>.ContainsValue
	|
	|-RVA: 0x2775FE4 Offset: 0x2775FE4 VA: 0x2775FE4
	|-Dictionary<short, byte>.ContainsValue
	|
	|-RVA: 0x27799A8 Offset: 0x27799A8 VA: 0x27799A8
	|-Dictionary<short, DateTime>.ContainsValue
	|
	|-RVA: 0x277D3A8 Offset: 0x277D3A8 VA: 0x277D3A8
	|-Dictionary<short, double>.ContainsValue
	|
	|-RVA: 0x2780D94 Offset: 0x2780D94 VA: 0x2780D94
	|-Dictionary<short, short>.ContainsValue
	|
	|-RVA: 0x2784758 Offset: 0x2784758 VA: 0x2784758
	|-Dictionary<short, object>.ContainsValue
	|-Dictionary<short, string>.ContainsValue
	|
	|-RVA: 0x27880E0 Offset: 0x27880E0 VA: 0x27880E0
	|-Dictionary<short, float>.ContainsValue
	|
	|-RVA: 0x278B9FC Offset: 0x278B9FC VA: 0x278B9FC
	|-Dictionary<int, bool>.ContainsValue
	|
	|-RVA: 0x278F314 Offset: 0x278F314 VA: 0x278F314
	|-Dictionary<int, byte>.ContainsValue
	|
	|-RVA: 0x273B794 Offset: 0x273B794 VA: 0x273B794
	|-Dictionary<int, char>.ContainsValue
	|
	|-RVA: 0x273F0C4 Offset: 0x273F0C4 VA: 0x273F0C4
	|-Dictionary<int, KeyValuePair<object, float>>.ContainsValue
	|
	|-RVA: 0x2742A70 Offset: 0x2742A70 VA: 0x2742A70
	|-Dictionary<int, DateTime>.ContainsValue
	|
	|-RVA: 0x2746470 Offset: 0x2746470 VA: 0x2746470
	|-Dictionary<int, double>.ContainsValue
	|
	|-RVA: 0x2749E50 Offset: 0x2749E50 VA: 0x2749E50
	|-Dictionary<int, short>.ContainsValue
	|
	|-RVA: 0x274D750 Offset: 0x274D750 VA: 0x274D750
	|-Dictionary<int, int>.ContainsValue
	|
	|-RVA: 0x2751048 Offset: 0x2751048 VA: 0x2751048
	|-Dictionary<int, Int32Enum>.ContainsValue
	|
	|-RVA: 0x2754960 Offset: 0x2754960 VA: 0x2754960
	|-Dictionary<int, long>.ContainsValue
	|
	|-RVA: 0x275835C Offset: 0x275835C VA: 0x275835C
	|-Dictionary<int, IntPtr>.ContainsValue
	|
	|-RVA: 0x275BD58 Offset: 0x275BD58 VA: 0x275BD58
	|-Dictionary<int, object>.ContainsValue
	|
	|-RVA: 0x275F6E0 Offset: 0x275F6E0 VA: 0x275F6E0
	|-Dictionary<int, float>.ContainsValue
	|
	|-RVA: 0x2763068 Offset: 0x2763068 VA: 0x2763068
	|-Dictionary<int, Vector3>.ContainsValue
	|
	|-RVA: 0x2766AD0 Offset: 0x2766AD0 VA: 0x2766AD0
	|-Dictionary<Int32Enum, bool>.ContainsValue
	|
	|-RVA: 0x276A408 Offset: 0x276A408 VA: 0x276A408
	|-Dictionary<Int32Enum, double>.ContainsValue
	|
	|-RVA: 0x276DDE4 Offset: 0x276DDE4 VA: 0x276DDE4
	|-Dictionary<Int32Enum, int>.ContainsValue
	|
	|-RVA: 0x27716DC Offset: 0x27716DC VA: 0x27716DC
	|-Dictionary<Int32Enum, Int32Enum>.ContainsValue
	|
	|-RVA: 0x264F084 Offset: 0x264F084 VA: 0x264F084
	|-Dictionary<Int32Enum, object>.ContainsValue
	|
	|-RVA: 0x2652A0C Offset: 0x2652A0C VA: 0x2652A0C
	|-Dictionary<Int32Enum, float>.ContainsValue
	|
	|-RVA: 0x2656328 Offset: 0x2656328 VA: 0x2656328
	|-Dictionary<long, object>.ContainsValue
	|
	|-RVA: 0x2659CAC Offset: 0x2659CAC VA: 0x2659CAC
	|-Dictionary<IntPtr, object>.ContainsValue
	|
	|-RVA: 0x265D7E8 Offset: 0x265D7E8 VA: 0x265D7E8
	|-Dictionary<object, ES2Header>.ContainsValue
	|
	|-RVA: 0x26615C4 Offset: 0x26615C4 VA: 0x26615C4
	|-Dictionary<object, ES2Tag>.ContainsValue
	|
	|-RVA: 0x2665208 Offset: 0x2665208 VA: 0x2665208
	|-Dictionary<object, XPathNodeRef>.ContainsValue
	|
	|-RVA: 0x2668D38 Offset: 0x2668D38 VA: 0x2668D38
	|-Dictionary<object, SQLiteConnection.IndexInfo>.ContainsValue
	|
	|-RVA: 0x271D5B8 Offset: 0x271D5B8 VA: 0x271D5B8
	|-Dictionary<object, bool>.ContainsValue
	|
	|-RVA: 0x272101C Offset: 0x272101C VA: 0x272101C
	|-Dictionary<object, byte>.ContainsValue
	|
	|-RVA: 0x2724A84 Offset: 0x2724A84 VA: 0x2724A84
	|-Dictionary<object, Decimal>.ContainsValue
	|
	|-RVA: 0x2728490 Offset: 0x2728490 VA: 0x2728490
	|-Dictionary<object, double>.ContainsValue
	|
	|-RVA: 0x272BEDC Offset: 0x272BEDC VA: 0x272BEDC
	|-Dictionary<object, short>.ContainsValue
	|
	|-RVA: 0x272F930 Offset: 0x272F930 VA: 0x272F930
	|-Dictionary<object, int>.ContainsValue
	|
	|-RVA: 0x2733384 Offset: 0x2733384 VA: 0x2733384
	|-Dictionary<object, Int32Enum>.ContainsValue
	|
	|-RVA: 0x2736DD4 Offset: 0x2736DD4 VA: 0x2736DD4
	|-Dictionary<object, object>.ContainsValue
	|
	|-RVA: 0x26A25E8 Offset: 0x26A25E8 VA: 0x26A25E8
	|-Dictionary<object, ResourceLocator>.ContainsValue
	|
	|-RVA: 0x26A5FF4 Offset: 0x26A5FF4 VA: 0x26A5FF4
	|-Dictionary<object, float>.ContainsValue
	|
	|-RVA: 0x26A9A44 Offset: 0x26A9A44 VA: 0x26A9A44
	|-Dictionary<object, uint>.ContainsValue
	|
	|-RVA: 0x26AD498 Offset: 0x26AD498 VA: 0x26AD498
	|-Dictionary<object, UInt32Enum>.ContainsValue
	|
	|-RVA: 0x26B0F00 Offset: 0x26B0F00 VA: 0x26B0F00
	|-Dictionary<object, Playable>.ContainsValue
	|
	|-RVA: 0x26B4934 Offset: 0x26B4934 VA: 0x26B4934
	|-Dictionary<HandleRef, object>.ContainsValue
	|
	|-RVA: 0x26B82E0 Offset: 0x26B82E0 VA: 0x26B82E0
	|-Dictionary<float, int>.ContainsValue
	|
	|-RVA: 0x26BBBD8 Offset: 0x26BBBD8 VA: 0x26BBBD8
	|-Dictionary<uint, int>.ContainsValue
	|
	|-RVA: 0x285C488 Offset: 0x285C488 VA: 0x285C488
	|-Dictionary<uint, object>.ContainsValue
	|
	|-RVA: 0x285FE48 Offset: 0x285FE48 VA: 0x285FE48
	|-Dictionary<ValueTuple<object, int>, object>.ContainsValue
	|
	|-RVA: 0x28637E8 Offset: 0x28637E8 VA: 0x28637E8
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.ContainsValue
	|
	|-RVA: 0x2867324 Offset: 0x2867324 VA: 0x2867324
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.ContainsValue
	|
	|-RVA: 0x286B0C8 Offset: 0x286B0C8 VA: 0x286B0C8
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.ContainsValue
	|
	|-RVA: 0x286EDC0 Offset: 0x286EDC0 VA: 0x286EDC0
	|-Dictionary<Vector3, Vector3>.ContainsValue
	*/

	// RVA: -1 Offset: -1
	private void CopyTo(KeyValuePair<TKey, TValue>[] array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CCCA0 Offset: 0x21CCCA0 VA: 0x21CCCA0
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.CopyTo
	|
	|-RVA: 0x21D06F8 Offset: 0x21D06F8 VA: 0x21D06F8
	|-Dictionary<ChartItemIndex, object>.CopyTo
	|
	|-RVA: 0x283078C Offset: 0x283078C VA: 0x283078C
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.CopyTo
	|
	|-RVA: 0x28342EC Offset: 0x28342EC VA: 0x28342EC
	|-Dictionary<CompStatsInfo, object>.CopyTo
	|
	|-RVA: 0x2837C64 Offset: 0x2837C64 VA: 0x2837C64
	|-Dictionary<XPathNodeRef, XPathNodeRef>.CopyTo
	|
	|-RVA: 0x283B780 Offset: 0x283B780 VA: 0x283B780
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.CopyTo
	|
	|-RVA: 0x283F150 Offset: 0x283F150 VA: 0x283F150
	|-Dictionary<KeyPair<object, object>, object>.CopyTo
	|
	|-RVA: 0x2842AC0 Offset: 0x2842AC0 VA: 0x2842AC0
	|-Dictionary<byte, CupWeekNumInfo>.CopyTo
	|
	|-RVA: 0x2846470 Offset: 0x2846470 VA: 0x2846470
	|-Dictionary<byte, bool>.CopyTo
	|
	|-RVA: 0x26E75A0 Offset: 0x26E75A0 VA: 0x26E75A0
	|-Dictionary<byte, byte>.CopyTo
	|
	|-RVA: 0x26EAF48 Offset: 0x26EAF48 VA: 0x26EAF48
	|-Dictionary<byte, int>.CopyTo
	|
	|-RVA: 0x26EE8B8 Offset: 0x26EE8B8 VA: 0x26EE8B8
	|-Dictionary<byte, object>.CopyTo
	|
	|-RVA: 0x26F21F4 Offset: 0x26F21F4 VA: 0x26F21F4
	|-Dictionary<byte, float>.CopyTo
	|
	|-RVA: 0x26F5B8C Offset: 0x26F5B8C VA: 0x26F5B8C
	|-Dictionary<KeyValuePair<object, object>, object>.CopyTo
	|
	|-RVA: 0x26F94E4 Offset: 0x26F94E4 VA: 0x26F94E4
	|-Dictionary<DateTime, int>.CopyTo
	|
	|-RVA: 0x26FCF48 Offset: 0x26FCF48 VA: 0x26FCF48
	|-Dictionary<double, object>.CopyTo
	|
	|-RVA: 0x27008D4 Offset: 0x27008D4 VA: 0x27008D4
	|-Dictionary<Guid, object>.CopyTo
	|
	|-RVA: 0x27760B8 Offset: 0x27760B8 VA: 0x27760B8
	|-Dictionary<short, byte>.CopyTo
	|
	|-RVA: 0x2779A7C Offset: 0x2779A7C VA: 0x2779A7C
	|-Dictionary<short, DateTime>.CopyTo
	|
	|-RVA: 0x277D47C Offset: 0x277D47C VA: 0x277D47C
	|-Dictionary<short, double>.CopyTo
	|
	|-RVA: 0x2780E68 Offset: 0x2780E68 VA: 0x2780E68
	|-Dictionary<short, short>.CopyTo
	|
	|-RVA: 0x2784878 Offset: 0x2784878 VA: 0x2784878
	|-Dictionary<short, object>.CopyTo
	|
	|-RVA: 0x27881B4 Offset: 0x27881B4 VA: 0x27881B4
	|-Dictionary<short, float>.CopyTo
	|
	|-RVA: 0x278BAD4 Offset: 0x278BAD4 VA: 0x278BAD4
	|-Dictionary<int, bool>.CopyTo
	|
	|-RVA: 0x278F3E8 Offset: 0x278F3E8 VA: 0x278F3E8
	|-Dictionary<int, byte>.CopyTo
	|
	|-RVA: 0x273B868 Offset: 0x273B868 VA: 0x273B868
	|-Dictionary<int, char>.CopyTo
	|
	|-RVA: 0x273F1A0 Offset: 0x273F1A0 VA: 0x273F1A0
	|-Dictionary<int, KeyValuePair<object, float>>.CopyTo
	|
	|-RVA: 0x2742B44 Offset: 0x2742B44 VA: 0x2742B44
	|-Dictionary<int, DateTime>.CopyTo
	|
	|-RVA: 0x2746544 Offset: 0x2746544 VA: 0x2746544
	|-Dictionary<int, double>.CopyTo
	|
	|-RVA: 0x2749F24 Offset: 0x2749F24 VA: 0x2749F24
	|-Dictionary<int, short>.CopyTo
	|
	|-RVA: 0x274D824 Offset: 0x274D824 VA: 0x274D824
	|-Dictionary<int, int>.CopyTo
	|
	|-RVA: 0x275111C Offset: 0x275111C VA: 0x275111C
	|-Dictionary<int, Int32Enum>.CopyTo
	|
	|-RVA: 0x2754A34 Offset: 0x2754A34 VA: 0x2754A34
	|-Dictionary<int, long>.CopyTo
	|
	|-RVA: 0x2758430 Offset: 0x2758430 VA: 0x2758430
	|-Dictionary<int, IntPtr>.CopyTo
	|
	|-RVA: 0x275BE78 Offset: 0x275BE78 VA: 0x275BE78
	|-Dictionary<int, object>.CopyTo
	|
	|-RVA: 0x275F7B4 Offset: 0x275F7B4 VA: 0x275F7B4
	|-Dictionary<int, float>.CopyTo
	|
	|-RVA: 0x2763158 Offset: 0x2763158 VA: 0x2763158
	|-Dictionary<int, Vector3>.CopyTo
	|
	|-RVA: 0x2766BA8 Offset: 0x2766BA8 VA: 0x2766BA8
	|-Dictionary<Int32Enum, bool>.CopyTo
	|
	|-RVA: 0x276A4DC Offset: 0x276A4DC VA: 0x276A4DC
	|-Dictionary<Int32Enum, double>.CopyTo
	|
	|-RVA: 0x276DEB8 Offset: 0x276DEB8 VA: 0x276DEB8
	|-Dictionary<Int32Enum, int>.CopyTo
	|
	|-RVA: 0x27717B0 Offset: 0x27717B0 VA: 0x27717B0
	|-Dictionary<Int32Enum, Int32Enum>.CopyTo
	|
	|-RVA: 0x264F1A4 Offset: 0x264F1A4 VA: 0x264F1A4
	|-Dictionary<Int32Enum, object>.CopyTo
	|
	|-RVA: 0x2652AE0 Offset: 0x2652AE0 VA: 0x2652AE0
	|-Dictionary<Int32Enum, float>.CopyTo
	|
	|-RVA: 0x2656448 Offset: 0x2656448 VA: 0x2656448
	|-Dictionary<long, object>.CopyTo
	|
	|-RVA: 0x2659DCC Offset: 0x2659DCC VA: 0x2659DCC
	|-Dictionary<IntPtr, object>.CopyTo
	|
	|-RVA: 0x265D904 Offset: 0x265D904 VA: 0x265D904
	|-Dictionary<object, ES2Header>.CopyTo
	|
	|-RVA: 0x26616E0 Offset: 0x26616E0 VA: 0x26616E0
	|-Dictionary<object, ES2Tag>.CopyTo
	|
	|-RVA: 0x26652E4 Offset: 0x26652E4 VA: 0x26652E4
	|-Dictionary<object, XPathNodeRef>.CopyTo
	|
	|-RVA: 0x2668E34 Offset: 0x2668E34 VA: 0x2668E34
	|-Dictionary<object, SQLiteConnection.IndexInfo>.CopyTo
	|
	|-RVA: 0x271D690 Offset: 0x271D690 VA: 0x271D690
	|-Dictionary<object, bool>.CopyTo
	|
	|-RVA: 0x27210F0 Offset: 0x27210F0 VA: 0x27210F0
	|-Dictionary<object, byte>.CopyTo
	|
	|-RVA: 0x2724B60 Offset: 0x2724B60 VA: 0x2724B60
	|-Dictionary<object, Decimal>.CopyTo
	|
	|-RVA: 0x2728564 Offset: 0x2728564 VA: 0x2728564
	|-Dictionary<object, double>.CopyTo
	|
	|-RVA: 0x272BFB0 Offset: 0x272BFB0 VA: 0x272BFB0
	|-Dictionary<object, short>.CopyTo
	|
	|-RVA: 0x272FA04 Offset: 0x272FA04 VA: 0x272FA04
	|-Dictionary<object, int>.CopyTo
	|
	|-RVA: 0x2733458 Offset: 0x2733458 VA: 0x2733458
	|-Dictionary<object, Int32Enum>.CopyTo
	|
	|-RVA: 0x2736EF4 Offset: 0x2736EF4 VA: 0x2736EF4
	|-Dictionary<object, object>.CopyTo
	|
	|-RVA: 0x26A26C4 Offset: 0x26A26C4 VA: 0x26A26C4
	|-Dictionary<object, ResourceLocator>.CopyTo
	|
	|-RVA: 0x26A60C8 Offset: 0x26A60C8 VA: 0x26A60C8
	|-Dictionary<object, float>.CopyTo
	|
	|-RVA: 0x26A9B18 Offset: 0x26A9B18 VA: 0x26A9B18
	|-Dictionary<object, uint>.CopyTo
	|
	|-RVA: 0x26AD56C Offset: 0x26AD56C VA: 0x26AD56C
	|-Dictionary<object, UInt32Enum>.CopyTo
	|
	|-RVA: 0x26B0FDC Offset: 0x26B0FDC VA: 0x26B0FDC
	|-Dictionary<object, Playable>.CopyTo
	|
	|-RVA: 0x26B4A54 Offset: 0x26B4A54 VA: 0x26B4A54
	|-Dictionary<HandleRef, object>.CopyTo
	|
	|-RVA: 0x26B83B4 Offset: 0x26B83B4 VA: 0x26B83B4
	|-Dictionary<float, int>.CopyTo
	|
	|-RVA: 0x26BBCAC Offset: 0x26BBCAC VA: 0x26BBCAC
	|-Dictionary<uint, int>.CopyTo
	|
	|-RVA: 0x285C5A8 Offset: 0x285C5A8 VA: 0x285C5A8
	|-Dictionary<uint, object>.CopyTo
	|
	|-RVA: 0x285FF68 Offset: 0x285FF68 VA: 0x285FF68
	|-Dictionary<ValueTuple<object, int>, object>.CopyTo
	|
	|-RVA: 0x2863908 Offset: 0x2863908 VA: 0x2863908
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.CopyTo
	|
	|-RVA: 0x2867440 Offset: 0x2867440 VA: 0x2867440
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.CopyTo
	|
	|-RVA: 0x286B1E4 Offset: 0x286B1E4 VA: 0x286B1E4
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.CopyTo
	|
	|-RVA: 0x286EEB0 Offset: 0x286EEB0 VA: 0x286EEB0
	|-Dictionary<Vector3, Vector3>.CopyTo
	*/

	// RVA: -1 Offset: -1
	public Dictionary.Enumerator<TKey, TValue> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CCED0 Offset: 0x21CCED0 VA: 0x21CCED0
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.GetEnumerator
	|
	|-RVA: 0x27370FC Offset: 0x27370FC VA: 0x27370FC
	|-Dictionary<ICinemachineCamera, object>.GetEnumerator
	|-Dictionary<ObiDistanceField, ObiDistanceFieldHandle>.GetEnumerator
	|-Dictionary<string, DailyLoginRewardsContents>.GetEnumerator
	|-Dictionary<string, ES2AutoSave>.GetEnumerator
	|-Dictionary<string, ES2CachedFile>.GetEnumerator
	|-Dictionary<string, Fixture>.GetEnumerator
	|-Dictionary<string, SeasonHistory>.GetEnumerator
	|-Dictionary<string, JSONNode>.GetEnumerator
	|-Dictionary<string, Dictionary<string, object>>.GetEnumerator
	|-Dictionary<string, Index>.GetEnumerator
	|-Dictionary<string, HttpHeaders.HeaderBucket>.GetEnumerator
	|-Dictionary<string, object>.GetEnumerator
	|-Dictionary<string, JSONNode>.GetEnumerator
	|-Dictionary<string, Sprite>.GetEnumerator
	|-Dictionary<string, Transform>.GetEnumerator
	|-Dictionary<string, cTeam>.GetEnumerator
	|-Dictionary<Type, ES2Type>.GetEnumerator
	|-Dictionary<Type, VolumeComponent>.GetEnumerator
	|-Dictionary<XmlQualifiedName, SchemaAttDef>.GetEnumerator
	|-Dictionary<XmlQualifiedName, SchemaElementDecl>.GetEnumerator
	|-Dictionary<EdgeCollider2D, ObiEdgeMeshHandle>.GetEnumerator
	|-Dictionary<Mesh, ObiTriangleMeshHandle>.GetEnumerator
	|-Dictionary<TerrainData, ObiHeightFieldHandle>.GetEnumerator
	|-Dictionary<Transform, UpdateTracker.UpdateStatus>.GetEnumerator
	|-Dictionary<Transform, ES2AutoSave>.GetEnumerator
	|-Dictionary<object, object>.GetEnumerator
	|-Dictionary<string, string>.GetEnumerator
	|
	|-RVA: 0x264F3B0 Offset: 0x264F3B0 VA: 0x264F3B0
	|-Dictionary<GroupedGKAttributes, byte[]>.GetEnumerator
	|-Dictionary<GroupedOutfieldAttributes, byte[]>.GetEnumerator
	|-Dictionary<SystemLanguage, string>.GetEnumerator
	|-Dictionary<Int32Enum, object>.GetEnumerator
	|
	|-RVA: 0x2733664 Offset: 0x2733664 VA: 0x2733664
	|-Dictionary<JsonProperty, JsonSerializerInternalReader.PropertyPresence>.GetEnumerator
	|-Dictionary<object, Int32Enum>.GetEnumerator
	|
	|-RVA: 0x26E77A4 Offset: 0x26E77A4 VA: 0x26E77A4
	|-Dictionary<byte, byte>.GetEnumerator
	|
	|-RVA: 0x26F5DBC Offset: 0x26F5DBC VA: 0x26F5DBC
	|-Dictionary<KeyValuePair<Type, XmlRootAttribute>, XmlSerializer>.GetEnumerator
	|-Dictionary<KeyValuePair<object, object>, object>.GetEnumerator
	|
	|-RVA: 0x2784A84 Offset: 0x2784A84 VA: 0x2784A84
	|-Dictionary<short, CareerEntry>.GetEnumerator
	|-Dictionary<short, Club>.GetEnumerator
	|-Dictionary<short, StadiumStaticData.StadiumBuilding>.GetEnumerator
	|-Dictionary<short, List<short>>.GetEnumerator
	|-Dictionary<short, TrophyList>.GetEnumerator
	|-Dictionary<short, object>.GetEnumerator
	|
	|-RVA: 0x278106C Offset: 0x278106C VA: 0x278106C
	|-Dictionary<short, short>.GetEnumerator
	|
	|-RVA: 0x275C084 Offset: 0x275C084 VA: 0x275C084
	|-Dictionary<int, ContinentalComp>.GetEnumerator
	|-Dictionary<int, CountryData>.GetEnumerator
	|-Dictionary<int, CupData>.GetEnumerator
	|-Dictionary<int, CustomFormation>.GetEnumerator
	|-Dictionary<int, FacilityTree>.GetEnumerator
	|-Dictionary<int, FreeAgent>.GetEnumerator
	|-Dictionary<int, InjuredPlayer>.GetEnumerator
	|-Dictionary<int, LeagueData>.GetEnumerator
	|-Dictionary<int, PlayerData>.GetEnumerator
	|-Dictionary<int, PlayerForBestTeamList>.GetEnumerator
	|-Dictionary<int, PlayerTrainingAttributeReportList>.GetEnumerator
	|-Dictionary<int, SaveMetadata>.GetEnumerator
	|-Dictionary<int, Scout>.GetEnumerator
	|-Dictionary<int, StatContainer>.GetEnumerator
	|-Dictionary<int, List<FixtureSet>>.GetEnumerator
	|-Dictionary<int, List<InjuredPlayer>>.GetEnumerator
	|-Dictionary<int, List<Volume>>.GetEnumerator
	|-Dictionary<int, Stack<RTHandle>>.GetEnumerator
	|-Dictionary<int, int[]>.GetEnumerator
	|-Dictionary<int, PointerEventData>.GetEnumerator
	|-Dictionary<int, TerrainUtility.TerrainMap>.GetEnumerator
	|-Dictionary<int, GameObject>.GetEnumerator
	|-Dictionary<int, RTHandle[]>.GetEnumerator
	|-Dictionary<int, Transform>.GetEnumerator
	|-Dictionary<int, Dropdown>.GetEnumerator
	|-Dictionary<int, UserManagerLevel>.GetEnumerator
	|-Dictionary<int, cCollisionPair>.GetEnumerator
	|-Dictionary<int, cInjuries.cInjuredPart>.GetEnumerator
	|-Dictionary<int, cPlayer>.GetEnumerator
	|-Dictionary<int, v3d>.GetEnumerator
	|-Dictionary<int, object>.GetEnumerator
	|
	|-RVA: 0x274DA2C Offset: 0x274DA2C VA: 0x274DA2C
	|-Dictionary<int, int>.GetEnumerator
	|
	|-RVA: 0x2751324 Offset: 0x2751324 VA: 0x2751324
	|-Dictionary<int, ePlayerSquadStatus>.GetEnumerator
	|-Dictionary<int, Int32Enum>.GetEnumerator
	|
	|-RVA: 0x26B85C0 Offset: 0x26B85C0 VA: 0x26B85C0
	|-Dictionary<float, int>.GetEnumerator
	|
	|-RVA: 0x266193C Offset: 0x266193C VA: 0x266193C
	|-Dictionary<string, ES2Tag>.GetEnumerator
	|-Dictionary<object, ES2Tag>.GetEnumerator
	|
	|-RVA: 0x2863B10 Offset: 0x2863B10 VA: 0x2863B10
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, Terrain>.GetEnumerator
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.GetEnumerator
	|
	|-RVA: 0x286767C Offset: 0x286767C VA: 0x286767C
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.GetEnumerator
	|
	|-RVA: 0x2652CEC Offset: 0x2652CEC VA: 0x2652CEC
	|-Dictionary<cSoccerEngine.backgroundFlourishTypes, float>.GetEnumerator
	|-Dictionary<cSoccerEngine.celebTypes, float>.GetEnumerator
	|-Dictionary<cSoccerEngine.flourishTypes, float>.GetEnumerator
	|-Dictionary<Int32Enum, float>.GetEnumerator
	|
	|-RVA: 0x21D0900 Offset: 0x21D0900 VA: 0x21D0900
	|-Dictionary<ChartItemIndex, object>.GetEnumerator
	|
	|-RVA: 0x28309CC Offset: 0x28309CC VA: 0x28309CC
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.GetEnumerator
	|
	|-RVA: 0x28344F4 Offset: 0x28344F4 VA: 0x28344F4
	|-Dictionary<CompStatsInfo, object>.GetEnumerator
	|
	|-RVA: 0x2837E80 Offset: 0x2837E80 VA: 0x2837E80
	|-Dictionary<XPathNodeRef, XPathNodeRef>.GetEnumerator
	|
	|-RVA: 0x283B9B0 Offset: 0x283B9B0 VA: 0x283B9B0
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.GetEnumerator
	|
	|-RVA: 0x283F380 Offset: 0x283F380 VA: 0x283F380
	|-Dictionary<KeyPair<object, object>, object>.GetEnumerator
	|
	|-RVA: 0x2842CF0 Offset: 0x2842CF0 VA: 0x2842CF0
	|-Dictionary<byte, CupWeekNumInfo>.GetEnumerator
	|
	|-RVA: 0x2846674 Offset: 0x2846674 VA: 0x2846674
	|-Dictionary<byte, bool>.GetEnumerator
	|
	|-RVA: 0x26EB154 Offset: 0x26EB154 VA: 0x26EB154
	|-Dictionary<byte, int>.GetEnumerator
	|
	|-RVA: 0x26EEAC4 Offset: 0x26EEAC4 VA: 0x26EEAC4
	|-Dictionary<byte, object>.GetEnumerator
	|
	|-RVA: 0x26F2400 Offset: 0x26F2400 VA: 0x26F2400
	|-Dictionary<byte, float>.GetEnumerator
	|
	|-RVA: 0x26F96F0 Offset: 0x26F96F0 VA: 0x26F96F0
	|-Dictionary<DateTime, int>.GetEnumerator
	|
	|-RVA: 0x26FD154 Offset: 0x26FD154 VA: 0x26FD154
	|-Dictionary<double, object>.GetEnumerator
	|
	|-RVA: 0x2700B04 Offset: 0x2700B04 VA: 0x2700B04
	|-Dictionary<Guid, object>.GetEnumerator
	|
	|-RVA: 0x27762BC Offset: 0x27762BC VA: 0x27762BC
	|-Dictionary<short, byte>.GetEnumerator
	|
	|-RVA: 0x2779C88 Offset: 0x2779C88 VA: 0x2779C88
	|-Dictionary<short, DateTime>.GetEnumerator
	|
	|-RVA: 0x277D688 Offset: 0x277D688 VA: 0x277D688
	|-Dictionary<short, double>.GetEnumerator
	|
	|-RVA: 0x27883C0 Offset: 0x27883C0 VA: 0x27883C0
	|-Dictionary<short, float>.GetEnumerator
	|
	|-RVA: 0x278BCE0 Offset: 0x278BCE0 VA: 0x278BCE0
	|-Dictionary<int, bool>.GetEnumerator
	|
	|-RVA: 0x278F5F4 Offset: 0x278F5F4 VA: 0x278F5F4
	|-Dictionary<int, byte>.GetEnumerator
	|
	|-RVA: 0x273BA74 Offset: 0x273BA74 VA: 0x273BA74
	|-Dictionary<int, char>.GetEnumerator
	|
	|-RVA: 0x273F3D0 Offset: 0x273F3D0 VA: 0x273F3D0
	|-Dictionary<int, KeyValuePair<object, float>>.GetEnumerator
	|
	|-RVA: 0x2742D50 Offset: 0x2742D50 VA: 0x2742D50
	|-Dictionary<int, DateTime>.GetEnumerator
	|
	|-RVA: 0x2746750 Offset: 0x2746750 VA: 0x2746750
	|-Dictionary<int, double>.GetEnumerator
	|
	|-RVA: 0x274A130 Offset: 0x274A130 VA: 0x274A130
	|-Dictionary<int, short>.GetEnumerator
	|
	|-RVA: 0x2754C40 Offset: 0x2754C40 VA: 0x2754C40
	|-Dictionary<int, long>.GetEnumerator
	|
	|-RVA: 0x275863C Offset: 0x275863C VA: 0x275863C
	|-Dictionary<int, IntPtr>.GetEnumerator
	|
	|-RVA: 0x275F9C0 Offset: 0x275F9C0 VA: 0x275F9C0
	|-Dictionary<int, float>.GetEnumerator
	|
	|-RVA: 0x2763368 Offset: 0x2763368 VA: 0x2763368
	|-Dictionary<int, Vector3>.GetEnumerator
	|
	|-RVA: 0x2766DB4 Offset: 0x2766DB4 VA: 0x2766DB4
	|-Dictionary<Int32Enum, bool>.GetEnumerator
	|
	|-RVA: 0x276A6E8 Offset: 0x276A6E8 VA: 0x276A6E8
	|-Dictionary<Int32Enum, double>.GetEnumerator
	|
	|-RVA: 0x276E0C0 Offset: 0x276E0C0 VA: 0x276E0C0
	|-Dictionary<Int32Enum, int>.GetEnumerator
	|
	|-RVA: 0x27719B8 Offset: 0x27719B8 VA: 0x27719B8
	|-Dictionary<Int32Enum, Int32Enum>.GetEnumerator
	|
	|-RVA: 0x2656650 Offset: 0x2656650 VA: 0x2656650
	|-Dictionary<long, object>.GetEnumerator
	|
	|-RVA: 0x2659FD4 Offset: 0x2659FD4 VA: 0x2659FD4
	|-Dictionary<IntPtr, object>.GetEnumerator
	|
	|-RVA: 0x265DB40 Offset: 0x265DB40 VA: 0x265DB40
	|-Dictionary<object, ES2Header>.GetEnumerator
	|
	|-RVA: 0x2665514 Offset: 0x2665514 VA: 0x2665514
	|-Dictionary<object, XPathNodeRef>.GetEnumerator
	|
	|-RVA: 0x2669080 Offset: 0x2669080 VA: 0x2669080
	|-Dictionary<object, SQLiteConnection.IndexInfo>.GetEnumerator
	|
	|-RVA: 0x271D89C Offset: 0x271D89C VA: 0x271D89C
	|-Dictionary<object, bool>.GetEnumerator
	|
	|-RVA: 0x27212FC Offset: 0x27212FC VA: 0x27212FC
	|-Dictionary<object, byte>.GetEnumerator
	|
	|-RVA: 0x2724D90 Offset: 0x2724D90 VA: 0x2724D90
	|-Dictionary<object, Decimal>.GetEnumerator
	|
	|-RVA: 0x2728770 Offset: 0x2728770 VA: 0x2728770
	|-Dictionary<object, double>.GetEnumerator
	|
	|-RVA: 0x272C1BC Offset: 0x272C1BC VA: 0x272C1BC
	|-Dictionary<object, short>.GetEnumerator
	|
	|-RVA: 0x272FC10 Offset: 0x272FC10 VA: 0x272FC10
	|-Dictionary<object, int>.GetEnumerator
	|
	|-RVA: 0x26A28F4 Offset: 0x26A28F4 VA: 0x26A28F4
	|-Dictionary<object, ResourceLocator>.GetEnumerator
	|
	|-RVA: 0x26A62D4 Offset: 0x26A62D4 VA: 0x26A62D4
	|-Dictionary<object, float>.GetEnumerator
	|
	|-RVA: 0x26A9D24 Offset: 0x26A9D24 VA: 0x26A9D24
	|-Dictionary<object, uint>.GetEnumerator
	|
	|-RVA: 0x26AD778 Offset: 0x26AD778 VA: 0x26AD778
	|-Dictionary<object, UInt32Enum>.GetEnumerator
	|
	|-RVA: 0x26B120C Offset: 0x26B120C VA: 0x26B120C
	|-Dictionary<object, Playable>.GetEnumerator
	|
	|-RVA: 0x26B4C84 Offset: 0x26B4C84 VA: 0x26B4C84
	|-Dictionary<HandleRef, object>.GetEnumerator
	|
	|-RVA: 0x26BBEB4 Offset: 0x26BBEB4 VA: 0x26BBEB4
	|-Dictionary<uint, int>.GetEnumerator
	|
	|-RVA: 0x285C7B4 Offset: 0x285C7B4 VA: 0x285C7B4
	|-Dictionary<uint, object>.GetEnumerator
	|
	|-RVA: 0x2860198 Offset: 0x2860198 VA: 0x2860198
	|-Dictionary<ValueTuple<object, int>, object>.GetEnumerator
	|
	|-RVA: 0x286B424 Offset: 0x286B424 VA: 0x286B424
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.GetEnumerator
	|
	|-RVA: 0x286F0E4 Offset: 0x286F0E4 VA: 0x286F0E4
	|-Dictionary<Vector3, Vector3>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 19
	private IEnumerator<KeyValuePair<TKey, TValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CCF30 Offset: 0x21CCF30 VA: 0x21CCF30
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x21D0964 Offset: 0x21D0964 VA: 0x21D0964
	|-Dictionary<ChartItemIndex, object>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x2830A2C Offset: 0x2830A2C VA: 0x2830A2C
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x2834558 Offset: 0x2834558 VA: 0x2834558
	|-Dictionary<CompStatsInfo, object>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x2837EF0 Offset: 0x2837EF0 VA: 0x2837EF0
	|-Dictionary<XPathNodeRef, XPathNodeRef>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x283BA10 Offset: 0x283BA10 VA: 0x283BA10
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x283F3E0 Offset: 0x283F3E0 VA: 0x283F3E0
	|-Dictionary<KeyPair<object, object>, object>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x2842D50 Offset: 0x2842D50 VA: 0x2842D50
	|-Dictionary<byte, CupWeekNumInfo>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x28466CC Offset: 0x28466CC VA: 0x28466CC
	|-Dictionary<byte, bool>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x26E77FC Offset: 0x26E77FC VA: 0x26E77FC
	|-Dictionary<byte, byte>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x26EB1A8 Offset: 0x26EB1A8 VA: 0x26EB1A8
	|-Dictionary<byte, int>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x26EEB28 Offset: 0x26EEB28 VA: 0x26EEB28
	|-Dictionary<byte, object>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x26F2454 Offset: 0x26F2454 VA: 0x26F2454
	|-Dictionary<byte, float>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x26F5E1C Offset: 0x26F5E1C VA: 0x26F5E1C
	|-Dictionary<KeyValuePair<object, object>, object>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x26F9754 Offset: 0x26F9754 VA: 0x26F9754
	|-Dictionary<DateTime, int>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x26FD1B8 Offset: 0x26FD1B8 VA: 0x26FD1B8
	|-Dictionary<double, object>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x2700B64 Offset: 0x2700B64 VA: 0x2700B64
	|-Dictionary<Guid, object>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x2776314 Offset: 0x2776314 VA: 0x2776314
	|-Dictionary<short, byte>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x2779CEC Offset: 0x2779CEC VA: 0x2779CEC
	|-Dictionary<short, DateTime>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x277D6EC Offset: 0x277D6EC VA: 0x277D6EC
	|-Dictionary<short, double>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x27810C4 Offset: 0x27810C4 VA: 0x27810C4
	|-Dictionary<short, short>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x2784AE8 Offset: 0x2784AE8 VA: 0x2784AE8
	|-Dictionary<short, object>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x2788414 Offset: 0x2788414 VA: 0x2788414
	|-Dictionary<short, float>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x278BD34 Offset: 0x278BD34 VA: 0x278BD34
	|-Dictionary<int, bool>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x278F648 Offset: 0x278F648 VA: 0x278F648
	|-Dictionary<int, byte>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x273BAC8 Offset: 0x273BAC8 VA: 0x273BAC8
	|-Dictionary<int, char>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x273F430 Offset: 0x273F430 VA: 0x273F430
	|-Dictionary<int, KeyValuePair<object, float>>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x2742DB4 Offset: 0x2742DB4 VA: 0x2742DB4
	|-Dictionary<int, DateTime>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x27467B4 Offset: 0x27467B4 VA: 0x27467B4
	|-Dictionary<int, double>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x274A184 Offset: 0x274A184 VA: 0x274A184
	|-Dictionary<int, short>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x274DA80 Offset: 0x274DA80 VA: 0x274DA80
	|-Dictionary<int, int>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x2751378 Offset: 0x2751378 VA: 0x2751378
	|-Dictionary<int, Int32Enum>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x2754CA4 Offset: 0x2754CA4 VA: 0x2754CA4
	|-Dictionary<int, long>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x27586A0 Offset: 0x27586A0 VA: 0x27586A0
	|-Dictionary<int, IntPtr>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x275C0E8 Offset: 0x275C0E8 VA: 0x275C0E8
	|-Dictionary<int, object>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|-Dictionary<int, TerrainUtility.TerrainMap>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x275FA14 Offset: 0x275FA14 VA: 0x275FA14
	|-Dictionary<int, float>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x27633CC Offset: 0x27633CC VA: 0x27633CC
	|-Dictionary<int, Vector3>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x2766E08 Offset: 0x2766E08 VA: 0x2766E08
	|-Dictionary<Int32Enum, bool>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x276A74C Offset: 0x276A74C VA: 0x276A74C
	|-Dictionary<Int32Enum, double>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x276E114 Offset: 0x276E114 VA: 0x276E114
	|-Dictionary<Int32Enum, int>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x2771A0C Offset: 0x2771A0C VA: 0x2771A0C
	|-Dictionary<Int32Enum, Int32Enum>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x264F414 Offset: 0x264F414 VA: 0x264F414
	|-Dictionary<Int32Enum, object>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x2652D40 Offset: 0x2652D40 VA: 0x2652D40
	|-Dictionary<Int32Enum, float>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x26566B4 Offset: 0x26566B4 VA: 0x26566B4
	|-Dictionary<long, object>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x265A038 Offset: 0x265A038 VA: 0x265A038
	|-Dictionary<IntPtr, object>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x265DBB0 Offset: 0x265DBB0 VA: 0x265DBB0
	|-Dictionary<object, ES2Header>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x26619AC Offset: 0x26619AC VA: 0x26619AC
	|-Dictionary<object, ES2Tag>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x2665574 Offset: 0x2665574 VA: 0x2665574
	|-Dictionary<object, XPathNodeRef>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x26690E0 Offset: 0x26690E0 VA: 0x26690E0
	|-Dictionary<object, SQLiteConnection.IndexInfo>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x271D900 Offset: 0x271D900 VA: 0x271D900
	|-Dictionary<object, bool>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x2721360 Offset: 0x2721360 VA: 0x2721360
	|-Dictionary<object, byte>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x2724DF0 Offset: 0x2724DF0 VA: 0x2724DF0
	|-Dictionary<object, Decimal>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x27287D4 Offset: 0x27287D4 VA: 0x27287D4
	|-Dictionary<object, double>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x272C220 Offset: 0x272C220 VA: 0x272C220
	|-Dictionary<object, short>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x272FC74 Offset: 0x272FC74 VA: 0x272FC74
	|-Dictionary<object, int>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x27336C8 Offset: 0x27336C8 VA: 0x27336C8
	|-Dictionary<object, Int32Enum>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x2737160 Offset: 0x2737160 VA: 0x2737160
	|-Dictionary<object, object>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x26A2954 Offset: 0x26A2954 VA: 0x26A2954
	|-Dictionary<object, ResourceLocator>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x26A6338 Offset: 0x26A6338 VA: 0x26A6338
	|-Dictionary<object, float>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x26A9D88 Offset: 0x26A9D88 VA: 0x26A9D88
	|-Dictionary<object, uint>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x26AD7DC Offset: 0x26AD7DC VA: 0x26AD7DC
	|-Dictionary<object, UInt32Enum>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x26B126C Offset: 0x26B126C VA: 0x26B126C
	|-Dictionary<object, Playable>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x26B4CE4 Offset: 0x26B4CE4 VA: 0x26B4CE4
	|-Dictionary<HandleRef, object>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x26B8614 Offset: 0x26B8614 VA: 0x26B8614
	|-Dictionary<float, int>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x26BBF08 Offset: 0x26BBF08 VA: 0x26BBF08
	|-Dictionary<uint, int>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x285C818 Offset: 0x285C818 VA: 0x285C818
	|-Dictionary<uint, object>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x28601F8 Offset: 0x28601F8 VA: 0x28601F8
	|-Dictionary<ValueTuple<object, int>, object>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x2863B74 Offset: 0x2863B74 VA: 0x2863B74
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x28676EC Offset: 0x28676EC VA: 0x28676EC
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x286B494 Offset: 0x286B494 VA: 0x286B494
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x286F144 Offset: 0x286F144 VA: 0x286F144
	|-Dictionary<Vector3, Vector3>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 42
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CCFB4 Offset: 0x21CCFB4 VA: 0x21CCFB4
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.GetObjectData
	|
	|-RVA: 0x21D09EC Offset: 0x21D09EC VA: 0x21D09EC
	|-Dictionary<ChartItemIndex, object>.GetObjectData
	|
	|-RVA: 0x2830AB0 Offset: 0x2830AB0 VA: 0x2830AB0
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.GetObjectData
	|
	|-RVA: 0x28345E0 Offset: 0x28345E0 VA: 0x28345E0
	|-Dictionary<CompStatsInfo, object>.GetObjectData
	|
	|-RVA: 0x2837F84 Offset: 0x2837F84 VA: 0x2837F84
	|-Dictionary<XPathNodeRef, XPathNodeRef>.GetObjectData
	|
	|-RVA: 0x283BA94 Offset: 0x283BA94 VA: 0x283BA94
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.GetObjectData
	|
	|-RVA: 0x283F464 Offset: 0x283F464 VA: 0x283F464
	|-Dictionary<KeyPair<object, object>, object>.GetObjectData
	|
	|-RVA: 0x2842DD4 Offset: 0x2842DD4 VA: 0x2842DD4
	|-Dictionary<byte, CupWeekNumInfo>.GetObjectData
	|
	|-RVA: 0x2846748 Offset: 0x2846748 VA: 0x2846748
	|-Dictionary<byte, bool>.GetObjectData
	|
	|-RVA: 0x26E7878 Offset: 0x26E7878 VA: 0x26E7878
	|-Dictionary<byte, byte>.GetObjectData
	|
	|-RVA: 0x26EB220 Offset: 0x26EB220 VA: 0x26EB220
	|-Dictionary<byte, int>.GetObjectData
	|
	|-RVA: 0x26EEBB0 Offset: 0x26EEBB0 VA: 0x26EEBB0
	|-Dictionary<byte, object>.GetObjectData
	|
	|-RVA: 0x26F24CC Offset: 0x26F24CC VA: 0x26F24CC
	|-Dictionary<byte, float>.GetObjectData
	|
	|-RVA: 0x26F5EA0 Offset: 0x26F5EA0 VA: 0x26F5EA0
	|-Dictionary<KeyValuePair<object, object>, object>.GetObjectData
	|
	|-RVA: 0x26F97DC Offset: 0x26F97DC VA: 0x26F97DC
	|-Dictionary<DateTime, int>.GetObjectData
	|
	|-RVA: 0x26FD240 Offset: 0x26FD240 VA: 0x26FD240
	|-Dictionary<double, object>.GetObjectData
	|
	|-RVA: 0x2700BE8 Offset: 0x2700BE8 VA: 0x2700BE8
	|-Dictionary<Guid, object>.GetObjectData
	|
	|-RVA: 0x2776390 Offset: 0x2776390 VA: 0x2776390
	|-Dictionary<short, byte>.GetObjectData
	|
	|-RVA: 0x2779D74 Offset: 0x2779D74 VA: 0x2779D74
	|-Dictionary<short, DateTime>.GetObjectData
	|
	|-RVA: 0x277D774 Offset: 0x277D774 VA: 0x277D774
	|-Dictionary<short, double>.GetObjectData
	|
	|-RVA: 0x2781140 Offset: 0x2781140 VA: 0x2781140
	|-Dictionary<short, short>.GetObjectData
	|
	|-RVA: 0x2784B70 Offset: 0x2784B70 VA: 0x2784B70
	|-Dictionary<short, object>.GetObjectData
	|
	|-RVA: 0x278848C Offset: 0x278848C VA: 0x278848C
	|-Dictionary<short, float>.GetObjectData
	|
	|-RVA: 0x278BDAC Offset: 0x278BDAC VA: 0x278BDAC
	|-Dictionary<int, bool>.GetObjectData
	|
	|-RVA: 0x278F6C0 Offset: 0x278F6C0 VA: 0x278F6C0
	|-Dictionary<int, byte>.GetObjectData
	|
	|-RVA: 0x273BB40 Offset: 0x273BB40 VA: 0x273BB40
	|-Dictionary<int, char>.GetObjectData
	|
	|-RVA: 0x273F4B4 Offset: 0x273F4B4 VA: 0x273F4B4
	|-Dictionary<int, KeyValuePair<object, float>>.GetObjectData
	|
	|-RVA: 0x2742E3C Offset: 0x2742E3C VA: 0x2742E3C
	|-Dictionary<int, DateTime>.GetObjectData
	|
	|-RVA: 0x274683C Offset: 0x274683C VA: 0x274683C
	|-Dictionary<int, double>.GetObjectData
	|
	|-RVA: 0x274A1FC Offset: 0x274A1FC VA: 0x274A1FC
	|-Dictionary<int, short>.GetObjectData
	|
	|-RVA: 0x274DAF8 Offset: 0x274DAF8 VA: 0x274DAF8
	|-Dictionary<int, int>.GetObjectData
	|
	|-RVA: 0x27513F0 Offset: 0x27513F0 VA: 0x27513F0
	|-Dictionary<int, Int32Enum>.GetObjectData
	|
	|-RVA: 0x2754D2C Offset: 0x2754D2C VA: 0x2754D2C
	|-Dictionary<int, long>.GetObjectData
	|
	|-RVA: 0x2758728 Offset: 0x2758728 VA: 0x2758728
	|-Dictionary<int, IntPtr>.GetObjectData
	|
	|-RVA: 0x275C170 Offset: 0x275C170 VA: 0x275C170
	|-Dictionary<int, object>.GetObjectData
	|-Dictionary<int, TerrainUtility.TerrainMap>.GetObjectData
	|
	|-RVA: 0x275FA8C Offset: 0x275FA8C VA: 0x275FA8C
	|-Dictionary<int, float>.GetObjectData
	|
	|-RVA: 0x2763454 Offset: 0x2763454 VA: 0x2763454
	|-Dictionary<int, Vector3>.GetObjectData
	|
	|-RVA: 0x2766E80 Offset: 0x2766E80 VA: 0x2766E80
	|-Dictionary<Int32Enum, bool>.GetObjectData
	|
	|-RVA: 0x276A7D4 Offset: 0x276A7D4 VA: 0x276A7D4
	|-Dictionary<Int32Enum, double>.GetObjectData
	|
	|-RVA: 0x276E18C Offset: 0x276E18C VA: 0x276E18C
	|-Dictionary<Int32Enum, int>.GetObjectData
	|
	|-RVA: 0x2771A84 Offset: 0x2771A84 VA: 0x2771A84
	|-Dictionary<Int32Enum, Int32Enum>.GetObjectData
	|
	|-RVA: 0x264F49C Offset: 0x264F49C VA: 0x264F49C
	|-Dictionary<Int32Enum, object>.GetObjectData
	|
	|-RVA: 0x2652DB8 Offset: 0x2652DB8 VA: 0x2652DB8
	|-Dictionary<Int32Enum, float>.GetObjectData
	|
	|-RVA: 0x265673C Offset: 0x265673C VA: 0x265673C
	|-Dictionary<long, object>.GetObjectData
	|
	|-RVA: 0x265A0C0 Offset: 0x265A0C0 VA: 0x265A0C0
	|-Dictionary<IntPtr, object>.GetObjectData
	|
	|-RVA: 0x265DC44 Offset: 0x265DC44 VA: 0x265DC44
	|-Dictionary<object, ES2Header>.GetObjectData
	|
	|-RVA: 0x2661A38 Offset: 0x2661A38 VA: 0x2661A38
	|-Dictionary<object, ES2Tag>.GetObjectData
	|
	|-RVA: 0x26655F8 Offset: 0x26655F8 VA: 0x26655F8
	|-Dictionary<object, XPathNodeRef>.GetObjectData
	|
	|-RVA: 0x2669164 Offset: 0x2669164 VA: 0x2669164
	|-Dictionary<object, SQLiteConnection.IndexInfo>.GetObjectData
	|
	|-RVA: 0x271D988 Offset: 0x271D988 VA: 0x271D988
	|-Dictionary<object, bool>.GetObjectData
	|
	|-RVA: 0x27213E8 Offset: 0x27213E8 VA: 0x27213E8
	|-Dictionary<object, byte>.GetObjectData
	|
	|-RVA: 0x2724E74 Offset: 0x2724E74 VA: 0x2724E74
	|-Dictionary<object, Decimal>.GetObjectData
	|
	|-RVA: 0x272885C Offset: 0x272885C VA: 0x272885C
	|-Dictionary<object, double>.GetObjectData
	|
	|-RVA: 0x272C2A8 Offset: 0x272C2A8 VA: 0x272C2A8
	|-Dictionary<object, short>.GetObjectData
	|
	|-RVA: 0x272FCFC Offset: 0x272FCFC VA: 0x272FCFC
	|-Dictionary<object, int>.GetObjectData
	|
	|-RVA: 0x2733750 Offset: 0x2733750 VA: 0x2733750
	|-Dictionary<object, Int32Enum>.GetObjectData
	|
	|-RVA: 0x27371E8 Offset: 0x27371E8 VA: 0x27371E8
	|-Dictionary<object, object>.GetObjectData
	|
	|-RVA: 0x26A29D8 Offset: 0x26A29D8 VA: 0x26A29D8
	|-Dictionary<object, ResourceLocator>.GetObjectData
	|
	|-RVA: 0x26A63C0 Offset: 0x26A63C0 VA: 0x26A63C0
	|-Dictionary<object, float>.GetObjectData
	|
	|-RVA: 0x26A9E10 Offset: 0x26A9E10 VA: 0x26A9E10
	|-Dictionary<object, uint>.GetObjectData
	|
	|-RVA: 0x26AD864 Offset: 0x26AD864 VA: 0x26AD864
	|-Dictionary<object, UInt32Enum>.GetObjectData
	|
	|-RVA: 0x26B12F0 Offset: 0x26B12F0 VA: 0x26B12F0
	|-Dictionary<object, Playable>.GetObjectData
	|
	|-RVA: 0x26B4D68 Offset: 0x26B4D68 VA: 0x26B4D68
	|-Dictionary<HandleRef, object>.GetObjectData
	|
	|-RVA: 0x26B868C Offset: 0x26B868C VA: 0x26B868C
	|-Dictionary<float, int>.GetObjectData
	|
	|-RVA: 0x26BBF80 Offset: 0x26BBF80 VA: 0x26BBF80
	|-Dictionary<uint, int>.GetObjectData
	|
	|-RVA: 0x285C8A0 Offset: 0x285C8A0 VA: 0x285C8A0
	|-Dictionary<uint, object>.GetObjectData
	|
	|-RVA: 0x286027C Offset: 0x286027C VA: 0x286027C
	|-Dictionary<ValueTuple<object, int>, object>.GetObjectData
	|
	|-RVA: 0x2863BFC Offset: 0x2863BFC VA: 0x2863BFC
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.GetObjectData
	|
	|-RVA: 0x2867780 Offset: 0x2867780 VA: 0x2867780
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.GetObjectData
	|
	|-RVA: 0x286B528 Offset: 0x286B528 VA: 0x286B528
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.GetObjectData
	|
	|-RVA: 0x286F1C8 Offset: 0x286F1C8 VA: 0x286F1C8
	|-Dictionary<Vector3, Vector3>.GetObjectData
	*/

	// RVA: -1 Offset: -1
	private int FindEntry(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CD1C0 Offset: 0x21CD1C0 VA: 0x21CD1C0
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.FindEntry
	|
	|-RVA: 0x21D0BF8 Offset: 0x21D0BF8 VA: 0x21D0BF8
	|-Dictionary<ChartItemIndex, object>.FindEntry
	|
	|-RVA: 0x2830CBC Offset: 0x2830CBC VA: 0x2830CBC
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.FindEntry
	|
	|-RVA: 0x28347EC Offset: 0x28347EC VA: 0x28347EC
	|-Dictionary<CompStatsInfo, object>.FindEntry
	|
	|-RVA: 0x2838190 Offset: 0x2838190 VA: 0x2838190
	|-Dictionary<XPathNodeRef, XPathNodeRef>.FindEntry
	|
	|-RVA: 0x283BCA0 Offset: 0x283BCA0 VA: 0x283BCA0
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.FindEntry
	|
	|-RVA: 0x283F670 Offset: 0x283F670 VA: 0x283F670
	|-Dictionary<KeyPair<object, object>, object>.FindEntry
	|
	|-RVA: 0x2842FE0 Offset: 0x2842FE0 VA: 0x2842FE0
	|-Dictionary<byte, CupWeekNumInfo>.FindEntry
	|
	|-RVA: 0x2846954 Offset: 0x2846954 VA: 0x2846954
	|-Dictionary<byte, bool>.FindEntry
	|
	|-RVA: 0x26E7A84 Offset: 0x26E7A84 VA: 0x26E7A84
	|-Dictionary<byte, byte>.FindEntry
	|
	|-RVA: 0x26EB42C Offset: 0x26EB42C VA: 0x26EB42C
	|-Dictionary<byte, int>.FindEntry
	|
	|-RVA: 0x26EEDBC Offset: 0x26EEDBC VA: 0x26EEDBC
	|-Dictionary<byte, object>.FindEntry
	|
	|-RVA: 0x26F26D8 Offset: 0x26F26D8 VA: 0x26F26D8
	|-Dictionary<byte, float>.FindEntry
	|
	|-RVA: 0x26F60AC Offset: 0x26F60AC VA: 0x26F60AC
	|-Dictionary<KeyValuePair<object, object>, object>.FindEntry
	|
	|-RVA: 0x26F99E8 Offset: 0x26F99E8 VA: 0x26F99E8
	|-Dictionary<DateTime, int>.FindEntry
	|
	|-RVA: 0x26FD44C Offset: 0x26FD44C VA: 0x26FD44C
	|-Dictionary<double, object>.FindEntry
	|
	|-RVA: 0x2700DF4 Offset: 0x2700DF4 VA: 0x2700DF4
	|-Dictionary<Guid, object>.FindEntry
	|
	|-RVA: 0x277659C Offset: 0x277659C VA: 0x277659C
	|-Dictionary<short, byte>.FindEntry
	|
	|-RVA: 0x2779F80 Offset: 0x2779F80 VA: 0x2779F80
	|-Dictionary<short, DateTime>.FindEntry
	|
	|-RVA: 0x277D980 Offset: 0x277D980 VA: 0x277D980
	|-Dictionary<short, double>.FindEntry
	|
	|-RVA: 0x278134C Offset: 0x278134C VA: 0x278134C
	|-Dictionary<short, short>.FindEntry
	|
	|-RVA: 0x2784D7C Offset: 0x2784D7C VA: 0x2784D7C
	|-Dictionary<short, object>.FindEntry
	|
	|-RVA: 0x2788698 Offset: 0x2788698 VA: 0x2788698
	|-Dictionary<short, float>.FindEntry
	|
	|-RVA: 0x278BFB8 Offset: 0x278BFB8 VA: 0x278BFB8
	|-Dictionary<int, bool>.FindEntry
	|
	|-RVA: 0x278F8CC Offset: 0x278F8CC VA: 0x278F8CC
	|-Dictionary<int, byte>.FindEntry
	|
	|-RVA: 0x273BD4C Offset: 0x273BD4C VA: 0x273BD4C
	|-Dictionary<int, char>.FindEntry
	|
	|-RVA: 0x273F6C0 Offset: 0x273F6C0 VA: 0x273F6C0
	|-Dictionary<int, KeyValuePair<object, float>>.FindEntry
	|
	|-RVA: 0x2743048 Offset: 0x2743048 VA: 0x2743048
	|-Dictionary<int, DateTime>.FindEntry
	|
	|-RVA: 0x2746A48 Offset: 0x2746A48 VA: 0x2746A48
	|-Dictionary<int, double>.FindEntry
	|
	|-RVA: 0x274A408 Offset: 0x274A408 VA: 0x274A408
	|-Dictionary<int, short>.FindEntry
	|
	|-RVA: 0x274DD04 Offset: 0x274DD04 VA: 0x274DD04
	|-Dictionary<int, int>.FindEntry
	|
	|-RVA: 0x27515FC Offset: 0x27515FC VA: 0x27515FC
	|-Dictionary<int, Int32Enum>.FindEntry
	|
	|-RVA: 0x2754F38 Offset: 0x2754F38 VA: 0x2754F38
	|-Dictionary<int, long>.FindEntry
	|
	|-RVA: 0x2758934 Offset: 0x2758934 VA: 0x2758934
	|-Dictionary<int, IntPtr>.FindEntry
	|
	|-RVA: 0x275C37C Offset: 0x275C37C VA: 0x275C37C
	|-Dictionary<int, object>.FindEntry
	|
	|-RVA: 0x275FC98 Offset: 0x275FC98 VA: 0x275FC98
	|-Dictionary<int, float>.FindEntry
	|
	|-RVA: 0x2763660 Offset: 0x2763660 VA: 0x2763660
	|-Dictionary<int, Vector3>.FindEntry
	|
	|-RVA: 0x276708C Offset: 0x276708C VA: 0x276708C
	|-Dictionary<Int32Enum, bool>.FindEntry
	|
	|-RVA: 0x276A9E0 Offset: 0x276A9E0 VA: 0x276A9E0
	|-Dictionary<Int32Enum, double>.FindEntry
	|
	|-RVA: 0x276E398 Offset: 0x276E398 VA: 0x276E398
	|-Dictionary<Int32Enum, int>.FindEntry
	|
	|-RVA: 0x2771C90 Offset: 0x2771C90 VA: 0x2771C90
	|-Dictionary<Int32Enum, Int32Enum>.FindEntry
	|
	|-RVA: 0x264F6A8 Offset: 0x264F6A8 VA: 0x264F6A8
	|-Dictionary<Int32Enum, object>.FindEntry
	|
	|-RVA: 0x2652FC4 Offset: 0x2652FC4 VA: 0x2652FC4
	|-Dictionary<Int32Enum, float>.FindEntry
	|
	|-RVA: 0x2656948 Offset: 0x2656948 VA: 0x2656948
	|-Dictionary<long, object>.FindEntry
	|
	|-RVA: 0x265A2CC Offset: 0x265A2CC VA: 0x265A2CC
	|-Dictionary<IntPtr, object>.FindEntry
	|
	|-RVA: 0x265DE50 Offset: 0x265DE50 VA: 0x265DE50
	|-Dictionary<object, ES2Header>.FindEntry
	|
	|-RVA: 0x2661C44 Offset: 0x2661C44 VA: 0x2661C44
	|-Dictionary<object, ES2Tag>.FindEntry
	|
	|-RVA: 0x2665804 Offset: 0x2665804 VA: 0x2665804
	|-Dictionary<object, XPathNodeRef>.FindEntry
	|
	|-RVA: 0x2669370 Offset: 0x2669370 VA: 0x2669370
	|-Dictionary<object, SQLiteConnection.IndexInfo>.FindEntry
	|
	|-RVA: 0x271DB94 Offset: 0x271DB94 VA: 0x271DB94
	|-Dictionary<object, bool>.FindEntry
	|
	|-RVA: 0x27215F4 Offset: 0x27215F4 VA: 0x27215F4
	|-Dictionary<object, byte>.FindEntry
	|
	|-RVA: 0x2725080 Offset: 0x2725080 VA: 0x2725080
	|-Dictionary<object, Decimal>.FindEntry
	|
	|-RVA: 0x2728A68 Offset: 0x2728A68 VA: 0x2728A68
	|-Dictionary<object, double>.FindEntry
	|
	|-RVA: 0x272C4B4 Offset: 0x272C4B4 VA: 0x272C4B4
	|-Dictionary<object, short>.FindEntry
	|
	|-RVA: 0x272FF08 Offset: 0x272FF08 VA: 0x272FF08
	|-Dictionary<object, int>.FindEntry
	|
	|-RVA: 0x273395C Offset: 0x273395C VA: 0x273395C
	|-Dictionary<object, Int32Enum>.FindEntry
	|
	|-RVA: 0x27373F4 Offset: 0x27373F4 VA: 0x27373F4
	|-Dictionary<object, object>.FindEntry
	|
	|-RVA: 0x26A2BE4 Offset: 0x26A2BE4 VA: 0x26A2BE4
	|-Dictionary<object, ResourceLocator>.FindEntry
	|
	|-RVA: 0x26A65CC Offset: 0x26A65CC VA: 0x26A65CC
	|-Dictionary<object, float>.FindEntry
	|
	|-RVA: 0x26AA01C Offset: 0x26AA01C VA: 0x26AA01C
	|-Dictionary<object, uint>.FindEntry
	|
	|-RVA: 0x26ADA70 Offset: 0x26ADA70 VA: 0x26ADA70
	|-Dictionary<object, UInt32Enum>.FindEntry
	|
	|-RVA: 0x26B14FC Offset: 0x26B14FC VA: 0x26B14FC
	|-Dictionary<object, Playable>.FindEntry
	|
	|-RVA: 0x26B4F74 Offset: 0x26B4F74 VA: 0x26B4F74
	|-Dictionary<HandleRef, object>.FindEntry
	|
	|-RVA: 0x26B8898 Offset: 0x26B8898 VA: 0x26B8898
	|-Dictionary<float, int>.FindEntry
	|
	|-RVA: 0x26BC18C Offset: 0x26BC18C VA: 0x26BC18C
	|-Dictionary<uint, int>.FindEntry
	|
	|-RVA: 0x285CAAC Offset: 0x285CAAC VA: 0x285CAAC
	|-Dictionary<uint, object>.FindEntry
	|
	|-RVA: 0x2860488 Offset: 0x2860488 VA: 0x2860488
	|-Dictionary<ValueTuple<object, int>, object>.FindEntry
	|
	|-RVA: 0x2863E08 Offset: 0x2863E08 VA: 0x2863E08
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.FindEntry
	|
	|-RVA: 0x286798C Offset: 0x286798C VA: 0x286798C
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.FindEntry
	|
	|-RVA: 0x286B734 Offset: 0x286B734 VA: 0x286B734
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.FindEntry
	|
	|-RVA: 0x286F3D4 Offset: 0x286F3D4 VA: 0x286F3D4
	|-Dictionary<Vector3, Vector3>.FindEntry
	*/

	// RVA: -1 Offset: -1
	private void Initialize(int capacity) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CD3FC Offset: 0x21CD3FC VA: 0x21CD3FC
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.Initialize
	|
	|-RVA: 0x21D0E20 Offset: 0x21D0E20 VA: 0x21D0E20
	|-Dictionary<ChartItemIndex, object>.Initialize
	|
	|-RVA: 0x2830F18 Offset: 0x2830F18 VA: 0x2830F18
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.Initialize
	|
	|-RVA: 0x2834A14 Offset: 0x2834A14 VA: 0x2834A14
	|-Dictionary<CompStatsInfo, object>.Initialize
	|
	|-RVA: 0x28383D4 Offset: 0x28383D4 VA: 0x28383D4
	|-Dictionary<XPathNodeRef, XPathNodeRef>.Initialize
	|
	|-RVA: 0x283BEDC Offset: 0x283BEDC VA: 0x283BEDC
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.Initialize
	|
	|-RVA: 0x283F8AC Offset: 0x283F8AC VA: 0x283F8AC
	|-Dictionary<KeyPair<object, object>, object>.Initialize
	|
	|-RVA: 0x28431FC Offset: 0x28431FC VA: 0x28431FC
	|-Dictionary<byte, CupWeekNumInfo>.Initialize
	|
	|-RVA: 0x2846B7C Offset: 0x2846B7C VA: 0x2846B7C
	|-Dictionary<byte, bool>.Initialize
	|
	|-RVA: 0x26E7CAC Offset: 0x26E7CAC VA: 0x26E7CAC
	|-Dictionary<byte, byte>.Initialize
	|
	|-RVA: 0x26EB648 Offset: 0x26EB648 VA: 0x26EB648
	|-Dictionary<byte, int>.Initialize
	|
	|-RVA: 0x26EEFE4 Offset: 0x26EEFE4 VA: 0x26EEFE4
	|-Dictionary<byte, object>.Initialize
	|
	|-RVA: 0x26F28F4 Offset: 0x26F28F4 VA: 0x26F28F4
	|-Dictionary<byte, float>.Initialize
	|
	|-RVA: 0x26F62E8 Offset: 0x26F62E8 VA: 0x26F62E8
	|-Dictionary<KeyValuePair<object, object>, object>.Initialize
	|
	|-RVA: 0x26F9C10 Offset: 0x26F9C10 VA: 0x26F9C10
	|-Dictionary<DateTime, int>.Initialize
	|
	|-RVA: 0x26FD674 Offset: 0x26FD674 VA: 0x26FD674
	|-Dictionary<double, object>.Initialize
	|
	|-RVA: 0x2701030 Offset: 0x2701030 VA: 0x2701030
	|-Dictionary<Guid, object>.Initialize
	|
	|-RVA: 0x27767C4 Offset: 0x27767C4 VA: 0x27767C4
	|-Dictionary<short, byte>.Initialize
	|
	|-RVA: 0x277A1A8 Offset: 0x277A1A8 VA: 0x277A1A8
	|-Dictionary<short, DateTime>.Initialize
	|
	|-RVA: 0x277DBA8 Offset: 0x277DBA8 VA: 0x277DBA8
	|-Dictionary<short, double>.Initialize
	|
	|-RVA: 0x2781574 Offset: 0x2781574 VA: 0x2781574
	|-Dictionary<short, short>.Initialize
	|
	|-RVA: 0x2784FA4 Offset: 0x2784FA4 VA: 0x2784FA4
	|-Dictionary<short, object>.Initialize
	|
	|-RVA: 0x27888B4 Offset: 0x27888B4 VA: 0x27888B4
	|-Dictionary<short, float>.Initialize
	|
	|-RVA: 0x278C1D4 Offset: 0x278C1D4 VA: 0x278C1D4
	|-Dictionary<int, bool>.Initialize
	|
	|-RVA: 0x278FAE8 Offset: 0x278FAE8 VA: 0x278FAE8
	|-Dictionary<int, byte>.Initialize
	|
	|-RVA: 0x273BF68 Offset: 0x273BF68 VA: 0x273BF68
	|-Dictionary<int, char>.Initialize
	|
	|-RVA: 0x273F8DC Offset: 0x273F8DC VA: 0x273F8DC
	|-Dictionary<int, KeyValuePair<object, float>>.Initialize
	|
	|-RVA: 0x2743270 Offset: 0x2743270 VA: 0x2743270
	|-Dictionary<int, DateTime>.Initialize
	|
	|-RVA: 0x2746C70 Offset: 0x2746C70 VA: 0x2746C70
	|-Dictionary<int, double>.Initialize
	|
	|-RVA: 0x274A624 Offset: 0x274A624 VA: 0x274A624
	|-Dictionary<int, short>.Initialize
	|
	|-RVA: 0x274DF20 Offset: 0x274DF20 VA: 0x274DF20
	|-Dictionary<int, int>.Initialize
	|
	|-RVA: 0x2751818 Offset: 0x2751818 VA: 0x2751818
	|-Dictionary<int, Int32Enum>.Initialize
	|
	|-RVA: 0x2755160 Offset: 0x2755160 VA: 0x2755160
	|-Dictionary<int, long>.Initialize
	|
	|-RVA: 0x2758B5C Offset: 0x2758B5C VA: 0x2758B5C
	|-Dictionary<int, IntPtr>.Initialize
	|
	|-RVA: 0x275C5A4 Offset: 0x275C5A4 VA: 0x275C5A4
	|-Dictionary<int, object>.Initialize
	|
	|-RVA: 0x275FEB4 Offset: 0x275FEB4 VA: 0x275FEB4
	|-Dictionary<int, float>.Initialize
	|
	|-RVA: 0x2763888 Offset: 0x2763888 VA: 0x2763888
	|-Dictionary<int, Vector3>.Initialize
	|
	|-RVA: 0x27672A8 Offset: 0x27672A8 VA: 0x27672A8
	|-Dictionary<Int32Enum, bool>.Initialize
	|
	|-RVA: 0x276AC08 Offset: 0x276AC08 VA: 0x276AC08
	|-Dictionary<Int32Enum, double>.Initialize
	|
	|-RVA: 0x276E5B4 Offset: 0x276E5B4 VA: 0x276E5B4
	|-Dictionary<Int32Enum, int>.Initialize
	|
	|-RVA: 0x2771EAC Offset: 0x2771EAC VA: 0x2771EAC
	|-Dictionary<Int32Enum, Int32Enum>.Initialize
	|
	|-RVA: 0x264F8D0 Offset: 0x264F8D0 VA: 0x264F8D0
	|-Dictionary<Int32Enum, object>.Initialize
	|
	|-RVA: 0x26531E0 Offset: 0x26531E0 VA: 0x26531E0
	|-Dictionary<Int32Enum, float>.Initialize
	|
	|-RVA: 0x2656B70 Offset: 0x2656B70 VA: 0x2656B70
	|-Dictionary<long, object>.Initialize
	|
	|-RVA: 0x265A4F4 Offset: 0x265A4F4 VA: 0x265A4F4
	|-Dictionary<IntPtr, object>.Initialize
	|
	|-RVA: 0x265E0B8 Offset: 0x265E0B8 VA: 0x265E0B8
	|-Dictionary<object, ES2Header>.Initialize
	|
	|-RVA: 0x2661EAC Offset: 0x2661EAC VA: 0x2661EAC
	|-Dictionary<object, ES2Tag>.Initialize
	|
	|-RVA: 0x2665A60 Offset: 0x2665A60 VA: 0x2665A60
	|-Dictionary<object, XPathNodeRef>.Initialize
	|
	|-RVA: 0x26695D8 Offset: 0x26695D8 VA: 0x26695D8
	|-Dictionary<object, SQLiteConnection.IndexInfo>.Initialize
	|
	|-RVA: 0x271DDFC Offset: 0x271DDFC VA: 0x271DDFC
	|-Dictionary<object, bool>.Initialize
	|
	|-RVA: 0x272185C Offset: 0x272185C VA: 0x272185C
	|-Dictionary<object, byte>.Initialize
	|
	|-RVA: 0x27252DC Offset: 0x27252DC VA: 0x27252DC
	|-Dictionary<object, Decimal>.Initialize
	|
	|-RVA: 0x2728CD0 Offset: 0x2728CD0 VA: 0x2728CD0
	|-Dictionary<object, double>.Initialize
	|
	|-RVA: 0x272C71C Offset: 0x272C71C VA: 0x272C71C
	|-Dictionary<object, short>.Initialize
	|
	|-RVA: 0x2730170 Offset: 0x2730170 VA: 0x2730170
	|-Dictionary<object, int>.Initialize
	|
	|-RVA: 0x2733BC4 Offset: 0x2733BC4 VA: 0x2733BC4
	|-Dictionary<object, Int32Enum>.Initialize
	|
	|-RVA: 0x273765C Offset: 0x273765C VA: 0x273765C
	|-Dictionary<object, object>.Initialize
	|
	|-RVA: 0x26A2E40 Offset: 0x26A2E40 VA: 0x26A2E40
	|-Dictionary<object, ResourceLocator>.Initialize
	|
	|-RVA: 0x26A6834 Offset: 0x26A6834 VA: 0x26A6834
	|-Dictionary<object, float>.Initialize
	|
	|-RVA: 0x26AA284 Offset: 0x26AA284 VA: 0x26AA284
	|-Dictionary<object, uint>.Initialize
	|
	|-RVA: 0x26ADCD8 Offset: 0x26ADCD8 VA: 0x26ADCD8
	|-Dictionary<object, UInt32Enum>.Initialize
	|
	|-RVA: 0x26B1758 Offset: 0x26B1758 VA: 0x26B1758
	|-Dictionary<object, Playable>.Initialize
	|
	|-RVA: 0x26B51B0 Offset: 0x26B51B0 VA: 0x26B51B0
	|-Dictionary<HandleRef, object>.Initialize
	|
	|-RVA: 0x26B8AB4 Offset: 0x26B8AB4 VA: 0x26B8AB4
	|-Dictionary<float, int>.Initialize
	|
	|-RVA: 0x26BC3A8 Offset: 0x26BC3A8 VA: 0x26BC3A8
	|-Dictionary<uint, int>.Initialize
	|
	|-RVA: 0x285CCD4 Offset: 0x285CCD4 VA: 0x285CCD4
	|-Dictionary<uint, object>.Initialize
	|
	|-RVA: 0x28606C4 Offset: 0x28606C4 VA: 0x28606C4
	|-Dictionary<ValueTuple<object, int>, object>.Initialize
	|
	|-RVA: 0x2864030 Offset: 0x2864030 VA: 0x2864030
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.Initialize
	|
	|-RVA: 0x2867BB4 Offset: 0x2867BB4 VA: 0x2867BB4
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.Initialize
	|
	|-RVA: 0x286B990 Offset: 0x286B990 VA: 0x286B990
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.Initialize
	|
	|-RVA: 0x286F624 Offset: 0x286F624 VA: 0x286F624
	|-Dictionary<Vector3, Vector3>.Initialize
	*/

	// RVA: -1 Offset: -1
	private bool TryInsert(TKey key, TValue value, InsertionBehavior behavior) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CD510 Offset: 0x21CD510 VA: 0x21CD510
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.TryInsert
	|
	|-RVA: 0x21D0F34 Offset: 0x21D0F34 VA: 0x21D0F34
	|-Dictionary<ChartItemIndex, object>.TryInsert
	|
	|-RVA: 0x283102C Offset: 0x283102C VA: 0x283102C
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.TryInsert
	|
	|-RVA: 0x2834B28 Offset: 0x2834B28 VA: 0x2834B28
	|-Dictionary<CompStatsInfo, object>.TryInsert
	|
	|-RVA: 0x28384E8 Offset: 0x28384E8 VA: 0x28384E8
	|-Dictionary<XPathNodeRef, XPathNodeRef>.TryInsert
	|
	|-RVA: 0x283BFF0 Offset: 0x283BFF0 VA: 0x283BFF0
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.TryInsert
	|
	|-RVA: 0x283F9C0 Offset: 0x283F9C0 VA: 0x283F9C0
	|-Dictionary<KeyPair<object, object>, object>.TryInsert
	|
	|-RVA: 0x2843310 Offset: 0x2843310 VA: 0x2843310
	|-Dictionary<byte, CupWeekNumInfo>.TryInsert
	|
	|-RVA: 0x2846C90 Offset: 0x2846C90 VA: 0x2846C90
	|-Dictionary<byte, bool>.TryInsert
	|
	|-RVA: 0x26E7DC0 Offset: 0x26E7DC0 VA: 0x26E7DC0
	|-Dictionary<byte, byte>.TryInsert
	|
	|-RVA: 0x26EB75C Offset: 0x26EB75C VA: 0x26EB75C
	|-Dictionary<byte, int>.TryInsert
	|
	|-RVA: 0x26EF0F8 Offset: 0x26EF0F8 VA: 0x26EF0F8
	|-Dictionary<byte, object>.TryInsert
	|
	|-RVA: 0x26F2A08 Offset: 0x26F2A08 VA: 0x26F2A08
	|-Dictionary<byte, float>.TryInsert
	|
	|-RVA: 0x26F63FC Offset: 0x26F63FC VA: 0x26F63FC
	|-Dictionary<KeyValuePair<object, object>, object>.TryInsert
	|
	|-RVA: 0x26F9D24 Offset: 0x26F9D24 VA: 0x26F9D24
	|-Dictionary<DateTime, int>.TryInsert
	|
	|-RVA: 0x26FD788 Offset: 0x26FD788 VA: 0x26FD788
	|-Dictionary<double, object>.TryInsert
	|
	|-RVA: 0x2701144 Offset: 0x2701144 VA: 0x2701144
	|-Dictionary<Guid, object>.TryInsert
	|
	|-RVA: 0x27768D8 Offset: 0x27768D8 VA: 0x27768D8
	|-Dictionary<short, byte>.TryInsert
	|
	|-RVA: 0x277A2BC Offset: 0x277A2BC VA: 0x277A2BC
	|-Dictionary<short, DateTime>.TryInsert
	|
	|-RVA: 0x277DCBC Offset: 0x277DCBC VA: 0x277DCBC
	|-Dictionary<short, double>.TryInsert
	|
	|-RVA: 0x2781688 Offset: 0x2781688 VA: 0x2781688
	|-Dictionary<short, short>.TryInsert
	|
	|-RVA: 0x27850B8 Offset: 0x27850B8 VA: 0x27850B8
	|-Dictionary<short, object>.TryInsert
	|
	|-RVA: 0x27889C8 Offset: 0x27889C8 VA: 0x27889C8
	|-Dictionary<short, float>.TryInsert
	|
	|-RVA: 0x278C2E8 Offset: 0x278C2E8 VA: 0x278C2E8
	|-Dictionary<int, bool>.TryInsert
	|
	|-RVA: 0x278FBFC Offset: 0x278FBFC VA: 0x278FBFC
	|-Dictionary<int, byte>.TryInsert
	|
	|-RVA: 0x273C07C Offset: 0x273C07C VA: 0x273C07C
	|-Dictionary<int, char>.TryInsert
	|
	|-RVA: 0x273F9F0 Offset: 0x273F9F0 VA: 0x273F9F0
	|-Dictionary<int, KeyValuePair<object, float>>.TryInsert
	|
	|-RVA: 0x2743384 Offset: 0x2743384 VA: 0x2743384
	|-Dictionary<int, DateTime>.TryInsert
	|
	|-RVA: 0x2746D84 Offset: 0x2746D84 VA: 0x2746D84
	|-Dictionary<int, double>.TryInsert
	|
	|-RVA: 0x274A738 Offset: 0x274A738 VA: 0x274A738
	|-Dictionary<int, short>.TryInsert
	|
	|-RVA: 0x274E034 Offset: 0x274E034 VA: 0x274E034
	|-Dictionary<int, int>.TryInsert
	|
	|-RVA: 0x275192C Offset: 0x275192C VA: 0x275192C
	|-Dictionary<int, Int32Enum>.TryInsert
	|
	|-RVA: 0x2755274 Offset: 0x2755274 VA: 0x2755274
	|-Dictionary<int, long>.TryInsert
	|
	|-RVA: 0x2758C70 Offset: 0x2758C70 VA: 0x2758C70
	|-Dictionary<int, IntPtr>.TryInsert
	|
	|-RVA: 0x275C6B8 Offset: 0x275C6B8 VA: 0x275C6B8
	|-Dictionary<int, object>.TryInsert
	|
	|-RVA: 0x275FFC8 Offset: 0x275FFC8 VA: 0x275FFC8
	|-Dictionary<int, float>.TryInsert
	|
	|-RVA: 0x276399C Offset: 0x276399C VA: 0x276399C
	|-Dictionary<int, Vector3>.TryInsert
	|
	|-RVA: 0x27673BC Offset: 0x27673BC VA: 0x27673BC
	|-Dictionary<Int32Enum, bool>.TryInsert
	|
	|-RVA: 0x276AD1C Offset: 0x276AD1C VA: 0x276AD1C
	|-Dictionary<Int32Enum, double>.TryInsert
	|
	|-RVA: 0x276E6C8 Offset: 0x276E6C8 VA: 0x276E6C8
	|-Dictionary<Int32Enum, int>.TryInsert
	|
	|-RVA: 0x2771FC0 Offset: 0x2771FC0 VA: 0x2771FC0
	|-Dictionary<Int32Enum, Int32Enum>.TryInsert
	|
	|-RVA: 0x264F9E4 Offset: 0x264F9E4 VA: 0x264F9E4
	|-Dictionary<Int32Enum, object>.TryInsert
	|
	|-RVA: 0x26532F4 Offset: 0x26532F4 VA: 0x26532F4
	|-Dictionary<Int32Enum, float>.TryInsert
	|
	|-RVA: 0x2656C84 Offset: 0x2656C84 VA: 0x2656C84
	|-Dictionary<long, object>.TryInsert
	|
	|-RVA: 0x265A608 Offset: 0x265A608 VA: 0x265A608
	|-Dictionary<IntPtr, object>.TryInsert
	|
	|-RVA: 0x265E1CC Offset: 0x265E1CC VA: 0x265E1CC
	|-Dictionary<object, ES2Header>.TryInsert
	|
	|-RVA: 0x2661FC0 Offset: 0x2661FC0 VA: 0x2661FC0
	|-Dictionary<object, ES2Tag>.TryInsert
	|
	|-RVA: 0x2665B74 Offset: 0x2665B74 VA: 0x2665B74
	|-Dictionary<object, XPathNodeRef>.TryInsert
	|
	|-RVA: 0x26696EC Offset: 0x26696EC VA: 0x26696EC
	|-Dictionary<object, SQLiteConnection.IndexInfo>.TryInsert
	|
	|-RVA: 0x271DF10 Offset: 0x271DF10 VA: 0x271DF10
	|-Dictionary<object, bool>.TryInsert
	|
	|-RVA: 0x2721970 Offset: 0x2721970 VA: 0x2721970
	|-Dictionary<object, byte>.TryInsert
	|
	|-RVA: 0x27253F0 Offset: 0x27253F0 VA: 0x27253F0
	|-Dictionary<object, Decimal>.TryInsert
	|
	|-RVA: 0x2728DE4 Offset: 0x2728DE4 VA: 0x2728DE4
	|-Dictionary<object, double>.TryInsert
	|
	|-RVA: 0x272C830 Offset: 0x272C830 VA: 0x272C830
	|-Dictionary<object, short>.TryInsert
	|
	|-RVA: 0x2730284 Offset: 0x2730284 VA: 0x2730284
	|-Dictionary<object, int>.TryInsert
	|
	|-RVA: 0x2733CD8 Offset: 0x2733CD8 VA: 0x2733CD8
	|-Dictionary<object, Int32Enum>.TryInsert
	|
	|-RVA: 0x2737770 Offset: 0x2737770 VA: 0x2737770
	|-Dictionary<object, object>.TryInsert
	|
	|-RVA: 0x26A2F54 Offset: 0x26A2F54 VA: 0x26A2F54
	|-Dictionary<object, ResourceLocator>.TryInsert
	|
	|-RVA: 0x26A6948 Offset: 0x26A6948 VA: 0x26A6948
	|-Dictionary<object, float>.TryInsert
	|
	|-RVA: 0x26AA398 Offset: 0x26AA398 VA: 0x26AA398
	|-Dictionary<object, uint>.TryInsert
	|
	|-RVA: 0x26ADDEC Offset: 0x26ADDEC VA: 0x26ADDEC
	|-Dictionary<object, UInt32Enum>.TryInsert
	|
	|-RVA: 0x26B186C Offset: 0x26B186C VA: 0x26B186C
	|-Dictionary<object, Playable>.TryInsert
	|
	|-RVA: 0x26B52C4 Offset: 0x26B52C4 VA: 0x26B52C4
	|-Dictionary<HandleRef, object>.TryInsert
	|
	|-RVA: 0x26B8BC8 Offset: 0x26B8BC8 VA: 0x26B8BC8
	|-Dictionary<float, int>.TryInsert
	|
	|-RVA: 0x26BC4BC Offset: 0x26BC4BC VA: 0x26BC4BC
	|-Dictionary<uint, int>.TryInsert
	|
	|-RVA: 0x285CDE8 Offset: 0x285CDE8 VA: 0x285CDE8
	|-Dictionary<uint, object>.TryInsert
	|
	|-RVA: 0x28607D8 Offset: 0x28607D8 VA: 0x28607D8
	|-Dictionary<ValueTuple<object, int>, object>.TryInsert
	|
	|-RVA: 0x2864144 Offset: 0x2864144 VA: 0x2864144
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.TryInsert
	|
	|-RVA: 0x2867CC8 Offset: 0x2867CC8 VA: 0x2867CC8
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.TryInsert
	|
	|-RVA: 0x286BAA4 Offset: 0x286BAA4 VA: 0x286BAA4
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.TryInsert
	|
	|-RVA: 0x286F738 Offset: 0x286F738 VA: 0x286F738
	|-Dictionary<Vector3, Vector3>.TryInsert
	*/

	// RVA: -1 Offset: -1 Slot: 43
	public virtual void OnDeserialization(object sender) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CDA6C Offset: 0x21CDA6C VA: 0x21CDA6C
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.OnDeserialization
	|
	|-RVA: 0x21D149C Offset: 0x21D149C VA: 0x21D149C
	|-Dictionary<ChartItemIndex, object>.OnDeserialization
	|
	|-RVA: 0x28315C0 Offset: 0x28315C0 VA: 0x28315C0
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.OnDeserialization
	|
	|-RVA: 0x2835090 Offset: 0x2835090 VA: 0x2835090
	|-Dictionary<CompStatsInfo, object>.OnDeserialization
	|
	|-RVA: 0x2838A7C Offset: 0x2838A7C VA: 0x2838A7C
	|-Dictionary<XPathNodeRef, XPathNodeRef>.OnDeserialization
	|
	|-RVA: 0x283C548 Offset: 0x283C548 VA: 0x283C548
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.OnDeserialization
	|
	|-RVA: 0x283FF18 Offset: 0x283FF18 VA: 0x283FF18
	|-Dictionary<KeyPair<object, object>, object>.OnDeserialization
	|
	|-RVA: 0x2843848 Offset: 0x2843848 VA: 0x2843848
	|-Dictionary<byte, CupWeekNumInfo>.OnDeserialization
	|
	|-RVA: 0x2847204 Offset: 0x2847204 VA: 0x2847204
	|-Dictionary<byte, bool>.OnDeserialization
	|
	|-RVA: 0x26E832C Offset: 0x26E832C VA: 0x26E832C
	|-Dictionary<byte, byte>.OnDeserialization
	|
	|-RVA: 0x26EBC88 Offset: 0x26EBC88 VA: 0x26EBC88
	|-Dictionary<byte, int>.OnDeserialization
	|
	|-RVA: 0x26EF660 Offset: 0x26EF660 VA: 0x26EF660
	|-Dictionary<byte, object>.OnDeserialization
	|
	|-RVA: 0x26F2F30 Offset: 0x26F2F30 VA: 0x26F2F30
	|-Dictionary<byte, float>.OnDeserialization
	|
	|-RVA: 0x26F6954 Offset: 0x26F6954 VA: 0x26F6954
	|-Dictionary<KeyValuePair<object, object>, object>.OnDeserialization
	|
	|-RVA: 0x26FA290 Offset: 0x26FA290 VA: 0x26FA290
	|-Dictionary<DateTime, int>.OnDeserialization
	|
	|-RVA: 0x26FDCD4 Offset: 0x26FDCD4 VA: 0x26FDCD4
	|-Dictionary<double, object>.OnDeserialization
	|
	|-RVA: 0x270169C Offset: 0x270169C VA: 0x270169C
	|-Dictionary<Guid, object>.OnDeserialization
	|
	|-RVA: 0x2776E44 Offset: 0x2776E44 VA: 0x2776E44
	|-Dictionary<short, byte>.OnDeserialization
	|
	|-RVA: 0x277A824 Offset: 0x277A824 VA: 0x277A824
	|-Dictionary<short, DateTime>.OnDeserialization
	|
	|-RVA: 0x277E224 Offset: 0x277E224 VA: 0x277E224
	|-Dictionary<short, double>.OnDeserialization
	|
	|-RVA: 0x2781BF4 Offset: 0x2781BF4 VA: 0x2781BF4
	|-Dictionary<short, short>.OnDeserialization
	|
	|-RVA: 0x2785620 Offset: 0x2785620 VA: 0x2785620
	|-Dictionary<short, object>.OnDeserialization
	|
	|-RVA: 0x2788EF0 Offset: 0x2788EF0 VA: 0x2788EF0
	|-Dictionary<short, float>.OnDeserialization
	|
	|-RVA: 0x278C81C Offset: 0x278C81C VA: 0x278C81C
	|-Dictionary<int, bool>.OnDeserialization
	|
	|-RVA: 0x2790128 Offset: 0x2790128 VA: 0x2790128
	|-Dictionary<int, byte>.OnDeserialization
	|
	|-RVA: 0x273C5A8 Offset: 0x273C5A8 VA: 0x273C5A8
	|-Dictionary<int, char>.OnDeserialization
	|
	|-RVA: 0x273FF28 Offset: 0x273FF28 VA: 0x273FF28
	|-Dictionary<int, KeyValuePair<object, float>>.OnDeserialization
	|
	|-RVA: 0x27438EC Offset: 0x27438EC VA: 0x27438EC
	|-Dictionary<int, DateTime>.OnDeserialization
	|
	|-RVA: 0x27472EC Offset: 0x27472EC VA: 0x27472EC
	|-Dictionary<int, double>.OnDeserialization
	|
	|-RVA: 0x274AC64 Offset: 0x274AC64 VA: 0x274AC64
	|-Dictionary<int, short>.OnDeserialization
	|
	|-RVA: 0x274E560 Offset: 0x274E560 VA: 0x274E560
	|-Dictionary<int, int>.OnDeserialization
	|
	|-RVA: 0x2751E58 Offset: 0x2751E58 VA: 0x2751E58
	|-Dictionary<int, Int32Enum>.OnDeserialization
	|
	|-RVA: 0x27557DC Offset: 0x27557DC VA: 0x27557DC
	|-Dictionary<int, long>.OnDeserialization
	|
	|-RVA: 0x27591D8 Offset: 0x27591D8 VA: 0x27591D8
	|-Dictionary<int, IntPtr>.OnDeserialization
	|
	|-RVA: 0x275CC20 Offset: 0x275CC20 VA: 0x275CC20
	|-Dictionary<int, object>.OnDeserialization
	|-Dictionary<int, TerrainUtility.TerrainMap>.OnDeserialization
	|
	|-RVA: 0x27604F0 Offset: 0x27604F0 VA: 0x27604F0
	|-Dictionary<int, float>.OnDeserialization
	|
	|-RVA: 0x2763F1C Offset: 0x2763F1C VA: 0x2763F1C
	|-Dictionary<int, Vector3>.OnDeserialization
	|
	|-RVA: 0x27678F0 Offset: 0x27678F0 VA: 0x27678F0
	|-Dictionary<Int32Enum, bool>.OnDeserialization
	|
	|-RVA: 0x276B284 Offset: 0x276B284 VA: 0x276B284
	|-Dictionary<Int32Enum, double>.OnDeserialization
	|
	|-RVA: 0x276EBF4 Offset: 0x276EBF4 VA: 0x276EBF4
	|-Dictionary<Int32Enum, int>.OnDeserialization
	|
	|-RVA: 0x27724EC Offset: 0x27724EC VA: 0x27724EC
	|-Dictionary<Int32Enum, Int32Enum>.OnDeserialization
	|
	|-RVA: 0x264FF4C Offset: 0x264FF4C VA: 0x264FF4C
	|-Dictionary<Int32Enum, object>.OnDeserialization
	|
	|-RVA: 0x265381C Offset: 0x265381C VA: 0x265381C
	|-Dictionary<Int32Enum, float>.OnDeserialization
	|
	|-RVA: 0x26571EC Offset: 0x26571EC VA: 0x26571EC
	|-Dictionary<long, object>.OnDeserialization
	|
	|-RVA: 0x265AB70 Offset: 0x265AB70 VA: 0x265AB70
	|-Dictionary<IntPtr, object>.OnDeserialization
	|
	|-RVA: 0x265E788 Offset: 0x265E788 VA: 0x265E788
	|-Dictionary<object, ES2Header>.OnDeserialization
	|
	|-RVA: 0x266257C Offset: 0x266257C VA: 0x266257C
	|-Dictionary<object, ES2Tag>.OnDeserialization
	|
	|-RVA: 0x26660CC Offset: 0x26660CC VA: 0x26660CC
	|-Dictionary<object, XPathNodeRef>.OnDeserialization
	|
	|-RVA: 0x2669C88 Offset: 0x2669C88 VA: 0x2669C88
	|-Dictionary<object, SQLiteConnection.IndexInfo>.OnDeserialization
	|
	|-RVA: 0x271E4A0 Offset: 0x271E4A0 VA: 0x271E4A0
	|-Dictionary<object, bool>.OnDeserialization
	|
	|-RVA: 0x2721EF8 Offset: 0x2721EF8 VA: 0x2721EF8
	|-Dictionary<object, byte>.OnDeserialization
	|
	|-RVA: 0x2725948 Offset: 0x2725948 VA: 0x2725948
	|-Dictionary<object, Decimal>.OnDeserialization
	|
	|-RVA: 0x2729368 Offset: 0x2729368 VA: 0x2729368
	|-Dictionary<object, double>.OnDeserialization
	|
	|-RVA: 0x272CDB8 Offset: 0x272CDB8 VA: 0x272CDB8
	|-Dictionary<object, short>.OnDeserialization
	|
	|-RVA: 0x273080C Offset: 0x273080C VA: 0x273080C
	|-Dictionary<object, int>.OnDeserialization
	|
	|-RVA: 0x2734260 Offset: 0x2734260 VA: 0x2734260
	|-Dictionary<object, Int32Enum>.OnDeserialization
	|
	|-RVA: 0x2737CF4 Offset: 0x2737CF4 VA: 0x2737CF4
	|-Dictionary<object, object>.OnDeserialization
	|
	|-RVA: 0x26A34AC Offset: 0x26A34AC VA: 0x26A34AC
	|-Dictionary<object, ResourceLocator>.OnDeserialization
	|
	|-RVA: 0x26A6ECC Offset: 0x26A6ECC VA: 0x26A6ECC
	|-Dictionary<object, float>.OnDeserialization
	|
	|-RVA: 0x26AA920 Offset: 0x26AA920 VA: 0x26AA920
	|-Dictionary<object, uint>.OnDeserialization
	|
	|-RVA: 0x26AE374 Offset: 0x26AE374 VA: 0x26AE374
	|-Dictionary<object, UInt32Enum>.OnDeserialization
	|
	|-RVA: 0x26B1DC4 Offset: 0x26B1DC4 VA: 0x26B1DC4
	|-Dictionary<object, Playable>.OnDeserialization
	|
	|-RVA: 0x26B581C Offset: 0x26B581C VA: 0x26B581C
	|-Dictionary<HandleRef, object>.OnDeserialization
	|
	|-RVA: 0x26B90E8 Offset: 0x26B90E8 VA: 0x26B90E8
	|-Dictionary<float, int>.OnDeserialization
	|
	|-RVA: 0x26BC9E8 Offset: 0x26BC9E8 VA: 0x26BC9E8
	|-Dictionary<uint, int>.OnDeserialization
	|
	|-RVA: 0x285D350 Offset: 0x285D350 VA: 0x285D350
	|-Dictionary<uint, object>.OnDeserialization
	|
	|-RVA: 0x2860D30 Offset: 0x2860D30 VA: 0x2860D30
	|-Dictionary<ValueTuple<object, int>, object>.OnDeserialization
	|
	|-RVA: 0x28646AC Offset: 0x28646AC VA: 0x28646AC
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.OnDeserialization
	|
	|-RVA: 0x2868268 Offset: 0x2868268 VA: 0x2868268
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.OnDeserialization
	|
	|-RVA: 0x286C064 Offset: 0x286C064 VA: 0x286C064
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.OnDeserialization
	|
	|-RVA: 0x286FCA8 Offset: 0x286FCA8 VA: 0x286FCA8
	|-Dictionary<Vector3, Vector3>.OnDeserialization
	*/

	// RVA: -1 Offset: -1
	private void Resize() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CDE78 Offset: 0x21CDE78 VA: 0x21CDE78
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.Resize
	|
	|-RVA: 0x21D18A4 Offset: 0x21D18A4 VA: 0x21D18A4
	|-Dictionary<ChartItemIndex, object>.Resize
	|
	|-RVA: 0x28319D0 Offset: 0x28319D0 VA: 0x28319D0
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.Resize
	|
	|-RVA: 0x2835498 Offset: 0x2835498 VA: 0x2835498
	|-Dictionary<CompStatsInfo, object>.Resize
	|
	|-RVA: 0x2838E88 Offset: 0x2838E88 VA: 0x2838E88
	|-Dictionary<XPathNodeRef, XPathNodeRef>.Resize
	|
	|-RVA: 0x283C954 Offset: 0x283C954 VA: 0x283C954
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.Resize
	|
	|-RVA: 0x2840324 Offset: 0x2840324 VA: 0x2840324
	|-Dictionary<KeyPair<object, object>, object>.Resize
	|
	|-RVA: 0x2843C54 Offset: 0x2843C54 VA: 0x2843C54
	|-Dictionary<byte, CupWeekNumInfo>.Resize
	|
	|-RVA: 0x2847610 Offset: 0x2847610 VA: 0x2847610
	|-Dictionary<byte, bool>.Resize
	|
	|-RVA: 0x26E8734 Offset: 0x26E8734 VA: 0x26E8734
	|-Dictionary<byte, byte>.Resize
	|
	|-RVA: 0x26EC094 Offset: 0x26EC094 VA: 0x26EC094
	|-Dictionary<byte, int>.Resize
	|
	|-RVA: 0x26EFA6C Offset: 0x26EFA6C VA: 0x26EFA6C
	|-Dictionary<byte, object>.Resize
	|
	|-RVA: 0x26F333C Offset: 0x26F333C VA: 0x26F333C
	|-Dictionary<byte, float>.Resize
	|
	|-RVA: 0x26F6D60 Offset: 0x26F6D60 VA: 0x26F6D60
	|-Dictionary<KeyValuePair<object, object>, object>.Resize
	|
	|-RVA: 0x26FA69C Offset: 0x26FA69C VA: 0x26FA69C
	|-Dictionary<DateTime, int>.Resize
	|
	|-RVA: 0x26FE0E0 Offset: 0x26FE0E0 VA: 0x26FE0E0
	|-Dictionary<double, object>.Resize
	|
	|-RVA: 0x2701AA8 Offset: 0x2701AA8 VA: 0x2701AA8
	|-Dictionary<Guid, object>.Resize
	|
	|-RVA: 0x277724C Offset: 0x277724C VA: 0x277724C
	|-Dictionary<short, byte>.Resize
	|
	|-RVA: 0x277AC30 Offset: 0x277AC30 VA: 0x277AC30
	|-Dictionary<short, DateTime>.Resize
	|
	|-RVA: 0x277E630 Offset: 0x277E630 VA: 0x277E630
	|-Dictionary<short, double>.Resize
	|
	|-RVA: 0x2781FFC Offset: 0x2781FFC VA: 0x2781FFC
	|-Dictionary<short, short>.Resize
	|
	|-RVA: 0x2785A2C Offset: 0x2785A2C VA: 0x2785A2C
	|-Dictionary<short, object>.Resize
	|
	|-RVA: 0x27892FC Offset: 0x27892FC VA: 0x27892FC
	|-Dictionary<short, float>.Resize
	|
	|-RVA: 0x278CC28 Offset: 0x278CC28 VA: 0x278CC28
	|-Dictionary<int, bool>.Resize
	|
	|-RVA: 0x2790530 Offset: 0x2790530 VA: 0x2790530
	|-Dictionary<int, byte>.Resize
	|
	|-RVA: 0x273C9B0 Offset: 0x273C9B0 VA: 0x273C9B0
	|-Dictionary<int, char>.Resize
	|
	|-RVA: 0x2740334 Offset: 0x2740334 VA: 0x2740334
	|-Dictionary<int, KeyValuePair<object, float>>.Resize
	|
	|-RVA: 0x2743CF8 Offset: 0x2743CF8 VA: 0x2743CF8
	|-Dictionary<int, DateTime>.Resize
	|
	|-RVA: 0x27476F8 Offset: 0x27476F8 VA: 0x27476F8
	|-Dictionary<int, double>.Resize
	|
	|-RVA: 0x274B06C Offset: 0x274B06C VA: 0x274B06C
	|-Dictionary<int, short>.Resize
	|
	|-RVA: 0x274E968 Offset: 0x274E968 VA: 0x274E968
	|-Dictionary<int, int>.Resize
	|
	|-RVA: 0x2752260 Offset: 0x2752260 VA: 0x2752260
	|-Dictionary<int, Int32Enum>.Resize
	|
	|-RVA: 0x2755BE8 Offset: 0x2755BE8 VA: 0x2755BE8
	|-Dictionary<int, long>.Resize
	|
	|-RVA: 0x27595E4 Offset: 0x27595E4 VA: 0x27595E4
	|-Dictionary<int, IntPtr>.Resize
	|
	|-RVA: 0x275D02C Offset: 0x275D02C VA: 0x275D02C
	|-Dictionary<int, object>.Resize
	|
	|-RVA: 0x27608FC Offset: 0x27608FC VA: 0x27608FC
	|-Dictionary<int, float>.Resize
	|
	|-RVA: 0x276432C Offset: 0x276432C VA: 0x276432C
	|-Dictionary<int, Vector3>.Resize
	|
	|-RVA: 0x2767CFC Offset: 0x2767CFC VA: 0x2767CFC
	|-Dictionary<Int32Enum, bool>.Resize
	|
	|-RVA: 0x276B690 Offset: 0x276B690 VA: 0x276B690
	|-Dictionary<Int32Enum, double>.Resize
	|
	|-RVA: 0x276EFFC Offset: 0x276EFFC VA: 0x276EFFC
	|-Dictionary<Int32Enum, int>.Resize
	|
	|-RVA: 0x27728F4 Offset: 0x27728F4 VA: 0x27728F4
	|-Dictionary<Int32Enum, Int32Enum>.Resize
	|
	|-RVA: 0x2650358 Offset: 0x2650358 VA: 0x2650358
	|-Dictionary<Int32Enum, object>.Resize
	|
	|-RVA: 0x2653C28 Offset: 0x2653C28 VA: 0x2653C28
	|-Dictionary<Int32Enum, float>.Resize
	|
	|-RVA: 0x26575F4 Offset: 0x26575F4 VA: 0x26575F4
	|-Dictionary<long, object>.Resize
	|
	|-RVA: 0x265AF78 Offset: 0x265AF78 VA: 0x265AF78
	|-Dictionary<IntPtr, object>.Resize
	|
	|-RVA: 0x265EBD8 Offset: 0x265EBD8 VA: 0x265EBD8
	|-Dictionary<object, ES2Header>.Resize
	|
	|-RVA: 0x26629CC Offset: 0x26629CC VA: 0x26629CC
	|-Dictionary<object, ES2Tag>.Resize
	|
	|-RVA: 0x26664F4 Offset: 0x26664F4 VA: 0x26664F4
	|-Dictionary<object, XPathNodeRef>.Resize
	|
	|-RVA: 0x266A0CC Offset: 0x266A0CC VA: 0x266A0CC
	|-Dictionary<object, SQLiteConnection.IndexInfo>.Resize
	|
	|-RVA: 0x271E8C4 Offset: 0x271E8C4 VA: 0x271E8C4
	|-Dictionary<object, bool>.Resize
	|
	|-RVA: 0x272231C Offset: 0x272231C VA: 0x272231C
	|-Dictionary<object, byte>.Resize
	|
	|-RVA: 0x2725D70 Offset: 0x2725D70 VA: 0x2725D70
	|-Dictionary<object, Decimal>.Resize
	|
	|-RVA: 0x272978C Offset: 0x272978C VA: 0x272978C
	|-Dictionary<object, double>.Resize
	|
	|-RVA: 0x272D1DC Offset: 0x272D1DC VA: 0x272D1DC
	|-Dictionary<object, short>.Resize
	|
	|-RVA: 0x2730C30 Offset: 0x2730C30 VA: 0x2730C30
	|-Dictionary<object, int>.Resize
	|
	|-RVA: 0x2734684 Offset: 0x2734684 VA: 0x2734684
	|-Dictionary<object, Int32Enum>.Resize
	|
	|-RVA: 0x2738118 Offset: 0x2738118 VA: 0x2738118
	|-Dictionary<object, object>.Resize
	|
	|-RVA: 0x26A38D4 Offset: 0x26A38D4 VA: 0x26A38D4
	|-Dictionary<object, ResourceLocator>.Resize
	|
	|-RVA: 0x26A72F0 Offset: 0x26A72F0 VA: 0x26A72F0
	|-Dictionary<object, float>.Resize
	|
	|-RVA: 0x26AAD44 Offset: 0x26AAD44 VA: 0x26AAD44
	|-Dictionary<object, uint>.Resize
	|
	|-RVA: 0x26AE798 Offset: 0x26AE798 VA: 0x26AE798
	|-Dictionary<object, UInt32Enum>.Resize
	|
	|-RVA: 0x26B21EC Offset: 0x26B21EC VA: 0x26B21EC
	|-Dictionary<object, Playable>.Resize
	|
	|-RVA: 0x26B5C28 Offset: 0x26B5C28 VA: 0x26B5C28
	|-Dictionary<HandleRef, object>.Resize
	|
	|-RVA: 0x26B94F4 Offset: 0x26B94F4 VA: 0x26B94F4
	|-Dictionary<float, int>.Resize
	|
	|-RVA: 0x26BCDF0 Offset: 0x26BCDF0 VA: 0x26BCDF0
	|-Dictionary<uint, int>.Resize
	|
	|-RVA: 0x285D75C Offset: 0x285D75C VA: 0x285D75C
	|-Dictionary<uint, object>.Resize
	|
	|-RVA: 0x286113C Offset: 0x286113C VA: 0x286113C
	|-Dictionary<ValueTuple<object, int>, object>.Resize
	|
	|-RVA: 0x2864AB4 Offset: 0x2864AB4 VA: 0x2864AB4
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.Resize
	|
	|-RVA: 0x28686A0 Offset: 0x28686A0 VA: 0x28686A0
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.Resize
	|
	|-RVA: 0x286C4A0 Offset: 0x286C4A0 VA: 0x286C4A0
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.Resize
	|
	|-RVA: 0x28700B8 Offset: 0x28700B8 VA: 0x28700B8
	|-Dictionary<Vector3, Vector3>.Resize
	*/

	// RVA: -1 Offset: -1
	private void Resize(int newSize, bool forceNewHashCodes) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CDF10 Offset: 0x21CDF10 VA: 0x21CDF10
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.Resize
	|
	|-RVA: 0x21D193C Offset: 0x21D193C VA: 0x21D193C
	|-Dictionary<ChartItemIndex, object>.Resize
	|
	|-RVA: 0x2831A68 Offset: 0x2831A68 VA: 0x2831A68
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.Resize
	|
	|-RVA: 0x2835530 Offset: 0x2835530 VA: 0x2835530
	|-Dictionary<CompStatsInfo, object>.Resize
	|
	|-RVA: 0x2838F20 Offset: 0x2838F20 VA: 0x2838F20
	|-Dictionary<XPathNodeRef, XPathNodeRef>.Resize
	|
	|-RVA: 0x283C9EC Offset: 0x283C9EC VA: 0x283C9EC
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.Resize
	|
	|-RVA: 0x28403BC Offset: 0x28403BC VA: 0x28403BC
	|-Dictionary<KeyPair<object, object>, object>.Resize
	|
	|-RVA: 0x2843CEC Offset: 0x2843CEC VA: 0x2843CEC
	|-Dictionary<byte, CupWeekNumInfo>.Resize
	|
	|-RVA: 0x28476A8 Offset: 0x28476A8 VA: 0x28476A8
	|-Dictionary<byte, bool>.Resize
	|
	|-RVA: 0x26E87CC Offset: 0x26E87CC VA: 0x26E87CC
	|-Dictionary<byte, byte>.Resize
	|
	|-RVA: 0x26EC12C Offset: 0x26EC12C VA: 0x26EC12C
	|-Dictionary<byte, int>.Resize
	|
	|-RVA: 0x26EFB04 Offset: 0x26EFB04 VA: 0x26EFB04
	|-Dictionary<byte, object>.Resize
	|
	|-RVA: 0x26F33D4 Offset: 0x26F33D4 VA: 0x26F33D4
	|-Dictionary<byte, float>.Resize
	|
	|-RVA: 0x26F6DF8 Offset: 0x26F6DF8 VA: 0x26F6DF8
	|-Dictionary<KeyValuePair<object, object>, object>.Resize
	|
	|-RVA: 0x26FA734 Offset: 0x26FA734 VA: 0x26FA734
	|-Dictionary<DateTime, int>.Resize
	|
	|-RVA: 0x26FE178 Offset: 0x26FE178 VA: 0x26FE178
	|-Dictionary<double, object>.Resize
	|
	|-RVA: 0x2701B40 Offset: 0x2701B40 VA: 0x2701B40
	|-Dictionary<Guid, object>.Resize
	|
	|-RVA: 0x27772E4 Offset: 0x27772E4 VA: 0x27772E4
	|-Dictionary<short, byte>.Resize
	|
	|-RVA: 0x277ACC8 Offset: 0x277ACC8 VA: 0x277ACC8
	|-Dictionary<short, DateTime>.Resize
	|
	|-RVA: 0x277E6C8 Offset: 0x277E6C8 VA: 0x277E6C8
	|-Dictionary<short, double>.Resize
	|
	|-RVA: 0x2782094 Offset: 0x2782094 VA: 0x2782094
	|-Dictionary<short, short>.Resize
	|
	|-RVA: 0x2785AC4 Offset: 0x2785AC4 VA: 0x2785AC4
	|-Dictionary<short, object>.Resize
	|
	|-RVA: 0x2789394 Offset: 0x2789394 VA: 0x2789394
	|-Dictionary<short, float>.Resize
	|
	|-RVA: 0x278CCC0 Offset: 0x278CCC0 VA: 0x278CCC0
	|-Dictionary<int, bool>.Resize
	|
	|-RVA: 0x27905C8 Offset: 0x27905C8 VA: 0x27905C8
	|-Dictionary<int, byte>.Resize
	|
	|-RVA: 0x273CA48 Offset: 0x273CA48 VA: 0x273CA48
	|-Dictionary<int, char>.Resize
	|
	|-RVA: 0x27403CC Offset: 0x27403CC VA: 0x27403CC
	|-Dictionary<int, KeyValuePair<object, float>>.Resize
	|
	|-RVA: 0x2743D90 Offset: 0x2743D90 VA: 0x2743D90
	|-Dictionary<int, DateTime>.Resize
	|
	|-RVA: 0x2747790 Offset: 0x2747790 VA: 0x2747790
	|-Dictionary<int, double>.Resize
	|
	|-RVA: 0x274B104 Offset: 0x274B104 VA: 0x274B104
	|-Dictionary<int, short>.Resize
	|
	|-RVA: 0x274EA00 Offset: 0x274EA00 VA: 0x274EA00
	|-Dictionary<int, int>.Resize
	|
	|-RVA: 0x27522F8 Offset: 0x27522F8 VA: 0x27522F8
	|-Dictionary<int, Int32Enum>.Resize
	|
	|-RVA: 0x2755C80 Offset: 0x2755C80 VA: 0x2755C80
	|-Dictionary<int, long>.Resize
	|
	|-RVA: 0x275967C Offset: 0x275967C VA: 0x275967C
	|-Dictionary<int, IntPtr>.Resize
	|
	|-RVA: 0x275D0C4 Offset: 0x275D0C4 VA: 0x275D0C4
	|-Dictionary<int, object>.Resize
	|
	|-RVA: 0x2760994 Offset: 0x2760994 VA: 0x2760994
	|-Dictionary<int, float>.Resize
	|
	|-RVA: 0x27643C4 Offset: 0x27643C4 VA: 0x27643C4
	|-Dictionary<int, Vector3>.Resize
	|
	|-RVA: 0x2767D94 Offset: 0x2767D94 VA: 0x2767D94
	|-Dictionary<Int32Enum, bool>.Resize
	|
	|-RVA: 0x276B728 Offset: 0x276B728 VA: 0x276B728
	|-Dictionary<Int32Enum, double>.Resize
	|
	|-RVA: 0x276F094 Offset: 0x276F094 VA: 0x276F094
	|-Dictionary<Int32Enum, int>.Resize
	|
	|-RVA: 0x277298C Offset: 0x277298C VA: 0x277298C
	|-Dictionary<Int32Enum, Int32Enum>.Resize
	|
	|-RVA: 0x26503F0 Offset: 0x26503F0 VA: 0x26503F0
	|-Dictionary<Int32Enum, object>.Resize
	|
	|-RVA: 0x2653CC0 Offset: 0x2653CC0 VA: 0x2653CC0
	|-Dictionary<Int32Enum, float>.Resize
	|
	|-RVA: 0x265768C Offset: 0x265768C VA: 0x265768C
	|-Dictionary<long, object>.Resize
	|
	|-RVA: 0x265B010 Offset: 0x265B010 VA: 0x265B010
	|-Dictionary<IntPtr, object>.Resize
	|
	|-RVA: 0x265EC70 Offset: 0x265EC70 VA: 0x265EC70
	|-Dictionary<object, ES2Header>.Resize
	|
	|-RVA: 0x2662A64 Offset: 0x2662A64 VA: 0x2662A64
	|-Dictionary<object, ES2Tag>.Resize
	|
	|-RVA: 0x266658C Offset: 0x266658C VA: 0x266658C
	|-Dictionary<object, XPathNodeRef>.Resize
	|
	|-RVA: 0x266A164 Offset: 0x266A164 VA: 0x266A164
	|-Dictionary<object, SQLiteConnection.IndexInfo>.Resize
	|
	|-RVA: 0x271E95C Offset: 0x271E95C VA: 0x271E95C
	|-Dictionary<object, bool>.Resize
	|
	|-RVA: 0x27223B4 Offset: 0x27223B4 VA: 0x27223B4
	|-Dictionary<object, byte>.Resize
	|
	|-RVA: 0x2725E08 Offset: 0x2725E08 VA: 0x2725E08
	|-Dictionary<object, Decimal>.Resize
	|
	|-RVA: 0x2729824 Offset: 0x2729824 VA: 0x2729824
	|-Dictionary<object, double>.Resize
	|
	|-RVA: 0x272D274 Offset: 0x272D274 VA: 0x272D274
	|-Dictionary<object, short>.Resize
	|
	|-RVA: 0x2730CC8 Offset: 0x2730CC8 VA: 0x2730CC8
	|-Dictionary<object, int>.Resize
	|
	|-RVA: 0x273471C Offset: 0x273471C VA: 0x273471C
	|-Dictionary<object, Int32Enum>.Resize
	|
	|-RVA: 0x27381B0 Offset: 0x27381B0 VA: 0x27381B0
	|-Dictionary<object, object>.Resize
	|
	|-RVA: 0x26A396C Offset: 0x26A396C VA: 0x26A396C
	|-Dictionary<object, ResourceLocator>.Resize
	|
	|-RVA: 0x26A7388 Offset: 0x26A7388 VA: 0x26A7388
	|-Dictionary<object, float>.Resize
	|
	|-RVA: 0x26AADDC Offset: 0x26AADDC VA: 0x26AADDC
	|-Dictionary<object, uint>.Resize
	|
	|-RVA: 0x26AE830 Offset: 0x26AE830 VA: 0x26AE830
	|-Dictionary<object, UInt32Enum>.Resize
	|
	|-RVA: 0x26B2284 Offset: 0x26B2284 VA: 0x26B2284
	|-Dictionary<object, Playable>.Resize
	|
	|-RVA: 0x26B5CC0 Offset: 0x26B5CC0 VA: 0x26B5CC0
	|-Dictionary<HandleRef, object>.Resize
	|
	|-RVA: 0x26B958C Offset: 0x26B958C VA: 0x26B958C
	|-Dictionary<float, int>.Resize
	|
	|-RVA: 0x26BCE88 Offset: 0x26BCE88 VA: 0x26BCE88
	|-Dictionary<uint, int>.Resize
	|
	|-RVA: 0x285D7F4 Offset: 0x285D7F4 VA: 0x285D7F4
	|-Dictionary<uint, object>.Resize
	|
	|-RVA: 0x28611D4 Offset: 0x28611D4 VA: 0x28611D4
	|-Dictionary<ValueTuple<object, int>, object>.Resize
	|
	|-RVA: 0x2864B4C Offset: 0x2864B4C VA: 0x2864B4C
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.Resize
	|
	|-RVA: 0x2868738 Offset: 0x2868738 VA: 0x2868738
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.Resize
	|
	|-RVA: 0x286C538 Offset: 0x286C538 VA: 0x286C538
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.Resize
	|
	|-RVA: 0x2870150 Offset: 0x2870150 VA: 0x2870150
	|-Dictionary<Vector3, Vector3>.Resize
	*/

	// RVA: -1 Offset: -1 Slot: 10
	public bool Remove(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CE19C Offset: 0x21CE19C VA: 0x21CE19C
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.Remove
	|
	|-RVA: 0x21D1BCC Offset: 0x21D1BCC VA: 0x21D1BCC
	|-Dictionary<ChartItemIndex, object>.Remove
	|
	|-RVA: 0x2831D04 Offset: 0x2831D04 VA: 0x2831D04
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.Remove
	|-Dictionary<DoubleVector3, KeyValuePair<string, string>>.Remove
	|
	|-RVA: 0x2738440 Offset: 0x2738440 VA: 0x2738440
	|-Dictionary<CinemachineVirtualCameraBase, CinemachineCore.UpdateStatus>.Remove
	|-Dictionary<ObiDistanceField, ObiDistanceFieldHandle>.Remove
	|-Dictionary<Action, LinkedListNode<Action>>.Remove
	|-Dictionary<DataRow, DataRowView>.Remove
	|-Dictionary<object, object>.Remove
	|-Dictionary<string, BillboardText>.Remove
	|-Dictionary<string, CareerEntryList>.Remove
	|-Dictionary<string, BaseScrollableCategoryData>.Remove
	|-Dictionary<string, ES2AutoSave>.Remove
	|-Dictionary<string, ES2CachedFile>.Remove
	|-Dictionary<string, FirebaseApp>.Remove
	|-Dictionary<string, Fixture>.Remove
	|-Dictionary<string, JToken>.Remove
	|-Dictionary<string, JSONNode>.Remove
	|-Dictionary<string, DataColumn>.Remove
	|-Dictionary<string, ZipArchiveEntry>.Remove
	|-Dictionary<string, LocalDataStoreSlot>.Remove
	|-Dictionary<string, HttpHeaders.HeaderBucket>.Remove
	|-Dictionary<string, WebConnectionGroup>.Remove
	|-Dictionary<string, object>.Remove
	|-Dictionary<string, string>.Remove
	|-Dictionary<string, DtdParser.UndeclaredNotation>.Remove
	|-Dictionary<string, XmlSqlBinaryReader.NamespaceDecl>.Remove
	|-Dictionary<string, JSONNode>.Remove
	|-Dictionary<string, Transform>.Remove
	|-Dictionary<Thread, StackTrace>.Remove
	|-Dictionary<IDtdEntityInfo, IDtdEntityInfo>.Remove
	|-Dictionary<XmlQualifiedName, SchemaElementDecl>.Remove
	|-Dictionary<XmlQualifiedName, XmlSchemaObject>.Remove
	|-Dictionary<Canvas, IndexedSet<Graphic>>.Remove
	|-Dictionary<EdgeCollider2D, ObiEdgeMeshHandle>.Remove
	|-Dictionary<Font, HashSet<Text>>.Remove
	|-Dictionary<Mesh, ObiTriangleMeshHandle>.Remove
	|-Dictionary<TerrainData, ObiHeightFieldHandle>.Remove
	|-Dictionary<Transform, UpdateTracker.UpdateStatus>.Remove
	|-Dictionary<Transform, ES2AutoSave>.Remove
	|
	|-RVA: 0x28357C0 Offset: 0x28357C0 VA: 0x28357C0
	|-Dictionary<CompStatsInfo, object>.Remove
	|
	|-RVA: 0x28391B8 Offset: 0x28391B8 VA: 0x28391B8
	|-Dictionary<XPathNodeRef, XPathNodeRef>.Remove
	|
	|-RVA: 0x283CC78 Offset: 0x283CC78 VA: 0x283CC78
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.Remove
	|
	|-RVA: 0x2840648 Offset: 0x2840648 VA: 0x2840648
	|-Dictionary<KeyPair<object, object>, object>.Remove
	|
	|-RVA: 0x2843F64 Offset: 0x2843F64 VA: 0x2843F64
	|-Dictionary<byte, CupWeekNumInfo>.Remove
	|
	|-RVA: 0x2847938 Offset: 0x2847938 VA: 0x2847938
	|-Dictionary<byte, bool>.Remove
	|
	|-RVA: 0x26E8A5C Offset: 0x26E8A5C VA: 0x26E8A5C
	|-Dictionary<byte, byte>.Remove
	|
	|-RVA: 0x26EC3A4 Offset: 0x26EC3A4 VA: 0x26EC3A4
	|-Dictionary<byte, int>.Remove
	|
	|-RVA: 0x26EFD94 Offset: 0x26EFD94 VA: 0x26EFD94
	|-Dictionary<byte, object>.Remove
	|
	|-RVA: 0x26F364C Offset: 0x26F364C VA: 0x26F364C
	|-Dictionary<byte, float>.Remove
	|
	|-RVA: 0x26F7084 Offset: 0x26F7084 VA: 0x26F7084
	|-Dictionary<KeyValuePair<object, object>, object>.Remove
	|
	|-RVA: 0x26FA9C4 Offset: 0x26FA9C4 VA: 0x26FA9C4
	|-Dictionary<DateTime, int>.Remove
	|
	|-RVA: 0x26FE400 Offset: 0x26FE400 VA: 0x26FE400
	|-Dictionary<double, object>.Remove
	|-Dictionary<double, string>.Remove
	|
	|-RVA: 0x2701DCC Offset: 0x2701DCC VA: 0x2701DCC
	|-Dictionary<Guid, object>.Remove
	|
	|-RVA: 0x2777574 Offset: 0x2777574 VA: 0x2777574
	|-Dictionary<short, byte>.Remove
	|
	|-RVA: 0x277AF58 Offset: 0x277AF58 VA: 0x277AF58
	|-Dictionary<short, DateTime>.Remove
	|
	|-RVA: 0x277E958 Offset: 0x277E958 VA: 0x277E958
	|-Dictionary<short, double>.Remove
	|
	|-RVA: 0x2782324 Offset: 0x2782324 VA: 0x2782324
	|-Dictionary<short, short>.Remove
	|
	|-RVA: 0x2785D54 Offset: 0x2785D54 VA: 0x2785D54
	|-Dictionary<short, object>.Remove
	|
	|-RVA: 0x278960C Offset: 0x278960C VA: 0x278960C
	|-Dictionary<short, float>.Remove
	|
	|-RVA: 0x275D354 Offset: 0x275D354 VA: 0x275D354
	|-Dictionary<int, CoachReport>.Remove
	|-Dictionary<int, ContinentalComp>.Remove
	|-Dictionary<int, CustomFormation>.Remove
	|-Dictionary<int, Future_Credential.Action>.Remove
	|-Dictionary<int, Future_FetchProvidersResult.Action>.Remove
	|-Dictionary<int, Future_SignInResult.Action>.Remove
	|-Dictionary<int, Future_User.Action>.Remove
	|-Dictionary<int, FutureString.Action>.Remove
	|-Dictionary<int, FutureVoid.Action>.Remove
	|-Dictionary<int, FreeAgent>.Remove
	|-Dictionary<int, InjuredPlayer>.Remove
	|-Dictionary<int, LeagueFinances>.Remove
	|-Dictionary<int, PlayerCareerStats>.Remove
	|-Dictionary<int, PlayerData>.Remove
	|-Dictionary<int, PlayerShortlist>.Remove
	|-Dictionary<int, Scout>.Remove
	|-Dictionary<int, ScoutedAttributesPlayer>.Remove
	|-Dictionary<int, object>.Remove
	|-Dictionary<int, string>.Remove
	|-Dictionary<int, Task>.Remove
	|-Dictionary<int, TMP_Style>.Remove
	|-Dictionary<int, TrainingPlayer>.Remove
	|-Dictionary<int, PointerEventData>.Remove
	|-Dictionary<int, TerrainUtility.TerrainMap>.Remove
	|-Dictionary<int, GameObject>.Remove
	|-Dictionary<int, RTHandle[]>.Remove
	|-Dictionary<int, cCollisionPair>.Remove
	|
	|-RVA: 0x278CF38 Offset: 0x278CF38 VA: 0x278CF38
	|-Dictionary<int, bool>.Remove
	|
	|-RVA: 0x2790840 Offset: 0x2790840 VA: 0x2790840
	|-Dictionary<int, byte>.Remove
	|
	|-RVA: 0x273CCC0 Offset: 0x273CCC0 VA: 0x273CCC0
	|-Dictionary<int, char>.Remove
	|
	|-RVA: 0x2740644 Offset: 0x2740644 VA: 0x2740644
	|-Dictionary<int, KeyValuePair<object, float>>.Remove
	|
	|-RVA: 0x2744020 Offset: 0x2744020 VA: 0x2744020
	|-Dictionary<int, DateTime>.Remove
	|
	|-RVA: 0x2747A20 Offset: 0x2747A20 VA: 0x2747A20
	|-Dictionary<int, double>.Remove
	|
	|-RVA: 0x274B37C Offset: 0x274B37C VA: 0x274B37C
	|-Dictionary<int, short>.Remove
	|
	|-RVA: 0x274EC78 Offset: 0x274EC78 VA: 0x274EC78
	|-Dictionary<int, int>.Remove
	|
	|-RVA: 0x2752570 Offset: 0x2752570 VA: 0x2752570
	|-Dictionary<int, Int32Enum>.Remove
	|
	|-RVA: 0x2755F10 Offset: 0x2755F10 VA: 0x2755F10
	|-Dictionary<int, long>.Remove
	|
	|-RVA: 0x275990C Offset: 0x275990C VA: 0x275990C
	|-Dictionary<int, IntPtr>.Remove
	|
	|-RVA: 0x2760C0C Offset: 0x2760C0C VA: 0x2760C0C
	|-Dictionary<int, float>.Remove
	|
	|-RVA: 0x2764654 Offset: 0x2764654 VA: 0x2764654
	|-Dictionary<int, Vector3>.Remove
	|
	|-RVA: 0x276800C Offset: 0x276800C VA: 0x276800C
	|-Dictionary<Int32Enum, bool>.Remove
	|
	|-RVA: 0x276B9B8 Offset: 0x276B9B8 VA: 0x276B9B8
	|-Dictionary<Int32Enum, double>.Remove
	|
	|-RVA: 0x276F30C Offset: 0x276F30C VA: 0x276F30C
	|-Dictionary<Int32Enum, int>.Remove
	|
	|-RVA: 0x2772C04 Offset: 0x2772C04 VA: 0x2772C04
	|-Dictionary<Int32Enum, Int32Enum>.Remove
	|
	|-RVA: 0x2650680 Offset: 0x2650680 VA: 0x2650680
	|-Dictionary<Int32Enum, object>.Remove
	|
	|-RVA: 0x2653F38 Offset: 0x2653F38 VA: 0x2653F38
	|-Dictionary<Int32Enum, float>.Remove
	|
	|-RVA: 0x265791C Offset: 0x265791C VA: 0x265791C
	|-Dictionary<long, object>.Remove
	|-Dictionary<long, TMP_MaterialManager.FallbackMaterial>.Remove
	|
	|-RVA: 0x265B2A0 Offset: 0x265B2A0 VA: 0x265B2A0
	|-Dictionary<IntPtr, FirebaseAuth>.Remove
	|-Dictionary<IntPtr, FirebaseApp>.Remove
	|-Dictionary<IntPtr, object>.Remove
	|
	|-RVA: 0x2730F58 Offset: 0x2730F58 VA: 0x2730F58
	|-Dictionary<ParameterExpression, int>.Remove
	|-Dictionary<object, int>.Remove
	|-Dictionary<string, int>.Remove
	|
	|-RVA: 0x265EF00 Offset: 0x265EF00 VA: 0x265EF00
	|-Dictionary<object, ES2Header>.Remove
	|
	|-RVA: 0x2662CF4 Offset: 0x2662CF4 VA: 0x2662CF4
	|-Dictionary<object, ES2Tag>.Remove
	|-Dictionary<string, ES2Tag>.Remove
	|
	|-RVA: 0x2666804 Offset: 0x2666804 VA: 0x2666804
	|-Dictionary<object, XPathNodeRef>.Remove
	|
	|-RVA: 0x266A3F4 Offset: 0x266A3F4 VA: 0x266A3F4
	|-Dictionary<object, SQLiteConnection.IndexInfo>.Remove
	|
	|-RVA: 0x271EBEC Offset: 0x271EBEC VA: 0x271EBEC
	|-Dictionary<object, bool>.Remove
	|
	|-RVA: 0x2722644 Offset: 0x2722644 VA: 0x2722644
	|-Dictionary<object, byte>.Remove
	|
	|-RVA: 0x2726080 Offset: 0x2726080 VA: 0x2726080
	|-Dictionary<object, Decimal>.Remove
	|
	|-RVA: 0x2729AB4 Offset: 0x2729AB4 VA: 0x2729AB4
	|-Dictionary<object, double>.Remove
	|
	|-RVA: 0x272D504 Offset: 0x272D504 VA: 0x272D504
	|-Dictionary<object, short>.Remove
	|-Dictionary<string, short>.Remove
	|
	|-RVA: 0x27349AC Offset: 0x27349AC VA: 0x27349AC
	|-Dictionary<object, Int32Enum>.Remove
	|
	|-RVA: 0x26A3BE4 Offset: 0x26A3BE4 VA: 0x26A3BE4
	|-Dictionary<object, ResourceLocator>.Remove
	|
	|-RVA: 0x26A7618 Offset: 0x26A7618 VA: 0x26A7618
	|-Dictionary<object, float>.Remove
	|
	|-RVA: 0x26AB06C Offset: 0x26AB06C VA: 0x26AB06C
	|-Dictionary<object, uint>.Remove
	|
	|-RVA: 0x26AEAC0 Offset: 0x26AEAC0 VA: 0x26AEAC0
	|-Dictionary<object, UInt32Enum>.Remove
	|
	|-RVA: 0x26B24FC Offset: 0x26B24FC VA: 0x26B24FC
	|-Dictionary<object, Playable>.Remove
	|
	|-RVA: 0x26B5F4C Offset: 0x26B5F4C VA: 0x26B5F4C
	|-Dictionary<HandleRef, BaseReferenceHolder>.Remove
	|-Dictionary<HandleRef, object>.Remove
	|
	|-RVA: 0x26B980C Offset: 0x26B980C VA: 0x26B980C
	|-Dictionary<float, int>.Remove
	|
	|-RVA: 0x26BD100 Offset: 0x26BD100 VA: 0x26BD100
	|-Dictionary<uint, int>.Remove
	|
	|-RVA: 0x285DA84 Offset: 0x285DA84 VA: 0x285DA84
	|-Dictionary<uint, object>.Remove
	|
	|-RVA: 0x2861460 Offset: 0x2861460 VA: 0x2861460
	|-Dictionary<ValueTuple<object, int>, object>.Remove
	|
	|-RVA: 0x2864DDC Offset: 0x2864DDC VA: 0x2864DDC
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.Remove
	|
	|-RVA: 0x28689C8 Offset: 0x28689C8 VA: 0x28689C8
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.Remove
	|
	|-RVA: 0x286C7D4 Offset: 0x286C7D4 VA: 0x286C7D4
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.Remove
	|
	|-RVA: 0x28703E4 Offset: 0x28703E4 VA: 0x28703E4
	|-Dictionary<Vector3, Vector3>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 35
	public bool TryGetValue(TKey key, out TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CE4F0 Offset: 0x21CE4F0 VA: 0x21CE4F0
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.TryGetValue
	|
	|-RVA: 0x21D1F38 Offset: 0x21D1F38 VA: 0x21D1F38
	|-Dictionary<ChartItemIndex, BarChart.BarObject>.TryGetValue
	|-Dictionary<ChartItemIndex, object>.TryGetValue
	|
	|-RVA: 0x2731304 Offset: 0x2731304 VA: 0x2731304
	|-Dictionary<ChartDataItemBase, int>.TryGetValue
	|-Dictionary<CinemachineVirtualCameraBase, int>.TryGetValue
	|-Dictionary<ParameterExpression, int>.TryGetValue
	|-Dictionary<object, int>.TryGetValue
	|-Dictionary<string, int>.TryGetValue
	|
	|-RVA: 0x2832098 Offset: 0x2832098 VA: 0x2832098
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.TryGetValue
	|-Dictionary<DoubleVector3, KeyValuePair<string, string>>.TryGetValue
	|
	|-RVA: 0x27387EC Offset: 0x27387EC VA: 0x27387EC
	|-Dictionary<CinemachineVirtualCameraBase, CinemachineCore.UpdateStatus>.TryGetValue
	|-Dictionary<ICinemachineCamera, object>.TryGetValue
	|-Dictionary<FirebaseAuth, PhoneAuthProvider>.TryGetValue
	|-Dictionary<CType, NullableType>.TryGetValue
	|-Dictionary<CType, PointerType>.TryGetValue
	|-Dictionary<SYMTBL.Key, Symbol>.TryGetValue
	|-Dictionary<TypeParameterSymbol, TypeParameterType>.TryGetValue
	|-Dictionary<Name, ErrorType>.TryGetValue
	|-Dictionary<ObiDistanceField, ObiDistanceFieldHandle>.TryGetValue
	|-Dictionary<Action, LinkedListNode<Action>>.TryGetValue
	|-Dictionary<DataRow, DataRowView>.TryGetValue
	|-Dictionary<ParameterExpression, LocalVariable>.TryGetValue
	|-Dictionary<object, object>.TryGetValue
	|-Dictionary<Assembly, Type[]>.TryGetValue
	|-Dictionary<FieldInfo, Instruction>.TryGetValue
	|-Dictionary<string, BillboardText>.TryGetValue
	|-Dictionary<string, BaseScrollableCategoryData>.TryGetValue
	|-Dictionary<string, CanvasCandleChart.CategoryObject>.TryGetValue
	|-Dictionary<string, GraphChart.CategoryObject>.TryGetValue
	|-Dictionary<string, MixedSeriesData.CategoryChartView>.TryGetValue
	|-Dictionary<string, PieChart.PieObject>.TryGetValue
	|-Dictionary<string, ScrollableAxisChart>.TryGetValue
	|-Dictionary<string, ES2AutoSave>.TryGetValue
	|-Dictionary<string, ES2CachedFile>.TryGetValue
	|-Dictionary<string, FirebaseUser>.TryGetValue
	|-Dictionary<string, FirebaseApp>.TryGetValue
	|-Dictionary<string, SimpleCollator>.TryGetValue
	|-Dictionary<string, JToken>.TryGetValue
	|-Dictionary<string, TableMapping>.TryGetValue
	|-Dictionary<string, Dictionary<int, BillboardText>>.TryGetValue
	|-Dictionary<string, List<BillboardText>>.TryGetValue
	|-Dictionary<string, DataColumn>.TryGetValue
	|-Dictionary<string, CultureInfo>.TryGetValue
	|-Dictionary<string, HeaderInfo>.TryGetValue
	|-Dictionary<string, HttpHeaders.HeaderBucket>.TryGetValue
	|-Dictionary<string, WebConnectionGroup>.TryGetValue
	|-Dictionary<string, object>.TryGetValue
	|-Dictionary<string, string>.TryGetValue
	|-Dictionary<string, Tuple<Guid, string>>.TryGetValue
	|-Dictionary<string, UriParser>.TryGetValue
	|-Dictionary<string, DtdParser.UndeclaredNotation>.TryGetValue
	|-Dictionary<string, XmlSqlBinaryReader.NamespaceDecl>.TryGetValue
	|-Dictionary<string, GUIStyle>.TryGetValue
	|-Dictionary<string, Product>.TryGetValue
	|-Dictionary<IAsyncLocal, object>.TryGetValue
	|-Dictionary<Type, ES2Type>.TryGetValue
	|-Dictionary<Type, AttributeUsageAttribute>.TryGetValue
	|-Dictionary<Type, DelegateHelpers.TypeInfo>.TryGetValue
	|-Dictionary<Type, MonoCustomAttrs.AttributeInfo>.TryGetValue
	|-Dictionary<Type, object>.TryGetValue
	|-Dictionary<Type, TypeInformation>.TryGetValue
	|-Dictionary<Type, VolumeComponent>.TryGetValue
	|-Dictionary<Type, TrackBindingTypeAttribute>.TryGetValue
	|-Dictionary<Type, Transform>.TryGetValue
	|-Dictionary<XmlQualifiedName, SchemaAttDef>.TryGetValue
	|-Dictionary<XmlQualifiedName, SchemaElementDecl>.TryGetValue
	|-Dictionary<XmlQualifiedName, SchemaEntity>.TryGetValue
	|-Dictionary<XmlQualifiedName, XmlSchemaObject>.TryGetValue
	|-Dictionary<AnimationClip, List<CinemachineStateDrivenCamera.HashPair>>.TryGetValue
	|-Dictionary<Camera, HashSet<Action<RenderTargetIdentifier, CommandBuffer>>>.TryGetValue
	|-Dictionary<Canvas, IndexedSet<Graphic>>.TryGetValue
	|-Dictionary<EdgeCollider2D, ObiEdgeMeshHandle>.TryGetValue
	|-Dictionary<Font, HashSet<Text>>.TryGetValue
	|-Dictionary<Mesh, ObiTriangleMeshHandle>.TryGetValue
	|-Dictionary<TerrainData, ObiHeightFieldHandle>.TryGetValue
	|-Dictionary<Transform, UpdateTracker.UpdateStatus>.TryGetValue
	|-Dictionary<Transform, ES2AutoSave>.TryGetValue
	|
	|-RVA: 0x2835B2C Offset: 0x2835B2C VA: 0x2835B2C
	|-Dictionary<CompStatsInfo, object>.TryGetValue
	|
	|-RVA: 0x2839528 Offset: 0x2839528 VA: 0x2839528
	|-Dictionary<XPathNodeRef, XPathNodeRef>.TryGetValue
	|
	|-RVA: 0x283CFCC Offset: 0x283CFCC VA: 0x283CFCC
	|-Dictionary<BSYMMGR.TypeArrayKey, TypeArray>.TryGetValue
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.TryGetValue
	|
	|-RVA: 0x284099C Offset: 0x284099C VA: 0x284099C
	|-Dictionary<KeyPair<AggregateSymbol, Name>, AggregateType>.TryGetValue
	|-Dictionary<KeyPair<CType, Name>, ArrayType>.TryGetValue
	|-Dictionary<KeyPair<CType, Name>, ParameterModifierType>.TryGetValue
	|-Dictionary<KeyPair<object, object>, object>.TryGetValue
	|
	|-RVA: 0x28442A4 Offset: 0x28442A4 VA: 0x28442A4
	|-Dictionary<byte, CupWeekNumInfo>.TryGetValue
	|
	|-RVA: 0x2847CA4 Offset: 0x2847CA4 VA: 0x2847CA4
	|-Dictionary<byte, bool>.TryGetValue
	|
	|-RVA: 0x26E8DC8 Offset: 0x26E8DC8 VA: 0x26E8DC8
	|-Dictionary<byte, byte>.TryGetValue
	|
	|-RVA: 0x26EC6E0 Offset: 0x26EC6E0 VA: 0x26EC6E0
	|-Dictionary<byte, int>.TryGetValue
	|
	|-RVA: 0x26F0100 Offset: 0x26F0100 VA: 0x26F0100
	|-Dictionary<byte, object>.TryGetValue
	|
	|-RVA: 0x26F3988 Offset: 0x26F3988 VA: 0x26F3988
	|-Dictionary<byte, float>.TryGetValue
	|
	|-RVA: 0x26F73D8 Offset: 0x26F73D8 VA: 0x26F73D8
	|-Dictionary<KeyValuePair<object, object>, object>.TryGetValue
	|-Dictionary<KeyValuePair<Type, XmlRootAttribute>, XmlSerializer>.TryGetValue
	|
	|-RVA: 0x26FAD30 Offset: 0x26FAD30 VA: 0x26FAD30
	|-Dictionary<DateTime, int>.TryGetValue
	|
	|-RVA: 0x26FE75C Offset: 0x26FE75C VA: 0x26FE75C
	|-Dictionary<double, object>.TryGetValue
	|-Dictionary<double, string>.TryGetValue
	|
	|-RVA: 0x2702120 Offset: 0x2702120 VA: 0x2702120
	|-Dictionary<Guid, MonoTlsProvider>.TryGetValue
	|-Dictionary<Guid, object>.TryGetValue
	|
	|-RVA: 0x27860C0 Offset: 0x27860C0 VA: 0x27860C0
	|-Dictionary<short, Club>.TryGetValue
	|-Dictionary<short, IntValueCache>.TryGetValue
	|-Dictionary<short, ListInt>.TryGetValue
	|-Dictionary<short, PlayerSquad>.TryGetValue
	|-Dictionary<short, List<int>>.TryGetValue
	|-Dictionary<short, object>.TryGetValue
	|
	|-RVA: 0x27778E0 Offset: 0x27778E0 VA: 0x27778E0
	|-Dictionary<short, byte>.TryGetValue
	|
	|-RVA: 0x277B2C4 Offset: 0x277B2C4 VA: 0x277B2C4
	|-Dictionary<short, DateTime>.TryGetValue
	|
	|-RVA: 0x277ECC4 Offset: 0x277ECC4 VA: 0x277ECC4
	|-Dictionary<short, double>.TryGetValue
	|
	|-RVA: 0x2782690 Offset: 0x2782690 VA: 0x2782690
	|-Dictionary<short, short>.TryGetValue
	|
	|-RVA: 0x2789948 Offset: 0x2789948 VA: 0x2789948
	|-Dictionary<short, float>.TryGetValue
	|
	|-RVA: 0x275D6C0 Offset: 0x275D6C0 VA: 0x275D6C0
	|-Dictionary<int, BillboardText>.TryGetValue
	|-Dictionary<int, Future_Credential.Action>.TryGetValue
	|-Dictionary<int, Future_FetchProvidersResult.Action>.TryGetValue
	|-Dictionary<int, Future_SignInResult.Action>.TryGetValue
	|-Dictionary<int, Future_User.Action>.TryGetValue
	|-Dictionary<int, PhoneAuthProvider.PhoneAuthDelegates>.TryGetValue
	|-Dictionary<int, FutureString.Action>.TryGetValue
	|-Dictionary<int, FutureVoid.Action>.TryGetValue
	|-Dictionary<int, FreeAgent>.TryGetValue
	|-Dictionary<int, InjuredPlayer>.TryGetValue
	|-Dictionary<int, LeagueData>.TryGetValue
	|-Dictionary<int, PlayerCareerStats>.TryGetValue
	|-Dictionary<int, PlayerData>.TryGetValue
	|-Dictionary<int, PlayerShortlist>.TryGetValue
	|-Dictionary<int, List<WeakReference>>.TryGetValue
	|-Dictionary<int, List<Volume>>.TryGetValue
	|-Dictionary<int, Stack<RTHandle>>.TryGetValue
	|-Dictionary<int, CultureInfo>.TryGetValue
	|-Dictionary<int, object>.TryGetValue
	|-Dictionary<int, string>.TryGetValue
	|-Dictionary<int, ManualResetEvent>.TryGetValue
	|-Dictionary<int, TMP_ColorGradient>.TryGetValue
	|-Dictionary<int, TMP_FontAsset>.TryGetValue
	|-Dictionary<int, TMP_SpriteAsset>.TryGetValue
	|-Dictionary<int, TMP_Style>.TryGetValue
	|-Dictionary<int, PointerEventData>.TryGetValue
	|-Dictionary<int, TerrainUtility.TerrainMap>.TryGetValue
	|-Dictionary<int, GUILayoutUtility.LayoutCache>.TryGetValue
	|-Dictionary<int, GameObject>.TryGetValue
	|-Dictionary<int, Material>.TryGetValue
	|-Dictionary<int, RTHandle[]>.TryGetValue
	|
	|-RVA: 0x278D274 Offset: 0x278D274 VA: 0x278D274
	|-Dictionary<int, bool>.TryGetValue
	|
	|-RVA: 0x2790B7C Offset: 0x2790B7C VA: 0x2790B7C
	|-Dictionary<int, byte>.TryGetValue
	|
	|-RVA: 0x273CFFC Offset: 0x273CFFC VA: 0x273CFFC
	|-Dictionary<int, char>.TryGetValue
	|
	|-RVA: 0x2740984 Offset: 0x2740984 VA: 0x2740984
	|-Dictionary<int, KeyValuePair<object, float>>.TryGetValue
	|
	|-RVA: 0x274438C Offset: 0x274438C VA: 0x274438C
	|-Dictionary<int, DateTime>.TryGetValue
	|
	|-RVA: 0x2747D8C Offset: 0x2747D8C VA: 0x2747D8C
	|-Dictionary<int, double>.TryGetValue
	|
	|-RVA: 0x274B6B8 Offset: 0x274B6B8 VA: 0x274B6B8
	|-Dictionary<int, short>.TryGetValue
	|
	|-RVA: 0x274EFB4 Offset: 0x274EFB4 VA: 0x274EFB4
	|-Dictionary<int, int>.TryGetValue
	|
	|-RVA: 0x27528AC Offset: 0x27528AC VA: 0x27528AC
	|-Dictionary<int, Int32Enum>.TryGetValue
	|
	|-RVA: 0x275627C Offset: 0x275627C VA: 0x275627C
	|-Dictionary<int, long>.TryGetValue
	|
	|-RVA: 0x2759C78 Offset: 0x2759C78 VA: 0x2759C78
	|-Dictionary<int, IntPtr>.TryGetValue
	|
	|-RVA: 0x2760F48 Offset: 0x2760F48 VA: 0x2760F48
	|-Dictionary<int, float>.TryGetValue
	|
	|-RVA: 0x27649C4 Offset: 0x27649C4 VA: 0x27649C4
	|-Dictionary<int, Vector3>.TryGetValue
	|
	|-RVA: 0x2768348 Offset: 0x2768348 VA: 0x2768348
	|-Dictionary<Int32Enum, bool>.TryGetValue
	|-Dictionary<GraphicsFormat, bool>.TryGetValue
	|-Dictionary<RenderTextureFormat, bool>.TryGetValue
	|
	|-RVA: 0x276BD24 Offset: 0x276BD24 VA: 0x276BD24
	|-Dictionary<Int32Enum, double>.TryGetValue
	|
	|-RVA: 0x276F648 Offset: 0x276F648 VA: 0x276F648
	|-Dictionary<Int32Enum, int>.TryGetValue
	|
	|-RVA: 0x2772F40 Offset: 0x2772F40 VA: 0x2772F40
	|-Dictionary<Int32Enum, Int32Enum>.TryGetValue
	|
	|-RVA: 0x26509EC Offset: 0x26509EC VA: 0x26509EC
	|-Dictionary<Int32Enum, object>.TryGetValue
	|
	|-RVA: 0x2654274 Offset: 0x2654274 VA: 0x2654274
	|-Dictionary<Int32Enum, float>.TryGetValue
	|
	|-RVA: 0x2657C88 Offset: 0x2657C88 VA: 0x2657C88
	|-Dictionary<long, object>.TryGetValue
	|-Dictionary<long, TMP_GlyphPairAdjustmentRecord>.TryGetValue
	|-Dictionary<long, TMP_MaterialManager.FallbackMaterial>.TryGetValue
	|
	|-RVA: 0x265B60C Offset: 0x265B60C VA: 0x265B60C
	|-Dictionary<IntPtr, FirebaseAuth>.TryGetValue
	|-Dictionary<IntPtr, FirebaseApp>.TryGetValue
	|-Dictionary<IntPtr, object>.TryGetValue
	|
	|-RVA: 0x265F2B0 Offset: 0x265F2B0 VA: 0x265F2B0
	|-Dictionary<object, ES2Header>.TryGetValue
	|
	|-RVA: 0x26630A8 Offset: 0x26630A8 VA: 0x26630A8
	|-Dictionary<object, ES2Tag>.TryGetValue
	|-Dictionary<string, ES2Tag>.TryGetValue
	|
	|-RVA: 0x2666B84 Offset: 0x2666B84 VA: 0x2666B84
	|-Dictionary<object, XPathNodeRef>.TryGetValue
	|
	|-RVA: 0x266A7A4 Offset: 0x266A7A4 VA: 0x266A7A4
	|-Dictionary<object, SQLiteConnection.IndexInfo>.TryGetValue
	|-Dictionary<string, SQLiteConnection.IndexInfo>.TryGetValue
	|
	|-RVA: 0x271EF98 Offset: 0x271EF98 VA: 0x271EF98
	|-Dictionary<object, bool>.TryGetValue
	|-Dictionary<Tuple<Assembly, Assembly>, bool>.TryGetValue
	|
	|-RVA: 0x27229F0 Offset: 0x27229F0 VA: 0x27229F0
	|-Dictionary<object, byte>.TryGetValue
	|
	|-RVA: 0x2726400 Offset: 0x2726400 VA: 0x2726400
	|-Dictionary<object, Decimal>.TryGetValue
	|
	|-RVA: 0x2729E60 Offset: 0x2729E60 VA: 0x2729E60
	|-Dictionary<object, double>.TryGetValue
	|
	|-RVA: 0x272D8B0 Offset: 0x272D8B0 VA: 0x272D8B0
	|-Dictionary<object, short>.TryGetValue
	|
	|-RVA: 0x2734D58 Offset: 0x2734D58 VA: 0x2734D58
	|-Dictionary<object, Int32Enum>.TryGetValue
	|-Dictionary<Type, ReadType>.TryGetValue
	|-Dictionary<Type, PrimitiveTypeCode>.TryGetValue
	|
	|-RVA: 0x26A3F64 Offset: 0x26A3F64 VA: 0x26A3F64
	|-Dictionary<object, ResourceLocator>.TryGetValue
	|-Dictionary<string, ResourceLocator>.TryGetValue
	|
	|-RVA: 0x26A79C4 Offset: 0x26A79C4 VA: 0x26A79C4
	|-Dictionary<object, float>.TryGetValue
	|-Dictionary<Object, float>.TryGetValue
	|
	|-RVA: 0x26AB418 Offset: 0x26AB418 VA: 0x26AB418
	|-Dictionary<object, uint>.TryGetValue
	|
	|-RVA: 0x26AEE6C Offset: 0x26AEE6C VA: 0x26AEE6C
	|-Dictionary<object, UInt32Enum>.TryGetValue
	|-Dictionary<string, PredefinedType>.TryGetValue
	|
	|-RVA: 0x26B287C Offset: 0x26B287C VA: 0x26B287C
	|-Dictionary<object, Playable>.TryGetValue
	|-Dictionary<TrackAsset, Playable>.TryGetValue
	|
	|-RVA: 0x26B62A0 Offset: 0x26B62A0 VA: 0x26B62A0
	|-Dictionary<HandleRef, object>.TryGetValue
	|
	|-RVA: 0x26B9B40 Offset: 0x26B9B40 VA: 0x26B9B40
	|-Dictionary<float, int>.TryGetValue
	|
	|-RVA: 0x26BD43C Offset: 0x26BD43C VA: 0x26BD43C
	|-Dictionary<uint, int>.TryGetValue
	|
	|-RVA: 0x285DDF0 Offset: 0x285DDF0 VA: 0x285DDF0
	|-Dictionary<uint, object>.TryGetValue
	|-Dictionary<uint, TMP_Character>.TryGetValue
	|-Dictionary<uint, Glyph>.TryGetValue
	|
	|-RVA: 0x28617B4 Offset: 0x28617B4 VA: 0x28617B4
	|-Dictionary<ValueTuple<object, int>, object>.TryGetValue
	|-Dictionary<ValueTuple<Type, int>, Stack<object>>.TryGetValue
	|
	|-RVA: 0x2865148 Offset: 0x2865148 VA: 0x2865148
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.TryGetValue
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, Terrain>.TryGetValue
	|
	|-RVA: 0x2868D38 Offset: 0x2868D38 VA: 0x2868D38
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.TryGetValue
	|
	|-RVA: 0x286CB70 Offset: 0x286CB70 VA: 0x286CB70
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.TryGetValue
	|
	|-RVA: 0x2870758 Offset: 0x2870758 VA: 0x2870758
	|-Dictionary<Vector3, Vector3>.TryGetValue
	*/

	// RVA: -1 Offset: -1
	public bool TryAdd(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CE570 Offset: 0x21CE570 VA: 0x21CE570
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.TryAdd
	|
	|-RVA: 0x21D1FB8 Offset: 0x21D1FB8 VA: 0x21D1FB8
	|-Dictionary<ChartItemIndex, object>.TryAdd
	|
	|-RVA: 0x2832118 Offset: 0x2832118 VA: 0x2832118
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.TryAdd
	|
	|-RVA: 0x2835BAC Offset: 0x2835BAC VA: 0x2835BAC
	|-Dictionary<CompStatsInfo, object>.TryAdd
	|
	|-RVA: 0x28395A8 Offset: 0x28395A8 VA: 0x28395A8
	|-Dictionary<XPathNodeRef, XPathNodeRef>.TryAdd
	|
	|-RVA: 0x283D04C Offset: 0x283D04C VA: 0x283D04C
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.TryAdd
	|
	|-RVA: 0x2840A1C Offset: 0x2840A1C VA: 0x2840A1C
	|-Dictionary<KeyPair<object, object>, object>.TryAdd
	|
	|-RVA: 0x2844324 Offset: 0x2844324 VA: 0x2844324
	|-Dictionary<byte, CupWeekNumInfo>.TryAdd
	|
	|-RVA: 0x2847D24 Offset: 0x2847D24 VA: 0x2847D24
	|-Dictionary<byte, bool>.TryAdd
	|
	|-RVA: 0x26E8E48 Offset: 0x26E8E48 VA: 0x26E8E48
	|-Dictionary<byte, byte>.TryAdd
	|
	|-RVA: 0x26EC75C Offset: 0x26EC75C VA: 0x26EC75C
	|-Dictionary<byte, int>.TryAdd
	|
	|-RVA: 0x26F0180 Offset: 0x26F0180 VA: 0x26F0180
	|-Dictionary<byte, object>.TryAdd
	|
	|-RVA: 0x26F3A04 Offset: 0x26F3A04 VA: 0x26F3A04
	|-Dictionary<byte, float>.TryAdd
	|
	|-RVA: 0x26F7458 Offset: 0x26F7458 VA: 0x26F7458
	|-Dictionary<KeyValuePair<object, object>, object>.TryAdd
	|
	|-RVA: 0x26FADB0 Offset: 0x26FADB0 VA: 0x26FADB0
	|-Dictionary<DateTime, int>.TryAdd
	|
	|-RVA: 0x26FE7DC Offset: 0x26FE7DC VA: 0x26FE7DC
	|-Dictionary<double, object>.TryAdd
	|
	|-RVA: 0x27021A0 Offset: 0x27021A0 VA: 0x27021A0
	|-Dictionary<Guid, object>.TryAdd
	|
	|-RVA: 0x2777960 Offset: 0x2777960 VA: 0x2777960
	|-Dictionary<short, byte>.TryAdd
	|
	|-RVA: 0x277B344 Offset: 0x277B344 VA: 0x277B344
	|-Dictionary<short, DateTime>.TryAdd
	|
	|-RVA: 0x277ED44 Offset: 0x277ED44 VA: 0x277ED44
	|-Dictionary<short, double>.TryAdd
	|
	|-RVA: 0x2782710 Offset: 0x2782710 VA: 0x2782710
	|-Dictionary<short, short>.TryAdd
	|
	|-RVA: 0x2786140 Offset: 0x2786140 VA: 0x2786140
	|-Dictionary<short, object>.TryAdd
	|
	|-RVA: 0x27899C4 Offset: 0x27899C4 VA: 0x27899C4
	|-Dictionary<short, float>.TryAdd
	|
	|-RVA: 0x278D2F0 Offset: 0x278D2F0 VA: 0x278D2F0
	|-Dictionary<int, bool>.TryAdd
	|
	|-RVA: 0x2790BF8 Offset: 0x2790BF8 VA: 0x2790BF8
	|-Dictionary<int, byte>.TryAdd
	|
	|-RVA: 0x273D078 Offset: 0x273D078 VA: 0x273D078
	|-Dictionary<int, char>.TryAdd
	|
	|-RVA: 0x2740A04 Offset: 0x2740A04 VA: 0x2740A04
	|-Dictionary<int, KeyValuePair<object, float>>.TryAdd
	|
	|-RVA: 0x274440C Offset: 0x274440C VA: 0x274440C
	|-Dictionary<int, DateTime>.TryAdd
	|
	|-RVA: 0x2747E0C Offset: 0x2747E0C VA: 0x2747E0C
	|-Dictionary<int, double>.TryAdd
	|
	|-RVA: 0x274B734 Offset: 0x274B734 VA: 0x274B734
	|-Dictionary<int, short>.TryAdd
	|
	|-RVA: 0x274F030 Offset: 0x274F030 VA: 0x274F030
	|-Dictionary<int, int>.TryAdd
	|
	|-RVA: 0x2752928 Offset: 0x2752928 VA: 0x2752928
	|-Dictionary<int, Int32Enum>.TryAdd
	|
	|-RVA: 0x27562FC Offset: 0x27562FC VA: 0x27562FC
	|-Dictionary<int, long>.TryAdd
	|
	|-RVA: 0x2759CF8 Offset: 0x2759CF8 VA: 0x2759CF8
	|-Dictionary<int, IntPtr>.TryAdd
	|
	|-RVA: 0x275D740 Offset: 0x275D740 VA: 0x275D740
	|-Dictionary<int, object>.TryAdd
	|
	|-RVA: 0x2760FC4 Offset: 0x2760FC4 VA: 0x2760FC4
	|-Dictionary<int, float>.TryAdd
	|
	|-RVA: 0x2764A50 Offset: 0x2764A50 VA: 0x2764A50
	|-Dictionary<int, Vector3>.TryAdd
	|
	|-RVA: 0x27683C4 Offset: 0x27683C4 VA: 0x27683C4
	|-Dictionary<Int32Enum, bool>.TryAdd
	|
	|-RVA: 0x276BDA4 Offset: 0x276BDA4 VA: 0x276BDA4
	|-Dictionary<Int32Enum, double>.TryAdd
	|
	|-RVA: 0x276F6C4 Offset: 0x276F6C4 VA: 0x276F6C4
	|-Dictionary<Int32Enum, int>.TryAdd
	|
	|-RVA: 0x2772FBC Offset: 0x2772FBC VA: 0x2772FBC
	|-Dictionary<Int32Enum, Int32Enum>.TryAdd
	|
	|-RVA: 0x2650A6C Offset: 0x2650A6C VA: 0x2650A6C
	|-Dictionary<Int32Enum, object>.TryAdd
	|
	|-RVA: 0x26542F0 Offset: 0x26542F0 VA: 0x26542F0
	|-Dictionary<Int32Enum, float>.TryAdd
	|
	|-RVA: 0x2657D08 Offset: 0x2657D08 VA: 0x2657D08
	|-Dictionary<long, object>.TryAdd
	|
	|-RVA: 0x265B68C Offset: 0x265B68C VA: 0x265B68C
	|-Dictionary<IntPtr, object>.TryAdd
	|
	|-RVA: 0x265F33C Offset: 0x265F33C VA: 0x265F33C
	|-Dictionary<object, ES2Header>.TryAdd
	|
	|-RVA: 0x2663138 Offset: 0x2663138 VA: 0x2663138
	|-Dictionary<object, ES2Tag>.TryAdd
	|
	|-RVA: 0x2666C04 Offset: 0x2666C04 VA: 0x2666C04
	|-Dictionary<object, XPathNodeRef>.TryAdd
	|
	|-RVA: 0x266A828 Offset: 0x266A828 VA: 0x266A828
	|-Dictionary<object, SQLiteConnection.IndexInfo>.TryAdd
	|
	|-RVA: 0x271F018 Offset: 0x271F018 VA: 0x271F018
	|-Dictionary<object, bool>.TryAdd
	|
	|-RVA: 0x2722A70 Offset: 0x2722A70 VA: 0x2722A70
	|-Dictionary<object, byte>.TryAdd
	|
	|-RVA: 0x2726480 Offset: 0x2726480 VA: 0x2726480
	|-Dictionary<object, Decimal>.TryAdd
	|
	|-RVA: 0x2729EE0 Offset: 0x2729EE0 VA: 0x2729EE0
	|-Dictionary<object, double>.TryAdd
	|
	|-RVA: 0x272D930 Offset: 0x272D930 VA: 0x272D930
	|-Dictionary<object, short>.TryAdd
	|
	|-RVA: 0x2731384 Offset: 0x2731384 VA: 0x2731384
	|-Dictionary<object, int>.TryAdd
	|-Dictionary<string, int>.TryAdd
	|
	|-RVA: 0x2734DD8 Offset: 0x2734DD8 VA: 0x2734DD8
	|-Dictionary<object, Int32Enum>.TryAdd
	|
	|-RVA: 0x273886C Offset: 0x273886C VA: 0x273886C
	|-Dictionary<object, object>.TryAdd
	|
	|-RVA: 0x26A3FE4 Offset: 0x26A3FE4 VA: 0x26A3FE4
	|-Dictionary<object, ResourceLocator>.TryAdd
	|
	|-RVA: 0x26A7A44 Offset: 0x26A7A44 VA: 0x26A7A44
	|-Dictionary<object, float>.TryAdd
	|
	|-RVA: 0x26AB498 Offset: 0x26AB498 VA: 0x26AB498
	|-Dictionary<object, uint>.TryAdd
	|
	|-RVA: 0x26AEEEC Offset: 0x26AEEEC VA: 0x26AEEEC
	|-Dictionary<object, UInt32Enum>.TryAdd
	|
	|-RVA: 0x26B28FC Offset: 0x26B28FC VA: 0x26B28FC
	|-Dictionary<object, Playable>.TryAdd
	|
	|-RVA: 0x26B6320 Offset: 0x26B6320 VA: 0x26B6320
	|-Dictionary<HandleRef, object>.TryAdd
	|
	|-RVA: 0x26B9BBC Offset: 0x26B9BBC VA: 0x26B9BBC
	|-Dictionary<float, int>.TryAdd
	|
	|-RVA: 0x26BD4B8 Offset: 0x26BD4B8 VA: 0x26BD4B8
	|-Dictionary<uint, int>.TryAdd
	|
	|-RVA: 0x285DE70 Offset: 0x285DE70 VA: 0x285DE70
	|-Dictionary<uint, object>.TryAdd
	|
	|-RVA: 0x2861834 Offset: 0x2861834 VA: 0x2861834
	|-Dictionary<ValueTuple<object, int>, object>.TryAdd
	|
	|-RVA: 0x28651C8 Offset: 0x28651C8 VA: 0x28651C8
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.TryAdd
	|
	|-RVA: 0x2868DC4 Offset: 0x2868DC4 VA: 0x2868DC4
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.TryAdd
	|
	|-RVA: 0x286CBFC Offset: 0x286CBFC VA: 0x286CBFC
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.TryAdd
	|
	|-RVA: 0x28707E4 Offset: 0x28707E4 VA: 0x28707E4
	|-Dictionary<Vector3, Vector3>.TryAdd
	*/

	// RVA: -1 Offset: -1 Slot: 13
	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CE598 Offset: 0x21CE598 VA: 0x21CE598
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x21D1FE0 Offset: 0x21D1FE0 VA: 0x21D1FE0
	|-Dictionary<ChartItemIndex, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x2832140 Offset: 0x2832140 VA: 0x2832140
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x2835BD4 Offset: 0x2835BD4 VA: 0x2835BD4
	|-Dictionary<CompStatsInfo, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x28395D0 Offset: 0x28395D0 VA: 0x28395D0
	|-Dictionary<XPathNodeRef, XPathNodeRef>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x283D074 Offset: 0x283D074 VA: 0x283D074
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x2840A44 Offset: 0x2840A44 VA: 0x2840A44
	|-Dictionary<KeyPair<object, object>, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x284434C Offset: 0x284434C VA: 0x284434C
	|-Dictionary<byte, CupWeekNumInfo>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x2847D50 Offset: 0x2847D50 VA: 0x2847D50
	|-Dictionary<byte, bool>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x26E8E70 Offset: 0x26E8E70 VA: 0x26E8E70
	|-Dictionary<byte, byte>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x26EC784 Offset: 0x26EC784 VA: 0x26EC784
	|-Dictionary<byte, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x26F01A8 Offset: 0x26F01A8 VA: 0x26F01A8
	|-Dictionary<byte, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x26F3A2C Offset: 0x26F3A2C VA: 0x26F3A2C
	|-Dictionary<byte, float>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x26F7480 Offset: 0x26F7480 VA: 0x26F7480
	|-Dictionary<KeyValuePair<object, object>, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x26FADD8 Offset: 0x26FADD8 VA: 0x26FADD8
	|-Dictionary<DateTime, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x26FE804 Offset: 0x26FE804 VA: 0x26FE804
	|-Dictionary<double, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x27021C8 Offset: 0x27021C8 VA: 0x27021C8
	|-Dictionary<Guid, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x2777988 Offset: 0x2777988 VA: 0x2777988
	|-Dictionary<short, byte>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x277B36C Offset: 0x277B36C VA: 0x277B36C
	|-Dictionary<short, DateTime>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x277ED6C Offset: 0x277ED6C VA: 0x277ED6C
	|-Dictionary<short, double>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x2782738 Offset: 0x2782738 VA: 0x2782738
	|-Dictionary<short, short>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x2786168 Offset: 0x2786168 VA: 0x2786168
	|-Dictionary<short, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x27899EC Offset: 0x27899EC VA: 0x27899EC
	|-Dictionary<short, float>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x278D31C Offset: 0x278D31C VA: 0x278D31C
	|-Dictionary<int, bool>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x2790C20 Offset: 0x2790C20 VA: 0x2790C20
	|-Dictionary<int, byte>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x273D0A0 Offset: 0x273D0A0 VA: 0x273D0A0
	|-Dictionary<int, char>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x2740A2C Offset: 0x2740A2C VA: 0x2740A2C
	|-Dictionary<int, KeyValuePair<object, float>>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x2744434 Offset: 0x2744434 VA: 0x2744434
	|-Dictionary<int, DateTime>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x2747E34 Offset: 0x2747E34 VA: 0x2747E34
	|-Dictionary<int, double>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x274B75C Offset: 0x274B75C VA: 0x274B75C
	|-Dictionary<int, short>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x274F058 Offset: 0x274F058 VA: 0x274F058
	|-Dictionary<int, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x2752950 Offset: 0x2752950 VA: 0x2752950
	|-Dictionary<int, Int32Enum>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x2756324 Offset: 0x2756324 VA: 0x2756324
	|-Dictionary<int, long>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x2759D20 Offset: 0x2759D20 VA: 0x2759D20
	|-Dictionary<int, IntPtr>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x275D768 Offset: 0x275D768 VA: 0x275D768
	|-Dictionary<int, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|-Dictionary<int, TerrainUtility.TerrainMap>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x2760FEC Offset: 0x2760FEC VA: 0x2760FEC
	|-Dictionary<int, float>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x2764A78 Offset: 0x2764A78 VA: 0x2764A78
	|-Dictionary<int, Vector3>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x27683F0 Offset: 0x27683F0 VA: 0x27683F0
	|-Dictionary<Int32Enum, bool>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x276BDCC Offset: 0x276BDCC VA: 0x276BDCC
	|-Dictionary<Int32Enum, double>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x276F6EC Offset: 0x276F6EC VA: 0x276F6EC
	|-Dictionary<Int32Enum, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x2772FE4 Offset: 0x2772FE4 VA: 0x2772FE4
	|-Dictionary<Int32Enum, Int32Enum>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x2650A94 Offset: 0x2650A94 VA: 0x2650A94
	|-Dictionary<Int32Enum, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x2654318 Offset: 0x2654318 VA: 0x2654318
	|-Dictionary<Int32Enum, float>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x2657D30 Offset: 0x2657D30 VA: 0x2657D30
	|-Dictionary<long, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x265B6B4 Offset: 0x265B6B4 VA: 0x265B6B4
	|-Dictionary<IntPtr, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x265F3A0 Offset: 0x265F3A0 VA: 0x265F3A0
	|-Dictionary<object, ES2Header>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x266319C Offset: 0x266319C VA: 0x266319C
	|-Dictionary<object, ES2Tag>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x2666C2C Offset: 0x2666C2C VA: 0x2666C2C
	|-Dictionary<object, XPathNodeRef>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x266A87C Offset: 0x266A87C VA: 0x266A87C
	|-Dictionary<object, SQLiteConnection.IndexInfo>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x271F044 Offset: 0x271F044 VA: 0x271F044
	|-Dictionary<object, bool>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x2722A98 Offset: 0x2722A98 VA: 0x2722A98
	|-Dictionary<object, byte>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x27264A8 Offset: 0x27264A8 VA: 0x27264A8
	|-Dictionary<object, Decimal>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x2729F08 Offset: 0x2729F08 VA: 0x2729F08
	|-Dictionary<object, double>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x272D958 Offset: 0x272D958 VA: 0x272D958
	|-Dictionary<object, short>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x27313AC Offset: 0x27313AC VA: 0x27313AC
	|-Dictionary<object, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x2734E00 Offset: 0x2734E00 VA: 0x2734E00
	|-Dictionary<object, Int32Enum>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x2738894 Offset: 0x2738894 VA: 0x2738894
	|-Dictionary<object, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x26A400C Offset: 0x26A400C VA: 0x26A400C
	|-Dictionary<object, ResourceLocator>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x26A7A6C Offset: 0x26A7A6C VA: 0x26A7A6C
	|-Dictionary<object, float>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x26AB4C0 Offset: 0x26AB4C0 VA: 0x26AB4C0
	|-Dictionary<object, uint>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x26AEF14 Offset: 0x26AEF14 VA: 0x26AEF14
	|-Dictionary<object, UInt32Enum>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x26B2924 Offset: 0x26B2924 VA: 0x26B2924
	|-Dictionary<object, Playable>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x26B6348 Offset: 0x26B6348 VA: 0x26B6348
	|-Dictionary<HandleRef, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x26B9BE4 Offset: 0x26B9BE4 VA: 0x26B9BE4
	|-Dictionary<float, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x26BD4E0 Offset: 0x26BD4E0 VA: 0x26BD4E0
	|-Dictionary<uint, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x285DE98 Offset: 0x285DE98 VA: 0x285DE98
	|-Dictionary<uint, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x286185C Offset: 0x286185C VA: 0x286185C
	|-Dictionary<ValueTuple<object, int>, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x28651F0 Offset: 0x28651F0 VA: 0x28651F0
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x2868E28 Offset: 0x2868E28 VA: 0x2868E28
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x286CC60 Offset: 0x286CC60 VA: 0x286CC60
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x287080C Offset: 0x287080C VA: 0x287080C
	|-Dictionary<Vector3, Vector3>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 17
	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CE5A0 Offset: 0x21CE5A0 VA: 0x21CE5A0
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x21D1FE8 Offset: 0x21D1FE8 VA: 0x21D1FE8
	|-Dictionary<ChartItemIndex, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x2832148 Offset: 0x2832148 VA: 0x2832148
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x2835BDC Offset: 0x2835BDC VA: 0x2835BDC
	|-Dictionary<CompStatsInfo, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x28395D8 Offset: 0x28395D8 VA: 0x28395D8
	|-Dictionary<XPathNodeRef, XPathNodeRef>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x283D07C Offset: 0x283D07C VA: 0x283D07C
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x2840A4C Offset: 0x2840A4C VA: 0x2840A4C
	|-Dictionary<KeyPair<object, object>, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x2844354 Offset: 0x2844354 VA: 0x2844354
	|-Dictionary<byte, CupWeekNumInfo>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x2847D58 Offset: 0x2847D58 VA: 0x2847D58
	|-Dictionary<byte, bool>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x26E8E78 Offset: 0x26E8E78 VA: 0x26E8E78
	|-Dictionary<byte, byte>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x26EC78C Offset: 0x26EC78C VA: 0x26EC78C
	|-Dictionary<byte, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x26F01B0 Offset: 0x26F01B0 VA: 0x26F01B0
	|-Dictionary<byte, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x26F3A34 Offset: 0x26F3A34 VA: 0x26F3A34
	|-Dictionary<byte, float>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x26F7488 Offset: 0x26F7488 VA: 0x26F7488
	|-Dictionary<KeyValuePair<object, object>, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x26FADE0 Offset: 0x26FADE0 VA: 0x26FADE0
	|-Dictionary<DateTime, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x26FE80C Offset: 0x26FE80C VA: 0x26FE80C
	|-Dictionary<double, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x27021D0 Offset: 0x27021D0 VA: 0x27021D0
	|-Dictionary<Guid, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x2777990 Offset: 0x2777990 VA: 0x2777990
	|-Dictionary<short, byte>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x277B374 Offset: 0x277B374 VA: 0x277B374
	|-Dictionary<short, DateTime>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x277ED74 Offset: 0x277ED74 VA: 0x277ED74
	|-Dictionary<short, double>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x2782740 Offset: 0x2782740 VA: 0x2782740
	|-Dictionary<short, short>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x2786170 Offset: 0x2786170 VA: 0x2786170
	|-Dictionary<short, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x27899F4 Offset: 0x27899F4 VA: 0x27899F4
	|-Dictionary<short, float>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x278D324 Offset: 0x278D324 VA: 0x278D324
	|-Dictionary<int, bool>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x2790C28 Offset: 0x2790C28 VA: 0x2790C28
	|-Dictionary<int, byte>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x273D0A8 Offset: 0x273D0A8 VA: 0x273D0A8
	|-Dictionary<int, char>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x2740A34 Offset: 0x2740A34 VA: 0x2740A34
	|-Dictionary<int, KeyValuePair<object, float>>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x274443C Offset: 0x274443C VA: 0x274443C
	|-Dictionary<int, DateTime>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x2747E3C Offset: 0x2747E3C VA: 0x2747E3C
	|-Dictionary<int, double>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x274B764 Offset: 0x274B764 VA: 0x274B764
	|-Dictionary<int, short>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x274F060 Offset: 0x274F060 VA: 0x274F060
	|-Dictionary<int, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x2752958 Offset: 0x2752958 VA: 0x2752958
	|-Dictionary<int, Int32Enum>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x275632C Offset: 0x275632C VA: 0x275632C
	|-Dictionary<int, long>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x2759D28 Offset: 0x2759D28 VA: 0x2759D28
	|-Dictionary<int, IntPtr>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x275D770 Offset: 0x275D770 VA: 0x275D770
	|-Dictionary<int, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|-Dictionary<int, TerrainUtility.TerrainMap>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x2760FF4 Offset: 0x2760FF4 VA: 0x2760FF4
	|-Dictionary<int, float>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x2764A80 Offset: 0x2764A80 VA: 0x2764A80
	|-Dictionary<int, Vector3>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x27683F8 Offset: 0x27683F8 VA: 0x27683F8
	|-Dictionary<Int32Enum, bool>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x276BDD4 Offset: 0x276BDD4 VA: 0x276BDD4
	|-Dictionary<Int32Enum, double>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x276F6F4 Offset: 0x276F6F4 VA: 0x276F6F4
	|-Dictionary<Int32Enum, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x2772FEC Offset: 0x2772FEC VA: 0x2772FEC
	|-Dictionary<Int32Enum, Int32Enum>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x2650A9C Offset: 0x2650A9C VA: 0x2650A9C
	|-Dictionary<Int32Enum, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x2654320 Offset: 0x2654320 VA: 0x2654320
	|-Dictionary<Int32Enum, float>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x2657D38 Offset: 0x2657D38 VA: 0x2657D38
	|-Dictionary<long, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x265B6BC Offset: 0x265B6BC VA: 0x265B6BC
	|-Dictionary<IntPtr, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x265F3A8 Offset: 0x265F3A8 VA: 0x265F3A8
	|-Dictionary<object, ES2Header>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x26631A4 Offset: 0x26631A4 VA: 0x26631A4
	|-Dictionary<object, ES2Tag>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x2666C34 Offset: 0x2666C34 VA: 0x2666C34
	|-Dictionary<object, XPathNodeRef>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x266A884 Offset: 0x266A884 VA: 0x266A884
	|-Dictionary<object, SQLiteConnection.IndexInfo>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x271F04C Offset: 0x271F04C VA: 0x271F04C
	|-Dictionary<object, bool>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x2722AA0 Offset: 0x2722AA0 VA: 0x2722AA0
	|-Dictionary<object, byte>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x27264B0 Offset: 0x27264B0 VA: 0x27264B0
	|-Dictionary<object, Decimal>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x2729F10 Offset: 0x2729F10 VA: 0x2729F10
	|-Dictionary<object, double>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x272D960 Offset: 0x272D960 VA: 0x272D960
	|-Dictionary<object, short>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x27313B4 Offset: 0x27313B4 VA: 0x27313B4
	|-Dictionary<object, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x2734E08 Offset: 0x2734E08 VA: 0x2734E08
	|-Dictionary<object, Int32Enum>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x273889C Offset: 0x273889C VA: 0x273889C
	|-Dictionary<object, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x26A4014 Offset: 0x26A4014 VA: 0x26A4014
	|-Dictionary<object, ResourceLocator>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x26A7A74 Offset: 0x26A7A74 VA: 0x26A7A74
	|-Dictionary<object, float>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x26AB4C8 Offset: 0x26AB4C8 VA: 0x26AB4C8
	|-Dictionary<object, uint>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x26AEF1C Offset: 0x26AEF1C VA: 0x26AEF1C
	|-Dictionary<object, UInt32Enum>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x26B292C Offset: 0x26B292C VA: 0x26B292C
	|-Dictionary<object, Playable>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x26B6350 Offset: 0x26B6350 VA: 0x26B6350
	|-Dictionary<HandleRef, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x26B9BEC Offset: 0x26B9BEC VA: 0x26B9BEC
	|-Dictionary<float, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x26BD4E8 Offset: 0x26BD4E8 VA: 0x26BD4E8
	|-Dictionary<uint, int>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x285DEA0 Offset: 0x285DEA0 VA: 0x285DEA0
	|-Dictionary<uint, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x2861864 Offset: 0x2861864 VA: 0x2861864
	|-Dictionary<ValueTuple<object, int>, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x28651F8 Offset: 0x28651F8 VA: 0x28651F8
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x2868E30 Offset: 0x2868E30 VA: 0x2868E30
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x286CC68 Offset: 0x286CC68 VA: 0x286CC68
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x2870814 Offset: 0x2870814 VA: 0x2870814
	|-Dictionary<Vector3, Vector3>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 31
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CE5C4 Offset: 0x21CE5C4 VA: 0x21CE5C4
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x21D200C Offset: 0x21D200C VA: 0x21D200C
	|-Dictionary<ChartItemIndex, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x283216C Offset: 0x283216C VA: 0x283216C
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2835C00 Offset: 0x2835C00 VA: 0x2835C00
	|-Dictionary<CompStatsInfo, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x28395FC Offset: 0x28395FC VA: 0x28395FC
	|-Dictionary<XPathNodeRef, XPathNodeRef>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x283D0A0 Offset: 0x283D0A0 VA: 0x283D0A0
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2840A70 Offset: 0x2840A70 VA: 0x2840A70
	|-Dictionary<KeyPair<object, object>, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2844378 Offset: 0x2844378 VA: 0x2844378
	|-Dictionary<byte, CupWeekNumInfo>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2847D7C Offset: 0x2847D7C VA: 0x2847D7C
	|-Dictionary<byte, bool>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x26E8E9C Offset: 0x26E8E9C VA: 0x26E8E9C
	|-Dictionary<byte, byte>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x26EC7B0 Offset: 0x26EC7B0 VA: 0x26EC7B0
	|-Dictionary<byte, int>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x26F01D4 Offset: 0x26F01D4 VA: 0x26F01D4
	|-Dictionary<byte, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x26F3A58 Offset: 0x26F3A58 VA: 0x26F3A58
	|-Dictionary<byte, float>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x26F74AC Offset: 0x26F74AC VA: 0x26F74AC
	|-Dictionary<KeyValuePair<object, object>, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x26FAE04 Offset: 0x26FAE04 VA: 0x26FAE04
	|-Dictionary<DateTime, int>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x26FE830 Offset: 0x26FE830 VA: 0x26FE830
	|-Dictionary<double, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x27021F4 Offset: 0x27021F4 VA: 0x27021F4
	|-Dictionary<Guid, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x27779B4 Offset: 0x27779B4 VA: 0x27779B4
	|-Dictionary<short, byte>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x277B398 Offset: 0x277B398 VA: 0x277B398
	|-Dictionary<short, DateTime>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x277ED98 Offset: 0x277ED98 VA: 0x277ED98
	|-Dictionary<short, double>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2782764 Offset: 0x2782764 VA: 0x2782764
	|-Dictionary<short, short>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2786194 Offset: 0x2786194 VA: 0x2786194
	|-Dictionary<short, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2789A18 Offset: 0x2789A18 VA: 0x2789A18
	|-Dictionary<short, float>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x278D348 Offset: 0x278D348 VA: 0x278D348
	|-Dictionary<int, bool>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2790C4C Offset: 0x2790C4C VA: 0x2790C4C
	|-Dictionary<int, byte>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x273D0CC Offset: 0x273D0CC VA: 0x273D0CC
	|-Dictionary<int, char>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2740A58 Offset: 0x2740A58 VA: 0x2740A58
	|-Dictionary<int, KeyValuePair<object, float>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2744460 Offset: 0x2744460 VA: 0x2744460
	|-Dictionary<int, DateTime>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2747E60 Offset: 0x2747E60 VA: 0x2747E60
	|-Dictionary<int, double>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x274B788 Offset: 0x274B788 VA: 0x274B788
	|-Dictionary<int, short>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x274F084 Offset: 0x274F084 VA: 0x274F084
	|-Dictionary<int, int>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x275297C Offset: 0x275297C VA: 0x275297C
	|-Dictionary<int, Int32Enum>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2756350 Offset: 0x2756350 VA: 0x2756350
	|-Dictionary<int, long>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2759D4C Offset: 0x2759D4C VA: 0x2759D4C
	|-Dictionary<int, IntPtr>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x275D794 Offset: 0x275D794 VA: 0x275D794
	|-Dictionary<int, object>.System.Collections.ICollection.CopyTo
	|-Dictionary<int, TerrainUtility.TerrainMap>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2761018 Offset: 0x2761018 VA: 0x2761018
	|-Dictionary<int, float>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2764AA4 Offset: 0x2764AA4 VA: 0x2764AA4
	|-Dictionary<int, Vector3>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x276841C Offset: 0x276841C VA: 0x276841C
	|-Dictionary<Int32Enum, bool>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x276BDF8 Offset: 0x276BDF8 VA: 0x276BDF8
	|-Dictionary<Int32Enum, double>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x276F718 Offset: 0x276F718 VA: 0x276F718
	|-Dictionary<Int32Enum, int>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2773010 Offset: 0x2773010 VA: 0x2773010
	|-Dictionary<Int32Enum, Int32Enum>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2650AC0 Offset: 0x2650AC0 VA: 0x2650AC0
	|-Dictionary<Int32Enum, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2654344 Offset: 0x2654344 VA: 0x2654344
	|-Dictionary<Int32Enum, float>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2657D5C Offset: 0x2657D5C VA: 0x2657D5C
	|-Dictionary<long, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x265B6E0 Offset: 0x265B6E0 VA: 0x265B6E0
	|-Dictionary<IntPtr, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x265F3CC Offset: 0x265F3CC VA: 0x265F3CC
	|-Dictionary<object, ES2Header>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x26631C8 Offset: 0x26631C8 VA: 0x26631C8
	|-Dictionary<object, ES2Tag>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2666C58 Offset: 0x2666C58 VA: 0x2666C58
	|-Dictionary<object, XPathNodeRef>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x266A8A8 Offset: 0x266A8A8 VA: 0x266A8A8
	|-Dictionary<object, SQLiteConnection.IndexInfo>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x271F070 Offset: 0x271F070 VA: 0x271F070
	|-Dictionary<object, bool>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2722AC4 Offset: 0x2722AC4 VA: 0x2722AC4
	|-Dictionary<object, byte>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x27264D4 Offset: 0x27264D4 VA: 0x27264D4
	|-Dictionary<object, Decimal>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2729F34 Offset: 0x2729F34 VA: 0x2729F34
	|-Dictionary<object, double>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x272D984 Offset: 0x272D984 VA: 0x272D984
	|-Dictionary<object, short>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x27313D8 Offset: 0x27313D8 VA: 0x27313D8
	|-Dictionary<object, int>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2734E2C Offset: 0x2734E2C VA: 0x2734E2C
	|-Dictionary<object, Int32Enum>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x27388C0 Offset: 0x27388C0 VA: 0x27388C0
	|-Dictionary<object, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x26A4038 Offset: 0x26A4038 VA: 0x26A4038
	|-Dictionary<object, ResourceLocator>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x26A7A98 Offset: 0x26A7A98 VA: 0x26A7A98
	|-Dictionary<object, float>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x26AB4EC Offset: 0x26AB4EC VA: 0x26AB4EC
	|-Dictionary<object, uint>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x26AEF40 Offset: 0x26AEF40 VA: 0x26AEF40
	|-Dictionary<object, UInt32Enum>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x26B2950 Offset: 0x26B2950 VA: 0x26B2950
	|-Dictionary<object, Playable>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x26B6374 Offset: 0x26B6374 VA: 0x26B6374
	|-Dictionary<HandleRef, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x26B9C10 Offset: 0x26B9C10 VA: 0x26B9C10
	|-Dictionary<float, int>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x26BD50C Offset: 0x26BD50C VA: 0x26BD50C
	|-Dictionary<uint, int>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x285DEC4 Offset: 0x285DEC4 VA: 0x285DEC4
	|-Dictionary<uint, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2861888 Offset: 0x2861888 VA: 0x2861888
	|-Dictionary<ValueTuple<object, int>, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x286521C Offset: 0x286521C VA: 0x286521C
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2868E54 Offset: 0x2868E54 VA: 0x2868E54
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x286CC8C Offset: 0x286CC8C VA: 0x286CC8C
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2870838 Offset: 0x2870838 VA: 0x2870838
	|-Dictionary<Vector3, Vector3>.System.Collections.ICollection.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 20
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CEB18 Offset: 0x21CEB18 VA: 0x21CEB18
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x21D2510 Offset: 0x21D2510 VA: 0x21D2510
	|-Dictionary<ChartItemIndex, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x28326D8 Offset: 0x28326D8 VA: 0x28326D8
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2836104 Offset: 0x2836104 VA: 0x2836104
	|-Dictionary<CompStatsInfo, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2839B48 Offset: 0x2839B48 VA: 0x2839B48
	|-Dictionary<XPathNodeRef, XPathNodeRef>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x283D5B4 Offset: 0x283D5B4 VA: 0x283D5B4
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2840F84 Offset: 0x2840F84 VA: 0x2840F84
	|-Dictionary<KeyPair<object, object>, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x28448CC Offset: 0x28448CC VA: 0x28448CC
	|-Dictionary<byte, CupWeekNumInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x28482C4 Offset: 0x28482C4 VA: 0x28482C4
	|-Dictionary<byte, bool>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x26E93E4 Offset: 0x26E93E4 VA: 0x26E93E4
	|-Dictionary<byte, byte>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x26ECCF8 Offset: 0x26ECCF8 VA: 0x26ECCF8
	|-Dictionary<byte, int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x26F06DC Offset: 0x26F06DC VA: 0x26F06DC
	|-Dictionary<byte, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x26F3FA0 Offset: 0x26F3FA0 VA: 0x26F3FA0
	|-Dictionary<byte, float>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x26F79C0 Offset: 0x26F79C0 VA: 0x26F79C0
	|-Dictionary<KeyValuePair<object, object>, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x26FB34C Offset: 0x26FB34C VA: 0x26FB34C
	|-Dictionary<DateTime, int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x26FED38 Offset: 0x26FED38 VA: 0x26FED38
	|-Dictionary<double, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2702708 Offset: 0x2702708 VA: 0x2702708
	|-Dictionary<Guid, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2777EFC Offset: 0x2777EFC VA: 0x2777EFC
	|-Dictionary<short, byte>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x277B8E0 Offset: 0x277B8E0 VA: 0x277B8E0
	|-Dictionary<short, DateTime>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x277F2E0 Offset: 0x277F2E0 VA: 0x277F2E0
	|-Dictionary<short, double>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2782CAC Offset: 0x2782CAC VA: 0x2782CAC
	|-Dictionary<short, short>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x278669C Offset: 0x278669C VA: 0x278669C
	|-Dictionary<short, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2789F60 Offset: 0x2789F60 VA: 0x2789F60
	|-Dictionary<short, float>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x278D890 Offset: 0x278D890 VA: 0x278D890
	|-Dictionary<int, bool>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2791194 Offset: 0x2791194 VA: 0x2791194
	|-Dictionary<int, byte>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x273D614 Offset: 0x273D614 VA: 0x273D614
	|-Dictionary<int, char>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2740FAC Offset: 0x2740FAC VA: 0x2740FAC
	|-Dictionary<int, KeyValuePair<object, float>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x27449A8 Offset: 0x27449A8 VA: 0x27449A8
	|-Dictionary<int, DateTime>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x27483A8 Offset: 0x27483A8 VA: 0x27483A8
	|-Dictionary<int, double>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x274BCD0 Offset: 0x274BCD0 VA: 0x274BCD0
	|-Dictionary<int, short>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x274F5C8 Offset: 0x274F5C8 VA: 0x274F5C8
	|-Dictionary<int, int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2752EC0 Offset: 0x2752EC0 VA: 0x2752EC0
	|-Dictionary<int, Int32Enum>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2756898 Offset: 0x2756898 VA: 0x2756898
	|-Dictionary<int, long>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x275A294 Offset: 0x275A294 VA: 0x275A294
	|-Dictionary<int, IntPtr>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x275DC9C Offset: 0x275DC9C VA: 0x275DC9C
	|-Dictionary<int, object>.System.Collections.IEnumerable.GetEnumerator
	|-Dictionary<int, TerrainUtility.TerrainMap>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2761560 Offset: 0x2761560 VA: 0x2761560
	|-Dictionary<int, float>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2764FF8 Offset: 0x2764FF8 VA: 0x2764FF8
	|-Dictionary<int, Vector3>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2768964 Offset: 0x2768964 VA: 0x2768964
	|-Dictionary<Int32Enum, bool>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x276C340 Offset: 0x276C340 VA: 0x276C340
	|-Dictionary<Int32Enum, double>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x276FC5C Offset: 0x276FC5C VA: 0x276FC5C
	|-Dictionary<Int32Enum, int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2773554 Offset: 0x2773554 VA: 0x2773554
	|-Dictionary<Int32Enum, Int32Enum>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2650FC8 Offset: 0x2650FC8 VA: 0x2650FC8
	|-Dictionary<Int32Enum, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x265488C Offset: 0x265488C VA: 0x265488C
	|-Dictionary<Int32Enum, float>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2658260 Offset: 0x2658260 VA: 0x2658260
	|-Dictionary<long, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x265BBE4 Offset: 0x265BBE4 VA: 0x265BBE4
	|-Dictionary<IntPtr, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x265F904 Offset: 0x265F904 VA: 0x265F904
	|-Dictionary<object, ES2Header>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x266370C Offset: 0x266370C VA: 0x266370C
	|-Dictionary<object, ES2Tag>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2667170 Offset: 0x2667170 VA: 0x2667170
	|-Dictionary<object, XPathNodeRef>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x266ADD4 Offset: 0x266ADD4 VA: 0x266ADD4
	|-Dictionary<object, SQLiteConnection.IndexInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x271F57C Offset: 0x271F57C VA: 0x271F57C
	|-Dictionary<object, bool>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2722FD0 Offset: 0x2722FD0 VA: 0x2722FD0
	|-Dictionary<object, byte>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x27269EC Offset: 0x27269EC VA: 0x27269EC
	|-Dictionary<object, Decimal>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x272A43C Offset: 0x272A43C VA: 0x272A43C
	|-Dictionary<object, double>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x272DE90 Offset: 0x272DE90 VA: 0x272DE90
	|-Dictionary<object, short>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x27318E4 Offset: 0x27318E4 VA: 0x27318E4
	|-Dictionary<object, int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2735338 Offset: 0x2735338 VA: 0x2735338
	|-Dictionary<object, Int32Enum>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2738D84 Offset: 0x2738D84 VA: 0x2738D84
	|-Dictionary<object, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x26A4550 Offset: 0x26A4550 VA: 0x26A4550
	|-Dictionary<object, ResourceLocator>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x26A7FA4 Offset: 0x26A7FA4 VA: 0x26A7FA4
	|-Dictionary<object, float>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x26AB9F8 Offset: 0x26AB9F8 VA: 0x26AB9F8
	|-Dictionary<object, uint>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x26AF44C Offset: 0x26AF44C VA: 0x26AF44C
	|-Dictionary<object, UInt32Enum>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x26B2E68 Offset: 0x26B2E68 VA: 0x26B2E68
	|-Dictionary<object, Playable>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x26B6888 Offset: 0x26B6888 VA: 0x26B6888
	|-Dictionary<HandleRef, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x26BA158 Offset: 0x26BA158 VA: 0x26BA158
	|-Dictionary<float, int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x26BDA50 Offset: 0x26BDA50 VA: 0x26BDA50
	|-Dictionary<uint, int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x285E3CC Offset: 0x285E3CC VA: 0x285E3CC
	|-Dictionary<uint, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2861D9C Offset: 0x2861D9C VA: 0x2861D9C
	|-Dictionary<ValueTuple<object, int>, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2865720 Offset: 0x2865720 VA: 0x2865720
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x28693C8 Offset: 0x28693C8 VA: 0x28693C8
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x286D20C Offset: 0x286D20C VA: 0x286D20C
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2870DA0 Offset: 0x2870DA0 VA: 0x2870DA0
	|-Dictionary<Vector3, Vector3>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 33
	private object System.Collections.ICollection.get_SyncRoot() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CEB9C Offset: 0x21CEB9C VA: 0x21CEB9C
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x21D2598 Offset: 0x21D2598 VA: 0x21D2598
	|-Dictionary<ChartItemIndex, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x283275C Offset: 0x283275C VA: 0x283275C
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x283618C Offset: 0x283618C VA: 0x283618C
	|-Dictionary<CompStatsInfo, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2839BDC Offset: 0x2839BDC VA: 0x2839BDC
	|-Dictionary<XPathNodeRef, XPathNodeRef>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x283D638 Offset: 0x283D638 VA: 0x283D638
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2841008 Offset: 0x2841008 VA: 0x2841008
	|-Dictionary<KeyPair<object, object>, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2844950 Offset: 0x2844950 VA: 0x2844950
	|-Dictionary<byte, CupWeekNumInfo>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2848340 Offset: 0x2848340 VA: 0x2848340
	|-Dictionary<byte, bool>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x26E9460 Offset: 0x26E9460 VA: 0x26E9460
	|-Dictionary<byte, byte>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x26ECD70 Offset: 0x26ECD70 VA: 0x26ECD70
	|-Dictionary<byte, int>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x26F0764 Offset: 0x26F0764 VA: 0x26F0764
	|-Dictionary<byte, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x26F4018 Offset: 0x26F4018 VA: 0x26F4018
	|-Dictionary<byte, float>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x26F7A44 Offset: 0x26F7A44 VA: 0x26F7A44
	|-Dictionary<KeyValuePair<object, object>, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x26FB3D4 Offset: 0x26FB3D4 VA: 0x26FB3D4
	|-Dictionary<DateTime, int>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x26FEDC0 Offset: 0x26FEDC0 VA: 0x26FEDC0
	|-Dictionary<double, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x270278C Offset: 0x270278C VA: 0x270278C
	|-Dictionary<Guid, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2777F78 Offset: 0x2777F78 VA: 0x2777F78
	|-Dictionary<short, byte>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x277B968 Offset: 0x277B968 VA: 0x277B968
	|-Dictionary<short, DateTime>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x277F368 Offset: 0x277F368 VA: 0x277F368
	|-Dictionary<short, double>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2782D28 Offset: 0x2782D28 VA: 0x2782D28
	|-Dictionary<short, short>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2786724 Offset: 0x2786724 VA: 0x2786724
	|-Dictionary<short, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2789FD8 Offset: 0x2789FD8 VA: 0x2789FD8
	|-Dictionary<short, float>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x278D908 Offset: 0x278D908 VA: 0x278D908
	|-Dictionary<int, bool>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x279120C Offset: 0x279120C VA: 0x279120C
	|-Dictionary<int, byte>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x273D68C Offset: 0x273D68C VA: 0x273D68C
	|-Dictionary<int, char>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2741030 Offset: 0x2741030 VA: 0x2741030
	|-Dictionary<int, KeyValuePair<object, float>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2744A30 Offset: 0x2744A30 VA: 0x2744A30
	|-Dictionary<int, DateTime>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2748430 Offset: 0x2748430 VA: 0x2748430
	|-Dictionary<int, double>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x274BD48 Offset: 0x274BD48 VA: 0x274BD48
	|-Dictionary<int, short>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x274F640 Offset: 0x274F640 VA: 0x274F640
	|-Dictionary<int, int>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2752F38 Offset: 0x2752F38 VA: 0x2752F38
	|-Dictionary<int, Int32Enum>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2756920 Offset: 0x2756920 VA: 0x2756920
	|-Dictionary<int, long>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x275A31C Offset: 0x275A31C VA: 0x275A31C
	|-Dictionary<int, IntPtr>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x275DD24 Offset: 0x275DD24 VA: 0x275DD24
	|-Dictionary<int, object>.System.Collections.ICollection.get_SyncRoot
	|-Dictionary<int, TerrainUtility.TerrainMap>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x27615D8 Offset: 0x27615D8 VA: 0x27615D8
	|-Dictionary<int, float>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2765080 Offset: 0x2765080 VA: 0x2765080
	|-Dictionary<int, Vector3>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x27689DC Offset: 0x27689DC VA: 0x27689DC
	|-Dictionary<Int32Enum, bool>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x276C3C8 Offset: 0x276C3C8 VA: 0x276C3C8
	|-Dictionary<Int32Enum, double>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x276FCD4 Offset: 0x276FCD4 VA: 0x276FCD4
	|-Dictionary<Int32Enum, int>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x27735CC Offset: 0x27735CC VA: 0x27735CC
	|-Dictionary<Int32Enum, Int32Enum>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2651050 Offset: 0x2651050 VA: 0x2651050
	|-Dictionary<Int32Enum, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2654904 Offset: 0x2654904 VA: 0x2654904
	|-Dictionary<Int32Enum, float>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x26582E8 Offset: 0x26582E8 VA: 0x26582E8
	|-Dictionary<long, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x265BC6C Offset: 0x265BC6C VA: 0x265BC6C
	|-Dictionary<IntPtr, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x265F998 Offset: 0x265F998 VA: 0x265F998
	|-Dictionary<object, ES2Header>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2663798 Offset: 0x2663798 VA: 0x2663798
	|-Dictionary<object, ES2Tag>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x26671F4 Offset: 0x26671F4 VA: 0x26671F4
	|-Dictionary<object, XPathNodeRef>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x266AE58 Offset: 0x266AE58 VA: 0x266AE58
	|-Dictionary<object, SQLiteConnection.IndexInfo>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x271F604 Offset: 0x271F604 VA: 0x271F604
	|-Dictionary<object, bool>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2723058 Offset: 0x2723058 VA: 0x2723058
	|-Dictionary<object, byte>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2726A70 Offset: 0x2726A70 VA: 0x2726A70
	|-Dictionary<object, Decimal>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x272A4C4 Offset: 0x272A4C4 VA: 0x272A4C4
	|-Dictionary<object, double>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x272DF18 Offset: 0x272DF18 VA: 0x272DF18
	|-Dictionary<object, short>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x273196C Offset: 0x273196C VA: 0x273196C
	|-Dictionary<object, int>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x27353C0 Offset: 0x27353C0 VA: 0x27353C0
	|-Dictionary<object, Int32Enum>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2738E0C Offset: 0x2738E0C VA: 0x2738E0C
	|-Dictionary<object, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x26A45D4 Offset: 0x26A45D4 VA: 0x26A45D4
	|-Dictionary<object, ResourceLocator>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x26A802C Offset: 0x26A802C VA: 0x26A802C
	|-Dictionary<object, float>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x26ABA80 Offset: 0x26ABA80 VA: 0x26ABA80
	|-Dictionary<object, uint>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x26AF4D4 Offset: 0x26AF4D4 VA: 0x26AF4D4
	|-Dictionary<object, UInt32Enum>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x26B2EEC Offset: 0x26B2EEC VA: 0x26B2EEC
	|-Dictionary<object, Playable>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x26B690C Offset: 0x26B690C VA: 0x26B690C
	|-Dictionary<HandleRef, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x26BA1D0 Offset: 0x26BA1D0 VA: 0x26BA1D0
	|-Dictionary<float, int>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x26BDAC8 Offset: 0x26BDAC8 VA: 0x26BDAC8
	|-Dictionary<uint, int>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x285E454 Offset: 0x285E454 VA: 0x285E454
	|-Dictionary<uint, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2861E20 Offset: 0x2861E20 VA: 0x2861E20
	|-Dictionary<ValueTuple<object, int>, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x28657A8 Offset: 0x28657A8 VA: 0x28657A8
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x286945C Offset: 0x286945C VA: 0x286945C
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x286D2A0 Offset: 0x286D2A0 VA: 0x286D2A0
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2870E24 Offset: 0x2870E24 VA: 0x2870E24
	|-Dictionary<Vector3, Vector3>.System.Collections.ICollection.get_SyncRoot
	*/

	// RVA: -1 Offset: -1 Slot: 28
	private bool System.Collections.IDictionary.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CEC14 Offset: 0x21CEC14 VA: 0x21CEC14
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x21D2610 Offset: 0x21D2610 VA: 0x21D2610
	|-Dictionary<ChartItemIndex, object>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x28327D4 Offset: 0x28327D4 VA: 0x28327D4
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x2836204 Offset: 0x2836204 VA: 0x2836204
	|-Dictionary<CompStatsInfo, object>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x2839C54 Offset: 0x2839C54 VA: 0x2839C54
	|-Dictionary<XPathNodeRef, XPathNodeRef>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x283D6B0 Offset: 0x283D6B0 VA: 0x283D6B0
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x2841080 Offset: 0x2841080 VA: 0x2841080
	|-Dictionary<KeyPair<object, object>, object>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x28449C8 Offset: 0x28449C8 VA: 0x28449C8
	|-Dictionary<byte, CupWeekNumInfo>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x28483B8 Offset: 0x28483B8 VA: 0x28483B8
	|-Dictionary<byte, bool>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x26E94D8 Offset: 0x26E94D8 VA: 0x26E94D8
	|-Dictionary<byte, byte>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x26ECDE8 Offset: 0x26ECDE8 VA: 0x26ECDE8
	|-Dictionary<byte, int>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x26F07DC Offset: 0x26F07DC VA: 0x26F07DC
	|-Dictionary<byte, object>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x26F4090 Offset: 0x26F4090 VA: 0x26F4090
	|-Dictionary<byte, float>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x26F7ABC Offset: 0x26F7ABC VA: 0x26F7ABC
	|-Dictionary<KeyValuePair<object, object>, object>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x26FB44C Offset: 0x26FB44C VA: 0x26FB44C
	|-Dictionary<DateTime, int>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x26FEE38 Offset: 0x26FEE38 VA: 0x26FEE38
	|-Dictionary<double, object>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x2702804 Offset: 0x2702804 VA: 0x2702804
	|-Dictionary<Guid, object>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x2777FF0 Offset: 0x2777FF0 VA: 0x2777FF0
	|-Dictionary<short, byte>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x277B9E0 Offset: 0x277B9E0 VA: 0x277B9E0
	|-Dictionary<short, DateTime>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x277F3E0 Offset: 0x277F3E0 VA: 0x277F3E0
	|-Dictionary<short, double>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x2782DA0 Offset: 0x2782DA0 VA: 0x2782DA0
	|-Dictionary<short, short>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x278679C Offset: 0x278679C VA: 0x278679C
	|-Dictionary<short, object>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x278A050 Offset: 0x278A050 VA: 0x278A050
	|-Dictionary<short, float>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x278D980 Offset: 0x278D980 VA: 0x278D980
	|-Dictionary<int, bool>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x2791284 Offset: 0x2791284 VA: 0x2791284
	|-Dictionary<int, byte>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x273D704 Offset: 0x273D704 VA: 0x273D704
	|-Dictionary<int, char>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x27410A8 Offset: 0x27410A8 VA: 0x27410A8
	|-Dictionary<int, KeyValuePair<object, float>>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x2744AA8 Offset: 0x2744AA8 VA: 0x2744AA8
	|-Dictionary<int, DateTime>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x27484A8 Offset: 0x27484A8 VA: 0x27484A8
	|-Dictionary<int, double>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x274BDC0 Offset: 0x274BDC0 VA: 0x274BDC0
	|-Dictionary<int, short>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x274F6B8 Offset: 0x274F6B8 VA: 0x274F6B8
	|-Dictionary<int, int>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x2752FB0 Offset: 0x2752FB0 VA: 0x2752FB0
	|-Dictionary<int, Int32Enum>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x2756998 Offset: 0x2756998 VA: 0x2756998
	|-Dictionary<int, long>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x275A394 Offset: 0x275A394 VA: 0x275A394
	|-Dictionary<int, IntPtr>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x275DD9C Offset: 0x275DD9C VA: 0x275DD9C
	|-Dictionary<int, object>.System.Collections.IDictionary.get_IsReadOnly
	|-Dictionary<int, TerrainUtility.TerrainMap>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x2761650 Offset: 0x2761650 VA: 0x2761650
	|-Dictionary<int, float>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x27650F8 Offset: 0x27650F8 VA: 0x27650F8
	|-Dictionary<int, Vector3>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x2768A54 Offset: 0x2768A54 VA: 0x2768A54
	|-Dictionary<Int32Enum, bool>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x276C440 Offset: 0x276C440 VA: 0x276C440
	|-Dictionary<Int32Enum, double>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x276FD4C Offset: 0x276FD4C VA: 0x276FD4C
	|-Dictionary<Int32Enum, int>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x2773644 Offset: 0x2773644 VA: 0x2773644
	|-Dictionary<Int32Enum, Int32Enum>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x26510C8 Offset: 0x26510C8 VA: 0x26510C8
	|-Dictionary<Int32Enum, object>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x265497C Offset: 0x265497C VA: 0x265497C
	|-Dictionary<Int32Enum, float>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x2658360 Offset: 0x2658360 VA: 0x2658360
	|-Dictionary<long, object>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x265BCE4 Offset: 0x265BCE4 VA: 0x265BCE4
	|-Dictionary<IntPtr, object>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x265FA10 Offset: 0x265FA10 VA: 0x265FA10
	|-Dictionary<object, ES2Header>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x2663810 Offset: 0x2663810 VA: 0x2663810
	|-Dictionary<object, ES2Tag>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x266726C Offset: 0x266726C VA: 0x266726C
	|-Dictionary<object, XPathNodeRef>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x266AED0 Offset: 0x266AED0 VA: 0x266AED0
	|-Dictionary<object, SQLiteConnection.IndexInfo>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x271F67C Offset: 0x271F67C VA: 0x271F67C
	|-Dictionary<object, bool>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x27230D0 Offset: 0x27230D0 VA: 0x27230D0
	|-Dictionary<object, byte>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x2726AE8 Offset: 0x2726AE8 VA: 0x2726AE8
	|-Dictionary<object, Decimal>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x272A53C Offset: 0x272A53C VA: 0x272A53C
	|-Dictionary<object, double>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x272DF90 Offset: 0x272DF90 VA: 0x272DF90
	|-Dictionary<object, short>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x27319E4 Offset: 0x27319E4 VA: 0x27319E4
	|-Dictionary<object, int>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x2735438 Offset: 0x2735438 VA: 0x2735438
	|-Dictionary<object, Int32Enum>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x2738E84 Offset: 0x2738E84 VA: 0x2738E84
	|-Dictionary<object, object>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x26A464C Offset: 0x26A464C VA: 0x26A464C
	|-Dictionary<object, ResourceLocator>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x26A80A4 Offset: 0x26A80A4 VA: 0x26A80A4
	|-Dictionary<object, float>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x26ABAF8 Offset: 0x26ABAF8 VA: 0x26ABAF8
	|-Dictionary<object, uint>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x26AF54C Offset: 0x26AF54C VA: 0x26AF54C
	|-Dictionary<object, UInt32Enum>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x26B2F64 Offset: 0x26B2F64 VA: 0x26B2F64
	|-Dictionary<object, Playable>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x26B6984 Offset: 0x26B6984 VA: 0x26B6984
	|-Dictionary<HandleRef, object>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x26BA248 Offset: 0x26BA248 VA: 0x26BA248
	|-Dictionary<float, int>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x26BDB40 Offset: 0x26BDB40 VA: 0x26BDB40
	|-Dictionary<uint, int>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x285E4CC Offset: 0x285E4CC VA: 0x285E4CC
	|-Dictionary<uint, object>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x2861E98 Offset: 0x2861E98 VA: 0x2861E98
	|-Dictionary<ValueTuple<object, int>, object>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x2865820 Offset: 0x2865820 VA: 0x2865820
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x28694D4 Offset: 0x28694D4 VA: 0x28694D4
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x286D318 Offset: 0x286D318 VA: 0x286D318
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x2870E9C Offset: 0x2870E9C VA: 0x2870E9C
	|-Dictionary<Vector3, Vector3>.System.Collections.IDictionary.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 23
	private ICollection System.Collections.IDictionary.get_Keys() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CEC1C Offset: 0x21CEC1C VA: 0x21CEC1C
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x21D2618 Offset: 0x21D2618 VA: 0x21D2618
	|-Dictionary<ChartItemIndex, object>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x28327DC Offset: 0x28327DC VA: 0x28327DC
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x283620C Offset: 0x283620C VA: 0x283620C
	|-Dictionary<CompStatsInfo, object>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x2839C5C Offset: 0x2839C5C VA: 0x2839C5C
	|-Dictionary<XPathNodeRef, XPathNodeRef>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x283D6B8 Offset: 0x283D6B8 VA: 0x283D6B8
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x2841088 Offset: 0x2841088 VA: 0x2841088
	|-Dictionary<KeyPair<object, object>, object>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x28449D0 Offset: 0x28449D0 VA: 0x28449D0
	|-Dictionary<byte, CupWeekNumInfo>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x28483C0 Offset: 0x28483C0 VA: 0x28483C0
	|-Dictionary<byte, bool>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x26E94E0 Offset: 0x26E94E0 VA: 0x26E94E0
	|-Dictionary<byte, byte>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x26ECDF0 Offset: 0x26ECDF0 VA: 0x26ECDF0
	|-Dictionary<byte, int>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x26F07E4 Offset: 0x26F07E4 VA: 0x26F07E4
	|-Dictionary<byte, object>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x26F4098 Offset: 0x26F4098 VA: 0x26F4098
	|-Dictionary<byte, float>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x26F7AC4 Offset: 0x26F7AC4 VA: 0x26F7AC4
	|-Dictionary<KeyValuePair<object, object>, object>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x26FB454 Offset: 0x26FB454 VA: 0x26FB454
	|-Dictionary<DateTime, int>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x26FEE40 Offset: 0x26FEE40 VA: 0x26FEE40
	|-Dictionary<double, object>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x270280C Offset: 0x270280C VA: 0x270280C
	|-Dictionary<Guid, object>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x2777FF8 Offset: 0x2777FF8 VA: 0x2777FF8
	|-Dictionary<short, byte>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x277B9E8 Offset: 0x277B9E8 VA: 0x277B9E8
	|-Dictionary<short, DateTime>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x277F3E8 Offset: 0x277F3E8 VA: 0x277F3E8
	|-Dictionary<short, double>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x2782DA8 Offset: 0x2782DA8 VA: 0x2782DA8
	|-Dictionary<short, short>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x27867A4 Offset: 0x27867A4 VA: 0x27867A4
	|-Dictionary<short, object>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x278A058 Offset: 0x278A058 VA: 0x278A058
	|-Dictionary<short, float>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x278D988 Offset: 0x278D988 VA: 0x278D988
	|-Dictionary<int, bool>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x279128C Offset: 0x279128C VA: 0x279128C
	|-Dictionary<int, byte>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x273D70C Offset: 0x273D70C VA: 0x273D70C
	|-Dictionary<int, char>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x27410B0 Offset: 0x27410B0 VA: 0x27410B0
	|-Dictionary<int, KeyValuePair<object, float>>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x2744AB0 Offset: 0x2744AB0 VA: 0x2744AB0
	|-Dictionary<int, DateTime>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x27484B0 Offset: 0x27484B0 VA: 0x27484B0
	|-Dictionary<int, double>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x274BDC8 Offset: 0x274BDC8 VA: 0x274BDC8
	|-Dictionary<int, short>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x274F6C0 Offset: 0x274F6C0 VA: 0x274F6C0
	|-Dictionary<int, int>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x2752FB8 Offset: 0x2752FB8 VA: 0x2752FB8
	|-Dictionary<int, Int32Enum>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x27569A0 Offset: 0x27569A0 VA: 0x27569A0
	|-Dictionary<int, long>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x275A39C Offset: 0x275A39C VA: 0x275A39C
	|-Dictionary<int, IntPtr>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x275DDA4 Offset: 0x275DDA4 VA: 0x275DDA4
	|-Dictionary<int, object>.System.Collections.IDictionary.get_Keys
	|-Dictionary<int, TerrainUtility.TerrainMap>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x2761658 Offset: 0x2761658 VA: 0x2761658
	|-Dictionary<int, float>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x2765100 Offset: 0x2765100 VA: 0x2765100
	|-Dictionary<int, Vector3>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x2768A5C Offset: 0x2768A5C VA: 0x2768A5C
	|-Dictionary<Int32Enum, bool>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x276C448 Offset: 0x276C448 VA: 0x276C448
	|-Dictionary<Int32Enum, double>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x276FD54 Offset: 0x276FD54 VA: 0x276FD54
	|-Dictionary<Int32Enum, int>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x277364C Offset: 0x277364C VA: 0x277364C
	|-Dictionary<Int32Enum, Int32Enum>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x26510D0 Offset: 0x26510D0 VA: 0x26510D0
	|-Dictionary<Int32Enum, object>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x2654984 Offset: 0x2654984 VA: 0x2654984
	|-Dictionary<Int32Enum, float>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x2658368 Offset: 0x2658368 VA: 0x2658368
	|-Dictionary<long, object>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x265BCEC Offset: 0x265BCEC VA: 0x265BCEC
	|-Dictionary<IntPtr, object>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x265FA18 Offset: 0x265FA18 VA: 0x265FA18
	|-Dictionary<object, ES2Header>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x2663818 Offset: 0x2663818 VA: 0x2663818
	|-Dictionary<object, ES2Tag>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x2667274 Offset: 0x2667274 VA: 0x2667274
	|-Dictionary<object, XPathNodeRef>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x266AED8 Offset: 0x266AED8 VA: 0x266AED8
	|-Dictionary<object, SQLiteConnection.IndexInfo>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x271F684 Offset: 0x271F684 VA: 0x271F684
	|-Dictionary<object, bool>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x27230D8 Offset: 0x27230D8 VA: 0x27230D8
	|-Dictionary<object, byte>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x2726AF0 Offset: 0x2726AF0 VA: 0x2726AF0
	|-Dictionary<object, Decimal>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x272A544 Offset: 0x272A544 VA: 0x272A544
	|-Dictionary<object, double>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x272DF98 Offset: 0x272DF98 VA: 0x272DF98
	|-Dictionary<object, short>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x27319EC Offset: 0x27319EC VA: 0x27319EC
	|-Dictionary<object, int>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x2735440 Offset: 0x2735440 VA: 0x2735440
	|-Dictionary<object, Int32Enum>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x2738E8C Offset: 0x2738E8C VA: 0x2738E8C
	|-Dictionary<object, object>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x26A4654 Offset: 0x26A4654 VA: 0x26A4654
	|-Dictionary<object, ResourceLocator>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x26A80AC Offset: 0x26A80AC VA: 0x26A80AC
	|-Dictionary<object, float>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x26ABB00 Offset: 0x26ABB00 VA: 0x26ABB00
	|-Dictionary<object, uint>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x26AF554 Offset: 0x26AF554 VA: 0x26AF554
	|-Dictionary<object, UInt32Enum>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x26B2F6C Offset: 0x26B2F6C VA: 0x26B2F6C
	|-Dictionary<object, Playable>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x26B698C Offset: 0x26B698C VA: 0x26B698C
	|-Dictionary<HandleRef, object>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x26BA250 Offset: 0x26BA250 VA: 0x26BA250
	|-Dictionary<float, int>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x26BDB48 Offset: 0x26BDB48 VA: 0x26BDB48
	|-Dictionary<uint, int>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x285E4D4 Offset: 0x285E4D4 VA: 0x285E4D4
	|-Dictionary<uint, object>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x2861EA0 Offset: 0x2861EA0 VA: 0x2861EA0
	|-Dictionary<ValueTuple<object, int>, object>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x2865828 Offset: 0x2865828 VA: 0x2865828
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x28694DC Offset: 0x28694DC VA: 0x28694DC
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x286D320 Offset: 0x286D320 VA: 0x286D320
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x2870EA4 Offset: 0x2870EA4 VA: 0x2870EA4
	|-Dictionary<Vector3, Vector3>.System.Collections.IDictionary.get_Keys
	*/

	// RVA: -1 Offset: -1 Slot: 24
	private ICollection System.Collections.IDictionary.get_Values() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CEC40 Offset: 0x21CEC40 VA: 0x21CEC40
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x21D263C Offset: 0x21D263C VA: 0x21D263C
	|-Dictionary<ChartItemIndex, object>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x2832800 Offset: 0x2832800 VA: 0x2832800
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x2836230 Offset: 0x2836230 VA: 0x2836230
	|-Dictionary<CompStatsInfo, object>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x2839C80 Offset: 0x2839C80 VA: 0x2839C80
	|-Dictionary<XPathNodeRef, XPathNodeRef>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x283D6DC Offset: 0x283D6DC VA: 0x283D6DC
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x28410AC Offset: 0x28410AC VA: 0x28410AC
	|-Dictionary<KeyPair<object, object>, object>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x28449F4 Offset: 0x28449F4 VA: 0x28449F4
	|-Dictionary<byte, CupWeekNumInfo>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x28483E4 Offset: 0x28483E4 VA: 0x28483E4
	|-Dictionary<byte, bool>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x26E9504 Offset: 0x26E9504 VA: 0x26E9504
	|-Dictionary<byte, byte>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x26ECE14 Offset: 0x26ECE14 VA: 0x26ECE14
	|-Dictionary<byte, int>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x26F0808 Offset: 0x26F0808 VA: 0x26F0808
	|-Dictionary<byte, object>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x26F40BC Offset: 0x26F40BC VA: 0x26F40BC
	|-Dictionary<byte, float>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x26F7AE8 Offset: 0x26F7AE8 VA: 0x26F7AE8
	|-Dictionary<KeyValuePair<object, object>, object>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x26FB478 Offset: 0x26FB478 VA: 0x26FB478
	|-Dictionary<DateTime, int>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x26FEE64 Offset: 0x26FEE64 VA: 0x26FEE64
	|-Dictionary<double, object>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x2702830 Offset: 0x2702830 VA: 0x2702830
	|-Dictionary<Guid, object>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x277801C Offset: 0x277801C VA: 0x277801C
	|-Dictionary<short, byte>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x277BA0C Offset: 0x277BA0C VA: 0x277BA0C
	|-Dictionary<short, DateTime>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x277F40C Offset: 0x277F40C VA: 0x277F40C
	|-Dictionary<short, double>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x2782DCC Offset: 0x2782DCC VA: 0x2782DCC
	|-Dictionary<short, short>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x27867C8 Offset: 0x27867C8 VA: 0x27867C8
	|-Dictionary<short, object>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x278A07C Offset: 0x278A07C VA: 0x278A07C
	|-Dictionary<short, float>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x278D9AC Offset: 0x278D9AC VA: 0x278D9AC
	|-Dictionary<int, bool>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x27912B0 Offset: 0x27912B0 VA: 0x27912B0
	|-Dictionary<int, byte>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x273D730 Offset: 0x273D730 VA: 0x273D730
	|-Dictionary<int, char>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x27410D4 Offset: 0x27410D4 VA: 0x27410D4
	|-Dictionary<int, KeyValuePair<object, float>>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x2744AD4 Offset: 0x2744AD4 VA: 0x2744AD4
	|-Dictionary<int, DateTime>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x27484D4 Offset: 0x27484D4 VA: 0x27484D4
	|-Dictionary<int, double>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x274BDEC Offset: 0x274BDEC VA: 0x274BDEC
	|-Dictionary<int, short>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x274F6E4 Offset: 0x274F6E4 VA: 0x274F6E4
	|-Dictionary<int, int>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x2752FDC Offset: 0x2752FDC VA: 0x2752FDC
	|-Dictionary<int, Int32Enum>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x27569C4 Offset: 0x27569C4 VA: 0x27569C4
	|-Dictionary<int, long>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x275A3C0 Offset: 0x275A3C0 VA: 0x275A3C0
	|-Dictionary<int, IntPtr>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x275DDC8 Offset: 0x275DDC8 VA: 0x275DDC8
	|-Dictionary<int, object>.System.Collections.IDictionary.get_Values
	|-Dictionary<int, TerrainUtility.TerrainMap>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x276167C Offset: 0x276167C VA: 0x276167C
	|-Dictionary<int, float>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x2765124 Offset: 0x2765124 VA: 0x2765124
	|-Dictionary<int, Vector3>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x2768A80 Offset: 0x2768A80 VA: 0x2768A80
	|-Dictionary<Int32Enum, bool>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x276C46C Offset: 0x276C46C VA: 0x276C46C
	|-Dictionary<Int32Enum, double>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x276FD78 Offset: 0x276FD78 VA: 0x276FD78
	|-Dictionary<Int32Enum, int>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x2773670 Offset: 0x2773670 VA: 0x2773670
	|-Dictionary<Int32Enum, Int32Enum>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x26510F4 Offset: 0x26510F4 VA: 0x26510F4
	|-Dictionary<Int32Enum, object>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x26549A8 Offset: 0x26549A8 VA: 0x26549A8
	|-Dictionary<Int32Enum, float>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x265838C Offset: 0x265838C VA: 0x265838C
	|-Dictionary<long, object>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x265BD10 Offset: 0x265BD10 VA: 0x265BD10
	|-Dictionary<IntPtr, object>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x265FA3C Offset: 0x265FA3C VA: 0x265FA3C
	|-Dictionary<object, ES2Header>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x266383C Offset: 0x266383C VA: 0x266383C
	|-Dictionary<object, ES2Tag>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x2667298 Offset: 0x2667298 VA: 0x2667298
	|-Dictionary<object, XPathNodeRef>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x266AEFC Offset: 0x266AEFC VA: 0x266AEFC
	|-Dictionary<object, SQLiteConnection.IndexInfo>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x271F6A8 Offset: 0x271F6A8 VA: 0x271F6A8
	|-Dictionary<object, bool>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x27230FC Offset: 0x27230FC VA: 0x27230FC
	|-Dictionary<object, byte>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x2726B14 Offset: 0x2726B14 VA: 0x2726B14
	|-Dictionary<object, Decimal>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x272A568 Offset: 0x272A568 VA: 0x272A568
	|-Dictionary<object, double>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x272DFBC Offset: 0x272DFBC VA: 0x272DFBC
	|-Dictionary<object, short>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x2731A10 Offset: 0x2731A10 VA: 0x2731A10
	|-Dictionary<object, int>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x2735464 Offset: 0x2735464 VA: 0x2735464
	|-Dictionary<object, Int32Enum>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x2738EB0 Offset: 0x2738EB0 VA: 0x2738EB0
	|-Dictionary<object, object>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x26A4678 Offset: 0x26A4678 VA: 0x26A4678
	|-Dictionary<object, ResourceLocator>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x26A80D0 Offset: 0x26A80D0 VA: 0x26A80D0
	|-Dictionary<object, float>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x26ABB24 Offset: 0x26ABB24 VA: 0x26ABB24
	|-Dictionary<object, uint>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x26AF578 Offset: 0x26AF578 VA: 0x26AF578
	|-Dictionary<object, UInt32Enum>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x26B2F90 Offset: 0x26B2F90 VA: 0x26B2F90
	|-Dictionary<object, Playable>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x26B69B0 Offset: 0x26B69B0 VA: 0x26B69B0
	|-Dictionary<HandleRef, object>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x26BA274 Offset: 0x26BA274 VA: 0x26BA274
	|-Dictionary<float, int>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x26BDB6C Offset: 0x26BDB6C VA: 0x26BDB6C
	|-Dictionary<uint, int>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x285E4F8 Offset: 0x285E4F8 VA: 0x285E4F8
	|-Dictionary<uint, object>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x2861EC4 Offset: 0x2861EC4 VA: 0x2861EC4
	|-Dictionary<ValueTuple<object, int>, object>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x286584C Offset: 0x286584C VA: 0x286584C
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x2869500 Offset: 0x2869500 VA: 0x2869500
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x286D344 Offset: 0x286D344 VA: 0x286D344
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x2870EC8 Offset: 0x2870EC8 VA: 0x2870EC8
	|-Dictionary<Vector3, Vector3>.System.Collections.IDictionary.get_Values
	*/

	// RVA: -1 Offset: -1 Slot: 21
	private object System.Collections.IDictionary.get_Item(object key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CEC64 Offset: 0x21CEC64 VA: 0x21CEC64
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x21D2660 Offset: 0x21D2660 VA: 0x21D2660
	|-Dictionary<ChartItemIndex, object>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x2832824 Offset: 0x2832824 VA: 0x2832824
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x2836254 Offset: 0x2836254 VA: 0x2836254
	|-Dictionary<CompStatsInfo, object>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x2839CA4 Offset: 0x2839CA4 VA: 0x2839CA4
	|-Dictionary<XPathNodeRef, XPathNodeRef>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x283D700 Offset: 0x283D700 VA: 0x283D700
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x28410D0 Offset: 0x28410D0 VA: 0x28410D0
	|-Dictionary<KeyPair<object, object>, object>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x2844A18 Offset: 0x2844A18 VA: 0x2844A18
	|-Dictionary<byte, CupWeekNumInfo>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x2848408 Offset: 0x2848408 VA: 0x2848408
	|-Dictionary<byte, bool>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x26E9528 Offset: 0x26E9528 VA: 0x26E9528
	|-Dictionary<byte, byte>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x26ECE38 Offset: 0x26ECE38 VA: 0x26ECE38
	|-Dictionary<byte, int>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x26F082C Offset: 0x26F082C VA: 0x26F082C
	|-Dictionary<byte, object>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x26F40E0 Offset: 0x26F40E0 VA: 0x26F40E0
	|-Dictionary<byte, float>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x26F7B0C Offset: 0x26F7B0C VA: 0x26F7B0C
	|-Dictionary<KeyValuePair<object, object>, object>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x26FB49C Offset: 0x26FB49C VA: 0x26FB49C
	|-Dictionary<DateTime, int>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x26FEE88 Offset: 0x26FEE88 VA: 0x26FEE88
	|-Dictionary<double, object>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x2702854 Offset: 0x2702854 VA: 0x2702854
	|-Dictionary<Guid, object>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x2778040 Offset: 0x2778040 VA: 0x2778040
	|-Dictionary<short, byte>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x277BA30 Offset: 0x277BA30 VA: 0x277BA30
	|-Dictionary<short, DateTime>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x277F430 Offset: 0x277F430 VA: 0x277F430
	|-Dictionary<short, double>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x2782DF0 Offset: 0x2782DF0 VA: 0x2782DF0
	|-Dictionary<short, short>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x27867EC Offset: 0x27867EC VA: 0x27867EC
	|-Dictionary<short, object>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x278A0A0 Offset: 0x278A0A0 VA: 0x278A0A0
	|-Dictionary<short, float>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x278D9D0 Offset: 0x278D9D0 VA: 0x278D9D0
	|-Dictionary<int, bool>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x27912D4 Offset: 0x27912D4 VA: 0x27912D4
	|-Dictionary<int, byte>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x273D754 Offset: 0x273D754 VA: 0x273D754
	|-Dictionary<int, char>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x27410F8 Offset: 0x27410F8 VA: 0x27410F8
	|-Dictionary<int, KeyValuePair<object, float>>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x2744AF8 Offset: 0x2744AF8 VA: 0x2744AF8
	|-Dictionary<int, DateTime>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x27484F8 Offset: 0x27484F8 VA: 0x27484F8
	|-Dictionary<int, double>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x274BE10 Offset: 0x274BE10 VA: 0x274BE10
	|-Dictionary<int, short>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x274F708 Offset: 0x274F708 VA: 0x274F708
	|-Dictionary<int, int>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x2753000 Offset: 0x2753000 VA: 0x2753000
	|-Dictionary<int, Int32Enum>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x27569E8 Offset: 0x27569E8 VA: 0x27569E8
	|-Dictionary<int, long>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x275A3E4 Offset: 0x275A3E4 VA: 0x275A3E4
	|-Dictionary<int, IntPtr>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x275DDEC Offset: 0x275DDEC VA: 0x275DDEC
	|-Dictionary<int, object>.System.Collections.IDictionary.get_Item
	|-Dictionary<int, TerrainUtility.TerrainMap>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x27616A0 Offset: 0x27616A0 VA: 0x27616A0
	|-Dictionary<int, float>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x2765148 Offset: 0x2765148 VA: 0x2765148
	|-Dictionary<int, Vector3>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x2768AA4 Offset: 0x2768AA4 VA: 0x2768AA4
	|-Dictionary<Int32Enum, bool>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x276C490 Offset: 0x276C490 VA: 0x276C490
	|-Dictionary<Int32Enum, double>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x276FD9C Offset: 0x276FD9C VA: 0x276FD9C
	|-Dictionary<Int32Enum, int>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x2773694 Offset: 0x2773694 VA: 0x2773694
	|-Dictionary<Int32Enum, Int32Enum>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x2651118 Offset: 0x2651118 VA: 0x2651118
	|-Dictionary<Int32Enum, object>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x26549CC Offset: 0x26549CC VA: 0x26549CC
	|-Dictionary<Int32Enum, float>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x26583B0 Offset: 0x26583B0 VA: 0x26583B0
	|-Dictionary<long, object>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x265BD34 Offset: 0x265BD34 VA: 0x265BD34
	|-Dictionary<IntPtr, object>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x265FA60 Offset: 0x265FA60 VA: 0x265FA60
	|-Dictionary<object, ES2Header>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x2663860 Offset: 0x2663860 VA: 0x2663860
	|-Dictionary<object, ES2Tag>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x26672BC Offset: 0x26672BC VA: 0x26672BC
	|-Dictionary<object, XPathNodeRef>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x266AF20 Offset: 0x266AF20 VA: 0x266AF20
	|-Dictionary<object, SQLiteConnection.IndexInfo>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x271F6CC Offset: 0x271F6CC VA: 0x271F6CC
	|-Dictionary<object, bool>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x2723120 Offset: 0x2723120 VA: 0x2723120
	|-Dictionary<object, byte>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x2726B38 Offset: 0x2726B38 VA: 0x2726B38
	|-Dictionary<object, Decimal>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x272A58C Offset: 0x272A58C VA: 0x272A58C
	|-Dictionary<object, double>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x272DFE0 Offset: 0x272DFE0 VA: 0x272DFE0
	|-Dictionary<object, short>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x2731A34 Offset: 0x2731A34 VA: 0x2731A34
	|-Dictionary<object, int>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x2735488 Offset: 0x2735488 VA: 0x2735488
	|-Dictionary<object, Int32Enum>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x2738ED4 Offset: 0x2738ED4 VA: 0x2738ED4
	|-Dictionary<object, object>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x26A469C Offset: 0x26A469C VA: 0x26A469C
	|-Dictionary<object, ResourceLocator>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x26A80F4 Offset: 0x26A80F4 VA: 0x26A80F4
	|-Dictionary<object, float>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x26ABB48 Offset: 0x26ABB48 VA: 0x26ABB48
	|-Dictionary<object, uint>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x26AF59C Offset: 0x26AF59C VA: 0x26AF59C
	|-Dictionary<object, UInt32Enum>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x26B2FB4 Offset: 0x26B2FB4 VA: 0x26B2FB4
	|-Dictionary<object, Playable>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x26B69D4 Offset: 0x26B69D4 VA: 0x26B69D4
	|-Dictionary<HandleRef, object>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x26BA298 Offset: 0x26BA298 VA: 0x26BA298
	|-Dictionary<float, int>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x26BDB90 Offset: 0x26BDB90 VA: 0x26BDB90
	|-Dictionary<uint, int>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x285E51C Offset: 0x285E51C VA: 0x285E51C
	|-Dictionary<uint, object>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x2861EE8 Offset: 0x2861EE8 VA: 0x2861EE8
	|-Dictionary<ValueTuple<object, int>, object>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x2865870 Offset: 0x2865870 VA: 0x2865870
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x2869524 Offset: 0x2869524 VA: 0x2869524
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x286D368 Offset: 0x286D368 VA: 0x286D368
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x2870EEC Offset: 0x2870EEC VA: 0x2870EEC
	|-Dictionary<Vector3, Vector3>.System.Collections.IDictionary.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 22
	private void System.Collections.IDictionary.set_Item(object key, object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CED84 Offset: 0x21CED84 VA: 0x21CED84
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x21D2754 Offset: 0x21D2754 VA: 0x21D2754
	|-Dictionary<ChartItemIndex, object>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x2832950 Offset: 0x2832950 VA: 0x2832950
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x2836348 Offset: 0x2836348 VA: 0x2836348
	|-Dictionary<CompStatsInfo, object>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x2839DCC Offset: 0x2839DCC VA: 0x2839DCC
	|-Dictionary<XPathNodeRef, XPathNodeRef>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x283D7F4 Offset: 0x283D7F4 VA: 0x283D7F4
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x28411C4 Offset: 0x28411C4 VA: 0x28411C4
	|-Dictionary<KeyPair<object, object>, object>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x2844B40 Offset: 0x2844B40 VA: 0x2844B40
	|-Dictionary<byte, CupWeekNumInfo>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x2848528 Offset: 0x2848528 VA: 0x2848528
	|-Dictionary<byte, bool>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x26E9648 Offset: 0x26E9648 VA: 0x26E9648
	|-Dictionary<byte, byte>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x26ECF54 Offset: 0x26ECF54 VA: 0x26ECF54
	|-Dictionary<byte, int>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x26F0920 Offset: 0x26F0920 VA: 0x26F0920
	|-Dictionary<byte, object>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x26F41FC Offset: 0x26F41FC VA: 0x26F41FC
	|-Dictionary<byte, float>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x26F7C00 Offset: 0x26F7C00 VA: 0x26F7C00
	|-Dictionary<KeyValuePair<object, object>, object>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x26FB5BC Offset: 0x26FB5BC VA: 0x26FB5BC
	|-Dictionary<DateTime, int>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x26FEF7C Offset: 0x26FEF7C VA: 0x26FEF7C
	|-Dictionary<double, object>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x2702948 Offset: 0x2702948 VA: 0x2702948
	|-Dictionary<Guid, object>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x2778160 Offset: 0x2778160 VA: 0x2778160
	|-Dictionary<short, byte>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x277BB50 Offset: 0x277BB50 VA: 0x277BB50
	|-Dictionary<short, DateTime>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x277F550 Offset: 0x277F550 VA: 0x277F550
	|-Dictionary<short, double>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x2782F10 Offset: 0x2782F10 VA: 0x2782F10
	|-Dictionary<short, short>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x27868E0 Offset: 0x27868E0 VA: 0x27868E0
	|-Dictionary<short, object>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x278A1BC Offset: 0x278A1BC VA: 0x278A1BC
	|-Dictionary<short, float>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x278DAEC Offset: 0x278DAEC VA: 0x278DAEC
	|-Dictionary<int, bool>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x27913F0 Offset: 0x27913F0 VA: 0x27913F0
	|-Dictionary<int, byte>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x273D870 Offset: 0x273D870 VA: 0x273D870
	|-Dictionary<int, char>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x2741220 Offset: 0x2741220 VA: 0x2741220
	|-Dictionary<int, KeyValuePair<object, float>>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x2744C18 Offset: 0x2744C18 VA: 0x2744C18
	|-Dictionary<int, DateTime>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x2748618 Offset: 0x2748618 VA: 0x2748618
	|-Dictionary<int, double>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x274BF2C Offset: 0x274BF2C VA: 0x274BF2C
	|-Dictionary<int, short>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x274F824 Offset: 0x274F824 VA: 0x274F824
	|-Dictionary<int, int>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x275311C Offset: 0x275311C VA: 0x275311C
	|-Dictionary<int, Int32Enum>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x2756B08 Offset: 0x2756B08 VA: 0x2756B08
	|-Dictionary<int, long>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x275A504 Offset: 0x275A504 VA: 0x275A504
	|-Dictionary<int, IntPtr>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x275DEE0 Offset: 0x275DEE0 VA: 0x275DEE0
	|-Dictionary<int, object>.System.Collections.IDictionary.set_Item
	|-Dictionary<int, TerrainUtility.TerrainMap>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x27617BC Offset: 0x27617BC VA: 0x27617BC
	|-Dictionary<int, float>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x2765278 Offset: 0x2765278 VA: 0x2765278
	|-Dictionary<int, Vector3>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x2768BC0 Offset: 0x2768BC0 VA: 0x2768BC0
	|-Dictionary<Int32Enum, bool>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x276C5B0 Offset: 0x276C5B0 VA: 0x276C5B0
	|-Dictionary<Int32Enum, double>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x276FEB8 Offset: 0x276FEB8 VA: 0x276FEB8
	|-Dictionary<Int32Enum, int>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x27737B0 Offset: 0x27737B0 VA: 0x27737B0
	|-Dictionary<Int32Enum, Int32Enum>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x265120C Offset: 0x265120C VA: 0x265120C
	|-Dictionary<Int32Enum, object>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x2654AE8 Offset: 0x2654AE8 VA: 0x2654AE8
	|-Dictionary<Int32Enum, float>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x26584A4 Offset: 0x26584A4 VA: 0x26584A4
	|-Dictionary<long, object>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x265BE28 Offset: 0x265BE28 VA: 0x265BE28
	|-Dictionary<IntPtr, object>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x265FB8C Offset: 0x265FB8C VA: 0x265FB8C
	|-Dictionary<object, ES2Header>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x266398C Offset: 0x266398C VA: 0x266398C
	|-Dictionary<object, ES2Tag>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x26673E0 Offset: 0x26673E0 VA: 0x26673E0
	|-Dictionary<object, XPathNodeRef>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x266B044 Offset: 0x266B044 VA: 0x266B044
	|-Dictionary<object, SQLiteConnection.IndexInfo>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x271F7E8 Offset: 0x271F7E8 VA: 0x271F7E8
	|-Dictionary<object, bool>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x272323C Offset: 0x272323C VA: 0x272323C
	|-Dictionary<object, byte>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x2726C5C Offset: 0x2726C5C VA: 0x2726C5C
	|-Dictionary<object, Decimal>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x272A6A8 Offset: 0x272A6A8 VA: 0x272A6A8
	|-Dictionary<object, double>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x272E0FC Offset: 0x272E0FC VA: 0x272E0FC
	|-Dictionary<object, short>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x2731B50 Offset: 0x2731B50 VA: 0x2731B50
	|-Dictionary<object, int>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x27355A4 Offset: 0x27355A4 VA: 0x27355A4
	|-Dictionary<object, Int32Enum>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x2738FC4 Offset: 0x2738FC4 VA: 0x2738FC4
	|-Dictionary<object, object>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x26A47C0 Offset: 0x26A47C0 VA: 0x26A47C0
	|-Dictionary<object, ResourceLocator>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x26A8210 Offset: 0x26A8210 VA: 0x26A8210
	|-Dictionary<object, float>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x26ABC64 Offset: 0x26ABC64 VA: 0x26ABC64
	|-Dictionary<object, uint>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x26AF6B8 Offset: 0x26AF6B8 VA: 0x26AF6B8
	|-Dictionary<object, UInt32Enum>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x26B30D8 Offset: 0x26B30D8 VA: 0x26B30D8
	|-Dictionary<object, Playable>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x26B6AC8 Offset: 0x26B6AC8 VA: 0x26B6AC8
	|-Dictionary<HandleRef, object>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x26BA3B4 Offset: 0x26BA3B4 VA: 0x26BA3B4
	|-Dictionary<float, int>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x26BDCAC Offset: 0x26BDCAC VA: 0x26BDCAC
	|-Dictionary<uint, int>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x285E610 Offset: 0x285E610 VA: 0x285E610
	|-Dictionary<uint, object>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x2861FDC Offset: 0x2861FDC VA: 0x2861FDC
	|-Dictionary<ValueTuple<object, int>, object>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x2865964 Offset: 0x2865964 VA: 0x2865964
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x2869654 Offset: 0x2869654 VA: 0x2869654
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x286D49C Offset: 0x286D49C VA: 0x286D49C
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x2871020 Offset: 0x2871020 VA: 0x2871020
	|-Dictionary<Vector3, Vector3>.System.Collections.IDictionary.set_Item
	*/

	// RVA: -1 Offset: -1
	private static bool IsCompatibleKey(object key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CF140 Offset: 0x21CF140 VA: 0x21CF140
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.IsCompatibleKey
	|
	|-RVA: 0x21D2AE8 Offset: 0x21D2AE8 VA: 0x21D2AE8
	|-Dictionary<ChartItemIndex, object>.IsCompatibleKey
	|
	|-RVA: 0x2832D1C Offset: 0x2832D1C VA: 0x2832D1C
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.IsCompatibleKey
	|
	|-RVA: 0x28366DC Offset: 0x28366DC VA: 0x28366DC
	|-Dictionary<CompStatsInfo, object>.IsCompatibleKey
	|
	|-RVA: 0x283A188 Offset: 0x283A188 VA: 0x283A188
	|-Dictionary<XPathNodeRef, XPathNodeRef>.IsCompatibleKey
	|
	|-RVA: 0x283DB8C Offset: 0x283DB8C VA: 0x283DB8C
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.IsCompatibleKey
	|
	|-RVA: 0x284155C Offset: 0x284155C VA: 0x284155C
	|-Dictionary<KeyPair<object, object>, object>.IsCompatibleKey
	|
	|-RVA: 0x2844EF8 Offset: 0x2844EF8 VA: 0x2844EF8
	|-Dictionary<byte, CupWeekNumInfo>.IsCompatibleKey
	|
	|-RVA: 0x28488E0 Offset: 0x28488E0 VA: 0x28488E0
	|-Dictionary<byte, bool>.IsCompatibleKey
	|
	|-RVA: 0x26E9A00 Offset: 0x26E9A00 VA: 0x26E9A00
	|-Dictionary<byte, byte>.IsCompatibleKey
	|
	|-RVA: 0x26ED30C Offset: 0x26ED30C VA: 0x26ED30C
	|-Dictionary<byte, int>.IsCompatibleKey
	|
	|-RVA: 0x26F0CB4 Offset: 0x26F0CB4 VA: 0x26F0CB4
	|-Dictionary<byte, object>.IsCompatibleKey
	|
	|-RVA: 0x26F45B4 Offset: 0x26F45B4 VA: 0x26F45B4
	|-Dictionary<byte, float>.IsCompatibleKey
	|
	|-RVA: 0x26F7F98 Offset: 0x26F7F98 VA: 0x26F7F98
	|-Dictionary<KeyValuePair<object, object>, object>.IsCompatibleKey
	|
	|-RVA: 0x26FB974 Offset: 0x26FB974 VA: 0x26FB974
	|-Dictionary<DateTime, int>.IsCompatibleKey
	|
	|-RVA: 0x26FF310 Offset: 0x26FF310 VA: 0x26FF310
	|-Dictionary<double, object>.IsCompatibleKey
	|
	|-RVA: 0x2702CE0 Offset: 0x2702CE0 VA: 0x2702CE0
	|-Dictionary<Guid, object>.IsCompatibleKey
	|
	|-RVA: 0x2778518 Offset: 0x2778518 VA: 0x2778518
	|-Dictionary<short, byte>.IsCompatibleKey
	|
	|-RVA: 0x277BF08 Offset: 0x277BF08 VA: 0x277BF08
	|-Dictionary<short, DateTime>.IsCompatibleKey
	|
	|-RVA: 0x277F908 Offset: 0x277F908 VA: 0x277F908
	|-Dictionary<short, double>.IsCompatibleKey
	|
	|-RVA: 0x27832C8 Offset: 0x27832C8 VA: 0x27832C8
	|-Dictionary<short, short>.IsCompatibleKey
	|
	|-RVA: 0x2786C74 Offset: 0x2786C74 VA: 0x2786C74
	|-Dictionary<short, object>.IsCompatibleKey
	|
	|-RVA: 0x278A574 Offset: 0x278A574 VA: 0x278A574
	|-Dictionary<short, float>.IsCompatibleKey
	|
	|-RVA: 0x278DEA4 Offset: 0x278DEA4 VA: 0x278DEA4
	|-Dictionary<int, bool>.IsCompatibleKey
	|
	|-RVA: 0x27917A8 Offset: 0x27917A8 VA: 0x27917A8
	|-Dictionary<int, byte>.IsCompatibleKey
	|
	|-RVA: 0x273DC28 Offset: 0x273DC28 VA: 0x273DC28
	|-Dictionary<int, char>.IsCompatibleKey
	|
	|-RVA: 0x27415D8 Offset: 0x27415D8 VA: 0x27415D8
	|-Dictionary<int, KeyValuePair<object, float>>.IsCompatibleKey
	|
	|-RVA: 0x2744FD0 Offset: 0x2744FD0 VA: 0x2744FD0
	|-Dictionary<int, DateTime>.IsCompatibleKey
	|
	|-RVA: 0x27489D0 Offset: 0x27489D0 VA: 0x27489D0
	|-Dictionary<int, double>.IsCompatibleKey
	|
	|-RVA: 0x274C2E4 Offset: 0x274C2E4 VA: 0x274C2E4
	|-Dictionary<int, short>.IsCompatibleKey
	|
	|-RVA: 0x274FBDC Offset: 0x274FBDC VA: 0x274FBDC
	|-Dictionary<int, int>.IsCompatibleKey
	|
	|-RVA: 0x27534D4 Offset: 0x27534D4 VA: 0x27534D4
	|-Dictionary<int, Int32Enum>.IsCompatibleKey
	|
	|-RVA: 0x2756EC0 Offset: 0x2756EC0 VA: 0x2756EC0
	|-Dictionary<int, long>.IsCompatibleKey
	|
	|-RVA: 0x275A8BC Offset: 0x275A8BC VA: 0x275A8BC
	|-Dictionary<int, IntPtr>.IsCompatibleKey
	|
	|-RVA: 0x275E274 Offset: 0x275E274 VA: 0x275E274
	|-Dictionary<int, object>.IsCompatibleKey
	|
	|-RVA: 0x2761B74 Offset: 0x2761B74 VA: 0x2761B74
	|-Dictionary<int, float>.IsCompatibleKey
	|
	|-RVA: 0x2765634 Offset: 0x2765634 VA: 0x2765634
	|-Dictionary<int, Vector3>.IsCompatibleKey
	|
	|-RVA: 0x2768F78 Offset: 0x2768F78 VA: 0x2768F78
	|-Dictionary<Int32Enum, bool>.IsCompatibleKey
	|
	|-RVA: 0x276C968 Offset: 0x276C968 VA: 0x276C968
	|-Dictionary<Int32Enum, double>.IsCompatibleKey
	|
	|-RVA: 0x2770270 Offset: 0x2770270 VA: 0x2770270
	|-Dictionary<Int32Enum, int>.IsCompatibleKey
	|
	|-RVA: 0x2773B68 Offset: 0x2773B68 VA: 0x2773B68
	|-Dictionary<Int32Enum, Int32Enum>.IsCompatibleKey
	|
	|-RVA: 0x26515A0 Offset: 0x26515A0 VA: 0x26515A0
	|-Dictionary<Int32Enum, object>.IsCompatibleKey
	|
	|-RVA: 0x2654EA0 Offset: 0x2654EA0 VA: 0x2654EA0
	|-Dictionary<Int32Enum, float>.IsCompatibleKey
	|
	|-RVA: 0x2658838 Offset: 0x2658838 VA: 0x2658838
	|-Dictionary<long, object>.IsCompatibleKey
	|
	|-RVA: 0x265C1BC Offset: 0x265C1BC VA: 0x265C1BC
	|-Dictionary<IntPtr, object>.IsCompatibleKey
	|
	|-RVA: 0x265FF50 Offset: 0x265FF50 VA: 0x265FF50
	|-Dictionary<object, ES2Header>.IsCompatibleKey
	|
	|-RVA: 0x2663D50 Offset: 0x2663D50 VA: 0x2663D50
	|-Dictionary<object, ES2Tag>.IsCompatibleKey
	|
	|-RVA: 0x266778C Offset: 0x266778C VA: 0x266778C
	|-Dictionary<object, XPathNodeRef>.IsCompatibleKey
	|
	|-RVA: 0x266B400 Offset: 0x266B400 VA: 0x266B400
	|-Dictionary<object, SQLiteConnection.IndexInfo>.IsCompatibleKey
	|
	|-RVA: 0x271FB94 Offset: 0x271FB94 VA: 0x271FB94
	|-Dictionary<object, bool>.IsCompatibleKey
	|
	|-RVA: 0x27235E8 Offset: 0x27235E8 VA: 0x27235E8
	|-Dictionary<object, byte>.IsCompatibleKey
	|
	|-RVA: 0x2727008 Offset: 0x2727008 VA: 0x2727008
	|-Dictionary<object, Decimal>.IsCompatibleKey
	|
	|-RVA: 0x272AA54 Offset: 0x272AA54 VA: 0x272AA54
	|-Dictionary<object, double>.IsCompatibleKey
	|
	|-RVA: 0x272E4A8 Offset: 0x272E4A8 VA: 0x272E4A8
	|-Dictionary<object, short>.IsCompatibleKey
	|
	|-RVA: 0x2731EFC Offset: 0x2731EFC VA: 0x2731EFC
	|-Dictionary<object, int>.IsCompatibleKey
	|
	|-RVA: 0x2735950 Offset: 0x2735950 VA: 0x2735950
	|-Dictionary<object, Int32Enum>.IsCompatibleKey
	|
	|-RVA: 0x273934C Offset: 0x273934C VA: 0x273934C
	|-Dictionary<object, object>.IsCompatibleKey
	|
	|-RVA: 0x26A4B6C Offset: 0x26A4B6C VA: 0x26A4B6C
	|-Dictionary<object, ResourceLocator>.IsCompatibleKey
	|
	|-RVA: 0x26A85BC Offset: 0x26A85BC VA: 0x26A85BC
	|-Dictionary<object, float>.IsCompatibleKey
	|
	|-RVA: 0x26AC010 Offset: 0x26AC010 VA: 0x26AC010
	|-Dictionary<object, uint>.IsCompatibleKey
	|
	|-RVA: 0x26AFA64 Offset: 0x26AFA64 VA: 0x26AFA64
	|-Dictionary<object, UInt32Enum>.IsCompatibleKey
	|
	|-RVA: 0x26B3484 Offset: 0x26B3484 VA: 0x26B3484
	|-Dictionary<object, Playable>.IsCompatibleKey
	|
	|-RVA: 0x26B6E60 Offset: 0x26B6E60 VA: 0x26B6E60
	|-Dictionary<HandleRef, object>.IsCompatibleKey
	|
	|-RVA: 0x26BA76C Offset: 0x26BA76C VA: 0x26BA76C
	|-Dictionary<float, int>.IsCompatibleKey
	|
	|-RVA: 0x26BE064 Offset: 0x26BE064 VA: 0x26BE064
	|-Dictionary<uint, int>.IsCompatibleKey
	|
	|-RVA: 0x285E9A4 Offset: 0x285E9A4 VA: 0x285E9A4
	|-Dictionary<uint, object>.IsCompatibleKey
	|
	|-RVA: 0x2862374 Offset: 0x2862374 VA: 0x2862374
	|-Dictionary<ValueTuple<object, int>, object>.IsCompatibleKey
	|
	|-RVA: 0x2865CF8 Offset: 0x2865CF8 VA: 0x2865CF8
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.IsCompatibleKey
	|
	|-RVA: 0x2869A24 Offset: 0x2869A24 VA: 0x2869A24
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.IsCompatibleKey
	|
	|-RVA: 0x286D880 Offset: 0x286D880 VA: 0x286D880
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.IsCompatibleKey
	|
	|-RVA: 0x28713F0 Offset: 0x28713F0 VA: 0x28713F0
	|-Dictionary<Vector3, Vector3>.IsCompatibleKey
	*/

	// RVA: -1 Offset: -1 Slot: 26
	private void System.Collections.IDictionary.Add(object key, object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CF20C Offset: 0x21CF20C VA: 0x21CF20C
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x21D2BB4 Offset: 0x21D2BB4 VA: 0x21D2BB4
	|-Dictionary<ChartItemIndex, object>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x2832DE8 Offset: 0x2832DE8 VA: 0x2832DE8
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x28367A8 Offset: 0x28367A8 VA: 0x28367A8
	|-Dictionary<CompStatsInfo, object>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x283A254 Offset: 0x283A254 VA: 0x283A254
	|-Dictionary<XPathNodeRef, XPathNodeRef>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x283DC58 Offset: 0x283DC58 VA: 0x283DC58
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x2841628 Offset: 0x2841628 VA: 0x2841628
	|-Dictionary<KeyPair<object, object>, object>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x2844FC4 Offset: 0x2844FC4 VA: 0x2844FC4
	|-Dictionary<byte, CupWeekNumInfo>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x28489AC Offset: 0x28489AC VA: 0x28489AC
	|-Dictionary<byte, bool>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x26E9ACC Offset: 0x26E9ACC VA: 0x26E9ACC
	|-Dictionary<byte, byte>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x26ED3D8 Offset: 0x26ED3D8 VA: 0x26ED3D8
	|-Dictionary<byte, int>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x26F0D80 Offset: 0x26F0D80 VA: 0x26F0D80
	|-Dictionary<byte, object>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x26F4680 Offset: 0x26F4680 VA: 0x26F4680
	|-Dictionary<byte, float>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x26F8064 Offset: 0x26F8064 VA: 0x26F8064
	|-Dictionary<KeyValuePair<object, object>, object>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x26FBA40 Offset: 0x26FBA40 VA: 0x26FBA40
	|-Dictionary<DateTime, int>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x26FF3DC Offset: 0x26FF3DC VA: 0x26FF3DC
	|-Dictionary<double, object>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x2702DAC Offset: 0x2702DAC VA: 0x2702DAC
	|-Dictionary<Guid, object>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x27785E4 Offset: 0x27785E4 VA: 0x27785E4
	|-Dictionary<short, byte>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x277BFD4 Offset: 0x277BFD4 VA: 0x277BFD4
	|-Dictionary<short, DateTime>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x277F9D4 Offset: 0x277F9D4 VA: 0x277F9D4
	|-Dictionary<short, double>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x2783394 Offset: 0x2783394 VA: 0x2783394
	|-Dictionary<short, short>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x2786D40 Offset: 0x2786D40 VA: 0x2786D40
	|-Dictionary<short, object>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x278A640 Offset: 0x278A640 VA: 0x278A640
	|-Dictionary<short, float>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x278DF70 Offset: 0x278DF70 VA: 0x278DF70
	|-Dictionary<int, bool>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x2791874 Offset: 0x2791874 VA: 0x2791874
	|-Dictionary<int, byte>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x273DCF4 Offset: 0x273DCF4 VA: 0x273DCF4
	|-Dictionary<int, char>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x27416A4 Offset: 0x27416A4 VA: 0x27416A4
	|-Dictionary<int, KeyValuePair<object, float>>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x274509C Offset: 0x274509C VA: 0x274509C
	|-Dictionary<int, DateTime>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x2748A9C Offset: 0x2748A9C VA: 0x2748A9C
	|-Dictionary<int, double>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x274C3B0 Offset: 0x274C3B0 VA: 0x274C3B0
	|-Dictionary<int, short>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x274FCA8 Offset: 0x274FCA8 VA: 0x274FCA8
	|-Dictionary<int, int>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x27535A0 Offset: 0x27535A0 VA: 0x27535A0
	|-Dictionary<int, Int32Enum>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x2756F8C Offset: 0x2756F8C VA: 0x2756F8C
	|-Dictionary<int, long>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x275A988 Offset: 0x275A988 VA: 0x275A988
	|-Dictionary<int, IntPtr>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x275E340 Offset: 0x275E340 VA: 0x275E340
	|-Dictionary<int, object>.System.Collections.IDictionary.Add
	|-Dictionary<int, TerrainUtility.TerrainMap>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x2761C40 Offset: 0x2761C40 VA: 0x2761C40
	|-Dictionary<int, float>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x2765700 Offset: 0x2765700 VA: 0x2765700
	|-Dictionary<int, Vector3>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x2769044 Offset: 0x2769044 VA: 0x2769044
	|-Dictionary<Int32Enum, bool>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x276CA34 Offset: 0x276CA34 VA: 0x276CA34
	|-Dictionary<Int32Enum, double>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x277033C Offset: 0x277033C VA: 0x277033C
	|-Dictionary<Int32Enum, int>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x2773C34 Offset: 0x2773C34 VA: 0x2773C34
	|-Dictionary<Int32Enum, Int32Enum>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x265166C Offset: 0x265166C VA: 0x265166C
	|-Dictionary<Int32Enum, object>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x2654F6C Offset: 0x2654F6C VA: 0x2654F6C
	|-Dictionary<Int32Enum, float>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x2658904 Offset: 0x2658904 VA: 0x2658904
	|-Dictionary<long, object>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x265C288 Offset: 0x265C288 VA: 0x265C288
	|-Dictionary<IntPtr, object>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x266001C Offset: 0x266001C VA: 0x266001C
	|-Dictionary<object, ES2Header>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x2663E1C Offset: 0x2663E1C VA: 0x2663E1C
	|-Dictionary<object, ES2Tag>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x2667858 Offset: 0x2667858 VA: 0x2667858
	|-Dictionary<object, XPathNodeRef>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x266B4CC Offset: 0x266B4CC VA: 0x266B4CC
	|-Dictionary<object, SQLiteConnection.IndexInfo>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x271FC60 Offset: 0x271FC60 VA: 0x271FC60
	|-Dictionary<object, bool>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x27236B4 Offset: 0x27236B4 VA: 0x27236B4
	|-Dictionary<object, byte>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x27270D4 Offset: 0x27270D4 VA: 0x27270D4
	|-Dictionary<object, Decimal>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x272AB20 Offset: 0x272AB20 VA: 0x272AB20
	|-Dictionary<object, double>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x272E574 Offset: 0x272E574 VA: 0x272E574
	|-Dictionary<object, short>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x2731FC8 Offset: 0x2731FC8 VA: 0x2731FC8
	|-Dictionary<object, int>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x2735A1C Offset: 0x2735A1C VA: 0x2735A1C
	|-Dictionary<object, Int32Enum>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x2739418 Offset: 0x2739418 VA: 0x2739418
	|-Dictionary<object, object>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x26A4C38 Offset: 0x26A4C38 VA: 0x26A4C38
	|-Dictionary<object, ResourceLocator>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x26A8688 Offset: 0x26A8688 VA: 0x26A8688
	|-Dictionary<object, float>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x26AC0DC Offset: 0x26AC0DC VA: 0x26AC0DC
	|-Dictionary<object, uint>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x26AFB30 Offset: 0x26AFB30 VA: 0x26AFB30
	|-Dictionary<object, UInt32Enum>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x26B3550 Offset: 0x26B3550 VA: 0x26B3550
	|-Dictionary<object, Playable>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x26B6F2C Offset: 0x26B6F2C VA: 0x26B6F2C
	|-Dictionary<HandleRef, object>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x26BA838 Offset: 0x26BA838 VA: 0x26BA838
	|-Dictionary<float, int>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x26BE130 Offset: 0x26BE130 VA: 0x26BE130
	|-Dictionary<uint, int>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x285EA70 Offset: 0x285EA70 VA: 0x285EA70
	|-Dictionary<uint, object>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x2862440 Offset: 0x2862440 VA: 0x2862440
	|-Dictionary<ValueTuple<object, int>, object>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x2865DC4 Offset: 0x2865DC4 VA: 0x2865DC4
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x2869AF0 Offset: 0x2869AF0 VA: 0x2869AF0
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x286D94C Offset: 0x286D94C VA: 0x286D94C
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x28714BC Offset: 0x28714BC VA: 0x28714BC
	|-Dictionary<Vector3, Vector3>.System.Collections.IDictionary.Add
	*/

	// RVA: -1 Offset: -1 Slot: 25
	private bool System.Collections.IDictionary.Contains(object key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CF5C8 Offset: 0x21CF5C8 VA: 0x21CF5C8
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x21D2F48 Offset: 0x21D2F48 VA: 0x21D2F48
	|-Dictionary<ChartItemIndex, object>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x28331B4 Offset: 0x28331B4 VA: 0x28331B4
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x2836B3C Offset: 0x2836B3C VA: 0x2836B3C
	|-Dictionary<CompStatsInfo, object>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x283A610 Offset: 0x283A610 VA: 0x283A610
	|-Dictionary<XPathNodeRef, XPathNodeRef>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x283DFF0 Offset: 0x283DFF0 VA: 0x283DFF0
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x28419C0 Offset: 0x28419C0 VA: 0x28419C0
	|-Dictionary<KeyPair<object, object>, object>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x284537C Offset: 0x284537C VA: 0x284537C
	|-Dictionary<byte, CupWeekNumInfo>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x2848D64 Offset: 0x2848D64 VA: 0x2848D64
	|-Dictionary<byte, bool>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x26E9E84 Offset: 0x26E9E84 VA: 0x26E9E84
	|-Dictionary<byte, byte>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x26ED790 Offset: 0x26ED790 VA: 0x26ED790
	|-Dictionary<byte, int>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x26F1114 Offset: 0x26F1114 VA: 0x26F1114
	|-Dictionary<byte, object>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x26F4A38 Offset: 0x26F4A38 VA: 0x26F4A38
	|-Dictionary<byte, float>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x26F83FC Offset: 0x26F83FC VA: 0x26F83FC
	|-Dictionary<KeyValuePair<object, object>, object>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x26FBDF8 Offset: 0x26FBDF8 VA: 0x26FBDF8
	|-Dictionary<DateTime, int>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x26FF770 Offset: 0x26FF770 VA: 0x26FF770
	|-Dictionary<double, object>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x2703144 Offset: 0x2703144 VA: 0x2703144
	|-Dictionary<Guid, object>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x277899C Offset: 0x277899C VA: 0x277899C
	|-Dictionary<short, byte>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x277C38C Offset: 0x277C38C VA: 0x277C38C
	|-Dictionary<short, DateTime>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x277FD8C Offset: 0x277FD8C VA: 0x277FD8C
	|-Dictionary<short, double>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x278374C Offset: 0x278374C VA: 0x278374C
	|-Dictionary<short, short>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x27870D4 Offset: 0x27870D4 VA: 0x27870D4
	|-Dictionary<short, object>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x278A9F8 Offset: 0x278A9F8 VA: 0x278A9F8
	|-Dictionary<short, float>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x278E328 Offset: 0x278E328 VA: 0x278E328
	|-Dictionary<int, bool>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x2791C2C Offset: 0x2791C2C VA: 0x2791C2C
	|-Dictionary<int, byte>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x273E0AC Offset: 0x273E0AC VA: 0x273E0AC
	|-Dictionary<int, char>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x2741A5C Offset: 0x2741A5C VA: 0x2741A5C
	|-Dictionary<int, KeyValuePair<object, float>>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x2745454 Offset: 0x2745454 VA: 0x2745454
	|-Dictionary<int, DateTime>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x2748E54 Offset: 0x2748E54 VA: 0x2748E54
	|-Dictionary<int, double>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x274C768 Offset: 0x274C768 VA: 0x274C768
	|-Dictionary<int, short>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x2750060 Offset: 0x2750060 VA: 0x2750060
	|-Dictionary<int, int>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x2753958 Offset: 0x2753958 VA: 0x2753958
	|-Dictionary<int, Int32Enum>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x2757344 Offset: 0x2757344 VA: 0x2757344
	|-Dictionary<int, long>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x275AD40 Offset: 0x275AD40 VA: 0x275AD40
	|-Dictionary<int, IntPtr>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x275E6D4 Offset: 0x275E6D4 VA: 0x275E6D4
	|-Dictionary<int, object>.System.Collections.IDictionary.Contains
	|-Dictionary<int, TerrainUtility.TerrainMap>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x2761FF8 Offset: 0x2761FF8 VA: 0x2761FF8
	|-Dictionary<int, float>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x2765ABC Offset: 0x2765ABC VA: 0x2765ABC
	|-Dictionary<int, Vector3>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x27693FC Offset: 0x27693FC VA: 0x27693FC
	|-Dictionary<Int32Enum, bool>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x276CDEC Offset: 0x276CDEC VA: 0x276CDEC
	|-Dictionary<Int32Enum, double>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x27706F4 Offset: 0x27706F4 VA: 0x27706F4
	|-Dictionary<Int32Enum, int>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x2773FEC Offset: 0x2773FEC VA: 0x2773FEC
	|-Dictionary<Int32Enum, Int32Enum>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x2651A00 Offset: 0x2651A00 VA: 0x2651A00
	|-Dictionary<Int32Enum, object>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x2655324 Offset: 0x2655324 VA: 0x2655324
	|-Dictionary<Int32Enum, float>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x2658C98 Offset: 0x2658C98 VA: 0x2658C98
	|-Dictionary<long, object>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x265C61C Offset: 0x265C61C VA: 0x265C61C
	|-Dictionary<IntPtr, object>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x26603E0 Offset: 0x26603E0 VA: 0x26603E0
	|-Dictionary<object, ES2Header>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x26641E0 Offset: 0x26641E0 VA: 0x26641E0
	|-Dictionary<object, ES2Tag>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x2667C04 Offset: 0x2667C04 VA: 0x2667C04
	|-Dictionary<object, XPathNodeRef>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x266B888 Offset: 0x266B888 VA: 0x266B888
	|-Dictionary<object, SQLiteConnection.IndexInfo>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x272000C Offset: 0x272000C VA: 0x272000C
	|-Dictionary<object, bool>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x2723A60 Offset: 0x2723A60 VA: 0x2723A60
	|-Dictionary<object, byte>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x2727480 Offset: 0x2727480 VA: 0x2727480
	|-Dictionary<object, Decimal>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x272AECC Offset: 0x272AECC VA: 0x272AECC
	|-Dictionary<object, double>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x272E920 Offset: 0x272E920 VA: 0x272E920
	|-Dictionary<object, short>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x2732374 Offset: 0x2732374 VA: 0x2732374
	|-Dictionary<object, int>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x2735DC8 Offset: 0x2735DC8 VA: 0x2735DC8
	|-Dictionary<object, Int32Enum>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x27397A0 Offset: 0x27397A0 VA: 0x27397A0
	|-Dictionary<object, object>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x26A4FE4 Offset: 0x26A4FE4 VA: 0x26A4FE4
	|-Dictionary<object, ResourceLocator>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x26A8A34 Offset: 0x26A8A34 VA: 0x26A8A34
	|-Dictionary<object, float>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x26AC488 Offset: 0x26AC488 VA: 0x26AC488
	|-Dictionary<object, uint>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x26AFEDC Offset: 0x26AFEDC VA: 0x26AFEDC
	|-Dictionary<object, UInt32Enum>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x26B38FC Offset: 0x26B38FC VA: 0x26B38FC
	|-Dictionary<object, Playable>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x26B72C4 Offset: 0x26B72C4 VA: 0x26B72C4
	|-Dictionary<HandleRef, object>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x26BABF0 Offset: 0x26BABF0 VA: 0x26BABF0
	|-Dictionary<float, int>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x26BE4E8 Offset: 0x26BE4E8 VA: 0x26BE4E8
	|-Dictionary<uint, int>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x285EE04 Offset: 0x285EE04 VA: 0x285EE04
	|-Dictionary<uint, object>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x28627D8 Offset: 0x28627D8 VA: 0x28627D8
	|-Dictionary<ValueTuple<object, int>, object>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x2866158 Offset: 0x2866158 VA: 0x2866158
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x2869EC0 Offset: 0x2869EC0 VA: 0x2869EC0
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x286DD30 Offset: 0x286DD30 VA: 0x286DD30
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x287188C Offset: 0x287188C VA: 0x287188C
	|-Dictionary<Vector3, Vector3>.System.Collections.IDictionary.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 29
	private IDictionaryEnumerator System.Collections.IDictionary.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CF6A0 Offset: 0x21CF6A0 VA: 0x21CF6A0
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x21D3020 Offset: 0x21D3020 VA: 0x21D3020
	|-Dictionary<ChartItemIndex, object>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x2833290 Offset: 0x2833290 VA: 0x2833290
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x2836C14 Offset: 0x2836C14 VA: 0x2836C14
	|-Dictionary<CompStatsInfo, object>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x283A6E8 Offset: 0x283A6E8 VA: 0x283A6E8
	|-Dictionary<XPathNodeRef, XPathNodeRef>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x283E0C8 Offset: 0x283E0C8 VA: 0x283E0C8
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x2841A98 Offset: 0x2841A98 VA: 0x2841A98
	|-Dictionary<KeyPair<object, object>, object>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x2845454 Offset: 0x2845454 VA: 0x2845454
	|-Dictionary<byte, CupWeekNumInfo>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x2848E3C Offset: 0x2848E3C VA: 0x2848E3C
	|-Dictionary<byte, bool>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x26E9F5C Offset: 0x26E9F5C VA: 0x26E9F5C
	|-Dictionary<byte, byte>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x26ED868 Offset: 0x26ED868 VA: 0x26ED868
	|-Dictionary<byte, int>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x26F11EC Offset: 0x26F11EC VA: 0x26F11EC
	|-Dictionary<byte, object>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x26F4B10 Offset: 0x26F4B10 VA: 0x26F4B10
	|-Dictionary<byte, float>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x26F84D4 Offset: 0x26F84D4 VA: 0x26F84D4
	|-Dictionary<KeyValuePair<object, object>, object>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x26FBED0 Offset: 0x26FBED0 VA: 0x26FBED0
	|-Dictionary<DateTime, int>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x26FF848 Offset: 0x26FF848 VA: 0x26FF848
	|-Dictionary<double, object>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x270321C Offset: 0x270321C VA: 0x270321C
	|-Dictionary<Guid, object>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x2778A74 Offset: 0x2778A74 VA: 0x2778A74
	|-Dictionary<short, byte>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x277C464 Offset: 0x277C464 VA: 0x277C464
	|-Dictionary<short, DateTime>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x277FE64 Offset: 0x277FE64 VA: 0x277FE64
	|-Dictionary<short, double>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x2783824 Offset: 0x2783824 VA: 0x2783824
	|-Dictionary<short, short>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x27871AC Offset: 0x27871AC VA: 0x27871AC
	|-Dictionary<short, object>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x278AAD0 Offset: 0x278AAD0 VA: 0x278AAD0
	|-Dictionary<short, float>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x278E400 Offset: 0x278E400 VA: 0x278E400
	|-Dictionary<int, bool>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x2791D04 Offset: 0x2791D04 VA: 0x2791D04
	|-Dictionary<int, byte>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x273E184 Offset: 0x273E184 VA: 0x273E184
	|-Dictionary<int, char>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x2741B34 Offset: 0x2741B34 VA: 0x2741B34
	|-Dictionary<int, KeyValuePair<object, float>>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x274552C Offset: 0x274552C VA: 0x274552C
	|-Dictionary<int, DateTime>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x2748F2C Offset: 0x2748F2C VA: 0x2748F2C
	|-Dictionary<int, double>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x274C840 Offset: 0x274C840 VA: 0x274C840
	|-Dictionary<int, short>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x2750138 Offset: 0x2750138 VA: 0x2750138
	|-Dictionary<int, int>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x2753A30 Offset: 0x2753A30 VA: 0x2753A30
	|-Dictionary<int, Int32Enum>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x275741C Offset: 0x275741C VA: 0x275741C
	|-Dictionary<int, long>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x275AE18 Offset: 0x275AE18 VA: 0x275AE18
	|-Dictionary<int, IntPtr>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x275E7AC Offset: 0x275E7AC VA: 0x275E7AC
	|-Dictionary<int, object>.System.Collections.IDictionary.GetEnumerator
	|-Dictionary<int, TerrainUtility.TerrainMap>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x27620D0 Offset: 0x27620D0 VA: 0x27620D0
	|-Dictionary<int, float>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x2765B94 Offset: 0x2765B94 VA: 0x2765B94
	|-Dictionary<int, Vector3>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x27694D4 Offset: 0x27694D4 VA: 0x27694D4
	|-Dictionary<Int32Enum, bool>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x276CEC4 Offset: 0x276CEC4 VA: 0x276CEC4
	|-Dictionary<Int32Enum, double>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x27707CC Offset: 0x27707CC VA: 0x27707CC
	|-Dictionary<Int32Enum, int>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x27740C4 Offset: 0x27740C4 VA: 0x27740C4
	|-Dictionary<Int32Enum, Int32Enum>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x2651AD8 Offset: 0x2651AD8 VA: 0x2651AD8
	|-Dictionary<Int32Enum, object>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x26553FC Offset: 0x26553FC VA: 0x26553FC
	|-Dictionary<Int32Enum, float>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x2658D70 Offset: 0x2658D70 VA: 0x2658D70
	|-Dictionary<long, object>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x265C6F4 Offset: 0x265C6F4 VA: 0x265C6F4
	|-Dictionary<IntPtr, object>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x26604B4 Offset: 0x26604B4 VA: 0x26604B4
	|-Dictionary<object, ES2Header>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x26642B4 Offset: 0x26642B4 VA: 0x26642B4
	|-Dictionary<object, ES2Tag>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x2667CD8 Offset: 0x2667CD8 VA: 0x2667CD8
	|-Dictionary<object, XPathNodeRef>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x266B95C Offset: 0x266B95C VA: 0x266B95C
	|-Dictionary<object, SQLiteConnection.IndexInfo>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x27200E0 Offset: 0x27200E0 VA: 0x27200E0
	|-Dictionary<object, bool>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x2723B34 Offset: 0x2723B34 VA: 0x2723B34
	|-Dictionary<object, byte>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x2727554 Offset: 0x2727554 VA: 0x2727554
	|-Dictionary<object, Decimal>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x272AFA0 Offset: 0x272AFA0 VA: 0x272AFA0
	|-Dictionary<object, double>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x272E9F4 Offset: 0x272E9F4 VA: 0x272E9F4
	|-Dictionary<object, short>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x2732448 Offset: 0x2732448 VA: 0x2732448
	|-Dictionary<object, int>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x2735E9C Offset: 0x2735E9C VA: 0x2735E9C
	|-Dictionary<object, Int32Enum>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x2739874 Offset: 0x2739874 VA: 0x2739874
	|-Dictionary<object, object>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x26A50B8 Offset: 0x26A50B8 VA: 0x26A50B8
	|-Dictionary<object, ResourceLocator>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x26A8B08 Offset: 0x26A8B08 VA: 0x26A8B08
	|-Dictionary<object, float>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x26AC55C Offset: 0x26AC55C VA: 0x26AC55C
	|-Dictionary<object, uint>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x26AFFB0 Offset: 0x26AFFB0 VA: 0x26AFFB0
	|-Dictionary<object, UInt32Enum>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x26B39D0 Offset: 0x26B39D0 VA: 0x26B39D0
	|-Dictionary<object, Playable>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x26B739C Offset: 0x26B739C VA: 0x26B739C
	|-Dictionary<HandleRef, object>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x26BACC8 Offset: 0x26BACC8 VA: 0x26BACC8
	|-Dictionary<float, int>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x26BE5C0 Offset: 0x26BE5C0 VA: 0x26BE5C0
	|-Dictionary<uint, int>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x285EEDC Offset: 0x285EEDC VA: 0x285EEDC
	|-Dictionary<uint, object>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x28628B0 Offset: 0x28628B0 VA: 0x28628B0
	|-Dictionary<ValueTuple<object, int>, object>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x2866230 Offset: 0x2866230 VA: 0x2866230
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x2869F98 Offset: 0x2869F98 VA: 0x2869F98
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x286DE0C Offset: 0x286DE0C VA: 0x286DE0C
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x2871968 Offset: 0x2871968 VA: 0x2871968
	|-Dictionary<Vector3, Vector3>.System.Collections.IDictionary.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 30
	private void System.Collections.IDictionary.Remove(object key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21CF724 Offset: 0x21CF724 VA: 0x21CF724
	|-Dictionary<ChartSparseDataSource.KeyElement, double>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x21D30A8 Offset: 0x21D30A8 VA: 0x21D30A8
	|-Dictionary<ChartItemIndex, object>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x2833314 Offset: 0x2833314 VA: 0x2833314
	|-Dictionary<DoubleVector3, KeyValuePair<object, object>>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x2836C9C Offset: 0x2836C9C VA: 0x2836C9C
	|-Dictionary<CompStatsInfo, object>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x283A77C Offset: 0x283A77C VA: 0x283A77C
	|-Dictionary<XPathNodeRef, XPathNodeRef>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x283E14C Offset: 0x283E14C VA: 0x283E14C
	|-Dictionary<BSYMMGR.TypeArrayKey, object>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x2841B1C Offset: 0x2841B1C VA: 0x2841B1C
	|-Dictionary<KeyPair<object, object>, object>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x28454D8 Offset: 0x28454D8 VA: 0x28454D8
	|-Dictionary<byte, CupWeekNumInfo>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x2848EB8 Offset: 0x2848EB8 VA: 0x2848EB8
	|-Dictionary<byte, bool>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x26E9FD8 Offset: 0x26E9FD8 VA: 0x26E9FD8
	|-Dictionary<byte, byte>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x26ED8E0 Offset: 0x26ED8E0 VA: 0x26ED8E0
	|-Dictionary<byte, int>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x26F1274 Offset: 0x26F1274 VA: 0x26F1274
	|-Dictionary<byte, object>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x26F4B88 Offset: 0x26F4B88 VA: 0x26F4B88
	|-Dictionary<byte, float>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x26F8558 Offset: 0x26F8558 VA: 0x26F8558
	|-Dictionary<KeyValuePair<object, object>, object>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x26FBF58 Offset: 0x26FBF58 VA: 0x26FBF58
	|-Dictionary<DateTime, int>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x26FF8D0 Offset: 0x26FF8D0 VA: 0x26FF8D0
	|-Dictionary<double, object>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x27032A0 Offset: 0x27032A0 VA: 0x27032A0
	|-Dictionary<Guid, object>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x2778AF0 Offset: 0x2778AF0 VA: 0x2778AF0
	|-Dictionary<short, byte>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x277C4EC Offset: 0x277C4EC VA: 0x277C4EC
	|-Dictionary<short, DateTime>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x277FEEC Offset: 0x277FEEC VA: 0x277FEEC
	|-Dictionary<short, double>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x27838A0 Offset: 0x27838A0 VA: 0x27838A0
	|-Dictionary<short, short>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x2787234 Offset: 0x2787234 VA: 0x2787234
	|-Dictionary<short, object>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x278AB48 Offset: 0x278AB48 VA: 0x278AB48
	|-Dictionary<short, float>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x278E478 Offset: 0x278E478 VA: 0x278E478
	|-Dictionary<int, bool>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x2791D7C Offset: 0x2791D7C VA: 0x2791D7C
	|-Dictionary<int, byte>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x273E1FC Offset: 0x273E1FC VA: 0x273E1FC
	|-Dictionary<int, char>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x2741BB8 Offset: 0x2741BB8 VA: 0x2741BB8
	|-Dictionary<int, KeyValuePair<object, float>>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x27455B4 Offset: 0x27455B4 VA: 0x27455B4
	|-Dictionary<int, DateTime>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x2748FB4 Offset: 0x2748FB4 VA: 0x2748FB4
	|-Dictionary<int, double>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x274C8B8 Offset: 0x274C8B8 VA: 0x274C8B8
	|-Dictionary<int, short>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x27501B0 Offset: 0x27501B0 VA: 0x27501B0
	|-Dictionary<int, int>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x2753AA8 Offset: 0x2753AA8 VA: 0x2753AA8
	|-Dictionary<int, Int32Enum>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x27574A4 Offset: 0x27574A4 VA: 0x27574A4
	|-Dictionary<int, long>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x275AEA0 Offset: 0x275AEA0 VA: 0x275AEA0
	|-Dictionary<int, IntPtr>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x275E834 Offset: 0x275E834 VA: 0x275E834
	|-Dictionary<int, object>.System.Collections.IDictionary.Remove
	|-Dictionary<int, TerrainUtility.TerrainMap>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x2762148 Offset: 0x2762148 VA: 0x2762148
	|-Dictionary<int, float>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x2765C1C Offset: 0x2765C1C VA: 0x2765C1C
	|-Dictionary<int, Vector3>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x276954C Offset: 0x276954C VA: 0x276954C
	|-Dictionary<Int32Enum, bool>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x276CF4C Offset: 0x276CF4C VA: 0x276CF4C
	|-Dictionary<Int32Enum, double>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x2770844 Offset: 0x2770844 VA: 0x2770844
	|-Dictionary<Int32Enum, int>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x277413C Offset: 0x277413C VA: 0x277413C
	|-Dictionary<Int32Enum, Int32Enum>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x2651B60 Offset: 0x2651B60 VA: 0x2651B60
	|-Dictionary<Int32Enum, object>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x2655474 Offset: 0x2655474 VA: 0x2655474
	|-Dictionary<Int32Enum, float>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x2658DF8 Offset: 0x2658DF8 VA: 0x2658DF8
	|-Dictionary<long, object>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x265C77C Offset: 0x265C77C VA: 0x265C77C
	|-Dictionary<IntPtr, object>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x2660548 Offset: 0x2660548 VA: 0x2660548
	|-Dictionary<object, ES2Header>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x2664340 Offset: 0x2664340 VA: 0x2664340
	|-Dictionary<object, ES2Tag>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x2667D5C Offset: 0x2667D5C VA: 0x2667D5C
	|-Dictionary<object, XPathNodeRef>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x266B9E0 Offset: 0x266B9E0 VA: 0x266B9E0
	|-Dictionary<object, SQLiteConnection.IndexInfo>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x2720168 Offset: 0x2720168 VA: 0x2720168
	|-Dictionary<object, bool>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x2723BBC Offset: 0x2723BBC VA: 0x2723BBC
	|-Dictionary<object, byte>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x27275D8 Offset: 0x27275D8 VA: 0x27275D8
	|-Dictionary<object, Decimal>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x272B028 Offset: 0x272B028 VA: 0x272B028
	|-Dictionary<object, double>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x272EA7C Offset: 0x272EA7C VA: 0x272EA7C
	|-Dictionary<object, short>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x27324D0 Offset: 0x27324D0 VA: 0x27324D0
	|-Dictionary<object, int>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x2735F24 Offset: 0x2735F24 VA: 0x2735F24
	|-Dictionary<object, Int32Enum>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x27398FC Offset: 0x27398FC VA: 0x27398FC
	|-Dictionary<object, object>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x26A513C Offset: 0x26A513C VA: 0x26A513C
	|-Dictionary<object, ResourceLocator>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x26A8B90 Offset: 0x26A8B90 VA: 0x26A8B90
	|-Dictionary<object, float>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x26AC5E4 Offset: 0x26AC5E4 VA: 0x26AC5E4
	|-Dictionary<object, uint>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x26B0038 Offset: 0x26B0038 VA: 0x26B0038
	|-Dictionary<object, UInt32Enum>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x26B3A54 Offset: 0x26B3A54 VA: 0x26B3A54
	|-Dictionary<object, Playable>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x26B7420 Offset: 0x26B7420 VA: 0x26B7420
	|-Dictionary<HandleRef, object>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x26BAD40 Offset: 0x26BAD40 VA: 0x26BAD40
	|-Dictionary<float, int>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x26BE638 Offset: 0x26BE638 VA: 0x26BE638
	|-Dictionary<uint, int>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x285EF64 Offset: 0x285EF64 VA: 0x285EF64
	|-Dictionary<uint, object>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x2862934 Offset: 0x2862934 VA: 0x2862934
	|-Dictionary<ValueTuple<object, int>, object>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x28662B8 Offset: 0x28662B8 VA: 0x28662B8
	|-Dictionary<TerrainUtility.TerrainMap.TileCoord, object>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x286A02C Offset: 0x286A02C VA: 0x286A02C
	|-Dictionary<Vector2Int, HalfEdgeMesh.HalfEdge>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x286DEA0 Offset: 0x286DEA0 VA: 0x286DEA0
	|-Dictionary<Vector3, HalfEdgeMesh.Vertex>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x28719EC Offset: 0x28719EC VA: 0x28719EC
	|-Dictionary<Vector3, Vector3>.System.Collections.IDictionary.Remove
	*/
}

// Namespace: 
