// namespace: (global)
// kind: class
// source: dump.cs lines 27019-35361

internal class Array.EmptyInternalEnumerator<T> : IEnumerator<T>, IDisposable, IEnumerator // TypeDefIndex: 117
{
	// Fields
	public static readonly Array.EmptyInternalEnumerator<T> Value; // 0x0

	// Properties
	public T Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23FA938 Offset: 0x23FA938 VA: 0x23FA938
	|-Array.EmptyInternalEnumerator<BidStackData>.Dispose
	|
	|-RVA: 0x23FAB20 Offset: 0x23FAB20 VA: 0x23FAB20
	|-Array.EmptyInternalEnumerator<ButtonInfo>.Dispose
	|
	|-RVA: 0x23FACF8 Offset: 0x23FACF8 VA: 0x23FACF8
	|-Array.EmptyInternalEnumerator<CandleChartData.CandleValue>.Dispose
	|
	|-RVA: 0x23FAEE0 Offset: 0x23FAEE0 VA: 0x23FAEE0
	|-Array.EmptyInternalEnumerator<ChartSparseDataSource.KeyElement>.Dispose
	|
	|-RVA: 0x23FB0B8 Offset: 0x23FB0B8 VA: 0x23FB0B8
	|-Array.EmptyInternalEnumerator<ChartItemIndex>.Dispose
	|
	|-RVA: 0x23FB288 Offset: 0x23FB288 VA: 0x23FB288
	|-Array.EmptyInternalEnumerator<DoubleVector2>.Dispose
	|
	|-RVA: 0x23FB460 Offset: 0x23FB460 VA: 0x23FB460
	|-Array.EmptyInternalEnumerator<DoubleVector3>.Dispose
	|
	|-RVA: 0x23FB63C Offset: 0x23FB63C VA: 0x23FB63C
	|-Array.EmptyInternalEnumerator<MixedSeriesGenericValue>.Dispose
	|
	|-RVA: 0x23FB824 Offset: 0x23FB824 VA: 0x23FB824
	|-Array.EmptyInternalEnumerator<ChosenLeague.ClubValue>.Dispose
	|
	|-RVA: 0x23FB9F4 Offset: 0x23FB9F4 VA: 0x23FB9F4
	|-Array.EmptyInternalEnumerator<CameraState.CustomBlendable>.Dispose
	|
	|-RVA: 0x23FBBCC Offset: 0x23FBBCC VA: 0x23FBBCC
	|-Array.EmptyInternalEnumerator<CinemachineBlendListCamera.Instruction>.Dispose
	|
	|-RVA: 0x23FBDAC Offset: 0x23FBDAC VA: 0x23FBDAC
	|-Array.EmptyInternalEnumerator<CinemachineBlenderSettings.CustomBlend>.Dispose
	|
	|-RVA: 0x23FBF8C Offset: 0x23FBF8C VA: 0x23FBF8C
	|-Array.EmptyInternalEnumerator<CinemachineClearShot.Pair>.Dispose
	|
	|-RVA: 0x23FC15C Offset: 0x23FC15C VA: 0x23FC15C
	|-Array.EmptyInternalEnumerator<CinemachineFreeLook.Orbit>.Dispose
	|
	|-RVA: 0x23FC32C Offset: 0x23FC32C VA: 0x23FC32C
	|-Array.EmptyInternalEnumerator<CinemachinePath.Waypoint>.Dispose
	|
	|-RVA: 0x23FC514 Offset: 0x23FC514 VA: 0x23FC514
	|-Array.EmptyInternalEnumerator<CinemachineSmoothPath.Waypoint>.Dispose
	|
	|-RVA: 0x23FC6F0 Offset: 0x23FC6F0 VA: 0x23FC6F0
	|-Array.EmptyInternalEnumerator<CinemachineStateDrivenCamera.HashPair>.Dispose
	|
	|-RVA: 0x23FC8C0 Offset: 0x23FC8C0 VA: 0x23FC8C0
	|-Array.EmptyInternalEnumerator<CinemachineStateDrivenCamera.Instruction>.Dispose
	|
	|-RVA: 0x23FCAA8 Offset: 0x23FCAA8 VA: 0x23FCAA8
	|-Array.EmptyInternalEnumerator<CinemachineStateDrivenCamera.ParentHash>.Dispose
	|
	|-RVA: 0x23FCC78 Offset: 0x23FCC78 VA: 0x23FCC78
	|-Array.EmptyInternalEnumerator<CinemachineTargetGroup.Target>.Dispose
	|
	|-RVA: 0x23FCE50 Offset: 0x23FCE50 VA: 0x23FCE50
	|-Array.EmptyInternalEnumerator<NoiseSettings.TransformNoiseParams>.Dispose
	|
	|-RVA: 0x23FD03C Offset: 0x23FD03C VA: 0x23FD03C
	|-Array.EmptyInternalEnumerator<HeadingTracker.Item>.Dispose
	|
	|-RVA: 0x23FD224 Offset: 0x23FD224 VA: 0x23FD224
	|-Array.EmptyInternalEnumerator<CompStatsInfo>.Dispose
	|
	|-RVA: 0x23FD3F4 Offset: 0x23FD3F4 VA: 0x23FD3F4
	|-Array.EmptyInternalEnumerator<CupTeamsInfo>.Dispose
	|
	|-RVA: 0x23FD5CC Offset: 0x23FD5CC VA: 0x23FD5CC
	|-Array.EmptyInternalEnumerator<CupWeekNumInfo>.Dispose
	|
	|-RVA: 0x23FD7A4 Offset: 0x23FD7A4 VA: 0x23FD7A4
	|-Array.EmptyInternalEnumerator<ES2Header>.Dispose
	|
	|-RVA: 0x23FD98C Offset: 0x23FD98C VA: 0x23FD98C
	|-Array.EmptyInternalEnumerator<ES2Tag>.Dispose
	|
	|-RVA: 0x23FDB78 Offset: 0x23FDB78 VA: 0x23FDB78
	|-Array.EmptyInternalEnumerator<FacilityBuilding.Paths>.Dispose
	|
	|-RVA: 0x23FDD60 Offset: 0x23FDD60 VA: 0x23FDD60
	|-Array.EmptyInternalEnumerator<GifFrames.Frame>.Dispose
	|
	|-RVA: 0x23FDF48 Offset: 0x23FDF48 VA: 0x23FDF48
	|-Array.EmptyInternalEnumerator<GifFrames.TextureColors>.Dispose
	|
	|-RVA: 0x23FE120 Offset: 0x23FE120 VA: 0x23FE120
	|-Array.EmptyInternalEnumerator<GifImageDesc>.Dispose
	|
	|-RVA: 0x23FE308 Offset: 0x23FE308 VA: 0x23FE308
	|-Array.EmptyInternalEnumerator<GraphPreset.BarChartColour>.Dispose
	|
	|-RVA: 0x23FE4E4 Offset: 0x23FE4E4 VA: 0x23FE4E4
	|-Array.EmptyInternalEnumerator<GraphPreset.LineGraphColour>.Dispose
	|
	|-RVA: 0x23FE6C0 Offset: 0x23FE6C0 VA: 0x23FE6C0
	|-Array.EmptyInternalEnumerator<GraphPreset.PieChartColour>.Dispose
	|
	|-RVA: 0x23FE89C Offset: 0x23FE89C VA: 0x23FE89C
	|-Array.EmptyInternalEnumerator<GraphPreset.RadarChartColour>.Dispose
	|
	|-RVA: 0x23FEA78 Offset: 0x23FEA78 VA: 0x23FEA78
	|-Array.EmptyInternalEnumerator<GraphVisualData.LineGraphData>.Dispose
	|
	|-RVA: 0x23FEC60 Offset: 0x23FEC60 VA: 0x23FEC60
	|-Array.EmptyInternalEnumerator<LeagueWeekNumInfo>.Dispose
	|
	|-RVA: 0x23FEE30 Offset: 0x23FEE30 VA: 0x23FEE30
	|-Array.EmptyInternalEnumerator<XPathNode>.Dispose
	|
	|-RVA: 0x23FF010 Offset: 0x23FF010 VA: 0x23FF010
	|-Array.EmptyInternalEnumerator<XPathNodeRef>.Dispose
	|
	|-RVA: 0x23FF1E8 Offset: 0x23FF1E8 VA: 0x23FF1E8
	|-Array.EmptyInternalEnumerator<ArgumentObject>.Dispose
	|
	|-RVA: 0x23FF3D0 Offset: 0x23FF3D0 VA: 0x23FF3D0
	|-Array.EmptyInternalEnumerator<BSYMMGR.TypeArrayKey>.Dispose
	|
	|-RVA: 0x23FF5A8 Offset: 0x23FF5A8 VA: 0x23FF5A8
	|-Array.EmptyInternalEnumerator<ConstVal>.Dispose
	|
	|-RVA: 0x23FF778 Offset: 0x23FF778 VA: 0x23FF778
	|-Array.EmptyInternalEnumerator<KeyPair<object, object>>.Dispose
	|
	|-RVA: 0x23FF950 Offset: 0x23FF950 VA: 0x23FF950
	|-Array.EmptyInternalEnumerator<CodePointIndexer.TableRange>.Dispose
	|
	|-RVA: 0x23FFB38 Offset: 0x23FFB38 VA: 0x23FFB38
	|-Array.EmptyInternalEnumerator<JsonPosition>.Dispose
	|
	|-RVA: 0x23FFD20 Offset: 0x23FFD20 VA: 0x23FFD20
	|-Array.EmptyInternalEnumerator<StructMultiKey<object, object>>.Dispose
	|
	|-RVA: 0x23FFEF8 Offset: 0x23FFEF8 VA: 0x23FFEF8
	|-Array.EmptyInternalEnumerator<Aabb>.Dispose
	|
	|-RVA: 0x24000D8 Offset: 0x24000D8 VA: 0x24000D8
	|-Array.EmptyInternalEnumerator<AffineTransform>.Dispose
	|
	|-RVA: 0x24002C0 Offset: 0x24002C0 VA: 0x24002C0
	|-Array.EmptyInternalEnumerator<BIHNode>.Dispose
	|
	|-RVA: 0x24004A8 Offset: 0x24004A8 VA: 0x24004A8
	|-Array.EmptyInternalEnumerator<CellSpan>.Dispose
	|
	|-RVA: 0x2400688 Offset: 0x2400688 VA: 0x2400688
	|-Array.EmptyInternalEnumerator<ColliderRigidbody>.Dispose
	|
	|-RVA: 0x2400870 Offset: 0x2400870 VA: 0x2400870
	|-Array.EmptyInternalEnumerator<ColliderShape>.Dispose
	|
	|-RVA: 0x2400A58 Offset: 0x2400A58 VA: 0x2400A58
	|-Array.EmptyInternalEnumerator<CollisionMaterial>.Dispose
	|
	|-RVA: 0x2400C38 Offset: 0x2400C38 VA: 0x2400C38
	|-Array.EmptyInternalEnumerator<DFNode>.Dispose
	|
	|-RVA: 0x2400E20 Offset: 0x2400E20 VA: 0x2400E20
	|-Array.EmptyInternalEnumerator<DistanceFieldHeader>.Dispose
	|
	|-RVA: 0x2400FF0 Offset: 0x2400FF0 VA: 0x2400FF0
	|-Array.EmptyInternalEnumerator<Edge>.Dispose
	|
	|-RVA: 0x24011DC Offset: 0x24011DC VA: 0x24011DC
	|-Array.EmptyInternalEnumerator<EdgeMeshHeader>.Dispose
	|
	|-RVA: 0x24013C4 Offset: 0x24013C4 VA: 0x24013C4
	|-Array.EmptyInternalEnumerator<HalfEdgeMesh.Face>.Dispose
	|
	|-RVA: 0x2401594 Offset: 0x2401594 VA: 0x2401594
	|-Array.EmptyInternalEnumerator<HalfEdgeMesh.HalfEdge>.Dispose
	|
	|-RVA: 0x240177C Offset: 0x240177C VA: 0x240177C
	|-Array.EmptyInternalEnumerator<HalfEdgeMesh.Vertex>.Dispose
	|
	|-RVA: 0x2401964 Offset: 0x2401964 VA: 0x2401964
	|-Array.EmptyInternalEnumerator<HeightFieldHeader>.Dispose
	|
	|-RVA: 0x2401B34 Offset: 0x2401B34 VA: 0x2401B34
	|-Array.EmptyInternalEnumerator<StructuralConstraint>.Dispose
	|
	|-RVA: 0x2401D0C Offset: 0x2401D0C VA: 0x2401D0C
	|-Array.EmptyInternalEnumerator<Triangle>.Dispose
	|
	|-RVA: 0x2401EF4 Offset: 0x2401EF4 VA: 0x2401EF4
	|-Array.EmptyInternalEnumerator<TriangleMeshHeader>.Dispose
	|
	|-RVA: 0x24020DC Offset: 0x24020DC VA: 0x24020DC
	|-Array.EmptyInternalEnumerator<VInt4>.Dispose
	|
	|-RVA: 0x24022B4 Offset: 0x24022B4 VA: 0x24022B4
	|-Array.EmptyInternalEnumerator<Oni.Contact>.Dispose
	|
	|-RVA: 0x240249C Offset: 0x240249C VA: 0x240249C
	|-Array.EmptyInternalEnumerator<Oni.ProfileInfo>.Dispose
	|
	|-RVA: 0x240267C Offset: 0x240267C VA: 0x240267C
	|-Array.EmptyInternalEnumerator<PlayerConcernDebug.ClubConcernCount>.Dispose
	|
	|-RVA: 0x240285C Offset: 0x240285C VA: 0x240285C
	|-Array.EmptyInternalEnumerator<AnimationWarping.Warp>.Dispose
	|
	|-RVA: 0x2402A44 Offset: 0x2402A44 VA: 0x2402A44
	|-Array.EmptyInternalEnumerator<GrounderQuadruped.Foot>.Dispose
	|
	|-RVA: 0x2402C30 Offset: 0x2402C30 VA: 0x2402C30
	|-Array.EmptyInternalEnumerator<IKSolverLimb.AxisDirection>.Dispose
	|
	|-RVA: 0x2402E18 Offset: 0x2402E18 VA: 0x2402E18
	|-Array.EmptyInternalEnumerator<RuntimeErrorHandler.Log>.Dispose
	|
	|-RVA: 0x2402FF0 Offset: 0x2402FF0 VA: 0x2402FF0
	|-Array.EmptyInternalEnumerator<SQLiteConnection.IndexInfo>.Dispose
	|
	|-RVA: 0x24031D0 Offset: 0x24031D0 VA: 0x24031D0
	|-Array.EmptyInternalEnumerator<SQLiteConnection.IndexedColumn>.Dispose
	|
	|-RVA: 0x24033A8 Offset: 0x24033A8 VA: 0x24033A8
	|-Array.EmptyInternalEnumerator<ArraySegment<byte>>.Dispose
	|
	|-RVA: 0x2403580 Offset: 0x2403580 VA: 0x2403580
	|-Array.EmptyInternalEnumerator<bool>.Dispose
	|
	|-RVA: 0x2403754 Offset: 0x2403754 VA: 0x2403754
	|-Array.EmptyInternalEnumerator<byte>.Dispose
	|
	|-RVA: 0x2403924 Offset: 0x2403924 VA: 0x2403924
	|-Array.EmptyInternalEnumerator<ByteEnum>.Dispose
	|
	|-RVA: 0x2403AF4 Offset: 0x2403AF4 VA: 0x2403AF4
	|-Array.EmptyInternalEnumerator<char>.Dispose
	|
	|-RVA: 0x2403CC4 Offset: 0x2403CC4 VA: 0x2403CC4
	|-Array.EmptyInternalEnumerator<DictionaryEntry>.Dispose
	|
	|-RVA: 0x2403E9C Offset: 0x2403E9C VA: 0x2403E9C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<ChartSparseDataSource.KeyElement, double>>.Dispose
	|
	|-RVA: 0x240407C Offset: 0x240407C VA: 0x240407C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<ChartItemIndex, object>>.Dispose
	|
	|-RVA: 0x2404264 Offset: 0x2404264 VA: 0x2404264
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<DoubleVector3, KeyValuePair<object, object>>>.Dispose
	|
	|-RVA: 0x240444C Offset: 0x240444C VA: 0x240444C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<CompStatsInfo, object>>.Dispose
	|
	|-RVA: 0x2404634 Offset: 0x2404634 VA: 0x2404634
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<XPathNodeRef, XPathNodeRef>>.Dispose
	|
	|-RVA: 0x2404820 Offset: 0x2404820 VA: 0x2404820
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<BSYMMGR.TypeArrayKey, object>>.Dispose
	|
	|-RVA: 0x2404A00 Offset: 0x2404A00 VA: 0x2404A00
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<KeyPair<object, object>, object>>.Dispose
	|
	|-RVA: 0x2404BE0 Offset: 0x2404BE0 VA: 0x2404BE0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, CupWeekNumInfo>>.Dispose
	|
	|-RVA: 0x2404DC0 Offset: 0x2404DC0 VA: 0x2404DC0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, bool>>.Dispose
	|
	|-RVA: 0x2404F9C Offset: 0x2404F9C VA: 0x2404F9C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, byte>>.Dispose
	|
	|-RVA: 0x2405178 Offset: 0x2405178 VA: 0x2405178
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, int>>.Dispose
	|
	|-RVA: 0x2405350 Offset: 0x2405350 VA: 0x2405350
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, object>>.Dispose
	|
	|-RVA: 0x2405538 Offset: 0x2405538 VA: 0x2405538
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, float>>.Dispose
	|
	|-RVA: 0x2405710 Offset: 0x2405710 VA: 0x2405710
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<KeyValuePair<object, object>, object>>.Dispose
	|
	|-RVA: 0x24058F0 Offset: 0x24058F0 VA: 0x24058F0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<DateTime, int>>.Dispose
	|
	|-RVA: 0x2405AD8 Offset: 0x2405AD8 VA: 0x2405AD8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<double, object>>.Dispose
	|
	|-RVA: 0x2405CC0 Offset: 0x2405CC0 VA: 0x2405CC0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Guid, object>>.Dispose
	|
	|-RVA: 0x2405EA0 Offset: 0x2405EA0 VA: 0x2405EA0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, byte>>.Dispose
	|
	|-RVA: 0x240607C Offset: 0x240607C VA: 0x240607C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, DateTime>>.Dispose
	|
	|-RVA: 0x2406264 Offset: 0x2406264 VA: 0x2406264
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, double>>.Dispose
	|
	|-RVA: 0x240644C Offset: 0x240644C VA: 0x240644C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, short>>.Dispose
	|
	|-RVA: 0x2406628 Offset: 0x2406628 VA: 0x2406628
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, object>>.Dispose
	|
	|-RVA: 0x2406810 Offset: 0x2406810 VA: 0x2406810
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, float>>.Dispose
	|
	|-RVA: 0x24069E8 Offset: 0x24069E8 VA: 0x24069E8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, bool>>.Dispose
	|
	|-RVA: 0x2406BC0 Offset: 0x2406BC0 VA: 0x2406BC0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, byte>>.Dispose
	|
	|-RVA: 0x2406D98 Offset: 0x2406D98 VA: 0x2406D98
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, char>>.Dispose
	|
	|-RVA: 0x2406F70 Offset: 0x2406F70 VA: 0x2406F70
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, KeyValuePair<object, float>>>.Dispose
	|
	|-RVA: 0x2407150 Offset: 0x2407150 VA: 0x2407150
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, DateTime>>.Dispose
	|
	|-RVA: 0x2407338 Offset: 0x2407338 VA: 0x2407338
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, double>>.Dispose
	|
	|-RVA: 0x2407520 Offset: 0x2407520 VA: 0x2407520
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, short>>.Dispose
	|
	|-RVA: 0x24076F8 Offset: 0x24076F8 VA: 0x24076F8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, int>>.Dispose
	|
	|-RVA: 0x24078D0 Offset: 0x24078D0 VA: 0x24078D0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, Int32Enum>>.Dispose
	|
	|-RVA: 0x2407AA8 Offset: 0x2407AA8 VA: 0x2407AA8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, long>>.Dispose
	|
	|-RVA: 0x2407C90 Offset: 0x2407C90 VA: 0x2407C90
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, IntPtr>>.Dispose
	|
	|-RVA: 0x2407E78 Offset: 0x2407E78 VA: 0x2407E78
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, object>>.Dispose
	|
	|-RVA: 0x2408060 Offset: 0x2408060 VA: 0x2408060
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, float>>.Dispose
	|
	|-RVA: 0x2408238 Offset: 0x2408238 VA: 0x2408238
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, Vector3>>.Dispose
	|
	|-RVA: 0x2408420 Offset: 0x2408420 VA: 0x2408420
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, bool>>.Dispose
	|
	|-RVA: 0x24085F8 Offset: 0x24085F8 VA: 0x24085F8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, double>>.Dispose
	|
	|-RVA: 0x24087E0 Offset: 0x24087E0 VA: 0x24087E0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, int>>.Dispose
	|
	|-RVA: 0x24089B8 Offset: 0x24089B8 VA: 0x24089B8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, Int32Enum>>.Dispose
	|
	|-RVA: 0x2408B90 Offset: 0x2408B90 VA: 0x2408B90
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, object>>.Dispose
	|
	|-RVA: 0x2408D78 Offset: 0x2408D78 VA: 0x2408D78
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, float>>.Dispose
	|
	|-RVA: 0x2408F50 Offset: 0x2408F50 VA: 0x2408F50
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<long, object>>.Dispose
	|
	|-RVA: 0x2189158 Offset: 0x2189158 VA: 0x2189158
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<IntPtr, object>>.Dispose
	|
	|-RVA: 0x2189340 Offset: 0x2189340 VA: 0x2189340
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, ES2Header>>.Dispose
	|
	|-RVA: 0x218952C Offset: 0x218952C VA: 0x218952C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, ES2Tag>>.Dispose
	|
	|-RVA: 0x2189720 Offset: 0x2189720 VA: 0x2189720
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, XPathNodeRef>>.Dispose
	|
	|-RVA: 0x2189900 Offset: 0x2189900 VA: 0x2189900
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, SQLiteConnection.IndexInfo>>.Dispose
	|
	|-RVA: 0x2189AE8 Offset: 0x2189AE8 VA: 0x2189AE8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, bool>>.Dispose
	|
	|-RVA: 0x2189CD0 Offset: 0x2189CD0 VA: 0x2189CD0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, byte>>.Dispose
	|
	|-RVA: 0x2189EB8 Offset: 0x2189EB8 VA: 0x2189EB8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, Decimal>>.Dispose
	|
	|-RVA: 0x218A098 Offset: 0x218A098 VA: 0x218A098
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, double>>.Dispose
	|
	|-RVA: 0x218A280 Offset: 0x218A280 VA: 0x218A280
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, short>>.Dispose
	|
	|-RVA: 0x218A468 Offset: 0x218A468 VA: 0x218A468
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, int>>.Dispose
	|
	|-RVA: 0x218A650 Offset: 0x218A650 VA: 0x218A650
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, Int32Enum>>.Dispose
	|
	|-RVA: 0x218A838 Offset: 0x218A838 VA: 0x218A838
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, object>>.Dispose
	|
	|-RVA: 0x218AA20 Offset: 0x218AA20 VA: 0x218AA20
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, ResourceLocator>>.Dispose
	|
	|-RVA: 0x218AC00 Offset: 0x218AC00 VA: 0x218AC00
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, float>>.Dispose
	|
	|-RVA: 0x218ADE8 Offset: 0x218ADE8 VA: 0x218ADE8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, uint>>.Dispose
	|
	|-RVA: 0x218AFD0 Offset: 0x218AFD0 VA: 0x218AFD0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, UInt32Enum>>.Dispose
	|
	|-RVA: 0x218B1B8 Offset: 0x218B1B8 VA: 0x218B1B8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, Playable>>.Dispose
	|
	|-RVA: 0x218B398 Offset: 0x218B398 VA: 0x218B398
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<HandleRef, object>>.Dispose
	|
	|-RVA: 0x218B578 Offset: 0x218B578 VA: 0x218B578
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<float, int>>.Dispose
	|
	|-RVA: 0x218B750 Offset: 0x218B750 VA: 0x218B750
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<uint, int>>.Dispose
	|
	|-RVA: 0x218B928 Offset: 0x218B928 VA: 0x218B928
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<uint, object>>.Dispose
	|
	|-RVA: 0x218BB10 Offset: 0x218BB10 VA: 0x218BB10
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<ValueTuple<object, int>, object>>.Dispose
	|
	|-RVA: 0x218BCF0 Offset: 0x218BCF0 VA: 0x218BCF0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<TerrainUtility.TerrainMap.TileCoord, object>>.Dispose
	|
	|-RVA: 0x218BED8 Offset: 0x218BED8 VA: 0x218BED8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Vector2Int, HalfEdgeMesh.HalfEdge>>.Dispose
	|
	|-RVA: 0x218C0C4 Offset: 0x218C0C4 VA: 0x218C0C4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Vector3, HalfEdgeMesh.Vertex>>.Dispose
	|
	|-RVA: 0x218C2B0 Offset: 0x218C2B0 VA: 0x218C2B0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Vector3, Vector3>>.Dispose
	|
	|-RVA: 0x218C490 Offset: 0x218C490 VA: 0x218C490
	|-Array.EmptyInternalEnumerator<HashSet.Slot<int>>.Dispose
	|
	|-RVA: 0x218C66C Offset: 0x218C66C VA: 0x218C66C
	|-Array.EmptyInternalEnumerator<HashSet.Slot<Int32Enum>>.Dispose
	|
	|-RVA: 0x218C848 Offset: 0x218C848 VA: 0x218C848
	|-Array.EmptyInternalEnumerator<HashSet.Slot<object>>.Dispose
	|
	|-RVA: 0x218CA20 Offset: 0x218CA20 VA: 0x218CA20
	|-Array.EmptyInternalEnumerator<KeyValuePair<ChartSparseDataSource.KeyElement, double>>.Dispose
	|
	|-RVA: 0x218CC08 Offset: 0x218CC08 VA: 0x218CC08
	|-Array.EmptyInternalEnumerator<KeyValuePair<ChartItemIndex, object>>.Dispose
	|
	|-RVA: 0x218CDE0 Offset: 0x218CDE0 VA: 0x218CDE0
	|-Array.EmptyInternalEnumerator<KeyValuePair<DoubleVector3, KeyValuePair<object, object>>>.Dispose
	|
	|-RVA: 0x218CFCC Offset: 0x218CFCC VA: 0x218CFCC
	|-Array.EmptyInternalEnumerator<KeyValuePair<CompStatsInfo, object>>.Dispose
	|
	|-RVA: 0x218D1A4 Offset: 0x218D1A4 VA: 0x218D1A4
	|-Array.EmptyInternalEnumerator<KeyValuePair<XPathNodeRef, XPathNodeRef>>.Dispose
	|
	|-RVA: 0x218D384 Offset: 0x218D384 VA: 0x218D384
	|-Array.EmptyInternalEnumerator<KeyValuePair<BSYMMGR.TypeArrayKey, object>>.Dispose
	|
	|-RVA: 0x218D56C Offset: 0x218D56C VA: 0x218D56C
	|-Array.EmptyInternalEnumerator<KeyValuePair<KeyPair<object, object>, object>>.Dispose
	|
	|-RVA: 0x218D754 Offset: 0x218D754 VA: 0x218D754
	|-Array.EmptyInternalEnumerator<KeyValuePair<StructMultiKey<object, object>, object>>.Dispose
	|
	|-RVA: 0x218D93C Offset: 0x218D93C VA: 0x218D93C
	|-Array.EmptyInternalEnumerator<KeyValuePair<bool, object>>.Dispose
	|
	|-RVA: 0x218DB14 Offset: 0x218DB14 VA: 0x218DB14
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, CupWeekNumInfo>>.Dispose
	|
	|-RVA: 0x218DCFC Offset: 0x218DCFC VA: 0x218DCFC
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, bool>>.Dispose
	|
	|-RVA: 0x218DECC Offset: 0x218DECC VA: 0x218DECC
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, byte>>.Dispose
	|
	|-RVA: 0x218E09C Offset: 0x218E09C VA: 0x218E09C
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, int>>.Dispose
	|
	|-RVA: 0x218E26C Offset: 0x218E26C VA: 0x218E26C
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, object>>.Dispose
	|
	|-RVA: 0x218E444 Offset: 0x218E444 VA: 0x218E444
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, float>>.Dispose
	|
	|-RVA: 0x218E614 Offset: 0x218E614 VA: 0x218E614
	|-Array.EmptyInternalEnumerator<KeyValuePair<KeyValuePair<object, object>, object>>.Dispose
	|
	|-RVA: 0x218E7FC Offset: 0x218E7FC VA: 0x218E7FC
	|-Array.EmptyInternalEnumerator<KeyValuePair<DateTime, int>>.Dispose
	|
	|-RVA: 0x218E9D4 Offset: 0x218E9D4 VA: 0x218E9D4
	|-Array.EmptyInternalEnumerator<KeyValuePair<DateTime, object>>.Dispose
	|
	|-RVA: 0x218EBAC Offset: 0x218EBAC VA: 0x218EBAC
	|-Array.EmptyInternalEnumerator<KeyValuePair<double, object>>.Dispose
	|
	|-RVA: 0x218ED84 Offset: 0x218ED84 VA: 0x218ED84
	|-Array.EmptyInternalEnumerator<KeyValuePair<Guid, object>>.Dispose
	|
	|-RVA: 0x218EF6C Offset: 0x218EF6C VA: 0x218EF6C
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, byte>>.Dispose
	|
	|-RVA: 0x218F13C Offset: 0x218F13C VA: 0x218F13C
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, DateTime>>.Dispose
	|
	|-RVA: 0x218F314 Offset: 0x218F314 VA: 0x218F314
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, double>>.Dispose
	|
	|-RVA: 0x218F4EC Offset: 0x218F4EC VA: 0x218F4EC
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, short>>.Dispose
	|
	|-RVA: 0x218F6BC Offset: 0x218F6BC VA: 0x218F6BC
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, object>>.Dispose
	|
	|-RVA: 0x218F894 Offset: 0x218F894 VA: 0x218F894
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, float>>.Dispose
	|
	|-RVA: 0x218FA64 Offset: 0x218FA64 VA: 0x218FA64
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, bool>>.Dispose
	|
	|-RVA: 0x218FC34 Offset: 0x218FC34 VA: 0x218FC34
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, byte>>.Dispose
	|
	|-RVA: 0x218FE04 Offset: 0x218FE04 VA: 0x218FE04
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, char>>.Dispose
	|
	|-RVA: 0x218FFD4 Offset: 0x218FFD4 VA: 0x218FFD4
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, KeyValuePair<object, float>>>.Dispose
	|
	|-RVA: 0x21901BC Offset: 0x21901BC VA: 0x21901BC
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, DateTime>>.Dispose
	|
	|-RVA: 0x2190394 Offset: 0x2190394 VA: 0x2190394
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, double>>.Dispose
	|
	|-RVA: 0x219056C Offset: 0x219056C VA: 0x219056C
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, short>>.Dispose
	|
	|-RVA: 0x219073C Offset: 0x219073C VA: 0x219073C
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, int>>.Dispose
	|
	|-RVA: 0x219090C Offset: 0x219090C VA: 0x219090C
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, Int32Enum>>.Dispose
	|
	|-RVA: 0x2190ADC Offset: 0x2190ADC VA: 0x2190ADC
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, long>>.Dispose
	|
	|-RVA: 0x2190CB4 Offset: 0x2190CB4 VA: 0x2190CB4
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, IntPtr>>.Dispose
	|
	|-RVA: 0x2190E8C Offset: 0x2190E8C VA: 0x2190E8C
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, object>>.Dispose
	|
	|-RVA: 0x2191064 Offset: 0x2191064 VA: 0x2191064
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, float>>.Dispose
	|
	|-RVA: 0x2191234 Offset: 0x2191234 VA: 0x2191234
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, Vector3>>.Dispose
	|
	|-RVA: 0x219140C Offset: 0x219140C VA: 0x219140C
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, bool>>.Dispose
	|
	|-RVA: 0x21915DC Offset: 0x21915DC VA: 0x21915DC
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, double>>.Dispose
	|
	|-RVA: 0x21917B4 Offset: 0x21917B4 VA: 0x21917B4
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, int>>.Dispose
	|
	|-RVA: 0x2191984 Offset: 0x2191984 VA: 0x2191984
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, Int32Enum>>.Dispose
	|
	|-RVA: 0x2191B54 Offset: 0x2191B54 VA: 0x2191B54
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, object>>.Dispose
	|
	|-RVA: 0x2191D2C Offset: 0x2191D2C VA: 0x2191D2C
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, float>>.Dispose
	|
	|-RVA: 0x2191EFC Offset: 0x2191EFC VA: 0x2191EFC
	|-Array.EmptyInternalEnumerator<KeyValuePair<long, object>>.Dispose
	|
	|-RVA: 0x21920D4 Offset: 0x21920D4 VA: 0x21920D4
	|-Array.EmptyInternalEnumerator<KeyValuePair<IntPtr, object>>.Dispose
	|
	|-RVA: 0x21922AC Offset: 0x21922AC VA: 0x21922AC
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, ES2Header>>.Dispose
	|
	|-RVA: 0x219248C Offset: 0x219248C VA: 0x219248C
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, ES2Tag>>.Dispose
	|
	|-RVA: 0x2192674 Offset: 0x2192674 VA: 0x2192674
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, XPathNodeRef>>.Dispose
	|
	|-RVA: 0x219285C Offset: 0x219285C VA: 0x219285C
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, SQLiteConnection.IndexInfo>>.Dispose
	|
	|-RVA: 0x2192A48 Offset: 0x2192A48 VA: 0x2192A48
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, bool>>.Dispose
	|
	|-RVA: 0x2192C20 Offset: 0x2192C20 VA: 0x2192C20
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, byte>>.Dispose
	|
	|-RVA: 0x2192DF8 Offset: 0x2192DF8 VA: 0x2192DF8
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, Decimal>>.Dispose
	|
	|-RVA: 0x2192FE0 Offset: 0x2192FE0 VA: 0x2192FE0
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, double>>.Dispose
	|
	|-RVA: 0x21931B8 Offset: 0x21931B8 VA: 0x21931B8
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, short>>.Dispose
	|
	|-RVA: 0x2193390 Offset: 0x2193390 VA: 0x2193390
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, int>>.Dispose
	|
	|-RVA: 0x2193568 Offset: 0x2193568 VA: 0x2193568
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, Int32Enum>>.Dispose
	|
	|-RVA: 0x2193740 Offset: 0x2193740 VA: 0x2193740
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, object>>.Dispose
	|
	|-RVA: 0x2193918 Offset: 0x2193918 VA: 0x2193918
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, ResourceLocator>>.Dispose
	|
	|-RVA: 0x2193B00 Offset: 0x2193B00 VA: 0x2193B00
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, float>>.Dispose
	|
	|-RVA: 0x2193CD8 Offset: 0x2193CD8 VA: 0x2193CD8
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, uint>>.Dispose
	|
	|-RVA: 0x2193EB0 Offset: 0x2193EB0 VA: 0x2193EB0
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, UInt32Enum>>.Dispose
	|
	|-RVA: 0x2194088 Offset: 0x2194088 VA: 0x2194088
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, Playable>>.Dispose
	|
	|-RVA: 0x2194270 Offset: 0x2194270 VA: 0x2194270
	|-Array.EmptyInternalEnumerator<KeyValuePair<HandleRef, object>>.Dispose
	|
	|-RVA: 0x2194458 Offset: 0x2194458 VA: 0x2194458
	|-Array.EmptyInternalEnumerator<KeyValuePair<float, int>>.Dispose
	|
	|-RVA: 0x2194628 Offset: 0x2194628 VA: 0x2194628
	|-Array.EmptyInternalEnumerator<KeyValuePair<uint, int>>.Dispose
	|
	|-RVA: 0x21947F8 Offset: 0x21947F8 VA: 0x21947F8
	|-Array.EmptyInternalEnumerator<KeyValuePair<uint, object>>.Dispose
	|
	|-RVA: 0x21949D0 Offset: 0x21949D0 VA: 0x21949D0
	|-Array.EmptyInternalEnumerator<KeyValuePair<ValueTuple<object, int>, object>>.Dispose
	|
	|-RVA: 0x2194BB8 Offset: 0x2194BB8 VA: 0x2194BB8
	|-Array.EmptyInternalEnumerator<KeyValuePair<TerrainUtility.TerrainMap.TileCoord, object>>.Dispose
	|
	|-RVA: 0x2194D90 Offset: 0x2194D90 VA: 0x2194D90
	|-Array.EmptyInternalEnumerator<KeyValuePair<Vector2Int, HalfEdgeMesh.HalfEdge>>.Dispose
	|
	|-RVA: 0x2194F70 Offset: 0x2194F70 VA: 0x2194F70
	|-Array.EmptyInternalEnumerator<KeyValuePair<Vector3, HalfEdgeMesh.Vertex>>.Dispose
	|
	|-RVA: 0x2195150 Offset: 0x2195150 VA: 0x2195150
	|-Array.EmptyInternalEnumerator<KeyValuePair<Vector3, Vector3>>.Dispose
	|
	|-RVA: 0x2195338 Offset: 0x2195338 VA: 0x2195338
	|-Array.EmptyInternalEnumerator<Hashtable.bucket>.Dispose
	|
	|-RVA: 0x2195520 Offset: 0x2195520 VA: 0x2195520
	|-Array.EmptyInternalEnumerator<AttributeCollection.AttributeEntry>.Dispose
	|
	|-RVA: 0x21956F8 Offset: 0x21956F8 VA: 0x21956F8
	|-Array.EmptyInternalEnumerator<DataError.ColumnError>.Dispose
	|
	|-RVA: 0x21958D0 Offset: 0x21958D0 VA: 0x21958D0
	|-Array.EmptyInternalEnumerator<ExpressionParser.ReservedWords>.Dispose
	|
	|-RVA: 0x2195AA8 Offset: 0x2195AA8 VA: 0x2195AA8
	|-Array.EmptyInternalEnumerator<IndexField>.Dispose
	|
	|-RVA: 0x2195C80 Offset: 0x2195C80 VA: 0x2195C80
	|-Array.EmptyInternalEnumerator<RBTree.Node<int>>.Dispose
	|
	|-RVA: 0x2195E60 Offset: 0x2195E60 VA: 0x2195E60
	|-Array.EmptyInternalEnumerator<RBTree.Node<object>>.Dispose
	|
	|-RVA: 0x219604C Offset: 0x219604C VA: 0x219604C
	|-Array.EmptyInternalEnumerator<SqlBinary>.Dispose
	|
	|-RVA: 0x219621C Offset: 0x219621C VA: 0x219621C
	|-Array.EmptyInternalEnumerator<SqlBoolean>.Dispose
	|
	|-RVA: 0x21963EC Offset: 0x21963EC VA: 0x21963EC
	|-Array.EmptyInternalEnumerator<SqlByte>.Dispose
	|
	|-RVA: 0x21965BC Offset: 0x21965BC VA: 0x21965BC
	|-Array.EmptyInternalEnumerator<SqlDateTime>.Dispose
	|
	|-RVA: 0x2196798 Offset: 0x2196798 VA: 0x2196798
	|-Array.EmptyInternalEnumerator<SqlDecimal>.Dispose
	|
	|-RVA: 0x2196980 Offset: 0x2196980 VA: 0x2196980
	|-Array.EmptyInternalEnumerator<SqlDouble>.Dispose
	|
	|-RVA: 0x2196B58 Offset: 0x2196B58 VA: 0x2196B58
	|-Array.EmptyInternalEnumerator<SqlGuid>.Dispose
	|
	|-RVA: 0x2196D28 Offset: 0x2196D28 VA: 0x2196D28
	|-Array.EmptyInternalEnumerator<SqlInt16>.Dispose
	|
	|-RVA: 0x2196EF8 Offset: 0x2196EF8 VA: 0x2196EF8
	|-Array.EmptyInternalEnumerator<SqlInt32>.Dispose
	|
	|-RVA: 0x21970C8 Offset: 0x21970C8 VA: 0x21970C8
	|-Array.EmptyInternalEnumerator<SqlInt64>.Dispose
	|
	|-RVA: 0x21972A0 Offset: 0x21972A0 VA: 0x21972A0
	|-Array.EmptyInternalEnumerator<SqlMoney>.Dispose
	|
	|-RVA: 0x2197478 Offset: 0x2197478 VA: 0x2197478
	|-Array.EmptyInternalEnumerator<SqlSingle>.Dispose
	|
	|-RVA: 0x2197648 Offset: 0x2197648 VA: 0x2197648
	|-Array.EmptyInternalEnumerator<SqlString>.Dispose
	|
	|-RVA: 0x2197828 Offset: 0x2197828 VA: 0x2197828
	|-Array.EmptyInternalEnumerator<DateTime>.Dispose
	|
	|-RVA: 0x21979F8 Offset: 0x21979F8 VA: 0x21979F8
	|-Array.EmptyInternalEnumerator<DateTimeOffset>.Dispose
	|
	|-RVA: 0x2197BD0 Offset: 0x2197BD0 VA: 0x2197BD0
	|-Array.EmptyInternalEnumerator<Decimal>.Dispose
	|
	|-RVA: 0x2197DA8 Offset: 0x2197DA8 VA: 0x2197DA8
	|-Array.EmptyInternalEnumerator<double>.Dispose
	|
	|-RVA: 0x2197F78 Offset: 0x2197F78 VA: 0x2197F78
	|-Array.EmptyInternalEnumerator<BindingRestrictions.TestBuilder.AndNode>.Dispose
	|
	|-RVA: 0x2198150 Offset: 0x2198150 VA: 0x2198150
	|-Array.EmptyInternalEnumerator<CalendricalCalculationsHelper.EphemerisCorrectionAlgorithmMap>.Dispose
	|
	|-RVA: 0x2198320 Offset: 0x2198320 VA: 0x2198320
	|-Array.EmptyInternalEnumerator<InternalCodePageDataItem>.Dispose
	|
	|-RVA: 0x21984F8 Offset: 0x21984F8 VA: 0x21984F8
	|-Array.EmptyInternalEnumerator<InternalEncodingDataItem>.Dispose
	|
	|-RVA: 0x21986D0 Offset: 0x21986D0 VA: 0x21986D0
	|-Array.EmptyInternalEnumerator<TimeSpanParse.TimeSpanToken>.Dispose
	|
	|-RVA: 0x21988B8 Offset: 0x21988B8 VA: 0x21988B8
	|-Array.EmptyInternalEnumerator<UmAlQuraCalendar.DateMapping>.Dispose
	|
	|-RVA: 0x2198A90 Offset: 0x2198A90 VA: 0x2198A90
	|-Array.EmptyInternalEnumerator<Guid>.Dispose
	|
	|-RVA: 0x2198C68 Offset: 0x2198C68 VA: 0x2198C68
	|-Array.EmptyInternalEnumerator<ZipGenericExtraField>.Dispose
	|
	|-RVA: 0x2198E40 Offset: 0x2198E40 VA: 0x2198E40
	|-Array.EmptyInternalEnumerator<short>.Dispose
	|
	|-RVA: 0x2199010 Offset: 0x2199010 VA: 0x2199010
	|-Array.EmptyInternalEnumerator<int>.Dispose
	|
	|-RVA: 0x21991E0 Offset: 0x21991E0 VA: 0x21991E0
	|-Array.EmptyInternalEnumerator<Int32Enum>.Dispose
	|
	|-RVA: 0x21993B0 Offset: 0x21993B0 VA: 0x21993B0
	|-Array.EmptyInternalEnumerator<long>.Dispose
	|
	|-RVA: 0x2199580 Offset: 0x2199580 VA: 0x2199580
	|-Array.EmptyInternalEnumerator<IntPtr>.Dispose
	|
	|-RVA: 0x2199750 Offset: 0x2199750 VA: 0x2199750
	|-Array.EmptyInternalEnumerator<InterpretedFrameInfo>.Dispose
	|
	|-RVA: 0x2199928 Offset: 0x2199928 VA: 0x2199928
	|-Array.EmptyInternalEnumerator<LocalDefinition>.Dispose
	|
	|-RVA: 0x2199B00 Offset: 0x2199B00 VA: 0x2199B00
	|-Array.EmptyInternalEnumerator<RuntimeLabel>.Dispose
	|
	|-RVA: 0x2199CDC Offset: 0x2199CDC VA: 0x2199CDC
	|-Array.EmptyInternalEnumerator<Set.Slot<LeagueWeekNumInfo>>.Dispose
	|
	|-RVA: 0x2199EB4 Offset: 0x2199EB4 VA: 0x2199EB4
	|-Array.EmptyInternalEnumerator<Set.Slot<char>>.Dispose
	|
	|-RVA: 0x219A090 Offset: 0x219A090 VA: 0x219A090
	|-Array.EmptyInternalEnumerator<Set.Slot<int>>.Dispose
	|
	|-RVA: 0x219A26C Offset: 0x219A26C VA: 0x219A26C
	|-Array.EmptyInternalEnumerator<Set.Slot<object>>.Dispose
	|
	|-RVA: 0x219A454 Offset: 0x219A454 VA: 0x219A454
	|-Array.EmptyInternalEnumerator<CookieTokenizer.RecognizedAttribute>.Dispose
	|
	|-RVA: 0x219A62C Offset: 0x219A62C VA: 0x219A62C
	|-Array.EmptyInternalEnumerator<HeaderVariantInfo>.Dispose
	|
	|-RVA: 0x219A804 Offset: 0x219A804 VA: 0x219A804
	|-Array.EmptyInternalEnumerator<Socket.WSABUF>.Dispose
	|
	|-RVA: 0x219A9DC Offset: 0x219A9DC VA: 0x219A9DC
	|-Array.EmptyInternalEnumerator<BigInteger>.Dispose
	|
	|-RVA: 0x219ABB4 Offset: 0x219ABB4 VA: 0x219ABB4
	|-Array.EmptyInternalEnumerator<object>.Dispose
	|
	|-RVA: 0x219AD44 Offset: 0x219AD44 VA: 0x219AD44
	|-Array.EmptyInternalEnumerator<ParameterizedStrings.FormatParam>.Dispose
	|
	|-RVA: 0x219AF1C Offset: 0x219AF1C VA: 0x219AF1C
	|-Array.EmptyInternalEnumerator<CustomAttributeNamedArgument>.Dispose
	|
	|-RVA: 0x219B104 Offset: 0x219B104 VA: 0x219B104
	|-Array.EmptyInternalEnumerator<CustomAttributeTypedArgument>.Dispose
	|
	|-RVA: 0x219B2DC Offset: 0x219B2DC VA: 0x219B2DC
	|-Array.EmptyInternalEnumerator<ParameterModifier>.Dispose
	|
	|-RVA: 0x219B4AC Offset: 0x219B4AC VA: 0x219B4AC
	|-Array.EmptyInternalEnumerator<ResourceLocator>.Dispose
	|
	|-RVA: 0x219B684 Offset: 0x219B684 VA: 0x219B684
	|-Array.EmptyInternalEnumerator<Ephemeron>.Dispose
	|
	|-RVA: 0x219B85C Offset: 0x219B85C VA: 0x219B85C
	|-Array.EmptyInternalEnumerator<GCHandle>.Dispose
	|
	|-RVA: 0x219BA2C Offset: 0x219BA2C VA: 0x219BA2C
	|-Array.EmptyInternalEnumerator<HandleRef>.Dispose
	|
	|-RVA: 0x219BC04 Offset: 0x219BC04 VA: 0x219BC04
	|-Array.EmptyInternalEnumerator<sbyte>.Dispose
	|
	|-RVA: 0x219BDD4 Offset: 0x219BDD4 VA: 0x219BDD4
	|-Array.EmptyInternalEnumerator<X509ChainStatus>.Dispose
	|
	|-RVA: 0x219BFAC Offset: 0x219BFAC VA: 0x219BFAC
	|-Array.EmptyInternalEnumerator<float>.Dispose
	|
	|-RVA: 0x219C17C Offset: 0x219C17C VA: 0x219C17C
	|-Array.EmptyInternalEnumerator<RegexCharClass.LowerCaseMapping>.Dispose
	|
	|-RVA: 0x219C358 Offset: 0x219C358 VA: 0x219C358
	|-Array.EmptyInternalEnumerator<CancellationTokenRegistration>.Dispose
	|
	|-RVA: 0x219C540 Offset: 0x219C540 VA: 0x219C540
	|-Array.EmptyInternalEnumerator<TimeSpan>.Dispose
	|
	|-RVA: 0x219C710 Offset: 0x219C710 VA: 0x219C710
	|-Array.EmptyInternalEnumerator<ushort>.Dispose
	|
	|-RVA: 0x219C8E0 Offset: 0x219C8E0 VA: 0x219C8E0
	|-Array.EmptyInternalEnumerator<UInt16Enum>.Dispose
	|
	|-RVA: 0x219CAB0 Offset: 0x219CAB0 VA: 0x219CAB0
	|-Array.EmptyInternalEnumerator<uint>.Dispose
	|
	|-RVA: 0x219CC80 Offset: 0x219CC80 VA: 0x219CC80
	|-Array.EmptyInternalEnumerator<UInt32Enum>.Dispose
	|
	|-RVA: 0x219CE50 Offset: 0x219CE50 VA: 0x219CE50
	|-Array.EmptyInternalEnumerator<ulong>.Dispose
	|
	|-RVA: 0x219D020 Offset: 0x219D020 VA: 0x219D020
	|-Array.EmptyInternalEnumerator<ValueTuple<int, object>>.Dispose
	|
	|-RVA: 0x219D1F8 Offset: 0x219D1F8 VA: 0x219D1F8
	|-Array.EmptyInternalEnumerator<ValueTuple<object, int>>.Dispose
	|
	|-RVA: 0x219D3D0 Offset: 0x219D3D0 VA: 0x219D3D0
	|-Array.EmptyInternalEnumerator<ValueTuple<object, ValueTuple<object, int>>>.Dispose
	|
	|-RVA: 0x219D5B8 Offset: 0x219D5B8 VA: 0x219D5B8
	|-Array.EmptyInternalEnumerator<ValueTuple<float, object>>.Dispose
	|
	|-RVA: 0x219D790 Offset: 0x219D790 VA: 0x219D790
	|-Array.EmptyInternalEnumerator<XHashtable.XHashtableState.Entry<object>>.Dispose
	|
	|-RVA: 0x219D968 Offset: 0x219D968 VA: 0x219D968
	|-Array.EmptyInternalEnumerator<FacetsChecker.FacetsCompiler.Map>.Dispose
	|
	|-RVA: 0x219DB40 Offset: 0x219DB40 VA: 0x219DB40
	|-Array.EmptyInternalEnumerator<RangePositionInfo>.Dispose
	|
	|-RVA: 0x219DD18 Offset: 0x219DD18 VA: 0x219DD18
	|-Array.EmptyInternalEnumerator<SequenceNode.SequenceConstructPosContext>.Dispose
	|
	|-RVA: 0x219DF04 Offset: 0x219DF04 VA: 0x219DF04
	|-Array.EmptyInternalEnumerator<XmlSchemaObjectTable.XmlSchemaObjectEntry>.Dispose
	|
	|-RVA: 0x219E0DC Offset: 0x219E0DC VA: 0x219E0DC
	|-Array.EmptyInternalEnumerator<XmlEventCache.XmlEvent>.Dispose
	|
	|-RVA: 0x219E2C8 Offset: 0x219E2C8 VA: 0x219E2C8
	|-Array.EmptyInternalEnumerator<XmlNamespaceManager.NamespaceDeclaration>.Dispose
	|
	|-RVA: 0x219E4B0 Offset: 0x219E4B0 VA: 0x219E4B0
	|-Array.EmptyInternalEnumerator<XmlNodeReaderNavigator.VirtualAttribute>.Dispose
	|
	|-RVA: 0x219E688 Offset: 0x219E688 VA: 0x219E688
	|-Array.EmptyInternalEnumerator<XmlSqlBinaryReader.AttrInfo>.Dispose
	|
	|-RVA: 0x219E870 Offset: 0x219E870 VA: 0x219E870
	|-Array.EmptyInternalEnumerator<XmlSqlBinaryReader.ElemInfo>.Dispose
	|
	|-RVA: 0x219EA58 Offset: 0x219EA58 VA: 0x219EA58
	|-Array.EmptyInternalEnumerator<XmlSqlBinaryReader.QName>.Dispose
	|
	|-RVA: 0x219EC40 Offset: 0x219EC40 VA: 0x219EC40
	|-Array.EmptyInternalEnumerator<XmlTextReaderImpl.ParsingState>.Dispose
	|
	|-RVA: 0x219EE28 Offset: 0x219EE28 VA: 0x219EE28
	|-Array.EmptyInternalEnumerator<XmlTextWriter.Namespace>.Dispose
	|
	|-RVA: 0x219F010 Offset: 0x219F010 VA: 0x219F010
	|-Array.EmptyInternalEnumerator<XmlTextWriter.TagInfo>.Dispose
	|
	|-RVA: 0x219F204 Offset: 0x219F204 VA: 0x219F204
	|-Array.EmptyInternalEnumerator<XmlWellFormedWriter.AttrName>.Dispose
	|
	|-RVA: 0x219F3E4 Offset: 0x219F3E4 VA: 0x219F3E4
	|-Array.EmptyInternalEnumerator<XmlWellFormedWriter.ElementScope>.Dispose
	|
	|-RVA: 0x219F5CC Offset: 0x219F5CC VA: 0x219F5CC
	|-Array.EmptyInternalEnumerator<XmlWellFormedWriter.Namespace>.Dispose
	|
	|-RVA: 0x219F7B4 Offset: 0x219F7B4 VA: 0x219F7B4
	|-Array.EmptyInternalEnumerator<MaterialReference>.Dispose
	|
	|-RVA: 0x19DC544 Offset: 0x19DC544 VA: 0x19DC544
	|-Array.EmptyInternalEnumerator<RichTextTagAttribute>.Dispose
	|
	|-RVA: 0x19DC72C Offset: 0x19DC72C VA: 0x19DC72C
	|-Array.EmptyInternalEnumerator<TexturePacker.SpriteData>.Dispose
	|
	|-RVA: 0x19DC914 Offset: 0x19DC914 VA: 0x19DC914
	|-Array.EmptyInternalEnumerator<TMP_CharacterInfo>.Dispose
	|
	|-RVA: 0x19DCAFC Offset: 0x19DCAFC VA: 0x19DCAFC
	|-Array.EmptyInternalEnumerator<TMP_FontWeightPair>.Dispose
	|
	|-RVA: 0x19DCCD4 Offset: 0x19DCCD4 VA: 0x19DCCD4
	|-Array.EmptyInternalEnumerator<TMP_LineInfo>.Dispose
	|
	|-RVA: 0x19DCEBC Offset: 0x19DCEBC VA: 0x19DCEBC
	|-Array.EmptyInternalEnumerator<TMP_LinkInfo>.Dispose
	|
	|-RVA: 0x19DD0A8 Offset: 0x19DD0A8 VA: 0x19DD0A8
	|-Array.EmptyInternalEnumerator<TMP_MeshInfo>.Dispose
	|
	|-RVA: 0x19DD290 Offset: 0x19DD290 VA: 0x19DD290
	|-Array.EmptyInternalEnumerator<TMP_PageInfo>.Dispose
	|
	|-RVA: 0x19DD478 Offset: 0x19DD478 VA: 0x19DD478
	|-Array.EmptyInternalEnumerator<TMP_Text.UnicodeChar>.Dispose
	|
	|-RVA: 0x19DD654 Offset: 0x19DD654 VA: 0x19DD654
	|-Array.EmptyInternalEnumerator<TMP_WordInfo>.Dispose
	|
	|-RVA: 0x19DD83C Offset: 0x19DD83C VA: 0x19DD83C
	|-Array.EmptyInternalEnumerator<MoreButton.PopupMenuItem>.Dispose
	|
	|-RVA: 0x19DDA14 Offset: 0x19DDA14 VA: 0x19DDA14
	|-Array.EmptyInternalEnumerator<Settings.NotificationProfile>.Dispose
	|
	|-RVA: 0x19DDBFC Offset: 0x19DDBFC VA: 0x19DDBFC
	|-Array.EmptyInternalEnumerator<AnimatorClipInfo>.Dispose
	|
	|-RVA: 0x19DDDCC Offset: 0x19DDDCC VA: 0x19DDDCC
	|-Array.EmptyInternalEnumerator<BeforeRenderHelper.OrderBlock>.Dispose
	|
	|-RVA: 0x19DDFA4 Offset: 0x19DDFA4 VA: 0x19DDFA4
	|-Array.EmptyInternalEnumerator<BoneWeight>.Dispose
	|
	|-RVA: 0x19DE184 Offset: 0x19DE184 VA: 0x19DE184
	|-Array.EmptyInternalEnumerator<BoundingSphere>.Dispose
	|
	|-RVA: 0x19DE360 Offset: 0x19DE360 VA: 0x19DE360
	|-Array.EmptyInternalEnumerator<Color32>.Dispose
	|
	|-RVA: 0x19DE530 Offset: 0x19DE530 VA: 0x19DE530
	|-Array.EmptyInternalEnumerator<Color>.Dispose
	|
	|-RVA: 0x19DE70C Offset: 0x19DE70C VA: 0x19DE70C
	|-Array.EmptyInternalEnumerator<CombineInstance>.Dispose
	|
	|-RVA: 0x19DE8F4 Offset: 0x19DE8F4 VA: 0x19DE8F4
	|-Array.EmptyInternalEnumerator<ContactPoint2D>.Dispose
	|
	|-RVA: 0x19DEAE8 Offset: 0x19DEAE8 VA: 0x19DEAE8
	|-Array.EmptyInternalEnumerator<ContactPoint>.Dispose
	|
	|-RVA: 0x19DECD4 Offset: 0x19DECD4 VA: 0x19DECD4
	|-Array.EmptyInternalEnumerator<RaycastResult>.Dispose
	|
	|-RVA: 0x19DEEBC Offset: 0x19DEEBC VA: 0x19DEEBC
	|-Array.EmptyInternalEnumerator<LightDataGI>.Dispose
	|
	|-RVA: 0x19DF0A4 Offset: 0x19DF0A4 VA: 0x19DF0A4
	|-Array.EmptyInternalEnumerator<RenderGraphMutableResource>.Dispose
	|
	|-RVA: 0x19DF280 Offset: 0x19DF280 VA: 0x19DF280
	|-Array.EmptyInternalEnumerator<RenderGraphResource>.Dispose
	|
	|-RVA: 0x19DF450 Offset: 0x19DF450 VA: 0x19DF450
	|-Array.EmptyInternalEnumerator<RenderGraphResourceRegistry.RendererListResource>.Dispose
	|
	|-RVA: 0x19DF638 Offset: 0x19DF638 VA: 0x19DF638
	|-Array.EmptyInternalEnumerator<RenderGraphResourceRegistry.TextureResource>.Dispose
	|
	|-RVA: 0x19DF820 Offset: 0x19DF820 VA: 0x19DF820
	|-Array.EmptyInternalEnumerator<ContourVertex>.Dispose
	|
	|-RVA: 0x19DFA08 Offset: 0x19DFA08 VA: 0x19DFA08
	|-Array.EmptyInternalEnumerator<Light2DBlendStyle>.Dispose
	|
	|-RVA: 0x19DFBF4 Offset: 0x19DFBF4 VA: 0x19DFBF4
	|-Array.EmptyInternalEnumerator<ShadowUtility.Edge>.Dispose
	|
	|-RVA: 0x19DFDDC Offset: 0x19DFDDC VA: 0x19DFDDC
	|-Array.EmptyInternalEnumerator<TerrainUtility.TerrainMap.TileCoord>.Dispose
	|
	|-RVA: 0x19DFFAC Offset: 0x19DFFAC VA: 0x19DFFAC
	|-Array.EmptyInternalEnumerator<GradientAlphaKey>.Dispose
	|
	|-RVA: 0x19E017C Offset: 0x19E017C VA: 0x19E017C
	|-Array.EmptyInternalEnumerator<GradientColorKey>.Dispose
	|
	|-RVA: 0x19E0364 Offset: 0x19E0364 VA: 0x19E0364
	|-Array.EmptyInternalEnumerator<Keyframe>.Dispose
	|
	|-RVA: 0x19E054C Offset: 0x19E054C VA: 0x19E054C
	|-Array.EmptyInternalEnumerator<LayerMask>.Dispose
	|
	|-RVA: 0x19E071C Offset: 0x19E071C VA: 0x19E071C
	|-Array.EmptyInternalEnumerator<PlayerLoopSystem>.Dispose
	|
	|-RVA: 0x19E0908 Offset: 0x19E0908 VA: 0x19E0908
	|-Array.EmptyInternalEnumerator<Matrix4x4>.Dispose
	|
	|-RVA: 0x19E0AF0 Offset: 0x19E0AF0 VA: 0x19E0AF0
	|-Array.EmptyInternalEnumerator<ParticleSystem.Particle>.Dispose
	|
	|-RVA: 0x19E0CD8 Offset: 0x19E0CD8 VA: 0x19E0CD8
	|-Array.EmptyInternalEnumerator<Plane>.Dispose
	|
	|-RVA: 0x19E0EB4 Offset: 0x19E0EB4 VA: 0x19E0EB4
	|-Array.EmptyInternalEnumerator<Playable>.Dispose
	|
	|-RVA: 0x19E108C Offset: 0x19E108C VA: 0x19E108C
	|-Array.EmptyInternalEnumerator<PlayableBinding>.Dispose
	|
	|-RVA: 0x19E126C Offset: 0x19E126C VA: 0x19E126C
	|-Array.EmptyInternalEnumerator<Quaternion>.Dispose
	|
	|-RVA: 0x19E1448 Offset: 0x19E1448 VA: 0x19E1448
	|-Array.EmptyInternalEnumerator<RaycastHit2D>.Dispose
	|
	|-RVA: 0x19E1634 Offset: 0x19E1634 VA: 0x19E1634
	|-Array.EmptyInternalEnumerator<RaycastHit>.Dispose
	|
	|-RVA: 0x19E181C Offset: 0x19E181C VA: 0x19E181C
	|-Array.EmptyInternalEnumerator<BatchVisibility>.Dispose
	|
	|-RVA: 0x19E19F8 Offset: 0x19E19F8 VA: 0x19E19F8
	|-Array.EmptyInternalEnumerator<RenderTargetIdentifier>.Dispose
	|
	|-RVA: 0x19E1BE4 Offset: 0x19E1BE4 VA: 0x19E1BE4
	|-Array.EmptyInternalEnumerator<ShaderKeyword>.Dispose
	|
	|-RVA: 0x19E1DB4 Offset: 0x19E1DB4 VA: 0x19E1DB4
	|-Array.EmptyInternalEnumerator<ShaderTagId>.Dispose
	|
	|-RVA: 0x19E1F84 Offset: 0x19E1F84 VA: 0x19E1F84
	|-Array.EmptyInternalEnumerator<RenderTargetHandle>.Dispose
	|
	|-RVA: 0x19E2154 Offset: 0x19E2154 VA: 0x19E2154
	|-Array.EmptyInternalEnumerator<ShaderInput.LightData>.Dispose
	|
	|-RVA: 0x19E233C Offset: 0x19E233C VA: 0x19E233C
	|-Array.EmptyInternalEnumerator<ShaderInput.ShadowData>.Dispose
	|
	|-RVA: 0x19E2524 Offset: 0x19E2524 VA: 0x19E2524
	|-Array.EmptyInternalEnumerator<ShadowSliceData>.Dispose
	|
	|-RVA: 0x19E270C Offset: 0x19E270C VA: 0x19E270C
	|-Array.EmptyInternalEnumerator<VisibleLight>.Dispose
	|
	|-RVA: 0x19E28F4 Offset: 0x19E28F4 VA: 0x19E28F4
	|-Array.EmptyInternalEnumerator<SendMouseEvents.HitInfo>.Dispose
	|
	|-RVA: 0x19E2ACC Offset: 0x19E2ACC VA: 0x19E2ACC
	|-Array.EmptyInternalEnumerator<SortingLayer>.Dispose
	|
	|-RVA: 0x19E2C9C Offset: 0x19E2C9C VA: 0x19E2C9C
	|-Array.EmptyInternalEnumerator<GlyphRect>.Dispose
	|
	|-RVA: 0x19E2E74 Offset: 0x19E2E74 VA: 0x19E2E74
	|-Array.EmptyInternalEnumerator<GlyphMarshallingStruct>.Dispose
	|
	|-RVA: 0x19E305C Offset: 0x19E305C VA: 0x19E305C
	|-Array.EmptyInternalEnumerator<GlyphPairAdjustmentRecord>.Dispose
	|
	|-RVA: 0x19E3244 Offset: 0x19E3244 VA: 0x19E3244
	|-Array.EmptyInternalEnumerator<AnimationOutputWeightProcessor.WeightInfo>.Dispose
	|
	|-RVA: 0x19E3430 Offset: 0x19E3430 VA: 0x19E3430
	|-Array.EmptyInternalEnumerator<IntervalTreeNode>.Dispose
	|
	|-RVA: 0x19E3618 Offset: 0x19E3618 VA: 0x19E3618
	|-Array.EmptyInternalEnumerator<IntervalTree.Entry<object>>.Dispose
	|
	|-RVA: 0x19E3800 Offset: 0x19E3800 VA: 0x19E3800
	|-Array.EmptyInternalEnumerator<TimeNotificationBehaviour.NotificationEntry>.Dispose
	|
	|-RVA: 0x19E39E8 Offset: 0x19E39E8 VA: 0x19E39E8
	|-Array.EmptyInternalEnumerator<Touch>.Dispose
	|
	|-RVA: 0x19E3BD0 Offset: 0x19E3BD0 VA: 0x19E3BD0
	|-Array.EmptyInternalEnumerator<ColorBlock>.Dispose
	|
	|-RVA: 0x19E3DB8 Offset: 0x19E3DB8 VA: 0x19E3DB8
	|-Array.EmptyInternalEnumerator<Navigation>.Dispose
	|
	|-RVA: 0x19E3FA4 Offset: 0x19E3FA4 VA: 0x19E3FA4
	|-Array.EmptyInternalEnumerator<SpriteState>.Dispose
	|
	|-RVA: 0x19E4184 Offset: 0x19E4184 VA: 0x19E4184
	|-Array.EmptyInternalEnumerator<UICharInfo>.Dispose
	|
	|-RVA: 0x19E4360 Offset: 0x19E4360 VA: 0x19E4360
	|-Array.EmptyInternalEnumerator<UILineInfo>.Dispose
	|
	|-RVA: 0x19E4538 Offset: 0x19E4538 VA: 0x19E4538
	|-Array.EmptyInternalEnumerator<UIVertex>.Dispose
	|
	|-RVA: 0x19E4720 Offset: 0x19E4720 VA: 0x19E4720
	|-Array.EmptyInternalEnumerator<UnitySynchronizationContext.WorkRequest>.Dispose
	|
	|-RVA: 0x19E4908 Offset: 0x19E4908 VA: 0x19E4908
	|-Array.EmptyInternalEnumerator<Vector2>.Dispose
	|
	|-RVA: 0x19E4AD8 Offset: 0x19E4AD8 VA: 0x19E4AD8
	|-Array.EmptyInternalEnumerator<Vector2Int>.Dispose
	|
	|-RVA: 0x19E4CA8 Offset: 0x19E4CA8 VA: 0x19E4CA8
	|-Array.EmptyInternalEnumerator<Vector3>.Dispose
	|
	|-RVA: 0x19E4E84 Offset: 0x19E4E84 VA: 0x19E4E84
	|-Array.EmptyInternalEnumerator<Vector3Int>.Dispose
	|
	|-RVA: 0x19E5060 Offset: 0x19E5060 VA: 0x19E5060
	|-Array.EmptyInternalEnumerator<Vector4>.Dispose
	|
	|-RVA: 0x19E523C Offset: 0x19E523C VA: 0x19E523C
	|-Array.EmptyInternalEnumerator<jvalue>.Dispose
	|
	|-RVA: 0x19E540C Offset: 0x19E540C VA: 0x19E540C
	|-Array.EmptyInternalEnumerator<paragraph>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23FA93C Offset: 0x23FA93C VA: 0x23FA93C
	|-Array.EmptyInternalEnumerator<BidStackData>.MoveNext
	|
	|-RVA: 0x23FAB24 Offset: 0x23FAB24 VA: 0x23FAB24
	|-Array.EmptyInternalEnumerator<ButtonInfo>.MoveNext
	|
	|-RVA: 0x23FACFC Offset: 0x23FACFC VA: 0x23FACFC
	|-Array.EmptyInternalEnumerator<CandleChartData.CandleValue>.MoveNext
	|
	|-RVA: 0x23FAEE4 Offset: 0x23FAEE4 VA: 0x23FAEE4
	|-Array.EmptyInternalEnumerator<ChartSparseDataSource.KeyElement>.MoveNext
	|
	|-RVA: 0x23FB0BC Offset: 0x23FB0BC VA: 0x23FB0BC
	|-Array.EmptyInternalEnumerator<ChartItemIndex>.MoveNext
	|
	|-RVA: 0x23FB28C Offset: 0x23FB28C VA: 0x23FB28C
	|-Array.EmptyInternalEnumerator<DoubleVector2>.MoveNext
	|
	|-RVA: 0x23FB464 Offset: 0x23FB464 VA: 0x23FB464
	|-Array.EmptyInternalEnumerator<DoubleVector3>.MoveNext
	|
	|-RVA: 0x23FB640 Offset: 0x23FB640 VA: 0x23FB640
	|-Array.EmptyInternalEnumerator<MixedSeriesGenericValue>.MoveNext
	|
	|-RVA: 0x23FB828 Offset: 0x23FB828 VA: 0x23FB828
	|-Array.EmptyInternalEnumerator<ChosenLeague.ClubValue>.MoveNext
	|
	|-RVA: 0x23FB9F8 Offset: 0x23FB9F8 VA: 0x23FB9F8
	|-Array.EmptyInternalEnumerator<CameraState.CustomBlendable>.MoveNext
	|
	|-RVA: 0x23FBBD0 Offset: 0x23FBBD0 VA: 0x23FBBD0
	|-Array.EmptyInternalEnumerator<CinemachineBlendListCamera.Instruction>.MoveNext
	|
	|-RVA: 0x23FBDB0 Offset: 0x23FBDB0 VA: 0x23FBDB0
	|-Array.EmptyInternalEnumerator<CinemachineBlenderSettings.CustomBlend>.MoveNext
	|
	|-RVA: 0x23FBF90 Offset: 0x23FBF90 VA: 0x23FBF90
	|-Array.EmptyInternalEnumerator<CinemachineClearShot.Pair>.MoveNext
	|
	|-RVA: 0x23FC160 Offset: 0x23FC160 VA: 0x23FC160
	|-Array.EmptyInternalEnumerator<CinemachineFreeLook.Orbit>.MoveNext
	|
	|-RVA: 0x23FC330 Offset: 0x23FC330 VA: 0x23FC330
	|-Array.EmptyInternalEnumerator<CinemachinePath.Waypoint>.MoveNext
	|
	|-RVA: 0x23FC518 Offset: 0x23FC518 VA: 0x23FC518
	|-Array.EmptyInternalEnumerator<CinemachineSmoothPath.Waypoint>.MoveNext
	|
	|-RVA: 0x23FC6F4 Offset: 0x23FC6F4 VA: 0x23FC6F4
	|-Array.EmptyInternalEnumerator<CinemachineStateDrivenCamera.HashPair>.MoveNext
	|
	|-RVA: 0x23FC8C4 Offset: 0x23FC8C4 VA: 0x23FC8C4
	|-Array.EmptyInternalEnumerator<CinemachineStateDrivenCamera.Instruction>.MoveNext
	|
	|-RVA: 0x23FCAAC Offset: 0x23FCAAC VA: 0x23FCAAC
	|-Array.EmptyInternalEnumerator<CinemachineStateDrivenCamera.ParentHash>.MoveNext
	|
	|-RVA: 0x23FCC7C Offset: 0x23FCC7C VA: 0x23FCC7C
	|-Array.EmptyInternalEnumerator<CinemachineTargetGroup.Target>.MoveNext
	|
	|-RVA: 0x23FCE54 Offset: 0x23FCE54 VA: 0x23FCE54
	|-Array.EmptyInternalEnumerator<NoiseSettings.TransformNoiseParams>.MoveNext
	|
	|-RVA: 0x23FD040 Offset: 0x23FD040 VA: 0x23FD040
	|-Array.EmptyInternalEnumerator<HeadingTracker.Item>.MoveNext
	|
	|-RVA: 0x23FD228 Offset: 0x23FD228 VA: 0x23FD228
	|-Array.EmptyInternalEnumerator<CompStatsInfo>.MoveNext
	|
	|-RVA: 0x23FD3F8 Offset: 0x23FD3F8 VA: 0x23FD3F8
	|-Array.EmptyInternalEnumerator<CupTeamsInfo>.MoveNext
	|
	|-RVA: 0x23FD5D0 Offset: 0x23FD5D0 VA: 0x23FD5D0
	|-Array.EmptyInternalEnumerator<CupWeekNumInfo>.MoveNext
	|
	|-RVA: 0x23FD7A8 Offset: 0x23FD7A8 VA: 0x23FD7A8
	|-Array.EmptyInternalEnumerator<ES2Header>.MoveNext
	|
	|-RVA: 0x23FD990 Offset: 0x23FD990 VA: 0x23FD990
	|-Array.EmptyInternalEnumerator<ES2Tag>.MoveNext
	|
	|-RVA: 0x23FDB7C Offset: 0x23FDB7C VA: 0x23FDB7C
	|-Array.EmptyInternalEnumerator<FacilityBuilding.Paths>.MoveNext
	|
	|-RVA: 0x23FDD64 Offset: 0x23FDD64 VA: 0x23FDD64
	|-Array.EmptyInternalEnumerator<GifFrames.Frame>.MoveNext
	|
	|-RVA: 0x23FDF4C Offset: 0x23FDF4C VA: 0x23FDF4C
	|-Array.EmptyInternalEnumerator<GifFrames.TextureColors>.MoveNext
	|
	|-RVA: 0x23FE124 Offset: 0x23FE124 VA: 0x23FE124
	|-Array.EmptyInternalEnumerator<GifImageDesc>.MoveNext
	|
	|-RVA: 0x23FE30C Offset: 0x23FE30C VA: 0x23FE30C
	|-Array.EmptyInternalEnumerator<GraphPreset.BarChartColour>.MoveNext
	|
	|-RVA: 0x23FE4E8 Offset: 0x23FE4E8 VA: 0x23FE4E8
	|-Array.EmptyInternalEnumerator<GraphPreset.LineGraphColour>.MoveNext
	|
	|-RVA: 0x23FE6C4 Offset: 0x23FE6C4 VA: 0x23FE6C4
	|-Array.EmptyInternalEnumerator<GraphPreset.PieChartColour>.MoveNext
	|
	|-RVA: 0x23FE8A0 Offset: 0x23FE8A0 VA: 0x23FE8A0
	|-Array.EmptyInternalEnumerator<GraphPreset.RadarChartColour>.MoveNext
	|
	|-RVA: 0x23FEA7C Offset: 0x23FEA7C VA: 0x23FEA7C
	|-Array.EmptyInternalEnumerator<GraphVisualData.LineGraphData>.MoveNext
	|
	|-RVA: 0x23FEC64 Offset: 0x23FEC64 VA: 0x23FEC64
	|-Array.EmptyInternalEnumerator<LeagueWeekNumInfo>.MoveNext
	|
	|-RVA: 0x23FEE34 Offset: 0x23FEE34 VA: 0x23FEE34
	|-Array.EmptyInternalEnumerator<XPathNode>.MoveNext
	|
	|-RVA: 0x23FF014 Offset: 0x23FF014 VA: 0x23FF014
	|-Array.EmptyInternalEnumerator<XPathNodeRef>.MoveNext
	|
	|-RVA: 0x23FF1EC Offset: 0x23FF1EC VA: 0x23FF1EC
	|-Array.EmptyInternalEnumerator<ArgumentObject>.MoveNext
	|
	|-RVA: 0x23FF3D4 Offset: 0x23FF3D4 VA: 0x23FF3D4
	|-Array.EmptyInternalEnumerator<BSYMMGR.TypeArrayKey>.MoveNext
	|
	|-RVA: 0x23FF5AC Offset: 0x23FF5AC VA: 0x23FF5AC
	|-Array.EmptyInternalEnumerator<ConstVal>.MoveNext
	|
	|-RVA: 0x23FF77C Offset: 0x23FF77C VA: 0x23FF77C
	|-Array.EmptyInternalEnumerator<KeyPair<object, object>>.MoveNext
	|
	|-RVA: 0x23FF954 Offset: 0x23FF954 VA: 0x23FF954
	|-Array.EmptyInternalEnumerator<CodePointIndexer.TableRange>.MoveNext
	|
	|-RVA: 0x23FFB3C Offset: 0x23FFB3C VA: 0x23FFB3C
	|-Array.EmptyInternalEnumerator<JsonPosition>.MoveNext
	|
	|-RVA: 0x23FFD24 Offset: 0x23FFD24 VA: 0x23FFD24
	|-Array.EmptyInternalEnumerator<StructMultiKey<object, object>>.MoveNext
	|
	|-RVA: 0x23FFEFC Offset: 0x23FFEFC VA: 0x23FFEFC
	|-Array.EmptyInternalEnumerator<Aabb>.MoveNext
	|
	|-RVA: 0x24000DC Offset: 0x24000DC VA: 0x24000DC
	|-Array.EmptyInternalEnumerator<AffineTransform>.MoveNext
	|
	|-RVA: 0x24002C4 Offset: 0x24002C4 VA: 0x24002C4
	|-Array.EmptyInternalEnumerator<BIHNode>.MoveNext
	|
	|-RVA: 0x24004AC Offset: 0x24004AC VA: 0x24004AC
	|-Array.EmptyInternalEnumerator<CellSpan>.MoveNext
	|
	|-RVA: 0x240068C Offset: 0x240068C VA: 0x240068C
	|-Array.EmptyInternalEnumerator<ColliderRigidbody>.MoveNext
	|
	|-RVA: 0x2400874 Offset: 0x2400874 VA: 0x2400874
	|-Array.EmptyInternalEnumerator<ColliderShape>.MoveNext
	|
	|-RVA: 0x2400A5C Offset: 0x2400A5C VA: 0x2400A5C
	|-Array.EmptyInternalEnumerator<CollisionMaterial>.MoveNext
	|
	|-RVA: 0x2400C3C Offset: 0x2400C3C VA: 0x2400C3C
	|-Array.EmptyInternalEnumerator<DFNode>.MoveNext
	|
	|-RVA: 0x2400E24 Offset: 0x2400E24 VA: 0x2400E24
	|-Array.EmptyInternalEnumerator<DistanceFieldHeader>.MoveNext
	|
	|-RVA: 0x2400FF4 Offset: 0x2400FF4 VA: 0x2400FF4
	|-Array.EmptyInternalEnumerator<Edge>.MoveNext
	|
	|-RVA: 0x24011E0 Offset: 0x24011E0 VA: 0x24011E0
	|-Array.EmptyInternalEnumerator<EdgeMeshHeader>.MoveNext
	|
	|-RVA: 0x24013C8 Offset: 0x24013C8 VA: 0x24013C8
	|-Array.EmptyInternalEnumerator<HalfEdgeMesh.Face>.MoveNext
	|
	|-RVA: 0x2401598 Offset: 0x2401598 VA: 0x2401598
	|-Array.EmptyInternalEnumerator<HalfEdgeMesh.HalfEdge>.MoveNext
	|
	|-RVA: 0x2401780 Offset: 0x2401780 VA: 0x2401780
	|-Array.EmptyInternalEnumerator<HalfEdgeMesh.Vertex>.MoveNext
	|
	|-RVA: 0x2401968 Offset: 0x2401968 VA: 0x2401968
	|-Array.EmptyInternalEnumerator<HeightFieldHeader>.MoveNext
	|
	|-RVA: 0x2401B38 Offset: 0x2401B38 VA: 0x2401B38
	|-Array.EmptyInternalEnumerator<StructuralConstraint>.MoveNext
	|
	|-RVA: 0x2401D10 Offset: 0x2401D10 VA: 0x2401D10
	|-Array.EmptyInternalEnumerator<Triangle>.MoveNext
	|
	|-RVA: 0x2401EF8 Offset: 0x2401EF8 VA: 0x2401EF8
	|-Array.EmptyInternalEnumerator<TriangleMeshHeader>.MoveNext
	|
	|-RVA: 0x24020E0 Offset: 0x24020E0 VA: 0x24020E0
	|-Array.EmptyInternalEnumerator<VInt4>.MoveNext
	|
	|-RVA: 0x24022B8 Offset: 0x24022B8 VA: 0x24022B8
	|-Array.EmptyInternalEnumerator<Oni.Contact>.MoveNext
	|
	|-RVA: 0x24024A0 Offset: 0x24024A0 VA: 0x24024A0
	|-Array.EmptyInternalEnumerator<Oni.ProfileInfo>.MoveNext
	|
	|-RVA: 0x2402680 Offset: 0x2402680 VA: 0x2402680
	|-Array.EmptyInternalEnumerator<PlayerConcernDebug.ClubConcernCount>.MoveNext
	|
	|-RVA: 0x2402860 Offset: 0x2402860 VA: 0x2402860
	|-Array.EmptyInternalEnumerator<AnimationWarping.Warp>.MoveNext
	|
	|-RVA: 0x2402A48 Offset: 0x2402A48 VA: 0x2402A48
	|-Array.EmptyInternalEnumerator<GrounderQuadruped.Foot>.MoveNext
	|
	|-RVA: 0x2402C34 Offset: 0x2402C34 VA: 0x2402C34
	|-Array.EmptyInternalEnumerator<IKSolverLimb.AxisDirection>.MoveNext
	|
	|-RVA: 0x2402E1C Offset: 0x2402E1C VA: 0x2402E1C
	|-Array.EmptyInternalEnumerator<RuntimeErrorHandler.Log>.MoveNext
	|
	|-RVA: 0x2402FF4 Offset: 0x2402FF4 VA: 0x2402FF4
	|-Array.EmptyInternalEnumerator<SQLiteConnection.IndexInfo>.MoveNext
	|
	|-RVA: 0x24031D4 Offset: 0x24031D4 VA: 0x24031D4
	|-Array.EmptyInternalEnumerator<SQLiteConnection.IndexedColumn>.MoveNext
	|
	|-RVA: 0x24033AC Offset: 0x24033AC VA: 0x24033AC
	|-Array.EmptyInternalEnumerator<ArraySegment<byte>>.MoveNext
	|
	|-RVA: 0x2403584 Offset: 0x2403584 VA: 0x2403584
	|-Array.EmptyInternalEnumerator<bool>.MoveNext
	|
	|-RVA: 0x2403758 Offset: 0x2403758 VA: 0x2403758
	|-Array.EmptyInternalEnumerator<byte>.MoveNext
	|
	|-RVA: 0x2403928 Offset: 0x2403928 VA: 0x2403928
	|-Array.EmptyInternalEnumerator<ByteEnum>.MoveNext
	|
	|-RVA: 0x2403AF8 Offset: 0x2403AF8 VA: 0x2403AF8
	|-Array.EmptyInternalEnumerator<char>.MoveNext
	|
	|-RVA: 0x2403CC8 Offset: 0x2403CC8 VA: 0x2403CC8
	|-Array.EmptyInternalEnumerator<DictionaryEntry>.MoveNext
	|
	|-RVA: 0x2403EA0 Offset: 0x2403EA0 VA: 0x2403EA0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<ChartSparseDataSource.KeyElement, double>>.MoveNext
	|
	|-RVA: 0x2404080 Offset: 0x2404080 VA: 0x2404080
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<ChartItemIndex, object>>.MoveNext
	|
	|-RVA: 0x2404268 Offset: 0x2404268 VA: 0x2404268
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<DoubleVector3, KeyValuePair<object, object>>>.MoveNext
	|
	|-RVA: 0x2404450 Offset: 0x2404450 VA: 0x2404450
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<CompStatsInfo, object>>.MoveNext
	|
	|-RVA: 0x2404638 Offset: 0x2404638 VA: 0x2404638
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<XPathNodeRef, XPathNodeRef>>.MoveNext
	|
	|-RVA: 0x2404824 Offset: 0x2404824 VA: 0x2404824
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<BSYMMGR.TypeArrayKey, object>>.MoveNext
	|
	|-RVA: 0x2404A04 Offset: 0x2404A04 VA: 0x2404A04
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<KeyPair<object, object>, object>>.MoveNext
	|
	|-RVA: 0x2404BE4 Offset: 0x2404BE4 VA: 0x2404BE4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, CupWeekNumInfo>>.MoveNext
	|
	|-RVA: 0x2404DC4 Offset: 0x2404DC4 VA: 0x2404DC4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, bool>>.MoveNext
	|
	|-RVA: 0x2404FA0 Offset: 0x2404FA0 VA: 0x2404FA0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, byte>>.MoveNext
	|
	|-RVA: 0x240517C Offset: 0x240517C VA: 0x240517C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, int>>.MoveNext
	|
	|-RVA: 0x2405354 Offset: 0x2405354 VA: 0x2405354
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, object>>.MoveNext
	|
	|-RVA: 0x240553C Offset: 0x240553C VA: 0x240553C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, float>>.MoveNext
	|
	|-RVA: 0x2405714 Offset: 0x2405714 VA: 0x2405714
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<KeyValuePair<object, object>, object>>.MoveNext
	|
	|-RVA: 0x24058F4 Offset: 0x24058F4 VA: 0x24058F4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<DateTime, int>>.MoveNext
	|
	|-RVA: 0x2405ADC Offset: 0x2405ADC VA: 0x2405ADC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<double, object>>.MoveNext
	|
	|-RVA: 0x2405CC4 Offset: 0x2405CC4 VA: 0x2405CC4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Guid, object>>.MoveNext
	|
	|-RVA: 0x2405EA4 Offset: 0x2405EA4 VA: 0x2405EA4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, byte>>.MoveNext
	|
	|-RVA: 0x2406080 Offset: 0x2406080 VA: 0x2406080
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, DateTime>>.MoveNext
	|
	|-RVA: 0x2406268 Offset: 0x2406268 VA: 0x2406268
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, double>>.MoveNext
	|
	|-RVA: 0x2406450 Offset: 0x2406450 VA: 0x2406450
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, short>>.MoveNext
	|
	|-RVA: 0x240662C Offset: 0x240662C VA: 0x240662C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, object>>.MoveNext
	|
	|-RVA: 0x2406814 Offset: 0x2406814 VA: 0x2406814
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, float>>.MoveNext
	|
	|-RVA: 0x24069EC Offset: 0x24069EC VA: 0x24069EC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, bool>>.MoveNext
	|
	|-RVA: 0x2406BC4 Offset: 0x2406BC4 VA: 0x2406BC4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, byte>>.MoveNext
	|
	|-RVA: 0x2406D9C Offset: 0x2406D9C VA: 0x2406D9C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, char>>.MoveNext
	|
	|-RVA: 0x2406F74 Offset: 0x2406F74 VA: 0x2406F74
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, KeyValuePair<object, float>>>.MoveNext
	|
	|-RVA: 0x2407154 Offset: 0x2407154 VA: 0x2407154
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, DateTime>>.MoveNext
	|
	|-RVA: 0x240733C Offset: 0x240733C VA: 0x240733C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, double>>.MoveNext
	|
	|-RVA: 0x2407524 Offset: 0x2407524 VA: 0x2407524
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, short>>.MoveNext
	|
	|-RVA: 0x24076FC Offset: 0x24076FC VA: 0x24076FC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, int>>.MoveNext
	|
	|-RVA: 0x24078D4 Offset: 0x24078D4 VA: 0x24078D4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, Int32Enum>>.MoveNext
	|
	|-RVA: 0x2407AAC Offset: 0x2407AAC VA: 0x2407AAC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, long>>.MoveNext
	|
	|-RVA: 0x2407C94 Offset: 0x2407C94 VA: 0x2407C94
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, IntPtr>>.MoveNext
	|
	|-RVA: 0x2407E7C Offset: 0x2407E7C VA: 0x2407E7C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, object>>.MoveNext
	|
	|-RVA: 0x2408064 Offset: 0x2408064 VA: 0x2408064
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, float>>.MoveNext
	|
	|-RVA: 0x240823C Offset: 0x240823C VA: 0x240823C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, Vector3>>.MoveNext
	|
	|-RVA: 0x2408424 Offset: 0x2408424 VA: 0x2408424
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, bool>>.MoveNext
	|
	|-RVA: 0x24085FC Offset: 0x24085FC VA: 0x24085FC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, double>>.MoveNext
	|
	|-RVA: 0x24087E4 Offset: 0x24087E4 VA: 0x24087E4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, int>>.MoveNext
	|
	|-RVA: 0x24089BC Offset: 0x24089BC VA: 0x24089BC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, Int32Enum>>.MoveNext
	|
	|-RVA: 0x2408B94 Offset: 0x2408B94 VA: 0x2408B94
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, object>>.MoveNext
	|
	|-RVA: 0x2408D7C Offset: 0x2408D7C VA: 0x2408D7C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, float>>.MoveNext
	|
	|-RVA: 0x2408F54 Offset: 0x2408F54 VA: 0x2408F54
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<long, object>>.MoveNext
	|
	|-RVA: 0x218915C Offset: 0x218915C VA: 0x218915C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<IntPtr, object>>.MoveNext
	|
	|-RVA: 0x2189344 Offset: 0x2189344 VA: 0x2189344
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, ES2Header>>.MoveNext
	|
	|-RVA: 0x2189530 Offset: 0x2189530 VA: 0x2189530
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, ES2Tag>>.MoveNext
	|
	|-RVA: 0x2189724 Offset: 0x2189724 VA: 0x2189724
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, XPathNodeRef>>.MoveNext
	|
	|-RVA: 0x2189904 Offset: 0x2189904 VA: 0x2189904
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, SQLiteConnection.IndexInfo>>.MoveNext
	|
	|-RVA: 0x2189AEC Offset: 0x2189AEC VA: 0x2189AEC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, bool>>.MoveNext
	|
	|-RVA: 0x2189CD4 Offset: 0x2189CD4 VA: 0x2189CD4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, byte>>.MoveNext
	|
	|-RVA: 0x2189EBC Offset: 0x2189EBC VA: 0x2189EBC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, Decimal>>.MoveNext
	|
	|-RVA: 0x218A09C Offset: 0x218A09C VA: 0x218A09C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, double>>.MoveNext
	|
	|-RVA: 0x218A284 Offset: 0x218A284 VA: 0x218A284
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, short>>.MoveNext
	|
	|-RVA: 0x218A46C Offset: 0x218A46C VA: 0x218A46C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, int>>.MoveNext
	|
	|-RVA: 0x218A654 Offset: 0x218A654 VA: 0x218A654
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, Int32Enum>>.MoveNext
	|
	|-RVA: 0x218A83C Offset: 0x218A83C VA: 0x218A83C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, object>>.MoveNext
	|
	|-RVA: 0x218AA24 Offset: 0x218AA24 VA: 0x218AA24
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, ResourceLocator>>.MoveNext
	|
	|-RVA: 0x218AC04 Offset: 0x218AC04 VA: 0x218AC04
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, float>>.MoveNext
	|
	|-RVA: 0x218ADEC Offset: 0x218ADEC VA: 0x218ADEC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, uint>>.MoveNext
	|
	|-RVA: 0x218AFD4 Offset: 0x218AFD4 VA: 0x218AFD4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, UInt32Enum>>.MoveNext
	|
	|-RVA: 0x218B1BC Offset: 0x218B1BC VA: 0x218B1BC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, Playable>>.MoveNext
	|
	|-RVA: 0x218B39C Offset: 0x218B39C VA: 0x218B39C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<HandleRef, object>>.MoveNext
	|
	|-RVA: 0x218B57C Offset: 0x218B57C VA: 0x218B57C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<float, int>>.MoveNext
	|
	|-RVA: 0x218B754 Offset: 0x218B754 VA: 0x218B754
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<uint, int>>.MoveNext
	|
	|-RVA: 0x218B92C Offset: 0x218B92C VA: 0x218B92C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<uint, object>>.MoveNext
	|
	|-RVA: 0x218BB14 Offset: 0x218BB14 VA: 0x218BB14
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<ValueTuple<object, int>, object>>.MoveNext
	|
	|-RVA: 0x218BCF4 Offset: 0x218BCF4 VA: 0x218BCF4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<TerrainUtility.TerrainMap.TileCoord, object>>.MoveNext
	|
	|-RVA: 0x218BEDC Offset: 0x218BEDC VA: 0x218BEDC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Vector2Int, HalfEdgeMesh.HalfEdge>>.MoveNext
	|
	|-RVA: 0x218C0C8 Offset: 0x218C0C8 VA: 0x218C0C8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Vector3, HalfEdgeMesh.Vertex>>.MoveNext
	|
	|-RVA: 0x218C2B4 Offset: 0x218C2B4 VA: 0x218C2B4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Vector3, Vector3>>.MoveNext
	|
	|-RVA: 0x218C494 Offset: 0x218C494 VA: 0x218C494
	|-Array.EmptyInternalEnumerator<HashSet.Slot<int>>.MoveNext
	|
	|-RVA: 0x218C670 Offset: 0x218C670 VA: 0x218C670
	|-Array.EmptyInternalEnumerator<HashSet.Slot<Int32Enum>>.MoveNext
	|
	|-RVA: 0x218C84C Offset: 0x218C84C VA: 0x218C84C
	|-Array.EmptyInternalEnumerator<HashSet.Slot<object>>.MoveNext
	|
	|-RVA: 0x218CA24 Offset: 0x218CA24 VA: 0x218CA24
	|-Array.EmptyInternalEnumerator<KeyValuePair<ChartSparseDataSource.KeyElement, double>>.MoveNext
	|
	|-RVA: 0x218CC0C Offset: 0x218CC0C VA: 0x218CC0C
	|-Array.EmptyInternalEnumerator<KeyValuePair<ChartItemIndex, object>>.MoveNext
	|
	|-RVA: 0x218CDE4 Offset: 0x218CDE4 VA: 0x218CDE4
	|-Array.EmptyInternalEnumerator<KeyValuePair<DoubleVector3, KeyValuePair<object, object>>>.MoveNext
	|
	|-RVA: 0x218CFD0 Offset: 0x218CFD0 VA: 0x218CFD0
	|-Array.EmptyInternalEnumerator<KeyValuePair<CompStatsInfo, object>>.MoveNext
	|
	|-RVA: 0x218D1A8 Offset: 0x218D1A8 VA: 0x218D1A8
	|-Array.EmptyInternalEnumerator<KeyValuePair<XPathNodeRef, XPathNodeRef>>.MoveNext
	|
	|-RVA: 0x218D388 Offset: 0x218D388 VA: 0x218D388
	|-Array.EmptyInternalEnumerator<KeyValuePair<BSYMMGR.TypeArrayKey, object>>.MoveNext
	|
	|-RVA: 0x218D570 Offset: 0x218D570 VA: 0x218D570
	|-Array.EmptyInternalEnumerator<KeyValuePair<KeyPair<object, object>, object>>.MoveNext
	|
	|-RVA: 0x218D758 Offset: 0x218D758 VA: 0x218D758
	|-Array.EmptyInternalEnumerator<KeyValuePair<StructMultiKey<object, object>, object>>.MoveNext
	|
	|-RVA: 0x218D940 Offset: 0x218D940 VA: 0x218D940
	|-Array.EmptyInternalEnumerator<KeyValuePair<bool, object>>.MoveNext
	|
	|-RVA: 0x218DB18 Offset: 0x218DB18 VA: 0x218DB18
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, CupWeekNumInfo>>.MoveNext
	|
	|-RVA: 0x218DD00 Offset: 0x218DD00 VA: 0x218DD00
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, bool>>.MoveNext
	|
	|-RVA: 0x218DED0 Offset: 0x218DED0 VA: 0x218DED0
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, byte>>.MoveNext
	|
	|-RVA: 0x218E0A0 Offset: 0x218E0A0 VA: 0x218E0A0
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, int>>.MoveNext
	|
	|-RVA: 0x218E270 Offset: 0x218E270 VA: 0x218E270
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, object>>.MoveNext
	|
	|-RVA: 0x218E448 Offset: 0x218E448 VA: 0x218E448
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, float>>.MoveNext
	|
	|-RVA: 0x218E618 Offset: 0x218E618 VA: 0x218E618
	|-Array.EmptyInternalEnumerator<KeyValuePair<KeyValuePair<object, object>, object>>.MoveNext
	|
	|-RVA: 0x218E800 Offset: 0x218E800 VA: 0x218E800
	|-Array.EmptyInternalEnumerator<KeyValuePair<DateTime, int>>.MoveNext
	|
	|-RVA: 0x218E9D8 Offset: 0x218E9D8 VA: 0x218E9D8
	|-Array.EmptyInternalEnumerator<KeyValuePair<DateTime, object>>.MoveNext
	|
	|-RVA: 0x218EBB0 Offset: 0x218EBB0 VA: 0x218EBB0
	|-Array.EmptyInternalEnumerator<KeyValuePair<double, object>>.MoveNext
	|
	|-RVA: 0x218ED88 Offset: 0x218ED88 VA: 0x218ED88
	|-Array.EmptyInternalEnumerator<KeyValuePair<Guid, object>>.MoveNext
	|
	|-RVA: 0x218EF70 Offset: 0x218EF70 VA: 0x218EF70
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, byte>>.MoveNext
	|
	|-RVA: 0x218F140 Offset: 0x218F140 VA: 0x218F140
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, DateTime>>.MoveNext
	|
	|-RVA: 0x218F318 Offset: 0x218F318 VA: 0x218F318
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, double>>.MoveNext
	|
	|-RVA: 0x218F4F0 Offset: 0x218F4F0 VA: 0x218F4F0
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, short>>.MoveNext
	|
	|-RVA: 0x218F6C0 Offset: 0x218F6C0 VA: 0x218F6C0
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, object>>.MoveNext
	|
	|-RVA: 0x218F898 Offset: 0x218F898 VA: 0x218F898
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, float>>.MoveNext
	|
	|-RVA: 0x218FA68 Offset: 0x218FA68 VA: 0x218FA68
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, bool>>.MoveNext
	|
	|-RVA: 0x218FC38 Offset: 0x218FC38 VA: 0x218FC38
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, byte>>.MoveNext
	|
	|-RVA: 0x218FE08 Offset: 0x218FE08 VA: 0x218FE08
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, char>>.MoveNext
	|
	|-RVA: 0x218FFD8 Offset: 0x218FFD8 VA: 0x218FFD8
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, KeyValuePair<object, float>>>.MoveNext
	|
	|-RVA: 0x21901C0 Offset: 0x21901C0 VA: 0x21901C0
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, DateTime>>.MoveNext
	|
	|-RVA: 0x2190398 Offset: 0x2190398 VA: 0x2190398
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, double>>.MoveNext
	|
	|-RVA: 0x2190570 Offset: 0x2190570 VA: 0x2190570
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, short>>.MoveNext
	|
	|-RVA: 0x2190740 Offset: 0x2190740 VA: 0x2190740
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, int>>.MoveNext
	|
	|-RVA: 0x2190910 Offset: 0x2190910 VA: 0x2190910
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, Int32Enum>>.MoveNext
	|
	|-RVA: 0x2190AE0 Offset: 0x2190AE0 VA: 0x2190AE0
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, long>>.MoveNext
	|
	|-RVA: 0x2190CB8 Offset: 0x2190CB8 VA: 0x2190CB8
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, IntPtr>>.MoveNext
	|
	|-RVA: 0x2190E90 Offset: 0x2190E90 VA: 0x2190E90
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, object>>.MoveNext
	|
	|-RVA: 0x2191068 Offset: 0x2191068 VA: 0x2191068
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, float>>.MoveNext
	|
	|-RVA: 0x2191238 Offset: 0x2191238 VA: 0x2191238
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, Vector3>>.MoveNext
	|
	|-RVA: 0x2191410 Offset: 0x2191410 VA: 0x2191410
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, bool>>.MoveNext
	|
	|-RVA: 0x21915E0 Offset: 0x21915E0 VA: 0x21915E0
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, double>>.MoveNext
	|
	|-RVA: 0x21917B8 Offset: 0x21917B8 VA: 0x21917B8
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, int>>.MoveNext
	|
	|-RVA: 0x2191988 Offset: 0x2191988 VA: 0x2191988
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, Int32Enum>>.MoveNext
	|
	|-RVA: 0x2191B58 Offset: 0x2191B58 VA: 0x2191B58
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, object>>.MoveNext
	|
	|-RVA: 0x2191D30 Offset: 0x2191D30 VA: 0x2191D30
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, float>>.MoveNext
	|
	|-RVA: 0x2191F00 Offset: 0x2191F00 VA: 0x2191F00
	|-Array.EmptyInternalEnumerator<KeyValuePair<long, object>>.MoveNext
	|
	|-RVA: 0x21920D8 Offset: 0x21920D8 VA: 0x21920D8
	|-Array.EmptyInternalEnumerator<KeyValuePair<IntPtr, object>>.MoveNext
	|
	|-RVA: 0x21922B0 Offset: 0x21922B0 VA: 0x21922B0
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, ES2Header>>.MoveNext
	|
	|-RVA: 0x2192490 Offset: 0x2192490 VA: 0x2192490
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, ES2Tag>>.MoveNext
	|
	|-RVA: 0x2192678 Offset: 0x2192678 VA: 0x2192678
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, XPathNodeRef>>.MoveNext
	|
	|-RVA: 0x2192860 Offset: 0x2192860 VA: 0x2192860
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, SQLiteConnection.IndexInfo>>.MoveNext
	|
	|-RVA: 0x2192A4C Offset: 0x2192A4C VA: 0x2192A4C
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, bool>>.MoveNext
	|
	|-RVA: 0x2192C24 Offset: 0x2192C24 VA: 0x2192C24
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, byte>>.MoveNext
	|
	|-RVA: 0x2192DFC Offset: 0x2192DFC VA: 0x2192DFC
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, Decimal>>.MoveNext
	|
	|-RVA: 0x2192FE4 Offset: 0x2192FE4 VA: 0x2192FE4
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, double>>.MoveNext
	|
	|-RVA: 0x21931BC Offset: 0x21931BC VA: 0x21931BC
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, short>>.MoveNext
	|
	|-RVA: 0x2193394 Offset: 0x2193394 VA: 0x2193394
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, int>>.MoveNext
	|
	|-RVA: 0x219356C Offset: 0x219356C VA: 0x219356C
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, Int32Enum>>.MoveNext
	|
	|-RVA: 0x2193744 Offset: 0x2193744 VA: 0x2193744
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, object>>.MoveNext
	|
	|-RVA: 0x219391C Offset: 0x219391C VA: 0x219391C
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, ResourceLocator>>.MoveNext
	|
	|-RVA: 0x2193B04 Offset: 0x2193B04 VA: 0x2193B04
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, float>>.MoveNext
	|
	|-RVA: 0x2193CDC Offset: 0x2193CDC VA: 0x2193CDC
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, uint>>.MoveNext
	|
	|-RVA: 0x2193EB4 Offset: 0x2193EB4 VA: 0x2193EB4
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, UInt32Enum>>.MoveNext
	|
	|-RVA: 0x219408C Offset: 0x219408C VA: 0x219408C
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, Playable>>.MoveNext
	|
	|-RVA: 0x2194274 Offset: 0x2194274 VA: 0x2194274
	|-Array.EmptyInternalEnumerator<KeyValuePair<HandleRef, object>>.MoveNext
	|
	|-RVA: 0x219445C Offset: 0x219445C VA: 0x219445C
	|-Array.EmptyInternalEnumerator<KeyValuePair<float, int>>.MoveNext
	|
	|-RVA: 0x219462C Offset: 0x219462C VA: 0x219462C
	|-Array.EmptyInternalEnumerator<KeyValuePair<uint, int>>.MoveNext
	|
	|-RVA: 0x21947FC Offset: 0x21947FC VA: 0x21947FC
	|-Array.EmptyInternalEnumerator<KeyValuePair<uint, object>>.MoveNext
	|
	|-RVA: 0x21949D4 Offset: 0x21949D4 VA: 0x21949D4
	|-Array.EmptyInternalEnumerator<KeyValuePair<ValueTuple<object, int>, object>>.MoveNext
	|
	|-RVA: 0x2194BBC Offset: 0x2194BBC VA: 0x2194BBC
	|-Array.EmptyInternalEnumerator<KeyValuePair<TerrainUtility.TerrainMap.TileCoord, object>>.MoveNext
	|
	|-RVA: 0x2194D94 Offset: 0x2194D94 VA: 0x2194D94
	|-Array.EmptyInternalEnumerator<KeyValuePair<Vector2Int, HalfEdgeMesh.HalfEdge>>.MoveNext
	|
	|-RVA: 0x2194F74 Offset: 0x2194F74 VA: 0x2194F74
	|-Array.EmptyInternalEnumerator<KeyValuePair<Vector3, HalfEdgeMesh.Vertex>>.MoveNext
	|
	|-RVA: 0x2195154 Offset: 0x2195154 VA: 0x2195154
	|-Array.EmptyInternalEnumerator<KeyValuePair<Vector3, Vector3>>.MoveNext
	|
	|-RVA: 0x219533C Offset: 0x219533C VA: 0x219533C
	|-Array.EmptyInternalEnumerator<Hashtable.bucket>.MoveNext
	|
	|-RVA: 0x2195524 Offset: 0x2195524 VA: 0x2195524
	|-Array.EmptyInternalEnumerator<AttributeCollection.AttributeEntry>.MoveNext
	|
	|-RVA: 0x21956FC Offset: 0x21956FC VA: 0x21956FC
	|-Array.EmptyInternalEnumerator<DataError.ColumnError>.MoveNext
	|
	|-RVA: 0x21958D4 Offset: 0x21958D4 VA: 0x21958D4
	|-Array.EmptyInternalEnumerator<ExpressionParser.ReservedWords>.MoveNext
	|
	|-RVA: 0x2195AAC Offset: 0x2195AAC VA: 0x2195AAC
	|-Array.EmptyInternalEnumerator<IndexField>.MoveNext
	|
	|-RVA: 0x2195C84 Offset: 0x2195C84 VA: 0x2195C84
	|-Array.EmptyInternalEnumerator<RBTree.Node<int>>.MoveNext
	|
	|-RVA: 0x2195E64 Offset: 0x2195E64 VA: 0x2195E64
	|-Array.EmptyInternalEnumerator<RBTree.Node<object>>.MoveNext
	|
	|-RVA: 0x2196050 Offset: 0x2196050 VA: 0x2196050
	|-Array.EmptyInternalEnumerator<SqlBinary>.MoveNext
	|
	|-RVA: 0x2196220 Offset: 0x2196220 VA: 0x2196220
	|-Array.EmptyInternalEnumerator<SqlBoolean>.MoveNext
	|
	|-RVA: 0x21963F0 Offset: 0x21963F0 VA: 0x21963F0
	|-Array.EmptyInternalEnumerator<SqlByte>.MoveNext
	|
	|-RVA: 0x21965C0 Offset: 0x21965C0 VA: 0x21965C0
	|-Array.EmptyInternalEnumerator<SqlDateTime>.MoveNext
	|
	|-RVA: 0x219679C Offset: 0x219679C VA: 0x219679C
	|-Array.EmptyInternalEnumerator<SqlDecimal>.MoveNext
	|
	|-RVA: 0x2196984 Offset: 0x2196984 VA: 0x2196984
	|-Array.EmptyInternalEnumerator<SqlDouble>.MoveNext
	|
	|-RVA: 0x2196B5C Offset: 0x2196B5C VA: 0x2196B5C
	|-Array.EmptyInternalEnumerator<SqlGuid>.MoveNext
	|
	|-RVA: 0x2196D2C Offset: 0x2196D2C VA: 0x2196D2C
	|-Array.EmptyInternalEnumerator<SqlInt16>.MoveNext
	|
	|-RVA: 0x2196EFC Offset: 0x2196EFC VA: 0x2196EFC
	|-Array.EmptyInternalEnumerator<SqlInt32>.MoveNext
	|
	|-RVA: 0x21970CC Offset: 0x21970CC VA: 0x21970CC
	|-Array.EmptyInternalEnumerator<SqlInt64>.MoveNext
	|
	|-RVA: 0x21972A4 Offset: 0x21972A4 VA: 0x21972A4
	|-Array.EmptyInternalEnumerator<SqlMoney>.MoveNext
	|
	|-RVA: 0x219747C Offset: 0x219747C VA: 0x219747C
	|-Array.EmptyInternalEnumerator<SqlSingle>.MoveNext
	|
	|-RVA: 0x219764C Offset: 0x219764C VA: 0x219764C
	|-Array.EmptyInternalEnumerator<SqlString>.MoveNext
	|
	|-RVA: 0x219782C Offset: 0x219782C VA: 0x219782C
	|-Array.EmptyInternalEnumerator<DateTime>.MoveNext
	|
	|-RVA: 0x21979FC Offset: 0x21979FC VA: 0x21979FC
	|-Array.EmptyInternalEnumerator<DateTimeOffset>.MoveNext
	|
	|-RVA: 0x2197BD4 Offset: 0x2197BD4 VA: 0x2197BD4
	|-Array.EmptyInternalEnumerator<Decimal>.MoveNext
	|
	|-RVA: 0x2197DAC Offset: 0x2197DAC VA: 0x2197DAC
	|-Array.EmptyInternalEnumerator<double>.MoveNext
	|
	|-RVA: 0x2197F7C Offset: 0x2197F7C VA: 0x2197F7C
	|-Array.EmptyInternalEnumerator<BindingRestrictions.TestBuilder.AndNode>.MoveNext
	|
	|-RVA: 0x2198154 Offset: 0x2198154 VA: 0x2198154
	|-Array.EmptyInternalEnumerator<CalendricalCalculationsHelper.EphemerisCorrectionAlgorithmMap>.MoveNext
	|
	|-RVA: 0x2198324 Offset: 0x2198324 VA: 0x2198324
	|-Array.EmptyInternalEnumerator<InternalCodePageDataItem>.MoveNext
	|
	|-RVA: 0x21984FC Offset: 0x21984FC VA: 0x21984FC
	|-Array.EmptyInternalEnumerator<InternalEncodingDataItem>.MoveNext
	|
	|-RVA: 0x21986D4 Offset: 0x21986D4 VA: 0x21986D4
	|-Array.EmptyInternalEnumerator<TimeSpanParse.TimeSpanToken>.MoveNext
	|
	|-RVA: 0x21988BC Offset: 0x21988BC VA: 0x21988BC
	|-Array.EmptyInternalEnumerator<UmAlQuraCalendar.DateMapping>.MoveNext
	|
	|-RVA: 0x2198A94 Offset: 0x2198A94 VA: 0x2198A94
	|-Array.EmptyInternalEnumerator<Guid>.MoveNext
	|
	|-RVA: 0x2198C6C Offset: 0x2198C6C VA: 0x2198C6C
	|-Array.EmptyInternalEnumerator<ZipGenericExtraField>.MoveNext
	|
	|-RVA: 0x2198E44 Offset: 0x2198E44 VA: 0x2198E44
	|-Array.EmptyInternalEnumerator<short>.MoveNext
	|
	|-RVA: 0x2199014 Offset: 0x2199014 VA: 0x2199014
	|-Array.EmptyInternalEnumerator<int>.MoveNext
	|
	|-RVA: 0x21991E4 Offset: 0x21991E4 VA: 0x21991E4
	|-Array.EmptyInternalEnumerator<Int32Enum>.MoveNext
	|
	|-RVA: 0x21993B4 Offset: 0x21993B4 VA: 0x21993B4
	|-Array.EmptyInternalEnumerator<long>.MoveNext
	|
	|-RVA: 0x2199584 Offset: 0x2199584 VA: 0x2199584
	|-Array.EmptyInternalEnumerator<IntPtr>.MoveNext
	|
	|-RVA: 0x2199754 Offset: 0x2199754 VA: 0x2199754
	|-Array.EmptyInternalEnumerator<InterpretedFrameInfo>.MoveNext
	|
	|-RVA: 0x219992C Offset: 0x219992C VA: 0x219992C
	|-Array.EmptyInternalEnumerator<LocalDefinition>.MoveNext
	|
	|-RVA: 0x2199B04 Offset: 0x2199B04 VA: 0x2199B04
	|-Array.EmptyInternalEnumerator<RuntimeLabel>.MoveNext
	|
	|-RVA: 0x2199CE0 Offset: 0x2199CE0 VA: 0x2199CE0
	|-Array.EmptyInternalEnumerator<Set.Slot<LeagueWeekNumInfo>>.MoveNext
	|
	|-RVA: 0x2199EB8 Offset: 0x2199EB8 VA: 0x2199EB8
	|-Array.EmptyInternalEnumerator<Set.Slot<char>>.MoveNext
	|
	|-RVA: 0x219A094 Offset: 0x219A094 VA: 0x219A094
	|-Array.EmptyInternalEnumerator<Set.Slot<int>>.MoveNext
	|
	|-RVA: 0x219A270 Offset: 0x219A270 VA: 0x219A270
	|-Array.EmptyInternalEnumerator<Set.Slot<object>>.MoveNext
	|
	|-RVA: 0x219A458 Offset: 0x219A458 VA: 0x219A458
	|-Array.EmptyInternalEnumerator<CookieTokenizer.RecognizedAttribute>.MoveNext
	|
	|-RVA: 0x219A630 Offset: 0x219A630 VA: 0x219A630
	|-Array.EmptyInternalEnumerator<HeaderVariantInfo>.MoveNext
	|
	|-RVA: 0x219A808 Offset: 0x219A808 VA: 0x219A808
	|-Array.EmptyInternalEnumerator<Socket.WSABUF>.MoveNext
	|
	|-RVA: 0x219A9E0 Offset: 0x219A9E0 VA: 0x219A9E0
	|-Array.EmptyInternalEnumerator<BigInteger>.MoveNext
	|
	|-RVA: 0x219ABB8 Offset: 0x219ABB8 VA: 0x219ABB8
	|-Array.EmptyInternalEnumerator<object>.MoveNext
	|
	|-RVA: 0x219AD48 Offset: 0x219AD48 VA: 0x219AD48
	|-Array.EmptyInternalEnumerator<ParameterizedStrings.FormatParam>.MoveNext
	|
	|-RVA: 0x219AF20 Offset: 0x219AF20 VA: 0x219AF20
	|-Array.EmptyInternalEnumerator<CustomAttributeNamedArgument>.MoveNext
	|
	|-RVA: 0x219B108 Offset: 0x219B108 VA: 0x219B108
	|-Array.EmptyInternalEnumerator<CustomAttributeTypedArgument>.MoveNext
	|
	|-RVA: 0x219B2E0 Offset: 0x219B2E0 VA: 0x219B2E0
	|-Array.EmptyInternalEnumerator<ParameterModifier>.MoveNext
	|
	|-RVA: 0x219B4B0 Offset: 0x219B4B0 VA: 0x219B4B0
	|-Array.EmptyInternalEnumerator<ResourceLocator>.MoveNext
	|
	|-RVA: 0x219B688 Offset: 0x219B688 VA: 0x219B688
	|-Array.EmptyInternalEnumerator<Ephemeron>.MoveNext
	|
	|-RVA: 0x219B860 Offset: 0x219B860 VA: 0x219B860
	|-Array.EmptyInternalEnumerator<GCHandle>.MoveNext
	|
	|-RVA: 0x219BA30 Offset: 0x219BA30 VA: 0x219BA30
	|-Array.EmptyInternalEnumerator<HandleRef>.MoveNext
	|
	|-RVA: 0x219BC08 Offset: 0x219BC08 VA: 0x219BC08
	|-Array.EmptyInternalEnumerator<sbyte>.MoveNext
	|
	|-RVA: 0x219BDD8 Offset: 0x219BDD8 VA: 0x219BDD8
	|-Array.EmptyInternalEnumerator<X509ChainStatus>.MoveNext
	|
	|-RVA: 0x219BFB0 Offset: 0x219BFB0 VA: 0x219BFB0
	|-Array.EmptyInternalEnumerator<float>.MoveNext
	|
	|-RVA: 0x219C180 Offset: 0x219C180 VA: 0x219C180
	|-Array.EmptyInternalEnumerator<RegexCharClass.LowerCaseMapping>.MoveNext
	|
	|-RVA: 0x219C35C Offset: 0x219C35C VA: 0x219C35C
	|-Array.EmptyInternalEnumerator<CancellationTokenRegistration>.MoveNext
	|
	|-RVA: 0x219C544 Offset: 0x219C544 VA: 0x219C544
	|-Array.EmptyInternalEnumerator<TimeSpan>.MoveNext
	|
	|-RVA: 0x219C714 Offset: 0x219C714 VA: 0x219C714
	|-Array.EmptyInternalEnumerator<ushort>.MoveNext
	|
	|-RVA: 0x219C8E4 Offset: 0x219C8E4 VA: 0x219C8E4
	|-Array.EmptyInternalEnumerator<UInt16Enum>.MoveNext
	|
	|-RVA: 0x219CAB4 Offset: 0x219CAB4 VA: 0x219CAB4
	|-Array.EmptyInternalEnumerator<uint>.MoveNext
	|
	|-RVA: 0x219CC84 Offset: 0x219CC84 VA: 0x219CC84
	|-Array.EmptyInternalEnumerator<UInt32Enum>.MoveNext
	|
	|-RVA: 0x219CE54 Offset: 0x219CE54 VA: 0x219CE54
	|-Array.EmptyInternalEnumerator<ulong>.MoveNext
	|
	|-RVA: 0x219D024 Offset: 0x219D024 VA: 0x219D024
	|-Array.EmptyInternalEnumerator<ValueTuple<int, object>>.MoveNext
	|
	|-RVA: 0x219D1FC Offset: 0x219D1FC VA: 0x219D1FC
	|-Array.EmptyInternalEnumerator<ValueTuple<object, int>>.MoveNext
	|
	|-RVA: 0x219D3D4 Offset: 0x219D3D4 VA: 0x219D3D4
	|-Array.EmptyInternalEnumerator<ValueTuple<object, ValueTuple<object, int>>>.MoveNext
	|
	|-RVA: 0x219D5BC Offset: 0x219D5BC VA: 0x219D5BC
	|-Array.EmptyInternalEnumerator<ValueTuple<float, object>>.MoveNext
	|
	|-RVA: 0x219D794 Offset: 0x219D794 VA: 0x219D794
	|-Array.EmptyInternalEnumerator<XHashtable.XHashtableState.Entry<object>>.MoveNext
	|
	|-RVA: 0x219D96C Offset: 0x219D96C VA: 0x219D96C
	|-Array.EmptyInternalEnumerator<FacetsChecker.FacetsCompiler.Map>.MoveNext
	|
	|-RVA: 0x219DB44 Offset: 0x219DB44 VA: 0x219DB44
	|-Array.EmptyInternalEnumerator<RangePositionInfo>.MoveNext
	|
	|-RVA: 0x219DD1C Offset: 0x219DD1C VA: 0x219DD1C
	|-Array.EmptyInternalEnumerator<SequenceNode.SequenceConstructPosContext>.MoveNext
	|
	|-RVA: 0x219DF08 Offset: 0x219DF08 VA: 0x219DF08
	|-Array.EmptyInternalEnumerator<XmlSchemaObjectTable.XmlSchemaObjectEntry>.MoveNext
	|
	|-RVA: 0x219E0E0 Offset: 0x219E0E0 VA: 0x219E0E0
	|-Array.EmptyInternalEnumerator<XmlEventCache.XmlEvent>.MoveNext
	|
	|-RVA: 0x219E2CC Offset: 0x219E2CC VA: 0x219E2CC
	|-Array.EmptyInternalEnumerator<XmlNamespaceManager.NamespaceDeclaration>.MoveNext
	|
	|-RVA: 0x219E4B4 Offset: 0x219E4B4 VA: 0x219E4B4
	|-Array.EmptyInternalEnumerator<XmlNodeReaderNavigator.VirtualAttribute>.MoveNext
	|
	|-RVA: 0x219E68C Offset: 0x219E68C VA: 0x219E68C
	|-Array.EmptyInternalEnumerator<XmlSqlBinaryReader.AttrInfo>.MoveNext
	|
	|-RVA: 0x219E874 Offset: 0x219E874 VA: 0x219E874
	|-Array.EmptyInternalEnumerator<XmlSqlBinaryReader.ElemInfo>.MoveNext
	|
	|-RVA: 0x219EA5C Offset: 0x219EA5C VA: 0x219EA5C
	|-Array.EmptyInternalEnumerator<XmlSqlBinaryReader.QName>.MoveNext
	|
	|-RVA: 0x219EC44 Offset: 0x219EC44 VA: 0x219EC44
	|-Array.EmptyInternalEnumerator<XmlTextReaderImpl.ParsingState>.MoveNext
	|
	|-RVA: 0x219EE2C Offset: 0x219EE2C VA: 0x219EE2C
	|-Array.EmptyInternalEnumerator<XmlTextWriter.Namespace>.MoveNext
	|
	|-RVA: 0x219F014 Offset: 0x219F014 VA: 0x219F014
	|-Array.EmptyInternalEnumerator<XmlTextWriter.TagInfo>.MoveNext
	|
	|-RVA: 0x219F208 Offset: 0x219F208 VA: 0x219F208
	|-Array.EmptyInternalEnumerator<XmlWellFormedWriter.AttrName>.MoveNext
	|
	|-RVA: 0x219F3E8 Offset: 0x219F3E8 VA: 0x219F3E8
	|-Array.EmptyInternalEnumerator<XmlWellFormedWriter.ElementScope>.MoveNext
	|
	|-RVA: 0x219F5D0 Offset: 0x219F5D0 VA: 0x219F5D0
	|-Array.EmptyInternalEnumerator<XmlWellFormedWriter.Namespace>.MoveNext
	|
	|-RVA: 0x219F7B8 Offset: 0x219F7B8 VA: 0x219F7B8
	|-Array.EmptyInternalEnumerator<MaterialReference>.MoveNext
	|
	|-RVA: 0x19DC548 Offset: 0x19DC548 VA: 0x19DC548
	|-Array.EmptyInternalEnumerator<RichTextTagAttribute>.MoveNext
	|
	|-RVA: 0x19DC730 Offset: 0x19DC730 VA: 0x19DC730
	|-Array.EmptyInternalEnumerator<TexturePacker.SpriteData>.MoveNext
	|
	|-RVA: 0x19DC918 Offset: 0x19DC918 VA: 0x19DC918
	|-Array.EmptyInternalEnumerator<TMP_CharacterInfo>.MoveNext
	|
	|-RVA: 0x19DCB00 Offset: 0x19DCB00 VA: 0x19DCB00
	|-Array.EmptyInternalEnumerator<TMP_FontWeightPair>.MoveNext
	|
	|-RVA: 0x19DCCD8 Offset: 0x19DCCD8 VA: 0x19DCCD8
	|-Array.EmptyInternalEnumerator<TMP_LineInfo>.MoveNext
	|
	|-RVA: 0x19DCEC0 Offset: 0x19DCEC0 VA: 0x19DCEC0
	|-Array.EmptyInternalEnumerator<TMP_LinkInfo>.MoveNext
	|
	|-RVA: 0x19DD0AC Offset: 0x19DD0AC VA: 0x19DD0AC
	|-Array.EmptyInternalEnumerator<TMP_MeshInfo>.MoveNext
	|
	|-RVA: 0x19DD294 Offset: 0x19DD294 VA: 0x19DD294
	|-Array.EmptyInternalEnumerator<TMP_PageInfo>.MoveNext
	|
	|-RVA: 0x19DD47C Offset: 0x19DD47C VA: 0x19DD47C
	|-Array.EmptyInternalEnumerator<TMP_Text.UnicodeChar>.MoveNext
	|
	|-RVA: 0x19DD658 Offset: 0x19DD658 VA: 0x19DD658
	|-Array.EmptyInternalEnumerator<TMP_WordInfo>.MoveNext
	|
	|-RVA: 0x19DD840 Offset: 0x19DD840 VA: 0x19DD840
	|-Array.EmptyInternalEnumerator<MoreButton.PopupMenuItem>.MoveNext
	|
	|-RVA: 0x19DDA18 Offset: 0x19DDA18 VA: 0x19DDA18
	|-Array.EmptyInternalEnumerator<Settings.NotificationProfile>.MoveNext
	|
	|-RVA: 0x19DDC00 Offset: 0x19DDC00 VA: 0x19DDC00
	|-Array.EmptyInternalEnumerator<AnimatorClipInfo>.MoveNext
	|
	|-RVA: 0x19DDDD0 Offset: 0x19DDDD0 VA: 0x19DDDD0
	|-Array.EmptyInternalEnumerator<BeforeRenderHelper.OrderBlock>.MoveNext
	|
	|-RVA: 0x19DDFA8 Offset: 0x19DDFA8 VA: 0x19DDFA8
	|-Array.EmptyInternalEnumerator<BoneWeight>.MoveNext
	|
	|-RVA: 0x19DE188 Offset: 0x19DE188 VA: 0x19DE188
	|-Array.EmptyInternalEnumerator<BoundingSphere>.MoveNext
	|
	|-RVA: 0x19DE364 Offset: 0x19DE364 VA: 0x19DE364
	|-Array.EmptyInternalEnumerator<Color32>.MoveNext
	|
	|-RVA: 0x19DE534 Offset: 0x19DE534 VA: 0x19DE534
	|-Array.EmptyInternalEnumerator<Color>.MoveNext
	|
	|-RVA: 0x19DE710 Offset: 0x19DE710 VA: 0x19DE710
	|-Array.EmptyInternalEnumerator<CombineInstance>.MoveNext
	|
	|-RVA: 0x19DE8F8 Offset: 0x19DE8F8 VA: 0x19DE8F8
	|-Array.EmptyInternalEnumerator<ContactPoint2D>.MoveNext
	|
	|-RVA: 0x19DEAEC Offset: 0x19DEAEC VA: 0x19DEAEC
	|-Array.EmptyInternalEnumerator<ContactPoint>.MoveNext
	|
	|-RVA: 0x19DECD8 Offset: 0x19DECD8 VA: 0x19DECD8
	|-Array.EmptyInternalEnumerator<RaycastResult>.MoveNext
	|
	|-RVA: 0x19DEEC0 Offset: 0x19DEEC0 VA: 0x19DEEC0
	|-Array.EmptyInternalEnumerator<LightDataGI>.MoveNext
	|
	|-RVA: 0x19DF0A8 Offset: 0x19DF0A8 VA: 0x19DF0A8
	|-Array.EmptyInternalEnumerator<RenderGraphMutableResource>.MoveNext
	|
	|-RVA: 0x19DF284 Offset: 0x19DF284 VA: 0x19DF284
	|-Array.EmptyInternalEnumerator<RenderGraphResource>.MoveNext
	|
	|-RVA: 0x19DF454 Offset: 0x19DF454 VA: 0x19DF454
	|-Array.EmptyInternalEnumerator<RenderGraphResourceRegistry.RendererListResource>.MoveNext
	|
	|-RVA: 0x19DF63C Offset: 0x19DF63C VA: 0x19DF63C
	|-Array.EmptyInternalEnumerator<RenderGraphResourceRegistry.TextureResource>.MoveNext
	|
	|-RVA: 0x19DF824 Offset: 0x19DF824 VA: 0x19DF824
	|-Array.EmptyInternalEnumerator<ContourVertex>.MoveNext
	|
	|-RVA: 0x19DFA0C Offset: 0x19DFA0C VA: 0x19DFA0C
	|-Array.EmptyInternalEnumerator<Light2DBlendStyle>.MoveNext
	|
	|-RVA: 0x19DFBF8 Offset: 0x19DFBF8 VA: 0x19DFBF8
	|-Array.EmptyInternalEnumerator<ShadowUtility.Edge>.MoveNext
	|
	|-RVA: 0x19DFDE0 Offset: 0x19DFDE0 VA: 0x19DFDE0
	|-Array.EmptyInternalEnumerator<TerrainUtility.TerrainMap.TileCoord>.MoveNext
	|
	|-RVA: 0x19DFFB0 Offset: 0x19DFFB0 VA: 0x19DFFB0
	|-Array.EmptyInternalEnumerator<GradientAlphaKey>.MoveNext
	|
	|-RVA: 0x19E0180 Offset: 0x19E0180 VA: 0x19E0180
	|-Array.EmptyInternalEnumerator<GradientColorKey>.MoveNext
	|
	|-RVA: 0x19E0368 Offset: 0x19E0368 VA: 0x19E0368
	|-Array.EmptyInternalEnumerator<Keyframe>.MoveNext
	|
	|-RVA: 0x19E0550 Offset: 0x19E0550 VA: 0x19E0550
	|-Array.EmptyInternalEnumerator<LayerMask>.MoveNext
	|
	|-RVA: 0x19E0720 Offset: 0x19E0720 VA: 0x19E0720
	|-Array.EmptyInternalEnumerator<PlayerLoopSystem>.MoveNext
	|
	|-RVA: 0x19E090C Offset: 0x19E090C VA: 0x19E090C
	|-Array.EmptyInternalEnumerator<Matrix4x4>.MoveNext
	|
	|-RVA: 0x19E0AF4 Offset: 0x19E0AF4 VA: 0x19E0AF4
	|-Array.EmptyInternalEnumerator<ParticleSystem.Particle>.MoveNext
	|
	|-RVA: 0x19E0CDC Offset: 0x19E0CDC VA: 0x19E0CDC
	|-Array.EmptyInternalEnumerator<Plane>.MoveNext
	|
	|-RVA: 0x19E0EB8 Offset: 0x19E0EB8 VA: 0x19E0EB8
	|-Array.EmptyInternalEnumerator<Playable>.MoveNext
	|
	|-RVA: 0x19E1090 Offset: 0x19E1090 VA: 0x19E1090
	|-Array.EmptyInternalEnumerator<PlayableBinding>.MoveNext
	|
	|-RVA: 0x19E1270 Offset: 0x19E1270 VA: 0x19E1270
	|-Array.EmptyInternalEnumerator<Quaternion>.MoveNext
	|
	|-RVA: 0x19E144C Offset: 0x19E144C VA: 0x19E144C
	|-Array.EmptyInternalEnumerator<RaycastHit2D>.MoveNext
	|
	|-RVA: 0x19E1638 Offset: 0x19E1638 VA: 0x19E1638
	|-Array.EmptyInternalEnumerator<RaycastHit>.MoveNext
	|
	|-RVA: 0x19E1820 Offset: 0x19E1820 VA: 0x19E1820
	|-Array.EmptyInternalEnumerator<BatchVisibility>.MoveNext
	|
	|-RVA: 0x19E19FC Offset: 0x19E19FC VA: 0x19E19FC
	|-Array.EmptyInternalEnumerator<RenderTargetIdentifier>.MoveNext
	|
	|-RVA: 0x19E1BE8 Offset: 0x19E1BE8 VA: 0x19E1BE8
	|-Array.EmptyInternalEnumerator<ShaderKeyword>.MoveNext
	|
	|-RVA: 0x19E1DB8 Offset: 0x19E1DB8 VA: 0x19E1DB8
	|-Array.EmptyInternalEnumerator<ShaderTagId>.MoveNext
	|
	|-RVA: 0x19E1F88 Offset: 0x19E1F88 VA: 0x19E1F88
	|-Array.EmptyInternalEnumerator<RenderTargetHandle>.MoveNext
	|
	|-RVA: 0x19E2158 Offset: 0x19E2158 VA: 0x19E2158
	|-Array.EmptyInternalEnumerator<ShaderInput.LightData>.MoveNext
	|
	|-RVA: 0x19E2340 Offset: 0x19E2340 VA: 0x19E2340
	|-Array.EmptyInternalEnumerator<ShaderInput.ShadowData>.MoveNext
	|
	|-RVA: 0x19E2528 Offset: 0x19E2528 VA: 0x19E2528
	|-Array.EmptyInternalEnumerator<ShadowSliceData>.MoveNext
	|
	|-RVA: 0x19E2710 Offset: 0x19E2710 VA: 0x19E2710
	|-Array.EmptyInternalEnumerator<VisibleLight>.MoveNext
	|
	|-RVA: 0x19E28F8 Offset: 0x19E28F8 VA: 0x19E28F8
	|-Array.EmptyInternalEnumerator<SendMouseEvents.HitInfo>.MoveNext
	|
	|-RVA: 0x19E2AD0 Offset: 0x19E2AD0 VA: 0x19E2AD0
	|-Array.EmptyInternalEnumerator<SortingLayer>.MoveNext
	|
	|-RVA: 0x19E2CA0 Offset: 0x19E2CA0 VA: 0x19E2CA0
	|-Array.EmptyInternalEnumerator<GlyphRect>.MoveNext
	|
	|-RVA: 0x19E2E78 Offset: 0x19E2E78 VA: 0x19E2E78
	|-Array.EmptyInternalEnumerator<GlyphMarshallingStruct>.MoveNext
	|
	|-RVA: 0x19E3060 Offset: 0x19E3060 VA: 0x19E3060
	|-Array.EmptyInternalEnumerator<GlyphPairAdjustmentRecord>.MoveNext
	|
	|-RVA: 0x19E3248 Offset: 0x19E3248 VA: 0x19E3248
	|-Array.EmptyInternalEnumerator<AnimationOutputWeightProcessor.WeightInfo>.MoveNext
	|
	|-RVA: 0x19E3434 Offset: 0x19E3434 VA: 0x19E3434
	|-Array.EmptyInternalEnumerator<IntervalTreeNode>.MoveNext
	|
	|-RVA: 0x19E361C Offset: 0x19E361C VA: 0x19E361C
	|-Array.EmptyInternalEnumerator<IntervalTree.Entry<object>>.MoveNext
	|
	|-RVA: 0x19E3804 Offset: 0x19E3804 VA: 0x19E3804
	|-Array.EmptyInternalEnumerator<TimeNotificationBehaviour.NotificationEntry>.MoveNext
	|
	|-RVA: 0x19E39EC Offset: 0x19E39EC VA: 0x19E39EC
	|-Array.EmptyInternalEnumerator<Touch>.MoveNext
	|
	|-RVA: 0x19E3BD4 Offset: 0x19E3BD4 VA: 0x19E3BD4
	|-Array.EmptyInternalEnumerator<ColorBlock>.MoveNext
	|
	|-RVA: 0x19E3DBC Offset: 0x19E3DBC VA: 0x19E3DBC
	|-Array.EmptyInternalEnumerator<Navigation>.MoveNext
	|
	|-RVA: 0x19E3FA8 Offset: 0x19E3FA8 VA: 0x19E3FA8
	|-Array.EmptyInternalEnumerator<SpriteState>.MoveNext
	|
	|-RVA: 0x19E4188 Offset: 0x19E4188 VA: 0x19E4188
	|-Array.EmptyInternalEnumerator<UICharInfo>.MoveNext
	|
	|-RVA: 0x19E4364 Offset: 0x19E4364 VA: 0x19E4364
	|-Array.EmptyInternalEnumerator<UILineInfo>.MoveNext
	|
	|-RVA: 0x19E453C Offset: 0x19E453C VA: 0x19E453C
	|-Array.EmptyInternalEnumerator<UIVertex>.MoveNext
	|
	|-RVA: 0x19E4724 Offset: 0x19E4724 VA: 0x19E4724
	|-Array.EmptyInternalEnumerator<UnitySynchronizationContext.WorkRequest>.MoveNext
	|
	|-RVA: 0x19E490C Offset: 0x19E490C VA: 0x19E490C
	|-Array.EmptyInternalEnumerator<Vector2>.MoveNext
	|
	|-RVA: 0x19E4ADC Offset: 0x19E4ADC VA: 0x19E4ADC
	|-Array.EmptyInternalEnumerator<Vector2Int>.MoveNext
	|
	|-RVA: 0x19E4CAC Offset: 0x19E4CAC VA: 0x19E4CAC
	|-Array.EmptyInternalEnumerator<Vector3>.MoveNext
	|
	|-RVA: 0x19E4E88 Offset: 0x19E4E88 VA: 0x19E4E88
	|-Array.EmptyInternalEnumerator<Vector3Int>.MoveNext
	|
	|-RVA: 0x19E5064 Offset: 0x19E5064 VA: 0x19E5064
	|-Array.EmptyInternalEnumerator<Vector4>.MoveNext
	|
	|-RVA: 0x19E5240 Offset: 0x19E5240 VA: 0x19E5240
	|-Array.EmptyInternalEnumerator<jvalue>.MoveNext
	|
	|-RVA: 0x19E5410 Offset: 0x19E5410 VA: 0x19E5410
	|-Array.EmptyInternalEnumerator<paragraph>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public T get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23FA944 Offset: 0x23FA944 VA: 0x23FA944
	|-Array.EmptyInternalEnumerator<BidStackData>.get_Current
	|
	|-RVA: 0x23FAB2C Offset: 0x23FAB2C VA: 0x23FAB2C
	|-Array.EmptyInternalEnumerator<ButtonInfo>.get_Current
	|
	|-RVA: 0x23FAD04 Offset: 0x23FAD04 VA: 0x23FAD04
	|-Array.EmptyInternalEnumerator<CandleChartData.CandleValue>.get_Current
	|
	|-RVA: 0x23FAEEC Offset: 0x23FAEEC VA: 0x23FAEEC
	|-Array.EmptyInternalEnumerator<ChartSparseDataSource.KeyElement>.get_Current
	|
	|-RVA: 0x23FB0C4 Offset: 0x23FB0C4 VA: 0x23FB0C4
	|-Array.EmptyInternalEnumerator<ChartItemIndex>.get_Current
	|
	|-RVA: 0x23FB294 Offset: 0x23FB294 VA: 0x23FB294
	|-Array.EmptyInternalEnumerator<DoubleVector2>.get_Current
	|
	|-RVA: 0x23FB46C Offset: 0x23FB46C VA: 0x23FB46C
	|-Array.EmptyInternalEnumerator<DoubleVector3>.get_Current
	|
	|-RVA: 0x23FB648 Offset: 0x23FB648 VA: 0x23FB648
	|-Array.EmptyInternalEnumerator<MixedSeriesGenericValue>.get_Current
	|
	|-RVA: 0x23FB830 Offset: 0x23FB830 VA: 0x23FB830
	|-Array.EmptyInternalEnumerator<ChosenLeague.ClubValue>.get_Current
	|
	|-RVA: 0x23FBA00 Offset: 0x23FBA00 VA: 0x23FBA00
	|-Array.EmptyInternalEnumerator<CameraState.CustomBlendable>.get_Current
	|
	|-RVA: 0x23FBBD8 Offset: 0x23FBBD8 VA: 0x23FBBD8
	|-Array.EmptyInternalEnumerator<CinemachineBlendListCamera.Instruction>.get_Current
	|
	|-RVA: 0x23FBDB8 Offset: 0x23FBDB8 VA: 0x23FBDB8
	|-Array.EmptyInternalEnumerator<CinemachineBlenderSettings.CustomBlend>.get_Current
	|
	|-RVA: 0x23FBF98 Offset: 0x23FBF98 VA: 0x23FBF98
	|-Array.EmptyInternalEnumerator<CinemachineClearShot.Pair>.get_Current
	|
	|-RVA: 0x23FC168 Offset: 0x23FC168 VA: 0x23FC168
	|-Array.EmptyInternalEnumerator<CinemachineFreeLook.Orbit>.get_Current
	|
	|-RVA: 0x23FC338 Offset: 0x23FC338 VA: 0x23FC338
	|-Array.EmptyInternalEnumerator<CinemachinePath.Waypoint>.get_Current
	|
	|-RVA: 0x23FC520 Offset: 0x23FC520 VA: 0x23FC520
	|-Array.EmptyInternalEnumerator<CinemachineSmoothPath.Waypoint>.get_Current
	|
	|-RVA: 0x23FC6FC Offset: 0x23FC6FC VA: 0x23FC6FC
	|-Array.EmptyInternalEnumerator<CinemachineStateDrivenCamera.HashPair>.get_Current
	|
	|-RVA: 0x23FC8CC Offset: 0x23FC8CC VA: 0x23FC8CC
	|-Array.EmptyInternalEnumerator<CinemachineStateDrivenCamera.Instruction>.get_Current
	|
	|-RVA: 0x23FCAB4 Offset: 0x23FCAB4 VA: 0x23FCAB4
	|-Array.EmptyInternalEnumerator<CinemachineStateDrivenCamera.ParentHash>.get_Current
	|
	|-RVA: 0x23FCC84 Offset: 0x23FCC84 VA: 0x23FCC84
	|-Array.EmptyInternalEnumerator<CinemachineTargetGroup.Target>.get_Current
	|
	|-RVA: 0x23FCE5C Offset: 0x23FCE5C VA: 0x23FCE5C
	|-Array.EmptyInternalEnumerator<NoiseSettings.TransformNoiseParams>.get_Current
	|
	|-RVA: 0x23FD048 Offset: 0x23FD048 VA: 0x23FD048
	|-Array.EmptyInternalEnumerator<HeadingTracker.Item>.get_Current
	|
	|-RVA: 0x23FD230 Offset: 0x23FD230 VA: 0x23FD230
	|-Array.EmptyInternalEnumerator<CompStatsInfo>.get_Current
	|
	|-RVA: 0x23FD400 Offset: 0x23FD400 VA: 0x23FD400
	|-Array.EmptyInternalEnumerator<CupTeamsInfo>.get_Current
	|
	|-RVA: 0x23FD5D8 Offset: 0x23FD5D8 VA: 0x23FD5D8
	|-Array.EmptyInternalEnumerator<CupWeekNumInfo>.get_Current
	|
	|-RVA: 0x23FD7B0 Offset: 0x23FD7B0 VA: 0x23FD7B0
	|-Array.EmptyInternalEnumerator<ES2Header>.get_Current
	|
	|-RVA: 0x23FD998 Offset: 0x23FD998 VA: 0x23FD998
	|-Array.EmptyInternalEnumerator<ES2Tag>.get_Current
	|
	|-RVA: 0x23FDB84 Offset: 0x23FDB84 VA: 0x23FDB84
	|-Array.EmptyInternalEnumerator<FacilityBuilding.Paths>.get_Current
	|
	|-RVA: 0x23FDD6C Offset: 0x23FDD6C VA: 0x23FDD6C
	|-Array.EmptyInternalEnumerator<GifFrames.Frame>.get_Current
	|
	|-RVA: 0x23FDF54 Offset: 0x23FDF54 VA: 0x23FDF54
	|-Array.EmptyInternalEnumerator<GifFrames.TextureColors>.get_Current
	|
	|-RVA: 0x23FE12C Offset: 0x23FE12C VA: 0x23FE12C
	|-Array.EmptyInternalEnumerator<GifImageDesc>.get_Current
	|
	|-RVA: 0x23FE314 Offset: 0x23FE314 VA: 0x23FE314
	|-Array.EmptyInternalEnumerator<GraphPreset.BarChartColour>.get_Current
	|
	|-RVA: 0x23FE4F0 Offset: 0x23FE4F0 VA: 0x23FE4F0
	|-Array.EmptyInternalEnumerator<GraphPreset.LineGraphColour>.get_Current
	|
	|-RVA: 0x23FE6CC Offset: 0x23FE6CC VA: 0x23FE6CC
	|-Array.EmptyInternalEnumerator<GraphPreset.PieChartColour>.get_Current
	|
	|-RVA: 0x23FE8A8 Offset: 0x23FE8A8 VA: 0x23FE8A8
	|-Array.EmptyInternalEnumerator<GraphPreset.RadarChartColour>.get_Current
	|
	|-RVA: 0x23FEA84 Offset: 0x23FEA84 VA: 0x23FEA84
	|-Array.EmptyInternalEnumerator<GraphVisualData.LineGraphData>.get_Current
	|
	|-RVA: 0x23FEC6C Offset: 0x23FEC6C VA: 0x23FEC6C
	|-Array.EmptyInternalEnumerator<LeagueWeekNumInfo>.get_Current
	|
	|-RVA: 0x23FEE3C Offset: 0x23FEE3C VA: 0x23FEE3C
	|-Array.EmptyInternalEnumerator<XPathNode>.get_Current
	|
	|-RVA: 0x23FF01C Offset: 0x23FF01C VA: 0x23FF01C
	|-Array.EmptyInternalEnumerator<XPathNodeRef>.get_Current
	|
	|-RVA: 0x23FF1F4 Offset: 0x23FF1F4 VA: 0x23FF1F4
	|-Array.EmptyInternalEnumerator<ArgumentObject>.get_Current
	|
	|-RVA: 0x23FF3DC Offset: 0x23FF3DC VA: 0x23FF3DC
	|-Array.EmptyInternalEnumerator<BSYMMGR.TypeArrayKey>.get_Current
	|
	|-RVA: 0x23FF5B4 Offset: 0x23FF5B4 VA: 0x23FF5B4
	|-Array.EmptyInternalEnumerator<ConstVal>.get_Current
	|
	|-RVA: 0x23FF784 Offset: 0x23FF784 VA: 0x23FF784
	|-Array.EmptyInternalEnumerator<KeyPair<object, object>>.get_Current
	|
	|-RVA: 0x23FF95C Offset: 0x23FF95C VA: 0x23FF95C
	|-Array.EmptyInternalEnumerator<CodePointIndexer.TableRange>.get_Current
	|
	|-RVA: 0x23FFB44 Offset: 0x23FFB44 VA: 0x23FFB44
	|-Array.EmptyInternalEnumerator<JsonPosition>.get_Current
	|
	|-RVA: 0x23FFD2C Offset: 0x23FFD2C VA: 0x23FFD2C
	|-Array.EmptyInternalEnumerator<StructMultiKey<object, object>>.get_Current
	|
	|-RVA: 0x23FFF04 Offset: 0x23FFF04 VA: 0x23FFF04
	|-Array.EmptyInternalEnumerator<Aabb>.get_Current
	|
	|-RVA: 0x24000E4 Offset: 0x24000E4 VA: 0x24000E4
	|-Array.EmptyInternalEnumerator<AffineTransform>.get_Current
	|
	|-RVA: 0x24002CC Offset: 0x24002CC VA: 0x24002CC
	|-Array.EmptyInternalEnumerator<BIHNode>.get_Current
	|
	|-RVA: 0x24004B4 Offset: 0x24004B4 VA: 0x24004B4
	|-Array.EmptyInternalEnumerator<CellSpan>.get_Current
	|
	|-RVA: 0x2400694 Offset: 0x2400694 VA: 0x2400694
	|-Array.EmptyInternalEnumerator<ColliderRigidbody>.get_Current
	|
	|-RVA: 0x240087C Offset: 0x240087C VA: 0x240087C
	|-Array.EmptyInternalEnumerator<ColliderShape>.get_Current
	|
	|-RVA: 0x2400A64 Offset: 0x2400A64 VA: 0x2400A64
	|-Array.EmptyInternalEnumerator<CollisionMaterial>.get_Current
	|
	|-RVA: 0x2400C44 Offset: 0x2400C44 VA: 0x2400C44
	|-Array.EmptyInternalEnumerator<DFNode>.get_Current
	|
	|-RVA: 0x2400E2C Offset: 0x2400E2C VA: 0x2400E2C
	|-Array.EmptyInternalEnumerator<DistanceFieldHeader>.get_Current
	|
	|-RVA: 0x2400FFC Offset: 0x2400FFC VA: 0x2400FFC
	|-Array.EmptyInternalEnumerator<Edge>.get_Current
	|
	|-RVA: 0x24011E8 Offset: 0x24011E8 VA: 0x24011E8
	|-Array.EmptyInternalEnumerator<EdgeMeshHeader>.get_Current
	|
	|-RVA: 0x24013D0 Offset: 0x24013D0 VA: 0x24013D0
	|-Array.EmptyInternalEnumerator<HalfEdgeMesh.Face>.get_Current
	|
	|-RVA: 0x24015A0 Offset: 0x24015A0 VA: 0x24015A0
	|-Array.EmptyInternalEnumerator<HalfEdgeMesh.HalfEdge>.get_Current
	|
	|-RVA: 0x2401788 Offset: 0x2401788 VA: 0x2401788
	|-Array.EmptyInternalEnumerator<HalfEdgeMesh.Vertex>.get_Current
	|
	|-RVA: 0x2401970 Offset: 0x2401970 VA: 0x2401970
	|-Array.EmptyInternalEnumerator<HeightFieldHeader>.get_Current
	|
	|-RVA: 0x2401B40 Offset: 0x2401B40 VA: 0x2401B40
	|-Array.EmptyInternalEnumerator<StructuralConstraint>.get_Current
	|
	|-RVA: 0x2401D18 Offset: 0x2401D18 VA: 0x2401D18
	|-Array.EmptyInternalEnumerator<Triangle>.get_Current
	|
	|-RVA: 0x2401F00 Offset: 0x2401F00 VA: 0x2401F00
	|-Array.EmptyInternalEnumerator<TriangleMeshHeader>.get_Current
	|
	|-RVA: 0x24020E8 Offset: 0x24020E8 VA: 0x24020E8
	|-Array.EmptyInternalEnumerator<VInt4>.get_Current
	|
	|-RVA: 0x24022C0 Offset: 0x24022C0 VA: 0x24022C0
	|-Array.EmptyInternalEnumerator<Oni.Contact>.get_Current
	|
	|-RVA: 0x24024A8 Offset: 0x24024A8 VA: 0x24024A8
	|-Array.EmptyInternalEnumerator<Oni.ProfileInfo>.get_Current
	|
	|-RVA: 0x2402688 Offset: 0x2402688 VA: 0x2402688
	|-Array.EmptyInternalEnumerator<PlayerConcernDebug.ClubConcernCount>.get_Current
	|
	|-RVA: 0x2402868 Offset: 0x2402868 VA: 0x2402868
	|-Array.EmptyInternalEnumerator<AnimationWarping.Warp>.get_Current
	|
	|-RVA: 0x2402A50 Offset: 0x2402A50 VA: 0x2402A50
	|-Array.EmptyInternalEnumerator<GrounderQuadruped.Foot>.get_Current
	|
	|-RVA: 0x2402C3C Offset: 0x2402C3C VA: 0x2402C3C
	|-Array.EmptyInternalEnumerator<IKSolverLimb.AxisDirection>.get_Current
	|
	|-RVA: 0x2402E24 Offset: 0x2402E24 VA: 0x2402E24
	|-Array.EmptyInternalEnumerator<RuntimeErrorHandler.Log>.get_Current
	|
	|-RVA: 0x2402FFC Offset: 0x2402FFC VA: 0x2402FFC
	|-Array.EmptyInternalEnumerator<SQLiteConnection.IndexInfo>.get_Current
	|
	|-RVA: 0x24031DC Offset: 0x24031DC VA: 0x24031DC
	|-Array.EmptyInternalEnumerator<SQLiteConnection.IndexedColumn>.get_Current
	|
	|-RVA: 0x24033B4 Offset: 0x24033B4 VA: 0x24033B4
	|-Array.EmptyInternalEnumerator<ArraySegment<byte>>.get_Current
	|
	|-RVA: 0x240358C Offset: 0x240358C VA: 0x240358C
	|-Array.EmptyInternalEnumerator<bool>.get_Current
	|
	|-RVA: 0x2403760 Offset: 0x2403760 VA: 0x2403760
	|-Array.EmptyInternalEnumerator<byte>.get_Current
	|
	|-RVA: 0x2403930 Offset: 0x2403930 VA: 0x2403930
	|-Array.EmptyInternalEnumerator<ByteEnum>.get_Current
	|
	|-RVA: 0x2403B00 Offset: 0x2403B00 VA: 0x2403B00
	|-Array.EmptyInternalEnumerator<char>.get_Current
	|
	|-RVA: 0x2403CD0 Offset: 0x2403CD0 VA: 0x2403CD0
	|-Array.EmptyInternalEnumerator<DictionaryEntry>.get_Current
	|
	|-RVA: 0x2403EA8 Offset: 0x2403EA8 VA: 0x2403EA8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<ChartSparseDataSource.KeyElement, double>>.get_Current
	|
	|-RVA: 0x2404088 Offset: 0x2404088 VA: 0x2404088
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<ChartItemIndex, object>>.get_Current
	|
	|-RVA: 0x2404270 Offset: 0x2404270 VA: 0x2404270
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<DoubleVector3, KeyValuePair<object, object>>>.get_Current
	|
	|-RVA: 0x2404458 Offset: 0x2404458 VA: 0x2404458
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<CompStatsInfo, object>>.get_Current
	|
	|-RVA: 0x2404640 Offset: 0x2404640 VA: 0x2404640
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<XPathNodeRef, XPathNodeRef>>.get_Current
	|
	|-RVA: 0x240482C Offset: 0x240482C VA: 0x240482C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<BSYMMGR.TypeArrayKey, object>>.get_Current
	|
	|-RVA: 0x2404A0C Offset: 0x2404A0C VA: 0x2404A0C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<KeyPair<object, object>, object>>.get_Current
	|
	|-RVA: 0x2404BEC Offset: 0x2404BEC VA: 0x2404BEC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, CupWeekNumInfo>>.get_Current
	|
	|-RVA: 0x2404DCC Offset: 0x2404DCC VA: 0x2404DCC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, bool>>.get_Current
	|
	|-RVA: 0x2404FA8 Offset: 0x2404FA8 VA: 0x2404FA8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, byte>>.get_Current
	|
	|-RVA: 0x2405184 Offset: 0x2405184 VA: 0x2405184
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, int>>.get_Current
	|
	|-RVA: 0x240535C Offset: 0x240535C VA: 0x240535C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, object>>.get_Current
	|
	|-RVA: 0x2405544 Offset: 0x2405544 VA: 0x2405544
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, float>>.get_Current
	|
	|-RVA: 0x240571C Offset: 0x240571C VA: 0x240571C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<KeyValuePair<object, object>, object>>.get_Current
	|
	|-RVA: 0x24058FC Offset: 0x24058FC VA: 0x24058FC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<DateTime, int>>.get_Current
	|
	|-RVA: 0x2405AE4 Offset: 0x2405AE4 VA: 0x2405AE4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<double, object>>.get_Current
	|
	|-RVA: 0x2405CCC Offset: 0x2405CCC VA: 0x2405CCC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Guid, object>>.get_Current
	|
	|-RVA: 0x2405EAC Offset: 0x2405EAC VA: 0x2405EAC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, byte>>.get_Current
	|
	|-RVA: 0x2406088 Offset: 0x2406088 VA: 0x2406088
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, DateTime>>.get_Current
	|
	|-RVA: 0x2406270 Offset: 0x2406270 VA: 0x2406270
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, double>>.get_Current
	|
	|-RVA: 0x2406458 Offset: 0x2406458 VA: 0x2406458
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, short>>.get_Current
	|
	|-RVA: 0x2406634 Offset: 0x2406634 VA: 0x2406634
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, object>>.get_Current
	|
	|-RVA: 0x240681C Offset: 0x240681C VA: 0x240681C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, float>>.get_Current
	|
	|-RVA: 0x24069F4 Offset: 0x24069F4 VA: 0x24069F4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, bool>>.get_Current
	|
	|-RVA: 0x2406BCC Offset: 0x2406BCC VA: 0x2406BCC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, byte>>.get_Current
	|
	|-RVA: 0x2406DA4 Offset: 0x2406DA4 VA: 0x2406DA4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, char>>.get_Current
	|
	|-RVA: 0x2406F7C Offset: 0x2406F7C VA: 0x2406F7C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, KeyValuePair<object, float>>>.get_Current
	|
	|-RVA: 0x240715C Offset: 0x240715C VA: 0x240715C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, DateTime>>.get_Current
	|
	|-RVA: 0x2407344 Offset: 0x2407344 VA: 0x2407344
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, double>>.get_Current
	|
	|-RVA: 0x240752C Offset: 0x240752C VA: 0x240752C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, short>>.get_Current
	|
	|-RVA: 0x2407704 Offset: 0x2407704 VA: 0x2407704
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, int>>.get_Current
	|
	|-RVA: 0x24078DC Offset: 0x24078DC VA: 0x24078DC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, Int32Enum>>.get_Current
	|
	|-RVA: 0x2407AB4 Offset: 0x2407AB4 VA: 0x2407AB4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, long>>.get_Current
	|
	|-RVA: 0x2407C9C Offset: 0x2407C9C VA: 0x2407C9C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, IntPtr>>.get_Current
	|
	|-RVA: 0x2407E84 Offset: 0x2407E84 VA: 0x2407E84
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, object>>.get_Current
	|
	|-RVA: 0x240806C Offset: 0x240806C VA: 0x240806C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, float>>.get_Current
	|
	|-RVA: 0x2408244 Offset: 0x2408244 VA: 0x2408244
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, Vector3>>.get_Current
	|
	|-RVA: 0x240842C Offset: 0x240842C VA: 0x240842C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, bool>>.get_Current
	|
	|-RVA: 0x2408604 Offset: 0x2408604 VA: 0x2408604
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, double>>.get_Current
	|
	|-RVA: 0x24087EC Offset: 0x24087EC VA: 0x24087EC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, int>>.get_Current
	|
	|-RVA: 0x24089C4 Offset: 0x24089C4 VA: 0x24089C4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, Int32Enum>>.get_Current
	|
	|-RVA: 0x2408B9C Offset: 0x2408B9C VA: 0x2408B9C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, object>>.get_Current
	|
	|-RVA: 0x2408D84 Offset: 0x2408D84 VA: 0x2408D84
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, float>>.get_Current
	|
	|-RVA: 0x2408F5C Offset: 0x2408F5C VA: 0x2408F5C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<long, object>>.get_Current
	|
	|-RVA: 0x2189164 Offset: 0x2189164 VA: 0x2189164
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<IntPtr, object>>.get_Current
	|
	|-RVA: 0x218934C Offset: 0x218934C VA: 0x218934C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, ES2Header>>.get_Current
	|
	|-RVA: 0x2189538 Offset: 0x2189538 VA: 0x2189538
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, ES2Tag>>.get_Current
	|
	|-RVA: 0x218972C Offset: 0x218972C VA: 0x218972C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, XPathNodeRef>>.get_Current
	|
	|-RVA: 0x218990C Offset: 0x218990C VA: 0x218990C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, SQLiteConnection.IndexInfo>>.get_Current
	|
	|-RVA: 0x2189AF4 Offset: 0x2189AF4 VA: 0x2189AF4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, bool>>.get_Current
	|
	|-RVA: 0x2189CDC Offset: 0x2189CDC VA: 0x2189CDC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, byte>>.get_Current
	|
	|-RVA: 0x2189EC4 Offset: 0x2189EC4 VA: 0x2189EC4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, Decimal>>.get_Current
	|
	|-RVA: 0x218A0A4 Offset: 0x218A0A4 VA: 0x218A0A4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, double>>.get_Current
	|
	|-RVA: 0x218A28C Offset: 0x218A28C VA: 0x218A28C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, short>>.get_Current
	|
	|-RVA: 0x218A474 Offset: 0x218A474 VA: 0x218A474
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, int>>.get_Current
	|
	|-RVA: 0x218A65C Offset: 0x218A65C VA: 0x218A65C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, Int32Enum>>.get_Current
	|
	|-RVA: 0x218A844 Offset: 0x218A844 VA: 0x218A844
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, object>>.get_Current
	|
	|-RVA: 0x218AA2C Offset: 0x218AA2C VA: 0x218AA2C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, ResourceLocator>>.get_Current
	|
	|-RVA: 0x218AC0C Offset: 0x218AC0C VA: 0x218AC0C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, float>>.get_Current
	|
	|-RVA: 0x218ADF4 Offset: 0x218ADF4 VA: 0x218ADF4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, uint>>.get_Current
	|
	|-RVA: 0x218AFDC Offset: 0x218AFDC VA: 0x218AFDC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, UInt32Enum>>.get_Current
	|
	|-RVA: 0x218B1C4 Offset: 0x218B1C4 VA: 0x218B1C4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, Playable>>.get_Current
	|
	|-RVA: 0x218B3A4 Offset: 0x218B3A4 VA: 0x218B3A4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<HandleRef, object>>.get_Current
	|
	|-RVA: 0x218B584 Offset: 0x218B584 VA: 0x218B584
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<float, int>>.get_Current
	|
	|-RVA: 0x218B75C Offset: 0x218B75C VA: 0x218B75C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<uint, int>>.get_Current
	|
	|-RVA: 0x218B934 Offset: 0x218B934 VA: 0x218B934
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<uint, object>>.get_Current
	|
	|-RVA: 0x218BB1C Offset: 0x218BB1C VA: 0x218BB1C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<ValueTuple<object, int>, object>>.get_Current
	|
	|-RVA: 0x218BCFC Offset: 0x218BCFC VA: 0x218BCFC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<TerrainUtility.TerrainMap.TileCoord, object>>.get_Current
	|
	|-RVA: 0x218BEE4 Offset: 0x218BEE4 VA: 0x218BEE4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Vector2Int, HalfEdgeMesh.HalfEdge>>.get_Current
	|
	|-RVA: 0x218C0D0 Offset: 0x218C0D0 VA: 0x218C0D0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Vector3, HalfEdgeMesh.Vertex>>.get_Current
	|
	|-RVA: 0x218C2BC Offset: 0x218C2BC VA: 0x218C2BC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Vector3, Vector3>>.get_Current
	|
	|-RVA: 0x218C49C Offset: 0x218C49C VA: 0x218C49C
	|-Array.EmptyInternalEnumerator<HashSet.Slot<int>>.get_Current
	|
	|-RVA: 0x218C678 Offset: 0x218C678 VA: 0x218C678
	|-Array.EmptyInternalEnumerator<HashSet.Slot<Int32Enum>>.get_Current
	|
	|-RVA: 0x218C854 Offset: 0x218C854 VA: 0x218C854
	|-Array.EmptyInternalEnumerator<HashSet.Slot<object>>.get_Current
	|
	|-RVA: 0x218CA2C Offset: 0x218CA2C VA: 0x218CA2C
	|-Array.EmptyInternalEnumerator<KeyValuePair<ChartSparseDataSource.KeyElement, double>>.get_Current
	|
	|-RVA: 0x218CC14 Offset: 0x218CC14 VA: 0x218CC14
	|-Array.EmptyInternalEnumerator<KeyValuePair<ChartItemIndex, object>>.get_Current
	|
	|-RVA: 0x218CDEC Offset: 0x218CDEC VA: 0x218CDEC
	|-Array.EmptyInternalEnumerator<KeyValuePair<DoubleVector3, KeyValuePair<object, object>>>.get_Current
	|
	|-RVA: 0x218CFD8 Offset: 0x218CFD8 VA: 0x218CFD8
	|-Array.EmptyInternalEnumerator<KeyValuePair<CompStatsInfo, object>>.get_Current
	|
	|-RVA: 0x218D1B0 Offset: 0x218D1B0 VA: 0x218D1B0
	|-Array.EmptyInternalEnumerator<KeyValuePair<XPathNodeRef, XPathNodeRef>>.get_Current
	|
	|-RVA: 0x218D390 Offset: 0x218D390 VA: 0x218D390
	|-Array.EmptyInternalEnumerator<KeyValuePair<BSYMMGR.TypeArrayKey, object>>.get_Current
	|
	|-RVA: 0x218D578 Offset: 0x218D578 VA: 0x218D578
	|-Array.EmptyInternalEnumerator<KeyValuePair<KeyPair<object, object>, object>>.get_Current
	|
	|-RVA: 0x218D760 Offset: 0x218D760 VA: 0x218D760
	|-Array.EmptyInternalEnumerator<KeyValuePair<StructMultiKey<object, object>, object>>.get_Current
	|
	|-RVA: 0x218D948 Offset: 0x218D948 VA: 0x218D948
	|-Array.EmptyInternalEnumerator<KeyValuePair<bool, object>>.get_Current
	|
	|-RVA: 0x218DB20 Offset: 0x218DB20 VA: 0x218DB20
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, CupWeekNumInfo>>.get_Current
	|
	|-RVA: 0x218DD08 Offset: 0x218DD08 VA: 0x218DD08
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, bool>>.get_Current
	|
	|-RVA: 0x218DED8 Offset: 0x218DED8 VA: 0x218DED8
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, byte>>.get_Current
	|
	|-RVA: 0x218E0A8 Offset: 0x218E0A8 VA: 0x218E0A8
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, int>>.get_Current
	|
	|-RVA: 0x218E278 Offset: 0x218E278 VA: 0x218E278
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, object>>.get_Current
	|
	|-RVA: 0x218E450 Offset: 0x218E450 VA: 0x218E450
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, float>>.get_Current
	|
	|-RVA: 0x218E620 Offset: 0x218E620 VA: 0x218E620
	|-Array.EmptyInternalEnumerator<KeyValuePair<KeyValuePair<object, object>, object>>.get_Current
	|
	|-RVA: 0x218E808 Offset: 0x218E808 VA: 0x218E808
	|-Array.EmptyInternalEnumerator<KeyValuePair<DateTime, int>>.get_Current
	|
	|-RVA: 0x218E9E0 Offset: 0x218E9E0 VA: 0x218E9E0
	|-Array.EmptyInternalEnumerator<KeyValuePair<DateTime, object>>.get_Current
	|
	|-RVA: 0x218EBB8 Offset: 0x218EBB8 VA: 0x218EBB8
	|-Array.EmptyInternalEnumerator<KeyValuePair<double, object>>.get_Current
	|
	|-RVA: 0x218ED90 Offset: 0x218ED90 VA: 0x218ED90
	|-Array.EmptyInternalEnumerator<KeyValuePair<Guid, object>>.get_Current
	|
	|-RVA: 0x218EF78 Offset: 0x218EF78 VA: 0x218EF78
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, byte>>.get_Current
	|
	|-RVA: 0x218F148 Offset: 0x218F148 VA: 0x218F148
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, DateTime>>.get_Current
	|
	|-RVA: 0x218F320 Offset: 0x218F320 VA: 0x218F320
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, double>>.get_Current
	|
	|-RVA: 0x218F4F8 Offset: 0x218F4F8 VA: 0x218F4F8
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, short>>.get_Current
	|
	|-RVA: 0x218F6C8 Offset: 0x218F6C8 VA: 0x218F6C8
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, object>>.get_Current
	|
	|-RVA: 0x218F8A0 Offset: 0x218F8A0 VA: 0x218F8A0
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, float>>.get_Current
	|
	|-RVA: 0x218FA70 Offset: 0x218FA70 VA: 0x218FA70
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, bool>>.get_Current
	|
	|-RVA: 0x218FC40 Offset: 0x218FC40 VA: 0x218FC40
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, byte>>.get_Current
	|
	|-RVA: 0x218FE10 Offset: 0x218FE10 VA: 0x218FE10
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, char>>.get_Current
	|
	|-RVA: 0x218FFE0 Offset: 0x218FFE0 VA: 0x218FFE0
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, KeyValuePair<object, float>>>.get_Current
	|
	|-RVA: 0x21901C8 Offset: 0x21901C8 VA: 0x21901C8
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, DateTime>>.get_Current
	|
	|-RVA: 0x21903A0 Offset: 0x21903A0 VA: 0x21903A0
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, double>>.get_Current
	|
	|-RVA: 0x2190578 Offset: 0x2190578 VA: 0x2190578
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, short>>.get_Current
	|
	|-RVA: 0x2190748 Offset: 0x2190748 VA: 0x2190748
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, int>>.get_Current
	|
	|-RVA: 0x2190918 Offset: 0x2190918 VA: 0x2190918
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, Int32Enum>>.get_Current
	|
	|-RVA: 0x2190AE8 Offset: 0x2190AE8 VA: 0x2190AE8
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, long>>.get_Current
	|
	|-RVA: 0x2190CC0 Offset: 0x2190CC0 VA: 0x2190CC0
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, IntPtr>>.get_Current
	|
	|-RVA: 0x2190E98 Offset: 0x2190E98 VA: 0x2190E98
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, object>>.get_Current
	|
	|-RVA: 0x2191070 Offset: 0x2191070 VA: 0x2191070
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, float>>.get_Current
	|
	|-RVA: 0x2191240 Offset: 0x2191240 VA: 0x2191240
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, Vector3>>.get_Current
	|
	|-RVA: 0x2191418 Offset: 0x2191418 VA: 0x2191418
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, bool>>.get_Current
	|
	|-RVA: 0x21915E8 Offset: 0x21915E8 VA: 0x21915E8
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, double>>.get_Current
	|
	|-RVA: 0x21917C0 Offset: 0x21917C0 VA: 0x21917C0
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, int>>.get_Current
	|
	|-RVA: 0x2191990 Offset: 0x2191990 VA: 0x2191990
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, Int32Enum>>.get_Current
	|
	|-RVA: 0x2191B60 Offset: 0x2191B60 VA: 0x2191B60
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, object>>.get_Current
	|
	|-RVA: 0x2191D38 Offset: 0x2191D38 VA: 0x2191D38
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, float>>.get_Current
	|
	|-RVA: 0x2191F08 Offset: 0x2191F08 VA: 0x2191F08
	|-Array.EmptyInternalEnumerator<KeyValuePair<long, object>>.get_Current
	|
	|-RVA: 0x21920E0 Offset: 0x21920E0 VA: 0x21920E0
	|-Array.EmptyInternalEnumerator<KeyValuePair<IntPtr, object>>.get_Current
	|
	|-RVA: 0x21922B8 Offset: 0x21922B8 VA: 0x21922B8
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, ES2Header>>.get_Current
	|
	|-RVA: 0x2192498 Offset: 0x2192498 VA: 0x2192498
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, ES2Tag>>.get_Current
	|
	|-RVA: 0x2192680 Offset: 0x2192680 VA: 0x2192680
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, XPathNodeRef>>.get_Current
	|
	|-RVA: 0x2192868 Offset: 0x2192868 VA: 0x2192868
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, SQLiteConnection.IndexInfo>>.get_Current
	|
	|-RVA: 0x2192A54 Offset: 0x2192A54 VA: 0x2192A54
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, bool>>.get_Current
	|
	|-RVA: 0x2192C2C Offset: 0x2192C2C VA: 0x2192C2C
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, byte>>.get_Current
	|
	|-RVA: 0x2192E04 Offset: 0x2192E04 VA: 0x2192E04
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, Decimal>>.get_Current
	|
	|-RVA: 0x2192FEC Offset: 0x2192FEC VA: 0x2192FEC
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, double>>.get_Current
	|
	|-RVA: 0x21931C4 Offset: 0x21931C4 VA: 0x21931C4
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, short>>.get_Current
	|
	|-RVA: 0x219339C Offset: 0x219339C VA: 0x219339C
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, int>>.get_Current
	|
	|-RVA: 0x2193574 Offset: 0x2193574 VA: 0x2193574
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, Int32Enum>>.get_Current
	|
	|-RVA: 0x219374C Offset: 0x219374C VA: 0x219374C
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, object>>.get_Current
	|
	|-RVA: 0x2193924 Offset: 0x2193924 VA: 0x2193924
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, ResourceLocator>>.get_Current
	|
	|-RVA: 0x2193B0C Offset: 0x2193B0C VA: 0x2193B0C
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, float>>.get_Current
	|
	|-RVA: 0x2193CE4 Offset: 0x2193CE4 VA: 0x2193CE4
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, uint>>.get_Current
	|
	|-RVA: 0x2193EBC Offset: 0x2193EBC VA: 0x2193EBC
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, UInt32Enum>>.get_Current
	|
	|-RVA: 0x2194094 Offset: 0x2194094 VA: 0x2194094
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, Playable>>.get_Current
	|
	|-RVA: 0x219427C Offset: 0x219427C VA: 0x219427C
	|-Array.EmptyInternalEnumerator<KeyValuePair<HandleRef, object>>.get_Current
	|
	|-RVA: 0x2194464 Offset: 0x2194464 VA: 0x2194464
	|-Array.EmptyInternalEnumerator<KeyValuePair<float, int>>.get_Current
	|
	|-RVA: 0x2194634 Offset: 0x2194634 VA: 0x2194634
	|-Array.EmptyInternalEnumerator<KeyValuePair<uint, int>>.get_Current
	|
	|-RVA: 0x2194804 Offset: 0x2194804 VA: 0x2194804
	|-Array.EmptyInternalEnumerator<KeyValuePair<uint, object>>.get_Current
	|
	|-RVA: 0x21949DC Offset: 0x21949DC VA: 0x21949DC
	|-Array.EmptyInternalEnumerator<KeyValuePair<ValueTuple<object, int>, object>>.get_Current
	|
	|-RVA: 0x2194BC4 Offset: 0x2194BC4 VA: 0x2194BC4
	|-Array.EmptyInternalEnumerator<KeyValuePair<TerrainUtility.TerrainMap.TileCoord, object>>.get_Current
	|
	|-RVA: 0x2194D9C Offset: 0x2194D9C VA: 0x2194D9C
	|-Array.EmptyInternalEnumerator<KeyValuePair<Vector2Int, HalfEdgeMesh.HalfEdge>>.get_Current
	|
	|-RVA: 0x2194F7C Offset: 0x2194F7C VA: 0x2194F7C
	|-Array.EmptyInternalEnumerator<KeyValuePair<Vector3, HalfEdgeMesh.Vertex>>.get_Current
	|
	|-RVA: 0x219515C Offset: 0x219515C VA: 0x219515C
	|-Array.EmptyInternalEnumerator<KeyValuePair<Vector3, Vector3>>.get_Current
	|
	|-RVA: 0x2195344 Offset: 0x2195344 VA: 0x2195344
	|-Array.EmptyInternalEnumerator<Hashtable.bucket>.get_Current
	|
	|-RVA: 0x219552C Offset: 0x219552C VA: 0x219552C
	|-Array.EmptyInternalEnumerator<AttributeCollection.AttributeEntry>.get_Current
	|
	|-RVA: 0x2195704 Offset: 0x2195704 VA: 0x2195704
	|-Array.EmptyInternalEnumerator<DataError.ColumnError>.get_Current
	|
	|-RVA: 0x21958DC Offset: 0x21958DC VA: 0x21958DC
	|-Array.EmptyInternalEnumerator<ExpressionParser.ReservedWords>.get_Current
	|
	|-RVA: 0x2195AB4 Offset: 0x2195AB4 VA: 0x2195AB4
	|-Array.EmptyInternalEnumerator<IndexField>.get_Current
	|
	|-RVA: 0x2195C8C Offset: 0x2195C8C VA: 0x2195C8C
	|-Array.EmptyInternalEnumerator<RBTree.Node<int>>.get_Current
	|
	|-RVA: 0x2195E6C Offset: 0x2195E6C VA: 0x2195E6C
	|-Array.EmptyInternalEnumerator<RBTree.Node<object>>.get_Current
	|
	|-RVA: 0x2196058 Offset: 0x2196058 VA: 0x2196058
	|-Array.EmptyInternalEnumerator<SqlBinary>.get_Current
	|
	|-RVA: 0x2196228 Offset: 0x2196228 VA: 0x2196228
	|-Array.EmptyInternalEnumerator<SqlBoolean>.get_Current
	|
	|-RVA: 0x21963F8 Offset: 0x21963F8 VA: 0x21963F8
	|-Array.EmptyInternalEnumerator<SqlByte>.get_Current
	|
	|-RVA: 0x21965C8 Offset: 0x21965C8 VA: 0x21965C8
	|-Array.EmptyInternalEnumerator<SqlDateTime>.get_Current
	|
	|-RVA: 0x21967A4 Offset: 0x21967A4 VA: 0x21967A4
	|-Array.EmptyInternalEnumerator<SqlDecimal>.get_Current
	|
	|-RVA: 0x219698C Offset: 0x219698C VA: 0x219698C
	|-Array.EmptyInternalEnumerator<SqlDouble>.get_Current
	|
	|-RVA: 0x2196B64 Offset: 0x2196B64 VA: 0x2196B64
	|-Array.EmptyInternalEnumerator<SqlGuid>.get_Current
	|
	|-RVA: 0x2196D34 Offset: 0x2196D34 VA: 0x2196D34
	|-Array.EmptyInternalEnumerator<SqlInt16>.get_Current
	|
	|-RVA: 0x2196F04 Offset: 0x2196F04 VA: 0x2196F04
	|-Array.EmptyInternalEnumerator<SqlInt32>.get_Current
	|
	|-RVA: 0x21970D4 Offset: 0x21970D4 VA: 0x21970D4
	|-Array.EmptyInternalEnumerator<SqlInt64>.get_Current
	|
	|-RVA: 0x21972AC Offset: 0x21972AC VA: 0x21972AC
	|-Array.EmptyInternalEnumerator<SqlMoney>.get_Current
	|
	|-RVA: 0x2197484 Offset: 0x2197484 VA: 0x2197484
	|-Array.EmptyInternalEnumerator<SqlSingle>.get_Current
	|
	|-RVA: 0x2197654 Offset: 0x2197654 VA: 0x2197654
	|-Array.EmptyInternalEnumerator<SqlString>.get_Current
	|
	|-RVA: 0x2197834 Offset: 0x2197834 VA: 0x2197834
	|-Array.EmptyInternalEnumerator<DateTime>.get_Current
	|
	|-RVA: 0x2197A04 Offset: 0x2197A04 VA: 0x2197A04
	|-Array.EmptyInternalEnumerator<DateTimeOffset>.get_Current
	|
	|-RVA: 0x2197BDC Offset: 0x2197BDC VA: 0x2197BDC
	|-Array.EmptyInternalEnumerator<Decimal>.get_Current
	|
	|-RVA: 0x2197DB4 Offset: 0x2197DB4 VA: 0x2197DB4
	|-Array.EmptyInternalEnumerator<double>.get_Current
	|
	|-RVA: 0x2197F84 Offset: 0x2197F84 VA: 0x2197F84
	|-Array.EmptyInternalEnumerator<BindingRestrictions.TestBuilder.AndNode>.get_Current
	|
	|-RVA: 0x219815C Offset: 0x219815C VA: 0x219815C
	|-Array.EmptyInternalEnumerator<CalendricalCalculationsHelper.EphemerisCorrectionAlgorithmMap>.get_Current
	|
	|-RVA: 0x219832C Offset: 0x219832C VA: 0x219832C
	|-Array.EmptyInternalEnumerator<InternalCodePageDataItem>.get_Current
	|
	|-RVA: 0x2198504 Offset: 0x2198504 VA: 0x2198504
	|-Array.EmptyInternalEnumerator<InternalEncodingDataItem>.get_Current
	|
	|-RVA: 0x21986DC Offset: 0x21986DC VA: 0x21986DC
	|-Array.EmptyInternalEnumerator<TimeSpanParse.TimeSpanToken>.get_Current
	|
	|-RVA: 0x21988C4 Offset: 0x21988C4 VA: 0x21988C4
	|-Array.EmptyInternalEnumerator<UmAlQuraCalendar.DateMapping>.get_Current
	|
	|-RVA: 0x2198A9C Offset: 0x2198A9C VA: 0x2198A9C
	|-Array.EmptyInternalEnumerator<Guid>.get_Current
	|
	|-RVA: 0x2198C74 Offset: 0x2198C74 VA: 0x2198C74
	|-Array.EmptyInternalEnumerator<ZipGenericExtraField>.get_Current
	|
	|-RVA: 0x2198E4C Offset: 0x2198E4C VA: 0x2198E4C
	|-Array.EmptyInternalEnumerator<short>.get_Current
	|
	|-RVA: 0x219901C Offset: 0x219901C VA: 0x219901C
	|-Array.EmptyInternalEnumerator<int>.get_Current
	|
	|-RVA: 0x21991EC Offset: 0x21991EC VA: 0x21991EC
	|-Array.EmptyInternalEnumerator<Int32Enum>.get_Current
	|
	|-RVA: 0x21993BC Offset: 0x21993BC VA: 0x21993BC
	|-Array.EmptyInternalEnumerator<long>.get_Current
	|
	|-RVA: 0x219958C Offset: 0x219958C VA: 0x219958C
	|-Array.EmptyInternalEnumerator<IntPtr>.get_Current
	|
	|-RVA: 0x219975C Offset: 0x219975C VA: 0x219975C
	|-Array.EmptyInternalEnumerator<InterpretedFrameInfo>.get_Current
	|
	|-RVA: 0x2199934 Offset: 0x2199934 VA: 0x2199934
	|-Array.EmptyInternalEnumerator<LocalDefinition>.get_Current
	|
	|-RVA: 0x2199B0C Offset: 0x2199B0C VA: 0x2199B0C
	|-Array.EmptyInternalEnumerator<RuntimeLabel>.get_Current
	|
	|-RVA: 0x2199CE8 Offset: 0x2199CE8 VA: 0x2199CE8
	|-Array.EmptyInternalEnumerator<Set.Slot<LeagueWeekNumInfo>>.get_Current
	|
	|-RVA: 0x2199EC0 Offset: 0x2199EC0 VA: 0x2199EC0
	|-Array.EmptyInternalEnumerator<Set.Slot<char>>.get_Current
	|
	|-RVA: 0x219A09C Offset: 0x219A09C VA: 0x219A09C
	|-Array.EmptyInternalEnumerator<Set.Slot<int>>.get_Current
	|
	|-RVA: 0x219A278 Offset: 0x219A278 VA: 0x219A278
	|-Array.EmptyInternalEnumerator<Set.Slot<object>>.get_Current
	|
	|-RVA: 0x219A460 Offset: 0x219A460 VA: 0x219A460
	|-Array.EmptyInternalEnumerator<CookieTokenizer.RecognizedAttribute>.get_Current
	|
	|-RVA: 0x219A638 Offset: 0x219A638 VA: 0x219A638
	|-Array.EmptyInternalEnumerator<HeaderVariantInfo>.get_Current
	|
	|-RVA: 0x219A810 Offset: 0x219A810 VA: 0x219A810
	|-Array.EmptyInternalEnumerator<Socket.WSABUF>.get_Current
	|
	|-RVA: 0x219A9E8 Offset: 0x219A9E8 VA: 0x219A9E8
	|-Array.EmptyInternalEnumerator<BigInteger>.get_Current
	|
	|-RVA: 0x219ABC0 Offset: 0x219ABC0 VA: 0x219ABC0
	|-Array.EmptyInternalEnumerator<object>.get_Current
	|
	|-RVA: 0x219AD50 Offset: 0x219AD50 VA: 0x219AD50
	|-Array.EmptyInternalEnumerator<ParameterizedStrings.FormatParam>.get_Current
	|
	|-RVA: 0x219AF28 Offset: 0x219AF28 VA: 0x219AF28
	|-Array.EmptyInternalEnumerator<CustomAttributeNamedArgument>.get_Current
	|
	|-RVA: 0x219B110 Offset: 0x219B110 VA: 0x219B110
	|-Array.EmptyInternalEnumerator<CustomAttributeTypedArgument>.get_Current
	|
	|-RVA: 0x219B2E8 Offset: 0x219B2E8 VA: 0x219B2E8
	|-Array.EmptyInternalEnumerator<ParameterModifier>.get_Current
	|
	|-RVA: 0x219B4B8 Offset: 0x219B4B8 VA: 0x219B4B8
	|-Array.EmptyInternalEnumerator<ResourceLocator>.get_Current
	|
	|-RVA: 0x219B690 Offset: 0x219B690 VA: 0x219B690
	|-Array.EmptyInternalEnumerator<Ephemeron>.get_Current
	|
	|-RVA: 0x219B868 Offset: 0x219B868 VA: 0x219B868
	|-Array.EmptyInternalEnumerator<GCHandle>.get_Current
	|
	|-RVA: 0x219BA38 Offset: 0x219BA38 VA: 0x219BA38
	|-Array.EmptyInternalEnumerator<HandleRef>.get_Current
	|
	|-RVA: 0x219BC10 Offset: 0x219BC10 VA: 0x219BC10
	|-Array.EmptyInternalEnumerator<sbyte>.get_Current
	|
	|-RVA: 0x219BDE0 Offset: 0x219BDE0 VA: 0x219BDE0
	|-Array.EmptyInternalEnumerator<X509ChainStatus>.get_Current
	|
	|-RVA: 0x219BFB8 Offset: 0x219BFB8 VA: 0x219BFB8
	|-Array.EmptyInternalEnumerator<float>.get_Current
	|
	|-RVA: 0x219C188 Offset: 0x219C188 VA: 0x219C188
	|-Array.EmptyInternalEnumerator<RegexCharClass.LowerCaseMapping>.get_Current
	|
	|-RVA: 0x219C364 Offset: 0x219C364 VA: 0x219C364
	|-Array.EmptyInternalEnumerator<CancellationTokenRegistration>.get_Current
	|
	|-RVA: 0x219C54C Offset: 0x219C54C VA: 0x219C54C
	|-Array.EmptyInternalEnumerator<TimeSpan>.get_Current
	|
	|-RVA: 0x219C71C Offset: 0x219C71C VA: 0x219C71C
	|-Array.EmptyInternalEnumerator<ushort>.get_Current
	|
	|-RVA: 0x219C8EC Offset: 0x219C8EC VA: 0x219C8EC
	|-Array.EmptyInternalEnumerator<UInt16Enum>.get_Current
	|
	|-RVA: 0x219CABC Offset: 0x219CABC VA: 0x219CABC
	|-Array.EmptyInternalEnumerator<uint>.get_Current
	|
	|-RVA: 0x219CC8C Offset: 0x219CC8C VA: 0x219CC8C
	|-Array.EmptyInternalEnumerator<UInt32Enum>.get_Current
	|
	|-RVA: 0x219CE5C Offset: 0x219CE5C VA: 0x219CE5C
	|-Array.EmptyInternalEnumerator<ulong>.get_Current
	|
	|-RVA: 0x219D02C Offset: 0x219D02C VA: 0x219D02C
	|-Array.EmptyInternalEnumerator<ValueTuple<int, object>>.get_Current
	|
	|-RVA: 0x219D204 Offset: 0x219D204 VA: 0x219D204
	|-Array.EmptyInternalEnumerator<ValueTuple<object, int>>.get_Current
	|
	|-RVA: 0x219D3DC Offset: 0x219D3DC VA: 0x219D3DC
	|-Array.EmptyInternalEnumerator<ValueTuple<object, ValueTuple<object, int>>>.get_Current
	|
	|-RVA: 0x219D5C4 Offset: 0x219D5C4 VA: 0x219D5C4
	|-Array.EmptyInternalEnumerator<ValueTuple<float, object>>.get_Current
	|
	|-RVA: 0x219D79C Offset: 0x219D79C VA: 0x219D79C
	|-Array.EmptyInternalEnumerator<XHashtable.XHashtableState.Entry<object>>.get_Current
	|
	|-RVA: 0x219D974 Offset: 0x219D974 VA: 0x219D974
	|-Array.EmptyInternalEnumerator<FacetsChecker.FacetsCompiler.Map>.get_Current
	|
	|-RVA: 0x219DB4C Offset: 0x219DB4C VA: 0x219DB4C
	|-Array.EmptyInternalEnumerator<RangePositionInfo>.get_Current
	|
	|-RVA: 0x219DD24 Offset: 0x219DD24 VA: 0x219DD24
	|-Array.EmptyInternalEnumerator<SequenceNode.SequenceConstructPosContext>.get_Current
	|
	|-RVA: 0x219DF10 Offset: 0x219DF10 VA: 0x219DF10
	|-Array.EmptyInternalEnumerator<XmlSchemaObjectTable.XmlSchemaObjectEntry>.get_Current
	|
	|-RVA: 0x219E0E8 Offset: 0x219E0E8 VA: 0x219E0E8
	|-Array.EmptyInternalEnumerator<XmlEventCache.XmlEvent>.get_Current
	|
	|-RVA: 0x219E2D4 Offset: 0x219E2D4 VA: 0x219E2D4
	|-Array.EmptyInternalEnumerator<XmlNamespaceManager.NamespaceDeclaration>.get_Current
	|
	|-RVA: 0x219E4BC Offset: 0x219E4BC VA: 0x219E4BC
	|-Array.EmptyInternalEnumerator<XmlNodeReaderNavigator.VirtualAttribute>.get_Current
	|
	|-RVA: 0x219E694 Offset: 0x219E694 VA: 0x219E694
	|-Array.EmptyInternalEnumerator<XmlSqlBinaryReader.AttrInfo>.get_Current
	|
	|-RVA: 0x219E87C Offset: 0x219E87C VA: 0x219E87C
	|-Array.EmptyInternalEnumerator<XmlSqlBinaryReader.ElemInfo>.get_Current
	|
	|-RVA: 0x219EA64 Offset: 0x219EA64 VA: 0x219EA64
	|-Array.EmptyInternalEnumerator<XmlSqlBinaryReader.QName>.get_Current
	|
	|-RVA: 0x219EC4C Offset: 0x219EC4C VA: 0x219EC4C
	|-Array.EmptyInternalEnumerator<XmlTextReaderImpl.ParsingState>.get_Current
	|
	|-RVA: 0x219EE34 Offset: 0x219EE34 VA: 0x219EE34
	|-Array.EmptyInternalEnumerator<XmlTextWriter.Namespace>.get_Current
	|
	|-RVA: 0x219F01C Offset: 0x219F01C VA: 0x219F01C
	|-Array.EmptyInternalEnumerator<XmlTextWriter.TagInfo>.get_Current
	|
	|-RVA: 0x219F210 Offset: 0x219F210 VA: 0x219F210
	|-Array.EmptyInternalEnumerator<XmlWellFormedWriter.AttrName>.get_Current
	|
	|-RVA: 0x219F3F0 Offset: 0x219F3F0 VA: 0x219F3F0
	|-Array.EmptyInternalEnumerator<XmlWellFormedWriter.ElementScope>.get_Current
	|
	|-RVA: 0x219F5D8 Offset: 0x219F5D8 VA: 0x219F5D8
	|-Array.EmptyInternalEnumerator<XmlWellFormedWriter.Namespace>.get_Current
	|
	|-RVA: 0x219F7C0 Offset: 0x219F7C0 VA: 0x219F7C0
	|-Array.EmptyInternalEnumerator<MaterialReference>.get_Current
	|
	|-RVA: 0x19DC550 Offset: 0x19DC550 VA: 0x19DC550
	|-Array.EmptyInternalEnumerator<RichTextTagAttribute>.get_Current
	|
	|-RVA: 0x19DC738 Offset: 0x19DC738 VA: 0x19DC738
	|-Array.EmptyInternalEnumerator<TexturePacker.SpriteData>.get_Current
	|
	|-RVA: 0x19DC920 Offset: 0x19DC920 VA: 0x19DC920
	|-Array.EmptyInternalEnumerator<TMP_CharacterInfo>.get_Current
	|
	|-RVA: 0x19DCB08 Offset: 0x19DCB08 VA: 0x19DCB08
	|-Array.EmptyInternalEnumerator<TMP_FontWeightPair>.get_Current
	|
	|-RVA: 0x19DCCE0 Offset: 0x19DCCE0 VA: 0x19DCCE0
	|-Array.EmptyInternalEnumerator<TMP_LineInfo>.get_Current
	|
	|-RVA: 0x19DCEC8 Offset: 0x19DCEC8 VA: 0x19DCEC8
	|-Array.EmptyInternalEnumerator<TMP_LinkInfo>.get_Current
	|
	|-RVA: 0x19DD0B4 Offset: 0x19DD0B4 VA: 0x19DD0B4
	|-Array.EmptyInternalEnumerator<TMP_MeshInfo>.get_Current
	|
	|-RVA: 0x19DD29C Offset: 0x19DD29C VA: 0x19DD29C
	|-Array.EmptyInternalEnumerator<TMP_PageInfo>.get_Current
	|
	|-RVA: 0x19DD484 Offset: 0x19DD484 VA: 0x19DD484
	|-Array.EmptyInternalEnumerator<TMP_Text.UnicodeChar>.get_Current
	|
	|-RVA: 0x19DD660 Offset: 0x19DD660 VA: 0x19DD660
	|-Array.EmptyInternalEnumerator<TMP_WordInfo>.get_Current
	|
	|-RVA: 0x19DD848 Offset: 0x19DD848 VA: 0x19DD848
	|-Array.EmptyInternalEnumerator<MoreButton.PopupMenuItem>.get_Current
	|
	|-RVA: 0x19DDA20 Offset: 0x19DDA20 VA: 0x19DDA20
	|-Array.EmptyInternalEnumerator<Settings.NotificationProfile>.get_Current
	|
	|-RVA: 0x19DDC08 Offset: 0x19DDC08 VA: 0x19DDC08
	|-Array.EmptyInternalEnumerator<AnimatorClipInfo>.get_Current
	|
	|-RVA: 0x19DDDD8 Offset: 0x19DDDD8 VA: 0x19DDDD8
	|-Array.EmptyInternalEnumerator<BeforeRenderHelper.OrderBlock>.get_Current
	|
	|-RVA: 0x19DDFB0 Offset: 0x19DDFB0 VA: 0x19DDFB0
	|-Array.EmptyInternalEnumerator<BoneWeight>.get_Current
	|
	|-RVA: 0x19DE190 Offset: 0x19DE190 VA: 0x19DE190
	|-Array.EmptyInternalEnumerator<BoundingSphere>.get_Current
	|
	|-RVA: 0x19DE36C Offset: 0x19DE36C VA: 0x19DE36C
	|-Array.EmptyInternalEnumerator<Color32>.get_Current
	|
	|-RVA: 0x19DE53C Offset: 0x19DE53C VA: 0x19DE53C
	|-Array.EmptyInternalEnumerator<Color>.get_Current
	|
	|-RVA: 0x19DE718 Offset: 0x19DE718 VA: 0x19DE718
	|-Array.EmptyInternalEnumerator<CombineInstance>.get_Current
	|
	|-RVA: 0x19DE900 Offset: 0x19DE900 VA: 0x19DE900
	|-Array.EmptyInternalEnumerator<ContactPoint2D>.get_Current
	|
	|-RVA: 0x19DEAF4 Offset: 0x19DEAF4 VA: 0x19DEAF4
	|-Array.EmptyInternalEnumerator<ContactPoint>.get_Current
	|
	|-RVA: 0x19DECE0 Offset: 0x19DECE0 VA: 0x19DECE0
	|-Array.EmptyInternalEnumerator<RaycastResult>.get_Current
	|
	|-RVA: 0x19DEEC8 Offset: 0x19DEEC8 VA: 0x19DEEC8
	|-Array.EmptyInternalEnumerator<LightDataGI>.get_Current
	|
	|-RVA: 0x19DF0B0 Offset: 0x19DF0B0 VA: 0x19DF0B0
	|-Array.EmptyInternalEnumerator<RenderGraphMutableResource>.get_Current
	|
	|-RVA: 0x19DF28C Offset: 0x19DF28C VA: 0x19DF28C
	|-Array.EmptyInternalEnumerator<RenderGraphResource>.get_Current
	|
	|-RVA: 0x19DF45C Offset: 0x19DF45C VA: 0x19DF45C
	|-Array.EmptyInternalEnumerator<RenderGraphResourceRegistry.RendererListResource>.get_Current
	|
	|-RVA: 0x19DF644 Offset: 0x19DF644 VA: 0x19DF644
	|-Array.EmptyInternalEnumerator<RenderGraphResourceRegistry.TextureResource>.get_Current
	|
	|-RVA: 0x19DF82C Offset: 0x19DF82C VA: 0x19DF82C
	|-Array.EmptyInternalEnumerator<ContourVertex>.get_Current
	|
	|-RVA: 0x19DFA14 Offset: 0x19DFA14 VA: 0x19DFA14
	|-Array.EmptyInternalEnumerator<Light2DBlendStyle>.get_Current
	|
	|-RVA: 0x19DFC00 Offset: 0x19DFC00 VA: 0x19DFC00
	|-Array.EmptyInternalEnumerator<ShadowUtility.Edge>.get_Current
	|
	|-RVA: 0x19DFDE8 Offset: 0x19DFDE8 VA: 0x19DFDE8
	|-Array.EmptyInternalEnumerator<TerrainUtility.TerrainMap.TileCoord>.get_Current
	|
	|-RVA: 0x19DFFB8 Offset: 0x19DFFB8 VA: 0x19DFFB8
	|-Array.EmptyInternalEnumerator<GradientAlphaKey>.get_Current
	|
	|-RVA: 0x19E0188 Offset: 0x19E0188 VA: 0x19E0188
	|-Array.EmptyInternalEnumerator<GradientColorKey>.get_Current
	|
	|-RVA: 0x19E0370 Offset: 0x19E0370 VA: 0x19E0370
	|-Array.EmptyInternalEnumerator<Keyframe>.get_Current
	|
	|-RVA: 0x19E0558 Offset: 0x19E0558 VA: 0x19E0558
	|-Array.EmptyInternalEnumerator<LayerMask>.get_Current
	|
	|-RVA: 0x19E0728 Offset: 0x19E0728 VA: 0x19E0728
	|-Array.EmptyInternalEnumerator<PlayerLoopSystem>.get_Current
	|
	|-RVA: 0x19E0914 Offset: 0x19E0914 VA: 0x19E0914
	|-Array.EmptyInternalEnumerator<Matrix4x4>.get_Current
	|
	|-RVA: 0x19E0AFC Offset: 0x19E0AFC VA: 0x19E0AFC
	|-Array.EmptyInternalEnumerator<ParticleSystem.Particle>.get_Current
	|
	|-RVA: 0x19E0CE4 Offset: 0x19E0CE4 VA: 0x19E0CE4
	|-Array.EmptyInternalEnumerator<Plane>.get_Current
	|
	|-RVA: 0x19E0EC0 Offset: 0x19E0EC0 VA: 0x19E0EC0
	|-Array.EmptyInternalEnumerator<Playable>.get_Current
	|
	|-RVA: 0x19E1098 Offset: 0x19E1098 VA: 0x19E1098
	|-Array.EmptyInternalEnumerator<PlayableBinding>.get_Current
	|
	|-RVA: 0x19E1278 Offset: 0x19E1278 VA: 0x19E1278
	|-Array.EmptyInternalEnumerator<Quaternion>.get_Current
	|
	|-RVA: 0x19E1454 Offset: 0x19E1454 VA: 0x19E1454
	|-Array.EmptyInternalEnumerator<RaycastHit2D>.get_Current
	|
	|-RVA: 0x19E1640 Offset: 0x19E1640 VA: 0x19E1640
	|-Array.EmptyInternalEnumerator<RaycastHit>.get_Current
	|
	|-RVA: 0x19E1828 Offset: 0x19E1828 VA: 0x19E1828
	|-Array.EmptyInternalEnumerator<BatchVisibility>.get_Current
	|
	|-RVA: 0x19E1A04 Offset: 0x19E1A04 VA: 0x19E1A04
	|-Array.EmptyInternalEnumerator<RenderTargetIdentifier>.get_Current
	|
	|-RVA: 0x19E1BF0 Offset: 0x19E1BF0 VA: 0x19E1BF0
	|-Array.EmptyInternalEnumerator<ShaderKeyword>.get_Current
	|
	|-RVA: 0x19E1DC0 Offset: 0x19E1DC0 VA: 0x19E1DC0
	|-Array.EmptyInternalEnumerator<ShaderTagId>.get_Current
	|
	|-RVA: 0x19E1F90 Offset: 0x19E1F90 VA: 0x19E1F90
	|-Array.EmptyInternalEnumerator<RenderTargetHandle>.get_Current
	|
	|-RVA: 0x19E2160 Offset: 0x19E2160 VA: 0x19E2160
	|-Array.EmptyInternalEnumerator<ShaderInput.LightData>.get_Current
	|
	|-RVA: 0x19E2348 Offset: 0x19E2348 VA: 0x19E2348
	|-Array.EmptyInternalEnumerator<ShaderInput.ShadowData>.get_Current
	|
	|-RVA: 0x19E2530 Offset: 0x19E2530 VA: 0x19E2530
	|-Array.EmptyInternalEnumerator<ShadowSliceData>.get_Current
	|
	|-RVA: 0x19E2718 Offset: 0x19E2718 VA: 0x19E2718
	|-Array.EmptyInternalEnumerator<VisibleLight>.get_Current
	|
	|-RVA: 0x19E2900 Offset: 0x19E2900 VA: 0x19E2900
	|-Array.EmptyInternalEnumerator<SendMouseEvents.HitInfo>.get_Current
	|
	|-RVA: 0x19E2AD8 Offset: 0x19E2AD8 VA: 0x19E2AD8
	|-Array.EmptyInternalEnumerator<SortingLayer>.get_Current
	|
	|-RVA: 0x19E2CA8 Offset: 0x19E2CA8 VA: 0x19E2CA8
	|-Array.EmptyInternalEnumerator<GlyphRect>.get_Current
	|
	|-RVA: 0x19E2E80 Offset: 0x19E2E80 VA: 0x19E2E80
	|-Array.EmptyInternalEnumerator<GlyphMarshallingStruct>.get_Current
	|
	|-RVA: 0x19E3068 Offset: 0x19E3068 VA: 0x19E3068
	|-Array.EmptyInternalEnumerator<GlyphPairAdjustmentRecord>.get_Current
	|
	|-RVA: 0x19E3250 Offset: 0x19E3250 VA: 0x19E3250
	|-Array.EmptyInternalEnumerator<AnimationOutputWeightProcessor.WeightInfo>.get_Current
	|
	|-RVA: 0x19E343C Offset: 0x19E343C VA: 0x19E343C
	|-Array.EmptyInternalEnumerator<IntervalTreeNode>.get_Current
	|
	|-RVA: 0x19E3624 Offset: 0x19E3624 VA: 0x19E3624
	|-Array.EmptyInternalEnumerator<IntervalTree.Entry<object>>.get_Current
	|
	|-RVA: 0x19E380C Offset: 0x19E380C VA: 0x19E380C
	|-Array.EmptyInternalEnumerator<TimeNotificationBehaviour.NotificationEntry>.get_Current
	|
	|-RVA: 0x19E39F4 Offset: 0x19E39F4 VA: 0x19E39F4
	|-Array.EmptyInternalEnumerator<Touch>.get_Current
	|
	|-RVA: 0x19E3BDC Offset: 0x19E3BDC VA: 0x19E3BDC
	|-Array.EmptyInternalEnumerator<ColorBlock>.get_Current
	|
	|-RVA: 0x19E3DC4 Offset: 0x19E3DC4 VA: 0x19E3DC4
	|-Array.EmptyInternalEnumerator<Navigation>.get_Current
	|
	|-RVA: 0x19E3FB0 Offset: 0x19E3FB0 VA: 0x19E3FB0
	|-Array.EmptyInternalEnumerator<SpriteState>.get_Current
	|
	|-RVA: 0x19E4190 Offset: 0x19E4190 VA: 0x19E4190
	|-Array.EmptyInternalEnumerator<UICharInfo>.get_Current
	|
	|-RVA: 0x19E436C Offset: 0x19E436C VA: 0x19E436C
	|-Array.EmptyInternalEnumerator<UILineInfo>.get_Current
	|
	|-RVA: 0x19E4544 Offset: 0x19E4544 VA: 0x19E4544
	|-Array.EmptyInternalEnumerator<UIVertex>.get_Current
	|
	|-RVA: 0x19E472C Offset: 0x19E472C VA: 0x19E472C
	|-Array.EmptyInternalEnumerator<UnitySynchronizationContext.WorkRequest>.get_Current
	|
	|-RVA: 0x19E4914 Offset: 0x19E4914 VA: 0x19E4914
	|-Array.EmptyInternalEnumerator<Vector2>.get_Current
	|
	|-RVA: 0x19E4AE4 Offset: 0x19E4AE4 VA: 0x19E4AE4
	|-Array.EmptyInternalEnumerator<Vector2Int>.get_Current
	|
	|-RVA: 0x19E4CB4 Offset: 0x19E4CB4 VA: 0x19E4CB4
	|-Array.EmptyInternalEnumerator<Vector3>.get_Current
	|
	|-RVA: 0x19E4E90 Offset: 0x19E4E90 VA: 0x19E4E90
	|-Array.EmptyInternalEnumerator<Vector3Int>.get_Current
	|
	|-RVA: 0x19E506C Offset: 0x19E506C VA: 0x19E506C
	|-Array.EmptyInternalEnumerator<Vector4>.get_Current
	|
	|-RVA: 0x19E5248 Offset: 0x19E5248 VA: 0x19E5248
	|-Array.EmptyInternalEnumerator<jvalue>.get_Current
	|
	|-RVA: 0x19E5418 Offset: 0x19E5418 VA: 0x19E5418
	|-Array.EmptyInternalEnumerator<paragraph>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23FA9B0 Offset: 0x23FA9B0 VA: 0x23FA9B0
	|-Array.EmptyInternalEnumerator<BidStackData>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FAB98 Offset: 0x23FAB98 VA: 0x23FAB98
	|-Array.EmptyInternalEnumerator<ButtonInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FAD70 Offset: 0x23FAD70 VA: 0x23FAD70
	|-Array.EmptyInternalEnumerator<CandleChartData.CandleValue>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FAF58 Offset: 0x23FAF58 VA: 0x23FAF58
	|-Array.EmptyInternalEnumerator<ChartSparseDataSource.KeyElement>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FB130 Offset: 0x23FB130 VA: 0x23FB130
	|-Array.EmptyInternalEnumerator<ChartItemIndex>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FB300 Offset: 0x23FB300 VA: 0x23FB300
	|-Array.EmptyInternalEnumerator<DoubleVector2>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FB4D8 Offset: 0x23FB4D8 VA: 0x23FB4D8
	|-Array.EmptyInternalEnumerator<DoubleVector3>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FB6B4 Offset: 0x23FB6B4 VA: 0x23FB6B4
	|-Array.EmptyInternalEnumerator<MixedSeriesGenericValue>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FB89C Offset: 0x23FB89C VA: 0x23FB89C
	|-Array.EmptyInternalEnumerator<ChosenLeague.ClubValue>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FBA6C Offset: 0x23FBA6C VA: 0x23FBA6C
	|-Array.EmptyInternalEnumerator<CameraState.CustomBlendable>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FBC44 Offset: 0x23FBC44 VA: 0x23FBC44
	|-Array.EmptyInternalEnumerator<CinemachineBlendListCamera.Instruction>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FBE24 Offset: 0x23FBE24 VA: 0x23FBE24
	|-Array.EmptyInternalEnumerator<CinemachineBlenderSettings.CustomBlend>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FC004 Offset: 0x23FC004 VA: 0x23FC004
	|-Array.EmptyInternalEnumerator<CinemachineClearShot.Pair>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FC1D4 Offset: 0x23FC1D4 VA: 0x23FC1D4
	|-Array.EmptyInternalEnumerator<CinemachineFreeLook.Orbit>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FC3A4 Offset: 0x23FC3A4 VA: 0x23FC3A4
	|-Array.EmptyInternalEnumerator<CinemachinePath.Waypoint>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FC58C Offset: 0x23FC58C VA: 0x23FC58C
	|-Array.EmptyInternalEnumerator<CinemachineSmoothPath.Waypoint>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FC768 Offset: 0x23FC768 VA: 0x23FC768
	|-Array.EmptyInternalEnumerator<CinemachineStateDrivenCamera.HashPair>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FC938 Offset: 0x23FC938 VA: 0x23FC938
	|-Array.EmptyInternalEnumerator<CinemachineStateDrivenCamera.Instruction>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FCB20 Offset: 0x23FCB20 VA: 0x23FCB20
	|-Array.EmptyInternalEnumerator<CinemachineStateDrivenCamera.ParentHash>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FCCF0 Offset: 0x23FCCF0 VA: 0x23FCCF0
	|-Array.EmptyInternalEnumerator<CinemachineTargetGroup.Target>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FCEC8 Offset: 0x23FCEC8 VA: 0x23FCEC8
	|-Array.EmptyInternalEnumerator<NoiseSettings.TransformNoiseParams>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FD0B4 Offset: 0x23FD0B4 VA: 0x23FD0B4
	|-Array.EmptyInternalEnumerator<HeadingTracker.Item>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FD29C Offset: 0x23FD29C VA: 0x23FD29C
	|-Array.EmptyInternalEnumerator<CompStatsInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FD46C Offset: 0x23FD46C VA: 0x23FD46C
	|-Array.EmptyInternalEnumerator<CupTeamsInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FD644 Offset: 0x23FD644 VA: 0x23FD644
	|-Array.EmptyInternalEnumerator<CupWeekNumInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FD81C Offset: 0x23FD81C VA: 0x23FD81C
	|-Array.EmptyInternalEnumerator<ES2Header>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FDA04 Offset: 0x23FDA04 VA: 0x23FDA04
	|-Array.EmptyInternalEnumerator<ES2Tag>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FDBF0 Offset: 0x23FDBF0 VA: 0x23FDBF0
	|-Array.EmptyInternalEnumerator<FacilityBuilding.Paths>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FDDD8 Offset: 0x23FDDD8 VA: 0x23FDDD8
	|-Array.EmptyInternalEnumerator<GifFrames.Frame>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FDFC0 Offset: 0x23FDFC0 VA: 0x23FDFC0
	|-Array.EmptyInternalEnumerator<GifFrames.TextureColors>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FE198 Offset: 0x23FE198 VA: 0x23FE198
	|-Array.EmptyInternalEnumerator<GifImageDesc>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FE380 Offset: 0x23FE380 VA: 0x23FE380
	|-Array.EmptyInternalEnumerator<GraphPreset.BarChartColour>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FE55C Offset: 0x23FE55C VA: 0x23FE55C
	|-Array.EmptyInternalEnumerator<GraphPreset.LineGraphColour>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FE738 Offset: 0x23FE738 VA: 0x23FE738
	|-Array.EmptyInternalEnumerator<GraphPreset.PieChartColour>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FE914 Offset: 0x23FE914 VA: 0x23FE914
	|-Array.EmptyInternalEnumerator<GraphPreset.RadarChartColour>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FEAF0 Offset: 0x23FEAF0 VA: 0x23FEAF0
	|-Array.EmptyInternalEnumerator<GraphVisualData.LineGraphData>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FECD8 Offset: 0x23FECD8 VA: 0x23FECD8
	|-Array.EmptyInternalEnumerator<LeagueWeekNumInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FEEA8 Offset: 0x23FEEA8 VA: 0x23FEEA8
	|-Array.EmptyInternalEnumerator<XPathNode>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FF088 Offset: 0x23FF088 VA: 0x23FF088
	|-Array.EmptyInternalEnumerator<XPathNodeRef>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FF260 Offset: 0x23FF260 VA: 0x23FF260
	|-Array.EmptyInternalEnumerator<ArgumentObject>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FF448 Offset: 0x23FF448 VA: 0x23FF448
	|-Array.EmptyInternalEnumerator<BSYMMGR.TypeArrayKey>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FF620 Offset: 0x23FF620 VA: 0x23FF620
	|-Array.EmptyInternalEnumerator<ConstVal>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FF7F0 Offset: 0x23FF7F0 VA: 0x23FF7F0
	|-Array.EmptyInternalEnumerator<KeyPair<object, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FF9C8 Offset: 0x23FF9C8 VA: 0x23FF9C8
	|-Array.EmptyInternalEnumerator<CodePointIndexer.TableRange>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FFBB0 Offset: 0x23FFBB0 VA: 0x23FFBB0
	|-Array.EmptyInternalEnumerator<JsonPosition>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FFD98 Offset: 0x23FFD98 VA: 0x23FFD98
	|-Array.EmptyInternalEnumerator<StructMultiKey<object, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x23FFF70 Offset: 0x23FFF70 VA: 0x23FFF70
	|-Array.EmptyInternalEnumerator<Aabb>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2400150 Offset: 0x2400150 VA: 0x2400150
	|-Array.EmptyInternalEnumerator<AffineTransform>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2400338 Offset: 0x2400338 VA: 0x2400338
	|-Array.EmptyInternalEnumerator<BIHNode>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2400520 Offset: 0x2400520 VA: 0x2400520
	|-Array.EmptyInternalEnumerator<CellSpan>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2400700 Offset: 0x2400700 VA: 0x2400700
	|-Array.EmptyInternalEnumerator<ColliderRigidbody>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x24008E8 Offset: 0x24008E8 VA: 0x24008E8
	|-Array.EmptyInternalEnumerator<ColliderShape>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2400AD0 Offset: 0x2400AD0 VA: 0x2400AD0
	|-Array.EmptyInternalEnumerator<CollisionMaterial>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2400CB0 Offset: 0x2400CB0 VA: 0x2400CB0
	|-Array.EmptyInternalEnumerator<DFNode>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2400E98 Offset: 0x2400E98 VA: 0x2400E98
	|-Array.EmptyInternalEnumerator<DistanceFieldHeader>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2401068 Offset: 0x2401068 VA: 0x2401068
	|-Array.EmptyInternalEnumerator<Edge>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2401254 Offset: 0x2401254 VA: 0x2401254
	|-Array.EmptyInternalEnumerator<EdgeMeshHeader>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x240143C Offset: 0x240143C VA: 0x240143C
	|-Array.EmptyInternalEnumerator<HalfEdgeMesh.Face>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x240160C Offset: 0x240160C VA: 0x240160C
	|-Array.EmptyInternalEnumerator<HalfEdgeMesh.HalfEdge>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x24017F4 Offset: 0x24017F4 VA: 0x24017F4
	|-Array.EmptyInternalEnumerator<HalfEdgeMesh.Vertex>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x24019DC Offset: 0x24019DC VA: 0x24019DC
	|-Array.EmptyInternalEnumerator<HeightFieldHeader>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2401BAC Offset: 0x2401BAC VA: 0x2401BAC
	|-Array.EmptyInternalEnumerator<StructuralConstraint>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2401D84 Offset: 0x2401D84 VA: 0x2401D84
	|-Array.EmptyInternalEnumerator<Triangle>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2401F6C Offset: 0x2401F6C VA: 0x2401F6C
	|-Array.EmptyInternalEnumerator<TriangleMeshHeader>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2402154 Offset: 0x2402154 VA: 0x2402154
	|-Array.EmptyInternalEnumerator<VInt4>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x240232C Offset: 0x240232C VA: 0x240232C
	|-Array.EmptyInternalEnumerator<Oni.Contact>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2402514 Offset: 0x2402514 VA: 0x2402514
	|-Array.EmptyInternalEnumerator<Oni.ProfileInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x24026F4 Offset: 0x24026F4 VA: 0x24026F4
	|-Array.EmptyInternalEnumerator<PlayerConcernDebug.ClubConcernCount>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x24028D4 Offset: 0x24028D4 VA: 0x24028D4
	|-Array.EmptyInternalEnumerator<AnimationWarping.Warp>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2402ABC Offset: 0x2402ABC VA: 0x2402ABC
	|-Array.EmptyInternalEnumerator<GrounderQuadruped.Foot>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2402CA8 Offset: 0x2402CA8 VA: 0x2402CA8
	|-Array.EmptyInternalEnumerator<IKSolverLimb.AxisDirection>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2402E90 Offset: 0x2402E90 VA: 0x2402E90
	|-Array.EmptyInternalEnumerator<RuntimeErrorHandler.Log>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2403068 Offset: 0x2403068 VA: 0x2403068
	|-Array.EmptyInternalEnumerator<SQLiteConnection.IndexInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2403248 Offset: 0x2403248 VA: 0x2403248
	|-Array.EmptyInternalEnumerator<SQLiteConnection.IndexedColumn>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2403420 Offset: 0x2403420 VA: 0x2403420
	|-Array.EmptyInternalEnumerator<ArraySegment<byte>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x24035F8 Offset: 0x24035F8 VA: 0x24035F8
	|-Array.EmptyInternalEnumerator<bool>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x24037CC Offset: 0x24037CC VA: 0x24037CC
	|-Array.EmptyInternalEnumerator<byte>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x240399C Offset: 0x240399C VA: 0x240399C
	|-Array.EmptyInternalEnumerator<ByteEnum>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2403B6C Offset: 0x2403B6C VA: 0x2403B6C
	|-Array.EmptyInternalEnumerator<char>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2403D3C Offset: 0x2403D3C VA: 0x2403D3C
	|-Array.EmptyInternalEnumerator<DictionaryEntry>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2403F14 Offset: 0x2403F14 VA: 0x2403F14
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<ChartSparseDataSource.KeyElement, double>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x24040F4 Offset: 0x24040F4 VA: 0x24040F4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<ChartItemIndex, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x24042DC Offset: 0x24042DC VA: 0x24042DC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<DoubleVector3, KeyValuePair<object, object>>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x24044C4 Offset: 0x24044C4 VA: 0x24044C4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<CompStatsInfo, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x24046AC Offset: 0x24046AC VA: 0x24046AC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<XPathNodeRef, XPathNodeRef>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2404898 Offset: 0x2404898 VA: 0x2404898
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<BSYMMGR.TypeArrayKey, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2404A78 Offset: 0x2404A78 VA: 0x2404A78
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<KeyPair<object, object>, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2404C58 Offset: 0x2404C58 VA: 0x2404C58
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, CupWeekNumInfo>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2404E38 Offset: 0x2404E38 VA: 0x2404E38
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, bool>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2405014 Offset: 0x2405014 VA: 0x2405014
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, byte>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x24051F0 Offset: 0x24051F0 VA: 0x24051F0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x24053C8 Offset: 0x24053C8 VA: 0x24053C8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x24055B0 Offset: 0x24055B0 VA: 0x24055B0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, float>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2405788 Offset: 0x2405788 VA: 0x2405788
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<KeyValuePair<object, object>, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2405968 Offset: 0x2405968 VA: 0x2405968
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<DateTime, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2405B50 Offset: 0x2405B50 VA: 0x2405B50
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<double, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2405D38 Offset: 0x2405D38 VA: 0x2405D38
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Guid, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2405F18 Offset: 0x2405F18 VA: 0x2405F18
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, byte>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x24060F4 Offset: 0x24060F4 VA: 0x24060F4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, DateTime>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x24062DC Offset: 0x24062DC VA: 0x24062DC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, double>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x24064C4 Offset: 0x24064C4 VA: 0x24064C4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, short>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x24066A0 Offset: 0x24066A0 VA: 0x24066A0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2406888 Offset: 0x2406888 VA: 0x2406888
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, float>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2406A60 Offset: 0x2406A60 VA: 0x2406A60
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, bool>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2406C38 Offset: 0x2406C38 VA: 0x2406C38
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, byte>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2406E10 Offset: 0x2406E10 VA: 0x2406E10
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, char>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2406FE8 Offset: 0x2406FE8 VA: 0x2406FE8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, KeyValuePair<object, float>>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x24071C8 Offset: 0x24071C8 VA: 0x24071C8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, DateTime>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x24073B0 Offset: 0x24073B0 VA: 0x24073B0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, double>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2407598 Offset: 0x2407598 VA: 0x2407598
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, short>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2407770 Offset: 0x2407770 VA: 0x2407770
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2407948 Offset: 0x2407948 VA: 0x2407948
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, Int32Enum>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2407B20 Offset: 0x2407B20 VA: 0x2407B20
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, long>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2407D08 Offset: 0x2407D08 VA: 0x2407D08
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, IntPtr>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2407EF0 Offset: 0x2407EF0 VA: 0x2407EF0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x24080D8 Offset: 0x24080D8 VA: 0x24080D8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, float>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x24082B0 Offset: 0x24082B0 VA: 0x24082B0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, Vector3>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2408498 Offset: 0x2408498 VA: 0x2408498
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, bool>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2408670 Offset: 0x2408670 VA: 0x2408670
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, double>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2408858 Offset: 0x2408858 VA: 0x2408858
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2408A30 Offset: 0x2408A30 VA: 0x2408A30
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, Int32Enum>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2408C08 Offset: 0x2408C08 VA: 0x2408C08
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2408DF0 Offset: 0x2408DF0 VA: 0x2408DF0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, float>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2408FC8 Offset: 0x2408FC8 VA: 0x2408FC8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<long, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x21891D0 Offset: 0x21891D0 VA: 0x21891D0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<IntPtr, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x21893B8 Offset: 0x21893B8 VA: 0x21893B8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, ES2Header>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x21895A4 Offset: 0x21895A4 VA: 0x21895A4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, ES2Tag>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2189798 Offset: 0x2189798 VA: 0x2189798
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, XPathNodeRef>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2189978 Offset: 0x2189978 VA: 0x2189978
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, SQLiteConnection.IndexInfo>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2189B60 Offset: 0x2189B60 VA: 0x2189B60
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, bool>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2189D48 Offset: 0x2189D48 VA: 0x2189D48
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, byte>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2189F30 Offset: 0x2189F30 VA: 0x2189F30
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, Decimal>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218A110 Offset: 0x218A110 VA: 0x218A110
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, double>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218A2F8 Offset: 0x218A2F8 VA: 0x218A2F8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, short>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218A4E0 Offset: 0x218A4E0 VA: 0x218A4E0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218A6C8 Offset: 0x218A6C8 VA: 0x218A6C8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, Int32Enum>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218A8B0 Offset: 0x218A8B0 VA: 0x218A8B0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218AA98 Offset: 0x218AA98 VA: 0x218AA98
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, ResourceLocator>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218AC78 Offset: 0x218AC78 VA: 0x218AC78
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, float>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218AE60 Offset: 0x218AE60 VA: 0x218AE60
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, uint>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218B048 Offset: 0x218B048 VA: 0x218B048
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, UInt32Enum>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218B230 Offset: 0x218B230 VA: 0x218B230
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, Playable>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218B410 Offset: 0x218B410 VA: 0x218B410
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<HandleRef, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218B5F0 Offset: 0x218B5F0 VA: 0x218B5F0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<float, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218B7C8 Offset: 0x218B7C8 VA: 0x218B7C8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<uint, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218B9A0 Offset: 0x218B9A0 VA: 0x218B9A0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<uint, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218BB88 Offset: 0x218BB88 VA: 0x218BB88
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<ValueTuple<object, int>, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218BD68 Offset: 0x218BD68 VA: 0x218BD68
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<TerrainUtility.TerrainMap.TileCoord, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218BF50 Offset: 0x218BF50 VA: 0x218BF50
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Vector2Int, HalfEdgeMesh.HalfEdge>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218C13C Offset: 0x218C13C VA: 0x218C13C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Vector3, HalfEdgeMesh.Vertex>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218C328 Offset: 0x218C328 VA: 0x218C328
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Vector3, Vector3>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218C508 Offset: 0x218C508 VA: 0x218C508
	|-Array.EmptyInternalEnumerator<HashSet.Slot<int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218C6E4 Offset: 0x218C6E4 VA: 0x218C6E4
	|-Array.EmptyInternalEnumerator<HashSet.Slot<Int32Enum>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218C8C0 Offset: 0x218C8C0 VA: 0x218C8C0
	|-Array.EmptyInternalEnumerator<HashSet.Slot<object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218CA98 Offset: 0x218CA98 VA: 0x218CA98
	|-Array.EmptyInternalEnumerator<KeyValuePair<ChartSparseDataSource.KeyElement, double>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218CC80 Offset: 0x218CC80 VA: 0x218CC80
	|-Array.EmptyInternalEnumerator<KeyValuePair<ChartItemIndex, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218CE58 Offset: 0x218CE58 VA: 0x218CE58
	|-Array.EmptyInternalEnumerator<KeyValuePair<DoubleVector3, KeyValuePair<object, object>>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218D044 Offset: 0x218D044 VA: 0x218D044
	|-Array.EmptyInternalEnumerator<KeyValuePair<CompStatsInfo, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218D21C Offset: 0x218D21C VA: 0x218D21C
	|-Array.EmptyInternalEnumerator<KeyValuePair<XPathNodeRef, XPathNodeRef>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218D3FC Offset: 0x218D3FC VA: 0x218D3FC
	|-Array.EmptyInternalEnumerator<KeyValuePair<BSYMMGR.TypeArrayKey, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218D5E4 Offset: 0x218D5E4 VA: 0x218D5E4
	|-Array.EmptyInternalEnumerator<KeyValuePair<KeyPair<object, object>, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218D7CC Offset: 0x218D7CC VA: 0x218D7CC
	|-Array.EmptyInternalEnumerator<KeyValuePair<StructMultiKey<object, object>, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218D9B4 Offset: 0x218D9B4 VA: 0x218D9B4
	|-Array.EmptyInternalEnumerator<KeyValuePair<bool, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218DB8C Offset: 0x218DB8C VA: 0x218DB8C
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, CupWeekNumInfo>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218DD74 Offset: 0x218DD74 VA: 0x218DD74
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, bool>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218DF44 Offset: 0x218DF44 VA: 0x218DF44
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, byte>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218E114 Offset: 0x218E114 VA: 0x218E114
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218E2E4 Offset: 0x218E2E4 VA: 0x218E2E4
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218E4BC Offset: 0x218E4BC VA: 0x218E4BC
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, float>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218E68C Offset: 0x218E68C VA: 0x218E68C
	|-Array.EmptyInternalEnumerator<KeyValuePair<KeyValuePair<object, object>, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218E874 Offset: 0x218E874 VA: 0x218E874
	|-Array.EmptyInternalEnumerator<KeyValuePair<DateTime, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218EA4C Offset: 0x218EA4C VA: 0x218EA4C
	|-Array.EmptyInternalEnumerator<KeyValuePair<DateTime, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218EC24 Offset: 0x218EC24 VA: 0x218EC24
	|-Array.EmptyInternalEnumerator<KeyValuePair<double, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218EDFC Offset: 0x218EDFC VA: 0x218EDFC
	|-Array.EmptyInternalEnumerator<KeyValuePair<Guid, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218EFE4 Offset: 0x218EFE4 VA: 0x218EFE4
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, byte>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218F1B4 Offset: 0x218F1B4 VA: 0x218F1B4
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, DateTime>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218F38C Offset: 0x218F38C VA: 0x218F38C
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, double>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218F564 Offset: 0x218F564 VA: 0x218F564
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, short>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218F734 Offset: 0x218F734 VA: 0x218F734
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218F90C Offset: 0x218F90C VA: 0x218F90C
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, float>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218FADC Offset: 0x218FADC VA: 0x218FADC
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, bool>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218FCAC Offset: 0x218FCAC VA: 0x218FCAC
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, byte>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x218FE7C Offset: 0x218FE7C VA: 0x218FE7C
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, char>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219004C Offset: 0x219004C VA: 0x219004C
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, KeyValuePair<object, float>>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2190234 Offset: 0x2190234 VA: 0x2190234
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, DateTime>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219040C Offset: 0x219040C VA: 0x219040C
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, double>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x21905E4 Offset: 0x21905E4 VA: 0x21905E4
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, short>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x21907B4 Offset: 0x21907B4 VA: 0x21907B4
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2190984 Offset: 0x2190984 VA: 0x2190984
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, Int32Enum>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2190B54 Offset: 0x2190B54 VA: 0x2190B54
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, long>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2190D2C Offset: 0x2190D2C VA: 0x2190D2C
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, IntPtr>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2190F04 Offset: 0x2190F04 VA: 0x2190F04
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x21910DC Offset: 0x21910DC VA: 0x21910DC
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, float>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x21912AC Offset: 0x21912AC VA: 0x21912AC
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, Vector3>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2191484 Offset: 0x2191484 VA: 0x2191484
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, bool>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2191654 Offset: 0x2191654 VA: 0x2191654
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, double>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219182C Offset: 0x219182C VA: 0x219182C
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x21919FC Offset: 0x21919FC VA: 0x21919FC
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, Int32Enum>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2191BCC Offset: 0x2191BCC VA: 0x2191BCC
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2191DA4 Offset: 0x2191DA4 VA: 0x2191DA4
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, float>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2191F74 Offset: 0x2191F74 VA: 0x2191F74
	|-Array.EmptyInternalEnumerator<KeyValuePair<long, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219214C Offset: 0x219214C VA: 0x219214C
	|-Array.EmptyInternalEnumerator<KeyValuePair<IntPtr, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2192324 Offset: 0x2192324 VA: 0x2192324
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, ES2Header>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2192504 Offset: 0x2192504 VA: 0x2192504
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, ES2Tag>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x21926EC Offset: 0x21926EC VA: 0x21926EC
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, XPathNodeRef>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x21928D4 Offset: 0x21928D4 VA: 0x21928D4
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, SQLiteConnection.IndexInfo>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2192AC0 Offset: 0x2192AC0 VA: 0x2192AC0
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, bool>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2192C98 Offset: 0x2192C98 VA: 0x2192C98
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, byte>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2192E70 Offset: 0x2192E70 VA: 0x2192E70
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, Decimal>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2193058 Offset: 0x2193058 VA: 0x2193058
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, double>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2193230 Offset: 0x2193230 VA: 0x2193230
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, short>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2193408 Offset: 0x2193408 VA: 0x2193408
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x21935E0 Offset: 0x21935E0 VA: 0x21935E0
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, Int32Enum>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x21937B8 Offset: 0x21937B8 VA: 0x21937B8
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2193990 Offset: 0x2193990 VA: 0x2193990
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, ResourceLocator>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2193B78 Offset: 0x2193B78 VA: 0x2193B78
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, float>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2193D50 Offset: 0x2193D50 VA: 0x2193D50
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, uint>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2193F28 Offset: 0x2193F28 VA: 0x2193F28
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, UInt32Enum>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2194100 Offset: 0x2194100 VA: 0x2194100
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, Playable>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x21942E8 Offset: 0x21942E8 VA: 0x21942E8
	|-Array.EmptyInternalEnumerator<KeyValuePair<HandleRef, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x21944D0 Offset: 0x21944D0 VA: 0x21944D0
	|-Array.EmptyInternalEnumerator<KeyValuePair<float, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x21946A0 Offset: 0x21946A0 VA: 0x21946A0
	|-Array.EmptyInternalEnumerator<KeyValuePair<uint, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2194870 Offset: 0x2194870 VA: 0x2194870
	|-Array.EmptyInternalEnumerator<KeyValuePair<uint, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2194A48 Offset: 0x2194A48 VA: 0x2194A48
	|-Array.EmptyInternalEnumerator<KeyValuePair<ValueTuple<object, int>, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2194C30 Offset: 0x2194C30 VA: 0x2194C30
	|-Array.EmptyInternalEnumerator<KeyValuePair<TerrainUtility.TerrainMap.TileCoord, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2194E08 Offset: 0x2194E08 VA: 0x2194E08
	|-Array.EmptyInternalEnumerator<KeyValuePair<Vector2Int, HalfEdgeMesh.HalfEdge>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2194FE8 Offset: 0x2194FE8 VA: 0x2194FE8
	|-Array.EmptyInternalEnumerator<KeyValuePair<Vector3, HalfEdgeMesh.Vertex>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x21951C8 Offset: 0x21951C8 VA: 0x21951C8
	|-Array.EmptyInternalEnumerator<KeyValuePair<Vector3, Vector3>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x21953B0 Offset: 0x21953B0 VA: 0x21953B0
	|-Array.EmptyInternalEnumerator<Hashtable.bucket>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2195598 Offset: 0x2195598 VA: 0x2195598
	|-Array.EmptyInternalEnumerator<AttributeCollection.AttributeEntry>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2195770 Offset: 0x2195770 VA: 0x2195770
	|-Array.EmptyInternalEnumerator<DataError.ColumnError>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2195948 Offset: 0x2195948 VA: 0x2195948
	|-Array.EmptyInternalEnumerator<ExpressionParser.ReservedWords>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2195B20 Offset: 0x2195B20 VA: 0x2195B20
	|-Array.EmptyInternalEnumerator<IndexField>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2195CF8 Offset: 0x2195CF8 VA: 0x2195CF8
	|-Array.EmptyInternalEnumerator<RBTree.Node<int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2195ED8 Offset: 0x2195ED8 VA: 0x2195ED8
	|-Array.EmptyInternalEnumerator<RBTree.Node<object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x21960C4 Offset: 0x21960C4 VA: 0x21960C4
	|-Array.EmptyInternalEnumerator<SqlBinary>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2196294 Offset: 0x2196294 VA: 0x2196294
	|-Array.EmptyInternalEnumerator<SqlBoolean>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2196464 Offset: 0x2196464 VA: 0x2196464
	|-Array.EmptyInternalEnumerator<SqlByte>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2196634 Offset: 0x2196634 VA: 0x2196634
	|-Array.EmptyInternalEnumerator<SqlDateTime>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2196810 Offset: 0x2196810 VA: 0x2196810
	|-Array.EmptyInternalEnumerator<SqlDecimal>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x21969F8 Offset: 0x21969F8 VA: 0x21969F8
	|-Array.EmptyInternalEnumerator<SqlDouble>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2196BD0 Offset: 0x2196BD0 VA: 0x2196BD0
	|-Array.EmptyInternalEnumerator<SqlGuid>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2196DA0 Offset: 0x2196DA0 VA: 0x2196DA0
	|-Array.EmptyInternalEnumerator<SqlInt16>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2196F70 Offset: 0x2196F70 VA: 0x2196F70
	|-Array.EmptyInternalEnumerator<SqlInt32>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2197140 Offset: 0x2197140 VA: 0x2197140
	|-Array.EmptyInternalEnumerator<SqlInt64>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2197318 Offset: 0x2197318 VA: 0x2197318
	|-Array.EmptyInternalEnumerator<SqlMoney>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x21974F0 Offset: 0x21974F0 VA: 0x21974F0
	|-Array.EmptyInternalEnumerator<SqlSingle>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x21976C0 Offset: 0x21976C0 VA: 0x21976C0
	|-Array.EmptyInternalEnumerator<SqlString>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x21978A0 Offset: 0x21978A0 VA: 0x21978A0
	|-Array.EmptyInternalEnumerator<DateTime>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2197A70 Offset: 0x2197A70 VA: 0x2197A70
	|-Array.EmptyInternalEnumerator<DateTimeOffset>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2197C48 Offset: 0x2197C48 VA: 0x2197C48
	|-Array.EmptyInternalEnumerator<Decimal>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2197E20 Offset: 0x2197E20 VA: 0x2197E20
	|-Array.EmptyInternalEnumerator<double>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2197FF0 Offset: 0x2197FF0 VA: 0x2197FF0
	|-Array.EmptyInternalEnumerator<BindingRestrictions.TestBuilder.AndNode>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x21981C8 Offset: 0x21981C8 VA: 0x21981C8
	|-Array.EmptyInternalEnumerator<CalendricalCalculationsHelper.EphemerisCorrectionAlgorithmMap>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2198398 Offset: 0x2198398 VA: 0x2198398
	|-Array.EmptyInternalEnumerator<InternalCodePageDataItem>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2198570 Offset: 0x2198570 VA: 0x2198570
	|-Array.EmptyInternalEnumerator<InternalEncodingDataItem>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2198748 Offset: 0x2198748 VA: 0x2198748
	|-Array.EmptyInternalEnumerator<TimeSpanParse.TimeSpanToken>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2198930 Offset: 0x2198930 VA: 0x2198930
	|-Array.EmptyInternalEnumerator<UmAlQuraCalendar.DateMapping>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2198B08 Offset: 0x2198B08 VA: 0x2198B08
	|-Array.EmptyInternalEnumerator<Guid>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2198CE0 Offset: 0x2198CE0 VA: 0x2198CE0
	|-Array.EmptyInternalEnumerator<ZipGenericExtraField>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2198EB8 Offset: 0x2198EB8 VA: 0x2198EB8
	|-Array.EmptyInternalEnumerator<short>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2199088 Offset: 0x2199088 VA: 0x2199088
	|-Array.EmptyInternalEnumerator<int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2199258 Offset: 0x2199258 VA: 0x2199258
	|-Array.EmptyInternalEnumerator<Int32Enum>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2199428 Offset: 0x2199428 VA: 0x2199428
	|-Array.EmptyInternalEnumerator<long>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x21995F8 Offset: 0x21995F8 VA: 0x21995F8
	|-Array.EmptyInternalEnumerator<IntPtr>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x21997C8 Offset: 0x21997C8 VA: 0x21997C8
	|-Array.EmptyInternalEnumerator<InterpretedFrameInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x21999A0 Offset: 0x21999A0 VA: 0x21999A0
	|-Array.EmptyInternalEnumerator<LocalDefinition>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2199B78 Offset: 0x2199B78 VA: 0x2199B78
	|-Array.EmptyInternalEnumerator<RuntimeLabel>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2199D54 Offset: 0x2199D54 VA: 0x2199D54
	|-Array.EmptyInternalEnumerator<Set.Slot<LeagueWeekNumInfo>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2199F2C Offset: 0x2199F2C VA: 0x2199F2C
	|-Array.EmptyInternalEnumerator<Set.Slot<char>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219A108 Offset: 0x219A108 VA: 0x219A108
	|-Array.EmptyInternalEnumerator<Set.Slot<int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219A2E4 Offset: 0x219A2E4 VA: 0x219A2E4
	|-Array.EmptyInternalEnumerator<Set.Slot<object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219A4CC Offset: 0x219A4CC VA: 0x219A4CC
	|-Array.EmptyInternalEnumerator<CookieTokenizer.RecognizedAttribute>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219A6A4 Offset: 0x219A6A4 VA: 0x219A6A4
	|-Array.EmptyInternalEnumerator<HeaderVariantInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219A87C Offset: 0x219A87C VA: 0x219A87C
	|-Array.EmptyInternalEnumerator<Socket.WSABUF>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219AA54 Offset: 0x219AA54 VA: 0x219AA54
	|-Array.EmptyInternalEnumerator<BigInteger>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219AC2C Offset: 0x219AC2C VA: 0x219AC2C
	|-Array.EmptyInternalEnumerator<object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219ADBC Offset: 0x219ADBC VA: 0x219ADBC
	|-Array.EmptyInternalEnumerator<ParameterizedStrings.FormatParam>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219AF94 Offset: 0x219AF94 VA: 0x219AF94
	|-Array.EmptyInternalEnumerator<CustomAttributeNamedArgument>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219B17C Offset: 0x219B17C VA: 0x219B17C
	|-Array.EmptyInternalEnumerator<CustomAttributeTypedArgument>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219B354 Offset: 0x219B354 VA: 0x219B354
	|-Array.EmptyInternalEnumerator<ParameterModifier>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219B524 Offset: 0x219B524 VA: 0x219B524
	|-Array.EmptyInternalEnumerator<ResourceLocator>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219B6FC Offset: 0x219B6FC VA: 0x219B6FC
	|-Array.EmptyInternalEnumerator<Ephemeron>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219B8D4 Offset: 0x219B8D4 VA: 0x219B8D4
	|-Array.EmptyInternalEnumerator<GCHandle>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219BAA4 Offset: 0x219BAA4 VA: 0x219BAA4
	|-Array.EmptyInternalEnumerator<HandleRef>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219BC7C Offset: 0x219BC7C VA: 0x219BC7C
	|-Array.EmptyInternalEnumerator<sbyte>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219BE4C Offset: 0x219BE4C VA: 0x219BE4C
	|-Array.EmptyInternalEnumerator<X509ChainStatus>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219C024 Offset: 0x219C024 VA: 0x219C024
	|-Array.EmptyInternalEnumerator<float>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219C1F4 Offset: 0x219C1F4 VA: 0x219C1F4
	|-Array.EmptyInternalEnumerator<RegexCharClass.LowerCaseMapping>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219C3D0 Offset: 0x219C3D0 VA: 0x219C3D0
	|-Array.EmptyInternalEnumerator<CancellationTokenRegistration>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219C5B8 Offset: 0x219C5B8 VA: 0x219C5B8
	|-Array.EmptyInternalEnumerator<TimeSpan>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219C788 Offset: 0x219C788 VA: 0x219C788
	|-Array.EmptyInternalEnumerator<ushort>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219C958 Offset: 0x219C958 VA: 0x219C958
	|-Array.EmptyInternalEnumerator<UInt16Enum>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219CB28 Offset: 0x219CB28 VA: 0x219CB28
	|-Array.EmptyInternalEnumerator<uint>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219CCF8 Offset: 0x219CCF8 VA: 0x219CCF8
	|-Array.EmptyInternalEnumerator<UInt32Enum>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219CEC8 Offset: 0x219CEC8 VA: 0x219CEC8
	|-Array.EmptyInternalEnumerator<ulong>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219D098 Offset: 0x219D098 VA: 0x219D098
	|-Array.EmptyInternalEnumerator<ValueTuple<int, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219D270 Offset: 0x219D270 VA: 0x219D270
	|-Array.EmptyInternalEnumerator<ValueTuple<object, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219D448 Offset: 0x219D448 VA: 0x219D448
	|-Array.EmptyInternalEnumerator<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219D630 Offset: 0x219D630 VA: 0x219D630
	|-Array.EmptyInternalEnumerator<ValueTuple<float, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219D808 Offset: 0x219D808 VA: 0x219D808
	|-Array.EmptyInternalEnumerator<XHashtable.XHashtableState.Entry<object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219D9E0 Offset: 0x219D9E0 VA: 0x219D9E0
	|-Array.EmptyInternalEnumerator<FacetsChecker.FacetsCompiler.Map>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219DBB8 Offset: 0x219DBB8 VA: 0x219DBB8
	|-Array.EmptyInternalEnumerator<RangePositionInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219DD90 Offset: 0x219DD90 VA: 0x219DD90
	|-Array.EmptyInternalEnumerator<SequenceNode.SequenceConstructPosContext>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219DF7C Offset: 0x219DF7C VA: 0x219DF7C
	|-Array.EmptyInternalEnumerator<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219E154 Offset: 0x219E154 VA: 0x219E154
	|-Array.EmptyInternalEnumerator<XmlEventCache.XmlEvent>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219E340 Offset: 0x219E340 VA: 0x219E340
	|-Array.EmptyInternalEnumerator<XmlNamespaceManager.NamespaceDeclaration>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219E528 Offset: 0x219E528 VA: 0x219E528
	|-Array.EmptyInternalEnumerator<XmlNodeReaderNavigator.VirtualAttribute>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219E700 Offset: 0x219E700 VA: 0x219E700
	|-Array.EmptyInternalEnumerator<XmlSqlBinaryReader.AttrInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219E8E8 Offset: 0x219E8E8 VA: 0x219E8E8
	|-Array.EmptyInternalEnumerator<XmlSqlBinaryReader.ElemInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219EAD0 Offset: 0x219EAD0 VA: 0x219EAD0
	|-Array.EmptyInternalEnumerator<XmlSqlBinaryReader.QName>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219ECB8 Offset: 0x219ECB8 VA: 0x219ECB8
	|-Array.EmptyInternalEnumerator<XmlTextReaderImpl.ParsingState>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219EEA0 Offset: 0x219EEA0 VA: 0x219EEA0
	|-Array.EmptyInternalEnumerator<XmlTextWriter.Namespace>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219F088 Offset: 0x219F088 VA: 0x219F088
	|-Array.EmptyInternalEnumerator<XmlTextWriter.TagInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219F27C Offset: 0x219F27C VA: 0x219F27C
	|-Array.EmptyInternalEnumerator<XmlWellFormedWriter.AttrName>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219F45C Offset: 0x219F45C VA: 0x219F45C
	|-Array.EmptyInternalEnumerator<XmlWellFormedWriter.ElementScope>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219F644 Offset: 0x219F644 VA: 0x219F644
	|-Array.EmptyInternalEnumerator<XmlWellFormedWriter.Namespace>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x219F82C Offset: 0x219F82C VA: 0x219F82C
	|-Array.EmptyInternalEnumerator<MaterialReference>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19DC5BC Offset: 0x19DC5BC VA: 0x19DC5BC
	|-Array.EmptyInternalEnumerator<RichTextTagAttribute>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19DC7A4 Offset: 0x19DC7A4 VA: 0x19DC7A4
	|-Array.EmptyInternalEnumerator<TexturePacker.SpriteData>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19DC98C Offset: 0x19DC98C VA: 0x19DC98C
	|-Array.EmptyInternalEnumerator<TMP_CharacterInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19DCB74 Offset: 0x19DCB74 VA: 0x19DCB74
	|-Array.EmptyInternalEnumerator<TMP_FontWeightPair>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19DCD4C Offset: 0x19DCD4C VA: 0x19DCD4C
	|-Array.EmptyInternalEnumerator<TMP_LineInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19DCF34 Offset: 0x19DCF34 VA: 0x19DCF34
	|-Array.EmptyInternalEnumerator<TMP_LinkInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19DD120 Offset: 0x19DD120 VA: 0x19DD120
	|-Array.EmptyInternalEnumerator<TMP_MeshInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19DD308 Offset: 0x19DD308 VA: 0x19DD308
	|-Array.EmptyInternalEnumerator<TMP_PageInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19DD4F0 Offset: 0x19DD4F0 VA: 0x19DD4F0
	|-Array.EmptyInternalEnumerator<TMP_Text.UnicodeChar>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19DD6CC Offset: 0x19DD6CC VA: 0x19DD6CC
	|-Array.EmptyInternalEnumerator<TMP_WordInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19DD8B4 Offset: 0x19DD8B4 VA: 0x19DD8B4
	|-Array.EmptyInternalEnumerator<MoreButton.PopupMenuItem>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19DDA8C Offset: 0x19DDA8C VA: 0x19DDA8C
	|-Array.EmptyInternalEnumerator<Settings.NotificationProfile>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19DDC74 Offset: 0x19DDC74 VA: 0x19DDC74
	|-Array.EmptyInternalEnumerator<AnimatorClipInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19DDE44 Offset: 0x19DDE44 VA: 0x19DDE44
	|-Array.EmptyInternalEnumerator<BeforeRenderHelper.OrderBlock>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19DE01C Offset: 0x19DE01C VA: 0x19DE01C
	|-Array.EmptyInternalEnumerator<BoneWeight>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19DE1FC Offset: 0x19DE1FC VA: 0x19DE1FC
	|-Array.EmptyInternalEnumerator<BoundingSphere>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19DE3D8 Offset: 0x19DE3D8 VA: 0x19DE3D8
	|-Array.EmptyInternalEnumerator<Color32>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19DE5A8 Offset: 0x19DE5A8 VA: 0x19DE5A8
	|-Array.EmptyInternalEnumerator<Color>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19DE784 Offset: 0x19DE784 VA: 0x19DE784
	|-Array.EmptyInternalEnumerator<CombineInstance>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19DE96C Offset: 0x19DE96C VA: 0x19DE96C
	|-Array.EmptyInternalEnumerator<ContactPoint2D>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19DEB60 Offset: 0x19DEB60 VA: 0x19DEB60
	|-Array.EmptyInternalEnumerator<ContactPoint>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19DED4C Offset: 0x19DED4C VA: 0x19DED4C
	|-Array.EmptyInternalEnumerator<RaycastResult>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19DEF34 Offset: 0x19DEF34 VA: 0x19DEF34
	|-Array.EmptyInternalEnumerator<LightDataGI>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19DF11C Offset: 0x19DF11C VA: 0x19DF11C
	|-Array.EmptyInternalEnumerator<RenderGraphMutableResource>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19DF2F8 Offset: 0x19DF2F8 VA: 0x19DF2F8
	|-Array.EmptyInternalEnumerator<RenderGraphResource>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19DF4C8 Offset: 0x19DF4C8 VA: 0x19DF4C8
	|-Array.EmptyInternalEnumerator<RenderGraphResourceRegistry.RendererListResource>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19DF6B0 Offset: 0x19DF6B0 VA: 0x19DF6B0
	|-Array.EmptyInternalEnumerator<RenderGraphResourceRegistry.TextureResource>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19DF898 Offset: 0x19DF898 VA: 0x19DF898
	|-Array.EmptyInternalEnumerator<ContourVertex>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19DFA80 Offset: 0x19DFA80 VA: 0x19DFA80
	|-Array.EmptyInternalEnumerator<Light2DBlendStyle>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19DFC6C Offset: 0x19DFC6C VA: 0x19DFC6C
	|-Array.EmptyInternalEnumerator<ShadowUtility.Edge>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19DFE54 Offset: 0x19DFE54 VA: 0x19DFE54
	|-Array.EmptyInternalEnumerator<TerrainUtility.TerrainMap.TileCoord>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E0024 Offset: 0x19E0024 VA: 0x19E0024
	|-Array.EmptyInternalEnumerator<GradientAlphaKey>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E01F4 Offset: 0x19E01F4 VA: 0x19E01F4
	|-Array.EmptyInternalEnumerator<GradientColorKey>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E03DC Offset: 0x19E03DC VA: 0x19E03DC
	|-Array.EmptyInternalEnumerator<Keyframe>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E05C4 Offset: 0x19E05C4 VA: 0x19E05C4
	|-Array.EmptyInternalEnumerator<LayerMask>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E0794 Offset: 0x19E0794 VA: 0x19E0794
	|-Array.EmptyInternalEnumerator<PlayerLoopSystem>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E0980 Offset: 0x19E0980 VA: 0x19E0980
	|-Array.EmptyInternalEnumerator<Matrix4x4>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E0B68 Offset: 0x19E0B68 VA: 0x19E0B68
	|-Array.EmptyInternalEnumerator<ParticleSystem.Particle>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E0D50 Offset: 0x19E0D50 VA: 0x19E0D50
	|-Array.EmptyInternalEnumerator<Plane>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E0F2C Offset: 0x19E0F2C VA: 0x19E0F2C
	|-Array.EmptyInternalEnumerator<Playable>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E1104 Offset: 0x19E1104 VA: 0x19E1104
	|-Array.EmptyInternalEnumerator<PlayableBinding>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E12E4 Offset: 0x19E12E4 VA: 0x19E12E4
	|-Array.EmptyInternalEnumerator<Quaternion>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E14C0 Offset: 0x19E14C0 VA: 0x19E14C0
	|-Array.EmptyInternalEnumerator<RaycastHit2D>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E16AC Offset: 0x19E16AC VA: 0x19E16AC
	|-Array.EmptyInternalEnumerator<RaycastHit>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E1894 Offset: 0x19E1894 VA: 0x19E1894
	|-Array.EmptyInternalEnumerator<BatchVisibility>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E1A70 Offset: 0x19E1A70 VA: 0x19E1A70
	|-Array.EmptyInternalEnumerator<RenderTargetIdentifier>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E1C5C Offset: 0x19E1C5C VA: 0x19E1C5C
	|-Array.EmptyInternalEnumerator<ShaderKeyword>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E1E2C Offset: 0x19E1E2C VA: 0x19E1E2C
	|-Array.EmptyInternalEnumerator<ShaderTagId>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E1FFC Offset: 0x19E1FFC VA: 0x19E1FFC
	|-Array.EmptyInternalEnumerator<RenderTargetHandle>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E21CC Offset: 0x19E21CC VA: 0x19E21CC
	|-Array.EmptyInternalEnumerator<ShaderInput.LightData>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E23B4 Offset: 0x19E23B4 VA: 0x19E23B4
	|-Array.EmptyInternalEnumerator<ShaderInput.ShadowData>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E259C Offset: 0x19E259C VA: 0x19E259C
	|-Array.EmptyInternalEnumerator<ShadowSliceData>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E2784 Offset: 0x19E2784 VA: 0x19E2784
	|-Array.EmptyInternalEnumerator<VisibleLight>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E296C Offset: 0x19E296C VA: 0x19E296C
	|-Array.EmptyInternalEnumerator<SendMouseEvents.HitInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E2B44 Offset: 0x19E2B44 VA: 0x19E2B44
	|-Array.EmptyInternalEnumerator<SortingLayer>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E2D14 Offset: 0x19E2D14 VA: 0x19E2D14
	|-Array.EmptyInternalEnumerator<GlyphRect>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E2EEC Offset: 0x19E2EEC VA: 0x19E2EEC
	|-Array.EmptyInternalEnumerator<GlyphMarshallingStruct>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E30D4 Offset: 0x19E30D4 VA: 0x19E30D4
	|-Array.EmptyInternalEnumerator<GlyphPairAdjustmentRecord>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E32BC Offset: 0x19E32BC VA: 0x19E32BC
	|-Array.EmptyInternalEnumerator<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E34A8 Offset: 0x19E34A8 VA: 0x19E34A8
	|-Array.EmptyInternalEnumerator<IntervalTreeNode>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E3690 Offset: 0x19E3690 VA: 0x19E3690
	|-Array.EmptyInternalEnumerator<IntervalTree.Entry<object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E3878 Offset: 0x19E3878 VA: 0x19E3878
	|-Array.EmptyInternalEnumerator<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E3A60 Offset: 0x19E3A60 VA: 0x19E3A60
	|-Array.EmptyInternalEnumerator<Touch>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E3C48 Offset: 0x19E3C48 VA: 0x19E3C48
	|-Array.EmptyInternalEnumerator<ColorBlock>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E3E30 Offset: 0x19E3E30 VA: 0x19E3E30
	|-Array.EmptyInternalEnumerator<Navigation>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E401C Offset: 0x19E401C VA: 0x19E401C
	|-Array.EmptyInternalEnumerator<SpriteState>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E41FC Offset: 0x19E41FC VA: 0x19E41FC
	|-Array.EmptyInternalEnumerator<UICharInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E43D8 Offset: 0x19E43D8 VA: 0x19E43D8
	|-Array.EmptyInternalEnumerator<UILineInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E45B0 Offset: 0x19E45B0 VA: 0x19E45B0
	|-Array.EmptyInternalEnumerator<UIVertex>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E4798 Offset: 0x19E4798 VA: 0x19E4798
	|-Array.EmptyInternalEnumerator<UnitySynchronizationContext.WorkRequest>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E4980 Offset: 0x19E4980 VA: 0x19E4980
	|-Array.EmptyInternalEnumerator<Vector2>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E4B50 Offset: 0x19E4B50 VA: 0x19E4B50
	|-Array.EmptyInternalEnumerator<Vector2Int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E4D20 Offset: 0x19E4D20 VA: 0x19E4D20
	|-Array.EmptyInternalEnumerator<Vector3>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E4EFC Offset: 0x19E4EFC VA: 0x19E4EFC
	|-Array.EmptyInternalEnumerator<Vector3Int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E50D8 Offset: 0x19E50D8 VA: 0x19E50D8
	|-Array.EmptyInternalEnumerator<Vector4>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E52B4 Offset: 0x19E52B4 VA: 0x19E52B4
	|-Array.EmptyInternalEnumerator<jvalue>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x19E5484 Offset: 0x19E5484 VA: 0x19E5484
	|-Array.EmptyInternalEnumerator<paragraph>.System.Collections.IEnumerator.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23FAA2C Offset: 0x23FAA2C VA: 0x23FAA2C
	|-Array.EmptyInternalEnumerator<BidStackData>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FAC04 Offset: 0x23FAC04 VA: 0x23FAC04
	|-Array.EmptyInternalEnumerator<ButtonInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FADEC Offset: 0x23FADEC VA: 0x23FADEC
	|-Array.EmptyInternalEnumerator<CandleChartData.CandleValue>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FAFC4 Offset: 0x23FAFC4 VA: 0x23FAFC4
	|-Array.EmptyInternalEnumerator<ChartSparseDataSource.KeyElement>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FB194 Offset: 0x23FB194 VA: 0x23FB194
	|-Array.EmptyInternalEnumerator<ChartItemIndex>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FB36C Offset: 0x23FB36C VA: 0x23FB36C
	|-Array.EmptyInternalEnumerator<DoubleVector2>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FB548 Offset: 0x23FB548 VA: 0x23FB548
	|-Array.EmptyInternalEnumerator<DoubleVector3>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FB730 Offset: 0x23FB730 VA: 0x23FB730
	|-Array.EmptyInternalEnumerator<MixedSeriesGenericValue>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FB900 Offset: 0x23FB900 VA: 0x23FB900
	|-Array.EmptyInternalEnumerator<ChosenLeague.ClubValue>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FBAD8 Offset: 0x23FBAD8 VA: 0x23FBAD8
	|-Array.EmptyInternalEnumerator<CameraState.CustomBlendable>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FBCB8 Offset: 0x23FBCB8 VA: 0x23FBCB8
	|-Array.EmptyInternalEnumerator<CinemachineBlendListCamera.Instruction>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FBE98 Offset: 0x23FBE98 VA: 0x23FBE98
	|-Array.EmptyInternalEnumerator<CinemachineBlenderSettings.CustomBlend>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FC068 Offset: 0x23FC068 VA: 0x23FC068
	|-Array.EmptyInternalEnumerator<CinemachineClearShot.Pair>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FC238 Offset: 0x23FC238 VA: 0x23FC238
	|-Array.EmptyInternalEnumerator<CinemachineFreeLook.Orbit>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FC420 Offset: 0x23FC420 VA: 0x23FC420
	|-Array.EmptyInternalEnumerator<CinemachinePath.Waypoint>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FC5FC Offset: 0x23FC5FC VA: 0x23FC5FC
	|-Array.EmptyInternalEnumerator<CinemachineSmoothPath.Waypoint>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FC7CC Offset: 0x23FC7CC VA: 0x23FC7CC
	|-Array.EmptyInternalEnumerator<CinemachineStateDrivenCamera.HashPair>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FC9B4 Offset: 0x23FC9B4 VA: 0x23FC9B4
	|-Array.EmptyInternalEnumerator<CinemachineStateDrivenCamera.Instruction>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FCB84 Offset: 0x23FCB84 VA: 0x23FCB84
	|-Array.EmptyInternalEnumerator<CinemachineStateDrivenCamera.ParentHash>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FCD5C Offset: 0x23FCD5C VA: 0x23FCD5C
	|-Array.EmptyInternalEnumerator<CinemachineTargetGroup.Target>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FCF48 Offset: 0x23FCF48 VA: 0x23FCF48
	|-Array.EmptyInternalEnumerator<NoiseSettings.TransformNoiseParams>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FD130 Offset: 0x23FD130 VA: 0x23FD130
	|-Array.EmptyInternalEnumerator<HeadingTracker.Item>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FD300 Offset: 0x23FD300 VA: 0x23FD300
	|-Array.EmptyInternalEnumerator<CompStatsInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FD4D8 Offset: 0x23FD4D8 VA: 0x23FD4D8
	|-Array.EmptyInternalEnumerator<CupTeamsInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FD6B0 Offset: 0x23FD6B0 VA: 0x23FD6B0
	|-Array.EmptyInternalEnumerator<CupWeekNumInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FD898 Offset: 0x23FD898 VA: 0x23FD898
	|-Array.EmptyInternalEnumerator<ES2Header>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FDA84 Offset: 0x23FDA84 VA: 0x23FDA84
	|-Array.EmptyInternalEnumerator<ES2Tag>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FDC6C Offset: 0x23FDC6C VA: 0x23FDC6C
	|-Array.EmptyInternalEnumerator<FacilityBuilding.Paths>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FDE54 Offset: 0x23FDE54 VA: 0x23FDE54
	|-Array.EmptyInternalEnumerator<GifFrames.Frame>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FE02C Offset: 0x23FE02C VA: 0x23FE02C
	|-Array.EmptyInternalEnumerator<GifFrames.TextureColors>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FE214 Offset: 0x23FE214 VA: 0x23FE214
	|-Array.EmptyInternalEnumerator<GifImageDesc>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FE3F0 Offset: 0x23FE3F0 VA: 0x23FE3F0
	|-Array.EmptyInternalEnumerator<GraphPreset.BarChartColour>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FE5CC Offset: 0x23FE5CC VA: 0x23FE5CC
	|-Array.EmptyInternalEnumerator<GraphPreset.LineGraphColour>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FE7A8 Offset: 0x23FE7A8 VA: 0x23FE7A8
	|-Array.EmptyInternalEnumerator<GraphPreset.PieChartColour>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FE984 Offset: 0x23FE984 VA: 0x23FE984
	|-Array.EmptyInternalEnumerator<GraphPreset.RadarChartColour>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FEB6C Offset: 0x23FEB6C VA: 0x23FEB6C
	|-Array.EmptyInternalEnumerator<GraphVisualData.LineGraphData>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FED3C Offset: 0x23FED3C VA: 0x23FED3C
	|-Array.EmptyInternalEnumerator<LeagueWeekNumInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FEF1C Offset: 0x23FEF1C VA: 0x23FEF1C
	|-Array.EmptyInternalEnumerator<XPathNode>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FF0F4 Offset: 0x23FF0F4 VA: 0x23FF0F4
	|-Array.EmptyInternalEnumerator<XPathNodeRef>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FF2DC Offset: 0x23FF2DC VA: 0x23FF2DC
	|-Array.EmptyInternalEnumerator<ArgumentObject>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FF4B4 Offset: 0x23FF4B4 VA: 0x23FF4B4
	|-Array.EmptyInternalEnumerator<BSYMMGR.TypeArrayKey>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FF684 Offset: 0x23FF684 VA: 0x23FF684
	|-Array.EmptyInternalEnumerator<ConstVal>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FF85C Offset: 0x23FF85C VA: 0x23FF85C
	|-Array.EmptyInternalEnumerator<KeyPair<object, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FFA44 Offset: 0x23FFA44 VA: 0x23FFA44
	|-Array.EmptyInternalEnumerator<CodePointIndexer.TableRange>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FFC2C Offset: 0x23FFC2C VA: 0x23FFC2C
	|-Array.EmptyInternalEnumerator<JsonPosition>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FFE04 Offset: 0x23FFE04 VA: 0x23FFE04
	|-Array.EmptyInternalEnumerator<StructMultiKey<object, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x23FFFE4 Offset: 0x23FFFE4 VA: 0x23FFFE4
	|-Array.EmptyInternalEnumerator<Aabb>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x24001CC Offset: 0x24001CC VA: 0x24001CC
	|-Array.EmptyInternalEnumerator<AffineTransform>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x24003B4 Offset: 0x24003B4 VA: 0x24003B4
	|-Array.EmptyInternalEnumerator<BIHNode>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2400594 Offset: 0x2400594 VA: 0x2400594
	|-Array.EmptyInternalEnumerator<CellSpan>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x240077C Offset: 0x240077C VA: 0x240077C
	|-Array.EmptyInternalEnumerator<ColliderRigidbody>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2400964 Offset: 0x2400964 VA: 0x2400964
	|-Array.EmptyInternalEnumerator<ColliderShape>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2400B44 Offset: 0x2400B44 VA: 0x2400B44
	|-Array.EmptyInternalEnumerator<CollisionMaterial>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2400D2C Offset: 0x2400D2C VA: 0x2400D2C
	|-Array.EmptyInternalEnumerator<DFNode>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2400EFC Offset: 0x2400EFC VA: 0x2400EFC
	|-Array.EmptyInternalEnumerator<DistanceFieldHeader>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x24010E8 Offset: 0x24010E8 VA: 0x24010E8
	|-Array.EmptyInternalEnumerator<Edge>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x24012D0 Offset: 0x24012D0 VA: 0x24012D0
	|-Array.EmptyInternalEnumerator<EdgeMeshHeader>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x24014A0 Offset: 0x24014A0 VA: 0x24014A0
	|-Array.EmptyInternalEnumerator<HalfEdgeMesh.Face>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2401688 Offset: 0x2401688 VA: 0x2401688
	|-Array.EmptyInternalEnumerator<HalfEdgeMesh.HalfEdge>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2401870 Offset: 0x2401870 VA: 0x2401870
	|-Array.EmptyInternalEnumerator<HalfEdgeMesh.Vertex>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2401A40 Offset: 0x2401A40 VA: 0x2401A40
	|-Array.EmptyInternalEnumerator<HeightFieldHeader>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2401C18 Offset: 0x2401C18 VA: 0x2401C18
	|-Array.EmptyInternalEnumerator<StructuralConstraint>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2401E00 Offset: 0x2401E00 VA: 0x2401E00
	|-Array.EmptyInternalEnumerator<Triangle>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2401FE8 Offset: 0x2401FE8 VA: 0x2401FE8
	|-Array.EmptyInternalEnumerator<TriangleMeshHeader>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x24021C0 Offset: 0x24021C0 VA: 0x24021C0
	|-Array.EmptyInternalEnumerator<VInt4>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x24023A8 Offset: 0x24023A8 VA: 0x24023A8
	|-Array.EmptyInternalEnumerator<Oni.Contact>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2402588 Offset: 0x2402588 VA: 0x2402588
	|-Array.EmptyInternalEnumerator<Oni.ProfileInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2402768 Offset: 0x2402768 VA: 0x2402768
	|-Array.EmptyInternalEnumerator<PlayerConcernDebug.ClubConcernCount>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2402950 Offset: 0x2402950 VA: 0x2402950
	|-Array.EmptyInternalEnumerator<AnimationWarping.Warp>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2402B3C Offset: 0x2402B3C VA: 0x2402B3C
	|-Array.EmptyInternalEnumerator<GrounderQuadruped.Foot>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2402D24 Offset: 0x2402D24 VA: 0x2402D24
	|-Array.EmptyInternalEnumerator<IKSolverLimb.AxisDirection>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2402EFC Offset: 0x2402EFC VA: 0x2402EFC
	|-Array.EmptyInternalEnumerator<RuntimeErrorHandler.Log>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x24030DC Offset: 0x24030DC VA: 0x24030DC
	|-Array.EmptyInternalEnumerator<SQLiteConnection.IndexInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x24032B4 Offset: 0x24032B4 VA: 0x24032B4
	|-Array.EmptyInternalEnumerator<SQLiteConnection.IndexedColumn>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x240348C Offset: 0x240348C VA: 0x240348C
	|-Array.EmptyInternalEnumerator<ArraySegment<byte>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2403660 Offset: 0x2403660 VA: 0x2403660
	|-Array.EmptyInternalEnumerator<bool>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2403830 Offset: 0x2403830 VA: 0x2403830
	|-Array.EmptyInternalEnumerator<byte>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2403A00 Offset: 0x2403A00 VA: 0x2403A00
	|-Array.EmptyInternalEnumerator<ByteEnum>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2403BD0 Offset: 0x2403BD0 VA: 0x2403BD0
	|-Array.EmptyInternalEnumerator<char>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2403DA8 Offset: 0x2403DA8 VA: 0x2403DA8
	|-Array.EmptyInternalEnumerator<DictionaryEntry>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2403F88 Offset: 0x2403F88 VA: 0x2403F88
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<ChartSparseDataSource.KeyElement, double>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2404170 Offset: 0x2404170 VA: 0x2404170
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<ChartItemIndex, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2404358 Offset: 0x2404358 VA: 0x2404358
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<DoubleVector3, KeyValuePair<object, object>>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2404540 Offset: 0x2404540 VA: 0x2404540
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<CompStatsInfo, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x240472C Offset: 0x240472C VA: 0x240472C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<XPathNodeRef, XPathNodeRef>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x240490C Offset: 0x240490C VA: 0x240490C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<BSYMMGR.TypeArrayKey, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2404AEC Offset: 0x2404AEC VA: 0x2404AEC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<KeyPair<object, object>, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2404CCC Offset: 0x2404CCC VA: 0x2404CCC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, CupWeekNumInfo>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2404EA8 Offset: 0x2404EA8 VA: 0x2404EA8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, bool>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2405084 Offset: 0x2405084 VA: 0x2405084
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, byte>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x240525C Offset: 0x240525C VA: 0x240525C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2405444 Offset: 0x2405444 VA: 0x2405444
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x240561C Offset: 0x240561C VA: 0x240561C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, float>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x24057FC Offset: 0x24057FC VA: 0x24057FC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<KeyValuePair<object, object>, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x24059E4 Offset: 0x24059E4 VA: 0x24059E4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<DateTime, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2405BCC Offset: 0x2405BCC VA: 0x2405BCC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<double, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2405DAC Offset: 0x2405DAC VA: 0x2405DAC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Guid, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2405F88 Offset: 0x2405F88 VA: 0x2405F88
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, byte>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2406170 Offset: 0x2406170 VA: 0x2406170
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, DateTime>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2406358 Offset: 0x2406358 VA: 0x2406358
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, double>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2406534 Offset: 0x2406534 VA: 0x2406534
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, short>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x240671C Offset: 0x240671C VA: 0x240671C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x24068F4 Offset: 0x24068F4 VA: 0x24068F4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, float>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2406ACC Offset: 0x2406ACC VA: 0x2406ACC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, bool>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2406CA4 Offset: 0x2406CA4 VA: 0x2406CA4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, byte>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2406E7C Offset: 0x2406E7C VA: 0x2406E7C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, char>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x240705C Offset: 0x240705C VA: 0x240705C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, KeyValuePair<object, float>>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2407244 Offset: 0x2407244 VA: 0x2407244
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, DateTime>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x240742C Offset: 0x240742C VA: 0x240742C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, double>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2407604 Offset: 0x2407604 VA: 0x2407604
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, short>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x24077DC Offset: 0x24077DC VA: 0x24077DC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x24079B4 Offset: 0x24079B4 VA: 0x24079B4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, Int32Enum>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2407B9C Offset: 0x2407B9C VA: 0x2407B9C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, long>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2407D84 Offset: 0x2407D84 VA: 0x2407D84
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, IntPtr>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2407F6C Offset: 0x2407F6C VA: 0x2407F6C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2408144 Offset: 0x2408144 VA: 0x2408144
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, float>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x240832C Offset: 0x240832C VA: 0x240832C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, Vector3>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2408504 Offset: 0x2408504 VA: 0x2408504
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, bool>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x24086EC Offset: 0x24086EC VA: 0x24086EC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, double>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x24088C4 Offset: 0x24088C4 VA: 0x24088C4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2408A9C Offset: 0x2408A9C VA: 0x2408A9C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, Int32Enum>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2408C84 Offset: 0x2408C84 VA: 0x2408C84
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2408E5C Offset: 0x2408E5C VA: 0x2408E5C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, float>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2409044 Offset: 0x2409044 VA: 0x2409044
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<long, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218924C Offset: 0x218924C VA: 0x218924C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<IntPtr, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2189438 Offset: 0x2189438 VA: 0x2189438
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, ES2Header>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218962C Offset: 0x218962C VA: 0x218962C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, ES2Tag>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218980C Offset: 0x218980C VA: 0x218980C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, XPathNodeRef>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x21899F4 Offset: 0x21899F4 VA: 0x21899F4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, SQLiteConnection.IndexInfo>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2189BDC Offset: 0x2189BDC VA: 0x2189BDC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, bool>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2189DC4 Offset: 0x2189DC4 VA: 0x2189DC4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, byte>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2189FA4 Offset: 0x2189FA4 VA: 0x2189FA4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, Decimal>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218A18C Offset: 0x218A18C VA: 0x218A18C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, double>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218A374 Offset: 0x218A374 VA: 0x218A374
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, short>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218A55C Offset: 0x218A55C VA: 0x218A55C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218A744 Offset: 0x218A744 VA: 0x218A744
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, Int32Enum>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218A92C Offset: 0x218A92C VA: 0x218A92C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218AB0C Offset: 0x218AB0C VA: 0x218AB0C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, ResourceLocator>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218ACF4 Offset: 0x218ACF4 VA: 0x218ACF4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, float>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218AEDC Offset: 0x218AEDC VA: 0x218AEDC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, uint>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218B0C4 Offset: 0x218B0C4 VA: 0x218B0C4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, UInt32Enum>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218B2A4 Offset: 0x218B2A4 VA: 0x218B2A4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, Playable>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218B484 Offset: 0x218B484 VA: 0x218B484
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<HandleRef, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218B65C Offset: 0x218B65C VA: 0x218B65C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<float, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218B834 Offset: 0x218B834 VA: 0x218B834
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<uint, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218BA1C Offset: 0x218BA1C VA: 0x218BA1C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<uint, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218BBFC Offset: 0x218BBFC VA: 0x218BBFC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<ValueTuple<object, int>, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218BDE4 Offset: 0x218BDE4 VA: 0x218BDE4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<TerrainUtility.TerrainMap.TileCoord, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218BFD0 Offset: 0x218BFD0 VA: 0x218BFD0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Vector2Int, HalfEdgeMesh.HalfEdge>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218C1BC Offset: 0x218C1BC VA: 0x218C1BC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Vector3, HalfEdgeMesh.Vertex>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218C39C Offset: 0x218C39C VA: 0x218C39C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Vector3, Vector3>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218C578 Offset: 0x218C578 VA: 0x218C578
	|-Array.EmptyInternalEnumerator<HashSet.Slot<int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218C754 Offset: 0x218C754 VA: 0x218C754
	|-Array.EmptyInternalEnumerator<HashSet.Slot<Int32Enum>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218C92C Offset: 0x218C92C VA: 0x218C92C
	|-Array.EmptyInternalEnumerator<HashSet.Slot<object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218CB14 Offset: 0x218CB14 VA: 0x218CB14
	|-Array.EmptyInternalEnumerator<KeyValuePair<ChartSparseDataSource.KeyElement, double>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218CCEC Offset: 0x218CCEC VA: 0x218CCEC
	|-Array.EmptyInternalEnumerator<KeyValuePair<ChartItemIndex, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218CED8 Offset: 0x218CED8 VA: 0x218CED8
	|-Array.EmptyInternalEnumerator<KeyValuePair<DoubleVector3, KeyValuePair<object, object>>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218D0B0 Offset: 0x218D0B0 VA: 0x218D0B0
	|-Array.EmptyInternalEnumerator<KeyValuePair<CompStatsInfo, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218D290 Offset: 0x218D290 VA: 0x218D290
	|-Array.EmptyInternalEnumerator<KeyValuePair<XPathNodeRef, XPathNodeRef>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218D478 Offset: 0x218D478 VA: 0x218D478
	|-Array.EmptyInternalEnumerator<KeyValuePair<BSYMMGR.TypeArrayKey, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218D660 Offset: 0x218D660 VA: 0x218D660
	|-Array.EmptyInternalEnumerator<KeyValuePair<KeyPair<object, object>, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218D848 Offset: 0x218D848 VA: 0x218D848
	|-Array.EmptyInternalEnumerator<KeyValuePair<StructMultiKey<object, object>, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218DA20 Offset: 0x218DA20 VA: 0x218DA20
	|-Array.EmptyInternalEnumerator<KeyValuePair<bool, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218DC08 Offset: 0x218DC08 VA: 0x218DC08
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, CupWeekNumInfo>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218DDD8 Offset: 0x218DDD8 VA: 0x218DDD8
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, bool>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218DFA8 Offset: 0x218DFA8 VA: 0x218DFA8
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, byte>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218E178 Offset: 0x218E178 VA: 0x218E178
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218E350 Offset: 0x218E350 VA: 0x218E350
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218E520 Offset: 0x218E520 VA: 0x218E520
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, float>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218E708 Offset: 0x218E708 VA: 0x218E708
	|-Array.EmptyInternalEnumerator<KeyValuePair<KeyValuePair<object, object>, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218E8E0 Offset: 0x218E8E0 VA: 0x218E8E0
	|-Array.EmptyInternalEnumerator<KeyValuePair<DateTime, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218EAB8 Offset: 0x218EAB8 VA: 0x218EAB8
	|-Array.EmptyInternalEnumerator<KeyValuePair<DateTime, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218EC90 Offset: 0x218EC90 VA: 0x218EC90
	|-Array.EmptyInternalEnumerator<KeyValuePair<double, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218EE78 Offset: 0x218EE78 VA: 0x218EE78
	|-Array.EmptyInternalEnumerator<KeyValuePair<Guid, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218F048 Offset: 0x218F048 VA: 0x218F048
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, byte>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218F220 Offset: 0x218F220 VA: 0x218F220
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, DateTime>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218F3F8 Offset: 0x218F3F8 VA: 0x218F3F8
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, double>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218F5C8 Offset: 0x218F5C8 VA: 0x218F5C8
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, short>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218F7A0 Offset: 0x218F7A0 VA: 0x218F7A0
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218F970 Offset: 0x218F970 VA: 0x218F970
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, float>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218FB40 Offset: 0x218FB40 VA: 0x218FB40
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, bool>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218FD10 Offset: 0x218FD10 VA: 0x218FD10
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, byte>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x218FEE0 Offset: 0x218FEE0 VA: 0x218FEE0
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, char>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x21900C8 Offset: 0x21900C8 VA: 0x21900C8
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, KeyValuePair<object, float>>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x21902A0 Offset: 0x21902A0 VA: 0x21902A0
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, DateTime>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2190478 Offset: 0x2190478 VA: 0x2190478
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, double>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2190648 Offset: 0x2190648 VA: 0x2190648
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, short>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2190818 Offset: 0x2190818 VA: 0x2190818
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x21909E8 Offset: 0x21909E8 VA: 0x21909E8
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, Int32Enum>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2190BC0 Offset: 0x2190BC0 VA: 0x2190BC0
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, long>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2190D98 Offset: 0x2190D98 VA: 0x2190D98
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, IntPtr>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2190F70 Offset: 0x2190F70 VA: 0x2190F70
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2191140 Offset: 0x2191140 VA: 0x2191140
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, float>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2191318 Offset: 0x2191318 VA: 0x2191318
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, Vector3>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x21914E8 Offset: 0x21914E8 VA: 0x21914E8
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, bool>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x21916C0 Offset: 0x21916C0 VA: 0x21916C0
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, double>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2191890 Offset: 0x2191890 VA: 0x2191890
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2191A60 Offset: 0x2191A60 VA: 0x2191A60
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, Int32Enum>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2191C38 Offset: 0x2191C38 VA: 0x2191C38
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2191E08 Offset: 0x2191E08 VA: 0x2191E08
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, float>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2191FE0 Offset: 0x2191FE0 VA: 0x2191FE0
	|-Array.EmptyInternalEnumerator<KeyValuePair<long, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x21921B8 Offset: 0x21921B8 VA: 0x21921B8
	|-Array.EmptyInternalEnumerator<KeyValuePair<IntPtr, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2192398 Offset: 0x2192398 VA: 0x2192398
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, ES2Header>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2192580 Offset: 0x2192580 VA: 0x2192580
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, ES2Tag>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2192768 Offset: 0x2192768 VA: 0x2192768
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, XPathNodeRef>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2192954 Offset: 0x2192954 VA: 0x2192954
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, SQLiteConnection.IndexInfo>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2192B2C Offset: 0x2192B2C VA: 0x2192B2C
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, bool>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2192D04 Offset: 0x2192D04 VA: 0x2192D04
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, byte>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2192EEC Offset: 0x2192EEC VA: 0x2192EEC
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, Decimal>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x21930C4 Offset: 0x21930C4 VA: 0x21930C4
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, double>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219329C Offset: 0x219329C VA: 0x219329C
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, short>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2193474 Offset: 0x2193474 VA: 0x2193474
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219364C Offset: 0x219364C VA: 0x219364C
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, Int32Enum>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2193824 Offset: 0x2193824 VA: 0x2193824
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2193A0C Offset: 0x2193A0C VA: 0x2193A0C
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, ResourceLocator>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2193BE4 Offset: 0x2193BE4 VA: 0x2193BE4
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, float>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2193DBC Offset: 0x2193DBC VA: 0x2193DBC
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, uint>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2193F94 Offset: 0x2193F94 VA: 0x2193F94
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, UInt32Enum>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219417C Offset: 0x219417C VA: 0x219417C
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, Playable>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2194364 Offset: 0x2194364 VA: 0x2194364
	|-Array.EmptyInternalEnumerator<KeyValuePair<HandleRef, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2194534 Offset: 0x2194534 VA: 0x2194534
	|-Array.EmptyInternalEnumerator<KeyValuePair<float, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2194704 Offset: 0x2194704 VA: 0x2194704
	|-Array.EmptyInternalEnumerator<KeyValuePair<uint, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x21948DC Offset: 0x21948DC VA: 0x21948DC
	|-Array.EmptyInternalEnumerator<KeyValuePair<uint, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2194AC4 Offset: 0x2194AC4 VA: 0x2194AC4
	|-Array.EmptyInternalEnumerator<KeyValuePair<ValueTuple<object, int>, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2194C9C Offset: 0x2194C9C VA: 0x2194C9C
	|-Array.EmptyInternalEnumerator<KeyValuePair<TerrainUtility.TerrainMap.TileCoord, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2194E7C Offset: 0x2194E7C VA: 0x2194E7C
	|-Array.EmptyInternalEnumerator<KeyValuePair<Vector2Int, HalfEdgeMesh.HalfEdge>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219505C Offset: 0x219505C VA: 0x219505C
	|-Array.EmptyInternalEnumerator<KeyValuePair<Vector3, HalfEdgeMesh.Vertex>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2195244 Offset: 0x2195244 VA: 0x2195244
	|-Array.EmptyInternalEnumerator<KeyValuePair<Vector3, Vector3>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219542C Offset: 0x219542C VA: 0x219542C
	|-Array.EmptyInternalEnumerator<Hashtable.bucket>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2195604 Offset: 0x2195604 VA: 0x2195604
	|-Array.EmptyInternalEnumerator<AttributeCollection.AttributeEntry>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x21957DC Offset: 0x21957DC VA: 0x21957DC
	|-Array.EmptyInternalEnumerator<DataError.ColumnError>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x21959B4 Offset: 0x21959B4 VA: 0x21959B4
	|-Array.EmptyInternalEnumerator<ExpressionParser.ReservedWords>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2195B8C Offset: 0x2195B8C VA: 0x2195B8C
	|-Array.EmptyInternalEnumerator<IndexField>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2195D6C Offset: 0x2195D6C VA: 0x2195D6C
	|-Array.EmptyInternalEnumerator<RBTree.Node<int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2195F58 Offset: 0x2195F58 VA: 0x2195F58
	|-Array.EmptyInternalEnumerator<RBTree.Node<object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2196128 Offset: 0x2196128 VA: 0x2196128
	|-Array.EmptyInternalEnumerator<SqlBinary>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x21962F8 Offset: 0x21962F8 VA: 0x21962F8
	|-Array.EmptyInternalEnumerator<SqlBoolean>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x21964C8 Offset: 0x21964C8 VA: 0x21964C8
	|-Array.EmptyInternalEnumerator<SqlByte>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x21966A4 Offset: 0x21966A4 VA: 0x21966A4
	|-Array.EmptyInternalEnumerator<SqlDateTime>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219688C Offset: 0x219688C VA: 0x219688C
	|-Array.EmptyInternalEnumerator<SqlDecimal>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2196A64 Offset: 0x2196A64 VA: 0x2196A64
	|-Array.EmptyInternalEnumerator<SqlDouble>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2196C34 Offset: 0x2196C34 VA: 0x2196C34
	|-Array.EmptyInternalEnumerator<SqlGuid>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2196E04 Offset: 0x2196E04 VA: 0x2196E04
	|-Array.EmptyInternalEnumerator<SqlInt16>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2196FD4 Offset: 0x2196FD4 VA: 0x2196FD4
	|-Array.EmptyInternalEnumerator<SqlInt32>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x21971AC Offset: 0x21971AC VA: 0x21971AC
	|-Array.EmptyInternalEnumerator<SqlInt64>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2197384 Offset: 0x2197384 VA: 0x2197384
	|-Array.EmptyInternalEnumerator<SqlMoney>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2197554 Offset: 0x2197554 VA: 0x2197554
	|-Array.EmptyInternalEnumerator<SqlSingle>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2197734 Offset: 0x2197734 VA: 0x2197734
	|-Array.EmptyInternalEnumerator<SqlString>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2197904 Offset: 0x2197904 VA: 0x2197904
	|-Array.EmptyInternalEnumerator<DateTime>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2197ADC Offset: 0x2197ADC VA: 0x2197ADC
	|-Array.EmptyInternalEnumerator<DateTimeOffset>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2197CB4 Offset: 0x2197CB4 VA: 0x2197CB4
	|-Array.EmptyInternalEnumerator<Decimal>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2197E84 Offset: 0x2197E84 VA: 0x2197E84
	|-Array.EmptyInternalEnumerator<double>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219805C Offset: 0x219805C VA: 0x219805C
	|-Array.EmptyInternalEnumerator<BindingRestrictions.TestBuilder.AndNode>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219822C Offset: 0x219822C VA: 0x219822C
	|-Array.EmptyInternalEnumerator<CalendricalCalculationsHelper.EphemerisCorrectionAlgorithmMap>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2198404 Offset: 0x2198404 VA: 0x2198404
	|-Array.EmptyInternalEnumerator<InternalCodePageDataItem>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x21985DC Offset: 0x21985DC VA: 0x21985DC
	|-Array.EmptyInternalEnumerator<InternalEncodingDataItem>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x21987C4 Offset: 0x21987C4 VA: 0x21987C4
	|-Array.EmptyInternalEnumerator<TimeSpanParse.TimeSpanToken>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219899C Offset: 0x219899C VA: 0x219899C
	|-Array.EmptyInternalEnumerator<UmAlQuraCalendar.DateMapping>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2198B74 Offset: 0x2198B74 VA: 0x2198B74
	|-Array.EmptyInternalEnumerator<Guid>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2198D4C Offset: 0x2198D4C VA: 0x2198D4C
	|-Array.EmptyInternalEnumerator<ZipGenericExtraField>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2198F1C Offset: 0x2198F1C VA: 0x2198F1C
	|-Array.EmptyInternalEnumerator<short>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x21990EC Offset: 0x21990EC VA: 0x21990EC
	|-Array.EmptyInternalEnumerator<int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x21992BC Offset: 0x21992BC VA: 0x21992BC
	|-Array.EmptyInternalEnumerator<Int32Enum>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219948C Offset: 0x219948C VA: 0x219948C
	|-Array.EmptyInternalEnumerator<long>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219965C Offset: 0x219965C VA: 0x219965C
	|-Array.EmptyInternalEnumerator<IntPtr>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2199834 Offset: 0x2199834 VA: 0x2199834
	|-Array.EmptyInternalEnumerator<InterpretedFrameInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2199A0C Offset: 0x2199A0C VA: 0x2199A0C
	|-Array.EmptyInternalEnumerator<LocalDefinition>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2199BE8 Offset: 0x2199BE8 VA: 0x2199BE8
	|-Array.EmptyInternalEnumerator<RuntimeLabel>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2199DC0 Offset: 0x2199DC0 VA: 0x2199DC0
	|-Array.EmptyInternalEnumerator<Set.Slot<LeagueWeekNumInfo>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2199F9C Offset: 0x2199F9C VA: 0x2199F9C
	|-Array.EmptyInternalEnumerator<Set.Slot<char>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219A178 Offset: 0x219A178 VA: 0x219A178
	|-Array.EmptyInternalEnumerator<Set.Slot<int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219A360 Offset: 0x219A360 VA: 0x219A360
	|-Array.EmptyInternalEnumerator<Set.Slot<object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219A538 Offset: 0x219A538 VA: 0x219A538
	|-Array.EmptyInternalEnumerator<CookieTokenizer.RecognizedAttribute>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219A710 Offset: 0x219A710 VA: 0x219A710
	|-Array.EmptyInternalEnumerator<HeaderVariantInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219A8E8 Offset: 0x219A8E8 VA: 0x219A8E8
	|-Array.EmptyInternalEnumerator<Socket.WSABUF>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219AAC0 Offset: 0x219AAC0 VA: 0x219AAC0
	|-Array.EmptyInternalEnumerator<BigInteger>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219AC50 Offset: 0x219AC50 VA: 0x219AC50
	|-Array.EmptyInternalEnumerator<object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219AE28 Offset: 0x219AE28 VA: 0x219AE28
	|-Array.EmptyInternalEnumerator<ParameterizedStrings.FormatParam>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219B010 Offset: 0x219B010 VA: 0x219B010
	|-Array.EmptyInternalEnumerator<CustomAttributeNamedArgument>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219B1E8 Offset: 0x219B1E8 VA: 0x219B1E8
	|-Array.EmptyInternalEnumerator<CustomAttributeTypedArgument>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219B3B8 Offset: 0x219B3B8 VA: 0x219B3B8
	|-Array.EmptyInternalEnumerator<ParameterModifier>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219B590 Offset: 0x219B590 VA: 0x219B590
	|-Array.EmptyInternalEnumerator<ResourceLocator>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219B768 Offset: 0x219B768 VA: 0x219B768
	|-Array.EmptyInternalEnumerator<Ephemeron>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219B938 Offset: 0x219B938 VA: 0x219B938
	|-Array.EmptyInternalEnumerator<GCHandle>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219BB10 Offset: 0x219BB10 VA: 0x219BB10
	|-Array.EmptyInternalEnumerator<HandleRef>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219BCE0 Offset: 0x219BCE0 VA: 0x219BCE0
	|-Array.EmptyInternalEnumerator<sbyte>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219BEB8 Offset: 0x219BEB8 VA: 0x219BEB8
	|-Array.EmptyInternalEnumerator<X509ChainStatus>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219C088 Offset: 0x219C088 VA: 0x219C088
	|-Array.EmptyInternalEnumerator<float>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219C264 Offset: 0x219C264 VA: 0x219C264
	|-Array.EmptyInternalEnumerator<RegexCharClass.LowerCaseMapping>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219C44C Offset: 0x219C44C VA: 0x219C44C
	|-Array.EmptyInternalEnumerator<CancellationTokenRegistration>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219C61C Offset: 0x219C61C VA: 0x219C61C
	|-Array.EmptyInternalEnumerator<TimeSpan>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219C7EC Offset: 0x219C7EC VA: 0x219C7EC
	|-Array.EmptyInternalEnumerator<ushort>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219C9BC Offset: 0x219C9BC VA: 0x219C9BC
	|-Array.EmptyInternalEnumerator<UInt16Enum>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219CB8C Offset: 0x219CB8C VA: 0x219CB8C
	|-Array.EmptyInternalEnumerator<uint>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219CD5C Offset: 0x219CD5C VA: 0x219CD5C
	|-Array.EmptyInternalEnumerator<UInt32Enum>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219CF2C Offset: 0x219CF2C VA: 0x219CF2C
	|-Array.EmptyInternalEnumerator<ulong>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219D104 Offset: 0x219D104 VA: 0x219D104
	|-Array.EmptyInternalEnumerator<ValueTuple<int, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219D2DC Offset: 0x219D2DC VA: 0x219D2DC
	|-Array.EmptyInternalEnumerator<ValueTuple<object, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219D4C4 Offset: 0x219D4C4 VA: 0x219D4C4
	|-Array.EmptyInternalEnumerator<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219D69C Offset: 0x219D69C VA: 0x219D69C
	|-Array.EmptyInternalEnumerator<ValueTuple<float, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219D874 Offset: 0x219D874 VA: 0x219D874
	|-Array.EmptyInternalEnumerator<XHashtable.XHashtableState.Entry<object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219DA4C Offset: 0x219DA4C VA: 0x219DA4C
	|-Array.EmptyInternalEnumerator<FacetsChecker.FacetsCompiler.Map>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219DC24 Offset: 0x219DC24 VA: 0x219DC24
	|-Array.EmptyInternalEnumerator<RangePositionInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219DE10 Offset: 0x219DE10 VA: 0x219DE10
	|-Array.EmptyInternalEnumerator<SequenceNode.SequenceConstructPosContext>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219DFE8 Offset: 0x219DFE8 VA: 0x219DFE8
	|-Array.EmptyInternalEnumerator<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219E1D4 Offset: 0x219E1D4 VA: 0x219E1D4
	|-Array.EmptyInternalEnumerator<XmlEventCache.XmlEvent>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219E3BC Offset: 0x219E3BC VA: 0x219E3BC
	|-Array.EmptyInternalEnumerator<XmlNamespaceManager.NamespaceDeclaration>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219E594 Offset: 0x219E594 VA: 0x219E594
	|-Array.EmptyInternalEnumerator<XmlNodeReaderNavigator.VirtualAttribute>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219E77C Offset: 0x219E77C VA: 0x219E77C
	|-Array.EmptyInternalEnumerator<XmlSqlBinaryReader.AttrInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219E964 Offset: 0x219E964 VA: 0x219E964
	|-Array.EmptyInternalEnumerator<XmlSqlBinaryReader.ElemInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219EB4C Offset: 0x219EB4C VA: 0x219EB4C
	|-Array.EmptyInternalEnumerator<XmlSqlBinaryReader.QName>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219ED34 Offset: 0x219ED34 VA: 0x219ED34
	|-Array.EmptyInternalEnumerator<XmlTextReaderImpl.ParsingState>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219EF1C Offset: 0x219EF1C VA: 0x219EF1C
	|-Array.EmptyInternalEnumerator<XmlTextWriter.Namespace>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219F110 Offset: 0x219F110 VA: 0x219F110
	|-Array.EmptyInternalEnumerator<XmlTextWriter.TagInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219F2F0 Offset: 0x219F2F0 VA: 0x219F2F0
	|-Array.EmptyInternalEnumerator<XmlWellFormedWriter.AttrName>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219F4D8 Offset: 0x219F4D8 VA: 0x219F4D8
	|-Array.EmptyInternalEnumerator<XmlWellFormedWriter.ElementScope>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219F6C0 Offset: 0x219F6C0 VA: 0x219F6C0
	|-Array.EmptyInternalEnumerator<XmlWellFormedWriter.Namespace>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x219F8B4 Offset: 0x219F8B4 VA: 0x219F8B4
	|-Array.EmptyInternalEnumerator<MaterialReference>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19DC638 Offset: 0x19DC638 VA: 0x19DC638
	|-Array.EmptyInternalEnumerator<RichTextTagAttribute>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19DC820 Offset: 0x19DC820 VA: 0x19DC820
	|-Array.EmptyInternalEnumerator<TexturePacker.SpriteData>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19DCA08 Offset: 0x19DCA08 VA: 0x19DCA08
	|-Array.EmptyInternalEnumerator<TMP_CharacterInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19DCBE0 Offset: 0x19DCBE0 VA: 0x19DCBE0
	|-Array.EmptyInternalEnumerator<TMP_FontWeightPair>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19DCDC8 Offset: 0x19DCDC8 VA: 0x19DCDC8
	|-Array.EmptyInternalEnumerator<TMP_LineInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19DCFB4 Offset: 0x19DCFB4 VA: 0x19DCFB4
	|-Array.EmptyInternalEnumerator<TMP_LinkInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19DD19C Offset: 0x19DD19C VA: 0x19DD19C
	|-Array.EmptyInternalEnumerator<TMP_MeshInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19DD384 Offset: 0x19DD384 VA: 0x19DD384
	|-Array.EmptyInternalEnumerator<TMP_PageInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19DD560 Offset: 0x19DD560 VA: 0x19DD560
	|-Array.EmptyInternalEnumerator<TMP_Text.UnicodeChar>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19DD748 Offset: 0x19DD748 VA: 0x19DD748
	|-Array.EmptyInternalEnumerator<TMP_WordInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19DD920 Offset: 0x19DD920 VA: 0x19DD920
	|-Array.EmptyInternalEnumerator<MoreButton.PopupMenuItem>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19DDB08 Offset: 0x19DDB08 VA: 0x19DDB08
	|-Array.EmptyInternalEnumerator<Settings.NotificationProfile>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19DDCD8 Offset: 0x19DDCD8 VA: 0x19DDCD8
	|-Array.EmptyInternalEnumerator<AnimatorClipInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19DDEB0 Offset: 0x19DDEB0 VA: 0x19DDEB0
	|-Array.EmptyInternalEnumerator<BeforeRenderHelper.OrderBlock>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19DE090 Offset: 0x19DE090 VA: 0x19DE090
	|-Array.EmptyInternalEnumerator<BoneWeight>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19DE26C Offset: 0x19DE26C VA: 0x19DE26C
	|-Array.EmptyInternalEnumerator<BoundingSphere>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19DE43C Offset: 0x19DE43C VA: 0x19DE43C
	|-Array.EmptyInternalEnumerator<Color32>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19DE618 Offset: 0x19DE618 VA: 0x19DE618
	|-Array.EmptyInternalEnumerator<Color>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19DE800 Offset: 0x19DE800 VA: 0x19DE800
	|-Array.EmptyInternalEnumerator<CombineInstance>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19DE9F4 Offset: 0x19DE9F4 VA: 0x19DE9F4
	|-Array.EmptyInternalEnumerator<ContactPoint2D>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19DEBE0 Offset: 0x19DEBE0 VA: 0x19DEBE0
	|-Array.EmptyInternalEnumerator<ContactPoint>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19DEDC8 Offset: 0x19DEDC8 VA: 0x19DEDC8
	|-Array.EmptyInternalEnumerator<RaycastResult>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19DEFB0 Offset: 0x19DEFB0 VA: 0x19DEFB0
	|-Array.EmptyInternalEnumerator<LightDataGI>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19DF18C Offset: 0x19DF18C VA: 0x19DF18C
	|-Array.EmptyInternalEnumerator<RenderGraphMutableResource>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19DF35C Offset: 0x19DF35C VA: 0x19DF35C
	|-Array.EmptyInternalEnumerator<RenderGraphResource>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19DF544 Offset: 0x19DF544 VA: 0x19DF544
	|-Array.EmptyInternalEnumerator<RenderGraphResourceRegistry.RendererListResource>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19DF72C Offset: 0x19DF72C VA: 0x19DF72C
	|-Array.EmptyInternalEnumerator<RenderGraphResourceRegistry.TextureResource>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19DF914 Offset: 0x19DF914 VA: 0x19DF914
	|-Array.EmptyInternalEnumerator<ContourVertex>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19DFB00 Offset: 0x19DFB00 VA: 0x19DFB00
	|-Array.EmptyInternalEnumerator<Light2DBlendStyle>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19DFCE8 Offset: 0x19DFCE8 VA: 0x19DFCE8
	|-Array.EmptyInternalEnumerator<ShadowUtility.Edge>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19DFEB8 Offset: 0x19DFEB8 VA: 0x19DFEB8
	|-Array.EmptyInternalEnumerator<TerrainUtility.TerrainMap.TileCoord>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E0088 Offset: 0x19E0088 VA: 0x19E0088
	|-Array.EmptyInternalEnumerator<GradientAlphaKey>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E0270 Offset: 0x19E0270 VA: 0x19E0270
	|-Array.EmptyInternalEnumerator<GradientColorKey>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E0458 Offset: 0x19E0458 VA: 0x19E0458
	|-Array.EmptyInternalEnumerator<Keyframe>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E0628 Offset: 0x19E0628 VA: 0x19E0628
	|-Array.EmptyInternalEnumerator<LayerMask>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E0814 Offset: 0x19E0814 VA: 0x19E0814
	|-Array.EmptyInternalEnumerator<PlayerLoopSystem>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E09FC Offset: 0x19E09FC VA: 0x19E09FC
	|-Array.EmptyInternalEnumerator<Matrix4x4>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E0BE4 Offset: 0x19E0BE4 VA: 0x19E0BE4
	|-Array.EmptyInternalEnumerator<ParticleSystem.Particle>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E0DC0 Offset: 0x19E0DC0 VA: 0x19E0DC0
	|-Array.EmptyInternalEnumerator<Plane>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E0F98 Offset: 0x19E0F98 VA: 0x19E0F98
	|-Array.EmptyInternalEnumerator<Playable>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E1178 Offset: 0x19E1178 VA: 0x19E1178
	|-Array.EmptyInternalEnumerator<PlayableBinding>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E1354 Offset: 0x19E1354 VA: 0x19E1354
	|-Array.EmptyInternalEnumerator<Quaternion>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E1540 Offset: 0x19E1540 VA: 0x19E1540
	|-Array.EmptyInternalEnumerator<RaycastHit2D>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E1728 Offset: 0x19E1728 VA: 0x19E1728
	|-Array.EmptyInternalEnumerator<RaycastHit>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E1904 Offset: 0x19E1904 VA: 0x19E1904
	|-Array.EmptyInternalEnumerator<BatchVisibility>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E1AF0 Offset: 0x19E1AF0 VA: 0x19E1AF0
	|-Array.EmptyInternalEnumerator<RenderTargetIdentifier>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E1CC0 Offset: 0x19E1CC0 VA: 0x19E1CC0
	|-Array.EmptyInternalEnumerator<ShaderKeyword>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E1E90 Offset: 0x19E1E90 VA: 0x19E1E90
	|-Array.EmptyInternalEnumerator<ShaderTagId>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E2060 Offset: 0x19E2060 VA: 0x19E2060
	|-Array.EmptyInternalEnumerator<RenderTargetHandle>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E2248 Offset: 0x19E2248 VA: 0x19E2248
	|-Array.EmptyInternalEnumerator<ShaderInput.LightData>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E2430 Offset: 0x19E2430 VA: 0x19E2430
	|-Array.EmptyInternalEnumerator<ShaderInput.ShadowData>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E2618 Offset: 0x19E2618 VA: 0x19E2618
	|-Array.EmptyInternalEnumerator<ShadowSliceData>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E2800 Offset: 0x19E2800 VA: 0x19E2800
	|-Array.EmptyInternalEnumerator<VisibleLight>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E29D8 Offset: 0x19E29D8 VA: 0x19E29D8
	|-Array.EmptyInternalEnumerator<SendMouseEvents.HitInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E2BA8 Offset: 0x19E2BA8 VA: 0x19E2BA8
	|-Array.EmptyInternalEnumerator<SortingLayer>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E2D80 Offset: 0x19E2D80 VA: 0x19E2D80
	|-Array.EmptyInternalEnumerator<GlyphRect>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E2F68 Offset: 0x19E2F68 VA: 0x19E2F68
	|-Array.EmptyInternalEnumerator<GlyphMarshallingStruct>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E3150 Offset: 0x19E3150 VA: 0x19E3150
	|-Array.EmptyInternalEnumerator<GlyphPairAdjustmentRecord>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E333C Offset: 0x19E333C VA: 0x19E333C
	|-Array.EmptyInternalEnumerator<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E3524 Offset: 0x19E3524 VA: 0x19E3524
	|-Array.EmptyInternalEnumerator<IntervalTreeNode>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E370C Offset: 0x19E370C VA: 0x19E370C
	|-Array.EmptyInternalEnumerator<IntervalTree.Entry<object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E38F4 Offset: 0x19E38F4 VA: 0x19E38F4
	|-Array.EmptyInternalEnumerator<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E3ADC Offset: 0x19E3ADC VA: 0x19E3ADC
	|-Array.EmptyInternalEnumerator<Touch>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E3CC4 Offset: 0x19E3CC4 VA: 0x19E3CC4
	|-Array.EmptyInternalEnumerator<ColorBlock>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E3EB0 Offset: 0x19E3EB0 VA: 0x19E3EB0
	|-Array.EmptyInternalEnumerator<Navigation>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E4090 Offset: 0x19E4090 VA: 0x19E4090
	|-Array.EmptyInternalEnumerator<SpriteState>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E426C Offset: 0x19E426C VA: 0x19E426C
	|-Array.EmptyInternalEnumerator<UICharInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E4444 Offset: 0x19E4444 VA: 0x19E4444
	|-Array.EmptyInternalEnumerator<UILineInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E462C Offset: 0x19E462C VA: 0x19E462C
	|-Array.EmptyInternalEnumerator<UIVertex>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E4814 Offset: 0x19E4814 VA: 0x19E4814
	|-Array.EmptyInternalEnumerator<UnitySynchronizationContext.WorkRequest>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E49E4 Offset: 0x19E49E4 VA: 0x19E49E4
	|-Array.EmptyInternalEnumerator<Vector2>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E4BB4 Offset: 0x19E4BB4 VA: 0x19E4BB4
	|-Array.EmptyInternalEnumerator<Vector2Int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E4D90 Offset: 0x19E4D90 VA: 0x19E4D90
	|-Array.EmptyInternalEnumerator<Vector3>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E4F6C Offset: 0x19E4F6C VA: 0x19E4F6C
	|-Array.EmptyInternalEnumerator<Vector3Int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E5148 Offset: 0x19E5148 VA: 0x19E5148
	|-Array.EmptyInternalEnumerator<Vector4>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E5318 Offset: 0x19E5318 VA: 0x19E5318
	|-Array.EmptyInternalEnumerator<jvalue>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x19E5500 Offset: 0x19E5500 VA: 0x19E5500
	|-Array.EmptyInternalEnumerator<paragraph>.System.Collections.IEnumerator.Reset
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23FAA30 Offset: 0x23FAA30 VA: 0x23FAA30
	|-Array.EmptyInternalEnumerator<BidStackData>..ctor
	|
	|-RVA: 0x23FAC08 Offset: 0x23FAC08 VA: 0x23FAC08
	|-Array.EmptyInternalEnumerator<ButtonInfo>..ctor
	|
	|-RVA: 0x23FADF0 Offset: 0x23FADF0 VA: 0x23FADF0
	|-Array.EmptyInternalEnumerator<CandleChartData.CandleValue>..ctor
	|
	|-RVA: 0x23FAFC8 Offset: 0x23FAFC8 VA: 0x23FAFC8
	|-Array.EmptyInternalEnumerator<ChartSparseDataSource.KeyElement>..ctor
	|
	|-RVA: 0x23FB198 Offset: 0x23FB198 VA: 0x23FB198
	|-Array.EmptyInternalEnumerator<ChartItemIndex>..ctor
	|
	|-RVA: 0x23FB370 Offset: 0x23FB370 VA: 0x23FB370
	|-Array.EmptyInternalEnumerator<DoubleVector2>..ctor
	|
	|-RVA: 0x23FB54C Offset: 0x23FB54C VA: 0x23FB54C
	|-Array.EmptyInternalEnumerator<DoubleVector3>..ctor
	|
	|-RVA: 0x23FB734 Offset: 0x23FB734 VA: 0x23FB734
	|-Array.EmptyInternalEnumerator<MixedSeriesGenericValue>..ctor
	|
	|-RVA: 0x23FB904 Offset: 0x23FB904 VA: 0x23FB904
	|-Array.EmptyInternalEnumerator<ChosenLeague.ClubValue>..ctor
	|
	|-RVA: 0x23FBADC Offset: 0x23FBADC VA: 0x23FBADC
	|-Array.EmptyInternalEnumerator<CameraState.CustomBlendable>..ctor
	|
	|-RVA: 0x23FBCBC Offset: 0x23FBCBC VA: 0x23FBCBC
	|-Array.EmptyInternalEnumerator<CinemachineBlendListCamera.Instruction>..ctor
	|
	|-RVA: 0x23FBE9C Offset: 0x23FBE9C VA: 0x23FBE9C
	|-Array.EmptyInternalEnumerator<CinemachineBlenderSettings.CustomBlend>..ctor
	|
	|-RVA: 0x23FC06C Offset: 0x23FC06C VA: 0x23FC06C
	|-Array.EmptyInternalEnumerator<CinemachineClearShot.Pair>..ctor
	|
	|-RVA: 0x23FC23C Offset: 0x23FC23C VA: 0x23FC23C
	|-Array.EmptyInternalEnumerator<CinemachineFreeLook.Orbit>..ctor
	|
	|-RVA: 0x23FC424 Offset: 0x23FC424 VA: 0x23FC424
	|-Array.EmptyInternalEnumerator<CinemachinePath.Waypoint>..ctor
	|
	|-RVA: 0x23FC600 Offset: 0x23FC600 VA: 0x23FC600
	|-Array.EmptyInternalEnumerator<CinemachineSmoothPath.Waypoint>..ctor
	|
	|-RVA: 0x23FC7D0 Offset: 0x23FC7D0 VA: 0x23FC7D0
	|-Array.EmptyInternalEnumerator<CinemachineStateDrivenCamera.HashPair>..ctor
	|
	|-RVA: 0x23FC9B8 Offset: 0x23FC9B8 VA: 0x23FC9B8
	|-Array.EmptyInternalEnumerator<CinemachineStateDrivenCamera.Instruction>..ctor
	|
	|-RVA: 0x23FCB88 Offset: 0x23FCB88 VA: 0x23FCB88
	|-Array.EmptyInternalEnumerator<CinemachineStateDrivenCamera.ParentHash>..ctor
	|
	|-RVA: 0x23FCD60 Offset: 0x23FCD60 VA: 0x23FCD60
	|-Array.EmptyInternalEnumerator<CinemachineTargetGroup.Target>..ctor
	|
	|-RVA: 0x23FCF4C Offset: 0x23FCF4C VA: 0x23FCF4C
	|-Array.EmptyInternalEnumerator<NoiseSettings.TransformNoiseParams>..ctor
	|
	|-RVA: 0x23FD134 Offset: 0x23FD134 VA: 0x23FD134
	|-Array.EmptyInternalEnumerator<HeadingTracker.Item>..ctor
	|
	|-RVA: 0x23FD304 Offset: 0x23FD304 VA: 0x23FD304
	|-Array.EmptyInternalEnumerator<CompStatsInfo>..ctor
	|
	|-RVA: 0x23FD4DC Offset: 0x23FD4DC VA: 0x23FD4DC
	|-Array.EmptyInternalEnumerator<CupTeamsInfo>..ctor
	|
	|-RVA: 0x23FD6B4 Offset: 0x23FD6B4 VA: 0x23FD6B4
	|-Array.EmptyInternalEnumerator<CupWeekNumInfo>..ctor
	|
	|-RVA: 0x23FD89C Offset: 0x23FD89C VA: 0x23FD89C
	|-Array.EmptyInternalEnumerator<ES2Header>..ctor
	|
	|-RVA: 0x23FDA88 Offset: 0x23FDA88 VA: 0x23FDA88
	|-Array.EmptyInternalEnumerator<ES2Tag>..ctor
	|
	|-RVA: 0x23FDC70 Offset: 0x23FDC70 VA: 0x23FDC70
	|-Array.EmptyInternalEnumerator<FacilityBuilding.Paths>..ctor
	|
	|-RVA: 0x23FDE58 Offset: 0x23FDE58 VA: 0x23FDE58
	|-Array.EmptyInternalEnumerator<GifFrames.Frame>..ctor
	|
	|-RVA: 0x23FE030 Offset: 0x23FE030 VA: 0x23FE030
	|-Array.EmptyInternalEnumerator<GifFrames.TextureColors>..ctor
	|
	|-RVA: 0x23FE218 Offset: 0x23FE218 VA: 0x23FE218
	|-Array.EmptyInternalEnumerator<GifImageDesc>..ctor
	|
	|-RVA: 0x23FE3F4 Offset: 0x23FE3F4 VA: 0x23FE3F4
	|-Array.EmptyInternalEnumerator<GraphPreset.BarChartColour>..ctor
	|
	|-RVA: 0x23FE5D0 Offset: 0x23FE5D0 VA: 0x23FE5D0
	|-Array.EmptyInternalEnumerator<GraphPreset.LineGraphColour>..ctor
	|
	|-RVA: 0x23FE7AC Offset: 0x23FE7AC VA: 0x23FE7AC
	|-Array.EmptyInternalEnumerator<GraphPreset.PieChartColour>..ctor
	|
	|-RVA: 0x23FE988 Offset: 0x23FE988 VA: 0x23FE988
	|-Array.EmptyInternalEnumerator<GraphPreset.RadarChartColour>..ctor
	|
	|-RVA: 0x23FEB70 Offset: 0x23FEB70 VA: 0x23FEB70
	|-Array.EmptyInternalEnumerator<GraphVisualData.LineGraphData>..ctor
	|
	|-RVA: 0x23FED40 Offset: 0x23FED40 VA: 0x23FED40
	|-Array.EmptyInternalEnumerator<LeagueWeekNumInfo>..ctor
	|
	|-RVA: 0x23FEF20 Offset: 0x23FEF20 VA: 0x23FEF20
	|-Array.EmptyInternalEnumerator<XPathNode>..ctor
	|
	|-RVA: 0x23FF0F8 Offset: 0x23FF0F8 VA: 0x23FF0F8
	|-Array.EmptyInternalEnumerator<XPathNodeRef>..ctor
	|
	|-RVA: 0x23FF2E0 Offset: 0x23FF2E0 VA: 0x23FF2E0
	|-Array.EmptyInternalEnumerator<ArgumentObject>..ctor
	|
	|-RVA: 0x23FF4B8 Offset: 0x23FF4B8 VA: 0x23FF4B8
	|-Array.EmptyInternalEnumerator<BSYMMGR.TypeArrayKey>..ctor
	|
	|-RVA: 0x23FF688 Offset: 0x23FF688 VA: 0x23FF688
	|-Array.EmptyInternalEnumerator<ConstVal>..ctor
	|
	|-RVA: 0x23FF860 Offset: 0x23FF860 VA: 0x23FF860
	|-Array.EmptyInternalEnumerator<KeyPair<object, object>>..ctor
	|
	|-RVA: 0x23FFA48 Offset: 0x23FFA48 VA: 0x23FFA48
	|-Array.EmptyInternalEnumerator<CodePointIndexer.TableRange>..ctor
	|
	|-RVA: 0x23FFC30 Offset: 0x23FFC30 VA: 0x23FFC30
	|-Array.EmptyInternalEnumerator<JsonPosition>..ctor
	|
	|-RVA: 0x23FFE08 Offset: 0x23FFE08 VA: 0x23FFE08
	|-Array.EmptyInternalEnumerator<StructMultiKey<object, object>>..ctor
	|
	|-RVA: 0x23FFFE8 Offset: 0x23FFFE8 VA: 0x23FFFE8
	|-Array.EmptyInternalEnumerator<Aabb>..ctor
	|
	|-RVA: 0x24001D0 Offset: 0x24001D0 VA: 0x24001D0
	|-Array.EmptyInternalEnumerator<AffineTransform>..ctor
	|
	|-RVA: 0x24003B8 Offset: 0x24003B8 VA: 0x24003B8
	|-Array.EmptyInternalEnumerator<BIHNode>..ctor
	|
	|-RVA: 0x2400598 Offset: 0x2400598 VA: 0x2400598
	|-Array.EmptyInternalEnumerator<CellSpan>..ctor
	|
	|-RVA: 0x2400780 Offset: 0x2400780 VA: 0x2400780
	|-Array.EmptyInternalEnumerator<ColliderRigidbody>..ctor
	|
	|-RVA: 0x2400968 Offset: 0x2400968 VA: 0x2400968
	|-Array.EmptyInternalEnumerator<ColliderShape>..ctor
	|
	|-RVA: 0x2400B48 Offset: 0x2400B48 VA: 0x2400B48
	|-Array.EmptyInternalEnumerator<CollisionMaterial>..ctor
	|
	|-RVA: 0x2400D30 Offset: 0x2400D30 VA: 0x2400D30
	|-Array.EmptyInternalEnumerator<DFNode>..ctor
	|
	|-RVA: 0x2400F00 Offset: 0x2400F00 VA: 0x2400F00
	|-Array.EmptyInternalEnumerator<DistanceFieldHeader>..ctor
	|
	|-RVA: 0x24010EC Offset: 0x24010EC VA: 0x24010EC
	|-Array.EmptyInternalEnumerator<Edge>..ctor
	|
	|-RVA: 0x24012D4 Offset: 0x24012D4 VA: 0x24012D4
	|-Array.EmptyInternalEnumerator<EdgeMeshHeader>..ctor
	|
	|-RVA: 0x24014A4 Offset: 0x24014A4 VA: 0x24014A4
	|-Array.EmptyInternalEnumerator<HalfEdgeMesh.Face>..ctor
	|
	|-RVA: 0x240168C Offset: 0x240168C VA: 0x240168C
	|-Array.EmptyInternalEnumerator<HalfEdgeMesh.HalfEdge>..ctor
	|
	|-RVA: 0x2401874 Offset: 0x2401874 VA: 0x2401874
	|-Array.EmptyInternalEnumerator<HalfEdgeMesh.Vertex>..ctor
	|
	|-RVA: 0x2401A44 Offset: 0x2401A44 VA: 0x2401A44
	|-Array.EmptyInternalEnumerator<HeightFieldHeader>..ctor
	|
	|-RVA: 0x2401C1C Offset: 0x2401C1C VA: 0x2401C1C
	|-Array.EmptyInternalEnumerator<StructuralConstraint>..ctor
	|
	|-RVA: 0x2401E04 Offset: 0x2401E04 VA: 0x2401E04
	|-Array.EmptyInternalEnumerator<Triangle>..ctor
	|
	|-RVA: 0x2401FEC Offset: 0x2401FEC VA: 0x2401FEC
	|-Array.EmptyInternalEnumerator<TriangleMeshHeader>..ctor
	|
	|-RVA: 0x24021C4 Offset: 0x24021C4 VA: 0x24021C4
	|-Array.EmptyInternalEnumerator<VInt4>..ctor
	|
	|-RVA: 0x24023AC Offset: 0x24023AC VA: 0x24023AC
	|-Array.EmptyInternalEnumerator<Oni.Contact>..ctor
	|
	|-RVA: 0x240258C Offset: 0x240258C VA: 0x240258C
	|-Array.EmptyInternalEnumerator<Oni.ProfileInfo>..ctor
	|
	|-RVA: 0x240276C Offset: 0x240276C VA: 0x240276C
	|-Array.EmptyInternalEnumerator<PlayerConcernDebug.ClubConcernCount>..ctor
	|
	|-RVA: 0x2402954 Offset: 0x2402954 VA: 0x2402954
	|-Array.EmptyInternalEnumerator<AnimationWarping.Warp>..ctor
	|
	|-RVA: 0x2402B40 Offset: 0x2402B40 VA: 0x2402B40
	|-Array.EmptyInternalEnumerator<GrounderQuadruped.Foot>..ctor
	|
	|-RVA: 0x2402D28 Offset: 0x2402D28 VA: 0x2402D28
	|-Array.EmptyInternalEnumerator<IKSolverLimb.AxisDirection>..ctor
	|
	|-RVA: 0x2402F00 Offset: 0x2402F00 VA: 0x2402F00
	|-Array.EmptyInternalEnumerator<RuntimeErrorHandler.Log>..ctor
	|
	|-RVA: 0x24030E0 Offset: 0x24030E0 VA: 0x24030E0
	|-Array.EmptyInternalEnumerator<SQLiteConnection.IndexInfo>..ctor
	|
	|-RVA: 0x24032B8 Offset: 0x24032B8 VA: 0x24032B8
	|-Array.EmptyInternalEnumerator<SQLiteConnection.IndexedColumn>..ctor
	|
	|-RVA: 0x2403490 Offset: 0x2403490 VA: 0x2403490
	|-Array.EmptyInternalEnumerator<ArraySegment<byte>>..ctor
	|
	|-RVA: 0x2403664 Offset: 0x2403664 VA: 0x2403664
	|-Array.EmptyInternalEnumerator<bool>..ctor
	|
	|-RVA: 0x2403834 Offset: 0x2403834 VA: 0x2403834
	|-Array.EmptyInternalEnumerator<byte>..ctor
	|
	|-RVA: 0x2403A04 Offset: 0x2403A04 VA: 0x2403A04
	|-Array.EmptyInternalEnumerator<ByteEnum>..ctor
	|
	|-RVA: 0x2403BD4 Offset: 0x2403BD4 VA: 0x2403BD4
	|-Array.EmptyInternalEnumerator<char>..ctor
	|
	|-RVA: 0x2403DAC Offset: 0x2403DAC VA: 0x2403DAC
	|-Array.EmptyInternalEnumerator<DictionaryEntry>..ctor
	|
	|-RVA: 0x2403F8C Offset: 0x2403F8C VA: 0x2403F8C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<ChartSparseDataSource.KeyElement, double>>..ctor
	|
	|-RVA: 0x2404174 Offset: 0x2404174 VA: 0x2404174
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<ChartItemIndex, object>>..ctor
	|
	|-RVA: 0x240435C Offset: 0x240435C VA: 0x240435C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<DoubleVector3, KeyValuePair<object, object>>>..ctor
	|
	|-RVA: 0x2404544 Offset: 0x2404544 VA: 0x2404544
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<CompStatsInfo, object>>..ctor
	|
	|-RVA: 0x2404730 Offset: 0x2404730 VA: 0x2404730
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<XPathNodeRef, XPathNodeRef>>..ctor
	|
	|-RVA: 0x2404910 Offset: 0x2404910 VA: 0x2404910
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<BSYMMGR.TypeArrayKey, object>>..ctor
	|
	|-RVA: 0x2404AF0 Offset: 0x2404AF0 VA: 0x2404AF0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<KeyPair<object, object>, object>>..ctor
	|
	|-RVA: 0x2404CD0 Offset: 0x2404CD0 VA: 0x2404CD0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, CupWeekNumInfo>>..ctor
	|
	|-RVA: 0x2404EAC Offset: 0x2404EAC VA: 0x2404EAC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, bool>>..ctor
	|
	|-RVA: 0x2405088 Offset: 0x2405088 VA: 0x2405088
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, byte>>..ctor
	|
	|-RVA: 0x2405260 Offset: 0x2405260 VA: 0x2405260
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, int>>..ctor
	|
	|-RVA: 0x2405448 Offset: 0x2405448 VA: 0x2405448
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, object>>..ctor
	|
	|-RVA: 0x2405620 Offset: 0x2405620 VA: 0x2405620
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, float>>..ctor
	|
	|-RVA: 0x2405800 Offset: 0x2405800 VA: 0x2405800
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<KeyValuePair<object, object>, object>>..ctor
	|
	|-RVA: 0x24059E8 Offset: 0x24059E8 VA: 0x24059E8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<DateTime, int>>..ctor
	|
	|-RVA: 0x2405BD0 Offset: 0x2405BD0 VA: 0x2405BD0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<double, object>>..ctor
	|
	|-RVA: 0x2405DB0 Offset: 0x2405DB0 VA: 0x2405DB0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Guid, object>>..ctor
	|
	|-RVA: 0x2405F8C Offset: 0x2405F8C VA: 0x2405F8C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, byte>>..ctor
	|
	|-RVA: 0x2406174 Offset: 0x2406174 VA: 0x2406174
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, DateTime>>..ctor
	|
	|-RVA: 0x240635C Offset: 0x240635C VA: 0x240635C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, double>>..ctor
	|
	|-RVA: 0x2406538 Offset: 0x2406538 VA: 0x2406538
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, short>>..ctor
	|
	|-RVA: 0x2406720 Offset: 0x2406720 VA: 0x2406720
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, object>>..ctor
	|
	|-RVA: 0x24068F8 Offset: 0x24068F8 VA: 0x24068F8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, float>>..ctor
	|
	|-RVA: 0x2406AD0 Offset: 0x2406AD0 VA: 0x2406AD0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, bool>>..ctor
	|
	|-RVA: 0x2406CA8 Offset: 0x2406CA8 VA: 0x2406CA8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, byte>>..ctor
	|
	|-RVA: 0x2406E80 Offset: 0x2406E80 VA: 0x2406E80
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, char>>..ctor
	|
	|-RVA: 0x2407060 Offset: 0x2407060 VA: 0x2407060
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, KeyValuePair<object, float>>>..ctor
	|
	|-RVA: 0x2407248 Offset: 0x2407248 VA: 0x2407248
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, DateTime>>..ctor
	|
	|-RVA: 0x2407430 Offset: 0x2407430 VA: 0x2407430
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, double>>..ctor
	|
	|-RVA: 0x2407608 Offset: 0x2407608 VA: 0x2407608
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, short>>..ctor
	|
	|-RVA: 0x24077E0 Offset: 0x24077E0 VA: 0x24077E0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, int>>..ctor
	|
	|-RVA: 0x24079B8 Offset: 0x24079B8 VA: 0x24079B8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, Int32Enum>>..ctor
	|
	|-RVA: 0x2407BA0 Offset: 0x2407BA0 VA: 0x2407BA0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, long>>..ctor
	|
	|-RVA: 0x2407D88 Offset: 0x2407D88 VA: 0x2407D88
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, IntPtr>>..ctor
	|
	|-RVA: 0x2407F70 Offset: 0x2407F70 VA: 0x2407F70
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, object>>..ctor
	|
	|-RVA: 0x2408148 Offset: 0x2408148 VA: 0x2408148
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, float>>..ctor
	|
	|-RVA: 0x2408330 Offset: 0x2408330 VA: 0x2408330
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, Vector3>>..ctor
	|
	|-RVA: 0x2408508 Offset: 0x2408508 VA: 0x2408508
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, bool>>..ctor
	|
	|-RVA: 0x24086F0 Offset: 0x24086F0 VA: 0x24086F0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, double>>..ctor
	|
	|-RVA: 0x24088C8 Offset: 0x24088C8 VA: 0x24088C8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, int>>..ctor
	|
	|-RVA: 0x2408AA0 Offset: 0x2408AA0 VA: 0x2408AA0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, Int32Enum>>..ctor
	|
	|-RVA: 0x2408C88 Offset: 0x2408C88 VA: 0x2408C88
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, object>>..ctor
	|
	|-RVA: 0x2408E60 Offset: 0x2408E60 VA: 0x2408E60
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, float>>..ctor
	|
	|-RVA: 0x2409048 Offset: 0x2409048 VA: 0x2409048
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<long, object>>..ctor
	|
	|-RVA: 0x2189250 Offset: 0x2189250 VA: 0x2189250
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<IntPtr, object>>..ctor
	|
	|-RVA: 0x218943C Offset: 0x218943C VA: 0x218943C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, ES2Header>>..ctor
	|
	|-RVA: 0x2189630 Offset: 0x2189630 VA: 0x2189630
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, ES2Tag>>..ctor
	|
	|-RVA: 0x2189810 Offset: 0x2189810 VA: 0x2189810
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, XPathNodeRef>>..ctor
	|
	|-RVA: 0x21899F8 Offset: 0x21899F8 VA: 0x21899F8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, SQLiteConnection.IndexInfo>>..ctor
	|
	|-RVA: 0x2189BE0 Offset: 0x2189BE0 VA: 0x2189BE0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, bool>>..ctor
	|
	|-RVA: 0x2189DC8 Offset: 0x2189DC8 VA: 0x2189DC8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, byte>>..ctor
	|
	|-RVA: 0x2189FA8 Offset: 0x2189FA8 VA: 0x2189FA8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, Decimal>>..ctor
	|
	|-RVA: 0x218A190 Offset: 0x218A190 VA: 0x218A190
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, double>>..ctor
	|
	|-RVA: 0x218A378 Offset: 0x218A378 VA: 0x218A378
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, short>>..ctor
	|
	|-RVA: 0x218A560 Offset: 0x218A560 VA: 0x218A560
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, int>>..ctor
	|
	|-RVA: 0x218A748 Offset: 0x218A748 VA: 0x218A748
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, Int32Enum>>..ctor
	|
	|-RVA: 0x218A930 Offset: 0x218A930 VA: 0x218A930
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, object>>..ctor
	|
	|-RVA: 0x218AB10 Offset: 0x218AB10 VA: 0x218AB10
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, ResourceLocator>>..ctor
	|
	|-RVA: 0x218ACF8 Offset: 0x218ACF8 VA: 0x218ACF8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, float>>..ctor
	|
	|-RVA: 0x218AEE0 Offset: 0x218AEE0 VA: 0x218AEE0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, uint>>..ctor
	|
	|-RVA: 0x218B0C8 Offset: 0x218B0C8 VA: 0x218B0C8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, UInt32Enum>>..ctor
	|
	|-RVA: 0x218B2A8 Offset: 0x218B2A8 VA: 0x218B2A8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, Playable>>..ctor
	|
	|-RVA: 0x218B488 Offset: 0x218B488 VA: 0x218B488
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<HandleRef, object>>..ctor
	|
	|-RVA: 0x218B660 Offset: 0x218B660 VA: 0x218B660
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<float, int>>..ctor
	|
	|-RVA: 0x218B838 Offset: 0x218B838 VA: 0x218B838
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<uint, int>>..ctor
	|
	|-RVA: 0x218BA20 Offset: 0x218BA20 VA: 0x218BA20
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<uint, object>>..ctor
	|
	|-RVA: 0x218BC00 Offset: 0x218BC00 VA: 0x218BC00
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<ValueTuple<object, int>, object>>..ctor
	|
	|-RVA: 0x218BDE8 Offset: 0x218BDE8 VA: 0x218BDE8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<TerrainUtility.TerrainMap.TileCoord, object>>..ctor
	|
	|-RVA: 0x218BFD4 Offset: 0x218BFD4 VA: 0x218BFD4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Vector2Int, HalfEdgeMesh.HalfEdge>>..ctor
	|
	|-RVA: 0x218C1C0 Offset: 0x218C1C0 VA: 0x218C1C0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Vector3, HalfEdgeMesh.Vertex>>..ctor
	|
	|-RVA: 0x218C3A0 Offset: 0x218C3A0 VA: 0x218C3A0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Vector3, Vector3>>..ctor
	|
	|-RVA: 0x218C57C Offset: 0x218C57C VA: 0x218C57C
	|-Array.EmptyInternalEnumerator<HashSet.Slot<int>>..ctor
	|
	|-RVA: 0x218C758 Offset: 0x218C758 VA: 0x218C758
	|-Array.EmptyInternalEnumerator<HashSet.Slot<Int32Enum>>..ctor
	|
	|-RVA: 0x218C930 Offset: 0x218C930 VA: 0x218C930
	|-Array.EmptyInternalEnumerator<HashSet.Slot<object>>..ctor
	|
	|-RVA: 0x218CB18 Offset: 0x218CB18 VA: 0x218CB18
	|-Array.EmptyInternalEnumerator<KeyValuePair<ChartSparseDataSource.KeyElement, double>>..ctor
	|
	|-RVA: 0x218CCF0 Offset: 0x218CCF0 VA: 0x218CCF0
	|-Array.EmptyInternalEnumerator<KeyValuePair<ChartItemIndex, object>>..ctor
	|
	|-RVA: 0x218CEDC Offset: 0x218CEDC VA: 0x218CEDC
	|-Array.EmptyInternalEnumerator<KeyValuePair<DoubleVector3, KeyValuePair<object, object>>>..ctor
	|
	|-RVA: 0x218D0B4 Offset: 0x218D0B4 VA: 0x218D0B4
	|-Array.EmptyInternalEnumerator<KeyValuePair<CompStatsInfo, object>>..ctor
	|
	|-RVA: 0x218D294 Offset: 0x218D294 VA: 0x218D294
	|-Array.EmptyInternalEnumerator<KeyValuePair<XPathNodeRef, XPathNodeRef>>..ctor
	|
	|-RVA: 0x218D47C Offset: 0x218D47C VA: 0x218D47C
	|-Array.EmptyInternalEnumerator<KeyValuePair<BSYMMGR.TypeArrayKey, object>>..ctor
	|
	|-RVA: 0x218D664 Offset: 0x218D664 VA: 0x218D664
	|-Array.EmptyInternalEnumerator<KeyValuePair<KeyPair<object, object>, object>>..ctor
	|
	|-RVA: 0x218D84C Offset: 0x218D84C VA: 0x218D84C
	|-Array.EmptyInternalEnumerator<KeyValuePair<StructMultiKey<object, object>, object>>..ctor
	|
	|-RVA: 0x218DA24 Offset: 0x218DA24 VA: 0x218DA24
	|-Array.EmptyInternalEnumerator<KeyValuePair<bool, object>>..ctor
	|
	|-RVA: 0x218DC0C Offset: 0x218DC0C VA: 0x218DC0C
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, CupWeekNumInfo>>..ctor
	|
	|-RVA: 0x218DDDC Offset: 0x218DDDC VA: 0x218DDDC
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, bool>>..ctor
	|
	|-RVA: 0x218DFAC Offset: 0x218DFAC VA: 0x218DFAC
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, byte>>..ctor
	|
	|-RVA: 0x218E17C Offset: 0x218E17C VA: 0x218E17C
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, int>>..ctor
	|
	|-RVA: 0x218E354 Offset: 0x218E354 VA: 0x218E354
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, object>>..ctor
	|
	|-RVA: 0x218E524 Offset: 0x218E524 VA: 0x218E524
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, float>>..ctor
	|
	|-RVA: 0x218E70C Offset: 0x218E70C VA: 0x218E70C
	|-Array.EmptyInternalEnumerator<KeyValuePair<KeyValuePair<object, object>, object>>..ctor
	|
	|-RVA: 0x218E8E4 Offset: 0x218E8E4 VA: 0x218E8E4
	|-Array.EmptyInternalEnumerator<KeyValuePair<DateTime, int>>..ctor
	|
	|-RVA: 0x218EABC Offset: 0x218EABC VA: 0x218EABC
	|-Array.EmptyInternalEnumerator<KeyValuePair<DateTime, object>>..ctor
	|
	|-RVA: 0x218EC94 Offset: 0x218EC94 VA: 0x218EC94
	|-Array.EmptyInternalEnumerator<KeyValuePair<double, object>>..ctor
	|
	|-RVA: 0x218EE7C Offset: 0x218EE7C VA: 0x218EE7C
	|-Array.EmptyInternalEnumerator<KeyValuePair<Guid, object>>..ctor
	|
	|-RVA: 0x218F04C Offset: 0x218F04C VA: 0x218F04C
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, byte>>..ctor
	|
	|-RVA: 0x218F224 Offset: 0x218F224 VA: 0x218F224
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, DateTime>>..ctor
	|
	|-RVA: 0x218F3FC Offset: 0x218F3FC VA: 0x218F3FC
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, double>>..ctor
	|
	|-RVA: 0x218F5CC Offset: 0x218F5CC VA: 0x218F5CC
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, short>>..ctor
	|
	|-RVA: 0x218F7A4 Offset: 0x218F7A4 VA: 0x218F7A4
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, object>>..ctor
	|
	|-RVA: 0x218F974 Offset: 0x218F974 VA: 0x218F974
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, float>>..ctor
	|
	|-RVA: 0x218FB44 Offset: 0x218FB44 VA: 0x218FB44
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, bool>>..ctor
	|
	|-RVA: 0x218FD14 Offset: 0x218FD14 VA: 0x218FD14
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, byte>>..ctor
	|
	|-RVA: 0x218FEE4 Offset: 0x218FEE4 VA: 0x218FEE4
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, char>>..ctor
	|
	|-RVA: 0x21900CC Offset: 0x21900CC VA: 0x21900CC
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, KeyValuePair<object, float>>>..ctor
	|
	|-RVA: 0x21902A4 Offset: 0x21902A4 VA: 0x21902A4
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, DateTime>>..ctor
	|
	|-RVA: 0x219047C Offset: 0x219047C VA: 0x219047C
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, double>>..ctor
	|
	|-RVA: 0x219064C Offset: 0x219064C VA: 0x219064C
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, short>>..ctor
	|
	|-RVA: 0x219081C Offset: 0x219081C VA: 0x219081C
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, int>>..ctor
	|
	|-RVA: 0x21909EC Offset: 0x21909EC VA: 0x21909EC
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, Int32Enum>>..ctor
	|
	|-RVA: 0x2190BC4 Offset: 0x2190BC4 VA: 0x2190BC4
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, long>>..ctor
	|
	|-RVA: 0x2190D9C Offset: 0x2190D9C VA: 0x2190D9C
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, IntPtr>>..ctor
	|
	|-RVA: 0x2190F74 Offset: 0x2190F74 VA: 0x2190F74
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0x2191144 Offset: 0x2191144 VA: 0x2191144
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, float>>..ctor
	|
	|-RVA: 0x219131C Offset: 0x219131C VA: 0x219131C
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, Vector3>>..ctor
	|
	|-RVA: 0x21914EC Offset: 0x21914EC VA: 0x21914EC
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, bool>>..ctor
	|
	|-RVA: 0x21916C4 Offset: 0x21916C4 VA: 0x21916C4
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, double>>..ctor
	|
	|-RVA: 0x2191894 Offset: 0x2191894 VA: 0x2191894
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, int>>..ctor
	|
	|-RVA: 0x2191A64 Offset: 0x2191A64 VA: 0x2191A64
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, Int32Enum>>..ctor
	|
	|-RVA: 0x2191C3C Offset: 0x2191C3C VA: 0x2191C3C
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, object>>..ctor
	|
	|-RVA: 0x2191E0C Offset: 0x2191E0C VA: 0x2191E0C
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, float>>..ctor
	|
	|-RVA: 0x2191FE4 Offset: 0x2191FE4 VA: 0x2191FE4
	|-Array.EmptyInternalEnumerator<KeyValuePair<long, object>>..ctor
	|
	|-RVA: 0x21921BC Offset: 0x21921BC VA: 0x21921BC
	|-Array.EmptyInternalEnumerator<KeyValuePair<IntPtr, object>>..ctor
	|
	|-RVA: 0x219239C Offset: 0x219239C VA: 0x219239C
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, ES2Header>>..ctor
	|
	|-RVA: 0x2192584 Offset: 0x2192584 VA: 0x2192584
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, ES2Tag>>..ctor
	|
	|-RVA: 0x219276C Offset: 0x219276C VA: 0x219276C
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, XPathNodeRef>>..ctor
	|
	|-RVA: 0x2192958 Offset: 0x2192958 VA: 0x2192958
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, SQLiteConnection.IndexInfo>>..ctor
	|
	|-RVA: 0x2192B30 Offset: 0x2192B30 VA: 0x2192B30
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, bool>>..ctor
	|
	|-RVA: 0x2192D08 Offset: 0x2192D08 VA: 0x2192D08
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, byte>>..ctor
	|
	|-RVA: 0x2192EF0 Offset: 0x2192EF0 VA: 0x2192EF0
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, Decimal>>..ctor
	|
	|-RVA: 0x21930C8 Offset: 0x21930C8 VA: 0x21930C8
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, double>>..ctor
	|
	|-RVA: 0x21932A0 Offset: 0x21932A0 VA: 0x21932A0
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, short>>..ctor
	|
	|-RVA: 0x2193478 Offset: 0x2193478 VA: 0x2193478
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, int>>..ctor
	|
	|-RVA: 0x2193650 Offset: 0x2193650 VA: 0x2193650
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, Int32Enum>>..ctor
	|
	|-RVA: 0x2193828 Offset: 0x2193828 VA: 0x2193828
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x2193A10 Offset: 0x2193A10 VA: 0x2193A10
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, ResourceLocator>>..ctor
	|
	|-RVA: 0x2193BE8 Offset: 0x2193BE8 VA: 0x2193BE8
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, float>>..ctor
	|
	|-RVA: 0x2193DC0 Offset: 0x2193DC0 VA: 0x2193DC0
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, uint>>..ctor
	|
	|-RVA: 0x2193F98 Offset: 0x2193F98 VA: 0x2193F98
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, UInt32Enum>>..ctor
	|
	|-RVA: 0x2194180 Offset: 0x2194180 VA: 0x2194180
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, Playable>>..ctor
	|
	|-RVA: 0x2194368 Offset: 0x2194368 VA: 0x2194368
	|-Array.EmptyInternalEnumerator<KeyValuePair<HandleRef, object>>..ctor
	|
	|-RVA: 0x2194538 Offset: 0x2194538 VA: 0x2194538
	|-Array.EmptyInternalEnumerator<KeyValuePair<float, int>>..ctor
	|
	|-RVA: 0x2194708 Offset: 0x2194708 VA: 0x2194708
	|-Array.EmptyInternalEnumerator<KeyValuePair<uint, int>>..ctor
	|
	|-RVA: 0x21948E0 Offset: 0x21948E0 VA: 0x21948E0
	|-Array.EmptyInternalEnumerator<KeyValuePair<uint, object>>..ctor
	|
	|-RVA: 0x2194AC8 Offset: 0x2194AC8 VA: 0x2194AC8
	|-Array.EmptyInternalEnumerator<KeyValuePair<ValueTuple<object, int>, object>>..ctor
	|
	|-RVA: 0x2194CA0 Offset: 0x2194CA0 VA: 0x2194CA0
	|-Array.EmptyInternalEnumerator<KeyValuePair<TerrainUtility.TerrainMap.TileCoord, object>>..ctor
	|
	|-RVA: 0x2194E80 Offset: 0x2194E80 VA: 0x2194E80
	|-Array.EmptyInternalEnumerator<KeyValuePair<Vector2Int, HalfEdgeMesh.HalfEdge>>..ctor
	|
	|-RVA: 0x2195060 Offset: 0x2195060 VA: 0x2195060
	|-Array.EmptyInternalEnumerator<KeyValuePair<Vector3, HalfEdgeMesh.Vertex>>..ctor
	|
	|-RVA: 0x2195248 Offset: 0x2195248 VA: 0x2195248
	|-Array.EmptyInternalEnumerator<KeyValuePair<Vector3, Vector3>>..ctor
	|
	|-RVA: 0x2195430 Offset: 0x2195430 VA: 0x2195430
	|-Array.EmptyInternalEnumerator<Hashtable.bucket>..ctor
	|
	|-RVA: 0x2195608 Offset: 0x2195608 VA: 0x2195608
	|-Array.EmptyInternalEnumerator<AttributeCollection.AttributeEntry>..ctor
	|
	|-RVA: 0x21957E0 Offset: 0x21957E0 VA: 0x21957E0
	|-Array.EmptyInternalEnumerator<DataError.ColumnError>..ctor
	|
	|-RVA: 0x21959B8 Offset: 0x21959B8 VA: 0x21959B8
	|-Array.EmptyInternalEnumerator<ExpressionParser.ReservedWords>..ctor
	|
	|-RVA: 0x2195B90 Offset: 0x2195B90 VA: 0x2195B90
	|-Array.EmptyInternalEnumerator<IndexField>..ctor
	|
	|-RVA: 0x2195D70 Offset: 0x2195D70 VA: 0x2195D70
	|-Array.EmptyInternalEnumerator<RBTree.Node<int>>..ctor
	|
	|-RVA: 0x2195F5C Offset: 0x2195F5C VA: 0x2195F5C
	|-Array.EmptyInternalEnumerator<RBTree.Node<object>>..ctor
	|
	|-RVA: 0x219612C Offset: 0x219612C VA: 0x219612C
	|-Array.EmptyInternalEnumerator<SqlBinary>..ctor
	|
	|-RVA: 0x21962FC Offset: 0x21962FC VA: 0x21962FC
	|-Array.EmptyInternalEnumerator<SqlBoolean>..ctor
	|
	|-RVA: 0x21964CC Offset: 0x21964CC VA: 0x21964CC
	|-Array.EmptyInternalEnumerator<SqlByte>..ctor
	|
	|-RVA: 0x21966A8 Offset: 0x21966A8 VA: 0x21966A8
	|-Array.EmptyInternalEnumerator<SqlDateTime>..ctor
	|
	|-RVA: 0x2196890 Offset: 0x2196890 VA: 0x2196890
	|-Array.EmptyInternalEnumerator<SqlDecimal>..ctor
	|
	|-RVA: 0x2196A68 Offset: 0x2196A68 VA: 0x2196A68
	|-Array.EmptyInternalEnumerator<SqlDouble>..ctor
	|
	|-RVA: 0x2196C38 Offset: 0x2196C38 VA: 0x2196C38
	|-Array.EmptyInternalEnumerator<SqlGuid>..ctor
	|
	|-RVA: 0x2196E08 Offset: 0x2196E08 VA: 0x2196E08
	|-Array.EmptyInternalEnumerator<SqlInt16>..ctor
	|
	|-RVA: 0x2196FD8 Offset: 0x2196FD8 VA: 0x2196FD8
	|-Array.EmptyInternalEnumerator<SqlInt32>..ctor
	|
	|-RVA: 0x21971B0 Offset: 0x21971B0 VA: 0x21971B0
	|-Array.EmptyInternalEnumerator<SqlInt64>..ctor
	|
	|-RVA: 0x2197388 Offset: 0x2197388 VA: 0x2197388
	|-Array.EmptyInternalEnumerator<SqlMoney>..ctor
	|
	|-RVA: 0x2197558 Offset: 0x2197558 VA: 0x2197558
	|-Array.EmptyInternalEnumerator<SqlSingle>..ctor
	|
	|-RVA: 0x2197738 Offset: 0x2197738 VA: 0x2197738
	|-Array.EmptyInternalEnumerator<SqlString>..ctor
	|
	|-RVA: 0x2197908 Offset: 0x2197908 VA: 0x2197908
	|-Array.EmptyInternalEnumerator<DateTime>..ctor
	|
	|-RVA: 0x2197AE0 Offset: 0x2197AE0 VA: 0x2197AE0
	|-Array.EmptyInternalEnumerator<DateTimeOffset>..ctor
	|
	|-RVA: 0x2197CB8 Offset: 0x2197CB8 VA: 0x2197CB8
	|-Array.EmptyInternalEnumerator<Decimal>..ctor
	|
	|-RVA: 0x2197E88 Offset: 0x2197E88 VA: 0x2197E88
	|-Array.EmptyInternalEnumerator<double>..ctor
	|
	|-RVA: 0x2198060 Offset: 0x2198060 VA: 0x2198060
	|-Array.EmptyInternalEnumerator<BindingRestrictions.TestBuilder.AndNode>..ctor
	|
	|-RVA: 0x2198230 Offset: 0x2198230 VA: 0x2198230
	|-Array.EmptyInternalEnumerator<CalendricalCalculationsHelper.EphemerisCorrectionAlgorithmMap>..ctor
	|
	|-RVA: 0x2198408 Offset: 0x2198408 VA: 0x2198408
	|-Array.EmptyInternalEnumerator<InternalCodePageDataItem>..ctor
	|
	|-RVA: 0x21985E0 Offset: 0x21985E0 VA: 0x21985E0
	|-Array.EmptyInternalEnumerator<InternalEncodingDataItem>..ctor
	|
	|-RVA: 0x21987C8 Offset: 0x21987C8 VA: 0x21987C8
	|-Array.EmptyInternalEnumerator<TimeSpanParse.TimeSpanToken>..ctor
	|
	|-RVA: 0x21989A0 Offset: 0x21989A0 VA: 0x21989A0
	|-Array.EmptyInternalEnumerator<UmAlQuraCalendar.DateMapping>..ctor
	|
	|-RVA: 0x2198B78 Offset: 0x2198B78 VA: 0x2198B78
	|-Array.EmptyInternalEnumerator<Guid>..ctor
	|
	|-RVA: 0x2198D50 Offset: 0x2198D50 VA: 0x2198D50
	|-Array.EmptyInternalEnumerator<ZipGenericExtraField>..ctor
	|
	|-RVA: 0x2198F20 Offset: 0x2198F20 VA: 0x2198F20
	|-Array.EmptyInternalEnumerator<short>..ctor
	|
	|-RVA: 0x21990F0 Offset: 0x21990F0 VA: 0x21990F0
	|-Array.EmptyInternalEnumerator<int>..ctor
	|
	|-RVA: 0x21992C0 Offset: 0x21992C0 VA: 0x21992C0
	|-Array.EmptyInternalEnumerator<Int32Enum>..ctor
	|
	|-RVA: 0x2199490 Offset: 0x2199490 VA: 0x2199490
	|-Array.EmptyInternalEnumerator<long>..ctor
	|
	|-RVA: 0x2199660 Offset: 0x2199660 VA: 0x2199660
	|-Array.EmptyInternalEnumerator<IntPtr>..ctor
	|
	|-RVA: 0x2199838 Offset: 0x2199838 VA: 0x2199838
	|-Array.EmptyInternalEnumerator<InterpretedFrameInfo>..ctor
	|
	|-RVA: 0x2199A10 Offset: 0x2199A10 VA: 0x2199A10
	|-Array.EmptyInternalEnumerator<LocalDefinition>..ctor
	|
	|-RVA: 0x2199BEC Offset: 0x2199BEC VA: 0x2199BEC
	|-Array.EmptyInternalEnumerator<RuntimeLabel>..ctor
	|
	|-RVA: 0x2199DC4 Offset: 0x2199DC4 VA: 0x2199DC4
	|-Array.EmptyInternalEnumerator<Set.Slot<LeagueWeekNumInfo>>..ctor
	|
	|-RVA: 0x2199FA0 Offset: 0x2199FA0 VA: 0x2199FA0
	|-Array.EmptyInternalEnumerator<Set.Slot<char>>..ctor
	|
	|-RVA: 0x219A17C Offset: 0x219A17C VA: 0x219A17C
	|-Array.EmptyInternalEnumerator<Set.Slot<int>>..ctor
	|
	|-RVA: 0x219A364 Offset: 0x219A364 VA: 0x219A364
	|-Array.EmptyInternalEnumerator<Set.Slot<object>>..ctor
	|
	|-RVA: 0x219A53C Offset: 0x219A53C VA: 0x219A53C
	|-Array.EmptyInternalEnumerator<CookieTokenizer.RecognizedAttribute>..ctor
	|
	|-RVA: 0x219A714 Offset: 0x219A714 VA: 0x219A714
	|-Array.EmptyInternalEnumerator<HeaderVariantInfo>..ctor
	|
	|-RVA: 0x219A8EC Offset: 0x219A8EC VA: 0x219A8EC
	|-Array.EmptyInternalEnumerator<Socket.WSABUF>..ctor
	|
	|-RVA: 0x219AAC4 Offset: 0x219AAC4 VA: 0x219AAC4
	|-Array.EmptyInternalEnumerator<BigInteger>..ctor
	|
	|-RVA: 0x219AC54 Offset: 0x219AC54 VA: 0x219AC54
	|-Array.EmptyInternalEnumerator<object>..ctor
	|
	|-RVA: 0x219AE2C Offset: 0x219AE2C VA: 0x219AE2C
	|-Array.EmptyInternalEnumerator<ParameterizedStrings.FormatParam>..ctor
	|
	|-RVA: 0x219B014 Offset: 0x219B014 VA: 0x219B014
	|-Array.EmptyInternalEnumerator<CustomAttributeNamedArgument>..ctor
	|
	|-RVA: 0x219B1EC Offset: 0x219B1EC VA: 0x219B1EC
	|-Array.EmptyInternalEnumerator<CustomAttributeTypedArgument>..ctor
	|
	|-RVA: 0x219B3BC Offset: 0x219B3BC VA: 0x219B3BC
	|-Array.EmptyInternalEnumerator<ParameterModifier>..ctor
	|
	|-RVA: 0x219B594 Offset: 0x219B594 VA: 0x219B594
	|-Array.EmptyInternalEnumerator<ResourceLocator>..ctor
	|
	|-RVA: 0x219B76C Offset: 0x219B76C VA: 0x219B76C
	|-Array.EmptyInternalEnumerator<Ephemeron>..ctor
	|
	|-RVA: 0x219B93C Offset: 0x219B93C VA: 0x219B93C
	|-Array.EmptyInternalEnumerator<GCHandle>..ctor
	|
	|-RVA: 0x219BB14 Offset: 0x219BB14 VA: 0x219BB14
	|-Array.EmptyInternalEnumerator<HandleRef>..ctor
	|
	|-RVA: 0x219BCE4 Offset: 0x219BCE4 VA: 0x219BCE4
	|-Array.EmptyInternalEnumerator<sbyte>..ctor
	|
	|-RVA: 0x219BEBC Offset: 0x219BEBC VA: 0x219BEBC
	|-Array.EmptyInternalEnumerator<X509ChainStatus>..ctor
	|
	|-RVA: 0x219C08C Offset: 0x219C08C VA: 0x219C08C
	|-Array.EmptyInternalEnumerator<float>..ctor
	|
	|-RVA: 0x219C268 Offset: 0x219C268 VA: 0x219C268
	|-Array.EmptyInternalEnumerator<RegexCharClass.LowerCaseMapping>..ctor
	|
	|-RVA: 0x219C450 Offset: 0x219C450 VA: 0x219C450
	|-Array.EmptyInternalEnumerator<CancellationTokenRegistration>..ctor
	|
	|-RVA: 0x219C620 Offset: 0x219C620 VA: 0x219C620
	|-Array.EmptyInternalEnumerator<TimeSpan>..ctor
	|
	|-RVA: 0x219C7F0 Offset: 0x219C7F0 VA: 0x219C7F0
	|-Array.EmptyInternalEnumerator<ushort>..ctor
	|
	|-RVA: 0x219C9C0 Offset: 0x219C9C0 VA: 0x219C9C0
	|-Array.EmptyInternalEnumerator<UInt16Enum>..ctor
	|
	|-RVA: 0x219CB90 Offset: 0x219CB90 VA: 0x219CB90
	|-Array.EmptyInternalEnumerator<uint>..ctor
	|
	|-RVA: 0x219CD60 Offset: 0x219CD60 VA: 0x219CD60
	|-Array.EmptyInternalEnumerator<UInt32Enum>..ctor
	|
	|-RVA: 0x219CF30 Offset: 0x219CF30 VA: 0x219CF30
	|-Array.EmptyInternalEnumerator<ulong>..ctor
	|
	|-RVA: 0x219D108 Offset: 0x219D108 VA: 0x219D108
	|-Array.EmptyInternalEnumerator<ValueTuple<int, object>>..ctor
	|
	|-RVA: 0x219D2E0 Offset: 0x219D2E0 VA: 0x219D2E0
	|-Array.EmptyInternalEnumerator<ValueTuple<object, int>>..ctor
	|
	|-RVA: 0x219D4C8 Offset: 0x219D4C8 VA: 0x219D4C8
	|-Array.EmptyInternalEnumerator<ValueTuple<object, ValueTuple<object, int>>>..ctor
	|
	|-RVA: 0x219D6A0 Offset: 0x219D6A0 VA: 0x219D6A0
	|-Array.EmptyInternalEnumerator<ValueTuple<float, object>>..ctor
	|
	|-RVA: 0x219D878 Offset: 0x219D878 VA: 0x219D878
	|-Array.EmptyInternalEnumerator<XHashtable.XHashtableState.Entry<object>>..ctor
	|
	|-RVA: 0x219DA50 Offset: 0x219DA50 VA: 0x219DA50
	|-Array.EmptyInternalEnumerator<FacetsChecker.FacetsCompiler.Map>..ctor
	|
	|-RVA: 0x219DC28 Offset: 0x219DC28 VA: 0x219DC28
	|-Array.EmptyInternalEnumerator<RangePositionInfo>..ctor
	|
	|-RVA: 0x219DE14 Offset: 0x219DE14 VA: 0x219DE14
	|-Array.EmptyInternalEnumerator<SequenceNode.SequenceConstructPosContext>..ctor
	|
	|-RVA: 0x219DFEC Offset: 0x219DFEC VA: 0x219DFEC
	|-Array.EmptyInternalEnumerator<XmlSchemaObjectTable.XmlSchemaObjectEntry>..ctor
	|
	|-RVA: 0x219E1D8 Offset: 0x219E1D8 VA: 0x219E1D8
	|-Array.EmptyInternalEnumerator<XmlEventCache.XmlEvent>..ctor
	|
	|-RVA: 0x219E3C0 Offset: 0x219E3C0 VA: 0x219E3C0
	|-Array.EmptyInternalEnumerator<XmlNamespaceManager.NamespaceDeclaration>..ctor
	|
	|-RVA: 0x219E598 Offset: 0x219E598 VA: 0x219E598
	|-Array.EmptyInternalEnumerator<XmlNodeReaderNavigator.VirtualAttribute>..ctor
	|
	|-RVA: 0x219E780 Offset: 0x219E780 VA: 0x219E780
	|-Array.EmptyInternalEnumerator<XmlSqlBinaryReader.AttrInfo>..ctor
	|
	|-RVA: 0x219E968 Offset: 0x219E968 VA: 0x219E968
	|-Array.EmptyInternalEnumerator<XmlSqlBinaryReader.ElemInfo>..ctor
	|
	|-RVA: 0x219EB50 Offset: 0x219EB50 VA: 0x219EB50
	|-Array.EmptyInternalEnumerator<XmlSqlBinaryReader.QName>..ctor
	|
	|-RVA: 0x219ED38 Offset: 0x219ED38 VA: 0x219ED38
	|-Array.EmptyInternalEnumerator<XmlTextReaderImpl.ParsingState>..ctor
	|
	|-RVA: 0x219EF20 Offset: 0x219EF20 VA: 0x219EF20
	|-Array.EmptyInternalEnumerator<XmlTextWriter.Namespace>..ctor
	|
	|-RVA: 0x219F114 Offset: 0x219F114 VA: 0x219F114
	|-Array.EmptyInternalEnumerator<XmlTextWriter.TagInfo>..ctor
	|
	|-RVA: 0x219F2F4 Offset: 0x219F2F4 VA: 0x219F2F4
	|-Array.EmptyInternalEnumerator<XmlWellFormedWriter.AttrName>..ctor
	|
	|-RVA: 0x219F4DC Offset: 0x219F4DC VA: 0x219F4DC
	|-Array.EmptyInternalEnumerator<XmlWellFormedWriter.ElementScope>..ctor
	|
	|-RVA: 0x219F6C4 Offset: 0x219F6C4 VA: 0x219F6C4
	|-Array.EmptyInternalEnumerator<XmlWellFormedWriter.Namespace>..ctor
	|
	|-RVA: 0x219F8B8 Offset: 0x219F8B8 VA: 0x219F8B8
	|-Array.EmptyInternalEnumerator<MaterialReference>..ctor
	|
	|-RVA: 0x19DC63C Offset: 0x19DC63C VA: 0x19DC63C
	|-Array.EmptyInternalEnumerator<RichTextTagAttribute>..ctor
	|
	|-RVA: 0x19DC824 Offset: 0x19DC824 VA: 0x19DC824
	|-Array.EmptyInternalEnumerator<TexturePacker.SpriteData>..ctor
	|
	|-RVA: 0x19DCA0C Offset: 0x19DCA0C VA: 0x19DCA0C
	|-Array.EmptyInternalEnumerator<TMP_CharacterInfo>..ctor
	|
	|-RVA: 0x19DCBE4 Offset: 0x19DCBE4 VA: 0x19DCBE4
	|-Array.EmptyInternalEnumerator<TMP_FontWeightPair>..ctor
	|
	|-RVA: 0x19DCDCC Offset: 0x19DCDCC VA: 0x19DCDCC
	|-Array.EmptyInternalEnumerator<TMP_LineInfo>..ctor
	|
	|-RVA: 0x19DCFB8 Offset: 0x19DCFB8 VA: 0x19DCFB8
	|-Array.EmptyInternalEnumerator<TMP_LinkInfo>..ctor
	|
	|-RVA: 0x19DD1A0 Offset: 0x19DD1A0 VA: 0x19DD1A0
	|-Array.EmptyInternalEnumerator<TMP_MeshInfo>..ctor
	|
	|-RVA: 0x19DD388 Offset: 0x19DD388 VA: 0x19DD388
	|-Array.EmptyInternalEnumerator<TMP_PageInfo>..ctor
	|
	|-RVA: 0x19DD564 Offset: 0x19DD564 VA: 0x19DD564
	|-Array.EmptyInternalEnumerator<TMP_Text.UnicodeChar>..ctor
	|
	|-RVA: 0x19DD74C Offset: 0x19DD74C VA: 0x19DD74C
	|-Array.EmptyInternalEnumerator<TMP_WordInfo>..ctor
	|
	|-RVA: 0x19DD924 Offset: 0x19DD924 VA: 0x19DD924
	|-Array.EmptyInternalEnumerator<MoreButton.PopupMenuItem>..ctor
	|
	|-RVA: 0x19DDB0C Offset: 0x19DDB0C VA: 0x19DDB0C
	|-Array.EmptyInternalEnumerator<Settings.NotificationProfile>..ctor
	|
	|-RVA: 0x19DDCDC Offset: 0x19DDCDC VA: 0x19DDCDC
	|-Array.EmptyInternalEnumerator<AnimatorClipInfo>..ctor
	|
	|-RVA: 0x19DDEB4 Offset: 0x19DDEB4 VA: 0x19DDEB4
	|-Array.EmptyInternalEnumerator<BeforeRenderHelper.OrderBlock>..ctor
	|
	|-RVA: 0x19DE094 Offset: 0x19DE094 VA: 0x19DE094
	|-Array.EmptyInternalEnumerator<BoneWeight>..ctor
	|
	|-RVA: 0x19DE270 Offset: 0x19DE270 VA: 0x19DE270
	|-Array.EmptyInternalEnumerator<BoundingSphere>..ctor
	|
	|-RVA: 0x19DE440 Offset: 0x19DE440 VA: 0x19DE440
	|-Array.EmptyInternalEnumerator<Color32>..ctor
	|
	|-RVA: 0x19DE61C Offset: 0x19DE61C VA: 0x19DE61C
	|-Array.EmptyInternalEnumerator<Color>..ctor
	|
	|-RVA: 0x19DE804 Offset: 0x19DE804 VA: 0x19DE804
	|-Array.EmptyInternalEnumerator<CombineInstance>..ctor
	|
	|-RVA: 0x19DE9F8 Offset: 0x19DE9F8 VA: 0x19DE9F8
	|-Array.EmptyInternalEnumerator<ContactPoint2D>..ctor
	|
	|-RVA: 0x19DEBE4 Offset: 0x19DEBE4 VA: 0x19DEBE4
	|-Array.EmptyInternalEnumerator<ContactPoint>..ctor
	|
	|-RVA: 0x19DEDCC Offset: 0x19DEDCC VA: 0x19DEDCC
	|-Array.EmptyInternalEnumerator<RaycastResult>..ctor
	|
	|-RVA: 0x19DEFB4 Offset: 0x19DEFB4 VA: 0x19DEFB4
	|-Array.EmptyInternalEnumerator<LightDataGI>..ctor
	|
	|-RVA: 0x19DF190 Offset: 0x19DF190 VA: 0x19DF190
	|-Array.EmptyInternalEnumerator<RenderGraphMutableResource>..ctor
	|
	|-RVA: 0x19DF360 Offset: 0x19DF360 VA: 0x19DF360
	|-Array.EmptyInternalEnumerator<RenderGraphResource>..ctor
	|
	|-RVA: 0x19DF548 Offset: 0x19DF548 VA: 0x19DF548
	|-Array.EmptyInternalEnumerator<RenderGraphResourceRegistry.RendererListResource>..ctor
	|
	|-RVA: 0x19DF730 Offset: 0x19DF730 VA: 0x19DF730
	|-Array.EmptyInternalEnumerator<RenderGraphResourceRegistry.TextureResource>..ctor
	|
	|-RVA: 0x19DF918 Offset: 0x19DF918 VA: 0x19DF918
	|-Array.EmptyInternalEnumerator<ContourVertex>..ctor
	|
	|-RVA: 0x19DFB04 Offset: 0x19DFB04 VA: 0x19DFB04
	|-Array.EmptyInternalEnumerator<Light2DBlendStyle>..ctor
	|
	|-RVA: 0x19DFCEC Offset: 0x19DFCEC VA: 0x19DFCEC
	|-Array.EmptyInternalEnumerator<ShadowUtility.Edge>..ctor
	|
	|-RVA: 0x19DFEBC Offset: 0x19DFEBC VA: 0x19DFEBC
	|-Array.EmptyInternalEnumerator<TerrainUtility.TerrainMap.TileCoord>..ctor
	|
	|-RVA: 0x19E008C Offset: 0x19E008C VA: 0x19E008C
	|-Array.EmptyInternalEnumerator<GradientAlphaKey>..ctor
	|
	|-RVA: 0x19E0274 Offset: 0x19E0274 VA: 0x19E0274
	|-Array.EmptyInternalEnumerator<GradientColorKey>..ctor
	|
	|-RVA: 0x19E045C Offset: 0x19E045C VA: 0x19E045C
	|-Array.EmptyInternalEnumerator<Keyframe>..ctor
	|
	|-RVA: 0x19E062C Offset: 0x19E062C VA: 0x19E062C
	|-Array.EmptyInternalEnumerator<LayerMask>..ctor
	|
	|-RVA: 0x19E0818 Offset: 0x19E0818 VA: 0x19E0818
	|-Array.EmptyInternalEnumerator<PlayerLoopSystem>..ctor
	|
	|-RVA: 0x19E0A00 Offset: 0x19E0A00 VA: 0x19E0A00
	|-Array.EmptyInternalEnumerator<Matrix4x4>..ctor
	|
	|-RVA: 0x19E0BE8 Offset: 0x19E0BE8 VA: 0x19E0BE8
	|-Array.EmptyInternalEnumerator<ParticleSystem.Particle>..ctor
	|
	|-RVA: 0x19E0DC4 Offset: 0x19E0DC4 VA: 0x19E0DC4
	|-Array.EmptyInternalEnumerator<Plane>..ctor
	|
	|-RVA: 0x19E0F9C Offset: 0x19E0F9C VA: 0x19E0F9C
	|-Array.EmptyInternalEnumerator<Playable>..ctor
	|
	|-RVA: 0x19E117C Offset: 0x19E117C VA: 0x19E117C
	|-Array.EmptyInternalEnumerator<PlayableBinding>..ctor
	|
	|-RVA: 0x19E1358 Offset: 0x19E1358 VA: 0x19E1358
	|-Array.EmptyInternalEnumerator<Quaternion>..ctor
	|
	|-RVA: 0x19E1544 Offset: 0x19E1544 VA: 0x19E1544
	|-Array.EmptyInternalEnumerator<RaycastHit2D>..ctor
	|
	|-RVA: 0x19E172C Offset: 0x19E172C VA: 0x19E172C
	|-Array.EmptyInternalEnumerator<RaycastHit>..ctor
	|
	|-RVA: 0x19E1908 Offset: 0x19E1908 VA: 0x19E1908
	|-Array.EmptyInternalEnumerator<BatchVisibility>..ctor
	|
	|-RVA: 0x19E1AF4 Offset: 0x19E1AF4 VA: 0x19E1AF4
	|-Array.EmptyInternalEnumerator<RenderTargetIdentifier>..ctor
	|
	|-RVA: 0x19E1CC4 Offset: 0x19E1CC4 VA: 0x19E1CC4
	|-Array.EmptyInternalEnumerator<ShaderKeyword>..ctor
	|
	|-RVA: 0x19E1E94 Offset: 0x19E1E94 VA: 0x19E1E94
	|-Array.EmptyInternalEnumerator<ShaderTagId>..ctor
	|
	|-RVA: 0x19E2064 Offset: 0x19E2064 VA: 0x19E2064
	|-Array.EmptyInternalEnumerator<RenderTargetHandle>..ctor
	|
	|-RVA: 0x19E224C Offset: 0x19E224C VA: 0x19E224C
	|-Array.EmptyInternalEnumerator<ShaderInput.LightData>..ctor
	|
	|-RVA: 0x19E2434 Offset: 0x19E2434 VA: 0x19E2434
	|-Array.EmptyInternalEnumerator<ShaderInput.ShadowData>..ctor
	|
	|-RVA: 0x19E261C Offset: 0x19E261C VA: 0x19E261C
	|-Array.EmptyInternalEnumerator<ShadowSliceData>..ctor
	|
	|-RVA: 0x19E2804 Offset: 0x19E2804 VA: 0x19E2804
	|-Array.EmptyInternalEnumerator<VisibleLight>..ctor
	|
	|-RVA: 0x19E29DC Offset: 0x19E29DC VA: 0x19E29DC
	|-Array.EmptyInternalEnumerator<SendMouseEvents.HitInfo>..ctor
	|
	|-RVA: 0x19E2BAC Offset: 0x19E2BAC VA: 0x19E2BAC
	|-Array.EmptyInternalEnumerator<SortingLayer>..ctor
	|
	|-RVA: 0x19E2D84 Offset: 0x19E2D84 VA: 0x19E2D84
	|-Array.EmptyInternalEnumerator<GlyphRect>..ctor
	|
	|-RVA: 0x19E2F6C Offset: 0x19E2F6C VA: 0x19E2F6C
	|-Array.EmptyInternalEnumerator<GlyphMarshallingStruct>..ctor
	|
	|-RVA: 0x19E3154 Offset: 0x19E3154 VA: 0x19E3154
	|-Array.EmptyInternalEnumerator<GlyphPairAdjustmentRecord>..ctor
	|
	|-RVA: 0x19E3340 Offset: 0x19E3340 VA: 0x19E3340
	|-Array.EmptyInternalEnumerator<AnimationOutputWeightProcessor.WeightInfo>..ctor
	|
	|-RVA: 0x19E3528 Offset: 0x19E3528 VA: 0x19E3528
	|-Array.EmptyInternalEnumerator<IntervalTreeNode>..ctor
	|
	|-RVA: 0x19E3710 Offset: 0x19E3710 VA: 0x19E3710
	|-Array.EmptyInternalEnumerator<IntervalTree.Entry<object>>..ctor
	|
	|-RVA: 0x19E38F8 Offset: 0x19E38F8 VA: 0x19E38F8
	|-Array.EmptyInternalEnumerator<TimeNotificationBehaviour.NotificationEntry>..ctor
	|
	|-RVA: 0x19E3AE0 Offset: 0x19E3AE0 VA: 0x19E3AE0
	|-Array.EmptyInternalEnumerator<Touch>..ctor
	|
	|-RVA: 0x19E3CC8 Offset: 0x19E3CC8 VA: 0x19E3CC8
	|-Array.EmptyInternalEnumerator<ColorBlock>..ctor
	|
	|-RVA: 0x19E3EB4 Offset: 0x19E3EB4 VA: 0x19E3EB4
	|-Array.EmptyInternalEnumerator<Navigation>..ctor
	|
	|-RVA: 0x19E4094 Offset: 0x19E4094 VA: 0x19E4094
	|-Array.EmptyInternalEnumerator<SpriteState>..ctor
	|
	|-RVA: 0x19E4270 Offset: 0x19E4270 VA: 0x19E4270
	|-Array.EmptyInternalEnumerator<UICharInfo>..ctor
	|
	|-RVA: 0x19E4448 Offset: 0x19E4448 VA: 0x19E4448
	|-Array.EmptyInternalEnumerator<UILineInfo>..ctor
	|
	|-RVA: 0x19E4630 Offset: 0x19E4630 VA: 0x19E4630
	|-Array.EmptyInternalEnumerator<UIVertex>..ctor
	|
	|-RVA: 0x19E4818 Offset: 0x19E4818 VA: 0x19E4818
	|-Array.EmptyInternalEnumerator<UnitySynchronizationContext.WorkRequest>..ctor
	|
	|-RVA: 0x19E49E8 Offset: 0x19E49E8 VA: 0x19E49E8
	|-Array.EmptyInternalEnumerator<Vector2>..ctor
	|
	|-RVA: 0x19E4BB8 Offset: 0x19E4BB8 VA: 0x19E4BB8
	|-Array.EmptyInternalEnumerator<Vector2Int>..ctor
	|
	|-RVA: 0x19E4D94 Offset: 0x19E4D94 VA: 0x19E4D94
	|-Array.EmptyInternalEnumerator<Vector3>..ctor
	|
	|-RVA: 0x19E4F70 Offset: 0x19E4F70 VA: 0x19E4F70
	|-Array.EmptyInternalEnumerator<Vector3Int>..ctor
	|
	|-RVA: 0x19E514C Offset: 0x19E514C VA: 0x19E514C
	|-Array.EmptyInternalEnumerator<Vector4>..ctor
	|
	|-RVA: 0x19E531C Offset: 0x19E531C VA: 0x19E531C
	|-Array.EmptyInternalEnumerator<jvalue>..ctor
	|
	|-RVA: 0x19E5504 Offset: 0x19E5504 VA: 0x19E5504
	|-Array.EmptyInternalEnumerator<paragraph>..ctor
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23FAA48 Offset: 0x23FAA48 VA: 0x23FAA48
	|-Array.EmptyInternalEnumerator<BidStackData>..cctor
	|
	|-RVA: 0x23FAC20 Offset: 0x23FAC20 VA: 0x23FAC20
	|-Array.EmptyInternalEnumerator<ButtonInfo>..cctor
	|
	|-RVA: 0x23FAE08 Offset: 0x23FAE08 VA: 0x23FAE08
	|-Array.EmptyInternalEnumerator<CandleChartData.CandleValue>..cctor
	|
	|-RVA: 0x23FAFE0 Offset: 0x23FAFE0 VA: 0x23FAFE0
	|-Array.EmptyInternalEnumerator<ChartSparseDataSource.KeyElement>..cctor
	|
	|-RVA: 0x23FB1B0 Offset: 0x23FB1B0 VA: 0x23FB1B0
	|-Array.EmptyInternalEnumerator<ChartItemIndex>..cctor
	|
	|-RVA: 0x23FB388 Offset: 0x23FB388 VA: 0x23FB388
	|-Array.EmptyInternalEnumerator<DoubleVector2>..cctor
	|
	|-RVA: 0x23FB564 Offset: 0x23FB564 VA: 0x23FB564
	|-Array.EmptyInternalEnumerator<DoubleVector3>..cctor
	|
	|-RVA: 0x23FB74C Offset: 0x23FB74C VA: 0x23FB74C
	|-Array.EmptyInternalEnumerator<MixedSeriesGenericValue>..cctor
	|
	|-RVA: 0x23FB91C Offset: 0x23FB91C VA: 0x23FB91C
	|-Array.EmptyInternalEnumerator<ChosenLeague.ClubValue>..cctor
	|
	|-RVA: 0x23FBAF4 Offset: 0x23FBAF4 VA: 0x23FBAF4
	|-Array.EmptyInternalEnumerator<CameraState.CustomBlendable>..cctor
	|
	|-RVA: 0x23FBCD4 Offset: 0x23FBCD4 VA: 0x23FBCD4
	|-Array.EmptyInternalEnumerator<CinemachineBlendListCamera.Instruction>..cctor
	|
	|-RVA: 0x23FBEB4 Offset: 0x23FBEB4 VA: 0x23FBEB4
	|-Array.EmptyInternalEnumerator<CinemachineBlenderSettings.CustomBlend>..cctor
	|
	|-RVA: 0x23FC084 Offset: 0x23FC084 VA: 0x23FC084
	|-Array.EmptyInternalEnumerator<CinemachineClearShot.Pair>..cctor
	|
	|-RVA: 0x23FC254 Offset: 0x23FC254 VA: 0x23FC254
	|-Array.EmptyInternalEnumerator<CinemachineFreeLook.Orbit>..cctor
	|
	|-RVA: 0x23FC43C Offset: 0x23FC43C VA: 0x23FC43C
	|-Array.EmptyInternalEnumerator<CinemachinePath.Waypoint>..cctor
	|
	|-RVA: 0x23FC618 Offset: 0x23FC618 VA: 0x23FC618
	|-Array.EmptyInternalEnumerator<CinemachineSmoothPath.Waypoint>..cctor
	|
	|-RVA: 0x23FC7E8 Offset: 0x23FC7E8 VA: 0x23FC7E8
	|-Array.EmptyInternalEnumerator<CinemachineStateDrivenCamera.HashPair>..cctor
	|
	|-RVA: 0x23FC9D0 Offset: 0x23FC9D0 VA: 0x23FC9D0
	|-Array.EmptyInternalEnumerator<CinemachineStateDrivenCamera.Instruction>..cctor
	|
	|-RVA: 0x23FCBA0 Offset: 0x23FCBA0 VA: 0x23FCBA0
	|-Array.EmptyInternalEnumerator<CinemachineStateDrivenCamera.ParentHash>..cctor
	|
	|-RVA: 0x23FCD78 Offset: 0x23FCD78 VA: 0x23FCD78
	|-Array.EmptyInternalEnumerator<CinemachineTargetGroup.Target>..cctor
	|
	|-RVA: 0x23FCF64 Offset: 0x23FCF64 VA: 0x23FCF64
	|-Array.EmptyInternalEnumerator<NoiseSettings.TransformNoiseParams>..cctor
	|
	|-RVA: 0x23FD14C Offset: 0x23FD14C VA: 0x23FD14C
	|-Array.EmptyInternalEnumerator<HeadingTracker.Item>..cctor
	|
	|-RVA: 0x23FD31C Offset: 0x23FD31C VA: 0x23FD31C
	|-Array.EmptyInternalEnumerator<CompStatsInfo>..cctor
	|
	|-RVA: 0x23FD4F4 Offset: 0x23FD4F4 VA: 0x23FD4F4
	|-Array.EmptyInternalEnumerator<CupTeamsInfo>..cctor
	|
	|-RVA: 0x23FD6CC Offset: 0x23FD6CC VA: 0x23FD6CC
	|-Array.EmptyInternalEnumerator<CupWeekNumInfo>..cctor
	|
	|-RVA: 0x23FD8B4 Offset: 0x23FD8B4 VA: 0x23FD8B4
	|-Array.EmptyInternalEnumerator<ES2Header>..cctor
	|
	|-RVA: 0x23FDAA0 Offset: 0x23FDAA0 VA: 0x23FDAA0
	|-Array.EmptyInternalEnumerator<ES2Tag>..cctor
	|
	|-RVA: 0x23FDC88 Offset: 0x23FDC88 VA: 0x23FDC88
	|-Array.EmptyInternalEnumerator<FacilityBuilding.Paths>..cctor
	|
	|-RVA: 0x23FDE70 Offset: 0x23FDE70 VA: 0x23FDE70
	|-Array.EmptyInternalEnumerator<GifFrames.Frame>..cctor
	|
	|-RVA: 0x23FE048 Offset: 0x23FE048 VA: 0x23FE048
	|-Array.EmptyInternalEnumerator<GifFrames.TextureColors>..cctor
	|
	|-RVA: 0x23FE230 Offset: 0x23FE230 VA: 0x23FE230
	|-Array.EmptyInternalEnumerator<GifImageDesc>..cctor
	|
	|-RVA: 0x23FE40C Offset: 0x23FE40C VA: 0x23FE40C
	|-Array.EmptyInternalEnumerator<GraphPreset.BarChartColour>..cctor
	|
	|-RVA: 0x23FE5E8 Offset: 0x23FE5E8 VA: 0x23FE5E8
	|-Array.EmptyInternalEnumerator<GraphPreset.LineGraphColour>..cctor
	|
	|-RVA: 0x23FE7C4 Offset: 0x23FE7C4 VA: 0x23FE7C4
	|-Array.EmptyInternalEnumerator<GraphPreset.PieChartColour>..cctor
	|
	|-RVA: 0x23FE9A0 Offset: 0x23FE9A0 VA: 0x23FE9A0
	|-Array.EmptyInternalEnumerator<GraphPreset.RadarChartColour>..cctor
	|
	|-RVA: 0x23FEB88 Offset: 0x23FEB88 VA: 0x23FEB88
	|-Array.EmptyInternalEnumerator<GraphVisualData.LineGraphData>..cctor
	|
	|-RVA: 0x23FED58 Offset: 0x23FED58 VA: 0x23FED58
	|-Array.EmptyInternalEnumerator<LeagueWeekNumInfo>..cctor
	|
	|-RVA: 0x23FEF38 Offset: 0x23FEF38 VA: 0x23FEF38
	|-Array.EmptyInternalEnumerator<XPathNode>..cctor
	|
	|-RVA: 0x23FF110 Offset: 0x23FF110 VA: 0x23FF110
	|-Array.EmptyInternalEnumerator<XPathNodeRef>..cctor
	|
	|-RVA: 0x23FF2F8 Offset: 0x23FF2F8 VA: 0x23FF2F8
	|-Array.EmptyInternalEnumerator<ArgumentObject>..cctor
	|
	|-RVA: 0x23FF4D0 Offset: 0x23FF4D0 VA: 0x23FF4D0
	|-Array.EmptyInternalEnumerator<BSYMMGR.TypeArrayKey>..cctor
	|
	|-RVA: 0x23FF6A0 Offset: 0x23FF6A0 VA: 0x23FF6A0
	|-Array.EmptyInternalEnumerator<ConstVal>..cctor
	|
	|-RVA: 0x23FF878 Offset: 0x23FF878 VA: 0x23FF878
	|-Array.EmptyInternalEnumerator<KeyPair<object, object>>..cctor
	|
	|-RVA: 0x23FFA60 Offset: 0x23FFA60 VA: 0x23FFA60
	|-Array.EmptyInternalEnumerator<CodePointIndexer.TableRange>..cctor
	|
	|-RVA: 0x23FFC48 Offset: 0x23FFC48 VA: 0x23FFC48
	|-Array.EmptyInternalEnumerator<JsonPosition>..cctor
	|
	|-RVA: 0x23FFE20 Offset: 0x23FFE20 VA: 0x23FFE20
	|-Array.EmptyInternalEnumerator<StructMultiKey<object, object>>..cctor
	|
	|-RVA: 0x2400000 Offset: 0x2400000 VA: 0x2400000
	|-Array.EmptyInternalEnumerator<Aabb>..cctor
	|
	|-RVA: 0x24001E8 Offset: 0x24001E8 VA: 0x24001E8
	|-Array.EmptyInternalEnumerator<AffineTransform>..cctor
	|
	|-RVA: 0x24003D0 Offset: 0x24003D0 VA: 0x24003D0
	|-Array.EmptyInternalEnumerator<BIHNode>..cctor
	|
	|-RVA: 0x24005B0 Offset: 0x24005B0 VA: 0x24005B0
	|-Array.EmptyInternalEnumerator<CellSpan>..cctor
	|
	|-RVA: 0x2400798 Offset: 0x2400798 VA: 0x2400798
	|-Array.EmptyInternalEnumerator<ColliderRigidbody>..cctor
	|
	|-RVA: 0x2400980 Offset: 0x2400980 VA: 0x2400980
	|-Array.EmptyInternalEnumerator<ColliderShape>..cctor
	|
	|-RVA: 0x2400B60 Offset: 0x2400B60 VA: 0x2400B60
	|-Array.EmptyInternalEnumerator<CollisionMaterial>..cctor
	|
	|-RVA: 0x2400D48 Offset: 0x2400D48 VA: 0x2400D48
	|-Array.EmptyInternalEnumerator<DFNode>..cctor
	|
	|-RVA: 0x2400F18 Offset: 0x2400F18 VA: 0x2400F18
	|-Array.EmptyInternalEnumerator<DistanceFieldHeader>..cctor
	|
	|-RVA: 0x2401104 Offset: 0x2401104 VA: 0x2401104
	|-Array.EmptyInternalEnumerator<Edge>..cctor
	|
	|-RVA: 0x24012EC Offset: 0x24012EC VA: 0x24012EC
	|-Array.EmptyInternalEnumerator<EdgeMeshHeader>..cctor
	|
	|-RVA: 0x24014BC Offset: 0x24014BC VA: 0x24014BC
	|-Array.EmptyInternalEnumerator<HalfEdgeMesh.Face>..cctor
	|
	|-RVA: 0x24016A4 Offset: 0x24016A4 VA: 0x24016A4
	|-Array.EmptyInternalEnumerator<HalfEdgeMesh.HalfEdge>..cctor
	|
	|-RVA: 0x240188C Offset: 0x240188C VA: 0x240188C
	|-Array.EmptyInternalEnumerator<HalfEdgeMesh.Vertex>..cctor
	|
	|-RVA: 0x2401A5C Offset: 0x2401A5C VA: 0x2401A5C
	|-Array.EmptyInternalEnumerator<HeightFieldHeader>..cctor
	|
	|-RVA: 0x2401C34 Offset: 0x2401C34 VA: 0x2401C34
	|-Array.EmptyInternalEnumerator<StructuralConstraint>..cctor
	|
	|-RVA: 0x2401E1C Offset: 0x2401E1C VA: 0x2401E1C
	|-Array.EmptyInternalEnumerator<Triangle>..cctor
	|
	|-RVA: 0x2402004 Offset: 0x2402004 VA: 0x2402004
	|-Array.EmptyInternalEnumerator<TriangleMeshHeader>..cctor
	|
	|-RVA: 0x24021DC Offset: 0x24021DC VA: 0x24021DC
	|-Array.EmptyInternalEnumerator<VInt4>..cctor
	|
	|-RVA: 0x24023C4 Offset: 0x24023C4 VA: 0x24023C4
	|-Array.EmptyInternalEnumerator<Oni.Contact>..cctor
	|
	|-RVA: 0x24025A4 Offset: 0x24025A4 VA: 0x24025A4
	|-Array.EmptyInternalEnumerator<Oni.ProfileInfo>..cctor
	|
	|-RVA: 0x2402784 Offset: 0x2402784 VA: 0x2402784
	|-Array.EmptyInternalEnumerator<PlayerConcernDebug.ClubConcernCount>..cctor
	|
	|-RVA: 0x240296C Offset: 0x240296C VA: 0x240296C
	|-Array.EmptyInternalEnumerator<AnimationWarping.Warp>..cctor
	|
	|-RVA: 0x2402B58 Offset: 0x2402B58 VA: 0x2402B58
	|-Array.EmptyInternalEnumerator<GrounderQuadruped.Foot>..cctor
	|
	|-RVA: 0x2402D40 Offset: 0x2402D40 VA: 0x2402D40
	|-Array.EmptyInternalEnumerator<IKSolverLimb.AxisDirection>..cctor
	|
	|-RVA: 0x2402F18 Offset: 0x2402F18 VA: 0x2402F18
	|-Array.EmptyInternalEnumerator<RuntimeErrorHandler.Log>..cctor
	|
	|-RVA: 0x24030F8 Offset: 0x24030F8 VA: 0x24030F8
	|-Array.EmptyInternalEnumerator<SQLiteConnection.IndexInfo>..cctor
	|
	|-RVA: 0x24032D0 Offset: 0x24032D0 VA: 0x24032D0
	|-Array.EmptyInternalEnumerator<SQLiteConnection.IndexedColumn>..cctor
	|
	|-RVA: 0x24034A8 Offset: 0x24034A8 VA: 0x24034A8
	|-Array.EmptyInternalEnumerator<ArraySegment<byte>>..cctor
	|
	|-RVA: 0x240367C Offset: 0x240367C VA: 0x240367C
	|-Array.EmptyInternalEnumerator<bool>..cctor
	|
	|-RVA: 0x240384C Offset: 0x240384C VA: 0x240384C
	|-Array.EmptyInternalEnumerator<byte>..cctor
	|
	|-RVA: 0x2403A1C Offset: 0x2403A1C VA: 0x2403A1C
	|-Array.EmptyInternalEnumerator<ByteEnum>..cctor
	|
	|-RVA: 0x2403BEC Offset: 0x2403BEC VA: 0x2403BEC
	|-Array.EmptyInternalEnumerator<char>..cctor
	|
	|-RVA: 0x2403DC4 Offset: 0x2403DC4 VA: 0x2403DC4
	|-Array.EmptyInternalEnumerator<DictionaryEntry>..cctor
	|
	|-RVA: 0x2403FA4 Offset: 0x2403FA4 VA: 0x2403FA4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<ChartSparseDataSource.KeyElement, double>>..cctor
	|
	|-RVA: 0x240418C Offset: 0x240418C VA: 0x240418C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<ChartItemIndex, object>>..cctor
	|
	|-RVA: 0x2404374 Offset: 0x2404374 VA: 0x2404374
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<DoubleVector3, KeyValuePair<object, object>>>..cctor
	|
	|-RVA: 0x240455C Offset: 0x240455C VA: 0x240455C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<CompStatsInfo, object>>..cctor
	|
	|-RVA: 0x2404748 Offset: 0x2404748 VA: 0x2404748
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<XPathNodeRef, XPathNodeRef>>..cctor
	|
	|-RVA: 0x2404928 Offset: 0x2404928 VA: 0x2404928
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<BSYMMGR.TypeArrayKey, object>>..cctor
	|
	|-RVA: 0x2404B08 Offset: 0x2404B08 VA: 0x2404B08
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<KeyPair<object, object>, object>>..cctor
	|
	|-RVA: 0x2404CE8 Offset: 0x2404CE8 VA: 0x2404CE8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, CupWeekNumInfo>>..cctor
	|
	|-RVA: 0x2404EC4 Offset: 0x2404EC4 VA: 0x2404EC4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, bool>>..cctor
	|
	|-RVA: 0x24050A0 Offset: 0x24050A0 VA: 0x24050A0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, byte>>..cctor
	|
	|-RVA: 0x2405278 Offset: 0x2405278 VA: 0x2405278
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, int>>..cctor
	|
	|-RVA: 0x2405460 Offset: 0x2405460 VA: 0x2405460
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, object>>..cctor
	|
	|-RVA: 0x2405638 Offset: 0x2405638 VA: 0x2405638
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<byte, float>>..cctor
	|
	|-RVA: 0x2405818 Offset: 0x2405818 VA: 0x2405818
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<KeyValuePair<object, object>, object>>..cctor
	|
	|-RVA: 0x2405A00 Offset: 0x2405A00 VA: 0x2405A00
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<DateTime, int>>..cctor
	|
	|-RVA: 0x2405BE8 Offset: 0x2405BE8 VA: 0x2405BE8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<double, object>>..cctor
	|
	|-RVA: 0x2405DC8 Offset: 0x2405DC8 VA: 0x2405DC8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Guid, object>>..cctor
	|
	|-RVA: 0x2405FA4 Offset: 0x2405FA4 VA: 0x2405FA4
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, byte>>..cctor
	|
	|-RVA: 0x240618C Offset: 0x240618C VA: 0x240618C
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, DateTime>>..cctor
	|
	|-RVA: 0x2406374 Offset: 0x2406374 VA: 0x2406374
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, double>>..cctor
	|
	|-RVA: 0x2406550 Offset: 0x2406550 VA: 0x2406550
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, short>>..cctor
	|
	|-RVA: 0x2406738 Offset: 0x2406738 VA: 0x2406738
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, object>>..cctor
	|
	|-RVA: 0x2406910 Offset: 0x2406910 VA: 0x2406910
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<short, float>>..cctor
	|
	|-RVA: 0x2406AE8 Offset: 0x2406AE8 VA: 0x2406AE8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, bool>>..cctor
	|
	|-RVA: 0x2406CC0 Offset: 0x2406CC0 VA: 0x2406CC0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, byte>>..cctor
	|
	|-RVA: 0x2406E98 Offset: 0x2406E98 VA: 0x2406E98
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, char>>..cctor
	|
	|-RVA: 0x2407078 Offset: 0x2407078 VA: 0x2407078
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, KeyValuePair<object, float>>>..cctor
	|
	|-RVA: 0x2407260 Offset: 0x2407260 VA: 0x2407260
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, DateTime>>..cctor
	|
	|-RVA: 0x2407448 Offset: 0x2407448 VA: 0x2407448
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, double>>..cctor
	|
	|-RVA: 0x2407620 Offset: 0x2407620 VA: 0x2407620
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, short>>..cctor
	|
	|-RVA: 0x24077F8 Offset: 0x24077F8 VA: 0x24077F8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, int>>..cctor
	|
	|-RVA: 0x24079D0 Offset: 0x24079D0 VA: 0x24079D0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, Int32Enum>>..cctor
	|
	|-RVA: 0x2407BB8 Offset: 0x2407BB8 VA: 0x2407BB8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, long>>..cctor
	|
	|-RVA: 0x2407DA0 Offset: 0x2407DA0 VA: 0x2407DA0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, IntPtr>>..cctor
	|
	|-RVA: 0x2407F88 Offset: 0x2407F88 VA: 0x2407F88
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, object>>..cctor
	|
	|-RVA: 0x2408160 Offset: 0x2408160 VA: 0x2408160
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, float>>..cctor
	|
	|-RVA: 0x2408348 Offset: 0x2408348 VA: 0x2408348
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<int, Vector3>>..cctor
	|
	|-RVA: 0x2408520 Offset: 0x2408520 VA: 0x2408520
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, bool>>..cctor
	|
	|-RVA: 0x2408708 Offset: 0x2408708 VA: 0x2408708
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, double>>..cctor
	|
	|-RVA: 0x24088E0 Offset: 0x24088E0 VA: 0x24088E0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, int>>..cctor
	|
	|-RVA: 0x2408AB8 Offset: 0x2408AB8 VA: 0x2408AB8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, Int32Enum>>..cctor
	|
	|-RVA: 0x2408CA0 Offset: 0x2408CA0 VA: 0x2408CA0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, object>>..cctor
	|
	|-RVA: 0x2408E78 Offset: 0x2408E78 VA: 0x2408E78
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Int32Enum, float>>..cctor
	|
	|-RVA: 0x2409060 Offset: 0x2409060 VA: 0x2409060
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<long, object>>..cctor
	|
	|-RVA: 0x2189268 Offset: 0x2189268 VA: 0x2189268
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<IntPtr, object>>..cctor
	|
	|-RVA: 0x2189454 Offset: 0x2189454 VA: 0x2189454
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, ES2Header>>..cctor
	|
	|-RVA: 0x2189648 Offset: 0x2189648 VA: 0x2189648
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, ES2Tag>>..cctor
	|
	|-RVA: 0x2189828 Offset: 0x2189828 VA: 0x2189828
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, XPathNodeRef>>..cctor
	|
	|-RVA: 0x2189A10 Offset: 0x2189A10 VA: 0x2189A10
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, SQLiteConnection.IndexInfo>>..cctor
	|
	|-RVA: 0x2189BF8 Offset: 0x2189BF8 VA: 0x2189BF8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, bool>>..cctor
	|
	|-RVA: 0x2189DE0 Offset: 0x2189DE0 VA: 0x2189DE0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, byte>>..cctor
	|
	|-RVA: 0x2189FC0 Offset: 0x2189FC0 VA: 0x2189FC0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, Decimal>>..cctor
	|
	|-RVA: 0x218A1A8 Offset: 0x218A1A8 VA: 0x218A1A8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, double>>..cctor
	|
	|-RVA: 0x218A390 Offset: 0x218A390 VA: 0x218A390
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, short>>..cctor
	|
	|-RVA: 0x218A578 Offset: 0x218A578 VA: 0x218A578
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, int>>..cctor
	|
	|-RVA: 0x218A760 Offset: 0x218A760 VA: 0x218A760
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, Int32Enum>>..cctor
	|
	|-RVA: 0x218A948 Offset: 0x218A948 VA: 0x218A948
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, object>>..cctor
	|
	|-RVA: 0x218AB28 Offset: 0x218AB28 VA: 0x218AB28
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, ResourceLocator>>..cctor
	|
	|-RVA: 0x218AD10 Offset: 0x218AD10 VA: 0x218AD10
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, float>>..cctor
	|
	|-RVA: 0x218AEF8 Offset: 0x218AEF8 VA: 0x218AEF8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, uint>>..cctor
	|
	|-RVA: 0x218B0E0 Offset: 0x218B0E0 VA: 0x218B0E0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, UInt32Enum>>..cctor
	|
	|-RVA: 0x218B2C0 Offset: 0x218B2C0 VA: 0x218B2C0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<object, Playable>>..cctor
	|
	|-RVA: 0x218B4A0 Offset: 0x218B4A0 VA: 0x218B4A0
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<HandleRef, object>>..cctor
	|
	|-RVA: 0x218B678 Offset: 0x218B678 VA: 0x218B678
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<float, int>>..cctor
	|
	|-RVA: 0x218B850 Offset: 0x218B850 VA: 0x218B850
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<uint, int>>..cctor
	|
	|-RVA: 0x218BA38 Offset: 0x218BA38 VA: 0x218BA38
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<uint, object>>..cctor
	|
	|-RVA: 0x218BC18 Offset: 0x218BC18 VA: 0x218BC18
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<ValueTuple<object, int>, object>>..cctor
	|
	|-RVA: 0x218BE00 Offset: 0x218BE00 VA: 0x218BE00
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<TerrainUtility.TerrainMap.TileCoord, object>>..cctor
	|
	|-RVA: 0x218BFEC Offset: 0x218BFEC VA: 0x218BFEC
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Vector2Int, HalfEdgeMesh.HalfEdge>>..cctor
	|
	|-RVA: 0x218C1D8 Offset: 0x218C1D8 VA: 0x218C1D8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Vector3, HalfEdgeMesh.Vertex>>..cctor
	|
	|-RVA: 0x218C3B8 Offset: 0x218C3B8 VA: 0x218C3B8
	|-Array.EmptyInternalEnumerator<Dictionary.Entry<Vector3, Vector3>>..cctor
	|
	|-RVA: 0x218C594 Offset: 0x218C594 VA: 0x218C594
	|-Array.EmptyInternalEnumerator<HashSet.Slot<int>>..cctor
	|
	|-RVA: 0x218C770 Offset: 0x218C770 VA: 0x218C770
	|-Array.EmptyInternalEnumerator<HashSet.Slot<Int32Enum>>..cctor
	|
	|-RVA: 0x218C948 Offset: 0x218C948 VA: 0x218C948
	|-Array.EmptyInternalEnumerator<HashSet.Slot<object>>..cctor
	|
	|-RVA: 0x218CB30 Offset: 0x218CB30 VA: 0x218CB30
	|-Array.EmptyInternalEnumerator<KeyValuePair<ChartSparseDataSource.KeyElement, double>>..cctor
	|
	|-RVA: 0x218CD08 Offset: 0x218CD08 VA: 0x218CD08
	|-Array.EmptyInternalEnumerator<KeyValuePair<ChartItemIndex, object>>..cctor
	|
	|-RVA: 0x218CEF4 Offset: 0x218CEF4 VA: 0x218CEF4
	|-Array.EmptyInternalEnumerator<KeyValuePair<DoubleVector3, KeyValuePair<object, object>>>..cctor
	|
	|-RVA: 0x218D0CC Offset: 0x218D0CC VA: 0x218D0CC
	|-Array.EmptyInternalEnumerator<KeyValuePair<CompStatsInfo, object>>..cctor
	|
	|-RVA: 0x218D2AC Offset: 0x218D2AC VA: 0x218D2AC
	|-Array.EmptyInternalEnumerator<KeyValuePair<XPathNodeRef, XPathNodeRef>>..cctor
	|
	|-RVA: 0x218D494 Offset: 0x218D494 VA: 0x218D494
	|-Array.EmptyInternalEnumerator<KeyValuePair<BSYMMGR.TypeArrayKey, object>>..cctor
	|
	|-RVA: 0x218D67C Offset: 0x218D67C VA: 0x218D67C
	|-Array.EmptyInternalEnumerator<KeyValuePair<KeyPair<object, object>, object>>..cctor
	|
	|-RVA: 0x218D864 Offset: 0x218D864 VA: 0x218D864
	|-Array.EmptyInternalEnumerator<KeyValuePair<StructMultiKey<object, object>, object>>..cctor
	|
	|-RVA: 0x218DA3C Offset: 0x218DA3C VA: 0x218DA3C
	|-Array.EmptyInternalEnumerator<KeyValuePair<bool, object>>..cctor
	|
	|-RVA: 0x218DC24 Offset: 0x218DC24 VA: 0x218DC24
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, CupWeekNumInfo>>..cctor
	|
	|-RVA: 0x218DDF4 Offset: 0x218DDF4 VA: 0x218DDF4
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, bool>>..cctor
	|
	|-RVA: 0x218DFC4 Offset: 0x218DFC4 VA: 0x218DFC4
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, byte>>..cctor
	|
	|-RVA: 0x218E194 Offset: 0x218E194 VA: 0x218E194
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, int>>..cctor
	|
	|-RVA: 0x218E36C Offset: 0x218E36C VA: 0x218E36C
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, object>>..cctor
	|
	|-RVA: 0x218E53C Offset: 0x218E53C VA: 0x218E53C
	|-Array.EmptyInternalEnumerator<KeyValuePair<byte, float>>..cctor
	|
	|-RVA: 0x218E724 Offset: 0x218E724 VA: 0x218E724
	|-Array.EmptyInternalEnumerator<KeyValuePair<KeyValuePair<object, object>, object>>..cctor
	|
	|-RVA: 0x218E8FC Offset: 0x218E8FC VA: 0x218E8FC
	|-Array.EmptyInternalEnumerator<KeyValuePair<DateTime, int>>..cctor
	|
	|-RVA: 0x218EAD4 Offset: 0x218EAD4 VA: 0x218EAD4
	|-Array.EmptyInternalEnumerator<KeyValuePair<DateTime, object>>..cctor
	|
	|-RVA: 0x218ECAC Offset: 0x218ECAC VA: 0x218ECAC
	|-Array.EmptyInternalEnumerator<KeyValuePair<double, object>>..cctor
	|
	|-RVA: 0x218EE94 Offset: 0x218EE94 VA: 0x218EE94
	|-Array.EmptyInternalEnumerator<KeyValuePair<Guid, object>>..cctor
	|
	|-RVA: 0x218F064 Offset: 0x218F064 VA: 0x218F064
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, byte>>..cctor
	|
	|-RVA: 0x218F23C Offset: 0x218F23C VA: 0x218F23C
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, DateTime>>..cctor
	|
	|-RVA: 0x218F414 Offset: 0x218F414 VA: 0x218F414
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, double>>..cctor
	|
	|-RVA: 0x218F5E4 Offset: 0x218F5E4 VA: 0x218F5E4
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, short>>..cctor
	|
	|-RVA: 0x218F7BC Offset: 0x218F7BC VA: 0x218F7BC
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, object>>..cctor
	|
	|-RVA: 0x218F98C Offset: 0x218F98C VA: 0x218F98C
	|-Array.EmptyInternalEnumerator<KeyValuePair<short, float>>..cctor
	|
	|-RVA: 0x218FB5C Offset: 0x218FB5C VA: 0x218FB5C
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, bool>>..cctor
	|
	|-RVA: 0x218FD2C Offset: 0x218FD2C VA: 0x218FD2C
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, byte>>..cctor
	|
	|-RVA: 0x218FEFC Offset: 0x218FEFC VA: 0x218FEFC
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, char>>..cctor
	|
	|-RVA: 0x21900E4 Offset: 0x21900E4 VA: 0x21900E4
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, KeyValuePair<object, float>>>..cctor
	|
	|-RVA: 0x21902BC Offset: 0x21902BC VA: 0x21902BC
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, DateTime>>..cctor
	|
	|-RVA: 0x2190494 Offset: 0x2190494 VA: 0x2190494
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, double>>..cctor
	|
	|-RVA: 0x2190664 Offset: 0x2190664 VA: 0x2190664
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, short>>..cctor
	|
	|-RVA: 0x2190834 Offset: 0x2190834 VA: 0x2190834
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, int>>..cctor
	|
	|-RVA: 0x2190A04 Offset: 0x2190A04 VA: 0x2190A04
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, Int32Enum>>..cctor
	|
	|-RVA: 0x2190BDC Offset: 0x2190BDC VA: 0x2190BDC
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, long>>..cctor
	|
	|-RVA: 0x2190DB4 Offset: 0x2190DB4 VA: 0x2190DB4
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, IntPtr>>..cctor
	|
	|-RVA: 0x2190F8C Offset: 0x2190F8C VA: 0x2190F8C
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, object>>..cctor
	|
	|-RVA: 0x219115C Offset: 0x219115C VA: 0x219115C
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, float>>..cctor
	|
	|-RVA: 0x2191334 Offset: 0x2191334 VA: 0x2191334
	|-Array.EmptyInternalEnumerator<KeyValuePair<int, Vector3>>..cctor
	|
	|-RVA: 0x2191504 Offset: 0x2191504 VA: 0x2191504
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, bool>>..cctor
	|
	|-RVA: 0x21916DC Offset: 0x21916DC VA: 0x21916DC
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, double>>..cctor
	|
	|-RVA: 0x21918AC Offset: 0x21918AC VA: 0x21918AC
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, int>>..cctor
	|
	|-RVA: 0x2191A7C Offset: 0x2191A7C VA: 0x2191A7C
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, Int32Enum>>..cctor
	|
	|-RVA: 0x2191C54 Offset: 0x2191C54 VA: 0x2191C54
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, object>>..cctor
	|
	|-RVA: 0x2191E24 Offset: 0x2191E24 VA: 0x2191E24
	|-Array.EmptyInternalEnumerator<KeyValuePair<Int32Enum, float>>..cctor
	|
	|-RVA: 0x2191FFC Offset: 0x2191FFC VA: 0x2191FFC
	|-Array.EmptyInternalEnumerator<KeyValuePair<long, object>>..cctor
	|
	|-RVA: 0x21921D4 Offset: 0x21921D4 VA: 0x21921D4
	|-Array.EmptyInternalEnumerator<KeyValuePair<IntPtr, object>>..cctor
	|
	|-RVA: 0x21923B4 Offset: 0x21923B4 VA: 0x21923B4
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, ES2Header>>..cctor
	|
	|-RVA: 0x219259C Offset: 0x219259C VA: 0x219259C
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, ES2Tag>>..cctor
	|
	|-RVA: 0x2192784 Offset: 0x2192784 VA: 0x2192784
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, XPathNodeRef>>..cctor
	|
	|-RVA: 0x2192970 Offset: 0x2192970 VA: 0x2192970
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, SQLiteConnection.IndexInfo>>..cctor
	|
	|-RVA: 0x2192B48 Offset: 0x2192B48 VA: 0x2192B48
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, bool>>..cctor
	|
	|-RVA: 0x2192D20 Offset: 0x2192D20 VA: 0x2192D20
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, byte>>..cctor
	|
	|-RVA: 0x2192F08 Offset: 0x2192F08 VA: 0x2192F08
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, Decimal>>..cctor
	|
	|-RVA: 0x21930E0 Offset: 0x21930E0 VA: 0x21930E0
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, double>>..cctor
	|
	|-RVA: 0x21932B8 Offset: 0x21932B8 VA: 0x21932B8
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, short>>..cctor
	|
	|-RVA: 0x2193490 Offset: 0x2193490 VA: 0x2193490
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, int>>..cctor
	|
	|-RVA: 0x2193668 Offset: 0x2193668 VA: 0x2193668
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, Int32Enum>>..cctor
	|
	|-RVA: 0x2193840 Offset: 0x2193840 VA: 0x2193840
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, object>>..cctor
	|
	|-RVA: 0x2193A28 Offset: 0x2193A28 VA: 0x2193A28
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, ResourceLocator>>..cctor
	|
	|-RVA: 0x2193C00 Offset: 0x2193C00 VA: 0x2193C00
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, float>>..cctor
	|
	|-RVA: 0x2193DD8 Offset: 0x2193DD8 VA: 0x2193DD8
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, uint>>..cctor
	|
	|-RVA: 0x2193FB0 Offset: 0x2193FB0 VA: 0x2193FB0
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, UInt32Enum>>..cctor
	|
	|-RVA: 0x2194198 Offset: 0x2194198 VA: 0x2194198
	|-Array.EmptyInternalEnumerator<KeyValuePair<object, Playable>>..cctor
	|
	|-RVA: 0x2194380 Offset: 0x2194380 VA: 0x2194380
	|-Array.EmptyInternalEnumerator<KeyValuePair<HandleRef, object>>..cctor
	|
	|-RVA: 0x2194550 Offset: 0x2194550 VA: 0x2194550
	|-Array.EmptyInternalEnumerator<KeyValuePair<float, int>>..cctor
	|
	|-RVA: 0x2194720 Offset: 0x2194720 VA: 0x2194720
	|-Array.EmptyInternalEnumerator<KeyValuePair<uint, int>>..cctor
	|
	|-RVA: 0x21948F8 Offset: 0x21948F8 VA: 0x21948F8
	|-Array.EmptyInternalEnumerator<KeyValuePair<uint, object>>..cctor
	|
	|-RVA: 0x2194AE0 Offset: 0x2194AE0 VA: 0x2194AE0
	|-Array.EmptyInternalEnumerator<KeyValuePair<ValueTuple<object, int>, object>>..cctor
	|
	|-RVA: 0x2194CB8 Offset: 0x2194CB8 VA: 0x2194CB8
	|-Array.EmptyInternalEnumerator<KeyValuePair<TerrainUtility.TerrainMap.TileCoord, object>>..cctor
	|
	|-RVA: 0x2194E98 Offset: 0x2194E98 VA: 0x2194E98
	|-Array.EmptyInternalEnumerator<KeyValuePair<Vector2Int, HalfEdgeMesh.HalfEdge>>..cctor
	|
	|-RVA: 0x2195078 Offset: 0x2195078 VA: 0x2195078
	|-Array.EmptyInternalEnumerator<KeyValuePair<Vector3, HalfEdgeMesh.Vertex>>..cctor
	|
	|-RVA: 0x2195260 Offset: 0x2195260 VA: 0x2195260
	|-Array.EmptyInternalEnumerator<KeyValuePair<Vector3, Vector3>>..cctor
	|
	|-RVA: 0x2195448 Offset: 0x2195448 VA: 0x2195448
	|-Array.EmptyInternalEnumerator<Hashtable.bucket>..cctor
	|
	|-RVA: 0x2195620 Offset: 0x2195620 VA: 0x2195620
	|-Array.EmptyInternalEnumerator<AttributeCollection.AttributeEntry>..cctor
	|
	|-RVA: 0x21957F8 Offset: 0x21957F8 VA: 0x21957F8
	|-Array.EmptyInternalEnumerator<DataError.ColumnError>..cctor
	|
	|-RVA: 0x21959D0 Offset: 0x21959D0 VA: 0x21959D0
	|-Array.EmptyInternalEnumerator<ExpressionParser.ReservedWords>..cctor
	|
	|-RVA: 0x2195BA8 Offset: 0x2195BA8 VA: 0x2195BA8
	|-Array.EmptyInternalEnumerator<IndexField>..cctor
	|
	|-RVA: 0x2195D88 Offset: 0x2195D88 VA: 0x2195D88
	|-Array.EmptyInternalEnumerator<RBTree.Node<int>>..cctor
	|
	|-RVA: 0x2195F74 Offset: 0x2195F74 VA: 0x2195F74
	|-Array.EmptyInternalEnumerator<RBTree.Node<object>>..cctor
	|
	|-RVA: 0x2196144 Offset: 0x2196144 VA: 0x2196144
	|-Array.EmptyInternalEnumerator<SqlBinary>..cctor
	|
	|-RVA: 0x2196314 Offset: 0x2196314 VA: 0x2196314
	|-Array.EmptyInternalEnumerator<SqlBoolean>..cctor
	|
	|-RVA: 0x21964E4 Offset: 0x21964E4 VA: 0x21964E4
	|-Array.EmptyInternalEnumerator<SqlByte>..cctor
	|
	|-RVA: 0x21966C0 Offset: 0x21966C0 VA: 0x21966C0
	|-Array.EmptyInternalEnumerator<SqlDateTime>..cctor
	|
	|-RVA: 0x21968A8 Offset: 0x21968A8 VA: 0x21968A8
	|-Array.EmptyInternalEnumerator<SqlDecimal>..cctor
	|
	|-RVA: 0x2196A80 Offset: 0x2196A80 VA: 0x2196A80
	|-Array.EmptyInternalEnumerator<SqlDouble>..cctor
	|
	|-RVA: 0x2196C50 Offset: 0x2196C50 VA: 0x2196C50
	|-Array.EmptyInternalEnumerator<SqlGuid>..cctor
	|
	|-RVA: 0x2196E20 Offset: 0x2196E20 VA: 0x2196E20
	|-Array.EmptyInternalEnumerator<SqlInt16>..cctor
	|
	|-RVA: 0x2196FF0 Offset: 0x2196FF0 VA: 0x2196FF0
	|-Array.EmptyInternalEnumerator<SqlInt32>..cctor
	|
	|-RVA: 0x21971C8 Offset: 0x21971C8 VA: 0x21971C8
	|-Array.EmptyInternalEnumerator<SqlInt64>..cctor
	|
	|-RVA: 0x21973A0 Offset: 0x21973A0 VA: 0x21973A0
	|-Array.EmptyInternalEnumerator<SqlMoney>..cctor
	|
	|-RVA: 0x2197570 Offset: 0x2197570 VA: 0x2197570
	|-Array.EmptyInternalEnumerator<SqlSingle>..cctor
	|
	|-RVA: 0x2197750 Offset: 0x2197750 VA: 0x2197750
	|-Array.EmptyInternalEnumerator<SqlString>..cctor
	|
	|-RVA: 0x2197920 Offset: 0x2197920 VA: 0x2197920
	|-Array.EmptyInternalEnumerator<DateTime>..cctor
	|
	|-RVA: 0x2197AF8 Offset: 0x2197AF8 VA: 0x2197AF8
	|-Array.EmptyInternalEnumerator<DateTimeOffset>..cctor
	|
	|-RVA: 0x2197CD0 Offset: 0x2197CD0 VA: 0x2197CD0
	|-Array.EmptyInternalEnumerator<Decimal>..cctor
	|
	|-RVA: 0x2197EA0 Offset: 0x2197EA0 VA: 0x2197EA0
	|-Array.EmptyInternalEnumerator<double>..cctor
	|
	|-RVA: 0x2198078 Offset: 0x2198078 VA: 0x2198078
	|-Array.EmptyInternalEnumerator<BindingRestrictions.TestBuilder.AndNode>..cctor
	|
	|-RVA: 0x2198248 Offset: 0x2198248 VA: 0x2198248
	|-Array.EmptyInternalEnumerator<CalendricalCalculationsHelper.EphemerisCorrectionAlgorithmMap>..cctor
	|
	|-RVA: 0x2198420 Offset: 0x2198420 VA: 0x2198420
	|-Array.EmptyInternalEnumerator<InternalCodePageDataItem>..cctor
	|
	|-RVA: 0x21985F8 Offset: 0x21985F8 VA: 0x21985F8
	|-Array.EmptyInternalEnumerator<InternalEncodingDataItem>..cctor
	|
	|-RVA: 0x21987E0 Offset: 0x21987E0 VA: 0x21987E0
	|-Array.EmptyInternalEnumerator<TimeSpanParse.TimeSpanToken>..cctor
	|
	|-RVA: 0x21989B8 Offset: 0x21989B8 VA: 0x21989B8
	|-Array.EmptyInternalEnumerator<UmAlQuraCalendar.DateMapping>..cctor
	|
	|-RVA: 0x2198B90 Offset: 0x2198B90 VA: 0x2198B90
	|-Array.EmptyInternalEnumerator<Guid>..cctor
	|
	|-RVA: 0x2198D68 Offset: 0x2198D68 VA: 0x2198D68
	|-Array.EmptyInternalEnumerator<ZipGenericExtraField>..cctor
	|
	|-RVA: 0x2198F38 Offset: 0x2198F38 VA: 0x2198F38
	|-Array.EmptyInternalEnumerator<short>..cctor
	|
	|-RVA: 0x2199108 Offset: 0x2199108 VA: 0x2199108
	|-Array.EmptyInternalEnumerator<int>..cctor
	|
	|-RVA: 0x21992D8 Offset: 0x21992D8 VA: 0x21992D8
	|-Array.EmptyInternalEnumerator<Int32Enum>..cctor
	|
	|-RVA: 0x21994A8 Offset: 0x21994A8 VA: 0x21994A8
	|-Array.EmptyInternalEnumerator<long>..cctor
	|
	|-RVA: 0x2199678 Offset: 0x2199678 VA: 0x2199678
	|-Array.EmptyInternalEnumerator<IntPtr>..cctor
	|
	|-RVA: 0x2199850 Offset: 0x2199850 VA: 0x2199850
	|-Array.EmptyInternalEnumerator<InterpretedFrameInfo>..cctor
	|
	|-RVA: 0x2199A28 Offset: 0x2199A28 VA: 0x2199A28
	|-Array.EmptyInternalEnumerator<LocalDefinition>..cctor
	|
	|-RVA: 0x2199C04 Offset: 0x2199C04 VA: 0x2199C04
	|-Array.EmptyInternalEnumerator<RuntimeLabel>..cctor
	|
	|-RVA: 0x2199DDC Offset: 0x2199DDC VA: 0x2199DDC
	|-Array.EmptyInternalEnumerator<Set.Slot<LeagueWeekNumInfo>>..cctor
	|
	|-RVA: 0x2199FB8 Offset: 0x2199FB8 VA: 0x2199FB8
	|-Array.EmptyInternalEnumerator<Set.Slot<char>>..cctor
	|
	|-RVA: 0x219A194 Offset: 0x219A194 VA: 0x219A194
	|-Array.EmptyInternalEnumerator<Set.Slot<int>>..cctor
	|
	|-RVA: 0x219A37C Offset: 0x219A37C VA: 0x219A37C
	|-Array.EmptyInternalEnumerator<Set.Slot<object>>..cctor
	|
	|-RVA: 0x219A554 Offset: 0x219A554 VA: 0x219A554
	|-Array.EmptyInternalEnumerator<CookieTokenizer.RecognizedAttribute>..cctor
	|
	|-RVA: 0x219A72C Offset: 0x219A72C VA: 0x219A72C
	|-Array.EmptyInternalEnumerator<HeaderVariantInfo>..cctor
	|
	|-RVA: 0x219A904 Offset: 0x219A904 VA: 0x219A904
	|-Array.EmptyInternalEnumerator<Socket.WSABUF>..cctor
	|
	|-RVA: 0x219AADC Offset: 0x219AADC VA: 0x219AADC
	|-Array.EmptyInternalEnumerator<BigInteger>..cctor
	|
	|-RVA: 0x219AC6C Offset: 0x219AC6C VA: 0x219AC6C
	|-Array.EmptyInternalEnumerator<object>..cctor
	|
	|-RVA: 0x219AE44 Offset: 0x219AE44 VA: 0x219AE44
	|-Array.EmptyInternalEnumerator<ParameterizedStrings.FormatParam>..cctor
	|
	|-RVA: 0x219B02C Offset: 0x219B02C VA: 0x219B02C
	|-Array.EmptyInternalEnumerator<CustomAttributeNamedArgument>..cctor
	|
	|-RVA: 0x219B204 Offset: 0x219B204 VA: 0x219B204
	|-Array.EmptyInternalEnumerator<CustomAttributeTypedArgument>..cctor
	|
	|-RVA: 0x219B3D4 Offset: 0x219B3D4 VA: 0x219B3D4
	|-Array.EmptyInternalEnumerator<ParameterModifier>..cctor
	|
	|-RVA: 0x219B5AC Offset: 0x219B5AC VA: 0x219B5AC
	|-Array.EmptyInternalEnumerator<ResourceLocator>..cctor
	|
	|-RVA: 0x219B784 Offset: 0x219B784 VA: 0x219B784
	|-Array.EmptyInternalEnumerator<Ephemeron>..cctor
	|
	|-RVA: 0x219B954 Offset: 0x219B954 VA: 0x219B954
	|-Array.EmptyInternalEnumerator<GCHandle>..cctor
	|
	|-RVA: 0x219BB2C Offset: 0x219BB2C VA: 0x219BB2C
	|-Array.EmptyInternalEnumerator<HandleRef>..cctor
	|
	|-RVA: 0x219BCFC Offset: 0x219BCFC VA: 0x219BCFC
	|-Array.EmptyInternalEnumerator<sbyte>..cctor
	|
	|-RVA: 0x219BED4 Offset: 0x219BED4 VA: 0x219BED4
	|-Array.EmptyInternalEnumerator<X509ChainStatus>..cctor
	|
	|-RVA: 0x219C0A4 Offset: 0x219C0A4 VA: 0x219C0A4
	|-Array.EmptyInternalEnumerator<float>..cctor
	|
	|-RVA: 0x219C280 Offset: 0x219C280 VA: 0x219C280
	|-Array.EmptyInternalEnumerator<RegexCharClass.LowerCaseMapping>..cctor
	|
	|-RVA: 0x219C468 Offset: 0x219C468 VA: 0x219C468
	|-Array.EmptyInternalEnumerator<CancellationTokenRegistration>..cctor
	|
	|-RVA: 0x219C638 Offset: 0x219C638 VA: 0x219C638
	|-Array.EmptyInternalEnumerator<TimeSpan>..cctor
	|
	|-RVA: 0x219C808 Offset: 0x219C808 VA: 0x219C808
	|-Array.EmptyInternalEnumerator<ushort>..cctor
	|
	|-RVA: 0x219C9D8 Offset: 0x219C9D8 VA: 0x219C9D8
	|-Array.EmptyInternalEnumerator<UInt16Enum>..cctor
	|
	|-RVA: 0x219CBA8 Offset: 0x219CBA8 VA: 0x219CBA8
	|-Array.EmptyInternalEnumerator<uint>..cctor
	|
	|-RVA: 0x219CD78 Offset: 0x219CD78 VA: 0x219CD78
	|-Array.EmptyInternalEnumerator<UInt32Enum>..cctor
	|
	|-RVA: 0x219CF48 Offset: 0x219CF48 VA: 0x219CF48
	|-Array.EmptyInternalEnumerator<ulong>..cctor
	|
	|-RVA: 0x219D120 Offset: 0x219D120 VA: 0x219D120
	|-Array.EmptyInternalEnumerator<ValueTuple<int, object>>..cctor
	|
	|-RVA: 0x219D2F8 Offset: 0x219D2F8 VA: 0x219D2F8
	|-Array.EmptyInternalEnumerator<ValueTuple<object, int>>..cctor
	|
	|-RVA: 0x219D4E0 Offset: 0x219D4E0 VA: 0x219D4E0
	|-Array.EmptyInternalEnumerator<ValueTuple<object, ValueTuple<object, int>>>..cctor
	|
	|-RVA: 0x219D6B8 Offset: 0x219D6B8 VA: 0x219D6B8
	|-Array.EmptyInternalEnumerator<ValueTuple<float, object>>..cctor
	|
	|-RVA: 0x219D890 Offset: 0x219D890 VA: 0x219D890
	|-Array.EmptyInternalEnumerator<XHashtable.XHashtableState.Entry<object>>..cctor
	|
	|-RVA: 0x219DA68 Offset: 0x219DA68 VA: 0x219DA68
	|-Array.EmptyInternalEnumerator<FacetsChecker.FacetsCompiler.Map>..cctor
	|
	|-RVA: 0x219DC40 Offset: 0x219DC40 VA: 0x219DC40
	|-Array.EmptyInternalEnumerator<RangePositionInfo>..cctor
	|
	|-RVA: 0x219DE2C Offset: 0x219DE2C VA: 0x219DE2C
	|-Array.EmptyInternalEnumerator<SequenceNode.SequenceConstructPosContext>..cctor
	|
	|-RVA: 0x219E004 Offset: 0x219E004 VA: 0x219E004
	|-Array.EmptyInternalEnumerator<XmlSchemaObjectTable.XmlSchemaObjectEntry>..cctor
	|
	|-RVA: 0x219E1F0 Offset: 0x219E1F0 VA: 0x219E1F0
	|-Array.EmptyInternalEnumerator<XmlEventCache.XmlEvent>..cctor
	|
	|-RVA: 0x219E3D8 Offset: 0x219E3D8 VA: 0x219E3D8
	|-Array.EmptyInternalEnumerator<XmlNamespaceManager.NamespaceDeclaration>..cctor
	|
	|-RVA: 0x219E5B0 Offset: 0x219E5B0 VA: 0x219E5B0
	|-Array.EmptyInternalEnumerator<XmlNodeReaderNavigator.VirtualAttribute>..cctor
	|
	|-RVA: 0x219E798 Offset: 0x219E798 VA: 0x219E798
	|-Array.EmptyInternalEnumerator<XmlSqlBinaryReader.AttrInfo>..cctor
	|
	|-RVA: 0x219E980 Offset: 0x219E980 VA: 0x219E980
	|-Array.EmptyInternalEnumerator<XmlSqlBinaryReader.ElemInfo>..cctor
	|
	|-RVA: 0x219EB68 Offset: 0x219EB68 VA: 0x219EB68
	|-Array.EmptyInternalEnumerator<XmlSqlBinaryReader.QName>..cctor
	|
	|-RVA: 0x219ED50 Offset: 0x219ED50 VA: 0x219ED50
	|-Array.EmptyInternalEnumerator<XmlTextReaderImpl.ParsingState>..cctor
	|
	|-RVA: 0x219EF38 Offset: 0x219EF38 VA: 0x219EF38
	|-Array.EmptyInternalEnumerator<XmlTextWriter.Namespace>..cctor
	|
	|-RVA: 0x219F12C Offset: 0x219F12C VA: 0x219F12C
	|-Array.EmptyInternalEnumerator<XmlTextWriter.TagInfo>..cctor
	|
	|-RVA: 0x219F30C Offset: 0x219F30C VA: 0x219F30C
	|-Array.EmptyInternalEnumerator<XmlWellFormedWriter.AttrName>..cctor
	|
	|-RVA: 0x219F4F4 Offset: 0x219F4F4 VA: 0x219F4F4
	|-Array.EmptyInternalEnumerator<XmlWellFormedWriter.ElementScope>..cctor
	|
	|-RVA: 0x219F6DC Offset: 0x219F6DC VA: 0x219F6DC
	|-Array.EmptyInternalEnumerator<XmlWellFormedWriter.Namespace>..cctor
	|
	|-RVA: 0x219F8D0 Offset: 0x219F8D0 VA: 0x219F8D0
	|-Array.EmptyInternalEnumerator<MaterialReference>..cctor
	|
	|-RVA: 0x19DC654 Offset: 0x19DC654 VA: 0x19DC654
	|-Array.EmptyInternalEnumerator<RichTextTagAttribute>..cctor
	|
	|-RVA: 0x19DC83C Offset: 0x19DC83C VA: 0x19DC83C
	|-Array.EmptyInternalEnumerator<TexturePacker.SpriteData>..cctor
	|
	|-RVA: 0x19DCA24 Offset: 0x19DCA24 VA: 0x19DCA24
	|-Array.EmptyInternalEnumerator<TMP_CharacterInfo>..cctor
	|
	|-RVA: 0x19DCBFC Offset: 0x19DCBFC VA: 0x19DCBFC
	|-Array.EmptyInternalEnumerator<TMP_FontWeightPair>..cctor
	|
	|-RVA: 0x19DCDE4 Offset: 0x19DCDE4 VA: 0x19DCDE4
	|-Array.EmptyInternalEnumerator<TMP_LineInfo>..cctor
	|
	|-RVA: 0x19DCFD0 Offset: 0x19DCFD0 VA: 0x19DCFD0
	|-Array.EmptyInternalEnumerator<TMP_LinkInfo>..cctor
	|
	|-RVA: 0x19DD1B8 Offset: 0x19DD1B8 VA: 0x19DD1B8
	|-Array.EmptyInternalEnumerator<TMP_MeshInfo>..cctor
	|
	|-RVA: 0x19DD3A0 Offset: 0x19DD3A0 VA: 0x19DD3A0
	|-Array.EmptyInternalEnumerator<TMP_PageInfo>..cctor
	|
	|-RVA: 0x19DD57C Offset: 0x19DD57C VA: 0x19DD57C
	|-Array.EmptyInternalEnumerator<TMP_Text.UnicodeChar>..cctor
	|
	|-RVA: 0x19DD764 Offset: 0x19DD764 VA: 0x19DD764
	|-Array.EmptyInternalEnumerator<TMP_WordInfo>..cctor
	|
	|-RVA: 0x19DD93C Offset: 0x19DD93C VA: 0x19DD93C
	|-Array.EmptyInternalEnumerator<MoreButton.PopupMenuItem>..cctor
	|
	|-RVA: 0x19DDB24 Offset: 0x19DDB24 VA: 0x19DDB24
	|-Array.EmptyInternalEnumerator<Settings.NotificationProfile>..cctor
	|
	|-RVA: 0x19DDCF4 Offset: 0x19DDCF4 VA: 0x19DDCF4
	|-Array.EmptyInternalEnumerator<AnimatorClipInfo>..cctor
	|
	|-RVA: 0x19DDECC Offset: 0x19DDECC VA: 0x19DDECC
	|-Array.EmptyInternalEnumerator<BeforeRenderHelper.OrderBlock>..cctor
	|
	|-RVA: 0x19DE0AC Offset: 0x19DE0AC VA: 0x19DE0AC
	|-Array.EmptyInternalEnumerator<BoneWeight>..cctor
	|
	|-RVA: 0x19DE288 Offset: 0x19DE288 VA: 0x19DE288
	|-Array.EmptyInternalEnumerator<BoundingSphere>..cctor
	|
	|-RVA: 0x19DE458 Offset: 0x19DE458 VA: 0x19DE458
	|-Array.EmptyInternalEnumerator<Color32>..cctor
	|
	|-RVA: 0x19DE634 Offset: 0x19DE634 VA: 0x19DE634
	|-Array.EmptyInternalEnumerator<Color>..cctor
	|
	|-RVA: 0x19DE81C Offset: 0x19DE81C VA: 0x19DE81C
	|-Array.EmptyInternalEnumerator<CombineInstance>..cctor
	|
	|-RVA: 0x19DEA10 Offset: 0x19DEA10 VA: 0x19DEA10
	|-Array.EmptyInternalEnumerator<ContactPoint2D>..cctor
	|
	|-RVA: 0x19DEBFC Offset: 0x19DEBFC VA: 0x19DEBFC
	|-Array.EmptyInternalEnumerator<ContactPoint>..cctor
	|
	|-RVA: 0x19DEDE4 Offset: 0x19DEDE4 VA: 0x19DEDE4
	|-Array.EmptyInternalEnumerator<RaycastResult>..cctor
	|
	|-RVA: 0x19DEFCC Offset: 0x19DEFCC VA: 0x19DEFCC
	|-Array.EmptyInternalEnumerator<LightDataGI>..cctor
	|
	|-RVA: 0x19DF1A8 Offset: 0x19DF1A8 VA: 0x19DF1A8
	|-Array.EmptyInternalEnumerator<RenderGraphMutableResource>..cctor
	|
	|-RVA: 0x19DF378 Offset: 0x19DF378 VA: 0x19DF378
	|-Array.EmptyInternalEnumerator<RenderGraphResource>..cctor
	|
	|-RVA: 0x19DF560 Offset: 0x19DF560 VA: 0x19DF560
	|-Array.EmptyInternalEnumerator<RenderGraphResourceRegistry.RendererListResource>..cctor
	|
	|-RVA: 0x19DF748 Offset: 0x19DF748 VA: 0x19DF748
	|-Array.EmptyInternalEnumerator<RenderGraphResourceRegistry.TextureResource>..cctor
	|
	|-RVA: 0x19DF930 Offset: 0x19DF930 VA: 0x19DF930
	|-Array.EmptyInternalEnumerator<ContourVertex>..cctor
	|
	|-RVA: 0x19DFB1C Offset: 0x19DFB1C VA: 0x19DFB1C
	|-Array.EmptyInternalEnumerator<Light2DBlendStyle>..cctor
	|
	|-RVA: 0x19DFD04 Offset: 0x19DFD04 VA: 0x19DFD04
	|-Array.EmptyInternalEnumerator<ShadowUtility.Edge>..cctor
	|
	|-RVA: 0x19DFED4 Offset: 0x19DFED4 VA: 0x19DFED4
	|-Array.EmptyInternalEnumerator<TerrainUtility.TerrainMap.TileCoord>..cctor
	|
	|-RVA: 0x19E00A4 Offset: 0x19E00A4 VA: 0x19E00A4
	|-Array.EmptyInternalEnumerator<GradientAlphaKey>..cctor
	|
	|-RVA: 0x19E028C Offset: 0x19E028C VA: 0x19E028C
	|-Array.EmptyInternalEnumerator<GradientColorKey>..cctor
	|
	|-RVA: 0x19E0474 Offset: 0x19E0474 VA: 0x19E0474
	|-Array.EmptyInternalEnumerator<Keyframe>..cctor
	|
	|-RVA: 0x19E0644 Offset: 0x19E0644 VA: 0x19E0644
	|-Array.EmptyInternalEnumerator<LayerMask>..cctor
	|
	|-RVA: 0x19E0830 Offset: 0x19E0830 VA: 0x19E0830
	|-Array.EmptyInternalEnumerator<PlayerLoopSystem>..cctor
	|
	|-RVA: 0x19E0A18 Offset: 0x19E0A18 VA: 0x19E0A18
	|-Array.EmptyInternalEnumerator<Matrix4x4>..cctor
	|
	|-RVA: 0x19E0C00 Offset: 0x19E0C00 VA: 0x19E0C00
	|-Array.EmptyInternalEnumerator<ParticleSystem.Particle>..cctor
	|
	|-RVA: 0x19E0DDC Offset: 0x19E0DDC VA: 0x19E0DDC
	|-Array.EmptyInternalEnumerator<Plane>..cctor
	|
	|-RVA: 0x19E0FB4 Offset: 0x19E0FB4 VA: 0x19E0FB4
	|-Array.EmptyInternalEnumerator<Playable>..cctor
	|
	|-RVA: 0x19E1194 Offset: 0x19E1194 VA: 0x19E1194
	|-Array.EmptyInternalEnumerator<PlayableBinding>..cctor
	|
	|-RVA: 0x19E1370 Offset: 0x19E1370 VA: 0x19E1370
	|-Array.EmptyInternalEnumerator<Quaternion>..cctor
	|
	|-RVA: 0x19E155C Offset: 0x19E155C VA: 0x19E155C
	|-Array.EmptyInternalEnumerator<RaycastHit2D>..cctor
	|
	|-RVA: 0x19E1744 Offset: 0x19E1744 VA: 0x19E1744
	|-Array.EmptyInternalEnumerator<RaycastHit>..cctor
	|
	|-RVA: 0x19E1920 Offset: 0x19E1920 VA: 0x19E1920
	|-Array.EmptyInternalEnumerator<BatchVisibility>..cctor
	|
	|-RVA: 0x19E1B0C Offset: 0x19E1B0C VA: 0x19E1B0C
	|-Array.EmptyInternalEnumerator<RenderTargetIdentifier>..cctor
	|
	|-RVA: 0x19E1CDC Offset: 0x19E1CDC VA: 0x19E1CDC
	|-Array.EmptyInternalEnumerator<ShaderKeyword>..cctor
	|
	|-RVA: 0x19E1EAC Offset: 0x19E1EAC VA: 0x19E1EAC
	|-Array.EmptyInternalEnumerator<ShaderTagId>..cctor
	|
	|-RVA: 0x19E207C Offset: 0x19E207C VA: 0x19E207C
	|-Array.EmptyInternalEnumerator<RenderTargetHandle>..cctor
	|
	|-RVA: 0x19E2264 Offset: 0x19E2264 VA: 0x19E2264
	|-Array.EmptyInternalEnumerator<ShaderInput.LightData>..cctor
	|
	|-RVA: 0x19E244C Offset: 0x19E244C VA: 0x19E244C
	|-Array.EmptyInternalEnumerator<ShaderInput.ShadowData>..cctor
	|
	|-RVA: 0x19E2634 Offset: 0x19E2634 VA: 0x19E2634
	|-Array.EmptyInternalEnumerator<ShadowSliceData>..cctor
	|
	|-RVA: 0x19E281C Offset: 0x19E281C VA: 0x19E281C
	|-Array.EmptyInternalEnumerator<VisibleLight>..cctor
	|
	|-RVA: 0x19E29F4 Offset: 0x19E29F4 VA: 0x19E29F4
	|-Array.EmptyInternalEnumerator<SendMouseEvents.HitInfo>..cctor
	|
	|-RVA: 0x19E2BC4 Offset: 0x19E2BC4 VA: 0x19E2BC4
	|-Array.EmptyInternalEnumerator<SortingLayer>..cctor
	|
	|-RVA: 0x19E2D9C Offset: 0x19E2D9C VA: 0x19E2D9C
	|-Array.EmptyInternalEnumerator<GlyphRect>..cctor
	|
	|-RVA: 0x19E2F84 Offset: 0x19E2F84 VA: 0x19E2F84
	|-Array.EmptyInternalEnumerator<GlyphMarshallingStruct>..cctor
	|
	|-RVA: 0x19E316C Offset: 0x19E316C VA: 0x19E316C
	|-Array.EmptyInternalEnumerator<GlyphPairAdjustmentRecord>..cctor
	|
	|-RVA: 0x19E3358 Offset: 0x19E3358 VA: 0x19E3358
	|-Array.EmptyInternalEnumerator<AnimationOutputWeightProcessor.WeightInfo>..cctor
	|
	|-RVA: 0x19E3540 Offset: 0x19E3540 VA: 0x19E3540
	|-Array.EmptyInternalEnumerator<IntervalTreeNode>..cctor
	|
	|-RVA: 0x19E3728 Offset: 0x19E3728 VA: 0x19E3728
	|-Array.EmptyInternalEnumerator<IntervalTree.Entry<object>>..cctor
	|
	|-RVA: 0x19E3910 Offset: 0x19E3910 VA: 0x19E3910
	|-Array.EmptyInternalEnumerator<TimeNotificationBehaviour.NotificationEntry>..cctor
	|
	|-RVA: 0x19E3AF8 Offset: 0x19E3AF8 VA: 0x19E3AF8
	|-Array.EmptyInternalEnumerator<Touch>..cctor
	|
	|-RVA: 0x19E3CE0 Offset: 0x19E3CE0 VA: 0x19E3CE0
	|-Array.EmptyInternalEnumerator<ColorBlock>..cctor
	|
	|-RVA: 0x19E3ECC Offset: 0x19E3ECC VA: 0x19E3ECC
	|-Array.EmptyInternalEnumerator<Navigation>..cctor
	|
	|-RVA: 0x19E40AC Offset: 0x19E40AC VA: 0x19E40AC
	|-Array.EmptyInternalEnumerator<SpriteState>..cctor
	|
	|-RVA: 0x19E4288 Offset: 0x19E4288 VA: 0x19E4288
	|-Array.EmptyInternalEnumerator<UICharInfo>..cctor
	|
	|-RVA: 0x19E4460 Offset: 0x19E4460 VA: 0x19E4460
	|-Array.EmptyInternalEnumerator<UILineInfo>..cctor
	|
	|-RVA: 0x19E4648 Offset: 0x19E4648 VA: 0x19E4648
	|-Array.EmptyInternalEnumerator<UIVertex>..cctor
	|
	|-RVA: 0x19E4830 Offset: 0x19E4830 VA: 0x19E4830
	|-Array.EmptyInternalEnumerator<UnitySynchronizationContext.WorkRequest>..cctor
	|
	|-RVA: 0x19E4A00 Offset: 0x19E4A00 VA: 0x19E4A00
	|-Array.EmptyInternalEnumerator<Vector2>..cctor
	|
	|-RVA: 0x19E4BD0 Offset: 0x19E4BD0 VA: 0x19E4BD0
	|-Array.EmptyInternalEnumerator<Vector2Int>..cctor
	|
	|-RVA: 0x19E4DAC Offset: 0x19E4DAC VA: 0x19E4DAC
	|-Array.EmptyInternalEnumerator<Vector3>..cctor
	|
	|-RVA: 0x19E4F88 Offset: 0x19E4F88 VA: 0x19E4F88
	|-Array.EmptyInternalEnumerator<Vector3Int>..cctor
	|
	|-RVA: 0x19E5164 Offset: 0x19E5164 VA: 0x19E5164
	|-Array.EmptyInternalEnumerator<Vector4>..cctor
	|
	|-RVA: 0x19E5334 Offset: 0x19E5334 VA: 0x19E5334
	|-Array.EmptyInternalEnumerator<jvalue>..cctor
	|
	|-RVA: 0x19E551C Offset: 0x19E551C VA: 0x19E551C
	|-Array.EmptyInternalEnumerator<paragraph>..cctor
	*/
}

// Namespace: 
