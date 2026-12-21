// namespace: System.Collections.Generic
// kind: class
// source: dump.cs lines 141099-143562

public abstract class EqualityComparer<T> : IEqualityComparer, IEqualityComparer<T> // TypeDefIndex: 1503
{
	// Fields
	private static EqualityComparer<T> defaultComparer; // 0x0

	// Properties
	public static EqualityComparer<T> Default { get; }

	// Methods

	// RVA: -1 Offset: -1
	public static EqualityComparer<T> get_Default() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2903710 Offset: 0x2903710 VA: 0x2903710
	|-EqualityComparer<string>.get_Default
	|-EqualityComparer<object>.get_Default
	|
	|-RVA: 0x2871FE4 Offset: 0x2871FE4 VA: 0x2871FE4
	|-EqualityComparer<BidStackData>.get_Default
	|
	|-RVA: 0x2872BA0 Offset: 0x2872BA0 VA: 0x2872BA0
	|-EqualityComparer<ButtonInfo>.get_Default
	|
	|-RVA: 0x287366C Offset: 0x287366C VA: 0x287366C
	|-EqualityComparer<CandleChartData.CandleValue>.get_Default
	|
	|-RVA: 0x2874228 Offset: 0x2874228 VA: 0x2874228
	|-EqualityComparer<ChartSparseDataSource.KeyElement>.get_Default
	|
	|-RVA: 0x28A5E64 Offset: 0x28A5E64 VA: 0x28A5E64
	|-EqualityComparer<ChartItemIndex>.get_Default
	|
	|-RVA: 0x28A6910 Offset: 0x28A6910 VA: 0x28A6910
	|-EqualityComparer<DoubleVector2>.get_Default
	|
	|-RVA: 0x28A73F0 Offset: 0x28A73F0 VA: 0x28A73F0
	|-EqualityComparer<DoubleVector3>.get_Default
	|
	|-RVA: 0x28A7F24 Offset: 0x28A7F24 VA: 0x28A7F24
	|-EqualityComparer<MixedSeriesGenericValue>.get_Default
	|
	|-RVA: 0x28A8AFC Offset: 0x28A8AFC VA: 0x28A8AFC
	|-EqualityComparer<ChosenLeague.ClubValue>.get_Default
	|
	|-RVA: 0x28A95A8 Offset: 0x28A95A8 VA: 0x28A95A8
	|-EqualityComparer<CameraState.CustomBlendable>.get_Default
	|
	|-RVA: 0x28AA074 Offset: 0x28AA074 VA: 0x28AA074
	|-EqualityComparer<CinemachineClearShot.Pair>.get_Default
	|
	|-RVA: 0x28AAB20 Offset: 0x28AAB20 VA: 0x28AAB20
	|-EqualityComparer<CinemachineStateDrivenCamera.HashPair>.get_Default
	|
	|-RVA: 0x28AB5CC Offset: 0x28AB5CC VA: 0x28AB5CC
	|-EqualityComparer<CompStatsInfo>.get_Default
	|
	|-RVA: 0x28AC078 Offset: 0x28AC078 VA: 0x28AC078
	|-EqualityComparer<CupTeamsInfo>.get_Default
	|
	|-RVA: 0x28ACB64 Offset: 0x28ACB64 VA: 0x28ACB64
	|-EqualityComparer<CupWeekNumInfo>.get_Default
	|
	|-RVA: 0x28AD630 Offset: 0x28AD630 VA: 0x28AD630
	|-EqualityComparer<ES2Header>.get_Default
	|
	|-RVA: 0x28AE1E8 Offset: 0x28AE1E8 VA: 0x28AE1E8
	|-EqualityComparer<ES2Tag>.get_Default
	|
	|-RVA: 0x28AEDB0 Offset: 0x28AEDB0 VA: 0x28AEDB0
	|-EqualityComparer<GifImageDesc>.get_Default
	|
	|-RVA: 0x28AF96C Offset: 0x28AF96C VA: 0x28AF96C
	|-EqualityComparer<LeagueWeekNumInfo>.get_Default
	|
	|-RVA: 0x28B0418 Offset: 0x28B0418 VA: 0x28B0418
	|-EqualityComparer<XPathNodeRef>.get_Default
	|
	|-RVA: 0x28B0EE4 Offset: 0x28B0EE4 VA: 0x28B0EE4
	|-EqualityComparer<BSYMMGR.TypeArrayKey>.get_Default
	|
	|-RVA: 0x28B19B0 Offset: 0x28B19B0 VA: 0x28B19B0
	|-EqualityComparer<KeyPair<object, object>>.get_Default
	|
	|-RVA: 0x28B247C Offset: 0x28B247C VA: 0x28B247C
	|-EqualityComparer<JsonPosition>.get_Default
	|
	|-RVA: 0x28B3034 Offset: 0x28B3034 VA: 0x28B3034
	|-EqualityComparer<StructMultiKey<object, object>>.get_Default
	|
	|-RVA: 0x28B3B00 Offset: 0x28B3B00 VA: 0x28B3B00
	|-EqualityComparer<BIHNode>.get_Default
	|
	|-RVA: 0x28B46B8 Offset: 0x28B46B8 VA: 0x28B46B8
	|-EqualityComparer<DFNode>.get_Default
	|
	|-RVA: 0x28B5274 Offset: 0x28B5274 VA: 0x28B5274
	|-EqualityComparer<HalfEdgeMesh.Face>.get_Default
	|
	|-RVA: 0x28B5D20 Offset: 0x28B5D20 VA: 0x28B5D20
	|-EqualityComparer<HalfEdgeMesh.HalfEdge>.get_Default
	|
	|-RVA: 0x28B68D8 Offset: 0x28B68D8 VA: 0x28B68D8
	|-EqualityComparer<HalfEdgeMesh.Vertex>.get_Default
	|
	|-RVA: 0x28B7490 Offset: 0x28B7490 VA: 0x28B7490
	|-EqualityComparer<StructuralConstraint>.get_Default
	|
	|-RVA: 0x28B7F5C Offset: 0x28B7F5C VA: 0x28B7F5C
	|-EqualityComparer<Oni.Contact>.get_Default
	|
	|-RVA: 0x28B8B30 Offset: 0x28B8B30 VA: 0x28B8B30
	|-EqualityComparer<PlayerConcernDebug.ClubConcernCount>.get_Default
	|
	|-RVA: 0x28B9674 Offset: 0x28B9674 VA: 0x28B9674
	|-EqualityComparer<SQLiteConnection.IndexInfo>.get_Default
	|
	|-RVA: 0x28BA1B8 Offset: 0x28BA1B8 VA: 0x28BA1B8
	|-EqualityComparer<SQLiteConnection.IndexedColumn>.get_Default
	|
	|-RVA: 0x28BAC84 Offset: 0x28BAC84 VA: 0x28BAC84
	|-EqualityComparer<bool>.get_Default
	|
	|-RVA: 0x28BB748 Offset: 0x28BB748 VA: 0x28BB748
	|-EqualityComparer<byte>.get_Default
	|
	|-RVA: 0x28BC200 Offset: 0x28BC200 VA: 0x28BC200
	|-EqualityComparer<char>.get_Default
	|
	|-RVA: 0x28BCCAC Offset: 0x28BCCAC VA: 0x28BCCAC
	|-EqualityComparer<DictionaryEntry>.get_Default
	|
	|-RVA: 0x28BD778 Offset: 0x28BD778 VA: 0x28BD778
	|-EqualityComparer<KeyValuePair<DateTime, object>>.get_Default
	|
	|-RVA: 0x28BE244 Offset: 0x28BE244 VA: 0x28BE244
	|-EqualityComparer<KeyValuePair<short, object>>.get_Default
	|
	|-RVA: 0x28BED10 Offset: 0x28BED10 VA: 0x28BED10
	|-EqualityComparer<KeyValuePair<int, byte>>.get_Default
	|
	|-RVA: 0x28BF7BC Offset: 0x28BF7BC VA: 0x28BF7BC
	|-EqualityComparer<KeyValuePair<int, DateTime>>.get_Default
	|
	|-RVA: 0x28C0288 Offset: 0x28C0288 VA: 0x28C0288
	|-EqualityComparer<KeyValuePair<int, short>>.get_Default
	|
	|-RVA: 0x28C0D34 Offset: 0x28C0D34 VA: 0x28C0D34
	|-EqualityComparer<KeyValuePair<int, int>>.get_Default
	|
	|-RVA: 0x28F8098 Offset: 0x28F8098 VA: 0x28F8098
	|-EqualityComparer<KeyValuePair<int, object>>.get_Default
	|
	|-RVA: 0x28F8B64 Offset: 0x28F8B64 VA: 0x28F8B64
	|-EqualityComparer<KeyValuePair<int, float>>.get_Default
	|
	|-RVA: 0x28F9610 Offset: 0x28F9610 VA: 0x28F9610
	|-EqualityComparer<KeyValuePair<object, object>>.get_Default
	|
	|-RVA: 0x28FA0DC Offset: 0x28FA0DC VA: 0x28FA0DC
	|-EqualityComparer<KeyValuePair<object, float>>.get_Default
	|
	|-RVA: 0x28FABA8 Offset: 0x28FABA8 VA: 0x28FABA8
	|-EqualityComparer<KeyValuePair<float, int>>.get_Default
	|
	|-RVA: 0x28FB654 Offset: 0x28FB654 VA: 0x28FB654
	|-EqualityComparer<DateTime>.get_Default
	|
	|-RVA: 0x28FC100 Offset: 0x28FC100 VA: 0x28FC100
	|-EqualityComparer<DateTimeOffset>.get_Default
	|
	|-RVA: 0x28FCBCC Offset: 0x28FCBCC VA: 0x28FCBCC
	|-EqualityComparer<Decimal>.get_Default
	|
	|-RVA: 0x28FD698 Offset: 0x28FD698 VA: 0x28FD698
	|-EqualityComparer<double>.get_Default
	|
	|-RVA: 0x28FE150 Offset: 0x28FE150 VA: 0x28FE150
	|-EqualityComparer<Guid>.get_Default
	|
	|-RVA: 0x28FEC1C Offset: 0x28FEC1C VA: 0x28FEC1C
	|-EqualityComparer<ZipGenericExtraField>.get_Default
	|
	|-RVA: 0x28FF6E8 Offset: 0x28FF6E8 VA: 0x28FF6E8
	|-EqualityComparer<short>.get_Default
	|
	|-RVA: 0x2900194 Offset: 0x2900194 VA: 0x2900194
	|-EqualityComparer<int>.get_Default
	|
	|-RVA: 0x2900C40 Offset: 0x2900C40 VA: 0x2900C40
	|-EqualityComparer<Int32Enum>.get_Default
	|
	|-RVA: 0x29016EC Offset: 0x29016EC VA: 0x29016EC
	|-EqualityComparer<long>.get_Default
	|
	|-RVA: 0x2902198 Offset: 0x2902198 VA: 0x2902198
	|-EqualityComparer<IntPtr>.get_Default
	|
	|-RVA: 0x2902C44 Offset: 0x2902C44 VA: 0x2902C44
	|-EqualityComparer<InterpretedFrameInfo>.get_Default
	|
	|-RVA: 0x29041A4 Offset: 0x29041A4 VA: 0x29041A4
	|-EqualityComparer<ResourceLocator>.get_Default
	|
	|-RVA: 0x2904C70 Offset: 0x2904C70 VA: 0x2904C70
	|-EqualityComparer<HandleRef>.get_Default
	|
	|-RVA: 0x290573C Offset: 0x290573C VA: 0x290573C
	|-EqualityComparer<sbyte>.get_Default
	|
	|-RVA: 0x29061F4 Offset: 0x29061F4 VA: 0x29061F4
	|-EqualityComparer<float>.get_Default
	|
	|-RVA: 0x2906CAC Offset: 0x2906CAC VA: 0x2906CAC
	|-EqualityComparer<TimeSpan>.get_Default
	|
	|-RVA: 0x2907758 Offset: 0x2907758 VA: 0x2907758
	|-EqualityComparer<ushort>.get_Default
	|
	|-RVA: 0x2908204 Offset: 0x2908204 VA: 0x2908204
	|-EqualityComparer<uint>.get_Default
	|
	|-RVA: 0x2908CB0 Offset: 0x2908CB0 VA: 0x2908CB0
	|-EqualityComparer<UInt32Enum>.get_Default
	|
	|-RVA: 0x290975C Offset: 0x290975C VA: 0x290975C
	|-EqualityComparer<ulong>.get_Default
	|
	|-RVA: 0x290A208 Offset: 0x290A208 VA: 0x290A208
	|-EqualityComparer<ValueTuple<int, object>>.get_Default
	|
	|-RVA: 0x290ACD4 Offset: 0x290ACD4 VA: 0x290ACD4
	|-EqualityComparer<ValueTuple<object, int>>.get_Default
	|
	|-RVA: 0x290B7A0 Offset: 0x290B7A0 VA: 0x290B7A0
	|-EqualityComparer<ValueTuple<object, ValueTuple<object, int>>>.get_Default
	|
	|-RVA: 0x290C358 Offset: 0x290C358 VA: 0x290C358
	|-EqualityComparer<RangePositionInfo>.get_Default
	|
	|-RVA: 0x290CE24 Offset: 0x290CE24 VA: 0x290CE24
	|-EqualityComparer<XmlSchemaObjectTable.XmlSchemaObjectEntry>.get_Default
	|
	|-RVA: 0x290D8F0 Offset: 0x290D8F0 VA: 0x290D8F0
	|-EqualityComparer<TexturePacker.SpriteData>.get_Default
	|
	|-RVA: 0x290E4AC Offset: 0x290E4AC VA: 0x290E4AC
	|-EqualityComparer<Settings.NotificationProfile>.get_Default
	|
	|-RVA: 0x290F084 Offset: 0x290F084 VA: 0x290F084
	|-EqualityComparer<AnimatorClipInfo>.get_Default
	|
	|-RVA: 0x290FB30 Offset: 0x290FB30 VA: 0x290FB30
	|-EqualityComparer<BeforeRenderHelper.OrderBlock>.get_Default
	|
	|-RVA: 0x29105FC Offset: 0x29105FC VA: 0x29105FC
	|-EqualityComparer<Color32>.get_Default
	|
	|-RVA: 0x29110A8 Offset: 0x29110A8 VA: 0x29110A8
	|-EqualityComparer<Color>.get_Default
	|
	|-RVA: 0x2911BE0 Offset: 0x2911BE0 VA: 0x2911BE0
	|-EqualityComparer<RaycastResult>.get_Default
	|
	|-RVA: 0x29127B8 Offset: 0x29127B8 VA: 0x29127B8
	|-EqualityComparer<RenderGraphMutableResource>.get_Default
	|
	|-RVA: 0x27AEE44 Offset: 0x27AEE44 VA: 0x27AEE44
	|-EqualityComparer<RenderGraphResource>.get_Default
	|
	|-RVA: 0x27AF8F0 Offset: 0x27AF8F0 VA: 0x27AF8F0
	|-EqualityComparer<ContourVertex>.get_Default
	|
	|-RVA: 0x27B04A8 Offset: 0x27B04A8 VA: 0x27B04A8
	|-EqualityComparer<ShadowUtility.Edge>.get_Default
	|
	|-RVA: 0x27B1060 Offset: 0x27B1060 VA: 0x27B1060
	|-EqualityComparer<TerrainUtility.TerrainMap.TileCoord>.get_Default
	|
	|-RVA: 0x27B1B0C Offset: 0x27B1B0C VA: 0x27B1B0C
	|-EqualityComparer<GradientAlphaKey>.get_Default
	|
	|-RVA: 0x27B25EC Offset: 0x27B25EC VA: 0x27B25EC
	|-EqualityComparer<GradientColorKey>.get_Default
	|
	|-RVA: 0x27B31A4 Offset: 0x27B31A4 VA: 0x27B31A4
	|-EqualityComparer<LayerMask>.get_Default
	|
	|-RVA: 0x27B3C50 Offset: 0x27B3C50 VA: 0x27B3C50
	|-EqualityComparer<Matrix4x4>.get_Default
	|
	|-RVA: 0x27B480C Offset: 0x27B480C VA: 0x27B480C
	|-EqualityComparer<Playable>.get_Default
	|
	|-RVA: 0x27B52D8 Offset: 0x27B52D8 VA: 0x27B52D8
	|-EqualityComparer<PlayableBinding>.get_Default
	|
	|-RVA: 0x27B5E1C Offset: 0x27B5E1C VA: 0x27B5E1C
	|-EqualityComparer<Quaternion>.get_Default
	|
	|-RVA: 0x27B6954 Offset: 0x27B6954 VA: 0x27B6954
	|-EqualityComparer<RaycastHit2D>.get_Default
	|
	|-RVA: 0x27B751C Offset: 0x27B751C VA: 0x27B751C
	|-EqualityComparer<ShaderTagId>.get_Default
	|
	|-RVA: 0x27B7FC8 Offset: 0x27B7FC8 VA: 0x27B7FC8
	|-EqualityComparer<GlyphRect>.get_Default
	|
	|-RVA: 0x27B8A94 Offset: 0x27B8A94 VA: 0x27B8A94
	|-EqualityComparer<AnimationOutputWeightProcessor.WeightInfo>.get_Default
	|
	|-RVA: 0x27B965C Offset: 0x27B965C VA: 0x27B965C
	|-EqualityComparer<IntervalTreeNode>.get_Default
	|
	|-RVA: 0x27BA214 Offset: 0x27BA214 VA: 0x27BA214
	|-EqualityComparer<IntervalTree.Entry<object>>.get_Default
	|
	|-RVA: 0x27BADCC Offset: 0x27BADCC VA: 0x27BADCC
	|-EqualityComparer<TimeNotificationBehaviour.NotificationEntry>.get_Default
	|
	|-RVA: 0x27BB984 Offset: 0x27BB984 VA: 0x27BB984
	|-EqualityComparer<ColorBlock>.get_Default
	|
	|-RVA: 0x27BC55C Offset: 0x27BC55C VA: 0x27BC55C
	|-EqualityComparer<Navigation>.get_Default
	|
	|-RVA: 0x27BD124 Offset: 0x27BD124 VA: 0x27BD124
	|-EqualityComparer<SpriteState>.get_Default
	|
	|-RVA: 0x27BDC68 Offset: 0x27BDC68 VA: 0x27BDC68
	|-EqualityComparer<UICharInfo>.get_Default
	|
	|-RVA: 0x27BE79C Offset: 0x27BE79C VA: 0x27BE79C
	|-EqualityComparer<UILineInfo>.get_Default
	|
	|-RVA: 0x27BF268 Offset: 0x27BF268 VA: 0x27BF268
	|-EqualityComparer<UIVertex>.get_Default
	|
	|-RVA: 0x27BFE40 Offset: 0x27BFE40 VA: 0x27BFE40
	|-EqualityComparer<UnitySynchronizationContext.WorkRequest>.get_Default
	|
	|-RVA: 0x27C09F8 Offset: 0x27C09F8 VA: 0x27C09F8
	|-EqualityComparer<Vector2>.get_Default
	|
	|-RVA: 0x27C14D8 Offset: 0x27C14D8 VA: 0x27C14D8
	|-EqualityComparer<Vector2Int>.get_Default
	|
	|-RVA: 0x27C1F84 Offset: 0x27C1F84 VA: 0x27C1F84
	|-EqualityComparer<Vector3>.get_Default
	|
	|-RVA: 0x27C2AB8 Offset: 0x27C2AB8 VA: 0x27C2AB8
	|-EqualityComparer<Vector4>.get_Default
	|
	|-RVA: 0x27C35F0 Offset: 0x27C35F0 VA: 0x27C35F0
	|-EqualityComparer<paragraph>.get_Default
	*/

