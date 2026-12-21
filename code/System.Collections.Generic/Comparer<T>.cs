// namespace: System.Collections.Generic
// kind: class
// source: dump.cs lines 138463-139632

public abstract class Comparer<T> : IComparer, IComparer<T> // TypeDefIndex: 1496
{
	// Fields
	private static Comparer<T> defaultComparer; // 0x0

	// Properties
	public static Comparer<T> Default { get; }

	// Methods

	// RVA: -1 Offset: -1
	public static Comparer<T> get_Default() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x280F5E8 Offset: 0x280F5E8 VA: 0x280F5E8
	|-Comparer<int>.get_Default
	|
	|-RVA: 0x281159C Offset: 0x281159C VA: 0x281159C
	|-Comparer<string>.get_Default
	|-Comparer<object>.get_Default
	|
	|-RVA: 0x27FDC74 Offset: 0x27FDC74 VA: 0x27FDC74
	|-Comparer<BidStackData>.get_Default
	|
	|-RVA: 0x27FE304 Offset: 0x27FE304 VA: 0x27FE304
	|-Comparer<ButtonInfo>.get_Default
	|
	|-RVA: 0x27FE958 Offset: 0x27FE958 VA: 0x27FE958
	|-Comparer<CandleChartData.CandleValue>.get_Default
	|
	|-RVA: 0x27FEFE8 Offset: 0x27FEFE8 VA: 0x27FEFE8
	|-Comparer<DoubleVector2>.get_Default
	|
	|-RVA: 0x27FF650 Offset: 0x27FF650 VA: 0x27FF650
	|-Comparer<DoubleVector3>.get_Default
	|
	|-RVA: 0x27FFCD0 Offset: 0x27FFCD0 VA: 0x27FFCD0
	|-Comparer<MixedSeriesGenericValue>.get_Default
	|
	|-RVA: 0x2800364 Offset: 0x2800364 VA: 0x2800364
	|-Comparer<ChosenLeague.ClubValue>.get_Default
	|
	|-RVA: 0x28009BC Offset: 0x28009BC VA: 0x28009BC
	|-Comparer<CameraState.CustomBlendable>.get_Default
	|
	|-RVA: 0x2801010 Offset: 0x2801010 VA: 0x2801010
	|-Comparer<CinemachineClearShot.Pair>.get_Default
	|
	|-RVA: 0x2801668 Offset: 0x2801668 VA: 0x2801668
	|-Comparer<CinemachineStateDrivenCamera.HashPair>.get_Default
	|
	|-RVA: 0x2801CC0 Offset: 0x2801CC0 VA: 0x2801CC0
	|-Comparer<CupTeamsInfo>.get_Default
	|
	|-RVA: 0x280232C Offset: 0x280232C VA: 0x280232C
	|-Comparer<GifImageDesc>.get_Default
	|
	|-RVA: 0x28029BC Offset: 0x28029BC VA: 0x28029BC
	|-Comparer<LeagueWeekNumInfo>.get_Default
	|
	|-RVA: 0x2803014 Offset: 0x2803014 VA: 0x2803014
	|-Comparer<JsonPosition>.get_Default
	|
	|-RVA: 0x28036A8 Offset: 0x28036A8 VA: 0x28036A8
	|-Comparer<StructMultiKey<object, object>>.get_Default
	|
	|-RVA: 0x2803CFC Offset: 0x2803CFC VA: 0x2803CFC
	|-Comparer<BIHNode>.get_Default
	|
	|-RVA: 0x2804390 Offset: 0x2804390 VA: 0x2804390
	|-Comparer<DFNode>.get_Default
	|
	|-RVA: 0x2804A24 Offset: 0x2804A24 VA: 0x2804A24
	|-Comparer<HalfEdgeMesh.Face>.get_Default
	|
	|-RVA: 0x280507C Offset: 0x280507C VA: 0x280507C
	|-Comparer<HalfEdgeMesh.HalfEdge>.get_Default
	|
	|-RVA: 0x2805710 Offset: 0x2805710 VA: 0x2805710
	|-Comparer<HalfEdgeMesh.Vertex>.get_Default
	|
	|-RVA: 0x2805DA4 Offset: 0x2805DA4 VA: 0x2805DA4
	|-Comparer<StructuralConstraint>.get_Default
	|
	|-RVA: 0x28063F8 Offset: 0x28063F8 VA: 0x28063F8
	|-Comparer<PlayerConcernDebug.ClubConcernCount>.get_Default
	|
	|-RVA: 0x2806A6C Offset: 0x2806A6C VA: 0x2806A6C
	|-Comparer<SQLiteConnection.IndexedColumn>.get_Default
	|
	|-RVA: 0x28070C0 Offset: 0x28070C0 VA: 0x28070C0
	|-Comparer<bool>.get_Default
	|
	|-RVA: 0x2807724 Offset: 0x2807724 VA: 0x2807724
	|-Comparer<byte>.get_Default
	|
	|-RVA: 0x2807D7C Offset: 0x2807D7C VA: 0x2807D7C
	|-Comparer<char>.get_Default
	|
	|-RVA: 0x28083D4 Offset: 0x28083D4 VA: 0x28083D4
	|-Comparer<DictionaryEntry>.get_Default
	|
	|-RVA: 0x2808A28 Offset: 0x2808A28 VA: 0x2808A28
	|-Comparer<KeyValuePair<DateTime, object>>.get_Default
	|
	|-RVA: 0x280907C Offset: 0x280907C VA: 0x280907C
	|-Comparer<KeyValuePair<short, object>>.get_Default
	|
	|-RVA: 0x28096D0 Offset: 0x28096D0 VA: 0x28096D0
	|-Comparer<KeyValuePair<int, byte>>.get_Default
	|
	|-RVA: 0x2809D28 Offset: 0x2809D28 VA: 0x2809D28
	|-Comparer<KeyValuePair<int, DateTime>>.get_Default
	|
	|-RVA: 0x280A37C Offset: 0x280A37C VA: 0x280A37C
	|-Comparer<KeyValuePair<int, short>>.get_Default
	|
	|-RVA: 0x280A9D4 Offset: 0x280A9D4 VA: 0x280A9D4
	|-Comparer<KeyValuePair<int, int>>.get_Default
	|
	|-RVA: 0x280B02C Offset: 0x280B02C VA: 0x280B02C
	|-Comparer<KeyValuePair<int, object>>.get_Default
	|
	|-RVA: 0x280B680 Offset: 0x280B680 VA: 0x280B680
	|-Comparer<KeyValuePair<int, float>>.get_Default
	|
	|-RVA: 0x280BCD8 Offset: 0x280BCD8 VA: 0x280BCD8
	|-Comparer<KeyValuePair<object, object>>.get_Default
	|
	|-RVA: 0x280C32C Offset: 0x280C32C VA: 0x280C32C
	|-Comparer<KeyValuePair<object, float>>.get_Default
	|
	|-RVA: 0x280C980 Offset: 0x280C980 VA: 0x280C980
	|-Comparer<KeyValuePair<float, int>>.get_Default
	|
	|-RVA: 0x280CFD8 Offset: 0x280CFD8 VA: 0x280CFD8
	|-Comparer<DateTime>.get_Default
	|
	|-RVA: 0x280D630 Offset: 0x280D630 VA: 0x280D630
	|-Comparer<DateTimeOffset>.get_Default
	|
	|-RVA: 0x280DC84 Offset: 0x280DC84 VA: 0x280DC84
	|-Comparer<Decimal>.get_Default
	|
	|-RVA: 0x280E2D8 Offset: 0x280E2D8 VA: 0x280E2D8
	|-Comparer<double>.get_Default
	|
	|-RVA: 0x280E93C Offset: 0x280E93C VA: 0x280E93C
	|-Comparer<ZipGenericExtraField>.get_Default
	|
	|-RVA: 0x280EF90 Offset: 0x280EF90 VA: 0x280EF90
	|-Comparer<short>.get_Default
	|
	|-RVA: 0x280FC40 Offset: 0x280FC40 VA: 0x280FC40
	|-Comparer<Int32Enum>.get_Default
	|
	|-RVA: 0x2810298 Offset: 0x2810298 VA: 0x2810298
	|-Comparer<long>.get_Default
	|
	|-RVA: 0x28108F0 Offset: 0x28108F0 VA: 0x28108F0
	|-Comparer<IntPtr>.get_Default
	|
	|-RVA: 0x2810F48 Offset: 0x2810F48 VA: 0x2810F48
	|-Comparer<InterpretedFrameInfo>.get_Default
	|
	|-RVA: 0x2811BE4 Offset: 0x2811BE4 VA: 0x2811BE4
	|-Comparer<sbyte>.get_Default
	|
	|-RVA: 0x281223C Offset: 0x281223C VA: 0x281223C
	|-Comparer<float>.get_Default
	|
	|-RVA: 0x28128A0 Offset: 0x28128A0 VA: 0x28128A0
	|-Comparer<TimeSpan>.get_Default
	|
	|-RVA: 0x2812EF8 Offset: 0x2812EF8 VA: 0x2812EF8
	|-Comparer<ushort>.get_Default
	|
	|-RVA: 0x2813550 Offset: 0x2813550 VA: 0x2813550
	|-Comparer<uint>.get_Default
	|
	|-RVA: 0x2813BA8 Offset: 0x2813BA8 VA: 0x2813BA8
	|-Comparer<ulong>.get_Default
	|
	|-RVA: 0x2814200 Offset: 0x2814200 VA: 0x2814200
	|-Comparer<ValueTuple<int, object>>.get_Default
	|
	|-RVA: 0x2814854 Offset: 0x2814854 VA: 0x2814854
	|-Comparer<ValueTuple<object, int>>.get_Default
	|
	|-RVA: 0x2814EA8 Offset: 0x2814EA8 VA: 0x2814EA8
	|-Comparer<ValueTuple<object, ValueTuple<object, int>>>.get_Default
	|
	|-RVA: 0x281553C Offset: 0x281553C VA: 0x281553C
	|-Comparer<RangePositionInfo>.get_Default
	|
	|-RVA: 0x2815B90 Offset: 0x2815B90 VA: 0x2815B90
	|-Comparer<XmlSchemaObjectTable.XmlSchemaObjectEntry>.get_Default
	|
	|-RVA: 0x28161E4 Offset: 0x28161E4 VA: 0x28161E4
	|-Comparer<TexturePacker.SpriteData>.get_Default
	|
	|-RVA: 0x2816878 Offset: 0x2816878 VA: 0x2816878
	|-Comparer<Settings.NotificationProfile>.get_Default
	|
	|-RVA: 0x2816F0C Offset: 0x2816F0C VA: 0x2816F0C
	|-Comparer<AnimatorClipInfo>.get_Default
	|
	|-RVA: 0x2817564 Offset: 0x2817564 VA: 0x2817564
	|-Comparer<BeforeRenderHelper.OrderBlock>.get_Default
	|
	|-RVA: 0x2817BB8 Offset: 0x2817BB8 VA: 0x2817BB8
	|-Comparer<Color32>.get_Default
	|
	|-RVA: 0x2818210 Offset: 0x2818210 VA: 0x2818210
	|-Comparer<Color>.get_Default
	|
	|-RVA: 0x2818894 Offset: 0x2818894 VA: 0x2818894
	|-Comparer<RaycastResult>.get_Default
	|
	|-RVA: 0x2818F28 Offset: 0x2818F28 VA: 0x2818F28
	|-Comparer<RenderGraphMutableResource>.get_Default
	|
	|-RVA: 0x2819584 Offset: 0x2819584 VA: 0x2819584
	|-Comparer<RenderGraphResource>.get_Default
	|
	|-RVA: 0x2819BDC Offset: 0x2819BDC VA: 0x2819BDC
	|-Comparer<ContourVertex>.get_Default
	|
	|-RVA: 0x281A270 Offset: 0x281A270 VA: 0x281A270
	|-Comparer<ShadowUtility.Edge>.get_Default
	|
	|-RVA: 0x1BC6918 Offset: 0x1BC6918 VA: 0x1BC6918
	|-Comparer<GradientAlphaKey>.get_Default
	|
	|-RVA: 0x1BC6F80 Offset: 0x1BC6F80 VA: 0x1BC6F80
	|-Comparer<GradientColorKey>.get_Default
	|
	|-RVA: 0x1BC7614 Offset: 0x1BC7614 VA: 0x1BC7614
	|-Comparer<Matrix4x4>.get_Default
	|
	|-RVA: 0x1BC7CA8 Offset: 0x1BC7CA8 VA: 0x1BC7CA8
	|-Comparer<Playable>.get_Default
	|
	|-RVA: 0x1BC82FC Offset: 0x1BC82FC VA: 0x1BC82FC
	|-Comparer<PlayableBinding>.get_Default
	|
	|-RVA: 0x1BC8970 Offset: 0x1BC8970 VA: 0x1BC8970
	|-Comparer<Quaternion>.get_Default
	|
	|-RVA: 0x1BC8FF4 Offset: 0x1BC8FF4 VA: 0x1BC8FF4
	|-Comparer<RaycastHit2D>.get_Default
	|
	|-RVA: 0x1BC9688 Offset: 0x1BC9688 VA: 0x1BC9688
	|-Comparer<RaycastHit>.get_Default
	|
	|-RVA: 0x1BC9D20 Offset: 0x1BC9D20 VA: 0x1BC9D20
	|-Comparer<ShaderTagId>.get_Default
	|
	|-RVA: 0x1BCA378 Offset: 0x1BCA378 VA: 0x1BCA378
	|-Comparer<GlyphRect>.get_Default
	|
	|-RVA: 0x1BCA9CC Offset: 0x1BCA9CC VA: 0x1BCA9CC
	|-Comparer<AnimationOutputWeightProcessor.WeightInfo>.get_Default
	|
	|-RVA: 0x1BCB060 Offset: 0x1BCB060 VA: 0x1BCB060
	|-Comparer<IntervalTreeNode>.get_Default
	|
	|-RVA: 0x1BCB6F4 Offset: 0x1BCB6F4 VA: 0x1BCB6F4
	|-Comparer<IntervalTree.Entry<object>>.get_Default
	|
	|-RVA: 0x1BCBD88 Offset: 0x1BCBD88 VA: 0x1BCBD88
	|-Comparer<TimeNotificationBehaviour.NotificationEntry>.get_Default
	|
	|-RVA: 0x1BCC41C Offset: 0x1BCC41C VA: 0x1BCC41C
	|-Comparer<UICharInfo>.get_Default
	|
	|-RVA: 0x1BCCA9C Offset: 0x1BCCA9C VA: 0x1BCCA9C
	|-Comparer<UILineInfo>.get_Default
	|
	|-RVA: 0x1BCD0F0 Offset: 0x1BCD0F0 VA: 0x1BCD0F0
	|-Comparer<UIVertex>.get_Default
	|
	|-RVA: 0x1BCD784 Offset: 0x1BCD784 VA: 0x1BCD784
	|-Comparer<UnitySynchronizationContext.WorkRequest>.get_Default
	|
	|-RVA: 0x1BCDE18 Offset: 0x1BCDE18 VA: 0x1BCDE18
	|-Comparer<Vector2>.get_Default
	|
	|-RVA: 0x1BCE480 Offset: 0x1BCE480 VA: 0x1BCE480
	|-Comparer<Vector3>.get_Default
	|
	|-RVA: 0x1BCEB00 Offset: 0x1BCEB00 VA: 0x1BCEB00
	|-Comparer<Vector4>.get_Default
	|
	|-RVA: 0x1BCF184 Offset: 0x1BCF184 VA: 0x1BCF184
	|-Comparer<paragraph>.get_Default
	*/

