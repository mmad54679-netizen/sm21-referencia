// namespace: (global)
// kind: struct
// source: dump.cs lines 19865-27018

internal struct Array.InternalEnumerator<T> : IEnumerator<T>, IDisposable, IEnumerator // TypeDefIndex: 116
{
	// Fields
	private readonly Array array; // 0x0
	private int idx; // 0x0

	// Properties
	public T Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(Array array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF3AD18 Offset: 0xF3AD18 VA: 0xF3AD18
	|-Array.InternalEnumerator<BidStackData>..ctor
	|
	|-RVA: 0xF3AD50 Offset: 0xF3AD50 VA: 0xF3AD50
	|-Array.InternalEnumerator<ButtonInfo>..ctor
	|
	|-RVA: 0xF3AD88 Offset: 0xF3AD88 VA: 0xF3AD88
	|-Array.InternalEnumerator<CandleChartData.CandleValue>..ctor
	|
	|-RVA: 0xF3ADC0 Offset: 0xF3ADC0 VA: 0xF3ADC0
	|-Array.InternalEnumerator<ChartSparseDataSource.KeyElement>..ctor
	|
	|-RVA: 0xF3ADF8 Offset: 0xF3ADF8 VA: 0xF3ADF8
	|-Array.InternalEnumerator<ChartItemIndex>..ctor
	|
	|-RVA: 0xF3AE30 Offset: 0xF3AE30 VA: 0xF3AE30
	|-Array.InternalEnumerator<DoubleVector2>..ctor
	|
	|-RVA: 0xF3AE68 Offset: 0xF3AE68 VA: 0xF3AE68
	|-Array.InternalEnumerator<DoubleVector3>..ctor
	|
	|-RVA: 0xF3AEA0 Offset: 0xF3AEA0 VA: 0xF3AEA0
	|-Array.InternalEnumerator<MixedSeriesGenericValue>..ctor
	|
	|-RVA: 0xF3AED8 Offset: 0xF3AED8 VA: 0xF3AED8
	|-Array.InternalEnumerator<ChosenLeague.ClubValue>..ctor
	|
	|-RVA: 0xF3AF10 Offset: 0xF3AF10 VA: 0xF3AF10
	|-Array.InternalEnumerator<CameraState.CustomBlendable>..ctor
	|
	|-RVA: 0xF3AF48 Offset: 0xF3AF48 VA: 0xF3AF48
	|-Array.InternalEnumerator<CinemachineBlendListCamera.Instruction>..ctor
	|
	|-RVA: 0xF3AF80 Offset: 0xF3AF80 VA: 0xF3AF80
	|-Array.InternalEnumerator<CinemachineBlenderSettings.CustomBlend>..ctor
	|
	|-RVA: 0xF3AFB8 Offset: 0xF3AFB8 VA: 0xF3AFB8
	|-Array.InternalEnumerator<CinemachineClearShot.Pair>..ctor
	|
	|-RVA: 0xF3AFF0 Offset: 0xF3AFF0 VA: 0xF3AFF0
	|-Array.InternalEnumerator<CinemachineFreeLook.Orbit>..ctor
	|
	|-RVA: 0xF3B028 Offset: 0xF3B028 VA: 0xF3B028
	|-Array.InternalEnumerator<CinemachinePath.Waypoint>..ctor
	|
	|-RVA: 0xF3B060 Offset: 0xF3B060 VA: 0xF3B060
	|-Array.InternalEnumerator<CinemachineSmoothPath.Waypoint>..ctor
	|
	|-RVA: 0xF3B098 Offset: 0xF3B098 VA: 0xF3B098
	|-Array.InternalEnumerator<CinemachineStateDrivenCamera.HashPair>..ctor
	|
	|-RVA: 0xF3B0D0 Offset: 0xF3B0D0 VA: 0xF3B0D0
	|-Array.InternalEnumerator<CinemachineStateDrivenCamera.Instruction>..ctor
	|
	|-RVA: 0xF3B108 Offset: 0xF3B108 VA: 0xF3B108
	|-Array.InternalEnumerator<CinemachineStateDrivenCamera.ParentHash>..ctor
	|
	|-RVA: 0xF3B140 Offset: 0xF3B140 VA: 0xF3B140
	|-Array.InternalEnumerator<CinemachineTargetGroup.Target>..ctor
	|
	|-RVA: 0xF3B178 Offset: 0xF3B178 VA: 0xF3B178
	|-Array.InternalEnumerator<NoiseSettings.TransformNoiseParams>..ctor
	|
	|-RVA: 0xF3B1B0 Offset: 0xF3B1B0 VA: 0xF3B1B0
	|-Array.InternalEnumerator<HeadingTracker.Item>..ctor
	|
	|-RVA: 0xF3B1E8 Offset: 0xF3B1E8 VA: 0xF3B1E8
	|-Array.InternalEnumerator<CompStatsInfo>..ctor
	|
	|-RVA: 0xF3B220 Offset: 0xF3B220 VA: 0xF3B220
	|-Array.InternalEnumerator<CupTeamsInfo>..ctor
	|
	|-RVA: 0xF3B26C Offset: 0xF3B26C VA: 0xF3B26C
	|-Array.InternalEnumerator<CupWeekNumInfo>..ctor
	|
	|-RVA: 0xF3B2A4 Offset: 0xF3B2A4 VA: 0xF3B2A4
	|-Array.InternalEnumerator<ES2Header>..ctor
	|
	|-RVA: 0xF3B2DC Offset: 0xF3B2DC VA: 0xF3B2DC
	|-Array.InternalEnumerator<ES2Tag>..ctor
	|
	|-RVA: 0xF3B314 Offset: 0xF3B314 VA: 0xF3B314
	|-Array.InternalEnumerator<FacilityBuilding.Paths>..ctor
	|
	|-RVA: 0xF3B34C Offset: 0xF3B34C VA: 0xF3B34C
	|-Array.InternalEnumerator<GifFrames.Frame>..ctor
	|
	|-RVA: 0xF3B384 Offset: 0xF3B384 VA: 0xF3B384
	|-Array.InternalEnumerator<GifFrames.TextureColors>..ctor
	|
	|-RVA: 0xF3B3BC Offset: 0xF3B3BC VA: 0xF3B3BC
	|-Array.InternalEnumerator<GifImageDesc>..ctor
	|
	|-RVA: 0xF3B3F4 Offset: 0xF3B3F4 VA: 0xF3B3F4
	|-Array.InternalEnumerator<GraphPreset.BarChartColour>..ctor
	|
	|-RVA: 0xF3B42C Offset: 0xF3B42C VA: 0xF3B42C
	|-Array.InternalEnumerator<GraphPreset.LineGraphColour>..ctor
	|
	|-RVA: 0xF3B464 Offset: 0xF3B464 VA: 0xF3B464
	|-Array.InternalEnumerator<GraphPreset.PieChartColour>..ctor
	|
	|-RVA: 0xF3B49C Offset: 0xF3B49C VA: 0xF3B49C
	|-Array.InternalEnumerator<GraphPreset.RadarChartColour>..ctor
	|
	|-RVA: 0xF3B4D4 Offset: 0xF3B4D4 VA: 0xF3B4D4
	|-Array.InternalEnumerator<GraphVisualData.LineGraphData>..ctor
	|
	|-RVA: 0xF3B50C Offset: 0xF3B50C VA: 0xF3B50C
	|-Array.InternalEnumerator<LeagueWeekNumInfo>..ctor
	|
	|-RVA: 0xF3B544 Offset: 0xF3B544 VA: 0xF3B544
	|-Array.InternalEnumerator<XPathNode>..ctor
	|
	|-RVA: 0xF3B57C Offset: 0xF3B57C VA: 0xF3B57C
	|-Array.InternalEnumerator<XPathNodeRef>..ctor
	|
	|-RVA: 0xF3B5B4 Offset: 0xF3B5B4 VA: 0xF3B5B4
	|-Array.InternalEnumerator<ArgumentObject>..ctor
	|
	|-RVA: 0xF3B5EC Offset: 0xF3B5EC VA: 0xF3B5EC
	|-Array.InternalEnumerator<BSYMMGR.TypeArrayKey>..ctor
	|
	|-RVA: 0xF3B624 Offset: 0xF3B624 VA: 0xF3B624
	|-Array.InternalEnumerator<ConstVal>..ctor
	|
	|-RVA: 0xF3B65C Offset: 0xF3B65C VA: 0xF3B65C
	|-Array.InternalEnumerator<KeyPair<object, object>>..ctor
	|
	|-RVA: 0xF3B694 Offset: 0xF3B694 VA: 0xF3B694
	|-Array.InternalEnumerator<CodePointIndexer.TableRange>..ctor
	|
	|-RVA: 0xF3B6CC Offset: 0xF3B6CC VA: 0xF3B6CC
	|-Array.InternalEnumerator<JsonPosition>..ctor
	|
	|-RVA: 0xF3B704 Offset: 0xF3B704 VA: 0xF3B704
	|-Array.InternalEnumerator<StructMultiKey<object, object>>..ctor
	|
	|-RVA: 0xF3B73C Offset: 0xF3B73C VA: 0xF3B73C
	|-Array.InternalEnumerator<Aabb>..ctor
	|
	|-RVA: 0xF3B774 Offset: 0xF3B774 VA: 0xF3B774
	|-Array.InternalEnumerator<AffineTransform>..ctor
	|
	|-RVA: 0xF3B7AC Offset: 0xF3B7AC VA: 0xF3B7AC
	|-Array.InternalEnumerator<BIHNode>..ctor
	|
	|-RVA: 0xF3B7E4 Offset: 0xF3B7E4 VA: 0xF3B7E4
	|-Array.InternalEnumerator<CellSpan>..ctor
	|
	|-RVA: 0xF3B81C Offset: 0xF3B81C VA: 0xF3B81C
	|-Array.InternalEnumerator<ColliderRigidbody>..ctor
	|
	|-RVA: 0xF3B854 Offset: 0xF3B854 VA: 0xF3B854
	|-Array.InternalEnumerator<ColliderShape>..ctor
	|
	|-RVA: 0xF3B88C Offset: 0xF3B88C VA: 0xF3B88C
	|-Array.InternalEnumerator<CollisionMaterial>..ctor
	|
	|-RVA: 0xF3B8C4 Offset: 0xF3B8C4 VA: 0xF3B8C4
	|-Array.InternalEnumerator<DFNode>..ctor
	|
	|-RVA: 0xF3B8FC Offset: 0xF3B8FC VA: 0xF3B8FC
	|-Array.InternalEnumerator<DistanceFieldHeader>..ctor
	|
	|-RVA: 0xF3B934 Offset: 0xF3B934 VA: 0xF3B934
	|-Array.InternalEnumerator<Edge>..ctor
	|
	|-RVA: 0xF3B96C Offset: 0xF3B96C VA: 0xF3B96C
	|-Array.InternalEnumerator<EdgeMeshHeader>..ctor
	|
	|-RVA: 0xF3B9A4 Offset: 0xF3B9A4 VA: 0xF3B9A4
	|-Array.InternalEnumerator<HalfEdgeMesh.Face>..ctor
	|
	|-RVA: 0xF3B9DC Offset: 0xF3B9DC VA: 0xF3B9DC
	|-Array.InternalEnumerator<HalfEdgeMesh.HalfEdge>..ctor
	|
	|-RVA: 0xF3BA14 Offset: 0xF3BA14 VA: 0xF3BA14
	|-Array.InternalEnumerator<HalfEdgeMesh.Vertex>..ctor
	|
	|-RVA: 0xF3BA4C Offset: 0xF3BA4C VA: 0xF3BA4C
	|-Array.InternalEnumerator<HeightFieldHeader>..ctor
	|
	|-RVA: 0xF3BA84 Offset: 0xF3BA84 VA: 0xF3BA84
	|-Array.InternalEnumerator<StructuralConstraint>..ctor
	|
	|-RVA: 0xF3BABC Offset: 0xF3BABC VA: 0xF3BABC
	|-Array.InternalEnumerator<Triangle>..ctor
	|
	|-RVA: 0xF3BAF4 Offset: 0xF3BAF4 VA: 0xF3BAF4
	|-Array.InternalEnumerator<TriangleMeshHeader>..ctor
	|
	|-RVA: 0xF3BB2C Offset: 0xF3BB2C VA: 0xF3BB2C
	|-Array.InternalEnumerator<VInt4>..ctor
	|
	|-RVA: 0xF3BB64 Offset: 0xF3BB64 VA: 0xF3BB64
	|-Array.InternalEnumerator<Oni.Contact>..ctor
	|
	|-RVA: 0xF3BB9C Offset: 0xF3BB9C VA: 0xF3BB9C
	|-Array.InternalEnumerator<Oni.ProfileInfo>..ctor
	|
	|-RVA: 0xF3EBE0 Offset: 0xF3EBE0 VA: 0xF3EBE0
	|-Array.InternalEnumerator<PlayerConcernDebug.ClubConcernCount>..ctor
	|
	|-RVA: 0xF3EC18 Offset: 0xF3EC18 VA: 0xF3EC18
	|-Array.InternalEnumerator<AnimationWarping.Warp>..ctor
	|
	|-RVA: 0xF3EC50 Offset: 0xF3EC50 VA: 0xF3EC50
	|-Array.InternalEnumerator<GrounderQuadruped.Foot>..ctor
	|
	|-RVA: 0xF3EC88 Offset: 0xF3EC88 VA: 0xF3EC88
	|-Array.InternalEnumerator<IKSolverLimb.AxisDirection>..ctor
	|
	|-RVA: 0xF3ECC0 Offset: 0xF3ECC0 VA: 0xF3ECC0
	|-Array.InternalEnumerator<RuntimeErrorHandler.Log>..ctor
	|
	|-RVA: 0xF3ECF8 Offset: 0xF3ECF8 VA: 0xF3ECF8
	|-Array.InternalEnumerator<SQLiteConnection.IndexInfo>..ctor
	|
	|-RVA: 0xF3ED30 Offset: 0xF3ED30 VA: 0xF3ED30
	|-Array.InternalEnumerator<SQLiteConnection.IndexedColumn>..ctor
	|
	|-RVA: 0xF3ED68 Offset: 0xF3ED68 VA: 0xF3ED68
	|-Array.InternalEnumerator<ArraySegment<byte>>..ctor
	|
	|-RVA: 0xF3EDA0 Offset: 0xF3EDA0 VA: 0xF3EDA0
	|-Array.InternalEnumerator<bool>..ctor
	|
	|-RVA: 0xF3EDD8 Offset: 0xF3EDD8 VA: 0xF3EDD8
	|-Array.InternalEnumerator<byte>..ctor
	|
	|-RVA: 0xF3EE10 Offset: 0xF3EE10 VA: 0xF3EE10
	|-Array.InternalEnumerator<ByteEnum>..ctor
	|
	|-RVA: 0xF3EE48 Offset: 0xF3EE48 VA: 0xF3EE48
	|-Array.InternalEnumerator<char>..ctor
	|
	|-RVA: 0xF3EE80 Offset: 0xF3EE80 VA: 0xF3EE80
	|-Array.InternalEnumerator<DictionaryEntry>..ctor
	|
	|-RVA: 0xF3EEB8 Offset: 0xF3EEB8 VA: 0xF3EEB8
	|-Array.InternalEnumerator<Dictionary.Entry<ChartSparseDataSource.KeyElement, double>>..ctor
	|
	|-RVA: 0xF3EEF0 Offset: 0xF3EEF0 VA: 0xF3EEF0
	|-Array.InternalEnumerator<Dictionary.Entry<ChartItemIndex, object>>..ctor
	|
	|-RVA: 0xF3EF28 Offset: 0xF3EF28 VA: 0xF3EF28
	|-Array.InternalEnumerator<Dictionary.Entry<DoubleVector3, KeyValuePair<object, object>>>..ctor
	|
	|-RVA: 0xF3EF60 Offset: 0xF3EF60 VA: 0xF3EF60
	|-Array.InternalEnumerator<Dictionary.Entry<CompStatsInfo, object>>..ctor
	|
	|-RVA: 0xF3EF98 Offset: 0xF3EF98 VA: 0xF3EF98
	|-Array.InternalEnumerator<Dictionary.Entry<XPathNodeRef, XPathNodeRef>>..ctor
	|
	|-RVA: 0xF3EFD0 Offset: 0xF3EFD0 VA: 0xF3EFD0
	|-Array.InternalEnumerator<Dictionary.Entry<BSYMMGR.TypeArrayKey, object>>..ctor
	|
	|-RVA: 0xF3F008 Offset: 0xF3F008 VA: 0xF3F008
	|-Array.InternalEnumerator<Dictionary.Entry<KeyPair<object, object>, object>>..ctor
	|
	|-RVA: 0xF3F040 Offset: 0xF3F040 VA: 0xF3F040
	|-Array.InternalEnumerator<Dictionary.Entry<byte, CupWeekNumInfo>>..ctor
	|
	|-RVA: 0xF3F078 Offset: 0xF3F078 VA: 0xF3F078
	|-Array.InternalEnumerator<Dictionary.Entry<byte, bool>>..ctor
	|
	|-RVA: 0xF3F0C4 Offset: 0xF3F0C4 VA: 0xF3F0C4
	|-Array.InternalEnumerator<Dictionary.Entry<byte, byte>>..ctor
	|
	|-RVA: 0xF3F110 Offset: 0xF3F110 VA: 0xF3F110
	|-Array.InternalEnumerator<Dictionary.Entry<byte, int>>..ctor
	|
	|-RVA: 0xF3F148 Offset: 0xF3F148 VA: 0xF3F148
	|-Array.InternalEnumerator<Dictionary.Entry<byte, object>>..ctor
	|
	|-RVA: 0xF3F180 Offset: 0xF3F180 VA: 0xF3F180
	|-Array.InternalEnumerator<Dictionary.Entry<byte, float>>..ctor
	|
	|-RVA: 0xF3F1B8 Offset: 0xF3F1B8 VA: 0xF3F1B8
	|-Array.InternalEnumerator<Dictionary.Entry<KeyValuePair<object, object>, object>>..ctor
	|
	|-RVA: 0xF3F1F0 Offset: 0xF3F1F0 VA: 0xF3F1F0
	|-Array.InternalEnumerator<Dictionary.Entry<DateTime, int>>..ctor
	|
	|-RVA: 0xF3F228 Offset: 0xF3F228 VA: 0xF3F228
	|-Array.InternalEnumerator<Dictionary.Entry<double, object>>..ctor
	|
	|-RVA: 0xF3F260 Offset: 0xF3F260 VA: 0xF3F260
	|-Array.InternalEnumerator<Dictionary.Entry<Guid, object>>..ctor
	|
	|-RVA: 0xF3F298 Offset: 0xF3F298 VA: 0xF3F298
	|-Array.InternalEnumerator<Dictionary.Entry<short, byte>>..ctor
	|
	|-RVA: 0xF3F2E4 Offset: 0xF3F2E4 VA: 0xF3F2E4
	|-Array.InternalEnumerator<Dictionary.Entry<short, DateTime>>..ctor
	|
	|-RVA: 0xF3F31C Offset: 0xF3F31C VA: 0xF3F31C
	|-Array.InternalEnumerator<Dictionary.Entry<short, double>>..ctor
	|
	|-RVA: 0xF3F354 Offset: 0xF3F354 VA: 0xF3F354
	|-Array.InternalEnumerator<Dictionary.Entry<short, short>>..ctor
	|
	|-RVA: 0xF3F3A0 Offset: 0xF3F3A0 VA: 0xF3F3A0
	|-Array.InternalEnumerator<Dictionary.Entry<short, object>>..ctor
	|
	|-RVA: 0xF3F3D8 Offset: 0xF3F3D8 VA: 0xF3F3D8
	|-Array.InternalEnumerator<Dictionary.Entry<short, float>>..ctor
	|
	|-RVA: 0xF3F410 Offset: 0xF3F410 VA: 0xF3F410
	|-Array.InternalEnumerator<Dictionary.Entry<int, bool>>..ctor
	|
	|-RVA: 0xF3F448 Offset: 0xF3F448 VA: 0xF3F448
	|-Array.InternalEnumerator<Dictionary.Entry<int, byte>>..ctor
	|
	|-RVA: 0xF3F480 Offset: 0xF3F480 VA: 0xF3F480
	|-Array.InternalEnumerator<Dictionary.Entry<int, char>>..ctor
	|
	|-RVA: 0xF3F4B8 Offset: 0xF3F4B8 VA: 0xF3F4B8
	|-Array.InternalEnumerator<Dictionary.Entry<int, KeyValuePair<object, float>>>..ctor
	|
	|-RVA: 0xF3F4F0 Offset: 0xF3F4F0 VA: 0xF3F4F0
	|-Array.InternalEnumerator<Dictionary.Entry<int, DateTime>>..ctor
	|
	|-RVA: 0xF3F528 Offset: 0xF3F528 VA: 0xF3F528
	|-Array.InternalEnumerator<Dictionary.Entry<int, double>>..ctor
	|
	|-RVA: 0xF3F560 Offset: 0xF3F560 VA: 0xF3F560
	|-Array.InternalEnumerator<Dictionary.Entry<int, short>>..ctor
	|
	|-RVA: 0xF3F598 Offset: 0xF3F598 VA: 0xF3F598
	|-Array.InternalEnumerator<Dictionary.Entry<int, int>>..ctor
	|
	|-RVA: 0xF3F5D0 Offset: 0xF3F5D0 VA: 0xF3F5D0
	|-Array.InternalEnumerator<Dictionary.Entry<int, Int32Enum>>..ctor
	|
	|-RVA: 0xF3F608 Offset: 0xF3F608 VA: 0xF3F608
	|-Array.InternalEnumerator<Dictionary.Entry<int, long>>..ctor
	|
	|-RVA: 0xF3F640 Offset: 0xF3F640 VA: 0xF3F640
	|-Array.InternalEnumerator<Dictionary.Entry<int, IntPtr>>..ctor
	|
	|-RVA: 0xF3F678 Offset: 0xF3F678 VA: 0xF3F678
	|-Array.InternalEnumerator<Dictionary.Entry<int, object>>..ctor
	|
	|-RVA: 0xF3F6B0 Offset: 0xF3F6B0 VA: 0xF3F6B0
	|-Array.InternalEnumerator<Dictionary.Entry<int, float>>..ctor
	|
	|-RVA: 0xF3F6E8 Offset: 0xF3F6E8 VA: 0xF3F6E8
	|-Array.InternalEnumerator<Dictionary.Entry<int, Vector3>>..ctor
	|
	|-RVA: 0xF3F720 Offset: 0xF3F720 VA: 0xF3F720
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, bool>>..ctor
	|
	|-RVA: 0xF3F758 Offset: 0xF3F758 VA: 0xF3F758
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, double>>..ctor
	|
	|-RVA: 0xF3F790 Offset: 0xF3F790 VA: 0xF3F790
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, int>>..ctor
	|
	|-RVA: 0xF3F7C8 Offset: 0xF3F7C8 VA: 0xF3F7C8
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, Int32Enum>>..ctor
	|
	|-RVA: 0xF3F800 Offset: 0xF3F800 VA: 0xF3F800
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, object>>..ctor
	|
	|-RVA: 0xF3F838 Offset: 0xF3F838 VA: 0xF3F838
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, float>>..ctor
	|
	|-RVA: 0xF3F870 Offset: 0xF3F870 VA: 0xF3F870
	|-Array.InternalEnumerator<Dictionary.Entry<long, object>>..ctor
	|
	|-RVA: 0xF3F8A8 Offset: 0xF3F8A8 VA: 0xF3F8A8
	|-Array.InternalEnumerator<Dictionary.Entry<IntPtr, object>>..ctor
	|
	|-RVA: 0xF3F8E0 Offset: 0xF3F8E0 VA: 0xF3F8E0
	|-Array.InternalEnumerator<Dictionary.Entry<object, ES2Header>>..ctor
	|
	|-RVA: 0xF3F918 Offset: 0xF3F918 VA: 0xF3F918
	|-Array.InternalEnumerator<Dictionary.Entry<object, ES2Tag>>..ctor
	|
	|-RVA: 0xF3F950 Offset: 0xF3F950 VA: 0xF3F950
	|-Array.InternalEnumerator<Dictionary.Entry<object, XPathNodeRef>>..ctor
	|
	|-RVA: 0xF3F988 Offset: 0xF3F988 VA: 0xF3F988
	|-Array.InternalEnumerator<Dictionary.Entry<object, SQLiteConnection.IndexInfo>>..ctor
	|
	|-RVA: 0xF3F9C0 Offset: 0xF3F9C0 VA: 0xF3F9C0
	|-Array.InternalEnumerator<Dictionary.Entry<object, bool>>..ctor
	|
	|-RVA: 0xF3F9F8 Offset: 0xF3F9F8 VA: 0xF3F9F8
	|-Array.InternalEnumerator<Dictionary.Entry<object, byte>>..ctor
	|
	|-RVA: 0xF3FA30 Offset: 0xF3FA30 VA: 0xF3FA30
	|-Array.InternalEnumerator<Dictionary.Entry<object, Decimal>>..ctor
	|
	|-RVA: 0xF3FA68 Offset: 0xF3FA68 VA: 0xF3FA68
	|-Array.InternalEnumerator<Dictionary.Entry<object, double>>..ctor
	|
	|-RVA: 0xF3FAA0 Offset: 0xF3FAA0 VA: 0xF3FAA0
	|-Array.InternalEnumerator<Dictionary.Entry<object, short>>..ctor
	|
	|-RVA: 0xF3FAD8 Offset: 0xF3FAD8 VA: 0xF3FAD8
	|-Array.InternalEnumerator<Dictionary.Entry<object, int>>..ctor
	|
	|-RVA: 0xF3FB10 Offset: 0xF3FB10 VA: 0xF3FB10
	|-Array.InternalEnumerator<Dictionary.Entry<object, Int32Enum>>..ctor
	|
	|-RVA: 0xF3FB48 Offset: 0xF3FB48 VA: 0xF3FB48
	|-Array.InternalEnumerator<Dictionary.Entry<object, object>>..ctor
	|
	|-RVA: 0xF3FB80 Offset: 0xF3FB80 VA: 0xF3FB80
	|-Array.InternalEnumerator<Dictionary.Entry<object, ResourceLocator>>..ctor
	|
	|-RVA: 0xF3FBB8 Offset: 0xF3FBB8 VA: 0xF3FBB8
	|-Array.InternalEnumerator<Dictionary.Entry<object, float>>..ctor
	|
	|-RVA: 0xF3FBF0 Offset: 0xF3FBF0 VA: 0xF3FBF0
	|-Array.InternalEnumerator<Dictionary.Entry<object, uint>>..ctor
	|
	|-RVA: 0xF3FC28 Offset: 0xF3FC28 VA: 0xF3FC28
	|-Array.InternalEnumerator<Dictionary.Entry<object, UInt32Enum>>..ctor
	|
	|-RVA: 0xF3FC60 Offset: 0xF3FC60 VA: 0xF3FC60
	|-Array.InternalEnumerator<Dictionary.Entry<object, Playable>>..ctor
	|
	|-RVA: 0xF3FC98 Offset: 0xF3FC98 VA: 0xF3FC98
	|-Array.InternalEnumerator<Dictionary.Entry<HandleRef, object>>..ctor
	|
	|-RVA: 0xF3FCD0 Offset: 0xF3FCD0 VA: 0xF3FCD0
	|-Array.InternalEnumerator<Dictionary.Entry<float, int>>..ctor
	|
	|-RVA: 0xF3FD08 Offset: 0xF3FD08 VA: 0xF3FD08
	|-Array.InternalEnumerator<Dictionary.Entry<uint, int>>..ctor
	|
	|-RVA: 0xF3FD40 Offset: 0xF3FD40 VA: 0xF3FD40
	|-Array.InternalEnumerator<Dictionary.Entry<uint, object>>..ctor
	|
	|-RVA: 0xF3FD78 Offset: 0xF3FD78 VA: 0xF3FD78
	|-Array.InternalEnumerator<Dictionary.Entry<ValueTuple<object, int>, object>>..ctor
	|
	|-RVA: 0xF3FDB0 Offset: 0xF3FDB0 VA: 0xF3FDB0
	|-Array.InternalEnumerator<Dictionary.Entry<TerrainUtility.TerrainMap.TileCoord, object>>..ctor
	|
	|-RVA: 0xF3FDE8 Offset: 0xF3FDE8 VA: 0xF3FDE8
	|-Array.InternalEnumerator<Dictionary.Entry<Vector2Int, HalfEdgeMesh.HalfEdge>>..ctor
	|
	|-RVA: 0xF3FE20 Offset: 0xF3FE20 VA: 0xF3FE20
	|-Array.InternalEnumerator<Dictionary.Entry<Vector3, HalfEdgeMesh.Vertex>>..ctor
	|
	|-RVA: 0xF3FE58 Offset: 0xF3FE58 VA: 0xF3FE58
	|-Array.InternalEnumerator<Dictionary.Entry<Vector3, Vector3>>..ctor
	|
	|-RVA: 0xF3FE90 Offset: 0xF3FE90 VA: 0xF3FE90
	|-Array.InternalEnumerator<HashSet.Slot<int>>..ctor
	|
	|-RVA: 0xF3FEDC Offset: 0xF3FEDC VA: 0xF3FEDC
	|-Array.InternalEnumerator<HashSet.Slot<Int32Enum>>..ctor
	|
	|-RVA: 0xF3FF28 Offset: 0xF3FF28 VA: 0xF3FF28
	|-Array.InternalEnumerator<HashSet.Slot<object>>..ctor
	|
	|-RVA: 0xF3FF60 Offset: 0xF3FF60 VA: 0xF3FF60
	|-Array.InternalEnumerator<KeyValuePair<ChartSparseDataSource.KeyElement, double>>..ctor
	|
	|-RVA: 0xF3FF98 Offset: 0xF3FF98 VA: 0xF3FF98
	|-Array.InternalEnumerator<KeyValuePair<ChartItemIndex, object>>..ctor
	|
	|-RVA: 0xF3FFD0 Offset: 0xF3FFD0 VA: 0xF3FFD0
	|-Array.InternalEnumerator<KeyValuePair<DoubleVector3, KeyValuePair<object, object>>>..ctor
	|
	|-RVA: 0xF40008 Offset: 0xF40008 VA: 0xF40008
	|-Array.InternalEnumerator<KeyValuePair<CompStatsInfo, object>>..ctor
	|
	|-RVA: 0xF40040 Offset: 0xF40040 VA: 0xF40040
	|-Array.InternalEnumerator<KeyValuePair<XPathNodeRef, XPathNodeRef>>..ctor
	|
	|-RVA: 0xF40078 Offset: 0xF40078 VA: 0xF40078
	|-Array.InternalEnumerator<KeyValuePair<BSYMMGR.TypeArrayKey, object>>..ctor
	|
	|-RVA: 0xF400B0 Offset: 0xF400B0 VA: 0xF400B0
	|-Array.InternalEnumerator<KeyValuePair<KeyPair<object, object>, object>>..ctor
	|
	|-RVA: 0xF400E8 Offset: 0xF400E8 VA: 0xF400E8
	|-Array.InternalEnumerator<KeyValuePair<StructMultiKey<object, object>, object>>..ctor
	|
	|-RVA: 0xF40120 Offset: 0xF40120 VA: 0xF40120
	|-Array.InternalEnumerator<KeyValuePair<bool, object>>..ctor
	|
	|-RVA: 0xF40158 Offset: 0xF40158 VA: 0xF40158
	|-Array.InternalEnumerator<KeyValuePair<byte, CupWeekNumInfo>>..ctor
	|
	|-RVA: 0xF40190 Offset: 0xF40190 VA: 0xF40190
	|-Array.InternalEnumerator<KeyValuePair<byte, bool>>..ctor
	|
	|-RVA: 0xF401DC Offset: 0xF401DC VA: 0xF401DC
	|-Array.InternalEnumerator<KeyValuePair<byte, byte>>..ctor
	|
	|-RVA: 0xF40228 Offset: 0xF40228 VA: 0xF40228
	|-Array.InternalEnumerator<KeyValuePair<byte, int>>..ctor
	|
	|-RVA: 0xF40260 Offset: 0xF40260 VA: 0xF40260
	|-Array.InternalEnumerator<KeyValuePair<byte, object>>..ctor
	|
	|-RVA: 0xF40298 Offset: 0xF40298 VA: 0xF40298
	|-Array.InternalEnumerator<KeyValuePair<byte, float>>..ctor
	|
	|-RVA: 0xF402D0 Offset: 0xF402D0 VA: 0xF402D0
	|-Array.InternalEnumerator<KeyValuePair<KeyValuePair<object, object>, object>>..ctor
	|
	|-RVA: 0xF40308 Offset: 0xF40308 VA: 0xF40308
	|-Array.InternalEnumerator<KeyValuePair<DateTime, int>>..ctor
	|
	|-RVA: 0xF40340 Offset: 0xF40340 VA: 0xF40340
	|-Array.InternalEnumerator<KeyValuePair<DateTime, object>>..ctor
	|
	|-RVA: 0xF40378 Offset: 0xF40378 VA: 0xF40378
	|-Array.InternalEnumerator<KeyValuePair<double, object>>..ctor
	|
	|-RVA: 0xF3D3C4 Offset: 0xF3D3C4 VA: 0xF3D3C4
	|-Array.InternalEnumerator<KeyValuePair<Guid, object>>..ctor
	|
	|-RVA: 0xF3D3FC Offset: 0xF3D3FC VA: 0xF3D3FC
	|-Array.InternalEnumerator<KeyValuePair<short, byte>>..ctor
	|
	|-RVA: 0xF3D448 Offset: 0xF3D448 VA: 0xF3D448
	|-Array.InternalEnumerator<KeyValuePair<short, DateTime>>..ctor
	|
	|-RVA: 0xF3D480 Offset: 0xF3D480 VA: 0xF3D480
	|-Array.InternalEnumerator<KeyValuePair<short, double>>..ctor
	|
	|-RVA: 0xF3D4B8 Offset: 0xF3D4B8 VA: 0xF3D4B8
	|-Array.InternalEnumerator<KeyValuePair<short, short>>..ctor
	|
	|-RVA: 0xF3D504 Offset: 0xF3D504 VA: 0xF3D504
	|-Array.InternalEnumerator<KeyValuePair<short, object>>..ctor
	|
	|-RVA: 0xF3D53C Offset: 0xF3D53C VA: 0xF3D53C
	|-Array.InternalEnumerator<KeyValuePair<short, float>>..ctor
	|
	|-RVA: 0xF3D574 Offset: 0xF3D574 VA: 0xF3D574
	|-Array.InternalEnumerator<KeyValuePair<int, bool>>..ctor
	|
	|-RVA: 0xF3D5AC Offset: 0xF3D5AC VA: 0xF3D5AC
	|-Array.InternalEnumerator<KeyValuePair<int, byte>>..ctor
	|
	|-RVA: 0xF3D5E4 Offset: 0xF3D5E4 VA: 0xF3D5E4
	|-Array.InternalEnumerator<KeyValuePair<int, char>>..ctor
	|
	|-RVA: 0xF3D61C Offset: 0xF3D61C VA: 0xF3D61C
	|-Array.InternalEnumerator<KeyValuePair<int, KeyValuePair<object, float>>>..ctor
	|
	|-RVA: 0xF3D654 Offset: 0xF3D654 VA: 0xF3D654
	|-Array.InternalEnumerator<KeyValuePair<int, DateTime>>..ctor
	|
	|-RVA: 0xF3D68C Offset: 0xF3D68C VA: 0xF3D68C
	|-Array.InternalEnumerator<KeyValuePair<int, double>>..ctor
	|
	|-RVA: 0xF3D6C4 Offset: 0xF3D6C4 VA: 0xF3D6C4
	|-Array.InternalEnumerator<KeyValuePair<int, short>>..ctor
	|
	|-RVA: 0xF3D6FC Offset: 0xF3D6FC VA: 0xF3D6FC
	|-Array.InternalEnumerator<KeyValuePair<int, int>>..ctor
	|
	|-RVA: 0xF3D734 Offset: 0xF3D734 VA: 0xF3D734
	|-Array.InternalEnumerator<KeyValuePair<int, Int32Enum>>..ctor
	|
	|-RVA: 0xF3D76C Offset: 0xF3D76C VA: 0xF3D76C
	|-Array.InternalEnumerator<KeyValuePair<int, long>>..ctor
	|
	|-RVA: 0xF3D7A4 Offset: 0xF3D7A4 VA: 0xF3D7A4
	|-Array.InternalEnumerator<KeyValuePair<int, IntPtr>>..ctor
	|
	|-RVA: 0xF3D7DC Offset: 0xF3D7DC VA: 0xF3D7DC
	|-Array.InternalEnumerator<KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0xF3D814 Offset: 0xF3D814 VA: 0xF3D814
	|-Array.InternalEnumerator<KeyValuePair<int, float>>..ctor
	|
	|-RVA: 0xF3D84C Offset: 0xF3D84C VA: 0xF3D84C
	|-Array.InternalEnumerator<KeyValuePair<int, Vector3>>..ctor
	|
	|-RVA: 0xF3D884 Offset: 0xF3D884 VA: 0xF3D884
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, bool>>..ctor
	|
	|-RVA: 0xF3D8BC Offset: 0xF3D8BC VA: 0xF3D8BC
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, double>>..ctor
	|
	|-RVA: 0xF3D8F4 Offset: 0xF3D8F4 VA: 0xF3D8F4
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, int>>..ctor
	|
	|-RVA: 0xF3D92C Offset: 0xF3D92C VA: 0xF3D92C
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, Int32Enum>>..ctor
	|
	|-RVA: 0xF3D964 Offset: 0xF3D964 VA: 0xF3D964
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, object>>..ctor
	|
	|-RVA: 0xF3D99C Offset: 0xF3D99C VA: 0xF3D99C
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, float>>..ctor
	|
	|-RVA: 0xF3D9D4 Offset: 0xF3D9D4 VA: 0xF3D9D4
	|-Array.InternalEnumerator<KeyValuePair<long, object>>..ctor
	|
	|-RVA: 0xF3DA0C Offset: 0xF3DA0C VA: 0xF3DA0C
	|-Array.InternalEnumerator<KeyValuePair<IntPtr, object>>..ctor
	|
	|-RVA: 0xF3DA44 Offset: 0xF3DA44 VA: 0xF3DA44
	|-Array.InternalEnumerator<KeyValuePair<object, ES2Header>>..ctor
	|
	|-RVA: 0xF3DA7C Offset: 0xF3DA7C VA: 0xF3DA7C
	|-Array.InternalEnumerator<KeyValuePair<object, ES2Tag>>..ctor
	|
	|-RVA: 0xF3DAB4 Offset: 0xF3DAB4 VA: 0xF3DAB4
	|-Array.InternalEnumerator<KeyValuePair<object, XPathNodeRef>>..ctor
	|
	|-RVA: 0xF3DAEC Offset: 0xF3DAEC VA: 0xF3DAEC
	|-Array.InternalEnumerator<KeyValuePair<object, SQLiteConnection.IndexInfo>>..ctor
	|
	|-RVA: 0xF3DB24 Offset: 0xF3DB24 VA: 0xF3DB24
	|-Array.InternalEnumerator<KeyValuePair<object, bool>>..ctor
	|
	|-RVA: 0xF3DB5C Offset: 0xF3DB5C VA: 0xF3DB5C
	|-Array.InternalEnumerator<KeyValuePair<object, byte>>..ctor
	|
	|-RVA: 0xF3DB94 Offset: 0xF3DB94 VA: 0xF3DB94
	|-Array.InternalEnumerator<KeyValuePair<object, Decimal>>..ctor
	|
	|-RVA: 0xF3DBCC Offset: 0xF3DBCC VA: 0xF3DBCC
	|-Array.InternalEnumerator<KeyValuePair<object, double>>..ctor
	|
	|-RVA: 0xF3DC04 Offset: 0xF3DC04 VA: 0xF3DC04
	|-Array.InternalEnumerator<KeyValuePair<object, short>>..ctor
	|
	|-RVA: 0xF3DC3C Offset: 0xF3DC3C VA: 0xF3DC3C
	|-Array.InternalEnumerator<KeyValuePair<object, int>>..ctor
	|
	|-RVA: 0xF3DC74 Offset: 0xF3DC74 VA: 0xF3DC74
	|-Array.InternalEnumerator<KeyValuePair<object, Int32Enum>>..ctor
	|
	|-RVA: 0xF3DCAC Offset: 0xF3DCAC VA: 0xF3DCAC
	|-Array.InternalEnumerator<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0xF3DCE4 Offset: 0xF3DCE4 VA: 0xF3DCE4
	|-Array.InternalEnumerator<KeyValuePair<object, ResourceLocator>>..ctor
	|
	|-RVA: 0xF3DD1C Offset: 0xF3DD1C VA: 0xF3DD1C
	|-Array.InternalEnumerator<KeyValuePair<object, float>>..ctor
	|
	|-RVA: 0xF3DD54 Offset: 0xF3DD54 VA: 0xF3DD54
	|-Array.InternalEnumerator<KeyValuePair<object, uint>>..ctor
	|
	|-RVA: 0xF3DD8C Offset: 0xF3DD8C VA: 0xF3DD8C
	|-Array.InternalEnumerator<KeyValuePair<object, UInt32Enum>>..ctor
	|
	|-RVA: 0xF3DDC4 Offset: 0xF3DDC4 VA: 0xF3DDC4
	|-Array.InternalEnumerator<KeyValuePair<object, Playable>>..ctor
	|
	|-RVA: 0xF3DDFC Offset: 0xF3DDFC VA: 0xF3DDFC
	|-Array.InternalEnumerator<KeyValuePair<HandleRef, object>>..ctor
	|
	|-RVA: 0xF3DE34 Offset: 0xF3DE34 VA: 0xF3DE34
	|-Array.InternalEnumerator<KeyValuePair<float, int>>..ctor
	|
	|-RVA: 0xF3DE6C Offset: 0xF3DE6C VA: 0xF3DE6C
	|-Array.InternalEnumerator<KeyValuePair<uint, int>>..ctor
	|
	|-RVA: 0xF3DEA4 Offset: 0xF3DEA4 VA: 0xF3DEA4
	|-Array.InternalEnumerator<KeyValuePair<uint, object>>..ctor
	|
	|-RVA: 0xF3DEDC Offset: 0xF3DEDC VA: 0xF3DEDC
	|-Array.InternalEnumerator<KeyValuePair<ValueTuple<object, int>, object>>..ctor
	|
	|-RVA: 0xF3DF14 Offset: 0xF3DF14 VA: 0xF3DF14
	|-Array.InternalEnumerator<KeyValuePair<TerrainUtility.TerrainMap.TileCoord, object>>..ctor
	|
	|-RVA: 0xF3DF4C Offset: 0xF3DF4C VA: 0xF3DF4C
	|-Array.InternalEnumerator<KeyValuePair<Vector2Int, HalfEdgeMesh.HalfEdge>>..ctor
	|
	|-RVA: 0xF3DF84 Offset: 0xF3DF84 VA: 0xF3DF84
	|-Array.InternalEnumerator<KeyValuePair<Vector3, HalfEdgeMesh.Vertex>>..ctor
	|
	|-RVA: 0xF3DFBC Offset: 0xF3DFBC VA: 0xF3DFBC
	|-Array.InternalEnumerator<KeyValuePair<Vector3, Vector3>>..ctor
	|
	|-RVA: 0xF3DFF4 Offset: 0xF3DFF4 VA: 0xF3DFF4
	|-Array.InternalEnumerator<Hashtable.bucket>..ctor
	|
	|-RVA: 0xF3E02C Offset: 0xF3E02C VA: 0xF3E02C
	|-Array.InternalEnumerator<AttributeCollection.AttributeEntry>..ctor
	|
	|-RVA: 0xF3E064 Offset: 0xF3E064 VA: 0xF3E064
	|-Array.InternalEnumerator<DataError.ColumnError>..ctor
	|
	|-RVA: 0xF3E09C Offset: 0xF3E09C VA: 0xF3E09C
	|-Array.InternalEnumerator<ExpressionParser.ReservedWords>..ctor
	|
	|-RVA: 0xF3E0D4 Offset: 0xF3E0D4 VA: 0xF3E0D4
	|-Array.InternalEnumerator<IndexField>..ctor
	|
	|-RVA: 0xF3E10C Offset: 0xF3E10C VA: 0xF3E10C
	|-Array.InternalEnumerator<RBTree.Node<int>>..ctor
	|
	|-RVA: 0xF3E144 Offset: 0xF3E144 VA: 0xF3E144
	|-Array.InternalEnumerator<RBTree.Node<object>>..ctor
	|
	|-RVA: 0xF3E17C Offset: 0xF3E17C VA: 0xF3E17C
	|-Array.InternalEnumerator<SqlBinary>..ctor
	|
	|-RVA: 0xF3E1B4 Offset: 0xF3E1B4 VA: 0xF3E1B4
	|-Array.InternalEnumerator<SqlBoolean>..ctor
	|
	|-RVA: 0xF3E200 Offset: 0xF3E200 VA: 0xF3E200
	|-Array.InternalEnumerator<SqlByte>..ctor
	|
	|-RVA: 0xF3E24C Offset: 0xF3E24C VA: 0xF3E24C
	|-Array.InternalEnumerator<SqlDateTime>..ctor
	|
	|-RVA: 0xF3E298 Offset: 0xF3E298 VA: 0xF3E298
	|-Array.InternalEnumerator<SqlDecimal>..ctor
	|
	|-RVA: 0xF3E2D0 Offset: 0xF3E2D0 VA: 0xF3E2D0
	|-Array.InternalEnumerator<SqlDouble>..ctor
	|
	|-RVA: 0xF3E308 Offset: 0xF3E308 VA: 0xF3E308
	|-Array.InternalEnumerator<SqlGuid>..ctor
	|
	|-RVA: 0xF3E340 Offset: 0xF3E340 VA: 0xF3E340
	|-Array.InternalEnumerator<SqlInt16>..ctor
	|
	|-RVA: 0xF3E38C Offset: 0xF3E38C VA: 0xF3E38C
	|-Array.InternalEnumerator<SqlInt32>..ctor
	|
	|-RVA: 0xF3E3C4 Offset: 0xF3E3C4 VA: 0xF3E3C4
	|-Array.InternalEnumerator<SqlInt64>..ctor
	|
	|-RVA: 0xF3E3FC Offset: 0xF3E3FC VA: 0xF3E3FC
	|-Array.InternalEnumerator<SqlMoney>..ctor
	|
	|-RVA: 0xF3E434 Offset: 0xF3E434 VA: 0xF3E434
	|-Array.InternalEnumerator<SqlSingle>..ctor
	|
	|-RVA: 0xF3E46C Offset: 0xF3E46C VA: 0xF3E46C
	|-Array.InternalEnumerator<SqlString>..ctor
	|
	|-RVA: 0xF3E4A4 Offset: 0xF3E4A4 VA: 0xF3E4A4
	|-Array.InternalEnumerator<DateTime>..ctor
	|
	|-RVA: 0xF3E4DC Offset: 0xF3E4DC VA: 0xF3E4DC
	|-Array.InternalEnumerator<DateTimeOffset>..ctor
	|
	|-RVA: 0xF3E514 Offset: 0xF3E514 VA: 0xF3E514
	|-Array.InternalEnumerator<Decimal>..ctor
	|
	|-RVA: 0xF3E54C Offset: 0xF3E54C VA: 0xF3E54C
	|-Array.InternalEnumerator<double>..ctor
	|
	|-RVA: 0xF3E584 Offset: 0xF3E584 VA: 0xF3E584
	|-Array.InternalEnumerator<BindingRestrictions.TestBuilder.AndNode>..ctor
	|
	|-RVA: 0xF3E5BC Offset: 0xF3E5BC VA: 0xF3E5BC
	|-Array.InternalEnumerator<CalendricalCalculationsHelper.EphemerisCorrectionAlgorithmMap>..ctor
	|
	|-RVA: 0xF3E5F4 Offset: 0xF3E5F4 VA: 0xF3E5F4
	|-Array.InternalEnumerator<InternalCodePageDataItem>..ctor
	|
	|-RVA: 0xF3E62C Offset: 0xF3E62C VA: 0xF3E62C
	|-Array.InternalEnumerator<InternalEncodingDataItem>..ctor
	|
	|-RVA: 0xF3E664 Offset: 0xF3E664 VA: 0xF3E664
	|-Array.InternalEnumerator<TimeSpanParse.TimeSpanToken>..ctor
	|
	|-RVA: 0xF3E69C Offset: 0xF3E69C VA: 0xF3E69C
	|-Array.InternalEnumerator<UmAlQuraCalendar.DateMapping>..ctor
	|
	|-RVA: 0xF3E6D4 Offset: 0xF3E6D4 VA: 0xF3E6D4
	|-Array.InternalEnumerator<Guid>..ctor
	|
	|-RVA: 0xF3E70C Offset: 0xF3E70C VA: 0xF3E70C
	|-Array.InternalEnumerator<ZipGenericExtraField>..ctor
	|
	|-RVA: 0xF3E744 Offset: 0xF3E744 VA: 0xF3E744
	|-Array.InternalEnumerator<short>..ctor
	|
	|-RVA: 0xF3E77C Offset: 0xF3E77C VA: 0xF3E77C
	|-Array.InternalEnumerator<int>..ctor
	|
	|-RVA: 0xF3E7B4 Offset: 0xF3E7B4 VA: 0xF3E7B4
	|-Array.InternalEnumerator<Int32Enum>..ctor
	|
	|-RVA: 0xF3E7EC Offset: 0xF3E7EC VA: 0xF3E7EC
	|-Array.InternalEnumerator<long>..ctor
	|
	|-RVA: 0xF3E824 Offset: 0xF3E824 VA: 0xF3E824
	|-Array.InternalEnumerator<IntPtr>..ctor
	|
	|-RVA: 0xF3E85C Offset: 0xF3E85C VA: 0xF3E85C
	|-Array.InternalEnumerator<InterpretedFrameInfo>..ctor
	|
	|-RVA: 0xF3E894 Offset: 0xF3E894 VA: 0xF3E894
	|-Array.InternalEnumerator<LocalDefinition>..ctor
	|
	|-RVA: 0xF3E8CC Offset: 0xF3E8CC VA: 0xF3E8CC
	|-Array.InternalEnumerator<RuntimeLabel>..ctor
	|
	|-RVA: 0xF3E918 Offset: 0xF3E918 VA: 0xF3E918
	|-Array.InternalEnumerator<Set.Slot<LeagueWeekNumInfo>>..ctor
	|
	|-RVA: 0xF3E950 Offset: 0xF3E950 VA: 0xF3E950
	|-Array.InternalEnumerator<Set.Slot<char>>..ctor
	|
	|-RVA: 0xF3E99C Offset: 0xF3E99C VA: 0xF3E99C
	|-Array.InternalEnumerator<Set.Slot<int>>..ctor
	|
	|-RVA: 0xF3E9E8 Offset: 0xF3E9E8 VA: 0xF3E9E8
	|-Array.InternalEnumerator<Set.Slot<object>>..ctor
	|
	|-RVA: 0xF3EA20 Offset: 0xF3EA20 VA: 0xF3EA20
	|-Array.InternalEnumerator<CookieTokenizer.RecognizedAttribute>..ctor
	|
	|-RVA: 0xF3EA58 Offset: 0xF3EA58 VA: 0xF3EA58
	|-Array.InternalEnumerator<HeaderVariantInfo>..ctor
	|
	|-RVA: 0xF3EA90 Offset: 0xF3EA90 VA: 0xF3EA90
	|-Array.InternalEnumerator<Socket.WSABUF>..ctor
	|
	|-RVA: 0xF3EAC8 Offset: 0xF3EAC8 VA: 0xF3EAC8
	|-Array.InternalEnumerator<BigInteger>..ctor
	|
	|-RVA: 0xF3EB00 Offset: 0xF3EB00 VA: 0xF3EB00
	|-Array.InternalEnumerator<object>..ctor
	|
	|-RVA: 0xF3EB38 Offset: 0xF3EB38 VA: 0xF3EB38
	|-Array.InternalEnumerator<ParameterizedStrings.FormatParam>..ctor
	|
	|-RVA: 0xF3EB70 Offset: 0xF3EB70 VA: 0xF3EB70
	|-Array.InternalEnumerator<CustomAttributeNamedArgument>..ctor
	|
	|-RVA: 0xF3EBA8 Offset: 0xF3EBA8 VA: 0xF3EBA8
	|-Array.InternalEnumerator<CustomAttributeTypedArgument>..ctor
	|
	|-RVA: 0xF358CC Offset: 0xF358CC VA: 0xF358CC
	|-Array.InternalEnumerator<ParameterModifier>..ctor
	|
	|-RVA: 0xF35904 Offset: 0xF35904 VA: 0xF35904
	|-Array.InternalEnumerator<ResourceLocator>..ctor
	|
	|-RVA: 0xF3593C Offset: 0xF3593C VA: 0xF3593C
	|-Array.InternalEnumerator<Ephemeron>..ctor
	|
	|-RVA: 0xF35974 Offset: 0xF35974 VA: 0xF35974
	|-Array.InternalEnumerator<GCHandle>..ctor
	|
	|-RVA: 0xF359C0 Offset: 0xF359C0 VA: 0xF359C0
	|-Array.InternalEnumerator<HandleRef>..ctor
	|
	|-RVA: 0xF359F8 Offset: 0xF359F8 VA: 0xF359F8
	|-Array.InternalEnumerator<sbyte>..ctor
	|
	|-RVA: 0xF35A30 Offset: 0xF35A30 VA: 0xF35A30
	|-Array.InternalEnumerator<X509ChainStatus>..ctor
	|
	|-RVA: 0xF35A68 Offset: 0xF35A68 VA: 0xF35A68
	|-Array.InternalEnumerator<float>..ctor
	|
	|-RVA: 0xF35AA0 Offset: 0xF35AA0 VA: 0xF35AA0
	|-Array.InternalEnumerator<RegexCharClass.LowerCaseMapping>..ctor
	|
	|-RVA: 0xF35AEC Offset: 0xF35AEC VA: 0xF35AEC
	|-Array.InternalEnumerator<CancellationTokenRegistration>..ctor
	|
	|-RVA: 0xF35B24 Offset: 0xF35B24 VA: 0xF35B24
	|-Array.InternalEnumerator<TimeSpan>..ctor
	|
	|-RVA: 0xF35B5C Offset: 0xF35B5C VA: 0xF35B5C
	|-Array.InternalEnumerator<ushort>..ctor
	|
	|-RVA: 0xF35B94 Offset: 0xF35B94 VA: 0xF35B94
	|-Array.InternalEnumerator<UInt16Enum>..ctor
	|
	|-RVA: 0xF35BCC Offset: 0xF35BCC VA: 0xF35BCC
	|-Array.InternalEnumerator<uint>..ctor
	|
	|-RVA: 0xF35C04 Offset: 0xF35C04 VA: 0xF35C04
	|-Array.InternalEnumerator<UInt32Enum>..ctor
	|
	|-RVA: 0xF35C3C Offset: 0xF35C3C VA: 0xF35C3C
	|-Array.InternalEnumerator<ulong>..ctor
	|
	|-RVA: 0xF35C74 Offset: 0xF35C74 VA: 0xF35C74
	|-Array.InternalEnumerator<ValueTuple<int, object>>..ctor
	|
	|-RVA: 0xF35CAC Offset: 0xF35CAC VA: 0xF35CAC
	|-Array.InternalEnumerator<ValueTuple<object, int>>..ctor
	|
	|-RVA: 0xF35CE4 Offset: 0xF35CE4 VA: 0xF35CE4
	|-Array.InternalEnumerator<ValueTuple<object, ValueTuple<object, int>>>..ctor
	|
	|-RVA: 0xF35D1C Offset: 0xF35D1C VA: 0xF35D1C
	|-Array.InternalEnumerator<ValueTuple<float, object>>..ctor
	|
	|-RVA: 0xF35D54 Offset: 0xF35D54 VA: 0xF35D54
	|-Array.InternalEnumerator<XHashtable.XHashtableState.Entry<object>>..ctor
	|
	|-RVA: 0xF35D8C Offset: 0xF35D8C VA: 0xF35D8C
	|-Array.InternalEnumerator<FacetsChecker.FacetsCompiler.Map>..ctor
	|
	|-RVA: 0xF35DC4 Offset: 0xF35DC4 VA: 0xF35DC4
	|-Array.InternalEnumerator<RangePositionInfo>..ctor
	|
	|-RVA: 0xF35DFC Offset: 0xF35DFC VA: 0xF35DFC
	|-Array.InternalEnumerator<SequenceNode.SequenceConstructPosContext>..ctor
	|
	|-RVA: 0xF35E34 Offset: 0xF35E34 VA: 0xF35E34
	|-Array.InternalEnumerator<XmlSchemaObjectTable.XmlSchemaObjectEntry>..ctor
	|
	|-RVA: 0xF35E6C Offset: 0xF35E6C VA: 0xF35E6C
	|-Array.InternalEnumerator<XmlEventCache.XmlEvent>..ctor
	|
	|-RVA: 0xF35EA4 Offset: 0xF35EA4 VA: 0xF35EA4
	|-Array.InternalEnumerator<XmlNamespaceManager.NamespaceDeclaration>..ctor
	|
	|-RVA: 0xF35EDC Offset: 0xF35EDC VA: 0xF35EDC
	|-Array.InternalEnumerator<XmlNodeReaderNavigator.VirtualAttribute>..ctor
	|
	|-RVA: 0xF35F14 Offset: 0xF35F14 VA: 0xF35F14
	|-Array.InternalEnumerator<XmlSqlBinaryReader.AttrInfo>..ctor
	|
	|-RVA: 0xF35F4C Offset: 0xF35F4C VA: 0xF35F4C
	|-Array.InternalEnumerator<XmlSqlBinaryReader.ElemInfo>..ctor
	|
	|-RVA: 0xF35F84 Offset: 0xF35F84 VA: 0xF35F84
	|-Array.InternalEnumerator<XmlSqlBinaryReader.QName>..ctor
	|
	|-RVA: 0xF35FBC Offset: 0xF35FBC VA: 0xF35FBC
	|-Array.InternalEnumerator<XmlTextReaderImpl.ParsingState>..ctor
	|
	|-RVA: 0xF35FF4 Offset: 0xF35FF4 VA: 0xF35FF4
	|-Array.InternalEnumerator<XmlTextWriter.Namespace>..ctor
	|
	|-RVA: 0xF3602C Offset: 0xF3602C VA: 0xF3602C
	|-Array.InternalEnumerator<XmlTextWriter.TagInfo>..ctor
	|
	|-RVA: 0xF36064 Offset: 0xF36064 VA: 0xF36064
	|-Array.InternalEnumerator<XmlWellFormedWriter.AttrName>..ctor
	|
	|-RVA: 0xF3609C Offset: 0xF3609C VA: 0xF3609C
	|-Array.InternalEnumerator<XmlWellFormedWriter.ElementScope>..ctor
	|
	|-RVA: 0xF360D4 Offset: 0xF360D4 VA: 0xF360D4
	|-Array.InternalEnumerator<XmlWellFormedWriter.Namespace>..ctor
	|
	|-RVA: 0xF3610C Offset: 0xF3610C VA: 0xF3610C
	|-Array.InternalEnumerator<MaterialReference>..ctor
	|
	|-RVA: 0xF36144 Offset: 0xF36144 VA: 0xF36144
	|-Array.InternalEnumerator<RichTextTagAttribute>..ctor
	|
	|-RVA: 0xF3617C Offset: 0xF3617C VA: 0xF3617C
	|-Array.InternalEnumerator<TexturePacker.SpriteData>..ctor
	|
	|-RVA: 0xF361B4 Offset: 0xF361B4 VA: 0xF361B4
	|-Array.InternalEnumerator<TMP_CharacterInfo>..ctor
	|
	|-RVA: 0xF361EC Offset: 0xF361EC VA: 0xF361EC
	|-Array.InternalEnumerator<TMP_FontWeightPair>..ctor
	|
	|-RVA: 0xF36224 Offset: 0xF36224 VA: 0xF36224
	|-Array.InternalEnumerator<TMP_LineInfo>..ctor
	|
	|-RVA: 0xF3625C Offset: 0xF3625C VA: 0xF3625C
	|-Array.InternalEnumerator<TMP_LinkInfo>..ctor
	|
	|-RVA: 0xF36294 Offset: 0xF36294 VA: 0xF36294
	|-Array.InternalEnumerator<TMP_MeshInfo>..ctor
	|
	|-RVA: 0xF362CC Offset: 0xF362CC VA: 0xF362CC
	|-Array.InternalEnumerator<TMP_PageInfo>..ctor
	|
	|-RVA: 0xF36304 Offset: 0xF36304 VA: 0xF36304
	|-Array.InternalEnumerator<TMP_Text.UnicodeChar>..ctor
	|
	|-RVA: 0xF36350 Offset: 0xF36350 VA: 0xF36350
	|-Array.InternalEnumerator<TMP_WordInfo>..ctor
	|
	|-RVA: 0xF36388 Offset: 0xF36388 VA: 0xF36388
	|-Array.InternalEnumerator<MoreButton.PopupMenuItem>..ctor
	|
	|-RVA: 0xF363C0 Offset: 0xF363C0 VA: 0xF363C0
	|-Array.InternalEnumerator<Settings.NotificationProfile>..ctor
	|
	|-RVA: 0xF363F8 Offset: 0xF363F8 VA: 0xF363F8
	|-Array.InternalEnumerator<AnimatorClipInfo>..ctor
	|
	|-RVA: 0xF36430 Offset: 0xF36430 VA: 0xF36430
	|-Array.InternalEnumerator<BeforeRenderHelper.OrderBlock>..ctor
	|
	|-RVA: 0xF36468 Offset: 0xF36468 VA: 0xF36468
	|-Array.InternalEnumerator<BoneWeight>..ctor
	|
	|-RVA: 0xF364A0 Offset: 0xF364A0 VA: 0xF364A0
	|-Array.InternalEnumerator<BoundingSphere>..ctor
	|
	|-RVA: 0xF364D8 Offset: 0xF364D8 VA: 0xF364D8
	|-Array.InternalEnumerator<Color32>..ctor
	|
	|-RVA: 0xF36524 Offset: 0xF36524 VA: 0xF36524
	|-Array.InternalEnumerator<Color>..ctor
	|
	|-RVA: 0xF3655C Offset: 0xF3655C VA: 0xF3655C
	|-Array.InternalEnumerator<CombineInstance>..ctor
	|
	|-RVA: 0xF36594 Offset: 0xF36594 VA: 0xF36594
	|-Array.InternalEnumerator<ContactPoint2D>..ctor
	|
	|-RVA: 0xF365CC Offset: 0xF365CC VA: 0xF365CC
	|-Array.InternalEnumerator<ContactPoint>..ctor
	|
	|-RVA: 0xF36604 Offset: 0xF36604 VA: 0xF36604
	|-Array.InternalEnumerator<RaycastResult>..ctor
	|
	|-RVA: 0xF3663C Offset: 0xF3663C VA: 0xF3663C
	|-Array.InternalEnumerator<LightDataGI>..ctor
	|
	|-RVA: 0xF36674 Offset: 0xF36674 VA: 0xF36674
	|-Array.InternalEnumerator<RenderGraphMutableResource>..ctor
	|
	|-RVA: 0xF366C0 Offset: 0xF366C0 VA: 0xF366C0
	|-Array.InternalEnumerator<RenderGraphResource>..ctor
	|
	|-RVA: 0xF366F8 Offset: 0xF366F8 VA: 0xF366F8
	|-Array.InternalEnumerator<RenderGraphResourceRegistry.RendererListResource>..ctor
	|
	|-RVA: 0xF36730 Offset: 0xF36730 VA: 0xF36730
	|-Array.InternalEnumerator<RenderGraphResourceRegistry.TextureResource>..ctor
	|
	|-RVA: 0xF36768 Offset: 0xF36768 VA: 0xF36768
	|-Array.InternalEnumerator<ContourVertex>..ctor
	|
	|-RVA: 0xF367A0 Offset: 0xF367A0 VA: 0xF367A0
	|-Array.InternalEnumerator<Light2DBlendStyle>..ctor
	|
	|-RVA: 0xF367D8 Offset: 0xF367D8 VA: 0xF367D8
	|-Array.InternalEnumerator<ShadowUtility.Edge>..ctor
	|
	|-RVA: 0xF36810 Offset: 0xF36810 VA: 0xF36810
	|-Array.InternalEnumerator<TerrainUtility.TerrainMap.TileCoord>..ctor
	|
	|-RVA: 0xF36848 Offset: 0xF36848 VA: 0xF36848
	|-Array.InternalEnumerator<GradientAlphaKey>..ctor
	|
	|-RVA: 0xF36880 Offset: 0xF36880 VA: 0xF36880
	|-Array.InternalEnumerator<GradientColorKey>..ctor
	|
	|-RVA: 0xF368B8 Offset: 0xF368B8 VA: 0xF368B8
	|-Array.InternalEnumerator<Keyframe>..ctor
	|
	|-RVA: 0xF368F0 Offset: 0xF368F0 VA: 0xF368F0
	|-Array.InternalEnumerator<LayerMask>..ctor
	|
	|-RVA: 0xF3693C Offset: 0xF3693C VA: 0xF3693C
	|-Array.InternalEnumerator<PlayerLoopSystem>..ctor
	|
	|-RVA: 0xF36974 Offset: 0xF36974 VA: 0xF36974
	|-Array.InternalEnumerator<Matrix4x4>..ctor
	|
	|-RVA: 0xF369AC Offset: 0xF369AC VA: 0xF369AC
	|-Array.InternalEnumerator<ParticleSystem.Particle>..ctor
	|
	|-RVA: 0xF369E4 Offset: 0xF369E4 VA: 0xF369E4
	|-Array.InternalEnumerator<Plane>..ctor
	|
	|-RVA: 0xF36A1C Offset: 0xF36A1C VA: 0xF36A1C
	|-Array.InternalEnumerator<Playable>..ctor
	|
	|-RVA: 0xF36A54 Offset: 0xF36A54 VA: 0xF36A54
	|-Array.InternalEnumerator<PlayableBinding>..ctor
	|
	|-RVA: 0xF36A8C Offset: 0xF36A8C VA: 0xF36A8C
	|-Array.InternalEnumerator<Quaternion>..ctor
	|
	|-RVA: 0xF36AC4 Offset: 0xF36AC4 VA: 0xF36AC4
	|-Array.InternalEnumerator<RaycastHit2D>..ctor
	|
	|-RVA: 0xF36AFC Offset: 0xF36AFC VA: 0xF36AFC
	|-Array.InternalEnumerator<RaycastHit>..ctor
	|
	|-RVA: 0xF36B34 Offset: 0xF36B34 VA: 0xF36B34
	|-Array.InternalEnumerator<BatchVisibility>..ctor
	|
	|-RVA: 0xF36B80 Offset: 0xF36B80 VA: 0xF36B80
	|-Array.InternalEnumerator<RenderTargetIdentifier>..ctor
	|
	|-RVA: 0xF36BB8 Offset: 0xF36BB8 VA: 0xF36BB8
	|-Array.InternalEnumerator<ShaderKeyword>..ctor
	|
	|-RVA: 0xF36C04 Offset: 0xF36C04 VA: 0xF36C04
	|-Array.InternalEnumerator<ShaderTagId>..ctor
	|
	|-RVA: 0xF36C50 Offset: 0xF36C50 VA: 0xF36C50
	|-Array.InternalEnumerator<RenderTargetHandle>..ctor
	|
	|-RVA: 0xF36C9C Offset: 0xF36C9C VA: 0xF36C9C
	|-Array.InternalEnumerator<ShaderInput.LightData>..ctor
	|
	|-RVA: 0xF36CD4 Offset: 0xF36CD4 VA: 0xF36CD4
	|-Array.InternalEnumerator<ShaderInput.ShadowData>..ctor
	|
	|-RVA: 0xF36D0C Offset: 0xF36D0C VA: 0xF36D0C
	|-Array.InternalEnumerator<ShadowSliceData>..ctor
	|
	|-RVA: 0xF36D44 Offset: 0xF36D44 VA: 0xF36D44
	|-Array.InternalEnumerator<VisibleLight>..ctor
	|
	|-RVA: 0xF36D7C Offset: 0xF36D7C VA: 0xF36D7C
	|-Array.InternalEnumerator<SendMouseEvents.HitInfo>..ctor
	|
	|-RVA: 0xF36DB4 Offset: 0xF36DB4 VA: 0xF36DB4
	|-Array.InternalEnumerator<SortingLayer>..ctor
	|
	|-RVA: 0xF36E00 Offset: 0xF36E00 VA: 0xF36E00
	|-Array.InternalEnumerator<GlyphRect>..ctor
	|
	|-RVA: 0xF36E38 Offset: 0xF36E38 VA: 0xF36E38
	|-Array.InternalEnumerator<GlyphMarshallingStruct>..ctor
	|
	|-RVA: 0xF36E70 Offset: 0xF36E70 VA: 0xF36E70
	|-Array.InternalEnumerator<GlyphPairAdjustmentRecord>..ctor
	|
	|-RVA: 0xF36EA8 Offset: 0xF36EA8 VA: 0xF36EA8
	|-Array.InternalEnumerator<AnimationOutputWeightProcessor.WeightInfo>..ctor
	|
	|-RVA: 0xF36EE0 Offset: 0xF36EE0 VA: 0xF36EE0
	|-Array.InternalEnumerator<IntervalTreeNode>..ctor
	|
	|-RVA: 0xF36F18 Offset: 0xF36F18 VA: 0xF36F18
	|-Array.InternalEnumerator<IntervalTree.Entry<object>>..ctor
	|
	|-RVA: 0xF36F50 Offset: 0xF36F50 VA: 0xF36F50
	|-Array.InternalEnumerator<TimeNotificationBehaviour.NotificationEntry>..ctor
	|
	|-RVA: 0xF36F88 Offset: 0xF36F88 VA: 0xF36F88
	|-Array.InternalEnumerator<Touch>..ctor
	|
	|-RVA: 0xF36FC0 Offset: 0xF36FC0 VA: 0xF36FC0
	|-Array.InternalEnumerator<ColorBlock>..ctor
	|
	|-RVA: 0xF36FF8 Offset: 0xF36FF8 VA: 0xF36FF8
	|-Array.InternalEnumerator<Navigation>..ctor
	|
	|-RVA: 0xF37030 Offset: 0xF37030 VA: 0xF37030
	|-Array.InternalEnumerator<SpriteState>..ctor
	|
	|-RVA: 0xF37068 Offset: 0xF37068 VA: 0xF37068
	|-Array.InternalEnumerator<UICharInfo>..ctor
	|
	|-RVA: 0xF370A0 Offset: 0xF370A0 VA: 0xF370A0
	|-Array.InternalEnumerator<UILineInfo>..ctor
	|
	|-RVA: 0xF370D8 Offset: 0xF370D8 VA: 0xF370D8
	|-Array.InternalEnumerator<UIVertex>..ctor
	|
	|-RVA: 0xF37110 Offset: 0xF37110 VA: 0xF37110
	|-Array.InternalEnumerator<UnitySynchronizationContext.WorkRequest>..ctor
	|
	|-RVA: 0xF37148 Offset: 0xF37148 VA: 0xF37148
	|-Array.InternalEnumerator<Vector2>..ctor
	|
	|-RVA: 0xF5E3F8 Offset: 0xF5E3F8 VA: 0xF5E3F8
	|-Array.InternalEnumerator<Vector2Int>..ctor
	|
	|-RVA: 0xF5E430 Offset: 0xF5E430 VA: 0xF5E430
	|-Array.InternalEnumerator<Vector3>..ctor
	|
	|-RVA: 0xF5E468 Offset: 0xF5E468 VA: 0xF5E468
	|-Array.InternalEnumerator<Vector3Int>..ctor
	|
	|-RVA: 0xF5E4B4 Offset: 0xF5E4B4 VA: 0xF5E4B4
	|-Array.InternalEnumerator<Vector4>..ctor
	|
	|-RVA: 0xF5E4EC Offset: 0xF5E4EC VA: 0xF5E4EC
	|-Array.InternalEnumerator<jvalue>..ctor
	|
	|-RVA: 0xF5E524 Offset: 0xF5E524 VA: 0xF5E524
	|-Array.InternalEnumerator<paragraph>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF3AD28 Offset: 0xF3AD28 VA: 0xF3AD28
	|-Array.InternalEnumerator<BidStackData>.Dispose
	|
	|-RVA: 0xF3AD60 Offset: 0xF3AD60 VA: 0xF3AD60
	|-Array.InternalEnumerator<ButtonInfo>.Dispose
	|
	|-RVA: 0xF3AD98 Offset: 0xF3AD98 VA: 0xF3AD98
	|-Array.InternalEnumerator<CandleChartData.CandleValue>.Dispose
	|
	|-RVA: 0xF3ADD0 Offset: 0xF3ADD0 VA: 0xF3ADD0
	|-Array.InternalEnumerator<ChartSparseDataSource.KeyElement>.Dispose
	|
	|-RVA: 0xF3AE08 Offset: 0xF3AE08 VA: 0xF3AE08
	|-Array.InternalEnumerator<ChartItemIndex>.Dispose
	|
	|-RVA: 0xF3AE40 Offset: 0xF3AE40 VA: 0xF3AE40
	|-Array.InternalEnumerator<DoubleVector2>.Dispose
	|
	|-RVA: 0xF3AE78 Offset: 0xF3AE78 VA: 0xF3AE78
	|-Array.InternalEnumerator<DoubleVector3>.Dispose
	|
	|-RVA: 0xF3AEB0 Offset: 0xF3AEB0 VA: 0xF3AEB0
	|-Array.InternalEnumerator<MixedSeriesGenericValue>.Dispose
	|
	|-RVA: 0xF3AEE8 Offset: 0xF3AEE8 VA: 0xF3AEE8
	|-Array.InternalEnumerator<ChosenLeague.ClubValue>.Dispose
	|
	|-RVA: 0xF3AF20 Offset: 0xF3AF20 VA: 0xF3AF20
	|-Array.InternalEnumerator<CameraState.CustomBlendable>.Dispose
	|
	|-RVA: 0xF3AF58 Offset: 0xF3AF58 VA: 0xF3AF58
	|-Array.InternalEnumerator<CinemachineBlendListCamera.Instruction>.Dispose
	|
	|-RVA: 0xF3AF90 Offset: 0xF3AF90 VA: 0xF3AF90
	|-Array.InternalEnumerator<CinemachineBlenderSettings.CustomBlend>.Dispose
	|
	|-RVA: 0xF3AFC8 Offset: 0xF3AFC8 VA: 0xF3AFC8
	|-Array.InternalEnumerator<CinemachineClearShot.Pair>.Dispose
	|
	|-RVA: 0xF3B000 Offset: 0xF3B000 VA: 0xF3B000
	|-Array.InternalEnumerator<CinemachineFreeLook.Orbit>.Dispose
	|
	|-RVA: 0xF3B038 Offset: 0xF3B038 VA: 0xF3B038
	|-Array.InternalEnumerator<CinemachinePath.Waypoint>.Dispose
	|
	|-RVA: 0xF3B070 Offset: 0xF3B070 VA: 0xF3B070
	|-Array.InternalEnumerator<CinemachineSmoothPath.Waypoint>.Dispose
	|
	|-RVA: 0xF3B0A8 Offset: 0xF3B0A8 VA: 0xF3B0A8
	|-Array.InternalEnumerator<CinemachineStateDrivenCamera.HashPair>.Dispose
	|
	|-RVA: 0xF3B0E0 Offset: 0xF3B0E0 VA: 0xF3B0E0
	|-Array.InternalEnumerator<CinemachineStateDrivenCamera.Instruction>.Dispose
	|
	|-RVA: 0xF3B118 Offset: 0xF3B118 VA: 0xF3B118
	|-Array.InternalEnumerator<CinemachineStateDrivenCamera.ParentHash>.Dispose
	|
	|-RVA: 0xF3B150 Offset: 0xF3B150 VA: 0xF3B150
	|-Array.InternalEnumerator<CinemachineTargetGroup.Target>.Dispose
	|
	|-RVA: 0xF3B188 Offset: 0xF3B188 VA: 0xF3B188
	|-Array.InternalEnumerator<NoiseSettings.TransformNoiseParams>.Dispose
	|
	|-RVA: 0xF3B1C0 Offset: 0xF3B1C0 VA: 0xF3B1C0
	|-Array.InternalEnumerator<HeadingTracker.Item>.Dispose
	|
	|-RVA: 0xF3B1F8 Offset: 0xF3B1F8 VA: 0xF3B1F8
	|-Array.InternalEnumerator<CompStatsInfo>.Dispose
	|
	|-RVA: 0xF3B230 Offset: 0xF3B230 VA: 0xF3B230
	|-Array.InternalEnumerator<CupTeamsInfo>.Dispose
	|
	|-RVA: 0xF3B27C Offset: 0xF3B27C VA: 0xF3B27C
	|-Array.InternalEnumerator<CupWeekNumInfo>.Dispose
	|
	|-RVA: 0xF3B2B4 Offset: 0xF3B2B4 VA: 0xF3B2B4
	|-Array.InternalEnumerator<ES2Header>.Dispose
	|
	|-RVA: 0xF3B2EC Offset: 0xF3B2EC VA: 0xF3B2EC
	|-Array.InternalEnumerator<ES2Tag>.Dispose
	|
	|-RVA: 0xF3B324 Offset: 0xF3B324 VA: 0xF3B324
	|-Array.InternalEnumerator<FacilityBuilding.Paths>.Dispose
	|
	|-RVA: 0xF3B35C Offset: 0xF3B35C VA: 0xF3B35C
	|-Array.InternalEnumerator<GifFrames.Frame>.Dispose
	|
	|-RVA: 0xF3B394 Offset: 0xF3B394 VA: 0xF3B394
	|-Array.InternalEnumerator<GifFrames.TextureColors>.Dispose
	|
	|-RVA: 0xF3B3CC Offset: 0xF3B3CC VA: 0xF3B3CC
	|-Array.InternalEnumerator<GifImageDesc>.Dispose
	|
	|-RVA: 0xF3B404 Offset: 0xF3B404 VA: 0xF3B404
	|-Array.InternalEnumerator<GraphPreset.BarChartColour>.Dispose
	|
	|-RVA: 0xF3B43C Offset: 0xF3B43C VA: 0xF3B43C
	|-Array.InternalEnumerator<GraphPreset.LineGraphColour>.Dispose
	|
	|-RVA: 0xF3B474 Offset: 0xF3B474 VA: 0xF3B474
	|-Array.InternalEnumerator<GraphPreset.PieChartColour>.Dispose
	|
	|-RVA: 0xF3B4AC Offset: 0xF3B4AC VA: 0xF3B4AC
	|-Array.InternalEnumerator<GraphPreset.RadarChartColour>.Dispose
	|
	|-RVA: 0xF3B4E4 Offset: 0xF3B4E4 VA: 0xF3B4E4
	|-Array.InternalEnumerator<GraphVisualData.LineGraphData>.Dispose
	|
	|-RVA: 0xF3B51C Offset: 0xF3B51C VA: 0xF3B51C
	|-Array.InternalEnumerator<LeagueWeekNumInfo>.Dispose
	|
	|-RVA: 0xF3B554 Offset: 0xF3B554 VA: 0xF3B554
	|-Array.InternalEnumerator<XPathNode>.Dispose
	|
	|-RVA: 0xF3B58C Offset: 0xF3B58C VA: 0xF3B58C
	|-Array.InternalEnumerator<XPathNodeRef>.Dispose
	|
	|-RVA: 0xF3B5C4 Offset: 0xF3B5C4 VA: 0xF3B5C4
	|-Array.InternalEnumerator<ArgumentObject>.Dispose
	|
	|-RVA: 0xF3B5FC Offset: 0xF3B5FC VA: 0xF3B5FC
	|-Array.InternalEnumerator<BSYMMGR.TypeArrayKey>.Dispose
	|
	|-RVA: 0xF3B634 Offset: 0xF3B634 VA: 0xF3B634
	|-Array.InternalEnumerator<ConstVal>.Dispose
	|
	|-RVA: 0xF3B66C Offset: 0xF3B66C VA: 0xF3B66C
	|-Array.InternalEnumerator<KeyPair<object, object>>.Dispose
	|
	|-RVA: 0xF3B6A4 Offset: 0xF3B6A4 VA: 0xF3B6A4
	|-Array.InternalEnumerator<CodePointIndexer.TableRange>.Dispose
	|
	|-RVA: 0xF3B6DC Offset: 0xF3B6DC VA: 0xF3B6DC
	|-Array.InternalEnumerator<JsonPosition>.Dispose
	|
	|-RVA: 0xF3B714 Offset: 0xF3B714 VA: 0xF3B714
	|-Array.InternalEnumerator<StructMultiKey<object, object>>.Dispose
	|
	|-RVA: 0xF3B74C Offset: 0xF3B74C VA: 0xF3B74C
	|-Array.InternalEnumerator<Aabb>.Dispose
	|
	|-RVA: 0xF3B784 Offset: 0xF3B784 VA: 0xF3B784
	|-Array.InternalEnumerator<AffineTransform>.Dispose
	|
	|-RVA: 0xF3B7BC Offset: 0xF3B7BC VA: 0xF3B7BC
	|-Array.InternalEnumerator<BIHNode>.Dispose
	|
	|-RVA: 0xF3B7F4 Offset: 0xF3B7F4 VA: 0xF3B7F4
	|-Array.InternalEnumerator<CellSpan>.Dispose
	|
	|-RVA: 0xF3B82C Offset: 0xF3B82C VA: 0xF3B82C
	|-Array.InternalEnumerator<ColliderRigidbody>.Dispose
	|
	|-RVA: 0xF3B864 Offset: 0xF3B864 VA: 0xF3B864
	|-Array.InternalEnumerator<ColliderShape>.Dispose
	|
	|-RVA: 0xF3B89C Offset: 0xF3B89C VA: 0xF3B89C
	|-Array.InternalEnumerator<CollisionMaterial>.Dispose
	|
	|-RVA: 0xF3B8D4 Offset: 0xF3B8D4 VA: 0xF3B8D4
	|-Array.InternalEnumerator<DFNode>.Dispose
	|
	|-RVA: 0xF3B90C Offset: 0xF3B90C VA: 0xF3B90C
	|-Array.InternalEnumerator<DistanceFieldHeader>.Dispose
	|
	|-RVA: 0xF3B944 Offset: 0xF3B944 VA: 0xF3B944
	|-Array.InternalEnumerator<Edge>.Dispose
	|
	|-RVA: 0xF3B97C Offset: 0xF3B97C VA: 0xF3B97C
	|-Array.InternalEnumerator<EdgeMeshHeader>.Dispose
	|
	|-RVA: 0xF3B9B4 Offset: 0xF3B9B4 VA: 0xF3B9B4
	|-Array.InternalEnumerator<HalfEdgeMesh.Face>.Dispose
	|
	|-RVA: 0xF3B9EC Offset: 0xF3B9EC VA: 0xF3B9EC
	|-Array.InternalEnumerator<HalfEdgeMesh.HalfEdge>.Dispose
	|
	|-RVA: 0xF3BA24 Offset: 0xF3BA24 VA: 0xF3BA24
	|-Array.InternalEnumerator<HalfEdgeMesh.Vertex>.Dispose
	|
	|-RVA: 0xF3BA5C Offset: 0xF3BA5C VA: 0xF3BA5C
	|-Array.InternalEnumerator<HeightFieldHeader>.Dispose
	|
	|-RVA: 0xF3BA94 Offset: 0xF3BA94 VA: 0xF3BA94
	|-Array.InternalEnumerator<StructuralConstraint>.Dispose
	|
	|-RVA: 0xF3BACC Offset: 0xF3BACC VA: 0xF3BACC
	|-Array.InternalEnumerator<Triangle>.Dispose
	|
	|-RVA: 0xF3BB04 Offset: 0xF3BB04 VA: 0xF3BB04
	|-Array.InternalEnumerator<TriangleMeshHeader>.Dispose
	|
	|-RVA: 0xF3BB3C Offset: 0xF3BB3C VA: 0xF3BB3C
	|-Array.InternalEnumerator<VInt4>.Dispose
	|
	|-RVA: 0xF3BB74 Offset: 0xF3BB74 VA: 0xF3BB74
	|-Array.InternalEnumerator<Oni.Contact>.Dispose
	|
	|-RVA: 0xF3BBAC Offset: 0xF3BBAC VA: 0xF3BBAC
	|-Array.InternalEnumerator<Oni.ProfileInfo>.Dispose
	|
	|-RVA: 0xF3EBF0 Offset: 0xF3EBF0 VA: 0xF3EBF0
	|-Array.InternalEnumerator<PlayerConcernDebug.ClubConcernCount>.Dispose
	|
	|-RVA: 0xF3EC28 Offset: 0xF3EC28 VA: 0xF3EC28
	|-Array.InternalEnumerator<AnimationWarping.Warp>.Dispose
	|
	|-RVA: 0xF3EC60 Offset: 0xF3EC60 VA: 0xF3EC60
	|-Array.InternalEnumerator<GrounderQuadruped.Foot>.Dispose
	|
	|-RVA: 0xF3EC98 Offset: 0xF3EC98 VA: 0xF3EC98
	|-Array.InternalEnumerator<IKSolverLimb.AxisDirection>.Dispose
	|
	|-RVA: 0xF3ECD0 Offset: 0xF3ECD0 VA: 0xF3ECD0
	|-Array.InternalEnumerator<RuntimeErrorHandler.Log>.Dispose
	|
	|-RVA: 0xF3ED08 Offset: 0xF3ED08 VA: 0xF3ED08
	|-Array.InternalEnumerator<SQLiteConnection.IndexInfo>.Dispose
	|
	|-RVA: 0xF3ED40 Offset: 0xF3ED40 VA: 0xF3ED40
	|-Array.InternalEnumerator<SQLiteConnection.IndexedColumn>.Dispose
	|
	|-RVA: 0xF3ED78 Offset: 0xF3ED78 VA: 0xF3ED78
	|-Array.InternalEnumerator<ArraySegment<byte>>.Dispose
	|
	|-RVA: 0xF3EDB0 Offset: 0xF3EDB0 VA: 0xF3EDB0
	|-Array.InternalEnumerator<bool>.Dispose
	|
	|-RVA: 0xF3EDE8 Offset: 0xF3EDE8 VA: 0xF3EDE8
	|-Array.InternalEnumerator<byte>.Dispose
	|
	|-RVA: 0xF3EE20 Offset: 0xF3EE20 VA: 0xF3EE20
	|-Array.InternalEnumerator<ByteEnum>.Dispose
	|
	|-RVA: 0xF3EE58 Offset: 0xF3EE58 VA: 0xF3EE58
	|-Array.InternalEnumerator<char>.Dispose
	|
	|-RVA: 0xF3EE90 Offset: 0xF3EE90 VA: 0xF3EE90
	|-Array.InternalEnumerator<DictionaryEntry>.Dispose
	|
	|-RVA: 0xF3EEC8 Offset: 0xF3EEC8 VA: 0xF3EEC8
	|-Array.InternalEnumerator<Dictionary.Entry<ChartSparseDataSource.KeyElement, double>>.Dispose
	|
	|-RVA: 0xF3EF00 Offset: 0xF3EF00 VA: 0xF3EF00
	|-Array.InternalEnumerator<Dictionary.Entry<ChartItemIndex, object>>.Dispose
	|
	|-RVA: 0xF3EF38 Offset: 0xF3EF38 VA: 0xF3EF38
	|-Array.InternalEnumerator<Dictionary.Entry<DoubleVector3, KeyValuePair<object, object>>>.Dispose
	|
	|-RVA: 0xF3EF70 Offset: 0xF3EF70 VA: 0xF3EF70
	|-Array.InternalEnumerator<Dictionary.Entry<CompStatsInfo, object>>.Dispose
	|
	|-RVA: 0xF3EFA8 Offset: 0xF3EFA8 VA: 0xF3EFA8
	|-Array.InternalEnumerator<Dictionary.Entry<XPathNodeRef, XPathNodeRef>>.Dispose
	|
	|-RVA: 0xF3EFE0 Offset: 0xF3EFE0 VA: 0xF3EFE0
	|-Array.InternalEnumerator<Dictionary.Entry<BSYMMGR.TypeArrayKey, object>>.Dispose
	|
	|-RVA: 0xF3F018 Offset: 0xF3F018 VA: 0xF3F018
	|-Array.InternalEnumerator<Dictionary.Entry<KeyPair<object, object>, object>>.Dispose
	|
	|-RVA: 0xF3F050 Offset: 0xF3F050 VA: 0xF3F050
	|-Array.InternalEnumerator<Dictionary.Entry<byte, CupWeekNumInfo>>.Dispose
	|
	|-RVA: 0xF3F088 Offset: 0xF3F088 VA: 0xF3F088
	|-Array.InternalEnumerator<Dictionary.Entry<byte, bool>>.Dispose
	|
	|-RVA: 0xF3F0D4 Offset: 0xF3F0D4 VA: 0xF3F0D4
	|-Array.InternalEnumerator<Dictionary.Entry<byte, byte>>.Dispose
	|
	|-RVA: 0xF3F120 Offset: 0xF3F120 VA: 0xF3F120
	|-Array.InternalEnumerator<Dictionary.Entry<byte, int>>.Dispose
	|
	|-RVA: 0xF3F158 Offset: 0xF3F158 VA: 0xF3F158
	|-Array.InternalEnumerator<Dictionary.Entry<byte, object>>.Dispose
	|
	|-RVA: 0xF3F190 Offset: 0xF3F190 VA: 0xF3F190
	|-Array.InternalEnumerator<Dictionary.Entry<byte, float>>.Dispose
	|
	|-RVA: 0xF3F1C8 Offset: 0xF3F1C8 VA: 0xF3F1C8
	|-Array.InternalEnumerator<Dictionary.Entry<KeyValuePair<object, object>, object>>.Dispose
	|
	|-RVA: 0xF3F200 Offset: 0xF3F200 VA: 0xF3F200
	|-Array.InternalEnumerator<Dictionary.Entry<DateTime, int>>.Dispose
	|
	|-RVA: 0xF3F238 Offset: 0xF3F238 VA: 0xF3F238
	|-Array.InternalEnumerator<Dictionary.Entry<double, object>>.Dispose
	|
	|-RVA: 0xF3F270 Offset: 0xF3F270 VA: 0xF3F270
	|-Array.InternalEnumerator<Dictionary.Entry<Guid, object>>.Dispose
	|
	|-RVA: 0xF3F2A8 Offset: 0xF3F2A8 VA: 0xF3F2A8
	|-Array.InternalEnumerator<Dictionary.Entry<short, byte>>.Dispose
	|
	|-RVA: 0xF3F2F4 Offset: 0xF3F2F4 VA: 0xF3F2F4
	|-Array.InternalEnumerator<Dictionary.Entry<short, DateTime>>.Dispose
	|
	|-RVA: 0xF3F32C Offset: 0xF3F32C VA: 0xF3F32C
	|-Array.InternalEnumerator<Dictionary.Entry<short, double>>.Dispose
	|
	|-RVA: 0xF3F364 Offset: 0xF3F364 VA: 0xF3F364
	|-Array.InternalEnumerator<Dictionary.Entry<short, short>>.Dispose
	|
	|-RVA: 0xF3F3B0 Offset: 0xF3F3B0 VA: 0xF3F3B0
	|-Array.InternalEnumerator<Dictionary.Entry<short, object>>.Dispose
	|
	|-RVA: 0xF3F3E8 Offset: 0xF3F3E8 VA: 0xF3F3E8
	|-Array.InternalEnumerator<Dictionary.Entry<short, float>>.Dispose
	|
	|-RVA: 0xF3F420 Offset: 0xF3F420 VA: 0xF3F420
	|-Array.InternalEnumerator<Dictionary.Entry<int, bool>>.Dispose
	|
	|-RVA: 0xF3F458 Offset: 0xF3F458 VA: 0xF3F458
	|-Array.InternalEnumerator<Dictionary.Entry<int, byte>>.Dispose
	|
	|-RVA: 0xF3F490 Offset: 0xF3F490 VA: 0xF3F490
	|-Array.InternalEnumerator<Dictionary.Entry<int, char>>.Dispose
	|
	|-RVA: 0xF3F4C8 Offset: 0xF3F4C8 VA: 0xF3F4C8
	|-Array.InternalEnumerator<Dictionary.Entry<int, KeyValuePair<object, float>>>.Dispose
	|
	|-RVA: 0xF3F500 Offset: 0xF3F500 VA: 0xF3F500
	|-Array.InternalEnumerator<Dictionary.Entry<int, DateTime>>.Dispose
	|
	|-RVA: 0xF3F538 Offset: 0xF3F538 VA: 0xF3F538
	|-Array.InternalEnumerator<Dictionary.Entry<int, double>>.Dispose
	|
	|-RVA: 0xF3F570 Offset: 0xF3F570 VA: 0xF3F570
	|-Array.InternalEnumerator<Dictionary.Entry<int, short>>.Dispose
	|
	|-RVA: 0xF3F5A8 Offset: 0xF3F5A8 VA: 0xF3F5A8
	|-Array.InternalEnumerator<Dictionary.Entry<int, int>>.Dispose
	|
	|-RVA: 0xF3F5E0 Offset: 0xF3F5E0 VA: 0xF3F5E0
	|-Array.InternalEnumerator<Dictionary.Entry<int, Int32Enum>>.Dispose
	|
	|-RVA: 0xF3F618 Offset: 0xF3F618 VA: 0xF3F618
	|-Array.InternalEnumerator<Dictionary.Entry<int, long>>.Dispose
	|
	|-RVA: 0xF3F650 Offset: 0xF3F650 VA: 0xF3F650
	|-Array.InternalEnumerator<Dictionary.Entry<int, IntPtr>>.Dispose
	|
	|-RVA: 0xF3F688 Offset: 0xF3F688 VA: 0xF3F688
	|-Array.InternalEnumerator<Dictionary.Entry<int, object>>.Dispose
	|
	|-RVA: 0xF3F6C0 Offset: 0xF3F6C0 VA: 0xF3F6C0
	|-Array.InternalEnumerator<Dictionary.Entry<int, float>>.Dispose
	|
	|-RVA: 0xF3F6F8 Offset: 0xF3F6F8 VA: 0xF3F6F8
	|-Array.InternalEnumerator<Dictionary.Entry<int, Vector3>>.Dispose
	|
	|-RVA: 0xF3F730 Offset: 0xF3F730 VA: 0xF3F730
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, bool>>.Dispose
	|
	|-RVA: 0xF3F768 Offset: 0xF3F768 VA: 0xF3F768
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, double>>.Dispose
	|
	|-RVA: 0xF3F7A0 Offset: 0xF3F7A0 VA: 0xF3F7A0
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, int>>.Dispose
	|
	|-RVA: 0xF3F7D8 Offset: 0xF3F7D8 VA: 0xF3F7D8
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, Int32Enum>>.Dispose
	|
	|-RVA: 0xF3F810 Offset: 0xF3F810 VA: 0xF3F810
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, object>>.Dispose
	|
	|-RVA: 0xF3F848 Offset: 0xF3F848 VA: 0xF3F848
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, float>>.Dispose
	|
	|-RVA: 0xF3F880 Offset: 0xF3F880 VA: 0xF3F880
	|-Array.InternalEnumerator<Dictionary.Entry<long, object>>.Dispose
	|
	|-RVA: 0xF3F8B8 Offset: 0xF3F8B8 VA: 0xF3F8B8
	|-Array.InternalEnumerator<Dictionary.Entry<IntPtr, object>>.Dispose
	|
	|-RVA: 0xF3F8F0 Offset: 0xF3F8F0 VA: 0xF3F8F0
	|-Array.InternalEnumerator<Dictionary.Entry<object, ES2Header>>.Dispose
	|
	|-RVA: 0xF3F928 Offset: 0xF3F928 VA: 0xF3F928
	|-Array.InternalEnumerator<Dictionary.Entry<object, ES2Tag>>.Dispose
	|
	|-RVA: 0xF3F960 Offset: 0xF3F960 VA: 0xF3F960
	|-Array.InternalEnumerator<Dictionary.Entry<object, XPathNodeRef>>.Dispose
	|
	|-RVA: 0xF3F998 Offset: 0xF3F998 VA: 0xF3F998
	|-Array.InternalEnumerator<Dictionary.Entry<object, SQLiteConnection.IndexInfo>>.Dispose
	|
	|-RVA: 0xF3F9D0 Offset: 0xF3F9D0 VA: 0xF3F9D0
	|-Array.InternalEnumerator<Dictionary.Entry<object, bool>>.Dispose
	|
	|-RVA: 0xF3FA08 Offset: 0xF3FA08 VA: 0xF3FA08
	|-Array.InternalEnumerator<Dictionary.Entry<object, byte>>.Dispose
	|
	|-RVA: 0xF3FA40 Offset: 0xF3FA40 VA: 0xF3FA40
	|-Array.InternalEnumerator<Dictionary.Entry<object, Decimal>>.Dispose
	|
	|-RVA: 0xF3FA78 Offset: 0xF3FA78 VA: 0xF3FA78
	|-Array.InternalEnumerator<Dictionary.Entry<object, double>>.Dispose
	|
	|-RVA: 0xF3FAB0 Offset: 0xF3FAB0 VA: 0xF3FAB0
	|-Array.InternalEnumerator<Dictionary.Entry<object, short>>.Dispose
	|
	|-RVA: 0xF3FAE8 Offset: 0xF3FAE8 VA: 0xF3FAE8
	|-Array.InternalEnumerator<Dictionary.Entry<object, int>>.Dispose
	|
	|-RVA: 0xF3FB20 Offset: 0xF3FB20 VA: 0xF3FB20
	|-Array.InternalEnumerator<Dictionary.Entry<object, Int32Enum>>.Dispose
	|
	|-RVA: 0xF3FB58 Offset: 0xF3FB58 VA: 0xF3FB58
	|-Array.InternalEnumerator<Dictionary.Entry<object, object>>.Dispose
	|
	|-RVA: 0xF3FB90 Offset: 0xF3FB90 VA: 0xF3FB90
	|-Array.InternalEnumerator<Dictionary.Entry<object, ResourceLocator>>.Dispose
	|
	|-RVA: 0xF3FBC8 Offset: 0xF3FBC8 VA: 0xF3FBC8
	|-Array.InternalEnumerator<Dictionary.Entry<object, float>>.Dispose
	|
	|-RVA: 0xF3FC00 Offset: 0xF3FC00 VA: 0xF3FC00
	|-Array.InternalEnumerator<Dictionary.Entry<object, uint>>.Dispose
	|
	|-RVA: 0xF3FC38 Offset: 0xF3FC38 VA: 0xF3FC38
	|-Array.InternalEnumerator<Dictionary.Entry<object, UInt32Enum>>.Dispose
	|
	|-RVA: 0xF3FC70 Offset: 0xF3FC70 VA: 0xF3FC70
	|-Array.InternalEnumerator<Dictionary.Entry<object, Playable>>.Dispose
	|
	|-RVA: 0xF3FCA8 Offset: 0xF3FCA8 VA: 0xF3FCA8
	|-Array.InternalEnumerator<Dictionary.Entry<HandleRef, object>>.Dispose
	|
	|-RVA: 0xF3FCE0 Offset: 0xF3FCE0 VA: 0xF3FCE0
	|-Array.InternalEnumerator<Dictionary.Entry<float, int>>.Dispose
	|
	|-RVA: 0xF3FD18 Offset: 0xF3FD18 VA: 0xF3FD18
	|-Array.InternalEnumerator<Dictionary.Entry<uint, int>>.Dispose
	|
	|-RVA: 0xF3FD50 Offset: 0xF3FD50 VA: 0xF3FD50
	|-Array.InternalEnumerator<Dictionary.Entry<uint, object>>.Dispose
	|
	|-RVA: 0xF3FD88 Offset: 0xF3FD88 VA: 0xF3FD88
	|-Array.InternalEnumerator<Dictionary.Entry<ValueTuple<object, int>, object>>.Dispose
	|
	|-RVA: 0xF3FDC0 Offset: 0xF3FDC0 VA: 0xF3FDC0
	|-Array.InternalEnumerator<Dictionary.Entry<TerrainUtility.TerrainMap.TileCoord, object>>.Dispose
	|
	|-RVA: 0xF3FDF8 Offset: 0xF3FDF8 VA: 0xF3FDF8
	|-Array.InternalEnumerator<Dictionary.Entry<Vector2Int, HalfEdgeMesh.HalfEdge>>.Dispose
	|
	|-RVA: 0xF3FE30 Offset: 0xF3FE30 VA: 0xF3FE30
	|-Array.InternalEnumerator<Dictionary.Entry<Vector3, HalfEdgeMesh.Vertex>>.Dispose
	|
	|-RVA: 0xF3FE68 Offset: 0xF3FE68 VA: 0xF3FE68
	|-Array.InternalEnumerator<Dictionary.Entry<Vector3, Vector3>>.Dispose
	|
	|-RVA: 0xF3FEA0 Offset: 0xF3FEA0 VA: 0xF3FEA0
	|-Array.InternalEnumerator<HashSet.Slot<int>>.Dispose
	|
	|-RVA: 0xF3FEEC Offset: 0xF3FEEC VA: 0xF3FEEC
	|-Array.InternalEnumerator<HashSet.Slot<Int32Enum>>.Dispose
	|
	|-RVA: 0xF3FF38 Offset: 0xF3FF38 VA: 0xF3FF38
	|-Array.InternalEnumerator<HashSet.Slot<object>>.Dispose
	|
	|-RVA: 0xF3FF70 Offset: 0xF3FF70 VA: 0xF3FF70
	|-Array.InternalEnumerator<KeyValuePair<ChartSparseDataSource.KeyElement, double>>.Dispose
	|
	|-RVA: 0xF3FFA8 Offset: 0xF3FFA8 VA: 0xF3FFA8
	|-Array.InternalEnumerator<KeyValuePair<ChartItemIndex, object>>.Dispose
	|
	|-RVA: 0xF3FFE0 Offset: 0xF3FFE0 VA: 0xF3FFE0
	|-Array.InternalEnumerator<KeyValuePair<DoubleVector3, KeyValuePair<object, object>>>.Dispose
	|
	|-RVA: 0xF40018 Offset: 0xF40018 VA: 0xF40018
	|-Array.InternalEnumerator<KeyValuePair<CompStatsInfo, object>>.Dispose
	|
	|-RVA: 0xF40050 Offset: 0xF40050 VA: 0xF40050
	|-Array.InternalEnumerator<KeyValuePair<XPathNodeRef, XPathNodeRef>>.Dispose
	|
	|-RVA: 0xF40088 Offset: 0xF40088 VA: 0xF40088
	|-Array.InternalEnumerator<KeyValuePair<BSYMMGR.TypeArrayKey, object>>.Dispose
	|
	|-RVA: 0xF400C0 Offset: 0xF400C0 VA: 0xF400C0
	|-Array.InternalEnumerator<KeyValuePair<KeyPair<object, object>, object>>.Dispose
	|
	|-RVA: 0xF400F8 Offset: 0xF400F8 VA: 0xF400F8
	|-Array.InternalEnumerator<KeyValuePair<StructMultiKey<object, object>, object>>.Dispose
	|
	|-RVA: 0xF40130 Offset: 0xF40130 VA: 0xF40130
	|-Array.InternalEnumerator<KeyValuePair<bool, object>>.Dispose
	|
	|-RVA: 0xF40168 Offset: 0xF40168 VA: 0xF40168
	|-Array.InternalEnumerator<KeyValuePair<byte, CupWeekNumInfo>>.Dispose
	|
	|-RVA: 0xF401A0 Offset: 0xF401A0 VA: 0xF401A0
	|-Array.InternalEnumerator<KeyValuePair<byte, bool>>.Dispose
	|
	|-RVA: 0xF401EC Offset: 0xF401EC VA: 0xF401EC
	|-Array.InternalEnumerator<KeyValuePair<byte, byte>>.Dispose
	|
	|-RVA: 0xF40238 Offset: 0xF40238 VA: 0xF40238
	|-Array.InternalEnumerator<KeyValuePair<byte, int>>.Dispose
	|
	|-RVA: 0xF40270 Offset: 0xF40270 VA: 0xF40270
	|-Array.InternalEnumerator<KeyValuePair<byte, object>>.Dispose
	|
	|-RVA: 0xF402A8 Offset: 0xF402A8 VA: 0xF402A8
	|-Array.InternalEnumerator<KeyValuePair<byte, float>>.Dispose
	|
	|-RVA: 0xF402E0 Offset: 0xF402E0 VA: 0xF402E0
	|-Array.InternalEnumerator<KeyValuePair<KeyValuePair<object, object>, object>>.Dispose
	|
	|-RVA: 0xF40318 Offset: 0xF40318 VA: 0xF40318
	|-Array.InternalEnumerator<KeyValuePair<DateTime, int>>.Dispose
	|
	|-RVA: 0xF40350 Offset: 0xF40350 VA: 0xF40350
	|-Array.InternalEnumerator<KeyValuePair<DateTime, object>>.Dispose
	|
	|-RVA: 0xF40388 Offset: 0xF40388 VA: 0xF40388
	|-Array.InternalEnumerator<KeyValuePair<double, object>>.Dispose
	|
	|-RVA: 0xF3D3D4 Offset: 0xF3D3D4 VA: 0xF3D3D4
	|-Array.InternalEnumerator<KeyValuePair<Guid, object>>.Dispose
	|
	|-RVA: 0xF3D40C Offset: 0xF3D40C VA: 0xF3D40C
	|-Array.InternalEnumerator<KeyValuePair<short, byte>>.Dispose
	|
	|-RVA: 0xF3D458 Offset: 0xF3D458 VA: 0xF3D458
	|-Array.InternalEnumerator<KeyValuePair<short, DateTime>>.Dispose
	|
	|-RVA: 0xF3D490 Offset: 0xF3D490 VA: 0xF3D490
	|-Array.InternalEnumerator<KeyValuePair<short, double>>.Dispose
	|
	|-RVA: 0xF3D4C8 Offset: 0xF3D4C8 VA: 0xF3D4C8
	|-Array.InternalEnumerator<KeyValuePair<short, short>>.Dispose
	|
	|-RVA: 0xF3D514 Offset: 0xF3D514 VA: 0xF3D514
	|-Array.InternalEnumerator<KeyValuePair<short, object>>.Dispose
	|
	|-RVA: 0xF3D54C Offset: 0xF3D54C VA: 0xF3D54C
	|-Array.InternalEnumerator<KeyValuePair<short, float>>.Dispose
	|
	|-RVA: 0xF3D584 Offset: 0xF3D584 VA: 0xF3D584
	|-Array.InternalEnumerator<KeyValuePair<int, bool>>.Dispose
	|
	|-RVA: 0xF3D5BC Offset: 0xF3D5BC VA: 0xF3D5BC
	|-Array.InternalEnumerator<KeyValuePair<int, byte>>.Dispose
	|
	|-RVA: 0xF3D5F4 Offset: 0xF3D5F4 VA: 0xF3D5F4
	|-Array.InternalEnumerator<KeyValuePair<int, char>>.Dispose
	|
	|-RVA: 0xF3D62C Offset: 0xF3D62C VA: 0xF3D62C
	|-Array.InternalEnumerator<KeyValuePair<int, KeyValuePair<object, float>>>.Dispose
	|
	|-RVA: 0xF3D664 Offset: 0xF3D664 VA: 0xF3D664
	|-Array.InternalEnumerator<KeyValuePair<int, DateTime>>.Dispose
	|
	|-RVA: 0xF3D69C Offset: 0xF3D69C VA: 0xF3D69C
	|-Array.InternalEnumerator<KeyValuePair<int, double>>.Dispose
	|
	|-RVA: 0xF3D6D4 Offset: 0xF3D6D4 VA: 0xF3D6D4
	|-Array.InternalEnumerator<KeyValuePair<int, short>>.Dispose
	|
	|-RVA: 0xF3D70C Offset: 0xF3D70C VA: 0xF3D70C
	|-Array.InternalEnumerator<KeyValuePair<int, int>>.Dispose
	|
	|-RVA: 0xF3D744 Offset: 0xF3D744 VA: 0xF3D744
	|-Array.InternalEnumerator<KeyValuePair<int, Int32Enum>>.Dispose
	|
	|-RVA: 0xF3D77C Offset: 0xF3D77C VA: 0xF3D77C
	|-Array.InternalEnumerator<KeyValuePair<int, long>>.Dispose
	|
	|-RVA: 0xF3D7B4 Offset: 0xF3D7B4 VA: 0xF3D7B4
	|-Array.InternalEnumerator<KeyValuePair<int, IntPtr>>.Dispose
	|
	|-RVA: 0xF3D7EC Offset: 0xF3D7EC VA: 0xF3D7EC
	|-Array.InternalEnumerator<KeyValuePair<int, object>>.Dispose
	|
	|-RVA: 0xF3D824 Offset: 0xF3D824 VA: 0xF3D824
	|-Array.InternalEnumerator<KeyValuePair<int, float>>.Dispose
	|
	|-RVA: 0xF3D85C Offset: 0xF3D85C VA: 0xF3D85C
	|-Array.InternalEnumerator<KeyValuePair<int, Vector3>>.Dispose
	|
	|-RVA: 0xF3D894 Offset: 0xF3D894 VA: 0xF3D894
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, bool>>.Dispose
	|
	|-RVA: 0xF3D8CC Offset: 0xF3D8CC VA: 0xF3D8CC
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, double>>.Dispose
	|
	|-RVA: 0xF3D904 Offset: 0xF3D904 VA: 0xF3D904
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, int>>.Dispose
	|
	|-RVA: 0xF3D93C Offset: 0xF3D93C VA: 0xF3D93C
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, Int32Enum>>.Dispose
	|
	|-RVA: 0xF3D974 Offset: 0xF3D974 VA: 0xF3D974
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, object>>.Dispose
	|
	|-RVA: 0xF3D9AC Offset: 0xF3D9AC VA: 0xF3D9AC
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, float>>.Dispose
	|
	|-RVA: 0xF3D9E4 Offset: 0xF3D9E4 VA: 0xF3D9E4
	|-Array.InternalEnumerator<KeyValuePair<long, object>>.Dispose
	|
	|-RVA: 0xF3DA1C Offset: 0xF3DA1C VA: 0xF3DA1C
	|-Array.InternalEnumerator<KeyValuePair<IntPtr, object>>.Dispose
	|
	|-RVA: 0xF3DA54 Offset: 0xF3DA54 VA: 0xF3DA54
	|-Array.InternalEnumerator<KeyValuePair<object, ES2Header>>.Dispose
	|
	|-RVA: 0xF3DA8C Offset: 0xF3DA8C VA: 0xF3DA8C
	|-Array.InternalEnumerator<KeyValuePair<object, ES2Tag>>.Dispose
	|
	|-RVA: 0xF3DAC4 Offset: 0xF3DAC4 VA: 0xF3DAC4
	|-Array.InternalEnumerator<KeyValuePair<object, XPathNodeRef>>.Dispose
	|
	|-RVA: 0xF3DAFC Offset: 0xF3DAFC VA: 0xF3DAFC
	|-Array.InternalEnumerator<KeyValuePair<object, SQLiteConnection.IndexInfo>>.Dispose
	|
	|-RVA: 0xF3DB34 Offset: 0xF3DB34 VA: 0xF3DB34
	|-Array.InternalEnumerator<KeyValuePair<object, bool>>.Dispose
	|
	|-RVA: 0xF3DB6C Offset: 0xF3DB6C VA: 0xF3DB6C
	|-Array.InternalEnumerator<KeyValuePair<object, byte>>.Dispose
	|
	|-RVA: 0xF3DBA4 Offset: 0xF3DBA4 VA: 0xF3DBA4
	|-Array.InternalEnumerator<KeyValuePair<object, Decimal>>.Dispose
	|
	|-RVA: 0xF3DBDC Offset: 0xF3DBDC VA: 0xF3DBDC
	|-Array.InternalEnumerator<KeyValuePair<object, double>>.Dispose
	|
	|-RVA: 0xF3DC14 Offset: 0xF3DC14 VA: 0xF3DC14
	|-Array.InternalEnumerator<KeyValuePair<object, short>>.Dispose
	|
	|-RVA: 0xF3DC4C Offset: 0xF3DC4C VA: 0xF3DC4C
	|-Array.InternalEnumerator<KeyValuePair<object, int>>.Dispose
	|
	|-RVA: 0xF3DC84 Offset: 0xF3DC84 VA: 0xF3DC84
	|-Array.InternalEnumerator<KeyValuePair<object, Int32Enum>>.Dispose
	|
	|-RVA: 0xF3DCBC Offset: 0xF3DCBC VA: 0xF3DCBC
	|-Array.InternalEnumerator<KeyValuePair<object, object>>.Dispose
	|
	|-RVA: 0xF3DCF4 Offset: 0xF3DCF4 VA: 0xF3DCF4
	|-Array.InternalEnumerator<KeyValuePair<object, ResourceLocator>>.Dispose
	|
	|-RVA: 0xF3DD2C Offset: 0xF3DD2C VA: 0xF3DD2C
	|-Array.InternalEnumerator<KeyValuePair<object, float>>.Dispose
	|
	|-RVA: 0xF3DD64 Offset: 0xF3DD64 VA: 0xF3DD64
	|-Array.InternalEnumerator<KeyValuePair<object, uint>>.Dispose
	|
	|-RVA: 0xF3DD9C Offset: 0xF3DD9C VA: 0xF3DD9C
	|-Array.InternalEnumerator<KeyValuePair<object, UInt32Enum>>.Dispose
	|
	|-RVA: 0xF3DDD4 Offset: 0xF3DDD4 VA: 0xF3DDD4
	|-Array.InternalEnumerator<KeyValuePair<object, Playable>>.Dispose
	|
	|-RVA: 0xF3DE0C Offset: 0xF3DE0C VA: 0xF3DE0C
	|-Array.InternalEnumerator<KeyValuePair<HandleRef, object>>.Dispose
	|
	|-RVA: 0xF3DE44 Offset: 0xF3DE44 VA: 0xF3DE44
	|-Array.InternalEnumerator<KeyValuePair<float, int>>.Dispose
	|
	|-RVA: 0xF3DE7C Offset: 0xF3DE7C VA: 0xF3DE7C
	|-Array.InternalEnumerator<KeyValuePair<uint, int>>.Dispose
	|
	|-RVA: 0xF3DEB4 Offset: 0xF3DEB4 VA: 0xF3DEB4
	|-Array.InternalEnumerator<KeyValuePair<uint, object>>.Dispose
	|
	|-RVA: 0xF3DEEC Offset: 0xF3DEEC VA: 0xF3DEEC
	|-Array.InternalEnumerator<KeyValuePair<ValueTuple<object, int>, object>>.Dispose
	|
	|-RVA: 0xF3DF24 Offset: 0xF3DF24 VA: 0xF3DF24
	|-Array.InternalEnumerator<KeyValuePair<TerrainUtility.TerrainMap.TileCoord, object>>.Dispose
	|
	|-RVA: 0xF3DF5C Offset: 0xF3DF5C VA: 0xF3DF5C
	|-Array.InternalEnumerator<KeyValuePair<Vector2Int, HalfEdgeMesh.HalfEdge>>.Dispose
	|
	|-RVA: 0xF3DF94 Offset: 0xF3DF94 VA: 0xF3DF94
	|-Array.InternalEnumerator<KeyValuePair<Vector3, HalfEdgeMesh.Vertex>>.Dispose
	|
	|-RVA: 0xF3DFCC Offset: 0xF3DFCC VA: 0xF3DFCC
	|-Array.InternalEnumerator<KeyValuePair<Vector3, Vector3>>.Dispose
	|
	|-RVA: 0xF3E004 Offset: 0xF3E004 VA: 0xF3E004
	|-Array.InternalEnumerator<Hashtable.bucket>.Dispose
	|
	|-RVA: 0xF3E03C Offset: 0xF3E03C VA: 0xF3E03C
	|-Array.InternalEnumerator<AttributeCollection.AttributeEntry>.Dispose
	|
	|-RVA: 0xF3E074 Offset: 0xF3E074 VA: 0xF3E074
	|-Array.InternalEnumerator<DataError.ColumnError>.Dispose
	|
	|-RVA: 0xF3E0AC Offset: 0xF3E0AC VA: 0xF3E0AC
	|-Array.InternalEnumerator<ExpressionParser.ReservedWords>.Dispose
	|
	|-RVA: 0xF3E0E4 Offset: 0xF3E0E4 VA: 0xF3E0E4
	|-Array.InternalEnumerator<IndexField>.Dispose
	|
	|-RVA: 0xF3E11C Offset: 0xF3E11C VA: 0xF3E11C
	|-Array.InternalEnumerator<RBTree.Node<int>>.Dispose
	|
	|-RVA: 0xF3E154 Offset: 0xF3E154 VA: 0xF3E154
	|-Array.InternalEnumerator<RBTree.Node<object>>.Dispose
	|
	|-RVA: 0xF3E18C Offset: 0xF3E18C VA: 0xF3E18C
	|-Array.InternalEnumerator<SqlBinary>.Dispose
	|
	|-RVA: 0xF3E1C4 Offset: 0xF3E1C4 VA: 0xF3E1C4
	|-Array.InternalEnumerator<SqlBoolean>.Dispose
	|
	|-RVA: 0xF3E210 Offset: 0xF3E210 VA: 0xF3E210
	|-Array.InternalEnumerator<SqlByte>.Dispose
	|
	|-RVA: 0xF3E25C Offset: 0xF3E25C VA: 0xF3E25C
	|-Array.InternalEnumerator<SqlDateTime>.Dispose
	|
	|-RVA: 0xF3E2A8 Offset: 0xF3E2A8 VA: 0xF3E2A8
	|-Array.InternalEnumerator<SqlDecimal>.Dispose
	|
	|-RVA: 0xF3E2E0 Offset: 0xF3E2E0 VA: 0xF3E2E0
	|-Array.InternalEnumerator<SqlDouble>.Dispose
	|
	|-RVA: 0xF3E318 Offset: 0xF3E318 VA: 0xF3E318
	|-Array.InternalEnumerator<SqlGuid>.Dispose
	|
	|-RVA: 0xF3E350 Offset: 0xF3E350 VA: 0xF3E350
	|-Array.InternalEnumerator<SqlInt16>.Dispose
	|
	|-RVA: 0xF3E39C Offset: 0xF3E39C VA: 0xF3E39C
	|-Array.InternalEnumerator<SqlInt32>.Dispose
	|
	|-RVA: 0xF3E3D4 Offset: 0xF3E3D4 VA: 0xF3E3D4
	|-Array.InternalEnumerator<SqlInt64>.Dispose
	|
	|-RVA: 0xF3E40C Offset: 0xF3E40C VA: 0xF3E40C
	|-Array.InternalEnumerator<SqlMoney>.Dispose
	|
	|-RVA: 0xF3E444 Offset: 0xF3E444 VA: 0xF3E444
	|-Array.InternalEnumerator<SqlSingle>.Dispose
	|
	|-RVA: 0xF3E47C Offset: 0xF3E47C VA: 0xF3E47C
	|-Array.InternalEnumerator<SqlString>.Dispose
	|
	|-RVA: 0xF3E4B4 Offset: 0xF3E4B4 VA: 0xF3E4B4
	|-Array.InternalEnumerator<DateTime>.Dispose
	|
	|-RVA: 0xF3E4EC Offset: 0xF3E4EC VA: 0xF3E4EC
	|-Array.InternalEnumerator<DateTimeOffset>.Dispose
	|
	|-RVA: 0xF3E524 Offset: 0xF3E524 VA: 0xF3E524
	|-Array.InternalEnumerator<Decimal>.Dispose
	|
	|-RVA: 0xF3E55C Offset: 0xF3E55C VA: 0xF3E55C
	|-Array.InternalEnumerator<double>.Dispose
	|
	|-RVA: 0xF3E594 Offset: 0xF3E594 VA: 0xF3E594
	|-Array.InternalEnumerator<BindingRestrictions.TestBuilder.AndNode>.Dispose
	|
	|-RVA: 0xF3E5CC Offset: 0xF3E5CC VA: 0xF3E5CC
	|-Array.InternalEnumerator<CalendricalCalculationsHelper.EphemerisCorrectionAlgorithmMap>.Dispose
	|
	|-RVA: 0xF3E604 Offset: 0xF3E604 VA: 0xF3E604
	|-Array.InternalEnumerator<InternalCodePageDataItem>.Dispose
	|
	|-RVA: 0xF3E63C Offset: 0xF3E63C VA: 0xF3E63C
	|-Array.InternalEnumerator<InternalEncodingDataItem>.Dispose
	|
	|-RVA: 0xF3E674 Offset: 0xF3E674 VA: 0xF3E674
	|-Array.InternalEnumerator<TimeSpanParse.TimeSpanToken>.Dispose
	|
	|-RVA: 0xF3E6AC Offset: 0xF3E6AC VA: 0xF3E6AC
	|-Array.InternalEnumerator<UmAlQuraCalendar.DateMapping>.Dispose
	|
	|-RVA: 0xF3E6E4 Offset: 0xF3E6E4 VA: 0xF3E6E4
	|-Array.InternalEnumerator<Guid>.Dispose
	|
	|-RVA: 0xF3E71C Offset: 0xF3E71C VA: 0xF3E71C
	|-Array.InternalEnumerator<ZipGenericExtraField>.Dispose
	|
	|-RVA: 0xF3E754 Offset: 0xF3E754 VA: 0xF3E754
	|-Array.InternalEnumerator<short>.Dispose
	|
	|-RVA: 0xF3E78C Offset: 0xF3E78C VA: 0xF3E78C
	|-Array.InternalEnumerator<int>.Dispose
	|
	|-RVA: 0xF3E7C4 Offset: 0xF3E7C4 VA: 0xF3E7C4
	|-Array.InternalEnumerator<Int32Enum>.Dispose
	|
	|-RVA: 0xF3E7FC Offset: 0xF3E7FC VA: 0xF3E7FC
	|-Array.InternalEnumerator<long>.Dispose
	|
	|-RVA: 0xF3E834 Offset: 0xF3E834 VA: 0xF3E834
	|-Array.InternalEnumerator<IntPtr>.Dispose
	|
	|-RVA: 0xF3E86C Offset: 0xF3E86C VA: 0xF3E86C
	|-Array.InternalEnumerator<InterpretedFrameInfo>.Dispose
	|
	|-RVA: 0xF3E8A4 Offset: 0xF3E8A4 VA: 0xF3E8A4
	|-Array.InternalEnumerator<LocalDefinition>.Dispose
	|
	|-RVA: 0xF3E8DC Offset: 0xF3E8DC VA: 0xF3E8DC
	|-Array.InternalEnumerator<RuntimeLabel>.Dispose
	|
	|-RVA: 0xF3E928 Offset: 0xF3E928 VA: 0xF3E928
	|-Array.InternalEnumerator<Set.Slot<LeagueWeekNumInfo>>.Dispose
	|
	|-RVA: 0xF3E960 Offset: 0xF3E960 VA: 0xF3E960
	|-Array.InternalEnumerator<Set.Slot<char>>.Dispose
	|
	|-RVA: 0xF3E9AC Offset: 0xF3E9AC VA: 0xF3E9AC
	|-Array.InternalEnumerator<Set.Slot<int>>.Dispose
	|
	|-RVA: 0xF3E9F8 Offset: 0xF3E9F8 VA: 0xF3E9F8
	|-Array.InternalEnumerator<Set.Slot<object>>.Dispose
	|
	|-RVA: 0xF3EA30 Offset: 0xF3EA30 VA: 0xF3EA30
	|-Array.InternalEnumerator<CookieTokenizer.RecognizedAttribute>.Dispose
	|
	|-RVA: 0xF3EA68 Offset: 0xF3EA68 VA: 0xF3EA68
	|-Array.InternalEnumerator<HeaderVariantInfo>.Dispose
	|
	|-RVA: 0xF3EAA0 Offset: 0xF3EAA0 VA: 0xF3EAA0
	|-Array.InternalEnumerator<Socket.WSABUF>.Dispose
	|
	|-RVA: 0xF3EAD8 Offset: 0xF3EAD8 VA: 0xF3EAD8
	|-Array.InternalEnumerator<BigInteger>.Dispose
	|
	|-RVA: 0xF3EB10 Offset: 0xF3EB10 VA: 0xF3EB10
	|-Array.InternalEnumerator<object>.Dispose
	|
	|-RVA: 0xF3EB48 Offset: 0xF3EB48 VA: 0xF3EB48
	|-Array.InternalEnumerator<ParameterizedStrings.FormatParam>.Dispose
	|
	|-RVA: 0xF3EB80 Offset: 0xF3EB80 VA: 0xF3EB80
	|-Array.InternalEnumerator<CustomAttributeNamedArgument>.Dispose
	|
	|-RVA: 0xF3EBB8 Offset: 0xF3EBB8 VA: 0xF3EBB8
	|-Array.InternalEnumerator<CustomAttributeTypedArgument>.Dispose
	|
	|-RVA: 0xF358DC Offset: 0xF358DC VA: 0xF358DC
	|-Array.InternalEnumerator<ParameterModifier>.Dispose
	|
	|-RVA: 0xF35914 Offset: 0xF35914 VA: 0xF35914
	|-Array.InternalEnumerator<ResourceLocator>.Dispose
	|
	|-RVA: 0xF3594C Offset: 0xF3594C VA: 0xF3594C
	|-Array.InternalEnumerator<Ephemeron>.Dispose
	|
	|-RVA: 0xF35984 Offset: 0xF35984 VA: 0xF35984
	|-Array.InternalEnumerator<GCHandle>.Dispose
	|
	|-RVA: 0xF359D0 Offset: 0xF359D0 VA: 0xF359D0
	|-Array.InternalEnumerator<HandleRef>.Dispose
	|
	|-RVA: 0xF35A08 Offset: 0xF35A08 VA: 0xF35A08
	|-Array.InternalEnumerator<sbyte>.Dispose
	|
	|-RVA: 0xF35A40 Offset: 0xF35A40 VA: 0xF35A40
	|-Array.InternalEnumerator<X509ChainStatus>.Dispose
	|
	|-RVA: 0xF35A78 Offset: 0xF35A78 VA: 0xF35A78
	|-Array.InternalEnumerator<float>.Dispose
	|
	|-RVA: 0xF35AB0 Offset: 0xF35AB0 VA: 0xF35AB0
	|-Array.InternalEnumerator<RegexCharClass.LowerCaseMapping>.Dispose
	|
	|-RVA: 0xF35AFC Offset: 0xF35AFC VA: 0xF35AFC
	|-Array.InternalEnumerator<CancellationTokenRegistration>.Dispose
	|
	|-RVA: 0xF35B34 Offset: 0xF35B34 VA: 0xF35B34
	|-Array.InternalEnumerator<TimeSpan>.Dispose
	|
	|-RVA: 0xF35B6C Offset: 0xF35B6C VA: 0xF35B6C
	|-Array.InternalEnumerator<ushort>.Dispose
	|
	|-RVA: 0xF35BA4 Offset: 0xF35BA4 VA: 0xF35BA4
	|-Array.InternalEnumerator<UInt16Enum>.Dispose
	|
	|-RVA: 0xF35BDC Offset: 0xF35BDC VA: 0xF35BDC
	|-Array.InternalEnumerator<uint>.Dispose
	|
	|-RVA: 0xF35C14 Offset: 0xF35C14 VA: 0xF35C14
	|-Array.InternalEnumerator<UInt32Enum>.Dispose
	|
	|-RVA: 0xF35C4C Offset: 0xF35C4C VA: 0xF35C4C
	|-Array.InternalEnumerator<ulong>.Dispose
	|
	|-RVA: 0xF35C84 Offset: 0xF35C84 VA: 0xF35C84
	|-Array.InternalEnumerator<ValueTuple<int, object>>.Dispose
	|
	|-RVA: 0xF35CBC Offset: 0xF35CBC VA: 0xF35CBC
	|-Array.InternalEnumerator<ValueTuple<object, int>>.Dispose
	|
	|-RVA: 0xF35CF4 Offset: 0xF35CF4 VA: 0xF35CF4
	|-Array.InternalEnumerator<ValueTuple<object, ValueTuple<object, int>>>.Dispose
	|
	|-RVA: 0xF35D2C Offset: 0xF35D2C VA: 0xF35D2C
	|-Array.InternalEnumerator<ValueTuple<float, object>>.Dispose
	|
	|-RVA: 0xF35D64 Offset: 0xF35D64 VA: 0xF35D64
	|-Array.InternalEnumerator<XHashtable.XHashtableState.Entry<object>>.Dispose
	|
	|-RVA: 0xF35D9C Offset: 0xF35D9C VA: 0xF35D9C
	|-Array.InternalEnumerator<FacetsChecker.FacetsCompiler.Map>.Dispose
	|
	|-RVA: 0xF35DD4 Offset: 0xF35DD4 VA: 0xF35DD4
	|-Array.InternalEnumerator<RangePositionInfo>.Dispose
	|
	|-RVA: 0xF35E0C Offset: 0xF35E0C VA: 0xF35E0C
	|-Array.InternalEnumerator<SequenceNode.SequenceConstructPosContext>.Dispose
	|
	|-RVA: 0xF35E44 Offset: 0xF35E44 VA: 0xF35E44
	|-Array.InternalEnumerator<XmlSchemaObjectTable.XmlSchemaObjectEntry>.Dispose
	|
	|-RVA: 0xF35E7C Offset: 0xF35E7C VA: 0xF35E7C
	|-Array.InternalEnumerator<XmlEventCache.XmlEvent>.Dispose
	|
	|-RVA: 0xF35EB4 Offset: 0xF35EB4 VA: 0xF35EB4
	|-Array.InternalEnumerator<XmlNamespaceManager.NamespaceDeclaration>.Dispose
	|
	|-RVA: 0xF35EEC Offset: 0xF35EEC VA: 0xF35EEC
	|-Array.InternalEnumerator<XmlNodeReaderNavigator.VirtualAttribute>.Dispose
	|
	|-RVA: 0xF35F24 Offset: 0xF35F24 VA: 0xF35F24
	|-Array.InternalEnumerator<XmlSqlBinaryReader.AttrInfo>.Dispose
	|
	|-RVA: 0xF35F5C Offset: 0xF35F5C VA: 0xF35F5C
	|-Array.InternalEnumerator<XmlSqlBinaryReader.ElemInfo>.Dispose
	|
	|-RVA: 0xF35F94 Offset: 0xF35F94 VA: 0xF35F94
	|-Array.InternalEnumerator<XmlSqlBinaryReader.QName>.Dispose
	|
	|-RVA: 0xF35FCC Offset: 0xF35FCC VA: 0xF35FCC
	|-Array.InternalEnumerator<XmlTextReaderImpl.ParsingState>.Dispose
	|
	|-RVA: 0xF36004 Offset: 0xF36004 VA: 0xF36004
	|-Array.InternalEnumerator<XmlTextWriter.Namespace>.Dispose
	|
	|-RVA: 0xF3603C Offset: 0xF3603C VA: 0xF3603C
	|-Array.InternalEnumerator<XmlTextWriter.TagInfo>.Dispose
	|
	|-RVA: 0xF36074 Offset: 0xF36074 VA: 0xF36074
	|-Array.InternalEnumerator<XmlWellFormedWriter.AttrName>.Dispose
	|
	|-RVA: 0xF360AC Offset: 0xF360AC VA: 0xF360AC
	|-Array.InternalEnumerator<XmlWellFormedWriter.ElementScope>.Dispose
	|
	|-RVA: 0xF360E4 Offset: 0xF360E4 VA: 0xF360E4
	|-Array.InternalEnumerator<XmlWellFormedWriter.Namespace>.Dispose
	|
	|-RVA: 0xF3611C Offset: 0xF3611C VA: 0xF3611C
	|-Array.InternalEnumerator<MaterialReference>.Dispose
	|
	|-RVA: 0xF36154 Offset: 0xF36154 VA: 0xF36154
	|-Array.InternalEnumerator<RichTextTagAttribute>.Dispose
	|
	|-RVA: 0xF3618C Offset: 0xF3618C VA: 0xF3618C
	|-Array.InternalEnumerator<TexturePacker.SpriteData>.Dispose
	|
	|-RVA: 0xF361C4 Offset: 0xF361C4 VA: 0xF361C4
	|-Array.InternalEnumerator<TMP_CharacterInfo>.Dispose
	|
	|-RVA: 0xF361FC Offset: 0xF361FC VA: 0xF361FC
	|-Array.InternalEnumerator<TMP_FontWeightPair>.Dispose
	|
	|-RVA: 0xF36234 Offset: 0xF36234 VA: 0xF36234
	|-Array.InternalEnumerator<TMP_LineInfo>.Dispose
	|
	|-RVA: 0xF3626C Offset: 0xF3626C VA: 0xF3626C
	|-Array.InternalEnumerator<TMP_LinkInfo>.Dispose
	|
	|-RVA: 0xF362A4 Offset: 0xF362A4 VA: 0xF362A4
	|-Array.InternalEnumerator<TMP_MeshInfo>.Dispose
	|
	|-RVA: 0xF362DC Offset: 0xF362DC VA: 0xF362DC
	|-Array.InternalEnumerator<TMP_PageInfo>.Dispose
	|
	|-RVA: 0xF36314 Offset: 0xF36314 VA: 0xF36314
	|-Array.InternalEnumerator<TMP_Text.UnicodeChar>.Dispose
	|
	|-RVA: 0xF36360 Offset: 0xF36360 VA: 0xF36360
	|-Array.InternalEnumerator<TMP_WordInfo>.Dispose
	|
	|-RVA: 0xF36398 Offset: 0xF36398 VA: 0xF36398
	|-Array.InternalEnumerator<MoreButton.PopupMenuItem>.Dispose
	|
	|-RVA: 0xF363D0 Offset: 0xF363D0 VA: 0xF363D0
	|-Array.InternalEnumerator<Settings.NotificationProfile>.Dispose
	|
	|-RVA: 0xF36408 Offset: 0xF36408 VA: 0xF36408
	|-Array.InternalEnumerator<AnimatorClipInfo>.Dispose
	|
	|-RVA: 0xF36440 Offset: 0xF36440 VA: 0xF36440
	|-Array.InternalEnumerator<BeforeRenderHelper.OrderBlock>.Dispose
	|
	|-RVA: 0xF36478 Offset: 0xF36478 VA: 0xF36478
	|-Array.InternalEnumerator<BoneWeight>.Dispose
	|
	|-RVA: 0xF364B0 Offset: 0xF364B0 VA: 0xF364B0
	|-Array.InternalEnumerator<BoundingSphere>.Dispose
	|
	|-RVA: 0xF364E8 Offset: 0xF364E8 VA: 0xF364E8
	|-Array.InternalEnumerator<Color32>.Dispose
	|
	|-RVA: 0xF36534 Offset: 0xF36534 VA: 0xF36534
	|-Array.InternalEnumerator<Color>.Dispose
	|
	|-RVA: 0xF3656C Offset: 0xF3656C VA: 0xF3656C
	|-Array.InternalEnumerator<CombineInstance>.Dispose
	|
	|-RVA: 0xF365A4 Offset: 0xF365A4 VA: 0xF365A4
	|-Array.InternalEnumerator<ContactPoint2D>.Dispose
	|
	|-RVA: 0xF365DC Offset: 0xF365DC VA: 0xF365DC
	|-Array.InternalEnumerator<ContactPoint>.Dispose
	|
	|-RVA: 0xF36614 Offset: 0xF36614 VA: 0xF36614
	|-Array.InternalEnumerator<RaycastResult>.Dispose
	|
	|-RVA: 0xF3664C Offset: 0xF3664C VA: 0xF3664C
	|-Array.InternalEnumerator<LightDataGI>.Dispose
	|
	|-RVA: 0xF36684 Offset: 0xF36684 VA: 0xF36684
	|-Array.InternalEnumerator<RenderGraphMutableResource>.Dispose
	|
	|-RVA: 0xF366D0 Offset: 0xF366D0 VA: 0xF366D0
	|-Array.InternalEnumerator<RenderGraphResource>.Dispose
	|
	|-RVA: 0xF36708 Offset: 0xF36708 VA: 0xF36708
	|-Array.InternalEnumerator<RenderGraphResourceRegistry.RendererListResource>.Dispose
	|
	|-RVA: 0xF36740 Offset: 0xF36740 VA: 0xF36740
	|-Array.InternalEnumerator<RenderGraphResourceRegistry.TextureResource>.Dispose
	|
	|-RVA: 0xF36778 Offset: 0xF36778 VA: 0xF36778
	|-Array.InternalEnumerator<ContourVertex>.Dispose
	|
	|-RVA: 0xF367B0 Offset: 0xF367B0 VA: 0xF367B0
	|-Array.InternalEnumerator<Light2DBlendStyle>.Dispose
	|
	|-RVA: 0xF367E8 Offset: 0xF367E8 VA: 0xF367E8
	|-Array.InternalEnumerator<ShadowUtility.Edge>.Dispose
	|
	|-RVA: 0xF36820 Offset: 0xF36820 VA: 0xF36820
	|-Array.InternalEnumerator<TerrainUtility.TerrainMap.TileCoord>.Dispose
	|
	|-RVA: 0xF36858 Offset: 0xF36858 VA: 0xF36858
	|-Array.InternalEnumerator<GradientAlphaKey>.Dispose
	|
	|-RVA: 0xF36890 Offset: 0xF36890 VA: 0xF36890
	|-Array.InternalEnumerator<GradientColorKey>.Dispose
	|
	|-RVA: 0xF368C8 Offset: 0xF368C8 VA: 0xF368C8
	|-Array.InternalEnumerator<Keyframe>.Dispose
	|
	|-RVA: 0xF36900 Offset: 0xF36900 VA: 0xF36900
	|-Array.InternalEnumerator<LayerMask>.Dispose
	|
	|-RVA: 0xF3694C Offset: 0xF3694C VA: 0xF3694C
	|-Array.InternalEnumerator<PlayerLoopSystem>.Dispose
	|
	|-RVA: 0xF36984 Offset: 0xF36984 VA: 0xF36984
	|-Array.InternalEnumerator<Matrix4x4>.Dispose
	|
	|-RVA: 0xF369BC Offset: 0xF369BC VA: 0xF369BC
	|-Array.InternalEnumerator<ParticleSystem.Particle>.Dispose
	|
	|-RVA: 0xF369F4 Offset: 0xF369F4 VA: 0xF369F4
	|-Array.InternalEnumerator<Plane>.Dispose
	|
	|-RVA: 0xF36A2C Offset: 0xF36A2C VA: 0xF36A2C
	|-Array.InternalEnumerator<Playable>.Dispose
	|
	|-RVA: 0xF36A64 Offset: 0xF36A64 VA: 0xF36A64
	|-Array.InternalEnumerator<PlayableBinding>.Dispose
	|
	|-RVA: 0xF36A9C Offset: 0xF36A9C VA: 0xF36A9C
	|-Array.InternalEnumerator<Quaternion>.Dispose
	|
	|-RVA: 0xF36AD4 Offset: 0xF36AD4 VA: 0xF36AD4
	|-Array.InternalEnumerator<RaycastHit2D>.Dispose
	|
	|-RVA: 0xF36B0C Offset: 0xF36B0C VA: 0xF36B0C
	|-Array.InternalEnumerator<RaycastHit>.Dispose
	|
	|-RVA: 0xF36B44 Offset: 0xF36B44 VA: 0xF36B44
	|-Array.InternalEnumerator<BatchVisibility>.Dispose
	|
	|-RVA: 0xF36B90 Offset: 0xF36B90 VA: 0xF36B90
	|-Array.InternalEnumerator<RenderTargetIdentifier>.Dispose
	|
	|-RVA: 0xF36BC8 Offset: 0xF36BC8 VA: 0xF36BC8
	|-Array.InternalEnumerator<ShaderKeyword>.Dispose
	|
	|-RVA: 0xF36C14 Offset: 0xF36C14 VA: 0xF36C14
	|-Array.InternalEnumerator<ShaderTagId>.Dispose
	|
	|-RVA: 0xF36C60 Offset: 0xF36C60 VA: 0xF36C60
	|-Array.InternalEnumerator<RenderTargetHandle>.Dispose
	|
	|-RVA: 0xF36CAC Offset: 0xF36CAC VA: 0xF36CAC
	|-Array.InternalEnumerator<ShaderInput.LightData>.Dispose
	|
	|-RVA: 0xF36CE4 Offset: 0xF36CE4 VA: 0xF36CE4
	|-Array.InternalEnumerator<ShaderInput.ShadowData>.Dispose
	|
	|-RVA: 0xF36D1C Offset: 0xF36D1C VA: 0xF36D1C
	|-Array.InternalEnumerator<ShadowSliceData>.Dispose
	|
	|-RVA: 0xF36D54 Offset: 0xF36D54 VA: 0xF36D54
	|-Array.InternalEnumerator<VisibleLight>.Dispose
	|
	|-RVA: 0xF36D8C Offset: 0xF36D8C VA: 0xF36D8C
	|-Array.InternalEnumerator<SendMouseEvents.HitInfo>.Dispose
	|
	|-RVA: 0xF36DC4 Offset: 0xF36DC4 VA: 0xF36DC4
	|-Array.InternalEnumerator<SortingLayer>.Dispose
	|
	|-RVA: 0xF36E10 Offset: 0xF36E10 VA: 0xF36E10
	|-Array.InternalEnumerator<GlyphRect>.Dispose
	|
	|-RVA: 0xF36E48 Offset: 0xF36E48 VA: 0xF36E48
	|-Array.InternalEnumerator<GlyphMarshallingStruct>.Dispose
	|
	|-RVA: 0xF36E80 Offset: 0xF36E80 VA: 0xF36E80
	|-Array.InternalEnumerator<GlyphPairAdjustmentRecord>.Dispose
	|
	|-RVA: 0xF36EB8 Offset: 0xF36EB8 VA: 0xF36EB8
	|-Array.InternalEnumerator<AnimationOutputWeightProcessor.WeightInfo>.Dispose
	|
	|-RVA: 0xF36EF0 Offset: 0xF36EF0 VA: 0xF36EF0
	|-Array.InternalEnumerator<IntervalTreeNode>.Dispose
	|
	|-RVA: 0xF36F28 Offset: 0xF36F28 VA: 0xF36F28
	|-Array.InternalEnumerator<IntervalTree.Entry<object>>.Dispose
	|
	|-RVA: 0xF36F60 Offset: 0xF36F60 VA: 0xF36F60
	|-Array.InternalEnumerator<TimeNotificationBehaviour.NotificationEntry>.Dispose
	|
	|-RVA: 0xF36F98 Offset: 0xF36F98 VA: 0xF36F98
	|-Array.InternalEnumerator<Touch>.Dispose
	|
	|-RVA: 0xF36FD0 Offset: 0xF36FD0 VA: 0xF36FD0
	|-Array.InternalEnumerator<ColorBlock>.Dispose
	|
	|-RVA: 0xF37008 Offset: 0xF37008 VA: 0xF37008
	|-Array.InternalEnumerator<Navigation>.Dispose
	|
	|-RVA: 0xF37040 Offset: 0xF37040 VA: 0xF37040
	|-Array.InternalEnumerator<SpriteState>.Dispose
	|
	|-RVA: 0xF37078 Offset: 0xF37078 VA: 0xF37078
	|-Array.InternalEnumerator<UICharInfo>.Dispose
	|
	|-RVA: 0xF370B0 Offset: 0xF370B0 VA: 0xF370B0
	|-Array.InternalEnumerator<UILineInfo>.Dispose
	|
	|-RVA: 0xF370E8 Offset: 0xF370E8 VA: 0xF370E8
	|-Array.InternalEnumerator<UIVertex>.Dispose
	|
	|-RVA: 0xF37120 Offset: 0xF37120 VA: 0xF37120
	|-Array.InternalEnumerator<UnitySynchronizationContext.WorkRequest>.Dispose
	|
	|-RVA: 0xF37158 Offset: 0xF37158 VA: 0xF37158
	|-Array.InternalEnumerator<Vector2>.Dispose
	|
	|-RVA: 0xF5E408 Offset: 0xF5E408 VA: 0xF5E408
	|-Array.InternalEnumerator<Vector2Int>.Dispose
	|
	|-RVA: 0xF5E440 Offset: 0xF5E440 VA: 0xF5E440
	|-Array.InternalEnumerator<Vector3>.Dispose
	|
	|-RVA: 0xF5E478 Offset: 0xF5E478 VA: 0xF5E478
	|-Array.InternalEnumerator<Vector3Int>.Dispose
	|
	|-RVA: 0xF5E4C4 Offset: 0xF5E4C4 VA: 0xF5E4C4
	|-Array.InternalEnumerator<Vector4>.Dispose
	|
	|-RVA: 0xF5E4FC Offset: 0xF5E4FC VA: 0xF5E4FC
	|-Array.InternalEnumerator<jvalue>.Dispose
	|
	|-RVA: 0xF5E534 Offset: 0xF5E534 VA: 0xF5E534
	|-Array.InternalEnumerator<paragraph>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF3AD2C Offset: 0xF3AD2C VA: 0xF3AD2C
	|-Array.InternalEnumerator<BidStackData>.MoveNext
	|
	|-RVA: 0xF3AD64 Offset: 0xF3AD64 VA: 0xF3AD64
	|-Array.InternalEnumerator<ButtonInfo>.MoveNext
	|
	|-RVA: 0xF3AD9C Offset: 0xF3AD9C VA: 0xF3AD9C
	|-Array.InternalEnumerator<CandleChartData.CandleValue>.MoveNext
	|
	|-RVA: 0xF3ADD4 Offset: 0xF3ADD4 VA: 0xF3ADD4
	|-Array.InternalEnumerator<ChartSparseDataSource.KeyElement>.MoveNext
	|
	|-RVA: 0xF3AE0C Offset: 0xF3AE0C VA: 0xF3AE0C
	|-Array.InternalEnumerator<ChartItemIndex>.MoveNext
	|
	|-RVA: 0xF3AE44 Offset: 0xF3AE44 VA: 0xF3AE44
	|-Array.InternalEnumerator<DoubleVector2>.MoveNext
	|
	|-RVA: 0xF3AE7C Offset: 0xF3AE7C VA: 0xF3AE7C
	|-Array.InternalEnumerator<DoubleVector3>.MoveNext
	|
	|-RVA: 0xF3AEB4 Offset: 0xF3AEB4 VA: 0xF3AEB4
	|-Array.InternalEnumerator<MixedSeriesGenericValue>.MoveNext
	|
	|-RVA: 0xF3AEEC Offset: 0xF3AEEC VA: 0xF3AEEC
	|-Array.InternalEnumerator<ChosenLeague.ClubValue>.MoveNext
	|
	|-RVA: 0xF3AF24 Offset: 0xF3AF24 VA: 0xF3AF24
	|-Array.InternalEnumerator<CameraState.CustomBlendable>.MoveNext
	|
	|-RVA: 0xF3AF5C Offset: 0xF3AF5C VA: 0xF3AF5C
	|-Array.InternalEnumerator<CinemachineBlendListCamera.Instruction>.MoveNext
	|
	|-RVA: 0xF3AF94 Offset: 0xF3AF94 VA: 0xF3AF94
	|-Array.InternalEnumerator<CinemachineBlenderSettings.CustomBlend>.MoveNext
	|
	|-RVA: 0xF3AFCC Offset: 0xF3AFCC VA: 0xF3AFCC
	|-Array.InternalEnumerator<CinemachineClearShot.Pair>.MoveNext
	|
	|-RVA: 0xF3B004 Offset: 0xF3B004 VA: 0xF3B004
	|-Array.InternalEnumerator<CinemachineFreeLook.Orbit>.MoveNext
	|
	|-RVA: 0xF3B03C Offset: 0xF3B03C VA: 0xF3B03C
	|-Array.InternalEnumerator<CinemachinePath.Waypoint>.MoveNext
	|
	|-RVA: 0xF3B074 Offset: 0xF3B074 VA: 0xF3B074
	|-Array.InternalEnumerator<CinemachineSmoothPath.Waypoint>.MoveNext
	|
	|-RVA: 0xF3B0AC Offset: 0xF3B0AC VA: 0xF3B0AC
	|-Array.InternalEnumerator<CinemachineStateDrivenCamera.HashPair>.MoveNext
	|
	|-RVA: 0xF3B0E4 Offset: 0xF3B0E4 VA: 0xF3B0E4
	|-Array.InternalEnumerator<CinemachineStateDrivenCamera.Instruction>.MoveNext
	|
	|-RVA: 0xF3B11C Offset: 0xF3B11C VA: 0xF3B11C
	|-Array.InternalEnumerator<CinemachineStateDrivenCamera.ParentHash>.MoveNext
	|
	|-RVA: 0xF3B154 Offset: 0xF3B154 VA: 0xF3B154
	|-Array.InternalEnumerator<CinemachineTargetGroup.Target>.MoveNext
	|
	|-RVA: 0xF3B18C Offset: 0xF3B18C VA: 0xF3B18C
	|-Array.InternalEnumerator<NoiseSettings.TransformNoiseParams>.MoveNext
	|
	|-RVA: 0xF3B1C4 Offset: 0xF3B1C4 VA: 0xF3B1C4
	|-Array.InternalEnumerator<HeadingTracker.Item>.MoveNext
	|
	|-RVA: 0xF3B1FC Offset: 0xF3B1FC VA: 0xF3B1FC
	|-Array.InternalEnumerator<CompStatsInfo>.MoveNext
	|
	|-RVA: 0xF3B234 Offset: 0xF3B234 VA: 0xF3B234
	|-Array.InternalEnumerator<CupTeamsInfo>.MoveNext
	|
	|-RVA: 0xF3B280 Offset: 0xF3B280 VA: 0xF3B280
	|-Array.InternalEnumerator<CupWeekNumInfo>.MoveNext
	|
	|-RVA: 0xF3B2B8 Offset: 0xF3B2B8 VA: 0xF3B2B8
	|-Array.InternalEnumerator<ES2Header>.MoveNext
	|
	|-RVA: 0xF3B2F0 Offset: 0xF3B2F0 VA: 0xF3B2F0
	|-Array.InternalEnumerator<ES2Tag>.MoveNext
	|
	|-RVA: 0xF3B328 Offset: 0xF3B328 VA: 0xF3B328
	|-Array.InternalEnumerator<FacilityBuilding.Paths>.MoveNext
	|
	|-RVA: 0xF3B360 Offset: 0xF3B360 VA: 0xF3B360
	|-Array.InternalEnumerator<GifFrames.Frame>.MoveNext
	|
	|-RVA: 0xF3B398 Offset: 0xF3B398 VA: 0xF3B398
	|-Array.InternalEnumerator<GifFrames.TextureColors>.MoveNext
	|
	|-RVA: 0xF3B3D0 Offset: 0xF3B3D0 VA: 0xF3B3D0
	|-Array.InternalEnumerator<GifImageDesc>.MoveNext
	|
	|-RVA: 0xF3B408 Offset: 0xF3B408 VA: 0xF3B408
	|-Array.InternalEnumerator<GraphPreset.BarChartColour>.MoveNext
	|
	|-RVA: 0xF3B440 Offset: 0xF3B440 VA: 0xF3B440
	|-Array.InternalEnumerator<GraphPreset.LineGraphColour>.MoveNext
	|
	|-RVA: 0xF3B478 Offset: 0xF3B478 VA: 0xF3B478
	|-Array.InternalEnumerator<GraphPreset.PieChartColour>.MoveNext
	|
	|-RVA: 0xF3B4B0 Offset: 0xF3B4B0 VA: 0xF3B4B0
	|-Array.InternalEnumerator<GraphPreset.RadarChartColour>.MoveNext
	|
	|-RVA: 0xF3B4E8 Offset: 0xF3B4E8 VA: 0xF3B4E8
	|-Array.InternalEnumerator<GraphVisualData.LineGraphData>.MoveNext
	|
	|-RVA: 0xF3B520 Offset: 0xF3B520 VA: 0xF3B520
	|-Array.InternalEnumerator<LeagueWeekNumInfo>.MoveNext
	|
	|-RVA: 0xF3B558 Offset: 0xF3B558 VA: 0xF3B558
	|-Array.InternalEnumerator<XPathNode>.MoveNext
	|
	|-RVA: 0xF3B590 Offset: 0xF3B590 VA: 0xF3B590
	|-Array.InternalEnumerator<XPathNodeRef>.MoveNext
	|
	|-RVA: 0xF3B5C8 Offset: 0xF3B5C8 VA: 0xF3B5C8
	|-Array.InternalEnumerator<ArgumentObject>.MoveNext
	|
	|-RVA: 0xF3B600 Offset: 0xF3B600 VA: 0xF3B600
	|-Array.InternalEnumerator<BSYMMGR.TypeArrayKey>.MoveNext
	|
	|-RVA: 0xF3B638 Offset: 0xF3B638 VA: 0xF3B638
	|-Array.InternalEnumerator<ConstVal>.MoveNext
	|
	|-RVA: 0xF3B670 Offset: 0xF3B670 VA: 0xF3B670
	|-Array.InternalEnumerator<KeyPair<object, object>>.MoveNext
	|
	|-RVA: 0xF3B6A8 Offset: 0xF3B6A8 VA: 0xF3B6A8
	|-Array.InternalEnumerator<CodePointIndexer.TableRange>.MoveNext
	|
	|-RVA: 0xF3B6E0 Offset: 0xF3B6E0 VA: 0xF3B6E0
	|-Array.InternalEnumerator<JsonPosition>.MoveNext
	|
	|-RVA: 0xF3B718 Offset: 0xF3B718 VA: 0xF3B718
	|-Array.InternalEnumerator<StructMultiKey<object, object>>.MoveNext
	|
	|-RVA: 0xF3B750 Offset: 0xF3B750 VA: 0xF3B750
	|-Array.InternalEnumerator<Aabb>.MoveNext
	|
	|-RVA: 0xF3B788 Offset: 0xF3B788 VA: 0xF3B788
	|-Array.InternalEnumerator<AffineTransform>.MoveNext
	|
	|-RVA: 0xF3B7C0 Offset: 0xF3B7C0 VA: 0xF3B7C0
	|-Array.InternalEnumerator<BIHNode>.MoveNext
	|
	|-RVA: 0xF3B7F8 Offset: 0xF3B7F8 VA: 0xF3B7F8
	|-Array.InternalEnumerator<CellSpan>.MoveNext
	|
	|-RVA: 0xF3B830 Offset: 0xF3B830 VA: 0xF3B830
	|-Array.InternalEnumerator<ColliderRigidbody>.MoveNext
	|
	|-RVA: 0xF3B868 Offset: 0xF3B868 VA: 0xF3B868
	|-Array.InternalEnumerator<ColliderShape>.MoveNext
	|
	|-RVA: 0xF3B8A0 Offset: 0xF3B8A0 VA: 0xF3B8A0
	|-Array.InternalEnumerator<CollisionMaterial>.MoveNext
	|
	|-RVA: 0xF3B8D8 Offset: 0xF3B8D8 VA: 0xF3B8D8
	|-Array.InternalEnumerator<DFNode>.MoveNext
	|
	|-RVA: 0xF3B910 Offset: 0xF3B910 VA: 0xF3B910
	|-Array.InternalEnumerator<DistanceFieldHeader>.MoveNext
	|
	|-RVA: 0xF3B948 Offset: 0xF3B948 VA: 0xF3B948
	|-Array.InternalEnumerator<Edge>.MoveNext
	|
	|-RVA: 0xF3B980 Offset: 0xF3B980 VA: 0xF3B980
	|-Array.InternalEnumerator<EdgeMeshHeader>.MoveNext
	|
	|-RVA: 0xF3B9B8 Offset: 0xF3B9B8 VA: 0xF3B9B8
	|-Array.InternalEnumerator<HalfEdgeMesh.Face>.MoveNext
	|
	|-RVA: 0xF3B9F0 Offset: 0xF3B9F0 VA: 0xF3B9F0
	|-Array.InternalEnumerator<HalfEdgeMesh.HalfEdge>.MoveNext
	|
	|-RVA: 0xF3BA28 Offset: 0xF3BA28 VA: 0xF3BA28
	|-Array.InternalEnumerator<HalfEdgeMesh.Vertex>.MoveNext
	|
	|-RVA: 0xF3BA60 Offset: 0xF3BA60 VA: 0xF3BA60
	|-Array.InternalEnumerator<HeightFieldHeader>.MoveNext
	|
	|-RVA: 0xF3BA98 Offset: 0xF3BA98 VA: 0xF3BA98
	|-Array.InternalEnumerator<StructuralConstraint>.MoveNext
	|
	|-RVA: 0xF3BAD0 Offset: 0xF3BAD0 VA: 0xF3BAD0
	|-Array.InternalEnumerator<Triangle>.MoveNext
	|
	|-RVA: 0xF3BB08 Offset: 0xF3BB08 VA: 0xF3BB08
	|-Array.InternalEnumerator<TriangleMeshHeader>.MoveNext
	|
	|-RVA: 0xF3BB40 Offset: 0xF3BB40 VA: 0xF3BB40
	|-Array.InternalEnumerator<VInt4>.MoveNext
	|
	|-RVA: 0xF3BB78 Offset: 0xF3BB78 VA: 0xF3BB78
	|-Array.InternalEnumerator<Oni.Contact>.MoveNext
	|
	|-RVA: 0xF3BBB0 Offset: 0xF3BBB0 VA: 0xF3BBB0
	|-Array.InternalEnumerator<Oni.ProfileInfo>.MoveNext
	|
	|-RVA: 0xF3EBF4 Offset: 0xF3EBF4 VA: 0xF3EBF4
	|-Array.InternalEnumerator<PlayerConcernDebug.ClubConcernCount>.MoveNext
	|
	|-RVA: 0xF3EC2C Offset: 0xF3EC2C VA: 0xF3EC2C
	|-Array.InternalEnumerator<AnimationWarping.Warp>.MoveNext
	|
	|-RVA: 0xF3EC64 Offset: 0xF3EC64 VA: 0xF3EC64
	|-Array.InternalEnumerator<GrounderQuadruped.Foot>.MoveNext
	|
	|-RVA: 0xF3EC9C Offset: 0xF3EC9C VA: 0xF3EC9C
	|-Array.InternalEnumerator<IKSolverLimb.AxisDirection>.MoveNext
	|
	|-RVA: 0xF3ECD4 Offset: 0xF3ECD4 VA: 0xF3ECD4
	|-Array.InternalEnumerator<RuntimeErrorHandler.Log>.MoveNext
	|
	|-RVA: 0xF3ED0C Offset: 0xF3ED0C VA: 0xF3ED0C
	|-Array.InternalEnumerator<SQLiteConnection.IndexInfo>.MoveNext
	|
	|-RVA: 0xF3ED44 Offset: 0xF3ED44 VA: 0xF3ED44
	|-Array.InternalEnumerator<SQLiteConnection.IndexedColumn>.MoveNext
	|
	|-RVA: 0xF3ED7C Offset: 0xF3ED7C VA: 0xF3ED7C
	|-Array.InternalEnumerator<ArraySegment<byte>>.MoveNext
	|
	|-RVA: 0xF3EDB4 Offset: 0xF3EDB4 VA: 0xF3EDB4
	|-Array.InternalEnumerator<bool>.MoveNext
	|
	|-RVA: 0xF3EDEC Offset: 0xF3EDEC VA: 0xF3EDEC
	|-Array.InternalEnumerator<byte>.MoveNext
	|
	|-RVA: 0xF3EE24 Offset: 0xF3EE24 VA: 0xF3EE24
	|-Array.InternalEnumerator<ByteEnum>.MoveNext
	|
	|-RVA: 0xF3EE5C Offset: 0xF3EE5C VA: 0xF3EE5C
	|-Array.InternalEnumerator<char>.MoveNext
	|
	|-RVA: 0xF3EE94 Offset: 0xF3EE94 VA: 0xF3EE94
	|-Array.InternalEnumerator<DictionaryEntry>.MoveNext
	|
	|-RVA: 0xF3EECC Offset: 0xF3EECC VA: 0xF3EECC
	|-Array.InternalEnumerator<Dictionary.Entry<ChartSparseDataSource.KeyElement, double>>.MoveNext
	|
	|-RVA: 0xF3EF04 Offset: 0xF3EF04 VA: 0xF3EF04
	|-Array.InternalEnumerator<Dictionary.Entry<ChartItemIndex, object>>.MoveNext
	|
	|-RVA: 0xF3EF3C Offset: 0xF3EF3C VA: 0xF3EF3C
	|-Array.InternalEnumerator<Dictionary.Entry<DoubleVector3, KeyValuePair<object, object>>>.MoveNext
	|
	|-RVA: 0xF3EF74 Offset: 0xF3EF74 VA: 0xF3EF74
	|-Array.InternalEnumerator<Dictionary.Entry<CompStatsInfo, object>>.MoveNext
	|
	|-RVA: 0xF3EFAC Offset: 0xF3EFAC VA: 0xF3EFAC
	|-Array.InternalEnumerator<Dictionary.Entry<XPathNodeRef, XPathNodeRef>>.MoveNext
	|
	|-RVA: 0xF3EFE4 Offset: 0xF3EFE4 VA: 0xF3EFE4
	|-Array.InternalEnumerator<Dictionary.Entry<BSYMMGR.TypeArrayKey, object>>.MoveNext
	|
	|-RVA: 0xF3F01C Offset: 0xF3F01C VA: 0xF3F01C
	|-Array.InternalEnumerator<Dictionary.Entry<KeyPair<object, object>, object>>.MoveNext
	|
	|-RVA: 0xF3F054 Offset: 0xF3F054 VA: 0xF3F054
	|-Array.InternalEnumerator<Dictionary.Entry<byte, CupWeekNumInfo>>.MoveNext
	|
	|-RVA: 0xF3F08C Offset: 0xF3F08C VA: 0xF3F08C
	|-Array.InternalEnumerator<Dictionary.Entry<byte, bool>>.MoveNext
	|
	|-RVA: 0xF3F0D8 Offset: 0xF3F0D8 VA: 0xF3F0D8
	|-Array.InternalEnumerator<Dictionary.Entry<byte, byte>>.MoveNext
	|
	|-RVA: 0xF3F124 Offset: 0xF3F124 VA: 0xF3F124
	|-Array.InternalEnumerator<Dictionary.Entry<byte, int>>.MoveNext
	|
	|-RVA: 0xF3F15C Offset: 0xF3F15C VA: 0xF3F15C
	|-Array.InternalEnumerator<Dictionary.Entry<byte, object>>.MoveNext
	|
	|-RVA: 0xF3F194 Offset: 0xF3F194 VA: 0xF3F194
	|-Array.InternalEnumerator<Dictionary.Entry<byte, float>>.MoveNext
	|
	|-RVA: 0xF3F1CC Offset: 0xF3F1CC VA: 0xF3F1CC
	|-Array.InternalEnumerator<Dictionary.Entry<KeyValuePair<object, object>, object>>.MoveNext
	|
	|-RVA: 0xF3F204 Offset: 0xF3F204 VA: 0xF3F204
	|-Array.InternalEnumerator<Dictionary.Entry<DateTime, int>>.MoveNext
	|
	|-RVA: 0xF3F23C Offset: 0xF3F23C VA: 0xF3F23C
	|-Array.InternalEnumerator<Dictionary.Entry<double, object>>.MoveNext
	|
	|-RVA: 0xF3F274 Offset: 0xF3F274 VA: 0xF3F274
	|-Array.InternalEnumerator<Dictionary.Entry<Guid, object>>.MoveNext
	|
	|-RVA: 0xF3F2AC Offset: 0xF3F2AC VA: 0xF3F2AC
	|-Array.InternalEnumerator<Dictionary.Entry<short, byte>>.MoveNext
	|
	|-RVA: 0xF3F2F8 Offset: 0xF3F2F8 VA: 0xF3F2F8
	|-Array.InternalEnumerator<Dictionary.Entry<short, DateTime>>.MoveNext
	|
	|-RVA: 0xF3F330 Offset: 0xF3F330 VA: 0xF3F330
	|-Array.InternalEnumerator<Dictionary.Entry<short, double>>.MoveNext
	|
	|-RVA: 0xF3F368 Offset: 0xF3F368 VA: 0xF3F368
	|-Array.InternalEnumerator<Dictionary.Entry<short, short>>.MoveNext
	|
	|-RVA: 0xF3F3B4 Offset: 0xF3F3B4 VA: 0xF3F3B4
	|-Array.InternalEnumerator<Dictionary.Entry<short, object>>.MoveNext
	|
	|-RVA: 0xF3F3EC Offset: 0xF3F3EC VA: 0xF3F3EC
	|-Array.InternalEnumerator<Dictionary.Entry<short, float>>.MoveNext
	|
	|-RVA: 0xF3F424 Offset: 0xF3F424 VA: 0xF3F424
	|-Array.InternalEnumerator<Dictionary.Entry<int, bool>>.MoveNext
	|
	|-RVA: 0xF3F45C Offset: 0xF3F45C VA: 0xF3F45C
	|-Array.InternalEnumerator<Dictionary.Entry<int, byte>>.MoveNext
	|
	|-RVA: 0xF3F494 Offset: 0xF3F494 VA: 0xF3F494
	|-Array.InternalEnumerator<Dictionary.Entry<int, char>>.MoveNext
	|
	|-RVA: 0xF3F4CC Offset: 0xF3F4CC VA: 0xF3F4CC
	|-Array.InternalEnumerator<Dictionary.Entry<int, KeyValuePair<object, float>>>.MoveNext
	|
	|-RVA: 0xF3F504 Offset: 0xF3F504 VA: 0xF3F504
	|-Array.InternalEnumerator<Dictionary.Entry<int, DateTime>>.MoveNext
	|
	|-RVA: 0xF3F53C Offset: 0xF3F53C VA: 0xF3F53C
	|-Array.InternalEnumerator<Dictionary.Entry<int, double>>.MoveNext
	|
	|-RVA: 0xF3F574 Offset: 0xF3F574 VA: 0xF3F574
	|-Array.InternalEnumerator<Dictionary.Entry<int, short>>.MoveNext
	|
	|-RVA: 0xF3F5AC Offset: 0xF3F5AC VA: 0xF3F5AC
	|-Array.InternalEnumerator<Dictionary.Entry<int, int>>.MoveNext
	|
	|-RVA: 0xF3F5E4 Offset: 0xF3F5E4 VA: 0xF3F5E4
	|-Array.InternalEnumerator<Dictionary.Entry<int, Int32Enum>>.MoveNext
	|
	|-RVA: 0xF3F61C Offset: 0xF3F61C VA: 0xF3F61C
	|-Array.InternalEnumerator<Dictionary.Entry<int, long>>.MoveNext
	|
	|-RVA: 0xF3F654 Offset: 0xF3F654 VA: 0xF3F654
	|-Array.InternalEnumerator<Dictionary.Entry<int, IntPtr>>.MoveNext
	|
	|-RVA: 0xF3F68C Offset: 0xF3F68C VA: 0xF3F68C
	|-Array.InternalEnumerator<Dictionary.Entry<int, object>>.MoveNext
	|
	|-RVA: 0xF3F6C4 Offset: 0xF3F6C4 VA: 0xF3F6C4
	|-Array.InternalEnumerator<Dictionary.Entry<int, float>>.MoveNext
	|
	|-RVA: 0xF3F6FC Offset: 0xF3F6FC VA: 0xF3F6FC
	|-Array.InternalEnumerator<Dictionary.Entry<int, Vector3>>.MoveNext
	|
	|-RVA: 0xF3F734 Offset: 0xF3F734 VA: 0xF3F734
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, bool>>.MoveNext
	|
	|-RVA: 0xF3F76C Offset: 0xF3F76C VA: 0xF3F76C
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, double>>.MoveNext
	|
	|-RVA: 0xF3F7A4 Offset: 0xF3F7A4 VA: 0xF3F7A4
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, int>>.MoveNext
	|
	|-RVA: 0xF3F7DC Offset: 0xF3F7DC VA: 0xF3F7DC
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, Int32Enum>>.MoveNext
	|
	|-RVA: 0xF3F814 Offset: 0xF3F814 VA: 0xF3F814
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, object>>.MoveNext
	|
	|-RVA: 0xF3F84C Offset: 0xF3F84C VA: 0xF3F84C
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, float>>.MoveNext
	|
	|-RVA: 0xF3F884 Offset: 0xF3F884 VA: 0xF3F884
	|-Array.InternalEnumerator<Dictionary.Entry<long, object>>.MoveNext
	|
	|-RVA: 0xF3F8BC Offset: 0xF3F8BC VA: 0xF3F8BC
	|-Array.InternalEnumerator<Dictionary.Entry<IntPtr, object>>.MoveNext
	|
	|-RVA: 0xF3F8F4 Offset: 0xF3F8F4 VA: 0xF3F8F4
	|-Array.InternalEnumerator<Dictionary.Entry<object, ES2Header>>.MoveNext
	|
	|-RVA: 0xF3F92C Offset: 0xF3F92C VA: 0xF3F92C
	|-Array.InternalEnumerator<Dictionary.Entry<object, ES2Tag>>.MoveNext
	|
	|-RVA: 0xF3F964 Offset: 0xF3F964 VA: 0xF3F964
	|-Array.InternalEnumerator<Dictionary.Entry<object, XPathNodeRef>>.MoveNext
	|
	|-RVA: 0xF3F99C Offset: 0xF3F99C VA: 0xF3F99C
	|-Array.InternalEnumerator<Dictionary.Entry<object, SQLiteConnection.IndexInfo>>.MoveNext
	|
	|-RVA: 0xF3F9D4 Offset: 0xF3F9D4 VA: 0xF3F9D4
	|-Array.InternalEnumerator<Dictionary.Entry<object, bool>>.MoveNext
	|
	|-RVA: 0xF3FA0C Offset: 0xF3FA0C VA: 0xF3FA0C
	|-Array.InternalEnumerator<Dictionary.Entry<object, byte>>.MoveNext
	|
	|-RVA: 0xF3FA44 Offset: 0xF3FA44 VA: 0xF3FA44
	|-Array.InternalEnumerator<Dictionary.Entry<object, Decimal>>.MoveNext
	|
	|-RVA: 0xF3FA7C Offset: 0xF3FA7C VA: 0xF3FA7C
	|-Array.InternalEnumerator<Dictionary.Entry<object, double>>.MoveNext
	|
	|-RVA: 0xF3FAB4 Offset: 0xF3FAB4 VA: 0xF3FAB4
	|-Array.InternalEnumerator<Dictionary.Entry<object, short>>.MoveNext
	|
	|-RVA: 0xF3FAEC Offset: 0xF3FAEC VA: 0xF3FAEC
	|-Array.InternalEnumerator<Dictionary.Entry<object, int>>.MoveNext
	|
	|-RVA: 0xF3FB24 Offset: 0xF3FB24 VA: 0xF3FB24
	|-Array.InternalEnumerator<Dictionary.Entry<object, Int32Enum>>.MoveNext
	|
	|-RVA: 0xF3FB5C Offset: 0xF3FB5C VA: 0xF3FB5C
	|-Array.InternalEnumerator<Dictionary.Entry<object, object>>.MoveNext
	|
	|-RVA: 0xF3FB94 Offset: 0xF3FB94 VA: 0xF3FB94
	|-Array.InternalEnumerator<Dictionary.Entry<object, ResourceLocator>>.MoveNext
	|
	|-RVA: 0xF3FBCC Offset: 0xF3FBCC VA: 0xF3FBCC
	|-Array.InternalEnumerator<Dictionary.Entry<object, float>>.MoveNext
	|
	|-RVA: 0xF3FC04 Offset: 0xF3FC04 VA: 0xF3FC04
	|-Array.InternalEnumerator<Dictionary.Entry<object, uint>>.MoveNext
	|
	|-RVA: 0xF3FC3C Offset: 0xF3FC3C VA: 0xF3FC3C
	|-Array.InternalEnumerator<Dictionary.Entry<object, UInt32Enum>>.MoveNext
	|
	|-RVA: 0xF3FC74 Offset: 0xF3FC74 VA: 0xF3FC74
	|-Array.InternalEnumerator<Dictionary.Entry<object, Playable>>.MoveNext
	|
	|-RVA: 0xF3FCAC Offset: 0xF3FCAC VA: 0xF3FCAC
	|-Array.InternalEnumerator<Dictionary.Entry<HandleRef, object>>.MoveNext
	|
	|-RVA: 0xF3FCE4 Offset: 0xF3FCE4 VA: 0xF3FCE4
	|-Array.InternalEnumerator<Dictionary.Entry<float, int>>.MoveNext
	|
	|-RVA: 0xF3FD1C Offset: 0xF3FD1C VA: 0xF3FD1C
	|-Array.InternalEnumerator<Dictionary.Entry<uint, int>>.MoveNext
	|
	|-RVA: 0xF3FD54 Offset: 0xF3FD54 VA: 0xF3FD54
	|-Array.InternalEnumerator<Dictionary.Entry<uint, object>>.MoveNext
	|
	|-RVA: 0xF3FD8C Offset: 0xF3FD8C VA: 0xF3FD8C
	|-Array.InternalEnumerator<Dictionary.Entry<ValueTuple<object, int>, object>>.MoveNext
	|
	|-RVA: 0xF3FDC4 Offset: 0xF3FDC4 VA: 0xF3FDC4
	|-Array.InternalEnumerator<Dictionary.Entry<TerrainUtility.TerrainMap.TileCoord, object>>.MoveNext
	|
	|-RVA: 0xF3FDFC Offset: 0xF3FDFC VA: 0xF3FDFC
	|-Array.InternalEnumerator<Dictionary.Entry<Vector2Int, HalfEdgeMesh.HalfEdge>>.MoveNext
	|
	|-RVA: 0xF3FE34 Offset: 0xF3FE34 VA: 0xF3FE34
	|-Array.InternalEnumerator<Dictionary.Entry<Vector3, HalfEdgeMesh.Vertex>>.MoveNext
	|
	|-RVA: 0xF3FE6C Offset: 0xF3FE6C VA: 0xF3FE6C
	|-Array.InternalEnumerator<Dictionary.Entry<Vector3, Vector3>>.MoveNext
	|
	|-RVA: 0xF3FEA4 Offset: 0xF3FEA4 VA: 0xF3FEA4
	|-Array.InternalEnumerator<HashSet.Slot<int>>.MoveNext
	|
	|-RVA: 0xF3FEF0 Offset: 0xF3FEF0 VA: 0xF3FEF0
	|-Array.InternalEnumerator<HashSet.Slot<Int32Enum>>.MoveNext
	|
	|-RVA: 0xF3FF3C Offset: 0xF3FF3C VA: 0xF3FF3C
	|-Array.InternalEnumerator<HashSet.Slot<object>>.MoveNext
	|
	|-RVA: 0xF3FF74 Offset: 0xF3FF74 VA: 0xF3FF74
	|-Array.InternalEnumerator<KeyValuePair<ChartSparseDataSource.KeyElement, double>>.MoveNext
	|
	|-RVA: 0xF3FFAC Offset: 0xF3FFAC VA: 0xF3FFAC
	|-Array.InternalEnumerator<KeyValuePair<ChartItemIndex, object>>.MoveNext
	|
	|-RVA: 0xF3FFE4 Offset: 0xF3FFE4 VA: 0xF3FFE4
	|-Array.InternalEnumerator<KeyValuePair<DoubleVector3, KeyValuePair<object, object>>>.MoveNext
	|
	|-RVA: 0xF4001C Offset: 0xF4001C VA: 0xF4001C
	|-Array.InternalEnumerator<KeyValuePair<CompStatsInfo, object>>.MoveNext
	|
	|-RVA: 0xF40054 Offset: 0xF40054 VA: 0xF40054
	|-Array.InternalEnumerator<KeyValuePair<XPathNodeRef, XPathNodeRef>>.MoveNext
	|
	|-RVA: 0xF4008C Offset: 0xF4008C VA: 0xF4008C
	|-Array.InternalEnumerator<KeyValuePair<BSYMMGR.TypeArrayKey, object>>.MoveNext
	|
	|-RVA: 0xF400C4 Offset: 0xF400C4 VA: 0xF400C4
	|-Array.InternalEnumerator<KeyValuePair<KeyPair<object, object>, object>>.MoveNext
	|
	|-RVA: 0xF400FC Offset: 0xF400FC VA: 0xF400FC
	|-Array.InternalEnumerator<KeyValuePair<StructMultiKey<object, object>, object>>.MoveNext
	|
	|-RVA: 0xF40134 Offset: 0xF40134 VA: 0xF40134
	|-Array.InternalEnumerator<KeyValuePair<bool, object>>.MoveNext
	|
	|-RVA: 0xF4016C Offset: 0xF4016C VA: 0xF4016C
	|-Array.InternalEnumerator<KeyValuePair<byte, CupWeekNumInfo>>.MoveNext
	|
	|-RVA: 0xF401A4 Offset: 0xF401A4 VA: 0xF401A4
	|-Array.InternalEnumerator<KeyValuePair<byte, bool>>.MoveNext
	|
	|-RVA: 0xF401F0 Offset: 0xF401F0 VA: 0xF401F0
	|-Array.InternalEnumerator<KeyValuePair<byte, byte>>.MoveNext
	|
	|-RVA: 0xF4023C Offset: 0xF4023C VA: 0xF4023C
	|-Array.InternalEnumerator<KeyValuePair<byte, int>>.MoveNext
	|
	|-RVA: 0xF40274 Offset: 0xF40274 VA: 0xF40274
	|-Array.InternalEnumerator<KeyValuePair<byte, object>>.MoveNext
	|
	|-RVA: 0xF402AC Offset: 0xF402AC VA: 0xF402AC
	|-Array.InternalEnumerator<KeyValuePair<byte, float>>.MoveNext
	|
	|-RVA: 0xF402E4 Offset: 0xF402E4 VA: 0xF402E4
	|-Array.InternalEnumerator<KeyValuePair<KeyValuePair<object, object>, object>>.MoveNext
	|
	|-RVA: 0xF4031C Offset: 0xF4031C VA: 0xF4031C
	|-Array.InternalEnumerator<KeyValuePair<DateTime, int>>.MoveNext
	|
	|-RVA: 0xF40354 Offset: 0xF40354 VA: 0xF40354
	|-Array.InternalEnumerator<KeyValuePair<DateTime, object>>.MoveNext
	|
	|-RVA: 0xF4038C Offset: 0xF4038C VA: 0xF4038C
	|-Array.InternalEnumerator<KeyValuePair<double, object>>.MoveNext
	|
	|-RVA: 0xF3D3D8 Offset: 0xF3D3D8 VA: 0xF3D3D8
	|-Array.InternalEnumerator<KeyValuePair<Guid, object>>.MoveNext
	|
	|-RVA: 0xF3D410 Offset: 0xF3D410 VA: 0xF3D410
	|-Array.InternalEnumerator<KeyValuePair<short, byte>>.MoveNext
	|
	|-RVA: 0xF3D45C Offset: 0xF3D45C VA: 0xF3D45C
	|-Array.InternalEnumerator<KeyValuePair<short, DateTime>>.MoveNext
	|
	|-RVA: 0xF3D494 Offset: 0xF3D494 VA: 0xF3D494
	|-Array.InternalEnumerator<KeyValuePair<short, double>>.MoveNext
	|
	|-RVA: 0xF3D4CC Offset: 0xF3D4CC VA: 0xF3D4CC
	|-Array.InternalEnumerator<KeyValuePair<short, short>>.MoveNext
	|
	|-RVA: 0xF3D518 Offset: 0xF3D518 VA: 0xF3D518
	|-Array.InternalEnumerator<KeyValuePair<short, object>>.MoveNext
	|
	|-RVA: 0xF3D550 Offset: 0xF3D550 VA: 0xF3D550
	|-Array.InternalEnumerator<KeyValuePair<short, float>>.MoveNext
	|
	|-RVA: 0xF3D588 Offset: 0xF3D588 VA: 0xF3D588
	|-Array.InternalEnumerator<KeyValuePair<int, bool>>.MoveNext
	|
	|-RVA: 0xF3D5C0 Offset: 0xF3D5C0 VA: 0xF3D5C0
	|-Array.InternalEnumerator<KeyValuePair<int, byte>>.MoveNext
	|
	|-RVA: 0xF3D5F8 Offset: 0xF3D5F8 VA: 0xF3D5F8
	|-Array.InternalEnumerator<KeyValuePair<int, char>>.MoveNext
	|
	|-RVA: 0xF3D630 Offset: 0xF3D630 VA: 0xF3D630
	|-Array.InternalEnumerator<KeyValuePair<int, KeyValuePair<object, float>>>.MoveNext
	|
	|-RVA: 0xF3D668 Offset: 0xF3D668 VA: 0xF3D668
	|-Array.InternalEnumerator<KeyValuePair<int, DateTime>>.MoveNext
	|
	|-RVA: 0xF3D6A0 Offset: 0xF3D6A0 VA: 0xF3D6A0
	|-Array.InternalEnumerator<KeyValuePair<int, double>>.MoveNext
	|
	|-RVA: 0xF3D6D8 Offset: 0xF3D6D8 VA: 0xF3D6D8
	|-Array.InternalEnumerator<KeyValuePair<int, short>>.MoveNext
	|
	|-RVA: 0xF3D710 Offset: 0xF3D710 VA: 0xF3D710
	|-Array.InternalEnumerator<KeyValuePair<int, int>>.MoveNext
	|
	|-RVA: 0xF3D748 Offset: 0xF3D748 VA: 0xF3D748
	|-Array.InternalEnumerator<KeyValuePair<int, Int32Enum>>.MoveNext
	|
	|-RVA: 0xF3D780 Offset: 0xF3D780 VA: 0xF3D780
	|-Array.InternalEnumerator<KeyValuePair<int, long>>.MoveNext
	|
	|-RVA: 0xF3D7B8 Offset: 0xF3D7B8 VA: 0xF3D7B8
	|-Array.InternalEnumerator<KeyValuePair<int, IntPtr>>.MoveNext
	|
	|-RVA: 0xF3D7F0 Offset: 0xF3D7F0 VA: 0xF3D7F0
	|-Array.InternalEnumerator<KeyValuePair<int, object>>.MoveNext
	|
	|-RVA: 0xF3D828 Offset: 0xF3D828 VA: 0xF3D828
	|-Array.InternalEnumerator<KeyValuePair<int, float>>.MoveNext
	|
	|-RVA: 0xF3D860 Offset: 0xF3D860 VA: 0xF3D860
	|-Array.InternalEnumerator<KeyValuePair<int, Vector3>>.MoveNext
	|
	|-RVA: 0xF3D898 Offset: 0xF3D898 VA: 0xF3D898
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, bool>>.MoveNext
	|
	|-RVA: 0xF3D8D0 Offset: 0xF3D8D0 VA: 0xF3D8D0
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, double>>.MoveNext
	|
	|-RVA: 0xF3D908 Offset: 0xF3D908 VA: 0xF3D908
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, int>>.MoveNext
	|
	|-RVA: 0xF3D940 Offset: 0xF3D940 VA: 0xF3D940
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, Int32Enum>>.MoveNext
	|
	|-RVA: 0xF3D978 Offset: 0xF3D978 VA: 0xF3D978
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, object>>.MoveNext
	|
	|-RVA: 0xF3D9B0 Offset: 0xF3D9B0 VA: 0xF3D9B0
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, float>>.MoveNext
	|
	|-RVA: 0xF3D9E8 Offset: 0xF3D9E8 VA: 0xF3D9E8
	|-Array.InternalEnumerator<KeyValuePair<long, object>>.MoveNext
	|
	|-RVA: 0xF3DA20 Offset: 0xF3DA20 VA: 0xF3DA20
	|-Array.InternalEnumerator<KeyValuePair<IntPtr, object>>.MoveNext
	|
	|-RVA: 0xF3DA58 Offset: 0xF3DA58 VA: 0xF3DA58
	|-Array.InternalEnumerator<KeyValuePair<object, ES2Header>>.MoveNext
	|
	|-RVA: 0xF3DA90 Offset: 0xF3DA90 VA: 0xF3DA90
	|-Array.InternalEnumerator<KeyValuePair<object, ES2Tag>>.MoveNext
	|
	|-RVA: 0xF3DAC8 Offset: 0xF3DAC8 VA: 0xF3DAC8
	|-Array.InternalEnumerator<KeyValuePair<object, XPathNodeRef>>.MoveNext
	|
	|-RVA: 0xF3DB00 Offset: 0xF3DB00 VA: 0xF3DB00
	|-Array.InternalEnumerator<KeyValuePair<object, SQLiteConnection.IndexInfo>>.MoveNext
	|
	|-RVA: 0xF3DB38 Offset: 0xF3DB38 VA: 0xF3DB38
	|-Array.InternalEnumerator<KeyValuePair<object, bool>>.MoveNext
	|
	|-RVA: 0xF3DB70 Offset: 0xF3DB70 VA: 0xF3DB70
	|-Array.InternalEnumerator<KeyValuePair<object, byte>>.MoveNext
	|
	|-RVA: 0xF3DBA8 Offset: 0xF3DBA8 VA: 0xF3DBA8
	|-Array.InternalEnumerator<KeyValuePair<object, Decimal>>.MoveNext
	|
	|-RVA: 0xF3DBE0 Offset: 0xF3DBE0 VA: 0xF3DBE0
	|-Array.InternalEnumerator<KeyValuePair<object, double>>.MoveNext
	|
	|-RVA: 0xF3DC18 Offset: 0xF3DC18 VA: 0xF3DC18
	|-Array.InternalEnumerator<KeyValuePair<object, short>>.MoveNext
	|
	|-RVA: 0xF3DC50 Offset: 0xF3DC50 VA: 0xF3DC50
	|-Array.InternalEnumerator<KeyValuePair<object, int>>.MoveNext
	|
	|-RVA: 0xF3DC88 Offset: 0xF3DC88 VA: 0xF3DC88
	|-Array.InternalEnumerator<KeyValuePair<object, Int32Enum>>.MoveNext
	|
	|-RVA: 0xF3DCC0 Offset: 0xF3DCC0 VA: 0xF3DCC0
	|-Array.InternalEnumerator<KeyValuePair<object, object>>.MoveNext
	|
	|-RVA: 0xF3DCF8 Offset: 0xF3DCF8 VA: 0xF3DCF8
	|-Array.InternalEnumerator<KeyValuePair<object, ResourceLocator>>.MoveNext
	|
	|-RVA: 0xF3DD30 Offset: 0xF3DD30 VA: 0xF3DD30
	|-Array.InternalEnumerator<KeyValuePair<object, float>>.MoveNext
	|
	|-RVA: 0xF3DD68 Offset: 0xF3DD68 VA: 0xF3DD68
	|-Array.InternalEnumerator<KeyValuePair<object, uint>>.MoveNext
	|
	|-RVA: 0xF3DDA0 Offset: 0xF3DDA0 VA: 0xF3DDA0
	|-Array.InternalEnumerator<KeyValuePair<object, UInt32Enum>>.MoveNext
	|
	|-RVA: 0xF3DDD8 Offset: 0xF3DDD8 VA: 0xF3DDD8
	|-Array.InternalEnumerator<KeyValuePair<object, Playable>>.MoveNext
	|
	|-RVA: 0xF3DE10 Offset: 0xF3DE10 VA: 0xF3DE10
	|-Array.InternalEnumerator<KeyValuePair<HandleRef, object>>.MoveNext
	|
	|-RVA: 0xF3DE48 Offset: 0xF3DE48 VA: 0xF3DE48
	|-Array.InternalEnumerator<KeyValuePair<float, int>>.MoveNext
	|
	|-RVA: 0xF3DE80 Offset: 0xF3DE80 VA: 0xF3DE80
	|-Array.InternalEnumerator<KeyValuePair<uint, int>>.MoveNext
	|
	|-RVA: 0xF3DEB8 Offset: 0xF3DEB8 VA: 0xF3DEB8
	|-Array.InternalEnumerator<KeyValuePair<uint, object>>.MoveNext
	|
	|-RVA: 0xF3DEF0 Offset: 0xF3DEF0 VA: 0xF3DEF0
	|-Array.InternalEnumerator<KeyValuePair<ValueTuple<object, int>, object>>.MoveNext
	|
	|-RVA: 0xF3DF28 Offset: 0xF3DF28 VA: 0xF3DF28
	|-Array.InternalEnumerator<KeyValuePair<TerrainUtility.TerrainMap.TileCoord, object>>.MoveNext
	|
	|-RVA: 0xF3DF60 Offset: 0xF3DF60 VA: 0xF3DF60
	|-Array.InternalEnumerator<KeyValuePair<Vector2Int, HalfEdgeMesh.HalfEdge>>.MoveNext
	|
	|-RVA: 0xF3DF98 Offset: 0xF3DF98 VA: 0xF3DF98
	|-Array.InternalEnumerator<KeyValuePair<Vector3, HalfEdgeMesh.Vertex>>.MoveNext
	|
	|-RVA: 0xF3DFD0 Offset: 0xF3DFD0 VA: 0xF3DFD0
	|-Array.InternalEnumerator<KeyValuePair<Vector3, Vector3>>.MoveNext
	|
	|-RVA: 0xF3E008 Offset: 0xF3E008 VA: 0xF3E008
	|-Array.InternalEnumerator<Hashtable.bucket>.MoveNext
	|
	|-RVA: 0xF3E040 Offset: 0xF3E040 VA: 0xF3E040
	|-Array.InternalEnumerator<AttributeCollection.AttributeEntry>.MoveNext
	|
	|-RVA: 0xF3E078 Offset: 0xF3E078 VA: 0xF3E078
	|-Array.InternalEnumerator<DataError.ColumnError>.MoveNext
	|
	|-RVA: 0xF3E0B0 Offset: 0xF3E0B0 VA: 0xF3E0B0
	|-Array.InternalEnumerator<ExpressionParser.ReservedWords>.MoveNext
	|
	|-RVA: 0xF3E0E8 Offset: 0xF3E0E8 VA: 0xF3E0E8
	|-Array.InternalEnumerator<IndexField>.MoveNext
	|
	|-RVA: 0xF3E120 Offset: 0xF3E120 VA: 0xF3E120
	|-Array.InternalEnumerator<RBTree.Node<int>>.MoveNext
	|
	|-RVA: 0xF3E158 Offset: 0xF3E158 VA: 0xF3E158
	|-Array.InternalEnumerator<RBTree.Node<object>>.MoveNext
	|
	|-RVA: 0xF3E190 Offset: 0xF3E190 VA: 0xF3E190
	|-Array.InternalEnumerator<SqlBinary>.MoveNext
	|
	|-RVA: 0xF3E1C8 Offset: 0xF3E1C8 VA: 0xF3E1C8
	|-Array.InternalEnumerator<SqlBoolean>.MoveNext
	|
	|-RVA: 0xF3E214 Offset: 0xF3E214 VA: 0xF3E214
	|-Array.InternalEnumerator<SqlByte>.MoveNext
	|
	|-RVA: 0xF3E260 Offset: 0xF3E260 VA: 0xF3E260
	|-Array.InternalEnumerator<SqlDateTime>.MoveNext
	|
	|-RVA: 0xF3E2AC Offset: 0xF3E2AC VA: 0xF3E2AC
	|-Array.InternalEnumerator<SqlDecimal>.MoveNext
	|
	|-RVA: 0xF3E2E4 Offset: 0xF3E2E4 VA: 0xF3E2E4
	|-Array.InternalEnumerator<SqlDouble>.MoveNext
	|
	|-RVA: 0xF3E31C Offset: 0xF3E31C VA: 0xF3E31C
	|-Array.InternalEnumerator<SqlGuid>.MoveNext
	|
	|-RVA: 0xF3E354 Offset: 0xF3E354 VA: 0xF3E354
	|-Array.InternalEnumerator<SqlInt16>.MoveNext
	|
	|-RVA: 0xF3E3A0 Offset: 0xF3E3A0 VA: 0xF3E3A0
	|-Array.InternalEnumerator<SqlInt32>.MoveNext
	|
	|-RVA: 0xF3E3D8 Offset: 0xF3E3D8 VA: 0xF3E3D8
	|-Array.InternalEnumerator<SqlInt64>.MoveNext
	|
	|-RVA: 0xF3E410 Offset: 0xF3E410 VA: 0xF3E410
	|-Array.InternalEnumerator<SqlMoney>.MoveNext
	|
	|-RVA: 0xF3E448 Offset: 0xF3E448 VA: 0xF3E448
	|-Array.InternalEnumerator<SqlSingle>.MoveNext
	|
	|-RVA: 0xF3E480 Offset: 0xF3E480 VA: 0xF3E480
	|-Array.InternalEnumerator<SqlString>.MoveNext
	|
	|-RVA: 0xF3E4B8 Offset: 0xF3E4B8 VA: 0xF3E4B8
	|-Array.InternalEnumerator<DateTime>.MoveNext
	|
	|-RVA: 0xF3E4F0 Offset: 0xF3E4F0 VA: 0xF3E4F0
	|-Array.InternalEnumerator<DateTimeOffset>.MoveNext
	|
	|-RVA: 0xF3E528 Offset: 0xF3E528 VA: 0xF3E528
	|-Array.InternalEnumerator<Decimal>.MoveNext
	|
	|-RVA: 0xF3E560 Offset: 0xF3E560 VA: 0xF3E560
	|-Array.InternalEnumerator<double>.MoveNext
	|
	|-RVA: 0xF3E598 Offset: 0xF3E598 VA: 0xF3E598
	|-Array.InternalEnumerator<BindingRestrictions.TestBuilder.AndNode>.MoveNext
	|
	|-RVA: 0xF3E5D0 Offset: 0xF3E5D0 VA: 0xF3E5D0
	|-Array.InternalEnumerator<CalendricalCalculationsHelper.EphemerisCorrectionAlgorithmMap>.MoveNext
	|
	|-RVA: 0xF3E608 Offset: 0xF3E608 VA: 0xF3E608
	|-Array.InternalEnumerator<InternalCodePageDataItem>.MoveNext
	|
	|-RVA: 0xF3E640 Offset: 0xF3E640 VA: 0xF3E640
	|-Array.InternalEnumerator<InternalEncodingDataItem>.MoveNext
	|
	|-RVA: 0xF3E678 Offset: 0xF3E678 VA: 0xF3E678
	|-Array.InternalEnumerator<TimeSpanParse.TimeSpanToken>.MoveNext
	|
	|-RVA: 0xF3E6B0 Offset: 0xF3E6B0 VA: 0xF3E6B0
	|-Array.InternalEnumerator<UmAlQuraCalendar.DateMapping>.MoveNext
	|
	|-RVA: 0xF3E6E8 Offset: 0xF3E6E8 VA: 0xF3E6E8
	|-Array.InternalEnumerator<Guid>.MoveNext
	|
	|-RVA: 0xF3E720 Offset: 0xF3E720 VA: 0xF3E720
	|-Array.InternalEnumerator<ZipGenericExtraField>.MoveNext
	|
	|-RVA: 0xF3E758 Offset: 0xF3E758 VA: 0xF3E758
	|-Array.InternalEnumerator<short>.MoveNext
	|
	|-RVA: 0xF3E790 Offset: 0xF3E790 VA: 0xF3E790
	|-Array.InternalEnumerator<int>.MoveNext
	|
	|-RVA: 0xF3E7C8 Offset: 0xF3E7C8 VA: 0xF3E7C8
	|-Array.InternalEnumerator<Int32Enum>.MoveNext
	|
	|-RVA: 0xF3E800 Offset: 0xF3E800 VA: 0xF3E800
	|-Array.InternalEnumerator<long>.MoveNext
	|
	|-RVA: 0xF3E838 Offset: 0xF3E838 VA: 0xF3E838
	|-Array.InternalEnumerator<IntPtr>.MoveNext
	|
	|-RVA: 0xF3E870 Offset: 0xF3E870 VA: 0xF3E870
	|-Array.InternalEnumerator<InterpretedFrameInfo>.MoveNext
	|
	|-RVA: 0xF3E8A8 Offset: 0xF3E8A8 VA: 0xF3E8A8
	|-Array.InternalEnumerator<LocalDefinition>.MoveNext
	|
	|-RVA: 0xF3E8E0 Offset: 0xF3E8E0 VA: 0xF3E8E0
	|-Array.InternalEnumerator<RuntimeLabel>.MoveNext
	|
	|-RVA: 0xF3E92C Offset: 0xF3E92C VA: 0xF3E92C
	|-Array.InternalEnumerator<Set.Slot<LeagueWeekNumInfo>>.MoveNext
	|
	|-RVA: 0xF3E964 Offset: 0xF3E964 VA: 0xF3E964
	|-Array.InternalEnumerator<Set.Slot<char>>.MoveNext
	|
	|-RVA: 0xF3E9B0 Offset: 0xF3E9B0 VA: 0xF3E9B0
	|-Array.InternalEnumerator<Set.Slot<int>>.MoveNext
	|
	|-RVA: 0xF3E9FC Offset: 0xF3E9FC VA: 0xF3E9FC
	|-Array.InternalEnumerator<Set.Slot<object>>.MoveNext
	|
	|-RVA: 0xF3EA34 Offset: 0xF3EA34 VA: 0xF3EA34
	|-Array.InternalEnumerator<CookieTokenizer.RecognizedAttribute>.MoveNext
	|
	|-RVA: 0xF3EA6C Offset: 0xF3EA6C VA: 0xF3EA6C
	|-Array.InternalEnumerator<HeaderVariantInfo>.MoveNext
	|
	|-RVA: 0xF3EAA4 Offset: 0xF3EAA4 VA: 0xF3EAA4
	|-Array.InternalEnumerator<Socket.WSABUF>.MoveNext
	|
	|-RVA: 0xF3EADC Offset: 0xF3EADC VA: 0xF3EADC
	|-Array.InternalEnumerator<BigInteger>.MoveNext
	|
	|-RVA: 0xF3EB14 Offset: 0xF3EB14 VA: 0xF3EB14
	|-Array.InternalEnumerator<object>.MoveNext
	|
	|-RVA: 0xF3EB4C Offset: 0xF3EB4C VA: 0xF3EB4C
	|-Array.InternalEnumerator<ParameterizedStrings.FormatParam>.MoveNext
	|
	|-RVA: 0xF3EB84 Offset: 0xF3EB84 VA: 0xF3EB84
	|-Array.InternalEnumerator<CustomAttributeNamedArgument>.MoveNext
	|
	|-RVA: 0xF3EBBC Offset: 0xF3EBBC VA: 0xF3EBBC
	|-Array.InternalEnumerator<CustomAttributeTypedArgument>.MoveNext
	|
	|-RVA: 0xF358E0 Offset: 0xF358E0 VA: 0xF358E0
	|-Array.InternalEnumerator<ParameterModifier>.MoveNext
	|
	|-RVA: 0xF35918 Offset: 0xF35918 VA: 0xF35918
	|-Array.InternalEnumerator<ResourceLocator>.MoveNext
	|
	|-RVA: 0xF35950 Offset: 0xF35950 VA: 0xF35950
	|-Array.InternalEnumerator<Ephemeron>.MoveNext
	|
	|-RVA: 0xF35988 Offset: 0xF35988 VA: 0xF35988
	|-Array.InternalEnumerator<GCHandle>.MoveNext
	|
	|-RVA: 0xF359D4 Offset: 0xF359D4 VA: 0xF359D4
	|-Array.InternalEnumerator<HandleRef>.MoveNext
	|
	|-RVA: 0xF35A0C Offset: 0xF35A0C VA: 0xF35A0C
	|-Array.InternalEnumerator<sbyte>.MoveNext
	|
	|-RVA: 0xF35A44 Offset: 0xF35A44 VA: 0xF35A44
	|-Array.InternalEnumerator<X509ChainStatus>.MoveNext
	|
	|-RVA: 0xF35A7C Offset: 0xF35A7C VA: 0xF35A7C
	|-Array.InternalEnumerator<float>.MoveNext
	|
	|-RVA: 0xF35AB4 Offset: 0xF35AB4 VA: 0xF35AB4
	|-Array.InternalEnumerator<RegexCharClass.LowerCaseMapping>.MoveNext
	|
	|-RVA: 0xF35B00 Offset: 0xF35B00 VA: 0xF35B00
	|-Array.InternalEnumerator<CancellationTokenRegistration>.MoveNext
	|
	|-RVA: 0xF35B38 Offset: 0xF35B38 VA: 0xF35B38
	|-Array.InternalEnumerator<TimeSpan>.MoveNext
	|
	|-RVA: 0xF35B70 Offset: 0xF35B70 VA: 0xF35B70
	|-Array.InternalEnumerator<ushort>.MoveNext
	|
	|-RVA: 0xF35BA8 Offset: 0xF35BA8 VA: 0xF35BA8
	|-Array.InternalEnumerator<UInt16Enum>.MoveNext
	|
	|-RVA: 0xF35BE0 Offset: 0xF35BE0 VA: 0xF35BE0
	|-Array.InternalEnumerator<uint>.MoveNext
	|
	|-RVA: 0xF35C18 Offset: 0xF35C18 VA: 0xF35C18
	|-Array.InternalEnumerator<UInt32Enum>.MoveNext
	|
	|-RVA: 0xF35C50 Offset: 0xF35C50 VA: 0xF35C50
	|-Array.InternalEnumerator<ulong>.MoveNext
	|
	|-RVA: 0xF35C88 Offset: 0xF35C88 VA: 0xF35C88
	|-Array.InternalEnumerator<ValueTuple<int, object>>.MoveNext
	|
	|-RVA: 0xF35CC0 Offset: 0xF35CC0 VA: 0xF35CC0
	|-Array.InternalEnumerator<ValueTuple<object, int>>.MoveNext
	|
	|-RVA: 0xF35CF8 Offset: 0xF35CF8 VA: 0xF35CF8
	|-Array.InternalEnumerator<ValueTuple<object, ValueTuple<object, int>>>.MoveNext
	|
	|-RVA: 0xF35D30 Offset: 0xF35D30 VA: 0xF35D30
	|-Array.InternalEnumerator<ValueTuple<float, object>>.MoveNext
	|
	|-RVA: 0xF35D68 Offset: 0xF35D68 VA: 0xF35D68
	|-Array.InternalEnumerator<XHashtable.XHashtableState.Entry<object>>.MoveNext
	|
	|-RVA: 0xF35DA0 Offset: 0xF35DA0 VA: 0xF35DA0
	|-Array.InternalEnumerator<FacetsChecker.FacetsCompiler.Map>.MoveNext
	|
	|-RVA: 0xF35DD8 Offset: 0xF35DD8 VA: 0xF35DD8
	|-Array.InternalEnumerator<RangePositionInfo>.MoveNext
	|
	|-RVA: 0xF35E10 Offset: 0xF35E10 VA: 0xF35E10
	|-Array.InternalEnumerator<SequenceNode.SequenceConstructPosContext>.MoveNext
	|
	|-RVA: 0xF35E48 Offset: 0xF35E48 VA: 0xF35E48
	|-Array.InternalEnumerator<XmlSchemaObjectTable.XmlSchemaObjectEntry>.MoveNext
	|
	|-RVA: 0xF35E80 Offset: 0xF35E80 VA: 0xF35E80
	|-Array.InternalEnumerator<XmlEventCache.XmlEvent>.MoveNext
	|
	|-RVA: 0xF35EB8 Offset: 0xF35EB8 VA: 0xF35EB8
	|-Array.InternalEnumerator<XmlNamespaceManager.NamespaceDeclaration>.MoveNext
	|
	|-RVA: 0xF35EF0 Offset: 0xF35EF0 VA: 0xF35EF0
	|-Array.InternalEnumerator<XmlNodeReaderNavigator.VirtualAttribute>.MoveNext
	|
	|-RVA: 0xF35F28 Offset: 0xF35F28 VA: 0xF35F28
	|-Array.InternalEnumerator<XmlSqlBinaryReader.AttrInfo>.MoveNext
	|
	|-RVA: 0xF35F60 Offset: 0xF35F60 VA: 0xF35F60
	|-Array.InternalEnumerator<XmlSqlBinaryReader.ElemInfo>.MoveNext
	|
	|-RVA: 0xF35F98 Offset: 0xF35F98 VA: 0xF35F98
	|-Array.InternalEnumerator<XmlSqlBinaryReader.QName>.MoveNext
	|
	|-RVA: 0xF35FD0 Offset: 0xF35FD0 VA: 0xF35FD0
	|-Array.InternalEnumerator<XmlTextReaderImpl.ParsingState>.MoveNext
	|
	|-RVA: 0xF36008 Offset: 0xF36008 VA: 0xF36008
	|-Array.InternalEnumerator<XmlTextWriter.Namespace>.MoveNext
	|
	|-RVA: 0xF36040 Offset: 0xF36040 VA: 0xF36040
	|-Array.InternalEnumerator<XmlTextWriter.TagInfo>.MoveNext
	|
	|-RVA: 0xF36078 Offset: 0xF36078 VA: 0xF36078
	|-Array.InternalEnumerator<XmlWellFormedWriter.AttrName>.MoveNext
	|
	|-RVA: 0xF360B0 Offset: 0xF360B0 VA: 0xF360B0
	|-Array.InternalEnumerator<XmlWellFormedWriter.ElementScope>.MoveNext
	|
	|-RVA: 0xF360E8 Offset: 0xF360E8 VA: 0xF360E8
	|-Array.InternalEnumerator<XmlWellFormedWriter.Namespace>.MoveNext
	|
	|-RVA: 0xF36120 Offset: 0xF36120 VA: 0xF36120
	|-Array.InternalEnumerator<MaterialReference>.MoveNext
	|
	|-RVA: 0xF36158 Offset: 0xF36158 VA: 0xF36158
	|-Array.InternalEnumerator<RichTextTagAttribute>.MoveNext
	|
	|-RVA: 0xF36190 Offset: 0xF36190 VA: 0xF36190
	|-Array.InternalEnumerator<TexturePacker.SpriteData>.MoveNext
	|
	|-RVA: 0xF361C8 Offset: 0xF361C8 VA: 0xF361C8
	|-Array.InternalEnumerator<TMP_CharacterInfo>.MoveNext
	|
	|-RVA: 0xF36200 Offset: 0xF36200 VA: 0xF36200
	|-Array.InternalEnumerator<TMP_FontWeightPair>.MoveNext
	|
	|-RVA: 0xF36238 Offset: 0xF36238 VA: 0xF36238
	|-Array.InternalEnumerator<TMP_LineInfo>.MoveNext
	|
	|-RVA: 0xF36270 Offset: 0xF36270 VA: 0xF36270
	|-Array.InternalEnumerator<TMP_LinkInfo>.MoveNext
	|
	|-RVA: 0xF362A8 Offset: 0xF362A8 VA: 0xF362A8
	|-Array.InternalEnumerator<TMP_MeshInfo>.MoveNext
	|
	|-RVA: 0xF362E0 Offset: 0xF362E0 VA: 0xF362E0
	|-Array.InternalEnumerator<TMP_PageInfo>.MoveNext
	|
	|-RVA: 0xF36318 Offset: 0xF36318 VA: 0xF36318
	|-Array.InternalEnumerator<TMP_Text.UnicodeChar>.MoveNext
	|
	|-RVA: 0xF36364 Offset: 0xF36364 VA: 0xF36364
	|-Array.InternalEnumerator<TMP_WordInfo>.MoveNext
	|
	|-RVA: 0xF3639C Offset: 0xF3639C VA: 0xF3639C
	|-Array.InternalEnumerator<MoreButton.PopupMenuItem>.MoveNext
	|
	|-RVA: 0xF363D4 Offset: 0xF363D4 VA: 0xF363D4
	|-Array.InternalEnumerator<Settings.NotificationProfile>.MoveNext
	|
	|-RVA: 0xF3640C Offset: 0xF3640C VA: 0xF3640C
	|-Array.InternalEnumerator<AnimatorClipInfo>.MoveNext
	|
	|-RVA: 0xF36444 Offset: 0xF36444 VA: 0xF36444
	|-Array.InternalEnumerator<BeforeRenderHelper.OrderBlock>.MoveNext
	|
	|-RVA: 0xF3647C Offset: 0xF3647C VA: 0xF3647C
	|-Array.InternalEnumerator<BoneWeight>.MoveNext
	|
	|-RVA: 0xF364B4 Offset: 0xF364B4 VA: 0xF364B4
	|-Array.InternalEnumerator<BoundingSphere>.MoveNext
	|
	|-RVA: 0xF364EC Offset: 0xF364EC VA: 0xF364EC
	|-Array.InternalEnumerator<Color32>.MoveNext
	|
	|-RVA: 0xF36538 Offset: 0xF36538 VA: 0xF36538
	|-Array.InternalEnumerator<Color>.MoveNext
	|
	|-RVA: 0xF36570 Offset: 0xF36570 VA: 0xF36570
	|-Array.InternalEnumerator<CombineInstance>.MoveNext
	|
	|-RVA: 0xF365A8 Offset: 0xF365A8 VA: 0xF365A8
	|-Array.InternalEnumerator<ContactPoint2D>.MoveNext
	|
	|-RVA: 0xF365E0 Offset: 0xF365E0 VA: 0xF365E0
	|-Array.InternalEnumerator<ContactPoint>.MoveNext
	|
	|-RVA: 0xF36618 Offset: 0xF36618 VA: 0xF36618
	|-Array.InternalEnumerator<RaycastResult>.MoveNext
	|
	|-RVA: 0xF36650 Offset: 0xF36650 VA: 0xF36650
	|-Array.InternalEnumerator<LightDataGI>.MoveNext
	|
	|-RVA: 0xF36688 Offset: 0xF36688 VA: 0xF36688
	|-Array.InternalEnumerator<RenderGraphMutableResource>.MoveNext
	|
	|-RVA: 0xF366D4 Offset: 0xF366D4 VA: 0xF366D4
	|-Array.InternalEnumerator<RenderGraphResource>.MoveNext
	|
	|-RVA: 0xF3670C Offset: 0xF3670C VA: 0xF3670C
	|-Array.InternalEnumerator<RenderGraphResourceRegistry.RendererListResource>.MoveNext
	|
	|-RVA: 0xF36744 Offset: 0xF36744 VA: 0xF36744
	|-Array.InternalEnumerator<RenderGraphResourceRegistry.TextureResource>.MoveNext
	|
	|-RVA: 0xF3677C Offset: 0xF3677C VA: 0xF3677C
	|-Array.InternalEnumerator<ContourVertex>.MoveNext
	|
	|-RVA: 0xF367B4 Offset: 0xF367B4 VA: 0xF367B4
	|-Array.InternalEnumerator<Light2DBlendStyle>.MoveNext
	|
	|-RVA: 0xF367EC Offset: 0xF367EC VA: 0xF367EC
	|-Array.InternalEnumerator<ShadowUtility.Edge>.MoveNext
	|
	|-RVA: 0xF36824 Offset: 0xF36824 VA: 0xF36824
	|-Array.InternalEnumerator<TerrainUtility.TerrainMap.TileCoord>.MoveNext
	|
	|-RVA: 0xF3685C Offset: 0xF3685C VA: 0xF3685C
	|-Array.InternalEnumerator<GradientAlphaKey>.MoveNext
	|
	|-RVA: 0xF36894 Offset: 0xF36894 VA: 0xF36894
	|-Array.InternalEnumerator<GradientColorKey>.MoveNext
	|
	|-RVA: 0xF368CC Offset: 0xF368CC VA: 0xF368CC
	|-Array.InternalEnumerator<Keyframe>.MoveNext
	|
	|-RVA: 0xF36904 Offset: 0xF36904 VA: 0xF36904
	|-Array.InternalEnumerator<LayerMask>.MoveNext
	|
	|-RVA: 0xF36950 Offset: 0xF36950 VA: 0xF36950
	|-Array.InternalEnumerator<PlayerLoopSystem>.MoveNext
	|
	|-RVA: 0xF36988 Offset: 0xF36988 VA: 0xF36988
	|-Array.InternalEnumerator<Matrix4x4>.MoveNext
	|
	|-RVA: 0xF369C0 Offset: 0xF369C0 VA: 0xF369C0
	|-Array.InternalEnumerator<ParticleSystem.Particle>.MoveNext
	|
	|-RVA: 0xF369F8 Offset: 0xF369F8 VA: 0xF369F8
	|-Array.InternalEnumerator<Plane>.MoveNext
	|
	|-RVA: 0xF36A30 Offset: 0xF36A30 VA: 0xF36A30
	|-Array.InternalEnumerator<Playable>.MoveNext
	|
	|-RVA: 0xF36A68 Offset: 0xF36A68 VA: 0xF36A68
	|-Array.InternalEnumerator<PlayableBinding>.MoveNext
	|
	|-RVA: 0xF36AA0 Offset: 0xF36AA0 VA: 0xF36AA0
	|-Array.InternalEnumerator<Quaternion>.MoveNext
	|
	|-RVA: 0xF36AD8 Offset: 0xF36AD8 VA: 0xF36AD8
	|-Array.InternalEnumerator<RaycastHit2D>.MoveNext
	|
	|-RVA: 0xF36B10 Offset: 0xF36B10 VA: 0xF36B10
	|-Array.InternalEnumerator<RaycastHit>.MoveNext
	|
	|-RVA: 0xF36B48 Offset: 0xF36B48 VA: 0xF36B48
	|-Array.InternalEnumerator<BatchVisibility>.MoveNext
	|
	|-RVA: 0xF36B94 Offset: 0xF36B94 VA: 0xF36B94
	|-Array.InternalEnumerator<RenderTargetIdentifier>.MoveNext
	|
	|-RVA: 0xF36BCC Offset: 0xF36BCC VA: 0xF36BCC
	|-Array.InternalEnumerator<ShaderKeyword>.MoveNext
	|
	|-RVA: 0xF36C18 Offset: 0xF36C18 VA: 0xF36C18
	|-Array.InternalEnumerator<ShaderTagId>.MoveNext
	|
	|-RVA: 0xF36C64 Offset: 0xF36C64 VA: 0xF36C64
	|-Array.InternalEnumerator<RenderTargetHandle>.MoveNext
	|
	|-RVA: 0xF36CB0 Offset: 0xF36CB0 VA: 0xF36CB0
	|-Array.InternalEnumerator<ShaderInput.LightData>.MoveNext
	|
	|-RVA: 0xF36CE8 Offset: 0xF36CE8 VA: 0xF36CE8
	|-Array.InternalEnumerator<ShaderInput.ShadowData>.MoveNext
	|
	|-RVA: 0xF36D20 Offset: 0xF36D20 VA: 0xF36D20
	|-Array.InternalEnumerator<ShadowSliceData>.MoveNext
	|
	|-RVA: 0xF36D58 Offset: 0xF36D58 VA: 0xF36D58
	|-Array.InternalEnumerator<VisibleLight>.MoveNext
	|
	|-RVA: 0xF36D90 Offset: 0xF36D90 VA: 0xF36D90
	|-Array.InternalEnumerator<SendMouseEvents.HitInfo>.MoveNext
	|
	|-RVA: 0xF36DC8 Offset: 0xF36DC8 VA: 0xF36DC8
	|-Array.InternalEnumerator<SortingLayer>.MoveNext
	|
	|-RVA: 0xF36E14 Offset: 0xF36E14 VA: 0xF36E14
	|-Array.InternalEnumerator<GlyphRect>.MoveNext
	|
	|-RVA: 0xF36E4C Offset: 0xF36E4C VA: 0xF36E4C
	|-Array.InternalEnumerator<GlyphMarshallingStruct>.MoveNext
	|
	|-RVA: 0xF36E84 Offset: 0xF36E84 VA: 0xF36E84
	|-Array.InternalEnumerator<GlyphPairAdjustmentRecord>.MoveNext
	|
	|-RVA: 0xF36EBC Offset: 0xF36EBC VA: 0xF36EBC
	|-Array.InternalEnumerator<AnimationOutputWeightProcessor.WeightInfo>.MoveNext
	|
	|-RVA: 0xF36EF4 Offset: 0xF36EF4 VA: 0xF36EF4
	|-Array.InternalEnumerator<IntervalTreeNode>.MoveNext
	|
	|-RVA: 0xF36F2C Offset: 0xF36F2C VA: 0xF36F2C
	|-Array.InternalEnumerator<IntervalTree.Entry<object>>.MoveNext
	|
	|-RVA: 0xF36F64 Offset: 0xF36F64 VA: 0xF36F64
	|-Array.InternalEnumerator<TimeNotificationBehaviour.NotificationEntry>.MoveNext
	|
	|-RVA: 0xF36F9C Offset: 0xF36F9C VA: 0xF36F9C
	|-Array.InternalEnumerator<Touch>.MoveNext
	|
	|-RVA: 0xF36FD4 Offset: 0xF36FD4 VA: 0xF36FD4
	|-Array.InternalEnumerator<ColorBlock>.MoveNext
	|
	|-RVA: 0xF3700C Offset: 0xF3700C VA: 0xF3700C
	|-Array.InternalEnumerator<Navigation>.MoveNext
	|
	|-RVA: 0xF37044 Offset: 0xF37044 VA: 0xF37044
	|-Array.InternalEnumerator<SpriteState>.MoveNext
	|
	|-RVA: 0xF3707C Offset: 0xF3707C VA: 0xF3707C
	|-Array.InternalEnumerator<UICharInfo>.MoveNext
	|
	|-RVA: 0xF370B4 Offset: 0xF370B4 VA: 0xF370B4
	|-Array.InternalEnumerator<UILineInfo>.MoveNext
	|
	|-RVA: 0xF370EC Offset: 0xF370EC VA: 0xF370EC
	|-Array.InternalEnumerator<UIVertex>.MoveNext
	|
	|-RVA: 0xF37124 Offset: 0xF37124 VA: 0xF37124
	|-Array.InternalEnumerator<UnitySynchronizationContext.WorkRequest>.MoveNext
	|
	|-RVA: 0xF3715C Offset: 0xF3715C VA: 0xF3715C
	|-Array.InternalEnumerator<Vector2>.MoveNext
	|
	|-RVA: 0xF5E40C Offset: 0xF5E40C VA: 0xF5E40C
	|-Array.InternalEnumerator<Vector2Int>.MoveNext
	|
	|-RVA: 0xF5E444 Offset: 0xF5E444 VA: 0xF5E444
	|-Array.InternalEnumerator<Vector3>.MoveNext
	|
	|-RVA: 0xF5E47C Offset: 0xF5E47C VA: 0xF5E47C
	|-Array.InternalEnumerator<Vector3Int>.MoveNext
	|
	|-RVA: 0xF5E4C8 Offset: 0xF5E4C8 VA: 0xF5E4C8
	|-Array.InternalEnumerator<Vector4>.MoveNext
	|
	|-RVA: 0xF5E500 Offset: 0xF5E500 VA: 0xF5E500
	|-Array.InternalEnumerator<jvalue>.MoveNext
	|
	|-RVA: 0xF5E538 Offset: 0xF5E538 VA: 0xF5E538
	|-Array.InternalEnumerator<paragraph>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public T get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF3AD34 Offset: 0xF3AD34 VA: 0xF3AD34
	|-Array.InternalEnumerator<BidStackData>.get_Current
	|
	|-RVA: 0xF3AD6C Offset: 0xF3AD6C VA: 0xF3AD6C
	|-Array.InternalEnumerator<ButtonInfo>.get_Current
	|
	|-RVA: 0xF3ADA4 Offset: 0xF3ADA4 VA: 0xF3ADA4
	|-Array.InternalEnumerator<CandleChartData.CandleValue>.get_Current
	|
	|-RVA: 0xF3ADDC Offset: 0xF3ADDC VA: 0xF3ADDC
	|-Array.InternalEnumerator<ChartSparseDataSource.KeyElement>.get_Current
	|
	|-RVA: 0xF3AE14 Offset: 0xF3AE14 VA: 0xF3AE14
	|-Array.InternalEnumerator<ChartItemIndex>.get_Current
	|
	|-RVA: 0xF3AE4C Offset: 0xF3AE4C VA: 0xF3AE4C
	|-Array.InternalEnumerator<DoubleVector2>.get_Current
	|
	|-RVA: 0xF3AE84 Offset: 0xF3AE84 VA: 0xF3AE84
	|-Array.InternalEnumerator<DoubleVector3>.get_Current
	|
	|-RVA: 0xF3AEBC Offset: 0xF3AEBC VA: 0xF3AEBC
	|-Array.InternalEnumerator<MixedSeriesGenericValue>.get_Current
	|
	|-RVA: 0xF3AEF4 Offset: 0xF3AEF4 VA: 0xF3AEF4
	|-Array.InternalEnumerator<ChosenLeague.ClubValue>.get_Current
	|
	|-RVA: 0xF3AF2C Offset: 0xF3AF2C VA: 0xF3AF2C
	|-Array.InternalEnumerator<CameraState.CustomBlendable>.get_Current
	|
	|-RVA: 0xF3AF64 Offset: 0xF3AF64 VA: 0xF3AF64
	|-Array.InternalEnumerator<CinemachineBlendListCamera.Instruction>.get_Current
	|
	|-RVA: 0xF3AF9C Offset: 0xF3AF9C VA: 0xF3AF9C
	|-Array.InternalEnumerator<CinemachineBlenderSettings.CustomBlend>.get_Current
	|
	|-RVA: 0xF3AFD4 Offset: 0xF3AFD4 VA: 0xF3AFD4
	|-Array.InternalEnumerator<CinemachineClearShot.Pair>.get_Current
	|
	|-RVA: 0xF3B00C Offset: 0xF3B00C VA: 0xF3B00C
	|-Array.InternalEnumerator<CinemachineFreeLook.Orbit>.get_Current
	|
	|-RVA: 0xF3B044 Offset: 0xF3B044 VA: 0xF3B044
	|-Array.InternalEnumerator<CinemachinePath.Waypoint>.get_Current
	|
	|-RVA: 0xF3B07C Offset: 0xF3B07C VA: 0xF3B07C
	|-Array.InternalEnumerator<CinemachineSmoothPath.Waypoint>.get_Current
	|
	|-RVA: 0xF3B0B4 Offset: 0xF3B0B4 VA: 0xF3B0B4
	|-Array.InternalEnumerator<CinemachineStateDrivenCamera.HashPair>.get_Current
	|
	|-RVA: 0xF3B0EC Offset: 0xF3B0EC VA: 0xF3B0EC
	|-Array.InternalEnumerator<CinemachineStateDrivenCamera.Instruction>.get_Current
	|
	|-RVA: 0xF3B124 Offset: 0xF3B124 VA: 0xF3B124
	|-Array.InternalEnumerator<CinemachineStateDrivenCamera.ParentHash>.get_Current
	|
	|-RVA: 0xF3B15C Offset: 0xF3B15C VA: 0xF3B15C
	|-Array.InternalEnumerator<CinemachineTargetGroup.Target>.get_Current
	|
	|-RVA: 0xF3B194 Offset: 0xF3B194 VA: 0xF3B194
	|-Array.InternalEnumerator<NoiseSettings.TransformNoiseParams>.get_Current
	|
	|-RVA: 0xF3B1CC Offset: 0xF3B1CC VA: 0xF3B1CC
	|-Array.InternalEnumerator<HeadingTracker.Item>.get_Current
	|
	|-RVA: 0xF3B204 Offset: 0xF3B204 VA: 0xF3B204
	|-Array.InternalEnumerator<CompStatsInfo>.get_Current
	|
	|-RVA: 0xF3B23C Offset: 0xF3B23C VA: 0xF3B23C
	|-Array.InternalEnumerator<CupTeamsInfo>.get_Current
	|
	|-RVA: 0xF3B288 Offset: 0xF3B288 VA: 0xF3B288
	|-Array.InternalEnumerator<CupWeekNumInfo>.get_Current
	|
	|-RVA: 0xF3B2C0 Offset: 0xF3B2C0 VA: 0xF3B2C0
	|-Array.InternalEnumerator<ES2Header>.get_Current
	|
	|-RVA: 0xF3B2F8 Offset: 0xF3B2F8 VA: 0xF3B2F8
	|-Array.InternalEnumerator<ES2Tag>.get_Current
	|
	|-RVA: 0xF3B330 Offset: 0xF3B330 VA: 0xF3B330
	|-Array.InternalEnumerator<FacilityBuilding.Paths>.get_Current
	|
	|-RVA: 0xF3B368 Offset: 0xF3B368 VA: 0xF3B368
	|-Array.InternalEnumerator<GifFrames.Frame>.get_Current
	|
	|-RVA: 0xF3B3A0 Offset: 0xF3B3A0 VA: 0xF3B3A0
	|-Array.InternalEnumerator<GifFrames.TextureColors>.get_Current
	|
	|-RVA: 0xF3B3D8 Offset: 0xF3B3D8 VA: 0xF3B3D8
	|-Array.InternalEnumerator<GifImageDesc>.get_Current
	|
	|-RVA: 0xF3B410 Offset: 0xF3B410 VA: 0xF3B410
	|-Array.InternalEnumerator<GraphPreset.BarChartColour>.get_Current
	|
	|-RVA: 0xF3B448 Offset: 0xF3B448 VA: 0xF3B448
	|-Array.InternalEnumerator<GraphPreset.LineGraphColour>.get_Current
	|
	|-RVA: 0xF3B480 Offset: 0xF3B480 VA: 0xF3B480
	|-Array.InternalEnumerator<GraphPreset.PieChartColour>.get_Current
	|
	|-RVA: 0xF3B4B8 Offset: 0xF3B4B8 VA: 0xF3B4B8
	|-Array.InternalEnumerator<GraphPreset.RadarChartColour>.get_Current
	|
	|-RVA: 0xF3B4F0 Offset: 0xF3B4F0 VA: 0xF3B4F0
	|-Array.InternalEnumerator<GraphVisualData.LineGraphData>.get_Current
	|
	|-RVA: 0xF3B528 Offset: 0xF3B528 VA: 0xF3B528
	|-Array.InternalEnumerator<LeagueWeekNumInfo>.get_Current
	|
	|-RVA: 0xF3B560 Offset: 0xF3B560 VA: 0xF3B560
	|-Array.InternalEnumerator<XPathNode>.get_Current
	|
	|-RVA: 0xF3B598 Offset: 0xF3B598 VA: 0xF3B598
	|-Array.InternalEnumerator<XPathNodeRef>.get_Current
	|
	|-RVA: 0xF3B5D0 Offset: 0xF3B5D0 VA: 0xF3B5D0
	|-Array.InternalEnumerator<ArgumentObject>.get_Current
	|
	|-RVA: 0xF3B608 Offset: 0xF3B608 VA: 0xF3B608
	|-Array.InternalEnumerator<BSYMMGR.TypeArrayKey>.get_Current
	|
	|-RVA: 0xF3B640 Offset: 0xF3B640 VA: 0xF3B640
	|-Array.InternalEnumerator<ConstVal>.get_Current
	|
	|-RVA: 0xF3B678 Offset: 0xF3B678 VA: 0xF3B678
	|-Array.InternalEnumerator<KeyPair<object, object>>.get_Current
	|
	|-RVA: 0xF3B6B0 Offset: 0xF3B6B0 VA: 0xF3B6B0
	|-Array.InternalEnumerator<CodePointIndexer.TableRange>.get_Current
	|
	|-RVA: 0xF3B6E8 Offset: 0xF3B6E8 VA: 0xF3B6E8
	|-Array.InternalEnumerator<JsonPosition>.get_Current
	|
	|-RVA: 0xF3B720 Offset: 0xF3B720 VA: 0xF3B720
	|-Array.InternalEnumerator<StructMultiKey<object, object>>.get_Current
	|
	|-RVA: 0xF3B758 Offset: 0xF3B758 VA: 0xF3B758
	|-Array.InternalEnumerator<Aabb>.get_Current
	|
	|-RVA: 0xF3B790 Offset: 0xF3B790 VA: 0xF3B790
	|-Array.InternalEnumerator<AffineTransform>.get_Current
	|
	|-RVA: 0xF3B7C8 Offset: 0xF3B7C8 VA: 0xF3B7C8
	|-Array.InternalEnumerator<BIHNode>.get_Current
	|
	|-RVA: 0xF3B800 Offset: 0xF3B800 VA: 0xF3B800
	|-Array.InternalEnumerator<CellSpan>.get_Current
	|
	|-RVA: 0xF3B838 Offset: 0xF3B838 VA: 0xF3B838
	|-Array.InternalEnumerator<ColliderRigidbody>.get_Current
	|
	|-RVA: 0xF3B870 Offset: 0xF3B870 VA: 0xF3B870
	|-Array.InternalEnumerator<ColliderShape>.get_Current
	|
	|-RVA: 0xF3B8A8 Offset: 0xF3B8A8 VA: 0xF3B8A8
	|-Array.InternalEnumerator<CollisionMaterial>.get_Current
	|
	|-RVA: 0xF3B8E0 Offset: 0xF3B8E0 VA: 0xF3B8E0
	|-Array.InternalEnumerator<DFNode>.get_Current
	|
	|-RVA: 0xF3B918 Offset: 0xF3B918 VA: 0xF3B918
	|-Array.InternalEnumerator<DistanceFieldHeader>.get_Current
	|
	|-RVA: 0xF3B950 Offset: 0xF3B950 VA: 0xF3B950
	|-Array.InternalEnumerator<Edge>.get_Current
	|
	|-RVA: 0xF3B988 Offset: 0xF3B988 VA: 0xF3B988
	|-Array.InternalEnumerator<EdgeMeshHeader>.get_Current
	|
	|-RVA: 0xF3B9C0 Offset: 0xF3B9C0 VA: 0xF3B9C0
	|-Array.InternalEnumerator<HalfEdgeMesh.Face>.get_Current
	|
	|-RVA: 0xF3B9F8 Offset: 0xF3B9F8 VA: 0xF3B9F8
	|-Array.InternalEnumerator<HalfEdgeMesh.HalfEdge>.get_Current
	|
	|-RVA: 0xF3BA30 Offset: 0xF3BA30 VA: 0xF3BA30
	|-Array.InternalEnumerator<HalfEdgeMesh.Vertex>.get_Current
	|
	|-RVA: 0xF3BA68 Offset: 0xF3BA68 VA: 0xF3BA68
	|-Array.InternalEnumerator<HeightFieldHeader>.get_Current
	|
	|-RVA: 0xF3BAA0 Offset: 0xF3BAA0 VA: 0xF3BAA0
	|-Array.InternalEnumerator<StructuralConstraint>.get_Current
	|
	|-RVA: 0xF3BAD8 Offset: 0xF3BAD8 VA: 0xF3BAD8
	|-Array.InternalEnumerator<Triangle>.get_Current
	|
	|-RVA: 0xF3BB10 Offset: 0xF3BB10 VA: 0xF3BB10
	|-Array.InternalEnumerator<TriangleMeshHeader>.get_Current
	|
	|-RVA: 0xF3BB48 Offset: 0xF3BB48 VA: 0xF3BB48
	|-Array.InternalEnumerator<VInt4>.get_Current
	|
	|-RVA: 0xF3BB80 Offset: 0xF3BB80 VA: 0xF3BB80
	|-Array.InternalEnumerator<Oni.Contact>.get_Current
	|
	|-RVA: 0xF3BBB8 Offset: 0xF3BBB8 VA: 0xF3BBB8
	|-Array.InternalEnumerator<Oni.ProfileInfo>.get_Current
	|
	|-RVA: 0xF3EBFC Offset: 0xF3EBFC VA: 0xF3EBFC
	|-Array.InternalEnumerator<PlayerConcernDebug.ClubConcernCount>.get_Current
	|
	|-RVA: 0xF3EC34 Offset: 0xF3EC34 VA: 0xF3EC34
	|-Array.InternalEnumerator<AnimationWarping.Warp>.get_Current
	|
	|-RVA: 0xF3EC6C Offset: 0xF3EC6C VA: 0xF3EC6C
	|-Array.InternalEnumerator<GrounderQuadruped.Foot>.get_Current
	|
	|-RVA: 0xF3ECA4 Offset: 0xF3ECA4 VA: 0xF3ECA4
	|-Array.InternalEnumerator<IKSolverLimb.AxisDirection>.get_Current
	|
	|-RVA: 0xF3ECDC Offset: 0xF3ECDC VA: 0xF3ECDC
	|-Array.InternalEnumerator<RuntimeErrorHandler.Log>.get_Current
	|
	|-RVA: 0xF3ED14 Offset: 0xF3ED14 VA: 0xF3ED14
	|-Array.InternalEnumerator<SQLiteConnection.IndexInfo>.get_Current
	|
	|-RVA: 0xF3ED4C Offset: 0xF3ED4C VA: 0xF3ED4C
	|-Array.InternalEnumerator<SQLiteConnection.IndexedColumn>.get_Current
	|
	|-RVA: 0xF3ED84 Offset: 0xF3ED84 VA: 0xF3ED84
	|-Array.InternalEnumerator<ArraySegment<byte>>.get_Current
	|
	|-RVA: 0xF3EDBC Offset: 0xF3EDBC VA: 0xF3EDBC
	|-Array.InternalEnumerator<bool>.get_Current
	|
	|-RVA: 0xF3EDF4 Offset: 0xF3EDF4 VA: 0xF3EDF4
	|-Array.InternalEnumerator<byte>.get_Current
	|
	|-RVA: 0xF3EE2C Offset: 0xF3EE2C VA: 0xF3EE2C
	|-Array.InternalEnumerator<ByteEnum>.get_Current
	|
	|-RVA: 0xF3EE64 Offset: 0xF3EE64 VA: 0xF3EE64
	|-Array.InternalEnumerator<char>.get_Current
	|
	|-RVA: 0xF3EE9C Offset: 0xF3EE9C VA: 0xF3EE9C
	|-Array.InternalEnumerator<DictionaryEntry>.get_Current
	|
	|-RVA: 0xF3EED4 Offset: 0xF3EED4 VA: 0xF3EED4
	|-Array.InternalEnumerator<Dictionary.Entry<ChartSparseDataSource.KeyElement, double>>.get_Current
	|
	|-RVA: 0xF3EF0C Offset: 0xF3EF0C VA: 0xF3EF0C
	|-Array.InternalEnumerator<Dictionary.Entry<ChartItemIndex, object>>.get_Current
	|
	|-RVA: 0xF3EF44 Offset: 0xF3EF44 VA: 0xF3EF44
	|-Array.InternalEnumerator<Dictionary.Entry<DoubleVector3, KeyValuePair<object, object>>>.get_Current
	|
	|-RVA: 0xF3EF7C Offset: 0xF3EF7C VA: 0xF3EF7C
	|-Array.InternalEnumerator<Dictionary.Entry<CompStatsInfo, object>>.get_Current
	|
	|-RVA: 0xF3EFB4 Offset: 0xF3EFB4 VA: 0xF3EFB4
	|-Array.InternalEnumerator<Dictionary.Entry<XPathNodeRef, XPathNodeRef>>.get_Current
	|
	|-RVA: 0xF3EFEC Offset: 0xF3EFEC VA: 0xF3EFEC
	|-Array.InternalEnumerator<Dictionary.Entry<BSYMMGR.TypeArrayKey, object>>.get_Current
	|
	|-RVA: 0xF3F024 Offset: 0xF3F024 VA: 0xF3F024
	|-Array.InternalEnumerator<Dictionary.Entry<KeyPair<object, object>, object>>.get_Current
	|
	|-RVA: 0xF3F05C Offset: 0xF3F05C VA: 0xF3F05C
	|-Array.InternalEnumerator<Dictionary.Entry<byte, CupWeekNumInfo>>.get_Current
	|
	|-RVA: 0xF3F094 Offset: 0xF3F094 VA: 0xF3F094
	|-Array.InternalEnumerator<Dictionary.Entry<byte, bool>>.get_Current
	|
	|-RVA: 0xF3F0E0 Offset: 0xF3F0E0 VA: 0xF3F0E0
	|-Array.InternalEnumerator<Dictionary.Entry<byte, byte>>.get_Current
	|
	|-RVA: 0xF3F12C Offset: 0xF3F12C VA: 0xF3F12C
	|-Array.InternalEnumerator<Dictionary.Entry<byte, int>>.get_Current
	|
	|-RVA: 0xF3F164 Offset: 0xF3F164 VA: 0xF3F164
	|-Array.InternalEnumerator<Dictionary.Entry<byte, object>>.get_Current
	|
	|-RVA: 0xF3F19C Offset: 0xF3F19C VA: 0xF3F19C
	|-Array.InternalEnumerator<Dictionary.Entry<byte, float>>.get_Current
	|
	|-RVA: 0xF3F1D4 Offset: 0xF3F1D4 VA: 0xF3F1D4
	|-Array.InternalEnumerator<Dictionary.Entry<KeyValuePair<object, object>, object>>.get_Current
	|
	|-RVA: 0xF3F20C Offset: 0xF3F20C VA: 0xF3F20C
	|-Array.InternalEnumerator<Dictionary.Entry<DateTime, int>>.get_Current
	|
	|-RVA: 0xF3F244 Offset: 0xF3F244 VA: 0xF3F244
	|-Array.InternalEnumerator<Dictionary.Entry<double, object>>.get_Current
	|
	|-RVA: 0xF3F27C Offset: 0xF3F27C VA: 0xF3F27C
	|-Array.InternalEnumerator<Dictionary.Entry<Guid, object>>.get_Current
	|
	|-RVA: 0xF3F2B4 Offset: 0xF3F2B4 VA: 0xF3F2B4
	|-Array.InternalEnumerator<Dictionary.Entry<short, byte>>.get_Current
	|
	|-RVA: 0xF3F300 Offset: 0xF3F300 VA: 0xF3F300
	|-Array.InternalEnumerator<Dictionary.Entry<short, DateTime>>.get_Current
	|
	|-RVA: 0xF3F338 Offset: 0xF3F338 VA: 0xF3F338
	|-Array.InternalEnumerator<Dictionary.Entry<short, double>>.get_Current
	|
	|-RVA: 0xF3F370 Offset: 0xF3F370 VA: 0xF3F370
	|-Array.InternalEnumerator<Dictionary.Entry<short, short>>.get_Current
	|
	|-RVA: 0xF3F3BC Offset: 0xF3F3BC VA: 0xF3F3BC
	|-Array.InternalEnumerator<Dictionary.Entry<short, object>>.get_Current
	|
	|-RVA: 0xF3F3F4 Offset: 0xF3F3F4 VA: 0xF3F3F4
	|-Array.InternalEnumerator<Dictionary.Entry<short, float>>.get_Current
	|
	|-RVA: 0xF3F42C Offset: 0xF3F42C VA: 0xF3F42C
	|-Array.InternalEnumerator<Dictionary.Entry<int, bool>>.get_Current
	|
	|-RVA: 0xF3F464 Offset: 0xF3F464 VA: 0xF3F464
	|-Array.InternalEnumerator<Dictionary.Entry<int, byte>>.get_Current
	|
	|-RVA: 0xF3F49C Offset: 0xF3F49C VA: 0xF3F49C
	|-Array.InternalEnumerator<Dictionary.Entry<int, char>>.get_Current
	|
	|-RVA: 0xF3F4D4 Offset: 0xF3F4D4 VA: 0xF3F4D4
	|-Array.InternalEnumerator<Dictionary.Entry<int, KeyValuePair<object, float>>>.get_Current
	|
	|-RVA: 0xF3F50C Offset: 0xF3F50C VA: 0xF3F50C
	|-Array.InternalEnumerator<Dictionary.Entry<int, DateTime>>.get_Current
	|
	|-RVA: 0xF3F544 Offset: 0xF3F544 VA: 0xF3F544
	|-Array.InternalEnumerator<Dictionary.Entry<int, double>>.get_Current
	|
	|-RVA: 0xF3F57C Offset: 0xF3F57C VA: 0xF3F57C
	|-Array.InternalEnumerator<Dictionary.Entry<int, short>>.get_Current
	|
	|-RVA: 0xF3F5B4 Offset: 0xF3F5B4 VA: 0xF3F5B4
	|-Array.InternalEnumerator<Dictionary.Entry<int, int>>.get_Current
	|
	|-RVA: 0xF3F5EC Offset: 0xF3F5EC VA: 0xF3F5EC
	|-Array.InternalEnumerator<Dictionary.Entry<int, Int32Enum>>.get_Current
	|
	|-RVA: 0xF3F624 Offset: 0xF3F624 VA: 0xF3F624
	|-Array.InternalEnumerator<Dictionary.Entry<int, long>>.get_Current
	|
	|-RVA: 0xF3F65C Offset: 0xF3F65C VA: 0xF3F65C
	|-Array.InternalEnumerator<Dictionary.Entry<int, IntPtr>>.get_Current
	|
	|-RVA: 0xF3F694 Offset: 0xF3F694 VA: 0xF3F694
	|-Array.InternalEnumerator<Dictionary.Entry<int, object>>.get_Current
	|
	|-RVA: 0xF3F6CC Offset: 0xF3F6CC VA: 0xF3F6CC
	|-Array.InternalEnumerator<Dictionary.Entry<int, float>>.get_Current
	|
	|-RVA: 0xF3F704 Offset: 0xF3F704 VA: 0xF3F704
	|-Array.InternalEnumerator<Dictionary.Entry<int, Vector3>>.get_Current
	|
	|-RVA: 0xF3F73C Offset: 0xF3F73C VA: 0xF3F73C
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, bool>>.get_Current
	|
	|-RVA: 0xF3F774 Offset: 0xF3F774 VA: 0xF3F774
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, double>>.get_Current
	|
	|-RVA: 0xF3F7AC Offset: 0xF3F7AC VA: 0xF3F7AC
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, int>>.get_Current
	|
	|-RVA: 0xF3F7E4 Offset: 0xF3F7E4 VA: 0xF3F7E4
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, Int32Enum>>.get_Current
	|
	|-RVA: 0xF3F81C Offset: 0xF3F81C VA: 0xF3F81C
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, object>>.get_Current
	|
	|-RVA: 0xF3F854 Offset: 0xF3F854 VA: 0xF3F854
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, float>>.get_Current
	|
	|-RVA: 0xF3F88C Offset: 0xF3F88C VA: 0xF3F88C
	|-Array.InternalEnumerator<Dictionary.Entry<long, object>>.get_Current
	|
	|-RVA: 0xF3F8C4 Offset: 0xF3F8C4 VA: 0xF3F8C4
	|-Array.InternalEnumerator<Dictionary.Entry<IntPtr, object>>.get_Current
	|
	|-RVA: 0xF3F8FC Offset: 0xF3F8FC VA: 0xF3F8FC
	|-Array.InternalEnumerator<Dictionary.Entry<object, ES2Header>>.get_Current
	|
	|-RVA: 0xF3F934 Offset: 0xF3F934 VA: 0xF3F934
	|-Array.InternalEnumerator<Dictionary.Entry<object, ES2Tag>>.get_Current
	|
	|-RVA: 0xF3F96C Offset: 0xF3F96C VA: 0xF3F96C
	|-Array.InternalEnumerator<Dictionary.Entry<object, XPathNodeRef>>.get_Current
	|
	|-RVA: 0xF3F9A4 Offset: 0xF3F9A4 VA: 0xF3F9A4
	|-Array.InternalEnumerator<Dictionary.Entry<object, SQLiteConnection.IndexInfo>>.get_Current
	|
	|-RVA: 0xF3F9DC Offset: 0xF3F9DC VA: 0xF3F9DC
	|-Array.InternalEnumerator<Dictionary.Entry<object, bool>>.get_Current
	|
	|-RVA: 0xF3FA14 Offset: 0xF3FA14 VA: 0xF3FA14
	|-Array.InternalEnumerator<Dictionary.Entry<object, byte>>.get_Current
	|
	|-RVA: 0xF3FA4C Offset: 0xF3FA4C VA: 0xF3FA4C
	|-Array.InternalEnumerator<Dictionary.Entry<object, Decimal>>.get_Current
	|
	|-RVA: 0xF3FA84 Offset: 0xF3FA84 VA: 0xF3FA84
	|-Array.InternalEnumerator<Dictionary.Entry<object, double>>.get_Current
	|
	|-RVA: 0xF3FABC Offset: 0xF3FABC VA: 0xF3FABC
	|-Array.InternalEnumerator<Dictionary.Entry<object, short>>.get_Current
	|
	|-RVA: 0xF3FAF4 Offset: 0xF3FAF4 VA: 0xF3FAF4
	|-Array.InternalEnumerator<Dictionary.Entry<object, int>>.get_Current
	|
	|-RVA: 0xF3FB2C Offset: 0xF3FB2C VA: 0xF3FB2C
	|-Array.InternalEnumerator<Dictionary.Entry<object, Int32Enum>>.get_Current
	|
	|-RVA: 0xF3FB64 Offset: 0xF3FB64 VA: 0xF3FB64
	|-Array.InternalEnumerator<Dictionary.Entry<object, object>>.get_Current
	|
	|-RVA: 0xF3FB9C Offset: 0xF3FB9C VA: 0xF3FB9C
	|-Array.InternalEnumerator<Dictionary.Entry<object, ResourceLocator>>.get_Current
	|
	|-RVA: 0xF3FBD4 Offset: 0xF3FBD4 VA: 0xF3FBD4
	|-Array.InternalEnumerator<Dictionary.Entry<object, float>>.get_Current
	|
	|-RVA: 0xF3FC0C Offset: 0xF3FC0C VA: 0xF3FC0C
	|-Array.InternalEnumerator<Dictionary.Entry<object, uint>>.get_Current
	|
	|-RVA: 0xF3FC44 Offset: 0xF3FC44 VA: 0xF3FC44
	|-Array.InternalEnumerator<Dictionary.Entry<object, UInt32Enum>>.get_Current
	|
	|-RVA: 0xF3FC7C Offset: 0xF3FC7C VA: 0xF3FC7C
	|-Array.InternalEnumerator<Dictionary.Entry<object, Playable>>.get_Current
	|
	|-RVA: 0xF3FCB4 Offset: 0xF3FCB4 VA: 0xF3FCB4
	|-Array.InternalEnumerator<Dictionary.Entry<HandleRef, object>>.get_Current
	|
	|-RVA: 0xF3FCEC Offset: 0xF3FCEC VA: 0xF3FCEC
	|-Array.InternalEnumerator<Dictionary.Entry<float, int>>.get_Current
	|
	|-RVA: 0xF3FD24 Offset: 0xF3FD24 VA: 0xF3FD24
	|-Array.InternalEnumerator<Dictionary.Entry<uint, int>>.get_Current
	|
	|-RVA: 0xF3FD5C Offset: 0xF3FD5C VA: 0xF3FD5C
	|-Array.InternalEnumerator<Dictionary.Entry<uint, object>>.get_Current
	|
	|-RVA: 0xF3FD94 Offset: 0xF3FD94 VA: 0xF3FD94
	|-Array.InternalEnumerator<Dictionary.Entry<ValueTuple<object, int>, object>>.get_Current
	|
	|-RVA: 0xF3FDCC Offset: 0xF3FDCC VA: 0xF3FDCC
	|-Array.InternalEnumerator<Dictionary.Entry<TerrainUtility.TerrainMap.TileCoord, object>>.get_Current
	|
	|-RVA: 0xF3FE04 Offset: 0xF3FE04 VA: 0xF3FE04
	|-Array.InternalEnumerator<Dictionary.Entry<Vector2Int, HalfEdgeMesh.HalfEdge>>.get_Current
	|
	|-RVA: 0xF3FE3C Offset: 0xF3FE3C VA: 0xF3FE3C
	|-Array.InternalEnumerator<Dictionary.Entry<Vector3, HalfEdgeMesh.Vertex>>.get_Current
	|
	|-RVA: 0xF3FE74 Offset: 0xF3FE74 VA: 0xF3FE74
	|-Array.InternalEnumerator<Dictionary.Entry<Vector3, Vector3>>.get_Current
	|
	|-RVA: 0xF3FEAC Offset: 0xF3FEAC VA: 0xF3FEAC
	|-Array.InternalEnumerator<HashSet.Slot<int>>.get_Current
	|
	|-RVA: 0xF3FEF8 Offset: 0xF3FEF8 VA: 0xF3FEF8
	|-Array.InternalEnumerator<HashSet.Slot<Int32Enum>>.get_Current
	|
	|-RVA: 0xF3FF44 Offset: 0xF3FF44 VA: 0xF3FF44
	|-Array.InternalEnumerator<HashSet.Slot<object>>.get_Current
	|
	|-RVA: 0xF3FF7C Offset: 0xF3FF7C VA: 0xF3FF7C
	|-Array.InternalEnumerator<KeyValuePair<ChartSparseDataSource.KeyElement, double>>.get_Current
	|
	|-RVA: 0xF3FFB4 Offset: 0xF3FFB4 VA: 0xF3FFB4
	|-Array.InternalEnumerator<KeyValuePair<ChartItemIndex, object>>.get_Current
	|
	|-RVA: 0xF3FFEC Offset: 0xF3FFEC VA: 0xF3FFEC
	|-Array.InternalEnumerator<KeyValuePair<DoubleVector3, KeyValuePair<object, object>>>.get_Current
	|
	|-RVA: 0xF40024 Offset: 0xF40024 VA: 0xF40024
	|-Array.InternalEnumerator<KeyValuePair<CompStatsInfo, object>>.get_Current
	|
	|-RVA: 0xF4005C Offset: 0xF4005C VA: 0xF4005C
	|-Array.InternalEnumerator<KeyValuePair<XPathNodeRef, XPathNodeRef>>.get_Current
	|
	|-RVA: 0xF40094 Offset: 0xF40094 VA: 0xF40094
	|-Array.InternalEnumerator<KeyValuePair<BSYMMGR.TypeArrayKey, object>>.get_Current
	|
	|-RVA: 0xF400CC Offset: 0xF400CC VA: 0xF400CC
	|-Array.InternalEnumerator<KeyValuePair<KeyPair<object, object>, object>>.get_Current
	|
	|-RVA: 0xF40104 Offset: 0xF40104 VA: 0xF40104
	|-Array.InternalEnumerator<KeyValuePair<StructMultiKey<object, object>, object>>.get_Current
	|
	|-RVA: 0xF4013C Offset: 0xF4013C VA: 0xF4013C
	|-Array.InternalEnumerator<KeyValuePair<bool, object>>.get_Current
	|
	|-RVA: 0xF40174 Offset: 0xF40174 VA: 0xF40174
	|-Array.InternalEnumerator<KeyValuePair<byte, CupWeekNumInfo>>.get_Current
	|
	|-RVA: 0xF401AC Offset: 0xF401AC VA: 0xF401AC
	|-Array.InternalEnumerator<KeyValuePair<byte, bool>>.get_Current
	|
	|-RVA: 0xF401F8 Offset: 0xF401F8 VA: 0xF401F8
	|-Array.InternalEnumerator<KeyValuePair<byte, byte>>.get_Current
	|
	|-RVA: 0xF40244 Offset: 0xF40244 VA: 0xF40244
	|-Array.InternalEnumerator<KeyValuePair<byte, int>>.get_Current
	|
	|-RVA: 0xF4027C Offset: 0xF4027C VA: 0xF4027C
	|-Array.InternalEnumerator<KeyValuePair<byte, object>>.get_Current
	|
	|-RVA: 0xF402B4 Offset: 0xF402B4 VA: 0xF402B4
	|-Array.InternalEnumerator<KeyValuePair<byte, float>>.get_Current
	|
	|-RVA: 0xF402EC Offset: 0xF402EC VA: 0xF402EC
	|-Array.InternalEnumerator<KeyValuePair<KeyValuePair<object, object>, object>>.get_Current
	|
	|-RVA: 0xF40324 Offset: 0xF40324 VA: 0xF40324
	|-Array.InternalEnumerator<KeyValuePair<DateTime, int>>.get_Current
	|
	|-RVA: 0xF4035C Offset: 0xF4035C VA: 0xF4035C
	|-Array.InternalEnumerator<KeyValuePair<DateTime, object>>.get_Current
	|
	|-RVA: 0xF40394 Offset: 0xF40394 VA: 0xF40394
	|-Array.InternalEnumerator<KeyValuePair<double, object>>.get_Current
	|
	|-RVA: 0xF3D3E0 Offset: 0xF3D3E0 VA: 0xF3D3E0
	|-Array.InternalEnumerator<KeyValuePair<Guid, object>>.get_Current
	|
	|-RVA: 0xF3D418 Offset: 0xF3D418 VA: 0xF3D418
	|-Array.InternalEnumerator<KeyValuePair<short, byte>>.get_Current
	|
	|-RVA: 0xF3D464 Offset: 0xF3D464 VA: 0xF3D464
	|-Array.InternalEnumerator<KeyValuePair<short, DateTime>>.get_Current
	|
	|-RVA: 0xF3D49C Offset: 0xF3D49C VA: 0xF3D49C
	|-Array.InternalEnumerator<KeyValuePair<short, double>>.get_Current
	|
	|-RVA: 0xF3D4D4 Offset: 0xF3D4D4 VA: 0xF3D4D4
	|-Array.InternalEnumerator<KeyValuePair<short, short>>.get_Current
	|
	|-RVA: 0xF3D520 Offset: 0xF3D520 VA: 0xF3D520
	|-Array.InternalEnumerator<KeyValuePair<short, object>>.get_Current
	|
	|-RVA: 0xF3D558 Offset: 0xF3D558 VA: 0xF3D558
	|-Array.InternalEnumerator<KeyValuePair<short, float>>.get_Current
	|
	|-RVA: 0xF3D590 Offset: 0xF3D590 VA: 0xF3D590
	|-Array.InternalEnumerator<KeyValuePair<int, bool>>.get_Current
	|
	|-RVA: 0xF3D5C8 Offset: 0xF3D5C8 VA: 0xF3D5C8
	|-Array.InternalEnumerator<KeyValuePair<int, byte>>.get_Current
	|
	|-RVA: 0xF3D600 Offset: 0xF3D600 VA: 0xF3D600
	|-Array.InternalEnumerator<KeyValuePair<int, char>>.get_Current
	|
	|-RVA: 0xF3D638 Offset: 0xF3D638 VA: 0xF3D638
	|-Array.InternalEnumerator<KeyValuePair<int, KeyValuePair<object, float>>>.get_Current
	|
	|-RVA: 0xF3D670 Offset: 0xF3D670 VA: 0xF3D670
	|-Array.InternalEnumerator<KeyValuePair<int, DateTime>>.get_Current
	|
	|-RVA: 0xF3D6A8 Offset: 0xF3D6A8 VA: 0xF3D6A8
	|-Array.InternalEnumerator<KeyValuePair<int, double>>.get_Current
	|
	|-RVA: 0xF3D6E0 Offset: 0xF3D6E0 VA: 0xF3D6E0
	|-Array.InternalEnumerator<KeyValuePair<int, short>>.get_Current
	|
	|-RVA: 0xF3D718 Offset: 0xF3D718 VA: 0xF3D718
	|-Array.InternalEnumerator<KeyValuePair<int, int>>.get_Current
	|
	|-RVA: 0xF3D750 Offset: 0xF3D750 VA: 0xF3D750
	|-Array.InternalEnumerator<KeyValuePair<int, Int32Enum>>.get_Current
	|
	|-RVA: 0xF3D788 Offset: 0xF3D788 VA: 0xF3D788
	|-Array.InternalEnumerator<KeyValuePair<int, long>>.get_Current
	|
	|-RVA: 0xF3D7C0 Offset: 0xF3D7C0 VA: 0xF3D7C0
	|-Array.InternalEnumerator<KeyValuePair<int, IntPtr>>.get_Current
	|
	|-RVA: 0xF3D7F8 Offset: 0xF3D7F8 VA: 0xF3D7F8
	|-Array.InternalEnumerator<KeyValuePair<int, object>>.get_Current
	|
	|-RVA: 0xF3D830 Offset: 0xF3D830 VA: 0xF3D830
	|-Array.InternalEnumerator<KeyValuePair<int, float>>.get_Current
	|
	|-RVA: 0xF3D868 Offset: 0xF3D868 VA: 0xF3D868
	|-Array.InternalEnumerator<KeyValuePair<int, Vector3>>.get_Current
	|
	|-RVA: 0xF3D8A0 Offset: 0xF3D8A0 VA: 0xF3D8A0
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, bool>>.get_Current
	|
	|-RVA: 0xF3D8D8 Offset: 0xF3D8D8 VA: 0xF3D8D8
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, double>>.get_Current
	|
	|-RVA: 0xF3D910 Offset: 0xF3D910 VA: 0xF3D910
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, int>>.get_Current
	|
	|-RVA: 0xF3D948 Offset: 0xF3D948 VA: 0xF3D948
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, Int32Enum>>.get_Current
	|
	|-RVA: 0xF3D980 Offset: 0xF3D980 VA: 0xF3D980
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, object>>.get_Current
	|
	|-RVA: 0xF3D9B8 Offset: 0xF3D9B8 VA: 0xF3D9B8
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, float>>.get_Current
	|
	|-RVA: 0xF3D9F0 Offset: 0xF3D9F0 VA: 0xF3D9F0
	|-Array.InternalEnumerator<KeyValuePair<long, object>>.get_Current
	|
	|-RVA: 0xF3DA28 Offset: 0xF3DA28 VA: 0xF3DA28
	|-Array.InternalEnumerator<KeyValuePair<IntPtr, object>>.get_Current
	|
	|-RVA: 0xF3DA60 Offset: 0xF3DA60 VA: 0xF3DA60
	|-Array.InternalEnumerator<KeyValuePair<object, ES2Header>>.get_Current
	|
	|-RVA: 0xF3DA98 Offset: 0xF3DA98 VA: 0xF3DA98
	|-Array.InternalEnumerator<KeyValuePair<object, ES2Tag>>.get_Current
	|
	|-RVA: 0xF3DAD0 Offset: 0xF3DAD0 VA: 0xF3DAD0
	|-Array.InternalEnumerator<KeyValuePair<object, XPathNodeRef>>.get_Current
	|
	|-RVA: 0xF3DB08 Offset: 0xF3DB08 VA: 0xF3DB08
	|-Array.InternalEnumerator<KeyValuePair<object, SQLiteConnection.IndexInfo>>.get_Current
	|
	|-RVA: 0xF3DB40 Offset: 0xF3DB40 VA: 0xF3DB40
	|-Array.InternalEnumerator<KeyValuePair<object, bool>>.get_Current
	|
	|-RVA: 0xF3DB78 Offset: 0xF3DB78 VA: 0xF3DB78
	|-Array.InternalEnumerator<KeyValuePair<object, byte>>.get_Current
	|
	|-RVA: 0xF3DBB0 Offset: 0xF3DBB0 VA: 0xF3DBB0
	|-Array.InternalEnumerator<KeyValuePair<object, Decimal>>.get_Current
	|
	|-RVA: 0xF3DBE8 Offset: 0xF3DBE8 VA: 0xF3DBE8
	|-Array.InternalEnumerator<KeyValuePair<object, double>>.get_Current
	|
	|-RVA: 0xF3DC20 Offset: 0xF3DC20 VA: 0xF3DC20
	|-Array.InternalEnumerator<KeyValuePair<object, short>>.get_Current
	|
	|-RVA: 0xF3DC58 Offset: 0xF3DC58 VA: 0xF3DC58
	|-Array.InternalEnumerator<KeyValuePair<object, int>>.get_Current
	|
	|-RVA: 0xF3DC90 Offset: 0xF3DC90 VA: 0xF3DC90
	|-Array.InternalEnumerator<KeyValuePair<object, Int32Enum>>.get_Current
	|
	|-RVA: 0xF3DCC8 Offset: 0xF3DCC8 VA: 0xF3DCC8
	|-Array.InternalEnumerator<KeyValuePair<object, object>>.get_Current
	|
	|-RVA: 0xF3DD00 Offset: 0xF3DD00 VA: 0xF3DD00
	|-Array.InternalEnumerator<KeyValuePair<object, ResourceLocator>>.get_Current
	|
	|-RVA: 0xF3DD38 Offset: 0xF3DD38 VA: 0xF3DD38
	|-Array.InternalEnumerator<KeyValuePair<object, float>>.get_Current
	|
	|-RVA: 0xF3DD70 Offset: 0xF3DD70 VA: 0xF3DD70
	|-Array.InternalEnumerator<KeyValuePair<object, uint>>.get_Current
	|
	|-RVA: 0xF3DDA8 Offset: 0xF3DDA8 VA: 0xF3DDA8
	|-Array.InternalEnumerator<KeyValuePair<object, UInt32Enum>>.get_Current
	|
	|-RVA: 0xF3DDE0 Offset: 0xF3DDE0 VA: 0xF3DDE0
	|-Array.InternalEnumerator<KeyValuePair<object, Playable>>.get_Current
	|
	|-RVA: 0xF3DE18 Offset: 0xF3DE18 VA: 0xF3DE18
	|-Array.InternalEnumerator<KeyValuePair<HandleRef, object>>.get_Current
	|
	|-RVA: 0xF3DE50 Offset: 0xF3DE50 VA: 0xF3DE50
	|-Array.InternalEnumerator<KeyValuePair<float, int>>.get_Current
	|
	|-RVA: 0xF3DE88 Offset: 0xF3DE88 VA: 0xF3DE88
	|-Array.InternalEnumerator<KeyValuePair<uint, int>>.get_Current
	|
	|-RVA: 0xF3DEC0 Offset: 0xF3DEC0 VA: 0xF3DEC0
	|-Array.InternalEnumerator<KeyValuePair<uint, object>>.get_Current
	|
	|-RVA: 0xF3DEF8 Offset: 0xF3DEF8 VA: 0xF3DEF8
	|-Array.InternalEnumerator<KeyValuePair<ValueTuple<object, int>, object>>.get_Current
	|
	|-RVA: 0xF3DF30 Offset: 0xF3DF30 VA: 0xF3DF30
	|-Array.InternalEnumerator<KeyValuePair<TerrainUtility.TerrainMap.TileCoord, object>>.get_Current
	|
	|-RVA: 0xF3DF68 Offset: 0xF3DF68 VA: 0xF3DF68
	|-Array.InternalEnumerator<KeyValuePair<Vector2Int, HalfEdgeMesh.HalfEdge>>.get_Current
	|
	|-RVA: 0xF3DFA0 Offset: 0xF3DFA0 VA: 0xF3DFA0
	|-Array.InternalEnumerator<KeyValuePair<Vector3, HalfEdgeMesh.Vertex>>.get_Current
	|
	|-RVA: 0xF3DFD8 Offset: 0xF3DFD8 VA: 0xF3DFD8
	|-Array.InternalEnumerator<KeyValuePair<Vector3, Vector3>>.get_Current
	|
	|-RVA: 0xF3E010 Offset: 0xF3E010 VA: 0xF3E010
	|-Array.InternalEnumerator<Hashtable.bucket>.get_Current
	|
	|-RVA: 0xF3E048 Offset: 0xF3E048 VA: 0xF3E048
	|-Array.InternalEnumerator<AttributeCollection.AttributeEntry>.get_Current
	|
	|-RVA: 0xF3E080 Offset: 0xF3E080 VA: 0xF3E080
	|-Array.InternalEnumerator<DataError.ColumnError>.get_Current
	|
	|-RVA: 0xF3E0B8 Offset: 0xF3E0B8 VA: 0xF3E0B8
	|-Array.InternalEnumerator<ExpressionParser.ReservedWords>.get_Current
	|
	|-RVA: 0xF3E0F0 Offset: 0xF3E0F0 VA: 0xF3E0F0
	|-Array.InternalEnumerator<IndexField>.get_Current
	|
	|-RVA: 0xF3E128 Offset: 0xF3E128 VA: 0xF3E128
	|-Array.InternalEnumerator<RBTree.Node<int>>.get_Current
	|
	|-RVA: 0xF3E160 Offset: 0xF3E160 VA: 0xF3E160
	|-Array.InternalEnumerator<RBTree.Node<object>>.get_Current
	|
	|-RVA: 0xF3E198 Offset: 0xF3E198 VA: 0xF3E198
	|-Array.InternalEnumerator<SqlBinary>.get_Current
	|
	|-RVA: 0xF3E1D0 Offset: 0xF3E1D0 VA: 0xF3E1D0
	|-Array.InternalEnumerator<SqlBoolean>.get_Current
	|
	|-RVA: 0xF3E21C Offset: 0xF3E21C VA: 0xF3E21C
	|-Array.InternalEnumerator<SqlByte>.get_Current
	|
	|-RVA: 0xF3E268 Offset: 0xF3E268 VA: 0xF3E268
	|-Array.InternalEnumerator<SqlDateTime>.get_Current
	|
	|-RVA: 0xF3E2B4 Offset: 0xF3E2B4 VA: 0xF3E2B4
	|-Array.InternalEnumerator<SqlDecimal>.get_Current
	|
	|-RVA: 0xF3E2EC Offset: 0xF3E2EC VA: 0xF3E2EC
	|-Array.InternalEnumerator<SqlDouble>.get_Current
	|
	|-RVA: 0xF3E324 Offset: 0xF3E324 VA: 0xF3E324
	|-Array.InternalEnumerator<SqlGuid>.get_Current
	|
	|-RVA: 0xF3E35C Offset: 0xF3E35C VA: 0xF3E35C
	|-Array.InternalEnumerator<SqlInt16>.get_Current
	|
	|-RVA: 0xF3E3A8 Offset: 0xF3E3A8 VA: 0xF3E3A8
	|-Array.InternalEnumerator<SqlInt32>.get_Current
	|
	|-RVA: 0xF3E3E0 Offset: 0xF3E3E0 VA: 0xF3E3E0
	|-Array.InternalEnumerator<SqlInt64>.get_Current
	|
	|-RVA: 0xF3E418 Offset: 0xF3E418 VA: 0xF3E418
	|-Array.InternalEnumerator<SqlMoney>.get_Current
	|
	|-RVA: 0xF3E450 Offset: 0xF3E450 VA: 0xF3E450
	|-Array.InternalEnumerator<SqlSingle>.get_Current
	|
	|-RVA: 0xF3E488 Offset: 0xF3E488 VA: 0xF3E488
	|-Array.InternalEnumerator<SqlString>.get_Current
	|
	|-RVA: 0xF3E4C0 Offset: 0xF3E4C0 VA: 0xF3E4C0
	|-Array.InternalEnumerator<DateTime>.get_Current
	|
	|-RVA: 0xF3E4F8 Offset: 0xF3E4F8 VA: 0xF3E4F8
	|-Array.InternalEnumerator<DateTimeOffset>.get_Current
	|
	|-RVA: 0xF3E530 Offset: 0xF3E530 VA: 0xF3E530
	|-Array.InternalEnumerator<Decimal>.get_Current
	|
	|-RVA: 0xF3E568 Offset: 0xF3E568 VA: 0xF3E568
	|-Array.InternalEnumerator<double>.get_Current
	|
	|-RVA: 0xF3E5A0 Offset: 0xF3E5A0 VA: 0xF3E5A0
	|-Array.InternalEnumerator<BindingRestrictions.TestBuilder.AndNode>.get_Current
	|
	|-RVA: 0xF3E5D8 Offset: 0xF3E5D8 VA: 0xF3E5D8
	|-Array.InternalEnumerator<CalendricalCalculationsHelper.EphemerisCorrectionAlgorithmMap>.get_Current
	|
	|-RVA: 0xF3E610 Offset: 0xF3E610 VA: 0xF3E610
	|-Array.InternalEnumerator<InternalCodePageDataItem>.get_Current
	|
	|-RVA: 0xF3E648 Offset: 0xF3E648 VA: 0xF3E648
	|-Array.InternalEnumerator<InternalEncodingDataItem>.get_Current
	|
	|-RVA: 0xF3E680 Offset: 0xF3E680 VA: 0xF3E680
	|-Array.InternalEnumerator<TimeSpanParse.TimeSpanToken>.get_Current
	|
	|-RVA: 0xF3E6B8 Offset: 0xF3E6B8 VA: 0xF3E6B8
	|-Array.InternalEnumerator<UmAlQuraCalendar.DateMapping>.get_Current
	|
	|-RVA: 0xF3E6F0 Offset: 0xF3E6F0 VA: 0xF3E6F0
	|-Array.InternalEnumerator<Guid>.get_Current
	|
	|-RVA: 0xF3E728 Offset: 0xF3E728 VA: 0xF3E728
	|-Array.InternalEnumerator<ZipGenericExtraField>.get_Current
	|
	|-RVA: 0xF3E760 Offset: 0xF3E760 VA: 0xF3E760
	|-Array.InternalEnumerator<short>.get_Current
	|
	|-RVA: 0xF3E798 Offset: 0xF3E798 VA: 0xF3E798
	|-Array.InternalEnumerator<int>.get_Current
	|
	|-RVA: 0xF3E7D0 Offset: 0xF3E7D0 VA: 0xF3E7D0
	|-Array.InternalEnumerator<Int32Enum>.get_Current
	|
	|-RVA: 0xF3E808 Offset: 0xF3E808 VA: 0xF3E808
	|-Array.InternalEnumerator<long>.get_Current
	|
	|-RVA: 0xF3E840 Offset: 0xF3E840 VA: 0xF3E840
	|-Array.InternalEnumerator<IntPtr>.get_Current
	|
	|-RVA: 0xF3E878 Offset: 0xF3E878 VA: 0xF3E878
	|-Array.InternalEnumerator<InterpretedFrameInfo>.get_Current
	|
	|-RVA: 0xF3E8B0 Offset: 0xF3E8B0 VA: 0xF3E8B0
	|-Array.InternalEnumerator<LocalDefinition>.get_Current
	|
	|-RVA: 0xF3E8E8 Offset: 0xF3E8E8 VA: 0xF3E8E8
	|-Array.InternalEnumerator<RuntimeLabel>.get_Current
	|
	|-RVA: 0xF3E934 Offset: 0xF3E934 VA: 0xF3E934
	|-Array.InternalEnumerator<Set.Slot<LeagueWeekNumInfo>>.get_Current
	|
	|-RVA: 0xF3E96C Offset: 0xF3E96C VA: 0xF3E96C
	|-Array.InternalEnumerator<Set.Slot<char>>.get_Current
	|
	|-RVA: 0xF3E9B8 Offset: 0xF3E9B8 VA: 0xF3E9B8
	|-Array.InternalEnumerator<Set.Slot<int>>.get_Current
	|
	|-RVA: 0xF3EA04 Offset: 0xF3EA04 VA: 0xF3EA04
	|-Array.InternalEnumerator<Set.Slot<object>>.get_Current
	|
	|-RVA: 0xF3EA3C Offset: 0xF3EA3C VA: 0xF3EA3C
	|-Array.InternalEnumerator<CookieTokenizer.RecognizedAttribute>.get_Current
	|
	|-RVA: 0xF3EA74 Offset: 0xF3EA74 VA: 0xF3EA74
	|-Array.InternalEnumerator<HeaderVariantInfo>.get_Current
	|
	|-RVA: 0xF3EAAC Offset: 0xF3EAAC VA: 0xF3EAAC
	|-Array.InternalEnumerator<Socket.WSABUF>.get_Current
	|
	|-RVA: 0xF3EAE4 Offset: 0xF3EAE4 VA: 0xF3EAE4
	|-Array.InternalEnumerator<BigInteger>.get_Current
	|
	|-RVA: 0xF3EB1C Offset: 0xF3EB1C VA: 0xF3EB1C
	|-Array.InternalEnumerator<object>.get_Current
	|
	|-RVA: 0xF3EB54 Offset: 0xF3EB54 VA: 0xF3EB54
	|-Array.InternalEnumerator<ParameterizedStrings.FormatParam>.get_Current
	|
	|-RVA: 0xF3EB8C Offset: 0xF3EB8C VA: 0xF3EB8C
	|-Array.InternalEnumerator<CustomAttributeNamedArgument>.get_Current
	|
	|-RVA: 0xF3EBC4 Offset: 0xF3EBC4 VA: 0xF3EBC4
	|-Array.InternalEnumerator<CustomAttributeTypedArgument>.get_Current
	|
	|-RVA: 0xF358E8 Offset: 0xF358E8 VA: 0xF358E8
	|-Array.InternalEnumerator<ParameterModifier>.get_Current
	|
	|-RVA: 0xF35920 Offset: 0xF35920 VA: 0xF35920
	|-Array.InternalEnumerator<ResourceLocator>.get_Current
	|
	|-RVA: 0xF35958 Offset: 0xF35958 VA: 0xF35958
	|-Array.InternalEnumerator<Ephemeron>.get_Current
	|
	|-RVA: 0xF35990 Offset: 0xF35990 VA: 0xF35990
	|-Array.InternalEnumerator<GCHandle>.get_Current
	|
	|-RVA: 0xF359DC Offset: 0xF359DC VA: 0xF359DC
	|-Array.InternalEnumerator<HandleRef>.get_Current
	|
	|-RVA: 0xF35A14 Offset: 0xF35A14 VA: 0xF35A14
	|-Array.InternalEnumerator<sbyte>.get_Current
	|
	|-RVA: 0xF35A4C Offset: 0xF35A4C VA: 0xF35A4C
	|-Array.InternalEnumerator<X509ChainStatus>.get_Current
	|
	|-RVA: 0xF35A84 Offset: 0xF35A84 VA: 0xF35A84
	|-Array.InternalEnumerator<float>.get_Current
	|
	|-RVA: 0xF35ABC Offset: 0xF35ABC VA: 0xF35ABC
	|-Array.InternalEnumerator<RegexCharClass.LowerCaseMapping>.get_Current
	|
	|-RVA: 0xF35B08 Offset: 0xF35B08 VA: 0xF35B08
	|-Array.InternalEnumerator<CancellationTokenRegistration>.get_Current
	|
	|-RVA: 0xF35B40 Offset: 0xF35B40 VA: 0xF35B40
	|-Array.InternalEnumerator<TimeSpan>.get_Current
	|
	|-RVA: 0xF35B78 Offset: 0xF35B78 VA: 0xF35B78
	|-Array.InternalEnumerator<ushort>.get_Current
	|
	|-RVA: 0xF35BB0 Offset: 0xF35BB0 VA: 0xF35BB0
	|-Array.InternalEnumerator<UInt16Enum>.get_Current
	|
	|-RVA: 0xF35BE8 Offset: 0xF35BE8 VA: 0xF35BE8
	|-Array.InternalEnumerator<uint>.get_Current
	|
	|-RVA: 0xF35C20 Offset: 0xF35C20 VA: 0xF35C20
	|-Array.InternalEnumerator<UInt32Enum>.get_Current
	|
	|-RVA: 0xF35C58 Offset: 0xF35C58 VA: 0xF35C58
	|-Array.InternalEnumerator<ulong>.get_Current
	|
	|-RVA: 0xF35C90 Offset: 0xF35C90 VA: 0xF35C90
	|-Array.InternalEnumerator<ValueTuple<int, object>>.get_Current
	|
	|-RVA: 0xF35CC8 Offset: 0xF35CC8 VA: 0xF35CC8
	|-Array.InternalEnumerator<ValueTuple<object, int>>.get_Current
	|
	|-RVA: 0xF35D00 Offset: 0xF35D00 VA: 0xF35D00
	|-Array.InternalEnumerator<ValueTuple<object, ValueTuple<object, int>>>.get_Current
	|
	|-RVA: 0xF35D38 Offset: 0xF35D38 VA: 0xF35D38
	|-Array.InternalEnumerator<ValueTuple<float, object>>.get_Current
	|
	|-RVA: 0xF35D70 Offset: 0xF35D70 VA: 0xF35D70
	|-Array.InternalEnumerator<XHashtable.XHashtableState.Entry<object>>.get_Current
	|
	|-RVA: 0xF35DA8 Offset: 0xF35DA8 VA: 0xF35DA8
	|-Array.InternalEnumerator<FacetsChecker.FacetsCompiler.Map>.get_Current
	|
	|-RVA: 0xF35DE0 Offset: 0xF35DE0 VA: 0xF35DE0
	|-Array.InternalEnumerator<RangePositionInfo>.get_Current
	|
	|-RVA: 0xF35E18 Offset: 0xF35E18 VA: 0xF35E18
	|-Array.InternalEnumerator<SequenceNode.SequenceConstructPosContext>.get_Current
	|
	|-RVA: 0xF35E50 Offset: 0xF35E50 VA: 0xF35E50
	|-Array.InternalEnumerator<XmlSchemaObjectTable.XmlSchemaObjectEntry>.get_Current
	|
	|-RVA: 0xF35E88 Offset: 0xF35E88 VA: 0xF35E88
	|-Array.InternalEnumerator<XmlEventCache.XmlEvent>.get_Current
	|
	|-RVA: 0xF35EC0 Offset: 0xF35EC0 VA: 0xF35EC0
	|-Array.InternalEnumerator<XmlNamespaceManager.NamespaceDeclaration>.get_Current
	|
	|-RVA: 0xF35EF8 Offset: 0xF35EF8 VA: 0xF35EF8
	|-Array.InternalEnumerator<XmlNodeReaderNavigator.VirtualAttribute>.get_Current
	|
	|-RVA: 0xF35F30 Offset: 0xF35F30 VA: 0xF35F30
	|-Array.InternalEnumerator<XmlSqlBinaryReader.AttrInfo>.get_Current
	|
	|-RVA: 0xF35F68 Offset: 0xF35F68 VA: 0xF35F68
	|-Array.InternalEnumerator<XmlSqlBinaryReader.ElemInfo>.get_Current
	|
	|-RVA: 0xF35FA0 Offset: 0xF35FA0 VA: 0xF35FA0
	|-Array.InternalEnumerator<XmlSqlBinaryReader.QName>.get_Current
	|
	|-RVA: 0xF35FD8 Offset: 0xF35FD8 VA: 0xF35FD8
	|-Array.InternalEnumerator<XmlTextReaderImpl.ParsingState>.get_Current
	|
	|-RVA: 0xF36010 Offset: 0xF36010 VA: 0xF36010
	|-Array.InternalEnumerator<XmlTextWriter.Namespace>.get_Current
	|
	|-RVA: 0xF36048 Offset: 0xF36048 VA: 0xF36048
	|-Array.InternalEnumerator<XmlTextWriter.TagInfo>.get_Current
	|
	|-RVA: 0xF36080 Offset: 0xF36080 VA: 0xF36080
	|-Array.InternalEnumerator<XmlWellFormedWriter.AttrName>.get_Current
	|
	|-RVA: 0xF360B8 Offset: 0xF360B8 VA: 0xF360B8
	|-Array.InternalEnumerator<XmlWellFormedWriter.ElementScope>.get_Current
	|
	|-RVA: 0xF360F0 Offset: 0xF360F0 VA: 0xF360F0
	|-Array.InternalEnumerator<XmlWellFormedWriter.Namespace>.get_Current
	|
	|-RVA: 0xF36128 Offset: 0xF36128 VA: 0xF36128
	|-Array.InternalEnumerator<MaterialReference>.get_Current
	|
	|-RVA: 0xF36160 Offset: 0xF36160 VA: 0xF36160
	|-Array.InternalEnumerator<RichTextTagAttribute>.get_Current
	|
	|-RVA: 0xF36198 Offset: 0xF36198 VA: 0xF36198
	|-Array.InternalEnumerator<TexturePacker.SpriteData>.get_Current
	|
	|-RVA: 0xF361D0 Offset: 0xF361D0 VA: 0xF361D0
	|-Array.InternalEnumerator<TMP_CharacterInfo>.get_Current
	|
	|-RVA: 0xF36208 Offset: 0xF36208 VA: 0xF36208
	|-Array.InternalEnumerator<TMP_FontWeightPair>.get_Current
	|
	|-RVA: 0xF36240 Offset: 0xF36240 VA: 0xF36240
	|-Array.InternalEnumerator<TMP_LineInfo>.get_Current
	|
	|-RVA: 0xF36278 Offset: 0xF36278 VA: 0xF36278
	|-Array.InternalEnumerator<TMP_LinkInfo>.get_Current
	|
	|-RVA: 0xF362B0 Offset: 0xF362B0 VA: 0xF362B0
	|-Array.InternalEnumerator<TMP_MeshInfo>.get_Current
	|
	|-RVA: 0xF362E8 Offset: 0xF362E8 VA: 0xF362E8
	|-Array.InternalEnumerator<TMP_PageInfo>.get_Current
	|
	|-RVA: 0xF36320 Offset: 0xF36320 VA: 0xF36320
	|-Array.InternalEnumerator<TMP_Text.UnicodeChar>.get_Current
	|
	|-RVA: 0xF3636C Offset: 0xF3636C VA: 0xF3636C
	|-Array.InternalEnumerator<TMP_WordInfo>.get_Current
	|
	|-RVA: 0xF363A4 Offset: 0xF363A4 VA: 0xF363A4
	|-Array.InternalEnumerator<MoreButton.PopupMenuItem>.get_Current
	|
	|-RVA: 0xF363DC Offset: 0xF363DC VA: 0xF363DC
	|-Array.InternalEnumerator<Settings.NotificationProfile>.get_Current
	|
	|-RVA: 0xF36414 Offset: 0xF36414 VA: 0xF36414
	|-Array.InternalEnumerator<AnimatorClipInfo>.get_Current
	|
	|-RVA: 0xF3644C Offset: 0xF3644C VA: 0xF3644C
	|-Array.InternalEnumerator<BeforeRenderHelper.OrderBlock>.get_Current
	|
	|-RVA: 0xF36484 Offset: 0xF36484 VA: 0xF36484
	|-Array.InternalEnumerator<BoneWeight>.get_Current
	|
	|-RVA: 0xF364BC Offset: 0xF364BC VA: 0xF364BC
	|-Array.InternalEnumerator<BoundingSphere>.get_Current
	|
	|-RVA: 0xF364F4 Offset: 0xF364F4 VA: 0xF364F4
	|-Array.InternalEnumerator<Color32>.get_Current
	|
	|-RVA: 0xF36540 Offset: 0xF36540 VA: 0xF36540
	|-Array.InternalEnumerator<Color>.get_Current
	|
	|-RVA: 0xF36578 Offset: 0xF36578 VA: 0xF36578
	|-Array.InternalEnumerator<CombineInstance>.get_Current
	|
	|-RVA: 0xF365B0 Offset: 0xF365B0 VA: 0xF365B0
	|-Array.InternalEnumerator<ContactPoint2D>.get_Current
	|
	|-RVA: 0xF365E8 Offset: 0xF365E8 VA: 0xF365E8
	|-Array.InternalEnumerator<ContactPoint>.get_Current
	|
	|-RVA: 0xF36620 Offset: 0xF36620 VA: 0xF36620
	|-Array.InternalEnumerator<RaycastResult>.get_Current
	|
	|-RVA: 0xF36658 Offset: 0xF36658 VA: 0xF36658
	|-Array.InternalEnumerator<LightDataGI>.get_Current
	|
	|-RVA: 0xF36690 Offset: 0xF36690 VA: 0xF36690
	|-Array.InternalEnumerator<RenderGraphMutableResource>.get_Current
	|
	|-RVA: 0xF366DC Offset: 0xF366DC VA: 0xF366DC
	|-Array.InternalEnumerator<RenderGraphResource>.get_Current
	|
	|-RVA: 0xF36714 Offset: 0xF36714 VA: 0xF36714
	|-Array.InternalEnumerator<RenderGraphResourceRegistry.RendererListResource>.get_Current
	|
	|-RVA: 0xF3674C Offset: 0xF3674C VA: 0xF3674C
	|-Array.InternalEnumerator<RenderGraphResourceRegistry.TextureResource>.get_Current
	|
	|-RVA: 0xF36784 Offset: 0xF36784 VA: 0xF36784
	|-Array.InternalEnumerator<ContourVertex>.get_Current
	|
	|-RVA: 0xF367BC Offset: 0xF367BC VA: 0xF367BC
	|-Array.InternalEnumerator<Light2DBlendStyle>.get_Current
	|
	|-RVA: 0xF367F4 Offset: 0xF367F4 VA: 0xF367F4
	|-Array.InternalEnumerator<ShadowUtility.Edge>.get_Current
	|
	|-RVA: 0xF3682C Offset: 0xF3682C VA: 0xF3682C
	|-Array.InternalEnumerator<TerrainUtility.TerrainMap.TileCoord>.get_Current
	|
	|-RVA: 0xF36864 Offset: 0xF36864 VA: 0xF36864
	|-Array.InternalEnumerator<GradientAlphaKey>.get_Current
	|
	|-RVA: 0xF3689C Offset: 0xF3689C VA: 0xF3689C
	|-Array.InternalEnumerator<GradientColorKey>.get_Current
	|
	|-RVA: 0xF368D4 Offset: 0xF368D4 VA: 0xF368D4
	|-Array.InternalEnumerator<Keyframe>.get_Current
	|
	|-RVA: 0xF3690C Offset: 0xF3690C VA: 0xF3690C
	|-Array.InternalEnumerator<LayerMask>.get_Current
	|
	|-RVA: 0xF36958 Offset: 0xF36958 VA: 0xF36958
	|-Array.InternalEnumerator<PlayerLoopSystem>.get_Current
	|
	|-RVA: 0xF36990 Offset: 0xF36990 VA: 0xF36990
	|-Array.InternalEnumerator<Matrix4x4>.get_Current
	|
	|-RVA: 0xF369C8 Offset: 0xF369C8 VA: 0xF369C8
	|-Array.InternalEnumerator<ParticleSystem.Particle>.get_Current
	|
	|-RVA: 0xF36A00 Offset: 0xF36A00 VA: 0xF36A00
	|-Array.InternalEnumerator<Plane>.get_Current
	|
	|-RVA: 0xF36A38 Offset: 0xF36A38 VA: 0xF36A38
	|-Array.InternalEnumerator<Playable>.get_Current
	|
	|-RVA: 0xF36A70 Offset: 0xF36A70 VA: 0xF36A70
	|-Array.InternalEnumerator<PlayableBinding>.get_Current
	|
	|-RVA: 0xF36AA8 Offset: 0xF36AA8 VA: 0xF36AA8
	|-Array.InternalEnumerator<Quaternion>.get_Current
	|
	|-RVA: 0xF36AE0 Offset: 0xF36AE0 VA: 0xF36AE0
	|-Array.InternalEnumerator<RaycastHit2D>.get_Current
	|
	|-RVA: 0xF36B18 Offset: 0xF36B18 VA: 0xF36B18
	|-Array.InternalEnumerator<RaycastHit>.get_Current
	|
	|-RVA: 0xF36B50 Offset: 0xF36B50 VA: 0xF36B50
	|-Array.InternalEnumerator<BatchVisibility>.get_Current
	|
	|-RVA: 0xF36B9C Offset: 0xF36B9C VA: 0xF36B9C
	|-Array.InternalEnumerator<RenderTargetIdentifier>.get_Current
	|
	|-RVA: 0xF36BD4 Offset: 0xF36BD4 VA: 0xF36BD4
	|-Array.InternalEnumerator<ShaderKeyword>.get_Current
	|
	|-RVA: 0xF36C20 Offset: 0xF36C20 VA: 0xF36C20
	|-Array.InternalEnumerator<ShaderTagId>.get_Current
	|
	|-RVA: 0xF36C6C Offset: 0xF36C6C VA: 0xF36C6C
	|-Array.InternalEnumerator<RenderTargetHandle>.get_Current
	|
	|-RVA: 0xF36CB8 Offset: 0xF36CB8 VA: 0xF36CB8
	|-Array.InternalEnumerator<ShaderInput.LightData>.get_Current
	|
	|-RVA: 0xF36CF0 Offset: 0xF36CF0 VA: 0xF36CF0
	|-Array.InternalEnumerator<ShaderInput.ShadowData>.get_Current
	|
	|-RVA: 0xF36D28 Offset: 0xF36D28 VA: 0xF36D28
	|-Array.InternalEnumerator<ShadowSliceData>.get_Current
	|
	|-RVA: 0xF36D60 Offset: 0xF36D60 VA: 0xF36D60
	|-Array.InternalEnumerator<VisibleLight>.get_Current
	|
	|-RVA: 0xF36D98 Offset: 0xF36D98 VA: 0xF36D98
	|-Array.InternalEnumerator<SendMouseEvents.HitInfo>.get_Current
	|
	|-RVA: 0xF36DD0 Offset: 0xF36DD0 VA: 0xF36DD0
	|-Array.InternalEnumerator<SortingLayer>.get_Current
	|
	|-RVA: 0xF36E1C Offset: 0xF36E1C VA: 0xF36E1C
	|-Array.InternalEnumerator<GlyphRect>.get_Current
	|
	|-RVA: 0xF36E54 Offset: 0xF36E54 VA: 0xF36E54
	|-Array.InternalEnumerator<GlyphMarshallingStruct>.get_Current
	|
	|-RVA: 0xF36E8C Offset: 0xF36E8C VA: 0xF36E8C
	|-Array.InternalEnumerator<GlyphPairAdjustmentRecord>.get_Current
	|
	|-RVA: 0xF36EC4 Offset: 0xF36EC4 VA: 0xF36EC4
	|-Array.InternalEnumerator<AnimationOutputWeightProcessor.WeightInfo>.get_Current
	|
	|-RVA: 0xF36EFC Offset: 0xF36EFC VA: 0xF36EFC
	|-Array.InternalEnumerator<IntervalTreeNode>.get_Current
	|
	|-RVA: 0xF36F34 Offset: 0xF36F34 VA: 0xF36F34
	|-Array.InternalEnumerator<IntervalTree.Entry<object>>.get_Current
	|
	|-RVA: 0xF36F6C Offset: 0xF36F6C VA: 0xF36F6C
	|-Array.InternalEnumerator<TimeNotificationBehaviour.NotificationEntry>.get_Current
	|
	|-RVA: 0xF36FA4 Offset: 0xF36FA4 VA: 0xF36FA4
	|-Array.InternalEnumerator<Touch>.get_Current
	|
	|-RVA: 0xF36FDC Offset: 0xF36FDC VA: 0xF36FDC
	|-Array.InternalEnumerator<ColorBlock>.get_Current
	|
	|-RVA: 0xF37014 Offset: 0xF37014 VA: 0xF37014
	|-Array.InternalEnumerator<Navigation>.get_Current
	|
	|-RVA: 0xF3704C Offset: 0xF3704C VA: 0xF3704C
	|-Array.InternalEnumerator<SpriteState>.get_Current
	|
	|-RVA: 0xF37084 Offset: 0xF37084 VA: 0xF37084
	|-Array.InternalEnumerator<UICharInfo>.get_Current
	|
	|-RVA: 0xF370BC Offset: 0xF370BC VA: 0xF370BC
	|-Array.InternalEnumerator<UILineInfo>.get_Current
	|
	|-RVA: 0xF370F4 Offset: 0xF370F4 VA: 0xF370F4
	|-Array.InternalEnumerator<UIVertex>.get_Current
	|
	|-RVA: 0xF3712C Offset: 0xF3712C VA: 0xF3712C
	|-Array.InternalEnumerator<UnitySynchronizationContext.WorkRequest>.get_Current
	|
	|-RVA: 0xF37164 Offset: 0xF37164 VA: 0xF37164
	|-Array.InternalEnumerator<Vector2>.get_Current
	|
	|-RVA: 0xF5E414 Offset: 0xF5E414 VA: 0xF5E414
	|-Array.InternalEnumerator<Vector2Int>.get_Current
	|
	|-RVA: 0xF5E44C Offset: 0xF5E44C VA: 0xF5E44C
	|-Array.InternalEnumerator<Vector3>.get_Current
	|
	|-RVA: 0xF5E484 Offset: 0xF5E484 VA: 0xF5E484
	|-Array.InternalEnumerator<Vector3Int>.get_Current
	|
	|-RVA: 0xF5E4D0 Offset: 0xF5E4D0 VA: 0xF5E4D0
	|-Array.InternalEnumerator<Vector4>.get_Current
	|
	|-RVA: 0xF5E508 Offset: 0xF5E508 VA: 0xF5E508
	|-Array.InternalEnumerator<jvalue>.get_Current
	|
	|-RVA: 0xF5E540 Offset: 0xF5E540 VA: 0xF5E540
	|-Array.InternalEnumerator<paragraph>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF3AD3C Offset: 0xF3AD3C VA: 0xF3AD3C
	|-Array.InternalEnumerator<BidStackData>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3AD74 Offset: 0xF3AD74 VA: 0xF3AD74
	|-Array.InternalEnumerator<ButtonInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3ADAC Offset: 0xF3ADAC VA: 0xF3ADAC
	|-Array.InternalEnumerator<CandleChartData.CandleValue>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3ADE4 Offset: 0xF3ADE4 VA: 0xF3ADE4
	|-Array.InternalEnumerator<ChartSparseDataSource.KeyElement>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3AE1C Offset: 0xF3AE1C VA: 0xF3AE1C
	|-Array.InternalEnumerator<ChartItemIndex>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3AE54 Offset: 0xF3AE54 VA: 0xF3AE54
	|-Array.InternalEnumerator<DoubleVector2>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3AE8C Offset: 0xF3AE8C VA: 0xF3AE8C
	|-Array.InternalEnumerator<DoubleVector3>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3AEC4 Offset: 0xF3AEC4 VA: 0xF3AEC4
	|-Array.InternalEnumerator<MixedSeriesGenericValue>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3AEFC Offset: 0xF3AEFC VA: 0xF3AEFC
	|-Array.InternalEnumerator<ChosenLeague.ClubValue>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3AF34 Offset: 0xF3AF34 VA: 0xF3AF34
	|-Array.InternalEnumerator<CameraState.CustomBlendable>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3AF6C Offset: 0xF3AF6C VA: 0xF3AF6C
	|-Array.InternalEnumerator<CinemachineBlendListCamera.Instruction>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3AFA4 Offset: 0xF3AFA4 VA: 0xF3AFA4
	|-Array.InternalEnumerator<CinemachineBlenderSettings.CustomBlend>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3AFDC Offset: 0xF3AFDC VA: 0xF3AFDC
	|-Array.InternalEnumerator<CinemachineClearShot.Pair>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B014 Offset: 0xF3B014 VA: 0xF3B014
	|-Array.InternalEnumerator<CinemachineFreeLook.Orbit>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B04C Offset: 0xF3B04C VA: 0xF3B04C
	|-Array.InternalEnumerator<CinemachinePath.Waypoint>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B084 Offset: 0xF3B084 VA: 0xF3B084
	|-Array.InternalEnumerator<CinemachineSmoothPath.Waypoint>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B0BC Offset: 0xF3B0BC VA: 0xF3B0BC
	|-Array.InternalEnumerator<CinemachineStateDrivenCamera.HashPair>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B0F4 Offset: 0xF3B0F4 VA: 0xF3B0F4
	|-Array.InternalEnumerator<CinemachineStateDrivenCamera.Instruction>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B12C Offset: 0xF3B12C VA: 0xF3B12C
	|-Array.InternalEnumerator<CinemachineStateDrivenCamera.ParentHash>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B164 Offset: 0xF3B164 VA: 0xF3B164
	|-Array.InternalEnumerator<CinemachineTargetGroup.Target>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B19C Offset: 0xF3B19C VA: 0xF3B19C
	|-Array.InternalEnumerator<NoiseSettings.TransformNoiseParams>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B1D4 Offset: 0xF3B1D4 VA: 0xF3B1D4
	|-Array.InternalEnumerator<HeadingTracker.Item>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B20C Offset: 0xF3B20C VA: 0xF3B20C
	|-Array.InternalEnumerator<CompStatsInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B258 Offset: 0xF3B258 VA: 0xF3B258
	|-Array.InternalEnumerator<CupTeamsInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B290 Offset: 0xF3B290 VA: 0xF3B290
	|-Array.InternalEnumerator<CupWeekNumInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B2C8 Offset: 0xF3B2C8 VA: 0xF3B2C8
	|-Array.InternalEnumerator<ES2Header>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B300 Offset: 0xF3B300 VA: 0xF3B300
	|-Array.InternalEnumerator<ES2Tag>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B338 Offset: 0xF3B338 VA: 0xF3B338
	|-Array.InternalEnumerator<FacilityBuilding.Paths>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B370 Offset: 0xF3B370 VA: 0xF3B370
	|-Array.InternalEnumerator<GifFrames.Frame>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B3A8 Offset: 0xF3B3A8 VA: 0xF3B3A8
	|-Array.InternalEnumerator<GifFrames.TextureColors>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B3E0 Offset: 0xF3B3E0 VA: 0xF3B3E0
	|-Array.InternalEnumerator<GifImageDesc>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B418 Offset: 0xF3B418 VA: 0xF3B418
	|-Array.InternalEnumerator<GraphPreset.BarChartColour>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B450 Offset: 0xF3B450 VA: 0xF3B450
	|-Array.InternalEnumerator<GraphPreset.LineGraphColour>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B488 Offset: 0xF3B488 VA: 0xF3B488
	|-Array.InternalEnumerator<GraphPreset.PieChartColour>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B4C0 Offset: 0xF3B4C0 VA: 0xF3B4C0
	|-Array.InternalEnumerator<GraphPreset.RadarChartColour>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B4F8 Offset: 0xF3B4F8 VA: 0xF3B4F8
	|-Array.InternalEnumerator<GraphVisualData.LineGraphData>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B530 Offset: 0xF3B530 VA: 0xF3B530
	|-Array.InternalEnumerator<LeagueWeekNumInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B568 Offset: 0xF3B568 VA: 0xF3B568
	|-Array.InternalEnumerator<XPathNode>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B5A0 Offset: 0xF3B5A0 VA: 0xF3B5A0
	|-Array.InternalEnumerator<XPathNodeRef>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B5D8 Offset: 0xF3B5D8 VA: 0xF3B5D8
	|-Array.InternalEnumerator<ArgumentObject>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B610 Offset: 0xF3B610 VA: 0xF3B610
	|-Array.InternalEnumerator<BSYMMGR.TypeArrayKey>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B648 Offset: 0xF3B648 VA: 0xF3B648
	|-Array.InternalEnumerator<ConstVal>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B680 Offset: 0xF3B680 VA: 0xF3B680
	|-Array.InternalEnumerator<KeyPair<object, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B6B8 Offset: 0xF3B6B8 VA: 0xF3B6B8
	|-Array.InternalEnumerator<CodePointIndexer.TableRange>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B6F0 Offset: 0xF3B6F0 VA: 0xF3B6F0
	|-Array.InternalEnumerator<JsonPosition>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B728 Offset: 0xF3B728 VA: 0xF3B728
	|-Array.InternalEnumerator<StructMultiKey<object, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B760 Offset: 0xF3B760 VA: 0xF3B760
	|-Array.InternalEnumerator<Aabb>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B798 Offset: 0xF3B798 VA: 0xF3B798
	|-Array.InternalEnumerator<AffineTransform>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B7D0 Offset: 0xF3B7D0 VA: 0xF3B7D0
	|-Array.InternalEnumerator<BIHNode>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B808 Offset: 0xF3B808 VA: 0xF3B808
	|-Array.InternalEnumerator<CellSpan>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B840 Offset: 0xF3B840 VA: 0xF3B840
	|-Array.InternalEnumerator<ColliderRigidbody>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B878 Offset: 0xF3B878 VA: 0xF3B878
	|-Array.InternalEnumerator<ColliderShape>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B8B0 Offset: 0xF3B8B0 VA: 0xF3B8B0
	|-Array.InternalEnumerator<CollisionMaterial>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B8E8 Offset: 0xF3B8E8 VA: 0xF3B8E8
	|-Array.InternalEnumerator<DFNode>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B920 Offset: 0xF3B920 VA: 0xF3B920
	|-Array.InternalEnumerator<DistanceFieldHeader>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B958 Offset: 0xF3B958 VA: 0xF3B958
	|-Array.InternalEnumerator<Edge>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B990 Offset: 0xF3B990 VA: 0xF3B990
	|-Array.InternalEnumerator<EdgeMeshHeader>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3B9C8 Offset: 0xF3B9C8 VA: 0xF3B9C8
	|-Array.InternalEnumerator<HalfEdgeMesh.Face>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3BA00 Offset: 0xF3BA00 VA: 0xF3BA00
	|-Array.InternalEnumerator<HalfEdgeMesh.HalfEdge>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3BA38 Offset: 0xF3BA38 VA: 0xF3BA38
	|-Array.InternalEnumerator<HalfEdgeMesh.Vertex>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3BA70 Offset: 0xF3BA70 VA: 0xF3BA70
	|-Array.InternalEnumerator<HeightFieldHeader>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3BAA8 Offset: 0xF3BAA8 VA: 0xF3BAA8
	|-Array.InternalEnumerator<StructuralConstraint>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3BAE0 Offset: 0xF3BAE0 VA: 0xF3BAE0
	|-Array.InternalEnumerator<Triangle>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3BB18 Offset: 0xF3BB18 VA: 0xF3BB18
	|-Array.InternalEnumerator<TriangleMeshHeader>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3BB50 Offset: 0xF3BB50 VA: 0xF3BB50
	|-Array.InternalEnumerator<VInt4>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3BB88 Offset: 0xF3BB88 VA: 0xF3BB88
	|-Array.InternalEnumerator<Oni.Contact>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3BBC0 Offset: 0xF3BBC0 VA: 0xF3BBC0
	|-Array.InternalEnumerator<Oni.ProfileInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3EC04 Offset: 0xF3EC04 VA: 0xF3EC04
	|-Array.InternalEnumerator<PlayerConcernDebug.ClubConcernCount>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3EC3C Offset: 0xF3EC3C VA: 0xF3EC3C
	|-Array.InternalEnumerator<AnimationWarping.Warp>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3EC74 Offset: 0xF3EC74 VA: 0xF3EC74
	|-Array.InternalEnumerator<GrounderQuadruped.Foot>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3ECAC Offset: 0xF3ECAC VA: 0xF3ECAC
	|-Array.InternalEnumerator<IKSolverLimb.AxisDirection>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3ECE4 Offset: 0xF3ECE4 VA: 0xF3ECE4
	|-Array.InternalEnumerator<RuntimeErrorHandler.Log>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3ED1C Offset: 0xF3ED1C VA: 0xF3ED1C
	|-Array.InternalEnumerator<SQLiteConnection.IndexInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3ED54 Offset: 0xF3ED54 VA: 0xF3ED54
	|-Array.InternalEnumerator<SQLiteConnection.IndexedColumn>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3ED8C Offset: 0xF3ED8C VA: 0xF3ED8C
	|-Array.InternalEnumerator<ArraySegment<byte>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3EDC4 Offset: 0xF3EDC4 VA: 0xF3EDC4
	|-Array.InternalEnumerator<bool>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3EDFC Offset: 0xF3EDFC VA: 0xF3EDFC
	|-Array.InternalEnumerator<byte>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3EE34 Offset: 0xF3EE34 VA: 0xF3EE34
	|-Array.InternalEnumerator<ByteEnum>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3EE6C Offset: 0xF3EE6C VA: 0xF3EE6C
	|-Array.InternalEnumerator<char>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3EEA4 Offset: 0xF3EEA4 VA: 0xF3EEA4
	|-Array.InternalEnumerator<DictionaryEntry>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3EEDC Offset: 0xF3EEDC VA: 0xF3EEDC
	|-Array.InternalEnumerator<Dictionary.Entry<ChartSparseDataSource.KeyElement, double>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3EF14 Offset: 0xF3EF14 VA: 0xF3EF14
	|-Array.InternalEnumerator<Dictionary.Entry<ChartItemIndex, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3EF4C Offset: 0xF3EF4C VA: 0xF3EF4C
	|-Array.InternalEnumerator<Dictionary.Entry<DoubleVector3, KeyValuePair<object, object>>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3EF84 Offset: 0xF3EF84 VA: 0xF3EF84
	|-Array.InternalEnumerator<Dictionary.Entry<CompStatsInfo, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3EFBC Offset: 0xF3EFBC VA: 0xF3EFBC
	|-Array.InternalEnumerator<Dictionary.Entry<XPathNodeRef, XPathNodeRef>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3EFF4 Offset: 0xF3EFF4 VA: 0xF3EFF4
	|-Array.InternalEnumerator<Dictionary.Entry<BSYMMGR.TypeArrayKey, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F02C Offset: 0xF3F02C VA: 0xF3F02C
	|-Array.InternalEnumerator<Dictionary.Entry<KeyPair<object, object>, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F064 Offset: 0xF3F064 VA: 0xF3F064
	|-Array.InternalEnumerator<Dictionary.Entry<byte, CupWeekNumInfo>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F0B0 Offset: 0xF3F0B0 VA: 0xF3F0B0
	|-Array.InternalEnumerator<Dictionary.Entry<byte, bool>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F0FC Offset: 0xF3F0FC VA: 0xF3F0FC
	|-Array.InternalEnumerator<Dictionary.Entry<byte, byte>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F134 Offset: 0xF3F134 VA: 0xF3F134
	|-Array.InternalEnumerator<Dictionary.Entry<byte, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F16C Offset: 0xF3F16C VA: 0xF3F16C
	|-Array.InternalEnumerator<Dictionary.Entry<byte, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F1A4 Offset: 0xF3F1A4 VA: 0xF3F1A4
	|-Array.InternalEnumerator<Dictionary.Entry<byte, float>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F1DC Offset: 0xF3F1DC VA: 0xF3F1DC
	|-Array.InternalEnumerator<Dictionary.Entry<KeyValuePair<object, object>, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F214 Offset: 0xF3F214 VA: 0xF3F214
	|-Array.InternalEnumerator<Dictionary.Entry<DateTime, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F24C Offset: 0xF3F24C VA: 0xF3F24C
	|-Array.InternalEnumerator<Dictionary.Entry<double, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F284 Offset: 0xF3F284 VA: 0xF3F284
	|-Array.InternalEnumerator<Dictionary.Entry<Guid, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F2D0 Offset: 0xF3F2D0 VA: 0xF3F2D0
	|-Array.InternalEnumerator<Dictionary.Entry<short, byte>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F308 Offset: 0xF3F308 VA: 0xF3F308
	|-Array.InternalEnumerator<Dictionary.Entry<short, DateTime>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F340 Offset: 0xF3F340 VA: 0xF3F340
	|-Array.InternalEnumerator<Dictionary.Entry<short, double>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F38C Offset: 0xF3F38C VA: 0xF3F38C
	|-Array.InternalEnumerator<Dictionary.Entry<short, short>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F3C4 Offset: 0xF3F3C4 VA: 0xF3F3C4
	|-Array.InternalEnumerator<Dictionary.Entry<short, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F3FC Offset: 0xF3F3FC VA: 0xF3F3FC
	|-Array.InternalEnumerator<Dictionary.Entry<short, float>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F434 Offset: 0xF3F434 VA: 0xF3F434
	|-Array.InternalEnumerator<Dictionary.Entry<int, bool>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F46C Offset: 0xF3F46C VA: 0xF3F46C
	|-Array.InternalEnumerator<Dictionary.Entry<int, byte>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F4A4 Offset: 0xF3F4A4 VA: 0xF3F4A4
	|-Array.InternalEnumerator<Dictionary.Entry<int, char>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F4DC Offset: 0xF3F4DC VA: 0xF3F4DC
	|-Array.InternalEnumerator<Dictionary.Entry<int, KeyValuePair<object, float>>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F514 Offset: 0xF3F514 VA: 0xF3F514
	|-Array.InternalEnumerator<Dictionary.Entry<int, DateTime>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F54C Offset: 0xF3F54C VA: 0xF3F54C
	|-Array.InternalEnumerator<Dictionary.Entry<int, double>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F584 Offset: 0xF3F584 VA: 0xF3F584
	|-Array.InternalEnumerator<Dictionary.Entry<int, short>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F5BC Offset: 0xF3F5BC VA: 0xF3F5BC
	|-Array.InternalEnumerator<Dictionary.Entry<int, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F5F4 Offset: 0xF3F5F4 VA: 0xF3F5F4
	|-Array.InternalEnumerator<Dictionary.Entry<int, Int32Enum>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F62C Offset: 0xF3F62C VA: 0xF3F62C
	|-Array.InternalEnumerator<Dictionary.Entry<int, long>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F664 Offset: 0xF3F664 VA: 0xF3F664
	|-Array.InternalEnumerator<Dictionary.Entry<int, IntPtr>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F69C Offset: 0xF3F69C VA: 0xF3F69C
	|-Array.InternalEnumerator<Dictionary.Entry<int, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F6D4 Offset: 0xF3F6D4 VA: 0xF3F6D4
	|-Array.InternalEnumerator<Dictionary.Entry<int, float>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F70C Offset: 0xF3F70C VA: 0xF3F70C
	|-Array.InternalEnumerator<Dictionary.Entry<int, Vector3>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F744 Offset: 0xF3F744 VA: 0xF3F744
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, bool>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F77C Offset: 0xF3F77C VA: 0xF3F77C
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, double>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F7B4 Offset: 0xF3F7B4 VA: 0xF3F7B4
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F7EC Offset: 0xF3F7EC VA: 0xF3F7EC
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, Int32Enum>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F824 Offset: 0xF3F824 VA: 0xF3F824
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F85C Offset: 0xF3F85C VA: 0xF3F85C
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, float>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F894 Offset: 0xF3F894 VA: 0xF3F894
	|-Array.InternalEnumerator<Dictionary.Entry<long, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F8CC Offset: 0xF3F8CC VA: 0xF3F8CC
	|-Array.InternalEnumerator<Dictionary.Entry<IntPtr, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F904 Offset: 0xF3F904 VA: 0xF3F904
	|-Array.InternalEnumerator<Dictionary.Entry<object, ES2Header>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F93C Offset: 0xF3F93C VA: 0xF3F93C
	|-Array.InternalEnumerator<Dictionary.Entry<object, ES2Tag>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F974 Offset: 0xF3F974 VA: 0xF3F974
	|-Array.InternalEnumerator<Dictionary.Entry<object, XPathNodeRef>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F9AC Offset: 0xF3F9AC VA: 0xF3F9AC
	|-Array.InternalEnumerator<Dictionary.Entry<object, SQLiteConnection.IndexInfo>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3F9E4 Offset: 0xF3F9E4 VA: 0xF3F9E4
	|-Array.InternalEnumerator<Dictionary.Entry<object, bool>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3FA1C Offset: 0xF3FA1C VA: 0xF3FA1C
	|-Array.InternalEnumerator<Dictionary.Entry<object, byte>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3FA54 Offset: 0xF3FA54 VA: 0xF3FA54
	|-Array.InternalEnumerator<Dictionary.Entry<object, Decimal>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3FA8C Offset: 0xF3FA8C VA: 0xF3FA8C
	|-Array.InternalEnumerator<Dictionary.Entry<object, double>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3FAC4 Offset: 0xF3FAC4 VA: 0xF3FAC4
	|-Array.InternalEnumerator<Dictionary.Entry<object, short>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3FAFC Offset: 0xF3FAFC VA: 0xF3FAFC
	|-Array.InternalEnumerator<Dictionary.Entry<object, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3FB34 Offset: 0xF3FB34 VA: 0xF3FB34
	|-Array.InternalEnumerator<Dictionary.Entry<object, Int32Enum>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3FB6C Offset: 0xF3FB6C VA: 0xF3FB6C
	|-Array.InternalEnumerator<Dictionary.Entry<object, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3FBA4 Offset: 0xF3FBA4 VA: 0xF3FBA4
	|-Array.InternalEnumerator<Dictionary.Entry<object, ResourceLocator>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3FBDC Offset: 0xF3FBDC VA: 0xF3FBDC
	|-Array.InternalEnumerator<Dictionary.Entry<object, float>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3FC14 Offset: 0xF3FC14 VA: 0xF3FC14
	|-Array.InternalEnumerator<Dictionary.Entry<object, uint>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3FC4C Offset: 0xF3FC4C VA: 0xF3FC4C
	|-Array.InternalEnumerator<Dictionary.Entry<object, UInt32Enum>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3FC84 Offset: 0xF3FC84 VA: 0xF3FC84
	|-Array.InternalEnumerator<Dictionary.Entry<object, Playable>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3FCBC Offset: 0xF3FCBC VA: 0xF3FCBC
	|-Array.InternalEnumerator<Dictionary.Entry<HandleRef, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3FCF4 Offset: 0xF3FCF4 VA: 0xF3FCF4
	|-Array.InternalEnumerator<Dictionary.Entry<float, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3FD2C Offset: 0xF3FD2C VA: 0xF3FD2C
	|-Array.InternalEnumerator<Dictionary.Entry<uint, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3FD64 Offset: 0xF3FD64 VA: 0xF3FD64
	|-Array.InternalEnumerator<Dictionary.Entry<uint, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3FD9C Offset: 0xF3FD9C VA: 0xF3FD9C
	|-Array.InternalEnumerator<Dictionary.Entry<ValueTuple<object, int>, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3FDD4 Offset: 0xF3FDD4 VA: 0xF3FDD4
	|-Array.InternalEnumerator<Dictionary.Entry<TerrainUtility.TerrainMap.TileCoord, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3FE0C Offset: 0xF3FE0C VA: 0xF3FE0C
	|-Array.InternalEnumerator<Dictionary.Entry<Vector2Int, HalfEdgeMesh.HalfEdge>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3FE44 Offset: 0xF3FE44 VA: 0xF3FE44
	|-Array.InternalEnumerator<Dictionary.Entry<Vector3, HalfEdgeMesh.Vertex>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3FE7C Offset: 0xF3FE7C VA: 0xF3FE7C
	|-Array.InternalEnumerator<Dictionary.Entry<Vector3, Vector3>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3FEC8 Offset: 0xF3FEC8 VA: 0xF3FEC8
	|-Array.InternalEnumerator<HashSet.Slot<int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3FF14 Offset: 0xF3FF14 VA: 0xF3FF14
	|-Array.InternalEnumerator<HashSet.Slot<Int32Enum>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3FF4C Offset: 0xF3FF4C VA: 0xF3FF4C
	|-Array.InternalEnumerator<HashSet.Slot<object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3FF84 Offset: 0xF3FF84 VA: 0xF3FF84
	|-Array.InternalEnumerator<KeyValuePair<ChartSparseDataSource.KeyElement, double>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3FFBC Offset: 0xF3FFBC VA: 0xF3FFBC
	|-Array.InternalEnumerator<KeyValuePair<ChartItemIndex, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3FFF4 Offset: 0xF3FFF4 VA: 0xF3FFF4
	|-Array.InternalEnumerator<KeyValuePair<DoubleVector3, KeyValuePair<object, object>>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF4002C Offset: 0xF4002C VA: 0xF4002C
	|-Array.InternalEnumerator<KeyValuePair<CompStatsInfo, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF40064 Offset: 0xF40064 VA: 0xF40064
	|-Array.InternalEnumerator<KeyValuePair<XPathNodeRef, XPathNodeRef>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF4009C Offset: 0xF4009C VA: 0xF4009C
	|-Array.InternalEnumerator<KeyValuePair<BSYMMGR.TypeArrayKey, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF400D4 Offset: 0xF400D4 VA: 0xF400D4
	|-Array.InternalEnumerator<KeyValuePair<KeyPair<object, object>, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF4010C Offset: 0xF4010C VA: 0xF4010C
	|-Array.InternalEnumerator<KeyValuePair<StructMultiKey<object, object>, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF40144 Offset: 0xF40144 VA: 0xF40144
	|-Array.InternalEnumerator<KeyValuePair<bool, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF4017C Offset: 0xF4017C VA: 0xF4017C
	|-Array.InternalEnumerator<KeyValuePair<byte, CupWeekNumInfo>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF401C8 Offset: 0xF401C8 VA: 0xF401C8
	|-Array.InternalEnumerator<KeyValuePair<byte, bool>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF40214 Offset: 0xF40214 VA: 0xF40214
	|-Array.InternalEnumerator<KeyValuePair<byte, byte>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF4024C Offset: 0xF4024C VA: 0xF4024C
	|-Array.InternalEnumerator<KeyValuePair<byte, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF40284 Offset: 0xF40284 VA: 0xF40284
	|-Array.InternalEnumerator<KeyValuePair<byte, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF402BC Offset: 0xF402BC VA: 0xF402BC
	|-Array.InternalEnumerator<KeyValuePair<byte, float>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF402F4 Offset: 0xF402F4 VA: 0xF402F4
	|-Array.InternalEnumerator<KeyValuePair<KeyValuePair<object, object>, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF4032C Offset: 0xF4032C VA: 0xF4032C
	|-Array.InternalEnumerator<KeyValuePair<DateTime, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF40364 Offset: 0xF40364 VA: 0xF40364
	|-Array.InternalEnumerator<KeyValuePair<DateTime, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF4039C Offset: 0xF4039C VA: 0xF4039C
	|-Array.InternalEnumerator<KeyValuePair<double, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3D3E8 Offset: 0xF3D3E8 VA: 0xF3D3E8
	|-Array.InternalEnumerator<KeyValuePair<Guid, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3D434 Offset: 0xF3D434 VA: 0xF3D434
	|-Array.InternalEnumerator<KeyValuePair<short, byte>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3D46C Offset: 0xF3D46C VA: 0xF3D46C
	|-Array.InternalEnumerator<KeyValuePair<short, DateTime>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3D4A4 Offset: 0xF3D4A4 VA: 0xF3D4A4
	|-Array.InternalEnumerator<KeyValuePair<short, double>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3D4F0 Offset: 0xF3D4F0 VA: 0xF3D4F0
	|-Array.InternalEnumerator<KeyValuePair<short, short>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3D528 Offset: 0xF3D528 VA: 0xF3D528
	|-Array.InternalEnumerator<KeyValuePair<short, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3D560 Offset: 0xF3D560 VA: 0xF3D560
	|-Array.InternalEnumerator<KeyValuePair<short, float>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3D598 Offset: 0xF3D598 VA: 0xF3D598
	|-Array.InternalEnumerator<KeyValuePair<int, bool>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3D5D0 Offset: 0xF3D5D0 VA: 0xF3D5D0
	|-Array.InternalEnumerator<KeyValuePair<int, byte>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3D608 Offset: 0xF3D608 VA: 0xF3D608
	|-Array.InternalEnumerator<KeyValuePair<int, char>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3D640 Offset: 0xF3D640 VA: 0xF3D640
	|-Array.InternalEnumerator<KeyValuePair<int, KeyValuePair<object, float>>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3D678 Offset: 0xF3D678 VA: 0xF3D678
	|-Array.InternalEnumerator<KeyValuePair<int, DateTime>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3D6B0 Offset: 0xF3D6B0 VA: 0xF3D6B0
	|-Array.InternalEnumerator<KeyValuePair<int, double>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3D6E8 Offset: 0xF3D6E8 VA: 0xF3D6E8
	|-Array.InternalEnumerator<KeyValuePair<int, short>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3D720 Offset: 0xF3D720 VA: 0xF3D720
	|-Array.InternalEnumerator<KeyValuePair<int, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3D758 Offset: 0xF3D758 VA: 0xF3D758
	|-Array.InternalEnumerator<KeyValuePair<int, Int32Enum>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3D790 Offset: 0xF3D790 VA: 0xF3D790
	|-Array.InternalEnumerator<KeyValuePair<int, long>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3D7C8 Offset: 0xF3D7C8 VA: 0xF3D7C8
	|-Array.InternalEnumerator<KeyValuePair<int, IntPtr>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3D800 Offset: 0xF3D800 VA: 0xF3D800
	|-Array.InternalEnumerator<KeyValuePair<int, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3D838 Offset: 0xF3D838 VA: 0xF3D838
	|-Array.InternalEnumerator<KeyValuePair<int, float>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3D870 Offset: 0xF3D870 VA: 0xF3D870
	|-Array.InternalEnumerator<KeyValuePair<int, Vector3>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3D8A8 Offset: 0xF3D8A8 VA: 0xF3D8A8
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, bool>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3D8E0 Offset: 0xF3D8E0 VA: 0xF3D8E0
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, double>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3D918 Offset: 0xF3D918 VA: 0xF3D918
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3D950 Offset: 0xF3D950 VA: 0xF3D950
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, Int32Enum>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3D988 Offset: 0xF3D988 VA: 0xF3D988
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3D9C0 Offset: 0xF3D9C0 VA: 0xF3D9C0
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, float>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3D9F8 Offset: 0xF3D9F8 VA: 0xF3D9F8
	|-Array.InternalEnumerator<KeyValuePair<long, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3DA30 Offset: 0xF3DA30 VA: 0xF3DA30
	|-Array.InternalEnumerator<KeyValuePair<IntPtr, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3DA68 Offset: 0xF3DA68 VA: 0xF3DA68
	|-Array.InternalEnumerator<KeyValuePair<object, ES2Header>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3DAA0 Offset: 0xF3DAA0 VA: 0xF3DAA0
	|-Array.InternalEnumerator<KeyValuePair<object, ES2Tag>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3DAD8 Offset: 0xF3DAD8 VA: 0xF3DAD8
	|-Array.InternalEnumerator<KeyValuePair<object, XPathNodeRef>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3DB10 Offset: 0xF3DB10 VA: 0xF3DB10
	|-Array.InternalEnumerator<KeyValuePair<object, SQLiteConnection.IndexInfo>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3DB48 Offset: 0xF3DB48 VA: 0xF3DB48
	|-Array.InternalEnumerator<KeyValuePair<object, bool>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3DB80 Offset: 0xF3DB80 VA: 0xF3DB80
	|-Array.InternalEnumerator<KeyValuePair<object, byte>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3DBB8 Offset: 0xF3DBB8 VA: 0xF3DBB8
	|-Array.InternalEnumerator<KeyValuePair<object, Decimal>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3DBF0 Offset: 0xF3DBF0 VA: 0xF3DBF0
	|-Array.InternalEnumerator<KeyValuePair<object, double>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3DC28 Offset: 0xF3DC28 VA: 0xF3DC28
	|-Array.InternalEnumerator<KeyValuePair<object, short>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3DC60 Offset: 0xF3DC60 VA: 0xF3DC60
	|-Array.InternalEnumerator<KeyValuePair<object, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3DC98 Offset: 0xF3DC98 VA: 0xF3DC98
	|-Array.InternalEnumerator<KeyValuePair<object, Int32Enum>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3DCD0 Offset: 0xF3DCD0 VA: 0xF3DCD0
	|-Array.InternalEnumerator<KeyValuePair<object, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3DD08 Offset: 0xF3DD08 VA: 0xF3DD08
	|-Array.InternalEnumerator<KeyValuePair<object, ResourceLocator>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3DD40 Offset: 0xF3DD40 VA: 0xF3DD40
	|-Array.InternalEnumerator<KeyValuePair<object, float>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3DD78 Offset: 0xF3DD78 VA: 0xF3DD78
	|-Array.InternalEnumerator<KeyValuePair<object, uint>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3DDB0 Offset: 0xF3DDB0 VA: 0xF3DDB0
	|-Array.InternalEnumerator<KeyValuePair<object, UInt32Enum>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3DDE8 Offset: 0xF3DDE8 VA: 0xF3DDE8
	|-Array.InternalEnumerator<KeyValuePair<object, Playable>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3DE20 Offset: 0xF3DE20 VA: 0xF3DE20
	|-Array.InternalEnumerator<KeyValuePair<HandleRef, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3DE58 Offset: 0xF3DE58 VA: 0xF3DE58
	|-Array.InternalEnumerator<KeyValuePair<float, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3DE90 Offset: 0xF3DE90 VA: 0xF3DE90
	|-Array.InternalEnumerator<KeyValuePair<uint, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3DEC8 Offset: 0xF3DEC8 VA: 0xF3DEC8
	|-Array.InternalEnumerator<KeyValuePair<uint, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3DF00 Offset: 0xF3DF00 VA: 0xF3DF00
	|-Array.InternalEnumerator<KeyValuePair<ValueTuple<object, int>, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3DF38 Offset: 0xF3DF38 VA: 0xF3DF38
	|-Array.InternalEnumerator<KeyValuePair<TerrainUtility.TerrainMap.TileCoord, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3DF70 Offset: 0xF3DF70 VA: 0xF3DF70
	|-Array.InternalEnumerator<KeyValuePair<Vector2Int, HalfEdgeMesh.HalfEdge>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3DFA8 Offset: 0xF3DFA8 VA: 0xF3DFA8
	|-Array.InternalEnumerator<KeyValuePair<Vector3, HalfEdgeMesh.Vertex>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3DFE0 Offset: 0xF3DFE0 VA: 0xF3DFE0
	|-Array.InternalEnumerator<KeyValuePair<Vector3, Vector3>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E018 Offset: 0xF3E018 VA: 0xF3E018
	|-Array.InternalEnumerator<Hashtable.bucket>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E050 Offset: 0xF3E050 VA: 0xF3E050
	|-Array.InternalEnumerator<AttributeCollection.AttributeEntry>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E088 Offset: 0xF3E088 VA: 0xF3E088
	|-Array.InternalEnumerator<DataError.ColumnError>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E0C0 Offset: 0xF3E0C0 VA: 0xF3E0C0
	|-Array.InternalEnumerator<ExpressionParser.ReservedWords>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E0F8 Offset: 0xF3E0F8 VA: 0xF3E0F8
	|-Array.InternalEnumerator<IndexField>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E130 Offset: 0xF3E130 VA: 0xF3E130
	|-Array.InternalEnumerator<RBTree.Node<int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E168 Offset: 0xF3E168 VA: 0xF3E168
	|-Array.InternalEnumerator<RBTree.Node<object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E1A0 Offset: 0xF3E1A0 VA: 0xF3E1A0
	|-Array.InternalEnumerator<SqlBinary>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E1EC Offset: 0xF3E1EC VA: 0xF3E1EC
	|-Array.InternalEnumerator<SqlBoolean>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E238 Offset: 0xF3E238 VA: 0xF3E238
	|-Array.InternalEnumerator<SqlByte>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E284 Offset: 0xF3E284 VA: 0xF3E284
	|-Array.InternalEnumerator<SqlDateTime>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E2BC Offset: 0xF3E2BC VA: 0xF3E2BC
	|-Array.InternalEnumerator<SqlDecimal>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E2F4 Offset: 0xF3E2F4 VA: 0xF3E2F4
	|-Array.InternalEnumerator<SqlDouble>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E32C Offset: 0xF3E32C VA: 0xF3E32C
	|-Array.InternalEnumerator<SqlGuid>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E378 Offset: 0xF3E378 VA: 0xF3E378
	|-Array.InternalEnumerator<SqlInt16>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E3B0 Offset: 0xF3E3B0 VA: 0xF3E3B0
	|-Array.InternalEnumerator<SqlInt32>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E3E8 Offset: 0xF3E3E8 VA: 0xF3E3E8
	|-Array.InternalEnumerator<SqlInt64>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E420 Offset: 0xF3E420 VA: 0xF3E420
	|-Array.InternalEnumerator<SqlMoney>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E458 Offset: 0xF3E458 VA: 0xF3E458
	|-Array.InternalEnumerator<SqlSingle>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E490 Offset: 0xF3E490 VA: 0xF3E490
	|-Array.InternalEnumerator<SqlString>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E4C8 Offset: 0xF3E4C8 VA: 0xF3E4C8
	|-Array.InternalEnumerator<DateTime>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E500 Offset: 0xF3E500 VA: 0xF3E500
	|-Array.InternalEnumerator<DateTimeOffset>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E538 Offset: 0xF3E538 VA: 0xF3E538
	|-Array.InternalEnumerator<Decimal>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E570 Offset: 0xF3E570 VA: 0xF3E570
	|-Array.InternalEnumerator<double>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E5A8 Offset: 0xF3E5A8 VA: 0xF3E5A8
	|-Array.InternalEnumerator<BindingRestrictions.TestBuilder.AndNode>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E5E0 Offset: 0xF3E5E0 VA: 0xF3E5E0
	|-Array.InternalEnumerator<CalendricalCalculationsHelper.EphemerisCorrectionAlgorithmMap>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E618 Offset: 0xF3E618 VA: 0xF3E618
	|-Array.InternalEnumerator<InternalCodePageDataItem>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E650 Offset: 0xF3E650 VA: 0xF3E650
	|-Array.InternalEnumerator<InternalEncodingDataItem>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E688 Offset: 0xF3E688 VA: 0xF3E688
	|-Array.InternalEnumerator<TimeSpanParse.TimeSpanToken>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E6C0 Offset: 0xF3E6C0 VA: 0xF3E6C0
	|-Array.InternalEnumerator<UmAlQuraCalendar.DateMapping>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E6F8 Offset: 0xF3E6F8 VA: 0xF3E6F8
	|-Array.InternalEnumerator<Guid>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E730 Offset: 0xF3E730 VA: 0xF3E730
	|-Array.InternalEnumerator<ZipGenericExtraField>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E768 Offset: 0xF3E768 VA: 0xF3E768
	|-Array.InternalEnumerator<short>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E7A0 Offset: 0xF3E7A0 VA: 0xF3E7A0
	|-Array.InternalEnumerator<int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E7D8 Offset: 0xF3E7D8 VA: 0xF3E7D8
	|-Array.InternalEnumerator<Int32Enum>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E810 Offset: 0xF3E810 VA: 0xF3E810
	|-Array.InternalEnumerator<long>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E848 Offset: 0xF3E848 VA: 0xF3E848
	|-Array.InternalEnumerator<IntPtr>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E880 Offset: 0xF3E880 VA: 0xF3E880
	|-Array.InternalEnumerator<InterpretedFrameInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E8B8 Offset: 0xF3E8B8 VA: 0xF3E8B8
	|-Array.InternalEnumerator<LocalDefinition>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E904 Offset: 0xF3E904 VA: 0xF3E904
	|-Array.InternalEnumerator<RuntimeLabel>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E93C Offset: 0xF3E93C VA: 0xF3E93C
	|-Array.InternalEnumerator<Set.Slot<LeagueWeekNumInfo>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E988 Offset: 0xF3E988 VA: 0xF3E988
	|-Array.InternalEnumerator<Set.Slot<char>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3E9D4 Offset: 0xF3E9D4 VA: 0xF3E9D4
	|-Array.InternalEnumerator<Set.Slot<int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3EA0C Offset: 0xF3EA0C VA: 0xF3EA0C
	|-Array.InternalEnumerator<Set.Slot<object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3EA44 Offset: 0xF3EA44 VA: 0xF3EA44
	|-Array.InternalEnumerator<CookieTokenizer.RecognizedAttribute>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3EA7C Offset: 0xF3EA7C VA: 0xF3EA7C
	|-Array.InternalEnumerator<HeaderVariantInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3EAB4 Offset: 0xF3EAB4 VA: 0xF3EAB4
	|-Array.InternalEnumerator<Socket.WSABUF>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3EAEC Offset: 0xF3EAEC VA: 0xF3EAEC
	|-Array.InternalEnumerator<BigInteger>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3EB24 Offset: 0xF3EB24 VA: 0xF3EB24
	|-Array.InternalEnumerator<object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3EB5C Offset: 0xF3EB5C VA: 0xF3EB5C
	|-Array.InternalEnumerator<ParameterizedStrings.FormatParam>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3EB94 Offset: 0xF3EB94 VA: 0xF3EB94
	|-Array.InternalEnumerator<CustomAttributeNamedArgument>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3EBCC Offset: 0xF3EBCC VA: 0xF3EBCC
	|-Array.InternalEnumerator<CustomAttributeTypedArgument>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF358F0 Offset: 0xF358F0 VA: 0xF358F0
	|-Array.InternalEnumerator<ParameterModifier>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35928 Offset: 0xF35928 VA: 0xF35928
	|-Array.InternalEnumerator<ResourceLocator>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35960 Offset: 0xF35960 VA: 0xF35960
	|-Array.InternalEnumerator<Ephemeron>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF359AC Offset: 0xF359AC VA: 0xF359AC
	|-Array.InternalEnumerator<GCHandle>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF359E4 Offset: 0xF359E4 VA: 0xF359E4
	|-Array.InternalEnumerator<HandleRef>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35A1C Offset: 0xF35A1C VA: 0xF35A1C
	|-Array.InternalEnumerator<sbyte>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35A54 Offset: 0xF35A54 VA: 0xF35A54
	|-Array.InternalEnumerator<X509ChainStatus>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35A8C Offset: 0xF35A8C VA: 0xF35A8C
	|-Array.InternalEnumerator<float>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35AD8 Offset: 0xF35AD8 VA: 0xF35AD8
	|-Array.InternalEnumerator<RegexCharClass.LowerCaseMapping>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35B10 Offset: 0xF35B10 VA: 0xF35B10
	|-Array.InternalEnumerator<CancellationTokenRegistration>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35B48 Offset: 0xF35B48 VA: 0xF35B48
	|-Array.InternalEnumerator<TimeSpan>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35B80 Offset: 0xF35B80 VA: 0xF35B80
	|-Array.InternalEnumerator<ushort>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35BB8 Offset: 0xF35BB8 VA: 0xF35BB8
	|-Array.InternalEnumerator<UInt16Enum>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35BF0 Offset: 0xF35BF0 VA: 0xF35BF0
	|-Array.InternalEnumerator<uint>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35C28 Offset: 0xF35C28 VA: 0xF35C28
	|-Array.InternalEnumerator<UInt32Enum>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35C60 Offset: 0xF35C60 VA: 0xF35C60
	|-Array.InternalEnumerator<ulong>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35C98 Offset: 0xF35C98 VA: 0xF35C98
	|-Array.InternalEnumerator<ValueTuple<int, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35CD0 Offset: 0xF35CD0 VA: 0xF35CD0
	|-Array.InternalEnumerator<ValueTuple<object, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35D08 Offset: 0xF35D08 VA: 0xF35D08
	|-Array.InternalEnumerator<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35D40 Offset: 0xF35D40 VA: 0xF35D40
	|-Array.InternalEnumerator<ValueTuple<float, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35D78 Offset: 0xF35D78 VA: 0xF35D78
	|-Array.InternalEnumerator<XHashtable.XHashtableState.Entry<object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35DB0 Offset: 0xF35DB0 VA: 0xF35DB0
	|-Array.InternalEnumerator<FacetsChecker.FacetsCompiler.Map>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35DE8 Offset: 0xF35DE8 VA: 0xF35DE8
	|-Array.InternalEnumerator<RangePositionInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35E20 Offset: 0xF35E20 VA: 0xF35E20
	|-Array.InternalEnumerator<SequenceNode.SequenceConstructPosContext>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35E58 Offset: 0xF35E58 VA: 0xF35E58
	|-Array.InternalEnumerator<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35E90 Offset: 0xF35E90 VA: 0xF35E90
	|-Array.InternalEnumerator<XmlEventCache.XmlEvent>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35EC8 Offset: 0xF35EC8 VA: 0xF35EC8
	|-Array.InternalEnumerator<XmlNamespaceManager.NamespaceDeclaration>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35F00 Offset: 0xF35F00 VA: 0xF35F00
	|-Array.InternalEnumerator<XmlNodeReaderNavigator.VirtualAttribute>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35F38 Offset: 0xF35F38 VA: 0xF35F38
	|-Array.InternalEnumerator<XmlSqlBinaryReader.AttrInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35F70 Offset: 0xF35F70 VA: 0xF35F70
	|-Array.InternalEnumerator<XmlSqlBinaryReader.ElemInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35FA8 Offset: 0xF35FA8 VA: 0xF35FA8
	|-Array.InternalEnumerator<XmlSqlBinaryReader.QName>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF35FE0 Offset: 0xF35FE0 VA: 0xF35FE0
	|-Array.InternalEnumerator<XmlTextReaderImpl.ParsingState>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36018 Offset: 0xF36018 VA: 0xF36018
	|-Array.InternalEnumerator<XmlTextWriter.Namespace>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36050 Offset: 0xF36050 VA: 0xF36050
	|-Array.InternalEnumerator<XmlTextWriter.TagInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36088 Offset: 0xF36088 VA: 0xF36088
	|-Array.InternalEnumerator<XmlWellFormedWriter.AttrName>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF360C0 Offset: 0xF360C0 VA: 0xF360C0
	|-Array.InternalEnumerator<XmlWellFormedWriter.ElementScope>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF360F8 Offset: 0xF360F8 VA: 0xF360F8
	|-Array.InternalEnumerator<XmlWellFormedWriter.Namespace>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36130 Offset: 0xF36130 VA: 0xF36130
	|-Array.InternalEnumerator<MaterialReference>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36168 Offset: 0xF36168 VA: 0xF36168
	|-Array.InternalEnumerator<RichTextTagAttribute>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF361A0 Offset: 0xF361A0 VA: 0xF361A0
	|-Array.InternalEnumerator<TexturePacker.SpriteData>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF361D8 Offset: 0xF361D8 VA: 0xF361D8
	|-Array.InternalEnumerator<TMP_CharacterInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36210 Offset: 0xF36210 VA: 0xF36210
	|-Array.InternalEnumerator<TMP_FontWeightPair>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36248 Offset: 0xF36248 VA: 0xF36248
	|-Array.InternalEnumerator<TMP_LineInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36280 Offset: 0xF36280 VA: 0xF36280
	|-Array.InternalEnumerator<TMP_LinkInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF362B8 Offset: 0xF362B8 VA: 0xF362B8
	|-Array.InternalEnumerator<TMP_MeshInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF362F0 Offset: 0xF362F0 VA: 0xF362F0
	|-Array.InternalEnumerator<TMP_PageInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3633C Offset: 0xF3633C VA: 0xF3633C
	|-Array.InternalEnumerator<TMP_Text.UnicodeChar>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36374 Offset: 0xF36374 VA: 0xF36374
	|-Array.InternalEnumerator<TMP_WordInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF363AC Offset: 0xF363AC VA: 0xF363AC
	|-Array.InternalEnumerator<MoreButton.PopupMenuItem>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF363E4 Offset: 0xF363E4 VA: 0xF363E4
	|-Array.InternalEnumerator<Settings.NotificationProfile>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3641C Offset: 0xF3641C VA: 0xF3641C
	|-Array.InternalEnumerator<AnimatorClipInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36454 Offset: 0xF36454 VA: 0xF36454
	|-Array.InternalEnumerator<BeforeRenderHelper.OrderBlock>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3648C Offset: 0xF3648C VA: 0xF3648C
	|-Array.InternalEnumerator<BoneWeight>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF364C4 Offset: 0xF364C4 VA: 0xF364C4
	|-Array.InternalEnumerator<BoundingSphere>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36510 Offset: 0xF36510 VA: 0xF36510
	|-Array.InternalEnumerator<Color32>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36548 Offset: 0xF36548 VA: 0xF36548
	|-Array.InternalEnumerator<Color>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36580 Offset: 0xF36580 VA: 0xF36580
	|-Array.InternalEnumerator<CombineInstance>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF365B8 Offset: 0xF365B8 VA: 0xF365B8
	|-Array.InternalEnumerator<ContactPoint2D>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF365F0 Offset: 0xF365F0 VA: 0xF365F0
	|-Array.InternalEnumerator<ContactPoint>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36628 Offset: 0xF36628 VA: 0xF36628
	|-Array.InternalEnumerator<RaycastResult>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36660 Offset: 0xF36660 VA: 0xF36660
	|-Array.InternalEnumerator<LightDataGI>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF366AC Offset: 0xF366AC VA: 0xF366AC
	|-Array.InternalEnumerator<RenderGraphMutableResource>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF366E4 Offset: 0xF366E4 VA: 0xF366E4
	|-Array.InternalEnumerator<RenderGraphResource>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3671C Offset: 0xF3671C VA: 0xF3671C
	|-Array.InternalEnumerator<RenderGraphResourceRegistry.RendererListResource>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36754 Offset: 0xF36754 VA: 0xF36754
	|-Array.InternalEnumerator<RenderGraphResourceRegistry.TextureResource>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3678C Offset: 0xF3678C VA: 0xF3678C
	|-Array.InternalEnumerator<ContourVertex>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF367C4 Offset: 0xF367C4 VA: 0xF367C4
	|-Array.InternalEnumerator<Light2DBlendStyle>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF367FC Offset: 0xF367FC VA: 0xF367FC
	|-Array.InternalEnumerator<ShadowUtility.Edge>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36834 Offset: 0xF36834 VA: 0xF36834
	|-Array.InternalEnumerator<TerrainUtility.TerrainMap.TileCoord>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3686C Offset: 0xF3686C VA: 0xF3686C
	|-Array.InternalEnumerator<GradientAlphaKey>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF368A4 Offset: 0xF368A4 VA: 0xF368A4
	|-Array.InternalEnumerator<GradientColorKey>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF368DC Offset: 0xF368DC VA: 0xF368DC
	|-Array.InternalEnumerator<Keyframe>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36928 Offset: 0xF36928 VA: 0xF36928
	|-Array.InternalEnumerator<LayerMask>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36960 Offset: 0xF36960 VA: 0xF36960
	|-Array.InternalEnumerator<PlayerLoopSystem>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36998 Offset: 0xF36998 VA: 0xF36998
	|-Array.InternalEnumerator<Matrix4x4>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF369D0 Offset: 0xF369D0 VA: 0xF369D0
	|-Array.InternalEnumerator<ParticleSystem.Particle>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36A08 Offset: 0xF36A08 VA: 0xF36A08
	|-Array.InternalEnumerator<Plane>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36A40 Offset: 0xF36A40 VA: 0xF36A40
	|-Array.InternalEnumerator<Playable>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36A78 Offset: 0xF36A78 VA: 0xF36A78
	|-Array.InternalEnumerator<PlayableBinding>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36AB0 Offset: 0xF36AB0 VA: 0xF36AB0
	|-Array.InternalEnumerator<Quaternion>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36AE8 Offset: 0xF36AE8 VA: 0xF36AE8
	|-Array.InternalEnumerator<RaycastHit2D>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36B20 Offset: 0xF36B20 VA: 0xF36B20
	|-Array.InternalEnumerator<RaycastHit>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36B6C Offset: 0xF36B6C VA: 0xF36B6C
	|-Array.InternalEnumerator<BatchVisibility>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36BA4 Offset: 0xF36BA4 VA: 0xF36BA4
	|-Array.InternalEnumerator<RenderTargetIdentifier>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36BF0 Offset: 0xF36BF0 VA: 0xF36BF0
	|-Array.InternalEnumerator<ShaderKeyword>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36C3C Offset: 0xF36C3C VA: 0xF36C3C
	|-Array.InternalEnumerator<ShaderTagId>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36C88 Offset: 0xF36C88 VA: 0xF36C88
	|-Array.InternalEnumerator<RenderTargetHandle>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36CC0 Offset: 0xF36CC0 VA: 0xF36CC0
	|-Array.InternalEnumerator<ShaderInput.LightData>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36CF8 Offset: 0xF36CF8 VA: 0xF36CF8
	|-Array.InternalEnumerator<ShaderInput.ShadowData>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36D30 Offset: 0xF36D30 VA: 0xF36D30
	|-Array.InternalEnumerator<ShadowSliceData>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36D68 Offset: 0xF36D68 VA: 0xF36D68
	|-Array.InternalEnumerator<VisibleLight>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36DA0 Offset: 0xF36DA0 VA: 0xF36DA0
	|-Array.InternalEnumerator<SendMouseEvents.HitInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36DEC Offset: 0xF36DEC VA: 0xF36DEC
	|-Array.InternalEnumerator<SortingLayer>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36E24 Offset: 0xF36E24 VA: 0xF36E24
	|-Array.InternalEnumerator<GlyphRect>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36E5C Offset: 0xF36E5C VA: 0xF36E5C
	|-Array.InternalEnumerator<GlyphMarshallingStruct>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36E94 Offset: 0xF36E94 VA: 0xF36E94
	|-Array.InternalEnumerator<GlyphPairAdjustmentRecord>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36ECC Offset: 0xF36ECC VA: 0xF36ECC
	|-Array.InternalEnumerator<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36F04 Offset: 0xF36F04 VA: 0xF36F04
	|-Array.InternalEnumerator<IntervalTreeNode>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36F3C Offset: 0xF36F3C VA: 0xF36F3C
	|-Array.InternalEnumerator<IntervalTree.Entry<object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36F74 Offset: 0xF36F74 VA: 0xF36F74
	|-Array.InternalEnumerator<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36FAC Offset: 0xF36FAC VA: 0xF36FAC
	|-Array.InternalEnumerator<Touch>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF36FE4 Offset: 0xF36FE4 VA: 0xF36FE4
	|-Array.InternalEnumerator<ColorBlock>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3701C Offset: 0xF3701C VA: 0xF3701C
	|-Array.InternalEnumerator<Navigation>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF37054 Offset: 0xF37054 VA: 0xF37054
	|-Array.InternalEnumerator<SpriteState>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3708C Offset: 0xF3708C VA: 0xF3708C
	|-Array.InternalEnumerator<UICharInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF370C4 Offset: 0xF370C4 VA: 0xF370C4
	|-Array.InternalEnumerator<UILineInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF370FC Offset: 0xF370FC VA: 0xF370FC
	|-Array.InternalEnumerator<UIVertex>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF37134 Offset: 0xF37134 VA: 0xF37134
	|-Array.InternalEnumerator<UnitySynchronizationContext.WorkRequest>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3716C Offset: 0xF3716C VA: 0xF3716C
	|-Array.InternalEnumerator<Vector2>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF5E41C Offset: 0xF5E41C VA: 0xF5E41C
	|-Array.InternalEnumerator<Vector2Int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF5E454 Offset: 0xF5E454 VA: 0xF5E454
	|-Array.InternalEnumerator<Vector3>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF5E4A0 Offset: 0xF5E4A0 VA: 0xF5E4A0
	|-Array.InternalEnumerator<Vector3Int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF5E4D8 Offset: 0xF5E4D8 VA: 0xF5E4D8
	|-Array.InternalEnumerator<Vector4>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF5E510 Offset: 0xF5E510 VA: 0xF5E510
	|-Array.InternalEnumerator<jvalue>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF5E548 Offset: 0xF5E548 VA: 0xF5E548
	|-Array.InternalEnumerator<paragraph>.System.Collections.IEnumerator.Reset
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF3AD48 Offset: 0xF3AD48 VA: 0xF3AD48
	|-Array.InternalEnumerator<BidStackData>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3AD80 Offset: 0xF3AD80 VA: 0xF3AD80
	|-Array.InternalEnumerator<ButtonInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3ADB8 Offset: 0xF3ADB8 VA: 0xF3ADB8
	|-Array.InternalEnumerator<CandleChartData.CandleValue>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3ADF0 Offset: 0xF3ADF0 VA: 0xF3ADF0
	|-Array.InternalEnumerator<ChartSparseDataSource.KeyElement>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3AE28 Offset: 0xF3AE28 VA: 0xF3AE28
	|-Array.InternalEnumerator<ChartItemIndex>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3AE60 Offset: 0xF3AE60 VA: 0xF3AE60
	|-Array.InternalEnumerator<DoubleVector2>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3AE98 Offset: 0xF3AE98 VA: 0xF3AE98
	|-Array.InternalEnumerator<DoubleVector3>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3AED0 Offset: 0xF3AED0 VA: 0xF3AED0
	|-Array.InternalEnumerator<MixedSeriesGenericValue>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3AF08 Offset: 0xF3AF08 VA: 0xF3AF08
	|-Array.InternalEnumerator<ChosenLeague.ClubValue>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3AF40 Offset: 0xF3AF40 VA: 0xF3AF40
	|-Array.InternalEnumerator<CameraState.CustomBlendable>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3AF78 Offset: 0xF3AF78 VA: 0xF3AF78
	|-Array.InternalEnumerator<CinemachineBlendListCamera.Instruction>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3AFB0 Offset: 0xF3AFB0 VA: 0xF3AFB0
	|-Array.InternalEnumerator<CinemachineBlenderSettings.CustomBlend>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3AFE8 Offset: 0xF3AFE8 VA: 0xF3AFE8
	|-Array.InternalEnumerator<CinemachineClearShot.Pair>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B020 Offset: 0xF3B020 VA: 0xF3B020
	|-Array.InternalEnumerator<CinemachineFreeLook.Orbit>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B058 Offset: 0xF3B058 VA: 0xF3B058
	|-Array.InternalEnumerator<CinemachinePath.Waypoint>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B090 Offset: 0xF3B090 VA: 0xF3B090
	|-Array.InternalEnumerator<CinemachineSmoothPath.Waypoint>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B0C8 Offset: 0xF3B0C8 VA: 0xF3B0C8
	|-Array.InternalEnumerator<CinemachineStateDrivenCamera.HashPair>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B100 Offset: 0xF3B100 VA: 0xF3B100
	|-Array.InternalEnumerator<CinemachineStateDrivenCamera.Instruction>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B138 Offset: 0xF3B138 VA: 0xF3B138
	|-Array.InternalEnumerator<CinemachineStateDrivenCamera.ParentHash>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B170 Offset: 0xF3B170 VA: 0xF3B170
	|-Array.InternalEnumerator<CinemachineTargetGroup.Target>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B1A8 Offset: 0xF3B1A8 VA: 0xF3B1A8
	|-Array.InternalEnumerator<NoiseSettings.TransformNoiseParams>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B1E0 Offset: 0xF3B1E0 VA: 0xF3B1E0
	|-Array.InternalEnumerator<HeadingTracker.Item>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B218 Offset: 0xF3B218 VA: 0xF3B218
	|-Array.InternalEnumerator<CompStatsInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B264 Offset: 0xF3B264 VA: 0xF3B264
	|-Array.InternalEnumerator<CupTeamsInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B29C Offset: 0xF3B29C VA: 0xF3B29C
	|-Array.InternalEnumerator<CupWeekNumInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B2D4 Offset: 0xF3B2D4 VA: 0xF3B2D4
	|-Array.InternalEnumerator<ES2Header>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B30C Offset: 0xF3B30C VA: 0xF3B30C
	|-Array.InternalEnumerator<ES2Tag>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B344 Offset: 0xF3B344 VA: 0xF3B344
	|-Array.InternalEnumerator<FacilityBuilding.Paths>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B37C Offset: 0xF3B37C VA: 0xF3B37C
	|-Array.InternalEnumerator<GifFrames.Frame>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B3B4 Offset: 0xF3B3B4 VA: 0xF3B3B4
	|-Array.InternalEnumerator<GifFrames.TextureColors>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B3EC Offset: 0xF3B3EC VA: 0xF3B3EC
	|-Array.InternalEnumerator<GifImageDesc>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B424 Offset: 0xF3B424 VA: 0xF3B424
	|-Array.InternalEnumerator<GraphPreset.BarChartColour>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B45C Offset: 0xF3B45C VA: 0xF3B45C
	|-Array.InternalEnumerator<GraphPreset.LineGraphColour>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B494 Offset: 0xF3B494 VA: 0xF3B494
	|-Array.InternalEnumerator<GraphPreset.PieChartColour>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B4CC Offset: 0xF3B4CC VA: 0xF3B4CC
	|-Array.InternalEnumerator<GraphPreset.RadarChartColour>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B504 Offset: 0xF3B504 VA: 0xF3B504
	|-Array.InternalEnumerator<GraphVisualData.LineGraphData>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B53C Offset: 0xF3B53C VA: 0xF3B53C
	|-Array.InternalEnumerator<LeagueWeekNumInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B574 Offset: 0xF3B574 VA: 0xF3B574
	|-Array.InternalEnumerator<XPathNode>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B5AC Offset: 0xF3B5AC VA: 0xF3B5AC
	|-Array.InternalEnumerator<XPathNodeRef>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B5E4 Offset: 0xF3B5E4 VA: 0xF3B5E4
	|-Array.InternalEnumerator<ArgumentObject>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B61C Offset: 0xF3B61C VA: 0xF3B61C
	|-Array.InternalEnumerator<BSYMMGR.TypeArrayKey>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B654 Offset: 0xF3B654 VA: 0xF3B654
	|-Array.InternalEnumerator<ConstVal>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B68C Offset: 0xF3B68C VA: 0xF3B68C
	|-Array.InternalEnumerator<KeyPair<object, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B6C4 Offset: 0xF3B6C4 VA: 0xF3B6C4
	|-Array.InternalEnumerator<CodePointIndexer.TableRange>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B6FC Offset: 0xF3B6FC VA: 0xF3B6FC
	|-Array.InternalEnumerator<JsonPosition>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B734 Offset: 0xF3B734 VA: 0xF3B734
	|-Array.InternalEnumerator<StructMultiKey<object, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B76C Offset: 0xF3B76C VA: 0xF3B76C
	|-Array.InternalEnumerator<Aabb>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B7A4 Offset: 0xF3B7A4 VA: 0xF3B7A4
	|-Array.InternalEnumerator<AffineTransform>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B7DC Offset: 0xF3B7DC VA: 0xF3B7DC
	|-Array.InternalEnumerator<BIHNode>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B814 Offset: 0xF3B814 VA: 0xF3B814
	|-Array.InternalEnumerator<CellSpan>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B84C Offset: 0xF3B84C VA: 0xF3B84C
	|-Array.InternalEnumerator<ColliderRigidbody>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B884 Offset: 0xF3B884 VA: 0xF3B884
	|-Array.InternalEnumerator<ColliderShape>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B8BC Offset: 0xF3B8BC VA: 0xF3B8BC
	|-Array.InternalEnumerator<CollisionMaterial>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B8F4 Offset: 0xF3B8F4 VA: 0xF3B8F4
	|-Array.InternalEnumerator<DFNode>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B92C Offset: 0xF3B92C VA: 0xF3B92C
	|-Array.InternalEnumerator<DistanceFieldHeader>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B964 Offset: 0xF3B964 VA: 0xF3B964
	|-Array.InternalEnumerator<Edge>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B99C Offset: 0xF3B99C VA: 0xF3B99C
	|-Array.InternalEnumerator<EdgeMeshHeader>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3B9D4 Offset: 0xF3B9D4 VA: 0xF3B9D4
	|-Array.InternalEnumerator<HalfEdgeMesh.Face>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3BA0C Offset: 0xF3BA0C VA: 0xF3BA0C
	|-Array.InternalEnumerator<HalfEdgeMesh.HalfEdge>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3BA44 Offset: 0xF3BA44 VA: 0xF3BA44
	|-Array.InternalEnumerator<HalfEdgeMesh.Vertex>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3BA7C Offset: 0xF3BA7C VA: 0xF3BA7C
	|-Array.InternalEnumerator<HeightFieldHeader>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3BAB4 Offset: 0xF3BAB4 VA: 0xF3BAB4
	|-Array.InternalEnumerator<StructuralConstraint>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3BAEC Offset: 0xF3BAEC VA: 0xF3BAEC
	|-Array.InternalEnumerator<Triangle>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3BB24 Offset: 0xF3BB24 VA: 0xF3BB24
	|-Array.InternalEnumerator<TriangleMeshHeader>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3BB5C Offset: 0xF3BB5C VA: 0xF3BB5C
	|-Array.InternalEnumerator<VInt4>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3BB94 Offset: 0xF3BB94 VA: 0xF3BB94
	|-Array.InternalEnumerator<Oni.Contact>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3BBCC Offset: 0xF3BBCC VA: 0xF3BBCC
	|-Array.InternalEnumerator<Oni.ProfileInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3EC10 Offset: 0xF3EC10 VA: 0xF3EC10
	|-Array.InternalEnumerator<PlayerConcernDebug.ClubConcernCount>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3EC48 Offset: 0xF3EC48 VA: 0xF3EC48
	|-Array.InternalEnumerator<AnimationWarping.Warp>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3EC80 Offset: 0xF3EC80 VA: 0xF3EC80
	|-Array.InternalEnumerator<GrounderQuadruped.Foot>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3ECB8 Offset: 0xF3ECB8 VA: 0xF3ECB8
	|-Array.InternalEnumerator<IKSolverLimb.AxisDirection>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3ECF0 Offset: 0xF3ECF0 VA: 0xF3ECF0
	|-Array.InternalEnumerator<RuntimeErrorHandler.Log>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3ED28 Offset: 0xF3ED28 VA: 0xF3ED28
	|-Array.InternalEnumerator<SQLiteConnection.IndexInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3ED60 Offset: 0xF3ED60 VA: 0xF3ED60
	|-Array.InternalEnumerator<SQLiteConnection.IndexedColumn>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3ED98 Offset: 0xF3ED98 VA: 0xF3ED98
	|-Array.InternalEnumerator<ArraySegment<byte>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3EDD0 Offset: 0xF3EDD0 VA: 0xF3EDD0
	|-Array.InternalEnumerator<bool>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3EE08 Offset: 0xF3EE08 VA: 0xF3EE08
	|-Array.InternalEnumerator<byte>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3EE40 Offset: 0xF3EE40 VA: 0xF3EE40
	|-Array.InternalEnumerator<ByteEnum>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3EE78 Offset: 0xF3EE78 VA: 0xF3EE78
	|-Array.InternalEnumerator<char>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3EEB0 Offset: 0xF3EEB0 VA: 0xF3EEB0
	|-Array.InternalEnumerator<DictionaryEntry>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3EEE8 Offset: 0xF3EEE8 VA: 0xF3EEE8
	|-Array.InternalEnumerator<Dictionary.Entry<ChartSparseDataSource.KeyElement, double>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3EF20 Offset: 0xF3EF20 VA: 0xF3EF20
	|-Array.InternalEnumerator<Dictionary.Entry<ChartItemIndex, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3EF58 Offset: 0xF3EF58 VA: 0xF3EF58
	|-Array.InternalEnumerator<Dictionary.Entry<DoubleVector3, KeyValuePair<object, object>>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3EF90 Offset: 0xF3EF90 VA: 0xF3EF90
	|-Array.InternalEnumerator<Dictionary.Entry<CompStatsInfo, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3EFC8 Offset: 0xF3EFC8 VA: 0xF3EFC8
	|-Array.InternalEnumerator<Dictionary.Entry<XPathNodeRef, XPathNodeRef>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F000 Offset: 0xF3F000 VA: 0xF3F000
	|-Array.InternalEnumerator<Dictionary.Entry<BSYMMGR.TypeArrayKey, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F038 Offset: 0xF3F038 VA: 0xF3F038
	|-Array.InternalEnumerator<Dictionary.Entry<KeyPair<object, object>, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F070 Offset: 0xF3F070 VA: 0xF3F070
	|-Array.InternalEnumerator<Dictionary.Entry<byte, CupWeekNumInfo>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F0BC Offset: 0xF3F0BC VA: 0xF3F0BC
	|-Array.InternalEnumerator<Dictionary.Entry<byte, bool>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F108 Offset: 0xF3F108 VA: 0xF3F108
	|-Array.InternalEnumerator<Dictionary.Entry<byte, byte>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F140 Offset: 0xF3F140 VA: 0xF3F140
	|-Array.InternalEnumerator<Dictionary.Entry<byte, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F178 Offset: 0xF3F178 VA: 0xF3F178
	|-Array.InternalEnumerator<Dictionary.Entry<byte, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F1B0 Offset: 0xF3F1B0 VA: 0xF3F1B0
	|-Array.InternalEnumerator<Dictionary.Entry<byte, float>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F1E8 Offset: 0xF3F1E8 VA: 0xF3F1E8
	|-Array.InternalEnumerator<Dictionary.Entry<KeyValuePair<object, object>, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F220 Offset: 0xF3F220 VA: 0xF3F220
	|-Array.InternalEnumerator<Dictionary.Entry<DateTime, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F258 Offset: 0xF3F258 VA: 0xF3F258
	|-Array.InternalEnumerator<Dictionary.Entry<double, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F290 Offset: 0xF3F290 VA: 0xF3F290
	|-Array.InternalEnumerator<Dictionary.Entry<Guid, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F2DC Offset: 0xF3F2DC VA: 0xF3F2DC
	|-Array.InternalEnumerator<Dictionary.Entry<short, byte>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F314 Offset: 0xF3F314 VA: 0xF3F314
	|-Array.InternalEnumerator<Dictionary.Entry<short, DateTime>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F34C Offset: 0xF3F34C VA: 0xF3F34C
	|-Array.InternalEnumerator<Dictionary.Entry<short, double>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F398 Offset: 0xF3F398 VA: 0xF3F398
	|-Array.InternalEnumerator<Dictionary.Entry<short, short>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F3D0 Offset: 0xF3F3D0 VA: 0xF3F3D0
	|-Array.InternalEnumerator<Dictionary.Entry<short, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F408 Offset: 0xF3F408 VA: 0xF3F408
	|-Array.InternalEnumerator<Dictionary.Entry<short, float>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F440 Offset: 0xF3F440 VA: 0xF3F440
	|-Array.InternalEnumerator<Dictionary.Entry<int, bool>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F478 Offset: 0xF3F478 VA: 0xF3F478
	|-Array.InternalEnumerator<Dictionary.Entry<int, byte>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F4B0 Offset: 0xF3F4B0 VA: 0xF3F4B0
	|-Array.InternalEnumerator<Dictionary.Entry<int, char>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F4E8 Offset: 0xF3F4E8 VA: 0xF3F4E8
	|-Array.InternalEnumerator<Dictionary.Entry<int, KeyValuePair<object, float>>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F520 Offset: 0xF3F520 VA: 0xF3F520
	|-Array.InternalEnumerator<Dictionary.Entry<int, DateTime>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F558 Offset: 0xF3F558 VA: 0xF3F558
	|-Array.InternalEnumerator<Dictionary.Entry<int, double>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F590 Offset: 0xF3F590 VA: 0xF3F590
	|-Array.InternalEnumerator<Dictionary.Entry<int, short>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F5C8 Offset: 0xF3F5C8 VA: 0xF3F5C8
	|-Array.InternalEnumerator<Dictionary.Entry<int, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F600 Offset: 0xF3F600 VA: 0xF3F600
	|-Array.InternalEnumerator<Dictionary.Entry<int, Int32Enum>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F638 Offset: 0xF3F638 VA: 0xF3F638
	|-Array.InternalEnumerator<Dictionary.Entry<int, long>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F670 Offset: 0xF3F670 VA: 0xF3F670
	|-Array.InternalEnumerator<Dictionary.Entry<int, IntPtr>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F6A8 Offset: 0xF3F6A8 VA: 0xF3F6A8
	|-Array.InternalEnumerator<Dictionary.Entry<int, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F6E0 Offset: 0xF3F6E0 VA: 0xF3F6E0
	|-Array.InternalEnumerator<Dictionary.Entry<int, float>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F718 Offset: 0xF3F718 VA: 0xF3F718
	|-Array.InternalEnumerator<Dictionary.Entry<int, Vector3>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F750 Offset: 0xF3F750 VA: 0xF3F750
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, bool>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F788 Offset: 0xF3F788 VA: 0xF3F788
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, double>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F7C0 Offset: 0xF3F7C0 VA: 0xF3F7C0
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F7F8 Offset: 0xF3F7F8 VA: 0xF3F7F8
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, Int32Enum>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F830 Offset: 0xF3F830 VA: 0xF3F830
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F868 Offset: 0xF3F868 VA: 0xF3F868
	|-Array.InternalEnumerator<Dictionary.Entry<Int32Enum, float>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F8A0 Offset: 0xF3F8A0 VA: 0xF3F8A0
	|-Array.InternalEnumerator<Dictionary.Entry<long, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F8D8 Offset: 0xF3F8D8 VA: 0xF3F8D8
	|-Array.InternalEnumerator<Dictionary.Entry<IntPtr, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F910 Offset: 0xF3F910 VA: 0xF3F910
	|-Array.InternalEnumerator<Dictionary.Entry<object, ES2Header>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F948 Offset: 0xF3F948 VA: 0xF3F948
	|-Array.InternalEnumerator<Dictionary.Entry<object, ES2Tag>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F980 Offset: 0xF3F980 VA: 0xF3F980
	|-Array.InternalEnumerator<Dictionary.Entry<object, XPathNodeRef>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F9B8 Offset: 0xF3F9B8 VA: 0xF3F9B8
	|-Array.InternalEnumerator<Dictionary.Entry<object, SQLiteConnection.IndexInfo>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3F9F0 Offset: 0xF3F9F0 VA: 0xF3F9F0
	|-Array.InternalEnumerator<Dictionary.Entry<object, bool>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3FA28 Offset: 0xF3FA28 VA: 0xF3FA28
	|-Array.InternalEnumerator<Dictionary.Entry<object, byte>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3FA60 Offset: 0xF3FA60 VA: 0xF3FA60
	|-Array.InternalEnumerator<Dictionary.Entry<object, Decimal>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3FA98 Offset: 0xF3FA98 VA: 0xF3FA98
	|-Array.InternalEnumerator<Dictionary.Entry<object, double>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3FAD0 Offset: 0xF3FAD0 VA: 0xF3FAD0
	|-Array.InternalEnumerator<Dictionary.Entry<object, short>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3FB08 Offset: 0xF3FB08 VA: 0xF3FB08
	|-Array.InternalEnumerator<Dictionary.Entry<object, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3FB40 Offset: 0xF3FB40 VA: 0xF3FB40
	|-Array.InternalEnumerator<Dictionary.Entry<object, Int32Enum>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3FB78 Offset: 0xF3FB78 VA: 0xF3FB78
	|-Array.InternalEnumerator<Dictionary.Entry<object, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3FBB0 Offset: 0xF3FBB0 VA: 0xF3FBB0
	|-Array.InternalEnumerator<Dictionary.Entry<object, ResourceLocator>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3FBE8 Offset: 0xF3FBE8 VA: 0xF3FBE8
	|-Array.InternalEnumerator<Dictionary.Entry<object, float>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3FC20 Offset: 0xF3FC20 VA: 0xF3FC20
	|-Array.InternalEnumerator<Dictionary.Entry<object, uint>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3FC58 Offset: 0xF3FC58 VA: 0xF3FC58
	|-Array.InternalEnumerator<Dictionary.Entry<object, UInt32Enum>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3FC90 Offset: 0xF3FC90 VA: 0xF3FC90
	|-Array.InternalEnumerator<Dictionary.Entry<object, Playable>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3FCC8 Offset: 0xF3FCC8 VA: 0xF3FCC8
	|-Array.InternalEnumerator<Dictionary.Entry<HandleRef, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3FD00 Offset: 0xF3FD00 VA: 0xF3FD00
	|-Array.InternalEnumerator<Dictionary.Entry<float, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3FD38 Offset: 0xF3FD38 VA: 0xF3FD38
	|-Array.InternalEnumerator<Dictionary.Entry<uint, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3FD70 Offset: 0xF3FD70 VA: 0xF3FD70
	|-Array.InternalEnumerator<Dictionary.Entry<uint, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3FDA8 Offset: 0xF3FDA8 VA: 0xF3FDA8
	|-Array.InternalEnumerator<Dictionary.Entry<ValueTuple<object, int>, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3FDE0 Offset: 0xF3FDE0 VA: 0xF3FDE0
	|-Array.InternalEnumerator<Dictionary.Entry<TerrainUtility.TerrainMap.TileCoord, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3FE18 Offset: 0xF3FE18 VA: 0xF3FE18
	|-Array.InternalEnumerator<Dictionary.Entry<Vector2Int, HalfEdgeMesh.HalfEdge>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3FE50 Offset: 0xF3FE50 VA: 0xF3FE50
	|-Array.InternalEnumerator<Dictionary.Entry<Vector3, HalfEdgeMesh.Vertex>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3FE88 Offset: 0xF3FE88 VA: 0xF3FE88
	|-Array.InternalEnumerator<Dictionary.Entry<Vector3, Vector3>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3FED4 Offset: 0xF3FED4 VA: 0xF3FED4
	|-Array.InternalEnumerator<HashSet.Slot<int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3FF20 Offset: 0xF3FF20 VA: 0xF3FF20
	|-Array.InternalEnumerator<HashSet.Slot<Int32Enum>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3FF58 Offset: 0xF3FF58 VA: 0xF3FF58
	|-Array.InternalEnumerator<HashSet.Slot<object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3FF90 Offset: 0xF3FF90 VA: 0xF3FF90
	|-Array.InternalEnumerator<KeyValuePair<ChartSparseDataSource.KeyElement, double>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3FFC8 Offset: 0xF3FFC8 VA: 0xF3FFC8
	|-Array.InternalEnumerator<KeyValuePair<ChartItemIndex, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF40000 Offset: 0xF40000 VA: 0xF40000
	|-Array.InternalEnumerator<KeyValuePair<DoubleVector3, KeyValuePair<object, object>>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF40038 Offset: 0xF40038 VA: 0xF40038
	|-Array.InternalEnumerator<KeyValuePair<CompStatsInfo, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF40070 Offset: 0xF40070 VA: 0xF40070
	|-Array.InternalEnumerator<KeyValuePair<XPathNodeRef, XPathNodeRef>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF400A8 Offset: 0xF400A8 VA: 0xF400A8
	|-Array.InternalEnumerator<KeyValuePair<BSYMMGR.TypeArrayKey, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF400E0 Offset: 0xF400E0 VA: 0xF400E0
	|-Array.InternalEnumerator<KeyValuePair<KeyPair<object, object>, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF40118 Offset: 0xF40118 VA: 0xF40118
	|-Array.InternalEnumerator<KeyValuePair<StructMultiKey<object, object>, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF40150 Offset: 0xF40150 VA: 0xF40150
	|-Array.InternalEnumerator<KeyValuePair<bool, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF40188 Offset: 0xF40188 VA: 0xF40188
	|-Array.InternalEnumerator<KeyValuePair<byte, CupWeekNumInfo>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF401D4 Offset: 0xF401D4 VA: 0xF401D4
	|-Array.InternalEnumerator<KeyValuePair<byte, bool>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF40220 Offset: 0xF40220 VA: 0xF40220
	|-Array.InternalEnumerator<KeyValuePair<byte, byte>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF40258 Offset: 0xF40258 VA: 0xF40258
	|-Array.InternalEnumerator<KeyValuePair<byte, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF40290 Offset: 0xF40290 VA: 0xF40290
	|-Array.InternalEnumerator<KeyValuePair<byte, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF402C8 Offset: 0xF402C8 VA: 0xF402C8
	|-Array.InternalEnumerator<KeyValuePair<byte, float>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF40300 Offset: 0xF40300 VA: 0xF40300
	|-Array.InternalEnumerator<KeyValuePair<KeyValuePair<object, object>, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF40338 Offset: 0xF40338 VA: 0xF40338
	|-Array.InternalEnumerator<KeyValuePair<DateTime, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF40370 Offset: 0xF40370 VA: 0xF40370
	|-Array.InternalEnumerator<KeyValuePair<DateTime, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF403A8 Offset: 0xF403A8 VA: 0xF403A8
	|-Array.InternalEnumerator<KeyValuePair<double, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3D3F4 Offset: 0xF3D3F4 VA: 0xF3D3F4
	|-Array.InternalEnumerator<KeyValuePair<Guid, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3D440 Offset: 0xF3D440 VA: 0xF3D440
	|-Array.InternalEnumerator<KeyValuePair<short, byte>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3D478 Offset: 0xF3D478 VA: 0xF3D478
	|-Array.InternalEnumerator<KeyValuePair<short, DateTime>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3D4B0 Offset: 0xF3D4B0 VA: 0xF3D4B0
	|-Array.InternalEnumerator<KeyValuePair<short, double>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3D4FC Offset: 0xF3D4FC VA: 0xF3D4FC
	|-Array.InternalEnumerator<KeyValuePair<short, short>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3D534 Offset: 0xF3D534 VA: 0xF3D534
	|-Array.InternalEnumerator<KeyValuePair<short, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3D56C Offset: 0xF3D56C VA: 0xF3D56C
	|-Array.InternalEnumerator<KeyValuePair<short, float>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3D5A4 Offset: 0xF3D5A4 VA: 0xF3D5A4
	|-Array.InternalEnumerator<KeyValuePair<int, bool>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3D5DC Offset: 0xF3D5DC VA: 0xF3D5DC
	|-Array.InternalEnumerator<KeyValuePair<int, byte>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3D614 Offset: 0xF3D614 VA: 0xF3D614
	|-Array.InternalEnumerator<KeyValuePair<int, char>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3D64C Offset: 0xF3D64C VA: 0xF3D64C
	|-Array.InternalEnumerator<KeyValuePair<int, KeyValuePair<object, float>>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3D684 Offset: 0xF3D684 VA: 0xF3D684
	|-Array.InternalEnumerator<KeyValuePair<int, DateTime>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3D6BC Offset: 0xF3D6BC VA: 0xF3D6BC
	|-Array.InternalEnumerator<KeyValuePair<int, double>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3D6F4 Offset: 0xF3D6F4 VA: 0xF3D6F4
	|-Array.InternalEnumerator<KeyValuePair<int, short>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3D72C Offset: 0xF3D72C VA: 0xF3D72C
	|-Array.InternalEnumerator<KeyValuePair<int, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3D764 Offset: 0xF3D764 VA: 0xF3D764
	|-Array.InternalEnumerator<KeyValuePair<int, Int32Enum>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3D79C Offset: 0xF3D79C VA: 0xF3D79C
	|-Array.InternalEnumerator<KeyValuePair<int, long>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3D7D4 Offset: 0xF3D7D4 VA: 0xF3D7D4
	|-Array.InternalEnumerator<KeyValuePair<int, IntPtr>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3D80C Offset: 0xF3D80C VA: 0xF3D80C
	|-Array.InternalEnumerator<KeyValuePair<int, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3D844 Offset: 0xF3D844 VA: 0xF3D844
	|-Array.InternalEnumerator<KeyValuePair<int, float>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3D87C Offset: 0xF3D87C VA: 0xF3D87C
	|-Array.InternalEnumerator<KeyValuePair<int, Vector3>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3D8B4 Offset: 0xF3D8B4 VA: 0xF3D8B4
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, bool>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3D8EC Offset: 0xF3D8EC VA: 0xF3D8EC
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, double>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3D924 Offset: 0xF3D924 VA: 0xF3D924
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3D95C Offset: 0xF3D95C VA: 0xF3D95C
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, Int32Enum>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3D994 Offset: 0xF3D994 VA: 0xF3D994
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3D9CC Offset: 0xF3D9CC VA: 0xF3D9CC
	|-Array.InternalEnumerator<KeyValuePair<Int32Enum, float>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3DA04 Offset: 0xF3DA04 VA: 0xF3DA04
	|-Array.InternalEnumerator<KeyValuePair<long, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3DA3C Offset: 0xF3DA3C VA: 0xF3DA3C
	|-Array.InternalEnumerator<KeyValuePair<IntPtr, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3DA74 Offset: 0xF3DA74 VA: 0xF3DA74
	|-Array.InternalEnumerator<KeyValuePair<object, ES2Header>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3DAAC Offset: 0xF3DAAC VA: 0xF3DAAC
	|-Array.InternalEnumerator<KeyValuePair<object, ES2Tag>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3DAE4 Offset: 0xF3DAE4 VA: 0xF3DAE4
	|-Array.InternalEnumerator<KeyValuePair<object, XPathNodeRef>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3DB1C Offset: 0xF3DB1C VA: 0xF3DB1C
	|-Array.InternalEnumerator<KeyValuePair<object, SQLiteConnection.IndexInfo>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3DB54 Offset: 0xF3DB54 VA: 0xF3DB54
	|-Array.InternalEnumerator<KeyValuePair<object, bool>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3DB8C Offset: 0xF3DB8C VA: 0xF3DB8C
	|-Array.InternalEnumerator<KeyValuePair<object, byte>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3DBC4 Offset: 0xF3DBC4 VA: 0xF3DBC4
	|-Array.InternalEnumerator<KeyValuePair<object, Decimal>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3DBFC Offset: 0xF3DBFC VA: 0xF3DBFC
	|-Array.InternalEnumerator<KeyValuePair<object, double>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3DC34 Offset: 0xF3DC34 VA: 0xF3DC34
	|-Array.InternalEnumerator<KeyValuePair<object, short>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3DC6C Offset: 0xF3DC6C VA: 0xF3DC6C
	|-Array.InternalEnumerator<KeyValuePair<object, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3DCA4 Offset: 0xF3DCA4 VA: 0xF3DCA4
	|-Array.InternalEnumerator<KeyValuePair<object, Int32Enum>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3DCDC Offset: 0xF3DCDC VA: 0xF3DCDC
	|-Array.InternalEnumerator<KeyValuePair<object, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3DD14 Offset: 0xF3DD14 VA: 0xF3DD14
	|-Array.InternalEnumerator<KeyValuePair<object, ResourceLocator>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3DD4C Offset: 0xF3DD4C VA: 0xF3DD4C
	|-Array.InternalEnumerator<KeyValuePair<object, float>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3DD84 Offset: 0xF3DD84 VA: 0xF3DD84
	|-Array.InternalEnumerator<KeyValuePair<object, uint>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3DDBC Offset: 0xF3DDBC VA: 0xF3DDBC
	|-Array.InternalEnumerator<KeyValuePair<object, UInt32Enum>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3DDF4 Offset: 0xF3DDF4 VA: 0xF3DDF4
	|-Array.InternalEnumerator<KeyValuePair<object, Playable>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3DE2C Offset: 0xF3DE2C VA: 0xF3DE2C
	|-Array.InternalEnumerator<KeyValuePair<HandleRef, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3DE64 Offset: 0xF3DE64 VA: 0xF3DE64
	|-Array.InternalEnumerator<KeyValuePair<float, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3DE9C Offset: 0xF3DE9C VA: 0xF3DE9C
	|-Array.InternalEnumerator<KeyValuePair<uint, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3DED4 Offset: 0xF3DED4 VA: 0xF3DED4
	|-Array.InternalEnumerator<KeyValuePair<uint, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3DF0C Offset: 0xF3DF0C VA: 0xF3DF0C
	|-Array.InternalEnumerator<KeyValuePair<ValueTuple<object, int>, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3DF44 Offset: 0xF3DF44 VA: 0xF3DF44
	|-Array.InternalEnumerator<KeyValuePair<TerrainUtility.TerrainMap.TileCoord, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3DF7C Offset: 0xF3DF7C VA: 0xF3DF7C
	|-Array.InternalEnumerator<KeyValuePair<Vector2Int, HalfEdgeMesh.HalfEdge>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3DFB4 Offset: 0xF3DFB4 VA: 0xF3DFB4
	|-Array.InternalEnumerator<KeyValuePair<Vector3, HalfEdgeMesh.Vertex>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3DFEC Offset: 0xF3DFEC VA: 0xF3DFEC
	|-Array.InternalEnumerator<KeyValuePair<Vector3, Vector3>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E024 Offset: 0xF3E024 VA: 0xF3E024
	|-Array.InternalEnumerator<Hashtable.bucket>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E05C Offset: 0xF3E05C VA: 0xF3E05C
	|-Array.InternalEnumerator<AttributeCollection.AttributeEntry>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E094 Offset: 0xF3E094 VA: 0xF3E094
	|-Array.InternalEnumerator<DataError.ColumnError>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E0CC Offset: 0xF3E0CC VA: 0xF3E0CC
	|-Array.InternalEnumerator<ExpressionParser.ReservedWords>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E104 Offset: 0xF3E104 VA: 0xF3E104
	|-Array.InternalEnumerator<IndexField>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E13C Offset: 0xF3E13C VA: 0xF3E13C
	|-Array.InternalEnumerator<RBTree.Node<int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E174 Offset: 0xF3E174 VA: 0xF3E174
	|-Array.InternalEnumerator<RBTree.Node<object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E1AC Offset: 0xF3E1AC VA: 0xF3E1AC
	|-Array.InternalEnumerator<SqlBinary>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E1F8 Offset: 0xF3E1F8 VA: 0xF3E1F8
	|-Array.InternalEnumerator<SqlBoolean>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E244 Offset: 0xF3E244 VA: 0xF3E244
	|-Array.InternalEnumerator<SqlByte>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E290 Offset: 0xF3E290 VA: 0xF3E290
	|-Array.InternalEnumerator<SqlDateTime>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E2C8 Offset: 0xF3E2C8 VA: 0xF3E2C8
	|-Array.InternalEnumerator<SqlDecimal>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E300 Offset: 0xF3E300 VA: 0xF3E300
	|-Array.InternalEnumerator<SqlDouble>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E338 Offset: 0xF3E338 VA: 0xF3E338
	|-Array.InternalEnumerator<SqlGuid>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E384 Offset: 0xF3E384 VA: 0xF3E384
	|-Array.InternalEnumerator<SqlInt16>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E3BC Offset: 0xF3E3BC VA: 0xF3E3BC
	|-Array.InternalEnumerator<SqlInt32>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E3F4 Offset: 0xF3E3F4 VA: 0xF3E3F4
	|-Array.InternalEnumerator<SqlInt64>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E42C Offset: 0xF3E42C VA: 0xF3E42C
	|-Array.InternalEnumerator<SqlMoney>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E464 Offset: 0xF3E464 VA: 0xF3E464
	|-Array.InternalEnumerator<SqlSingle>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E49C Offset: 0xF3E49C VA: 0xF3E49C
	|-Array.InternalEnumerator<SqlString>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E4D4 Offset: 0xF3E4D4 VA: 0xF3E4D4
	|-Array.InternalEnumerator<DateTime>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E50C Offset: 0xF3E50C VA: 0xF3E50C
	|-Array.InternalEnumerator<DateTimeOffset>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E544 Offset: 0xF3E544 VA: 0xF3E544
	|-Array.InternalEnumerator<Decimal>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E57C Offset: 0xF3E57C VA: 0xF3E57C
	|-Array.InternalEnumerator<double>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E5B4 Offset: 0xF3E5B4 VA: 0xF3E5B4
	|-Array.InternalEnumerator<BindingRestrictions.TestBuilder.AndNode>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E5EC Offset: 0xF3E5EC VA: 0xF3E5EC
	|-Array.InternalEnumerator<CalendricalCalculationsHelper.EphemerisCorrectionAlgorithmMap>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E624 Offset: 0xF3E624 VA: 0xF3E624
	|-Array.InternalEnumerator<InternalCodePageDataItem>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E65C Offset: 0xF3E65C VA: 0xF3E65C
	|-Array.InternalEnumerator<InternalEncodingDataItem>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E694 Offset: 0xF3E694 VA: 0xF3E694
	|-Array.InternalEnumerator<TimeSpanParse.TimeSpanToken>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E6CC Offset: 0xF3E6CC VA: 0xF3E6CC
	|-Array.InternalEnumerator<UmAlQuraCalendar.DateMapping>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E704 Offset: 0xF3E704 VA: 0xF3E704
	|-Array.InternalEnumerator<Guid>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E73C Offset: 0xF3E73C VA: 0xF3E73C
	|-Array.InternalEnumerator<ZipGenericExtraField>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E774 Offset: 0xF3E774 VA: 0xF3E774
	|-Array.InternalEnumerator<short>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E7AC Offset: 0xF3E7AC VA: 0xF3E7AC
	|-Array.InternalEnumerator<int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E7E4 Offset: 0xF3E7E4 VA: 0xF3E7E4
	|-Array.InternalEnumerator<Int32Enum>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E81C Offset: 0xF3E81C VA: 0xF3E81C
	|-Array.InternalEnumerator<long>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E854 Offset: 0xF3E854 VA: 0xF3E854
	|-Array.InternalEnumerator<IntPtr>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E88C Offset: 0xF3E88C VA: 0xF3E88C
	|-Array.InternalEnumerator<InterpretedFrameInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E8C4 Offset: 0xF3E8C4 VA: 0xF3E8C4
	|-Array.InternalEnumerator<LocalDefinition>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E910 Offset: 0xF3E910 VA: 0xF3E910
	|-Array.InternalEnumerator<RuntimeLabel>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E948 Offset: 0xF3E948 VA: 0xF3E948
	|-Array.InternalEnumerator<Set.Slot<LeagueWeekNumInfo>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E994 Offset: 0xF3E994 VA: 0xF3E994
	|-Array.InternalEnumerator<Set.Slot<char>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3E9E0 Offset: 0xF3E9E0 VA: 0xF3E9E0
	|-Array.InternalEnumerator<Set.Slot<int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3EA18 Offset: 0xF3EA18 VA: 0xF3EA18
	|-Array.InternalEnumerator<Set.Slot<object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3EA50 Offset: 0xF3EA50 VA: 0xF3EA50
	|-Array.InternalEnumerator<CookieTokenizer.RecognizedAttribute>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3EA88 Offset: 0xF3EA88 VA: 0xF3EA88
	|-Array.InternalEnumerator<HeaderVariantInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3EAC0 Offset: 0xF3EAC0 VA: 0xF3EAC0
	|-Array.InternalEnumerator<Socket.WSABUF>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3EAF8 Offset: 0xF3EAF8 VA: 0xF3EAF8
	|-Array.InternalEnumerator<BigInteger>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3EB30 Offset: 0xF3EB30 VA: 0xF3EB30
	|-Array.InternalEnumerator<object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3EB68 Offset: 0xF3EB68 VA: 0xF3EB68
	|-Array.InternalEnumerator<ParameterizedStrings.FormatParam>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3EBA0 Offset: 0xF3EBA0 VA: 0xF3EBA0
	|-Array.InternalEnumerator<CustomAttributeNamedArgument>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3EBD8 Offset: 0xF3EBD8 VA: 0xF3EBD8
	|-Array.InternalEnumerator<CustomAttributeTypedArgument>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF358FC Offset: 0xF358FC VA: 0xF358FC
	|-Array.InternalEnumerator<ParameterModifier>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF35934 Offset: 0xF35934 VA: 0xF35934
	|-Array.InternalEnumerator<ResourceLocator>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3596C Offset: 0xF3596C VA: 0xF3596C
	|-Array.InternalEnumerator<Ephemeron>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF359B8 Offset: 0xF359B8 VA: 0xF359B8
	|-Array.InternalEnumerator<GCHandle>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF359F0 Offset: 0xF359F0 VA: 0xF359F0
	|-Array.InternalEnumerator<HandleRef>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF35A28 Offset: 0xF35A28 VA: 0xF35A28
	|-Array.InternalEnumerator<sbyte>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF35A60 Offset: 0xF35A60 VA: 0xF35A60
	|-Array.InternalEnumerator<X509ChainStatus>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF35A98 Offset: 0xF35A98 VA: 0xF35A98
	|-Array.InternalEnumerator<float>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF35AE4 Offset: 0xF35AE4 VA: 0xF35AE4
	|-Array.InternalEnumerator<RegexCharClass.LowerCaseMapping>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF35B1C Offset: 0xF35B1C VA: 0xF35B1C
	|-Array.InternalEnumerator<CancellationTokenRegistration>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF35B54 Offset: 0xF35B54 VA: 0xF35B54
	|-Array.InternalEnumerator<TimeSpan>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF35B8C Offset: 0xF35B8C VA: 0xF35B8C
	|-Array.InternalEnumerator<ushort>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF35BC4 Offset: 0xF35BC4 VA: 0xF35BC4
	|-Array.InternalEnumerator<UInt16Enum>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF35BFC Offset: 0xF35BFC VA: 0xF35BFC
	|-Array.InternalEnumerator<uint>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF35C34 Offset: 0xF35C34 VA: 0xF35C34
	|-Array.InternalEnumerator<UInt32Enum>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF35C6C Offset: 0xF35C6C VA: 0xF35C6C
	|-Array.InternalEnumerator<ulong>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF35CA4 Offset: 0xF35CA4 VA: 0xF35CA4
	|-Array.InternalEnumerator<ValueTuple<int, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF35CDC Offset: 0xF35CDC VA: 0xF35CDC
	|-Array.InternalEnumerator<ValueTuple<object, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF35D14 Offset: 0xF35D14 VA: 0xF35D14
	|-Array.InternalEnumerator<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF35D4C Offset: 0xF35D4C VA: 0xF35D4C
	|-Array.InternalEnumerator<ValueTuple<float, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF35D84 Offset: 0xF35D84 VA: 0xF35D84
	|-Array.InternalEnumerator<XHashtable.XHashtableState.Entry<object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF35DBC Offset: 0xF35DBC VA: 0xF35DBC
	|-Array.InternalEnumerator<FacetsChecker.FacetsCompiler.Map>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF35DF4 Offset: 0xF35DF4 VA: 0xF35DF4
	|-Array.InternalEnumerator<RangePositionInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF35E2C Offset: 0xF35E2C VA: 0xF35E2C
	|-Array.InternalEnumerator<SequenceNode.SequenceConstructPosContext>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF35E64 Offset: 0xF35E64 VA: 0xF35E64
	|-Array.InternalEnumerator<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF35E9C Offset: 0xF35E9C VA: 0xF35E9C
	|-Array.InternalEnumerator<XmlEventCache.XmlEvent>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF35ED4 Offset: 0xF35ED4 VA: 0xF35ED4
	|-Array.InternalEnumerator<XmlNamespaceManager.NamespaceDeclaration>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF35F0C Offset: 0xF35F0C VA: 0xF35F0C
	|-Array.InternalEnumerator<XmlNodeReaderNavigator.VirtualAttribute>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF35F44 Offset: 0xF35F44 VA: 0xF35F44
	|-Array.InternalEnumerator<XmlSqlBinaryReader.AttrInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF35F7C Offset: 0xF35F7C VA: 0xF35F7C
	|-Array.InternalEnumerator<XmlSqlBinaryReader.ElemInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF35FB4 Offset: 0xF35FB4 VA: 0xF35FB4
	|-Array.InternalEnumerator<XmlSqlBinaryReader.QName>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF35FEC Offset: 0xF35FEC VA: 0xF35FEC
	|-Array.InternalEnumerator<XmlTextReaderImpl.ParsingState>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36024 Offset: 0xF36024 VA: 0xF36024
	|-Array.InternalEnumerator<XmlTextWriter.Namespace>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3605C Offset: 0xF3605C VA: 0xF3605C
	|-Array.InternalEnumerator<XmlTextWriter.TagInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36094 Offset: 0xF36094 VA: 0xF36094
	|-Array.InternalEnumerator<XmlWellFormedWriter.AttrName>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF360CC Offset: 0xF360CC VA: 0xF360CC
	|-Array.InternalEnumerator<XmlWellFormedWriter.ElementScope>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36104 Offset: 0xF36104 VA: 0xF36104
	|-Array.InternalEnumerator<XmlWellFormedWriter.Namespace>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3613C Offset: 0xF3613C VA: 0xF3613C
	|-Array.InternalEnumerator<MaterialReference>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36174 Offset: 0xF36174 VA: 0xF36174
	|-Array.InternalEnumerator<RichTextTagAttribute>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF361AC Offset: 0xF361AC VA: 0xF361AC
	|-Array.InternalEnumerator<TexturePacker.SpriteData>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF361E4 Offset: 0xF361E4 VA: 0xF361E4
	|-Array.InternalEnumerator<TMP_CharacterInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3621C Offset: 0xF3621C VA: 0xF3621C
	|-Array.InternalEnumerator<TMP_FontWeightPair>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36254 Offset: 0xF36254 VA: 0xF36254
	|-Array.InternalEnumerator<TMP_LineInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3628C Offset: 0xF3628C VA: 0xF3628C
	|-Array.InternalEnumerator<TMP_LinkInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF362C4 Offset: 0xF362C4 VA: 0xF362C4
	|-Array.InternalEnumerator<TMP_MeshInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF362FC Offset: 0xF362FC VA: 0xF362FC
	|-Array.InternalEnumerator<TMP_PageInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36348 Offset: 0xF36348 VA: 0xF36348
	|-Array.InternalEnumerator<TMP_Text.UnicodeChar>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36380 Offset: 0xF36380 VA: 0xF36380
	|-Array.InternalEnumerator<TMP_WordInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF363B8 Offset: 0xF363B8 VA: 0xF363B8
	|-Array.InternalEnumerator<MoreButton.PopupMenuItem>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF363F0 Offset: 0xF363F0 VA: 0xF363F0
	|-Array.InternalEnumerator<Settings.NotificationProfile>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36428 Offset: 0xF36428 VA: 0xF36428
	|-Array.InternalEnumerator<AnimatorClipInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36460 Offset: 0xF36460 VA: 0xF36460
	|-Array.InternalEnumerator<BeforeRenderHelper.OrderBlock>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36498 Offset: 0xF36498 VA: 0xF36498
	|-Array.InternalEnumerator<BoneWeight>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF364D0 Offset: 0xF364D0 VA: 0xF364D0
	|-Array.InternalEnumerator<BoundingSphere>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3651C Offset: 0xF3651C VA: 0xF3651C
	|-Array.InternalEnumerator<Color32>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36554 Offset: 0xF36554 VA: 0xF36554
	|-Array.InternalEnumerator<Color>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3658C Offset: 0xF3658C VA: 0xF3658C
	|-Array.InternalEnumerator<CombineInstance>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF365C4 Offset: 0xF365C4 VA: 0xF365C4
	|-Array.InternalEnumerator<ContactPoint2D>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF365FC Offset: 0xF365FC VA: 0xF365FC
	|-Array.InternalEnumerator<ContactPoint>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36634 Offset: 0xF36634 VA: 0xF36634
	|-Array.InternalEnumerator<RaycastResult>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3666C Offset: 0xF3666C VA: 0xF3666C
	|-Array.InternalEnumerator<LightDataGI>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF366B8 Offset: 0xF366B8 VA: 0xF366B8
	|-Array.InternalEnumerator<RenderGraphMutableResource>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF366F0 Offset: 0xF366F0 VA: 0xF366F0
	|-Array.InternalEnumerator<RenderGraphResource>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36728 Offset: 0xF36728 VA: 0xF36728
	|-Array.InternalEnumerator<RenderGraphResourceRegistry.RendererListResource>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36760 Offset: 0xF36760 VA: 0xF36760
	|-Array.InternalEnumerator<RenderGraphResourceRegistry.TextureResource>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36798 Offset: 0xF36798 VA: 0xF36798
	|-Array.InternalEnumerator<ContourVertex>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF367D0 Offset: 0xF367D0 VA: 0xF367D0
	|-Array.InternalEnumerator<Light2DBlendStyle>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36808 Offset: 0xF36808 VA: 0xF36808
	|-Array.InternalEnumerator<ShadowUtility.Edge>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36840 Offset: 0xF36840 VA: 0xF36840
	|-Array.InternalEnumerator<TerrainUtility.TerrainMap.TileCoord>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36878 Offset: 0xF36878 VA: 0xF36878
	|-Array.InternalEnumerator<GradientAlphaKey>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF368B0 Offset: 0xF368B0 VA: 0xF368B0
	|-Array.InternalEnumerator<GradientColorKey>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF368E8 Offset: 0xF368E8 VA: 0xF368E8
	|-Array.InternalEnumerator<Keyframe>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36934 Offset: 0xF36934 VA: 0xF36934
	|-Array.InternalEnumerator<LayerMask>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3696C Offset: 0xF3696C VA: 0xF3696C
	|-Array.InternalEnumerator<PlayerLoopSystem>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF369A4 Offset: 0xF369A4 VA: 0xF369A4
	|-Array.InternalEnumerator<Matrix4x4>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF369DC Offset: 0xF369DC VA: 0xF369DC
	|-Array.InternalEnumerator<ParticleSystem.Particle>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36A14 Offset: 0xF36A14 VA: 0xF36A14
	|-Array.InternalEnumerator<Plane>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36A4C Offset: 0xF36A4C VA: 0xF36A4C
	|-Array.InternalEnumerator<Playable>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36A84 Offset: 0xF36A84 VA: 0xF36A84
	|-Array.InternalEnumerator<PlayableBinding>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36ABC Offset: 0xF36ABC VA: 0xF36ABC
	|-Array.InternalEnumerator<Quaternion>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36AF4 Offset: 0xF36AF4 VA: 0xF36AF4
	|-Array.InternalEnumerator<RaycastHit2D>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36B2C Offset: 0xF36B2C VA: 0xF36B2C
	|-Array.InternalEnumerator<RaycastHit>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36B78 Offset: 0xF36B78 VA: 0xF36B78
	|-Array.InternalEnumerator<BatchVisibility>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36BB0 Offset: 0xF36BB0 VA: 0xF36BB0
	|-Array.InternalEnumerator<RenderTargetIdentifier>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36BFC Offset: 0xF36BFC VA: 0xF36BFC
	|-Array.InternalEnumerator<ShaderKeyword>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36C48 Offset: 0xF36C48 VA: 0xF36C48
	|-Array.InternalEnumerator<ShaderTagId>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36C94 Offset: 0xF36C94 VA: 0xF36C94
	|-Array.InternalEnumerator<RenderTargetHandle>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36CCC Offset: 0xF36CCC VA: 0xF36CCC
	|-Array.InternalEnumerator<ShaderInput.LightData>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36D04 Offset: 0xF36D04 VA: 0xF36D04
	|-Array.InternalEnumerator<ShaderInput.ShadowData>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36D3C Offset: 0xF36D3C VA: 0xF36D3C
	|-Array.InternalEnumerator<ShadowSliceData>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36D74 Offset: 0xF36D74 VA: 0xF36D74
	|-Array.InternalEnumerator<VisibleLight>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36DAC Offset: 0xF36DAC VA: 0xF36DAC
	|-Array.InternalEnumerator<SendMouseEvents.HitInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36DF8 Offset: 0xF36DF8 VA: 0xF36DF8
	|-Array.InternalEnumerator<SortingLayer>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36E30 Offset: 0xF36E30 VA: 0xF36E30
	|-Array.InternalEnumerator<GlyphRect>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36E68 Offset: 0xF36E68 VA: 0xF36E68
	|-Array.InternalEnumerator<GlyphMarshallingStruct>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36EA0 Offset: 0xF36EA0 VA: 0xF36EA0
	|-Array.InternalEnumerator<GlyphPairAdjustmentRecord>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36ED8 Offset: 0xF36ED8 VA: 0xF36ED8
	|-Array.InternalEnumerator<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36F10 Offset: 0xF36F10 VA: 0xF36F10
	|-Array.InternalEnumerator<IntervalTreeNode>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36F48 Offset: 0xF36F48 VA: 0xF36F48
	|-Array.InternalEnumerator<IntervalTree.Entry<object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36F80 Offset: 0xF36F80 VA: 0xF36F80
	|-Array.InternalEnumerator<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36FB8 Offset: 0xF36FB8 VA: 0xF36FB8
	|-Array.InternalEnumerator<Touch>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF36FF0 Offset: 0xF36FF0 VA: 0xF36FF0
	|-Array.InternalEnumerator<ColorBlock>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF37028 Offset: 0xF37028 VA: 0xF37028
	|-Array.InternalEnumerator<Navigation>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF37060 Offset: 0xF37060 VA: 0xF37060
	|-Array.InternalEnumerator<SpriteState>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF37098 Offset: 0xF37098 VA: 0xF37098
	|-Array.InternalEnumerator<UICharInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF370D0 Offset: 0xF370D0 VA: 0xF370D0
	|-Array.InternalEnumerator<UILineInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF37108 Offset: 0xF37108 VA: 0xF37108
	|-Array.InternalEnumerator<UIVertex>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF37140 Offset: 0xF37140 VA: 0xF37140
	|-Array.InternalEnumerator<UnitySynchronizationContext.WorkRequest>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF37178 Offset: 0xF37178 VA: 0xF37178
	|-Array.InternalEnumerator<Vector2>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF5E428 Offset: 0xF5E428 VA: 0xF5E428
	|-Array.InternalEnumerator<Vector2Int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF5E460 Offset: 0xF5E460 VA: 0xF5E460
	|-Array.InternalEnumerator<Vector3>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF5E4AC Offset: 0xF5E4AC VA: 0xF5E4AC
	|-Array.InternalEnumerator<Vector3Int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF5E4E4 Offset: 0xF5E4E4 VA: 0xF5E4E4
	|-Array.InternalEnumerator<Vector4>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF5E51C Offset: 0xF5E51C VA: 0xF5E51C
	|-Array.InternalEnumerator<jvalue>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF5E554 Offset: 0xF5E554 VA: 0xF5E554
	|-Array.InternalEnumerator<paragraph>.System.Collections.IEnumerator.get_Current
	*/
}

// Namespace: 