	// RVA: -1 Offset: -1
	private static EqualityComparer<T> CreateComparer() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28720C8 Offset: 0x28720C8 VA: 0x28720C8
	|-EqualityComparer<BidStackData>.CreateComparer
	|
	|-RVA: 0x2872C84 Offset: 0x2872C84 VA: 0x2872C84
	|-EqualityComparer<ButtonInfo>.CreateComparer
	|
	|-RVA: 0x2873750 Offset: 0x2873750 VA: 0x2873750
	|-EqualityComparer<CandleChartData.CandleValue>.CreateComparer
	|
	|-RVA: 0x287430C Offset: 0x287430C VA: 0x287430C
	|-EqualityComparer<ChartSparseDataSource.KeyElement>.CreateComparer
	|
	|-RVA: 0x28A5F48 Offset: 0x28A5F48 VA: 0x28A5F48
	|-EqualityComparer<ChartItemIndex>.CreateComparer
	|
	|-RVA: 0x28A69F4 Offset: 0x28A69F4 VA: 0x28A69F4
	|-EqualityComparer<DoubleVector2>.CreateComparer
	|
	|-RVA: 0x28A74D4 Offset: 0x28A74D4 VA: 0x28A74D4
	|-EqualityComparer<DoubleVector3>.CreateComparer
	|
	|-RVA: 0x28A8008 Offset: 0x28A8008 VA: 0x28A8008
	|-EqualityComparer<MixedSeriesGenericValue>.CreateComparer
	|
	|-RVA: 0x28A8BE0 Offset: 0x28A8BE0 VA: 0x28A8BE0
	|-EqualityComparer<ChosenLeague.ClubValue>.CreateComparer
	|
	|-RVA: 0x28A968C Offset: 0x28A968C VA: 0x28A968C
	|-EqualityComparer<CameraState.CustomBlendable>.CreateComparer
	|
	|-RVA: 0x28AA158 Offset: 0x28AA158 VA: 0x28AA158
	|-EqualityComparer<CinemachineClearShot.Pair>.CreateComparer
	|
	|-RVA: 0x28AAC04 Offset: 0x28AAC04 VA: 0x28AAC04
	|-EqualityComparer<CinemachineStateDrivenCamera.HashPair>.CreateComparer
	|
	|-RVA: 0x28AB6B0 Offset: 0x28AB6B0 VA: 0x28AB6B0
	|-EqualityComparer<CompStatsInfo>.CreateComparer
	|
	|-RVA: 0x28AC15C Offset: 0x28AC15C VA: 0x28AC15C
	|-EqualityComparer<CupTeamsInfo>.CreateComparer
	|
	|-RVA: 0x28ACC48 Offset: 0x28ACC48 VA: 0x28ACC48
	|-EqualityComparer<CupWeekNumInfo>.CreateComparer
	|
	|-RVA: 0x28AD714 Offset: 0x28AD714 VA: 0x28AD714
	|-EqualityComparer<ES2Header>.CreateComparer
	|
	|-RVA: 0x28AE2CC Offset: 0x28AE2CC VA: 0x28AE2CC
	|-EqualityComparer<ES2Tag>.CreateComparer
	|
	|-RVA: 0x28AEE94 Offset: 0x28AEE94 VA: 0x28AEE94
	|-EqualityComparer<GifImageDesc>.CreateComparer
	|
	|-RVA: 0x28AFA50 Offset: 0x28AFA50 VA: 0x28AFA50
	|-EqualityComparer<LeagueWeekNumInfo>.CreateComparer
	|
	|-RVA: 0x28B04FC Offset: 0x28B04FC VA: 0x28B04FC
	|-EqualityComparer<XPathNodeRef>.CreateComparer
	|
	|-RVA: 0x28B0FC8 Offset: 0x28B0FC8 VA: 0x28B0FC8
	|-EqualityComparer<BSYMMGR.TypeArrayKey>.CreateComparer
	|
	|-RVA: 0x28B1A94 Offset: 0x28B1A94 VA: 0x28B1A94
	|-EqualityComparer<KeyPair<object, object>>.CreateComparer
	|
	|-RVA: 0x28B2560 Offset: 0x28B2560 VA: 0x28B2560
	|-EqualityComparer<JsonPosition>.CreateComparer
	|
	|-RVA: 0x28B3118 Offset: 0x28B3118 VA: 0x28B3118
	|-EqualityComparer<StructMultiKey<object, object>>.CreateComparer
	|
	|-RVA: 0x28B3BE4 Offset: 0x28B3BE4 VA: 0x28B3BE4
	|-EqualityComparer<BIHNode>.CreateComparer
	|
	|-RVA: 0x28B479C Offset: 0x28B479C VA: 0x28B479C
	|-EqualityComparer<DFNode>.CreateComparer
	|
	|-RVA: 0x28B5358 Offset: 0x28B5358 VA: 0x28B5358
	|-EqualityComparer<HalfEdgeMesh.Face>.CreateComparer
	|
	|-RVA: 0x28B5E04 Offset: 0x28B5E04 VA: 0x28B5E04
	|-EqualityComparer<HalfEdgeMesh.HalfEdge>.CreateComparer
	|
	|-RVA: 0x28B69BC Offset: 0x28B69BC VA: 0x28B69BC
	|-EqualityComparer<HalfEdgeMesh.Vertex>.CreateComparer
	|
	|-RVA: 0x28B7574 Offset: 0x28B7574 VA: 0x28B7574
	|-EqualityComparer<StructuralConstraint>.CreateComparer
	|
	|-RVA: 0x28B8040 Offset: 0x28B8040 VA: 0x28B8040
	|-EqualityComparer<Oni.Contact>.CreateComparer
	|
	|-RVA: 0x28B8C14 Offset: 0x28B8C14 VA: 0x28B8C14
	|-EqualityComparer<PlayerConcernDebug.ClubConcernCount>.CreateComparer
	|
	|-RVA: 0x28B9758 Offset: 0x28B9758 VA: 0x28B9758
	|-EqualityComparer<SQLiteConnection.IndexInfo>.CreateComparer
	|
	|-RVA: 0x28BA29C Offset: 0x28BA29C VA: 0x28BA29C
	|-EqualityComparer<SQLiteConnection.IndexedColumn>.CreateComparer
	|
	|-RVA: 0x28BAD68 Offset: 0x28BAD68 VA: 0x28BAD68
	|-EqualityComparer<bool>.CreateComparer
	|
	|-RVA: 0x28BB82C Offset: 0x28BB82C VA: 0x28BB82C
	|-EqualityComparer<byte>.CreateComparer
	|
	|-RVA: 0x28BC2E4 Offset: 0x28BC2E4 VA: 0x28BC2E4
	|-EqualityComparer<char>.CreateComparer
	|
	|-RVA: 0x28BCD90 Offset: 0x28BCD90 VA: 0x28BCD90
	|-EqualityComparer<DictionaryEntry>.CreateComparer
	|
	|-RVA: 0x28BD85C Offset: 0x28BD85C VA: 0x28BD85C
	|-EqualityComparer<KeyValuePair<DateTime, object>>.CreateComparer
	|
	|-RVA: 0x28BE328 Offset: 0x28BE328 VA: 0x28BE328
	|-EqualityComparer<KeyValuePair<short, object>>.CreateComparer
	|
	|-RVA: 0x28BEDF4 Offset: 0x28BEDF4 VA: 0x28BEDF4
	|-EqualityComparer<KeyValuePair<int, byte>>.CreateComparer
	|
	|-RVA: 0x28BF8A0 Offset: 0x28BF8A0 VA: 0x28BF8A0
	|-EqualityComparer<KeyValuePair<int, DateTime>>.CreateComparer
	|
	|-RVA: 0x28C036C Offset: 0x28C036C VA: 0x28C036C
	|-EqualityComparer<KeyValuePair<int, short>>.CreateComparer
	|
	|-RVA: 0x28C0E18 Offset: 0x28C0E18 VA: 0x28C0E18
	|-EqualityComparer<KeyValuePair<int, int>>.CreateComparer
	|
	|-RVA: 0x28F817C Offset: 0x28F817C VA: 0x28F817C
	|-EqualityComparer<KeyValuePair<int, object>>.CreateComparer
	|
	|-RVA: 0x28F8C48 Offset: 0x28F8C48 VA: 0x28F8C48
	|-EqualityComparer<KeyValuePair<int, float>>.CreateComparer
	|
	|-RVA: 0x28F96F4 Offset: 0x28F96F4 VA: 0x28F96F4
	|-EqualityComparer<KeyValuePair<object, object>>.CreateComparer
	|
	|-RVA: 0x28FA1C0 Offset: 0x28FA1C0 VA: 0x28FA1C0
	|-EqualityComparer<KeyValuePair<object, float>>.CreateComparer
	|
	|-RVA: 0x28FAC8C Offset: 0x28FAC8C VA: 0x28FAC8C
	|-EqualityComparer<KeyValuePair<float, int>>.CreateComparer
	|
	|-RVA: 0x28FB738 Offset: 0x28FB738 VA: 0x28FB738
	|-EqualityComparer<DateTime>.CreateComparer
	|
	|-RVA: 0x28FC1E4 Offset: 0x28FC1E4 VA: 0x28FC1E4
	|-EqualityComparer<DateTimeOffset>.CreateComparer
	|
	|-RVA: 0x28FCCB0 Offset: 0x28FCCB0 VA: 0x28FCCB0
	|-EqualityComparer<Decimal>.CreateComparer
	|
	|-RVA: 0x28FD77C Offset: 0x28FD77C VA: 0x28FD77C
	|-EqualityComparer<double>.CreateComparer
	|
	|-RVA: 0x28FE234 Offset: 0x28FE234 VA: 0x28FE234
	|-EqualityComparer<Guid>.CreateComparer
	|
	|-RVA: 0x28FED00 Offset: 0x28FED00 VA: 0x28FED00
	|-EqualityComparer<ZipGenericExtraField>.CreateComparer
	|
	|-RVA: 0x28FF7CC Offset: 0x28FF7CC VA: 0x28FF7CC
	|-EqualityComparer<short>.CreateComparer
	|
	|-RVA: 0x2900278 Offset: 0x2900278 VA: 0x2900278
	|-EqualityComparer<int>.CreateComparer
	|
	|-RVA: 0x2900D24 Offset: 0x2900D24 VA: 0x2900D24
	|-EqualityComparer<Int32Enum>.CreateComparer
	|
	|-RVA: 0x29017D0 Offset: 0x29017D0 VA: 0x29017D0
	|-EqualityComparer<long>.CreateComparer
	|
	|-RVA: 0x290227C Offset: 0x290227C VA: 0x290227C
	|-EqualityComparer<IntPtr>.CreateComparer
	|
	|-RVA: 0x2902D28 Offset: 0x2902D28 VA: 0x2902D28
	|-EqualityComparer<InterpretedFrameInfo>.CreateComparer
	|
	|-RVA: 0x29037F4 Offset: 0x29037F4 VA: 0x29037F4
	|-EqualityComparer<object>.CreateComparer
	|
	|-RVA: 0x2904288 Offset: 0x2904288 VA: 0x2904288
	|-EqualityComparer<ResourceLocator>.CreateComparer
	|
	|-RVA: 0x2904D54 Offset: 0x2904D54 VA: 0x2904D54
	|-EqualityComparer<HandleRef>.CreateComparer
	|
	|-RVA: 0x2905820 Offset: 0x2905820 VA: 0x2905820
	|-EqualityComparer<sbyte>.CreateComparer
	|
	|-RVA: 0x29062D8 Offset: 0x29062D8 VA: 0x29062D8
	|-EqualityComparer<float>.CreateComparer
	|
	|-RVA: 0x2906D90 Offset: 0x2906D90 VA: 0x2906D90
	|-EqualityComparer<TimeSpan>.CreateComparer
	|
	|-RVA: 0x290783C Offset: 0x290783C VA: 0x290783C
	|-EqualityComparer<ushort>.CreateComparer
	|
	|-RVA: 0x29082E8 Offset: 0x29082E8 VA: 0x29082E8
	|-EqualityComparer<uint>.CreateComparer
	|
	|-RVA: 0x2908D94 Offset: 0x2908D94 VA: 0x2908D94
	|-EqualityComparer<UInt32Enum>.CreateComparer
	|
	|-RVA: 0x2909840 Offset: 0x2909840 VA: 0x2909840
	|-EqualityComparer<ulong>.CreateComparer
	|
	|-RVA: 0x290A2EC Offset: 0x290A2EC VA: 0x290A2EC
	|-EqualityComparer<ValueTuple<int, object>>.CreateComparer
	|
	|-RVA: 0x290ADB8 Offset: 0x290ADB8 VA: 0x290ADB8
	|-EqualityComparer<ValueTuple<object, int>>.CreateComparer
	|
	|-RVA: 0x290B884 Offset: 0x290B884 VA: 0x290B884
	|-EqualityComparer<ValueTuple<object, ValueTuple<object, int>>>.CreateComparer
	|
	|-RVA: 0x290C43C Offset: 0x290C43C VA: 0x290C43C
	|-EqualityComparer<RangePositionInfo>.CreateComparer
	|
	|-RVA: 0x290CF08 Offset: 0x290CF08 VA: 0x290CF08
	|-EqualityComparer<XmlSchemaObjectTable.XmlSchemaObjectEntry>.CreateComparer
	|
	|-RVA: 0x290D9D4 Offset: 0x290D9D4 VA: 0x290D9D4
	|-EqualityComparer<TexturePacker.SpriteData>.CreateComparer
	|
	|-RVA: 0x290E590 Offset: 0x290E590 VA: 0x290E590
	|-EqualityComparer<Settings.NotificationProfile>.CreateComparer
	|
	|-RVA: 0x290F168 Offset: 0x290F168 VA: 0x290F168
	|-EqualityComparer<AnimatorClipInfo>.CreateComparer
	|
	|-RVA: 0x290FC14 Offset: 0x290FC14 VA: 0x290FC14
	|-EqualityComparer<BeforeRenderHelper.OrderBlock>.CreateComparer
	|
	|-RVA: 0x29106E0 Offset: 0x29106E0 VA: 0x29106E0
	|-EqualityComparer<Color32>.CreateComparer
	|
	|-RVA: 0x291118C Offset: 0x291118C VA: 0x291118C
	|-EqualityComparer<Color>.CreateComparer
	|
	|-RVA: 0x2911CC4 Offset: 0x2911CC4 VA: 0x2911CC4
	|-EqualityComparer<RaycastResult>.CreateComparer
	|
	|-RVA: 0x291289C Offset: 0x291289C VA: 0x291289C
	|-EqualityComparer<RenderGraphMutableResource>.CreateComparer
	|
	|-RVA: 0x27AEF28 Offset: 0x27AEF28 VA: 0x27AEF28
	|-EqualityComparer<RenderGraphResource>.CreateComparer
	|
	|-RVA: 0x27AF9D4 Offset: 0x27AF9D4 VA: 0x27AF9D4
	|-EqualityComparer<ContourVertex>.CreateComparer
	|
	|-RVA: 0x27B058C Offset: 0x27B058C VA: 0x27B058C
	|-EqualityComparer<ShadowUtility.Edge>.CreateComparer
	|
	|-RVA: 0x27B1144 Offset: 0x27B1144 VA: 0x27B1144
	|-EqualityComparer<TerrainUtility.TerrainMap.TileCoord>.CreateComparer
	|
	|-RVA: 0x27B1BF0 Offset: 0x27B1BF0 VA: 0x27B1BF0
	|-EqualityComparer<GradientAlphaKey>.CreateComparer
	|
	|-RVA: 0x27B26D0 Offset: 0x27B26D0 VA: 0x27B26D0
	|-EqualityComparer<GradientColorKey>.CreateComparer
	|
	|-RVA: 0x27B3288 Offset: 0x27B3288 VA: 0x27B3288
	|-EqualityComparer<LayerMask>.CreateComparer
	|
	|-RVA: 0x27B3D34 Offset: 0x27B3D34 VA: 0x27B3D34
	|-EqualityComparer<Matrix4x4>.CreateComparer
	|
	|-RVA: 0x27B48F0 Offset: 0x27B48F0 VA: 0x27B48F0
	|-EqualityComparer<Playable>.CreateComparer
	|
	|-RVA: 0x27B53BC Offset: 0x27B53BC VA: 0x27B53BC
	|-EqualityComparer<PlayableBinding>.CreateComparer
	|
	|-RVA: 0x27B5F00 Offset: 0x27B5F00 VA: 0x27B5F00
	|-EqualityComparer<Quaternion>.CreateComparer
	|
	|-RVA: 0x27B6A38 Offset: 0x27B6A38 VA: 0x27B6A38
	|-EqualityComparer<RaycastHit2D>.CreateComparer
	|
	|-RVA: 0x27B7600 Offset: 0x27B7600 VA: 0x27B7600
	|-EqualityComparer<ShaderTagId>.CreateComparer
	|
	|-RVA: 0x27B80AC Offset: 0x27B80AC VA: 0x27B80AC
	|-EqualityComparer<GlyphRect>.CreateComparer
	|
	|-RVA: 0x27B8B78 Offset: 0x27B8B78 VA: 0x27B8B78
	|-EqualityComparer<AnimationOutputWeightProcessor.WeightInfo>.CreateComparer
	|
	|-RVA: 0x27B9740 Offset: 0x27B9740 VA: 0x27B9740
	|-EqualityComparer<IntervalTreeNode>.CreateComparer
	|
	|-RVA: 0x27BA2F8 Offset: 0x27BA2F8 VA: 0x27BA2F8
	|-EqualityComparer<IntervalTree.Entry<object>>.CreateComparer
	|
	|-RVA: 0x27BAEB0 Offset: 0x27BAEB0 VA: 0x27BAEB0
	|-EqualityComparer<TimeNotificationBehaviour.NotificationEntry>.CreateComparer
	|
	|-RVA: 0x27BBA68 Offset: 0x27BBA68 VA: 0x27BBA68
	|-EqualityComparer<ColorBlock>.CreateComparer
	|
	|-RVA: 0x27BC640 Offset: 0x27BC640 VA: 0x27BC640
	|-EqualityComparer<Navigation>.CreateComparer
	|
	|-RVA: 0x27BD208 Offset: 0x27BD208 VA: 0x27BD208
	|-EqualityComparer<SpriteState>.CreateComparer
	|
	|-RVA: 0x27BDD4C Offset: 0x27BDD4C VA: 0x27BDD4C
	|-EqualityComparer<UICharInfo>.CreateComparer
	|
	|-RVA: 0x27BE880 Offset: 0x27BE880 VA: 0x27BE880
	|-EqualityComparer<UILineInfo>.CreateComparer
	|
	|-RVA: 0x27BF34C Offset: 0x27BF34C VA: 0x27BF34C
	|-EqualityComparer<UIVertex>.CreateComparer
	|
	|-RVA: 0x27BFF24 Offset: 0x27BFF24 VA: 0x27BFF24
	|-EqualityComparer<UnitySynchronizationContext.WorkRequest>.CreateComparer
	|
	|-RVA: 0x27C0ADC Offset: 0x27C0ADC VA: 0x27C0ADC
	|-EqualityComparer<Vector2>.CreateComparer
	|
	|-RVA: 0x27C15BC Offset: 0x27C15BC VA: 0x27C15BC
	|-EqualityComparer<Vector2Int>.CreateComparer
	|
	|-RVA: 0x27C2068 Offset: 0x27C2068 VA: 0x27C2068
	|-EqualityComparer<Vector3>.CreateComparer
	|
	|-RVA: 0x27C2B9C Offset: 0x27C2B9C VA: 0x27C2B9C
	|-EqualityComparer<Vector4>.CreateComparer
	|
	|-RVA: 0x27C36D4 Offset: 0x27C36D4 VA: 0x27C36D4
	|-EqualityComparer<paragraph>.CreateComparer
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public abstract bool Equals(T x, T y);
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-EqualityComparer<object>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public abstract int GetHashCode(T obj);
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-EqualityComparer<object>.GetHashCode
	*/