	// RVA: -1 Offset: -1
	private static Comparer<T> CreateComparer() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27FDD58 Offset: 0x27FDD58 VA: 0x27FDD58
	|-Comparer<BidStackData>.CreateComparer
	|
	|-RVA: 0x27FE3E8 Offset: 0x27FE3E8 VA: 0x27FE3E8
	|-Comparer<ButtonInfo>.CreateComparer
	|
	|-RVA: 0x27FEA3C Offset: 0x27FEA3C VA: 0x27FEA3C
	|-Comparer<CandleChartData.CandleValue>.CreateComparer
	|
	|-RVA: 0x27FF0CC Offset: 0x27FF0CC VA: 0x27FF0CC
	|-Comparer<DoubleVector2>.CreateComparer
	|
	|-RVA: 0x27FF734 Offset: 0x27FF734 VA: 0x27FF734
	|-Comparer<DoubleVector3>.CreateComparer
	|
	|-RVA: 0x27FFDB4 Offset: 0x27FFDB4 VA: 0x27FFDB4
	|-Comparer<MixedSeriesGenericValue>.CreateComparer
	|
	|-RVA: 0x2800448 Offset: 0x2800448 VA: 0x2800448
	|-Comparer<ChosenLeague.ClubValue>.CreateComparer
	|
	|-RVA: 0x2800AA0 Offset: 0x2800AA0 VA: 0x2800AA0
	|-Comparer<CameraState.CustomBlendable>.CreateComparer
	|
	|-RVA: 0x28010F4 Offset: 0x28010F4 VA: 0x28010F4
	|-Comparer<CinemachineClearShot.Pair>.CreateComparer
	|
	|-RVA: 0x280174C Offset: 0x280174C VA: 0x280174C
	|-Comparer<CinemachineStateDrivenCamera.HashPair>.CreateComparer
	|
	|-RVA: 0x2801DA4 Offset: 0x2801DA4 VA: 0x2801DA4
	|-Comparer<CupTeamsInfo>.CreateComparer
	|
	|-RVA: 0x2802410 Offset: 0x2802410 VA: 0x2802410
	|-Comparer<GifImageDesc>.CreateComparer
	|
	|-RVA: 0x2802AA0 Offset: 0x2802AA0 VA: 0x2802AA0
	|-Comparer<LeagueWeekNumInfo>.CreateComparer
	|
	|-RVA: 0x28030F8 Offset: 0x28030F8 VA: 0x28030F8
	|-Comparer<JsonPosition>.CreateComparer
	|
	|-RVA: 0x280378C Offset: 0x280378C VA: 0x280378C
	|-Comparer<StructMultiKey<object, object>>.CreateComparer
	|
	|-RVA: 0x2803DE0 Offset: 0x2803DE0 VA: 0x2803DE0
	|-Comparer<BIHNode>.CreateComparer
	|
	|-RVA: 0x2804474 Offset: 0x2804474 VA: 0x2804474
	|-Comparer<DFNode>.CreateComparer
	|
	|-RVA: 0x2804B08 Offset: 0x2804B08 VA: 0x2804B08
	|-Comparer<HalfEdgeMesh.Face>.CreateComparer
	|
	|-RVA: 0x2805160 Offset: 0x2805160 VA: 0x2805160
	|-Comparer<HalfEdgeMesh.HalfEdge>.CreateComparer
	|
	|-RVA: 0x28057F4 Offset: 0x28057F4 VA: 0x28057F4
	|-Comparer<HalfEdgeMesh.Vertex>.CreateComparer
	|
	|-RVA: 0x2805E88 Offset: 0x2805E88 VA: 0x2805E88
	|-Comparer<StructuralConstraint>.CreateComparer
	|
	|-RVA: 0x28064DC Offset: 0x28064DC VA: 0x28064DC
	|-Comparer<PlayerConcernDebug.ClubConcernCount>.CreateComparer
	|
	|-RVA: 0x2806B50 Offset: 0x2806B50 VA: 0x2806B50
	|-Comparer<SQLiteConnection.IndexedColumn>.CreateComparer
	|
	|-RVA: 0x28071A4 Offset: 0x28071A4 VA: 0x28071A4
	|-Comparer<bool>.CreateComparer
	|
	|-RVA: 0x2807808 Offset: 0x2807808 VA: 0x2807808
	|-Comparer<byte>.CreateComparer
	|
	|-RVA: 0x2807E60 Offset: 0x2807E60 VA: 0x2807E60
	|-Comparer<char>.CreateComparer
	|
	|-RVA: 0x28084B8 Offset: 0x28084B8 VA: 0x28084B8
	|-Comparer<DictionaryEntry>.CreateComparer
	|
	|-RVA: 0x2808B0C Offset: 0x2808B0C VA: 0x2808B0C
	|-Comparer<KeyValuePair<DateTime, object>>.CreateComparer
	|
	|-RVA: 0x2809160 Offset: 0x2809160 VA: 0x2809160
	|-Comparer<KeyValuePair<short, object>>.CreateComparer
	|
	|-RVA: 0x28097B4 Offset: 0x28097B4 VA: 0x28097B4
	|-Comparer<KeyValuePair<int, byte>>.CreateComparer
	|
	|-RVA: 0x2809E0C Offset: 0x2809E0C VA: 0x2809E0C
	|-Comparer<KeyValuePair<int, DateTime>>.CreateComparer
	|
	|-RVA: 0x280A460 Offset: 0x280A460 VA: 0x280A460
	|-Comparer<KeyValuePair<int, short>>.CreateComparer
	|
	|-RVA: 0x280AAB8 Offset: 0x280AAB8 VA: 0x280AAB8
	|-Comparer<KeyValuePair<int, int>>.CreateComparer
	|
	|-RVA: 0x280B110 Offset: 0x280B110 VA: 0x280B110
	|-Comparer<KeyValuePair<int, object>>.CreateComparer
	|
	|-RVA: 0x280B764 Offset: 0x280B764 VA: 0x280B764
	|-Comparer<KeyValuePair<int, float>>.CreateComparer
	|
	|-RVA: 0x280BDBC Offset: 0x280BDBC VA: 0x280BDBC
	|-Comparer<KeyValuePair<object, object>>.CreateComparer
	|
	|-RVA: 0x280C410 Offset: 0x280C410 VA: 0x280C410
	|-Comparer<KeyValuePair<object, float>>.CreateComparer
	|
	|-RVA: 0x280CA64 Offset: 0x280CA64 VA: 0x280CA64
	|-Comparer<KeyValuePair<float, int>>.CreateComparer
	|
	|-RVA: 0x280D0BC Offset: 0x280D0BC VA: 0x280D0BC
	|-Comparer<DateTime>.CreateComparer
	|
	|-RVA: 0x280D714 Offset: 0x280D714 VA: 0x280D714
	|-Comparer<DateTimeOffset>.CreateComparer
	|
	|-RVA: 0x280DD68 Offset: 0x280DD68 VA: 0x280DD68
	|-Comparer<Decimal>.CreateComparer
	|
	|-RVA: 0x280E3BC Offset: 0x280E3BC VA: 0x280E3BC
	|-Comparer<double>.CreateComparer
	|
	|-RVA: 0x280EA20 Offset: 0x280EA20 VA: 0x280EA20
	|-Comparer<ZipGenericExtraField>.CreateComparer
	|
	|-RVA: 0x280F074 Offset: 0x280F074 VA: 0x280F074
	|-Comparer<short>.CreateComparer
	|
	|-RVA: 0x280F6CC Offset: 0x280F6CC VA: 0x280F6CC
	|-Comparer<int>.CreateComparer
	|
	|-RVA: 0x280FD24 Offset: 0x280FD24 VA: 0x280FD24
	|-Comparer<Int32Enum>.CreateComparer
	|
	|-RVA: 0x281037C Offset: 0x281037C VA: 0x281037C
	|-Comparer<long>.CreateComparer
	|
	|-RVA: 0x28109D4 Offset: 0x28109D4 VA: 0x28109D4
	|-Comparer<IntPtr>.CreateComparer
	|
	|-RVA: 0x281102C Offset: 0x281102C VA: 0x281102C
	|-Comparer<InterpretedFrameInfo>.CreateComparer
	|
	|-RVA: 0x2811680 Offset: 0x2811680 VA: 0x2811680
	|-Comparer<object>.CreateComparer
	|
	|-RVA: 0x2811CC8 Offset: 0x2811CC8 VA: 0x2811CC8
	|-Comparer<sbyte>.CreateComparer
	|
	|-RVA: 0x2812320 Offset: 0x2812320 VA: 0x2812320
	|-Comparer<float>.CreateComparer
	|
	|-RVA: 0x2812984 Offset: 0x2812984 VA: 0x2812984
	|-Comparer<TimeSpan>.CreateComparer
	|
	|-RVA: 0x2812FDC Offset: 0x2812FDC VA: 0x2812FDC
	|-Comparer<ushort>.CreateComparer
	|
	|-RVA: 0x2813634 Offset: 0x2813634 VA: 0x2813634
	|-Comparer<uint>.CreateComparer
	|
	|-RVA: 0x2813C8C Offset: 0x2813C8C VA: 0x2813C8C
	|-Comparer<ulong>.CreateComparer
	|
	|-RVA: 0x28142E4 Offset: 0x28142E4 VA: 0x28142E4
	|-Comparer<ValueTuple<int, object>>.CreateComparer
	|
	|-RVA: 0x2814938 Offset: 0x2814938 VA: 0x2814938
	|-Comparer<ValueTuple<object, int>>.CreateComparer
	|
	|-RVA: 0x2814F8C Offset: 0x2814F8C VA: 0x2814F8C
	|-Comparer<ValueTuple<object, ValueTuple<object, int>>>.CreateComparer
	|
	|-RVA: 0x2815620 Offset: 0x2815620 VA: 0x2815620
	|-Comparer<RangePositionInfo>.CreateComparer
	|
	|-RVA: 0x2815C74 Offset: 0x2815C74 VA: 0x2815C74
	|-Comparer<XmlSchemaObjectTable.XmlSchemaObjectEntry>.CreateComparer
	|
	|-RVA: 0x28162C8 Offset: 0x28162C8 VA: 0x28162C8
	|-Comparer<TexturePacker.SpriteData>.CreateComparer
	|
	|-RVA: 0x281695C Offset: 0x281695C VA: 0x281695C
	|-Comparer<Settings.NotificationProfile>.CreateComparer
	|
	|-RVA: 0x2816FF0 Offset: 0x2816FF0 VA: 0x2816FF0
	|-Comparer<AnimatorClipInfo>.CreateComparer
	|
	|-RVA: 0x2817648 Offset: 0x2817648 VA: 0x2817648
	|-Comparer<BeforeRenderHelper.OrderBlock>.CreateComparer
	|
	|-RVA: 0x2817C9C Offset: 0x2817C9C VA: 0x2817C9C
	|-Comparer<Color32>.CreateComparer
	|
	|-RVA: 0x28182F4 Offset: 0x28182F4 VA: 0x28182F4
	|-Comparer<Color>.CreateComparer
	|
	|-RVA: 0x2818978 Offset: 0x2818978 VA: 0x2818978
	|-Comparer<RaycastResult>.CreateComparer
	|
	|-RVA: 0x281900C Offset: 0x281900C VA: 0x281900C
	|-Comparer<RenderGraphMutableResource>.CreateComparer
	|
	|-RVA: 0x2819668 Offset: 0x2819668 VA: 0x2819668
	|-Comparer<RenderGraphResource>.CreateComparer
	|
	|-RVA: 0x2819CC0 Offset: 0x2819CC0 VA: 0x2819CC0
	|-Comparer<ContourVertex>.CreateComparer
	|
	|-RVA: 0x281A354 Offset: 0x281A354 VA: 0x281A354
	|-Comparer<ShadowUtility.Edge>.CreateComparer
	|
	|-RVA: 0x1BC69FC Offset: 0x1BC69FC VA: 0x1BC69FC
	|-Comparer<GradientAlphaKey>.CreateComparer
	|
	|-RVA: 0x1BC7064 Offset: 0x1BC7064 VA: 0x1BC7064
	|-Comparer<GradientColorKey>.CreateComparer
	|
	|-RVA: 0x1BC76F8 Offset: 0x1BC76F8 VA: 0x1BC76F8
	|-Comparer<Matrix4x4>.CreateComparer
	|
	|-RVA: 0x1BC7D8C Offset: 0x1BC7D8C VA: 0x1BC7D8C
	|-Comparer<Playable>.CreateComparer
	|
	|-RVA: 0x1BC83E0 Offset: 0x1BC83E0 VA: 0x1BC83E0
	|-Comparer<PlayableBinding>.CreateComparer
	|
	|-RVA: 0x1BC8A54 Offset: 0x1BC8A54 VA: 0x1BC8A54
	|-Comparer<Quaternion>.CreateComparer
	|
	|-RVA: 0x1BC90D8 Offset: 0x1BC90D8 VA: 0x1BC90D8
	|-Comparer<RaycastHit2D>.CreateComparer
	|
	|-RVA: 0x1BC976C Offset: 0x1BC976C VA: 0x1BC976C
	|-Comparer<RaycastHit>.CreateComparer
	|
	|-RVA: 0x1BC9E04 Offset: 0x1BC9E04 VA: 0x1BC9E04
	|-Comparer<ShaderTagId>.CreateComparer
	|
	|-RVA: 0x1BCA45C Offset: 0x1BCA45C VA: 0x1BCA45C
	|-Comparer<GlyphRect>.CreateComparer
	|
	|-RVA: 0x1BCAAB0 Offset: 0x1BCAAB0 VA: 0x1BCAAB0
	|-Comparer<AnimationOutputWeightProcessor.WeightInfo>.CreateComparer
	|
	|-RVA: 0x1BCB144 Offset: 0x1BCB144 VA: 0x1BCB144
	|-Comparer<IntervalTreeNode>.CreateComparer
	|
	|-RVA: 0x1BCB7D8 Offset: 0x1BCB7D8 VA: 0x1BCB7D8
	|-Comparer<IntervalTree.Entry<object>>.CreateComparer
	|
	|-RVA: 0x1BCBE6C Offset: 0x1BCBE6C VA: 0x1BCBE6C
	|-Comparer<TimeNotificationBehaviour.NotificationEntry>.CreateComparer
	|
	|-RVA: 0x1BCC500 Offset: 0x1BCC500 VA: 0x1BCC500
	|-Comparer<UICharInfo>.CreateComparer
	|
	|-RVA: 0x1BCCB80 Offset: 0x1BCCB80 VA: 0x1BCCB80
	|-Comparer<UILineInfo>.CreateComparer
	|
	|-RVA: 0x1BCD1D4 Offset: 0x1BCD1D4 VA: 0x1BCD1D4
	|-Comparer<UIVertex>.CreateComparer
	|
	|-RVA: 0x1BCD868 Offset: 0x1BCD868 VA: 0x1BCD868
	|-Comparer<UnitySynchronizationContext.WorkRequest>.CreateComparer
	|
	|-RVA: 0x1BCDEFC Offset: 0x1BCDEFC VA: 0x1BCDEFC
	|-Comparer<Vector2>.CreateComparer
	|
	|-RVA: 0x1BCE564 Offset: 0x1BCE564 VA: 0x1BCE564
	|-Comparer<Vector3>.CreateComparer
	|
	|-RVA: 0x1BCEBE4 Offset: 0x1BCEBE4 VA: 0x1BCEBE4
	|-Comparer<Vector4>.CreateComparer
	|
	|-RVA: 0x1BCF268 Offset: 0x1BCF268 VA: 0x1BCF268
	|-Comparer<paragraph>.CreateComparer
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public abstract int Compare(T x, T y);
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-Comparer<object>.Compare
	*/

