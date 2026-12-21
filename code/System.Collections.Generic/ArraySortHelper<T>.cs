// namespace: System.Collections.Generic
// kind: class
// source: dump.cs lines 111397-114810

internal class ArraySortHelper<T> // TypeDefIndex: 1480
{
	// Methods

	// RVA: -1 Offset: -1
	public static void Sort(T[] keys, int index, int length, IComparer<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27A1C60 Offset: 0x27A1C60 VA: 0x27A1C60
	|-ArraySortHelper<BidStackData>.Sort
	|
	|-RVA: 0x27A35DC Offset: 0x27A35DC VA: 0x27A35DC
	|-ArraySortHelper<ButtonInfo>.Sort
	|
	|-RVA: 0x27A4D38 Offset: 0x27A4D38 VA: 0x27A4D38
	|-ArraySortHelper<CandleChartData.CandleValue>.Sort
	|
	|-RVA: 0x27A66B4 Offset: 0x27A66B4 VA: 0x27A66B4
	|-ArraySortHelper<DoubleVector2>.Sort
	|
	|-RVA: 0x27A7DD8 Offset: 0x27A7DD8 VA: 0x27A7DD8
	|-ArraySortHelper<DoubleVector3>.Sort
	|
	|-RVA: 0x27A966C Offset: 0x27A966C VA: 0x27A966C
	|-ArraySortHelper<MixedSeriesGenericValue>.Sort
	|
	|-RVA: 0x27AB084 Offset: 0x27AB084 VA: 0x27AB084
	|-ArraySortHelper<ChosenLeague.ClubValue>.Sort
	|
	|-RVA: 0x27AC6E8 Offset: 0x27AC6E8 VA: 0x27AC6E8
	|-ArraySortHelper<CameraState.CustomBlendable>.Sort
	|
	|-RVA: 0x2A68F40 Offset: 0x2A68F40 VA: 0x2A68F40
	|-ArraySortHelper<CinemachineClearShot.Pair>.Sort
	|
	|-RVA: 0x2A6A5A4 Offset: 0x2A6A5A4 VA: 0x2A6A5A4
	|-ArraySortHelper<CinemachineStateDrivenCamera.HashPair>.Sort
	|
	|-RVA: 0x2A6BC08 Offset: 0x2A6BC08 VA: 0x2A6BC08
	|-ArraySortHelper<CupTeamsInfo>.Sort
	|
	|-RVA: 0x2A6D460 Offset: 0x2A6D460 VA: 0x2A6D460
	|-ArraySortHelper<GifImageDesc>.Sort
	|
	|-RVA: 0x2A6EDDC Offset: 0x2A6EDDC VA: 0x2A6EDDC
	|-ArraySortHelper<LeagueWeekNumInfo>.Sort
	|
	|-RVA: 0x2A70440 Offset: 0x2A70440 VA: 0x2A70440
	|-ArraySortHelper<JsonPosition>.Sort
	|
	|-RVA: 0x2A71DE0 Offset: 0x2A71DE0 VA: 0x2A71DE0
	|-ArraySortHelper<StructMultiKey<object, object>>.Sort
	|
	|-RVA: 0x2A7353C Offset: 0x2A7353C VA: 0x2A7353C
	|-ArraySortHelper<BIHNode>.Sort
	|
	|-RVA: 0x2A74EDC Offset: 0x2A74EDC VA: 0x2A74EDC
	|-ArraySortHelper<DFNode>.Sort
	|
	|-RVA: 0x2A768B4 Offset: 0x2A768B4 VA: 0x2A768B4
	|-ArraySortHelper<HalfEdgeMesh.Face>.Sort
	|
	|-RVA: 0x2A77F18 Offset: 0x2A77F18 VA: 0x2A77F18
	|-ArraySortHelper<HalfEdgeMesh.HalfEdge>.Sort
	|
	|-RVA: 0x2A798B8 Offset: 0x2A798B8 VA: 0x2A798B8
	|-ArraySortHelper<HalfEdgeMesh.Vertex>.Sort
	|
	|-RVA: 0x2A7B258 Offset: 0x2A7B258 VA: 0x2A7B258
	|-ArraySortHelper<StructuralConstraint>.Sort
	|
	|-RVA: 0x2A7C9B4 Offset: 0x2A7C9B4 VA: 0x2A7C9B4
	|-ArraySortHelper<PlayerConcernDebug.ClubConcernCount>.Sort
	|
	|-RVA: 0x2A7E1CC Offset: 0x2A7E1CC VA: 0x2A7E1CC
	|-ArraySortHelper<SQLiteConnection.IndexedColumn>.Sort
	|
	|-RVA: 0x2A7F928 Offset: 0x2A7F928 VA: 0x2A7F928
	|-ArraySortHelper<bool>.Sort
	|
	|-RVA: 0x2A80FD0 Offset: 0x2A80FD0 VA: 0x2A80FD0
	|-ArraySortHelper<byte>.Sort
	|
	|-RVA: 0x2A82634 Offset: 0x2A82634 VA: 0x2A82634
	|-ArraySortHelper<char>.Sort
	|
	|-RVA: 0x2A83C98 Offset: 0x2A83C98 VA: 0x2A83C98
	|-ArraySortHelper<DictionaryEntry>.Sort
	|
	|-RVA: 0x2A853F4 Offset: 0x2A853F4 VA: 0x2A853F4
	|-ArraySortHelper<KeyValuePair<DateTime, object>>.Sort
	|
	|-RVA: 0x2A86B50 Offset: 0x2A86B50 VA: 0x2A86B50
	|-ArraySortHelper<KeyValuePair<short, object>>.Sort
	|
	|-RVA: 0x2AC6F34 Offset: 0x2AC6F34 VA: 0x2AC6F34
	|-ArraySortHelper<KeyValuePair<int, byte>>.Sort
	|
	|-RVA: 0x2AC8598 Offset: 0x2AC8598 VA: 0x2AC8598
	|-ArraySortHelper<KeyValuePair<int, DateTime>>.Sort
	|
	|-RVA: 0x2AC9CF4 Offset: 0x2AC9CF4 VA: 0x2AC9CF4
	|-ArraySortHelper<KeyValuePair<int, short>>.Sort
	|
	|-RVA: 0x2ACB358 Offset: 0x2ACB358 VA: 0x2ACB358
	|-ArraySortHelper<KeyValuePair<int, int>>.Sort
	|
	|-RVA: 0x2ACC9BC Offset: 0x2ACC9BC VA: 0x2ACC9BC
	|-ArraySortHelper<KeyValuePair<int, object>>.Sort
	|
	|-RVA: 0x2ACE118 Offset: 0x2ACE118 VA: 0x2ACE118
	|-ArraySortHelper<KeyValuePair<int, float>>.Sort
	|
	|-RVA: 0x2ACF77C Offset: 0x2ACF77C VA: 0x2ACF77C
	|-ArraySortHelper<KeyValuePair<object, object>>.Sort
	|
	|-RVA: 0x2AD0ED8 Offset: 0x2AD0ED8 VA: 0x2AD0ED8
	|-ArraySortHelper<KeyValuePair<object, float>>.Sort
	|
	|-RVA: 0x2AD2634 Offset: 0x2AD2634 VA: 0x2AD2634
	|-ArraySortHelper<KeyValuePair<float, int>>.Sort
	|
	|-RVA: 0x2AD3C98 Offset: 0x2AD3C98 VA: 0x2AD3C98
	|-ArraySortHelper<DateTime>.Sort
	|
	|-RVA: 0x2AD52FC Offset: 0x2AD52FC VA: 0x2AD52FC
	|-ArraySortHelper<DateTimeOffset>.Sort
	|
	|-RVA: 0x2AD6A58 Offset: 0x2AD6A58 VA: 0x2AD6A58
	|-ArraySortHelper<Decimal>.Sort
	|
	|-RVA: 0x2AD81B4 Offset: 0x2AD81B4 VA: 0x2AD81B4
	|-ArraySortHelper<double>.Sort
	|
	|-RVA: 0x2AD9814 Offset: 0x2AD9814 VA: 0x2AD9814
	|-ArraySortHelper<ZipGenericExtraField>.Sort
	|
	|-RVA: 0x2ADAF70 Offset: 0x2ADAF70 VA: 0x2ADAF70
	|-ArraySortHelper<short>.Sort
	|
	|-RVA: 0x2ADC5D4 Offset: 0x2ADC5D4 VA: 0x2ADC5D4
	|-ArraySortHelper<int>.Sort
	|
	|-RVA: 0x2ADDC38 Offset: 0x2ADDC38 VA: 0x2ADDC38
	|-ArraySortHelper<Int32Enum>.Sort
	|
	|-RVA: 0x2ADF29C Offset: 0x2ADF29C VA: 0x2ADF29C
	|-ArraySortHelper<long>.Sort
	|
	|-RVA: 0x2AE0900 Offset: 0x2AE0900 VA: 0x2AE0900
	|-ArraySortHelper<IntPtr>.Sort
	|
	|-RVA: 0x2AE1F64 Offset: 0x2AE1F64 VA: 0x2AE1F64
	|-ArraySortHelper<InterpretedFrameInfo>.Sort
	|
	|-RVA: 0x2AE36C0 Offset: 0x2AE36C0 VA: 0x2AE36C0
	|-ArraySortHelper<object>.Sort
	|
	|-RVA: 0x2A2C0C0 Offset: 0x2A2C0C0 VA: 0x2A2C0C0
	|-ArraySortHelper<sbyte>.Sort
	|
	|-RVA: 0x2A2D724 Offset: 0x2A2D724 VA: 0x2A2D724
	|-ArraySortHelper<float>.Sort
	|
	|-RVA: 0x2A2ED84 Offset: 0x2A2ED84 VA: 0x2A2ED84
	|-ArraySortHelper<TimeSpan>.Sort
	|
	|-RVA: 0x2A303E8 Offset: 0x2A303E8 VA: 0x2A303E8
	|-ArraySortHelper<ushort>.Sort
	|
	|-RVA: 0x2A31A4C Offset: 0x2A31A4C VA: 0x2A31A4C
	|-ArraySortHelper<uint>.Sort
	|
	|-RVA: 0x2A330B0 Offset: 0x2A330B0 VA: 0x2A330B0
	|-ArraySortHelper<ulong>.Sort
	|
	|-RVA: 0x2A34714 Offset: 0x2A34714 VA: 0x2A34714
	|-ArraySortHelper<ValueTuple<int, object>>.Sort
	|
	|-RVA: 0x2A35E70 Offset: 0x2A35E70 VA: 0x2A35E70
	|-ArraySortHelper<ValueTuple<object, ValueTuple<object, int>>>.Sort
	|
	|-RVA: 0x2A37810 Offset: 0x2A37810 VA: 0x2A37810
	|-ArraySortHelper<RangePositionInfo>.Sort
	|
	|-RVA: 0x2A38F6C Offset: 0x2A38F6C VA: 0x2A38F6C
	|-ArraySortHelper<XmlSchemaObjectTable.XmlSchemaObjectEntry>.Sort
	|
	|-RVA: 0x2A3A6C8 Offset: 0x2A3A6C8 VA: 0x2A3A6C8
	|-ArraySortHelper<TexturePacker.SpriteData>.Sort
	|
	|-RVA: 0x2A3C0A0 Offset: 0x2A3C0A0 VA: 0x2A3C0A0
	|-ArraySortHelper<Settings.NotificationProfile>.Sort
	|
	|-RVA: 0x2A3DAC8 Offset: 0x2A3DAC8 VA: 0x2A3DAC8
	|-ArraySortHelper<AnimatorClipInfo>.Sort
	|
	|-RVA: 0x2A3F12C Offset: 0x2A3F12C VA: 0x2A3F12C
	|-ArraySortHelper<BeforeRenderHelper.OrderBlock>.Sort
	|
	|-RVA: 0x2A40888 Offset: 0x2A40888 VA: 0x2A40888
	|-ArraySortHelper<Color32>.Sort
	|
	|-RVA: 0x2A41EF0 Offset: 0x2A41EF0 VA: 0x2A41EF0
	|-ArraySortHelper<Color>.Sort
	|
	|-RVA: 0x2A43734 Offset: 0x2A43734 VA: 0x2A43734
	|-ArraySortHelper<RaycastResult>.Sort
	|
	|-RVA: 0x2A4514C Offset: 0x2A4514C VA: 0x2A4514C
	|-ArraySortHelper<RenderGraphMutableResource>.Sort
	|
	|-RVA: 0x2A46A28 Offset: 0x2A46A28 VA: 0x2A46A28
	|-ArraySortHelper<RenderGraphResource>.Sort
	|
	|-RVA: 0x2A4808C Offset: 0x2A4808C VA: 0x2A4808C
	|-ArraySortHelper<ContourVertex>.Sort
	|
	|-RVA: 0x2A49A2C Offset: 0x2A49A2C VA: 0x2A49A2C
	|-ArraySortHelper<ShadowUtility.Edge>.Sort
	|
	|-RVA: 0x2A0BA88 Offset: 0x2A0BA88 VA: 0x2A0BA88
	|-ArraySortHelper<GradientAlphaKey>.Sort
	|
	|-RVA: 0x2A0D1AC Offset: 0x2A0D1AC VA: 0x2A0D1AC
	|-ArraySortHelper<GradientColorKey>.Sort
	|
	|-RVA: 0x2A0EB4C Offset: 0x2A0EB4C VA: 0x2A0EB4C
	|-ArraySortHelper<Matrix4x4>.Sort
	|
	|-RVA: 0x2A10524 Offset: 0x2A10524 VA: 0x2A10524
	|-ArraySortHelper<Playable>.Sort
	|
	|-RVA: 0x2A11C80 Offset: 0x2A11C80 VA: 0x2A11C80
	|-ArraySortHelper<PlayableBinding>.Sort
	|
	|-RVA: 0x2A13498 Offset: 0x2A13498 VA: 0x2A13498
	|-ArraySortHelper<Quaternion>.Sort
	|
	|-RVA: 0x2A14CDC Offset: 0x2A14CDC VA: 0x2A14CDC
	|-ArraySortHelper<RaycastHit2D>.Sort
	|
	|-RVA: 0x2A1669C Offset: 0x2A1669C VA: 0x2A1669C
	|-ArraySortHelper<RaycastHit>.Sort
	|
	|-RVA: 0x2A180B8 Offset: 0x2A180B8 VA: 0x2A180B8
	|-ArraySortHelper<ShaderTagId>.Sort
	|
	|-RVA: 0x2A19720 Offset: 0x2A19720 VA: 0x2A19720
	|-ArraySortHelper<GlyphRect>.Sort
	|
	|-RVA: 0x2A1AE7C Offset: 0x2A1AE7C VA: 0x2A1AE7C
	|-ArraySortHelper<AnimationOutputWeightProcessor.WeightInfo>.Sort
	|
	|-RVA: 0x2A1C83C Offset: 0x2A1C83C VA: 0x2A1C83C
	|-ArraySortHelper<IntervalTreeNode>.Sort
	|
	|-RVA: 0x2A1E1DC Offset: 0x2A1E1DC VA: 0x2A1E1DC
	|-ArraySortHelper<IntervalTree.Entry<object>>.Sort
	|
	|-RVA: 0x2A1FB7C Offset: 0x2A1FB7C VA: 0x2A1FB7C
	|-ArraySortHelper<TimeNotificationBehaviour.NotificationEntry>.Sort
	|
	|-RVA: 0x2A2151C Offset: 0x2A2151C VA: 0x2A2151C
	|-ArraySortHelper<UICharInfo>.Sort
	|
	|-RVA: 0x2A22DB0 Offset: 0x2A22DB0 VA: 0x2A22DB0
	|-ArraySortHelper<UILineInfo>.Sort
	|
	|-RVA: 0x2A2450C Offset: 0x2A2450C VA: 0x2A2450C
	|-ArraySortHelper<UIVertex>.Sort
	|
	|-RVA: 0x2A25F24 Offset: 0x2A25F24 VA: 0x2A25F24
	|-ArraySortHelper<UnitySynchronizationContext.WorkRequest>.Sort
	|
	|-RVA: 0x2A278C4 Offset: 0x2A278C4 VA: 0x2A278C4
	|-ArraySortHelper<Vector2>.Sort
	|
	|-RVA: 0x2A28FE8 Offset: 0x2A28FE8 VA: 0x2A28FE8
	|-ArraySortHelper<Vector3>.Sort
	|
	|-RVA: 0x2A2A87C Offset: 0x2A2A87C VA: 0x2A2A87C
	|-ArraySortHelper<Vector4>.Sort
	|
	|-RVA: 0x27F9754 Offset: 0x27F9754 VA: 0x27F9754
	|-ArraySortHelper<paragraph>.Sort
	*/

	// RVA: -1 Offset: -1
	public static int BinarySearch(T[] array, int index, int length, T value, IComparer<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27A1F80 Offset: 0x27A1F80 VA: 0x27A1F80
	|-ArraySortHelper<BidStackData>.BinarySearch
	|
	|-RVA: 0x27A38FC Offset: 0x27A38FC VA: 0x27A38FC
	|-ArraySortHelper<ButtonInfo>.BinarySearch
	|
	|-RVA: 0x27A5058 Offset: 0x27A5058 VA: 0x27A5058
	|-ArraySortHelper<CandleChartData.CandleValue>.BinarySearch
	|
	|-RVA: 0x27A69D4 Offset: 0x27A69D4 VA: 0x27A69D4
	|-ArraySortHelper<DoubleVector2>.BinarySearch
	|
	|-RVA: 0x27A80F8 Offset: 0x27A80F8 VA: 0x27A80F8
	|-ArraySortHelper<DoubleVector3>.BinarySearch
	|
	|-RVA: 0x27A998C Offset: 0x27A998C VA: 0x27A998C
	|-ArraySortHelper<MixedSeriesGenericValue>.BinarySearch
	|
	|-RVA: 0x27AB3A4 Offset: 0x27AB3A4 VA: 0x27AB3A4
	|-ArraySortHelper<ChosenLeague.ClubValue>.BinarySearch
	|
	|-RVA: 0x27ACA08 Offset: 0x27ACA08 VA: 0x27ACA08
	|-ArraySortHelper<CameraState.CustomBlendable>.BinarySearch
	|
	|-RVA: 0x2A69260 Offset: 0x2A69260 VA: 0x2A69260
	|-ArraySortHelper<CinemachineClearShot.Pair>.BinarySearch
	|
	|-RVA: 0x2A6A8C4 Offset: 0x2A6A8C4 VA: 0x2A6A8C4
	|-ArraySortHelper<CinemachineStateDrivenCamera.HashPair>.BinarySearch
	|
	|-RVA: 0x2A6BF28 Offset: 0x2A6BF28 VA: 0x2A6BF28
	|-ArraySortHelper<CupTeamsInfo>.BinarySearch
	|
	|-RVA: 0x2A6D780 Offset: 0x2A6D780 VA: 0x2A6D780
	|-ArraySortHelper<GifImageDesc>.BinarySearch
	|
	|-RVA: 0x2A6F0FC Offset: 0x2A6F0FC VA: 0x2A6F0FC
	|-ArraySortHelper<LeagueWeekNumInfo>.BinarySearch
	|
	|-RVA: 0x2A70760 Offset: 0x2A70760 VA: 0x2A70760
	|-ArraySortHelper<JsonPosition>.BinarySearch
	|
	|-RVA: 0x2A72100 Offset: 0x2A72100 VA: 0x2A72100
	|-ArraySortHelper<StructMultiKey<object, object>>.BinarySearch
	|
	|-RVA: 0x2A7385C Offset: 0x2A7385C VA: 0x2A7385C
	|-ArraySortHelper<BIHNode>.BinarySearch
	|
	|-RVA: 0x2A751FC Offset: 0x2A751FC VA: 0x2A751FC
	|-ArraySortHelper<DFNode>.BinarySearch
	|
	|-RVA: 0x2A76BD4 Offset: 0x2A76BD4 VA: 0x2A76BD4
	|-ArraySortHelper<HalfEdgeMesh.Face>.BinarySearch
	|
	|-RVA: 0x2A78238 Offset: 0x2A78238 VA: 0x2A78238
	|-ArraySortHelper<HalfEdgeMesh.HalfEdge>.BinarySearch
	|
	|-RVA: 0x2A79BD8 Offset: 0x2A79BD8 VA: 0x2A79BD8
	|-ArraySortHelper<HalfEdgeMesh.Vertex>.BinarySearch
	|
	|-RVA: 0x2A7B578 Offset: 0x2A7B578 VA: 0x2A7B578
	|-ArraySortHelper<StructuralConstraint>.BinarySearch
	|
	|-RVA: 0x2A7CCD4 Offset: 0x2A7CCD4 VA: 0x2A7CCD4
	|-ArraySortHelper<PlayerConcernDebug.ClubConcernCount>.BinarySearch
	|
	|-RVA: 0x2A7E4EC Offset: 0x2A7E4EC VA: 0x2A7E4EC
	|-ArraySortHelper<SQLiteConnection.IndexedColumn>.BinarySearch
	|
	|-RVA: 0x2A7FC48 Offset: 0x2A7FC48 VA: 0x2A7FC48
	|-ArraySortHelper<bool>.BinarySearch
	|
	|-RVA: 0x2A812F0 Offset: 0x2A812F0 VA: 0x2A812F0
	|-ArraySortHelper<byte>.BinarySearch
	|
	|-RVA: 0x2A82954 Offset: 0x2A82954 VA: 0x2A82954
	|-ArraySortHelper<char>.BinarySearch
	|
	|-RVA: 0x2A83FB8 Offset: 0x2A83FB8 VA: 0x2A83FB8
	|-ArraySortHelper<DictionaryEntry>.BinarySearch
	|
	|-RVA: 0x2A85714 Offset: 0x2A85714 VA: 0x2A85714
	|-ArraySortHelper<KeyValuePair<DateTime, object>>.BinarySearch
	|
	|-RVA: 0x2A86E70 Offset: 0x2A86E70 VA: 0x2A86E70
	|-ArraySortHelper<KeyValuePair<short, object>>.BinarySearch
	|
	|-RVA: 0x2AC7254 Offset: 0x2AC7254 VA: 0x2AC7254
	|-ArraySortHelper<KeyValuePair<int, byte>>.BinarySearch
	|
	|-RVA: 0x2AC88B8 Offset: 0x2AC88B8 VA: 0x2AC88B8
	|-ArraySortHelper<KeyValuePair<int, DateTime>>.BinarySearch
	|
	|-RVA: 0x2ACA014 Offset: 0x2ACA014 VA: 0x2ACA014
	|-ArraySortHelper<KeyValuePair<int, short>>.BinarySearch
	|
	|-RVA: 0x2ACB678 Offset: 0x2ACB678 VA: 0x2ACB678
	|-ArraySortHelper<KeyValuePair<int, int>>.BinarySearch
	|
	|-RVA: 0x2ACCCDC Offset: 0x2ACCCDC VA: 0x2ACCCDC
	|-ArraySortHelper<KeyValuePair<int, object>>.BinarySearch
	|
	|-RVA: 0x2ACE438 Offset: 0x2ACE438 VA: 0x2ACE438
	|-ArraySortHelper<KeyValuePair<int, float>>.BinarySearch
	|
	|-RVA: 0x2ACFA9C Offset: 0x2ACFA9C VA: 0x2ACFA9C
	|-ArraySortHelper<KeyValuePair<object, object>>.BinarySearch
	|
	|-RVA: 0x2AD11F8 Offset: 0x2AD11F8 VA: 0x2AD11F8
	|-ArraySortHelper<KeyValuePair<object, float>>.BinarySearch
	|
	|-RVA: 0x2AD2954 Offset: 0x2AD2954 VA: 0x2AD2954
	|-ArraySortHelper<KeyValuePair<float, int>>.BinarySearch
	|
	|-RVA: 0x2AD3FB8 Offset: 0x2AD3FB8 VA: 0x2AD3FB8
	|-ArraySortHelper<DateTime>.BinarySearch
	|
	|-RVA: 0x2AD561C Offset: 0x2AD561C VA: 0x2AD561C
	|-ArraySortHelper<DateTimeOffset>.BinarySearch
	|
	|-RVA: 0x2AD6D78 Offset: 0x2AD6D78 VA: 0x2AD6D78
	|-ArraySortHelper<Decimal>.BinarySearch
	|
	|-RVA: 0x2AD84D4 Offset: 0x2AD84D4 VA: 0x2AD84D4
	|-ArraySortHelper<double>.BinarySearch
	|
	|-RVA: 0x2AD9B34 Offset: 0x2AD9B34 VA: 0x2AD9B34
	|-ArraySortHelper<ZipGenericExtraField>.BinarySearch
	|
	|-RVA: 0x2ADB290 Offset: 0x2ADB290 VA: 0x2ADB290
	|-ArraySortHelper<short>.BinarySearch
	|
	|-RVA: 0x2ADC8F4 Offset: 0x2ADC8F4 VA: 0x2ADC8F4
	|-ArraySortHelper<int>.BinarySearch
	|
	|-RVA: 0x2ADDF58 Offset: 0x2ADDF58 VA: 0x2ADDF58
	|-ArraySortHelper<Int32Enum>.BinarySearch
	|
	|-RVA: 0x2ADF5BC Offset: 0x2ADF5BC VA: 0x2ADF5BC
	|-ArraySortHelper<long>.BinarySearch
	|
	|-RVA: 0x2AE0C20 Offset: 0x2AE0C20 VA: 0x2AE0C20
	|-ArraySortHelper<IntPtr>.BinarySearch
	|
	|-RVA: 0x2AE2284 Offset: 0x2AE2284 VA: 0x2AE2284
	|-ArraySortHelper<InterpretedFrameInfo>.BinarySearch
	|
	|-RVA: 0x2AE39E0 Offset: 0x2AE39E0 VA: 0x2AE39E0
	|-ArraySortHelper<object>.BinarySearch
	|
	|-RVA: 0x2A2C3E0 Offset: 0x2A2C3E0 VA: 0x2A2C3E0
	|-ArraySortHelper<sbyte>.BinarySearch
	|
	|-RVA: 0x2A2DA44 Offset: 0x2A2DA44 VA: 0x2A2DA44
	|-ArraySortHelper<float>.BinarySearch
	|
	|-RVA: 0x2A2F0A4 Offset: 0x2A2F0A4 VA: 0x2A2F0A4
	|-ArraySortHelper<TimeSpan>.BinarySearch
	|
	|-RVA: 0x2A30708 Offset: 0x2A30708 VA: 0x2A30708
	|-ArraySortHelper<ushort>.BinarySearch
	|
	|-RVA: 0x2A31D6C Offset: 0x2A31D6C VA: 0x2A31D6C
	|-ArraySortHelper<uint>.BinarySearch
	|
	|-RVA: 0x2A333D0 Offset: 0x2A333D0 VA: 0x2A333D0
	|-ArraySortHelper<ulong>.BinarySearch
	|
	|-RVA: 0x2A34A34 Offset: 0x2A34A34 VA: 0x2A34A34
	|-ArraySortHelper<ValueTuple<int, object>>.BinarySearch
	|
	|-RVA: 0x2A36190 Offset: 0x2A36190 VA: 0x2A36190
	|-ArraySortHelper<ValueTuple<object, ValueTuple<object, int>>>.BinarySearch
	|
	|-RVA: 0x2A37B30 Offset: 0x2A37B30 VA: 0x2A37B30
	|-ArraySortHelper<RangePositionInfo>.BinarySearch
	|
	|-RVA: 0x2A3928C Offset: 0x2A3928C VA: 0x2A3928C
	|-ArraySortHelper<XmlSchemaObjectTable.XmlSchemaObjectEntry>.BinarySearch
	|
	|-RVA: 0x2A3A9E8 Offset: 0x2A3A9E8 VA: 0x2A3A9E8
	|-ArraySortHelper<TexturePacker.SpriteData>.BinarySearch
	|
	|-RVA: 0x2A3C3C0 Offset: 0x2A3C3C0 VA: 0x2A3C3C0
	|-ArraySortHelper<Settings.NotificationProfile>.BinarySearch
	|
	|-RVA: 0x2A3DDE8 Offset: 0x2A3DDE8 VA: 0x2A3DDE8
	|-ArraySortHelper<AnimatorClipInfo>.BinarySearch
	|
	|-RVA: 0x2A3F44C Offset: 0x2A3F44C VA: 0x2A3F44C
	|-ArraySortHelper<BeforeRenderHelper.OrderBlock>.BinarySearch
	|
	|-RVA: 0x2A40BA8 Offset: 0x2A40BA8 VA: 0x2A40BA8
	|-ArraySortHelper<Color32>.BinarySearch
	|
	|-RVA: 0x2A42210 Offset: 0x2A42210 VA: 0x2A42210
	|-ArraySortHelper<Color>.BinarySearch
	|
	|-RVA: 0x2A43A54 Offset: 0x2A43A54 VA: 0x2A43A54
	|-ArraySortHelper<RaycastResult>.BinarySearch
	|
	|-RVA: 0x2A4546C Offset: 0x2A4546C VA: 0x2A4546C
	|-ArraySortHelper<RenderGraphMutableResource>.BinarySearch
	|
	|-RVA: 0x2A46D48 Offset: 0x2A46D48 VA: 0x2A46D48
	|-ArraySortHelper<RenderGraphResource>.BinarySearch
	|
	|-RVA: 0x2A483AC Offset: 0x2A483AC VA: 0x2A483AC
	|-ArraySortHelper<ContourVertex>.BinarySearch
	|
	|-RVA: 0x2A49D4C Offset: 0x2A49D4C VA: 0x2A49D4C
	|-ArraySortHelper<ShadowUtility.Edge>.BinarySearch
	|
	|-RVA: 0x2A0BDA8 Offset: 0x2A0BDA8 VA: 0x2A0BDA8
	|-ArraySortHelper<GradientAlphaKey>.BinarySearch
	|
	|-RVA: 0x2A0D4CC Offset: 0x2A0D4CC VA: 0x2A0D4CC
	|-ArraySortHelper<GradientColorKey>.BinarySearch
	|
	|-RVA: 0x2A0EE6C Offset: 0x2A0EE6C VA: 0x2A0EE6C
	|-ArraySortHelper<Matrix4x4>.BinarySearch
	|
	|-RVA: 0x2A10844 Offset: 0x2A10844 VA: 0x2A10844
	|-ArraySortHelper<Playable>.BinarySearch
	|
	|-RVA: 0x2A11FA0 Offset: 0x2A11FA0 VA: 0x2A11FA0
	|-ArraySortHelper<PlayableBinding>.BinarySearch
	|
	|-RVA: 0x2A137B8 Offset: 0x2A137B8 VA: 0x2A137B8
	|-ArraySortHelper<Quaternion>.BinarySearch
	|
	|-RVA: 0x2A14FFC Offset: 0x2A14FFC VA: 0x2A14FFC
	|-ArraySortHelper<RaycastHit2D>.BinarySearch
	|
	|-RVA: 0x2A169BC Offset: 0x2A169BC VA: 0x2A169BC
	|-ArraySortHelper<RaycastHit>.BinarySearch
	|
	|-RVA: 0x2A183D8 Offset: 0x2A183D8 VA: 0x2A183D8
	|-ArraySortHelper<ShaderTagId>.BinarySearch
	|
	|-RVA: 0x2A19A40 Offset: 0x2A19A40 VA: 0x2A19A40
	|-ArraySortHelper<GlyphRect>.BinarySearch
	|
	|-RVA: 0x2A1B19C Offset: 0x2A1B19C VA: 0x2A1B19C
	|-ArraySortHelper<AnimationOutputWeightProcessor.WeightInfo>.BinarySearch
	|
	|-RVA: 0x2A1CB5C Offset: 0x2A1CB5C VA: 0x2A1CB5C
	|-ArraySortHelper<IntervalTreeNode>.BinarySearch
	|
	|-RVA: 0x2A1E4FC Offset: 0x2A1E4FC VA: 0x2A1E4FC
	|-ArraySortHelper<IntervalTree.Entry<object>>.BinarySearch
	|
	|-RVA: 0x2A1FE9C Offset: 0x2A1FE9C VA: 0x2A1FE9C
	|-ArraySortHelper<TimeNotificationBehaviour.NotificationEntry>.BinarySearch
	|
	|-RVA: 0x2A2183C Offset: 0x2A2183C VA: 0x2A2183C
	|-ArraySortHelper<UICharInfo>.BinarySearch
	|
	|-RVA: 0x2A230D0 Offset: 0x2A230D0 VA: 0x2A230D0
	|-ArraySortHelper<UILineInfo>.BinarySearch
	|
	|-RVA: 0x2A2482C Offset: 0x2A2482C VA: 0x2A2482C
	|-ArraySortHelper<UIVertex>.BinarySearch
	|
	|-RVA: 0x2A26244 Offset: 0x2A26244 VA: 0x2A26244
	|-ArraySortHelper<UnitySynchronizationContext.WorkRequest>.BinarySearch
	|
	|-RVA: 0x2A27BE4 Offset: 0x2A27BE4 VA: 0x2A27BE4
	|-ArraySortHelper<Vector2>.BinarySearch
	|
	|-RVA: 0x2A29308 Offset: 0x2A29308 VA: 0x2A29308
	|-ArraySortHelper<Vector3>.BinarySearch
	|
	|-RVA: 0x2A2AB9C Offset: 0x2A2AB9C VA: 0x2A2AB9C
	|-ArraySortHelper<Vector4>.BinarySearch
	|
	|-RVA: 0x27F9A74 Offset: 0x27F9A74 VA: 0x27F9A74
	|-ArraySortHelper<paragraph>.BinarySearch
	*/

	// RVA: -1 Offset: -1
	internal static void Sort(T[] keys, int index, int length, Comparison<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27A2168 Offset: 0x27A2168 VA: 0x27A2168
	|-ArraySortHelper<BidStackData>.Sort
	|
	|-RVA: 0x27A3ACC Offset: 0x27A3ACC VA: 0x27A3ACC
	|-ArraySortHelper<ButtonInfo>.Sort
	|
	|-RVA: 0x27A5240 Offset: 0x27A5240 VA: 0x27A5240
	|-ArraySortHelper<CandleChartData.CandleValue>.Sort
	|
	|-RVA: 0x27A6BA4 Offset: 0x27A6BA4 VA: 0x27A6BA4
	|-ArraySortHelper<DoubleVector2>.Sort
	|
	|-RVA: 0x27A82D8 Offset: 0x27A82D8 VA: 0x27A82D8
	|-ArraySortHelper<DoubleVector3>.Sort
	|
	|-RVA: 0x27A9B74 Offset: 0x27A9B74 VA: 0x27A9B74
	|-ArraySortHelper<MixedSeriesGenericValue>.Sort
	|
	|-RVA: 0x27AB564 Offset: 0x27AB564 VA: 0x27AB564
	|-ArraySortHelper<ChosenLeague.ClubValue>.Sort
	|
	|-RVA: 0x27ACBD8 Offset: 0x27ACBD8 VA: 0x27ACBD8
	|-ArraySortHelper<CameraState.CustomBlendable>.Sort
	|
	|-RVA: 0x2A69420 Offset: 0x2A69420 VA: 0x2A69420
	|-ArraySortHelper<CinemachineClearShot.Pair>.Sort
	|
	|-RVA: 0x2A6AA84 Offset: 0x2A6AA84 VA: 0x2A6AA84
	|-ArraySortHelper<CinemachineStateDrivenCamera.HashPair>.Sort
	|
	|-RVA: 0x2A6C0E8 Offset: 0x2A6C0E8 VA: 0x2A6C0E8
	|-ArraySortHelper<CupTeamsInfo>.Sort
	|
	|-RVA: 0x2A6D968 Offset: 0x2A6D968 VA: 0x2A6D968
	|-ArraySortHelper<GifImageDesc>.Sort
	|
	|-RVA: 0x2A6F2BC Offset: 0x2A6F2BC VA: 0x2A6F2BC
	|-ArraySortHelper<LeagueWeekNumInfo>.Sort
	|
	|-RVA: 0x2A70948 Offset: 0x2A70948 VA: 0x2A70948
	|-ArraySortHelper<JsonPosition>.Sort
	|
	|-RVA: 0x2A722D0 Offset: 0x2A722D0 VA: 0x2A722D0
	|-ArraySortHelper<StructMultiKey<object, object>>.Sort
	|
	|-RVA: 0x2A73A44 Offset: 0x2A73A44 VA: 0x2A73A44
	|-ArraySortHelper<BIHNode>.Sort
	|
	|-RVA: 0x2A753E4 Offset: 0x2A753E4 VA: 0x2A753E4
	|-ArraySortHelper<DFNode>.Sort
	|
	|-RVA: 0x2A76D94 Offset: 0x2A76D94 VA: 0x2A76D94
	|-ArraySortHelper<HalfEdgeMesh.Face>.Sort
	|
	|-RVA: 0x2A78420 Offset: 0x2A78420 VA: 0x2A78420
	|-ArraySortHelper<HalfEdgeMesh.HalfEdge>.Sort
	|
	|-RVA: 0x2A79DC0 Offset: 0x2A79DC0 VA: 0x2A79DC0
	|-ArraySortHelper<HalfEdgeMesh.Vertex>.Sort
	|
	|-RVA: 0x2A7B748 Offset: 0x2A7B748 VA: 0x2A7B748
	|-ArraySortHelper<StructuralConstraint>.Sort
	|
	|-RVA: 0x2A7CEAC Offset: 0x2A7CEAC VA: 0x2A7CEAC
	|-ArraySortHelper<PlayerConcernDebug.ClubConcernCount>.Sort
	|
	|-RVA: 0x2A7E6BC Offset: 0x2A7E6BC VA: 0x2A7E6BC
	|-ArraySortHelper<SQLiteConnection.IndexedColumn>.Sort
	|
	|-RVA: 0x2A7FE08 Offset: 0x2A7FE08 VA: 0x2A7FE08
	|-ArraySortHelper<bool>.Sort
	|
	|-RVA: 0x2A814B0 Offset: 0x2A814B0 VA: 0x2A814B0
	|-ArraySortHelper<byte>.Sort
	|
	|-RVA: 0x2A82B14 Offset: 0x2A82B14 VA: 0x2A82B14
	|-ArraySortHelper<char>.Sort
	|
	|-RVA: 0x2A84188 Offset: 0x2A84188 VA: 0x2A84188
	|-ArraySortHelper<DictionaryEntry>.Sort
	|
	|-RVA: 0x2A858E4 Offset: 0x2A858E4 VA: 0x2A858E4
	|-ArraySortHelper<KeyValuePair<DateTime, object>>.Sort
	|
	|-RVA: 0x2A87040 Offset: 0x2A87040 VA: 0x2A87040
	|-ArraySortHelper<KeyValuePair<short, object>>.Sort
	|
	|-RVA: 0x2AC7414 Offset: 0x2AC7414 VA: 0x2AC7414
	|-ArraySortHelper<KeyValuePair<int, byte>>.Sort
	|
	|-RVA: 0x2AC8A88 Offset: 0x2AC8A88 VA: 0x2AC8A88
	|-ArraySortHelper<KeyValuePair<int, DateTime>>.Sort
	|
	|-RVA: 0x2ACA1D4 Offset: 0x2ACA1D4 VA: 0x2ACA1D4
	|-ArraySortHelper<KeyValuePair<int, short>>.Sort
	|
	|-RVA: 0x2ACB838 Offset: 0x2ACB838 VA: 0x2ACB838
	|-ArraySortHelper<KeyValuePair<int, int>>.Sort
	|
	|-RVA: 0x2ACCEAC Offset: 0x2ACCEAC VA: 0x2ACCEAC
	|-ArraySortHelper<KeyValuePair<int, object>>.Sort
	|
	|-RVA: 0x2ACE5F8 Offset: 0x2ACE5F8 VA: 0x2ACE5F8
	|-ArraySortHelper<KeyValuePair<int, float>>.Sort
	|
	|-RVA: 0x2ACFC6C Offset: 0x2ACFC6C VA: 0x2ACFC6C
	|-ArraySortHelper<KeyValuePair<object, object>>.Sort
	|
	|-RVA: 0x2AD13C8 Offset: 0x2AD13C8 VA: 0x2AD13C8
	|-ArraySortHelper<KeyValuePair<object, float>>.Sort
	|
	|-RVA: 0x2AD2B14 Offset: 0x2AD2B14 VA: 0x2AD2B14
	|-ArraySortHelper<KeyValuePair<float, int>>.Sort
	|
	|-RVA: 0x2AD4178 Offset: 0x2AD4178 VA: 0x2AD4178
	|-ArraySortHelper<DateTime>.Sort
	|
	|-RVA: 0x2AD57EC Offset: 0x2AD57EC VA: 0x2AD57EC
	|-ArraySortHelper<DateTimeOffset>.Sort
	|
	|-RVA: 0x2AD6F48 Offset: 0x2AD6F48 VA: 0x2AD6F48
	|-ArraySortHelper<Decimal>.Sort
	|
	|-RVA: 0x2AD869C Offset: 0x2AD869C VA: 0x2AD869C
	|-ArraySortHelper<double>.Sort
	|
	|-RVA: 0x2AD9D04 Offset: 0x2AD9D04 VA: 0x2AD9D04
	|-ArraySortHelper<ZipGenericExtraField>.Sort
	|
	|-RVA: 0x2ADB450 Offset: 0x2ADB450 VA: 0x2ADB450
	|-ArraySortHelper<short>.Sort
	|
	|-RVA: 0x2ADCAB4 Offset: 0x2ADCAB4 VA: 0x2ADCAB4
	|-ArraySortHelper<int>.Sort
	|
	|-RVA: 0x2ADE118 Offset: 0x2ADE118 VA: 0x2ADE118
	|-ArraySortHelper<Int32Enum>.Sort
	|
	|-RVA: 0x2ADF77C Offset: 0x2ADF77C VA: 0x2ADF77C
	|-ArraySortHelper<long>.Sort
	|
	|-RVA: 0x2AE0DE0 Offset: 0x2AE0DE0 VA: 0x2AE0DE0
	|-ArraySortHelper<IntPtr>.Sort
	|
	|-RVA: 0x2AE2454 Offset: 0x2AE2454 VA: 0x2AE2454
	|-ArraySortHelper<InterpretedFrameInfo>.Sort
	|
	|-RVA: 0x2AE3BA0 Offset: 0x2AE3BA0 VA: 0x2AE3BA0
	|-ArraySortHelper<object>.Sort
	|
	|-RVA: 0x2A2C5A0 Offset: 0x2A2C5A0 VA: 0x2A2C5A0
	|-ArraySortHelper<sbyte>.Sort
	|
	|-RVA: 0x2A2DC0C Offset: 0x2A2DC0C VA: 0x2A2DC0C
	|-ArraySortHelper<float>.Sort
	|
	|-RVA: 0x2A2F264 Offset: 0x2A2F264 VA: 0x2A2F264
	|-ArraySortHelper<TimeSpan>.Sort
	|
	|-RVA: 0x2A308C8 Offset: 0x2A308C8 VA: 0x2A308C8
	|-ArraySortHelper<ushort>.Sort
	|
	|-RVA: 0x2A31F2C Offset: 0x2A31F2C VA: 0x2A31F2C
	|-ArraySortHelper<uint>.Sort
	|
	|-RVA: 0x2A33590 Offset: 0x2A33590 VA: 0x2A33590
	|-ArraySortHelper<ulong>.Sort
	|
	|-RVA: 0x2A34C04 Offset: 0x2A34C04 VA: 0x2A34C04
	|-ArraySortHelper<ValueTuple<int, object>>.Sort
	|
	|-RVA: 0x2A36378 Offset: 0x2A36378 VA: 0x2A36378
	|-ArraySortHelper<ValueTuple<object, ValueTuple<object, int>>>.Sort
	|
	|-RVA: 0x2A37D00 Offset: 0x2A37D00 VA: 0x2A37D00
	|-ArraySortHelper<RangePositionInfo>.Sort
	|
	|-RVA: 0x2A3945C Offset: 0x2A3945C VA: 0x2A3945C
	|-ArraySortHelper<XmlSchemaObjectTable.XmlSchemaObjectEntry>.Sort
	|
	|-RVA: 0x2A3ABD0 Offset: 0x2A3ABD0 VA: 0x2A3ABD0
	|-ArraySortHelper<TexturePacker.SpriteData>.Sort
	|
	|-RVA: 0x2A3C5B0 Offset: 0x2A3C5B0 VA: 0x2A3C5B0
	|-ArraySortHelper<Settings.NotificationProfile>.Sort
	|
	|-RVA: 0x2A3DFA8 Offset: 0x2A3DFA8 VA: 0x2A3DFA8
	|-ArraySortHelper<AnimatorClipInfo>.Sort
	|
	|-RVA: 0x2A3F61C Offset: 0x2A3F61C VA: 0x2A3F61C
	|-ArraySortHelper<BeforeRenderHelper.OrderBlock>.Sort
	|
	|-RVA: 0x2A40D68 Offset: 0x2A40D68 VA: 0x2A40D68
	|-ArraySortHelper<Color32>.Sort
	|
	|-RVA: 0x2A423F8 Offset: 0x2A423F8 VA: 0x2A423F8
	|-ArraySortHelper<Color>.Sort
	|
	|-RVA: 0x2A43C3C Offset: 0x2A43C3C VA: 0x2A43C3C
	|-ArraySortHelper<RaycastResult>.Sort
	|
	|-RVA: 0x2A4563C Offset: 0x2A4563C VA: 0x2A4563C
	|-ArraySortHelper<RenderGraphMutableResource>.Sort
	|
	|-RVA: 0x2A46F08 Offset: 0x2A46F08 VA: 0x2A46F08
	|-ArraySortHelper<RenderGraphResource>.Sort
	|
	|-RVA: 0x2A48594 Offset: 0x2A48594 VA: 0x2A48594
	|-ArraySortHelper<ContourVertex>.Sort
	|
	|-RVA: 0x2A49F34 Offset: 0x2A49F34 VA: 0x2A49F34
	|-ArraySortHelper<ShadowUtility.Edge>.Sort
	|
	|-RVA: 0x2A0BF78 Offset: 0x2A0BF78 VA: 0x2A0BF78
	|-ArraySortHelper<GradientAlphaKey>.Sort
	|
	|-RVA: 0x2A0D6B4 Offset: 0x2A0D6B4 VA: 0x2A0D6B4
	|-ArraySortHelper<GradientColorKey>.Sort
	|
	|-RVA: 0x2A0F054 Offset: 0x2A0F054 VA: 0x2A0F054
	|-ArraySortHelper<Matrix4x4>.Sort
	|
	|-RVA: 0x2A10A14 Offset: 0x2A10A14 VA: 0x2A10A14
	|-ArraySortHelper<Playable>.Sort
	|
	|-RVA: 0x2A12178 Offset: 0x2A12178 VA: 0x2A12178
	|-ArraySortHelper<PlayableBinding>.Sort
	|
	|-RVA: 0x2A139A0 Offset: 0x2A139A0 VA: 0x2A139A0
	|-ArraySortHelper<Quaternion>.Sort
	|
	|-RVA: 0x2A151E4 Offset: 0x2A151E4 VA: 0x2A151E4
	|-ArraySortHelper<RaycastHit2D>.Sort
	|
	|-RVA: 0x2A16BA4 Offset: 0x2A16BA4 VA: 0x2A16BA4
	|-ArraySortHelper<RaycastHit>.Sort
	|
	|-RVA: 0x2A18598 Offset: 0x2A18598 VA: 0x2A18598
	|-ArraySortHelper<ShaderTagId>.Sort
	|
	|-RVA: 0x2A19C10 Offset: 0x2A19C10 VA: 0x2A19C10
	|-ArraySortHelper<GlyphRect>.Sort
	|
	|-RVA: 0x2A1B384 Offset: 0x2A1B384 VA: 0x2A1B384
	|-ArraySortHelper<AnimationOutputWeightProcessor.WeightInfo>.Sort
	|
	|-RVA: 0x2A1CD44 Offset: 0x2A1CD44 VA: 0x2A1CD44
	|-ArraySortHelper<IntervalTreeNode>.Sort
	|
	|-RVA: 0x2A1E6E4 Offset: 0x2A1E6E4 VA: 0x2A1E6E4
	|-ArraySortHelper<IntervalTree.Entry<object>>.Sort
	|
	|-RVA: 0x2A20084 Offset: 0x2A20084 VA: 0x2A20084
	|-ArraySortHelper<TimeNotificationBehaviour.NotificationEntry>.Sort
	|
	|-RVA: 0x2A21A1C Offset: 0x2A21A1C VA: 0x2A21A1C
	|-ArraySortHelper<UICharInfo>.Sort
	|
	|-RVA: 0x2A232A0 Offset: 0x2A232A0 VA: 0x2A232A0
	|-ArraySortHelper<UILineInfo>.Sort
	|
	|-RVA: 0x2A24A14 Offset: 0x2A24A14 VA: 0x2A24A14
	|-ArraySortHelper<UIVertex>.Sort
	|
	|-RVA: 0x2A2642C Offset: 0x2A2642C VA: 0x2A2642C
	|-ArraySortHelper<UnitySynchronizationContext.WorkRequest>.Sort
	|
	|-RVA: 0x2A27DB4 Offset: 0x2A27DB4 VA: 0x2A27DB4
	|-ArraySortHelper<Vector2>.Sort
	|
	|-RVA: 0x2A294E8 Offset: 0x2A294E8 VA: 0x2A294E8
	|-ArraySortHelper<Vector3>.Sort
	|
	|-RVA: 0x2A2AD84 Offset: 0x2A2AD84 VA: 0x2A2AD84
	|-ArraySortHelper<Vector4>.Sort
	|
	|-RVA: 0x27F9C5C Offset: 0x27F9C5C VA: 0x27F9C5C
	|-ArraySortHelper<paragraph>.Sort
	*/

	// RVA: -1 Offset: -1
	internal static int InternalBinarySearch(T[] array, int index, int length, T value, IComparer<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27A2310 Offset: 0x27A2310 VA: 0x27A2310
	|-ArraySortHelper<BidStackData>.InternalBinarySearch
	|
	|-RVA: 0x27A3C74 Offset: 0x27A3C74 VA: 0x27A3C74
	|-ArraySortHelper<ButtonInfo>.InternalBinarySearch
	|
	|-RVA: 0x27A53E8 Offset: 0x27A53E8 VA: 0x27A53E8
	|-ArraySortHelper<CandleChartData.CandleValue>.InternalBinarySearch
	|
	|-RVA: 0x27A6D4C Offset: 0x27A6D4C VA: 0x27A6D4C
	|-ArraySortHelper<DoubleVector2>.InternalBinarySearch
	|
	|-RVA: 0x27A8480 Offset: 0x27A8480 VA: 0x27A8480
	|-ArraySortHelper<DoubleVector3>.InternalBinarySearch
	|
	|-RVA: 0x27A9D1C Offset: 0x27A9D1C VA: 0x27A9D1C
	|-ArraySortHelper<MixedSeriesGenericValue>.InternalBinarySearch
	|
	|-RVA: 0x27AB70C Offset: 0x27AB70C VA: 0x27AB70C
	|-ArraySortHelper<ChosenLeague.ClubValue>.InternalBinarySearch
	|
	|-RVA: 0x27ACD80 Offset: 0x27ACD80 VA: 0x27ACD80
	|-ArraySortHelper<CameraState.CustomBlendable>.InternalBinarySearch
	|
	|-RVA: 0x2A695C8 Offset: 0x2A695C8 VA: 0x2A695C8
	|-ArraySortHelper<CinemachineClearShot.Pair>.InternalBinarySearch
	|
	|-RVA: 0x2A6AC2C Offset: 0x2A6AC2C VA: 0x2A6AC2C
	|-ArraySortHelper<CinemachineStateDrivenCamera.HashPair>.InternalBinarySearch
	|
	|-RVA: 0x2A6C290 Offset: 0x2A6C290 VA: 0x2A6C290
	|-ArraySortHelper<CupTeamsInfo>.InternalBinarySearch
	|
	|-RVA: 0x2A6DB10 Offset: 0x2A6DB10 VA: 0x2A6DB10
	|-ArraySortHelper<GifImageDesc>.InternalBinarySearch
	|
	|-RVA: 0x2A6F464 Offset: 0x2A6F464 VA: 0x2A6F464
	|-ArraySortHelper<LeagueWeekNumInfo>.InternalBinarySearch
	|
	|-RVA: 0x2A70AF0 Offset: 0x2A70AF0 VA: 0x2A70AF0
	|-ArraySortHelper<JsonPosition>.InternalBinarySearch
	|
	|-RVA: 0x2A72478 Offset: 0x2A72478 VA: 0x2A72478
	|-ArraySortHelper<StructMultiKey<object, object>>.InternalBinarySearch
	|
	|-RVA: 0x2A73BEC Offset: 0x2A73BEC VA: 0x2A73BEC
	|-ArraySortHelper<BIHNode>.InternalBinarySearch
	|
	|-RVA: 0x2A7558C Offset: 0x2A7558C VA: 0x2A7558C
	|-ArraySortHelper<DFNode>.InternalBinarySearch
	|
	|-RVA: 0x2A76F3C Offset: 0x2A76F3C VA: 0x2A76F3C
	|-ArraySortHelper<HalfEdgeMesh.Face>.InternalBinarySearch
	|
	|-RVA: 0x2A785C8 Offset: 0x2A785C8 VA: 0x2A785C8
	|-ArraySortHelper<HalfEdgeMesh.HalfEdge>.InternalBinarySearch
	|
	|-RVA: 0x2A79F68 Offset: 0x2A79F68 VA: 0x2A79F68
	|-ArraySortHelper<HalfEdgeMesh.Vertex>.InternalBinarySearch
	|
	|-RVA: 0x2A7B8F0 Offset: 0x2A7B8F0 VA: 0x2A7B8F0
	|-ArraySortHelper<StructuralConstraint>.InternalBinarySearch
	|
	|-RVA: 0x2A7D054 Offset: 0x2A7D054 VA: 0x2A7D054
	|-ArraySortHelper<PlayerConcernDebug.ClubConcernCount>.InternalBinarySearch
	|
	|-RVA: 0x2A7E864 Offset: 0x2A7E864 VA: 0x2A7E864
	|-ArraySortHelper<SQLiteConnection.IndexedColumn>.InternalBinarySearch
	|
	|-RVA: 0x2A7FFB0 Offset: 0x2A7FFB0 VA: 0x2A7FFB0
	|-ArraySortHelper<bool>.InternalBinarySearch
	|
	|-RVA: 0x2A81658 Offset: 0x2A81658 VA: 0x2A81658
	|-ArraySortHelper<byte>.InternalBinarySearch
	|
	|-RVA: 0x2A82CBC Offset: 0x2A82CBC VA: 0x2A82CBC
	|-ArraySortHelper<char>.InternalBinarySearch
	|
	|-RVA: 0x2A84330 Offset: 0x2A84330 VA: 0x2A84330
	|-ArraySortHelper<DictionaryEntry>.InternalBinarySearch
	|
	|-RVA: 0x2A85A8C Offset: 0x2A85A8C VA: 0x2A85A8C
	|-ArraySortHelper<KeyValuePair<DateTime, object>>.InternalBinarySearch
	|
	|-RVA: 0x2A871E8 Offset: 0x2A871E8 VA: 0x2A871E8
	|-ArraySortHelper<KeyValuePair<short, object>>.InternalBinarySearch
	|
	|-RVA: 0x2AC75BC Offset: 0x2AC75BC VA: 0x2AC75BC
	|-ArraySortHelper<KeyValuePair<int, byte>>.InternalBinarySearch
	|
	|-RVA: 0x2AC8C30 Offset: 0x2AC8C30 VA: 0x2AC8C30
	|-ArraySortHelper<KeyValuePair<int, DateTime>>.InternalBinarySearch
	|
	|-RVA: 0x2ACA37C Offset: 0x2ACA37C VA: 0x2ACA37C
	|-ArraySortHelper<KeyValuePair<int, short>>.InternalBinarySearch
	|
	|-RVA: 0x2ACB9E0 Offset: 0x2ACB9E0 VA: 0x2ACB9E0
	|-ArraySortHelper<KeyValuePair<int, int>>.InternalBinarySearch
	|
	|-RVA: 0x2ACD054 Offset: 0x2ACD054 VA: 0x2ACD054
	|-ArraySortHelper<KeyValuePair<int, object>>.InternalBinarySearch
	|
	|-RVA: 0x2ACE7A0 Offset: 0x2ACE7A0 VA: 0x2ACE7A0
	|-ArraySortHelper<KeyValuePair<int, float>>.InternalBinarySearch
	|
	|-RVA: 0x2ACFE14 Offset: 0x2ACFE14 VA: 0x2ACFE14
	|-ArraySortHelper<KeyValuePair<object, object>>.InternalBinarySearch
	|
	|-RVA: 0x2AD1570 Offset: 0x2AD1570 VA: 0x2AD1570
	|-ArraySortHelper<KeyValuePair<object, float>>.InternalBinarySearch
	|
	|-RVA: 0x2AD2CBC Offset: 0x2AD2CBC VA: 0x2AD2CBC
	|-ArraySortHelper<KeyValuePair<float, int>>.InternalBinarySearch
	|
	|-RVA: 0x2AD4320 Offset: 0x2AD4320 VA: 0x2AD4320
	|-ArraySortHelper<DateTime>.InternalBinarySearch
	|
	|-RVA: 0x2AD5994 Offset: 0x2AD5994 VA: 0x2AD5994
	|-ArraySortHelper<DateTimeOffset>.InternalBinarySearch
	|
	|-RVA: 0x2AD70F0 Offset: 0x2AD70F0 VA: 0x2AD70F0
	|-ArraySortHelper<Decimal>.InternalBinarySearch
	|
	|-RVA: 0x2AD8844 Offset: 0x2AD8844 VA: 0x2AD8844
	|-ArraySortHelper<double>.InternalBinarySearch
	|
	|-RVA: 0x2AD9EAC Offset: 0x2AD9EAC VA: 0x2AD9EAC
	|-ArraySortHelper<ZipGenericExtraField>.InternalBinarySearch
	|
	|-RVA: 0x2ADB5F8 Offset: 0x2ADB5F8 VA: 0x2ADB5F8
	|-ArraySortHelper<short>.InternalBinarySearch
	|
	|-RVA: 0x2ADCC5C Offset: 0x2ADCC5C VA: 0x2ADCC5C
	|-ArraySortHelper<int>.InternalBinarySearch
	|
	|-RVA: 0x2ADE2C0 Offset: 0x2ADE2C0 VA: 0x2ADE2C0
	|-ArraySortHelper<Int32Enum>.InternalBinarySearch
	|
	|-RVA: 0x2ADF924 Offset: 0x2ADF924 VA: 0x2ADF924
	|-ArraySortHelper<long>.InternalBinarySearch
	|
	|-RVA: 0x2AE0F88 Offset: 0x2AE0F88 VA: 0x2AE0F88
	|-ArraySortHelper<IntPtr>.InternalBinarySearch
	|
	|-RVA: 0x2AE25FC Offset: 0x2AE25FC VA: 0x2AE25FC
	|-ArraySortHelper<InterpretedFrameInfo>.InternalBinarySearch
	|
	|-RVA: 0x2AE3D48 Offset: 0x2AE3D48 VA: 0x2AE3D48
	|-ArraySortHelper<object>.InternalBinarySearch
	|
	|-RVA: 0x2A2C748 Offset: 0x2A2C748 VA: 0x2A2C748
	|-ArraySortHelper<sbyte>.InternalBinarySearch
	|
	|-RVA: 0x2A2DDB4 Offset: 0x2A2DDB4 VA: 0x2A2DDB4
	|-ArraySortHelper<float>.InternalBinarySearch
	|
	|-RVA: 0x2A2F40C Offset: 0x2A2F40C VA: 0x2A2F40C
	|-ArraySortHelper<TimeSpan>.InternalBinarySearch
	|
	|-RVA: 0x2A30A70 Offset: 0x2A30A70 VA: 0x2A30A70
	|-ArraySortHelper<ushort>.InternalBinarySearch
	|
	|-RVA: 0x2A320D4 Offset: 0x2A320D4 VA: 0x2A320D4
	|-ArraySortHelper<uint>.InternalBinarySearch
	|
	|-RVA: 0x2A33738 Offset: 0x2A33738 VA: 0x2A33738
	|-ArraySortHelper<ulong>.InternalBinarySearch
	|
	|-RVA: 0x2A34DAC Offset: 0x2A34DAC VA: 0x2A34DAC
	|-ArraySortHelper<ValueTuple<int, object>>.InternalBinarySearch
	|
	|-RVA: 0x2A36520 Offset: 0x2A36520 VA: 0x2A36520
	|-ArraySortHelper<ValueTuple<object, ValueTuple<object, int>>>.InternalBinarySearch
	|
	|-RVA: 0x2A37EA8 Offset: 0x2A37EA8 VA: 0x2A37EA8
	|-ArraySortHelper<RangePositionInfo>.InternalBinarySearch
	|
	|-RVA: 0x2A39604 Offset: 0x2A39604 VA: 0x2A39604
	|-ArraySortHelper<XmlSchemaObjectTable.XmlSchemaObjectEntry>.InternalBinarySearch
	|
	|-RVA: 0x2A3AD78 Offset: 0x2A3AD78 VA: 0x2A3AD78
	|-ArraySortHelper<TexturePacker.SpriteData>.InternalBinarySearch
	|
	|-RVA: 0x2A3C758 Offset: 0x2A3C758 VA: 0x2A3C758
	|-ArraySortHelper<Settings.NotificationProfile>.InternalBinarySearch
	|
	|-RVA: 0x2A3E150 Offset: 0x2A3E150 VA: 0x2A3E150
	|-ArraySortHelper<AnimatorClipInfo>.InternalBinarySearch
	|
	|-RVA: 0x2A3F7C4 Offset: 0x2A3F7C4 VA: 0x2A3F7C4
	|-ArraySortHelper<BeforeRenderHelper.OrderBlock>.InternalBinarySearch
	|
	|-RVA: 0x2A40F10 Offset: 0x2A40F10 VA: 0x2A40F10
	|-ArraySortHelper<Color32>.InternalBinarySearch
	|
	|-RVA: 0x2A425A0 Offset: 0x2A425A0 VA: 0x2A425A0
	|-ArraySortHelper<Color>.InternalBinarySearch
	|
	|-RVA: 0x2A43DE4 Offset: 0x2A43DE4 VA: 0x2A43DE4
	|-ArraySortHelper<RaycastResult>.InternalBinarySearch
	|
	|-RVA: 0x2A457E4 Offset: 0x2A457E4 VA: 0x2A457E4
	|-ArraySortHelper<RenderGraphMutableResource>.InternalBinarySearch
	|
	|-RVA: 0x2A470B0 Offset: 0x2A470B0 VA: 0x2A470B0
	|-ArraySortHelper<RenderGraphResource>.InternalBinarySearch
	|
	|-RVA: 0x2A4873C Offset: 0x2A4873C VA: 0x2A4873C
	|-ArraySortHelper<ContourVertex>.InternalBinarySearch
	|
	|-RVA: 0x2A4A0DC Offset: 0x2A4A0DC VA: 0x2A4A0DC
	|-ArraySortHelper<ShadowUtility.Edge>.InternalBinarySearch
	|
	|-RVA: 0x2A0C120 Offset: 0x2A0C120 VA: 0x2A0C120
	|-ArraySortHelper<GradientAlphaKey>.InternalBinarySearch
	|
	|-RVA: 0x2A0D85C Offset: 0x2A0D85C VA: 0x2A0D85C
	|-ArraySortHelper<GradientColorKey>.InternalBinarySearch
	|
	|-RVA: 0x2A0F1FC Offset: 0x2A0F1FC VA: 0x2A0F1FC
	|-ArraySortHelper<Matrix4x4>.InternalBinarySearch
	|
	|-RVA: 0x2A10BBC Offset: 0x2A10BBC VA: 0x2A10BBC
	|-ArraySortHelper<Playable>.InternalBinarySearch
	|
	|-RVA: 0x2A12320 Offset: 0x2A12320 VA: 0x2A12320
	|-ArraySortHelper<PlayableBinding>.InternalBinarySearch
	|
	|-RVA: 0x2A13B48 Offset: 0x2A13B48 VA: 0x2A13B48
	|-ArraySortHelper<Quaternion>.InternalBinarySearch
	|
	|-RVA: 0x2A1538C Offset: 0x2A1538C VA: 0x2A1538C
	|-ArraySortHelper<RaycastHit2D>.InternalBinarySearch
	|
	|-RVA: 0x2A16D4C Offset: 0x2A16D4C VA: 0x2A16D4C
	|-ArraySortHelper<RaycastHit>.InternalBinarySearch
	|
	|-RVA: 0x2A18740 Offset: 0x2A18740 VA: 0x2A18740
	|-ArraySortHelper<ShaderTagId>.InternalBinarySearch
	|
	|-RVA: 0x2A19DB8 Offset: 0x2A19DB8 VA: 0x2A19DB8
	|-ArraySortHelper<GlyphRect>.InternalBinarySearch
	|
	|-RVA: 0x2A1B52C Offset: 0x2A1B52C VA: 0x2A1B52C
	|-ArraySortHelper<AnimationOutputWeightProcessor.WeightInfo>.InternalBinarySearch
	|
	|-RVA: 0x2A1CEEC Offset: 0x2A1CEEC VA: 0x2A1CEEC
	|-ArraySortHelper<IntervalTreeNode>.InternalBinarySearch
	|
	|-RVA: 0x2A1E88C Offset: 0x2A1E88C VA: 0x2A1E88C
	|-ArraySortHelper<IntervalTree.Entry<object>>.InternalBinarySearch
	|
	|-RVA: 0x2A2022C Offset: 0x2A2022C VA: 0x2A2022C
	|-ArraySortHelper<TimeNotificationBehaviour.NotificationEntry>.InternalBinarySearch
	|
	|-RVA: 0x2A21BC4 Offset: 0x2A21BC4 VA: 0x2A21BC4
	|-ArraySortHelper<UICharInfo>.InternalBinarySearch
	|
	|-RVA: 0x2A23448 Offset: 0x2A23448 VA: 0x2A23448
	|-ArraySortHelper<UILineInfo>.InternalBinarySearch
	|
	|-RVA: 0x2A24BBC Offset: 0x2A24BBC VA: 0x2A24BBC
	|-ArraySortHelper<UIVertex>.InternalBinarySearch
	|
	|-RVA: 0x2A265D4 Offset: 0x2A265D4 VA: 0x2A265D4
	|-ArraySortHelper<UnitySynchronizationContext.WorkRequest>.InternalBinarySearch
	|
	|-RVA: 0x2A27F5C Offset: 0x2A27F5C VA: 0x2A27F5C
	|-ArraySortHelper<Vector2>.InternalBinarySearch
	|
	|-RVA: 0x2A29690 Offset: 0x2A29690 VA: 0x2A29690
	|-ArraySortHelper<Vector3>.InternalBinarySearch
	|
	|-RVA: 0x2A2AF2C Offset: 0x2A2AF2C VA: 0x2A2AF2C
	|-ArraySortHelper<Vector4>.InternalBinarySearch
	|
	|-RVA: 0x27F9E04 Offset: 0x27F9E04 VA: 0x27F9E04
	|-ArraySortHelper<paragraph>.InternalBinarySearch
	*/

	// RVA: -1 Offset: -1
	private static void SwapIfGreater(T[] keys, Comparison<T> comparer, int a, int b) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27A24BC Offset: 0x27A24BC VA: 0x27A24BC
	|-ArraySortHelper<BidStackData>.SwapIfGreater
	|
	|-RVA: 0x27A3DDC Offset: 0x27A3DDC VA: 0x27A3DDC
	|-ArraySortHelper<ButtonInfo>.SwapIfGreater
	|
	|-RVA: 0x27A5594 Offset: 0x27A5594 VA: 0x27A5594
	|-ArraySortHelper<CandleChartData.CandleValue>.SwapIfGreater
	|
	|-RVA: 0x27A6EB0 Offset: 0x27A6EB0 VA: 0x27A6EB0
	|-ArraySortHelper<DoubleVector2>.SwapIfGreater
	|
	|-RVA: 0x27A8600 Offset: 0x27A8600 VA: 0x27A8600
	|-ArraySortHelper<DoubleVector3>.SwapIfGreater
	|
	|-RVA: 0x27A9ED8 Offset: 0x27A9ED8 VA: 0x27A9ED8
	|-ArraySortHelper<MixedSeriesGenericValue>.SwapIfGreater
	|
	|-RVA: 0x27AB858 Offset: 0x27AB858 VA: 0x27AB858
	|-ArraySortHelper<ChosenLeague.ClubValue>.SwapIfGreater
	|
	|-RVA: 0x27ACEE8 Offset: 0x27ACEE8 VA: 0x27ACEE8
	|-ArraySortHelper<CameraState.CustomBlendable>.SwapIfGreater
	|
	|-RVA: 0x2A69714 Offset: 0x2A69714 VA: 0x2A69714
	|-ArraySortHelper<CinemachineClearShot.Pair>.SwapIfGreater
	|
	|-RVA: 0x2A6AD78 Offset: 0x2A6AD78 VA: 0x2A6AD78
	|-ArraySortHelper<CinemachineStateDrivenCamera.HashPair>.SwapIfGreater
	|
	|-RVA: 0x2A6C3E8 Offset: 0x2A6C3E8 VA: 0x2A6C3E8
	|-ArraySortHelper<CupTeamsInfo>.SwapIfGreater
	|
	|-RVA: 0x2A6DCBC Offset: 0x2A6DCBC VA: 0x2A6DCBC
	|-ArraySortHelper<GifImageDesc>.SwapIfGreater
	|
	|-RVA: 0x2A6F5B0 Offset: 0x2A6F5B0 VA: 0x2A6F5B0
	|-ArraySortHelper<LeagueWeekNumInfo>.SwapIfGreater
	|
	|-RVA: 0x2A70CA8 Offset: 0x2A70CA8 VA: 0x2A70CA8
	|-ArraySortHelper<JsonPosition>.SwapIfGreater
	|
	|-RVA: 0x2A725E0 Offset: 0x2A725E0 VA: 0x2A725E0
	|-ArraySortHelper<StructMultiKey<object, object>>.SwapIfGreater
	|
	|-RVA: 0x2A73DA4 Offset: 0x2A73DA4 VA: 0x2A73DA4
	|-ArraySortHelper<BIHNode>.SwapIfGreater
	|
	|-RVA: 0x2A75744 Offset: 0x2A75744 VA: 0x2A75744
	|-ArraySortHelper<DFNode>.SwapIfGreater
	|
	|-RVA: 0x2A77088 Offset: 0x2A77088 VA: 0x2A77088
	|-ArraySortHelper<HalfEdgeMesh.Face>.SwapIfGreater
	|
	|-RVA: 0x2A78780 Offset: 0x2A78780 VA: 0x2A78780
	|-ArraySortHelper<HalfEdgeMesh.HalfEdge>.SwapIfGreater
	|
	|-RVA: 0x2A7A120 Offset: 0x2A7A120 VA: 0x2A7A120
	|-ArraySortHelper<HalfEdgeMesh.Vertex>.SwapIfGreater
	|
	|-RVA: 0x2A7BA58 Offset: 0x2A7BA58 VA: 0x2A7BA58
	|-ArraySortHelper<StructuralConstraint>.SwapIfGreater
	|
	|-RVA: 0x2A7D1DC Offset: 0x2A7D1DC VA: 0x2A7D1DC
	|-ArraySortHelper<PlayerConcernDebug.ClubConcernCount>.SwapIfGreater
	|
	|-RVA: 0x2A7E9CC Offset: 0x2A7E9CC VA: 0x2A7E9CC
	|-ArraySortHelper<SQLiteConnection.IndexedColumn>.SwapIfGreater
	|
	|-RVA: 0x2A80100 Offset: 0x2A80100 VA: 0x2A80100
	|-ArraySortHelper<bool>.SwapIfGreater
	|
	|-RVA: 0x2A817A4 Offset: 0x2A817A4 VA: 0x2A817A4
	|-ArraySortHelper<byte>.SwapIfGreater
	|
	|-RVA: 0x2A82E08 Offset: 0x2A82E08 VA: 0x2A82E08
	|-ArraySortHelper<char>.SwapIfGreater
	|
	|-RVA: 0x2A84498 Offset: 0x2A84498 VA: 0x2A84498
	|-ArraySortHelper<DictionaryEntry>.SwapIfGreater
	|
	|-RVA: 0x2A85BF4 Offset: 0x2A85BF4 VA: 0x2A85BF4
	|-ArraySortHelper<KeyValuePair<DateTime, object>>.SwapIfGreater
	|
	|-RVA: 0x2A87350 Offset: 0x2A87350 VA: 0x2A87350
	|-ArraySortHelper<KeyValuePair<short, object>>.SwapIfGreater
	|
	|-RVA: 0x2AC7708 Offset: 0x2AC7708 VA: 0x2AC7708
	|-ArraySortHelper<KeyValuePair<int, byte>>.SwapIfGreater
	|
	|-RVA: 0x2AC8D98 Offset: 0x2AC8D98 VA: 0x2AC8D98
	|-ArraySortHelper<KeyValuePair<int, DateTime>>.SwapIfGreater
	|
	|-RVA: 0x2ACA4C8 Offset: 0x2ACA4C8 VA: 0x2ACA4C8
	|-ArraySortHelper<KeyValuePair<int, short>>.SwapIfGreater
	|
	|-RVA: 0x2ACBB2C Offset: 0x2ACBB2C VA: 0x2ACBB2C
	|-ArraySortHelper<KeyValuePair<int, int>>.SwapIfGreater
	|
	|-RVA: 0x2ACD1BC Offset: 0x2ACD1BC VA: 0x2ACD1BC
	|-ArraySortHelper<KeyValuePair<int, object>>.SwapIfGreater
	|
	|-RVA: 0x2ACE8EC Offset: 0x2ACE8EC VA: 0x2ACE8EC
	|-ArraySortHelper<KeyValuePair<int, float>>.SwapIfGreater
	|
	|-RVA: 0x2ACFF7C Offset: 0x2ACFF7C VA: 0x2ACFF7C
	|-ArraySortHelper<KeyValuePair<object, object>>.SwapIfGreater
	|
	|-RVA: 0x2AD16D8 Offset: 0x2AD16D8 VA: 0x2AD16D8
	|-ArraySortHelper<KeyValuePair<object, float>>.SwapIfGreater
	|
	|-RVA: 0x2AD2E08 Offset: 0x2AD2E08 VA: 0x2AD2E08
	|-ArraySortHelper<KeyValuePair<float, int>>.SwapIfGreater
	|
	|-RVA: 0x2AD446C Offset: 0x2AD446C VA: 0x2AD446C
	|-ArraySortHelper<DateTime>.SwapIfGreater
	|
	|-RVA: 0x2AD5AFC Offset: 0x2AD5AFC VA: 0x2AD5AFC
	|-ArraySortHelper<DateTimeOffset>.SwapIfGreater
	|
	|-RVA: 0x2AD7258 Offset: 0x2AD7258 VA: 0x2AD7258
	|-ArraySortHelper<Decimal>.SwapIfGreater
	|
	|-RVA: 0x2AD8990 Offset: 0x2AD8990 VA: 0x2AD8990
	|-ArraySortHelper<double>.SwapIfGreater
	|
	|-RVA: 0x2ADA014 Offset: 0x2ADA014 VA: 0x2ADA014
	|-ArraySortHelper<ZipGenericExtraField>.SwapIfGreater
	|
	|-RVA: 0x2ADB744 Offset: 0x2ADB744 VA: 0x2ADB744
	|-ArraySortHelper<short>.SwapIfGreater
	|
	|-RVA: 0x2ADCDA8 Offset: 0x2ADCDA8 VA: 0x2ADCDA8
	|-ArraySortHelper<int>.SwapIfGreater
	|
	|-RVA: 0x2ADE40C Offset: 0x2ADE40C VA: 0x2ADE40C
	|-ArraySortHelper<Int32Enum>.SwapIfGreater
	|
	|-RVA: 0x2ADFA70 Offset: 0x2ADFA70 VA: 0x2ADFA70
	|-ArraySortHelper<long>.SwapIfGreater
	|
	|-RVA: 0x2AE10D4 Offset: 0x2AE10D4 VA: 0x2AE10D4
	|-ArraySortHelper<IntPtr>.SwapIfGreater
	|
	|-RVA: 0x2AE2764 Offset: 0x2AE2764 VA: 0x2AE2764
	|-ArraySortHelper<InterpretedFrameInfo>.SwapIfGreater
	|
	|-RVA: 0x2AE3E94 Offset: 0x2AE3E94 VA: 0x2AE3E94
	|-ArraySortHelper<object>.SwapIfGreater
	|
	|-RVA: 0x2A2C894 Offset: 0x2A2C894 VA: 0x2A2C894
	|-ArraySortHelper<sbyte>.SwapIfGreater
	|
	|-RVA: 0x2A2DF00 Offset: 0x2A2DF00 VA: 0x2A2DF00
	|-ArraySortHelper<float>.SwapIfGreater
	|
	|-RVA: 0x2A2F558 Offset: 0x2A2F558 VA: 0x2A2F558
	|-ArraySortHelper<TimeSpan>.SwapIfGreater
	|
	|-RVA: 0x2A30BBC Offset: 0x2A30BBC VA: 0x2A30BBC
	|-ArraySortHelper<ushort>.SwapIfGreater
	|
	|-RVA: 0x2A32220 Offset: 0x2A32220 VA: 0x2A32220
	|-ArraySortHelper<uint>.SwapIfGreater
	|
	|-RVA: 0x2A33884 Offset: 0x2A33884 VA: 0x2A33884
	|-ArraySortHelper<ulong>.SwapIfGreater
	|
	|-RVA: 0x2A34F14 Offset: 0x2A34F14 VA: 0x2A34F14
	|-ArraySortHelper<ValueTuple<int, object>>.SwapIfGreater
	|
	|-RVA: 0x2A366D8 Offset: 0x2A366D8 VA: 0x2A366D8
	|-ArraySortHelper<ValueTuple<object, ValueTuple<object, int>>>.SwapIfGreater
	|
	|-RVA: 0x2A38010 Offset: 0x2A38010 VA: 0x2A38010
	|-ArraySortHelper<RangePositionInfo>.SwapIfGreater
	|
	|-RVA: 0x2A3976C Offset: 0x2A3976C VA: 0x2A3976C
	|-ArraySortHelper<XmlSchemaObjectTable.XmlSchemaObjectEntry>.SwapIfGreater
	|
	|-RVA: 0x2A3AF30 Offset: 0x2A3AF30 VA: 0x2A3AF30
	|-ArraySortHelper<TexturePacker.SpriteData>.SwapIfGreater
	|
	|-RVA: 0x2A3C914 Offset: 0x2A3C914 VA: 0x2A3C914
	|-ArraySortHelper<Settings.NotificationProfile>.SwapIfGreater
	|
	|-RVA: 0x2A3E29C Offset: 0x2A3E29C VA: 0x2A3E29C
	|-ArraySortHelper<AnimatorClipInfo>.SwapIfGreater
	|
	|-RVA: 0x2A3F92C Offset: 0x2A3F92C VA: 0x2A3F92C
	|-ArraySortHelper<BeforeRenderHelper.OrderBlock>.SwapIfGreater
	|
	|-RVA: 0x2A4105C Offset: 0x2A4105C VA: 0x2A4105C
	|-ArraySortHelper<Color32>.SwapIfGreater
	|
	|-RVA: 0x2A42730 Offset: 0x2A42730 VA: 0x2A42730
	|-ArraySortHelper<Color>.SwapIfGreater
	|
	|-RVA: 0x2A43FA0 Offset: 0x2A43FA0 VA: 0x2A43FA0
	|-ArraySortHelper<RaycastResult>.SwapIfGreater
	|
	|-RVA: 0x2A45954 Offset: 0x2A45954 VA: 0x2A45954
	|-ArraySortHelper<RenderGraphMutableResource>.SwapIfGreater
	|
	|-RVA: 0x2A471FC Offset: 0x2A471FC VA: 0x2A471FC
	|-ArraySortHelper<RenderGraphResource>.SwapIfGreater
	|
	|-RVA: 0x2A488F4 Offset: 0x2A488F4 VA: 0x2A488F4
	|-ArraySortHelper<ContourVertex>.SwapIfGreater
	|
	|-RVA: 0x2A4A298 Offset: 0x2A4A298 VA: 0x2A4A298
	|-ArraySortHelper<ShadowUtility.Edge>.SwapIfGreater
	|
	|-RVA: 0x2A0C284 Offset: 0x2A0C284 VA: 0x2A0C284
	|-ArraySortHelper<GradientAlphaKey>.SwapIfGreater
	|
	|-RVA: 0x2A0DA14 Offset: 0x2A0DA14 VA: 0x2A0DA14
	|-ArraySortHelper<GradientColorKey>.SwapIfGreater
	|
	|-RVA: 0x2A0F3B4 Offset: 0x2A0F3B4 VA: 0x2A0F3B4
	|-ArraySortHelper<Matrix4x4>.SwapIfGreater
	|
	|-RVA: 0x2A10D24 Offset: 0x2A10D24 VA: 0x2A10D24
	|-ArraySortHelper<Playable>.SwapIfGreater
	|
	|-RVA: 0x2A124A8 Offset: 0x2A124A8 VA: 0x2A124A8
	|-ArraySortHelper<PlayableBinding>.SwapIfGreater
	|
	|-RVA: 0x2A13CD8 Offset: 0x2A13CD8 VA: 0x2A13CD8
	|-ArraySortHelper<Quaternion>.SwapIfGreater
	|
	|-RVA: 0x2A15544 Offset: 0x2A15544 VA: 0x2A15544
	|-ArraySortHelper<RaycastHit2D>.SwapIfGreater
	|
	|-RVA: 0x2A16F08 Offset: 0x2A16F08 VA: 0x2A16F08
	|-ArraySortHelper<RaycastHit>.SwapIfGreater
	|
	|-RVA: 0x2A1888C Offset: 0x2A1888C VA: 0x2A1888C
	|-ArraySortHelper<ShaderTagId>.SwapIfGreater
	|
	|-RVA: 0x2A19F20 Offset: 0x2A19F20 VA: 0x2A19F20
	|-ArraySortHelper<GlyphRect>.SwapIfGreater
	|
	|-RVA: 0x2A1B6E4 Offset: 0x2A1B6E4 VA: 0x2A1B6E4
	|-ArraySortHelper<AnimationOutputWeightProcessor.WeightInfo>.SwapIfGreater
	|
	|-RVA: 0x2A1D0A4 Offset: 0x2A1D0A4 VA: 0x2A1D0A4
	|-ArraySortHelper<IntervalTreeNode>.SwapIfGreater
	|
	|-RVA: 0x2A1EA44 Offset: 0x2A1EA44 VA: 0x2A1EA44
	|-ArraySortHelper<IntervalTree.Entry<object>>.SwapIfGreater
	|
	|-RVA: 0x2A203E4 Offset: 0x2A203E4 VA: 0x2A203E4
	|-ArraySortHelper<TimeNotificationBehaviour.NotificationEntry>.SwapIfGreater
	|
	|-RVA: 0x2A21D44 Offset: 0x2A21D44 VA: 0x2A21D44
	|-ArraySortHelper<UICharInfo>.SwapIfGreater
	|
	|-RVA: 0x2A235B0 Offset: 0x2A235B0 VA: 0x2A235B0
	|-ArraySortHelper<UILineInfo>.SwapIfGreater
	|
	|-RVA: 0x2A24D78 Offset: 0x2A24D78 VA: 0x2A24D78
	|-ArraySortHelper<UIVertex>.SwapIfGreater
	|
	|-RVA: 0x2A2678C Offset: 0x2A2678C VA: 0x2A2678C
	|-ArraySortHelper<UnitySynchronizationContext.WorkRequest>.SwapIfGreater
	|
	|-RVA: 0x2A280C0 Offset: 0x2A280C0 VA: 0x2A280C0
	|-ArraySortHelper<Vector2>.SwapIfGreater
	|
	|-RVA: 0x2A29810 Offset: 0x2A29810 VA: 0x2A29810
	|-ArraySortHelper<Vector3>.SwapIfGreater
	|
	|-RVA: 0x2A2B0BC Offset: 0x2A2B0BC VA: 0x2A2B0BC
	|-ArraySortHelper<Vector4>.SwapIfGreater
	|
	|-RVA: 0x27F9FBC Offset: 0x27F9FBC VA: 0x27F9FBC
	|-ArraySortHelper<paragraph>.SwapIfGreater
	*/

	// RVA: -1 Offset: -1
	private static void Swap(T[] a, int i, int j) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27A2654 Offset: 0x27A2654 VA: 0x27A2654
	|-ArraySortHelper<BidStackData>.Swap
	|
	|-RVA: 0x27A3F28 Offset: 0x27A3F28 VA: 0x27A3F28
	|-ArraySortHelper<ButtonInfo>.Swap
	|
	|-RVA: 0x27A572C Offset: 0x27A572C VA: 0x27A572C
	|-ArraySortHelper<CandleChartData.CandleValue>.Swap
	|
	|-RVA: 0x27A6FF0 Offset: 0x27A6FF0 VA: 0x27A6FF0
	|-ArraySortHelper<DoubleVector2>.Swap
	|
	|-RVA: 0x27A8788 Offset: 0x27A8788 VA: 0x27A8788
	|-ArraySortHelper<DoubleVector3>.Swap
	|
	|-RVA: 0x27AA07C Offset: 0x27AA07C VA: 0x27AA07C
	|-ArraySortHelper<MixedSeriesGenericValue>.Swap
	|
	|-RVA: 0x27AB97C Offset: 0x27AB97C VA: 0x27AB97C
	|-ArraySortHelper<ChosenLeague.ClubValue>.Swap
	|
	|-RVA: 0x27AD034 Offset: 0x27AD034 VA: 0x27AD034
	|-ArraySortHelper<CameraState.CustomBlendable>.Swap
	|
	|-RVA: 0x2A69838 Offset: 0x2A69838 VA: 0x2A69838
	|-ArraySortHelper<CinemachineClearShot.Pair>.Swap
	|
	|-RVA: 0x2A6AE9C Offset: 0x2A6AE9C VA: 0x2A6AE9C
	|-ArraySortHelper<CinemachineStateDrivenCamera.HashPair>.Swap
	|
	|-RVA: 0x2A6C538 Offset: 0x2A6C538 VA: 0x2A6C538
	|-ArraySortHelper<CupTeamsInfo>.Swap
	|
	|-RVA: 0x2A6DE54 Offset: 0x2A6DE54 VA: 0x2A6DE54
	|-ArraySortHelper<GifImageDesc>.Swap
	|
	|-RVA: 0x2A6F6D4 Offset: 0x2A6F6D4 VA: 0x2A6F6D4
	|-ArraySortHelper<LeagueWeekNumInfo>.Swap
	|
	|-RVA: 0x2A70E44 Offset: 0x2A70E44 VA: 0x2A70E44
	|-ArraySortHelper<JsonPosition>.Swap
	|
	|-RVA: 0x2A7272C Offset: 0x2A7272C VA: 0x2A7272C
	|-ArraySortHelper<StructMultiKey<object, object>>.Swap
	|
	|-RVA: 0x2A73F40 Offset: 0x2A73F40 VA: 0x2A73F40
	|-ArraySortHelper<BIHNode>.Swap
	|
	|-RVA: 0x2A758E8 Offset: 0x2A758E8 VA: 0x2A758E8
	|-ArraySortHelper<DFNode>.Swap
	|
	|-RVA: 0x2A771AC Offset: 0x2A771AC VA: 0x2A771AC
	|-ArraySortHelper<HalfEdgeMesh.Face>.Swap
	|
	|-RVA: 0x2A7891C Offset: 0x2A7891C VA: 0x2A7891C
	|-ArraySortHelper<HalfEdgeMesh.HalfEdge>.Swap
	|
	|-RVA: 0x2A7A2BC Offset: 0x2A7A2BC VA: 0x2A7A2BC
	|-ArraySortHelper<HalfEdgeMesh.Vertex>.Swap
	|
	|-RVA: 0x2A7BBA4 Offset: 0x2A7BBA4 VA: 0x2A7BBA4
	|-ArraySortHelper<StructuralConstraint>.Swap
	|
	|-RVA: 0x2A7D33C Offset: 0x2A7D33C VA: 0x2A7D33C
	|-ArraySortHelper<PlayerConcernDebug.ClubConcernCount>.Swap
	|
	|-RVA: 0x2A7EB18 Offset: 0x2A7EB18 VA: 0x2A7EB18
	|-ArraySortHelper<SQLiteConnection.IndexedColumn>.Swap
	|
	|-RVA: 0x2A80230 Offset: 0x2A80230 VA: 0x2A80230
	|-ArraySortHelper<bool>.Swap
	|
	|-RVA: 0x2A818C8 Offset: 0x2A818C8 VA: 0x2A818C8
	|-ArraySortHelper<byte>.Swap
	|
	|-RVA: 0x2A82F2C Offset: 0x2A82F2C VA: 0x2A82F2C
	|-ArraySortHelper<char>.Swap
	|
	|-RVA: 0x2A845E4 Offset: 0x2A845E4 VA: 0x2A845E4
	|-ArraySortHelper<DictionaryEntry>.Swap
	|
	|-RVA: 0x2A85D40 Offset: 0x2A85D40 VA: 0x2A85D40
	|-ArraySortHelper<KeyValuePair<DateTime, object>>.Swap
	|
	|-RVA: 0x2A8749C Offset: 0x2A8749C VA: 0x2A8749C
	|-ArraySortHelper<KeyValuePair<short, object>>.Swap
	|
	|-RVA: 0x2AC782C Offset: 0x2AC782C VA: 0x2AC782C
	|-ArraySortHelper<KeyValuePair<int, byte>>.Swap
	|
	|-RVA: 0x2AC8EE4 Offset: 0x2AC8EE4 VA: 0x2AC8EE4
	|-ArraySortHelper<KeyValuePair<int, DateTime>>.Swap
	|
	|-RVA: 0x2ACA5EC Offset: 0x2ACA5EC VA: 0x2ACA5EC
	|-ArraySortHelper<KeyValuePair<int, short>>.Swap
	|
	|-RVA: 0x2ACBC50 Offset: 0x2ACBC50 VA: 0x2ACBC50
	|-ArraySortHelper<KeyValuePair<int, int>>.Swap
	|
	|-RVA: 0x2ACD308 Offset: 0x2ACD308 VA: 0x2ACD308
	|-ArraySortHelper<KeyValuePair<int, object>>.Swap
	|
	|-RVA: 0x2ACEA10 Offset: 0x2ACEA10 VA: 0x2ACEA10
	|-ArraySortHelper<KeyValuePair<int, float>>.Swap
	|
	|-RVA: 0x2AD00C8 Offset: 0x2AD00C8 VA: 0x2AD00C8
	|-ArraySortHelper<KeyValuePair<object, object>>.Swap
	|
	|-RVA: 0x2AD1824 Offset: 0x2AD1824 VA: 0x2AD1824
	|-ArraySortHelper<KeyValuePair<object, float>>.Swap
	|
	|-RVA: 0x2AD2F2C Offset: 0x2AD2F2C VA: 0x2AD2F2C
	|-ArraySortHelper<KeyValuePair<float, int>>.Swap
	|
	|-RVA: 0x2AD4590 Offset: 0x2AD4590 VA: 0x2AD4590
	|-ArraySortHelper<DateTime>.Swap
	|
	|-RVA: 0x2AD5C48 Offset: 0x2AD5C48 VA: 0x2AD5C48
	|-ArraySortHelper<DateTimeOffset>.Swap
	|
	|-RVA: 0x2AD73A4 Offset: 0x2AD73A4 VA: 0x2AD73A4
	|-ArraySortHelper<Decimal>.Swap
	|
	|-RVA: 0x2AD8AB0 Offset: 0x2AD8AB0 VA: 0x2AD8AB0
	|-ArraySortHelper<double>.Swap
	|
	|-RVA: 0x2ADA160 Offset: 0x2ADA160 VA: 0x2ADA160
	|-ArraySortHelper<ZipGenericExtraField>.Swap
	|
	|-RVA: 0x2ADB868 Offset: 0x2ADB868 VA: 0x2ADB868
	|-ArraySortHelper<short>.Swap
	|
	|-RVA: 0x2ADCECC Offset: 0x2ADCECC VA: 0x2ADCECC
	|-ArraySortHelper<int>.Swap
	|
	|-RVA: 0x2ADE530 Offset: 0x2ADE530 VA: 0x2ADE530
	|-ArraySortHelper<Int32Enum>.Swap
	|
	|-RVA: 0x2ADFB94 Offset: 0x2ADFB94 VA: 0x2ADFB94
	|-ArraySortHelper<long>.Swap
	|
	|-RVA: 0x2AE11F8 Offset: 0x2AE11F8 VA: 0x2AE11F8
	|-ArraySortHelper<IntPtr>.Swap
	|
	|-RVA: 0x2AE28B0 Offset: 0x2AE28B0 VA: 0x2AE28B0
	|-ArraySortHelper<InterpretedFrameInfo>.Swap
	|
	|-RVA: 0x2AE3FB8 Offset: 0x2AE3FB8 VA: 0x2AE3FB8
	|-ArraySortHelper<object>.Swap
	|
	|-RVA: 0x2A2C9B8 Offset: 0x2A2C9B8 VA: 0x2A2C9B8
	|-ArraySortHelper<sbyte>.Swap
	|
	|-RVA: 0x2A2E020 Offset: 0x2A2E020 VA: 0x2A2E020
	|-ArraySortHelper<float>.Swap
	|
	|-RVA: 0x2A2F67C Offset: 0x2A2F67C VA: 0x2A2F67C
	|-ArraySortHelper<TimeSpan>.Swap
	|
	|-RVA: 0x2A30CE0 Offset: 0x2A30CE0 VA: 0x2A30CE0
	|-ArraySortHelper<ushort>.Swap
	|
	|-RVA: 0x2A32344 Offset: 0x2A32344 VA: 0x2A32344
	|-ArraySortHelper<uint>.Swap
	|
	|-RVA: 0x2A339A8 Offset: 0x2A339A8 VA: 0x2A339A8
	|-ArraySortHelper<ulong>.Swap
	|
	|-RVA: 0x2A35060 Offset: 0x2A35060 VA: 0x2A35060
	|-ArraySortHelper<ValueTuple<int, object>>.Swap
	|
	|-RVA: 0x2A36874 Offset: 0x2A36874 VA: 0x2A36874
	|-ArraySortHelper<ValueTuple<object, ValueTuple<object, int>>>.Swap
	|
	|-RVA: 0x2A3815C Offset: 0x2A3815C VA: 0x2A3815C
	|-ArraySortHelper<RangePositionInfo>.Swap
	|
	|-RVA: 0x2A398B8 Offset: 0x2A398B8 VA: 0x2A398B8
	|-ArraySortHelper<XmlSchemaObjectTable.XmlSchemaObjectEntry>.Swap
	|
	|-RVA: 0x2A3B0D4 Offset: 0x2A3B0D4 VA: 0x2A3B0D4
	|-ArraySortHelper<TexturePacker.SpriteData>.Swap
	|
	|-RVA: 0x2A3CAB8 Offset: 0x2A3CAB8 VA: 0x2A3CAB8
	|-ArraySortHelper<Settings.NotificationProfile>.Swap
	|
	|-RVA: 0x2A3E3C0 Offset: 0x2A3E3C0 VA: 0x2A3E3C0
	|-ArraySortHelper<AnimatorClipInfo>.Swap
	|
	|-RVA: 0x2A3FA78 Offset: 0x2A3FA78 VA: 0x2A3FA78
	|-ArraySortHelper<BeforeRenderHelper.OrderBlock>.Swap
	|
	|-RVA: 0x2A41180 Offset: 0x2A41180 VA: 0x2A41180
	|-ArraySortHelper<Color32>.Swap
	|
	|-RVA: 0x2A42898 Offset: 0x2A42898 VA: 0x2A42898
	|-ArraySortHelper<Color>.Swap
	|
	|-RVA: 0x2A44144 Offset: 0x2A44144 VA: 0x2A44144
	|-ArraySortHelper<RaycastResult>.Swap
	|
	|-RVA: 0x2A45ACC Offset: 0x2A45ACC VA: 0x2A45ACC
	|-ArraySortHelper<RenderGraphMutableResource>.Swap
	|
	|-RVA: 0x2A47320 Offset: 0x2A47320 VA: 0x2A47320
	|-ArraySortHelper<RenderGraphResource>.Swap
	|
	|-RVA: 0x2A48A90 Offset: 0x2A48A90 VA: 0x2A48A90
	|-ArraySortHelper<ContourVertex>.Swap
	|
	|-RVA: 0x2A4A444 Offset: 0x2A4A444 VA: 0x2A4A444
	|-ArraySortHelper<ShadowUtility.Edge>.Swap
	|
	|-RVA: 0x2A0C3C4 Offset: 0x2A0C3C4 VA: 0x2A0C3C4
	|-ArraySortHelper<GradientAlphaKey>.Swap
	|
	|-RVA: 0x2A0DBB0 Offset: 0x2A0DBB0 VA: 0x2A0DBB0
	|-ArraySortHelper<GradientColorKey>.Swap
	|
	|-RVA: 0x2A0F558 Offset: 0x2A0F558 VA: 0x2A0F558
	|-ArraySortHelper<Matrix4x4>.Swap
	|
	|-RVA: 0x2A10E70 Offset: 0x2A10E70 VA: 0x2A10E70
	|-ArraySortHelper<Playable>.Swap
	|
	|-RVA: 0x2A12608 Offset: 0x2A12608 VA: 0x2A12608
	|-ArraySortHelper<PlayableBinding>.Swap
	|
	|-RVA: 0x2A13E40 Offset: 0x2A13E40 VA: 0x2A13E40
	|-ArraySortHelper<Quaternion>.Swap
	|
	|-RVA: 0x2A156E4 Offset: 0x2A156E4 VA: 0x2A156E4
	|-ArraySortHelper<RaycastHit2D>.Swap
	|
	|-RVA: 0x2A170B8 Offset: 0x2A170B8 VA: 0x2A170B8
	|-ArraySortHelper<RaycastHit>.Swap
	|
	|-RVA: 0x2A189B0 Offset: 0x2A189B0 VA: 0x2A189B0
	|-ArraySortHelper<ShaderTagId>.Swap
	|
	|-RVA: 0x2A1A06C Offset: 0x2A1A06C VA: 0x2A1A06C
	|-ArraySortHelper<GlyphRect>.Swap
	|
	|-RVA: 0x2A1B884 Offset: 0x2A1B884 VA: 0x2A1B884
	|-ArraySortHelper<AnimationOutputWeightProcessor.WeightInfo>.Swap
	|
	|-RVA: 0x2A1D240 Offset: 0x2A1D240 VA: 0x2A1D240
	|-ArraySortHelper<IntervalTreeNode>.Swap
	|
	|-RVA: 0x2A1EBE0 Offset: 0x2A1EBE0 VA: 0x2A1EBE0
	|-ArraySortHelper<IntervalTree.Entry<object>>.Swap
	|
	|-RVA: 0x2A20580 Offset: 0x2A20580 VA: 0x2A20580
	|-ArraySortHelper<TimeNotificationBehaviour.NotificationEntry>.Swap
	|
	|-RVA: 0x2A21ECC Offset: 0x2A21ECC VA: 0x2A21ECC
	|-ArraySortHelper<UICharInfo>.Swap
	|
	|-RVA: 0x2A236FC Offset: 0x2A236FC VA: 0x2A236FC
	|-ArraySortHelper<UILineInfo>.Swap
	|
	|-RVA: 0x2A24F1C Offset: 0x2A24F1C VA: 0x2A24F1C
	|-ArraySortHelper<UIVertex>.Swap
	|
	|-RVA: 0x2A26928 Offset: 0x2A26928 VA: 0x2A26928
	|-ArraySortHelper<UnitySynchronizationContext.WorkRequest>.Swap
	|
	|-RVA: 0x2A28200 Offset: 0x2A28200 VA: 0x2A28200
	|-ArraySortHelper<Vector2>.Swap
	|
	|-RVA: 0x2A29998 Offset: 0x2A29998 VA: 0x2A29998
	|-ArraySortHelper<Vector3>.Swap
	|
	|-RVA: 0x2A2B224 Offset: 0x2A2B224 VA: 0x2A2B224
	|-ArraySortHelper<Vector4>.Swap
	|
	|-RVA: 0x27FA158 Offset: 0x27FA158 VA: 0x27FA158
	|-ArraySortHelper<paragraph>.Swap
	*/

	// RVA: -1 Offset: -1
	internal static void IntrospectiveSort(T[] keys, int left, int length, Comparison<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27A2708 Offset: 0x27A2708 VA: 0x27A2708
	|-ArraySortHelper<BidStackData>.IntrospectiveSort
	|
	|-RVA: 0x27A3F8C Offset: 0x27A3F8C VA: 0x27A3F8C
	|-ArraySortHelper<ButtonInfo>.IntrospectiveSort
	|
	|-RVA: 0x27A57E0 Offset: 0x27A57E0 VA: 0x27A57E0
	|-ArraySortHelper<CandleChartData.CandleValue>.IntrospectiveSort
	|
	|-RVA: 0x27A7054 Offset: 0x27A7054 VA: 0x27A7054
	|-ArraySortHelper<DoubleVector2>.IntrospectiveSort
	|
	|-RVA: 0x27A8814 Offset: 0x27A8814 VA: 0x27A8814
	|-ArraySortHelper<DoubleVector3>.IntrospectiveSort
	|
	|-RVA: 0x27AA158 Offset: 0x27AA158 VA: 0x27AA158
	|-ArraySortHelper<MixedSeriesGenericValue>.IntrospectiveSort
	|
	|-RVA: 0x27AB9E0 Offset: 0x27AB9E0 VA: 0x27AB9E0
	|-ArraySortHelper<ChosenLeague.ClubValue>.IntrospectiveSort
	|
	|-RVA: 0x27AD098 Offset: 0x27AD098 VA: 0x27AD098
	|-ArraySortHelper<CameraState.CustomBlendable>.IntrospectiveSort
	|
	|-RVA: 0x2A6989C Offset: 0x2A6989C VA: 0x2A6989C
	|-ArraySortHelper<CinemachineClearShot.Pair>.IntrospectiveSort
	|
	|-RVA: 0x2A6AF00 Offset: 0x2A6AF00 VA: 0x2A6AF00
	|-ArraySortHelper<CinemachineStateDrivenCamera.HashPair>.IntrospectiveSort
	|
	|-RVA: 0x2A6C5BC Offset: 0x2A6C5BC VA: 0x2A6C5BC
	|-ArraySortHelper<CupTeamsInfo>.IntrospectiveSort
	|
	|-RVA: 0x2A6DF08 Offset: 0x2A6DF08 VA: 0x2A6DF08
	|-ArraySortHelper<GifImageDesc>.IntrospectiveSort
	|
	|-RVA: 0x2A6F738 Offset: 0x2A6F738 VA: 0x2A6F738
	|-ArraySortHelper<LeagueWeekNumInfo>.IntrospectiveSort
	|
	|-RVA: 0x2A70EF4 Offset: 0x2A70EF4 VA: 0x2A70EF4
	|-ArraySortHelper<JsonPosition>.IntrospectiveSort
	|
	|-RVA: 0x2A72790 Offset: 0x2A72790 VA: 0x2A72790
	|-ArraySortHelper<StructMultiKey<object, object>>.IntrospectiveSort
	|
	|-RVA: 0x2A73FF0 Offset: 0x2A73FF0 VA: 0x2A73FF0
	|-ArraySortHelper<BIHNode>.IntrospectiveSort
	|
	|-RVA: 0x2A759A0 Offset: 0x2A759A0 VA: 0x2A759A0
	|-ArraySortHelper<DFNode>.IntrospectiveSort
	|
	|-RVA: 0x2A77210 Offset: 0x2A77210 VA: 0x2A77210
	|-ArraySortHelper<HalfEdgeMesh.Face>.IntrospectiveSort
	|
	|-RVA: 0x2A789CC Offset: 0x2A789CC VA: 0x2A789CC
	|-ArraySortHelper<HalfEdgeMesh.HalfEdge>.IntrospectiveSort
	|
	|-RVA: 0x2A7A36C Offset: 0x2A7A36C VA: 0x2A7A36C
	|-ArraySortHelper<HalfEdgeMesh.Vertex>.IntrospectiveSort
	|
	|-RVA: 0x2A7BC08 Offset: 0x2A7BC08 VA: 0x2A7BC08
	|-ArraySortHelper<StructuralConstraint>.IntrospectiveSort
	|
	|-RVA: 0x2A7D3C8 Offset: 0x2A7D3C8 VA: 0x2A7D3C8
	|-ArraySortHelper<PlayerConcernDebug.ClubConcernCount>.IntrospectiveSort
	|
	|-RVA: 0x2A7EB7C Offset: 0x2A7EB7C VA: 0x2A7EB7C
	|-ArraySortHelper<SQLiteConnection.IndexedColumn>.IntrospectiveSort
	|
	|-RVA: 0x2A80294 Offset: 0x2A80294 VA: 0x2A80294
	|-ArraySortHelper<bool>.IntrospectiveSort
	|
	|-RVA: 0x2A8192C Offset: 0x2A8192C VA: 0x2A8192C
	|-ArraySortHelper<byte>.IntrospectiveSort
	|
	|-RVA: 0x2A82F90 Offset: 0x2A82F90 VA: 0x2A82F90
	|-ArraySortHelper<char>.IntrospectiveSort
	|
	|-RVA: 0x2A84648 Offset: 0x2A84648 VA: 0x2A84648
	|-ArraySortHelper<DictionaryEntry>.IntrospectiveSort
	|
	|-RVA: 0x2A85DA4 Offset: 0x2A85DA4 VA: 0x2A85DA4
	|-ArraySortHelper<KeyValuePair<DateTime, object>>.IntrospectiveSort
	|
	|-RVA: 0x2A87500 Offset: 0x2A87500 VA: 0x2A87500
	|-ArraySortHelper<KeyValuePair<short, object>>.IntrospectiveSort
	|
	|-RVA: 0x2AC7890 Offset: 0x2AC7890 VA: 0x2AC7890
	|-ArraySortHelper<KeyValuePair<int, byte>>.IntrospectiveSort
	|
	|-RVA: 0x2AC8F48 Offset: 0x2AC8F48 VA: 0x2AC8F48
	|-ArraySortHelper<KeyValuePair<int, DateTime>>.IntrospectiveSort
	|
	|-RVA: 0x2ACA650 Offset: 0x2ACA650 VA: 0x2ACA650
	|-ArraySortHelper<KeyValuePair<int, short>>.IntrospectiveSort
	|
	|-RVA: 0x2ACBCB4 Offset: 0x2ACBCB4 VA: 0x2ACBCB4
	|-ArraySortHelper<KeyValuePair<int, int>>.IntrospectiveSort
	|
	|-RVA: 0x2ACD36C Offset: 0x2ACD36C VA: 0x2ACD36C
	|-ArraySortHelper<KeyValuePair<int, object>>.IntrospectiveSort
	|
	|-RVA: 0x2ACEA74 Offset: 0x2ACEA74 VA: 0x2ACEA74
	|-ArraySortHelper<KeyValuePair<int, float>>.IntrospectiveSort
	|
	|-RVA: 0x2AD012C Offset: 0x2AD012C VA: 0x2AD012C
	|-ArraySortHelper<KeyValuePair<object, object>>.IntrospectiveSort
	|
	|-RVA: 0x2AD1888 Offset: 0x2AD1888 VA: 0x2AD1888
	|-ArraySortHelper<KeyValuePair<object, float>>.IntrospectiveSort
	|
	|-RVA: 0x2AD2F90 Offset: 0x2AD2F90 VA: 0x2AD2F90
	|-ArraySortHelper<KeyValuePair<float, int>>.IntrospectiveSort
	|
	|-RVA: 0x2AD45F4 Offset: 0x2AD45F4 VA: 0x2AD45F4
	|-ArraySortHelper<DateTime>.IntrospectiveSort
	|
	|-RVA: 0x2AD5CAC Offset: 0x2AD5CAC VA: 0x2AD5CAC
	|-ArraySortHelper<DateTimeOffset>.IntrospectiveSort
	|
	|-RVA: 0x2AD7408 Offset: 0x2AD7408 VA: 0x2AD7408
	|-ArraySortHelper<Decimal>.IntrospectiveSort
	|
	|-RVA: 0x2AD8B14 Offset: 0x2AD8B14 VA: 0x2AD8B14
	|-ArraySortHelper<double>.IntrospectiveSort
	|
	|-RVA: 0x2ADA1C4 Offset: 0x2ADA1C4 VA: 0x2ADA1C4
	|-ArraySortHelper<ZipGenericExtraField>.IntrospectiveSort
	|
	|-RVA: 0x2ADB8CC Offset: 0x2ADB8CC VA: 0x2ADB8CC
	|-ArraySortHelper<short>.IntrospectiveSort
	|
	|-RVA: 0x2ADCF30 Offset: 0x2ADCF30 VA: 0x2ADCF30
	|-ArraySortHelper<int>.IntrospectiveSort
	|
	|-RVA: 0x2ADE594 Offset: 0x2ADE594 VA: 0x2ADE594
	|-ArraySortHelper<Int32Enum>.IntrospectiveSort
	|
	|-RVA: 0x2ADFBF8 Offset: 0x2ADFBF8 VA: 0x2ADFBF8
	|-ArraySortHelper<long>.IntrospectiveSort
	|
	|-RVA: 0x2AE125C Offset: 0x2AE125C VA: 0x2AE125C
	|-ArraySortHelper<IntPtr>.IntrospectiveSort
	|
	|-RVA: 0x2AE2914 Offset: 0x2AE2914 VA: 0x2AE2914
	|-ArraySortHelper<InterpretedFrameInfo>.IntrospectiveSort
	|
	|-RVA: 0x2AE401C Offset: 0x2AE401C VA: 0x2AE401C
	|-ArraySortHelper<object>.IntrospectiveSort
	|
	|-RVA: 0x2A2CA1C Offset: 0x2A2CA1C VA: 0x2A2CA1C
	|-ArraySortHelper<sbyte>.IntrospectiveSort
	|
	|-RVA: 0x2A2E084 Offset: 0x2A2E084 VA: 0x2A2E084
	|-ArraySortHelper<float>.IntrospectiveSort
	|
	|-RVA: 0x2A2F6E0 Offset: 0x2A2F6E0 VA: 0x2A2F6E0
	|-ArraySortHelper<TimeSpan>.IntrospectiveSort
	|
	|-RVA: 0x2A30D44 Offset: 0x2A30D44 VA: 0x2A30D44
	|-ArraySortHelper<ushort>.IntrospectiveSort
	|
	|-RVA: 0x2A323A8 Offset: 0x2A323A8 VA: 0x2A323A8
	|-ArraySortHelper<uint>.IntrospectiveSort
	|
	|-RVA: 0x2A33A0C Offset: 0x2A33A0C VA: 0x2A33A0C
	|-ArraySortHelper<ulong>.IntrospectiveSort
	|
	|-RVA: 0x2A350C4 Offset: 0x2A350C4 VA: 0x2A350C4
	|-ArraySortHelper<ValueTuple<int, object>>.IntrospectiveSort
	|
	|-RVA: 0x2A36924 Offset: 0x2A36924 VA: 0x2A36924
	|-ArraySortHelper<ValueTuple<object, ValueTuple<object, int>>>.IntrospectiveSort
	|
	|-RVA: 0x2A381C0 Offset: 0x2A381C0 VA: 0x2A381C0
	|-ArraySortHelper<RangePositionInfo>.IntrospectiveSort
	|
	|-RVA: 0x2A3991C Offset: 0x2A3991C VA: 0x2A3991C
	|-ArraySortHelper<XmlSchemaObjectTable.XmlSchemaObjectEntry>.IntrospectiveSort
	|
	|-RVA: 0x2A3B18C Offset: 0x2A3B18C VA: 0x2A3B18C
	|-ArraySortHelper<TexturePacker.SpriteData>.IntrospectiveSort
	|
	|-RVA: 0x2A3CB9C Offset: 0x2A3CB9C VA: 0x2A3CB9C
	|-ArraySortHelper<Settings.NotificationProfile>.IntrospectiveSort
	|
	|-RVA: 0x2A3E424 Offset: 0x2A3E424 VA: 0x2A3E424
	|-ArraySortHelper<AnimatorClipInfo>.IntrospectiveSort
	|
	|-RVA: 0x2A3FADC Offset: 0x2A3FADC VA: 0x2A3FADC
	|-ArraySortHelper<BeforeRenderHelper.OrderBlock>.IntrospectiveSort
	|
	|-RVA: 0x2A411E8 Offset: 0x2A411E8 VA: 0x2A411E8
	|-ArraySortHelper<Color32>.IntrospectiveSort
	|
	|-RVA: 0x2A428FC Offset: 0x2A428FC VA: 0x2A428FC
	|-ArraySortHelper<Color>.IntrospectiveSort
	|
	|-RVA: 0x2A44220 Offset: 0x2A44220 VA: 0x2A44220
	|-ArraySortHelper<RaycastResult>.IntrospectiveSort
	|
	|-RVA: 0x2A45B58 Offset: 0x2A45B58 VA: 0x2A45B58
	|-ArraySortHelper<RenderGraphMutableResource>.IntrospectiveSort
	|
	|-RVA: 0x2A47384 Offset: 0x2A47384 VA: 0x2A47384
	|-ArraySortHelper<RenderGraphResource>.IntrospectiveSort
	|
	|-RVA: 0x2A48B40 Offset: 0x2A48B40 VA: 0x2A48B40
	|-ArraySortHelper<ContourVertex>.IntrospectiveSort
	|
	|-RVA: 0x2A4A500 Offset: 0x2A4A500 VA: 0x2A4A500
	|-ArraySortHelper<ShadowUtility.Edge>.IntrospectiveSort
	|
	|-RVA: 0x2A0C428 Offset: 0x2A0C428 VA: 0x2A0C428
	|-ArraySortHelper<GradientAlphaKey>.IntrospectiveSort
	|
	|-RVA: 0x2A0DC60 Offset: 0x2A0DC60 VA: 0x2A0DC60
	|-ArraySortHelper<GradientColorKey>.IntrospectiveSort
	|
	|-RVA: 0x2A0F610 Offset: 0x2A0F610 VA: 0x2A0F610
	|-ArraySortHelper<Matrix4x4>.IntrospectiveSort
	|
	|-RVA: 0x2A10ED4 Offset: 0x2A10ED4 VA: 0x2A10ED4
	|-ArraySortHelper<Playable>.IntrospectiveSort
	|
	|-RVA: 0x2A12694 Offset: 0x2A12694 VA: 0x2A12694
	|-ArraySortHelper<PlayableBinding>.IntrospectiveSort
	|
	|-RVA: 0x2A13EA4 Offset: 0x2A13EA4 VA: 0x2A13EA4
	|-ArraySortHelper<Quaternion>.IntrospectiveSort
	|
	|-RVA: 0x2A15798 Offset: 0x2A15798 VA: 0x2A15798
	|-ArraySortHelper<RaycastHit2D>.IntrospectiveSort
	|
	|-RVA: 0x2A17178 Offset: 0x2A17178 VA: 0x2A17178
	|-ArraySortHelper<RaycastHit>.IntrospectiveSort
	|
	|-RVA: 0x2A18A18 Offset: 0x2A18A18 VA: 0x2A18A18
	|-ArraySortHelper<ShaderTagId>.IntrospectiveSort
	|
	|-RVA: 0x2A1A0D0 Offset: 0x2A1A0D0 VA: 0x2A1A0D0
	|-ArraySortHelper<GlyphRect>.IntrospectiveSort
	|
	|-RVA: 0x2A1B938 Offset: 0x2A1B938 VA: 0x2A1B938
	|-ArraySortHelper<AnimationOutputWeightProcessor.WeightInfo>.IntrospectiveSort
	|
	|-RVA: 0x2A1D2F0 Offset: 0x2A1D2F0 VA: 0x2A1D2F0
	|-ArraySortHelper<IntervalTreeNode>.IntrospectiveSort
	|
	|-RVA: 0x2A1EC90 Offset: 0x2A1EC90 VA: 0x2A1EC90
	|-ArraySortHelper<IntervalTree.Entry<object>>.IntrospectiveSort
	|
	|-RVA: 0x2A20630 Offset: 0x2A20630 VA: 0x2A20630
	|-ArraySortHelper<TimeNotificationBehaviour.NotificationEntry>.IntrospectiveSort
	|
	|-RVA: 0x2A21F58 Offset: 0x2A21F58 VA: 0x2A21F58
	|-ArraySortHelper<UICharInfo>.IntrospectiveSort
	|
	|-RVA: 0x2A23760 Offset: 0x2A23760 VA: 0x2A23760
	|-ArraySortHelper<UILineInfo>.IntrospectiveSort
	|
	|-RVA: 0x2A24FF8 Offset: 0x2A24FF8 VA: 0x2A24FF8
	|-ArraySortHelper<UIVertex>.IntrospectiveSort
	|
	|-RVA: 0x2A269D8 Offset: 0x2A269D8 VA: 0x2A269D8
	|-ArraySortHelper<UnitySynchronizationContext.WorkRequest>.IntrospectiveSort
	|
	|-RVA: 0x2A28264 Offset: 0x2A28264 VA: 0x2A28264
	|-ArraySortHelper<Vector2>.IntrospectiveSort
	|
	|-RVA: 0x2A29A24 Offset: 0x2A29A24 VA: 0x2A29A24
	|-ArraySortHelper<Vector3>.IntrospectiveSort
	|
	|-RVA: 0x2A2B288 Offset: 0x2A2B288 VA: 0x2A2B288
	|-ArraySortHelper<Vector4>.IntrospectiveSort
	|
	|-RVA: 0x27FA208 Offset: 0x27FA208 VA: 0x27FA208
	|-ArraySortHelper<paragraph>.IntrospectiveSort
	*/

	// RVA: -1 Offset: -1
	private static void IntroSort(T[] keys, int lo, int hi, int depthLimit, Comparison<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27A27F8 Offset: 0x27A27F8 VA: 0x27A27F8
	|-ArraySortHelper<BidStackData>.IntroSort
	|
	|-RVA: 0x27A407C Offset: 0x27A407C VA: 0x27A407C
	|-ArraySortHelper<ButtonInfo>.IntroSort
	|
	|-RVA: 0x27A58D0 Offset: 0x27A58D0 VA: 0x27A58D0
	|-ArraySortHelper<CandleChartData.CandleValue>.IntroSort
	|
	|-RVA: 0x27A7144 Offset: 0x27A7144 VA: 0x27A7144
	|-ArraySortHelper<DoubleVector2>.IntroSort
	|
	|-RVA: 0x27A8904 Offset: 0x27A8904 VA: 0x27A8904
	|-ArraySortHelper<DoubleVector3>.IntroSort
	|
	|-RVA: 0x27AA248 Offset: 0x27AA248 VA: 0x27AA248
	|-ArraySortHelper<MixedSeriesGenericValue>.IntroSort
	|
	|-RVA: 0x27ABAD0 Offset: 0x27ABAD0 VA: 0x27ABAD0
	|-ArraySortHelper<ChosenLeague.ClubValue>.IntroSort
	|
	|-RVA: 0x27AD188 Offset: 0x27AD188 VA: 0x27AD188
	|-ArraySortHelper<CameraState.CustomBlendable>.IntroSort
	|
	|-RVA: 0x2A6998C Offset: 0x2A6998C VA: 0x2A6998C
	|-ArraySortHelper<CinemachineClearShot.Pair>.IntroSort
	|
	|-RVA: 0x2A6AFF0 Offset: 0x2A6AFF0 VA: 0x2A6AFF0
	|-ArraySortHelper<CinemachineStateDrivenCamera.HashPair>.IntroSort
	|
	|-RVA: 0x2A6C6AC Offset: 0x2A6C6AC VA: 0x2A6C6AC
	|-ArraySortHelper<CupTeamsInfo>.IntroSort
	|
	|-RVA: 0x2A6DFF8 Offset: 0x2A6DFF8 VA: 0x2A6DFF8
	|-ArraySortHelper<GifImageDesc>.IntroSort
	|
	|-RVA: 0x2A6F828 Offset: 0x2A6F828 VA: 0x2A6F828
	|-ArraySortHelper<LeagueWeekNumInfo>.IntroSort
	|
	|-RVA: 0x2A70FE4 Offset: 0x2A70FE4 VA: 0x2A70FE4
	|-ArraySortHelper<JsonPosition>.IntroSort
	|
	|-RVA: 0x2A72880 Offset: 0x2A72880 VA: 0x2A72880
	|-ArraySortHelper<StructMultiKey<object, object>>.IntroSort
	|
	|-RVA: 0x2A740E0 Offset: 0x2A740E0 VA: 0x2A740E0
	|-ArraySortHelper<BIHNode>.IntroSort
	|
	|-RVA: 0x2A75A90 Offset: 0x2A75A90 VA: 0x2A75A90
	|-ArraySortHelper<DFNode>.IntroSort
	|
	|-RVA: 0x2A77300 Offset: 0x2A77300 VA: 0x2A77300
	|-ArraySortHelper<HalfEdgeMesh.Face>.IntroSort
	|
	|-RVA: 0x2A78ABC Offset: 0x2A78ABC VA: 0x2A78ABC
	|-ArraySortHelper<HalfEdgeMesh.HalfEdge>.IntroSort
	|
	|-RVA: 0x2A7A45C Offset: 0x2A7A45C VA: 0x2A7A45C
	|-ArraySortHelper<HalfEdgeMesh.Vertex>.IntroSort
	|
	|-RVA: 0x2A7BCF8 Offset: 0x2A7BCF8 VA: 0x2A7BCF8
	|-ArraySortHelper<StructuralConstraint>.IntroSort
	|
	|-RVA: 0x2A7D4B8 Offset: 0x2A7D4B8 VA: 0x2A7D4B8
	|-ArraySortHelper<PlayerConcernDebug.ClubConcernCount>.IntroSort
	|
	|-RVA: 0x2A7EC6C Offset: 0x2A7EC6C VA: 0x2A7EC6C
	|-ArraySortHelper<SQLiteConnection.IndexedColumn>.IntroSort
	|
	|-RVA: 0x2A80384 Offset: 0x2A80384 VA: 0x2A80384
	|-ArraySortHelper<bool>.IntroSort
	|
	|-RVA: 0x2A81A1C Offset: 0x2A81A1C VA: 0x2A81A1C
	|-ArraySortHelper<byte>.IntroSort
	|
	|-RVA: 0x2A83080 Offset: 0x2A83080 VA: 0x2A83080
	|-ArraySortHelper<char>.IntroSort
	|
	|-RVA: 0x2A84738 Offset: 0x2A84738 VA: 0x2A84738
	|-ArraySortHelper<DictionaryEntry>.IntroSort
	|
	|-RVA: 0x2A85E94 Offset: 0x2A85E94 VA: 0x2A85E94
	|-ArraySortHelper<KeyValuePair<DateTime, object>>.IntroSort
	|
	|-RVA: 0x2A875F0 Offset: 0x2A875F0 VA: 0x2A875F0
	|-ArraySortHelper<KeyValuePair<short, object>>.IntroSort
	|
	|-RVA: 0x2AC7980 Offset: 0x2AC7980 VA: 0x2AC7980
	|-ArraySortHelper<KeyValuePair<int, byte>>.IntroSort
	|
	|-RVA: 0x2AC9038 Offset: 0x2AC9038 VA: 0x2AC9038
	|-ArraySortHelper<KeyValuePair<int, DateTime>>.IntroSort
	|
	|-RVA: 0x2ACA740 Offset: 0x2ACA740 VA: 0x2ACA740
	|-ArraySortHelper<KeyValuePair<int, short>>.IntroSort
	|
	|-RVA: 0x2ACBDA4 Offset: 0x2ACBDA4 VA: 0x2ACBDA4
	|-ArraySortHelper<KeyValuePair<int, int>>.IntroSort
	|
	|-RVA: 0x2ACD45C Offset: 0x2ACD45C VA: 0x2ACD45C
	|-ArraySortHelper<KeyValuePair<int, object>>.IntroSort
	|
	|-RVA: 0x2ACEB64 Offset: 0x2ACEB64 VA: 0x2ACEB64
	|-ArraySortHelper<KeyValuePair<int, float>>.IntroSort
	|
	|-RVA: 0x2AD021C Offset: 0x2AD021C VA: 0x2AD021C
	|-ArraySortHelper<KeyValuePair<object, object>>.IntroSort
	|
	|-RVA: 0x2AD1978 Offset: 0x2AD1978 VA: 0x2AD1978
	|-ArraySortHelper<KeyValuePair<object, float>>.IntroSort
	|
	|-RVA: 0x2AD3080 Offset: 0x2AD3080 VA: 0x2AD3080
	|-ArraySortHelper<KeyValuePair<float, int>>.IntroSort
	|
	|-RVA: 0x2AD46E4 Offset: 0x2AD46E4 VA: 0x2AD46E4
	|-ArraySortHelper<DateTime>.IntroSort
	|
	|-RVA: 0x2AD5D9C Offset: 0x2AD5D9C VA: 0x2AD5D9C
	|-ArraySortHelper<DateTimeOffset>.IntroSort
	|
	|-RVA: 0x2AD74F8 Offset: 0x2AD74F8 VA: 0x2AD74F8
	|-ArraySortHelper<Decimal>.IntroSort
	|
	|-RVA: 0x2AD8C04 Offset: 0x2AD8C04 VA: 0x2AD8C04
	|-ArraySortHelper<double>.IntroSort
	|
	|-RVA: 0x2ADA2B4 Offset: 0x2ADA2B4 VA: 0x2ADA2B4
	|-ArraySortHelper<ZipGenericExtraField>.IntroSort
	|
	|-RVA: 0x2ADB9BC Offset: 0x2ADB9BC VA: 0x2ADB9BC
	|-ArraySortHelper<short>.IntroSort
	|
	|-RVA: 0x2ADD020 Offset: 0x2ADD020 VA: 0x2ADD020
	|-ArraySortHelper<int>.IntroSort
	|
	|-RVA: 0x2ADE684 Offset: 0x2ADE684 VA: 0x2ADE684
	|-ArraySortHelper<Int32Enum>.IntroSort
	|
	|-RVA: 0x2ADFCE8 Offset: 0x2ADFCE8 VA: 0x2ADFCE8
	|-ArraySortHelper<long>.IntroSort
	|
	|-RVA: 0x2AE134C Offset: 0x2AE134C VA: 0x2AE134C
	|-ArraySortHelper<IntPtr>.IntroSort
	|
	|-RVA: 0x2AE2A04 Offset: 0x2AE2A04 VA: 0x2AE2A04
	|-ArraySortHelper<InterpretedFrameInfo>.IntroSort
	|
	|-RVA: 0x2AE410C Offset: 0x2AE410C VA: 0x2AE410C
	|-ArraySortHelper<object>.IntroSort
	|
	|-RVA: 0x2A2CB0C Offset: 0x2A2CB0C VA: 0x2A2CB0C
	|-ArraySortHelper<sbyte>.IntroSort
	|
	|-RVA: 0x2A2E174 Offset: 0x2A2E174 VA: 0x2A2E174
	|-ArraySortHelper<float>.IntroSort
	|
	|-RVA: 0x2A2F7D0 Offset: 0x2A2F7D0 VA: 0x2A2F7D0
	|-ArraySortHelper<TimeSpan>.IntroSort
	|
	|-RVA: 0x2A30E34 Offset: 0x2A30E34 VA: 0x2A30E34
	|-ArraySortHelper<ushort>.IntroSort
	|
	|-RVA: 0x2A32498 Offset: 0x2A32498 VA: 0x2A32498
	|-ArraySortHelper<uint>.IntroSort
	|
	|-RVA: 0x2A33AFC Offset: 0x2A33AFC VA: 0x2A33AFC
	|-ArraySortHelper<ulong>.IntroSort
	|
	|-RVA: 0x2A351B4 Offset: 0x2A351B4 VA: 0x2A351B4
	|-ArraySortHelper<ValueTuple<int, object>>.IntroSort
	|
	|-RVA: 0x2A36A14 Offset: 0x2A36A14 VA: 0x2A36A14
	|-ArraySortHelper<ValueTuple<object, ValueTuple<object, int>>>.IntroSort
	|
	|-RVA: 0x2A382B0 Offset: 0x2A382B0 VA: 0x2A382B0
	|-ArraySortHelper<RangePositionInfo>.IntroSort
	|
	|-RVA: 0x2A39A0C Offset: 0x2A39A0C VA: 0x2A39A0C
	|-ArraySortHelper<XmlSchemaObjectTable.XmlSchemaObjectEntry>.IntroSort
	|
	|-RVA: 0x2A3B27C Offset: 0x2A3B27C VA: 0x2A3B27C
	|-ArraySortHelper<TexturePacker.SpriteData>.IntroSort
	|
	|-RVA: 0x2A3CC8C Offset: 0x2A3CC8C VA: 0x2A3CC8C
	|-ArraySortHelper<Settings.NotificationProfile>.IntroSort
	|
	|-RVA: 0x2A3E514 Offset: 0x2A3E514 VA: 0x2A3E514
	|-ArraySortHelper<AnimatorClipInfo>.IntroSort
	|
	|-RVA: 0x2A3FBCC Offset: 0x2A3FBCC VA: 0x2A3FBCC
	|-ArraySortHelper<BeforeRenderHelper.OrderBlock>.IntroSort
	|
	|-RVA: 0x2A412D8 Offset: 0x2A412D8 VA: 0x2A412D8
	|-ArraySortHelper<Color32>.IntroSort
	|
	|-RVA: 0x2A429EC Offset: 0x2A429EC VA: 0x2A429EC
	|-ArraySortHelper<Color>.IntroSort
	|
	|-RVA: 0x2A44310 Offset: 0x2A44310 VA: 0x2A44310
	|-ArraySortHelper<RaycastResult>.IntroSort
	|
	|-RVA: 0x2A45C48 Offset: 0x2A45C48 VA: 0x2A45C48
	|-ArraySortHelper<RenderGraphMutableResource>.IntroSort
	|
	|-RVA: 0x2A47474 Offset: 0x2A47474 VA: 0x2A47474
	|-ArraySortHelper<RenderGraphResource>.IntroSort
	|
	|-RVA: 0x2A48C30 Offset: 0x2A48C30 VA: 0x2A48C30
	|-ArraySortHelper<ContourVertex>.IntroSort
	|
	|-RVA: 0x2A4A5F0 Offset: 0x2A4A5F0 VA: 0x2A4A5F0
	|-ArraySortHelper<ShadowUtility.Edge>.IntroSort
	|
	|-RVA: 0x2A0C518 Offset: 0x2A0C518 VA: 0x2A0C518
	|-ArraySortHelper<GradientAlphaKey>.IntroSort
	|
	|-RVA: 0x2A0DD50 Offset: 0x2A0DD50 VA: 0x2A0DD50
	|-ArraySortHelper<GradientColorKey>.IntroSort
	|
	|-RVA: 0x2A0F700 Offset: 0x2A0F700 VA: 0x2A0F700
	|-ArraySortHelper<Matrix4x4>.IntroSort
	|
	|-RVA: 0x2A10FC4 Offset: 0x2A10FC4 VA: 0x2A10FC4
	|-ArraySortHelper<Playable>.IntroSort
	|
	|-RVA: 0x2A12784 Offset: 0x2A12784 VA: 0x2A12784
	|-ArraySortHelper<PlayableBinding>.IntroSort
	|
	|-RVA: 0x2A13F94 Offset: 0x2A13F94 VA: 0x2A13F94
	|-ArraySortHelper<Quaternion>.IntroSort
	|
	|-RVA: 0x2A15888 Offset: 0x2A15888 VA: 0x2A15888
	|-ArraySortHelper<RaycastHit2D>.IntroSort
	|
	|-RVA: 0x2A17268 Offset: 0x2A17268 VA: 0x2A17268
	|-ArraySortHelper<RaycastHit>.IntroSort
	|
	|-RVA: 0x2A18B08 Offset: 0x2A18B08 VA: 0x2A18B08
	|-ArraySortHelper<ShaderTagId>.IntroSort
	|
	|-RVA: 0x2A1A1C0 Offset: 0x2A1A1C0 VA: 0x2A1A1C0
	|-ArraySortHelper<GlyphRect>.IntroSort
	|
	|-RVA: 0x2A1BA28 Offset: 0x2A1BA28 VA: 0x2A1BA28
	|-ArraySortHelper<AnimationOutputWeightProcessor.WeightInfo>.IntroSort
	|
	|-RVA: 0x2A1D3E0 Offset: 0x2A1D3E0 VA: 0x2A1D3E0
	|-ArraySortHelper<IntervalTreeNode>.IntroSort
	|
	|-RVA: 0x2A1ED80 Offset: 0x2A1ED80 VA: 0x2A1ED80
	|-ArraySortHelper<IntervalTree.Entry<object>>.IntroSort
	|
	|-RVA: 0x2A20720 Offset: 0x2A20720 VA: 0x2A20720
	|-ArraySortHelper<TimeNotificationBehaviour.NotificationEntry>.IntroSort
	|
	|-RVA: 0x2A22048 Offset: 0x2A22048 VA: 0x2A22048
	|-ArraySortHelper<UICharInfo>.IntroSort
	|
	|-RVA: 0x2A23850 Offset: 0x2A23850 VA: 0x2A23850
	|-ArraySortHelper<UILineInfo>.IntroSort
	|
	|-RVA: 0x2A250E8 Offset: 0x2A250E8 VA: 0x2A250E8
	|-ArraySortHelper<UIVertex>.IntroSort
	|
	|-RVA: 0x2A26AC8 Offset: 0x2A26AC8 VA: 0x2A26AC8
	|-ArraySortHelper<UnitySynchronizationContext.WorkRequest>.IntroSort
	|
	|-RVA: 0x2A28354 Offset: 0x2A28354 VA: 0x2A28354
	|-ArraySortHelper<Vector2>.IntroSort
	|
	|-RVA: 0x2A29B14 Offset: 0x2A29B14 VA: 0x2A29B14
	|-ArraySortHelper<Vector3>.IntroSort
	|
	|-RVA: 0x2A2B378 Offset: 0x2A2B378 VA: 0x2A2B378
	|-ArraySortHelper<Vector4>.IntroSort
	|
	|-RVA: 0x27FA2F8 Offset: 0x27FA2F8 VA: 0x27FA2F8
	|-ArraySortHelper<paragraph>.IntroSort
	*/

	// RVA: -1 Offset: -1
	private static int PickPivotAndPartition(T[] keys, int lo, int hi, Comparison<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27A2B88 Offset: 0x27A2B88 VA: 0x27A2B88
	|-ArraySortHelper<BidStackData>.PickPivotAndPartition
	|
	|-RVA: 0x27A440C Offset: 0x27A440C VA: 0x27A440C
	|-ArraySortHelper<ButtonInfo>.PickPivotAndPartition
	|
	|-RVA: 0x27A5C60 Offset: 0x27A5C60 VA: 0x27A5C60
	|-ArraySortHelper<CandleChartData.CandleValue>.PickPivotAndPartition
	|
	|-RVA: 0x27A74D4 Offset: 0x27A74D4 VA: 0x27A74D4
	|-ArraySortHelper<DoubleVector2>.PickPivotAndPartition
	|
	|-RVA: 0x27A8C94 Offset: 0x27A8C94 VA: 0x27A8C94
	|-ArraySortHelper<DoubleVector3>.PickPivotAndPartition
	|
	|-RVA: 0x27AA5D8 Offset: 0x27AA5D8 VA: 0x27AA5D8
	|-ArraySortHelper<MixedSeriesGenericValue>.PickPivotAndPartition
	|
	|-RVA: 0x27ABE60 Offset: 0x27ABE60 VA: 0x27ABE60
	|-ArraySortHelper<ChosenLeague.ClubValue>.PickPivotAndPartition
	|
	|-RVA: 0x27AD518 Offset: 0x27AD518 VA: 0x27AD518
	|-ArraySortHelper<CameraState.CustomBlendable>.PickPivotAndPartition
	|
	|-RVA: 0x2A69D1C Offset: 0x2A69D1C VA: 0x2A69D1C
	|-ArraySortHelper<CinemachineClearShot.Pair>.PickPivotAndPartition
	|
	|-RVA: 0x2A6B380 Offset: 0x2A6B380 VA: 0x2A6B380
	|-ArraySortHelper<CinemachineStateDrivenCamera.HashPair>.PickPivotAndPartition
	|
	|-RVA: 0x2A6CA3C Offset: 0x2A6CA3C VA: 0x2A6CA3C
	|-ArraySortHelper<CupTeamsInfo>.PickPivotAndPartition
	|
	|-RVA: 0x2A6E388 Offset: 0x2A6E388 VA: 0x2A6E388
	|-ArraySortHelper<GifImageDesc>.PickPivotAndPartition
	|
	|-RVA: 0x2A6FBB8 Offset: 0x2A6FBB8 VA: 0x2A6FBB8
	|-ArraySortHelper<LeagueWeekNumInfo>.PickPivotAndPartition
	|
	|-RVA: 0x2A71374 Offset: 0x2A71374 VA: 0x2A71374
	|-ArraySortHelper<JsonPosition>.PickPivotAndPartition
	|
	|-RVA: 0x2A72C10 Offset: 0x2A72C10 VA: 0x2A72C10
	|-ArraySortHelper<StructMultiKey<object, object>>.PickPivotAndPartition
	|
	|-RVA: 0x2A74470 Offset: 0x2A74470 VA: 0x2A74470
	|-ArraySortHelper<BIHNode>.PickPivotAndPartition
	|
	|-RVA: 0x2A75E20 Offset: 0x2A75E20 VA: 0x2A75E20
	|-ArraySortHelper<DFNode>.PickPivotAndPartition
	|
	|-RVA: 0x2A77690 Offset: 0x2A77690 VA: 0x2A77690
	|-ArraySortHelper<HalfEdgeMesh.Face>.PickPivotAndPartition
	|
	|-RVA: 0x2A78E4C Offset: 0x2A78E4C VA: 0x2A78E4C
	|-ArraySortHelper<HalfEdgeMesh.HalfEdge>.PickPivotAndPartition
	|
	|-RVA: 0x2A7A7EC Offset: 0x2A7A7EC VA: 0x2A7A7EC
	|-ArraySortHelper<HalfEdgeMesh.Vertex>.PickPivotAndPartition
	|
	|-RVA: 0x2A7C088 Offset: 0x2A7C088 VA: 0x2A7C088
	|-ArraySortHelper<StructuralConstraint>.PickPivotAndPartition
	|
	|-RVA: 0x2A7D848 Offset: 0x2A7D848 VA: 0x2A7D848
	|-ArraySortHelper<PlayerConcernDebug.ClubConcernCount>.PickPivotAndPartition
	|
	|-RVA: 0x2A7EFFC Offset: 0x2A7EFFC VA: 0x2A7EFFC
	|-ArraySortHelper<SQLiteConnection.IndexedColumn>.PickPivotAndPartition
	|
	|-RVA: 0x2A80714 Offset: 0x2A80714 VA: 0x2A80714
	|-ArraySortHelper<bool>.PickPivotAndPartition
	|
	|-RVA: 0x2A81DAC Offset: 0x2A81DAC VA: 0x2A81DAC
	|-ArraySortHelper<byte>.PickPivotAndPartition
	|
	|-RVA: 0x2A83410 Offset: 0x2A83410 VA: 0x2A83410
	|-ArraySortHelper<char>.PickPivotAndPartition
	|
	|-RVA: 0x2A84AC8 Offset: 0x2A84AC8 VA: 0x2A84AC8
	|-ArraySortHelper<DictionaryEntry>.PickPivotAndPartition
	|
	|-RVA: 0x2A86224 Offset: 0x2A86224 VA: 0x2A86224
	|-ArraySortHelper<KeyValuePair<DateTime, object>>.PickPivotAndPartition
	|
	|-RVA: 0x2A87980 Offset: 0x2A87980 VA: 0x2A87980
	|-ArraySortHelper<KeyValuePair<short, object>>.PickPivotAndPartition
	|
	|-RVA: 0x2AC7D10 Offset: 0x2AC7D10 VA: 0x2AC7D10
	|-ArraySortHelper<KeyValuePair<int, byte>>.PickPivotAndPartition
	|
	|-RVA: 0x2AC93C8 Offset: 0x2AC93C8 VA: 0x2AC93C8
	|-ArraySortHelper<KeyValuePair<int, DateTime>>.PickPivotAndPartition
	|
	|-RVA: 0x2ACAAD0 Offset: 0x2ACAAD0 VA: 0x2ACAAD0
	|-ArraySortHelper<KeyValuePair<int, short>>.PickPivotAndPartition
	|
	|-RVA: 0x2ACC134 Offset: 0x2ACC134 VA: 0x2ACC134
	|-ArraySortHelper<KeyValuePair<int, int>>.PickPivotAndPartition
	|
	|-RVA: 0x2ACD7EC Offset: 0x2ACD7EC VA: 0x2ACD7EC
	|-ArraySortHelper<KeyValuePair<int, object>>.PickPivotAndPartition
	|
	|-RVA: 0x2ACEEF4 Offset: 0x2ACEEF4 VA: 0x2ACEEF4
	|-ArraySortHelper<KeyValuePair<int, float>>.PickPivotAndPartition
	|
	|-RVA: 0x2AD05AC Offset: 0x2AD05AC VA: 0x2AD05AC
	|-ArraySortHelper<KeyValuePair<object, object>>.PickPivotAndPartition
	|
	|-RVA: 0x2AD1D08 Offset: 0x2AD1D08 VA: 0x2AD1D08
	|-ArraySortHelper<KeyValuePair<object, float>>.PickPivotAndPartition
	|
	|-RVA: 0x2AD3410 Offset: 0x2AD3410 VA: 0x2AD3410
	|-ArraySortHelper<KeyValuePair<float, int>>.PickPivotAndPartition
	|
	|-RVA: 0x2AD4A74 Offset: 0x2AD4A74 VA: 0x2AD4A74
	|-ArraySortHelper<DateTime>.PickPivotAndPartition
	|
	|-RVA: 0x2AD612C Offset: 0x2AD612C VA: 0x2AD612C
	|-ArraySortHelper<DateTimeOffset>.PickPivotAndPartition
	|
	|-RVA: 0x2AD7888 Offset: 0x2AD7888 VA: 0x2AD7888
	|-ArraySortHelper<Decimal>.PickPivotAndPartition
	|
	|-RVA: 0x2AD8F94 Offset: 0x2AD8F94 VA: 0x2AD8F94
	|-ArraySortHelper<double>.PickPivotAndPartition
	|
	|-RVA: 0x2ADA644 Offset: 0x2ADA644 VA: 0x2ADA644
	|-ArraySortHelper<ZipGenericExtraField>.PickPivotAndPartition
	|
	|-RVA: 0x2ADBD4C Offset: 0x2ADBD4C VA: 0x2ADBD4C
	|-ArraySortHelper<short>.PickPivotAndPartition
	|
	|-RVA: 0x2ADD3B0 Offset: 0x2ADD3B0 VA: 0x2ADD3B0
	|-ArraySortHelper<int>.PickPivotAndPartition
	|
	|-RVA: 0x2ADEA14 Offset: 0x2ADEA14 VA: 0x2ADEA14
	|-ArraySortHelper<Int32Enum>.PickPivotAndPartition
	|
	|-RVA: 0x2AE0078 Offset: 0x2AE0078 VA: 0x2AE0078
	|-ArraySortHelper<long>.PickPivotAndPartition
	|
	|-RVA: 0x2AE16DC Offset: 0x2AE16DC VA: 0x2AE16DC
	|-ArraySortHelper<IntPtr>.PickPivotAndPartition
	|
	|-RVA: 0x2AE2D94 Offset: 0x2AE2D94 VA: 0x2AE2D94
	|-ArraySortHelper<InterpretedFrameInfo>.PickPivotAndPartition
	|
	|-RVA: 0x2AE449C Offset: 0x2AE449C VA: 0x2AE449C
	|-ArraySortHelper<object>.PickPivotAndPartition
	|
	|-RVA: 0x2A2CE9C Offset: 0x2A2CE9C VA: 0x2A2CE9C
	|-ArraySortHelper<sbyte>.PickPivotAndPartition
	|
	|-RVA: 0x2A2E504 Offset: 0x2A2E504 VA: 0x2A2E504
	|-ArraySortHelper<float>.PickPivotAndPartition
	|
	|-RVA: 0x2A2FB60 Offset: 0x2A2FB60 VA: 0x2A2FB60
	|-ArraySortHelper<TimeSpan>.PickPivotAndPartition
	|
	|-RVA: 0x2A311C4 Offset: 0x2A311C4 VA: 0x2A311C4
	|-ArraySortHelper<ushort>.PickPivotAndPartition
	|
	|-RVA: 0x2A32828 Offset: 0x2A32828 VA: 0x2A32828
	|-ArraySortHelper<uint>.PickPivotAndPartition
	|
	|-RVA: 0x2A33E8C Offset: 0x2A33E8C VA: 0x2A33E8C
	|-ArraySortHelper<ulong>.PickPivotAndPartition
	|
	|-RVA: 0x2A35544 Offset: 0x2A35544 VA: 0x2A35544
	|-ArraySortHelper<ValueTuple<int, object>>.PickPivotAndPartition
	|
	|-RVA: 0x2A36DA4 Offset: 0x2A36DA4 VA: 0x2A36DA4
	|-ArraySortHelper<ValueTuple<object, ValueTuple<object, int>>>.PickPivotAndPartition
	|
	|-RVA: 0x2A38640 Offset: 0x2A38640 VA: 0x2A38640
	|-ArraySortHelper<RangePositionInfo>.PickPivotAndPartition
	|
	|-RVA: 0x2A39D9C Offset: 0x2A39D9C VA: 0x2A39D9C
	|-ArraySortHelper<XmlSchemaObjectTable.XmlSchemaObjectEntry>.PickPivotAndPartition
	|
	|-RVA: 0x2A3B60C Offset: 0x2A3B60C VA: 0x2A3B60C
	|-ArraySortHelper<TexturePacker.SpriteData>.PickPivotAndPartition
	|
	|-RVA: 0x2A3D01C Offset: 0x2A3D01C VA: 0x2A3D01C
	|-ArraySortHelper<Settings.NotificationProfile>.PickPivotAndPartition
	|
	|-RVA: 0x2A3E8A4 Offset: 0x2A3E8A4 VA: 0x2A3E8A4
	|-ArraySortHelper<AnimatorClipInfo>.PickPivotAndPartition
	|
	|-RVA: 0x2A3FF5C Offset: 0x2A3FF5C VA: 0x2A3FF5C
	|-ArraySortHelper<BeforeRenderHelper.OrderBlock>.PickPivotAndPartition
	|
	|-RVA: 0x2A41668 Offset: 0x2A41668 VA: 0x2A41668
	|-ArraySortHelper<Color32>.PickPivotAndPartition
	|
	|-RVA: 0x2A42D7C Offset: 0x2A42D7C VA: 0x2A42D7C
	|-ArraySortHelper<Color>.PickPivotAndPartition
	|
	|-RVA: 0x2A446A0 Offset: 0x2A446A0 VA: 0x2A446A0
	|-ArraySortHelper<RaycastResult>.PickPivotAndPartition
	|
	|-RVA: 0x2A45FD8 Offset: 0x2A45FD8 VA: 0x2A45FD8
	|-ArraySortHelper<RenderGraphMutableResource>.PickPivotAndPartition
	|
	|-RVA: 0x2A47804 Offset: 0x2A47804 VA: 0x2A47804
	|-ArraySortHelper<RenderGraphResource>.PickPivotAndPartition
	|
	|-RVA: 0x2A48FC0 Offset: 0x2A48FC0 VA: 0x2A48FC0
	|-ArraySortHelper<ContourVertex>.PickPivotAndPartition
	|
	|-RVA: 0x2A4A980 Offset: 0x2A4A980 VA: 0x2A4A980
	|-ArraySortHelper<ShadowUtility.Edge>.PickPivotAndPartition
	|
	|-RVA: 0x2A0C8A8 Offset: 0x2A0C8A8 VA: 0x2A0C8A8
	|-ArraySortHelper<GradientAlphaKey>.PickPivotAndPartition
	|
	|-RVA: 0x2A0E0E0 Offset: 0x2A0E0E0 VA: 0x2A0E0E0
	|-ArraySortHelper<GradientColorKey>.PickPivotAndPartition
	|
	|-RVA: 0x2A0FA90 Offset: 0x2A0FA90 VA: 0x2A0FA90
	|-ArraySortHelper<Matrix4x4>.PickPivotAndPartition
	|
	|-RVA: 0x2A11354 Offset: 0x2A11354 VA: 0x2A11354
	|-ArraySortHelper<Playable>.PickPivotAndPartition
	|
	|-RVA: 0x2A12B14 Offset: 0x2A12B14 VA: 0x2A12B14
	|-ArraySortHelper<PlayableBinding>.PickPivotAndPartition
	|
	|-RVA: 0x2A14324 Offset: 0x2A14324 VA: 0x2A14324
	|-ArraySortHelper<Quaternion>.PickPivotAndPartition
	|
	|-RVA: 0x2A15C18 Offset: 0x2A15C18 VA: 0x2A15C18
	|-ArraySortHelper<RaycastHit2D>.PickPivotAndPartition
	|
	|-RVA: 0x2A175F8 Offset: 0x2A175F8 VA: 0x2A175F8
	|-ArraySortHelper<RaycastHit>.PickPivotAndPartition
	|
	|-RVA: 0x2A18E98 Offset: 0x2A18E98 VA: 0x2A18E98
	|-ArraySortHelper<ShaderTagId>.PickPivotAndPartition
	|
	|-RVA: 0x2A1A550 Offset: 0x2A1A550 VA: 0x2A1A550
	|-ArraySortHelper<GlyphRect>.PickPivotAndPartition
	|
	|-RVA: 0x2A1BDB8 Offset: 0x2A1BDB8 VA: 0x2A1BDB8
	|-ArraySortHelper<AnimationOutputWeightProcessor.WeightInfo>.PickPivotAndPartition
	|
	|-RVA: 0x2A1D770 Offset: 0x2A1D770 VA: 0x2A1D770
	|-ArraySortHelper<IntervalTreeNode>.PickPivotAndPartition
	|
	|-RVA: 0x2A1F110 Offset: 0x2A1F110 VA: 0x2A1F110
	|-ArraySortHelper<IntervalTree.Entry<object>>.PickPivotAndPartition
	|
	|-RVA: 0x2A20AB0 Offset: 0x2A20AB0 VA: 0x2A20AB0
	|-ArraySortHelper<TimeNotificationBehaviour.NotificationEntry>.PickPivotAndPartition
	|
	|-RVA: 0x2A223D8 Offset: 0x2A223D8 VA: 0x2A223D8
	|-ArraySortHelper<UICharInfo>.PickPivotAndPartition
	|
	|-RVA: 0x2A23BE0 Offset: 0x2A23BE0 VA: 0x2A23BE0
	|-ArraySortHelper<UILineInfo>.PickPivotAndPartition
	|
	|-RVA: 0x2A25478 Offset: 0x2A25478 VA: 0x2A25478
	|-ArraySortHelper<UIVertex>.PickPivotAndPartition
	|
	|-RVA: 0x2A26E58 Offset: 0x2A26E58 VA: 0x2A26E58
	|-ArraySortHelper<UnitySynchronizationContext.WorkRequest>.PickPivotAndPartition
	|
	|-RVA: 0x2A286E4 Offset: 0x2A286E4 VA: 0x2A286E4
	|-ArraySortHelper<Vector2>.PickPivotAndPartition
	|
	|-RVA: 0x2A29EA4 Offset: 0x2A29EA4 VA: 0x2A29EA4
	|-ArraySortHelper<Vector3>.PickPivotAndPartition
	|
	|-RVA: 0x2A2B708 Offset: 0x2A2B708 VA: 0x2A2B708
	|-ArraySortHelper<Vector4>.PickPivotAndPartition
	|
	|-RVA: 0x27FA688 Offset: 0x27FA688 VA: 0x27FA688
	|-ArraySortHelper<paragraph>.PickPivotAndPartition
	*/

	// RVA: -1 Offset: -1
	private static void Heapsort(T[] keys, int lo, int hi, Comparison<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27A2F8C Offset: 0x27A2F8C VA: 0x27A2F8C
	|-ArraySortHelper<BidStackData>.Heapsort
	|
	|-RVA: 0x27A47B4 Offset: 0x27A47B4 VA: 0x27A47B4
	|-ArraySortHelper<ButtonInfo>.Heapsort
	|
	|-RVA: 0x27A6064 Offset: 0x27A6064 VA: 0x27A6064
	|-ArraySortHelper<CandleChartData.CandleValue>.Heapsort
	|
	|-RVA: 0x27A7864 Offset: 0x27A7864 VA: 0x27A7864
	|-ArraySortHelper<DoubleVector2>.Heapsort
	|
	|-RVA: 0x27A9058 Offset: 0x27A9058 VA: 0x27A9058
	|-ArraySortHelper<DoubleVector3>.Heapsort
	|
	|-RVA: 0x27AA9E8 Offset: 0x27AA9E8 VA: 0x27AA9E8
	|-ArraySortHelper<MixedSeriesGenericValue>.Heapsort
	|
	|-RVA: 0x27AC1CC Offset: 0x27AC1CC VA: 0x27AC1CC
	|-ArraySortHelper<ChosenLeague.ClubValue>.Heapsort
	|
	|-RVA: 0x27AD8C0 Offset: 0x27AD8C0 VA: 0x27AD8C0
	|-ArraySortHelper<CameraState.CustomBlendable>.Heapsort
	|
	|-RVA: 0x2A6A088 Offset: 0x2A6A088 VA: 0x2A6A088
	|-ArraySortHelper<CinemachineClearShot.Pair>.Heapsort
	|
	|-RVA: 0x2A6B6EC Offset: 0x2A6B6EC VA: 0x2A6B6EC
	|-ArraySortHelper<CinemachineStateDrivenCamera.HashPair>.Heapsort
	|
	|-RVA: 0x2A6CE4C Offset: 0x2A6CE4C VA: 0x2A6CE4C
	|-ArraySortHelper<CupTeamsInfo>.Heapsort
	|
	|-RVA: 0x2A6E78C Offset: 0x2A6E78C VA: 0x2A6E78C
	|-ArraySortHelper<GifImageDesc>.Heapsort
	|
	|-RVA: 0x2A6FF24 Offset: 0x2A6FF24 VA: 0x2A6FF24
	|-ArraySortHelper<LeagueWeekNumInfo>.Heapsort
	|
	|-RVA: 0x2A7177C Offset: 0x2A7177C VA: 0x2A7177C
	|-ArraySortHelper<JsonPosition>.Heapsort
	|
	|-RVA: 0x2A72FB8 Offset: 0x2A72FB8 VA: 0x2A72FB8
	|-ArraySortHelper<StructMultiKey<object, object>>.Heapsort
	|
	|-RVA: 0x2A74878 Offset: 0x2A74878 VA: 0x2A74878
	|-ArraySortHelper<BIHNode>.Heapsort
	|
	|-RVA: 0x2A76234 Offset: 0x2A76234 VA: 0x2A76234
	|-ArraySortHelper<DFNode>.Heapsort
	|
	|-RVA: 0x2A779FC Offset: 0x2A779FC VA: 0x2A779FC
	|-ArraySortHelper<HalfEdgeMesh.Face>.Heapsort
	|
	|-RVA: 0x2A79254 Offset: 0x2A79254 VA: 0x2A79254
	|-ArraySortHelper<HalfEdgeMesh.HalfEdge>.Heapsort
	|
	|-RVA: 0x2A7ABF4 Offset: 0x2A7ABF4 VA: 0x2A7ABF4
	|-ArraySortHelper<HalfEdgeMesh.Vertex>.Heapsort
	|
	|-RVA: 0x2A7C430 Offset: 0x2A7C430 VA: 0x2A7C430
	|-ArraySortHelper<StructuralConstraint>.Heapsort
	|
	|-RVA: 0x2A7DC0C Offset: 0x2A7DC0C VA: 0x2A7DC0C
	|-ArraySortHelper<PlayerConcernDebug.ClubConcernCount>.Heapsort
	|
	|-RVA: 0x2A7F3A4 Offset: 0x2A7F3A4 VA: 0x2A7F3A4
	|-ArraySortHelper<SQLiteConnection.IndexedColumn>.Heapsort
	|
	|-RVA: 0x2A80A90 Offset: 0x2A80A90 VA: 0x2A80A90
	|-ArraySortHelper<bool>.Heapsort
	|
	|-RVA: 0x2A82118 Offset: 0x2A82118 VA: 0x2A82118
	|-ArraySortHelper<byte>.Heapsort
	|
	|-RVA: 0x2A8377C Offset: 0x2A8377C VA: 0x2A8377C
	|-ArraySortHelper<char>.Heapsort
	|
	|-RVA: 0x2A84E70 Offset: 0x2A84E70 VA: 0x2A84E70
	|-ArraySortHelper<DictionaryEntry>.Heapsort
	|
	|-RVA: 0x2A865CC Offset: 0x2A865CC VA: 0x2A865CC
	|-ArraySortHelper<KeyValuePair<DateTime, object>>.Heapsort
	|
	|-RVA: 0x2A87D28 Offset: 0x2A87D28 VA: 0x2A87D28
	|-ArraySortHelper<KeyValuePair<short, object>>.Heapsort
	|
	|-RVA: 0x2AC807C Offset: 0x2AC807C VA: 0x2AC807C
	|-ArraySortHelper<KeyValuePair<int, byte>>.Heapsort
	|
	|-RVA: 0x2AC9770 Offset: 0x2AC9770 VA: 0x2AC9770
	|-ArraySortHelper<KeyValuePair<int, DateTime>>.Heapsort
	|
	|-RVA: 0x2ACAE3C Offset: 0x2ACAE3C VA: 0x2ACAE3C
	|-ArraySortHelper<KeyValuePair<int, short>>.Heapsort
	|
	|-RVA: 0x2ACC4A0 Offset: 0x2ACC4A0 VA: 0x2ACC4A0
	|-ArraySortHelper<KeyValuePair<int, int>>.Heapsort
	|
	|-RVA: 0x2ACDB94 Offset: 0x2ACDB94 VA: 0x2ACDB94
	|-ArraySortHelper<KeyValuePair<int, object>>.Heapsort
	|
	|-RVA: 0x2ACF260 Offset: 0x2ACF260 VA: 0x2ACF260
	|-ArraySortHelper<KeyValuePair<int, float>>.Heapsort
	|
	|-RVA: 0x2AD0954 Offset: 0x2AD0954 VA: 0x2AD0954
	|-ArraySortHelper<KeyValuePair<object, object>>.Heapsort
	|
	|-RVA: 0x2AD20B0 Offset: 0x2AD20B0 VA: 0x2AD20B0
	|-ArraySortHelper<KeyValuePair<object, float>>.Heapsort
	|
	|-RVA: 0x2AD377C Offset: 0x2AD377C VA: 0x2AD377C
	|-ArraySortHelper<KeyValuePair<float, int>>.Heapsort
	|
	|-RVA: 0x2AD4DE0 Offset: 0x2AD4DE0 VA: 0x2AD4DE0
	|-ArraySortHelper<DateTime>.Heapsort
	|
	|-RVA: 0x2AD64D4 Offset: 0x2AD64D4 VA: 0x2AD64D4
	|-ArraySortHelper<DateTimeOffset>.Heapsort
	|
	|-RVA: 0x2AD7C30 Offset: 0x2AD7C30 VA: 0x2AD7C30
	|-ArraySortHelper<Decimal>.Heapsort
	|
	|-RVA: 0x2AD9300 Offset: 0x2AD9300 VA: 0x2AD9300
	|-ArraySortHelper<double>.Heapsort
	|
	|-RVA: 0x2ADA9EC Offset: 0x2ADA9EC VA: 0x2ADA9EC
	|-ArraySortHelper<ZipGenericExtraField>.Heapsort
	|
	|-RVA: 0x2ADC0B8 Offset: 0x2ADC0B8 VA: 0x2ADC0B8
	|-ArraySortHelper<short>.Heapsort
	|
	|-RVA: 0x2ADD71C Offset: 0x2ADD71C VA: 0x2ADD71C
	|-ArraySortHelper<int>.Heapsort
	|
	|-RVA: 0x2ADED80 Offset: 0x2ADED80 VA: 0x2ADED80
	|-ArraySortHelper<Int32Enum>.Heapsort
	|
	|-RVA: 0x2AE03E4 Offset: 0x2AE03E4 VA: 0x2AE03E4
	|-ArraySortHelper<long>.Heapsort
	|
	|-RVA: 0x2AE1A48 Offset: 0x2AE1A48 VA: 0x2AE1A48
	|-ArraySortHelper<IntPtr>.Heapsort
	|
	|-RVA: 0x2AE313C Offset: 0x2AE313C VA: 0x2AE313C
	|-ArraySortHelper<InterpretedFrameInfo>.Heapsort
	|
	|-RVA: 0x2AE4808 Offset: 0x2AE4808 VA: 0x2AE4808
	|-ArraySortHelper<object>.Heapsort
	|
	|-RVA: 0x2A2D208 Offset: 0x2A2D208 VA: 0x2A2D208
	|-ArraySortHelper<sbyte>.Heapsort
	|
	|-RVA: 0x2A2E870 Offset: 0x2A2E870 VA: 0x2A2E870
	|-ArraySortHelper<float>.Heapsort
	|
	|-RVA: 0x2A2FECC Offset: 0x2A2FECC VA: 0x2A2FECC
	|-ArraySortHelper<TimeSpan>.Heapsort
	|
	|-RVA: 0x2A31530 Offset: 0x2A31530 VA: 0x2A31530
	|-ArraySortHelper<ushort>.Heapsort
	|
	|-RVA: 0x2A32B94 Offset: 0x2A32B94 VA: 0x2A32B94
	|-ArraySortHelper<uint>.Heapsort
	|
	|-RVA: 0x2A341F8 Offset: 0x2A341F8 VA: 0x2A341F8
	|-ArraySortHelper<ulong>.Heapsort
	|
	|-RVA: 0x2A358EC Offset: 0x2A358EC VA: 0x2A358EC
	|-ArraySortHelper<ValueTuple<int, object>>.Heapsort
	|
	|-RVA: 0x2A371AC Offset: 0x2A371AC VA: 0x2A371AC
	|-ArraySortHelper<ValueTuple<object, ValueTuple<object, int>>>.Heapsort
	|
	|-RVA: 0x2A389E8 Offset: 0x2A389E8 VA: 0x2A389E8
	|-ArraySortHelper<RangePositionInfo>.Heapsort
	|
	|-RVA: 0x2A3A144 Offset: 0x2A3A144 VA: 0x2A3A144
	|-ArraySortHelper<XmlSchemaObjectTable.XmlSchemaObjectEntry>.Heapsort
	|
	|-RVA: 0x2A3BA20 Offset: 0x2A3BA20 VA: 0x2A3BA20
	|-ArraySortHelper<TexturePacker.SpriteData>.Heapsort
	|
	|-RVA: 0x2A3D42C Offset: 0x2A3D42C VA: 0x2A3D42C
	|-ArraySortHelper<Settings.NotificationProfile>.Heapsort
	|
	|-RVA: 0x2A3EC10 Offset: 0x2A3EC10 VA: 0x2A3EC10
	|-ArraySortHelper<AnimatorClipInfo>.Heapsort
	|
	|-RVA: 0x2A40304 Offset: 0x2A40304 VA: 0x2A40304
	|-ArraySortHelper<BeforeRenderHelper.OrderBlock>.Heapsort
	|
	|-RVA: 0x2A419D4 Offset: 0x2A419D4 VA: 0x2A419D4
	|-ArraySortHelper<Color32>.Heapsort
	|
	|-RVA: 0x2A43148 Offset: 0x2A43148 VA: 0x2A43148
	|-ArraySortHelper<Color>.Heapsort
	|
	|-RVA: 0x2A44AB0 Offset: 0x2A44AB0 VA: 0x2A44AB0
	|-ArraySortHelper<RaycastResult>.Heapsort
	|
	|-RVA: 0x2A463C4 Offset: 0x2A463C4 VA: 0x2A463C4
	|-ArraySortHelper<RenderGraphMutableResource>.Heapsort
	|
	|-RVA: 0x2A47B70 Offset: 0x2A47B70 VA: 0x2A47B70
	|-ArraySortHelper<RenderGraphResource>.Heapsort
	|
	|-RVA: 0x2A493C8 Offset: 0x2A493C8 VA: 0x2A493C8
	|-ArraySortHelper<ContourVertex>.Heapsort
	|
	|-RVA: 0x2A4AD90 Offset: 0x2A4AD90 VA: 0x2A4AD90
	|-ArraySortHelper<ShadowUtility.Edge>.Heapsort
	|
	|-RVA: 0x2A0CC38 Offset: 0x2A0CC38 VA: 0x2A0CC38
	|-ArraySortHelper<GradientAlphaKey>.Heapsort
	|
	|-RVA: 0x2A0E4E8 Offset: 0x2A0E4E8 VA: 0x2A0E4E8
	|-ArraySortHelper<GradientColorKey>.Heapsort
	|
	|-RVA: 0x2A0FEA4 Offset: 0x2A0FEA4 VA: 0x2A0FEA4
	|-ArraySortHelper<Matrix4x4>.Heapsort
	|
	|-RVA: 0x2A116FC Offset: 0x2A116FC VA: 0x2A116FC
	|-ArraySortHelper<Playable>.Heapsort
	|
	|-RVA: 0x2A12ED8 Offset: 0x2A12ED8 VA: 0x2A12ED8
	|-ArraySortHelper<PlayableBinding>.Heapsort
	|
	|-RVA: 0x2A146F0 Offset: 0x2A146F0 VA: 0x2A146F0
	|-ArraySortHelper<Quaternion>.Heapsort
	|
	|-RVA: 0x2A16024 Offset: 0x2A16024 VA: 0x2A16024
	|-ArraySortHelper<RaycastHit2D>.Heapsort
	|
	|-RVA: 0x2A17A0C Offset: 0x2A17A0C VA: 0x2A17A0C
	|-ArraySortHelper<RaycastHit>.Heapsort
	|
	|-RVA: 0x2A19204 Offset: 0x2A19204 VA: 0x2A19204
	|-ArraySortHelper<ShaderTagId>.Heapsort
	|
	|-RVA: 0x2A1A8F8 Offset: 0x2A1A8F8 VA: 0x2A1A8F8
	|-ArraySortHelper<GlyphRect>.Heapsort
	|
	|-RVA: 0x2A1C1C4 Offset: 0x2A1C1C4 VA: 0x2A1C1C4
	|-ArraySortHelper<AnimationOutputWeightProcessor.WeightInfo>.Heapsort
	|
	|-RVA: 0x2A1DB78 Offset: 0x2A1DB78 VA: 0x2A1DB78
	|-ArraySortHelper<IntervalTreeNode>.Heapsort
	|
	|-RVA: 0x2A1F518 Offset: 0x2A1F518 VA: 0x2A1F518
	|-ArraySortHelper<IntervalTree.Entry<object>>.Heapsort
	|
	|-RVA: 0x2A20EB8 Offset: 0x2A20EB8 VA: 0x2A20EB8
	|-ArraySortHelper<TimeNotificationBehaviour.NotificationEntry>.Heapsort
	|
	|-RVA: 0x2A2279C Offset: 0x2A2279C VA: 0x2A2279C
	|-ArraySortHelper<UICharInfo>.Heapsort
	|
	|-RVA: 0x2A23F88 Offset: 0x2A23F88 VA: 0x2A23F88
	|-ArraySortHelper<UILineInfo>.Heapsort
	|
	|-RVA: 0x2A25888 Offset: 0x2A25888 VA: 0x2A25888
	|-ArraySortHelper<UIVertex>.Heapsort
	|
	|-RVA: 0x2A27260 Offset: 0x2A27260 VA: 0x2A27260
	|-ArraySortHelper<UnitySynchronizationContext.WorkRequest>.Heapsort
	|
	|-RVA: 0x2A28A74 Offset: 0x2A28A74 VA: 0x2A28A74
	|-ArraySortHelper<Vector2>.Heapsort
	|
	|-RVA: 0x2A2A268 Offset: 0x2A2A268 VA: 0x2A2A268
	|-ArraySortHelper<Vector3>.Heapsort
	|
	|-RVA: 0x2A2BAD4 Offset: 0x2A2BAD4 VA: 0x2A2BAD4
	|-ArraySortHelper<Vector4>.Heapsort
	|
	|-RVA: 0x27FAA90 Offset: 0x27FAA90 VA: 0x27FAA90
	|-ArraySortHelper<paragraph>.Heapsort
	*/

	// RVA: -1 Offset: -1
	private static void DownHeap(T[] keys, int i, int n, int lo, Comparison<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27A3120 Offset: 0x27A3120 VA: 0x27A3120
	|-ArraySortHelper<BidStackData>.DownHeap
	|
	|-RVA: 0x27A4948 Offset: 0x27A4948 VA: 0x27A4948
	|-ArraySortHelper<ButtonInfo>.DownHeap
	|
	|-RVA: 0x27A61F8 Offset: 0x27A61F8 VA: 0x27A61F8
	|-ArraySortHelper<CandleChartData.CandleValue>.DownHeap
	|
	|-RVA: 0x27A79F8 Offset: 0x27A79F8 VA: 0x27A79F8
	|-ArraySortHelper<DoubleVector2>.DownHeap
	|
	|-RVA: 0x27A91EC Offset: 0x27A91EC VA: 0x27A91EC
	|-ArraySortHelper<DoubleVector3>.DownHeap
	|
	|-RVA: 0x27AAB7C Offset: 0x27AAB7C VA: 0x27AAB7C
	|-ArraySortHelper<MixedSeriesGenericValue>.DownHeap
	|
	|-RVA: 0x27AC360 Offset: 0x27AC360 VA: 0x27AC360
	|-ArraySortHelper<ChosenLeague.ClubValue>.DownHeap
	|
	|-RVA: 0x27ADA54 Offset: 0x27ADA54 VA: 0x27ADA54
	|-ArraySortHelper<CameraState.CustomBlendable>.DownHeap
	|
	|-RVA: 0x2A6A21C Offset: 0x2A6A21C VA: 0x2A6A21C
	|-ArraySortHelper<CinemachineClearShot.Pair>.DownHeap
	|
	|-RVA: 0x2A6B880 Offset: 0x2A6B880 VA: 0x2A6B880
	|-ArraySortHelper<CinemachineStateDrivenCamera.HashPair>.DownHeap
	|
	|-RVA: 0x2A6CFE0 Offset: 0x2A6CFE0 VA: 0x2A6CFE0
	|-ArraySortHelper<CupTeamsInfo>.DownHeap
	|
	|-RVA: 0x2A6E920 Offset: 0x2A6E920 VA: 0x2A6E920
	|-ArraySortHelper<GifImageDesc>.DownHeap
	|
	|-RVA: 0x2A700B8 Offset: 0x2A700B8 VA: 0x2A700B8
	|-ArraySortHelper<LeagueWeekNumInfo>.DownHeap
	|
	|-RVA: 0x2A71910 Offset: 0x2A71910 VA: 0x2A71910
	|-ArraySortHelper<JsonPosition>.DownHeap
	|
	|-RVA: 0x2A7314C Offset: 0x2A7314C VA: 0x2A7314C
	|-ArraySortHelper<StructMultiKey<object, object>>.DownHeap
	|
	|-RVA: 0x2A74A0C Offset: 0x2A74A0C VA: 0x2A74A0C
	|-ArraySortHelper<BIHNode>.DownHeap
	|
	|-RVA: 0x2A763C8 Offset: 0x2A763C8 VA: 0x2A763C8
	|-ArraySortHelper<DFNode>.DownHeap
	|
	|-RVA: 0x2A77B90 Offset: 0x2A77B90 VA: 0x2A77B90
	|-ArraySortHelper<HalfEdgeMesh.Face>.DownHeap
	|
	|-RVA: 0x2A793E8 Offset: 0x2A793E8 VA: 0x2A793E8
	|-ArraySortHelper<HalfEdgeMesh.HalfEdge>.DownHeap
	|
	|-RVA: 0x2A7AD88 Offset: 0x2A7AD88 VA: 0x2A7AD88
	|-ArraySortHelper<HalfEdgeMesh.Vertex>.DownHeap
	|
	|-RVA: 0x2A7C5C4 Offset: 0x2A7C5C4 VA: 0x2A7C5C4
	|-ArraySortHelper<StructuralConstraint>.DownHeap
	|
	|-RVA: 0x2A7DDA0 Offset: 0x2A7DDA0 VA: 0x2A7DDA0
	|-ArraySortHelper<PlayerConcernDebug.ClubConcernCount>.DownHeap
	|
	|-RVA: 0x2A7F538 Offset: 0x2A7F538 VA: 0x2A7F538
	|-ArraySortHelper<SQLiteConnection.IndexedColumn>.DownHeap
	|
	|-RVA: 0x2A80C24 Offset: 0x2A80C24 VA: 0x2A80C24
	|-ArraySortHelper<bool>.DownHeap
	|
	|-RVA: 0x2A822AC Offset: 0x2A822AC VA: 0x2A822AC
	|-ArraySortHelper<byte>.DownHeap
	|
	|-RVA: 0x2A83910 Offset: 0x2A83910 VA: 0x2A83910
	|-ArraySortHelper<char>.DownHeap
	|
	|-RVA: 0x2A85004 Offset: 0x2A85004 VA: 0x2A85004
	|-ArraySortHelper<DictionaryEntry>.DownHeap
	|
	|-RVA: 0x2A86760 Offset: 0x2A86760 VA: 0x2A86760
	|-ArraySortHelper<KeyValuePair<DateTime, object>>.DownHeap
	|
	|-RVA: 0x2A87EBC Offset: 0x2A87EBC VA: 0x2A87EBC
	|-ArraySortHelper<KeyValuePair<short, object>>.DownHeap
	|
	|-RVA: 0x2AC8210 Offset: 0x2AC8210 VA: 0x2AC8210
	|-ArraySortHelper<KeyValuePair<int, byte>>.DownHeap
	|
	|-RVA: 0x2AC9904 Offset: 0x2AC9904 VA: 0x2AC9904
	|-ArraySortHelper<KeyValuePair<int, DateTime>>.DownHeap
	|
	|-RVA: 0x2ACAFD0 Offset: 0x2ACAFD0 VA: 0x2ACAFD0
	|-ArraySortHelper<KeyValuePair<int, short>>.DownHeap
	|
	|-RVA: 0x2ACC634 Offset: 0x2ACC634 VA: 0x2ACC634
	|-ArraySortHelper<KeyValuePair<int, int>>.DownHeap
	|
	|-RVA: 0x2ACDD28 Offset: 0x2ACDD28 VA: 0x2ACDD28
	|-ArraySortHelper<KeyValuePair<int, object>>.DownHeap
	|
	|-RVA: 0x2ACF3F4 Offset: 0x2ACF3F4 VA: 0x2ACF3F4
	|-ArraySortHelper<KeyValuePair<int, float>>.DownHeap
	|
	|-RVA: 0x2AD0AE8 Offset: 0x2AD0AE8 VA: 0x2AD0AE8
	|-ArraySortHelper<KeyValuePair<object, object>>.DownHeap
	|
	|-RVA: 0x2AD2244 Offset: 0x2AD2244 VA: 0x2AD2244
	|-ArraySortHelper<KeyValuePair<object, float>>.DownHeap
	|
	|-RVA: 0x2AD3910 Offset: 0x2AD3910 VA: 0x2AD3910
	|-ArraySortHelper<KeyValuePair<float, int>>.DownHeap
	|
	|-RVA: 0x2AD4F74 Offset: 0x2AD4F74 VA: 0x2AD4F74
	|-ArraySortHelper<DateTime>.DownHeap
	|
	|-RVA: 0x2AD6668 Offset: 0x2AD6668 VA: 0x2AD6668
	|-ArraySortHelper<DateTimeOffset>.DownHeap
	|
	|-RVA: 0x2AD7DC4 Offset: 0x2AD7DC4 VA: 0x2AD7DC4
	|-ArraySortHelper<Decimal>.DownHeap
	|
	|-RVA: 0x2AD9494 Offset: 0x2AD9494 VA: 0x2AD9494
	|-ArraySortHelper<double>.DownHeap
	|
	|-RVA: 0x2ADAB80 Offset: 0x2ADAB80 VA: 0x2ADAB80
	|-ArraySortHelper<ZipGenericExtraField>.DownHeap
	|
	|-RVA: 0x2ADC24C Offset: 0x2ADC24C VA: 0x2ADC24C
	|-ArraySortHelper<short>.DownHeap
	|
	|-RVA: 0x2ADD8B0 Offset: 0x2ADD8B0 VA: 0x2ADD8B0
	|-ArraySortHelper<int>.DownHeap
	|
	|-RVA: 0x2ADEF14 Offset: 0x2ADEF14 VA: 0x2ADEF14
	|-ArraySortHelper<Int32Enum>.DownHeap
	|
	|-RVA: 0x2AE0578 Offset: 0x2AE0578 VA: 0x2AE0578
	|-ArraySortHelper<long>.DownHeap
	|
	|-RVA: 0x2AE1BDC Offset: 0x2AE1BDC VA: 0x2AE1BDC
	|-ArraySortHelper<IntPtr>.DownHeap
	|
	|-RVA: 0x2AE32D0 Offset: 0x2AE32D0 VA: 0x2AE32D0
	|-ArraySortHelper<InterpretedFrameInfo>.DownHeap
	|
	|-RVA: 0x2AE499C Offset: 0x2AE499C VA: 0x2AE499C
	|-ArraySortHelper<object>.DownHeap
	|
	|-RVA: 0x2A2D39C Offset: 0x2A2D39C VA: 0x2A2D39C
	|-ArraySortHelper<sbyte>.DownHeap
	|
	|-RVA: 0x2A2EA04 Offset: 0x2A2EA04 VA: 0x2A2EA04
	|-ArraySortHelper<float>.DownHeap
	|
	|-RVA: 0x2A30060 Offset: 0x2A30060 VA: 0x2A30060
	|-ArraySortHelper<TimeSpan>.DownHeap
	|
	|-RVA: 0x2A316C4 Offset: 0x2A316C4 VA: 0x2A316C4
	|-ArraySortHelper<ushort>.DownHeap
	|
	|-RVA: 0x2A32D28 Offset: 0x2A32D28 VA: 0x2A32D28
	|-ArraySortHelper<uint>.DownHeap
	|
	|-RVA: 0x2A3438C Offset: 0x2A3438C VA: 0x2A3438C
	|-ArraySortHelper<ulong>.DownHeap
	|
	|-RVA: 0x2A35A80 Offset: 0x2A35A80 VA: 0x2A35A80
	|-ArraySortHelper<ValueTuple<int, object>>.DownHeap
	|
	|-RVA: 0x2A37340 Offset: 0x2A37340 VA: 0x2A37340
	|-ArraySortHelper<ValueTuple<object, ValueTuple<object, int>>>.DownHeap
	|
	|-RVA: 0x2A38B7C Offset: 0x2A38B7C VA: 0x2A38B7C
	|-ArraySortHelper<RangePositionInfo>.DownHeap
	|
	|-RVA: 0x2A3A2D8 Offset: 0x2A3A2D8 VA: 0x2A3A2D8
	|-ArraySortHelper<XmlSchemaObjectTable.XmlSchemaObjectEntry>.DownHeap
	|
	|-RVA: 0x2A3BBB4 Offset: 0x2A3BBB4 VA: 0x2A3BBB4
	|-ArraySortHelper<TexturePacker.SpriteData>.DownHeap
	|
	|-RVA: 0x2A3D5C0 Offset: 0x2A3D5C0 VA: 0x2A3D5C0
	|-ArraySortHelper<Settings.NotificationProfile>.DownHeap
	|
	|-RVA: 0x2A3EDA4 Offset: 0x2A3EDA4 VA: 0x2A3EDA4
	|-ArraySortHelper<AnimatorClipInfo>.DownHeap
	|
	|-RVA: 0x2A40498 Offset: 0x2A40498 VA: 0x2A40498
	|-ArraySortHelper<BeforeRenderHelper.OrderBlock>.DownHeap
	|
	|-RVA: 0x2A41B68 Offset: 0x2A41B68 VA: 0x2A41B68
	|-ArraySortHelper<Color32>.DownHeap
	|
	|-RVA: 0x2A432DC Offset: 0x2A432DC VA: 0x2A432DC
	|-ArraySortHelper<Color>.DownHeap
	|
	|-RVA: 0x2A44C44 Offset: 0x2A44C44 VA: 0x2A44C44
	|-ArraySortHelper<RaycastResult>.DownHeap
	|
	|-RVA: 0x2A46558 Offset: 0x2A46558 VA: 0x2A46558
	|-ArraySortHelper<RenderGraphMutableResource>.DownHeap
	|
	|-RVA: 0x2A47D04 Offset: 0x2A47D04 VA: 0x2A47D04
	|-ArraySortHelper<RenderGraphResource>.DownHeap
	|
	|-RVA: 0x2A4955C Offset: 0x2A4955C VA: 0x2A4955C
	|-ArraySortHelper<ContourVertex>.DownHeap
	|
	|-RVA: 0x2A4AF24 Offset: 0x2A4AF24 VA: 0x2A4AF24
	|-ArraySortHelper<ShadowUtility.Edge>.DownHeap
	|
	|-RVA: 0x2A0CDCC Offset: 0x2A0CDCC VA: 0x2A0CDCC
	|-ArraySortHelper<GradientAlphaKey>.DownHeap
	|
	|-RVA: 0x2A0E67C Offset: 0x2A0E67C VA: 0x2A0E67C
	|-ArraySortHelper<GradientColorKey>.DownHeap
	|
	|-RVA: 0x2A10038 Offset: 0x2A10038 VA: 0x2A10038
	|-ArraySortHelper<Matrix4x4>.DownHeap
	|
	|-RVA: 0x2A11890 Offset: 0x2A11890 VA: 0x2A11890
	|-ArraySortHelper<Playable>.DownHeap
	|
	|-RVA: 0x2A1306C Offset: 0x2A1306C VA: 0x2A1306C
	|-ArraySortHelper<PlayableBinding>.DownHeap
	|
	|-RVA: 0x2A14884 Offset: 0x2A14884 VA: 0x2A14884
	|-ArraySortHelper<Quaternion>.DownHeap
	|
	|-RVA: 0x2A161B8 Offset: 0x2A161B8 VA: 0x2A161B8
	|-ArraySortHelper<RaycastHit2D>.DownHeap
	|
	|-RVA: 0x2A17BA0 Offset: 0x2A17BA0 VA: 0x2A17BA0
	|-ArraySortHelper<RaycastHit>.DownHeap
	|
	|-RVA: 0x2A19398 Offset: 0x2A19398 VA: 0x2A19398
	|-ArraySortHelper<ShaderTagId>.DownHeap
	|
	|-RVA: 0x2A1AA8C Offset: 0x2A1AA8C VA: 0x2A1AA8C
	|-ArraySortHelper<GlyphRect>.DownHeap
	|
	|-RVA: 0x2A1C358 Offset: 0x2A1C358 VA: 0x2A1C358
	|-ArraySortHelper<AnimationOutputWeightProcessor.WeightInfo>.DownHeap
	|
	|-RVA: 0x2A1DD0C Offset: 0x2A1DD0C VA: 0x2A1DD0C
	|-ArraySortHelper<IntervalTreeNode>.DownHeap
	|
	|-RVA: 0x2A1F6AC Offset: 0x2A1F6AC VA: 0x2A1F6AC
	|-ArraySortHelper<IntervalTree.Entry<object>>.DownHeap
	|
	|-RVA: 0x2A2104C Offset: 0x2A2104C VA: 0x2A2104C
	|-ArraySortHelper<TimeNotificationBehaviour.NotificationEntry>.DownHeap
	|
	|-RVA: 0x2A22930 Offset: 0x2A22930 VA: 0x2A22930
	|-ArraySortHelper<UICharInfo>.DownHeap
	|
	|-RVA: 0x2A2411C Offset: 0x2A2411C VA: 0x2A2411C
	|-ArraySortHelper<UILineInfo>.DownHeap
	|
	|-RVA: 0x2A25A1C Offset: 0x2A25A1C VA: 0x2A25A1C
	|-ArraySortHelper<UIVertex>.DownHeap
	|
	|-RVA: 0x2A273F4 Offset: 0x2A273F4 VA: 0x2A273F4
	|-ArraySortHelper<UnitySynchronizationContext.WorkRequest>.DownHeap
	|
	|-RVA: 0x2A28C08 Offset: 0x2A28C08 VA: 0x2A28C08
	|-ArraySortHelper<Vector2>.DownHeap
	|
	|-RVA: 0x2A2A3FC Offset: 0x2A2A3FC VA: 0x2A2A3FC
	|-ArraySortHelper<Vector3>.DownHeap
	|
	|-RVA: 0x2A2BC68 Offset: 0x2A2BC68 VA: 0x2A2BC68
	|-ArraySortHelper<Vector4>.DownHeap
	|
	|-RVA: 0x27FAC24 Offset: 0x27FAC24 VA: 0x27FAC24
	|-ArraySortHelper<paragraph>.DownHeap
	*/

	// RVA: -1 Offset: -1
	private static void InsertionSort(T[] keys, int lo, int hi, Comparison<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27A33E0 Offset: 0x27A33E0 VA: 0x27A33E0
	|-ArraySortHelper<BidStackData>.InsertionSort
	|
	|-RVA: 0x27A4B9C Offset: 0x27A4B9C VA: 0x27A4B9C
	|-ArraySortHelper<ButtonInfo>.InsertionSort
	|
	|-RVA: 0x27A64B8 Offset: 0x27A64B8 VA: 0x27A64B8
	|-ArraySortHelper<CandleChartData.CandleValue>.InsertionSort
	|
	|-RVA: 0x27A7C44 Offset: 0x27A7C44 VA: 0x27A7C44
	|-ArraySortHelper<DoubleVector2>.InsertionSort
	|
	|-RVA: 0x27A94A0 Offset: 0x27A94A0 VA: 0x27A94A0
	|-ArraySortHelper<DoubleVector3>.InsertionSort
	|
	|-RVA: 0x27AAE64 Offset: 0x27AAE64 VA: 0x27AAE64
	|-ArraySortHelper<MixedSeriesGenericValue>.InsertionSort
	|
	|-RVA: 0x27AC574 Offset: 0x27AC574 VA: 0x27AC574
	|-ArraySortHelper<ChosenLeague.ClubValue>.InsertionSort
	|
	|-RVA: 0x27ADCA8 Offset: 0x27ADCA8 VA: 0x27ADCA8
	|-ArraySortHelper<CameraState.CustomBlendable>.InsertionSort
	|
	|-RVA: 0x2A6A430 Offset: 0x2A6A430 VA: 0x2A6A430
	|-ArraySortHelper<CinemachineClearShot.Pair>.InsertionSort
	|
	|-RVA: 0x2A6BA94 Offset: 0x2A6BA94 VA: 0x2A6BA94
	|-ArraySortHelper<CinemachineStateDrivenCamera.HashPair>.InsertionSort
	|
	|-RVA: 0x2A6D28C Offset: 0x2A6D28C VA: 0x2A6D28C
	|-ArraySortHelper<CupTeamsInfo>.InsertionSort
	|
	|-RVA: 0x2A6EBE0 Offset: 0x2A6EBE0 VA: 0x2A6EBE0
	|-ArraySortHelper<GifImageDesc>.InsertionSort
	|
	|-RVA: 0x2A702CC Offset: 0x2A702CC VA: 0x2A702CC
	|-ArraySortHelper<LeagueWeekNumInfo>.InsertionSort
	|
	|-RVA: 0x2A71BDC Offset: 0x2A71BDC VA: 0x2A71BDC
	|-ArraySortHelper<JsonPosition>.InsertionSort
	|
	|-RVA: 0x2A733A0 Offset: 0x2A733A0 VA: 0x2A733A0
	|-ArraySortHelper<StructMultiKey<object, object>>.InsertionSort
	|
	|-RVA: 0x2A74CD8 Offset: 0x2A74CD8 VA: 0x2A74CD8
	|-ArraySortHelper<BIHNode>.InsertionSort
	|
	|-RVA: 0x2A766A0 Offset: 0x2A766A0 VA: 0x2A766A0
	|-ArraySortHelper<DFNode>.InsertionSort
	|
	|-RVA: 0x2A77DA4 Offset: 0x2A77DA4 VA: 0x2A77DA4
	|-ArraySortHelper<HalfEdgeMesh.Face>.InsertionSort
	|
	|-RVA: 0x2A796B4 Offset: 0x2A796B4 VA: 0x2A796B4
	|-ArraySortHelper<HalfEdgeMesh.HalfEdge>.InsertionSort
	|
	|-RVA: 0x2A7B054 Offset: 0x2A7B054 VA: 0x2A7B054
	|-ArraySortHelper<HalfEdgeMesh.Vertex>.InsertionSort
	|
	|-RVA: 0x2A7C818 Offset: 0x2A7C818 VA: 0x2A7C818
	|-ArraySortHelper<StructuralConstraint>.InsertionSort
	|
	|-RVA: 0x2A7E00C Offset: 0x2A7E00C VA: 0x2A7E00C
	|-ArraySortHelper<PlayerConcernDebug.ClubConcernCount>.InsertionSort
	|
	|-RVA: 0x2A7F78C Offset: 0x2A7F78C VA: 0x2A7F78C
	|-ArraySortHelper<SQLiteConnection.IndexedColumn>.InsertionSort
	|
	|-RVA: 0x2A80E54 Offset: 0x2A80E54 VA: 0x2A80E54
	|-ArraySortHelper<bool>.InsertionSort
	|
	|-RVA: 0x2A824C0 Offset: 0x2A824C0 VA: 0x2A824C0
	|-ArraySortHelper<byte>.InsertionSort
	|
	|-RVA: 0x2A83B24 Offset: 0x2A83B24 VA: 0x2A83B24
	|-ArraySortHelper<char>.InsertionSort
	|
	|-RVA: 0x2A85258 Offset: 0x2A85258 VA: 0x2A85258
	|-ArraySortHelper<DictionaryEntry>.InsertionSort
	|
	|-RVA: 0x2A869B4 Offset: 0x2A869B4 VA: 0x2A869B4
	|-ArraySortHelper<KeyValuePair<DateTime, object>>.InsertionSort
	|
	|-RVA: 0x2A88110 Offset: 0x2A88110 VA: 0x2A88110
	|-ArraySortHelper<KeyValuePair<short, object>>.InsertionSort
	|
	|-RVA: 0x2AC8424 Offset: 0x2AC8424 VA: 0x2AC8424
	|-ArraySortHelper<KeyValuePair<int, byte>>.InsertionSort
	|
	|-RVA: 0x2AC9B58 Offset: 0x2AC9B58 VA: 0x2AC9B58
	|-ArraySortHelper<KeyValuePair<int, DateTime>>.InsertionSort
	|
	|-RVA: 0x2ACB1E4 Offset: 0x2ACB1E4 VA: 0x2ACB1E4
	|-ArraySortHelper<KeyValuePair<int, short>>.InsertionSort
	|
	|-RVA: 0x2ACC848 Offset: 0x2ACC848 VA: 0x2ACC848
	|-ArraySortHelper<KeyValuePair<int, int>>.InsertionSort
	|
	|-RVA: 0x2ACDF7C Offset: 0x2ACDF7C VA: 0x2ACDF7C
	|-ArraySortHelper<KeyValuePair<int, object>>.InsertionSort
	|
	|-RVA: 0x2ACF608 Offset: 0x2ACF608 VA: 0x2ACF608
	|-ArraySortHelper<KeyValuePair<int, float>>.InsertionSort
	|
	|-RVA: 0x2AD0D3C Offset: 0x2AD0D3C VA: 0x2AD0D3C
	|-ArraySortHelper<KeyValuePair<object, object>>.InsertionSort
	|
	|-RVA: 0x2AD2498 Offset: 0x2AD2498 VA: 0x2AD2498
	|-ArraySortHelper<KeyValuePair<object, float>>.InsertionSort
	|
	|-RVA: 0x2AD3B24 Offset: 0x2AD3B24 VA: 0x2AD3B24
	|-ArraySortHelper<KeyValuePair<float, int>>.InsertionSort
	|
	|-RVA: 0x2AD5188 Offset: 0x2AD5188 VA: 0x2AD5188
	|-ArraySortHelper<DateTime>.InsertionSort
	|
	|-RVA: 0x2AD68BC Offset: 0x2AD68BC VA: 0x2AD68BC
	|-ArraySortHelper<DateTimeOffset>.InsertionSort
	|
	|-RVA: 0x2AD8018 Offset: 0x2AD8018 VA: 0x2AD8018
	|-ArraySortHelper<Decimal>.InsertionSort
	|
	|-RVA: 0x2AD96A0 Offset: 0x2AD96A0 VA: 0x2AD96A0
	|-ArraySortHelper<double>.InsertionSort
	|
	|-RVA: 0x2ADADD4 Offset: 0x2ADADD4 VA: 0x2ADADD4
	|-ArraySortHelper<ZipGenericExtraField>.InsertionSort
	|
	|-RVA: 0x2ADC460 Offset: 0x2ADC460 VA: 0x2ADC460
	|-ArraySortHelper<short>.InsertionSort
	|
	|-RVA: 0x2ADDAC4 Offset: 0x2ADDAC4 VA: 0x2ADDAC4
	|-ArraySortHelper<int>.InsertionSort
	|
	|-RVA: 0x2ADF128 Offset: 0x2ADF128 VA: 0x2ADF128
	|-ArraySortHelper<Int32Enum>.InsertionSort
	|
	|-RVA: 0x2AE078C Offset: 0x2AE078C VA: 0x2AE078C
	|-ArraySortHelper<long>.InsertionSort
	|
	|-RVA: 0x2AE1DF0 Offset: 0x2AE1DF0 VA: 0x2AE1DF0
	|-ArraySortHelper<IntPtr>.InsertionSort
	|
	|-RVA: 0x2AE3524 Offset: 0x2AE3524 VA: 0x2AE3524
	|-ArraySortHelper<InterpretedFrameInfo>.InsertionSort
	|
	|-RVA: 0x2AE4BB0 Offset: 0x2AE4BB0 VA: 0x2AE4BB0
	|-ArraySortHelper<object>.InsertionSort
	|
	|-RVA: 0x2A2D5B0 Offset: 0x2A2D5B0 VA: 0x2A2D5B0
	|-ArraySortHelper<sbyte>.InsertionSort
	|
	|-RVA: 0x2A2EC10 Offset: 0x2A2EC10 VA: 0x2A2EC10
	|-ArraySortHelper<float>.InsertionSort
	|
	|-RVA: 0x2A30274 Offset: 0x2A30274 VA: 0x2A30274
	|-ArraySortHelper<TimeSpan>.InsertionSort
	|
	|-RVA: 0x2A318D8 Offset: 0x2A318D8 VA: 0x2A318D8
	|-ArraySortHelper<ushort>.InsertionSort
	|
	|-RVA: 0x2A32F3C Offset: 0x2A32F3C VA: 0x2A32F3C
	|-ArraySortHelper<uint>.InsertionSort
	|
	|-RVA: 0x2A345A0 Offset: 0x2A345A0 VA: 0x2A345A0
	|-ArraySortHelper<ulong>.InsertionSort
	|
	|-RVA: 0x2A35CD4 Offset: 0x2A35CD4 VA: 0x2A35CD4
	|-ArraySortHelper<ValueTuple<int, object>>.InsertionSort
	|
	|-RVA: 0x2A3760C Offset: 0x2A3760C VA: 0x2A3760C
	|-ArraySortHelper<ValueTuple<object, ValueTuple<object, int>>>.InsertionSort
	|
	|-RVA: 0x2A38DD0 Offset: 0x2A38DD0 VA: 0x2A38DD0
	|-ArraySortHelper<RangePositionInfo>.InsertionSort
	|
	|-RVA: 0x2A3A52C Offset: 0x2A3A52C VA: 0x2A3A52C
	|-ArraySortHelper<XmlSchemaObjectTable.XmlSchemaObjectEntry>.InsertionSort
	|
	|-RVA: 0x2A3BE8C Offset: 0x2A3BE8C VA: 0x2A3BE8C
	|-ArraySortHelper<TexturePacker.SpriteData>.InsertionSort
	|
	|-RVA: 0x2A3D8A8 Offset: 0x2A3D8A8 VA: 0x2A3D8A8
	|-ArraySortHelper<Settings.NotificationProfile>.InsertionSort
	|
	|-RVA: 0x2A3EFB8 Offset: 0x2A3EFB8 VA: 0x2A3EFB8
	|-ArraySortHelper<AnimatorClipInfo>.InsertionSort
	|
	|-RVA: 0x2A406EC Offset: 0x2A406EC VA: 0x2A406EC
	|-ArraySortHelper<BeforeRenderHelper.OrderBlock>.InsertionSort
	|
	|-RVA: 0x2A41D7C Offset: 0x2A41D7C VA: 0x2A41D7C
	|-ArraySortHelper<Color32>.InsertionSort
	|
	|-RVA: 0x2A43574 Offset: 0x2A43574 VA: 0x2A43574
	|-ArraySortHelper<Color>.InsertionSort
	|
	|-RVA: 0x2A44F2C Offset: 0x2A44F2C VA: 0x2A44F2C
	|-ArraySortHelper<RaycastResult>.InsertionSort
	|
	|-RVA: 0x2A46830 Offset: 0x2A46830 VA: 0x2A46830
	|-ArraySortHelper<RenderGraphMutableResource>.InsertionSort
	|
	|-RVA: 0x2A47F18 Offset: 0x2A47F18 VA: 0x2A47F18
	|-ArraySortHelper<RenderGraphResource>.InsertionSort
	|
	|-RVA: 0x2A49828 Offset: 0x2A49828 VA: 0x2A49828
	|-ArraySortHelper<ContourVertex>.InsertionSort
	|
	|-RVA: 0x2A4B208 Offset: 0x2A4B208 VA: 0x2A4B208
	|-ArraySortHelper<ShadowUtility.Edge>.InsertionSort
	|
	|-RVA: 0x2A0D018 Offset: 0x2A0D018 VA: 0x2A0D018
	|-ArraySortHelper<GradientAlphaKey>.InsertionSort
	|
	|-RVA: 0x2A0E948 Offset: 0x2A0E948 VA: 0x2A0E948
	|-ArraySortHelper<GradientColorKey>.InsertionSort
	|
	|-RVA: 0x2A10310 Offset: 0x2A10310 VA: 0x2A10310
	|-ArraySortHelper<Matrix4x4>.InsertionSort
	|
	|-RVA: 0x2A11AE4 Offset: 0x2A11AE4 VA: 0x2A11AE4
	|-ArraySortHelper<Playable>.InsertionSort
	|
	|-RVA: 0x2A132D8 Offset: 0x2A132D8 VA: 0x2A132D8
	|-ArraySortHelper<PlayableBinding>.InsertionSort
	|
	|-RVA: 0x2A14B1C Offset: 0x2A14B1C VA: 0x2A14B1C
	|-ArraySortHelper<Quaternion>.InsertionSort
	|
	|-RVA: 0x2A1648C Offset: 0x2A1648C VA: 0x2A1648C
	|-ArraySortHelper<RaycastHit2D>.InsertionSort
	|
	|-RVA: 0x2A17E9C Offset: 0x2A17E9C VA: 0x2A17E9C
	|-ArraySortHelper<RaycastHit>.InsertionSort
	|
	|-RVA: 0x2A195AC Offset: 0x2A195AC VA: 0x2A195AC
	|-ArraySortHelper<ShaderTagId>.InsertionSort
	|
	|-RVA: 0x2A1ACE0 Offset: 0x2A1ACE0 VA: 0x2A1ACE0
	|-ArraySortHelper<GlyphRect>.InsertionSort
	|
	|-RVA: 0x2A1C62C Offset: 0x2A1C62C VA: 0x2A1C62C
	|-ArraySortHelper<AnimationOutputWeightProcessor.WeightInfo>.InsertionSort
	|
	|-RVA: 0x2A1DFD8 Offset: 0x2A1DFD8 VA: 0x2A1DFD8
	|-ArraySortHelper<IntervalTreeNode>.InsertionSort
	|
	|-RVA: 0x2A1F978 Offset: 0x2A1F978 VA: 0x2A1F978
	|-ArraySortHelper<IntervalTree.Entry<object>>.InsertionSort
	|
	|-RVA: 0x2A21318 Offset: 0x2A21318 VA: 0x2A21318
	|-ArraySortHelper<TimeNotificationBehaviour.NotificationEntry>.InsertionSort
	|
	|-RVA: 0x2A22BE4 Offset: 0x2A22BE4 VA: 0x2A22BE4
	|-ArraySortHelper<UICharInfo>.InsertionSort
	|
	|-RVA: 0x2A24370 Offset: 0x2A24370 VA: 0x2A24370
	|-ArraySortHelper<UILineInfo>.InsertionSort
	|
	|-RVA: 0x2A25D04 Offset: 0x2A25D04 VA: 0x2A25D04
	|-ArraySortHelper<UIVertex>.InsertionSort
	|
	|-RVA: 0x2A276C0 Offset: 0x2A276C0 VA: 0x2A276C0
	|-ArraySortHelper<UnitySynchronizationContext.WorkRequest>.InsertionSort
	|
	|-RVA: 0x2A28E54 Offset: 0x2A28E54 VA: 0x2A28E54
	|-ArraySortHelper<Vector2>.InsertionSort
	|
	|-RVA: 0x2A2A6B0 Offset: 0x2A2A6B0 VA: 0x2A2A6B0
	|-ArraySortHelper<Vector3>.InsertionSort
	|
	|-RVA: 0x2A2BF00 Offset: 0x2A2BF00 VA: 0x2A2BF00
	|-ArraySortHelper<Vector4>.InsertionSort
	|
	|-RVA: 0x27FAEF0 Offset: 0x27FAEF0 VA: 0x27FAEF0
	|-ArraySortHelper<paragraph>.InsertionSort
	*/
}

// Namespace: System.Collections.Generic