	// RVA: -1 Offset: -1 Slot: 10
	internal virtual int IndexOf(T[] array, T value, int startIndex, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28726F4 Offset: 0x28726F4 VA: 0x28726F4
	|-EqualityComparer<BidStackData>.IndexOf
	|
	|-RVA: 0x28732B0 Offset: 0x28732B0 VA: 0x28732B0
	|-EqualityComparer<ButtonInfo>.IndexOf
	|
	|-RVA: 0x2873D7C Offset: 0x2873D7C VA: 0x2873D7C
	|-EqualityComparer<CandleChartData.CandleValue>.IndexOf
	|
	|-RVA: 0x2874938 Offset: 0x2874938 VA: 0x2874938
	|-EqualityComparer<ChartSparseDataSource.KeyElement>.IndexOf
	|
	|-RVA: 0x28A6574 Offset: 0x28A6574 VA: 0x28A6574
	|-EqualityComparer<ChartItemIndex>.IndexOf
	|
	|-RVA: 0x28A7020 Offset: 0x28A7020 VA: 0x28A7020
	|-EqualityComparer<DoubleVector2>.IndexOf
	|
	|-RVA: 0x28A7B00 Offset: 0x28A7B00 VA: 0x28A7B00
	|-EqualityComparer<DoubleVector3>.IndexOf
	|
	|-RVA: 0x28A8634 Offset: 0x28A8634 VA: 0x28A8634
	|-EqualityComparer<MixedSeriesGenericValue>.IndexOf
	|
	|-RVA: 0x28A920C Offset: 0x28A920C VA: 0x28A920C
	|-EqualityComparer<ChosenLeague.ClubValue>.IndexOf
	|
	|-RVA: 0x28A9CB8 Offset: 0x28A9CB8 VA: 0x28A9CB8
	|-EqualityComparer<CameraState.CustomBlendable>.IndexOf
	|
	|-RVA: 0x28AA784 Offset: 0x28AA784 VA: 0x28AA784
	|-EqualityComparer<CinemachineClearShot.Pair>.IndexOf
	|
	|-RVA: 0x28AB230 Offset: 0x28AB230 VA: 0x28AB230
	|-EqualityComparer<CinemachineStateDrivenCamera.HashPair>.IndexOf
	|
	|-RVA: 0x28ABCDC Offset: 0x28ABCDC VA: 0x28ABCDC
	|-EqualityComparer<CompStatsInfo>.IndexOf
	|
	|-RVA: 0x28AC788 Offset: 0x28AC788 VA: 0x28AC788
	|-EqualityComparer<CupTeamsInfo>.IndexOf
	|
	|-RVA: 0x28AD274 Offset: 0x28AD274 VA: 0x28AD274
	|-EqualityComparer<CupWeekNumInfo>.IndexOf
	|
	|-RVA: 0x28ADD40 Offset: 0x28ADD40 VA: 0x28ADD40
	|-EqualityComparer<ES2Header>.IndexOf
	|
	|-RVA: 0x28AE8F8 Offset: 0x28AE8F8 VA: 0x28AE8F8
	|-EqualityComparer<ES2Tag>.IndexOf
	|
	|-RVA: 0x28AF4C0 Offset: 0x28AF4C0 VA: 0x28AF4C0
	|-EqualityComparer<GifImageDesc>.IndexOf
	|
	|-RVA: 0x28B007C Offset: 0x28B007C VA: 0x28B007C
	|-EqualityComparer<LeagueWeekNumInfo>.IndexOf
	|
	|-RVA: 0x28B0B28 Offset: 0x28B0B28 VA: 0x28B0B28
	|-EqualityComparer<XPathNodeRef>.IndexOf
	|
	|-RVA: 0x28B15F4 Offset: 0x28B15F4 VA: 0x28B15F4
	|-EqualityComparer<BSYMMGR.TypeArrayKey>.IndexOf
	|
	|-RVA: 0x28B20C0 Offset: 0x28B20C0 VA: 0x28B20C0
	|-EqualityComparer<KeyPair<object, object>>.IndexOf
	|
	|-RVA: 0x28B2B8C Offset: 0x28B2B8C VA: 0x28B2B8C
	|-EqualityComparer<JsonPosition>.IndexOf
	|
	|-RVA: 0x28B3744 Offset: 0x28B3744 VA: 0x28B3744
	|-EqualityComparer<StructMultiKey<object, object>>.IndexOf
	|
	|-RVA: 0x28B4210 Offset: 0x28B4210 VA: 0x28B4210
	|-EqualityComparer<BIHNode>.IndexOf
	|
	|-RVA: 0x28B4DC8 Offset: 0x28B4DC8 VA: 0x28B4DC8
	|-EqualityComparer<DFNode>.IndexOf
	|
	|-RVA: 0x28B5984 Offset: 0x28B5984 VA: 0x28B5984
	|-EqualityComparer<HalfEdgeMesh.Face>.IndexOf
	|
	|-RVA: 0x28B6430 Offset: 0x28B6430 VA: 0x28B6430
	|-EqualityComparer<HalfEdgeMesh.HalfEdge>.IndexOf
	|
	|-RVA: 0x28B6FE8 Offset: 0x28B6FE8 VA: 0x28B6FE8
	|-EqualityComparer<HalfEdgeMesh.Vertex>.IndexOf
	|
	|-RVA: 0x28B7BA0 Offset: 0x28B7BA0 VA: 0x28B7BA0
	|-EqualityComparer<StructuralConstraint>.IndexOf
	|
	|-RVA: 0x28B866C Offset: 0x28B866C VA: 0x28B866C
	|-EqualityComparer<Oni.Contact>.IndexOf
	|
	|-RVA: 0x28B9240 Offset: 0x28B9240 VA: 0x28B9240
	|-EqualityComparer<PlayerConcernDebug.ClubConcernCount>.IndexOf
	|
	|-RVA: 0x28B9D84 Offset: 0x28B9D84 VA: 0x28B9D84
	|-EqualityComparer<SQLiteConnection.IndexInfo>.IndexOf
	|
	|-RVA: 0x28BA8C8 Offset: 0x28BA8C8 VA: 0x28BA8C8
	|-EqualityComparer<SQLiteConnection.IndexedColumn>.IndexOf
	|
	|-RVA: 0x28BB394 Offset: 0x28BB394 VA: 0x28BB394
	|-EqualityComparer<bool>.IndexOf
	|
	|-RVA: 0x28BBE58 Offset: 0x28BBE58 VA: 0x28BBE58
	|-EqualityComparer<byte>.IndexOf
	|
	|-RVA: 0x28BC910 Offset: 0x28BC910 VA: 0x28BC910
	|-EqualityComparer<char>.IndexOf
	|
	|-RVA: 0x28BD3BC Offset: 0x28BD3BC VA: 0x28BD3BC
	|-EqualityComparer<DictionaryEntry>.IndexOf
	|
	|-RVA: 0x28BDE88 Offset: 0x28BDE88 VA: 0x28BDE88
	|-EqualityComparer<KeyValuePair<DateTime, object>>.IndexOf
	|
	|-RVA: 0x28BE954 Offset: 0x28BE954 VA: 0x28BE954
	|-EqualityComparer<KeyValuePair<short, object>>.IndexOf
	|
	|-RVA: 0x28BF420 Offset: 0x28BF420 VA: 0x28BF420
	|-EqualityComparer<KeyValuePair<int, byte>>.IndexOf
	|
	|-RVA: 0x28BFECC Offset: 0x28BFECC VA: 0x28BFECC
	|-EqualityComparer<KeyValuePair<int, DateTime>>.IndexOf
	|
	|-RVA: 0x28C0998 Offset: 0x28C0998 VA: 0x28C0998
	|-EqualityComparer<KeyValuePair<int, short>>.IndexOf
	|
	|-RVA: 0x28C1444 Offset: 0x28C1444 VA: 0x28C1444
	|-EqualityComparer<KeyValuePair<int, int>>.IndexOf
	|
	|-RVA: 0x28F87A8 Offset: 0x28F87A8 VA: 0x28F87A8
	|-EqualityComparer<KeyValuePair<int, object>>.IndexOf
	|
	|-RVA: 0x28F9274 Offset: 0x28F9274 VA: 0x28F9274
	|-EqualityComparer<KeyValuePair<int, float>>.IndexOf
	|
	|-RVA: 0x28F9D20 Offset: 0x28F9D20 VA: 0x28F9D20
	|-EqualityComparer<KeyValuePair<object, object>>.IndexOf
	|
	|-RVA: 0x28FA7EC Offset: 0x28FA7EC VA: 0x28FA7EC
	|-EqualityComparer<KeyValuePair<object, float>>.IndexOf
	|
	|-RVA: 0x28FB2B8 Offset: 0x28FB2B8 VA: 0x28FB2B8
	|-EqualityComparer<KeyValuePair<float, int>>.IndexOf
	|
	|-RVA: 0x28FBD64 Offset: 0x28FBD64 VA: 0x28FBD64
	|-EqualityComparer<DateTime>.IndexOf
	|
	|-RVA: 0x28FC810 Offset: 0x28FC810 VA: 0x28FC810
	|-EqualityComparer<DateTimeOffset>.IndexOf
	|
	|-RVA: 0x28FD2DC Offset: 0x28FD2DC VA: 0x28FD2DC
	|-EqualityComparer<Decimal>.IndexOf
	|
	|-RVA: 0x28FDDA8 Offset: 0x28FDDA8 VA: 0x28FDDA8
	|-EqualityComparer<double>.IndexOf
	|
	|-RVA: 0x28FE860 Offset: 0x28FE860 VA: 0x28FE860
	|-EqualityComparer<Guid>.IndexOf
	|
	|-RVA: 0x28FF32C Offset: 0x28FF32C VA: 0x28FF32C
	|-EqualityComparer<ZipGenericExtraField>.IndexOf
	|
	|-RVA: 0x28FFDF8 Offset: 0x28FFDF8 VA: 0x28FFDF8
	|-EqualityComparer<short>.IndexOf
	|
	|-RVA: 0x29008A4 Offset: 0x29008A4 VA: 0x29008A4
	|-EqualityComparer<int>.IndexOf
	|
	|-RVA: 0x2901350 Offset: 0x2901350 VA: 0x2901350
	|-EqualityComparer<Int32Enum>.IndexOf
	|
	|-RVA: 0x2901DFC Offset: 0x2901DFC VA: 0x2901DFC
	|-EqualityComparer<long>.IndexOf
	|
	|-RVA: 0x29028A8 Offset: 0x29028A8 VA: 0x29028A8
	|-EqualityComparer<IntPtr>.IndexOf
	|
	|-RVA: 0x2903354 Offset: 0x2903354 VA: 0x2903354
	|-EqualityComparer<InterpretedFrameInfo>.IndexOf
	|
	|-RVA: 0x2903E20 Offset: 0x2903E20 VA: 0x2903E20
	|-EqualityComparer<object>.IndexOf
	|-EqualityComparer<string>.IndexOf
	|
	|-RVA: 0x29048B4 Offset: 0x29048B4 VA: 0x29048B4
	|-EqualityComparer<ResourceLocator>.IndexOf
	|
	|-RVA: 0x2905380 Offset: 0x2905380 VA: 0x2905380
	|-EqualityComparer<HandleRef>.IndexOf
	|
	|-RVA: 0x2905E4C Offset: 0x2905E4C VA: 0x2905E4C
	|-EqualityComparer<sbyte>.IndexOf
	|
	|-RVA: 0x2906904 Offset: 0x2906904 VA: 0x2906904
	|-EqualityComparer<float>.IndexOf
	|
	|-RVA: 0x29073BC Offset: 0x29073BC VA: 0x29073BC
	|-EqualityComparer<TimeSpan>.IndexOf
	|
	|-RVA: 0x2907E68 Offset: 0x2907E68 VA: 0x2907E68
	|-EqualityComparer<ushort>.IndexOf
	|
	|-RVA: 0x2908914 Offset: 0x2908914 VA: 0x2908914
	|-EqualityComparer<uint>.IndexOf
	|
	|-RVA: 0x29093C0 Offset: 0x29093C0 VA: 0x29093C0
	|-EqualityComparer<UInt32Enum>.IndexOf
	|
	|-RVA: 0x2909E6C Offset: 0x2909E6C VA: 0x2909E6C
	|-EqualityComparer<ulong>.IndexOf
	|
	|-RVA: 0x290A918 Offset: 0x290A918 VA: 0x290A918
	|-EqualityComparer<ValueTuple<int, object>>.IndexOf
	|
	|-RVA: 0x290B3E4 Offset: 0x290B3E4 VA: 0x290B3E4
	|-EqualityComparer<ValueTuple<object, int>>.IndexOf
	|
	|-RVA: 0x290BEB0 Offset: 0x290BEB0 VA: 0x290BEB0
	|-EqualityComparer<ValueTuple<object, ValueTuple<object, int>>>.IndexOf
	|
	|-RVA: 0x290CA68 Offset: 0x290CA68 VA: 0x290CA68
	|-EqualityComparer<RangePositionInfo>.IndexOf
	|
	|-RVA: 0x290D534 Offset: 0x290D534 VA: 0x290D534
	|-EqualityComparer<XmlSchemaObjectTable.XmlSchemaObjectEntry>.IndexOf
	|
	|-RVA: 0x290E000 Offset: 0x290E000 VA: 0x290E000
	|-EqualityComparer<TexturePacker.SpriteData>.IndexOf
	|
	|-RVA: 0x290EBBC Offset: 0x290EBBC VA: 0x290EBBC
	|-EqualityComparer<Settings.NotificationProfile>.IndexOf
	|
	|-RVA: 0x290F794 Offset: 0x290F794 VA: 0x290F794
	|-EqualityComparer<AnimatorClipInfo>.IndexOf
	|
	|-RVA: 0x2910240 Offset: 0x2910240 VA: 0x2910240
	|-EqualityComparer<BeforeRenderHelper.OrderBlock>.IndexOf
	|
	|-RVA: 0x2910D0C Offset: 0x2910D0C VA: 0x2910D0C
	|-EqualityComparer<Color32>.IndexOf
	|
	|-RVA: 0x29117B8 Offset: 0x29117B8 VA: 0x29117B8
	|-EqualityComparer<Color>.IndexOf
	|
	|-RVA: 0x29122F0 Offset: 0x29122F0 VA: 0x29122F0
	|-EqualityComparer<RaycastResult>.IndexOf
	|
	|-RVA: 0x2912EC8 Offset: 0x2912EC8 VA: 0x2912EC8
	|-EqualityComparer<RenderGraphMutableResource>.IndexOf
	|
	|-RVA: 0x27AF554 Offset: 0x27AF554 VA: 0x27AF554
	|-EqualityComparer<RenderGraphResource>.IndexOf
	|
	|-RVA: 0x27B0000 Offset: 0x27B0000 VA: 0x27B0000
	|-EqualityComparer<ContourVertex>.IndexOf
	|
	|-RVA: 0x27B0BB8 Offset: 0x27B0BB8 VA: 0x27B0BB8
	|-EqualityComparer<ShadowUtility.Edge>.IndexOf
	|
	|-RVA: 0x27B1770 Offset: 0x27B1770 VA: 0x27B1770
	|-EqualityComparer<TerrainUtility.TerrainMap.TileCoord>.IndexOf
	|
	|-RVA: 0x27B221C Offset: 0x27B221C VA: 0x27B221C
	|-EqualityComparer<GradientAlphaKey>.IndexOf
	|
	|-RVA: 0x27B2CFC Offset: 0x27B2CFC VA: 0x27B2CFC
	|-EqualityComparer<GradientColorKey>.IndexOf
	|
	|-RVA: 0x27B38B4 Offset: 0x27B38B4 VA: 0x27B38B4
	|-EqualityComparer<LayerMask>.IndexOf
	|
	|-RVA: 0x27B4360 Offset: 0x27B4360 VA: 0x27B4360
	|-EqualityComparer<Matrix4x4>.IndexOf
	|
	|-RVA: 0x27B4F1C Offset: 0x27B4F1C VA: 0x27B4F1C
	|-EqualityComparer<Playable>.IndexOf
	|
	|-RVA: 0x27B59E8 Offset: 0x27B59E8 VA: 0x27B59E8
	|-EqualityComparer<PlayableBinding>.IndexOf
	|
	|-RVA: 0x27B652C Offset: 0x27B652C VA: 0x27B652C
	|-EqualityComparer<Quaternion>.IndexOf
	|
	|-RVA: 0x27B7064 Offset: 0x27B7064 VA: 0x27B7064
	|-EqualityComparer<RaycastHit2D>.IndexOf
	|
	|-RVA: 0x27B7C2C Offset: 0x27B7C2C VA: 0x27B7C2C
	|-EqualityComparer<ShaderTagId>.IndexOf
	|
	|-RVA: 0x27B86D8 Offset: 0x27B86D8 VA: 0x27B86D8
	|-EqualityComparer<GlyphRect>.IndexOf
	|
	|-RVA: 0x27B91A4 Offset: 0x27B91A4 VA: 0x27B91A4
	|-EqualityComparer<AnimationOutputWeightProcessor.WeightInfo>.IndexOf
	|
	|-RVA: 0x27B9D6C Offset: 0x27B9D6C VA: 0x27B9D6C
	|-EqualityComparer<IntervalTreeNode>.IndexOf
	|
	|-RVA: 0x27BA924 Offset: 0x27BA924 VA: 0x27BA924
	|-EqualityComparer<IntervalTree.Entry<object>>.IndexOf
	|
	|-RVA: 0x27BB4DC Offset: 0x27BB4DC VA: 0x27BB4DC
	|-EqualityComparer<TimeNotificationBehaviour.NotificationEntry>.IndexOf
	|
	|-RVA: 0x27BC094 Offset: 0x27BC094 VA: 0x27BC094
	|-EqualityComparer<ColorBlock>.IndexOf
	|
	|-RVA: 0x27BCC6C Offset: 0x27BCC6C VA: 0x27BCC6C
	|-EqualityComparer<Navigation>.IndexOf
	|
	|-RVA: 0x27BD834 Offset: 0x27BD834 VA: 0x27BD834
	|-EqualityComparer<SpriteState>.IndexOf
	|
	|-RVA: 0x27BE378 Offset: 0x27BE378 VA: 0x27BE378
	|-EqualityComparer<UICharInfo>.IndexOf
	|
	|-RVA: 0x27BEEAC Offset: 0x27BEEAC VA: 0x27BEEAC
	|-EqualityComparer<UILineInfo>.IndexOf
	|
	|-RVA: 0x27BF978 Offset: 0x27BF978 VA: 0x27BF978
	|-EqualityComparer<UIVertex>.IndexOf
	|
	|-RVA: 0x27C0550 Offset: 0x27C0550 VA: 0x27C0550
	|-EqualityComparer<UnitySynchronizationContext.WorkRequest>.IndexOf
	|
	|-RVA: 0x27C1108 Offset: 0x27C1108 VA: 0x27C1108
	|-EqualityComparer<Vector2>.IndexOf
	|
	|-RVA: 0x27C1BE8 Offset: 0x27C1BE8 VA: 0x27C1BE8
	|-EqualityComparer<Vector2Int>.IndexOf
	|
	|-RVA: 0x27C2694 Offset: 0x27C2694 VA: 0x27C2694
	|-EqualityComparer<Vector3>.IndexOf
	|
	|-RVA: 0x27C31C8 Offset: 0x27C31C8 VA: 0x27C31C8
	|-EqualityComparer<Vector4>.IndexOf
	|
	|-RVA: 0x27C3D00 Offset: 0x27C3D00 VA: 0x27C3D00
	|-EqualityComparer<paragraph>.IndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 11
	internal virtual int LastIndexOf(T[] array, T value, int startIndex, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28727F0 Offset: 0x28727F0 VA: 0x28727F0
	|-EqualityComparer<BidStackData>.LastIndexOf
	|
	|-RVA: 0x2873368 Offset: 0x2873368 VA: 0x2873368
	|-EqualityComparer<ButtonInfo>.LastIndexOf
	|
	|-RVA: 0x2873E78 Offset: 0x2873E78 VA: 0x2873E78
	|-EqualityComparer<CandleChartData.CandleValue>.LastIndexOf
	|
	|-RVA: 0x28749F0 Offset: 0x28749F0 VA: 0x28749F0
	|-EqualityComparer<ChartSparseDataSource.KeyElement>.LastIndexOf
	|
	|-RVA: 0x28A6614 Offset: 0x28A6614 VA: 0x28A6614
	|-EqualityComparer<ChartItemIndex>.LastIndexOf
	|
	|-RVA: 0x28A70D8 Offset: 0x28A70D8 VA: 0x28A70D8
	|-EqualityComparer<DoubleVector2>.LastIndexOf
	|
	|-RVA: 0x28A7BD0 Offset: 0x28A7BD0 VA: 0x28A7BD0
	|-EqualityComparer<DoubleVector3>.LastIndexOf
	|
	|-RVA: 0x28A873C Offset: 0x28A873C VA: 0x28A873C
	|-EqualityComparer<MixedSeriesGenericValue>.LastIndexOf
	|
	|-RVA: 0x28A92AC Offset: 0x28A92AC VA: 0x28A92AC
	|-EqualityComparer<ChosenLeague.ClubValue>.LastIndexOf
	|
	|-RVA: 0x28A9D70 Offset: 0x28A9D70 VA: 0x28A9D70
	|-EqualityComparer<CameraState.CustomBlendable>.LastIndexOf
	|
	|-RVA: 0x28AA824 Offset: 0x28AA824 VA: 0x28AA824
	|-EqualityComparer<CinemachineClearShot.Pair>.LastIndexOf
	|
	|-RVA: 0x28AB2D0 Offset: 0x28AB2D0 VA: 0x28AB2D0
	|-EqualityComparer<CinemachineStateDrivenCamera.HashPair>.LastIndexOf
	|
	|-RVA: 0x28ABD7C Offset: 0x28ABD7C VA: 0x28ABD7C
	|-EqualityComparer<CompStatsInfo>.LastIndexOf
	|
	|-RVA: 0x28AC83C Offset: 0x28AC83C VA: 0x28AC83C
	|-EqualityComparer<CupTeamsInfo>.LastIndexOf
	|
	|-RVA: 0x28AD32C Offset: 0x28AD32C VA: 0x28AD32C
	|-EqualityComparer<CupWeekNumInfo>.LastIndexOf
	|
	|-RVA: 0x28ADE38 Offset: 0x28ADE38 VA: 0x28ADE38
	|-EqualityComparer<ES2Header>.LastIndexOf
	|
	|-RVA: 0x28AE9F8 Offset: 0x28AE9F8 VA: 0x28AE9F8
	|-EqualityComparer<ES2Tag>.LastIndexOf
	|
	|-RVA: 0x28AF5BC Offset: 0x28AF5BC VA: 0x28AF5BC
	|-EqualityComparer<GifImageDesc>.LastIndexOf
	|
	|-RVA: 0x28B011C Offset: 0x28B011C VA: 0x28B011C
	|-EqualityComparer<LeagueWeekNumInfo>.LastIndexOf
	|
	|-RVA: 0x28B0BE0 Offset: 0x28B0BE0 VA: 0x28B0BE0
	|-EqualityComparer<XPathNodeRef>.LastIndexOf
	|
	|-RVA: 0x28B16AC Offset: 0x28B16AC VA: 0x28B16AC
	|-EqualityComparer<BSYMMGR.TypeArrayKey>.LastIndexOf
	|
	|-RVA: 0x28B2178 Offset: 0x28B2178 VA: 0x28B2178
	|-EqualityComparer<KeyPair<object, object>>.LastIndexOf
	|
	|-RVA: 0x28B2C84 Offset: 0x28B2C84 VA: 0x28B2C84
	|-EqualityComparer<JsonPosition>.LastIndexOf
	|
	|-RVA: 0x28B37FC Offset: 0x28B37FC VA: 0x28B37FC
	|-EqualityComparer<StructMultiKey<object, object>>.LastIndexOf
	|
	|-RVA: 0x28B4308 Offset: 0x28B4308 VA: 0x28B4308
	|-EqualityComparer<BIHNode>.LastIndexOf
	|
	|-RVA: 0x28B4EC4 Offset: 0x28B4EC4 VA: 0x28B4EC4
	|-EqualityComparer<DFNode>.LastIndexOf
	|
	|-RVA: 0x28B5A24 Offset: 0x28B5A24 VA: 0x28B5A24
	|-EqualityComparer<HalfEdgeMesh.Face>.LastIndexOf
	|
	|-RVA: 0x28B6528 Offset: 0x28B6528 VA: 0x28B6528
	|-EqualityComparer<HalfEdgeMesh.HalfEdge>.LastIndexOf
	|
	|-RVA: 0x28B70E0 Offset: 0x28B70E0 VA: 0x28B70E0
	|-EqualityComparer<HalfEdgeMesh.Vertex>.LastIndexOf
	|
	|-RVA: 0x28B7C58 Offset: 0x28B7C58 VA: 0x28B7C58
	|-EqualityComparer<StructuralConstraint>.LastIndexOf
	|
	|-RVA: 0x28B8770 Offset: 0x28B8770 VA: 0x28B8770
	|-EqualityComparer<Oni.Contact>.LastIndexOf
	|
	|-RVA: 0x28B9314 Offset: 0x28B9314 VA: 0x28B9314
	|-EqualityComparer<PlayerConcernDebug.ClubConcernCount>.LastIndexOf
	|
	|-RVA: 0x28B9E58 Offset: 0x28B9E58 VA: 0x28B9E58
	|-EqualityComparer<SQLiteConnection.IndexInfo>.LastIndexOf
	|
	|-RVA: 0x28BA980 Offset: 0x28BA980 VA: 0x28BA980
	|-EqualityComparer<SQLiteConnection.IndexedColumn>.LastIndexOf
	|
	|-RVA: 0x28BB440 Offset: 0x28BB440 VA: 0x28BB440
	|-EqualityComparer<bool>.LastIndexOf
	|
	|-RVA: 0x28BBF04 Offset: 0x28BBF04 VA: 0x28BBF04
	|-EqualityComparer<byte>.LastIndexOf
	|
	|-RVA: 0x28BC9B0 Offset: 0x28BC9B0 VA: 0x28BC9B0
	|-EqualityComparer<char>.LastIndexOf
	|
	|-RVA: 0x28BD474 Offset: 0x28BD474 VA: 0x28BD474
	|-EqualityComparer<DictionaryEntry>.LastIndexOf
	|
	|-RVA: 0x28BDF40 Offset: 0x28BDF40 VA: 0x28BDF40
	|-EqualityComparer<KeyValuePair<DateTime, object>>.LastIndexOf
	|
	|-RVA: 0x28BEA0C Offset: 0x28BEA0C VA: 0x28BEA0C
	|-EqualityComparer<KeyValuePair<short, object>>.LastIndexOf
	|
	|-RVA: 0x28BF4C0 Offset: 0x28BF4C0 VA: 0x28BF4C0
	|-EqualityComparer<KeyValuePair<int, byte>>.LastIndexOf
	|
	|-RVA: 0x28BFF84 Offset: 0x28BFF84 VA: 0x28BFF84
	|-EqualityComparer<KeyValuePair<int, DateTime>>.LastIndexOf
	|
	|-RVA: 0x28C0A38 Offset: 0x28C0A38 VA: 0x28C0A38
	|-EqualityComparer<KeyValuePair<int, short>>.LastIndexOf
	|
	|-RVA: 0x28C14E4 Offset: 0x28C14E4 VA: 0x28C14E4
	|-EqualityComparer<KeyValuePair<int, int>>.LastIndexOf
	|
	|-RVA: 0x28F8860 Offset: 0x28F8860 VA: 0x28F8860
	|-EqualityComparer<KeyValuePair<int, object>>.LastIndexOf
	|
	|-RVA: 0x28F9314 Offset: 0x28F9314 VA: 0x28F9314
	|-EqualityComparer<KeyValuePair<int, float>>.LastIndexOf
	|
	|-RVA: 0x28F9DD8 Offset: 0x28F9DD8 VA: 0x28F9DD8
	|-EqualityComparer<KeyValuePair<object, object>>.LastIndexOf
	|
	|-RVA: 0x28FA8A4 Offset: 0x28FA8A4 VA: 0x28FA8A4
	|-EqualityComparer<KeyValuePair<object, float>>.LastIndexOf
	|
	|-RVA: 0x28FB358 Offset: 0x28FB358 VA: 0x28FB358
	|-EqualityComparer<KeyValuePair<float, int>>.LastIndexOf
	|
	|-RVA: 0x28FBE04 Offset: 0x28FBE04 VA: 0x28FBE04
	|-EqualityComparer<DateTime>.LastIndexOf
	|
	|-RVA: 0x28FC8C8 Offset: 0x28FC8C8 VA: 0x28FC8C8
	|-EqualityComparer<DateTimeOffset>.LastIndexOf
	|
	|-RVA: 0x28FD394 Offset: 0x28FD394 VA: 0x28FD394
	|-EqualityComparer<Decimal>.LastIndexOf
	|
	|-RVA: 0x28FDE48 Offset: 0x28FDE48 VA: 0x28FDE48
	|-EqualityComparer<double>.LastIndexOf
	|
	|-RVA: 0x28FE918 Offset: 0x28FE918 VA: 0x28FE918
	|-EqualityComparer<Guid>.LastIndexOf
	|
	|-RVA: 0x28FF3E4 Offset: 0x28FF3E4 VA: 0x28FF3E4
	|-EqualityComparer<ZipGenericExtraField>.LastIndexOf
	|
	|-RVA: 0x28FFE98 Offset: 0x28FFE98 VA: 0x28FFE98
	|-EqualityComparer<short>.LastIndexOf
	|
	|-RVA: 0x2900944 Offset: 0x2900944 VA: 0x2900944
	|-EqualityComparer<int>.LastIndexOf
	|
	|-RVA: 0x29013F0 Offset: 0x29013F0 VA: 0x29013F0
	|-EqualityComparer<Int32Enum>.LastIndexOf
	|
	|-RVA: 0x2901E9C Offset: 0x2901E9C VA: 0x2901E9C
	|-EqualityComparer<long>.LastIndexOf
	|
	|-RVA: 0x2902948 Offset: 0x2902948 VA: 0x2902948
	|-EqualityComparer<IntPtr>.LastIndexOf
	|
	|-RVA: 0x290340C Offset: 0x290340C VA: 0x290340C
	|-EqualityComparer<InterpretedFrameInfo>.LastIndexOf
	|
	|-RVA: 0x2903EC0 Offset: 0x2903EC0 VA: 0x2903EC0
	|-EqualityComparer<object>.LastIndexOf
	|-EqualityComparer<string>.LastIndexOf
	|
	|-RVA: 0x290496C Offset: 0x290496C VA: 0x290496C
	|-EqualityComparer<ResourceLocator>.LastIndexOf
	|
	|-RVA: 0x2905438 Offset: 0x2905438 VA: 0x2905438
	|-EqualityComparer<HandleRef>.LastIndexOf
	|
	|-RVA: 0x2905EF8 Offset: 0x2905EF8 VA: 0x2905EF8
	|-EqualityComparer<sbyte>.LastIndexOf
	|
	|-RVA: 0x29069A4 Offset: 0x29069A4 VA: 0x29069A4
	|-EqualityComparer<float>.LastIndexOf
	|
	|-RVA: 0x290745C Offset: 0x290745C VA: 0x290745C
	|-EqualityComparer<TimeSpan>.LastIndexOf
	|
	|-RVA: 0x2907F08 Offset: 0x2907F08 VA: 0x2907F08
	|-EqualityComparer<ushort>.LastIndexOf
	|
	|-RVA: 0x29089B4 Offset: 0x29089B4 VA: 0x29089B4
	|-EqualityComparer<uint>.LastIndexOf
	|
	|-RVA: 0x2909460 Offset: 0x2909460 VA: 0x2909460
	|-EqualityComparer<UInt32Enum>.LastIndexOf
	|
	|-RVA: 0x2909F0C Offset: 0x2909F0C VA: 0x2909F0C
	|-EqualityComparer<ulong>.LastIndexOf
	|
	|-RVA: 0x290A9D0 Offset: 0x290A9D0 VA: 0x290A9D0
	|-EqualityComparer<ValueTuple<int, object>>.LastIndexOf
	|
	|-RVA: 0x290B49C Offset: 0x290B49C VA: 0x290B49C
	|-EqualityComparer<ValueTuple<object, int>>.LastIndexOf
	|
	|-RVA: 0x290BFA8 Offset: 0x290BFA8 VA: 0x290BFA8
	|-EqualityComparer<ValueTuple<object, ValueTuple<object, int>>>.LastIndexOf
	|
	|-RVA: 0x290CB20 Offset: 0x290CB20 VA: 0x290CB20
	|-EqualityComparer<RangePositionInfo>.LastIndexOf
	|
	|-RVA: 0x290D5EC Offset: 0x290D5EC VA: 0x290D5EC
	|-EqualityComparer<XmlSchemaObjectTable.XmlSchemaObjectEntry>.LastIndexOf
	|
	|-RVA: 0x290E0FC Offset: 0x290E0FC VA: 0x290E0FC
	|-EqualityComparer<TexturePacker.SpriteData>.LastIndexOf
	|
	|-RVA: 0x290ECC4 Offset: 0x290ECC4 VA: 0x290ECC4
	|-EqualityComparer<Settings.NotificationProfile>.LastIndexOf
	|
	|-RVA: 0x290F834 Offset: 0x290F834 VA: 0x290F834
	|-EqualityComparer<AnimatorClipInfo>.LastIndexOf
	|
	|-RVA: 0x29102F8 Offset: 0x29102F8 VA: 0x29102F8
	|-EqualityComparer<BeforeRenderHelper.OrderBlock>.LastIndexOf
	|
	|-RVA: 0x2910DAC Offset: 0x2910DAC VA: 0x2910DAC
	|-EqualityComparer<Color32>.LastIndexOf
	|
	|-RVA: 0x291188C Offset: 0x291188C VA: 0x291188C
	|-EqualityComparer<Color>.LastIndexOf
	|
	|-RVA: 0x29123F8 Offset: 0x29123F8 VA: 0x29123F8
	|-EqualityComparer<RaycastResult>.LastIndexOf
	|
	|-RVA: 0x2912F88 Offset: 0x2912F88 VA: 0x2912F88
	|-EqualityComparer<RenderGraphMutableResource>.LastIndexOf
	|
	|-RVA: 0x27AF5F4 Offset: 0x27AF5F4 VA: 0x27AF5F4
	|-EqualityComparer<RenderGraphResource>.LastIndexOf
	|
	|-RVA: 0x27B00F8 Offset: 0x27B00F8 VA: 0x27B00F8
	|-EqualityComparer<ContourVertex>.LastIndexOf
	|
	|-RVA: 0x27B0CB0 Offset: 0x27B0CB0 VA: 0x27B0CB0
	|-EqualityComparer<ShadowUtility.Edge>.LastIndexOf
	|
	|-RVA: 0x27B1810 Offset: 0x27B1810 VA: 0x27B1810
	|-EqualityComparer<TerrainUtility.TerrainMap.TileCoord>.LastIndexOf
	|
	|-RVA: 0x27B22D4 Offset: 0x27B22D4 VA: 0x27B22D4
	|-EqualityComparer<GradientAlphaKey>.LastIndexOf
	|
	|-RVA: 0x27B2DF4 Offset: 0x27B2DF4 VA: 0x27B2DF4
	|-EqualityComparer<GradientColorKey>.LastIndexOf
	|
	|-RVA: 0x27B3954 Offset: 0x27B3954 VA: 0x27B3954
	|-EqualityComparer<LayerMask>.LastIndexOf
	|
	|-RVA: 0x27B445C Offset: 0x27B445C VA: 0x27B445C
	|-EqualityComparer<Matrix4x4>.LastIndexOf
	|
	|-RVA: 0x27B4FD4 Offset: 0x27B4FD4 VA: 0x27B4FD4
	|-EqualityComparer<Playable>.LastIndexOf
	|
	|-RVA: 0x27B5ABC Offset: 0x27B5ABC VA: 0x27B5ABC
	|-EqualityComparer<PlayableBinding>.LastIndexOf
	|
	|-RVA: 0x27B6600 Offset: 0x27B6600 VA: 0x27B6600
	|-EqualityComparer<Quaternion>.LastIndexOf
	|
	|-RVA: 0x27B7164 Offset: 0x27B7164 VA: 0x27B7164
	|-EqualityComparer<RaycastHit2D>.LastIndexOf
	|
	|-RVA: 0x27B7CCC Offset: 0x27B7CCC VA: 0x27B7CCC
	|-EqualityComparer<ShaderTagId>.LastIndexOf
	|
	|-RVA: 0x27B8790 Offset: 0x27B8790 VA: 0x27B8790
	|-EqualityComparer<GlyphRect>.LastIndexOf
	|
	|-RVA: 0x27B92A4 Offset: 0x27B92A4 VA: 0x27B92A4
	|-EqualityComparer<AnimationOutputWeightProcessor.WeightInfo>.LastIndexOf
	|
	|-RVA: 0x27B9E64 Offset: 0x27B9E64 VA: 0x27B9E64
	|-EqualityComparer<IntervalTreeNode>.LastIndexOf
	|
	|-RVA: 0x27BAA1C Offset: 0x27BAA1C VA: 0x27BAA1C
	|-EqualityComparer<IntervalTree.Entry<object>>.LastIndexOf
	|
	|-RVA: 0x27BB5D4 Offset: 0x27BB5D4 VA: 0x27BB5D4
	|-EqualityComparer<TimeNotificationBehaviour.NotificationEntry>.LastIndexOf
	|
	|-RVA: 0x27BC19C Offset: 0x27BC19C VA: 0x27BC19C
	|-EqualityComparer<ColorBlock>.LastIndexOf
	|
	|-RVA: 0x27BCD6C Offset: 0x27BCD6C VA: 0x27BCD6C
	|-EqualityComparer<Navigation>.LastIndexOf
	|
	|-RVA: 0x27BD908 Offset: 0x27BD908 VA: 0x27BD908
	|-EqualityComparer<SpriteState>.LastIndexOf
	|
	|-RVA: 0x27BE448 Offset: 0x27BE448 VA: 0x27BE448
	|-EqualityComparer<UICharInfo>.LastIndexOf
	|
	|-RVA: 0x27BEF64 Offset: 0x27BEF64 VA: 0x27BEF64
	|-EqualityComparer<UILineInfo>.LastIndexOf
	|
	|-RVA: 0x27BFA80 Offset: 0x27BFA80 VA: 0x27BFA80
	|-EqualityComparer<UIVertex>.LastIndexOf
	|
	|-RVA: 0x27C0648 Offset: 0x27C0648 VA: 0x27C0648
	|-EqualityComparer<UnitySynchronizationContext.WorkRequest>.LastIndexOf
	|
	|-RVA: 0x27C11C0 Offset: 0x27C11C0 VA: 0x27C11C0
	|-EqualityComparer<Vector2>.LastIndexOf
	|
	|-RVA: 0x27C1C88 Offset: 0x27C1C88 VA: 0x27C1C88
	|-EqualityComparer<Vector2Int>.LastIndexOf
	|
	|-RVA: 0x27C2764 Offset: 0x27C2764 VA: 0x27C2764
	|-EqualityComparer<Vector3>.LastIndexOf
	|
	|-RVA: 0x27C329C Offset: 0x27C329C VA: 0x27C329C
	|-EqualityComparer<Vector4>.LastIndexOf
	|
	|-RVA: 0x27C3DF8 Offset: 0x27C3DF8 VA: 0x27C3DF8
	|-EqualityComparer<paragraph>.LastIndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private int System.Collections.IEqualityComparer.GetHashCode(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28728E4 Offset: 0x28728E4 VA: 0x28728E4
	|-EqualityComparer<BidStackData>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x2873414 Offset: 0x2873414 VA: 0x2873414
	|-EqualityComparer<ButtonInfo>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x2873F6C Offset: 0x2873F6C VA: 0x2873F6C
	|-EqualityComparer<CandleChartData.CandleValue>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x2874A9C Offset: 0x2874A9C VA: 0x2874A9C
	|-EqualityComparer<ChartSparseDataSource.KeyElement>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28A66B4 Offset: 0x28A66B4 VA: 0x28A66B4
	|-EqualityComparer<ChartItemIndex>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28A7184 Offset: 0x28A7184 VA: 0x28A7184
	|-EqualityComparer<DoubleVector2>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28A7C9C Offset: 0x28A7C9C VA: 0x28A7C9C
	|-EqualityComparer<DoubleVector3>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28A883C Offset: 0x28A883C VA: 0x28A883C
	|-EqualityComparer<MixedSeriesGenericValue>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28A934C Offset: 0x28A934C VA: 0x28A934C
	|-EqualityComparer<ChosenLeague.ClubValue>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28A9E1C Offset: 0x28A9E1C VA: 0x28A9E1C
	|-EqualityComparer<CameraState.CustomBlendable>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28AA8C4 Offset: 0x28AA8C4 VA: 0x28AA8C4
	|-EqualityComparer<CinemachineClearShot.Pair>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28AB370 Offset: 0x28AB370 VA: 0x28AB370
	|-EqualityComparer<CinemachineStateDrivenCamera.HashPair>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28ABE1C Offset: 0x28ABE1C VA: 0x28ABE1C
	|-EqualityComparer<CompStatsInfo>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28AC8EC Offset: 0x28AC8EC VA: 0x28AC8EC
	|-EqualityComparer<CupTeamsInfo>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28AD3D8 Offset: 0x28AD3D8 VA: 0x28AD3D8
	|-EqualityComparer<CupWeekNumInfo>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28ADF28 Offset: 0x28ADF28 VA: 0x28ADF28
	|-EqualityComparer<ES2Header>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28AEAF0 Offset: 0x28AEAF0 VA: 0x28AEAF0
	|-EqualityComparer<ES2Tag>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28AF6B0 Offset: 0x28AF6B0 VA: 0x28AF6B0
	|-EqualityComparer<GifImageDesc>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28B01BC Offset: 0x28B01BC VA: 0x28B01BC
	|-EqualityComparer<LeagueWeekNumInfo>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28B0C8C Offset: 0x28B0C8C VA: 0x28B0C8C
	|-EqualityComparer<XPathNodeRef>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28B1758 Offset: 0x28B1758 VA: 0x28B1758
	|-EqualityComparer<BSYMMGR.TypeArrayKey>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28B2224 Offset: 0x28B2224 VA: 0x28B2224
	|-EqualityComparer<KeyPair<object, object>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28B2D74 Offset: 0x28B2D74 VA: 0x28B2D74
	|-EqualityComparer<JsonPosition>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28B38A8 Offset: 0x28B38A8 VA: 0x28B38A8
	|-EqualityComparer<StructMultiKey<object, object>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28B43F8 Offset: 0x28B43F8 VA: 0x28B43F8
	|-EqualityComparer<BIHNode>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28B4FB4 Offset: 0x28B4FB4 VA: 0x28B4FB4
	|-EqualityComparer<DFNode>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28B5AC4 Offset: 0x28B5AC4 VA: 0x28B5AC4
	|-EqualityComparer<HalfEdgeMesh.Face>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28B6618 Offset: 0x28B6618 VA: 0x28B6618
	|-EqualityComparer<HalfEdgeMesh.HalfEdge>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28B71D0 Offset: 0x28B71D0 VA: 0x28B71D0
	|-EqualityComparer<HalfEdgeMesh.Vertex>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28B7D04 Offset: 0x28B7D04 VA: 0x28B7D04
	|-EqualityComparer<StructuralConstraint>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28B8868 Offset: 0x28B8868 VA: 0x28B8868
	|-EqualityComparer<Oni.Contact>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28B93E4 Offset: 0x28B93E4 VA: 0x28B93E4
	|-EqualityComparer<PlayerConcernDebug.ClubConcernCount>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28B9F28 Offset: 0x28B9F28 VA: 0x28B9F28
	|-EqualityComparer<SQLiteConnection.IndexInfo>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28BAA2C Offset: 0x28BAA2C VA: 0x28BAA2C
	|-EqualityComparer<SQLiteConnection.IndexedColumn>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28BB4E0 Offset: 0x28BB4E0 VA: 0x28BB4E0
	|-EqualityComparer<bool>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28BBFA4 Offset: 0x28BBFA4 VA: 0x28BBFA4
	|-EqualityComparer<byte>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28BCA50 Offset: 0x28BCA50 VA: 0x28BCA50
	|-EqualityComparer<char>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28BD520 Offset: 0x28BD520 VA: 0x28BD520
	|-EqualityComparer<DictionaryEntry>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28BDFEC Offset: 0x28BDFEC VA: 0x28BDFEC
	|-EqualityComparer<KeyValuePair<DateTime, object>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28BEAB8 Offset: 0x28BEAB8 VA: 0x28BEAB8
	|-EqualityComparer<KeyValuePair<short, object>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28BF560 Offset: 0x28BF560 VA: 0x28BF560
	|-EqualityComparer<KeyValuePair<int, byte>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28C0030 Offset: 0x28C0030 VA: 0x28C0030
	|-EqualityComparer<KeyValuePair<int, DateTime>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28C0AD8 Offset: 0x28C0AD8 VA: 0x28C0AD8
	|-EqualityComparer<KeyValuePair<int, short>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28C1584 Offset: 0x28C1584 VA: 0x28C1584
	|-EqualityComparer<KeyValuePair<int, int>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28F890C Offset: 0x28F890C VA: 0x28F890C
	|-EqualityComparer<KeyValuePair<int, object>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28F93B4 Offset: 0x28F93B4 VA: 0x28F93B4
	|-EqualityComparer<KeyValuePair<int, float>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28F9E84 Offset: 0x28F9E84 VA: 0x28F9E84
	|-EqualityComparer<KeyValuePair<object, object>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28FA950 Offset: 0x28FA950 VA: 0x28FA950
	|-EqualityComparer<KeyValuePair<object, float>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28FB3F8 Offset: 0x28FB3F8 VA: 0x28FB3F8
	|-EqualityComparer<KeyValuePair<float, int>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28FBEA4 Offset: 0x28FBEA4 VA: 0x28FBEA4
	|-EqualityComparer<DateTime>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28FC974 Offset: 0x28FC974 VA: 0x28FC974
	|-EqualityComparer<DateTimeOffset>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28FD440 Offset: 0x28FD440 VA: 0x28FD440
	|-EqualityComparer<Decimal>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28FDEE8 Offset: 0x28FDEE8 VA: 0x28FDEE8
	|-EqualityComparer<double>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28FE9C4 Offset: 0x28FE9C4 VA: 0x28FE9C4
	|-EqualityComparer<Guid>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28FF490 Offset: 0x28FF490 VA: 0x28FF490
	|-EqualityComparer<ZipGenericExtraField>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x28FFF38 Offset: 0x28FFF38 VA: 0x28FFF38
	|-EqualityComparer<short>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x29009E4 Offset: 0x29009E4 VA: 0x29009E4
	|-EqualityComparer<int>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x2901490 Offset: 0x2901490 VA: 0x2901490
	|-EqualityComparer<Int32Enum>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x2901F3C Offset: 0x2901F3C VA: 0x2901F3C
	|-EqualityComparer<long>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x29029E8 Offset: 0x29029E8 VA: 0x29029E8
	|-EqualityComparer<IntPtr>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x29034B8 Offset: 0x29034B8 VA: 0x29034B8
	|-EqualityComparer<InterpretedFrameInfo>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x2903F60 Offset: 0x2903F60 VA: 0x2903F60
	|-EqualityComparer<object>.System.Collections.IEqualityComparer.GetHashCode
	|-EqualityComparer<string>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x2904A18 Offset: 0x2904A18 VA: 0x2904A18
	|-EqualityComparer<ResourceLocator>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x29054E4 Offset: 0x29054E4 VA: 0x29054E4
	|-EqualityComparer<HandleRef>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x2905F98 Offset: 0x2905F98 VA: 0x2905F98
	|-EqualityComparer<sbyte>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x2906A44 Offset: 0x2906A44 VA: 0x2906A44
	|-EqualityComparer<float>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x29074FC Offset: 0x29074FC VA: 0x29074FC
	|-EqualityComparer<TimeSpan>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x2907FA8 Offset: 0x2907FA8 VA: 0x2907FA8
	|-EqualityComparer<ushort>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x2908A54 Offset: 0x2908A54 VA: 0x2908A54
	|-EqualityComparer<uint>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x2909500 Offset: 0x2909500 VA: 0x2909500
	|-EqualityComparer<UInt32Enum>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x2909FAC Offset: 0x2909FAC VA: 0x2909FAC
	|-EqualityComparer<ulong>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x290AA7C Offset: 0x290AA7C VA: 0x290AA7C
	|-EqualityComparer<ValueTuple<int, object>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x290B548 Offset: 0x290B548 VA: 0x290B548
	|-EqualityComparer<ValueTuple<object, int>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x290C098 Offset: 0x290C098 VA: 0x290C098
	|-EqualityComparer<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x290CBCC Offset: 0x290CBCC VA: 0x290CBCC
	|-EqualityComparer<RangePositionInfo>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x290D698 Offset: 0x290D698 VA: 0x290D698
	|-EqualityComparer<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x290E1EC Offset: 0x290E1EC VA: 0x290E1EC
	|-EqualityComparer<TexturePacker.SpriteData>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x290EDC4 Offset: 0x290EDC4 VA: 0x290EDC4
	|-EqualityComparer<Settings.NotificationProfile>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x290F8D4 Offset: 0x290F8D4 VA: 0x290F8D4
	|-EqualityComparer<AnimatorClipInfo>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x29103A4 Offset: 0x29103A4 VA: 0x29103A4
	|-EqualityComparer<BeforeRenderHelper.OrderBlock>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x2910E4C Offset: 0x2910E4C VA: 0x2910E4C
	|-EqualityComparer<Color32>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x2911954 Offset: 0x2911954 VA: 0x2911954
	|-EqualityComparer<Color>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x29124F8 Offset: 0x29124F8 VA: 0x29124F8
	|-EqualityComparer<RaycastResult>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x2913044 Offset: 0x2913044 VA: 0x2913044
	|-EqualityComparer<RenderGraphMutableResource>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x27AF694 Offset: 0x27AF694 VA: 0x27AF694
	|-EqualityComparer<RenderGraphResource>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x27B01E8 Offset: 0x27B01E8 VA: 0x27B01E8
	|-EqualityComparer<ContourVertex>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x27B0DA0 Offset: 0x27B0DA0 VA: 0x27B0DA0
	|-EqualityComparer<ShadowUtility.Edge>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x27B18B0 Offset: 0x27B18B0 VA: 0x27B18B0
	|-EqualityComparer<TerrainUtility.TerrainMap.TileCoord>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x27B2380 Offset: 0x27B2380 VA: 0x27B2380
	|-EqualityComparer<GradientAlphaKey>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x27B2EE4 Offset: 0x27B2EE4 VA: 0x27B2EE4
	|-EqualityComparer<GradientColorKey>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x27B39F4 Offset: 0x27B39F4 VA: 0x27B39F4
	|-EqualityComparer<LayerMask>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x27B454C Offset: 0x27B454C VA: 0x27B454C
	|-EqualityComparer<Matrix4x4>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x27B5080 Offset: 0x27B5080 VA: 0x27B5080
	|-EqualityComparer<Playable>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x27B5B8C Offset: 0x27B5B8C VA: 0x27B5B8C
	|-EqualityComparer<PlayableBinding>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x27B66C8 Offset: 0x27B66C8 VA: 0x27B66C8
	|-EqualityComparer<Quaternion>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x27B725C Offset: 0x27B725C VA: 0x27B725C
	|-EqualityComparer<RaycastHit2D>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x27B7D6C Offset: 0x27B7D6C VA: 0x27B7D6C
	|-EqualityComparer<ShaderTagId>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x27B883C Offset: 0x27B883C VA: 0x27B883C
	|-EqualityComparer<GlyphRect>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x27B939C Offset: 0x27B939C VA: 0x27B939C
	|-EqualityComparer<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x27B9F54 Offset: 0x27B9F54 VA: 0x27B9F54
	|-EqualityComparer<IntervalTreeNode>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x27BAB0C Offset: 0x27BAB0C VA: 0x27BAB0C
	|-EqualityComparer<IntervalTree.Entry<object>>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x27BB6C4 Offset: 0x27BB6C4 VA: 0x27BB6C4
	|-EqualityComparer<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x27BC29C Offset: 0x27BC29C VA: 0x27BC29C
	|-EqualityComparer<ColorBlock>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x27BCE64 Offset: 0x27BCE64 VA: 0x27BCE64
	|-EqualityComparer<Navigation>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x27BD9D8 Offset: 0x27BD9D8 VA: 0x27BD9D8
	|-EqualityComparer<SpriteState>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x27BE514 Offset: 0x27BE514 VA: 0x27BE514
	|-EqualityComparer<UICharInfo>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x27BF010 Offset: 0x27BF010 VA: 0x27BF010
	|-EqualityComparer<UILineInfo>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x27BFB80 Offset: 0x27BFB80 VA: 0x27BFB80
	|-EqualityComparer<UIVertex>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x27C0738 Offset: 0x27C0738 VA: 0x27C0738
	|-EqualityComparer<UnitySynchronizationContext.WorkRequest>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x27C126C Offset: 0x27C126C VA: 0x27C126C
	|-EqualityComparer<Vector2>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x27C1D28 Offset: 0x27C1D28 VA: 0x27C1D28
	|-EqualityComparer<Vector2Int>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x27C2830 Offset: 0x27C2830 VA: 0x27C2830
	|-EqualityComparer<Vector3>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x27C3364 Offset: 0x27C3364 VA: 0x27C3364
	|-EqualityComparer<Vector4>.System.Collections.IEqualityComparer.GetHashCode
	|
	|-RVA: 0x27C3EE8 Offset: 0x27C3EE8 VA: 0x27C3EE8
	|-EqualityComparer<paragraph>.System.Collections.IEqualityComparer.GetHashCode
	*/

	// RVA: -1 Offset: -1 Slot: 4
	private bool System.Collections.IEqualityComparer.Equals(object x, object y) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28729DC Offset: 0x28729DC VA: 0x28729DC
	|-EqualityComparer<BidStackData>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28734E8 Offset: 0x28734E8 VA: 0x28734E8
	|-EqualityComparer<ButtonInfo>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x2874064 Offset: 0x2874064 VA: 0x2874064
	|-EqualityComparer<CandleChartData.CandleValue>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x2874B70 Offset: 0x2874B70 VA: 0x2874B70
	|-EqualityComparer<ChartSparseDataSource.KeyElement>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28A6788 Offset: 0x28A6788 VA: 0x28A6788
	|-EqualityComparer<ChartItemIndex>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28A7258 Offset: 0x28A7258 VA: 0x28A7258
	|-EqualityComparer<DoubleVector2>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28A7D74 Offset: 0x28A7D74 VA: 0x28A7D74
	|-EqualityComparer<DoubleVector3>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28A8934 Offset: 0x28A8934 VA: 0x28A8934
	|-EqualityComparer<MixedSeriesGenericValue>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28A9420 Offset: 0x28A9420 VA: 0x28A9420
	|-EqualityComparer<ChosenLeague.ClubValue>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28A9EF0 Offset: 0x28A9EF0 VA: 0x28A9EF0
	|-EqualityComparer<CameraState.CustomBlendable>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28AA998 Offset: 0x28AA998 VA: 0x28AA998
	|-EqualityComparer<CinemachineClearShot.Pair>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28AB444 Offset: 0x28AB444 VA: 0x28AB444
	|-EqualityComparer<CinemachineStateDrivenCamera.HashPair>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28ABEF0 Offset: 0x28ABEF0 VA: 0x28ABEF0
	|-EqualityComparer<CompStatsInfo>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28AC9C8 Offset: 0x28AC9C8 VA: 0x28AC9C8
	|-EqualityComparer<CupTeamsInfo>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28AD4AC Offset: 0x28AD4AC VA: 0x28AD4AC
	|-EqualityComparer<CupWeekNumInfo>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28AE020 Offset: 0x28AE020 VA: 0x28AE020
	|-EqualityComparer<ES2Header>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28AEBE8 Offset: 0x28AEBE8 VA: 0x28AEBE8
	|-EqualityComparer<ES2Tag>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28AF7A8 Offset: 0x28AF7A8 VA: 0x28AF7A8
	|-EqualityComparer<GifImageDesc>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28B0290 Offset: 0x28B0290 VA: 0x28B0290
	|-EqualityComparer<LeagueWeekNumInfo>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28B0D60 Offset: 0x28B0D60 VA: 0x28B0D60
	|-EqualityComparer<XPathNodeRef>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28B182C Offset: 0x28B182C VA: 0x28B182C
	|-EqualityComparer<BSYMMGR.TypeArrayKey>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28B22F8 Offset: 0x28B22F8 VA: 0x28B22F8
	|-EqualityComparer<KeyPair<object, object>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28B2E6C Offset: 0x28B2E6C VA: 0x28B2E6C
	|-EqualityComparer<JsonPosition>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28B397C Offset: 0x28B397C VA: 0x28B397C
	|-EqualityComparer<StructMultiKey<object, object>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28B44F0 Offset: 0x28B44F0 VA: 0x28B44F0
	|-EqualityComparer<BIHNode>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28B50AC Offset: 0x28B50AC VA: 0x28B50AC
	|-EqualityComparer<DFNode>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28B5B98 Offset: 0x28B5B98 VA: 0x28B5B98
	|-EqualityComparer<HalfEdgeMesh.Face>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28B6710 Offset: 0x28B6710 VA: 0x28B6710
	|-EqualityComparer<HalfEdgeMesh.HalfEdge>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28B72C8 Offset: 0x28B72C8 VA: 0x28B72C8
	|-EqualityComparer<HalfEdgeMesh.Vertex>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28B7DD8 Offset: 0x28B7DD8 VA: 0x28B7DD8
	|-EqualityComparer<StructuralConstraint>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28B8968 Offset: 0x28B8968 VA: 0x28B8968
	|-EqualityComparer<Oni.Contact>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28B94CC Offset: 0x28B94CC VA: 0x28B94CC
	|-EqualityComparer<PlayerConcernDebug.ClubConcernCount>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28BA010 Offset: 0x28BA010 VA: 0x28BA010
	|-EqualityComparer<SQLiteConnection.IndexInfo>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28BAB00 Offset: 0x28BAB00 VA: 0x28BAB00
	|-EqualityComparer<SQLiteConnection.IndexedColumn>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28BB5B4 Offset: 0x28BB5B4 VA: 0x28BB5B4
	|-EqualityComparer<bool>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28BC078 Offset: 0x28BC078 VA: 0x28BC078
	|-EqualityComparer<byte>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28BCB24 Offset: 0x28BCB24 VA: 0x28BCB24
	|-EqualityComparer<char>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28BD5F4 Offset: 0x28BD5F4 VA: 0x28BD5F4
	|-EqualityComparer<DictionaryEntry>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28BE0C0 Offset: 0x28BE0C0 VA: 0x28BE0C0
	|-EqualityComparer<KeyValuePair<DateTime, object>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28BEB8C Offset: 0x28BEB8C VA: 0x28BEB8C
	|-EqualityComparer<KeyValuePair<short, object>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28BF634 Offset: 0x28BF634 VA: 0x28BF634
	|-EqualityComparer<KeyValuePair<int, byte>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28C0104 Offset: 0x28C0104 VA: 0x28C0104
	|-EqualityComparer<KeyValuePair<int, DateTime>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28C0BAC Offset: 0x28C0BAC VA: 0x28C0BAC
	|-EqualityComparer<KeyValuePair<int, short>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28C1658 Offset: 0x28C1658 VA: 0x28C1658
	|-EqualityComparer<KeyValuePair<int, int>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28F89E0 Offset: 0x28F89E0 VA: 0x28F89E0
	|-EqualityComparer<KeyValuePair<int, object>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28F9488 Offset: 0x28F9488 VA: 0x28F9488
	|-EqualityComparer<KeyValuePair<int, float>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28F9F58 Offset: 0x28F9F58 VA: 0x28F9F58
	|-EqualityComparer<KeyValuePair<object, object>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28FAA24 Offset: 0x28FAA24 VA: 0x28FAA24
	|-EqualityComparer<KeyValuePair<object, float>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28FB4CC Offset: 0x28FB4CC VA: 0x28FB4CC
	|-EqualityComparer<KeyValuePair<float, int>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28FBF78 Offset: 0x28FBF78 VA: 0x28FBF78
	|-EqualityComparer<DateTime>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28FCA48 Offset: 0x28FCA48 VA: 0x28FCA48
	|-EqualityComparer<DateTimeOffset>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28FD514 Offset: 0x28FD514 VA: 0x28FD514
	|-EqualityComparer<Decimal>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28FDFBC Offset: 0x28FDFBC VA: 0x28FDFBC
	|-EqualityComparer<double>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28FEA98 Offset: 0x28FEA98 VA: 0x28FEA98
	|-EqualityComparer<Guid>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x28FF564 Offset: 0x28FF564 VA: 0x28FF564
	|-EqualityComparer<ZipGenericExtraField>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x290000C Offset: 0x290000C VA: 0x290000C
	|-EqualityComparer<short>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x2900AB8 Offset: 0x2900AB8 VA: 0x2900AB8
	|-EqualityComparer<int>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x2901564 Offset: 0x2901564 VA: 0x2901564
	|-EqualityComparer<Int32Enum>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x2902010 Offset: 0x2902010 VA: 0x2902010
	|-EqualityComparer<long>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x2902ABC Offset: 0x2902ABC VA: 0x2902ABC
	|-EqualityComparer<IntPtr>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x290358C Offset: 0x290358C VA: 0x290358C
	|-EqualityComparer<InterpretedFrameInfo>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x290402C Offset: 0x290402C VA: 0x290402C
	|-EqualityComparer<object>.System.Collections.IEqualityComparer.Equals
	|-EqualityComparer<string>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x2904AEC Offset: 0x2904AEC VA: 0x2904AEC
	|-EqualityComparer<ResourceLocator>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x29055B8 Offset: 0x29055B8 VA: 0x29055B8
	|-EqualityComparer<HandleRef>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x290606C Offset: 0x290606C VA: 0x290606C
	|-EqualityComparer<sbyte>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x2906B18 Offset: 0x2906B18 VA: 0x2906B18
	|-EqualityComparer<float>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x29075D0 Offset: 0x29075D0 VA: 0x29075D0
	|-EqualityComparer<TimeSpan>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x290807C Offset: 0x290807C VA: 0x290807C
	|-EqualityComparer<ushort>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x2908B28 Offset: 0x2908B28 VA: 0x2908B28
	|-EqualityComparer<uint>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x29095D4 Offset: 0x29095D4 VA: 0x29095D4
	|-EqualityComparer<UInt32Enum>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x290A080 Offset: 0x290A080 VA: 0x290A080
	|-EqualityComparer<ulong>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x290AB50 Offset: 0x290AB50 VA: 0x290AB50
	|-EqualityComparer<ValueTuple<int, object>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x290B61C Offset: 0x290B61C VA: 0x290B61C
	|-EqualityComparer<ValueTuple<object, int>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x290C190 Offset: 0x290C190 VA: 0x290C190
	|-EqualityComparer<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x290CCA0 Offset: 0x290CCA0 VA: 0x290CCA0
	|-EqualityComparer<RangePositionInfo>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x290D76C Offset: 0x290D76C VA: 0x290D76C
	|-EqualityComparer<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x290E2E4 Offset: 0x290E2E4 VA: 0x290E2E4
	|-EqualityComparer<TexturePacker.SpriteData>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x290EEBC Offset: 0x290EEBC VA: 0x290EEBC
	|-EqualityComparer<Settings.NotificationProfile>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x290F9A8 Offset: 0x290F9A8 VA: 0x290F9A8
	|-EqualityComparer<AnimatorClipInfo>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x2910478 Offset: 0x2910478 VA: 0x2910478
	|-EqualityComparer<BeforeRenderHelper.OrderBlock>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x2910F20 Offset: 0x2910F20 VA: 0x2910F20
	|-EqualityComparer<Color32>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x2911A2C Offset: 0x2911A2C VA: 0x2911A2C
	|-EqualityComparer<Color>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x29125F0 Offset: 0x29125F0 VA: 0x29125F0
	|-EqualityComparer<RaycastResult>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x291311C Offset: 0x291311C VA: 0x291311C
	|-EqualityComparer<RenderGraphMutableResource>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x27AF768 Offset: 0x27AF768 VA: 0x27AF768
	|-EqualityComparer<RenderGraphResource>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x27B02E0 Offset: 0x27B02E0 VA: 0x27B02E0
	|-EqualityComparer<ContourVertex>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x27B0E98 Offset: 0x27B0E98 VA: 0x27B0E98
	|-EqualityComparer<ShadowUtility.Edge>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x27B1984 Offset: 0x27B1984 VA: 0x27B1984
	|-EqualityComparer<TerrainUtility.TerrainMap.TileCoord>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x27B2454 Offset: 0x27B2454 VA: 0x27B2454
	|-EqualityComparer<GradientAlphaKey>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x27B2FDC Offset: 0x27B2FDC VA: 0x27B2FDC
	|-EqualityComparer<GradientColorKey>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x27B3AC8 Offset: 0x27B3AC8 VA: 0x27B3AC8
	|-EqualityComparer<LayerMask>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x27B4644 Offset: 0x27B4644 VA: 0x27B4644
	|-EqualityComparer<Matrix4x4>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x27B5154 Offset: 0x27B5154 VA: 0x27B5154
	|-EqualityComparer<Playable>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x27B5C74 Offset: 0x27B5C74 VA: 0x27B5C74
	|-EqualityComparer<PlayableBinding>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x27B67A0 Offset: 0x27B67A0 VA: 0x27B67A0
	|-EqualityComparer<Quaternion>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x27B7354 Offset: 0x27B7354 VA: 0x27B7354
	|-EqualityComparer<RaycastHit2D>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x27B7E40 Offset: 0x27B7E40 VA: 0x27B7E40
	|-EqualityComparer<ShaderTagId>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x27B8910 Offset: 0x27B8910 VA: 0x27B8910
	|-EqualityComparer<GlyphRect>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x27B9494 Offset: 0x27B9494 VA: 0x27B9494
	|-EqualityComparer<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x27BA04C Offset: 0x27BA04C VA: 0x27BA04C
	|-EqualityComparer<IntervalTreeNode>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x27BAC04 Offset: 0x27BAC04 VA: 0x27BAC04
	|-EqualityComparer<IntervalTree.Entry<object>>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x27BB7BC Offset: 0x27BB7BC VA: 0x27BB7BC
	|-EqualityComparer<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x27BC394 Offset: 0x27BC394 VA: 0x27BC394
	|-EqualityComparer<ColorBlock>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x27BCF5C Offset: 0x27BCF5C VA: 0x27BCF5C
	|-EqualityComparer<Navigation>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x27BDAC0 Offset: 0x27BDAC0 VA: 0x27BDAC0
	|-EqualityComparer<SpriteState>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x27BE5EC Offset: 0x27BE5EC VA: 0x27BE5EC
	|-EqualityComparer<UICharInfo>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x27BF0E4 Offset: 0x27BF0E4 VA: 0x27BF0E4
	|-EqualityComparer<UILineInfo>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x27BFC78 Offset: 0x27BFC78 VA: 0x27BFC78
	|-EqualityComparer<UIVertex>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x27C0830 Offset: 0x27C0830 VA: 0x27C0830
	|-EqualityComparer<UnitySynchronizationContext.WorkRequest>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x27C1340 Offset: 0x27C1340 VA: 0x27C1340
	|-EqualityComparer<Vector2>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x27C1DFC Offset: 0x27C1DFC VA: 0x27C1DFC
	|-EqualityComparer<Vector2Int>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x27C2908 Offset: 0x27C2908 VA: 0x27C2908
	|-EqualityComparer<Vector3>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x27C343C Offset: 0x27C343C VA: 0x27C343C
	|-EqualityComparer<Vector4>.System.Collections.IEqualityComparer.Equals
	|
	|-RVA: 0x27C3FE0 Offset: 0x27C3FE0 VA: 0x27C3FE0
	|-EqualityComparer<paragraph>.System.Collections.IEqualityComparer.Equals
	*/

	// RVA: -1 Offset: -1
	protected void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2872B88 Offset: 0x2872B88 VA: 0x2872B88
	|-EqualityComparer<BidStackData>..ctor
	|
	|-RVA: 0x2873654 Offset: 0x2873654 VA: 0x2873654
	|-EqualityComparer<ButtonInfo>..ctor
	|
	|-RVA: 0x2874210 Offset: 0x2874210 VA: 0x2874210
	|-EqualityComparer<CandleChartData.CandleValue>..ctor
	|
	|-RVA: 0x2874CDC Offset: 0x2874CDC VA: 0x2874CDC
	|-EqualityComparer<ChartSparseDataSource.KeyElement>..ctor
	|
	|-RVA: 0x28A68F8 Offset: 0x28A68F8 VA: 0x28A68F8
	|-EqualityComparer<ChartItemIndex>..ctor
	|
	|-RVA: 0x28A73D8 Offset: 0x28A73D8 VA: 0x28A73D8
	|-EqualityComparer<DoubleVector2>..ctor
	|
	|-RVA: 0x28A7F0C Offset: 0x28A7F0C VA: 0x28A7F0C
	|-EqualityComparer<DoubleVector3>..ctor
	|
	|-RVA: 0x28A8AE4 Offset: 0x28A8AE4 VA: 0x28A8AE4
	|-EqualityComparer<MixedSeriesGenericValue>..ctor
	|
	|-RVA: 0x28A9590 Offset: 0x28A9590 VA: 0x28A9590
	|-EqualityComparer<ChosenLeague.ClubValue>..ctor
	|
	|-RVA: 0x28AA05C Offset: 0x28AA05C VA: 0x28AA05C
	|-EqualityComparer<CameraState.CustomBlendable>..ctor
	|
	|-RVA: 0x28AAB08 Offset: 0x28AAB08 VA: 0x28AAB08
	|-EqualityComparer<CinemachineClearShot.Pair>..ctor
	|
	|-RVA: 0x28AB5B4 Offset: 0x28AB5B4 VA: 0x28AB5B4
	|-EqualityComparer<CinemachineStateDrivenCamera.HashPair>..ctor
	|
	|-RVA: 0x28AC060 Offset: 0x28AC060 VA: 0x28AC060
	|-EqualityComparer<CompStatsInfo>..ctor
	|
	|-RVA: 0x28ACB4C Offset: 0x28ACB4C VA: 0x28ACB4C
	|-EqualityComparer<CupTeamsInfo>..ctor
	|
	|-RVA: 0x28AD618 Offset: 0x28AD618 VA: 0x28AD618
	|-EqualityComparer<CupWeekNumInfo>..ctor
	|
	|-RVA: 0x28AE1D0 Offset: 0x28AE1D0 VA: 0x28AE1D0
	|-EqualityComparer<ES2Header>..ctor
	|
	|-RVA: 0x28AED98 Offset: 0x28AED98 VA: 0x28AED98
	|-EqualityComparer<ES2Tag>..ctor
	|
	|-RVA: 0x28AF954 Offset: 0x28AF954 VA: 0x28AF954
	|-EqualityComparer<GifImageDesc>..ctor
	|
	|-RVA: 0x28B0400 Offset: 0x28B0400 VA: 0x28B0400
	|-EqualityComparer<LeagueWeekNumInfo>..ctor
	|
	|-RVA: 0x28B0ECC Offset: 0x28B0ECC VA: 0x28B0ECC
	|-EqualityComparer<XPathNodeRef>..ctor
	|
	|-RVA: 0x28B1998 Offset: 0x28B1998 VA: 0x28B1998
	|-EqualityComparer<BSYMMGR.TypeArrayKey>..ctor
	|
	|-RVA: 0x28B2464 Offset: 0x28B2464 VA: 0x28B2464
	|-EqualityComparer<KeyPair<object, object>>..ctor
	|
	|-RVA: 0x28B301C Offset: 0x28B301C VA: 0x28B301C
	|-EqualityComparer<JsonPosition>..ctor
	|
	|-RVA: 0x28B3AE8 Offset: 0x28B3AE8 VA: 0x28B3AE8
	|-EqualityComparer<StructMultiKey<object, object>>..ctor
	|
	|-RVA: 0x28B46A0 Offset: 0x28B46A0 VA: 0x28B46A0
	|-EqualityComparer<BIHNode>..ctor
	|
	|-RVA: 0x28B525C Offset: 0x28B525C VA: 0x28B525C
	|-EqualityComparer<DFNode>..ctor
	|
	|-RVA: 0x28B5D08 Offset: 0x28B5D08 VA: 0x28B5D08
	|-EqualityComparer<HalfEdgeMesh.Face>..ctor
	|
	|-RVA: 0x28B68C0 Offset: 0x28B68C0 VA: 0x28B68C0
	|-EqualityComparer<HalfEdgeMesh.HalfEdge>..ctor
	|
	|-RVA: 0x28B7478 Offset: 0x28B7478 VA: 0x28B7478
	|-EqualityComparer<HalfEdgeMesh.Vertex>..ctor
	|
	|-RVA: 0x28B7F44 Offset: 0x28B7F44 VA: 0x28B7F44
	|-EqualityComparer<StructuralConstraint>..ctor
	|
	|-RVA: 0x28B8B18 Offset: 0x28B8B18 VA: 0x28B8B18
	|-EqualityComparer<Oni.Contact>..ctor
	|
	|-RVA: 0x28B965C Offset: 0x28B965C VA: 0x28B965C
	|-EqualityComparer<PlayerConcernDebug.ClubConcernCount>..ctor
	|
	|-RVA: 0x28BA1A0 Offset: 0x28BA1A0 VA: 0x28BA1A0
	|-EqualityComparer<SQLiteConnection.IndexInfo>..ctor
	|
	|-RVA: 0x28BAC6C Offset: 0x28BAC6C VA: 0x28BAC6C
	|-EqualityComparer<SQLiteConnection.IndexedColumn>..ctor
	|
	|-RVA: 0x28BB730 Offset: 0x28BB730 VA: 0x28BB730
	|-EqualityComparer<bool>..ctor
	|
	|-RVA: 0x28BC1E8 Offset: 0x28BC1E8 VA: 0x28BC1E8
	|-EqualityComparer<byte>..ctor
	|
	|-RVA: 0x28BCC94 Offset: 0x28BCC94 VA: 0x28BCC94
	|-EqualityComparer<char>..ctor
	|
	|-RVA: 0x28BD760 Offset: 0x28BD760 VA: 0x28BD760
	|-EqualityComparer<DictionaryEntry>..ctor
	|
	|-RVA: 0x28BE22C Offset: 0x28BE22C VA: 0x28BE22C
	|-EqualityComparer<KeyValuePair<DateTime, object>>..ctor
	|
	|-RVA: 0x28BECF8 Offset: 0x28BECF8 VA: 0x28BECF8
	|-EqualityComparer<KeyValuePair<short, object>>..ctor
	|
	|-RVA: 0x28BF7A4 Offset: 0x28BF7A4 VA: 0x28BF7A4
	|-EqualityComparer<KeyValuePair<int, byte>>..ctor
	|
	|-RVA: 0x28C0270 Offset: 0x28C0270 VA: 0x28C0270
	|-EqualityComparer<KeyValuePair<int, DateTime>>..ctor
	|
	|-RVA: 0x28C0D1C Offset: 0x28C0D1C VA: 0x28C0D1C
	|-EqualityComparer<KeyValuePair<int, short>>..ctor
	|
	|-RVA: 0x28C17C8 Offset: 0x28C17C8 VA: 0x28C17C8
	|-EqualityComparer<KeyValuePair<int, int>>..ctor
	|
	|-RVA: 0x28F8B4C Offset: 0x28F8B4C VA: 0x28F8B4C
	|-EqualityComparer<KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0x28F95F8 Offset: 0x28F95F8 VA: 0x28F95F8
	|-EqualityComparer<KeyValuePair<int, float>>..ctor
	|
	|-RVA: 0x28FA0C4 Offset: 0x28FA0C4 VA: 0x28FA0C4
	|-EqualityComparer<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x28FAB90 Offset: 0x28FAB90 VA: 0x28FAB90
	|-EqualityComparer<KeyValuePair<object, float>>..ctor
	|
	|-RVA: 0x28FB63C Offset: 0x28FB63C VA: 0x28FB63C
	|-EqualityComparer<KeyValuePair<float, int>>..ctor
	|
	|-RVA: 0x28FC0E8 Offset: 0x28FC0E8 VA: 0x28FC0E8
	|-EqualityComparer<DateTime>..ctor
	|
	|-RVA: 0x28FCBB4 Offset: 0x28FCBB4 VA: 0x28FCBB4
	|-EqualityComparer<DateTimeOffset>..ctor
	|
	|-RVA: 0x28FD680 Offset: 0x28FD680 VA: 0x28FD680
	|-EqualityComparer<Decimal>..ctor
	|
	|-RVA: 0x28FE138 Offset: 0x28FE138 VA: 0x28FE138
	|-EqualityComparer<double>..ctor
	|
	|-RVA: 0x28FEC04 Offset: 0x28FEC04 VA: 0x28FEC04
	|-EqualityComparer<Guid>..ctor
	|
	|-RVA: 0x28FF6D0 Offset: 0x28FF6D0 VA: 0x28FF6D0
	|-EqualityComparer<ZipGenericExtraField>..ctor
	|
	|-RVA: 0x290017C Offset: 0x290017C VA: 0x290017C
	|-EqualityComparer<short>..ctor
	|
	|-RVA: 0x2900C28 Offset: 0x2900C28 VA: 0x2900C28
	|-EqualityComparer<int>..ctor
	|
	|-RVA: 0x29016D4 Offset: 0x29016D4 VA: 0x29016D4
	|-EqualityComparer<Int32Enum>..ctor
	|
	|-RVA: 0x2902180 Offset: 0x2902180 VA: 0x2902180
	|-EqualityComparer<long>..ctor
	|
	|-RVA: 0x2902C2C Offset: 0x2902C2C VA: 0x2902C2C
	|-EqualityComparer<IntPtr>..ctor
	|
	|-RVA: 0x29036F8 Offset: 0x29036F8 VA: 0x29036F8
	|-EqualityComparer<InterpretedFrameInfo>..ctor
	|
	|-RVA: 0x290418C Offset: 0x290418C VA: 0x290418C
	|-EqualityComparer<object>..ctor
	|-EqualityComparer<string>..ctor
	|
	|-RVA: 0x2904C58 Offset: 0x2904C58 VA: 0x2904C58
	|-EqualityComparer<ResourceLocator>..ctor
	|
	|-RVA: 0x2905724 Offset: 0x2905724 VA: 0x2905724
	|-EqualityComparer<HandleRef>..ctor
	|
	|-RVA: 0x29061DC Offset: 0x29061DC VA: 0x29061DC
	|-EqualityComparer<sbyte>..ctor
	|
	|-RVA: 0x2906C94 Offset: 0x2906C94 VA: 0x2906C94
	|-EqualityComparer<float>..ctor
	|
	|-RVA: 0x2907740 Offset: 0x2907740 VA: 0x2907740
	|-EqualityComparer<TimeSpan>..ctor
	|
	|-RVA: 0x29081EC Offset: 0x29081EC VA: 0x29081EC
	|-EqualityComparer<ushort>..ctor
	|
	|-RVA: 0x2908C98 Offset: 0x2908C98 VA: 0x2908C98
	|-EqualityComparer<uint>..ctor
	|
	|-RVA: 0x2909744 Offset: 0x2909744 VA: 0x2909744
	|-EqualityComparer<UInt32Enum>..ctor
	|
	|-RVA: 0x290A1F0 Offset: 0x290A1F0 VA: 0x290A1F0
	|-EqualityComparer<ulong>..ctor
	|
	|-RVA: 0x290ACBC Offset: 0x290ACBC VA: 0x290ACBC
	|-EqualityComparer<ValueTuple<int, object>>..ctor
	|
	|-RVA: 0x290B788 Offset: 0x290B788 VA: 0x290B788
	|-EqualityComparer<ValueTuple<object, int>>..ctor
	|
	|-RVA: 0x290C340 Offset: 0x290C340 VA: 0x290C340
	|-EqualityComparer<ValueTuple<object, ValueTuple<object, int>>>..ctor
	|
	|-RVA: 0x290CE0C Offset: 0x290CE0C VA: 0x290CE0C
	|-EqualityComparer<RangePositionInfo>..ctor
	|
	|-RVA: 0x290D8D8 Offset: 0x290D8D8 VA: 0x290D8D8
	|-EqualityComparer<XmlSchemaObjectTable.XmlSchemaObjectEntry>..ctor
	|
	|-RVA: 0x290E494 Offset: 0x290E494 VA: 0x290E494
	|-EqualityComparer<TexturePacker.SpriteData>..ctor
	|
	|-RVA: 0x290F06C Offset: 0x290F06C VA: 0x290F06C
	|-EqualityComparer<Settings.NotificationProfile>..ctor
	|
	|-RVA: 0x290FB18 Offset: 0x290FB18 VA: 0x290FB18
	|-EqualityComparer<AnimatorClipInfo>..ctor
	|
	|-RVA: 0x29105E4 Offset: 0x29105E4 VA: 0x29105E4
	|-EqualityComparer<BeforeRenderHelper.OrderBlock>..ctor
	|
	|-RVA: 0x2911090 Offset: 0x2911090 VA: 0x2911090
	|-EqualityComparer<Color32>..ctor
	|
	|-RVA: 0x2911BC8 Offset: 0x2911BC8 VA: 0x2911BC8
	|-EqualityComparer<Color>..ctor
	|
	|-RVA: 0x29127A0 Offset: 0x29127A0 VA: 0x29127A0
	|-EqualityComparer<RaycastResult>..ctor
	|
	|-RVA: 0x2913290 Offset: 0x2913290 VA: 0x2913290
	|-EqualityComparer<RenderGraphMutableResource>..ctor
	|
	|-RVA: 0x27AF8D8 Offset: 0x27AF8D8 VA: 0x27AF8D8
	|-EqualityComparer<RenderGraphResource>..ctor
	|
	|-RVA: 0x27B0490 Offset: 0x27B0490 VA: 0x27B0490
	|-EqualityComparer<ContourVertex>..ctor
	|
	|-RVA: 0x27B1048 Offset: 0x27B1048 VA: 0x27B1048
	|-EqualityComparer<ShadowUtility.Edge>..ctor
	|
	|-RVA: 0x27B1AF4 Offset: 0x27B1AF4 VA: 0x27B1AF4
	|-EqualityComparer<TerrainUtility.TerrainMap.TileCoord>..ctor
	|
	|-RVA: 0x27B25D4 Offset: 0x27B25D4 VA: 0x27B25D4
	|-EqualityComparer<GradientAlphaKey>..ctor
	|
	|-RVA: 0x27B318C Offset: 0x27B318C VA: 0x27B318C
	|-EqualityComparer<GradientColorKey>..ctor
	|
	|-RVA: 0x27B3C38 Offset: 0x27B3C38 VA: 0x27B3C38
	|-EqualityComparer<LayerMask>..ctor
	|
	|-RVA: 0x27B47F4 Offset: 0x27B47F4 VA: 0x27B47F4
	|-EqualityComparer<Matrix4x4>..ctor
	|
	|-RVA: 0x27B52C0 Offset: 0x27B52C0 VA: 0x27B52C0
	|-EqualityComparer<Playable>..ctor
	|
	|-RVA: 0x27B5E04 Offset: 0x27B5E04 VA: 0x27B5E04
	|-EqualityComparer<PlayableBinding>..ctor
	|
	|-RVA: 0x27B693C Offset: 0x27B693C VA: 0x27B693C
	|-EqualityComparer<Quaternion>..ctor
	|
	|-RVA: 0x27B7504 Offset: 0x27B7504 VA: 0x27B7504
	|-EqualityComparer<RaycastHit2D>..ctor
	|
	|-RVA: 0x27B7FB0 Offset: 0x27B7FB0 VA: 0x27B7FB0
	|-EqualityComparer<ShaderTagId>..ctor
	|
	|-RVA: 0x27B8A7C Offset: 0x27B8A7C VA: 0x27B8A7C
	|-EqualityComparer<GlyphRect>..ctor
	|
	|-RVA: 0x27B9644 Offset: 0x27B9644 VA: 0x27B9644
	|-EqualityComparer<AnimationOutputWeightProcessor.WeightInfo>..ctor
	|
	|-RVA: 0x27BA1FC Offset: 0x27BA1FC VA: 0x27BA1FC
	|-EqualityComparer<IntervalTreeNode>..ctor
	|
	|-RVA: 0x27BADB4 Offset: 0x27BADB4 VA: 0x27BADB4
	|-EqualityComparer<IntervalTree.Entry<object>>..ctor
	|
	|-RVA: 0x27BB96C Offset: 0x27BB96C VA: 0x27BB96C
	|-EqualityComparer<TimeNotificationBehaviour.NotificationEntry>..ctor
	|
	|-RVA: 0x27BC544 Offset: 0x27BC544 VA: 0x27BC544
	|-EqualityComparer<ColorBlock>..ctor
	|
	|-RVA: 0x27BD10C Offset: 0x27BD10C VA: 0x27BD10C
	|-EqualityComparer<Navigation>..ctor
	|
	|-RVA: 0x27BDC50 Offset: 0x27BDC50 VA: 0x27BDC50
	|-EqualityComparer<SpriteState>..ctor
	|
	|-RVA: 0x27BE784 Offset: 0x27BE784 VA: 0x27BE784
	|-EqualityComparer<UICharInfo>..ctor
	|
	|-RVA: 0x27BF250 Offset: 0x27BF250 VA: 0x27BF250
	|-EqualityComparer<UILineInfo>..ctor
	|
	|-RVA: 0x27BFE28 Offset: 0x27BFE28 VA: 0x27BFE28
	|-EqualityComparer<UIVertex>..ctor
	|
	|-RVA: 0x27C09E0 Offset: 0x27C09E0 VA: 0x27C09E0
	|-EqualityComparer<UnitySynchronizationContext.WorkRequest>..ctor
	|
	|-RVA: 0x27C14C0 Offset: 0x27C14C0 VA: 0x27C14C0
	|-EqualityComparer<Vector2>..ctor
	|
	|-RVA: 0x27C1F6C Offset: 0x27C1F6C VA: 0x27C1F6C
	|-EqualityComparer<Vector2Int>..ctor
	|
	|-RVA: 0x27C2AA0 Offset: 0x27C2AA0 VA: 0x27C2AA0
	|-EqualityComparer<Vector3>..ctor
	|
	|-RVA: 0x27C35D8 Offset: 0x27C35D8 VA: 0x27C35D8
	|-EqualityComparer<Vector4>..ctor
	|
	|-RVA: 0x27C4190 Offset: 0x27C4190 VA: 0x27C4190
	|-EqualityComparer<paragraph>..ctor
	*/
}

// Namespace: System.Collections.Generic
[Serializable]