	// RVA: -1 Offset: -1 Slot: 4
	private int System.Collections.IComparer.Compare(object x, object y) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27FE144 Offset: 0x27FE144 VA: 0x27FE144
	|-Comparer<BidStackData>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x27FE7D4 Offset: 0x27FE7D4 VA: 0x27FE7D4
	|-Comparer<ButtonInfo>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x27FEE28 Offset: 0x27FEE28 VA: 0x27FEE28
	|-Comparer<CandleChartData.CandleValue>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x27FF4B8 Offset: 0x27FF4B8 VA: 0x27FF4B8
	|-Comparer<DoubleVector2>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x27FFB20 Offset: 0x27FFB20 VA: 0x27FFB20
	|-Comparer<DoubleVector3>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x28001A0 Offset: 0x28001A0 VA: 0x28001A0
	|-Comparer<MixedSeriesGenericValue>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x2800834 Offset: 0x2800834 VA: 0x2800834
	|-Comparer<ChosenLeague.ClubValue>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x2800E8C Offset: 0x2800E8C VA: 0x2800E8C
	|-Comparer<CameraState.CustomBlendable>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x28014E0 Offset: 0x28014E0 VA: 0x28014E0
	|-Comparer<CinemachineClearShot.Pair>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x2801B38 Offset: 0x2801B38 VA: 0x2801B38
	|-Comparer<CinemachineStateDrivenCamera.HashPair>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x2802190 Offset: 0x2802190 VA: 0x2802190
	|-Comparer<CupTeamsInfo>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x28027FC Offset: 0x28027FC VA: 0x28027FC
	|-Comparer<GifImageDesc>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x2802E8C Offset: 0x2802E8C VA: 0x2802E8C
	|-Comparer<LeagueWeekNumInfo>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x28034E4 Offset: 0x28034E4 VA: 0x28034E4
	|-Comparer<JsonPosition>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x2803B78 Offset: 0x2803B78 VA: 0x2803B78
	|-Comparer<StructMultiKey<object, object>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x28041CC Offset: 0x28041CC VA: 0x28041CC
	|-Comparer<BIHNode>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x2804860 Offset: 0x2804860 VA: 0x2804860
	|-Comparer<DFNode>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x2804EF4 Offset: 0x2804EF4 VA: 0x2804EF4
	|-Comparer<HalfEdgeMesh.Face>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x280554C Offset: 0x280554C VA: 0x280554C
	|-Comparer<HalfEdgeMesh.HalfEdge>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x2805BE0 Offset: 0x2805BE0 VA: 0x2805BE0
	|-Comparer<HalfEdgeMesh.Vertex>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x2806274 Offset: 0x2806274 VA: 0x2806274
	|-Comparer<StructuralConstraint>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x28068C8 Offset: 0x28068C8 VA: 0x28068C8
	|-Comparer<PlayerConcernDebug.ClubConcernCount>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x2806F3C Offset: 0x2806F3C VA: 0x2806F3C
	|-Comparer<SQLiteConnection.IndexedColumn>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x2807590 Offset: 0x2807590 VA: 0x2807590
	|-Comparer<bool>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x2807BF4 Offset: 0x2807BF4 VA: 0x2807BF4
	|-Comparer<byte>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x280824C Offset: 0x280824C VA: 0x280824C
	|-Comparer<char>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x28088A4 Offset: 0x28088A4 VA: 0x28088A4
	|-Comparer<DictionaryEntry>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x2808EF8 Offset: 0x2808EF8 VA: 0x2808EF8
	|-Comparer<KeyValuePair<DateTime, object>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x280954C Offset: 0x280954C VA: 0x280954C
	|-Comparer<KeyValuePair<short, object>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x2809BA0 Offset: 0x2809BA0 VA: 0x2809BA0
	|-Comparer<KeyValuePair<int, byte>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x280A1F8 Offset: 0x280A1F8 VA: 0x280A1F8
	|-Comparer<KeyValuePair<int, DateTime>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x280A84C Offset: 0x280A84C VA: 0x280A84C
	|-Comparer<KeyValuePair<int, short>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x280AEA4 Offset: 0x280AEA4 VA: 0x280AEA4
	|-Comparer<KeyValuePair<int, int>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x280B4FC Offset: 0x280B4FC VA: 0x280B4FC
	|-Comparer<KeyValuePair<int, object>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x280BB50 Offset: 0x280BB50 VA: 0x280BB50
	|-Comparer<KeyValuePair<int, float>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x280C1A8 Offset: 0x280C1A8 VA: 0x280C1A8
	|-Comparer<KeyValuePair<object, object>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x280C7FC Offset: 0x280C7FC VA: 0x280C7FC
	|-Comparer<KeyValuePair<object, float>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x280CE50 Offset: 0x280CE50 VA: 0x280CE50
	|-Comparer<KeyValuePair<float, int>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x280D4A8 Offset: 0x280D4A8 VA: 0x280D4A8
	|-Comparer<DateTime>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x280DB00 Offset: 0x280DB00 VA: 0x280DB00
	|-Comparer<DateTimeOffset>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x280E154 Offset: 0x280E154 VA: 0x280E154
	|-Comparer<Decimal>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x280E7A8 Offset: 0x280E7A8 VA: 0x280E7A8
	|-Comparer<double>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x280EE0C Offset: 0x280EE0C VA: 0x280EE0C
	|-Comparer<ZipGenericExtraField>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x280F460 Offset: 0x280F460 VA: 0x280F460
	|-Comparer<short>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x280FAB8 Offset: 0x280FAB8 VA: 0x280FAB8
	|-Comparer<int>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x2810110 Offset: 0x2810110 VA: 0x2810110
	|-Comparer<Int32Enum>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x2810768 Offset: 0x2810768 VA: 0x2810768
	|-Comparer<long>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x2810DC0 Offset: 0x2810DC0 VA: 0x2810DC0
	|-Comparer<IntPtr>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x2811418 Offset: 0x2811418 VA: 0x2811418
	|-Comparer<InterpretedFrameInfo>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x2811A6C Offset: 0x2811A6C VA: 0x2811A6C
	|-Comparer<object>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x28120B4 Offset: 0x28120B4 VA: 0x28120B4
	|-Comparer<sbyte>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x281270C Offset: 0x281270C VA: 0x281270C
	|-Comparer<float>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x2812D70 Offset: 0x2812D70 VA: 0x2812D70
	|-Comparer<TimeSpan>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x28133C8 Offset: 0x28133C8 VA: 0x28133C8
	|-Comparer<ushort>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x2813A20 Offset: 0x2813A20 VA: 0x2813A20
	|-Comparer<uint>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x2814078 Offset: 0x2814078 VA: 0x2814078
	|-Comparer<ulong>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x28146D0 Offset: 0x28146D0 VA: 0x28146D0
	|-Comparer<ValueTuple<int, object>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x2814D24 Offset: 0x2814D24 VA: 0x2814D24
	|-Comparer<ValueTuple<object, int>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x2815378 Offset: 0x2815378 VA: 0x2815378
	|-Comparer<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x2815A0C Offset: 0x2815A0C VA: 0x2815A0C
	|-Comparer<RangePositionInfo>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x2816060 Offset: 0x2816060 VA: 0x2816060
	|-Comparer<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x28166B4 Offset: 0x28166B4 VA: 0x28166B4
	|-Comparer<TexturePacker.SpriteData>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x2816D48 Offset: 0x2816D48 VA: 0x2816D48
	|-Comparer<Settings.NotificationProfile>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x28173DC Offset: 0x28173DC VA: 0x28173DC
	|-Comparer<AnimatorClipInfo>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x2817A34 Offset: 0x2817A34 VA: 0x2817A34
	|-Comparer<BeforeRenderHelper.OrderBlock>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x2818088 Offset: 0x2818088 VA: 0x2818088
	|-Comparer<Color32>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x28186E0 Offset: 0x28186E0 VA: 0x28186E0
	|-Comparer<Color>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x2818D64 Offset: 0x2818D64 VA: 0x2818D64
	|-Comparer<RaycastResult>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x28193F8 Offset: 0x28193F8 VA: 0x28193F8
	|-Comparer<RenderGraphMutableResource>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x2819A54 Offset: 0x2819A54 VA: 0x2819A54
	|-Comparer<RenderGraphResource>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x281A0AC Offset: 0x281A0AC VA: 0x281A0AC
	|-Comparer<ContourVertex>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x281A740 Offset: 0x281A740 VA: 0x281A740
	|-Comparer<ShadowUtility.Edge>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x1BC6DE8 Offset: 0x1BC6DE8 VA: 0x1BC6DE8
	|-Comparer<GradientAlphaKey>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x1BC7450 Offset: 0x1BC7450 VA: 0x1BC7450
	|-Comparer<GradientColorKey>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x1BC7AE4 Offset: 0x1BC7AE4 VA: 0x1BC7AE4
	|-Comparer<Matrix4x4>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x1BC8178 Offset: 0x1BC8178 VA: 0x1BC8178
	|-Comparer<Playable>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x1BC87CC Offset: 0x1BC87CC VA: 0x1BC87CC
	|-Comparer<PlayableBinding>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x1BC8E40 Offset: 0x1BC8E40 VA: 0x1BC8E40
	|-Comparer<Quaternion>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x1BC94C4 Offset: 0x1BC94C4 VA: 0x1BC94C4
	|-Comparer<RaycastHit2D>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x1BC9B58 Offset: 0x1BC9B58 VA: 0x1BC9B58
	|-Comparer<RaycastHit>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x1BCA1F0 Offset: 0x1BCA1F0 VA: 0x1BCA1F0
	|-Comparer<ShaderTagId>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x1BCA848 Offset: 0x1BCA848 VA: 0x1BCA848
	|-Comparer<GlyphRect>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x1BCAE9C Offset: 0x1BCAE9C VA: 0x1BCAE9C
	|-Comparer<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x1BCB530 Offset: 0x1BCB530 VA: 0x1BCB530
	|-Comparer<IntervalTreeNode>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x1BCBBC4 Offset: 0x1BCBBC4 VA: 0x1BCBBC4
	|-Comparer<IntervalTree.Entry<object>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x1BCC258 Offset: 0x1BCC258 VA: 0x1BCC258
	|-Comparer<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x1BCC8EC Offset: 0x1BCC8EC VA: 0x1BCC8EC
	|-Comparer<UICharInfo>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x1BCCF6C Offset: 0x1BCCF6C VA: 0x1BCCF6C
	|-Comparer<UILineInfo>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x1BCD5C0 Offset: 0x1BCD5C0 VA: 0x1BCD5C0
	|-Comparer<UIVertex>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x1BCDC54 Offset: 0x1BCDC54 VA: 0x1BCDC54
	|-Comparer<UnitySynchronizationContext.WorkRequest>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x1BCE2E8 Offset: 0x1BCE2E8 VA: 0x1BCE2E8
	|-Comparer<Vector2>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x1BCE950 Offset: 0x1BCE950 VA: 0x1BCE950
	|-Comparer<Vector3>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x1BCEFD0 Offset: 0x1BCEFD0 VA: 0x1BCEFD0
	|-Comparer<Vector4>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x1BCF654 Offset: 0x1BCF654 VA: 0x1BCF654
	|-Comparer<paragraph>.System.Collections.IComparer.Compare
	*/

	// RVA: -1 Offset: -1
	protected void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27FE2EC Offset: 0x27FE2EC VA: 0x27FE2EC
	|-Comparer<BidStackData>..ctor
	|
	|-RVA: 0x27FE940 Offset: 0x27FE940 VA: 0x27FE940
	|-Comparer<ButtonInfo>..ctor
	|
	|-RVA: 0x27FEFD0 Offset: 0x27FEFD0 VA: 0x27FEFD0
	|-Comparer<CandleChartData.CandleValue>..ctor
	|
	|-RVA: 0x27FF638 Offset: 0x27FF638 VA: 0x27FF638
	|-Comparer<DoubleVector2>..ctor
	|
	|-RVA: 0x27FFCB8 Offset: 0x27FFCB8 VA: 0x27FFCB8
	|-Comparer<DoubleVector3>..ctor
	|
	|-RVA: 0x280034C Offset: 0x280034C VA: 0x280034C
	|-Comparer<MixedSeriesGenericValue>..ctor
	|
	|-RVA: 0x28009A4 Offset: 0x28009A4 VA: 0x28009A4
	|-Comparer<ChosenLeague.ClubValue>..ctor
	|
	|-RVA: 0x2800FF8 Offset: 0x2800FF8 VA: 0x2800FF8
	|-Comparer<CameraState.CustomBlendable>..ctor
	|
	|-RVA: 0x2801650 Offset: 0x2801650 VA: 0x2801650
	|-Comparer<CinemachineClearShot.Pair>..ctor
	|
	|-RVA: 0x2801CA8 Offset: 0x2801CA8 VA: 0x2801CA8
	|-Comparer<CinemachineStateDrivenCamera.HashPair>..ctor
	|
	|-RVA: 0x2802314 Offset: 0x2802314 VA: 0x2802314
	|-Comparer<CupTeamsInfo>..ctor
	|
	|-RVA: 0x28029A4 Offset: 0x28029A4 VA: 0x28029A4
	|-Comparer<GifImageDesc>..ctor
	|
	|-RVA: 0x2802FFC Offset: 0x2802FFC VA: 0x2802FFC
	|-Comparer<LeagueWeekNumInfo>..ctor
	|
	|-RVA: 0x2803690 Offset: 0x2803690 VA: 0x2803690
	|-Comparer<JsonPosition>..ctor
	|
	|-RVA: 0x2803CE4 Offset: 0x2803CE4 VA: 0x2803CE4
	|-Comparer<StructMultiKey<object, object>>..ctor
	|
	|-RVA: 0x2804378 Offset: 0x2804378 VA: 0x2804378
	|-Comparer<BIHNode>..ctor
	|
	|-RVA: 0x2804A0C Offset: 0x2804A0C VA: 0x2804A0C
	|-Comparer<DFNode>..ctor
	|
	|-RVA: 0x2805064 Offset: 0x2805064 VA: 0x2805064
	|-Comparer<HalfEdgeMesh.Face>..ctor
	|
	|-RVA: 0x28056F8 Offset: 0x28056F8 VA: 0x28056F8
	|-Comparer<HalfEdgeMesh.HalfEdge>..ctor
	|
	|-RVA: 0x2805D8C Offset: 0x2805D8C VA: 0x2805D8C
	|-Comparer<HalfEdgeMesh.Vertex>..ctor
	|
	|-RVA: 0x28063E0 Offset: 0x28063E0 VA: 0x28063E0
	|-Comparer<StructuralConstraint>..ctor
	|
	|-RVA: 0x2806A54 Offset: 0x2806A54 VA: 0x2806A54
	|-Comparer<PlayerConcernDebug.ClubConcernCount>..ctor
	|
	|-RVA: 0x28070A8 Offset: 0x28070A8 VA: 0x28070A8
	|-Comparer<SQLiteConnection.IndexedColumn>..ctor
	|
	|-RVA: 0x280770C Offset: 0x280770C VA: 0x280770C
	|-Comparer<bool>..ctor
	|
	|-RVA: 0x2807D64 Offset: 0x2807D64 VA: 0x2807D64
	|-Comparer<byte>..ctor
	|
	|-RVA: 0x28083BC Offset: 0x28083BC VA: 0x28083BC
	|-Comparer<char>..ctor
	|
	|-RVA: 0x2808A10 Offset: 0x2808A10 VA: 0x2808A10
	|-Comparer<DictionaryEntry>..ctor
	|
	|-RVA: 0x2809064 Offset: 0x2809064 VA: 0x2809064
	|-Comparer<KeyValuePair<DateTime, object>>..ctor
	|
	|-RVA: 0x28096B8 Offset: 0x28096B8 VA: 0x28096B8
	|-Comparer<KeyValuePair<short, object>>..ctor
	|
	|-RVA: 0x2809D10 Offset: 0x2809D10 VA: 0x2809D10
	|-Comparer<KeyValuePair<int, byte>>..ctor
	|
	|-RVA: 0x280A364 Offset: 0x280A364 VA: 0x280A364
	|-Comparer<KeyValuePair<int, DateTime>>..ctor
	|
	|-RVA: 0x280A9BC Offset: 0x280A9BC VA: 0x280A9BC
	|-Comparer<KeyValuePair<int, short>>..ctor
	|
	|-RVA: 0x280B014 Offset: 0x280B014 VA: 0x280B014
	|-Comparer<KeyValuePair<int, int>>..ctor
	|
	|-RVA: 0x280B668 Offset: 0x280B668 VA: 0x280B668
	|-Comparer<KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0x280BCC0 Offset: 0x280BCC0 VA: 0x280BCC0
	|-Comparer<KeyValuePair<int, float>>..ctor
	|
	|-RVA: 0x280C314 Offset: 0x280C314 VA: 0x280C314
	|-Comparer<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x280C968 Offset: 0x280C968 VA: 0x280C968
	|-Comparer<KeyValuePair<object, float>>..ctor
	|
	|-RVA: 0x280CFC0 Offset: 0x280CFC0 VA: 0x280CFC0
	|-Comparer<KeyValuePair<float, int>>..ctor
	|
	|-RVA: 0x280D618 Offset: 0x280D618 VA: 0x280D618
	|-Comparer<DateTime>..ctor
	|
	|-RVA: 0x280DC6C Offset: 0x280DC6C VA: 0x280DC6C
	|-Comparer<DateTimeOffset>..ctor
	|
	|-RVA: 0x280E2C0 Offset: 0x280E2C0 VA: 0x280E2C0
	|-Comparer<Decimal>..ctor
	|
	|-RVA: 0x280E924 Offset: 0x280E924 VA: 0x280E924
	|-Comparer<double>..ctor
	|
	|-RVA: 0x280EF78 Offset: 0x280EF78 VA: 0x280EF78
	|-Comparer<ZipGenericExtraField>..ctor
	|
	|-RVA: 0x280F5D0 Offset: 0x280F5D0 VA: 0x280F5D0
	|-Comparer<short>..ctor
	|
	|-RVA: 0x280FC28 Offset: 0x280FC28 VA: 0x280FC28
	|-Comparer<int>..ctor
	|
	|-RVA: 0x2810280 Offset: 0x2810280 VA: 0x2810280
	|-Comparer<Int32Enum>..ctor
	|
	|-RVA: 0x28108D8 Offset: 0x28108D8 VA: 0x28108D8
	|-Comparer<long>..ctor
	|
	|-RVA: 0x2810F30 Offset: 0x2810F30 VA: 0x2810F30
	|-Comparer<IntPtr>..ctor
	|
	|-RVA: 0x2811584 Offset: 0x2811584 VA: 0x2811584
	|-Comparer<InterpretedFrameInfo>..ctor
	|
	|-RVA: 0x2811BCC Offset: 0x2811BCC VA: 0x2811BCC
	|-Comparer<object>..ctor
	|
	|-RVA: 0x2812224 Offset: 0x2812224 VA: 0x2812224
	|-Comparer<sbyte>..ctor
	|
	|-RVA: 0x2812888 Offset: 0x2812888 VA: 0x2812888
	|-Comparer<float>..ctor
	|
	|-RVA: 0x2812EE0 Offset: 0x2812EE0 VA: 0x2812EE0
	|-Comparer<TimeSpan>..ctor
	|
	|-RVA: 0x2813538 Offset: 0x2813538 VA: 0x2813538
	|-Comparer<ushort>..ctor
	|
	|-RVA: 0x2813B90 Offset: 0x2813B90 VA: 0x2813B90
	|-Comparer<uint>..ctor
	|
	|-RVA: 0x28141E8 Offset: 0x28141E8 VA: 0x28141E8
	|-Comparer<ulong>..ctor
	|
	|-RVA: 0x281483C Offset: 0x281483C VA: 0x281483C
	|-Comparer<ValueTuple<int, object>>..ctor
	|
	|-RVA: 0x2814E90 Offset: 0x2814E90 VA: 0x2814E90
	|-Comparer<ValueTuple<object, int>>..ctor
	|
	|-RVA: 0x2815524 Offset: 0x2815524 VA: 0x2815524
	|-Comparer<ValueTuple<object, ValueTuple<object, int>>>..ctor
	|
	|-RVA: 0x2815B78 Offset: 0x2815B78 VA: 0x2815B78
	|-Comparer<RangePositionInfo>..ctor
	|
	|-RVA: 0x28161CC Offset: 0x28161CC VA: 0x28161CC
	|-Comparer<XmlSchemaObjectTable.XmlSchemaObjectEntry>..ctor
	|
	|-RVA: 0x2816860 Offset: 0x2816860 VA: 0x2816860
	|-Comparer<TexturePacker.SpriteData>..ctor
	|
	|-RVA: 0x2816EF4 Offset: 0x2816EF4 VA: 0x2816EF4
	|-Comparer<Settings.NotificationProfile>..ctor
	|
	|-RVA: 0x281754C Offset: 0x281754C VA: 0x281754C
	|-Comparer<AnimatorClipInfo>..ctor
	|
	|-RVA: 0x2817BA0 Offset: 0x2817BA0 VA: 0x2817BA0
	|-Comparer<BeforeRenderHelper.OrderBlock>..ctor
	|
	|-RVA: 0x28181F8 Offset: 0x28181F8 VA: 0x28181F8
	|-Comparer<Color32>..ctor
	|
	|-RVA: 0x281887C Offset: 0x281887C VA: 0x281887C
	|-Comparer<Color>..ctor
	|
	|-RVA: 0x2818F10 Offset: 0x2818F10 VA: 0x2818F10
	|-Comparer<RaycastResult>..ctor
	|
	|-RVA: 0x281956C Offset: 0x281956C VA: 0x281956C
	|-Comparer<RenderGraphMutableResource>..ctor
	|
	|-RVA: 0x2819BC4 Offset: 0x2819BC4 VA: 0x2819BC4
	|-Comparer<RenderGraphResource>..ctor
	|
	|-RVA: 0x281A258 Offset: 0x281A258 VA: 0x281A258
	|-Comparer<ContourVertex>..ctor
	|
	|-RVA: 0x281A8EC Offset: 0x281A8EC VA: 0x281A8EC
	|-Comparer<ShadowUtility.Edge>..ctor
	|
	|-RVA: 0x1BC6F68 Offset: 0x1BC6F68 VA: 0x1BC6F68
	|-Comparer<GradientAlphaKey>..ctor
	|
	|-RVA: 0x1BC75FC Offset: 0x1BC75FC VA: 0x1BC75FC
	|-Comparer<GradientColorKey>..ctor
	|
	|-RVA: 0x1BC7C90 Offset: 0x1BC7C90 VA: 0x1BC7C90
	|-Comparer<Matrix4x4>..ctor
	|
	|-RVA: 0x1BC82E4 Offset: 0x1BC82E4 VA: 0x1BC82E4
	|-Comparer<Playable>..ctor
	|
	|-RVA: 0x1BC8958 Offset: 0x1BC8958 VA: 0x1BC8958
	|-Comparer<PlayableBinding>..ctor
	|
	|-RVA: 0x1BC8FDC Offset: 0x1BC8FDC VA: 0x1BC8FDC
	|-Comparer<Quaternion>..ctor
	|
	|-RVA: 0x1BC9670 Offset: 0x1BC9670 VA: 0x1BC9670
	|-Comparer<RaycastHit2D>..ctor
	|
	|-RVA: 0x1BC9D08 Offset: 0x1BC9D08 VA: 0x1BC9D08
	|-Comparer<RaycastHit>..ctor
	|
	|-RVA: 0x1BCA360 Offset: 0x1BCA360 VA: 0x1BCA360
	|-Comparer<ShaderTagId>..ctor
	|
	|-RVA: 0x1BCA9B4 Offset: 0x1BCA9B4 VA: 0x1BCA9B4
	|-Comparer<GlyphRect>..ctor
	|
	|-RVA: 0x1BCB048 Offset: 0x1BCB048 VA: 0x1BCB048
	|-Comparer<AnimationOutputWeightProcessor.WeightInfo>..ctor
	|
	|-RVA: 0x1BCB6DC Offset: 0x1BCB6DC VA: 0x1BCB6DC
	|-Comparer<IntervalTreeNode>..ctor
	|
	|-RVA: 0x1BCBD70 Offset: 0x1BCBD70 VA: 0x1BCBD70
	|-Comparer<IntervalTree.Entry<object>>..ctor
	|
	|-RVA: 0x1BCC404 Offset: 0x1BCC404 VA: 0x1BCC404
	|-Comparer<TimeNotificationBehaviour.NotificationEntry>..ctor
	|
	|-RVA: 0x1BCCA84 Offset: 0x1BCCA84 VA: 0x1BCCA84
	|-Comparer<UICharInfo>..ctor
	|
	|-RVA: 0x1BCD0D8 Offset: 0x1BCD0D8 VA: 0x1BCD0D8
	|-Comparer<UILineInfo>..ctor
	|
	|-RVA: 0x1BCD76C Offset: 0x1BCD76C VA: 0x1BCD76C
	|-Comparer<UIVertex>..ctor
	|
	|-RVA: 0x1BCDE00 Offset: 0x1BCDE00 VA: 0x1BCDE00
	|-Comparer<UnitySynchronizationContext.WorkRequest>..ctor
	|
	|-RVA: 0x1BCE468 Offset: 0x1BCE468 VA: 0x1BCE468
	|-Comparer<Vector2>..ctor
	|
	|-RVA: 0x1BCEAE8 Offset: 0x1BCEAE8 VA: 0x1BCEAE8
	|-Comparer<Vector3>..ctor
	|
	|-RVA: 0x1BCF16C Offset: 0x1BCF16C VA: 0x1BCF16C
	|-Comparer<Vector4>..ctor
	|
	|-RVA: 0x1BCF800 Offset: 0x1BCF800 VA: 0x1BCF800
	|-Comparer<paragraph>..ctor
	*/
}

// Namespace: System.Collections.Generic
[Serializable]
