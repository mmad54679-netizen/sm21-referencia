// namespace: System.Collections.ObjectModel
// kind: class
// source: dump.cs lines 100669-109339

public class ReadOnlyCollection<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IList, ICollection, IReadOnlyList<T>, IReadOnlyCollection<T> // TypeDefIndex: 1467
{
	// Fields
	private IList<T> list; // 0x0
	private object _syncRoot; // 0x0

	// Properties
	public int Count { get; }
	public T Item { get; }
	private bool System.Collections.Generic.ICollection<T>.IsReadOnly { get; }
	private T System.Collections.Generic.IList<T>.Item { get; set; }
	private object System.Collections.ICollection.SyncRoot { get; }
	private bool System.Collections.IList.IsFixedSize { get; }
	private bool System.Collections.IList.IsReadOnly { get; }
	private object System.Collections.IList.Item { get; set; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(IList<T> list) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x269461C Offset: 0x269461C VA: 0x269461C
	|-ReadOnlyCollection<BidStackData>..ctor
	|
	|-RVA: 0x26956D4 Offset: 0x26956D4 VA: 0x26956D4
	|-ReadOnlyCollection<ButtonInfo>..ctor
	|
	|-RVA: 0x26966B4 Offset: 0x26966B4 VA: 0x26966B4
	|-ReadOnlyCollection<CandleChartData.CandleValue>..ctor
	|
	|-RVA: 0x269776C Offset: 0x269776C VA: 0x269776C
	|-ReadOnlyCollection<DoubleVector2>..ctor
	|
	|-RVA: 0x269874C Offset: 0x269874C VA: 0x269874C
	|-ReadOnlyCollection<DoubleVector3>..ctor
	|
	|-RVA: 0x2699760 Offset: 0x2699760 VA: 0x2699760
	|-ReadOnlyCollection<MixedSeriesGenericValue>..ctor
	|
	|-RVA: 0x269A834 Offset: 0x269A834 VA: 0x269A834
	|-ReadOnlyCollection<ChosenLeague.ClubValue>..ctor
	|
	|-RVA: 0x269B7FC Offset: 0x269B7FC VA: 0x269B7FC
	|-ReadOnlyCollection<CameraState.CustomBlendable>..ctor
	|
	|-RVA: 0x269C7DC Offset: 0x269C7DC VA: 0x269C7DC
	|-ReadOnlyCollection<CinemachineClearShot.Pair>..ctor
	|
	|-RVA: 0x269D7A4 Offset: 0x269D7A4 VA: 0x269D7A4
	|-ReadOnlyCollection<CinemachineStateDrivenCamera.HashPair>..ctor
	|
	|-RVA: 0x269E76C Offset: 0x269E76C VA: 0x269E76C
	|-ReadOnlyCollection<CupTeamsInfo>..ctor
	|
	|-RVA: 0x269F770 Offset: 0x269F770 VA: 0x269F770
	|-ReadOnlyCollection<GifImageDesc>..ctor
	|
	|-RVA: 0x26A0828 Offset: 0x26A0828 VA: 0x26A0828
	|-ReadOnlyCollection<LeagueWeekNumInfo>..ctor
	|
	|-RVA: 0x2995DFC Offset: 0x2995DFC VA: 0x2995DFC
	|-ReadOnlyCollection<JsonPosition>..ctor
	|
	|-RVA: 0x2996EB0 Offset: 0x2996EB0 VA: 0x2996EB0
	|-ReadOnlyCollection<StructMultiKey<object, object>>..ctor
	|
	|-RVA: 0x2997E90 Offset: 0x2997E90 VA: 0x2997E90
	|-ReadOnlyCollection<BIHNode>..ctor
	|
	|-RVA: 0x2998F44 Offset: 0x2998F44 VA: 0x2998F44
	|-ReadOnlyCollection<DFNode>..ctor
	|
	|-RVA: 0x2999FFC Offset: 0x2999FFC VA: 0x2999FFC
	|-ReadOnlyCollection<HalfEdgeMesh.Face>..ctor
	|
	|-RVA: 0x299AFC4 Offset: 0x299AFC4 VA: 0x299AFC4
	|-ReadOnlyCollection<HalfEdgeMesh.HalfEdge>..ctor
	|
	|-RVA: 0x299C078 Offset: 0x299C078 VA: 0x299C078
	|-ReadOnlyCollection<HalfEdgeMesh.Vertex>..ctor
	|
	|-RVA: 0x299D12C Offset: 0x299D12C VA: 0x299D12C
	|-ReadOnlyCollection<StructuralConstraint>..ctor
	|
	|-RVA: 0x299E10C Offset: 0x299E10C VA: 0x299E10C
	|-ReadOnlyCollection<PlayerConcernDebug.ClubConcernCount>..ctor
	|
	|-RVA: 0x299F160 Offset: 0x299F160 VA: 0x299F160
	|-ReadOnlyCollection<SQLiteConnection.IndexedColumn>..ctor
	|
	|-RVA: 0x29A0140 Offset: 0x29A0140 VA: 0x29A0140
	|-ReadOnlyCollection<bool>..ctor
	|
	|-RVA: 0x29A1110 Offset: 0x29A1110 VA: 0x29A1110
	|-ReadOnlyCollection<byte>..ctor
	|
	|-RVA: 0x29A20D8 Offset: 0x29A20D8 VA: 0x29A20D8
	|-ReadOnlyCollection<char>..ctor
	|
	|-RVA: 0x29A30A0 Offset: 0x29A30A0 VA: 0x29A30A0
	|-ReadOnlyCollection<DictionaryEntry>..ctor
	|
	|-RVA: 0x29A4080 Offset: 0x29A4080 VA: 0x29A4080
	|-ReadOnlyCollection<KeyValuePair<DateTime, object>>..ctor
	|
	|-RVA: 0x29A5060 Offset: 0x29A5060 VA: 0x29A5060
	|-ReadOnlyCollection<KeyValuePair<short, object>>..ctor
	|
	|-RVA: 0x29A6040 Offset: 0x29A6040 VA: 0x29A6040
	|-ReadOnlyCollection<KeyValuePair<int, byte>>..ctor
	|
	|-RVA: 0x29A7008 Offset: 0x29A7008 VA: 0x29A7008
	|-ReadOnlyCollection<KeyValuePair<int, DateTime>>..ctor
	|
	|-RVA: 0x29A7FE8 Offset: 0x29A7FE8 VA: 0x29A7FE8
	|-ReadOnlyCollection<KeyValuePair<int, short>>..ctor
	|
	|-RVA: 0x29A8FB0 Offset: 0x29A8FB0 VA: 0x29A8FB0
	|-ReadOnlyCollection<KeyValuePair<int, int>>..ctor
	|
	|-RVA: 0x29A9F78 Offset: 0x29A9F78 VA: 0x29A9F78
	|-ReadOnlyCollection<KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0x29AAF58 Offset: 0x29AAF58 VA: 0x29AAF58
	|-ReadOnlyCollection<KeyValuePair<int, float>>..ctor
	|
	|-RVA: 0x29ABF20 Offset: 0x29ABF20 VA: 0x29ABF20
	|-ReadOnlyCollection<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x29ACF00 Offset: 0x29ACF00 VA: 0x29ACF00
	|-ReadOnlyCollection<KeyValuePair<object, float>>..ctor
	|
	|-RVA: 0x29ADEE0 Offset: 0x29ADEE0 VA: 0x29ADEE0
	|-ReadOnlyCollection<KeyValuePair<float, int>>..ctor
	|
	|-RVA: 0x29AEEA8 Offset: 0x29AEEA8 VA: 0x29AEEA8
	|-ReadOnlyCollection<DateTime>..ctor
	|
	|-RVA: 0x29AFE70 Offset: 0x29AFE70 VA: 0x29AFE70
	|-ReadOnlyCollection<DateTimeOffset>..ctor
	|
	|-RVA: 0x29B0E50 Offset: 0x29B0E50 VA: 0x29B0E50
	|-ReadOnlyCollection<Decimal>..ctor
	|
	|-RVA: 0x29B1E30 Offset: 0x29B1E30 VA: 0x29B1E30
	|-ReadOnlyCollection<double>..ctor
	|
	|-RVA: 0x29181E0 Offset: 0x29181E0 VA: 0x29181E0
	|-ReadOnlyCollection<Exception>..ctor
	|-ReadOnlyCollection<ZipArchiveEntry>..ctor
	|-ReadOnlyCollection<Expression>..ctor
	|-ReadOnlyCollection<object>..ctor
	|-ReadOnlyCollection<ExceptionDispatchInfo>..ctor
	|-ReadOnlyCollection<string>..ctor
	|-ReadOnlyCollection<TimeZoneInfo>..ctor
	|-ReadOnlyCollection<ProductDefinition>..ctor
	|
	|-RVA: 0x29B2DF8 Offset: 0x29B2DF8 VA: 0x29B2DF8
	|-ReadOnlyCollection<ZipGenericExtraField>..ctor
	|
	|-RVA: 0x29B3DD8 Offset: 0x29B3DD8 VA: 0x29B3DD8
	|-ReadOnlyCollection<short>..ctor
	|
	|-RVA: 0x29B4DA0 Offset: 0x29B4DA0 VA: 0x29B4DA0
	|-ReadOnlyCollection<int>..ctor
	|
	|-RVA: 0x29142A8 Offset: 0x29142A8 VA: 0x29142A8
	|-ReadOnlyCollection<Int32Enum>..ctor
	|
	|-RVA: 0x2915270 Offset: 0x2915270 VA: 0x2915270
	|-ReadOnlyCollection<long>..ctor
	|
	|-RVA: 0x2916238 Offset: 0x2916238 VA: 0x2916238
	|-ReadOnlyCollection<IntPtr>..ctor
	|
	|-RVA: 0x2917200 Offset: 0x2917200 VA: 0x2917200
	|-ReadOnlyCollection<InterpretedFrameInfo>..ctor
	|
	|-RVA: 0x29190E4 Offset: 0x29190E4 VA: 0x29190E4
	|-ReadOnlyCollection<CustomAttributeNamedArgument>..ctor
	|
	|-RVA: 0x291A198 Offset: 0x291A198 VA: 0x291A198
	|-ReadOnlyCollection<CustomAttributeTypedArgument>..ctor
	|
	|-RVA: 0x291B178 Offset: 0x291B178 VA: 0x291B178
	|-ReadOnlyCollection<sbyte>..ctor
	|
	|-RVA: 0x291C140 Offset: 0x291C140 VA: 0x291C140
	|-ReadOnlyCollection<float>..ctor
	|
	|-RVA: 0x291D108 Offset: 0x291D108 VA: 0x291D108
	|-ReadOnlyCollection<TimeSpan>..ctor
	|
	|-RVA: 0x291E0D0 Offset: 0x291E0D0 VA: 0x291E0D0
	|-ReadOnlyCollection<ushort>..ctor
	|
	|-RVA: 0x291F098 Offset: 0x291F098 VA: 0x291F098
	|-ReadOnlyCollection<uint>..ctor
	|
	|-RVA: 0x2920060 Offset: 0x2920060 VA: 0x2920060
	|-ReadOnlyCollection<ulong>..ctor
	|
	|-RVA: 0x2921028 Offset: 0x2921028 VA: 0x2921028
	|-ReadOnlyCollection<ValueTuple<int, object>>..ctor
	|
	|-RVA: 0x2922008 Offset: 0x2922008 VA: 0x2922008
	|-ReadOnlyCollection<ValueTuple<object, ValueTuple<object, int>>>..ctor
	|
	|-RVA: 0x29230BC Offset: 0x29230BC VA: 0x29230BC
	|-ReadOnlyCollection<RangePositionInfo>..ctor
	|
	|-RVA: 0x292409C Offset: 0x292409C VA: 0x292409C
	|-ReadOnlyCollection<XmlSchemaObjectTable.XmlSchemaObjectEntry>..ctor
	|
	|-RVA: 0x292507C Offset: 0x292507C VA: 0x292507C
	|-ReadOnlyCollection<TexturePacker.SpriteData>..ctor
	|
	|-RVA: 0x2926134 Offset: 0x2926134 VA: 0x2926134
	|-ReadOnlyCollection<Settings.NotificationProfile>..ctor
	|
	|-RVA: 0x2927214 Offset: 0x2927214 VA: 0x2927214
	|-ReadOnlyCollection<AnimatorClipInfo>..ctor
	|
	|-RVA: 0x29281DC Offset: 0x29281DC VA: 0x29281DC
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>..ctor
	|
	|-RVA: 0x29291BC Offset: 0x29291BC VA: 0x29291BC
	|-ReadOnlyCollection<Color32>..ctor
	|
	|-RVA: 0x292A19C Offset: 0x292A19C VA: 0x292A19C
	|-ReadOnlyCollection<Color>..ctor
	|
	|-RVA: 0x292B1BC Offset: 0x292B1BC VA: 0x292B1BC
	|-ReadOnlyCollection<RaycastResult>..ctor
	|
	|-RVA: 0x292C290 Offset: 0x292C290 VA: 0x292C290
	|-ReadOnlyCollection<RenderGraphMutableResource>..ctor
	|
	|-RVA: 0x292D29C Offset: 0x292D29C VA: 0x292D29C
	|-ReadOnlyCollection<RenderGraphResource>..ctor
	|
	|-RVA: 0x292E264 Offset: 0x292E264 VA: 0x292E264
	|-ReadOnlyCollection<ContourVertex>..ctor
	|
	|-RVA: 0x292F318 Offset: 0x292F318 VA: 0x292F318
	|-ReadOnlyCollection<ShadowUtility.Edge>..ctor
	|
	|-RVA: 0x29303D0 Offset: 0x29303D0 VA: 0x29303D0
	|-ReadOnlyCollection<GradientAlphaKey>..ctor
	|
	|-RVA: 0x29313A8 Offset: 0x29313A8 VA: 0x29313A8
	|-ReadOnlyCollection<GradientColorKey>..ctor
	|
	|-RVA: 0x293245C Offset: 0x293245C VA: 0x293245C
	|-ReadOnlyCollection<Matrix4x4>..ctor
	|
	|-RVA: 0x2933514 Offset: 0x2933514 VA: 0x2933514
	|-ReadOnlyCollection<Playable>..ctor
	|
	|-RVA: 0x27C9744 Offset: 0x27C9744 VA: 0x27C9744
	|-ReadOnlyCollection<PlayableBinding>..ctor
	|
	|-RVA: 0x27CA798 Offset: 0x27CA798 VA: 0x27CA798
	|-ReadOnlyCollection<Quaternion>..ctor
	|
	|-RVA: 0x27CB7B8 Offset: 0x27CB7B8 VA: 0x27CB7B8
	|-ReadOnlyCollection<RaycastHit2D>..ctor
	|
	|-RVA: 0x27CC884 Offset: 0x27CC884 VA: 0x27CC884
	|-ReadOnlyCollection<ShaderTagId>..ctor
	|
	|-RVA: 0x27CD864 Offset: 0x27CD864 VA: 0x27CD864
	|-ReadOnlyCollection<GlyphRect>..ctor
	|
	|-RVA: 0x27CE844 Offset: 0x27CE844 VA: 0x27CE844
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>..ctor
	|
	|-RVA: 0x27CF910 Offset: 0x27CF910 VA: 0x27CF910
	|-ReadOnlyCollection<IntervalTreeNode>..ctor
	|
	|-RVA: 0x27D09C4 Offset: 0x27D09C4 VA: 0x27D09C4
	|-ReadOnlyCollection<IntervalTree.Entry<object>>..ctor
	|
	|-RVA: 0x27D1A78 Offset: 0x27D1A78 VA: 0x27D1A78
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>..ctor
	|
	|-RVA: 0x27D2B2C Offset: 0x27D2B2C VA: 0x27D2B2C
	|-ReadOnlyCollection<UICharInfo>..ctor
	|
	|-RVA: 0x27D3B40 Offset: 0x27D3B40 VA: 0x27D3B40
	|-ReadOnlyCollection<UILineInfo>..ctor
	|
	|-RVA: 0x27D4B20 Offset: 0x27D4B20 VA: 0x27D4B20
	|-ReadOnlyCollection<UIVertex>..ctor
	|
	|-RVA: 0x27D5BF4 Offset: 0x27D5BF4 VA: 0x27D5BF4
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>..ctor
	|
	|-RVA: 0x27D6CA8 Offset: 0x27D6CA8 VA: 0x27D6CA8
	|-ReadOnlyCollection<Vector2>..ctor
	|
	|-RVA: 0x27D7C80 Offset: 0x27D7C80 VA: 0x27D7C80
	|-ReadOnlyCollection<Vector3>..ctor
	|
	|-RVA: 0x27D8C94 Offset: 0x27D8C94 VA: 0x27D8C94
	|-ReadOnlyCollection<Vector4>..ctor
	|
	|-RVA: 0x27D9CB4 Offset: 0x27D9CB4 VA: 0x27D9CB4
	|-ReadOnlyCollection<paragraph>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 33
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2694660 Offset: 0x2694660 VA: 0x2694660
	|-ReadOnlyCollection<BidStackData>.get_Count
	|
	|-RVA: 0x2695718 Offset: 0x2695718 VA: 0x2695718
	|-ReadOnlyCollection<ButtonInfo>.get_Count
	|
	|-RVA: 0x26966F8 Offset: 0x26966F8 VA: 0x26966F8
	|-ReadOnlyCollection<CandleChartData.CandleValue>.get_Count
	|
	|-RVA: 0x26977B0 Offset: 0x26977B0 VA: 0x26977B0
	|-ReadOnlyCollection<DoubleVector2>.get_Count
	|
	|-RVA: 0x2698790 Offset: 0x2698790 VA: 0x2698790
	|-ReadOnlyCollection<DoubleVector3>.get_Count
	|
	|-RVA: 0x26997A4 Offset: 0x26997A4 VA: 0x26997A4
	|-ReadOnlyCollection<MixedSeriesGenericValue>.get_Count
	|
	|-RVA: 0x269A878 Offset: 0x269A878 VA: 0x269A878
	|-ReadOnlyCollection<ChosenLeague.ClubValue>.get_Count
	|
	|-RVA: 0x269B840 Offset: 0x269B840 VA: 0x269B840
	|-ReadOnlyCollection<CameraState.CustomBlendable>.get_Count
	|
	|-RVA: 0x269C820 Offset: 0x269C820 VA: 0x269C820
	|-ReadOnlyCollection<CinemachineClearShot.Pair>.get_Count
	|
	|-RVA: 0x269D7E8 Offset: 0x269D7E8 VA: 0x269D7E8
	|-ReadOnlyCollection<CinemachineStateDrivenCamera.HashPair>.get_Count
	|
	|-RVA: 0x269E7B0 Offset: 0x269E7B0 VA: 0x269E7B0
	|-ReadOnlyCollection<CupTeamsInfo>.get_Count
	|
	|-RVA: 0x269F7B4 Offset: 0x269F7B4 VA: 0x269F7B4
	|-ReadOnlyCollection<GifImageDesc>.get_Count
	|
	|-RVA: 0x26A086C Offset: 0x26A086C VA: 0x26A086C
	|-ReadOnlyCollection<LeagueWeekNumInfo>.get_Count
	|
	|-RVA: 0x2995E40 Offset: 0x2995E40 VA: 0x2995E40
	|-ReadOnlyCollection<JsonPosition>.get_Count
	|
	|-RVA: 0x2996EF4 Offset: 0x2996EF4 VA: 0x2996EF4
	|-ReadOnlyCollection<StructMultiKey<object, object>>.get_Count
	|
	|-RVA: 0x2997ED4 Offset: 0x2997ED4 VA: 0x2997ED4
	|-ReadOnlyCollection<BIHNode>.get_Count
	|
	|-RVA: 0x2998F88 Offset: 0x2998F88 VA: 0x2998F88
	|-ReadOnlyCollection<DFNode>.get_Count
	|
	|-RVA: 0x299A040 Offset: 0x299A040 VA: 0x299A040
	|-ReadOnlyCollection<HalfEdgeMesh.Face>.get_Count
	|
	|-RVA: 0x299B008 Offset: 0x299B008 VA: 0x299B008
	|-ReadOnlyCollection<HalfEdgeMesh.HalfEdge>.get_Count
	|
	|-RVA: 0x299C0BC Offset: 0x299C0BC VA: 0x299C0BC
	|-ReadOnlyCollection<HalfEdgeMesh.Vertex>.get_Count
	|
	|-RVA: 0x299D170 Offset: 0x299D170 VA: 0x299D170
	|-ReadOnlyCollection<StructuralConstraint>.get_Count
	|
	|-RVA: 0x299E150 Offset: 0x299E150 VA: 0x299E150
	|-ReadOnlyCollection<PlayerConcernDebug.ClubConcernCount>.get_Count
	|
	|-RVA: 0x299F1A4 Offset: 0x299F1A4 VA: 0x299F1A4
	|-ReadOnlyCollection<SQLiteConnection.IndexedColumn>.get_Count
	|
	|-RVA: 0x29A0184 Offset: 0x29A0184 VA: 0x29A0184
	|-ReadOnlyCollection<bool>.get_Count
	|
	|-RVA: 0x29A1154 Offset: 0x29A1154 VA: 0x29A1154
	|-ReadOnlyCollection<byte>.get_Count
	|
	|-RVA: 0x29A211C Offset: 0x29A211C VA: 0x29A211C
	|-ReadOnlyCollection<char>.get_Count
	|
	|-RVA: 0x29A30E4 Offset: 0x29A30E4 VA: 0x29A30E4
	|-ReadOnlyCollection<DictionaryEntry>.get_Count
	|
	|-RVA: 0x29A40C4 Offset: 0x29A40C4 VA: 0x29A40C4
	|-ReadOnlyCollection<KeyValuePair<DateTime, object>>.get_Count
	|
	|-RVA: 0x29A50A4 Offset: 0x29A50A4 VA: 0x29A50A4
	|-ReadOnlyCollection<KeyValuePair<short, object>>.get_Count
	|
	|-RVA: 0x29A6084 Offset: 0x29A6084 VA: 0x29A6084
	|-ReadOnlyCollection<KeyValuePair<int, byte>>.get_Count
	|
	|-RVA: 0x29A704C Offset: 0x29A704C VA: 0x29A704C
	|-ReadOnlyCollection<KeyValuePair<int, DateTime>>.get_Count
	|
	|-RVA: 0x29A802C Offset: 0x29A802C VA: 0x29A802C
	|-ReadOnlyCollection<KeyValuePair<int, short>>.get_Count
	|
	|-RVA: 0x29A8FF4 Offset: 0x29A8FF4 VA: 0x29A8FF4
	|-ReadOnlyCollection<KeyValuePair<int, int>>.get_Count
	|
	|-RVA: 0x29A9FBC Offset: 0x29A9FBC VA: 0x29A9FBC
	|-ReadOnlyCollection<KeyValuePair<int, object>>.get_Count
	|
	|-RVA: 0x29AAF9C Offset: 0x29AAF9C VA: 0x29AAF9C
	|-ReadOnlyCollection<KeyValuePair<int, float>>.get_Count
	|
	|-RVA: 0x29ABF64 Offset: 0x29ABF64 VA: 0x29ABF64
	|-ReadOnlyCollection<KeyValuePair<object, object>>.get_Count
	|
	|-RVA: 0x29ACF44 Offset: 0x29ACF44 VA: 0x29ACF44
	|-ReadOnlyCollection<KeyValuePair<object, float>>.get_Count
	|
	|-RVA: 0x29ADF24 Offset: 0x29ADF24 VA: 0x29ADF24
	|-ReadOnlyCollection<KeyValuePair<float, int>>.get_Count
	|
	|-RVA: 0x29AEEEC Offset: 0x29AEEEC VA: 0x29AEEEC
	|-ReadOnlyCollection<DateTime>.get_Count
	|
	|-RVA: 0x29AFEB4 Offset: 0x29AFEB4 VA: 0x29AFEB4
	|-ReadOnlyCollection<DateTimeOffset>.get_Count
	|
	|-RVA: 0x29B0E94 Offset: 0x29B0E94 VA: 0x29B0E94
	|-ReadOnlyCollection<Decimal>.get_Count
	|
	|-RVA: 0x29B1E74 Offset: 0x29B1E74 VA: 0x29B1E74
	|-ReadOnlyCollection<double>.get_Count
	|
	|-RVA: 0x2918224 Offset: 0x2918224 VA: 0x2918224
	|-ReadOnlyCollection<Exception>.get_Count
	|-ReadOnlyCollection<CatchBlock>.get_Count
	|-ReadOnlyCollection<ElementInit>.get_Count
	|-ReadOnlyCollection<Expression>.get_Count
	|-ReadOnlyCollection<ParameterExpression>.get_Count
	|-ReadOnlyCollection<SwitchCase>.get_Count
	|-ReadOnlyCollection<object>.get_Count
	|-ReadOnlyCollection<MemberInfo>.get_Count
	|-ReadOnlyCollection<ExceptionDispatchInfo>.get_Count
	|-ReadOnlyCollection<string>.get_Count
	|-ReadOnlyCollection<ProductDefinition>.get_Count
	|-ReadOnlyCollection<VolumeParameter>.get_Count
	|
	|-RVA: 0x29B2E3C Offset: 0x29B2E3C VA: 0x29B2E3C
	|-ReadOnlyCollection<ZipGenericExtraField>.get_Count
	|
	|-RVA: 0x29B3E1C Offset: 0x29B3E1C VA: 0x29B3E1C
	|-ReadOnlyCollection<short>.get_Count
	|
	|-RVA: 0x29B4DE4 Offset: 0x29B4DE4 VA: 0x29B4DE4
	|-ReadOnlyCollection<int>.get_Count
	|
	|-RVA: 0x29142EC Offset: 0x29142EC VA: 0x29142EC
	|-ReadOnlyCollection<Int32Enum>.get_Count
	|
	|-RVA: 0x29152B4 Offset: 0x29152B4 VA: 0x29152B4
	|-ReadOnlyCollection<long>.get_Count
	|
	|-RVA: 0x291627C Offset: 0x291627C VA: 0x291627C
	|-ReadOnlyCollection<IntPtr>.get_Count
	|
	|-RVA: 0x2917244 Offset: 0x2917244 VA: 0x2917244
	|-ReadOnlyCollection<InterpretedFrameInfo>.get_Count
	|
	|-RVA: 0x2919128 Offset: 0x2919128 VA: 0x2919128
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.get_Count
	|
	|-RVA: 0x291A1DC Offset: 0x291A1DC VA: 0x291A1DC
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.get_Count
	|
	|-RVA: 0x291B1BC Offset: 0x291B1BC VA: 0x291B1BC
	|-ReadOnlyCollection<sbyte>.get_Count
	|
	|-RVA: 0x291C184 Offset: 0x291C184 VA: 0x291C184
	|-ReadOnlyCollection<float>.get_Count
	|
	|-RVA: 0x291D14C Offset: 0x291D14C VA: 0x291D14C
	|-ReadOnlyCollection<TimeSpan>.get_Count
	|
	|-RVA: 0x291E114 Offset: 0x291E114 VA: 0x291E114
	|-ReadOnlyCollection<ushort>.get_Count
	|
	|-RVA: 0x291F0DC Offset: 0x291F0DC VA: 0x291F0DC
	|-ReadOnlyCollection<uint>.get_Count
	|
	|-RVA: 0x29200A4 Offset: 0x29200A4 VA: 0x29200A4
	|-ReadOnlyCollection<ulong>.get_Count
	|
	|-RVA: 0x292106C Offset: 0x292106C VA: 0x292106C
	|-ReadOnlyCollection<ValueTuple<int, object>>.get_Count
	|
	|-RVA: 0x292204C Offset: 0x292204C VA: 0x292204C
	|-ReadOnlyCollection<ValueTuple<object, ValueTuple<object, int>>>.get_Count
	|
	|-RVA: 0x2923100 Offset: 0x2923100 VA: 0x2923100
	|-ReadOnlyCollection<RangePositionInfo>.get_Count
	|
	|-RVA: 0x29240E0 Offset: 0x29240E0 VA: 0x29240E0
	|-ReadOnlyCollection<XmlSchemaObjectTable.XmlSchemaObjectEntry>.get_Count
	|
	|-RVA: 0x29250C0 Offset: 0x29250C0 VA: 0x29250C0
	|-ReadOnlyCollection<TexturePacker.SpriteData>.get_Count
	|
	|-RVA: 0x2926178 Offset: 0x2926178 VA: 0x2926178
	|-ReadOnlyCollection<Settings.NotificationProfile>.get_Count
	|
	|-RVA: 0x2927258 Offset: 0x2927258 VA: 0x2927258
	|-ReadOnlyCollection<AnimatorClipInfo>.get_Count
	|
	|-RVA: 0x2928220 Offset: 0x2928220 VA: 0x2928220
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.get_Count
	|
	|-RVA: 0x2929200 Offset: 0x2929200 VA: 0x2929200
	|-ReadOnlyCollection<Color32>.get_Count
	|
	|-RVA: 0x292A1E0 Offset: 0x292A1E0 VA: 0x292A1E0
	|-ReadOnlyCollection<Color>.get_Count
	|
	|-RVA: 0x292B200 Offset: 0x292B200 VA: 0x292B200
	|-ReadOnlyCollection<RaycastResult>.get_Count
	|
	|-RVA: 0x292C2D4 Offset: 0x292C2D4 VA: 0x292C2D4
	|-ReadOnlyCollection<RenderGraphMutableResource>.get_Count
	|
	|-RVA: 0x292D2E0 Offset: 0x292D2E0 VA: 0x292D2E0
	|-ReadOnlyCollection<RenderGraphResource>.get_Count
	|
	|-RVA: 0x292E2A8 Offset: 0x292E2A8 VA: 0x292E2A8
	|-ReadOnlyCollection<ContourVertex>.get_Count
	|
	|-RVA: 0x292F35C Offset: 0x292F35C VA: 0x292F35C
	|-ReadOnlyCollection<ShadowUtility.Edge>.get_Count
	|
	|-RVA: 0x2930414 Offset: 0x2930414 VA: 0x2930414
	|-ReadOnlyCollection<GradientAlphaKey>.get_Count
	|
	|-RVA: 0x29313EC Offset: 0x29313EC VA: 0x29313EC
	|-ReadOnlyCollection<GradientColorKey>.get_Count
	|
	|-RVA: 0x29324A0 Offset: 0x29324A0 VA: 0x29324A0
	|-ReadOnlyCollection<Matrix4x4>.get_Count
	|
	|-RVA: 0x2933558 Offset: 0x2933558 VA: 0x2933558
	|-ReadOnlyCollection<Playable>.get_Count
	|
	|-RVA: 0x27C9788 Offset: 0x27C9788 VA: 0x27C9788
	|-ReadOnlyCollection<PlayableBinding>.get_Count
	|
	|-RVA: 0x27CA7DC Offset: 0x27CA7DC VA: 0x27CA7DC
	|-ReadOnlyCollection<Quaternion>.get_Count
	|
	|-RVA: 0x27CB7FC Offset: 0x27CB7FC VA: 0x27CB7FC
	|-ReadOnlyCollection<RaycastHit2D>.get_Count
	|
	|-RVA: 0x27CC8C8 Offset: 0x27CC8C8 VA: 0x27CC8C8
	|-ReadOnlyCollection<ShaderTagId>.get_Count
	|
	|-RVA: 0x27CD8A8 Offset: 0x27CD8A8 VA: 0x27CD8A8
	|-ReadOnlyCollection<GlyphRect>.get_Count
	|
	|-RVA: 0x27CE888 Offset: 0x27CE888 VA: 0x27CE888
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.get_Count
	|
	|-RVA: 0x27CF954 Offset: 0x27CF954 VA: 0x27CF954
	|-ReadOnlyCollection<IntervalTreeNode>.get_Count
	|
	|-RVA: 0x27D0A08 Offset: 0x27D0A08 VA: 0x27D0A08
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.get_Count
	|
	|-RVA: 0x27D1ABC Offset: 0x27D1ABC VA: 0x27D1ABC
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.get_Count
	|
	|-RVA: 0x27D2B70 Offset: 0x27D2B70 VA: 0x27D2B70
	|-ReadOnlyCollection<UICharInfo>.get_Count
	|
	|-RVA: 0x27D3B84 Offset: 0x27D3B84 VA: 0x27D3B84
	|-ReadOnlyCollection<UILineInfo>.get_Count
	|
	|-RVA: 0x27D4B64 Offset: 0x27D4B64 VA: 0x27D4B64
	|-ReadOnlyCollection<UIVertex>.get_Count
	|
	|-RVA: 0x27D5C38 Offset: 0x27D5C38 VA: 0x27D5C38
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.get_Count
	|
	|-RVA: 0x27D6CEC Offset: 0x27D6CEC VA: 0x27D6CEC
	|-ReadOnlyCollection<Vector2>.get_Count
	|
	|-RVA: 0x27D7CC4 Offset: 0x27D7CC4 VA: 0x27D7CC4
	|-ReadOnlyCollection<Vector3>.get_Count
	|
	|-RVA: 0x27D8CD8 Offset: 0x27D8CD8 VA: 0x27D8CD8
	|-ReadOnlyCollection<Vector4>.get_Count
	|
	|-RVA: 0x27D9CF8 Offset: 0x27D9CF8 VA: 0x27D9CF8
	|-ReadOnlyCollection<paragraph>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 32
	public T get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x29182C0 Offset: 0x29182C0 VA: 0x29182C0
	|-ReadOnlyCollection<ElementInit>.get_Item
	|-ReadOnlyCollection<Expression>.get_Item
	|-ReadOnlyCollection<ParameterExpression>.get_Item
	|-ReadOnlyCollection<SwitchCase>.get_Item
	|-ReadOnlyCollection<MemberInfo>.get_Item
	|-ReadOnlyCollection<VolumeParameter>.get_Item
	|-ReadOnlyCollection<Exception>.get_Item
	|-ReadOnlyCollection<object>.get_Item
	|-ReadOnlyCollection<ExceptionDispatchInfo>.get_Item
	|
	|-RVA: 0x26946FC Offset: 0x26946FC VA: 0x26946FC
	|-ReadOnlyCollection<BidStackData>.get_Item
	|
	|-RVA: 0x26957B4 Offset: 0x26957B4 VA: 0x26957B4
	|-ReadOnlyCollection<ButtonInfo>.get_Item
	|
	|-RVA: 0x2696794 Offset: 0x2696794 VA: 0x2696794
	|-ReadOnlyCollection<CandleChartData.CandleValue>.get_Item
	|
	|-RVA: 0x269784C Offset: 0x269784C VA: 0x269784C
	|-ReadOnlyCollection<DoubleVector2>.get_Item
	|
	|-RVA: 0x269882C Offset: 0x269882C VA: 0x269882C
	|-ReadOnlyCollection<DoubleVector3>.get_Item
	|
	|-RVA: 0x2699840 Offset: 0x2699840 VA: 0x2699840
	|-ReadOnlyCollection<MixedSeriesGenericValue>.get_Item
	|
	|-RVA: 0x269A914 Offset: 0x269A914 VA: 0x269A914
	|-ReadOnlyCollection<ChosenLeague.ClubValue>.get_Item
	|
	|-RVA: 0x269B8DC Offset: 0x269B8DC VA: 0x269B8DC
	|-ReadOnlyCollection<CameraState.CustomBlendable>.get_Item
	|
	|-RVA: 0x269C8BC Offset: 0x269C8BC VA: 0x269C8BC
	|-ReadOnlyCollection<CinemachineClearShot.Pair>.get_Item
	|
	|-RVA: 0x269D884 Offset: 0x269D884 VA: 0x269D884
	|-ReadOnlyCollection<CinemachineStateDrivenCamera.HashPair>.get_Item
	|
	|-RVA: 0x269E84C Offset: 0x269E84C VA: 0x269E84C
	|-ReadOnlyCollection<CupTeamsInfo>.get_Item
	|
	|-RVA: 0x269F850 Offset: 0x269F850 VA: 0x269F850
	|-ReadOnlyCollection<GifImageDesc>.get_Item
	|
	|-RVA: 0x26A0908 Offset: 0x26A0908 VA: 0x26A0908
	|-ReadOnlyCollection<LeagueWeekNumInfo>.get_Item
	|
	|-RVA: 0x2995EDC Offset: 0x2995EDC VA: 0x2995EDC
	|-ReadOnlyCollection<JsonPosition>.get_Item
	|
	|-RVA: 0x2996F90 Offset: 0x2996F90 VA: 0x2996F90
	|-ReadOnlyCollection<StructMultiKey<object, object>>.get_Item
	|
	|-RVA: 0x2997F70 Offset: 0x2997F70 VA: 0x2997F70
	|-ReadOnlyCollection<BIHNode>.get_Item
	|
	|-RVA: 0x2999024 Offset: 0x2999024 VA: 0x2999024
	|-ReadOnlyCollection<DFNode>.get_Item
	|
	|-RVA: 0x299A0DC Offset: 0x299A0DC VA: 0x299A0DC
	|-ReadOnlyCollection<HalfEdgeMesh.Face>.get_Item
	|
	|-RVA: 0x299B0A4 Offset: 0x299B0A4 VA: 0x299B0A4
	|-ReadOnlyCollection<HalfEdgeMesh.HalfEdge>.get_Item
	|
	|-RVA: 0x299C158 Offset: 0x299C158 VA: 0x299C158
	|-ReadOnlyCollection<HalfEdgeMesh.Vertex>.get_Item
	|
	|-RVA: 0x299D20C Offset: 0x299D20C VA: 0x299D20C
	|-ReadOnlyCollection<StructuralConstraint>.get_Item
	|
	|-RVA: 0x299E1EC Offset: 0x299E1EC VA: 0x299E1EC
	|-ReadOnlyCollection<PlayerConcernDebug.ClubConcernCount>.get_Item
	|
	|-RVA: 0x299F240 Offset: 0x299F240 VA: 0x299F240
	|-ReadOnlyCollection<SQLiteConnection.IndexedColumn>.get_Item
	|
	|-RVA: 0x29A0220 Offset: 0x29A0220 VA: 0x29A0220
	|-ReadOnlyCollection<bool>.get_Item
	|
	|-RVA: 0x29A11F0 Offset: 0x29A11F0 VA: 0x29A11F0
	|-ReadOnlyCollection<byte>.get_Item
	|
	|-RVA: 0x29A21B8 Offset: 0x29A21B8 VA: 0x29A21B8
	|-ReadOnlyCollection<char>.get_Item
	|
	|-RVA: 0x29A3180 Offset: 0x29A3180 VA: 0x29A3180
	|-ReadOnlyCollection<DictionaryEntry>.get_Item
	|
	|-RVA: 0x29A4160 Offset: 0x29A4160 VA: 0x29A4160
	|-ReadOnlyCollection<KeyValuePair<DateTime, object>>.get_Item
	|
	|-RVA: 0x29A5140 Offset: 0x29A5140 VA: 0x29A5140
	|-ReadOnlyCollection<KeyValuePair<short, object>>.get_Item
	|
	|-RVA: 0x29A6120 Offset: 0x29A6120 VA: 0x29A6120
	|-ReadOnlyCollection<KeyValuePair<int, byte>>.get_Item
	|
	|-RVA: 0x29A70E8 Offset: 0x29A70E8 VA: 0x29A70E8
	|-ReadOnlyCollection<KeyValuePair<int, DateTime>>.get_Item
	|
	|-RVA: 0x29A80C8 Offset: 0x29A80C8 VA: 0x29A80C8
	|-ReadOnlyCollection<KeyValuePair<int, short>>.get_Item
	|
	|-RVA: 0x29A9090 Offset: 0x29A9090 VA: 0x29A9090
	|-ReadOnlyCollection<KeyValuePair<int, int>>.get_Item
	|
	|-RVA: 0x29AA058 Offset: 0x29AA058 VA: 0x29AA058
	|-ReadOnlyCollection<KeyValuePair<int, object>>.get_Item
	|
	|-RVA: 0x29AB038 Offset: 0x29AB038 VA: 0x29AB038
	|-ReadOnlyCollection<KeyValuePair<int, float>>.get_Item
	|
	|-RVA: 0x29AC000 Offset: 0x29AC000 VA: 0x29AC000
	|-ReadOnlyCollection<KeyValuePair<object, object>>.get_Item
	|
	|-RVA: 0x29ACFE0 Offset: 0x29ACFE0 VA: 0x29ACFE0
	|-ReadOnlyCollection<KeyValuePair<object, float>>.get_Item
	|
	|-RVA: 0x29ADFC0 Offset: 0x29ADFC0 VA: 0x29ADFC0
	|-ReadOnlyCollection<KeyValuePair<float, int>>.get_Item
	|
	|-RVA: 0x29AEF88 Offset: 0x29AEF88 VA: 0x29AEF88
	|-ReadOnlyCollection<DateTime>.get_Item
	|
	|-RVA: 0x29AFF50 Offset: 0x29AFF50 VA: 0x29AFF50
	|-ReadOnlyCollection<DateTimeOffset>.get_Item
	|
	|-RVA: 0x29B0F30 Offset: 0x29B0F30 VA: 0x29B0F30
	|-ReadOnlyCollection<Decimal>.get_Item
	|
	|-RVA: 0x29B1F10 Offset: 0x29B1F10 VA: 0x29B1F10
	|-ReadOnlyCollection<double>.get_Item
	|
	|-RVA: 0x29B2ED8 Offset: 0x29B2ED8 VA: 0x29B2ED8
	|-ReadOnlyCollection<ZipGenericExtraField>.get_Item
	|
	|-RVA: 0x29B3EB8 Offset: 0x29B3EB8 VA: 0x29B3EB8
	|-ReadOnlyCollection<short>.get_Item
	|
	|-RVA: 0x29B4E80 Offset: 0x29B4E80 VA: 0x29B4E80
	|-ReadOnlyCollection<int>.get_Item
	|
	|-RVA: 0x2914388 Offset: 0x2914388 VA: 0x2914388
	|-ReadOnlyCollection<Int32Enum>.get_Item
	|
	|-RVA: 0x2915350 Offset: 0x2915350 VA: 0x2915350
	|-ReadOnlyCollection<long>.get_Item
	|
	|-RVA: 0x2916318 Offset: 0x2916318 VA: 0x2916318
	|-ReadOnlyCollection<IntPtr>.get_Item
	|
	|-RVA: 0x29172E0 Offset: 0x29172E0 VA: 0x29172E0
	|-ReadOnlyCollection<InterpretedFrameInfo>.get_Item
	|
	|-RVA: 0x29191C4 Offset: 0x29191C4 VA: 0x29191C4
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.get_Item
	|
	|-RVA: 0x291A278 Offset: 0x291A278 VA: 0x291A278
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.get_Item
	|
	|-RVA: 0x291B258 Offset: 0x291B258 VA: 0x291B258
	|-ReadOnlyCollection<sbyte>.get_Item
	|
	|-RVA: 0x291C220 Offset: 0x291C220 VA: 0x291C220
	|-ReadOnlyCollection<float>.get_Item
	|
	|-RVA: 0x291D1E8 Offset: 0x291D1E8 VA: 0x291D1E8
	|-ReadOnlyCollection<TimeSpan>.get_Item
	|
	|-RVA: 0x291E1B0 Offset: 0x291E1B0 VA: 0x291E1B0
	|-ReadOnlyCollection<ushort>.get_Item
	|
	|-RVA: 0x291F178 Offset: 0x291F178 VA: 0x291F178
	|-ReadOnlyCollection<uint>.get_Item
	|
	|-RVA: 0x2920140 Offset: 0x2920140 VA: 0x2920140
	|-ReadOnlyCollection<ulong>.get_Item
	|
	|-RVA: 0x2921108 Offset: 0x2921108 VA: 0x2921108
	|-ReadOnlyCollection<ValueTuple<int, object>>.get_Item
	|
	|-RVA: 0x29220E8 Offset: 0x29220E8 VA: 0x29220E8
	|-ReadOnlyCollection<ValueTuple<object, ValueTuple<object, int>>>.get_Item
	|
	|-RVA: 0x292319C Offset: 0x292319C VA: 0x292319C
	|-ReadOnlyCollection<RangePositionInfo>.get_Item
	|
	|-RVA: 0x292417C Offset: 0x292417C VA: 0x292417C
	|-ReadOnlyCollection<XmlSchemaObjectTable.XmlSchemaObjectEntry>.get_Item
	|
	|-RVA: 0x292515C Offset: 0x292515C VA: 0x292515C
	|-ReadOnlyCollection<TexturePacker.SpriteData>.get_Item
	|
	|-RVA: 0x2926214 Offset: 0x2926214 VA: 0x2926214
	|-ReadOnlyCollection<Settings.NotificationProfile>.get_Item
	|
	|-RVA: 0x29272F4 Offset: 0x29272F4 VA: 0x29272F4
	|-ReadOnlyCollection<AnimatorClipInfo>.get_Item
	|
	|-RVA: 0x29282BC Offset: 0x29282BC VA: 0x29282BC
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.get_Item
	|
	|-RVA: 0x292929C Offset: 0x292929C VA: 0x292929C
	|-ReadOnlyCollection<Color32>.get_Item
	|
	|-RVA: 0x292A27C Offset: 0x292A27C VA: 0x292A27C
	|-ReadOnlyCollection<Color>.get_Item
	|
	|-RVA: 0x292B29C Offset: 0x292B29C VA: 0x292B29C
	|-ReadOnlyCollection<RaycastResult>.get_Item
	|
	|-RVA: 0x292C370 Offset: 0x292C370 VA: 0x292C370
	|-ReadOnlyCollection<RenderGraphMutableResource>.get_Item
	|
	|-RVA: 0x292D37C Offset: 0x292D37C VA: 0x292D37C
	|-ReadOnlyCollection<RenderGraphResource>.get_Item
	|
	|-RVA: 0x292E344 Offset: 0x292E344 VA: 0x292E344
	|-ReadOnlyCollection<ContourVertex>.get_Item
	|
	|-RVA: 0x292F3F8 Offset: 0x292F3F8 VA: 0x292F3F8
	|-ReadOnlyCollection<ShadowUtility.Edge>.get_Item
	|
	|-RVA: 0x29304B0 Offset: 0x29304B0 VA: 0x29304B0
	|-ReadOnlyCollection<GradientAlphaKey>.get_Item
	|
	|-RVA: 0x2931488 Offset: 0x2931488 VA: 0x2931488
	|-ReadOnlyCollection<GradientColorKey>.get_Item
	|
	|-RVA: 0x293253C Offset: 0x293253C VA: 0x293253C
	|-ReadOnlyCollection<Matrix4x4>.get_Item
	|
	|-RVA: 0x29335F4 Offset: 0x29335F4 VA: 0x29335F4
	|-ReadOnlyCollection<Playable>.get_Item
	|
	|-RVA: 0x27C9824 Offset: 0x27C9824 VA: 0x27C9824
	|-ReadOnlyCollection<PlayableBinding>.get_Item
	|
	|-RVA: 0x27CA878 Offset: 0x27CA878 VA: 0x27CA878
	|-ReadOnlyCollection<Quaternion>.get_Item
	|
	|-RVA: 0x27CB898 Offset: 0x27CB898 VA: 0x27CB898
	|-ReadOnlyCollection<RaycastHit2D>.get_Item
	|
	|-RVA: 0x27CC964 Offset: 0x27CC964 VA: 0x27CC964
	|-ReadOnlyCollection<ShaderTagId>.get_Item
	|
	|-RVA: 0x27CD944 Offset: 0x27CD944 VA: 0x27CD944
	|-ReadOnlyCollection<GlyphRect>.get_Item
	|
	|-RVA: 0x27CE924 Offset: 0x27CE924 VA: 0x27CE924
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.get_Item
	|
	|-RVA: 0x27CF9F0 Offset: 0x27CF9F0 VA: 0x27CF9F0
	|-ReadOnlyCollection<IntervalTreeNode>.get_Item
	|
	|-RVA: 0x27D0AA4 Offset: 0x27D0AA4 VA: 0x27D0AA4
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.get_Item
	|
	|-RVA: 0x27D1B58 Offset: 0x27D1B58 VA: 0x27D1B58
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.get_Item
	|
	|-RVA: 0x27D2C0C Offset: 0x27D2C0C VA: 0x27D2C0C
	|-ReadOnlyCollection<UICharInfo>.get_Item
	|
	|-RVA: 0x27D3C20 Offset: 0x27D3C20 VA: 0x27D3C20
	|-ReadOnlyCollection<UILineInfo>.get_Item
	|
	|-RVA: 0x27D4C00 Offset: 0x27D4C00 VA: 0x27D4C00
	|-ReadOnlyCollection<UIVertex>.get_Item
	|
	|-RVA: 0x27D5CD4 Offset: 0x27D5CD4 VA: 0x27D5CD4
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.get_Item
	|
	|-RVA: 0x27D6D88 Offset: 0x27D6D88 VA: 0x27D6D88
	|-ReadOnlyCollection<Vector2>.get_Item
	|
	|-RVA: 0x27D7D60 Offset: 0x27D7D60 VA: 0x27D7D60
	|-ReadOnlyCollection<Vector3>.get_Item
	|
	|-RVA: 0x27D8D74 Offset: 0x27D8D74 VA: 0x27D8D74
	|-ReadOnlyCollection<Vector4>.get_Item
	|
	|-RVA: 0x27D9D94 Offset: 0x27D9D94 VA: 0x27D9D94
	|-ReadOnlyCollection<paragraph>.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public bool Contains(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26947CC Offset: 0x26947CC VA: 0x26947CC
	|-ReadOnlyCollection<BidStackData>.Contains
	|
	|-RVA: 0x2695860 Offset: 0x2695860 VA: 0x2695860
	|-ReadOnlyCollection<ButtonInfo>.Contains
	|
	|-RVA: 0x2696864 Offset: 0x2696864 VA: 0x2696864
	|-ReadOnlyCollection<CandleChartData.CandleValue>.Contains
	|
	|-RVA: 0x26978F8 Offset: 0x26978F8 VA: 0x26978F8
	|-ReadOnlyCollection<DoubleVector2>.Contains
	|
	|-RVA: 0x26988D8 Offset: 0x26988D8 VA: 0x26988D8
	|-ReadOnlyCollection<DoubleVector3>.Contains
	|
	|-RVA: 0x2699910 Offset: 0x2699910 VA: 0x2699910
	|-ReadOnlyCollection<MixedSeriesGenericValue>.Contains
	|
	|-RVA: 0x269A9C0 Offset: 0x269A9C0 VA: 0x269A9C0
	|-ReadOnlyCollection<ChosenLeague.ClubValue>.Contains
	|
	|-RVA: 0x269B988 Offset: 0x269B988 VA: 0x269B988
	|-ReadOnlyCollection<CameraState.CustomBlendable>.Contains
	|
	|-RVA: 0x269C968 Offset: 0x269C968 VA: 0x269C968
	|-ReadOnlyCollection<CinemachineClearShot.Pair>.Contains
	|
	|-RVA: 0x269D930 Offset: 0x269D930 VA: 0x269D930
	|-ReadOnlyCollection<CinemachineStateDrivenCamera.HashPair>.Contains
	|
	|-RVA: 0x269E900 Offset: 0x269E900 VA: 0x269E900
	|-ReadOnlyCollection<CupTeamsInfo>.Contains
	|
	|-RVA: 0x269F920 Offset: 0x269F920 VA: 0x269F920
	|-ReadOnlyCollection<GifImageDesc>.Contains
	|
	|-RVA: 0x26A09B4 Offset: 0x26A09B4 VA: 0x26A09B4
	|-ReadOnlyCollection<LeagueWeekNumInfo>.Contains
	|
	|-RVA: 0x2995FAC Offset: 0x2995FAC VA: 0x2995FAC
	|-ReadOnlyCollection<JsonPosition>.Contains
	|
	|-RVA: 0x299703C Offset: 0x299703C VA: 0x299703C
	|-ReadOnlyCollection<StructMultiKey<object, object>>.Contains
	|
	|-RVA: 0x2998040 Offset: 0x2998040 VA: 0x2998040
	|-ReadOnlyCollection<BIHNode>.Contains
	|
	|-RVA: 0x29990F4 Offset: 0x29990F4 VA: 0x29990F4
	|-ReadOnlyCollection<DFNode>.Contains
	|
	|-RVA: 0x299A188 Offset: 0x299A188 VA: 0x299A188
	|-ReadOnlyCollection<HalfEdgeMesh.Face>.Contains
	|
	|-RVA: 0x299B174 Offset: 0x299B174 VA: 0x299B174
	|-ReadOnlyCollection<HalfEdgeMesh.HalfEdge>.Contains
	|
	|-RVA: 0x299C228 Offset: 0x299C228 VA: 0x299C228
	|-ReadOnlyCollection<HalfEdgeMesh.Vertex>.Contains
	|
	|-RVA: 0x299D2B8 Offset: 0x299D2B8 VA: 0x299D2B8
	|-ReadOnlyCollection<StructuralConstraint>.Contains
	|
	|-RVA: 0x299E2B4 Offset: 0x299E2B4 VA: 0x299E2B4
	|-ReadOnlyCollection<PlayerConcernDebug.ClubConcernCount>.Contains
	|
	|-RVA: 0x299F2EC Offset: 0x299F2EC VA: 0x299F2EC
	|-ReadOnlyCollection<SQLiteConnection.IndexedColumn>.Contains
	|
	|-RVA: 0x29A02CC Offset: 0x29A02CC VA: 0x29A02CC
	|-ReadOnlyCollection<bool>.Contains
	|
	|-RVA: 0x29A129C Offset: 0x29A129C VA: 0x29A129C
	|-ReadOnlyCollection<byte>.Contains
	|
	|-RVA: 0x29A2264 Offset: 0x29A2264 VA: 0x29A2264
	|-ReadOnlyCollection<char>.Contains
	|
	|-RVA: 0x29A322C Offset: 0x29A322C VA: 0x29A322C
	|-ReadOnlyCollection<DictionaryEntry>.Contains
	|
	|-RVA: 0x29A420C Offset: 0x29A420C VA: 0x29A420C
	|-ReadOnlyCollection<KeyValuePair<DateTime, object>>.Contains
	|
	|-RVA: 0x29A51EC Offset: 0x29A51EC VA: 0x29A51EC
	|-ReadOnlyCollection<KeyValuePair<short, object>>.Contains
	|
	|-RVA: 0x29A61CC Offset: 0x29A61CC VA: 0x29A61CC
	|-ReadOnlyCollection<KeyValuePair<int, byte>>.Contains
	|
	|-RVA: 0x29A7194 Offset: 0x29A7194 VA: 0x29A7194
	|-ReadOnlyCollection<KeyValuePair<int, DateTime>>.Contains
	|
	|-RVA: 0x29A8174 Offset: 0x29A8174 VA: 0x29A8174
	|-ReadOnlyCollection<KeyValuePair<int, short>>.Contains
	|
	|-RVA: 0x29A913C Offset: 0x29A913C VA: 0x29A913C
	|-ReadOnlyCollection<KeyValuePair<int, int>>.Contains
	|
	|-RVA: 0x29AA104 Offset: 0x29AA104 VA: 0x29AA104
	|-ReadOnlyCollection<KeyValuePair<int, object>>.Contains
	|
	|-RVA: 0x29AB0E4 Offset: 0x29AB0E4 VA: 0x29AB0E4
	|-ReadOnlyCollection<KeyValuePair<int, float>>.Contains
	|
	|-RVA: 0x29AC0AC Offset: 0x29AC0AC VA: 0x29AC0AC
	|-ReadOnlyCollection<KeyValuePair<object, object>>.Contains
	|
	|-RVA: 0x29AD08C Offset: 0x29AD08C VA: 0x29AD08C
	|-ReadOnlyCollection<KeyValuePair<object, float>>.Contains
	|
	|-RVA: 0x29AE06C Offset: 0x29AE06C VA: 0x29AE06C
	|-ReadOnlyCollection<KeyValuePair<float, int>>.Contains
	|
	|-RVA: 0x29AF034 Offset: 0x29AF034 VA: 0x29AF034
	|-ReadOnlyCollection<DateTime>.Contains
	|
	|-RVA: 0x29AFFFC Offset: 0x29AFFFC VA: 0x29AFFFC
	|-ReadOnlyCollection<DateTimeOffset>.Contains
	|
	|-RVA: 0x29B0FDC Offset: 0x29B0FDC VA: 0x29B0FDC
	|-ReadOnlyCollection<Decimal>.Contains
	|
	|-RVA: 0x29B1FBC Offset: 0x29B1FBC VA: 0x29B1FBC
	|-ReadOnlyCollection<double>.Contains
	|
	|-RVA: 0x29B2F84 Offset: 0x29B2F84 VA: 0x29B2F84
	|-ReadOnlyCollection<ZipGenericExtraField>.Contains
	|
	|-RVA: 0x29B3F64 Offset: 0x29B3F64 VA: 0x29B3F64
	|-ReadOnlyCollection<short>.Contains
	|
	|-RVA: 0x29B4F2C Offset: 0x29B4F2C VA: 0x29B4F2C
	|-ReadOnlyCollection<int>.Contains
	|
	|-RVA: 0x2914434 Offset: 0x2914434 VA: 0x2914434
	|-ReadOnlyCollection<Int32Enum>.Contains
	|
	|-RVA: 0x29153FC Offset: 0x29153FC VA: 0x29153FC
	|-ReadOnlyCollection<long>.Contains
	|
	|-RVA: 0x29163C4 Offset: 0x29163C4 VA: 0x29163C4
	|-ReadOnlyCollection<IntPtr>.Contains
	|
	|-RVA: 0x291738C Offset: 0x291738C VA: 0x291738C
	|-ReadOnlyCollection<InterpretedFrameInfo>.Contains
	|
	|-RVA: 0x291836C Offset: 0x291836C VA: 0x291836C
	|-ReadOnlyCollection<object>.Contains
	|
	|-RVA: 0x2919294 Offset: 0x2919294 VA: 0x2919294
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.Contains
	|
	|-RVA: 0x291A324 Offset: 0x291A324 VA: 0x291A324
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.Contains
	|
	|-RVA: 0x291B304 Offset: 0x291B304 VA: 0x291B304
	|-ReadOnlyCollection<sbyte>.Contains
	|
	|-RVA: 0x291C2CC Offset: 0x291C2CC VA: 0x291C2CC
	|-ReadOnlyCollection<float>.Contains
	|
	|-RVA: 0x291D294 Offset: 0x291D294 VA: 0x291D294
	|-ReadOnlyCollection<TimeSpan>.Contains
	|
	|-RVA: 0x291E25C Offset: 0x291E25C VA: 0x291E25C
	|-ReadOnlyCollection<ushort>.Contains
	|
	|-RVA: 0x291F224 Offset: 0x291F224 VA: 0x291F224
	|-ReadOnlyCollection<uint>.Contains
	|
	|-RVA: 0x29201EC Offset: 0x29201EC VA: 0x29201EC
	|-ReadOnlyCollection<ulong>.Contains
	|
	|-RVA: 0x29211B4 Offset: 0x29211B4 VA: 0x29211B4
	|-ReadOnlyCollection<ValueTuple<int, object>>.Contains
	|
	|-RVA: 0x29221B8 Offset: 0x29221B8 VA: 0x29221B8
	|-ReadOnlyCollection<ValueTuple<object, ValueTuple<object, int>>>.Contains
	|
	|-RVA: 0x2923248 Offset: 0x2923248 VA: 0x2923248
	|-ReadOnlyCollection<RangePositionInfo>.Contains
	|
	|-RVA: 0x2924228 Offset: 0x2924228 VA: 0x2924228
	|-ReadOnlyCollection<XmlSchemaObjectTable.XmlSchemaObjectEntry>.Contains
	|
	|-RVA: 0x292522C Offset: 0x292522C VA: 0x292522C
	|-ReadOnlyCollection<TexturePacker.SpriteData>.Contains
	|
	|-RVA: 0x29262E4 Offset: 0x29262E4 VA: 0x29262E4
	|-ReadOnlyCollection<Settings.NotificationProfile>.Contains
	|
	|-RVA: 0x29273A0 Offset: 0x29273A0 VA: 0x29273A0
	|-ReadOnlyCollection<AnimatorClipInfo>.Contains
	|
	|-RVA: 0x2928368 Offset: 0x2928368 VA: 0x2928368
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.Contains
	|
	|-RVA: 0x2929350 Offset: 0x2929350 VA: 0x2929350
	|-ReadOnlyCollection<Color32>.Contains
	|
	|-RVA: 0x292A328 Offset: 0x292A328 VA: 0x292A328
	|-ReadOnlyCollection<Color>.Contains
	|
	|-RVA: 0x292B36C Offset: 0x292B36C VA: 0x292B36C
	|-ReadOnlyCollection<RaycastResult>.Contains
	|
	|-RVA: 0x292C424 Offset: 0x292C424 VA: 0x292C424
	|-ReadOnlyCollection<RenderGraphMutableResource>.Contains
	|
	|-RVA: 0x292D428 Offset: 0x292D428 VA: 0x292D428
	|-ReadOnlyCollection<RenderGraphResource>.Contains
	|
	|-RVA: 0x292E414 Offset: 0x292E414 VA: 0x292E414
	|-ReadOnlyCollection<ContourVertex>.Contains
	|
	|-RVA: 0x292F4C8 Offset: 0x292F4C8 VA: 0x292F4C8
	|-ReadOnlyCollection<ShadowUtility.Edge>.Contains
	|
	|-RVA: 0x293055C Offset: 0x293055C VA: 0x293055C
	|-ReadOnlyCollection<GradientAlphaKey>.Contains
	|
	|-RVA: 0x2931558 Offset: 0x2931558 VA: 0x2931558
	|-ReadOnlyCollection<GradientColorKey>.Contains
	|
	|-RVA: 0x293260C Offset: 0x293260C VA: 0x293260C
	|-ReadOnlyCollection<Matrix4x4>.Contains
	|
	|-RVA: 0x29336A0 Offset: 0x29336A0 VA: 0x29336A0
	|-ReadOnlyCollection<Playable>.Contains
	|
	|-RVA: 0x27C98EC Offset: 0x27C98EC VA: 0x27C98EC
	|-ReadOnlyCollection<PlayableBinding>.Contains
	|
	|-RVA: 0x27CA924 Offset: 0x27CA924 VA: 0x27CA924
	|-ReadOnlyCollection<Quaternion>.Contains
	|
	|-RVA: 0x27CB96C Offset: 0x27CB96C VA: 0x27CB96C
	|-ReadOnlyCollection<RaycastHit2D>.Contains
	|
	|-RVA: 0x27CCA18 Offset: 0x27CCA18 VA: 0x27CCA18
	|-ReadOnlyCollection<ShaderTagId>.Contains
	|
	|-RVA: 0x27CD9F0 Offset: 0x27CD9F0 VA: 0x27CD9F0
	|-ReadOnlyCollection<GlyphRect>.Contains
	|
	|-RVA: 0x27CE9F8 Offset: 0x27CE9F8 VA: 0x27CE9F8
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.Contains
	|
	|-RVA: 0x27CFAC0 Offset: 0x27CFAC0 VA: 0x27CFAC0
	|-ReadOnlyCollection<IntervalTreeNode>.Contains
	|
	|-RVA: 0x27D0B74 Offset: 0x27D0B74 VA: 0x27D0B74
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.Contains
	|
	|-RVA: 0x27D1C28 Offset: 0x27D1C28 VA: 0x27D1C28
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.Contains
	|
	|-RVA: 0x27D2CB8 Offset: 0x27D2CB8 VA: 0x27D2CB8
	|-ReadOnlyCollection<UICharInfo>.Contains
	|
	|-RVA: 0x27D3CCC Offset: 0x27D3CCC VA: 0x27D3CCC
	|-ReadOnlyCollection<UILineInfo>.Contains
	|
	|-RVA: 0x27D4CD0 Offset: 0x27D4CD0 VA: 0x27D4CD0
	|-ReadOnlyCollection<UIVertex>.Contains
	|
	|-RVA: 0x27D5DA4 Offset: 0x27D5DA4 VA: 0x27D5DA4
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.Contains
	|
	|-RVA: 0x27D6E34 Offset: 0x27D6E34 VA: 0x27D6E34
	|-ReadOnlyCollection<Vector2>.Contains
	|
	|-RVA: 0x27D7E0C Offset: 0x27D7E0C VA: 0x27D7E0C
	|-ReadOnlyCollection<Vector3>.Contains
	|
	|-RVA: 0x27D8E20 Offset: 0x27D8E20 VA: 0x27D8E20
	|-ReadOnlyCollection<Vector4>.Contains
	|
	|-RVA: 0x27D9E64 Offset: 0x27D9E64 VA: 0x27D9E64
	|-ReadOnlyCollection<paragraph>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public void CopyTo(T[] array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26948B4 Offset: 0x26948B4 VA: 0x26948B4
	|-ReadOnlyCollection<BidStackData>.CopyTo
	|
	|-RVA: 0x2695918 Offset: 0x2695918 VA: 0x2695918
	|-ReadOnlyCollection<ButtonInfo>.CopyTo
	|
	|-RVA: 0x269694C Offset: 0x269694C VA: 0x269694C
	|-ReadOnlyCollection<CandleChartData.CandleValue>.CopyTo
	|
	|-RVA: 0x26979B0 Offset: 0x26979B0 VA: 0x26979B0
	|-ReadOnlyCollection<DoubleVector2>.CopyTo
	|
	|-RVA: 0x26989A0 Offset: 0x26989A0 VA: 0x26989A0
	|-ReadOnlyCollection<DoubleVector3>.CopyTo
	|
	|-RVA: 0x2699A04 Offset: 0x2699A04 VA: 0x2699A04
	|-ReadOnlyCollection<MixedSeriesGenericValue>.CopyTo
	|
	|-RVA: 0x269AA70 Offset: 0x269AA70 VA: 0x269AA70
	|-ReadOnlyCollection<ChosenLeague.ClubValue>.CopyTo
	|
	|-RVA: 0x269BA40 Offset: 0x269BA40 VA: 0x269BA40
	|-ReadOnlyCollection<CameraState.CustomBlendable>.CopyTo
	|
	|-RVA: 0x269CA18 Offset: 0x269CA18 VA: 0x269CA18
	|-ReadOnlyCollection<CinemachineClearShot.Pair>.CopyTo
	|
	|-RVA: 0x269D9E0 Offset: 0x269D9E0 VA: 0x269D9E0
	|-ReadOnlyCollection<CinemachineStateDrivenCamera.HashPair>.CopyTo
	|
	|-RVA: 0x269E9B4 Offset: 0x269E9B4 VA: 0x269E9B4
	|-ReadOnlyCollection<CupTeamsInfo>.CopyTo
	|
	|-RVA: 0x269FA08 Offset: 0x269FA08 VA: 0x269FA08
	|-ReadOnlyCollection<GifImageDesc>.CopyTo
	|
	|-RVA: 0x26A0A64 Offset: 0x26A0A64 VA: 0x26A0A64
	|-ReadOnlyCollection<LeagueWeekNumInfo>.CopyTo
	|
	|-RVA: 0x2996094 Offset: 0x2996094 VA: 0x2996094
	|-ReadOnlyCollection<JsonPosition>.CopyTo
	|
	|-RVA: 0x29970F4 Offset: 0x29970F4 VA: 0x29970F4
	|-ReadOnlyCollection<StructMultiKey<object, object>>.CopyTo
	|
	|-RVA: 0x2998128 Offset: 0x2998128 VA: 0x2998128
	|-ReadOnlyCollection<BIHNode>.CopyTo
	|
	|-RVA: 0x29991DC Offset: 0x29991DC VA: 0x29991DC
	|-ReadOnlyCollection<DFNode>.CopyTo
	|
	|-RVA: 0x299A238 Offset: 0x299A238 VA: 0x299A238
	|-ReadOnlyCollection<HalfEdgeMesh.Face>.CopyTo
	|
	|-RVA: 0x299B25C Offset: 0x299B25C VA: 0x299B25C
	|-ReadOnlyCollection<HalfEdgeMesh.HalfEdge>.CopyTo
	|
	|-RVA: 0x299C310 Offset: 0x299C310 VA: 0x299C310
	|-ReadOnlyCollection<HalfEdgeMesh.Vertex>.CopyTo
	|
	|-RVA: 0x299D370 Offset: 0x299D370 VA: 0x299D370
	|-ReadOnlyCollection<StructuralConstraint>.CopyTo
	|
	|-RVA: 0x299E384 Offset: 0x299E384 VA: 0x299E384
	|-ReadOnlyCollection<PlayerConcernDebug.ClubConcernCount>.CopyTo
	|
	|-RVA: 0x299F3A4 Offset: 0x299F3A4 VA: 0x299F3A4
	|-ReadOnlyCollection<SQLiteConnection.IndexedColumn>.CopyTo
	|
	|-RVA: 0x29A037C Offset: 0x29A037C VA: 0x29A037C
	|-ReadOnlyCollection<bool>.CopyTo
	|
	|-RVA: 0x29A134C Offset: 0x29A134C VA: 0x29A134C
	|-ReadOnlyCollection<byte>.CopyTo
	|
	|-RVA: 0x29A2314 Offset: 0x29A2314 VA: 0x29A2314
	|-ReadOnlyCollection<char>.CopyTo
	|
	|-RVA: 0x29A32E4 Offset: 0x29A32E4 VA: 0x29A32E4
	|-ReadOnlyCollection<DictionaryEntry>.CopyTo
	|
	|-RVA: 0x29A42C4 Offset: 0x29A42C4 VA: 0x29A42C4
	|-ReadOnlyCollection<KeyValuePair<DateTime, object>>.CopyTo
	|
	|-RVA: 0x29A52A4 Offset: 0x29A52A4 VA: 0x29A52A4
	|-ReadOnlyCollection<KeyValuePair<short, object>>.CopyTo
	|
	|-RVA: 0x29A627C Offset: 0x29A627C VA: 0x29A627C
	|-ReadOnlyCollection<KeyValuePair<int, byte>>.CopyTo
	|
	|-RVA: 0x29A724C Offset: 0x29A724C VA: 0x29A724C
	|-ReadOnlyCollection<KeyValuePair<int, DateTime>>.CopyTo
	|
	|-RVA: 0x29A8224 Offset: 0x29A8224 VA: 0x29A8224
	|-ReadOnlyCollection<KeyValuePair<int, short>>.CopyTo
	|
	|-RVA: 0x29A91EC Offset: 0x29A91EC VA: 0x29A91EC
	|-ReadOnlyCollection<KeyValuePair<int, int>>.CopyTo
	|
	|-RVA: 0x29AA1BC Offset: 0x29AA1BC VA: 0x29AA1BC
	|-ReadOnlyCollection<KeyValuePair<int, object>>.CopyTo
	|
	|-RVA: 0x29AB194 Offset: 0x29AB194 VA: 0x29AB194
	|-ReadOnlyCollection<KeyValuePair<int, float>>.CopyTo
	|
	|-RVA: 0x29AC164 Offset: 0x29AC164 VA: 0x29AC164
	|-ReadOnlyCollection<KeyValuePair<object, object>>.CopyTo
	|
	|-RVA: 0x29AD144 Offset: 0x29AD144 VA: 0x29AD144
	|-ReadOnlyCollection<KeyValuePair<object, float>>.CopyTo
	|
	|-RVA: 0x29AE11C Offset: 0x29AE11C VA: 0x29AE11C
	|-ReadOnlyCollection<KeyValuePair<float, int>>.CopyTo
	|
	|-RVA: 0x29AF0E4 Offset: 0x29AF0E4 VA: 0x29AF0E4
	|-ReadOnlyCollection<DateTime>.CopyTo
	|
	|-RVA: 0x29B00B4 Offset: 0x29B00B4 VA: 0x29B00B4
	|-ReadOnlyCollection<DateTimeOffset>.CopyTo
	|
	|-RVA: 0x29B1094 Offset: 0x29B1094 VA: 0x29B1094
	|-ReadOnlyCollection<Decimal>.CopyTo
	|
	|-RVA: 0x29B206C Offset: 0x29B206C VA: 0x29B206C
	|-ReadOnlyCollection<double>.CopyTo
	|
	|-RVA: 0x291841C Offset: 0x291841C VA: 0x291841C
	|-ReadOnlyCollection<Exception>.CopyTo
	|-ReadOnlyCollection<object>.CopyTo
	|
	|-RVA: 0x29B303C Offset: 0x29B303C VA: 0x29B303C
	|-ReadOnlyCollection<ZipGenericExtraField>.CopyTo
	|
	|-RVA: 0x29B4014 Offset: 0x29B4014 VA: 0x29B4014
	|-ReadOnlyCollection<short>.CopyTo
	|
	|-RVA: 0x29B4FDC Offset: 0x29B4FDC VA: 0x29B4FDC
	|-ReadOnlyCollection<int>.CopyTo
	|
	|-RVA: 0x29144E4 Offset: 0x29144E4 VA: 0x29144E4
	|-ReadOnlyCollection<Int32Enum>.CopyTo
	|
	|-RVA: 0x29154AC Offset: 0x29154AC VA: 0x29154AC
	|-ReadOnlyCollection<long>.CopyTo
	|
	|-RVA: 0x2916474 Offset: 0x2916474 VA: 0x2916474
	|-ReadOnlyCollection<IntPtr>.CopyTo
	|
	|-RVA: 0x2917444 Offset: 0x2917444 VA: 0x2917444
	|-ReadOnlyCollection<InterpretedFrameInfo>.CopyTo
	|
	|-RVA: 0x291937C Offset: 0x291937C VA: 0x291937C
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.CopyTo
	|
	|-RVA: 0x291A3DC Offset: 0x291A3DC VA: 0x291A3DC
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.CopyTo
	|
	|-RVA: 0x291B3B4 Offset: 0x291B3B4 VA: 0x291B3B4
	|-ReadOnlyCollection<sbyte>.CopyTo
	|
	|-RVA: 0x291C37C Offset: 0x291C37C VA: 0x291C37C
	|-ReadOnlyCollection<float>.CopyTo
	|
	|-RVA: 0x291D344 Offset: 0x291D344 VA: 0x291D344
	|-ReadOnlyCollection<TimeSpan>.CopyTo
	|
	|-RVA: 0x291E30C Offset: 0x291E30C VA: 0x291E30C
	|-ReadOnlyCollection<ushort>.CopyTo
	|
	|-RVA: 0x291F2D4 Offset: 0x291F2D4 VA: 0x291F2D4
	|-ReadOnlyCollection<uint>.CopyTo
	|
	|-RVA: 0x292029C Offset: 0x292029C VA: 0x292029C
	|-ReadOnlyCollection<ulong>.CopyTo
	|
	|-RVA: 0x292126C Offset: 0x292126C VA: 0x292126C
	|-ReadOnlyCollection<ValueTuple<int, object>>.CopyTo
	|
	|-RVA: 0x29222A0 Offset: 0x29222A0 VA: 0x29222A0
	|-ReadOnlyCollection<ValueTuple<object, ValueTuple<object, int>>>.CopyTo
	|
	|-RVA: 0x2923300 Offset: 0x2923300 VA: 0x2923300
	|-ReadOnlyCollection<RangePositionInfo>.CopyTo
	|
	|-RVA: 0x29242E0 Offset: 0x29242E0 VA: 0x29242E0
	|-ReadOnlyCollection<XmlSchemaObjectTable.XmlSchemaObjectEntry>.CopyTo
	|
	|-RVA: 0x2925314 Offset: 0x2925314 VA: 0x2925314
	|-ReadOnlyCollection<TexturePacker.SpriteData>.CopyTo
	|
	|-RVA: 0x29263D8 Offset: 0x29263D8 VA: 0x29263D8
	|-ReadOnlyCollection<Settings.NotificationProfile>.CopyTo
	|
	|-RVA: 0x2927450 Offset: 0x2927450 VA: 0x2927450
	|-ReadOnlyCollection<AnimatorClipInfo>.CopyTo
	|
	|-RVA: 0x2928420 Offset: 0x2928420 VA: 0x2928420
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.CopyTo
	|
	|-RVA: 0x2929404 Offset: 0x2929404 VA: 0x2929404
	|-ReadOnlyCollection<Color32>.CopyTo
	|
	|-RVA: 0x292A3F8 Offset: 0x292A3F8 VA: 0x292A3F8
	|-ReadOnlyCollection<Color>.CopyTo
	|
	|-RVA: 0x292B460 Offset: 0x292B460 VA: 0x292B460
	|-ReadOnlyCollection<RaycastResult>.CopyTo
	|
	|-RVA: 0x292C4E0 Offset: 0x292C4E0 VA: 0x292C4E0
	|-ReadOnlyCollection<RenderGraphMutableResource>.CopyTo
	|
	|-RVA: 0x292D4D8 Offset: 0x292D4D8 VA: 0x292D4D8
	|-ReadOnlyCollection<RenderGraphResource>.CopyTo
	|
	|-RVA: 0x292E4FC Offset: 0x292E4FC VA: 0x292E4FC
	|-ReadOnlyCollection<ContourVertex>.CopyTo
	|
	|-RVA: 0x292F5B0 Offset: 0x292F5B0 VA: 0x292F5B0
	|-ReadOnlyCollection<ShadowUtility.Edge>.CopyTo
	|
	|-RVA: 0x2930614 Offset: 0x2930614 VA: 0x2930614
	|-ReadOnlyCollection<GradientAlphaKey>.CopyTo
	|
	|-RVA: 0x2931640 Offset: 0x2931640 VA: 0x2931640
	|-ReadOnlyCollection<GradientColorKey>.CopyTo
	|
	|-RVA: 0x29326F4 Offset: 0x29326F4 VA: 0x29326F4
	|-ReadOnlyCollection<Matrix4x4>.CopyTo
	|
	|-RVA: 0x2933758 Offset: 0x2933758 VA: 0x2933758
	|-ReadOnlyCollection<Playable>.CopyTo
	|
	|-RVA: 0x27C99BC Offset: 0x27C99BC VA: 0x27C99BC
	|-ReadOnlyCollection<PlayableBinding>.CopyTo
	|
	|-RVA: 0x27CA9F4 Offset: 0x27CA9F4 VA: 0x27CA9F4
	|-ReadOnlyCollection<Quaternion>.CopyTo
	|
	|-RVA: 0x27CBA54 Offset: 0x27CBA54 VA: 0x27CBA54
	|-ReadOnlyCollection<RaycastHit2D>.CopyTo
	|
	|-RVA: 0x27CCACC Offset: 0x27CCACC VA: 0x27CCACC
	|-ReadOnlyCollection<ShaderTagId>.CopyTo
	|
	|-RVA: 0x27CDAA8 Offset: 0x27CDAA8 VA: 0x27CDAA8
	|-ReadOnlyCollection<GlyphRect>.CopyTo
	|
	|-RVA: 0x27CEAE0 Offset: 0x27CEAE0 VA: 0x27CEAE0
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.CopyTo
	|
	|-RVA: 0x27CFBA8 Offset: 0x27CFBA8 VA: 0x27CFBA8
	|-ReadOnlyCollection<IntervalTreeNode>.CopyTo
	|
	|-RVA: 0x27D0C5C Offset: 0x27D0C5C VA: 0x27D0C5C
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.CopyTo
	|
	|-RVA: 0x27D1D10 Offset: 0x27D1D10 VA: 0x27D1D10
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.CopyTo
	|
	|-RVA: 0x27D2D80 Offset: 0x27D2D80 VA: 0x27D2D80
	|-ReadOnlyCollection<UICharInfo>.CopyTo
	|
	|-RVA: 0x27D3D84 Offset: 0x27D3D84 VA: 0x27D3D84
	|-ReadOnlyCollection<UILineInfo>.CopyTo
	|
	|-RVA: 0x27D4DC4 Offset: 0x27D4DC4 VA: 0x27D4DC4
	|-ReadOnlyCollection<UIVertex>.CopyTo
	|
	|-RVA: 0x27D5E8C Offset: 0x27D5E8C VA: 0x27D5E8C
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.CopyTo
	|
	|-RVA: 0x27D6EEC Offset: 0x27D6EEC VA: 0x27D6EEC
	|-ReadOnlyCollection<Vector2>.CopyTo
	|
	|-RVA: 0x27D7ED4 Offset: 0x27D7ED4 VA: 0x27D7ED4
	|-ReadOnlyCollection<Vector3>.CopyTo
	|
	|-RVA: 0x27D8EF0 Offset: 0x27D8EF0 VA: 0x27D8EF0
	|-ReadOnlyCollection<Vector4>.CopyTo
	|
	|-RVA: 0x27D9F4C Offset: 0x27D9F4C VA: 0x27D9F4C
	|-ReadOnlyCollection<paragraph>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 16
	public IEnumerator<T> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x29184D4 Offset: 0x29184D4 VA: 0x29184D4
	|-ReadOnlyCollection<CatchBlock>.GetEnumerator
	|-ReadOnlyCollection<Expression>.GetEnumerator
	|-ReadOnlyCollection<MemberBinding>.GetEnumerator
	|-ReadOnlyCollection<ParameterExpression>.GetEnumerator
	|-ReadOnlyCollection<SwitchCase>.GetEnumerator
	|-ReadOnlyCollection<ProductDefinition>.GetEnumerator
	|-ReadOnlyCollection<DebugUI.Panel>.GetEnumerator
	|-ReadOnlyCollection<VolumeParameter>.GetEnumerator
	|-ReadOnlyCollection<Exception>.GetEnumerator
	|-ReadOnlyCollection<object>.GetEnumerator
	|-ReadOnlyCollection<TimeZoneInfo>.GetEnumerator
	|
	|-RVA: 0x269496C Offset: 0x269496C VA: 0x269496C
	|-ReadOnlyCollection<BidStackData>.GetEnumerator
	|
	|-RVA: 0x26959D0 Offset: 0x26959D0 VA: 0x26959D0
	|-ReadOnlyCollection<ButtonInfo>.GetEnumerator
	|
	|-RVA: 0x2696A04 Offset: 0x2696A04 VA: 0x2696A04
	|-ReadOnlyCollection<CandleChartData.CandleValue>.GetEnumerator
	|
	|-RVA: 0x2697A68 Offset: 0x2697A68 VA: 0x2697A68
	|-ReadOnlyCollection<DoubleVector2>.GetEnumerator
	|
	|-RVA: 0x2698A58 Offset: 0x2698A58 VA: 0x2698A58
	|-ReadOnlyCollection<DoubleVector3>.GetEnumerator
	|
	|-RVA: 0x2699ABC Offset: 0x2699ABC VA: 0x2699ABC
	|-ReadOnlyCollection<MixedSeriesGenericValue>.GetEnumerator
	|
	|-RVA: 0x269AB28 Offset: 0x269AB28 VA: 0x269AB28
	|-ReadOnlyCollection<ChosenLeague.ClubValue>.GetEnumerator
	|
	|-RVA: 0x269BAF8 Offset: 0x269BAF8 VA: 0x269BAF8
	|-ReadOnlyCollection<CameraState.CustomBlendable>.GetEnumerator
	|
	|-RVA: 0x269CAD0 Offset: 0x269CAD0 VA: 0x269CAD0
	|-ReadOnlyCollection<CinemachineClearShot.Pair>.GetEnumerator
	|
	|-RVA: 0x269DA98 Offset: 0x269DA98 VA: 0x269DA98
	|-ReadOnlyCollection<CinemachineStateDrivenCamera.HashPair>.GetEnumerator
	|
	|-RVA: 0x269EA6C Offset: 0x269EA6C VA: 0x269EA6C
	|-ReadOnlyCollection<CupTeamsInfo>.GetEnumerator
	|
	|-RVA: 0x269FAC0 Offset: 0x269FAC0 VA: 0x269FAC0
	|-ReadOnlyCollection<GifImageDesc>.GetEnumerator
	|
	|-RVA: 0x26A0B1C Offset: 0x26A0B1C VA: 0x26A0B1C
	|-ReadOnlyCollection<LeagueWeekNumInfo>.GetEnumerator
	|
	|-RVA: 0x299614C Offset: 0x299614C VA: 0x299614C
	|-ReadOnlyCollection<JsonPosition>.GetEnumerator
	|
	|-RVA: 0x29971AC Offset: 0x29971AC VA: 0x29971AC
	|-ReadOnlyCollection<StructMultiKey<object, object>>.GetEnumerator
	|
	|-RVA: 0x29981E0 Offset: 0x29981E0 VA: 0x29981E0
	|-ReadOnlyCollection<BIHNode>.GetEnumerator
	|
	|-RVA: 0x2999294 Offset: 0x2999294 VA: 0x2999294
	|-ReadOnlyCollection<DFNode>.GetEnumerator
	|
	|-RVA: 0x299A2F0 Offset: 0x299A2F0 VA: 0x299A2F0
	|-ReadOnlyCollection<HalfEdgeMesh.Face>.GetEnumerator
	|
	|-RVA: 0x299B314 Offset: 0x299B314 VA: 0x299B314
	|-ReadOnlyCollection<HalfEdgeMesh.HalfEdge>.GetEnumerator
	|
	|-RVA: 0x299C3C8 Offset: 0x299C3C8 VA: 0x299C3C8
	|-ReadOnlyCollection<HalfEdgeMesh.Vertex>.GetEnumerator
	|
	|-RVA: 0x299D428 Offset: 0x299D428 VA: 0x299D428
	|-ReadOnlyCollection<StructuralConstraint>.GetEnumerator
	|
	|-RVA: 0x299E43C Offset: 0x299E43C VA: 0x299E43C
	|-ReadOnlyCollection<PlayerConcernDebug.ClubConcernCount>.GetEnumerator
	|
	|-RVA: 0x299F45C Offset: 0x299F45C VA: 0x299F45C
	|-ReadOnlyCollection<SQLiteConnection.IndexedColumn>.GetEnumerator
	|
	|-RVA: 0x29A0434 Offset: 0x29A0434 VA: 0x29A0434
	|-ReadOnlyCollection<bool>.GetEnumerator
	|
	|-RVA: 0x29A1404 Offset: 0x29A1404 VA: 0x29A1404
	|-ReadOnlyCollection<byte>.GetEnumerator
	|
	|-RVA: 0x29A23CC Offset: 0x29A23CC VA: 0x29A23CC
	|-ReadOnlyCollection<char>.GetEnumerator
	|
	|-RVA: 0x29A339C Offset: 0x29A339C VA: 0x29A339C
	|-ReadOnlyCollection<DictionaryEntry>.GetEnumerator
	|
	|-RVA: 0x29A437C Offset: 0x29A437C VA: 0x29A437C
	|-ReadOnlyCollection<KeyValuePair<DateTime, object>>.GetEnumerator
	|
	|-RVA: 0x29A535C Offset: 0x29A535C VA: 0x29A535C
	|-ReadOnlyCollection<KeyValuePair<short, object>>.GetEnumerator
	|
	|-RVA: 0x29A6334 Offset: 0x29A6334 VA: 0x29A6334
	|-ReadOnlyCollection<KeyValuePair<int, byte>>.GetEnumerator
	|
	|-RVA: 0x29A7304 Offset: 0x29A7304 VA: 0x29A7304
	|-ReadOnlyCollection<KeyValuePair<int, DateTime>>.GetEnumerator
	|
	|-RVA: 0x29A82DC Offset: 0x29A82DC VA: 0x29A82DC
	|-ReadOnlyCollection<KeyValuePair<int, short>>.GetEnumerator
	|
	|-RVA: 0x29A92A4 Offset: 0x29A92A4 VA: 0x29A92A4
	|-ReadOnlyCollection<KeyValuePair<int, int>>.GetEnumerator
	|
	|-RVA: 0x29AA274 Offset: 0x29AA274 VA: 0x29AA274
	|-ReadOnlyCollection<KeyValuePair<int, object>>.GetEnumerator
	|
	|-RVA: 0x29AB24C Offset: 0x29AB24C VA: 0x29AB24C
	|-ReadOnlyCollection<KeyValuePair<int, float>>.GetEnumerator
	|
	|-RVA: 0x29AC21C Offset: 0x29AC21C VA: 0x29AC21C
	|-ReadOnlyCollection<KeyValuePair<object, object>>.GetEnumerator
	|
	|-RVA: 0x29AD1FC Offset: 0x29AD1FC VA: 0x29AD1FC
	|-ReadOnlyCollection<KeyValuePair<object, float>>.GetEnumerator
	|
	|-RVA: 0x29AE1D4 Offset: 0x29AE1D4 VA: 0x29AE1D4
	|-ReadOnlyCollection<KeyValuePair<float, int>>.GetEnumerator
	|
	|-RVA: 0x29AF19C Offset: 0x29AF19C VA: 0x29AF19C
	|-ReadOnlyCollection<DateTime>.GetEnumerator
	|
	|-RVA: 0x29B016C Offset: 0x29B016C VA: 0x29B016C
	|-ReadOnlyCollection<DateTimeOffset>.GetEnumerator
	|
	|-RVA: 0x29B114C Offset: 0x29B114C VA: 0x29B114C
	|-ReadOnlyCollection<Decimal>.GetEnumerator
	|
	|-RVA: 0x29B2124 Offset: 0x29B2124 VA: 0x29B2124
	|-ReadOnlyCollection<double>.GetEnumerator
	|
	|-RVA: 0x29B30F4 Offset: 0x29B30F4 VA: 0x29B30F4
	|-ReadOnlyCollection<ZipGenericExtraField>.GetEnumerator
	|
	|-RVA: 0x29B40CC Offset: 0x29B40CC VA: 0x29B40CC
	|-ReadOnlyCollection<short>.GetEnumerator
	|
	|-RVA: 0x29B5094 Offset: 0x29B5094 VA: 0x29B5094
	|-ReadOnlyCollection<int>.GetEnumerator
	|
	|-RVA: 0x291459C Offset: 0x291459C VA: 0x291459C
	|-ReadOnlyCollection<Int32Enum>.GetEnumerator
	|
	|-RVA: 0x2915564 Offset: 0x2915564 VA: 0x2915564
	|-ReadOnlyCollection<long>.GetEnumerator
	|
	|-RVA: 0x291652C Offset: 0x291652C VA: 0x291652C
	|-ReadOnlyCollection<IntPtr>.GetEnumerator
	|
	|-RVA: 0x29174FC Offset: 0x29174FC VA: 0x29174FC
	|-ReadOnlyCollection<InterpretedFrameInfo>.GetEnumerator
	|
	|-RVA: 0x2919434 Offset: 0x2919434 VA: 0x2919434
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.GetEnumerator
	|
	|-RVA: 0x291A494 Offset: 0x291A494 VA: 0x291A494
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.GetEnumerator
	|
	|-RVA: 0x291B46C Offset: 0x291B46C VA: 0x291B46C
	|-ReadOnlyCollection<sbyte>.GetEnumerator
	|
	|-RVA: 0x291C434 Offset: 0x291C434 VA: 0x291C434
	|-ReadOnlyCollection<float>.GetEnumerator
	|
	|-RVA: 0x291D3FC Offset: 0x291D3FC VA: 0x291D3FC
	|-ReadOnlyCollection<TimeSpan>.GetEnumerator
	|
	|-RVA: 0x291E3C4 Offset: 0x291E3C4 VA: 0x291E3C4
	|-ReadOnlyCollection<ushort>.GetEnumerator
	|
	|-RVA: 0x291F38C Offset: 0x291F38C VA: 0x291F38C
	|-ReadOnlyCollection<uint>.GetEnumerator
	|
	|-RVA: 0x2920354 Offset: 0x2920354 VA: 0x2920354
	|-ReadOnlyCollection<ulong>.GetEnumerator
	|
	|-RVA: 0x2921324 Offset: 0x2921324 VA: 0x2921324
	|-ReadOnlyCollection<ValueTuple<int, object>>.GetEnumerator
	|
	|-RVA: 0x2922358 Offset: 0x2922358 VA: 0x2922358
	|-ReadOnlyCollection<ValueTuple<object, ValueTuple<object, int>>>.GetEnumerator
	|
	|-RVA: 0x29233B8 Offset: 0x29233B8 VA: 0x29233B8
	|-ReadOnlyCollection<RangePositionInfo>.GetEnumerator
	|
	|-RVA: 0x2924398 Offset: 0x2924398 VA: 0x2924398
	|-ReadOnlyCollection<XmlSchemaObjectTable.XmlSchemaObjectEntry>.GetEnumerator
	|
	|-RVA: 0x29253CC Offset: 0x29253CC VA: 0x29253CC
	|-ReadOnlyCollection<TexturePacker.SpriteData>.GetEnumerator
	|
	|-RVA: 0x2926490 Offset: 0x2926490 VA: 0x2926490
	|-ReadOnlyCollection<Settings.NotificationProfile>.GetEnumerator
	|
	|-RVA: 0x2927508 Offset: 0x2927508 VA: 0x2927508
	|-ReadOnlyCollection<AnimatorClipInfo>.GetEnumerator
	|
	|-RVA: 0x29284D8 Offset: 0x29284D8 VA: 0x29284D8
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.GetEnumerator
	|
	|-RVA: 0x29294BC Offset: 0x29294BC VA: 0x29294BC
	|-ReadOnlyCollection<Color32>.GetEnumerator
	|
	|-RVA: 0x292A4B0 Offset: 0x292A4B0 VA: 0x292A4B0
	|-ReadOnlyCollection<Color>.GetEnumerator
	|
	|-RVA: 0x292B518 Offset: 0x292B518 VA: 0x292B518
	|-ReadOnlyCollection<RaycastResult>.GetEnumerator
	|
	|-RVA: 0x292C598 Offset: 0x292C598 VA: 0x292C598
	|-ReadOnlyCollection<RenderGraphMutableResource>.GetEnumerator
	|
	|-RVA: 0x292D590 Offset: 0x292D590 VA: 0x292D590
	|-ReadOnlyCollection<RenderGraphResource>.GetEnumerator
	|
	|-RVA: 0x292E5B4 Offset: 0x292E5B4 VA: 0x292E5B4
	|-ReadOnlyCollection<ContourVertex>.GetEnumerator
	|
	|-RVA: 0x292F668 Offset: 0x292F668 VA: 0x292F668
	|-ReadOnlyCollection<ShadowUtility.Edge>.GetEnumerator
	|
	|-RVA: 0x29306CC Offset: 0x29306CC VA: 0x29306CC
	|-ReadOnlyCollection<GradientAlphaKey>.GetEnumerator
	|
	|-RVA: 0x29316F8 Offset: 0x29316F8 VA: 0x29316F8
	|-ReadOnlyCollection<GradientColorKey>.GetEnumerator
	|
	|-RVA: 0x29327AC Offset: 0x29327AC VA: 0x29327AC
	|-ReadOnlyCollection<Matrix4x4>.GetEnumerator
	|
	|-RVA: 0x2933810 Offset: 0x2933810 VA: 0x2933810
	|-ReadOnlyCollection<Playable>.GetEnumerator
	|
	|-RVA: 0x27C9A74 Offset: 0x27C9A74 VA: 0x27C9A74
	|-ReadOnlyCollection<PlayableBinding>.GetEnumerator
	|
	|-RVA: 0x27CAAAC Offset: 0x27CAAAC VA: 0x27CAAAC
	|-ReadOnlyCollection<Quaternion>.GetEnumerator
	|
	|-RVA: 0x27CBB0C Offset: 0x27CBB0C VA: 0x27CBB0C
	|-ReadOnlyCollection<RaycastHit2D>.GetEnumerator
	|
	|-RVA: 0x27CCB84 Offset: 0x27CCB84 VA: 0x27CCB84
	|-ReadOnlyCollection<ShaderTagId>.GetEnumerator
	|
	|-RVA: 0x27CDB60 Offset: 0x27CDB60 VA: 0x27CDB60
	|-ReadOnlyCollection<GlyphRect>.GetEnumerator
	|
	|-RVA: 0x27CEB98 Offset: 0x27CEB98 VA: 0x27CEB98
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.GetEnumerator
	|
	|-RVA: 0x27CFC60 Offset: 0x27CFC60 VA: 0x27CFC60
	|-ReadOnlyCollection<IntervalTreeNode>.GetEnumerator
	|
	|-RVA: 0x27D0D14 Offset: 0x27D0D14 VA: 0x27D0D14
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.GetEnumerator
	|
	|-RVA: 0x27D1DC8 Offset: 0x27D1DC8 VA: 0x27D1DC8
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.GetEnumerator
	|
	|-RVA: 0x27D2E38 Offset: 0x27D2E38 VA: 0x27D2E38
	|-ReadOnlyCollection<UICharInfo>.GetEnumerator
	|
	|-RVA: 0x27D3E3C Offset: 0x27D3E3C VA: 0x27D3E3C
	|-ReadOnlyCollection<UILineInfo>.GetEnumerator
	|
	|-RVA: 0x27D4E7C Offset: 0x27D4E7C VA: 0x27D4E7C
	|-ReadOnlyCollection<UIVertex>.GetEnumerator
	|
	|-RVA: 0x27D5F44 Offset: 0x27D5F44 VA: 0x27D5F44
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.GetEnumerator
	|
	|-RVA: 0x27D6FA4 Offset: 0x27D6FA4 VA: 0x27D6FA4
	|-ReadOnlyCollection<Vector2>.GetEnumerator
	|
	|-RVA: 0x27D7F8C Offset: 0x27D7F8C VA: 0x27D7F8C
	|-ReadOnlyCollection<Vector3>.GetEnumerator
	|
	|-RVA: 0x27D8FA8 Offset: 0x27D8FA8 VA: 0x27D8FA8
	|-ReadOnlyCollection<Vector4>.GetEnumerator
	|
	|-RVA: 0x27DA004 Offset: 0x27DA004 VA: 0x27DA004
	|-ReadOnlyCollection<paragraph>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public int IndexOf(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2694A08 Offset: 0x2694A08 VA: 0x2694A08
	|-ReadOnlyCollection<BidStackData>.IndexOf
	|
	|-RVA: 0x2695A6C Offset: 0x2695A6C VA: 0x2695A6C
	|-ReadOnlyCollection<ButtonInfo>.IndexOf
	|
	|-RVA: 0x2696AA0 Offset: 0x2696AA0 VA: 0x2696AA0
	|-ReadOnlyCollection<CandleChartData.CandleValue>.IndexOf
	|
	|-RVA: 0x2697B04 Offset: 0x2697B04 VA: 0x2697B04
	|-ReadOnlyCollection<DoubleVector2>.IndexOf
	|
	|-RVA: 0x2698AF4 Offset: 0x2698AF4 VA: 0x2698AF4
	|-ReadOnlyCollection<DoubleVector3>.IndexOf
	|
	|-RVA: 0x2699B58 Offset: 0x2699B58 VA: 0x2699B58
	|-ReadOnlyCollection<MixedSeriesGenericValue>.IndexOf
	|
	|-RVA: 0x269ABC4 Offset: 0x269ABC4 VA: 0x269ABC4
	|-ReadOnlyCollection<ChosenLeague.ClubValue>.IndexOf
	|
	|-RVA: 0x269BB94 Offset: 0x269BB94 VA: 0x269BB94
	|-ReadOnlyCollection<CameraState.CustomBlendable>.IndexOf
	|
	|-RVA: 0x269CB6C Offset: 0x269CB6C VA: 0x269CB6C
	|-ReadOnlyCollection<CinemachineClearShot.Pair>.IndexOf
	|
	|-RVA: 0x269DB34 Offset: 0x269DB34 VA: 0x269DB34
	|-ReadOnlyCollection<CinemachineStateDrivenCamera.HashPair>.IndexOf
	|
	|-RVA: 0x269EB08 Offset: 0x269EB08 VA: 0x269EB08
	|-ReadOnlyCollection<CupTeamsInfo>.IndexOf
	|
	|-RVA: 0x269FB5C Offset: 0x269FB5C VA: 0x269FB5C
	|-ReadOnlyCollection<GifImageDesc>.IndexOf
	|
	|-RVA: 0x26A0BB8 Offset: 0x26A0BB8 VA: 0x26A0BB8
	|-ReadOnlyCollection<LeagueWeekNumInfo>.IndexOf
	|
	|-RVA: 0x29961E8 Offset: 0x29961E8 VA: 0x29961E8
	|-ReadOnlyCollection<JsonPosition>.IndexOf
	|
	|-RVA: 0x2997248 Offset: 0x2997248 VA: 0x2997248
	|-ReadOnlyCollection<StructMultiKey<object, object>>.IndexOf
	|
	|-RVA: 0x299827C Offset: 0x299827C VA: 0x299827C
	|-ReadOnlyCollection<BIHNode>.IndexOf
	|
	|-RVA: 0x2999330 Offset: 0x2999330 VA: 0x2999330
	|-ReadOnlyCollection<DFNode>.IndexOf
	|
	|-RVA: 0x299A38C Offset: 0x299A38C VA: 0x299A38C
	|-ReadOnlyCollection<HalfEdgeMesh.Face>.IndexOf
	|
	|-RVA: 0x299B3B0 Offset: 0x299B3B0 VA: 0x299B3B0
	|-ReadOnlyCollection<HalfEdgeMesh.HalfEdge>.IndexOf
	|
	|-RVA: 0x299C464 Offset: 0x299C464 VA: 0x299C464
	|-ReadOnlyCollection<HalfEdgeMesh.Vertex>.IndexOf
	|
	|-RVA: 0x299D4C4 Offset: 0x299D4C4 VA: 0x299D4C4
	|-ReadOnlyCollection<StructuralConstraint>.IndexOf
	|
	|-RVA: 0x299E4D8 Offset: 0x299E4D8 VA: 0x299E4D8
	|-ReadOnlyCollection<PlayerConcernDebug.ClubConcernCount>.IndexOf
	|
	|-RVA: 0x299F4F8 Offset: 0x299F4F8 VA: 0x299F4F8
	|-ReadOnlyCollection<SQLiteConnection.IndexedColumn>.IndexOf
	|
	|-RVA: 0x29A04D0 Offset: 0x29A04D0 VA: 0x29A04D0
	|-ReadOnlyCollection<bool>.IndexOf
	|
	|-RVA: 0x29A14A0 Offset: 0x29A14A0 VA: 0x29A14A0
	|-ReadOnlyCollection<byte>.IndexOf
	|
	|-RVA: 0x29A2468 Offset: 0x29A2468 VA: 0x29A2468
	|-ReadOnlyCollection<char>.IndexOf
	|
	|-RVA: 0x29A3438 Offset: 0x29A3438 VA: 0x29A3438
	|-ReadOnlyCollection<DictionaryEntry>.IndexOf
	|
	|-RVA: 0x29A4418 Offset: 0x29A4418 VA: 0x29A4418
	|-ReadOnlyCollection<KeyValuePair<DateTime, object>>.IndexOf
	|
	|-RVA: 0x29A53F8 Offset: 0x29A53F8 VA: 0x29A53F8
	|-ReadOnlyCollection<KeyValuePair<short, object>>.IndexOf
	|
	|-RVA: 0x29A63D0 Offset: 0x29A63D0 VA: 0x29A63D0
	|-ReadOnlyCollection<KeyValuePair<int, byte>>.IndexOf
	|
	|-RVA: 0x29A73A0 Offset: 0x29A73A0 VA: 0x29A73A0
	|-ReadOnlyCollection<KeyValuePair<int, DateTime>>.IndexOf
	|
	|-RVA: 0x29A8378 Offset: 0x29A8378 VA: 0x29A8378
	|-ReadOnlyCollection<KeyValuePair<int, short>>.IndexOf
	|
	|-RVA: 0x29A9340 Offset: 0x29A9340 VA: 0x29A9340
	|-ReadOnlyCollection<KeyValuePair<int, int>>.IndexOf
	|
	|-RVA: 0x29AA310 Offset: 0x29AA310 VA: 0x29AA310
	|-ReadOnlyCollection<KeyValuePair<int, object>>.IndexOf
	|
	|-RVA: 0x29AB2E8 Offset: 0x29AB2E8 VA: 0x29AB2E8
	|-ReadOnlyCollection<KeyValuePair<int, float>>.IndexOf
	|
	|-RVA: 0x29AC2B8 Offset: 0x29AC2B8 VA: 0x29AC2B8
	|-ReadOnlyCollection<KeyValuePair<object, object>>.IndexOf
	|
	|-RVA: 0x29AD298 Offset: 0x29AD298 VA: 0x29AD298
	|-ReadOnlyCollection<KeyValuePair<object, float>>.IndexOf
	|
	|-RVA: 0x29AE270 Offset: 0x29AE270 VA: 0x29AE270
	|-ReadOnlyCollection<KeyValuePair<float, int>>.IndexOf
	|
	|-RVA: 0x29AF238 Offset: 0x29AF238 VA: 0x29AF238
	|-ReadOnlyCollection<DateTime>.IndexOf
	|
	|-RVA: 0x29B0208 Offset: 0x29B0208 VA: 0x29B0208
	|-ReadOnlyCollection<DateTimeOffset>.IndexOf
	|
	|-RVA: 0x29B11E8 Offset: 0x29B11E8 VA: 0x29B11E8
	|-ReadOnlyCollection<Decimal>.IndexOf
	|
	|-RVA: 0x29B21C0 Offset: 0x29B21C0 VA: 0x29B21C0
	|-ReadOnlyCollection<double>.IndexOf
	|
	|-RVA: 0x29B3190 Offset: 0x29B3190 VA: 0x29B3190
	|-ReadOnlyCollection<ZipGenericExtraField>.IndexOf
	|
	|-RVA: 0x29B4168 Offset: 0x29B4168 VA: 0x29B4168
	|-ReadOnlyCollection<short>.IndexOf
	|
	|-RVA: 0x29B5130 Offset: 0x29B5130 VA: 0x29B5130
	|-ReadOnlyCollection<int>.IndexOf
	|
	|-RVA: 0x2914638 Offset: 0x2914638 VA: 0x2914638
	|-ReadOnlyCollection<Int32Enum>.IndexOf
	|
	|-RVA: 0x2915600 Offset: 0x2915600 VA: 0x2915600
	|-ReadOnlyCollection<long>.IndexOf
	|
	|-RVA: 0x29165C8 Offset: 0x29165C8 VA: 0x29165C8
	|-ReadOnlyCollection<IntPtr>.IndexOf
	|
	|-RVA: 0x2917598 Offset: 0x2917598 VA: 0x2917598
	|-ReadOnlyCollection<InterpretedFrameInfo>.IndexOf
	|
	|-RVA: 0x2918570 Offset: 0x2918570 VA: 0x2918570
	|-ReadOnlyCollection<object>.IndexOf
	|
	|-RVA: 0x29194D0 Offset: 0x29194D0 VA: 0x29194D0
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.IndexOf
	|
	|-RVA: 0x291A530 Offset: 0x291A530 VA: 0x291A530
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.IndexOf
	|
	|-RVA: 0x291B508 Offset: 0x291B508 VA: 0x291B508
	|-ReadOnlyCollection<sbyte>.IndexOf
	|
	|-RVA: 0x291C4D0 Offset: 0x291C4D0 VA: 0x291C4D0
	|-ReadOnlyCollection<float>.IndexOf
	|
	|-RVA: 0x291D498 Offset: 0x291D498 VA: 0x291D498
	|-ReadOnlyCollection<TimeSpan>.IndexOf
	|
	|-RVA: 0x291E460 Offset: 0x291E460 VA: 0x291E460
	|-ReadOnlyCollection<ushort>.IndexOf
	|
	|-RVA: 0x291F428 Offset: 0x291F428 VA: 0x291F428
	|-ReadOnlyCollection<uint>.IndexOf
	|
	|-RVA: 0x29203F0 Offset: 0x29203F0 VA: 0x29203F0
	|-ReadOnlyCollection<ulong>.IndexOf
	|
	|-RVA: 0x29213C0 Offset: 0x29213C0 VA: 0x29213C0
	|-ReadOnlyCollection<ValueTuple<int, object>>.IndexOf
	|
	|-RVA: 0x29223F4 Offset: 0x29223F4 VA: 0x29223F4
	|-ReadOnlyCollection<ValueTuple<object, ValueTuple<object, int>>>.IndexOf
	|
	|-RVA: 0x2923454 Offset: 0x2923454 VA: 0x2923454
	|-ReadOnlyCollection<RangePositionInfo>.IndexOf
	|
	|-RVA: 0x2924434 Offset: 0x2924434 VA: 0x2924434
	|-ReadOnlyCollection<XmlSchemaObjectTable.XmlSchemaObjectEntry>.IndexOf
	|
	|-RVA: 0x2925468 Offset: 0x2925468 VA: 0x2925468
	|-ReadOnlyCollection<TexturePacker.SpriteData>.IndexOf
	|
	|-RVA: 0x292652C Offset: 0x292652C VA: 0x292652C
	|-ReadOnlyCollection<Settings.NotificationProfile>.IndexOf
	|
	|-RVA: 0x29275A4 Offset: 0x29275A4 VA: 0x29275A4
	|-ReadOnlyCollection<AnimatorClipInfo>.IndexOf
	|
	|-RVA: 0x2928574 Offset: 0x2928574 VA: 0x2928574
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.IndexOf
	|
	|-RVA: 0x2929558 Offset: 0x2929558 VA: 0x2929558
	|-ReadOnlyCollection<Color32>.IndexOf
	|
	|-RVA: 0x292A54C Offset: 0x292A54C VA: 0x292A54C
	|-ReadOnlyCollection<Color>.IndexOf
	|
	|-RVA: 0x292B5B4 Offset: 0x292B5B4 VA: 0x292B5B4
	|-ReadOnlyCollection<RaycastResult>.IndexOf
	|
	|-RVA: 0x292C634 Offset: 0x292C634 VA: 0x292C634
	|-ReadOnlyCollection<RenderGraphMutableResource>.IndexOf
	|
	|-RVA: 0x292D62C Offset: 0x292D62C VA: 0x292D62C
	|-ReadOnlyCollection<RenderGraphResource>.IndexOf
	|
	|-RVA: 0x292E650 Offset: 0x292E650 VA: 0x292E650
	|-ReadOnlyCollection<ContourVertex>.IndexOf
	|
	|-RVA: 0x292F704 Offset: 0x292F704 VA: 0x292F704
	|-ReadOnlyCollection<ShadowUtility.Edge>.IndexOf
	|
	|-RVA: 0x2930768 Offset: 0x2930768 VA: 0x2930768
	|-ReadOnlyCollection<GradientAlphaKey>.IndexOf
	|
	|-RVA: 0x2931794 Offset: 0x2931794 VA: 0x2931794
	|-ReadOnlyCollection<GradientColorKey>.IndexOf
	|
	|-RVA: 0x2932848 Offset: 0x2932848 VA: 0x2932848
	|-ReadOnlyCollection<Matrix4x4>.IndexOf
	|
	|-RVA: 0x29338AC Offset: 0x29338AC VA: 0x29338AC
	|-ReadOnlyCollection<Playable>.IndexOf
	|
	|-RVA: 0x27C9B10 Offset: 0x27C9B10 VA: 0x27C9B10
	|-ReadOnlyCollection<PlayableBinding>.IndexOf
	|
	|-RVA: 0x27CAB48 Offset: 0x27CAB48 VA: 0x27CAB48
	|-ReadOnlyCollection<Quaternion>.IndexOf
	|
	|-RVA: 0x27CBBA8 Offset: 0x27CBBA8 VA: 0x27CBBA8
	|-ReadOnlyCollection<RaycastHit2D>.IndexOf
	|
	|-RVA: 0x27CCC20 Offset: 0x27CCC20 VA: 0x27CCC20
	|-ReadOnlyCollection<ShaderTagId>.IndexOf
	|
	|-RVA: 0x27CDBFC Offset: 0x27CDBFC VA: 0x27CDBFC
	|-ReadOnlyCollection<GlyphRect>.IndexOf
	|
	|-RVA: 0x27CEC34 Offset: 0x27CEC34 VA: 0x27CEC34
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.IndexOf
	|
	|-RVA: 0x27CFCFC Offset: 0x27CFCFC VA: 0x27CFCFC
	|-ReadOnlyCollection<IntervalTreeNode>.IndexOf
	|
	|-RVA: 0x27D0DB0 Offset: 0x27D0DB0 VA: 0x27D0DB0
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.IndexOf
	|
	|-RVA: 0x27D1E64 Offset: 0x27D1E64 VA: 0x27D1E64
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.IndexOf
	|
	|-RVA: 0x27D2ED4 Offset: 0x27D2ED4 VA: 0x27D2ED4
	|-ReadOnlyCollection<UICharInfo>.IndexOf
	|
	|-RVA: 0x27D3ED8 Offset: 0x27D3ED8 VA: 0x27D3ED8
	|-ReadOnlyCollection<UILineInfo>.IndexOf
	|
	|-RVA: 0x27D4F18 Offset: 0x27D4F18 VA: 0x27D4F18
	|-ReadOnlyCollection<UIVertex>.IndexOf
	|
	|-RVA: 0x27D5FE0 Offset: 0x27D5FE0 VA: 0x27D5FE0
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.IndexOf
	|
	|-RVA: 0x27D7040 Offset: 0x27D7040 VA: 0x27D7040
	|-ReadOnlyCollection<Vector2>.IndexOf
	|
	|-RVA: 0x27D8028 Offset: 0x27D8028 VA: 0x27D8028
	|-ReadOnlyCollection<Vector3>.IndexOf
	|
	|-RVA: 0x27D9044 Offset: 0x27D9044 VA: 0x27D9044
	|-ReadOnlyCollection<Vector4>.IndexOf
	|
	|-RVA: 0x27DA0A0 Offset: 0x27DA0A0 VA: 0x27DA0A0
	|-ReadOnlyCollection<paragraph>.IndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 10
	private bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2694AEC Offset: 0x2694AEC VA: 0x2694AEC
	|-ReadOnlyCollection<BidStackData>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2695B24 Offset: 0x2695B24 VA: 0x2695B24
	|-ReadOnlyCollection<ButtonInfo>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2696B84 Offset: 0x2696B84 VA: 0x2696B84
	|-ReadOnlyCollection<CandleChartData.CandleValue>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2697BBC Offset: 0x2697BBC VA: 0x2697BBC
	|-ReadOnlyCollection<DoubleVector2>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2698BBC Offset: 0x2698BBC VA: 0x2698BBC
	|-ReadOnlyCollection<DoubleVector3>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2699C48 Offset: 0x2699C48 VA: 0x2699C48
	|-ReadOnlyCollection<MixedSeriesGenericValue>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x269AC74 Offset: 0x269AC74 VA: 0x269AC74
	|-ReadOnlyCollection<ChosenLeague.ClubValue>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x269BC4C Offset: 0x269BC4C VA: 0x269BC4C
	|-ReadOnlyCollection<CameraState.CustomBlendable>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x269CC1C Offset: 0x269CC1C VA: 0x269CC1C
	|-ReadOnlyCollection<CinemachineClearShot.Pair>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x269DBE4 Offset: 0x269DBE4 VA: 0x269DBE4
	|-ReadOnlyCollection<CinemachineStateDrivenCamera.HashPair>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x269EBBC Offset: 0x269EBBC VA: 0x269EBBC
	|-ReadOnlyCollection<CupTeamsInfo>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x269FC40 Offset: 0x269FC40 VA: 0x269FC40
	|-ReadOnlyCollection<GifImageDesc>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x26A0C68 Offset: 0x26A0C68 VA: 0x26A0C68
	|-ReadOnlyCollection<LeagueWeekNumInfo>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29962CC Offset: 0x29962CC VA: 0x29962CC
	|-ReadOnlyCollection<JsonPosition>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2997300 Offset: 0x2997300 VA: 0x2997300
	|-ReadOnlyCollection<StructMultiKey<object, object>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2998360 Offset: 0x2998360 VA: 0x2998360
	|-ReadOnlyCollection<BIHNode>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2999414 Offset: 0x2999414 VA: 0x2999414
	|-ReadOnlyCollection<DFNode>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x299A43C Offset: 0x299A43C VA: 0x299A43C
	|-ReadOnlyCollection<HalfEdgeMesh.Face>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x299B494 Offset: 0x299B494 VA: 0x299B494
	|-ReadOnlyCollection<HalfEdgeMesh.HalfEdge>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x299C548 Offset: 0x299C548 VA: 0x299C548
	|-ReadOnlyCollection<HalfEdgeMesh.Vertex>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x299D57C Offset: 0x299D57C VA: 0x299D57C
	|-ReadOnlyCollection<StructuralConstraint>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x299E5A4 Offset: 0x299E5A4 VA: 0x299E5A4
	|-ReadOnlyCollection<PlayerConcernDebug.ClubConcernCount>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x299F5B0 Offset: 0x299F5B0 VA: 0x299F5B0
	|-ReadOnlyCollection<SQLiteConnection.IndexedColumn>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29A0580 Offset: 0x29A0580 VA: 0x29A0580
	|-ReadOnlyCollection<bool>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29A1550 Offset: 0x29A1550 VA: 0x29A1550
	|-ReadOnlyCollection<byte>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29A2518 Offset: 0x29A2518 VA: 0x29A2518
	|-ReadOnlyCollection<char>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29A34F0 Offset: 0x29A34F0 VA: 0x29A34F0
	|-ReadOnlyCollection<DictionaryEntry>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29A44D0 Offset: 0x29A44D0 VA: 0x29A44D0
	|-ReadOnlyCollection<KeyValuePair<DateTime, object>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29A54B0 Offset: 0x29A54B0 VA: 0x29A54B0
	|-ReadOnlyCollection<KeyValuePair<short, object>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29A6480 Offset: 0x29A6480 VA: 0x29A6480
	|-ReadOnlyCollection<KeyValuePair<int, byte>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29A7458 Offset: 0x29A7458 VA: 0x29A7458
	|-ReadOnlyCollection<KeyValuePair<int, DateTime>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29A8428 Offset: 0x29A8428 VA: 0x29A8428
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29A93F0 Offset: 0x29A93F0 VA: 0x29A93F0
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29AA3C8 Offset: 0x29AA3C8 VA: 0x29AA3C8
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29AB398 Offset: 0x29AB398 VA: 0x29AB398
	|-ReadOnlyCollection<KeyValuePair<int, float>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29AC370 Offset: 0x29AC370 VA: 0x29AC370
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29AD350 Offset: 0x29AD350 VA: 0x29AD350
	|-ReadOnlyCollection<KeyValuePair<object, float>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29AE320 Offset: 0x29AE320 VA: 0x29AE320
	|-ReadOnlyCollection<KeyValuePair<float, int>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29AF2E8 Offset: 0x29AF2E8 VA: 0x29AF2E8
	|-ReadOnlyCollection<DateTime>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29B02C0 Offset: 0x29B02C0 VA: 0x29B02C0
	|-ReadOnlyCollection<DateTimeOffset>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29B12A0 Offset: 0x29B12A0 VA: 0x29B12A0
	|-ReadOnlyCollection<Decimal>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29B2270 Offset: 0x29B2270 VA: 0x29B2270
	|-ReadOnlyCollection<double>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29B3248 Offset: 0x29B3248 VA: 0x29B3248
	|-ReadOnlyCollection<ZipGenericExtraField>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29B4218 Offset: 0x29B4218 VA: 0x29B4218
	|-ReadOnlyCollection<short>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29B51E0 Offset: 0x29B51E0 VA: 0x29B51E0
	|-ReadOnlyCollection<int>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29146E8 Offset: 0x29146E8 VA: 0x29146E8
	|-ReadOnlyCollection<Int32Enum>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29156B0 Offset: 0x29156B0 VA: 0x29156B0
	|-ReadOnlyCollection<long>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2916678 Offset: 0x2916678 VA: 0x2916678
	|-ReadOnlyCollection<IntPtr>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2917650 Offset: 0x2917650 VA: 0x2917650
	|-ReadOnlyCollection<InterpretedFrameInfo>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2918620 Offset: 0x2918620 VA: 0x2918620
	|-ReadOnlyCollection<object>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29195B4 Offset: 0x29195B4 VA: 0x29195B4
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x291A5E8 Offset: 0x291A5E8 VA: 0x291A5E8
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x291B5B8 Offset: 0x291B5B8 VA: 0x291B5B8
	|-ReadOnlyCollection<sbyte>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x291C580 Offset: 0x291C580 VA: 0x291C580
	|-ReadOnlyCollection<float>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x291D548 Offset: 0x291D548 VA: 0x291D548
	|-ReadOnlyCollection<TimeSpan>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x291E510 Offset: 0x291E510 VA: 0x291E510
	|-ReadOnlyCollection<ushort>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x291F4D8 Offset: 0x291F4D8 VA: 0x291F4D8
	|-ReadOnlyCollection<uint>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29204A0 Offset: 0x29204A0 VA: 0x29204A0
	|-ReadOnlyCollection<ulong>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2921478 Offset: 0x2921478 VA: 0x2921478
	|-ReadOnlyCollection<ValueTuple<int, object>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29224D8 Offset: 0x29224D8 VA: 0x29224D8
	|-ReadOnlyCollection<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x292350C Offset: 0x292350C VA: 0x292350C
	|-ReadOnlyCollection<RangePositionInfo>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29244EC Offset: 0x29244EC VA: 0x29244EC
	|-ReadOnlyCollection<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x292554C Offset: 0x292554C VA: 0x292554C
	|-ReadOnlyCollection<TexturePacker.SpriteData>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x292661C Offset: 0x292661C VA: 0x292661C
	|-ReadOnlyCollection<Settings.NotificationProfile>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2927654 Offset: 0x2927654 VA: 0x2927654
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x292862C Offset: 0x292862C VA: 0x292862C
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x292960C Offset: 0x292960C VA: 0x292960C
	|-ReadOnlyCollection<Color32>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x292A61C Offset: 0x292A61C VA: 0x292A61C
	|-ReadOnlyCollection<Color>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x292B6A4 Offset: 0x292B6A4 VA: 0x292B6A4
	|-ReadOnlyCollection<RaycastResult>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x292C6F0 Offset: 0x292C6F0 VA: 0x292C6F0
	|-ReadOnlyCollection<RenderGraphMutableResource>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x292D6DC Offset: 0x292D6DC VA: 0x292D6DC
	|-ReadOnlyCollection<RenderGraphResource>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x292E734 Offset: 0x292E734 VA: 0x292E734
	|-ReadOnlyCollection<ContourVertex>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x292F7E8 Offset: 0x292F7E8 VA: 0x292F7E8
	|-ReadOnlyCollection<ShadowUtility.Edge>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2930820 Offset: 0x2930820 VA: 0x2930820
	|-ReadOnlyCollection<GradientAlphaKey>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2931878 Offset: 0x2931878 VA: 0x2931878
	|-ReadOnlyCollection<GradientColorKey>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x293292C Offset: 0x293292C VA: 0x293292C
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2933964 Offset: 0x2933964 VA: 0x2933964
	|-ReadOnlyCollection<Playable>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x27C9BDC Offset: 0x27C9BDC VA: 0x27C9BDC
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x27CAC18 Offset: 0x27CAC18 VA: 0x27CAC18
	|-ReadOnlyCollection<Quaternion>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x27CBC8C Offset: 0x27CBC8C VA: 0x27CBC8C
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x27CCCD4 Offset: 0x27CCCD4 VA: 0x27CCCD4
	|-ReadOnlyCollection<ShaderTagId>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x27CDCB4 Offset: 0x27CDCB4 VA: 0x27CDCB4
	|-ReadOnlyCollection<GlyphRect>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x27CED18 Offset: 0x27CED18 VA: 0x27CED18
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x27CFDE0 Offset: 0x27CFDE0 VA: 0x27CFDE0
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x27D0E94 Offset: 0x27D0E94 VA: 0x27D0E94
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x27D1F48 Offset: 0x27D1F48 VA: 0x27D1F48
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x27D2F9C Offset: 0x27D2F9C VA: 0x27D2F9C
	|-ReadOnlyCollection<UICharInfo>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x27D3F90 Offset: 0x27D3F90 VA: 0x27D3F90
	|-ReadOnlyCollection<UILineInfo>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x27D5008 Offset: 0x27D5008 VA: 0x27D5008
	|-ReadOnlyCollection<UIVertex>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x27D60C4 Offset: 0x27D60C4 VA: 0x27D60C4
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x27D70F8 Offset: 0x27D70F8 VA: 0x27D70F8
	|-ReadOnlyCollection<Vector2>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x27D80F0 Offset: 0x27D80F0 VA: 0x27D80F0
	|-ReadOnlyCollection<Vector3>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x27D9114 Offset: 0x27D9114 VA: 0x27D9114
	|-ReadOnlyCollection<Vector4>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x27DA184 Offset: 0x27DA184 VA: 0x27DA184
	|-ReadOnlyCollection<paragraph>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 4
	private T System.Collections.Generic.IList<T>.get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2694AF4 Offset: 0x2694AF4 VA: 0x2694AF4
	|-ReadOnlyCollection<BidStackData>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x2695B2C Offset: 0x2695B2C VA: 0x2695B2C
	|-ReadOnlyCollection<ButtonInfo>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x2696B8C Offset: 0x2696B8C VA: 0x2696B8C
	|-ReadOnlyCollection<CandleChartData.CandleValue>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x2697BC4 Offset: 0x2697BC4 VA: 0x2697BC4
	|-ReadOnlyCollection<DoubleVector2>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x2698BC4 Offset: 0x2698BC4 VA: 0x2698BC4
	|-ReadOnlyCollection<DoubleVector3>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x2699C50 Offset: 0x2699C50 VA: 0x2699C50
	|-ReadOnlyCollection<MixedSeriesGenericValue>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x269AC7C Offset: 0x269AC7C VA: 0x269AC7C
	|-ReadOnlyCollection<ChosenLeague.ClubValue>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x269BC54 Offset: 0x269BC54 VA: 0x269BC54
	|-ReadOnlyCollection<CameraState.CustomBlendable>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x269CC24 Offset: 0x269CC24 VA: 0x269CC24
	|-ReadOnlyCollection<CinemachineClearShot.Pair>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x269DBEC Offset: 0x269DBEC VA: 0x269DBEC
	|-ReadOnlyCollection<CinemachineStateDrivenCamera.HashPair>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x269EBC4 Offset: 0x269EBC4 VA: 0x269EBC4
	|-ReadOnlyCollection<CupTeamsInfo>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x269FC48 Offset: 0x269FC48 VA: 0x269FC48
	|-ReadOnlyCollection<GifImageDesc>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x26A0C70 Offset: 0x26A0C70 VA: 0x26A0C70
	|-ReadOnlyCollection<LeagueWeekNumInfo>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x29962D4 Offset: 0x29962D4 VA: 0x29962D4
	|-ReadOnlyCollection<JsonPosition>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x2997308 Offset: 0x2997308 VA: 0x2997308
	|-ReadOnlyCollection<StructMultiKey<object, object>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x2998368 Offset: 0x2998368 VA: 0x2998368
	|-ReadOnlyCollection<BIHNode>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x299941C Offset: 0x299941C VA: 0x299941C
	|-ReadOnlyCollection<DFNode>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x299A444 Offset: 0x299A444 VA: 0x299A444
	|-ReadOnlyCollection<HalfEdgeMesh.Face>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x299B49C Offset: 0x299B49C VA: 0x299B49C
	|-ReadOnlyCollection<HalfEdgeMesh.HalfEdge>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x299C550 Offset: 0x299C550 VA: 0x299C550
	|-ReadOnlyCollection<HalfEdgeMesh.Vertex>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x299D584 Offset: 0x299D584 VA: 0x299D584
	|-ReadOnlyCollection<StructuralConstraint>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x299E5AC Offset: 0x299E5AC VA: 0x299E5AC
	|-ReadOnlyCollection<PlayerConcernDebug.ClubConcernCount>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x299F5B8 Offset: 0x299F5B8 VA: 0x299F5B8
	|-ReadOnlyCollection<SQLiteConnection.IndexedColumn>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x29A0588 Offset: 0x29A0588 VA: 0x29A0588
	|-ReadOnlyCollection<bool>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x29A1558 Offset: 0x29A1558 VA: 0x29A1558
	|-ReadOnlyCollection<byte>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x29A2520 Offset: 0x29A2520 VA: 0x29A2520
	|-ReadOnlyCollection<char>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x29A34F8 Offset: 0x29A34F8 VA: 0x29A34F8
	|-ReadOnlyCollection<DictionaryEntry>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x29A44D8 Offset: 0x29A44D8 VA: 0x29A44D8
	|-ReadOnlyCollection<KeyValuePair<DateTime, object>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x29A54B8 Offset: 0x29A54B8 VA: 0x29A54B8
	|-ReadOnlyCollection<KeyValuePair<short, object>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x29A6488 Offset: 0x29A6488 VA: 0x29A6488
	|-ReadOnlyCollection<KeyValuePair<int, byte>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x29A7460 Offset: 0x29A7460 VA: 0x29A7460
	|-ReadOnlyCollection<KeyValuePair<int, DateTime>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x29A8430 Offset: 0x29A8430 VA: 0x29A8430
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x29A93F8 Offset: 0x29A93F8 VA: 0x29A93F8
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x29AA3D0 Offset: 0x29AA3D0 VA: 0x29AA3D0
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x29AB3A0 Offset: 0x29AB3A0 VA: 0x29AB3A0
	|-ReadOnlyCollection<KeyValuePair<int, float>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x29AC378 Offset: 0x29AC378 VA: 0x29AC378
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x29AD358 Offset: 0x29AD358 VA: 0x29AD358
	|-ReadOnlyCollection<KeyValuePair<object, float>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x29AE328 Offset: 0x29AE328 VA: 0x29AE328
	|-ReadOnlyCollection<KeyValuePair<float, int>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x29AF2F0 Offset: 0x29AF2F0 VA: 0x29AF2F0
	|-ReadOnlyCollection<DateTime>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x29B02C8 Offset: 0x29B02C8 VA: 0x29B02C8
	|-ReadOnlyCollection<DateTimeOffset>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x29B12A8 Offset: 0x29B12A8 VA: 0x29B12A8
	|-ReadOnlyCollection<Decimal>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x29B2278 Offset: 0x29B2278 VA: 0x29B2278
	|-ReadOnlyCollection<double>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x29B3250 Offset: 0x29B3250 VA: 0x29B3250
	|-ReadOnlyCollection<ZipGenericExtraField>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x29B4220 Offset: 0x29B4220 VA: 0x29B4220
	|-ReadOnlyCollection<short>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x29B51E8 Offset: 0x29B51E8 VA: 0x29B51E8
	|-ReadOnlyCollection<int>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x29146F0 Offset: 0x29146F0 VA: 0x29146F0
	|-ReadOnlyCollection<Int32Enum>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x29156B8 Offset: 0x29156B8 VA: 0x29156B8
	|-ReadOnlyCollection<long>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x2916680 Offset: 0x2916680 VA: 0x2916680
	|-ReadOnlyCollection<IntPtr>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x2917658 Offset: 0x2917658 VA: 0x2917658
	|-ReadOnlyCollection<InterpretedFrameInfo>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x2918628 Offset: 0x2918628 VA: 0x2918628
	|-ReadOnlyCollection<object>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x29195BC Offset: 0x29195BC VA: 0x29195BC
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x291A5F0 Offset: 0x291A5F0 VA: 0x291A5F0
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x291B5C0 Offset: 0x291B5C0 VA: 0x291B5C0
	|-ReadOnlyCollection<sbyte>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x291C588 Offset: 0x291C588 VA: 0x291C588
	|-ReadOnlyCollection<float>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x291D550 Offset: 0x291D550 VA: 0x291D550
	|-ReadOnlyCollection<TimeSpan>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x291E518 Offset: 0x291E518 VA: 0x291E518
	|-ReadOnlyCollection<ushort>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x291F4E0 Offset: 0x291F4E0 VA: 0x291F4E0
	|-ReadOnlyCollection<uint>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x29204A8 Offset: 0x29204A8 VA: 0x29204A8
	|-ReadOnlyCollection<ulong>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x2921480 Offset: 0x2921480 VA: 0x2921480
	|-ReadOnlyCollection<ValueTuple<int, object>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x29224E0 Offset: 0x29224E0 VA: 0x29224E0
	|-ReadOnlyCollection<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x2923514 Offset: 0x2923514 VA: 0x2923514
	|-ReadOnlyCollection<RangePositionInfo>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x29244F4 Offset: 0x29244F4 VA: 0x29244F4
	|-ReadOnlyCollection<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x2925554 Offset: 0x2925554 VA: 0x2925554
	|-ReadOnlyCollection<TexturePacker.SpriteData>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x2926624 Offset: 0x2926624 VA: 0x2926624
	|-ReadOnlyCollection<Settings.NotificationProfile>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x292765C Offset: 0x292765C VA: 0x292765C
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x2928634 Offset: 0x2928634 VA: 0x2928634
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x2929614 Offset: 0x2929614 VA: 0x2929614
	|-ReadOnlyCollection<Color32>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x292A624 Offset: 0x292A624 VA: 0x292A624
	|-ReadOnlyCollection<Color>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x292B6AC Offset: 0x292B6AC VA: 0x292B6AC
	|-ReadOnlyCollection<RaycastResult>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x292C6F8 Offset: 0x292C6F8 VA: 0x292C6F8
	|-ReadOnlyCollection<RenderGraphMutableResource>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x292D6E4 Offset: 0x292D6E4 VA: 0x292D6E4
	|-ReadOnlyCollection<RenderGraphResource>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x292E73C Offset: 0x292E73C VA: 0x292E73C
	|-ReadOnlyCollection<ContourVertex>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x292F7F0 Offset: 0x292F7F0 VA: 0x292F7F0
	|-ReadOnlyCollection<ShadowUtility.Edge>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x2930828 Offset: 0x2930828 VA: 0x2930828
	|-ReadOnlyCollection<GradientAlphaKey>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x2931880 Offset: 0x2931880 VA: 0x2931880
	|-ReadOnlyCollection<GradientColorKey>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x2932934 Offset: 0x2932934 VA: 0x2932934
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x293396C Offset: 0x293396C VA: 0x293396C
	|-ReadOnlyCollection<Playable>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x27C9BE4 Offset: 0x27C9BE4 VA: 0x27C9BE4
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x27CAC20 Offset: 0x27CAC20 VA: 0x27CAC20
	|-ReadOnlyCollection<Quaternion>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x27CBC94 Offset: 0x27CBC94 VA: 0x27CBC94
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x27CCCDC Offset: 0x27CCCDC VA: 0x27CCCDC
	|-ReadOnlyCollection<ShaderTagId>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x27CDCBC Offset: 0x27CDCBC VA: 0x27CDCBC
	|-ReadOnlyCollection<GlyphRect>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x27CED20 Offset: 0x27CED20 VA: 0x27CED20
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x27CFDE8 Offset: 0x27CFDE8 VA: 0x27CFDE8
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x27D0E9C Offset: 0x27D0E9C VA: 0x27D0E9C
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x27D1F50 Offset: 0x27D1F50 VA: 0x27D1F50
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x27D2FA4 Offset: 0x27D2FA4 VA: 0x27D2FA4
	|-ReadOnlyCollection<UICharInfo>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x27D3F98 Offset: 0x27D3F98 VA: 0x27D3F98
	|-ReadOnlyCollection<UILineInfo>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x27D5010 Offset: 0x27D5010 VA: 0x27D5010
	|-ReadOnlyCollection<UIVertex>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x27D60CC Offset: 0x27D60CC VA: 0x27D60CC
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x27D7100 Offset: 0x27D7100 VA: 0x27D7100
	|-ReadOnlyCollection<Vector2>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x27D80F8 Offset: 0x27D80F8 VA: 0x27D80F8
	|-ReadOnlyCollection<Vector3>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x27D911C Offset: 0x27D911C VA: 0x27D911C
	|-ReadOnlyCollection<Vector4>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x27DA18C Offset: 0x27DA18C VA: 0x27DA18C
	|-ReadOnlyCollection<paragraph>.System.Collections.Generic.IList<T>.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private void System.Collections.Generic.IList<T>.set_Item(int index, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2694BC4 Offset: 0x2694BC4 VA: 0x2694BC4
	|-ReadOnlyCollection<BidStackData>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x2695BD8 Offset: 0x2695BD8 VA: 0x2695BD8
	|-ReadOnlyCollection<ButtonInfo>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x2696C5C Offset: 0x2696C5C VA: 0x2696C5C
	|-ReadOnlyCollection<CandleChartData.CandleValue>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x2697C70 Offset: 0x2697C70 VA: 0x2697C70
	|-ReadOnlyCollection<DoubleVector2>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x2698C70 Offset: 0x2698C70 VA: 0x2698C70
	|-ReadOnlyCollection<DoubleVector3>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x2699D20 Offset: 0x2699D20 VA: 0x2699D20
	|-ReadOnlyCollection<MixedSeriesGenericValue>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x269AD28 Offset: 0x269AD28 VA: 0x269AD28
	|-ReadOnlyCollection<ChosenLeague.ClubValue>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x269BD00 Offset: 0x269BD00 VA: 0x269BD00
	|-ReadOnlyCollection<CameraState.CustomBlendable>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x269CCD0 Offset: 0x269CCD0 VA: 0x269CCD0
	|-ReadOnlyCollection<CinemachineClearShot.Pair>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x269DC98 Offset: 0x269DC98 VA: 0x269DC98
	|-ReadOnlyCollection<CinemachineStateDrivenCamera.HashPair>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x269EC78 Offset: 0x269EC78 VA: 0x269EC78
	|-ReadOnlyCollection<CupTeamsInfo>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x269FD18 Offset: 0x269FD18 VA: 0x269FD18
	|-ReadOnlyCollection<GifImageDesc>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x26A0D1C Offset: 0x26A0D1C VA: 0x26A0D1C
	|-ReadOnlyCollection<LeagueWeekNumInfo>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x29963A4 Offset: 0x29963A4 VA: 0x29963A4
	|-ReadOnlyCollection<JsonPosition>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x29973B4 Offset: 0x29973B4 VA: 0x29973B4
	|-ReadOnlyCollection<StructMultiKey<object, object>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x2998438 Offset: 0x2998438 VA: 0x2998438
	|-ReadOnlyCollection<BIHNode>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x29994EC Offset: 0x29994EC VA: 0x29994EC
	|-ReadOnlyCollection<DFNode>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x299A4F0 Offset: 0x299A4F0 VA: 0x299A4F0
	|-ReadOnlyCollection<HalfEdgeMesh.Face>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x299B56C Offset: 0x299B56C VA: 0x299B56C
	|-ReadOnlyCollection<HalfEdgeMesh.HalfEdge>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x299C620 Offset: 0x299C620 VA: 0x299C620
	|-ReadOnlyCollection<HalfEdgeMesh.Vertex>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x299D630 Offset: 0x299D630 VA: 0x299D630
	|-ReadOnlyCollection<StructuralConstraint>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x299E674 Offset: 0x299E674 VA: 0x299E674
	|-ReadOnlyCollection<PlayerConcernDebug.ClubConcernCount>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x299F664 Offset: 0x299F664 VA: 0x299F664
	|-ReadOnlyCollection<SQLiteConnection.IndexedColumn>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x29A0634 Offset: 0x29A0634 VA: 0x29A0634
	|-ReadOnlyCollection<bool>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x29A1604 Offset: 0x29A1604 VA: 0x29A1604
	|-ReadOnlyCollection<byte>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x29A25CC Offset: 0x29A25CC VA: 0x29A25CC
	|-ReadOnlyCollection<char>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x29A35A4 Offset: 0x29A35A4 VA: 0x29A35A4
	|-ReadOnlyCollection<DictionaryEntry>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x29A4584 Offset: 0x29A4584 VA: 0x29A4584
	|-ReadOnlyCollection<KeyValuePair<DateTime, object>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x29A5564 Offset: 0x29A5564 VA: 0x29A5564
	|-ReadOnlyCollection<KeyValuePair<short, object>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x29A6534 Offset: 0x29A6534 VA: 0x29A6534
	|-ReadOnlyCollection<KeyValuePair<int, byte>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x29A750C Offset: 0x29A750C VA: 0x29A750C
	|-ReadOnlyCollection<KeyValuePair<int, DateTime>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x29A84DC Offset: 0x29A84DC VA: 0x29A84DC
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x29A94A4 Offset: 0x29A94A4 VA: 0x29A94A4
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x29AA47C Offset: 0x29AA47C VA: 0x29AA47C
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x29AB44C Offset: 0x29AB44C VA: 0x29AB44C
	|-ReadOnlyCollection<KeyValuePair<int, float>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x29AC424 Offset: 0x29AC424 VA: 0x29AC424
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x29AD404 Offset: 0x29AD404 VA: 0x29AD404
	|-ReadOnlyCollection<KeyValuePair<object, float>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x29AE3D4 Offset: 0x29AE3D4 VA: 0x29AE3D4
	|-ReadOnlyCollection<KeyValuePair<float, int>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x29AF39C Offset: 0x29AF39C VA: 0x29AF39C
	|-ReadOnlyCollection<DateTime>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x29B0374 Offset: 0x29B0374 VA: 0x29B0374
	|-ReadOnlyCollection<DateTimeOffset>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x29B1354 Offset: 0x29B1354 VA: 0x29B1354
	|-ReadOnlyCollection<Decimal>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x29B2324 Offset: 0x29B2324 VA: 0x29B2324
	|-ReadOnlyCollection<double>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x29B32FC Offset: 0x29B32FC VA: 0x29B32FC
	|-ReadOnlyCollection<ZipGenericExtraField>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x29B42CC Offset: 0x29B42CC VA: 0x29B42CC
	|-ReadOnlyCollection<short>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x29B5294 Offset: 0x29B5294 VA: 0x29B5294
	|-ReadOnlyCollection<int>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x291479C Offset: 0x291479C VA: 0x291479C
	|-ReadOnlyCollection<Int32Enum>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x2915764 Offset: 0x2915764 VA: 0x2915764
	|-ReadOnlyCollection<long>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x291672C Offset: 0x291672C VA: 0x291672C
	|-ReadOnlyCollection<IntPtr>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x2917704 Offset: 0x2917704 VA: 0x2917704
	|-ReadOnlyCollection<InterpretedFrameInfo>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x29186D4 Offset: 0x29186D4 VA: 0x29186D4
	|-ReadOnlyCollection<object>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x291968C Offset: 0x291968C VA: 0x291968C
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x291A69C Offset: 0x291A69C VA: 0x291A69C
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x291B66C Offset: 0x291B66C VA: 0x291B66C
	|-ReadOnlyCollection<sbyte>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x291C634 Offset: 0x291C634 VA: 0x291C634
	|-ReadOnlyCollection<float>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x291D5FC Offset: 0x291D5FC VA: 0x291D5FC
	|-ReadOnlyCollection<TimeSpan>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x291E5C4 Offset: 0x291E5C4 VA: 0x291E5C4
	|-ReadOnlyCollection<ushort>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x291F58C Offset: 0x291F58C VA: 0x291F58C
	|-ReadOnlyCollection<uint>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x2920554 Offset: 0x2920554 VA: 0x2920554
	|-ReadOnlyCollection<ulong>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x292152C Offset: 0x292152C VA: 0x292152C
	|-ReadOnlyCollection<ValueTuple<int, object>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x29225B0 Offset: 0x29225B0 VA: 0x29225B0
	|-ReadOnlyCollection<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x29235C0 Offset: 0x29235C0 VA: 0x29235C0
	|-ReadOnlyCollection<RangePositionInfo>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x29245A0 Offset: 0x29245A0 VA: 0x29245A0
	|-ReadOnlyCollection<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x2925624 Offset: 0x2925624 VA: 0x2925624
	|-ReadOnlyCollection<TexturePacker.SpriteData>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x29266F4 Offset: 0x29266F4 VA: 0x29266F4
	|-ReadOnlyCollection<Settings.NotificationProfile>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x2927708 Offset: 0x2927708 VA: 0x2927708
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x29286E0 Offset: 0x29286E0 VA: 0x29286E0
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x29296C8 Offset: 0x29296C8 VA: 0x29296C8
	|-ReadOnlyCollection<Color32>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x292A6D0 Offset: 0x292A6D0 VA: 0x292A6D0
	|-ReadOnlyCollection<Color>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x292B77C Offset: 0x292B77C VA: 0x292B77C
	|-ReadOnlyCollection<RaycastResult>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x292C7AC Offset: 0x292C7AC VA: 0x292C7AC
	|-ReadOnlyCollection<RenderGraphMutableResource>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x292D790 Offset: 0x292D790 VA: 0x292D790
	|-ReadOnlyCollection<RenderGraphResource>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x292E80C Offset: 0x292E80C VA: 0x292E80C
	|-ReadOnlyCollection<ContourVertex>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x292F8C0 Offset: 0x292F8C0 VA: 0x292F8C0
	|-ReadOnlyCollection<ShadowUtility.Edge>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x29308D4 Offset: 0x29308D4 VA: 0x29308D4
	|-ReadOnlyCollection<GradientAlphaKey>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x2931950 Offset: 0x2931950 VA: 0x2931950
	|-ReadOnlyCollection<GradientColorKey>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x2932A04 Offset: 0x2932A04 VA: 0x2932A04
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x2933A18 Offset: 0x2933A18 VA: 0x2933A18
	|-ReadOnlyCollection<Playable>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x27C9CAC Offset: 0x27C9CAC VA: 0x27C9CAC
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x27CACCC Offset: 0x27CACCC VA: 0x27CACCC
	|-ReadOnlyCollection<Quaternion>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x27CBD68 Offset: 0x27CBD68 VA: 0x27CBD68
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x27CCD90 Offset: 0x27CCD90 VA: 0x27CCD90
	|-ReadOnlyCollection<ShaderTagId>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x27CDD68 Offset: 0x27CDD68 VA: 0x27CDD68
	|-ReadOnlyCollection<GlyphRect>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x27CEDF4 Offset: 0x27CEDF4 VA: 0x27CEDF4
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x27CFEB8 Offset: 0x27CFEB8 VA: 0x27CFEB8
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x27D0F6C Offset: 0x27D0F6C VA: 0x27D0F6C
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x27D2020 Offset: 0x27D2020 VA: 0x27D2020
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x27D3050 Offset: 0x27D3050 VA: 0x27D3050
	|-ReadOnlyCollection<UICharInfo>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x27D4044 Offset: 0x27D4044 VA: 0x27D4044
	|-ReadOnlyCollection<UILineInfo>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x27D50E0 Offset: 0x27D50E0 VA: 0x27D50E0
	|-ReadOnlyCollection<UIVertex>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x27D619C Offset: 0x27D619C VA: 0x27D619C
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x27D71AC Offset: 0x27D71AC VA: 0x27D71AC
	|-ReadOnlyCollection<Vector2>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x27D81A4 Offset: 0x27D81A4 VA: 0x27D81A4
	|-ReadOnlyCollection<Vector3>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x27D91C8 Offset: 0x27D91C8 VA: 0x27D91C8
	|-ReadOnlyCollection<Vector4>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x27DA25C Offset: 0x27DA25C VA: 0x27DA25C
	|-ReadOnlyCollection<paragraph>.System.Collections.Generic.IList<T>.set_Item
	*/

	// RVA: -1 Offset: -1 Slot: 11
	private void System.Collections.Generic.ICollection<T>.Add(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2694BD0 Offset: 0x2694BD0 VA: 0x2694BD0
	|-ReadOnlyCollection<BidStackData>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x2695BE4 Offset: 0x2695BE4 VA: 0x2695BE4
	|-ReadOnlyCollection<ButtonInfo>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x2696C68 Offset: 0x2696C68 VA: 0x2696C68
	|-ReadOnlyCollection<CandleChartData.CandleValue>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x2697C7C Offset: 0x2697C7C VA: 0x2697C7C
	|-ReadOnlyCollection<DoubleVector2>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x2698C7C Offset: 0x2698C7C VA: 0x2698C7C
	|-ReadOnlyCollection<DoubleVector3>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x2699D2C Offset: 0x2699D2C VA: 0x2699D2C
	|-ReadOnlyCollection<MixedSeriesGenericValue>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x269AD34 Offset: 0x269AD34 VA: 0x269AD34
	|-ReadOnlyCollection<ChosenLeague.ClubValue>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x269BD0C Offset: 0x269BD0C VA: 0x269BD0C
	|-ReadOnlyCollection<CameraState.CustomBlendable>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x269CCDC Offset: 0x269CCDC VA: 0x269CCDC
	|-ReadOnlyCollection<CinemachineClearShot.Pair>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x269DCA4 Offset: 0x269DCA4 VA: 0x269DCA4
	|-ReadOnlyCollection<CinemachineStateDrivenCamera.HashPair>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x269EC84 Offset: 0x269EC84 VA: 0x269EC84
	|-ReadOnlyCollection<CupTeamsInfo>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x269FD24 Offset: 0x269FD24 VA: 0x269FD24
	|-ReadOnlyCollection<GifImageDesc>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x26A0D28 Offset: 0x26A0D28 VA: 0x26A0D28
	|-ReadOnlyCollection<LeagueWeekNumInfo>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x29963B0 Offset: 0x29963B0 VA: 0x29963B0
	|-ReadOnlyCollection<JsonPosition>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x29973C0 Offset: 0x29973C0 VA: 0x29973C0
	|-ReadOnlyCollection<StructMultiKey<object, object>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x2998444 Offset: 0x2998444 VA: 0x2998444
	|-ReadOnlyCollection<BIHNode>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x29994F8 Offset: 0x29994F8 VA: 0x29994F8
	|-ReadOnlyCollection<DFNode>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x299A4FC Offset: 0x299A4FC VA: 0x299A4FC
	|-ReadOnlyCollection<HalfEdgeMesh.Face>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x299B578 Offset: 0x299B578 VA: 0x299B578
	|-ReadOnlyCollection<HalfEdgeMesh.HalfEdge>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x299C62C Offset: 0x299C62C VA: 0x299C62C
	|-ReadOnlyCollection<HalfEdgeMesh.Vertex>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x299D63C Offset: 0x299D63C VA: 0x299D63C
	|-ReadOnlyCollection<StructuralConstraint>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x299E680 Offset: 0x299E680 VA: 0x299E680
	|-ReadOnlyCollection<PlayerConcernDebug.ClubConcernCount>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x299F670 Offset: 0x299F670 VA: 0x299F670
	|-ReadOnlyCollection<SQLiteConnection.IndexedColumn>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x29A0640 Offset: 0x29A0640 VA: 0x29A0640
	|-ReadOnlyCollection<bool>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x29A1610 Offset: 0x29A1610 VA: 0x29A1610
	|-ReadOnlyCollection<byte>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x29A25D8 Offset: 0x29A25D8 VA: 0x29A25D8
	|-ReadOnlyCollection<char>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x29A35B0 Offset: 0x29A35B0 VA: 0x29A35B0
	|-ReadOnlyCollection<DictionaryEntry>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x29A4590 Offset: 0x29A4590 VA: 0x29A4590
	|-ReadOnlyCollection<KeyValuePair<DateTime, object>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x29A5570 Offset: 0x29A5570 VA: 0x29A5570
	|-ReadOnlyCollection<KeyValuePair<short, object>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x29A6540 Offset: 0x29A6540 VA: 0x29A6540
	|-ReadOnlyCollection<KeyValuePair<int, byte>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x29A7518 Offset: 0x29A7518 VA: 0x29A7518
	|-ReadOnlyCollection<KeyValuePair<int, DateTime>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x29A84E8 Offset: 0x29A84E8 VA: 0x29A84E8
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x29A94B0 Offset: 0x29A94B0 VA: 0x29A94B0
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x29AA488 Offset: 0x29AA488 VA: 0x29AA488
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x29AB458 Offset: 0x29AB458 VA: 0x29AB458
	|-ReadOnlyCollection<KeyValuePair<int, float>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x29AC430 Offset: 0x29AC430 VA: 0x29AC430
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x29AD410 Offset: 0x29AD410 VA: 0x29AD410
	|-ReadOnlyCollection<KeyValuePair<object, float>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x29AE3E0 Offset: 0x29AE3E0 VA: 0x29AE3E0
	|-ReadOnlyCollection<KeyValuePair<float, int>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x29AF3A8 Offset: 0x29AF3A8 VA: 0x29AF3A8
	|-ReadOnlyCollection<DateTime>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x29B0380 Offset: 0x29B0380 VA: 0x29B0380
	|-ReadOnlyCollection<DateTimeOffset>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x29B1360 Offset: 0x29B1360 VA: 0x29B1360
	|-ReadOnlyCollection<Decimal>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x29B2330 Offset: 0x29B2330 VA: 0x29B2330
	|-ReadOnlyCollection<double>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x29B3308 Offset: 0x29B3308 VA: 0x29B3308
	|-ReadOnlyCollection<ZipGenericExtraField>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x29B42D8 Offset: 0x29B42D8 VA: 0x29B42D8
	|-ReadOnlyCollection<short>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x29B52A0 Offset: 0x29B52A0 VA: 0x29B52A0
	|-ReadOnlyCollection<int>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x29147A8 Offset: 0x29147A8 VA: 0x29147A8
	|-ReadOnlyCollection<Int32Enum>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x2915770 Offset: 0x2915770 VA: 0x2915770
	|-ReadOnlyCollection<long>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x2916738 Offset: 0x2916738 VA: 0x2916738
	|-ReadOnlyCollection<IntPtr>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x2917710 Offset: 0x2917710 VA: 0x2917710
	|-ReadOnlyCollection<InterpretedFrameInfo>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x29186E0 Offset: 0x29186E0 VA: 0x29186E0
	|-ReadOnlyCollection<object>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x2919698 Offset: 0x2919698 VA: 0x2919698
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x291A6A8 Offset: 0x291A6A8 VA: 0x291A6A8
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x291B678 Offset: 0x291B678 VA: 0x291B678
	|-ReadOnlyCollection<sbyte>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x291C640 Offset: 0x291C640 VA: 0x291C640
	|-ReadOnlyCollection<float>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x291D608 Offset: 0x291D608 VA: 0x291D608
	|-ReadOnlyCollection<TimeSpan>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x291E5D0 Offset: 0x291E5D0 VA: 0x291E5D0
	|-ReadOnlyCollection<ushort>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x291F598 Offset: 0x291F598 VA: 0x291F598
	|-ReadOnlyCollection<uint>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x2920560 Offset: 0x2920560 VA: 0x2920560
	|-ReadOnlyCollection<ulong>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x2921538 Offset: 0x2921538 VA: 0x2921538
	|-ReadOnlyCollection<ValueTuple<int, object>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x29225BC Offset: 0x29225BC VA: 0x29225BC
	|-ReadOnlyCollection<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x29235CC Offset: 0x29235CC VA: 0x29235CC
	|-ReadOnlyCollection<RangePositionInfo>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x29245AC Offset: 0x29245AC VA: 0x29245AC
	|-ReadOnlyCollection<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x2925630 Offset: 0x2925630 VA: 0x2925630
	|-ReadOnlyCollection<TexturePacker.SpriteData>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x2926700 Offset: 0x2926700 VA: 0x2926700
	|-ReadOnlyCollection<Settings.NotificationProfile>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x2927714 Offset: 0x2927714 VA: 0x2927714
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x29286EC Offset: 0x29286EC VA: 0x29286EC
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x29296D4 Offset: 0x29296D4 VA: 0x29296D4
	|-ReadOnlyCollection<Color32>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x292A6DC Offset: 0x292A6DC VA: 0x292A6DC
	|-ReadOnlyCollection<Color>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x292B788 Offset: 0x292B788 VA: 0x292B788
	|-ReadOnlyCollection<RaycastResult>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x292C7B8 Offset: 0x292C7B8 VA: 0x292C7B8
	|-ReadOnlyCollection<RenderGraphMutableResource>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x292D79C Offset: 0x292D79C VA: 0x292D79C
	|-ReadOnlyCollection<RenderGraphResource>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x292E818 Offset: 0x292E818 VA: 0x292E818
	|-ReadOnlyCollection<ContourVertex>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x292F8CC Offset: 0x292F8CC VA: 0x292F8CC
	|-ReadOnlyCollection<ShadowUtility.Edge>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x29308E0 Offset: 0x29308E0 VA: 0x29308E0
	|-ReadOnlyCollection<GradientAlphaKey>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x293195C Offset: 0x293195C VA: 0x293195C
	|-ReadOnlyCollection<GradientColorKey>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x2932A10 Offset: 0x2932A10 VA: 0x2932A10
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x2933A24 Offset: 0x2933A24 VA: 0x2933A24
	|-ReadOnlyCollection<Playable>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x27C9CB8 Offset: 0x27C9CB8 VA: 0x27C9CB8
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x27CACD8 Offset: 0x27CACD8 VA: 0x27CACD8
	|-ReadOnlyCollection<Quaternion>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x27CBD74 Offset: 0x27CBD74 VA: 0x27CBD74
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x27CCD9C Offset: 0x27CCD9C VA: 0x27CCD9C
	|-ReadOnlyCollection<ShaderTagId>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x27CDD74 Offset: 0x27CDD74 VA: 0x27CDD74
	|-ReadOnlyCollection<GlyphRect>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x27CEE00 Offset: 0x27CEE00 VA: 0x27CEE00
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x27CFEC4 Offset: 0x27CFEC4 VA: 0x27CFEC4
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x27D0F78 Offset: 0x27D0F78 VA: 0x27D0F78
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x27D202C Offset: 0x27D202C VA: 0x27D202C
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x27D305C Offset: 0x27D305C VA: 0x27D305C
	|-ReadOnlyCollection<UICharInfo>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x27D4050 Offset: 0x27D4050 VA: 0x27D4050
	|-ReadOnlyCollection<UILineInfo>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x27D50EC Offset: 0x27D50EC VA: 0x27D50EC
	|-ReadOnlyCollection<UIVertex>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x27D61A8 Offset: 0x27D61A8 VA: 0x27D61A8
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x27D71B8 Offset: 0x27D71B8 VA: 0x27D71B8
	|-ReadOnlyCollection<Vector2>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x27D81B0 Offset: 0x27D81B0 VA: 0x27D81B0
	|-ReadOnlyCollection<Vector3>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x27D91D4 Offset: 0x27D91D4 VA: 0x27D91D4
	|-ReadOnlyCollection<Vector4>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x27DA268 Offset: 0x27DA268 VA: 0x27DA268
	|-ReadOnlyCollection<paragraph>.System.Collections.Generic.ICollection<T>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 12
	private void System.Collections.Generic.ICollection<T>.Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2694BDC Offset: 0x2694BDC VA: 0x2694BDC
	|-ReadOnlyCollection<BidStackData>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x2695BF0 Offset: 0x2695BF0 VA: 0x2695BF0
	|-ReadOnlyCollection<ButtonInfo>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x2696C74 Offset: 0x2696C74 VA: 0x2696C74
	|-ReadOnlyCollection<CandleChartData.CandleValue>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x2697C88 Offset: 0x2697C88 VA: 0x2697C88
	|-ReadOnlyCollection<DoubleVector2>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x2698C88 Offset: 0x2698C88 VA: 0x2698C88
	|-ReadOnlyCollection<DoubleVector3>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x2699D38 Offset: 0x2699D38 VA: 0x2699D38
	|-ReadOnlyCollection<MixedSeriesGenericValue>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x269AD40 Offset: 0x269AD40 VA: 0x269AD40
	|-ReadOnlyCollection<ChosenLeague.ClubValue>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x269BD18 Offset: 0x269BD18 VA: 0x269BD18
	|-ReadOnlyCollection<CameraState.CustomBlendable>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x269CCE8 Offset: 0x269CCE8 VA: 0x269CCE8
	|-ReadOnlyCollection<CinemachineClearShot.Pair>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x269DCB0 Offset: 0x269DCB0 VA: 0x269DCB0
	|-ReadOnlyCollection<CinemachineStateDrivenCamera.HashPair>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x269EC90 Offset: 0x269EC90 VA: 0x269EC90
	|-ReadOnlyCollection<CupTeamsInfo>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x269FD30 Offset: 0x269FD30 VA: 0x269FD30
	|-ReadOnlyCollection<GifImageDesc>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x26A0D34 Offset: 0x26A0D34 VA: 0x26A0D34
	|-ReadOnlyCollection<LeagueWeekNumInfo>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x29963BC Offset: 0x29963BC VA: 0x29963BC
	|-ReadOnlyCollection<JsonPosition>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x29973CC Offset: 0x29973CC VA: 0x29973CC
	|-ReadOnlyCollection<StructMultiKey<object, object>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x2998450 Offset: 0x2998450 VA: 0x2998450
	|-ReadOnlyCollection<BIHNode>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x2999504 Offset: 0x2999504 VA: 0x2999504
	|-ReadOnlyCollection<DFNode>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x299A508 Offset: 0x299A508 VA: 0x299A508
	|-ReadOnlyCollection<HalfEdgeMesh.Face>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x299B584 Offset: 0x299B584 VA: 0x299B584
	|-ReadOnlyCollection<HalfEdgeMesh.HalfEdge>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x299C638 Offset: 0x299C638 VA: 0x299C638
	|-ReadOnlyCollection<HalfEdgeMesh.Vertex>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x299D648 Offset: 0x299D648 VA: 0x299D648
	|-ReadOnlyCollection<StructuralConstraint>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x299E68C Offset: 0x299E68C VA: 0x299E68C
	|-ReadOnlyCollection<PlayerConcernDebug.ClubConcernCount>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x299F67C Offset: 0x299F67C VA: 0x299F67C
	|-ReadOnlyCollection<SQLiteConnection.IndexedColumn>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x29A064C Offset: 0x29A064C VA: 0x29A064C
	|-ReadOnlyCollection<bool>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x29A161C Offset: 0x29A161C VA: 0x29A161C
	|-ReadOnlyCollection<byte>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x29A25E4 Offset: 0x29A25E4 VA: 0x29A25E4
	|-ReadOnlyCollection<char>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x29A35BC Offset: 0x29A35BC VA: 0x29A35BC
	|-ReadOnlyCollection<DictionaryEntry>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x29A459C Offset: 0x29A459C VA: 0x29A459C
	|-ReadOnlyCollection<KeyValuePair<DateTime, object>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x29A557C Offset: 0x29A557C VA: 0x29A557C
	|-ReadOnlyCollection<KeyValuePair<short, object>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x29A654C Offset: 0x29A654C VA: 0x29A654C
	|-ReadOnlyCollection<KeyValuePair<int, byte>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x29A7524 Offset: 0x29A7524 VA: 0x29A7524
	|-ReadOnlyCollection<KeyValuePair<int, DateTime>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x29A84F4 Offset: 0x29A84F4 VA: 0x29A84F4
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x29A94BC Offset: 0x29A94BC VA: 0x29A94BC
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x29AA494 Offset: 0x29AA494 VA: 0x29AA494
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x29AB464 Offset: 0x29AB464 VA: 0x29AB464
	|-ReadOnlyCollection<KeyValuePair<int, float>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x29AC43C Offset: 0x29AC43C VA: 0x29AC43C
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x29AD41C Offset: 0x29AD41C VA: 0x29AD41C
	|-ReadOnlyCollection<KeyValuePair<object, float>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x29AE3EC Offset: 0x29AE3EC VA: 0x29AE3EC
	|-ReadOnlyCollection<KeyValuePair<float, int>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x29AF3B4 Offset: 0x29AF3B4 VA: 0x29AF3B4
	|-ReadOnlyCollection<DateTime>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x29B038C Offset: 0x29B038C VA: 0x29B038C
	|-ReadOnlyCollection<DateTimeOffset>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x29B136C Offset: 0x29B136C VA: 0x29B136C
	|-ReadOnlyCollection<Decimal>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x29B233C Offset: 0x29B233C VA: 0x29B233C
	|-ReadOnlyCollection<double>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x29B3314 Offset: 0x29B3314 VA: 0x29B3314
	|-ReadOnlyCollection<ZipGenericExtraField>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x29B42E4 Offset: 0x29B42E4 VA: 0x29B42E4
	|-ReadOnlyCollection<short>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x29B52AC Offset: 0x29B52AC VA: 0x29B52AC
	|-ReadOnlyCollection<int>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x29147B4 Offset: 0x29147B4 VA: 0x29147B4
	|-ReadOnlyCollection<Int32Enum>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x291577C Offset: 0x291577C VA: 0x291577C
	|-ReadOnlyCollection<long>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x2916744 Offset: 0x2916744 VA: 0x2916744
	|-ReadOnlyCollection<IntPtr>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x291771C Offset: 0x291771C VA: 0x291771C
	|-ReadOnlyCollection<InterpretedFrameInfo>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x29186EC Offset: 0x29186EC VA: 0x29186EC
	|-ReadOnlyCollection<object>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x29196A4 Offset: 0x29196A4 VA: 0x29196A4
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x291A6B4 Offset: 0x291A6B4 VA: 0x291A6B4
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x291B684 Offset: 0x291B684 VA: 0x291B684
	|-ReadOnlyCollection<sbyte>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x291C64C Offset: 0x291C64C VA: 0x291C64C
	|-ReadOnlyCollection<float>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x291D614 Offset: 0x291D614 VA: 0x291D614
	|-ReadOnlyCollection<TimeSpan>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x291E5DC Offset: 0x291E5DC VA: 0x291E5DC
	|-ReadOnlyCollection<ushort>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x291F5A4 Offset: 0x291F5A4 VA: 0x291F5A4
	|-ReadOnlyCollection<uint>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x292056C Offset: 0x292056C VA: 0x292056C
	|-ReadOnlyCollection<ulong>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x2921544 Offset: 0x2921544 VA: 0x2921544
	|-ReadOnlyCollection<ValueTuple<int, object>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x29225C8 Offset: 0x29225C8 VA: 0x29225C8
	|-ReadOnlyCollection<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x29235D8 Offset: 0x29235D8 VA: 0x29235D8
	|-ReadOnlyCollection<RangePositionInfo>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x29245B8 Offset: 0x29245B8 VA: 0x29245B8
	|-ReadOnlyCollection<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x292563C Offset: 0x292563C VA: 0x292563C
	|-ReadOnlyCollection<TexturePacker.SpriteData>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x292670C Offset: 0x292670C VA: 0x292670C
	|-ReadOnlyCollection<Settings.NotificationProfile>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x2927720 Offset: 0x2927720 VA: 0x2927720
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x29286F8 Offset: 0x29286F8 VA: 0x29286F8
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x29296E0 Offset: 0x29296E0 VA: 0x29296E0
	|-ReadOnlyCollection<Color32>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x292A6E8 Offset: 0x292A6E8 VA: 0x292A6E8
	|-ReadOnlyCollection<Color>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x292B794 Offset: 0x292B794 VA: 0x292B794
	|-ReadOnlyCollection<RaycastResult>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x292C7C4 Offset: 0x292C7C4 VA: 0x292C7C4
	|-ReadOnlyCollection<RenderGraphMutableResource>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x292D7A8 Offset: 0x292D7A8 VA: 0x292D7A8
	|-ReadOnlyCollection<RenderGraphResource>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x292E824 Offset: 0x292E824 VA: 0x292E824
	|-ReadOnlyCollection<ContourVertex>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x292F8D8 Offset: 0x292F8D8 VA: 0x292F8D8
	|-ReadOnlyCollection<ShadowUtility.Edge>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x29308EC Offset: 0x29308EC VA: 0x29308EC
	|-ReadOnlyCollection<GradientAlphaKey>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x2931968 Offset: 0x2931968 VA: 0x2931968
	|-ReadOnlyCollection<GradientColorKey>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x2932A1C Offset: 0x2932A1C VA: 0x2932A1C
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x2933A30 Offset: 0x2933A30 VA: 0x2933A30
	|-ReadOnlyCollection<Playable>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x27C9CC4 Offset: 0x27C9CC4 VA: 0x27C9CC4
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x27CACE4 Offset: 0x27CACE4 VA: 0x27CACE4
	|-ReadOnlyCollection<Quaternion>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x27CBD80 Offset: 0x27CBD80 VA: 0x27CBD80
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x27CCDA8 Offset: 0x27CCDA8 VA: 0x27CCDA8
	|-ReadOnlyCollection<ShaderTagId>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x27CDD80 Offset: 0x27CDD80 VA: 0x27CDD80
	|-ReadOnlyCollection<GlyphRect>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x27CEE0C Offset: 0x27CEE0C VA: 0x27CEE0C
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x27CFED0 Offset: 0x27CFED0 VA: 0x27CFED0
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x27D0F84 Offset: 0x27D0F84 VA: 0x27D0F84
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x27D2038 Offset: 0x27D2038 VA: 0x27D2038
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x27D3068 Offset: 0x27D3068 VA: 0x27D3068
	|-ReadOnlyCollection<UICharInfo>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x27D405C Offset: 0x27D405C VA: 0x27D405C
	|-ReadOnlyCollection<UILineInfo>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x27D50F8 Offset: 0x27D50F8 VA: 0x27D50F8
	|-ReadOnlyCollection<UIVertex>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x27D61B4 Offset: 0x27D61B4 VA: 0x27D61B4
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x27D71C4 Offset: 0x27D71C4 VA: 0x27D71C4
	|-ReadOnlyCollection<Vector2>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x27D81BC Offset: 0x27D81BC VA: 0x27D81BC
	|-ReadOnlyCollection<Vector3>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x27D91E0 Offset: 0x27D91E0 VA: 0x27D91E0
	|-ReadOnlyCollection<Vector4>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x27DA274 Offset: 0x27DA274 VA: 0x27DA274
	|-ReadOnlyCollection<paragraph>.System.Collections.Generic.ICollection<T>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private void System.Collections.Generic.IList<T>.Insert(int index, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2694BE8 Offset: 0x2694BE8 VA: 0x2694BE8
	|-ReadOnlyCollection<BidStackData>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x2695BFC Offset: 0x2695BFC VA: 0x2695BFC
	|-ReadOnlyCollection<ButtonInfo>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x2696C80 Offset: 0x2696C80 VA: 0x2696C80
	|-ReadOnlyCollection<CandleChartData.CandleValue>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x2697C94 Offset: 0x2697C94 VA: 0x2697C94
	|-ReadOnlyCollection<DoubleVector2>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x2698C94 Offset: 0x2698C94 VA: 0x2698C94
	|-ReadOnlyCollection<DoubleVector3>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x2699D44 Offset: 0x2699D44 VA: 0x2699D44
	|-ReadOnlyCollection<MixedSeriesGenericValue>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x269AD4C Offset: 0x269AD4C VA: 0x269AD4C
	|-ReadOnlyCollection<ChosenLeague.ClubValue>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x269BD24 Offset: 0x269BD24 VA: 0x269BD24
	|-ReadOnlyCollection<CameraState.CustomBlendable>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x269CCF4 Offset: 0x269CCF4 VA: 0x269CCF4
	|-ReadOnlyCollection<CinemachineClearShot.Pair>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x269DCBC Offset: 0x269DCBC VA: 0x269DCBC
	|-ReadOnlyCollection<CinemachineStateDrivenCamera.HashPair>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x269EC9C Offset: 0x269EC9C VA: 0x269EC9C
	|-ReadOnlyCollection<CupTeamsInfo>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x269FD3C Offset: 0x269FD3C VA: 0x269FD3C
	|-ReadOnlyCollection<GifImageDesc>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x26A0D40 Offset: 0x26A0D40 VA: 0x26A0D40
	|-ReadOnlyCollection<LeagueWeekNumInfo>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x29963C8 Offset: 0x29963C8 VA: 0x29963C8
	|-ReadOnlyCollection<JsonPosition>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x29973D8 Offset: 0x29973D8 VA: 0x29973D8
	|-ReadOnlyCollection<StructMultiKey<object, object>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x299845C Offset: 0x299845C VA: 0x299845C
	|-ReadOnlyCollection<BIHNode>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x2999510 Offset: 0x2999510 VA: 0x2999510
	|-ReadOnlyCollection<DFNode>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x299A514 Offset: 0x299A514 VA: 0x299A514
	|-ReadOnlyCollection<HalfEdgeMesh.Face>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x299B590 Offset: 0x299B590 VA: 0x299B590
	|-ReadOnlyCollection<HalfEdgeMesh.HalfEdge>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x299C644 Offset: 0x299C644 VA: 0x299C644
	|-ReadOnlyCollection<HalfEdgeMesh.Vertex>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x299D654 Offset: 0x299D654 VA: 0x299D654
	|-ReadOnlyCollection<StructuralConstraint>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x299E698 Offset: 0x299E698 VA: 0x299E698
	|-ReadOnlyCollection<PlayerConcernDebug.ClubConcernCount>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x299F688 Offset: 0x299F688 VA: 0x299F688
	|-ReadOnlyCollection<SQLiteConnection.IndexedColumn>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x29A0658 Offset: 0x29A0658 VA: 0x29A0658
	|-ReadOnlyCollection<bool>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x29A1628 Offset: 0x29A1628 VA: 0x29A1628
	|-ReadOnlyCollection<byte>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x29A25F0 Offset: 0x29A25F0 VA: 0x29A25F0
	|-ReadOnlyCollection<char>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x29A35C8 Offset: 0x29A35C8 VA: 0x29A35C8
	|-ReadOnlyCollection<DictionaryEntry>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x29A45A8 Offset: 0x29A45A8 VA: 0x29A45A8
	|-ReadOnlyCollection<KeyValuePair<DateTime, object>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x29A5588 Offset: 0x29A5588 VA: 0x29A5588
	|-ReadOnlyCollection<KeyValuePair<short, object>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x29A6558 Offset: 0x29A6558 VA: 0x29A6558
	|-ReadOnlyCollection<KeyValuePair<int, byte>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x29A7530 Offset: 0x29A7530 VA: 0x29A7530
	|-ReadOnlyCollection<KeyValuePair<int, DateTime>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x29A8500 Offset: 0x29A8500 VA: 0x29A8500
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x29A94C8 Offset: 0x29A94C8 VA: 0x29A94C8
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x29AA4A0 Offset: 0x29AA4A0 VA: 0x29AA4A0
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x29AB470 Offset: 0x29AB470 VA: 0x29AB470
	|-ReadOnlyCollection<KeyValuePair<int, float>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x29AC448 Offset: 0x29AC448 VA: 0x29AC448
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x29AD428 Offset: 0x29AD428 VA: 0x29AD428
	|-ReadOnlyCollection<KeyValuePair<object, float>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x29AE3F8 Offset: 0x29AE3F8 VA: 0x29AE3F8
	|-ReadOnlyCollection<KeyValuePair<float, int>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x29AF3C0 Offset: 0x29AF3C0 VA: 0x29AF3C0
	|-ReadOnlyCollection<DateTime>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x29B0398 Offset: 0x29B0398 VA: 0x29B0398
	|-ReadOnlyCollection<DateTimeOffset>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x29B1378 Offset: 0x29B1378 VA: 0x29B1378
	|-ReadOnlyCollection<Decimal>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x29B2348 Offset: 0x29B2348 VA: 0x29B2348
	|-ReadOnlyCollection<double>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x29B3320 Offset: 0x29B3320 VA: 0x29B3320
	|-ReadOnlyCollection<ZipGenericExtraField>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x29B42F0 Offset: 0x29B42F0 VA: 0x29B42F0
	|-ReadOnlyCollection<short>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x29B52B8 Offset: 0x29B52B8 VA: 0x29B52B8
	|-ReadOnlyCollection<int>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x29147C0 Offset: 0x29147C0 VA: 0x29147C0
	|-ReadOnlyCollection<Int32Enum>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x2915788 Offset: 0x2915788 VA: 0x2915788
	|-ReadOnlyCollection<long>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x2916750 Offset: 0x2916750 VA: 0x2916750
	|-ReadOnlyCollection<IntPtr>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x2917728 Offset: 0x2917728 VA: 0x2917728
	|-ReadOnlyCollection<InterpretedFrameInfo>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x29186F8 Offset: 0x29186F8 VA: 0x29186F8
	|-ReadOnlyCollection<object>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x29196B0 Offset: 0x29196B0 VA: 0x29196B0
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x291A6C0 Offset: 0x291A6C0 VA: 0x291A6C0
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x291B690 Offset: 0x291B690 VA: 0x291B690
	|-ReadOnlyCollection<sbyte>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x291C658 Offset: 0x291C658 VA: 0x291C658
	|-ReadOnlyCollection<float>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x291D620 Offset: 0x291D620 VA: 0x291D620
	|-ReadOnlyCollection<TimeSpan>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x291E5E8 Offset: 0x291E5E8 VA: 0x291E5E8
	|-ReadOnlyCollection<ushort>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x291F5B0 Offset: 0x291F5B0 VA: 0x291F5B0
	|-ReadOnlyCollection<uint>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x2920578 Offset: 0x2920578 VA: 0x2920578
	|-ReadOnlyCollection<ulong>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x2921550 Offset: 0x2921550 VA: 0x2921550
	|-ReadOnlyCollection<ValueTuple<int, object>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x29225D4 Offset: 0x29225D4 VA: 0x29225D4
	|-ReadOnlyCollection<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x29235E4 Offset: 0x29235E4 VA: 0x29235E4
	|-ReadOnlyCollection<RangePositionInfo>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x29245C4 Offset: 0x29245C4 VA: 0x29245C4
	|-ReadOnlyCollection<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x2925648 Offset: 0x2925648 VA: 0x2925648
	|-ReadOnlyCollection<TexturePacker.SpriteData>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x2926718 Offset: 0x2926718 VA: 0x2926718
	|-ReadOnlyCollection<Settings.NotificationProfile>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x292772C Offset: 0x292772C VA: 0x292772C
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x2928704 Offset: 0x2928704 VA: 0x2928704
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x29296EC Offset: 0x29296EC VA: 0x29296EC
	|-ReadOnlyCollection<Color32>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x292A6F4 Offset: 0x292A6F4 VA: 0x292A6F4
	|-ReadOnlyCollection<Color>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x292B7A0 Offset: 0x292B7A0 VA: 0x292B7A0
	|-ReadOnlyCollection<RaycastResult>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x292C7D0 Offset: 0x292C7D0 VA: 0x292C7D0
	|-ReadOnlyCollection<RenderGraphMutableResource>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x292D7B4 Offset: 0x292D7B4 VA: 0x292D7B4
	|-ReadOnlyCollection<RenderGraphResource>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x292E830 Offset: 0x292E830 VA: 0x292E830
	|-ReadOnlyCollection<ContourVertex>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x292F8E4 Offset: 0x292F8E4 VA: 0x292F8E4
	|-ReadOnlyCollection<ShadowUtility.Edge>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x29308F8 Offset: 0x29308F8 VA: 0x29308F8
	|-ReadOnlyCollection<GradientAlphaKey>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x2931974 Offset: 0x2931974 VA: 0x2931974
	|-ReadOnlyCollection<GradientColorKey>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x2932A28 Offset: 0x2932A28 VA: 0x2932A28
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x2933A3C Offset: 0x2933A3C VA: 0x2933A3C
	|-ReadOnlyCollection<Playable>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x27C9CD0 Offset: 0x27C9CD0 VA: 0x27C9CD0
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x27CACF0 Offset: 0x27CACF0 VA: 0x27CACF0
	|-ReadOnlyCollection<Quaternion>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x27CBD8C Offset: 0x27CBD8C VA: 0x27CBD8C
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x27CCDB4 Offset: 0x27CCDB4 VA: 0x27CCDB4
	|-ReadOnlyCollection<ShaderTagId>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x27CDD8C Offset: 0x27CDD8C VA: 0x27CDD8C
	|-ReadOnlyCollection<GlyphRect>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x27CEE18 Offset: 0x27CEE18 VA: 0x27CEE18
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x27CFEDC Offset: 0x27CFEDC VA: 0x27CFEDC
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x27D0F90 Offset: 0x27D0F90 VA: 0x27D0F90
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x27D2044 Offset: 0x27D2044 VA: 0x27D2044
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x27D3074 Offset: 0x27D3074 VA: 0x27D3074
	|-ReadOnlyCollection<UICharInfo>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x27D4068 Offset: 0x27D4068 VA: 0x27D4068
	|-ReadOnlyCollection<UILineInfo>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x27D5104 Offset: 0x27D5104 VA: 0x27D5104
	|-ReadOnlyCollection<UIVertex>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x27D61C0 Offset: 0x27D61C0 VA: 0x27D61C0
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x27D71D0 Offset: 0x27D71D0 VA: 0x27D71D0
	|-ReadOnlyCollection<Vector2>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x27D81C8 Offset: 0x27D81C8 VA: 0x27D81C8
	|-ReadOnlyCollection<Vector3>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x27D91EC Offset: 0x27D91EC VA: 0x27D91EC
	|-ReadOnlyCollection<Vector4>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x27DA280 Offset: 0x27DA280 VA: 0x27DA280
	|-ReadOnlyCollection<paragraph>.System.Collections.Generic.IList<T>.Insert
	*/

	// RVA: -1 Offset: -1 Slot: 15
	private bool System.Collections.Generic.ICollection<T>.Remove(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2694BF4 Offset: 0x2694BF4 VA: 0x2694BF4
	|-ReadOnlyCollection<BidStackData>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x2695C08 Offset: 0x2695C08 VA: 0x2695C08
	|-ReadOnlyCollection<ButtonInfo>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x2696C8C Offset: 0x2696C8C VA: 0x2696C8C
	|-ReadOnlyCollection<CandleChartData.CandleValue>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x2697CA0 Offset: 0x2697CA0 VA: 0x2697CA0
	|-ReadOnlyCollection<DoubleVector2>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x2698CA0 Offset: 0x2698CA0 VA: 0x2698CA0
	|-ReadOnlyCollection<DoubleVector3>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x2699D50 Offset: 0x2699D50 VA: 0x2699D50
	|-ReadOnlyCollection<MixedSeriesGenericValue>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x269AD58 Offset: 0x269AD58 VA: 0x269AD58
	|-ReadOnlyCollection<ChosenLeague.ClubValue>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x269BD30 Offset: 0x269BD30 VA: 0x269BD30
	|-ReadOnlyCollection<CameraState.CustomBlendable>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x269CD00 Offset: 0x269CD00 VA: 0x269CD00
	|-ReadOnlyCollection<CinemachineClearShot.Pair>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x269DCC8 Offset: 0x269DCC8 VA: 0x269DCC8
	|-ReadOnlyCollection<CinemachineStateDrivenCamera.HashPair>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x269ECA8 Offset: 0x269ECA8 VA: 0x269ECA8
	|-ReadOnlyCollection<CupTeamsInfo>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x269FD48 Offset: 0x269FD48 VA: 0x269FD48
	|-ReadOnlyCollection<GifImageDesc>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x26A0D4C Offset: 0x26A0D4C VA: 0x26A0D4C
	|-ReadOnlyCollection<LeagueWeekNumInfo>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x29963D4 Offset: 0x29963D4 VA: 0x29963D4
	|-ReadOnlyCollection<JsonPosition>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x29973E4 Offset: 0x29973E4 VA: 0x29973E4
	|-ReadOnlyCollection<StructMultiKey<object, object>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x2998468 Offset: 0x2998468 VA: 0x2998468
	|-ReadOnlyCollection<BIHNode>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x299951C Offset: 0x299951C VA: 0x299951C
	|-ReadOnlyCollection<DFNode>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x299A520 Offset: 0x299A520 VA: 0x299A520
	|-ReadOnlyCollection<HalfEdgeMesh.Face>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x299B59C Offset: 0x299B59C VA: 0x299B59C
	|-ReadOnlyCollection<HalfEdgeMesh.HalfEdge>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x299C650 Offset: 0x299C650 VA: 0x299C650
	|-ReadOnlyCollection<HalfEdgeMesh.Vertex>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x299D660 Offset: 0x299D660 VA: 0x299D660
	|-ReadOnlyCollection<StructuralConstraint>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x299E6A4 Offset: 0x299E6A4 VA: 0x299E6A4
	|-ReadOnlyCollection<PlayerConcernDebug.ClubConcernCount>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x299F694 Offset: 0x299F694 VA: 0x299F694
	|-ReadOnlyCollection<SQLiteConnection.IndexedColumn>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x29A0664 Offset: 0x29A0664 VA: 0x29A0664
	|-ReadOnlyCollection<bool>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x29A1634 Offset: 0x29A1634 VA: 0x29A1634
	|-ReadOnlyCollection<byte>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x29A25FC Offset: 0x29A25FC VA: 0x29A25FC
	|-ReadOnlyCollection<char>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x29A35D4 Offset: 0x29A35D4 VA: 0x29A35D4
	|-ReadOnlyCollection<DictionaryEntry>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x29A45B4 Offset: 0x29A45B4 VA: 0x29A45B4
	|-ReadOnlyCollection<KeyValuePair<DateTime, object>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x29A5594 Offset: 0x29A5594 VA: 0x29A5594
	|-ReadOnlyCollection<KeyValuePair<short, object>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x29A6564 Offset: 0x29A6564 VA: 0x29A6564
	|-ReadOnlyCollection<KeyValuePair<int, byte>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x29A753C Offset: 0x29A753C VA: 0x29A753C
	|-ReadOnlyCollection<KeyValuePair<int, DateTime>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x29A850C Offset: 0x29A850C VA: 0x29A850C
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x29A94D4 Offset: 0x29A94D4 VA: 0x29A94D4
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x29AA4AC Offset: 0x29AA4AC VA: 0x29AA4AC
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x29AB47C Offset: 0x29AB47C VA: 0x29AB47C
	|-ReadOnlyCollection<KeyValuePair<int, float>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x29AC454 Offset: 0x29AC454 VA: 0x29AC454
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x29AD434 Offset: 0x29AD434 VA: 0x29AD434
	|-ReadOnlyCollection<KeyValuePair<object, float>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x29AE404 Offset: 0x29AE404 VA: 0x29AE404
	|-ReadOnlyCollection<KeyValuePair<float, int>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x29AF3CC Offset: 0x29AF3CC VA: 0x29AF3CC
	|-ReadOnlyCollection<DateTime>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x29B03A4 Offset: 0x29B03A4 VA: 0x29B03A4
	|-ReadOnlyCollection<DateTimeOffset>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x29B1384 Offset: 0x29B1384 VA: 0x29B1384
	|-ReadOnlyCollection<Decimal>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x29B2354 Offset: 0x29B2354 VA: 0x29B2354
	|-ReadOnlyCollection<double>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x29B332C Offset: 0x29B332C VA: 0x29B332C
	|-ReadOnlyCollection<ZipGenericExtraField>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x29B42FC Offset: 0x29B42FC VA: 0x29B42FC
	|-ReadOnlyCollection<short>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x29B52C4 Offset: 0x29B52C4 VA: 0x29B52C4
	|-ReadOnlyCollection<int>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x29147CC Offset: 0x29147CC VA: 0x29147CC
	|-ReadOnlyCollection<Int32Enum>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x2915794 Offset: 0x2915794 VA: 0x2915794
	|-ReadOnlyCollection<long>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x291675C Offset: 0x291675C VA: 0x291675C
	|-ReadOnlyCollection<IntPtr>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x2917734 Offset: 0x2917734 VA: 0x2917734
	|-ReadOnlyCollection<InterpretedFrameInfo>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x2918704 Offset: 0x2918704 VA: 0x2918704
	|-ReadOnlyCollection<object>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x29196BC Offset: 0x29196BC VA: 0x29196BC
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x291A6CC Offset: 0x291A6CC VA: 0x291A6CC
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x291B69C Offset: 0x291B69C VA: 0x291B69C
	|-ReadOnlyCollection<sbyte>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x291C664 Offset: 0x291C664 VA: 0x291C664
	|-ReadOnlyCollection<float>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x291D62C Offset: 0x291D62C VA: 0x291D62C
	|-ReadOnlyCollection<TimeSpan>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x291E5F4 Offset: 0x291E5F4 VA: 0x291E5F4
	|-ReadOnlyCollection<ushort>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x291F5BC Offset: 0x291F5BC VA: 0x291F5BC
	|-ReadOnlyCollection<uint>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x2920584 Offset: 0x2920584 VA: 0x2920584
	|-ReadOnlyCollection<ulong>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x292155C Offset: 0x292155C VA: 0x292155C
	|-ReadOnlyCollection<ValueTuple<int, object>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x29225E0 Offset: 0x29225E0 VA: 0x29225E0
	|-ReadOnlyCollection<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x29235F0 Offset: 0x29235F0 VA: 0x29235F0
	|-ReadOnlyCollection<RangePositionInfo>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x29245D0 Offset: 0x29245D0 VA: 0x29245D0
	|-ReadOnlyCollection<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x2925654 Offset: 0x2925654 VA: 0x2925654
	|-ReadOnlyCollection<TexturePacker.SpriteData>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x2926724 Offset: 0x2926724 VA: 0x2926724
	|-ReadOnlyCollection<Settings.NotificationProfile>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x2927738 Offset: 0x2927738 VA: 0x2927738
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x2928710 Offset: 0x2928710 VA: 0x2928710
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x29296F8 Offset: 0x29296F8 VA: 0x29296F8
	|-ReadOnlyCollection<Color32>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x292A700 Offset: 0x292A700 VA: 0x292A700
	|-ReadOnlyCollection<Color>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x292B7AC Offset: 0x292B7AC VA: 0x292B7AC
	|-ReadOnlyCollection<RaycastResult>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x292C7DC Offset: 0x292C7DC VA: 0x292C7DC
	|-ReadOnlyCollection<RenderGraphMutableResource>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x292D7C0 Offset: 0x292D7C0 VA: 0x292D7C0
	|-ReadOnlyCollection<RenderGraphResource>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x292E83C Offset: 0x292E83C VA: 0x292E83C
	|-ReadOnlyCollection<ContourVertex>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x292F8F0 Offset: 0x292F8F0 VA: 0x292F8F0
	|-ReadOnlyCollection<ShadowUtility.Edge>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x2930904 Offset: 0x2930904 VA: 0x2930904
	|-ReadOnlyCollection<GradientAlphaKey>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x2931980 Offset: 0x2931980 VA: 0x2931980
	|-ReadOnlyCollection<GradientColorKey>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x2932A34 Offset: 0x2932A34 VA: 0x2932A34
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x2933A48 Offset: 0x2933A48 VA: 0x2933A48
	|-ReadOnlyCollection<Playable>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x27C9CDC Offset: 0x27C9CDC VA: 0x27C9CDC
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x27CACFC Offset: 0x27CACFC VA: 0x27CACFC
	|-ReadOnlyCollection<Quaternion>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x27CBD98 Offset: 0x27CBD98 VA: 0x27CBD98
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x27CCDC0 Offset: 0x27CCDC0 VA: 0x27CCDC0
	|-ReadOnlyCollection<ShaderTagId>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x27CDD98 Offset: 0x27CDD98 VA: 0x27CDD98
	|-ReadOnlyCollection<GlyphRect>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x27CEE24 Offset: 0x27CEE24 VA: 0x27CEE24
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x27CFEE8 Offset: 0x27CFEE8 VA: 0x27CFEE8
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x27D0F9C Offset: 0x27D0F9C VA: 0x27D0F9C
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x27D2050 Offset: 0x27D2050 VA: 0x27D2050
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x27D3080 Offset: 0x27D3080 VA: 0x27D3080
	|-ReadOnlyCollection<UICharInfo>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x27D4074 Offset: 0x27D4074 VA: 0x27D4074
	|-ReadOnlyCollection<UILineInfo>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x27D5110 Offset: 0x27D5110 VA: 0x27D5110
	|-ReadOnlyCollection<UIVertex>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x27D61CC Offset: 0x27D61CC VA: 0x27D61CC
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x27D71DC Offset: 0x27D71DC VA: 0x27D71DC
	|-ReadOnlyCollection<Vector2>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x27D81D4 Offset: 0x27D81D4 VA: 0x27D81D4
	|-ReadOnlyCollection<Vector3>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x27D91F8 Offset: 0x27D91F8 VA: 0x27D91F8
	|-ReadOnlyCollection<Vector4>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x27DA28C Offset: 0x27DA28C VA: 0x27DA28C
	|-ReadOnlyCollection<paragraph>.System.Collections.Generic.ICollection<T>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.Generic.IList<T>.RemoveAt(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2694C14 Offset: 0x2694C14 VA: 0x2694C14
	|-ReadOnlyCollection<BidStackData>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x2695C28 Offset: 0x2695C28 VA: 0x2695C28
	|-ReadOnlyCollection<ButtonInfo>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x2696CAC Offset: 0x2696CAC VA: 0x2696CAC
	|-ReadOnlyCollection<CandleChartData.CandleValue>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x2697CC0 Offset: 0x2697CC0 VA: 0x2697CC0
	|-ReadOnlyCollection<DoubleVector2>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x2698CC0 Offset: 0x2698CC0 VA: 0x2698CC0
	|-ReadOnlyCollection<DoubleVector3>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x2699D70 Offset: 0x2699D70 VA: 0x2699D70
	|-ReadOnlyCollection<MixedSeriesGenericValue>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x269AD78 Offset: 0x269AD78 VA: 0x269AD78
	|-ReadOnlyCollection<ChosenLeague.ClubValue>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x269BD50 Offset: 0x269BD50 VA: 0x269BD50
	|-ReadOnlyCollection<CameraState.CustomBlendable>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x269CD20 Offset: 0x269CD20 VA: 0x269CD20
	|-ReadOnlyCollection<CinemachineClearShot.Pair>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x269DCE8 Offset: 0x269DCE8 VA: 0x269DCE8
	|-ReadOnlyCollection<CinemachineStateDrivenCamera.HashPair>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x269ECC8 Offset: 0x269ECC8 VA: 0x269ECC8
	|-ReadOnlyCollection<CupTeamsInfo>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x269FD68 Offset: 0x269FD68 VA: 0x269FD68
	|-ReadOnlyCollection<GifImageDesc>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x26A0D6C Offset: 0x26A0D6C VA: 0x26A0D6C
	|-ReadOnlyCollection<LeagueWeekNumInfo>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x29963F4 Offset: 0x29963F4 VA: 0x29963F4
	|-ReadOnlyCollection<JsonPosition>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x2997404 Offset: 0x2997404 VA: 0x2997404
	|-ReadOnlyCollection<StructMultiKey<object, object>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x2998488 Offset: 0x2998488 VA: 0x2998488
	|-ReadOnlyCollection<BIHNode>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x299953C Offset: 0x299953C VA: 0x299953C
	|-ReadOnlyCollection<DFNode>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x299A540 Offset: 0x299A540 VA: 0x299A540
	|-ReadOnlyCollection<HalfEdgeMesh.Face>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x299B5BC Offset: 0x299B5BC VA: 0x299B5BC
	|-ReadOnlyCollection<HalfEdgeMesh.HalfEdge>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x299C670 Offset: 0x299C670 VA: 0x299C670
	|-ReadOnlyCollection<HalfEdgeMesh.Vertex>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x299D680 Offset: 0x299D680 VA: 0x299D680
	|-ReadOnlyCollection<StructuralConstraint>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x299E6C4 Offset: 0x299E6C4 VA: 0x299E6C4
	|-ReadOnlyCollection<PlayerConcernDebug.ClubConcernCount>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x299F6B4 Offset: 0x299F6B4 VA: 0x299F6B4
	|-ReadOnlyCollection<SQLiteConnection.IndexedColumn>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x29A0684 Offset: 0x29A0684 VA: 0x29A0684
	|-ReadOnlyCollection<bool>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x29A1654 Offset: 0x29A1654 VA: 0x29A1654
	|-ReadOnlyCollection<byte>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x29A261C Offset: 0x29A261C VA: 0x29A261C
	|-ReadOnlyCollection<char>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x29A35F4 Offset: 0x29A35F4 VA: 0x29A35F4
	|-ReadOnlyCollection<DictionaryEntry>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x29A45D4 Offset: 0x29A45D4 VA: 0x29A45D4
	|-ReadOnlyCollection<KeyValuePair<DateTime, object>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x29A55B4 Offset: 0x29A55B4 VA: 0x29A55B4
	|-ReadOnlyCollection<KeyValuePair<short, object>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x29A6584 Offset: 0x29A6584 VA: 0x29A6584
	|-ReadOnlyCollection<KeyValuePair<int, byte>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x29A755C Offset: 0x29A755C VA: 0x29A755C
	|-ReadOnlyCollection<KeyValuePair<int, DateTime>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x29A852C Offset: 0x29A852C VA: 0x29A852C
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x29A94F4 Offset: 0x29A94F4 VA: 0x29A94F4
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x29AA4CC Offset: 0x29AA4CC VA: 0x29AA4CC
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x29AB49C Offset: 0x29AB49C VA: 0x29AB49C
	|-ReadOnlyCollection<KeyValuePair<int, float>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x29AC474 Offset: 0x29AC474 VA: 0x29AC474
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x29AD454 Offset: 0x29AD454 VA: 0x29AD454
	|-ReadOnlyCollection<KeyValuePair<object, float>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x29AE424 Offset: 0x29AE424 VA: 0x29AE424
	|-ReadOnlyCollection<KeyValuePair<float, int>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x29AF3EC Offset: 0x29AF3EC VA: 0x29AF3EC
	|-ReadOnlyCollection<DateTime>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x29B03C4 Offset: 0x29B03C4 VA: 0x29B03C4
	|-ReadOnlyCollection<DateTimeOffset>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x29B13A4 Offset: 0x29B13A4 VA: 0x29B13A4
	|-ReadOnlyCollection<Decimal>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x29B2374 Offset: 0x29B2374 VA: 0x29B2374
	|-ReadOnlyCollection<double>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x29B334C Offset: 0x29B334C VA: 0x29B334C
	|-ReadOnlyCollection<ZipGenericExtraField>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x29B431C Offset: 0x29B431C VA: 0x29B431C
	|-ReadOnlyCollection<short>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x29B52E4 Offset: 0x29B52E4 VA: 0x29B52E4
	|-ReadOnlyCollection<int>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x29147EC Offset: 0x29147EC VA: 0x29147EC
	|-ReadOnlyCollection<Int32Enum>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x29157B4 Offset: 0x29157B4 VA: 0x29157B4
	|-ReadOnlyCollection<long>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x291677C Offset: 0x291677C VA: 0x291677C
	|-ReadOnlyCollection<IntPtr>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x2917754 Offset: 0x2917754 VA: 0x2917754
	|-ReadOnlyCollection<InterpretedFrameInfo>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x2918724 Offset: 0x2918724 VA: 0x2918724
	|-ReadOnlyCollection<object>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x29196DC Offset: 0x29196DC VA: 0x29196DC
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x291A6EC Offset: 0x291A6EC VA: 0x291A6EC
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x291B6BC Offset: 0x291B6BC VA: 0x291B6BC
	|-ReadOnlyCollection<sbyte>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x291C684 Offset: 0x291C684 VA: 0x291C684
	|-ReadOnlyCollection<float>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x291D64C Offset: 0x291D64C VA: 0x291D64C
	|-ReadOnlyCollection<TimeSpan>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x291E614 Offset: 0x291E614 VA: 0x291E614
	|-ReadOnlyCollection<ushort>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x291F5DC Offset: 0x291F5DC VA: 0x291F5DC
	|-ReadOnlyCollection<uint>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x29205A4 Offset: 0x29205A4 VA: 0x29205A4
	|-ReadOnlyCollection<ulong>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x292157C Offset: 0x292157C VA: 0x292157C
	|-ReadOnlyCollection<ValueTuple<int, object>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x2922600 Offset: 0x2922600 VA: 0x2922600
	|-ReadOnlyCollection<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x2923610 Offset: 0x2923610 VA: 0x2923610
	|-ReadOnlyCollection<RangePositionInfo>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x29245F0 Offset: 0x29245F0 VA: 0x29245F0
	|-ReadOnlyCollection<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x2925674 Offset: 0x2925674 VA: 0x2925674
	|-ReadOnlyCollection<TexturePacker.SpriteData>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x2926744 Offset: 0x2926744 VA: 0x2926744
	|-ReadOnlyCollection<Settings.NotificationProfile>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x2927758 Offset: 0x2927758 VA: 0x2927758
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x2928730 Offset: 0x2928730 VA: 0x2928730
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x2929718 Offset: 0x2929718 VA: 0x2929718
	|-ReadOnlyCollection<Color32>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x292A720 Offset: 0x292A720 VA: 0x292A720
	|-ReadOnlyCollection<Color>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x292B7CC Offset: 0x292B7CC VA: 0x292B7CC
	|-ReadOnlyCollection<RaycastResult>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x292C7FC Offset: 0x292C7FC VA: 0x292C7FC
	|-ReadOnlyCollection<RenderGraphMutableResource>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x292D7E0 Offset: 0x292D7E0 VA: 0x292D7E0
	|-ReadOnlyCollection<RenderGraphResource>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x292E85C Offset: 0x292E85C VA: 0x292E85C
	|-ReadOnlyCollection<ContourVertex>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x292F910 Offset: 0x292F910 VA: 0x292F910
	|-ReadOnlyCollection<ShadowUtility.Edge>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x2930924 Offset: 0x2930924 VA: 0x2930924
	|-ReadOnlyCollection<GradientAlphaKey>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x29319A0 Offset: 0x29319A0 VA: 0x29319A0
	|-ReadOnlyCollection<GradientColorKey>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x2932A54 Offset: 0x2932A54 VA: 0x2932A54
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x2933A68 Offset: 0x2933A68 VA: 0x2933A68
	|-ReadOnlyCollection<Playable>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x27C9CFC Offset: 0x27C9CFC VA: 0x27C9CFC
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x27CAD1C Offset: 0x27CAD1C VA: 0x27CAD1C
	|-ReadOnlyCollection<Quaternion>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x27CBDB8 Offset: 0x27CBDB8 VA: 0x27CBDB8
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x27CCDE0 Offset: 0x27CCDE0 VA: 0x27CCDE0
	|-ReadOnlyCollection<ShaderTagId>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x27CDDB8 Offset: 0x27CDDB8 VA: 0x27CDDB8
	|-ReadOnlyCollection<GlyphRect>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x27CEE44 Offset: 0x27CEE44 VA: 0x27CEE44
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x27CFF08 Offset: 0x27CFF08 VA: 0x27CFF08
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x27D0FBC Offset: 0x27D0FBC VA: 0x27D0FBC
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x27D2070 Offset: 0x27D2070 VA: 0x27D2070
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x27D30A0 Offset: 0x27D30A0 VA: 0x27D30A0
	|-ReadOnlyCollection<UICharInfo>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x27D4094 Offset: 0x27D4094 VA: 0x27D4094
	|-ReadOnlyCollection<UILineInfo>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x27D5130 Offset: 0x27D5130 VA: 0x27D5130
	|-ReadOnlyCollection<UIVertex>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x27D61EC Offset: 0x27D61EC VA: 0x27D61EC
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x27D71FC Offset: 0x27D71FC VA: 0x27D71FC
	|-ReadOnlyCollection<Vector2>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x27D81F4 Offset: 0x27D81F4 VA: 0x27D81F4
	|-ReadOnlyCollection<Vector3>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x27D9218 Offset: 0x27D9218 VA: 0x27D9218
	|-ReadOnlyCollection<Vector4>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x27DA2AC Offset: 0x27DA2AC VA: 0x27DA2AC
	|-ReadOnlyCollection<paragraph>.System.Collections.Generic.IList<T>.RemoveAt
	*/

	// RVA: -1 Offset: -1 Slot: 17
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2694C20 Offset: 0x2694C20 VA: 0x2694C20
	|-ReadOnlyCollection<BidStackData>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2695C34 Offset: 0x2695C34 VA: 0x2695C34
	|-ReadOnlyCollection<ButtonInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2696CB8 Offset: 0x2696CB8 VA: 0x2696CB8
	|-ReadOnlyCollection<CandleChartData.CandleValue>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2697CCC Offset: 0x2697CCC VA: 0x2697CCC
	|-ReadOnlyCollection<DoubleVector2>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2698CCC Offset: 0x2698CCC VA: 0x2698CCC
	|-ReadOnlyCollection<DoubleVector3>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2699D7C Offset: 0x2699D7C VA: 0x2699D7C
	|-ReadOnlyCollection<MixedSeriesGenericValue>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x269AD84 Offset: 0x269AD84 VA: 0x269AD84
	|-ReadOnlyCollection<ChosenLeague.ClubValue>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x269BD5C Offset: 0x269BD5C VA: 0x269BD5C
	|-ReadOnlyCollection<CameraState.CustomBlendable>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x269CD2C Offset: 0x269CD2C VA: 0x269CD2C
	|-ReadOnlyCollection<CinemachineClearShot.Pair>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x269DCF4 Offset: 0x269DCF4 VA: 0x269DCF4
	|-ReadOnlyCollection<CinemachineStateDrivenCamera.HashPair>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x269ECD4 Offset: 0x269ECD4 VA: 0x269ECD4
	|-ReadOnlyCollection<CupTeamsInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x269FD74 Offset: 0x269FD74 VA: 0x269FD74
	|-ReadOnlyCollection<GifImageDesc>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x26A0D78 Offset: 0x26A0D78 VA: 0x26A0D78
	|-ReadOnlyCollection<LeagueWeekNumInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2996400 Offset: 0x2996400 VA: 0x2996400
	|-ReadOnlyCollection<JsonPosition>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2997410 Offset: 0x2997410 VA: 0x2997410
	|-ReadOnlyCollection<StructMultiKey<object, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2998494 Offset: 0x2998494 VA: 0x2998494
	|-ReadOnlyCollection<BIHNode>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2999548 Offset: 0x2999548 VA: 0x2999548
	|-ReadOnlyCollection<DFNode>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x299A54C Offset: 0x299A54C VA: 0x299A54C
	|-ReadOnlyCollection<HalfEdgeMesh.Face>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x299B5C8 Offset: 0x299B5C8 VA: 0x299B5C8
	|-ReadOnlyCollection<HalfEdgeMesh.HalfEdge>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x299C67C Offset: 0x299C67C VA: 0x299C67C
	|-ReadOnlyCollection<HalfEdgeMesh.Vertex>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x299D68C Offset: 0x299D68C VA: 0x299D68C
	|-ReadOnlyCollection<StructuralConstraint>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x299E6D0 Offset: 0x299E6D0 VA: 0x299E6D0
	|-ReadOnlyCollection<PlayerConcernDebug.ClubConcernCount>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x299F6C0 Offset: 0x299F6C0 VA: 0x299F6C0
	|-ReadOnlyCollection<SQLiteConnection.IndexedColumn>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29A0690 Offset: 0x29A0690 VA: 0x29A0690
	|-ReadOnlyCollection<bool>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29A1660 Offset: 0x29A1660 VA: 0x29A1660
	|-ReadOnlyCollection<byte>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29A2628 Offset: 0x29A2628 VA: 0x29A2628
	|-ReadOnlyCollection<char>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29A3600 Offset: 0x29A3600 VA: 0x29A3600
	|-ReadOnlyCollection<DictionaryEntry>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29A45E0 Offset: 0x29A45E0 VA: 0x29A45E0
	|-ReadOnlyCollection<KeyValuePair<DateTime, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29A55C0 Offset: 0x29A55C0 VA: 0x29A55C0
	|-ReadOnlyCollection<KeyValuePair<short, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29A6590 Offset: 0x29A6590 VA: 0x29A6590
	|-ReadOnlyCollection<KeyValuePair<int, byte>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29A7568 Offset: 0x29A7568 VA: 0x29A7568
	|-ReadOnlyCollection<KeyValuePair<int, DateTime>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29A8538 Offset: 0x29A8538 VA: 0x29A8538
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29A9500 Offset: 0x29A9500 VA: 0x29A9500
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29AA4D8 Offset: 0x29AA4D8 VA: 0x29AA4D8
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29AB4A8 Offset: 0x29AB4A8 VA: 0x29AB4A8
	|-ReadOnlyCollection<KeyValuePair<int, float>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29AC480 Offset: 0x29AC480 VA: 0x29AC480
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29AD460 Offset: 0x29AD460 VA: 0x29AD460
	|-ReadOnlyCollection<KeyValuePair<object, float>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29AE430 Offset: 0x29AE430 VA: 0x29AE430
	|-ReadOnlyCollection<KeyValuePair<float, int>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29AF3F8 Offset: 0x29AF3F8 VA: 0x29AF3F8
	|-ReadOnlyCollection<DateTime>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29B03D0 Offset: 0x29B03D0 VA: 0x29B03D0
	|-ReadOnlyCollection<DateTimeOffset>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29B13B0 Offset: 0x29B13B0 VA: 0x29B13B0
	|-ReadOnlyCollection<Decimal>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29B2380 Offset: 0x29B2380 VA: 0x29B2380
	|-ReadOnlyCollection<double>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29B3358 Offset: 0x29B3358 VA: 0x29B3358
	|-ReadOnlyCollection<ZipGenericExtraField>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29B4328 Offset: 0x29B4328 VA: 0x29B4328
	|-ReadOnlyCollection<short>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29B52F0 Offset: 0x29B52F0 VA: 0x29B52F0
	|-ReadOnlyCollection<int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29147F8 Offset: 0x29147F8 VA: 0x29147F8
	|-ReadOnlyCollection<Int32Enum>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29157C0 Offset: 0x29157C0 VA: 0x29157C0
	|-ReadOnlyCollection<long>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2916788 Offset: 0x2916788 VA: 0x2916788
	|-ReadOnlyCollection<IntPtr>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2917760 Offset: 0x2917760 VA: 0x2917760
	|-ReadOnlyCollection<InterpretedFrameInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2918730 Offset: 0x2918730 VA: 0x2918730
	|-ReadOnlyCollection<object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29196E8 Offset: 0x29196E8 VA: 0x29196E8
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x291A6F8 Offset: 0x291A6F8 VA: 0x291A6F8
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x291B6C8 Offset: 0x291B6C8 VA: 0x291B6C8
	|-ReadOnlyCollection<sbyte>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x291C690 Offset: 0x291C690 VA: 0x291C690
	|-ReadOnlyCollection<float>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x291D658 Offset: 0x291D658 VA: 0x291D658
	|-ReadOnlyCollection<TimeSpan>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x291E620 Offset: 0x291E620 VA: 0x291E620
	|-ReadOnlyCollection<ushort>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x291F5E8 Offset: 0x291F5E8 VA: 0x291F5E8
	|-ReadOnlyCollection<uint>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29205B0 Offset: 0x29205B0 VA: 0x29205B0
	|-ReadOnlyCollection<ulong>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2921588 Offset: 0x2921588 VA: 0x2921588
	|-ReadOnlyCollection<ValueTuple<int, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x292260C Offset: 0x292260C VA: 0x292260C
	|-ReadOnlyCollection<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x292361C Offset: 0x292361C VA: 0x292361C
	|-ReadOnlyCollection<RangePositionInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29245FC Offset: 0x29245FC VA: 0x29245FC
	|-ReadOnlyCollection<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2925680 Offset: 0x2925680 VA: 0x2925680
	|-ReadOnlyCollection<TexturePacker.SpriteData>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2926750 Offset: 0x2926750 VA: 0x2926750
	|-ReadOnlyCollection<Settings.NotificationProfile>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2927764 Offset: 0x2927764 VA: 0x2927764
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x292873C Offset: 0x292873C VA: 0x292873C
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2929724 Offset: 0x2929724 VA: 0x2929724
	|-ReadOnlyCollection<Color32>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x292A72C Offset: 0x292A72C VA: 0x292A72C
	|-ReadOnlyCollection<Color>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x292B7D8 Offset: 0x292B7D8 VA: 0x292B7D8
	|-ReadOnlyCollection<RaycastResult>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x292C808 Offset: 0x292C808 VA: 0x292C808
	|-ReadOnlyCollection<RenderGraphMutableResource>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x292D7EC Offset: 0x292D7EC VA: 0x292D7EC
	|-ReadOnlyCollection<RenderGraphResource>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x292E868 Offset: 0x292E868 VA: 0x292E868
	|-ReadOnlyCollection<ContourVertex>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x292F91C Offset: 0x292F91C VA: 0x292F91C
	|-ReadOnlyCollection<ShadowUtility.Edge>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2930930 Offset: 0x2930930 VA: 0x2930930
	|-ReadOnlyCollection<GradientAlphaKey>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29319AC Offset: 0x29319AC VA: 0x29319AC
	|-ReadOnlyCollection<GradientColorKey>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2932A60 Offset: 0x2932A60 VA: 0x2932A60
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2933A74 Offset: 0x2933A74 VA: 0x2933A74
	|-ReadOnlyCollection<Playable>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x27C9D08 Offset: 0x27C9D08 VA: 0x27C9D08
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x27CAD28 Offset: 0x27CAD28 VA: 0x27CAD28
	|-ReadOnlyCollection<Quaternion>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x27CBDC4 Offset: 0x27CBDC4 VA: 0x27CBDC4
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x27CCDEC Offset: 0x27CCDEC VA: 0x27CCDEC
	|-ReadOnlyCollection<ShaderTagId>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x27CDDC4 Offset: 0x27CDDC4 VA: 0x27CDDC4
	|-ReadOnlyCollection<GlyphRect>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x27CEE50 Offset: 0x27CEE50 VA: 0x27CEE50
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x27CFF14 Offset: 0x27CFF14 VA: 0x27CFF14
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x27D0FC8 Offset: 0x27D0FC8 VA: 0x27D0FC8
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x27D207C Offset: 0x27D207C VA: 0x27D207C
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x27D30AC Offset: 0x27D30AC VA: 0x27D30AC
	|-ReadOnlyCollection<UICharInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x27D40A0 Offset: 0x27D40A0 VA: 0x27D40A0
	|-ReadOnlyCollection<UILineInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x27D513C Offset: 0x27D513C VA: 0x27D513C
	|-ReadOnlyCollection<UIVertex>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x27D61F8 Offset: 0x27D61F8 VA: 0x27D61F8
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x27D7208 Offset: 0x27D7208 VA: 0x27D7208
	|-ReadOnlyCollection<Vector2>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x27D8200 Offset: 0x27D8200 VA: 0x27D8200
	|-ReadOnlyCollection<Vector3>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x27D9224 Offset: 0x27D9224 VA: 0x27D9224
	|-ReadOnlyCollection<Vector4>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x27DA2B8 Offset: 0x27DA2B8 VA: 0x27DA2B8
	|-ReadOnlyCollection<paragraph>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 31
	private object System.Collections.ICollection.get_SyncRoot() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2694CD0 Offset: 0x2694CD0 VA: 0x2694CD0
	|-ReadOnlyCollection<BidStackData>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2695CE4 Offset: 0x2695CE4 VA: 0x2695CE4
	|-ReadOnlyCollection<ButtonInfo>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2696D68 Offset: 0x2696D68 VA: 0x2696D68
	|-ReadOnlyCollection<CandleChartData.CandleValue>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2697D7C Offset: 0x2697D7C VA: 0x2697D7C
	|-ReadOnlyCollection<DoubleVector2>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2698D7C Offset: 0x2698D7C VA: 0x2698D7C
	|-ReadOnlyCollection<DoubleVector3>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2699E2C Offset: 0x2699E2C VA: 0x2699E2C
	|-ReadOnlyCollection<MixedSeriesGenericValue>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x269AE34 Offset: 0x269AE34 VA: 0x269AE34
	|-ReadOnlyCollection<ChosenLeague.ClubValue>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x269BE0C Offset: 0x269BE0C VA: 0x269BE0C
	|-ReadOnlyCollection<CameraState.CustomBlendable>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x269CDDC Offset: 0x269CDDC VA: 0x269CDDC
	|-ReadOnlyCollection<CinemachineClearShot.Pair>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x269DDA4 Offset: 0x269DDA4 VA: 0x269DDA4
	|-ReadOnlyCollection<CinemachineStateDrivenCamera.HashPair>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x269ED84 Offset: 0x269ED84 VA: 0x269ED84
	|-ReadOnlyCollection<CupTeamsInfo>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x269FE24 Offset: 0x269FE24 VA: 0x269FE24
	|-ReadOnlyCollection<GifImageDesc>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x26A0E28 Offset: 0x26A0E28 VA: 0x26A0E28
	|-ReadOnlyCollection<LeagueWeekNumInfo>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29964B0 Offset: 0x29964B0 VA: 0x29964B0
	|-ReadOnlyCollection<JsonPosition>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29974C0 Offset: 0x29974C0 VA: 0x29974C0
	|-ReadOnlyCollection<StructMultiKey<object, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2998544 Offset: 0x2998544 VA: 0x2998544
	|-ReadOnlyCollection<BIHNode>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29995F8 Offset: 0x29995F8 VA: 0x29995F8
	|-ReadOnlyCollection<DFNode>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x299A5FC Offset: 0x299A5FC VA: 0x299A5FC
	|-ReadOnlyCollection<HalfEdgeMesh.Face>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x299B678 Offset: 0x299B678 VA: 0x299B678
	|-ReadOnlyCollection<HalfEdgeMesh.HalfEdge>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x299C72C Offset: 0x299C72C VA: 0x299C72C
	|-ReadOnlyCollection<HalfEdgeMesh.Vertex>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x299D73C Offset: 0x299D73C VA: 0x299D73C
	|-ReadOnlyCollection<StructuralConstraint>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x299E780 Offset: 0x299E780 VA: 0x299E780
	|-ReadOnlyCollection<PlayerConcernDebug.ClubConcernCount>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x299F770 Offset: 0x299F770 VA: 0x299F770
	|-ReadOnlyCollection<SQLiteConnection.IndexedColumn>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29A0740 Offset: 0x29A0740 VA: 0x29A0740
	|-ReadOnlyCollection<bool>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29A1710 Offset: 0x29A1710 VA: 0x29A1710
	|-ReadOnlyCollection<byte>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29A26D8 Offset: 0x29A26D8 VA: 0x29A26D8
	|-ReadOnlyCollection<char>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29A36B0 Offset: 0x29A36B0 VA: 0x29A36B0
	|-ReadOnlyCollection<DictionaryEntry>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29A4690 Offset: 0x29A4690 VA: 0x29A4690
	|-ReadOnlyCollection<KeyValuePair<DateTime, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29A5670 Offset: 0x29A5670 VA: 0x29A5670
	|-ReadOnlyCollection<KeyValuePair<short, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29A6640 Offset: 0x29A6640 VA: 0x29A6640
	|-ReadOnlyCollection<KeyValuePair<int, byte>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29A7618 Offset: 0x29A7618 VA: 0x29A7618
	|-ReadOnlyCollection<KeyValuePair<int, DateTime>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29A85E8 Offset: 0x29A85E8 VA: 0x29A85E8
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29A95B0 Offset: 0x29A95B0 VA: 0x29A95B0
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29AA588 Offset: 0x29AA588 VA: 0x29AA588
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29AB558 Offset: 0x29AB558 VA: 0x29AB558
	|-ReadOnlyCollection<KeyValuePair<int, float>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29AC530 Offset: 0x29AC530 VA: 0x29AC530
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29AD510 Offset: 0x29AD510 VA: 0x29AD510
	|-ReadOnlyCollection<KeyValuePair<object, float>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29AE4E0 Offset: 0x29AE4E0 VA: 0x29AE4E0
	|-ReadOnlyCollection<KeyValuePair<float, int>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29AF4A8 Offset: 0x29AF4A8 VA: 0x29AF4A8
	|-ReadOnlyCollection<DateTime>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29B0480 Offset: 0x29B0480 VA: 0x29B0480
	|-ReadOnlyCollection<DateTimeOffset>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29B1460 Offset: 0x29B1460 VA: 0x29B1460
	|-ReadOnlyCollection<Decimal>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29B2430 Offset: 0x29B2430 VA: 0x29B2430
	|-ReadOnlyCollection<double>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29B3408 Offset: 0x29B3408 VA: 0x29B3408
	|-ReadOnlyCollection<ZipGenericExtraField>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29B43D8 Offset: 0x29B43D8 VA: 0x29B43D8
	|-ReadOnlyCollection<short>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29B53A0 Offset: 0x29B53A0 VA: 0x29B53A0
	|-ReadOnlyCollection<int>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29148A8 Offset: 0x29148A8 VA: 0x29148A8
	|-ReadOnlyCollection<Int32Enum>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2915870 Offset: 0x2915870 VA: 0x2915870
	|-ReadOnlyCollection<long>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2916838 Offset: 0x2916838 VA: 0x2916838
	|-ReadOnlyCollection<IntPtr>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2917810 Offset: 0x2917810 VA: 0x2917810
	|-ReadOnlyCollection<InterpretedFrameInfo>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29187E0 Offset: 0x29187E0 VA: 0x29187E0
	|-ReadOnlyCollection<object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2919798 Offset: 0x2919798 VA: 0x2919798
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x291A7A8 Offset: 0x291A7A8 VA: 0x291A7A8
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x291B778 Offset: 0x291B778 VA: 0x291B778
	|-ReadOnlyCollection<sbyte>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x291C740 Offset: 0x291C740 VA: 0x291C740
	|-ReadOnlyCollection<float>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x291D708 Offset: 0x291D708 VA: 0x291D708
	|-ReadOnlyCollection<TimeSpan>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x291E6D0 Offset: 0x291E6D0 VA: 0x291E6D0
	|-ReadOnlyCollection<ushort>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x291F698 Offset: 0x291F698 VA: 0x291F698
	|-ReadOnlyCollection<uint>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2920660 Offset: 0x2920660 VA: 0x2920660
	|-ReadOnlyCollection<ulong>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2921638 Offset: 0x2921638 VA: 0x2921638
	|-ReadOnlyCollection<ValueTuple<int, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29226BC Offset: 0x29226BC VA: 0x29226BC
	|-ReadOnlyCollection<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29236CC Offset: 0x29236CC VA: 0x29236CC
	|-ReadOnlyCollection<RangePositionInfo>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29246AC Offset: 0x29246AC VA: 0x29246AC
	|-ReadOnlyCollection<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2925730 Offset: 0x2925730 VA: 0x2925730
	|-ReadOnlyCollection<TexturePacker.SpriteData>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2926800 Offset: 0x2926800 VA: 0x2926800
	|-ReadOnlyCollection<Settings.NotificationProfile>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2927814 Offset: 0x2927814 VA: 0x2927814
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29287EC Offset: 0x29287EC VA: 0x29287EC
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29297D4 Offset: 0x29297D4 VA: 0x29297D4
	|-ReadOnlyCollection<Color32>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x292A7DC Offset: 0x292A7DC VA: 0x292A7DC
	|-ReadOnlyCollection<Color>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x292B888 Offset: 0x292B888 VA: 0x292B888
	|-ReadOnlyCollection<RaycastResult>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x292C8B8 Offset: 0x292C8B8 VA: 0x292C8B8
	|-ReadOnlyCollection<RenderGraphMutableResource>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x292D89C Offset: 0x292D89C VA: 0x292D89C
	|-ReadOnlyCollection<RenderGraphResource>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x292E918 Offset: 0x292E918 VA: 0x292E918
	|-ReadOnlyCollection<ContourVertex>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x292F9CC Offset: 0x292F9CC VA: 0x292F9CC
	|-ReadOnlyCollection<ShadowUtility.Edge>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29309E0 Offset: 0x29309E0 VA: 0x29309E0
	|-ReadOnlyCollection<GradientAlphaKey>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2931A5C Offset: 0x2931A5C VA: 0x2931A5C
	|-ReadOnlyCollection<GradientColorKey>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2932B10 Offset: 0x2932B10 VA: 0x2932B10
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2933B24 Offset: 0x2933B24 VA: 0x2933B24
	|-ReadOnlyCollection<Playable>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x27C9DB8 Offset: 0x27C9DB8 VA: 0x27C9DB8
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x27CADD8 Offset: 0x27CADD8 VA: 0x27CADD8
	|-ReadOnlyCollection<Quaternion>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x27CBE74 Offset: 0x27CBE74 VA: 0x27CBE74
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x27CCE9C Offset: 0x27CCE9C VA: 0x27CCE9C
	|-ReadOnlyCollection<ShaderTagId>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x27CDE74 Offset: 0x27CDE74 VA: 0x27CDE74
	|-ReadOnlyCollection<GlyphRect>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x27CEF00 Offset: 0x27CEF00 VA: 0x27CEF00
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x27CFFC4 Offset: 0x27CFFC4 VA: 0x27CFFC4
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x27D1078 Offset: 0x27D1078 VA: 0x27D1078
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x27D212C Offset: 0x27D212C VA: 0x27D212C
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x27D315C Offset: 0x27D315C VA: 0x27D315C
	|-ReadOnlyCollection<UICharInfo>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x27D4150 Offset: 0x27D4150 VA: 0x27D4150
	|-ReadOnlyCollection<UILineInfo>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x27D51EC Offset: 0x27D51EC VA: 0x27D51EC
	|-ReadOnlyCollection<UIVertex>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x27D62A8 Offset: 0x27D62A8 VA: 0x27D62A8
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x27D72B8 Offset: 0x27D72B8 VA: 0x27D72B8
	|-ReadOnlyCollection<Vector2>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x27D82B0 Offset: 0x27D82B0 VA: 0x27D82B0
	|-ReadOnlyCollection<Vector3>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x27D92D4 Offset: 0x27D92D4 VA: 0x27D92D4
	|-ReadOnlyCollection<Vector4>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x27DA368 Offset: 0x27DA368 VA: 0x27DA368
	|-ReadOnlyCollection<paragraph>.System.Collections.ICollection.get_SyncRoot
	*/

	// RVA: -1 Offset: -1 Slot: 29
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2694DDC Offset: 0x2694DDC VA: 0x2694DDC
	|-ReadOnlyCollection<BidStackData>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2695DF0 Offset: 0x2695DF0 VA: 0x2695DF0
	|-ReadOnlyCollection<ButtonInfo>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2696E74 Offset: 0x2696E74 VA: 0x2696E74
	|-ReadOnlyCollection<CandleChartData.CandleValue>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2697E88 Offset: 0x2697E88 VA: 0x2697E88
	|-ReadOnlyCollection<DoubleVector2>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2698E88 Offset: 0x2698E88 VA: 0x2698E88
	|-ReadOnlyCollection<DoubleVector3>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2699F38 Offset: 0x2699F38 VA: 0x2699F38
	|-ReadOnlyCollection<MixedSeriesGenericValue>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x269AF40 Offset: 0x269AF40 VA: 0x269AF40
	|-ReadOnlyCollection<ChosenLeague.ClubValue>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x269BF18 Offset: 0x269BF18 VA: 0x269BF18
	|-ReadOnlyCollection<CameraState.CustomBlendable>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x269CEE8 Offset: 0x269CEE8 VA: 0x269CEE8
	|-ReadOnlyCollection<CinemachineClearShot.Pair>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x269DEB0 Offset: 0x269DEB0 VA: 0x269DEB0
	|-ReadOnlyCollection<CinemachineStateDrivenCamera.HashPair>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x269EE90 Offset: 0x269EE90 VA: 0x269EE90
	|-ReadOnlyCollection<CupTeamsInfo>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x269FF30 Offset: 0x269FF30 VA: 0x269FF30
	|-ReadOnlyCollection<GifImageDesc>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x26A0F34 Offset: 0x26A0F34 VA: 0x26A0F34
	|-ReadOnlyCollection<LeagueWeekNumInfo>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29965BC Offset: 0x29965BC VA: 0x29965BC
	|-ReadOnlyCollection<JsonPosition>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29975CC Offset: 0x29975CC VA: 0x29975CC
	|-ReadOnlyCollection<StructMultiKey<object, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2998650 Offset: 0x2998650 VA: 0x2998650
	|-ReadOnlyCollection<BIHNode>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2999704 Offset: 0x2999704 VA: 0x2999704
	|-ReadOnlyCollection<DFNode>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x299A708 Offset: 0x299A708 VA: 0x299A708
	|-ReadOnlyCollection<HalfEdgeMesh.Face>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x299B784 Offset: 0x299B784 VA: 0x299B784
	|-ReadOnlyCollection<HalfEdgeMesh.HalfEdge>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x299C838 Offset: 0x299C838 VA: 0x299C838
	|-ReadOnlyCollection<HalfEdgeMesh.Vertex>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x299D848 Offset: 0x299D848 VA: 0x299D848
	|-ReadOnlyCollection<StructuralConstraint>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x299E88C Offset: 0x299E88C VA: 0x299E88C
	|-ReadOnlyCollection<PlayerConcernDebug.ClubConcernCount>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x299F87C Offset: 0x299F87C VA: 0x299F87C
	|-ReadOnlyCollection<SQLiteConnection.IndexedColumn>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29A084C Offset: 0x29A084C VA: 0x29A084C
	|-ReadOnlyCollection<bool>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29A181C Offset: 0x29A181C VA: 0x29A181C
	|-ReadOnlyCollection<byte>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29A27E4 Offset: 0x29A27E4 VA: 0x29A27E4
	|-ReadOnlyCollection<char>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29A37BC Offset: 0x29A37BC VA: 0x29A37BC
	|-ReadOnlyCollection<DictionaryEntry>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29A479C Offset: 0x29A479C VA: 0x29A479C
	|-ReadOnlyCollection<KeyValuePair<DateTime, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29A577C Offset: 0x29A577C VA: 0x29A577C
	|-ReadOnlyCollection<KeyValuePair<short, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29A674C Offset: 0x29A674C VA: 0x29A674C
	|-ReadOnlyCollection<KeyValuePair<int, byte>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29A7724 Offset: 0x29A7724 VA: 0x29A7724
	|-ReadOnlyCollection<KeyValuePair<int, DateTime>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29A86F4 Offset: 0x29A86F4 VA: 0x29A86F4
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29A96BC Offset: 0x29A96BC VA: 0x29A96BC
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29AA694 Offset: 0x29AA694 VA: 0x29AA694
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29AB664 Offset: 0x29AB664 VA: 0x29AB664
	|-ReadOnlyCollection<KeyValuePair<int, float>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29AC63C Offset: 0x29AC63C VA: 0x29AC63C
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29AD61C Offset: 0x29AD61C VA: 0x29AD61C
	|-ReadOnlyCollection<KeyValuePair<object, float>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29AE5EC Offset: 0x29AE5EC VA: 0x29AE5EC
	|-ReadOnlyCollection<KeyValuePair<float, int>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29AF5B4 Offset: 0x29AF5B4 VA: 0x29AF5B4
	|-ReadOnlyCollection<DateTime>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29B058C Offset: 0x29B058C VA: 0x29B058C
	|-ReadOnlyCollection<DateTimeOffset>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29B156C Offset: 0x29B156C VA: 0x29B156C
	|-ReadOnlyCollection<Decimal>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29B253C Offset: 0x29B253C VA: 0x29B253C
	|-ReadOnlyCollection<double>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29B3514 Offset: 0x29B3514 VA: 0x29B3514
	|-ReadOnlyCollection<ZipGenericExtraField>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29B44E4 Offset: 0x29B44E4 VA: 0x29B44E4
	|-ReadOnlyCollection<short>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29B54AC Offset: 0x29B54AC VA: 0x29B54AC
	|-ReadOnlyCollection<int>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29149B4 Offset: 0x29149B4 VA: 0x29149B4
	|-ReadOnlyCollection<Int32Enum>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x291597C Offset: 0x291597C VA: 0x291597C
	|-ReadOnlyCollection<long>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2916944 Offset: 0x2916944 VA: 0x2916944
	|-ReadOnlyCollection<IntPtr>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x291791C Offset: 0x291791C VA: 0x291791C
	|-ReadOnlyCollection<InterpretedFrameInfo>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29188EC Offset: 0x29188EC VA: 0x29188EC
	|-ReadOnlyCollection<object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29198A4 Offset: 0x29198A4 VA: 0x29198A4
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x291A8B4 Offset: 0x291A8B4 VA: 0x291A8B4
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x291B884 Offset: 0x291B884 VA: 0x291B884
	|-ReadOnlyCollection<sbyte>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x291C84C Offset: 0x291C84C VA: 0x291C84C
	|-ReadOnlyCollection<float>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x291D814 Offset: 0x291D814 VA: 0x291D814
	|-ReadOnlyCollection<TimeSpan>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x291E7DC Offset: 0x291E7DC VA: 0x291E7DC
	|-ReadOnlyCollection<ushort>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x291F7A4 Offset: 0x291F7A4 VA: 0x291F7A4
	|-ReadOnlyCollection<uint>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x292076C Offset: 0x292076C VA: 0x292076C
	|-ReadOnlyCollection<ulong>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2921744 Offset: 0x2921744 VA: 0x2921744
	|-ReadOnlyCollection<ValueTuple<int, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29227C8 Offset: 0x29227C8 VA: 0x29227C8
	|-ReadOnlyCollection<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29237D8 Offset: 0x29237D8 VA: 0x29237D8
	|-ReadOnlyCollection<RangePositionInfo>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29247B8 Offset: 0x29247B8 VA: 0x29247B8
	|-ReadOnlyCollection<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x292583C Offset: 0x292583C VA: 0x292583C
	|-ReadOnlyCollection<TexturePacker.SpriteData>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x292690C Offset: 0x292690C VA: 0x292690C
	|-ReadOnlyCollection<Settings.NotificationProfile>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2927920 Offset: 0x2927920 VA: 0x2927920
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29288F8 Offset: 0x29288F8 VA: 0x29288F8
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29298E0 Offset: 0x29298E0 VA: 0x29298E0
	|-ReadOnlyCollection<Color32>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x292A8E8 Offset: 0x292A8E8 VA: 0x292A8E8
	|-ReadOnlyCollection<Color>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x292B994 Offset: 0x292B994 VA: 0x292B994
	|-ReadOnlyCollection<RaycastResult>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x292C9C4 Offset: 0x292C9C4 VA: 0x292C9C4
	|-ReadOnlyCollection<RenderGraphMutableResource>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x292D9A8 Offset: 0x292D9A8 VA: 0x292D9A8
	|-ReadOnlyCollection<RenderGraphResource>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x292EA24 Offset: 0x292EA24 VA: 0x292EA24
	|-ReadOnlyCollection<ContourVertex>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x292FAD8 Offset: 0x292FAD8 VA: 0x292FAD8
	|-ReadOnlyCollection<ShadowUtility.Edge>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2930AEC Offset: 0x2930AEC VA: 0x2930AEC
	|-ReadOnlyCollection<GradientAlphaKey>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2931B68 Offset: 0x2931B68 VA: 0x2931B68
	|-ReadOnlyCollection<GradientColorKey>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2932C1C Offset: 0x2932C1C VA: 0x2932C1C
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2933C30 Offset: 0x2933C30 VA: 0x2933C30
	|-ReadOnlyCollection<Playable>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x27C9EC4 Offset: 0x27C9EC4 VA: 0x27C9EC4
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x27CAEE4 Offset: 0x27CAEE4 VA: 0x27CAEE4
	|-ReadOnlyCollection<Quaternion>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x27CBF80 Offset: 0x27CBF80 VA: 0x27CBF80
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x27CCFA8 Offset: 0x27CCFA8 VA: 0x27CCFA8
	|-ReadOnlyCollection<ShaderTagId>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x27CDF80 Offset: 0x27CDF80 VA: 0x27CDF80
	|-ReadOnlyCollection<GlyphRect>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x27CF00C Offset: 0x27CF00C VA: 0x27CF00C
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x27D00D0 Offset: 0x27D00D0 VA: 0x27D00D0
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x27D1184 Offset: 0x27D1184 VA: 0x27D1184
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x27D2238 Offset: 0x27D2238 VA: 0x27D2238
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x27D3268 Offset: 0x27D3268 VA: 0x27D3268
	|-ReadOnlyCollection<UICharInfo>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x27D425C Offset: 0x27D425C VA: 0x27D425C
	|-ReadOnlyCollection<UILineInfo>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x27D52F8 Offset: 0x27D52F8 VA: 0x27D52F8
	|-ReadOnlyCollection<UIVertex>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x27D63B4 Offset: 0x27D63B4 VA: 0x27D63B4
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x27D73C4 Offset: 0x27D73C4 VA: 0x27D73C4
	|-ReadOnlyCollection<Vector2>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x27D83BC Offset: 0x27D83BC VA: 0x27D83BC
	|-ReadOnlyCollection<Vector3>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x27D93E0 Offset: 0x27D93E0 VA: 0x27D93E0
	|-ReadOnlyCollection<Vector4>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x27DA474 Offset: 0x27DA474 VA: 0x27DA474
	|-ReadOnlyCollection<paragraph>.System.Collections.ICollection.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 24
	private bool System.Collections.IList.get_IsFixedSize() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26952E8 Offset: 0x26952E8 VA: 0x26952E8
	|-ReadOnlyCollection<BidStackData>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x26962EC Offset: 0x26962EC VA: 0x26962EC
	|-ReadOnlyCollection<ButtonInfo>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2697380 Offset: 0x2697380 VA: 0x2697380
	|-ReadOnlyCollection<CandleChartData.CandleValue>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2698384 Offset: 0x2698384 VA: 0x2698384
	|-ReadOnlyCollection<DoubleVector2>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2699388 Offset: 0x2699388 VA: 0x2699388
	|-ReadOnlyCollection<DoubleVector3>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x269A444 Offset: 0x269A444 VA: 0x269A444
	|-ReadOnlyCollection<MixedSeriesGenericValue>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x269B43C Offset: 0x269B43C VA: 0x269B43C
	|-ReadOnlyCollection<ChosenLeague.ClubValue>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x269C414 Offset: 0x269C414 VA: 0x269C414
	|-ReadOnlyCollection<CameraState.CustomBlendable>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x269D3E4 Offset: 0x269D3E4 VA: 0x269D3E4
	|-ReadOnlyCollection<CinemachineClearShot.Pair>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x269E3AC Offset: 0x269E3AC VA: 0x269E3AC
	|-ReadOnlyCollection<CinemachineStateDrivenCamera.HashPair>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x269F394 Offset: 0x269F394 VA: 0x269F394
	|-ReadOnlyCollection<CupTeamsInfo>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x26A043C Offset: 0x26A043C VA: 0x26A043C
	|-ReadOnlyCollection<GifImageDesc>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x26A1430 Offset: 0x26A1430 VA: 0x26A1430
	|-ReadOnlyCollection<LeagueWeekNumInfo>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2996AC8 Offset: 0x2996AC8 VA: 0x2996AC8
	|-ReadOnlyCollection<JsonPosition>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2997AC8 Offset: 0x2997AC8 VA: 0x2997AC8
	|-ReadOnlyCollection<StructMultiKey<object, object>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2998B5C Offset: 0x2998B5C VA: 0x2998B5C
	|-ReadOnlyCollection<BIHNode>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2999C10 Offset: 0x2999C10 VA: 0x2999C10
	|-ReadOnlyCollection<DFNode>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x299AC04 Offset: 0x299AC04 VA: 0x299AC04
	|-ReadOnlyCollection<HalfEdgeMesh.Face>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x299BC90 Offset: 0x299BC90 VA: 0x299BC90
	|-ReadOnlyCollection<HalfEdgeMesh.HalfEdge>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x299CD44 Offset: 0x299CD44 VA: 0x299CD44
	|-ReadOnlyCollection<HalfEdgeMesh.Vertex>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x299DD44 Offset: 0x299DD44 VA: 0x299DD44
	|-ReadOnlyCollection<StructuralConstraint>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x299ED90 Offset: 0x299ED90 VA: 0x299ED90
	|-ReadOnlyCollection<PlayerConcernDebug.ClubConcernCount>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x299FD78 Offset: 0x299FD78 VA: 0x299FD78
	|-ReadOnlyCollection<SQLiteConnection.IndexedColumn>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29A0D4C Offset: 0x29A0D4C VA: 0x29A0D4C
	|-ReadOnlyCollection<bool>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29A1D18 Offset: 0x29A1D18 VA: 0x29A1D18
	|-ReadOnlyCollection<byte>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29A2CE0 Offset: 0x29A2CE0 VA: 0x29A2CE0
	|-ReadOnlyCollection<char>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29A3CB8 Offset: 0x29A3CB8 VA: 0x29A3CB8
	|-ReadOnlyCollection<DictionaryEntry>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29A4C98 Offset: 0x29A4C98 VA: 0x29A4C98
	|-ReadOnlyCollection<KeyValuePair<DateTime, object>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29A5C78 Offset: 0x29A5C78 VA: 0x29A5C78
	|-ReadOnlyCollection<KeyValuePair<short, object>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29A6C48 Offset: 0x29A6C48 VA: 0x29A6C48
	|-ReadOnlyCollection<KeyValuePair<int, byte>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29A7C20 Offset: 0x29A7C20 VA: 0x29A7C20
	|-ReadOnlyCollection<KeyValuePair<int, DateTime>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29A8BF0 Offset: 0x29A8BF0 VA: 0x29A8BF0
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29A9BB8 Offset: 0x29A9BB8 VA: 0x29A9BB8
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29AAB90 Offset: 0x29AAB90 VA: 0x29AAB90
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29ABB60 Offset: 0x29ABB60 VA: 0x29ABB60
	|-ReadOnlyCollection<KeyValuePair<int, float>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29ACB38 Offset: 0x29ACB38 VA: 0x29ACB38
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29ADB18 Offset: 0x29ADB18 VA: 0x29ADB18
	|-ReadOnlyCollection<KeyValuePair<object, float>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29AEAE8 Offset: 0x29AEAE8 VA: 0x29AEAE8
	|-ReadOnlyCollection<KeyValuePair<float, int>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29AFAB0 Offset: 0x29AFAB0 VA: 0x29AFAB0
	|-ReadOnlyCollection<DateTime>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29B0A88 Offset: 0x29B0A88 VA: 0x29B0A88
	|-ReadOnlyCollection<DateTimeOffset>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29B1A68 Offset: 0x29B1A68 VA: 0x29B1A68
	|-ReadOnlyCollection<Decimal>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29B2A38 Offset: 0x29B2A38 VA: 0x29B2A38
	|-ReadOnlyCollection<double>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29B3A10 Offset: 0x29B3A10 VA: 0x29B3A10
	|-ReadOnlyCollection<ZipGenericExtraField>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29B49E0 Offset: 0x29B49E0 VA: 0x29B49E0
	|-ReadOnlyCollection<short>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29B59A8 Offset: 0x29B59A8 VA: 0x29B59A8
	|-ReadOnlyCollection<int>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2914EB0 Offset: 0x2914EB0 VA: 0x2914EB0
	|-ReadOnlyCollection<Int32Enum>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2915E78 Offset: 0x2915E78 VA: 0x2915E78
	|-ReadOnlyCollection<long>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2916E40 Offset: 0x2916E40 VA: 0x2916E40
	|-ReadOnlyCollection<IntPtr>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2917E18 Offset: 0x2917E18 VA: 0x2917E18
	|-ReadOnlyCollection<InterpretedFrameInfo>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2918DBC Offset: 0x2918DBC VA: 0x2918DBC
	|-ReadOnlyCollection<object>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2919DB0 Offset: 0x2919DB0 VA: 0x2919DB0
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x291ADB0 Offset: 0x291ADB0 VA: 0x291ADB0
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x291BD80 Offset: 0x291BD80 VA: 0x291BD80
	|-ReadOnlyCollection<sbyte>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x291CD48 Offset: 0x291CD48 VA: 0x291CD48
	|-ReadOnlyCollection<float>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x291DD10 Offset: 0x291DD10 VA: 0x291DD10
	|-ReadOnlyCollection<TimeSpan>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x291ECD8 Offset: 0x291ECD8 VA: 0x291ECD8
	|-ReadOnlyCollection<ushort>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x291FCA0 Offset: 0x291FCA0 VA: 0x291FCA0
	|-ReadOnlyCollection<uint>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2920C68 Offset: 0x2920C68 VA: 0x2920C68
	|-ReadOnlyCollection<ulong>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2921C40 Offset: 0x2921C40 VA: 0x2921C40
	|-ReadOnlyCollection<ValueTuple<int, object>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2922CD4 Offset: 0x2922CD4 VA: 0x2922CD4
	|-ReadOnlyCollection<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2923CD4 Offset: 0x2923CD4 VA: 0x2923CD4
	|-ReadOnlyCollection<RangePositionInfo>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2924CB4 Offset: 0x2924CB4 VA: 0x2924CB4
	|-ReadOnlyCollection<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2925D48 Offset: 0x2925D48 VA: 0x2925D48
	|-ReadOnlyCollection<TexturePacker.SpriteData>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2926E24 Offset: 0x2926E24 VA: 0x2926E24
	|-ReadOnlyCollection<Settings.NotificationProfile>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2927E1C Offset: 0x2927E1C VA: 0x2927E1C
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2928DF4 Offset: 0x2928DF4 VA: 0x2928DF4
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2929DDC Offset: 0x2929DDC VA: 0x2929DDC
	|-ReadOnlyCollection<Color32>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x292ADE8 Offset: 0x292ADE8 VA: 0x292ADE8
	|-ReadOnlyCollection<Color>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x292BEA0 Offset: 0x292BEA0 VA: 0x292BEA0
	|-ReadOnlyCollection<RaycastResult>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x292CEC4 Offset: 0x292CEC4 VA: 0x292CEC4
	|-ReadOnlyCollection<RenderGraphMutableResource>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x292DEA4 Offset: 0x292DEA4 VA: 0x292DEA4
	|-ReadOnlyCollection<RenderGraphResource>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x292EF30 Offset: 0x292EF30 VA: 0x292EF30
	|-ReadOnlyCollection<ContourVertex>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x292FFE4 Offset: 0x292FFE4 VA: 0x292FFE4
	|-ReadOnlyCollection<ShadowUtility.Edge>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2930FE8 Offset: 0x2930FE8 VA: 0x2930FE8
	|-ReadOnlyCollection<GradientAlphaKey>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2932074 Offset: 0x2932074 VA: 0x2932074
	|-ReadOnlyCollection<GradientColorKey>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2933128 Offset: 0x2933128 VA: 0x2933128
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x293412C Offset: 0x293412C VA: 0x293412C
	|-ReadOnlyCollection<Playable>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x27CA3C8 Offset: 0x27CA3C8 VA: 0x27CA3C8
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x27CB3E4 Offset: 0x27CB3E4 VA: 0x27CB3E4
	|-ReadOnlyCollection<Quaternion>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x27CC490 Offset: 0x27CC490 VA: 0x27CC490
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x27CD4A4 Offset: 0x27CD4A4 VA: 0x27CD4A4
	|-ReadOnlyCollection<ShaderTagId>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x27CE47C Offset: 0x27CE47C VA: 0x27CE47C
	|-ReadOnlyCollection<GlyphRect>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x27CF51C Offset: 0x27CF51C VA: 0x27CF51C
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x27D05DC Offset: 0x27D05DC VA: 0x27D05DC
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x27D1690 Offset: 0x27D1690 VA: 0x27D1690
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x27D2744 Offset: 0x27D2744 VA: 0x27D2744
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x27D3768 Offset: 0x27D3768 VA: 0x27D3768
	|-ReadOnlyCollection<UICharInfo>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x27D4758 Offset: 0x27D4758 VA: 0x27D4758
	|-ReadOnlyCollection<UILineInfo>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x27D5804 Offset: 0x27D5804 VA: 0x27D5804
	|-ReadOnlyCollection<UIVertex>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x27D68C0 Offset: 0x27D68C0 VA: 0x27D68C0
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x27D78C0 Offset: 0x27D78C0 VA: 0x27D78C0
	|-ReadOnlyCollection<Vector2>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x27D88BC Offset: 0x27D88BC VA: 0x27D88BC
	|-ReadOnlyCollection<Vector3>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x27D98E0 Offset: 0x27D98E0 VA: 0x27D98E0
	|-ReadOnlyCollection<Vector4>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x27DA980 Offset: 0x27DA980 VA: 0x27DA980
	|-ReadOnlyCollection<paragraph>.System.Collections.IList.get_IsFixedSize
	*/

	// RVA: -1 Offset: -1 Slot: 23
	private bool System.Collections.IList.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26952F0 Offset: 0x26952F0 VA: 0x26952F0
	|-ReadOnlyCollection<BidStackData>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x26962F4 Offset: 0x26962F4 VA: 0x26962F4
	|-ReadOnlyCollection<ButtonInfo>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2697388 Offset: 0x2697388 VA: 0x2697388
	|-ReadOnlyCollection<CandleChartData.CandleValue>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x269838C Offset: 0x269838C VA: 0x269838C
	|-ReadOnlyCollection<DoubleVector2>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2699390 Offset: 0x2699390 VA: 0x2699390
	|-ReadOnlyCollection<DoubleVector3>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x269A44C Offset: 0x269A44C VA: 0x269A44C
	|-ReadOnlyCollection<MixedSeriesGenericValue>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x269B444 Offset: 0x269B444 VA: 0x269B444
	|-ReadOnlyCollection<ChosenLeague.ClubValue>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x269C41C Offset: 0x269C41C VA: 0x269C41C
	|-ReadOnlyCollection<CameraState.CustomBlendable>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x269D3EC Offset: 0x269D3EC VA: 0x269D3EC
	|-ReadOnlyCollection<CinemachineClearShot.Pair>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x269E3B4 Offset: 0x269E3B4 VA: 0x269E3B4
	|-ReadOnlyCollection<CinemachineStateDrivenCamera.HashPair>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x269F39C Offset: 0x269F39C VA: 0x269F39C
	|-ReadOnlyCollection<CupTeamsInfo>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x26A0444 Offset: 0x26A0444 VA: 0x26A0444
	|-ReadOnlyCollection<GifImageDesc>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x26A1438 Offset: 0x26A1438 VA: 0x26A1438
	|-ReadOnlyCollection<LeagueWeekNumInfo>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2996AD0 Offset: 0x2996AD0 VA: 0x2996AD0
	|-ReadOnlyCollection<JsonPosition>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2997AD0 Offset: 0x2997AD0 VA: 0x2997AD0
	|-ReadOnlyCollection<StructMultiKey<object, object>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2998B64 Offset: 0x2998B64 VA: 0x2998B64
	|-ReadOnlyCollection<BIHNode>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2999C18 Offset: 0x2999C18 VA: 0x2999C18
	|-ReadOnlyCollection<DFNode>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x299AC0C Offset: 0x299AC0C VA: 0x299AC0C
	|-ReadOnlyCollection<HalfEdgeMesh.Face>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x299BC98 Offset: 0x299BC98 VA: 0x299BC98
	|-ReadOnlyCollection<HalfEdgeMesh.HalfEdge>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x299CD4C Offset: 0x299CD4C VA: 0x299CD4C
	|-ReadOnlyCollection<HalfEdgeMesh.Vertex>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x299DD4C Offset: 0x299DD4C VA: 0x299DD4C
	|-ReadOnlyCollection<StructuralConstraint>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x299ED98 Offset: 0x299ED98 VA: 0x299ED98
	|-ReadOnlyCollection<PlayerConcernDebug.ClubConcernCount>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x299FD80 Offset: 0x299FD80 VA: 0x299FD80
	|-ReadOnlyCollection<SQLiteConnection.IndexedColumn>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29A0D54 Offset: 0x29A0D54 VA: 0x29A0D54
	|-ReadOnlyCollection<bool>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29A1D20 Offset: 0x29A1D20 VA: 0x29A1D20
	|-ReadOnlyCollection<byte>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29A2CE8 Offset: 0x29A2CE8 VA: 0x29A2CE8
	|-ReadOnlyCollection<char>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29A3CC0 Offset: 0x29A3CC0 VA: 0x29A3CC0
	|-ReadOnlyCollection<DictionaryEntry>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29A4CA0 Offset: 0x29A4CA0 VA: 0x29A4CA0
	|-ReadOnlyCollection<KeyValuePair<DateTime, object>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29A5C80 Offset: 0x29A5C80 VA: 0x29A5C80
	|-ReadOnlyCollection<KeyValuePair<short, object>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29A6C50 Offset: 0x29A6C50 VA: 0x29A6C50
	|-ReadOnlyCollection<KeyValuePair<int, byte>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29A7C28 Offset: 0x29A7C28 VA: 0x29A7C28
	|-ReadOnlyCollection<KeyValuePair<int, DateTime>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29A8BF8 Offset: 0x29A8BF8 VA: 0x29A8BF8
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29A9BC0 Offset: 0x29A9BC0 VA: 0x29A9BC0
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29AAB98 Offset: 0x29AAB98 VA: 0x29AAB98
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29ABB68 Offset: 0x29ABB68 VA: 0x29ABB68
	|-ReadOnlyCollection<KeyValuePair<int, float>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29ACB40 Offset: 0x29ACB40 VA: 0x29ACB40
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29ADB20 Offset: 0x29ADB20 VA: 0x29ADB20
	|-ReadOnlyCollection<KeyValuePair<object, float>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29AEAF0 Offset: 0x29AEAF0 VA: 0x29AEAF0
	|-ReadOnlyCollection<KeyValuePair<float, int>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29AFAB8 Offset: 0x29AFAB8 VA: 0x29AFAB8
	|-ReadOnlyCollection<DateTime>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29B0A90 Offset: 0x29B0A90 VA: 0x29B0A90
	|-ReadOnlyCollection<DateTimeOffset>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29B1A70 Offset: 0x29B1A70 VA: 0x29B1A70
	|-ReadOnlyCollection<Decimal>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29B2A40 Offset: 0x29B2A40 VA: 0x29B2A40
	|-ReadOnlyCollection<double>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29B3A18 Offset: 0x29B3A18 VA: 0x29B3A18
	|-ReadOnlyCollection<ZipGenericExtraField>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29B49E8 Offset: 0x29B49E8 VA: 0x29B49E8
	|-ReadOnlyCollection<short>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29B59B0 Offset: 0x29B59B0 VA: 0x29B59B0
	|-ReadOnlyCollection<int>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2914EB8 Offset: 0x2914EB8 VA: 0x2914EB8
	|-ReadOnlyCollection<Int32Enum>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2915E80 Offset: 0x2915E80 VA: 0x2915E80
	|-ReadOnlyCollection<long>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2916E48 Offset: 0x2916E48 VA: 0x2916E48
	|-ReadOnlyCollection<IntPtr>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2917E20 Offset: 0x2917E20 VA: 0x2917E20
	|-ReadOnlyCollection<InterpretedFrameInfo>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2918DC4 Offset: 0x2918DC4 VA: 0x2918DC4
	|-ReadOnlyCollection<object>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2919DB8 Offset: 0x2919DB8 VA: 0x2919DB8
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x291ADB8 Offset: 0x291ADB8 VA: 0x291ADB8
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x291BD88 Offset: 0x291BD88 VA: 0x291BD88
	|-ReadOnlyCollection<sbyte>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x291CD50 Offset: 0x291CD50 VA: 0x291CD50
	|-ReadOnlyCollection<float>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x291DD18 Offset: 0x291DD18 VA: 0x291DD18
	|-ReadOnlyCollection<TimeSpan>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x291ECE0 Offset: 0x291ECE0 VA: 0x291ECE0
	|-ReadOnlyCollection<ushort>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x291FCA8 Offset: 0x291FCA8 VA: 0x291FCA8
	|-ReadOnlyCollection<uint>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2920C70 Offset: 0x2920C70 VA: 0x2920C70
	|-ReadOnlyCollection<ulong>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2921C48 Offset: 0x2921C48 VA: 0x2921C48
	|-ReadOnlyCollection<ValueTuple<int, object>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2922CDC Offset: 0x2922CDC VA: 0x2922CDC
	|-ReadOnlyCollection<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2923CDC Offset: 0x2923CDC VA: 0x2923CDC
	|-ReadOnlyCollection<RangePositionInfo>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2924CBC Offset: 0x2924CBC VA: 0x2924CBC
	|-ReadOnlyCollection<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2925D50 Offset: 0x2925D50 VA: 0x2925D50
	|-ReadOnlyCollection<TexturePacker.SpriteData>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2926E2C Offset: 0x2926E2C VA: 0x2926E2C
	|-ReadOnlyCollection<Settings.NotificationProfile>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2927E24 Offset: 0x2927E24 VA: 0x2927E24
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2928DFC Offset: 0x2928DFC VA: 0x2928DFC
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2929DE4 Offset: 0x2929DE4 VA: 0x2929DE4
	|-ReadOnlyCollection<Color32>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x292ADF0 Offset: 0x292ADF0 VA: 0x292ADF0
	|-ReadOnlyCollection<Color>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x292BEA8 Offset: 0x292BEA8 VA: 0x292BEA8
	|-ReadOnlyCollection<RaycastResult>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x292CECC Offset: 0x292CECC VA: 0x292CECC
	|-ReadOnlyCollection<RenderGraphMutableResource>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x292DEAC Offset: 0x292DEAC VA: 0x292DEAC
	|-ReadOnlyCollection<RenderGraphResource>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x292EF38 Offset: 0x292EF38 VA: 0x292EF38
	|-ReadOnlyCollection<ContourVertex>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x292FFEC Offset: 0x292FFEC VA: 0x292FFEC
	|-ReadOnlyCollection<ShadowUtility.Edge>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2930FF0 Offset: 0x2930FF0 VA: 0x2930FF0
	|-ReadOnlyCollection<GradientAlphaKey>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x293207C Offset: 0x293207C VA: 0x293207C
	|-ReadOnlyCollection<GradientColorKey>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2933130 Offset: 0x2933130 VA: 0x2933130
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2934134 Offset: 0x2934134 VA: 0x2934134
	|-ReadOnlyCollection<Playable>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x27CA3D0 Offset: 0x27CA3D0 VA: 0x27CA3D0
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x27CB3EC Offset: 0x27CB3EC VA: 0x27CB3EC
	|-ReadOnlyCollection<Quaternion>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x27CC498 Offset: 0x27CC498 VA: 0x27CC498
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x27CD4AC Offset: 0x27CD4AC VA: 0x27CD4AC
	|-ReadOnlyCollection<ShaderTagId>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x27CE484 Offset: 0x27CE484 VA: 0x27CE484
	|-ReadOnlyCollection<GlyphRect>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x27CF524 Offset: 0x27CF524 VA: 0x27CF524
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x27D05E4 Offset: 0x27D05E4 VA: 0x27D05E4
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x27D1698 Offset: 0x27D1698 VA: 0x27D1698
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x27D274C Offset: 0x27D274C VA: 0x27D274C
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x27D3770 Offset: 0x27D3770 VA: 0x27D3770
	|-ReadOnlyCollection<UICharInfo>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x27D4760 Offset: 0x27D4760 VA: 0x27D4760
	|-ReadOnlyCollection<UILineInfo>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x27D580C Offset: 0x27D580C VA: 0x27D580C
	|-ReadOnlyCollection<UIVertex>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x27D68C8 Offset: 0x27D68C8 VA: 0x27D68C8
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x27D78C8 Offset: 0x27D78C8 VA: 0x27D78C8
	|-ReadOnlyCollection<Vector2>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x27D88C4 Offset: 0x27D88C4 VA: 0x27D88C4
	|-ReadOnlyCollection<Vector3>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x27D98E8 Offset: 0x27D98E8 VA: 0x27D98E8
	|-ReadOnlyCollection<Vector4>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x27DA988 Offset: 0x27DA988 VA: 0x27DA988
	|-ReadOnlyCollection<paragraph>.System.Collections.IList.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 18
	private object System.Collections.IList.get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26952F8 Offset: 0x26952F8 VA: 0x26952F8
	|-ReadOnlyCollection<BidStackData>.System.Collections.IList.get_Item
	|
	|-RVA: 0x26962FC Offset: 0x26962FC VA: 0x26962FC
	|-ReadOnlyCollection<ButtonInfo>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2697390 Offset: 0x2697390 VA: 0x2697390
	|-ReadOnlyCollection<CandleChartData.CandleValue>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2698394 Offset: 0x2698394 VA: 0x2698394
	|-ReadOnlyCollection<DoubleVector2>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2699398 Offset: 0x2699398 VA: 0x2699398
	|-ReadOnlyCollection<DoubleVector3>.System.Collections.IList.get_Item
	|
	|-RVA: 0x269A454 Offset: 0x269A454 VA: 0x269A454
	|-ReadOnlyCollection<MixedSeriesGenericValue>.System.Collections.IList.get_Item
	|
	|-RVA: 0x269B44C Offset: 0x269B44C VA: 0x269B44C
	|-ReadOnlyCollection<ChosenLeague.ClubValue>.System.Collections.IList.get_Item
	|
	|-RVA: 0x269C424 Offset: 0x269C424 VA: 0x269C424
	|-ReadOnlyCollection<CameraState.CustomBlendable>.System.Collections.IList.get_Item
	|
	|-RVA: 0x269D3F4 Offset: 0x269D3F4 VA: 0x269D3F4
	|-ReadOnlyCollection<CinemachineClearShot.Pair>.System.Collections.IList.get_Item
	|
	|-RVA: 0x269E3BC Offset: 0x269E3BC VA: 0x269E3BC
	|-ReadOnlyCollection<CinemachineStateDrivenCamera.HashPair>.System.Collections.IList.get_Item
	|
	|-RVA: 0x269F3A4 Offset: 0x269F3A4 VA: 0x269F3A4
	|-ReadOnlyCollection<CupTeamsInfo>.System.Collections.IList.get_Item
	|
	|-RVA: 0x26A044C Offset: 0x26A044C VA: 0x26A044C
	|-ReadOnlyCollection<GifImageDesc>.System.Collections.IList.get_Item
	|
	|-RVA: 0x26A1440 Offset: 0x26A1440 VA: 0x26A1440
	|-ReadOnlyCollection<LeagueWeekNumInfo>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2996AD8 Offset: 0x2996AD8 VA: 0x2996AD8
	|-ReadOnlyCollection<JsonPosition>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2997AD8 Offset: 0x2997AD8 VA: 0x2997AD8
	|-ReadOnlyCollection<StructMultiKey<object, object>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2998B6C Offset: 0x2998B6C VA: 0x2998B6C
	|-ReadOnlyCollection<BIHNode>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2999C20 Offset: 0x2999C20 VA: 0x2999C20
	|-ReadOnlyCollection<DFNode>.System.Collections.IList.get_Item
	|
	|-RVA: 0x299AC14 Offset: 0x299AC14 VA: 0x299AC14
	|-ReadOnlyCollection<HalfEdgeMesh.Face>.System.Collections.IList.get_Item
	|
	|-RVA: 0x299BCA0 Offset: 0x299BCA0 VA: 0x299BCA0
	|-ReadOnlyCollection<HalfEdgeMesh.HalfEdge>.System.Collections.IList.get_Item
	|
	|-RVA: 0x299CD54 Offset: 0x299CD54 VA: 0x299CD54
	|-ReadOnlyCollection<HalfEdgeMesh.Vertex>.System.Collections.IList.get_Item
	|
	|-RVA: 0x299DD54 Offset: 0x299DD54 VA: 0x299DD54
	|-ReadOnlyCollection<StructuralConstraint>.System.Collections.IList.get_Item
	|
	|-RVA: 0x299EDA0 Offset: 0x299EDA0 VA: 0x299EDA0
	|-ReadOnlyCollection<PlayerConcernDebug.ClubConcernCount>.System.Collections.IList.get_Item
	|
	|-RVA: 0x299FD88 Offset: 0x299FD88 VA: 0x299FD88
	|-ReadOnlyCollection<SQLiteConnection.IndexedColumn>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29A0D5C Offset: 0x29A0D5C VA: 0x29A0D5C
	|-ReadOnlyCollection<bool>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29A1D28 Offset: 0x29A1D28 VA: 0x29A1D28
	|-ReadOnlyCollection<byte>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29A2CF0 Offset: 0x29A2CF0 VA: 0x29A2CF0
	|-ReadOnlyCollection<char>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29A3CC8 Offset: 0x29A3CC8 VA: 0x29A3CC8
	|-ReadOnlyCollection<DictionaryEntry>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29A4CA8 Offset: 0x29A4CA8 VA: 0x29A4CA8
	|-ReadOnlyCollection<KeyValuePair<DateTime, object>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29A5C88 Offset: 0x29A5C88 VA: 0x29A5C88
	|-ReadOnlyCollection<KeyValuePair<short, object>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29A6C58 Offset: 0x29A6C58 VA: 0x29A6C58
	|-ReadOnlyCollection<KeyValuePair<int, byte>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29A7C30 Offset: 0x29A7C30 VA: 0x29A7C30
	|-ReadOnlyCollection<KeyValuePair<int, DateTime>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29A8C00 Offset: 0x29A8C00 VA: 0x29A8C00
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29A9BC8 Offset: 0x29A9BC8 VA: 0x29A9BC8
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29AABA0 Offset: 0x29AABA0 VA: 0x29AABA0
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29ABB70 Offset: 0x29ABB70 VA: 0x29ABB70
	|-ReadOnlyCollection<KeyValuePair<int, float>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29ACB48 Offset: 0x29ACB48 VA: 0x29ACB48
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29ADB28 Offset: 0x29ADB28 VA: 0x29ADB28
	|-ReadOnlyCollection<KeyValuePair<object, float>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29AEAF8 Offset: 0x29AEAF8 VA: 0x29AEAF8
	|-ReadOnlyCollection<KeyValuePair<float, int>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29AFAC0 Offset: 0x29AFAC0 VA: 0x29AFAC0
	|-ReadOnlyCollection<DateTime>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29B0A98 Offset: 0x29B0A98 VA: 0x29B0A98
	|-ReadOnlyCollection<DateTimeOffset>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29B1A78 Offset: 0x29B1A78 VA: 0x29B1A78
	|-ReadOnlyCollection<Decimal>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29B2A48 Offset: 0x29B2A48 VA: 0x29B2A48
	|-ReadOnlyCollection<double>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29B3A20 Offset: 0x29B3A20 VA: 0x29B3A20
	|-ReadOnlyCollection<ZipGenericExtraField>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29B49F0 Offset: 0x29B49F0 VA: 0x29B49F0
	|-ReadOnlyCollection<short>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29B59B8 Offset: 0x29B59B8 VA: 0x29B59B8
	|-ReadOnlyCollection<int>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2914EC0 Offset: 0x2914EC0 VA: 0x2914EC0
	|-ReadOnlyCollection<Int32Enum>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2915E88 Offset: 0x2915E88 VA: 0x2915E88
	|-ReadOnlyCollection<long>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2916E50 Offset: 0x2916E50 VA: 0x2916E50
	|-ReadOnlyCollection<IntPtr>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2917E28 Offset: 0x2917E28 VA: 0x2917E28
	|-ReadOnlyCollection<InterpretedFrameInfo>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2918DCC Offset: 0x2918DCC VA: 0x2918DCC
	|-ReadOnlyCollection<object>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2919DC0 Offset: 0x2919DC0 VA: 0x2919DC0
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.IList.get_Item
	|
	|-RVA: 0x291ADC0 Offset: 0x291ADC0 VA: 0x291ADC0
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.IList.get_Item
	|
	|-RVA: 0x291BD90 Offset: 0x291BD90 VA: 0x291BD90
	|-ReadOnlyCollection<sbyte>.System.Collections.IList.get_Item
	|
	|-RVA: 0x291CD58 Offset: 0x291CD58 VA: 0x291CD58
	|-ReadOnlyCollection<float>.System.Collections.IList.get_Item
	|
	|-RVA: 0x291DD20 Offset: 0x291DD20 VA: 0x291DD20
	|-ReadOnlyCollection<TimeSpan>.System.Collections.IList.get_Item
	|
	|-RVA: 0x291ECE8 Offset: 0x291ECE8 VA: 0x291ECE8
	|-ReadOnlyCollection<ushort>.System.Collections.IList.get_Item
	|
	|-RVA: 0x291FCB0 Offset: 0x291FCB0 VA: 0x291FCB0
	|-ReadOnlyCollection<uint>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2920C78 Offset: 0x2920C78 VA: 0x2920C78
	|-ReadOnlyCollection<ulong>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2921C50 Offset: 0x2921C50 VA: 0x2921C50
	|-ReadOnlyCollection<ValueTuple<int, object>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2922CE4 Offset: 0x2922CE4 VA: 0x2922CE4
	|-ReadOnlyCollection<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2923CE4 Offset: 0x2923CE4 VA: 0x2923CE4
	|-ReadOnlyCollection<RangePositionInfo>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2924CC4 Offset: 0x2924CC4 VA: 0x2924CC4
	|-ReadOnlyCollection<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2925D58 Offset: 0x2925D58 VA: 0x2925D58
	|-ReadOnlyCollection<TexturePacker.SpriteData>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2926E34 Offset: 0x2926E34 VA: 0x2926E34
	|-ReadOnlyCollection<Settings.NotificationProfile>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2927E2C Offset: 0x2927E2C VA: 0x2927E2C
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2928E04 Offset: 0x2928E04 VA: 0x2928E04
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2929DEC Offset: 0x2929DEC VA: 0x2929DEC
	|-ReadOnlyCollection<Color32>.System.Collections.IList.get_Item
	|
	|-RVA: 0x292ADF8 Offset: 0x292ADF8 VA: 0x292ADF8
	|-ReadOnlyCollection<Color>.System.Collections.IList.get_Item
	|
	|-RVA: 0x292BEB0 Offset: 0x292BEB0 VA: 0x292BEB0
	|-ReadOnlyCollection<RaycastResult>.System.Collections.IList.get_Item
	|
	|-RVA: 0x292CED4 Offset: 0x292CED4 VA: 0x292CED4
	|-ReadOnlyCollection<RenderGraphMutableResource>.System.Collections.IList.get_Item
	|
	|-RVA: 0x292DEB4 Offset: 0x292DEB4 VA: 0x292DEB4
	|-ReadOnlyCollection<RenderGraphResource>.System.Collections.IList.get_Item
	|
	|-RVA: 0x292EF40 Offset: 0x292EF40 VA: 0x292EF40
	|-ReadOnlyCollection<ContourVertex>.System.Collections.IList.get_Item
	|
	|-RVA: 0x292FFF4 Offset: 0x292FFF4 VA: 0x292FFF4
	|-ReadOnlyCollection<ShadowUtility.Edge>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2930FF8 Offset: 0x2930FF8 VA: 0x2930FF8
	|-ReadOnlyCollection<GradientAlphaKey>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2932084 Offset: 0x2932084 VA: 0x2932084
	|-ReadOnlyCollection<GradientColorKey>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2933138 Offset: 0x2933138 VA: 0x2933138
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.IList.get_Item
	|
	|-RVA: 0x293413C Offset: 0x293413C VA: 0x293413C
	|-ReadOnlyCollection<Playable>.System.Collections.IList.get_Item
	|
	|-RVA: 0x27CA3D8 Offset: 0x27CA3D8 VA: 0x27CA3D8
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.IList.get_Item
	|
	|-RVA: 0x27CB3F4 Offset: 0x27CB3F4 VA: 0x27CB3F4
	|-ReadOnlyCollection<Quaternion>.System.Collections.IList.get_Item
	|
	|-RVA: 0x27CC4A0 Offset: 0x27CC4A0 VA: 0x27CC4A0
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.IList.get_Item
	|
	|-RVA: 0x27CD4B4 Offset: 0x27CD4B4 VA: 0x27CD4B4
	|-ReadOnlyCollection<ShaderTagId>.System.Collections.IList.get_Item
	|
	|-RVA: 0x27CE48C Offset: 0x27CE48C VA: 0x27CE48C
	|-ReadOnlyCollection<GlyphRect>.System.Collections.IList.get_Item
	|
	|-RVA: 0x27CF52C Offset: 0x27CF52C VA: 0x27CF52C
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.get_Item
	|
	|-RVA: 0x27D05EC Offset: 0x27D05EC VA: 0x27D05EC
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.IList.get_Item
	|
	|-RVA: 0x27D16A0 Offset: 0x27D16A0 VA: 0x27D16A0
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x27D2754 Offset: 0x27D2754 VA: 0x27D2754
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.get_Item
	|
	|-RVA: 0x27D3778 Offset: 0x27D3778 VA: 0x27D3778
	|-ReadOnlyCollection<UICharInfo>.System.Collections.IList.get_Item
	|
	|-RVA: 0x27D4768 Offset: 0x27D4768 VA: 0x27D4768
	|-ReadOnlyCollection<UILineInfo>.System.Collections.IList.get_Item
	|
	|-RVA: 0x27D5814 Offset: 0x27D5814 VA: 0x27D5814
	|-ReadOnlyCollection<UIVertex>.System.Collections.IList.get_Item
	|
	|-RVA: 0x27D68D0 Offset: 0x27D68D0 VA: 0x27D68D0
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.get_Item
	|
	|-RVA: 0x27D78D0 Offset: 0x27D78D0 VA: 0x27D78D0
	|-ReadOnlyCollection<Vector2>.System.Collections.IList.get_Item
	|
	|-RVA: 0x27D88CC Offset: 0x27D88CC VA: 0x27D88CC
	|-ReadOnlyCollection<Vector3>.System.Collections.IList.get_Item
	|
	|-RVA: 0x27D98F0 Offset: 0x27D98F0 VA: 0x27D98F0
	|-ReadOnlyCollection<Vector4>.System.Collections.IList.get_Item
	|
	|-RVA: 0x27DA990 Offset: 0x27DA990 VA: 0x27DA990
	|-ReadOnlyCollection<paragraph>.System.Collections.IList.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 19
	private void System.Collections.IList.set_Item(int index, object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26953F0 Offset: 0x26953F0 VA: 0x26953F0
	|-ReadOnlyCollection<BidStackData>.System.Collections.IList.set_Item
	|
	|-RVA: 0x26963E4 Offset: 0x26963E4 VA: 0x26963E4
	|-ReadOnlyCollection<ButtonInfo>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2697488 Offset: 0x2697488 VA: 0x2697488
	|-ReadOnlyCollection<CandleChartData.CandleValue>.System.Collections.IList.set_Item
	|
	|-RVA: 0x269847C Offset: 0x269847C VA: 0x269847C
	|-ReadOnlyCollection<DoubleVector2>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2699484 Offset: 0x2699484 VA: 0x2699484
	|-ReadOnlyCollection<DoubleVector3>.System.Collections.IList.set_Item
	|
	|-RVA: 0x269A54C Offset: 0x269A54C VA: 0x269A54C
	|-ReadOnlyCollection<MixedSeriesGenericValue>.System.Collections.IList.set_Item
	|
	|-RVA: 0x269B534 Offset: 0x269B534 VA: 0x269B534
	|-ReadOnlyCollection<ChosenLeague.ClubValue>.System.Collections.IList.set_Item
	|
	|-RVA: 0x269C50C Offset: 0x269C50C VA: 0x269C50C
	|-ReadOnlyCollection<CameraState.CustomBlendable>.System.Collections.IList.set_Item
	|
	|-RVA: 0x269D4DC Offset: 0x269D4DC VA: 0x269D4DC
	|-ReadOnlyCollection<CinemachineClearShot.Pair>.System.Collections.IList.set_Item
	|
	|-RVA: 0x269E4A4 Offset: 0x269E4A4 VA: 0x269E4A4
	|-ReadOnlyCollection<CinemachineStateDrivenCamera.HashPair>.System.Collections.IList.set_Item
	|
	|-RVA: 0x269F494 Offset: 0x269F494 VA: 0x269F494
	|-ReadOnlyCollection<CupTeamsInfo>.System.Collections.IList.set_Item
	|
	|-RVA: 0x26A0544 Offset: 0x26A0544 VA: 0x26A0544
	|-ReadOnlyCollection<GifImageDesc>.System.Collections.IList.set_Item
	|
	|-RVA: 0x26A1528 Offset: 0x26A1528 VA: 0x26A1528
	|-ReadOnlyCollection<LeagueWeekNumInfo>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2996BD0 Offset: 0x2996BD0 VA: 0x2996BD0
	|-ReadOnlyCollection<JsonPosition>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2997BC0 Offset: 0x2997BC0 VA: 0x2997BC0
	|-ReadOnlyCollection<StructMultiKey<object, object>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2998C64 Offset: 0x2998C64 VA: 0x2998C64
	|-ReadOnlyCollection<BIHNode>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2999D18 Offset: 0x2999D18 VA: 0x2999D18
	|-ReadOnlyCollection<DFNode>.System.Collections.IList.set_Item
	|
	|-RVA: 0x299ACFC Offset: 0x299ACFC VA: 0x299ACFC
	|-ReadOnlyCollection<HalfEdgeMesh.Face>.System.Collections.IList.set_Item
	|
	|-RVA: 0x299BD98 Offset: 0x299BD98 VA: 0x299BD98
	|-ReadOnlyCollection<HalfEdgeMesh.HalfEdge>.System.Collections.IList.set_Item
	|
	|-RVA: 0x299CE4C Offset: 0x299CE4C VA: 0x299CE4C
	|-ReadOnlyCollection<HalfEdgeMesh.Vertex>.System.Collections.IList.set_Item
	|
	|-RVA: 0x299DE3C Offset: 0x299DE3C VA: 0x299DE3C
	|-ReadOnlyCollection<StructuralConstraint>.System.Collections.IList.set_Item
	|
	|-RVA: 0x299EE90 Offset: 0x299EE90 VA: 0x299EE90
	|-ReadOnlyCollection<PlayerConcernDebug.ClubConcernCount>.System.Collections.IList.set_Item
	|
	|-RVA: 0x299FE70 Offset: 0x299FE70 VA: 0x299FE70
	|-ReadOnlyCollection<SQLiteConnection.IndexedColumn>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29A0E48 Offset: 0x29A0E48 VA: 0x29A0E48
	|-ReadOnlyCollection<bool>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29A1E10 Offset: 0x29A1E10 VA: 0x29A1E10
	|-ReadOnlyCollection<byte>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29A2DD8 Offset: 0x29A2DD8 VA: 0x29A2DD8
	|-ReadOnlyCollection<char>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29A3DB0 Offset: 0x29A3DB0 VA: 0x29A3DB0
	|-ReadOnlyCollection<DictionaryEntry>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29A4D90 Offset: 0x29A4D90 VA: 0x29A4D90
	|-ReadOnlyCollection<KeyValuePair<DateTime, object>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29A5D70 Offset: 0x29A5D70 VA: 0x29A5D70
	|-ReadOnlyCollection<KeyValuePair<short, object>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29A6D40 Offset: 0x29A6D40 VA: 0x29A6D40
	|-ReadOnlyCollection<KeyValuePair<int, byte>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29A7D18 Offset: 0x29A7D18 VA: 0x29A7D18
	|-ReadOnlyCollection<KeyValuePair<int, DateTime>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29A8CE8 Offset: 0x29A8CE8 VA: 0x29A8CE8
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29A9CB0 Offset: 0x29A9CB0 VA: 0x29A9CB0
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29AAC88 Offset: 0x29AAC88 VA: 0x29AAC88
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29ABC58 Offset: 0x29ABC58 VA: 0x29ABC58
	|-ReadOnlyCollection<KeyValuePair<int, float>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29ACC30 Offset: 0x29ACC30 VA: 0x29ACC30
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29ADC10 Offset: 0x29ADC10 VA: 0x29ADC10
	|-ReadOnlyCollection<KeyValuePair<object, float>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29AEBE0 Offset: 0x29AEBE0 VA: 0x29AEBE0
	|-ReadOnlyCollection<KeyValuePair<float, int>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29AFBA8 Offset: 0x29AFBA8 VA: 0x29AFBA8
	|-ReadOnlyCollection<DateTime>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29B0B80 Offset: 0x29B0B80 VA: 0x29B0B80
	|-ReadOnlyCollection<DateTimeOffset>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29B1B60 Offset: 0x29B1B60 VA: 0x29B1B60
	|-ReadOnlyCollection<Decimal>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29B2B30 Offset: 0x29B2B30 VA: 0x29B2B30
	|-ReadOnlyCollection<double>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29B3B08 Offset: 0x29B3B08 VA: 0x29B3B08
	|-ReadOnlyCollection<ZipGenericExtraField>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29B4AD8 Offset: 0x29B4AD8 VA: 0x29B4AD8
	|-ReadOnlyCollection<short>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29B5AA0 Offset: 0x29B5AA0 VA: 0x29B5AA0
	|-ReadOnlyCollection<int>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2914FA8 Offset: 0x2914FA8 VA: 0x2914FA8
	|-ReadOnlyCollection<Int32Enum>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2915F70 Offset: 0x2915F70 VA: 0x2915F70
	|-ReadOnlyCollection<long>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2916F38 Offset: 0x2916F38 VA: 0x2916F38
	|-ReadOnlyCollection<IntPtr>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2917F10 Offset: 0x2917F10 VA: 0x2917F10
	|-ReadOnlyCollection<InterpretedFrameInfo>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2918E78 Offset: 0x2918E78 VA: 0x2918E78
	|-ReadOnlyCollection<object>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2919EB8 Offset: 0x2919EB8 VA: 0x2919EB8
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.IList.set_Item
	|
	|-RVA: 0x291AEA8 Offset: 0x291AEA8 VA: 0x291AEA8
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.IList.set_Item
	|
	|-RVA: 0x291BE78 Offset: 0x291BE78 VA: 0x291BE78
	|-ReadOnlyCollection<sbyte>.System.Collections.IList.set_Item
	|
	|-RVA: 0x291CE40 Offset: 0x291CE40 VA: 0x291CE40
	|-ReadOnlyCollection<float>.System.Collections.IList.set_Item
	|
	|-RVA: 0x291DE08 Offset: 0x291DE08 VA: 0x291DE08
	|-ReadOnlyCollection<TimeSpan>.System.Collections.IList.set_Item
	|
	|-RVA: 0x291EDD0 Offset: 0x291EDD0 VA: 0x291EDD0
	|-ReadOnlyCollection<ushort>.System.Collections.IList.set_Item
	|
	|-RVA: 0x291FD98 Offset: 0x291FD98 VA: 0x291FD98
	|-ReadOnlyCollection<uint>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2920D60 Offset: 0x2920D60 VA: 0x2920D60
	|-ReadOnlyCollection<ulong>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2921D38 Offset: 0x2921D38 VA: 0x2921D38
	|-ReadOnlyCollection<ValueTuple<int, object>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2922DDC Offset: 0x2922DDC VA: 0x2922DDC
	|-ReadOnlyCollection<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2923DCC Offset: 0x2923DCC VA: 0x2923DCC
	|-ReadOnlyCollection<RangePositionInfo>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2924DAC Offset: 0x2924DAC VA: 0x2924DAC
	|-ReadOnlyCollection<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2925E50 Offset: 0x2925E50 VA: 0x2925E50
	|-ReadOnlyCollection<TexturePacker.SpriteData>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2926F2C Offset: 0x2926F2C VA: 0x2926F2C
	|-ReadOnlyCollection<Settings.NotificationProfile>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2927F14 Offset: 0x2927F14 VA: 0x2927F14
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2928EEC Offset: 0x2928EEC VA: 0x2928EEC
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2929ED4 Offset: 0x2929ED4 VA: 0x2929ED4
	|-ReadOnlyCollection<Color32>.System.Collections.IList.set_Item
	|
	|-RVA: 0x292AEE4 Offset: 0x292AEE4 VA: 0x292AEE4
	|-ReadOnlyCollection<Color>.System.Collections.IList.set_Item
	|
	|-RVA: 0x292BFA8 Offset: 0x292BFA8 VA: 0x292BFA8
	|-ReadOnlyCollection<RaycastResult>.System.Collections.IList.set_Item
	|
	|-RVA: 0x292CFC0 Offset: 0x292CFC0 VA: 0x292CFC0
	|-ReadOnlyCollection<RenderGraphMutableResource>.System.Collections.IList.set_Item
	|
	|-RVA: 0x292DF9C Offset: 0x292DF9C VA: 0x292DF9C
	|-ReadOnlyCollection<RenderGraphResource>.System.Collections.IList.set_Item
	|
	|-RVA: 0x292F038 Offset: 0x292F038 VA: 0x292F038
	|-ReadOnlyCollection<ContourVertex>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29300EC Offset: 0x29300EC VA: 0x29300EC
	|-ReadOnlyCollection<ShadowUtility.Edge>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29310E0 Offset: 0x29310E0 VA: 0x29310E0
	|-ReadOnlyCollection<GradientAlphaKey>.System.Collections.IList.set_Item
	|
	|-RVA: 0x293217C Offset: 0x293217C VA: 0x293217C
	|-ReadOnlyCollection<GradientColorKey>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2933230 Offset: 0x2933230 VA: 0x2933230
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2934224 Offset: 0x2934224 VA: 0x2934224
	|-ReadOnlyCollection<Playable>.System.Collections.IList.set_Item
	|
	|-RVA: 0x27CA4C8 Offset: 0x27CA4C8 VA: 0x27CA4C8
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.IList.set_Item
	|
	|-RVA: 0x27CB4E0 Offset: 0x27CB4E0 VA: 0x27CB4E0
	|-ReadOnlyCollection<Quaternion>.System.Collections.IList.set_Item
	|
	|-RVA: 0x27CC59C Offset: 0x27CC59C VA: 0x27CC59C
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.IList.set_Item
	|
	|-RVA: 0x27CD59C Offset: 0x27CD59C VA: 0x27CD59C
	|-ReadOnlyCollection<ShaderTagId>.System.Collections.IList.set_Item
	|
	|-RVA: 0x27CE574 Offset: 0x27CE574 VA: 0x27CE574
	|-ReadOnlyCollection<GlyphRect>.System.Collections.IList.set_Item
	|
	|-RVA: 0x27CF628 Offset: 0x27CF628 VA: 0x27CF628
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.set_Item
	|
	|-RVA: 0x27D06E4 Offset: 0x27D06E4 VA: 0x27D06E4
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.IList.set_Item
	|
	|-RVA: 0x27D1798 Offset: 0x27D1798 VA: 0x27D1798
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x27D284C Offset: 0x27D284C VA: 0x27D284C
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.set_Item
	|
	|-RVA: 0x27D3864 Offset: 0x27D3864 VA: 0x27D3864
	|-ReadOnlyCollection<UICharInfo>.System.Collections.IList.set_Item
	|
	|-RVA: 0x27D4850 Offset: 0x27D4850 VA: 0x27D4850
	|-ReadOnlyCollection<UILineInfo>.System.Collections.IList.set_Item
	|
	|-RVA: 0x27D590C Offset: 0x27D590C VA: 0x27D590C
	|-ReadOnlyCollection<UIVertex>.System.Collections.IList.set_Item
	|
	|-RVA: 0x27D69C8 Offset: 0x27D69C8 VA: 0x27D69C8
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.set_Item
	|
	|-RVA: 0x27D79B8 Offset: 0x27D79B8 VA: 0x27D79B8
	|-ReadOnlyCollection<Vector2>.System.Collections.IList.set_Item
	|
	|-RVA: 0x27D89B8 Offset: 0x27D89B8 VA: 0x27D89B8
	|-ReadOnlyCollection<Vector3>.System.Collections.IList.set_Item
	|
	|-RVA: 0x27D99DC Offset: 0x27D99DC VA: 0x27D99DC
	|-ReadOnlyCollection<Vector4>.System.Collections.IList.set_Item
	|
	|-RVA: 0x27DAA88 Offset: 0x27DAA88 VA: 0x27DAA88
	|-ReadOnlyCollection<paragraph>.System.Collections.IList.set_Item
	*/

	// RVA: -1 Offset: -1 Slot: 20
	private int System.Collections.IList.Add(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26953FC Offset: 0x26953FC VA: 0x26953FC
	|-ReadOnlyCollection<BidStackData>.System.Collections.IList.Add
	|
	|-RVA: 0x26963F0 Offset: 0x26963F0 VA: 0x26963F0
	|-ReadOnlyCollection<ButtonInfo>.System.Collections.IList.Add
	|
	|-RVA: 0x2697494 Offset: 0x2697494 VA: 0x2697494
	|-ReadOnlyCollection<CandleChartData.CandleValue>.System.Collections.IList.Add
	|
	|-RVA: 0x2698488 Offset: 0x2698488 VA: 0x2698488
	|-ReadOnlyCollection<DoubleVector2>.System.Collections.IList.Add
	|
	|-RVA: 0x2699490 Offset: 0x2699490 VA: 0x2699490
	|-ReadOnlyCollection<DoubleVector3>.System.Collections.IList.Add
	|
	|-RVA: 0x269A558 Offset: 0x269A558 VA: 0x269A558
	|-ReadOnlyCollection<MixedSeriesGenericValue>.System.Collections.IList.Add
	|
	|-RVA: 0x269B540 Offset: 0x269B540 VA: 0x269B540
	|-ReadOnlyCollection<ChosenLeague.ClubValue>.System.Collections.IList.Add
	|
	|-RVA: 0x269C518 Offset: 0x269C518 VA: 0x269C518
	|-ReadOnlyCollection<CameraState.CustomBlendable>.System.Collections.IList.Add
	|
	|-RVA: 0x269D4E8 Offset: 0x269D4E8 VA: 0x269D4E8
	|-ReadOnlyCollection<CinemachineClearShot.Pair>.System.Collections.IList.Add
	|
	|-RVA: 0x269E4B0 Offset: 0x269E4B0 VA: 0x269E4B0
	|-ReadOnlyCollection<CinemachineStateDrivenCamera.HashPair>.System.Collections.IList.Add
	|
	|-RVA: 0x269F4A0 Offset: 0x269F4A0 VA: 0x269F4A0
	|-ReadOnlyCollection<CupTeamsInfo>.System.Collections.IList.Add
	|
	|-RVA: 0x26A0550 Offset: 0x26A0550 VA: 0x26A0550
	|-ReadOnlyCollection<GifImageDesc>.System.Collections.IList.Add
	|
	|-RVA: 0x26A1534 Offset: 0x26A1534 VA: 0x26A1534
	|-ReadOnlyCollection<LeagueWeekNumInfo>.System.Collections.IList.Add
	|
	|-RVA: 0x2996BDC Offset: 0x2996BDC VA: 0x2996BDC
	|-ReadOnlyCollection<JsonPosition>.System.Collections.IList.Add
	|
	|-RVA: 0x2997BCC Offset: 0x2997BCC VA: 0x2997BCC
	|-ReadOnlyCollection<StructMultiKey<object, object>>.System.Collections.IList.Add
	|
	|-RVA: 0x2998C70 Offset: 0x2998C70 VA: 0x2998C70
	|-ReadOnlyCollection<BIHNode>.System.Collections.IList.Add
	|
	|-RVA: 0x2999D24 Offset: 0x2999D24 VA: 0x2999D24
	|-ReadOnlyCollection<DFNode>.System.Collections.IList.Add
	|
	|-RVA: 0x299AD08 Offset: 0x299AD08 VA: 0x299AD08
	|-ReadOnlyCollection<HalfEdgeMesh.Face>.System.Collections.IList.Add
	|
	|-RVA: 0x299BDA4 Offset: 0x299BDA4 VA: 0x299BDA4
	|-ReadOnlyCollection<HalfEdgeMesh.HalfEdge>.System.Collections.IList.Add
	|
	|-RVA: 0x299CE58 Offset: 0x299CE58 VA: 0x299CE58
	|-ReadOnlyCollection<HalfEdgeMesh.Vertex>.System.Collections.IList.Add
	|
	|-RVA: 0x299DE48 Offset: 0x299DE48 VA: 0x299DE48
	|-ReadOnlyCollection<StructuralConstraint>.System.Collections.IList.Add
	|
	|-RVA: 0x299EE9C Offset: 0x299EE9C VA: 0x299EE9C
	|-ReadOnlyCollection<PlayerConcernDebug.ClubConcernCount>.System.Collections.IList.Add
	|
	|-RVA: 0x299FE7C Offset: 0x299FE7C VA: 0x299FE7C
	|-ReadOnlyCollection<SQLiteConnection.IndexedColumn>.System.Collections.IList.Add
	|
	|-RVA: 0x29A0E54 Offset: 0x29A0E54 VA: 0x29A0E54
	|-ReadOnlyCollection<bool>.System.Collections.IList.Add
	|
	|-RVA: 0x29A1E1C Offset: 0x29A1E1C VA: 0x29A1E1C
	|-ReadOnlyCollection<byte>.System.Collections.IList.Add
	|
	|-RVA: 0x29A2DE4 Offset: 0x29A2DE4 VA: 0x29A2DE4
	|-ReadOnlyCollection<char>.System.Collections.IList.Add
	|
	|-RVA: 0x29A3DBC Offset: 0x29A3DBC VA: 0x29A3DBC
	|-ReadOnlyCollection<DictionaryEntry>.System.Collections.IList.Add
	|
	|-RVA: 0x29A4D9C Offset: 0x29A4D9C VA: 0x29A4D9C
	|-ReadOnlyCollection<KeyValuePair<DateTime, object>>.System.Collections.IList.Add
	|
	|-RVA: 0x29A5D7C Offset: 0x29A5D7C VA: 0x29A5D7C
	|-ReadOnlyCollection<KeyValuePair<short, object>>.System.Collections.IList.Add
	|
	|-RVA: 0x29A6D4C Offset: 0x29A6D4C VA: 0x29A6D4C
	|-ReadOnlyCollection<KeyValuePair<int, byte>>.System.Collections.IList.Add
	|
	|-RVA: 0x29A7D24 Offset: 0x29A7D24 VA: 0x29A7D24
	|-ReadOnlyCollection<KeyValuePair<int, DateTime>>.System.Collections.IList.Add
	|
	|-RVA: 0x29A8CF4 Offset: 0x29A8CF4 VA: 0x29A8CF4
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.IList.Add
	|
	|-RVA: 0x29A9CBC Offset: 0x29A9CBC VA: 0x29A9CBC
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.IList.Add
	|
	|-RVA: 0x29AAC94 Offset: 0x29AAC94 VA: 0x29AAC94
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.IList.Add
	|
	|-RVA: 0x29ABC64 Offset: 0x29ABC64 VA: 0x29ABC64
	|-ReadOnlyCollection<KeyValuePair<int, float>>.System.Collections.IList.Add
	|
	|-RVA: 0x29ACC3C Offset: 0x29ACC3C VA: 0x29ACC3C
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.IList.Add
	|
	|-RVA: 0x29ADC1C Offset: 0x29ADC1C VA: 0x29ADC1C
	|-ReadOnlyCollection<KeyValuePair<object, float>>.System.Collections.IList.Add
	|
	|-RVA: 0x29AEBEC Offset: 0x29AEBEC VA: 0x29AEBEC
	|-ReadOnlyCollection<KeyValuePair<float, int>>.System.Collections.IList.Add
	|
	|-RVA: 0x29AFBB4 Offset: 0x29AFBB4 VA: 0x29AFBB4
	|-ReadOnlyCollection<DateTime>.System.Collections.IList.Add
	|
	|-RVA: 0x29B0B8C Offset: 0x29B0B8C VA: 0x29B0B8C
	|-ReadOnlyCollection<DateTimeOffset>.System.Collections.IList.Add
	|
	|-RVA: 0x29B1B6C Offset: 0x29B1B6C VA: 0x29B1B6C
	|-ReadOnlyCollection<Decimal>.System.Collections.IList.Add
	|
	|-RVA: 0x29B2B3C Offset: 0x29B2B3C VA: 0x29B2B3C
	|-ReadOnlyCollection<double>.System.Collections.IList.Add
	|
	|-RVA: 0x29B3B14 Offset: 0x29B3B14 VA: 0x29B3B14
	|-ReadOnlyCollection<ZipGenericExtraField>.System.Collections.IList.Add
	|
	|-RVA: 0x29B4AE4 Offset: 0x29B4AE4 VA: 0x29B4AE4
	|-ReadOnlyCollection<short>.System.Collections.IList.Add
	|
	|-RVA: 0x29B5AAC Offset: 0x29B5AAC VA: 0x29B5AAC
	|-ReadOnlyCollection<int>.System.Collections.IList.Add
	|
	|-RVA: 0x2914FB4 Offset: 0x2914FB4 VA: 0x2914FB4
	|-ReadOnlyCollection<Int32Enum>.System.Collections.IList.Add
	|
	|-RVA: 0x2915F7C Offset: 0x2915F7C VA: 0x2915F7C
	|-ReadOnlyCollection<long>.System.Collections.IList.Add
	|
	|-RVA: 0x2916F44 Offset: 0x2916F44 VA: 0x2916F44
	|-ReadOnlyCollection<IntPtr>.System.Collections.IList.Add
	|
	|-RVA: 0x2917F1C Offset: 0x2917F1C VA: 0x2917F1C
	|-ReadOnlyCollection<InterpretedFrameInfo>.System.Collections.IList.Add
	|
	|-RVA: 0x2918E84 Offset: 0x2918E84 VA: 0x2918E84
	|-ReadOnlyCollection<object>.System.Collections.IList.Add
	|
	|-RVA: 0x2919EC4 Offset: 0x2919EC4 VA: 0x2919EC4
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.IList.Add
	|
	|-RVA: 0x291AEB4 Offset: 0x291AEB4 VA: 0x291AEB4
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.IList.Add
	|
	|-RVA: 0x291BE84 Offset: 0x291BE84 VA: 0x291BE84
	|-ReadOnlyCollection<sbyte>.System.Collections.IList.Add
	|
	|-RVA: 0x291CE4C Offset: 0x291CE4C VA: 0x291CE4C
	|-ReadOnlyCollection<float>.System.Collections.IList.Add
	|
	|-RVA: 0x291DE14 Offset: 0x291DE14 VA: 0x291DE14
	|-ReadOnlyCollection<TimeSpan>.System.Collections.IList.Add
	|
	|-RVA: 0x291EDDC Offset: 0x291EDDC VA: 0x291EDDC
	|-ReadOnlyCollection<ushort>.System.Collections.IList.Add
	|
	|-RVA: 0x291FDA4 Offset: 0x291FDA4 VA: 0x291FDA4
	|-ReadOnlyCollection<uint>.System.Collections.IList.Add
	|
	|-RVA: 0x2920D6C Offset: 0x2920D6C VA: 0x2920D6C
	|-ReadOnlyCollection<ulong>.System.Collections.IList.Add
	|
	|-RVA: 0x2921D44 Offset: 0x2921D44 VA: 0x2921D44
	|-ReadOnlyCollection<ValueTuple<int, object>>.System.Collections.IList.Add
	|
	|-RVA: 0x2922DE8 Offset: 0x2922DE8 VA: 0x2922DE8
	|-ReadOnlyCollection<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.IList.Add
	|
	|-RVA: 0x2923DD8 Offset: 0x2923DD8 VA: 0x2923DD8
	|-ReadOnlyCollection<RangePositionInfo>.System.Collections.IList.Add
	|
	|-RVA: 0x2924DB8 Offset: 0x2924DB8 VA: 0x2924DB8
	|-ReadOnlyCollection<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.IList.Add
	|
	|-RVA: 0x2925E5C Offset: 0x2925E5C VA: 0x2925E5C
	|-ReadOnlyCollection<TexturePacker.SpriteData>.System.Collections.IList.Add
	|
	|-RVA: 0x2926F38 Offset: 0x2926F38 VA: 0x2926F38
	|-ReadOnlyCollection<Settings.NotificationProfile>.System.Collections.IList.Add
	|
	|-RVA: 0x2927F20 Offset: 0x2927F20 VA: 0x2927F20
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.IList.Add
	|
	|-RVA: 0x2928EF8 Offset: 0x2928EF8 VA: 0x2928EF8
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.IList.Add
	|
	|-RVA: 0x2929EE0 Offset: 0x2929EE0 VA: 0x2929EE0
	|-ReadOnlyCollection<Color32>.System.Collections.IList.Add
	|
	|-RVA: 0x292AEF0 Offset: 0x292AEF0 VA: 0x292AEF0
	|-ReadOnlyCollection<Color>.System.Collections.IList.Add
	|
	|-RVA: 0x292BFB4 Offset: 0x292BFB4 VA: 0x292BFB4
	|-ReadOnlyCollection<RaycastResult>.System.Collections.IList.Add
	|
	|-RVA: 0x292CFCC Offset: 0x292CFCC VA: 0x292CFCC
	|-ReadOnlyCollection<RenderGraphMutableResource>.System.Collections.IList.Add
	|
	|-RVA: 0x292DFA8 Offset: 0x292DFA8 VA: 0x292DFA8
	|-ReadOnlyCollection<RenderGraphResource>.System.Collections.IList.Add
	|
	|-RVA: 0x292F044 Offset: 0x292F044 VA: 0x292F044
	|-ReadOnlyCollection<ContourVertex>.System.Collections.IList.Add
	|
	|-RVA: 0x29300F8 Offset: 0x29300F8 VA: 0x29300F8
	|-ReadOnlyCollection<ShadowUtility.Edge>.System.Collections.IList.Add
	|
	|-RVA: 0x29310EC Offset: 0x29310EC VA: 0x29310EC
	|-ReadOnlyCollection<GradientAlphaKey>.System.Collections.IList.Add
	|
	|-RVA: 0x2932188 Offset: 0x2932188 VA: 0x2932188
	|-ReadOnlyCollection<GradientColorKey>.System.Collections.IList.Add
	|
	|-RVA: 0x293323C Offset: 0x293323C VA: 0x293323C
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.IList.Add
	|
	|-RVA: 0x2934230 Offset: 0x2934230 VA: 0x2934230
	|-ReadOnlyCollection<Playable>.System.Collections.IList.Add
	|
	|-RVA: 0x27CA4D4 Offset: 0x27CA4D4 VA: 0x27CA4D4
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.IList.Add
	|
	|-RVA: 0x27CB4EC Offset: 0x27CB4EC VA: 0x27CB4EC
	|-ReadOnlyCollection<Quaternion>.System.Collections.IList.Add
	|
	|-RVA: 0x27CC5A8 Offset: 0x27CC5A8 VA: 0x27CC5A8
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.IList.Add
	|
	|-RVA: 0x27CD5A8 Offset: 0x27CD5A8 VA: 0x27CD5A8
	|-ReadOnlyCollection<ShaderTagId>.System.Collections.IList.Add
	|
	|-RVA: 0x27CE580 Offset: 0x27CE580 VA: 0x27CE580
	|-ReadOnlyCollection<GlyphRect>.System.Collections.IList.Add
	|
	|-RVA: 0x27CF634 Offset: 0x27CF634 VA: 0x27CF634
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.Add
	|
	|-RVA: 0x27D06F0 Offset: 0x27D06F0 VA: 0x27D06F0
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.IList.Add
	|
	|-RVA: 0x27D17A4 Offset: 0x27D17A4 VA: 0x27D17A4
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.IList.Add
	|
	|-RVA: 0x27D2858 Offset: 0x27D2858 VA: 0x27D2858
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.Add
	|
	|-RVA: 0x27D3870 Offset: 0x27D3870 VA: 0x27D3870
	|-ReadOnlyCollection<UICharInfo>.System.Collections.IList.Add
	|
	|-RVA: 0x27D485C Offset: 0x27D485C VA: 0x27D485C
	|-ReadOnlyCollection<UILineInfo>.System.Collections.IList.Add
	|
	|-RVA: 0x27D5918 Offset: 0x27D5918 VA: 0x27D5918
	|-ReadOnlyCollection<UIVertex>.System.Collections.IList.Add
	|
	|-RVA: 0x27D69D4 Offset: 0x27D69D4 VA: 0x27D69D4
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.Add
	|
	|-RVA: 0x27D79C4 Offset: 0x27D79C4 VA: 0x27D79C4
	|-ReadOnlyCollection<Vector2>.System.Collections.IList.Add
	|
	|-RVA: 0x27D89C4 Offset: 0x27D89C4 VA: 0x27D89C4
	|-ReadOnlyCollection<Vector3>.System.Collections.IList.Add
	|
	|-RVA: 0x27D99E8 Offset: 0x27D99E8 VA: 0x27D99E8
	|-ReadOnlyCollection<Vector4>.System.Collections.IList.Add
	|
	|-RVA: 0x27DAA94 Offset: 0x27DAA94 VA: 0x27DAA94
	|-ReadOnlyCollection<paragraph>.System.Collections.IList.Add
	*/

	// RVA: -1 Offset: -1 Slot: 22
	private void System.Collections.IList.Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x269541C Offset: 0x269541C VA: 0x269541C
	|-ReadOnlyCollection<BidStackData>.System.Collections.IList.Clear
	|
	|-RVA: 0x2696410 Offset: 0x2696410 VA: 0x2696410
	|-ReadOnlyCollection<ButtonInfo>.System.Collections.IList.Clear
	|
	|-RVA: 0x26974B4 Offset: 0x26974B4 VA: 0x26974B4
	|-ReadOnlyCollection<CandleChartData.CandleValue>.System.Collections.IList.Clear
	|
	|-RVA: 0x26984A8 Offset: 0x26984A8 VA: 0x26984A8
	|-ReadOnlyCollection<DoubleVector2>.System.Collections.IList.Clear
	|
	|-RVA: 0x26994B0 Offset: 0x26994B0 VA: 0x26994B0
	|-ReadOnlyCollection<DoubleVector3>.System.Collections.IList.Clear
	|
	|-RVA: 0x269A578 Offset: 0x269A578 VA: 0x269A578
	|-ReadOnlyCollection<MixedSeriesGenericValue>.System.Collections.IList.Clear
	|
	|-RVA: 0x269B560 Offset: 0x269B560 VA: 0x269B560
	|-ReadOnlyCollection<ChosenLeague.ClubValue>.System.Collections.IList.Clear
	|
	|-RVA: 0x269C538 Offset: 0x269C538 VA: 0x269C538
	|-ReadOnlyCollection<CameraState.CustomBlendable>.System.Collections.IList.Clear
	|
	|-RVA: 0x269D508 Offset: 0x269D508 VA: 0x269D508
	|-ReadOnlyCollection<CinemachineClearShot.Pair>.System.Collections.IList.Clear
	|
	|-RVA: 0x269E4D0 Offset: 0x269E4D0 VA: 0x269E4D0
	|-ReadOnlyCollection<CinemachineStateDrivenCamera.HashPair>.System.Collections.IList.Clear
	|
	|-RVA: 0x269F4C0 Offset: 0x269F4C0 VA: 0x269F4C0
	|-ReadOnlyCollection<CupTeamsInfo>.System.Collections.IList.Clear
	|
	|-RVA: 0x26A0570 Offset: 0x26A0570 VA: 0x26A0570
	|-ReadOnlyCollection<GifImageDesc>.System.Collections.IList.Clear
	|
	|-RVA: 0x26A1554 Offset: 0x26A1554 VA: 0x26A1554
	|-ReadOnlyCollection<LeagueWeekNumInfo>.System.Collections.IList.Clear
	|
	|-RVA: 0x2996BFC Offset: 0x2996BFC VA: 0x2996BFC
	|-ReadOnlyCollection<JsonPosition>.System.Collections.IList.Clear
	|
	|-RVA: 0x2997BEC Offset: 0x2997BEC VA: 0x2997BEC
	|-ReadOnlyCollection<StructMultiKey<object, object>>.System.Collections.IList.Clear
	|
	|-RVA: 0x2998C90 Offset: 0x2998C90 VA: 0x2998C90
	|-ReadOnlyCollection<BIHNode>.System.Collections.IList.Clear
	|
	|-RVA: 0x2999D44 Offset: 0x2999D44 VA: 0x2999D44
	|-ReadOnlyCollection<DFNode>.System.Collections.IList.Clear
	|
	|-RVA: 0x299AD28 Offset: 0x299AD28 VA: 0x299AD28
	|-ReadOnlyCollection<HalfEdgeMesh.Face>.System.Collections.IList.Clear
	|
	|-RVA: 0x299BDC4 Offset: 0x299BDC4 VA: 0x299BDC4
	|-ReadOnlyCollection<HalfEdgeMesh.HalfEdge>.System.Collections.IList.Clear
	|
	|-RVA: 0x299CE78 Offset: 0x299CE78 VA: 0x299CE78
	|-ReadOnlyCollection<HalfEdgeMesh.Vertex>.System.Collections.IList.Clear
	|
	|-RVA: 0x299DE68 Offset: 0x299DE68 VA: 0x299DE68
	|-ReadOnlyCollection<StructuralConstraint>.System.Collections.IList.Clear
	|
	|-RVA: 0x299EEBC Offset: 0x299EEBC VA: 0x299EEBC
	|-ReadOnlyCollection<PlayerConcernDebug.ClubConcernCount>.System.Collections.IList.Clear
	|
	|-RVA: 0x299FE9C Offset: 0x299FE9C VA: 0x299FE9C
	|-ReadOnlyCollection<SQLiteConnection.IndexedColumn>.System.Collections.IList.Clear
	|
	|-RVA: 0x29A0E74 Offset: 0x29A0E74 VA: 0x29A0E74
	|-ReadOnlyCollection<bool>.System.Collections.IList.Clear
	|
	|-RVA: 0x29A1E3C Offset: 0x29A1E3C VA: 0x29A1E3C
	|-ReadOnlyCollection<byte>.System.Collections.IList.Clear
	|
	|-RVA: 0x29A2E04 Offset: 0x29A2E04 VA: 0x29A2E04
	|-ReadOnlyCollection<char>.System.Collections.IList.Clear
	|
	|-RVA: 0x29A3DDC Offset: 0x29A3DDC VA: 0x29A3DDC
	|-ReadOnlyCollection<DictionaryEntry>.System.Collections.IList.Clear
	|
	|-RVA: 0x29A4DBC Offset: 0x29A4DBC VA: 0x29A4DBC
	|-ReadOnlyCollection<KeyValuePair<DateTime, object>>.System.Collections.IList.Clear
	|
	|-RVA: 0x29A5D9C Offset: 0x29A5D9C VA: 0x29A5D9C
	|-ReadOnlyCollection<KeyValuePair<short, object>>.System.Collections.IList.Clear
	|
	|-RVA: 0x29A6D6C Offset: 0x29A6D6C VA: 0x29A6D6C
	|-ReadOnlyCollection<KeyValuePair<int, byte>>.System.Collections.IList.Clear
	|
	|-RVA: 0x29A7D44 Offset: 0x29A7D44 VA: 0x29A7D44
	|-ReadOnlyCollection<KeyValuePair<int, DateTime>>.System.Collections.IList.Clear
	|
	|-RVA: 0x29A8D14 Offset: 0x29A8D14 VA: 0x29A8D14
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.IList.Clear
	|
	|-RVA: 0x29A9CDC Offset: 0x29A9CDC VA: 0x29A9CDC
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.IList.Clear
	|
	|-RVA: 0x29AACB4 Offset: 0x29AACB4 VA: 0x29AACB4
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.IList.Clear
	|
	|-RVA: 0x29ABC84 Offset: 0x29ABC84 VA: 0x29ABC84
	|-ReadOnlyCollection<KeyValuePair<int, float>>.System.Collections.IList.Clear
	|
	|-RVA: 0x29ACC5C Offset: 0x29ACC5C VA: 0x29ACC5C
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.IList.Clear
	|
	|-RVA: 0x29ADC3C Offset: 0x29ADC3C VA: 0x29ADC3C
	|-ReadOnlyCollection<KeyValuePair<object, float>>.System.Collections.IList.Clear
	|
	|-RVA: 0x29AEC0C Offset: 0x29AEC0C VA: 0x29AEC0C
	|-ReadOnlyCollection<KeyValuePair<float, int>>.System.Collections.IList.Clear
	|
	|-RVA: 0x29AFBD4 Offset: 0x29AFBD4 VA: 0x29AFBD4
	|-ReadOnlyCollection<DateTime>.System.Collections.IList.Clear
	|
	|-RVA: 0x29B0BAC Offset: 0x29B0BAC VA: 0x29B0BAC
	|-ReadOnlyCollection<DateTimeOffset>.System.Collections.IList.Clear
	|
	|-RVA: 0x29B1B8C Offset: 0x29B1B8C VA: 0x29B1B8C
	|-ReadOnlyCollection<Decimal>.System.Collections.IList.Clear
	|
	|-RVA: 0x29B2B5C Offset: 0x29B2B5C VA: 0x29B2B5C
	|-ReadOnlyCollection<double>.System.Collections.IList.Clear
	|
	|-RVA: 0x29B3B34 Offset: 0x29B3B34 VA: 0x29B3B34
	|-ReadOnlyCollection<ZipGenericExtraField>.System.Collections.IList.Clear
	|
	|-RVA: 0x29B4B04 Offset: 0x29B4B04 VA: 0x29B4B04
	|-ReadOnlyCollection<short>.System.Collections.IList.Clear
	|
	|-RVA: 0x29B5ACC Offset: 0x29B5ACC VA: 0x29B5ACC
	|-ReadOnlyCollection<int>.System.Collections.IList.Clear
	|
	|-RVA: 0x2914FD4 Offset: 0x2914FD4 VA: 0x2914FD4
	|-ReadOnlyCollection<Int32Enum>.System.Collections.IList.Clear
	|
	|-RVA: 0x2915F9C Offset: 0x2915F9C VA: 0x2915F9C
	|-ReadOnlyCollection<long>.System.Collections.IList.Clear
	|
	|-RVA: 0x2916F64 Offset: 0x2916F64 VA: 0x2916F64
	|-ReadOnlyCollection<IntPtr>.System.Collections.IList.Clear
	|
	|-RVA: 0x2917F3C Offset: 0x2917F3C VA: 0x2917F3C
	|-ReadOnlyCollection<InterpretedFrameInfo>.System.Collections.IList.Clear
	|
	|-RVA: 0x2918EA4 Offset: 0x2918EA4 VA: 0x2918EA4
	|-ReadOnlyCollection<object>.System.Collections.IList.Clear
	|
	|-RVA: 0x2919EE4 Offset: 0x2919EE4 VA: 0x2919EE4
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.IList.Clear
	|
	|-RVA: 0x291AED4 Offset: 0x291AED4 VA: 0x291AED4
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.IList.Clear
	|
	|-RVA: 0x291BEA4 Offset: 0x291BEA4 VA: 0x291BEA4
	|-ReadOnlyCollection<sbyte>.System.Collections.IList.Clear
	|
	|-RVA: 0x291CE6C Offset: 0x291CE6C VA: 0x291CE6C
	|-ReadOnlyCollection<float>.System.Collections.IList.Clear
	|
	|-RVA: 0x291DE34 Offset: 0x291DE34 VA: 0x291DE34
	|-ReadOnlyCollection<TimeSpan>.System.Collections.IList.Clear
	|
	|-RVA: 0x291EDFC Offset: 0x291EDFC VA: 0x291EDFC
	|-ReadOnlyCollection<ushort>.System.Collections.IList.Clear
	|
	|-RVA: 0x291FDC4 Offset: 0x291FDC4 VA: 0x291FDC4
	|-ReadOnlyCollection<uint>.System.Collections.IList.Clear
	|
	|-RVA: 0x2920D8C Offset: 0x2920D8C VA: 0x2920D8C
	|-ReadOnlyCollection<ulong>.System.Collections.IList.Clear
	|
	|-RVA: 0x2921D64 Offset: 0x2921D64 VA: 0x2921D64
	|-ReadOnlyCollection<ValueTuple<int, object>>.System.Collections.IList.Clear
	|
	|-RVA: 0x2922E08 Offset: 0x2922E08 VA: 0x2922E08
	|-ReadOnlyCollection<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.IList.Clear
	|
	|-RVA: 0x2923DF8 Offset: 0x2923DF8 VA: 0x2923DF8
	|-ReadOnlyCollection<RangePositionInfo>.System.Collections.IList.Clear
	|
	|-RVA: 0x2924DD8 Offset: 0x2924DD8 VA: 0x2924DD8
	|-ReadOnlyCollection<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.IList.Clear
	|
	|-RVA: 0x2925E7C Offset: 0x2925E7C VA: 0x2925E7C
	|-ReadOnlyCollection<TexturePacker.SpriteData>.System.Collections.IList.Clear
	|
	|-RVA: 0x2926F58 Offset: 0x2926F58 VA: 0x2926F58
	|-ReadOnlyCollection<Settings.NotificationProfile>.System.Collections.IList.Clear
	|
	|-RVA: 0x2927F40 Offset: 0x2927F40 VA: 0x2927F40
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.IList.Clear
	|
	|-RVA: 0x2928F18 Offset: 0x2928F18 VA: 0x2928F18
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.IList.Clear
	|
	|-RVA: 0x2929F00 Offset: 0x2929F00 VA: 0x2929F00
	|-ReadOnlyCollection<Color32>.System.Collections.IList.Clear
	|
	|-RVA: 0x292AF10 Offset: 0x292AF10 VA: 0x292AF10
	|-ReadOnlyCollection<Color>.System.Collections.IList.Clear
	|
	|-RVA: 0x292BFD4 Offset: 0x292BFD4 VA: 0x292BFD4
	|-ReadOnlyCollection<RaycastResult>.System.Collections.IList.Clear
	|
	|-RVA: 0x292CFEC Offset: 0x292CFEC VA: 0x292CFEC
	|-ReadOnlyCollection<RenderGraphMutableResource>.System.Collections.IList.Clear
	|
	|-RVA: 0x292DFC8 Offset: 0x292DFC8 VA: 0x292DFC8
	|-ReadOnlyCollection<RenderGraphResource>.System.Collections.IList.Clear
	|
	|-RVA: 0x292F064 Offset: 0x292F064 VA: 0x292F064
	|-ReadOnlyCollection<ContourVertex>.System.Collections.IList.Clear
	|
	|-RVA: 0x2930118 Offset: 0x2930118 VA: 0x2930118
	|-ReadOnlyCollection<ShadowUtility.Edge>.System.Collections.IList.Clear
	|
	|-RVA: 0x293110C Offset: 0x293110C VA: 0x293110C
	|-ReadOnlyCollection<GradientAlphaKey>.System.Collections.IList.Clear
	|
	|-RVA: 0x29321A8 Offset: 0x29321A8 VA: 0x29321A8
	|-ReadOnlyCollection<GradientColorKey>.System.Collections.IList.Clear
	|
	|-RVA: 0x293325C Offset: 0x293325C VA: 0x293325C
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.IList.Clear
	|
	|-RVA: 0x2934250 Offset: 0x2934250 VA: 0x2934250
	|-ReadOnlyCollection<Playable>.System.Collections.IList.Clear
	|
	|-RVA: 0x27CA4F4 Offset: 0x27CA4F4 VA: 0x27CA4F4
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.IList.Clear
	|
	|-RVA: 0x27CB50C Offset: 0x27CB50C VA: 0x27CB50C
	|-ReadOnlyCollection<Quaternion>.System.Collections.IList.Clear
	|
	|-RVA: 0x27CC5C8 Offset: 0x27CC5C8 VA: 0x27CC5C8
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.IList.Clear
	|
	|-RVA: 0x27CD5C8 Offset: 0x27CD5C8 VA: 0x27CD5C8
	|-ReadOnlyCollection<ShaderTagId>.System.Collections.IList.Clear
	|
	|-RVA: 0x27CE5A0 Offset: 0x27CE5A0 VA: 0x27CE5A0
	|-ReadOnlyCollection<GlyphRect>.System.Collections.IList.Clear
	|
	|-RVA: 0x27CF654 Offset: 0x27CF654 VA: 0x27CF654
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.Clear
	|
	|-RVA: 0x27D0710 Offset: 0x27D0710 VA: 0x27D0710
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.IList.Clear
	|
	|-RVA: 0x27D17C4 Offset: 0x27D17C4 VA: 0x27D17C4
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.IList.Clear
	|
	|-RVA: 0x27D2878 Offset: 0x27D2878 VA: 0x27D2878
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.Clear
	|
	|-RVA: 0x27D3890 Offset: 0x27D3890 VA: 0x27D3890
	|-ReadOnlyCollection<UICharInfo>.System.Collections.IList.Clear
	|
	|-RVA: 0x27D487C Offset: 0x27D487C VA: 0x27D487C
	|-ReadOnlyCollection<UILineInfo>.System.Collections.IList.Clear
	|
	|-RVA: 0x27D5938 Offset: 0x27D5938 VA: 0x27D5938
	|-ReadOnlyCollection<UIVertex>.System.Collections.IList.Clear
	|
	|-RVA: 0x27D69F4 Offset: 0x27D69F4 VA: 0x27D69F4
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.Clear
	|
	|-RVA: 0x27D79E4 Offset: 0x27D79E4 VA: 0x27D79E4
	|-ReadOnlyCollection<Vector2>.System.Collections.IList.Clear
	|
	|-RVA: 0x27D89E4 Offset: 0x27D89E4 VA: 0x27D89E4
	|-ReadOnlyCollection<Vector3>.System.Collections.IList.Clear
	|
	|-RVA: 0x27D9A08 Offset: 0x27D9A08 VA: 0x27D9A08
	|-ReadOnlyCollection<Vector4>.System.Collections.IList.Clear
	|
	|-RVA: 0x27DAAB4 Offset: 0x27DAAB4 VA: 0x27DAAB4
	|-ReadOnlyCollection<paragraph>.System.Collections.IList.Clear
	*/

	// RVA: -1 Offset: -1
	private static bool IsCompatibleObject(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2695428 Offset: 0x2695428 VA: 0x2695428
	|-ReadOnlyCollection<BidStackData>.IsCompatibleObject
	|
	|-RVA: 0x269641C Offset: 0x269641C VA: 0x269641C
	|-ReadOnlyCollection<ButtonInfo>.IsCompatibleObject
	|
	|-RVA: 0x26974C0 Offset: 0x26974C0 VA: 0x26974C0
	|-ReadOnlyCollection<CandleChartData.CandleValue>.IsCompatibleObject
	|
	|-RVA: 0x26984B4 Offset: 0x26984B4 VA: 0x26984B4
	|-ReadOnlyCollection<DoubleVector2>.IsCompatibleObject
	|
	|-RVA: 0x26994BC Offset: 0x26994BC VA: 0x26994BC
	|-ReadOnlyCollection<DoubleVector3>.IsCompatibleObject
	|
	|-RVA: 0x269A584 Offset: 0x269A584 VA: 0x269A584
	|-ReadOnlyCollection<MixedSeriesGenericValue>.IsCompatibleObject
	|
	|-RVA: 0x269B56C Offset: 0x269B56C VA: 0x269B56C
	|-ReadOnlyCollection<ChosenLeague.ClubValue>.IsCompatibleObject
	|
	|-RVA: 0x269C544 Offset: 0x269C544 VA: 0x269C544
	|-ReadOnlyCollection<CameraState.CustomBlendable>.IsCompatibleObject
	|
	|-RVA: 0x269D514 Offset: 0x269D514 VA: 0x269D514
	|-ReadOnlyCollection<CinemachineClearShot.Pair>.IsCompatibleObject
	|
	|-RVA: 0x269E4DC Offset: 0x269E4DC VA: 0x269E4DC
	|-ReadOnlyCollection<CinemachineStateDrivenCamera.HashPair>.IsCompatibleObject
	|
	|-RVA: 0x269F4CC Offset: 0x269F4CC VA: 0x269F4CC
	|-ReadOnlyCollection<CupTeamsInfo>.IsCompatibleObject
	|
	|-RVA: 0x26A057C Offset: 0x26A057C VA: 0x26A057C
	|-ReadOnlyCollection<GifImageDesc>.IsCompatibleObject
	|
	|-RVA: 0x26A1560 Offset: 0x26A1560 VA: 0x26A1560
	|-ReadOnlyCollection<LeagueWeekNumInfo>.IsCompatibleObject
	|
	|-RVA: 0x2996C08 Offset: 0x2996C08 VA: 0x2996C08
	|-ReadOnlyCollection<JsonPosition>.IsCompatibleObject
	|
	|-RVA: 0x2997BF8 Offset: 0x2997BF8 VA: 0x2997BF8
	|-ReadOnlyCollection<StructMultiKey<object, object>>.IsCompatibleObject
	|
	|-RVA: 0x2998C9C Offset: 0x2998C9C VA: 0x2998C9C
	|-ReadOnlyCollection<BIHNode>.IsCompatibleObject
	|
	|-RVA: 0x2999D50 Offset: 0x2999D50 VA: 0x2999D50
	|-ReadOnlyCollection<DFNode>.IsCompatibleObject
	|
	|-RVA: 0x299AD34 Offset: 0x299AD34 VA: 0x299AD34
	|-ReadOnlyCollection<HalfEdgeMesh.Face>.IsCompatibleObject
	|
	|-RVA: 0x299BDD0 Offset: 0x299BDD0 VA: 0x299BDD0
	|-ReadOnlyCollection<HalfEdgeMesh.HalfEdge>.IsCompatibleObject
	|
	|-RVA: 0x299CE84 Offset: 0x299CE84 VA: 0x299CE84
	|-ReadOnlyCollection<HalfEdgeMesh.Vertex>.IsCompatibleObject
	|
	|-RVA: 0x299DE74 Offset: 0x299DE74 VA: 0x299DE74
	|-ReadOnlyCollection<StructuralConstraint>.IsCompatibleObject
	|
	|-RVA: 0x299EEC8 Offset: 0x299EEC8 VA: 0x299EEC8
	|-ReadOnlyCollection<PlayerConcernDebug.ClubConcernCount>.IsCompatibleObject
	|
	|-RVA: 0x299FEA8 Offset: 0x299FEA8 VA: 0x299FEA8
	|-ReadOnlyCollection<SQLiteConnection.IndexedColumn>.IsCompatibleObject
	|
	|-RVA: 0x29A0E80 Offset: 0x29A0E80 VA: 0x29A0E80
	|-ReadOnlyCollection<bool>.IsCompatibleObject
	|
	|-RVA: 0x29A1E48 Offset: 0x29A1E48 VA: 0x29A1E48
	|-ReadOnlyCollection<byte>.IsCompatibleObject
	|
	|-RVA: 0x29A2E10 Offset: 0x29A2E10 VA: 0x29A2E10
	|-ReadOnlyCollection<char>.IsCompatibleObject
	|
	|-RVA: 0x29A3DE8 Offset: 0x29A3DE8 VA: 0x29A3DE8
	|-ReadOnlyCollection<DictionaryEntry>.IsCompatibleObject
	|
	|-RVA: 0x29A4DC8 Offset: 0x29A4DC8 VA: 0x29A4DC8
	|-ReadOnlyCollection<KeyValuePair<DateTime, object>>.IsCompatibleObject
	|
	|-RVA: 0x29A5DA8 Offset: 0x29A5DA8 VA: 0x29A5DA8
	|-ReadOnlyCollection<KeyValuePair<short, object>>.IsCompatibleObject
	|
	|-RVA: 0x29A6D78 Offset: 0x29A6D78 VA: 0x29A6D78
	|-ReadOnlyCollection<KeyValuePair<int, byte>>.IsCompatibleObject
	|
	|-RVA: 0x29A7D50 Offset: 0x29A7D50 VA: 0x29A7D50
	|-ReadOnlyCollection<KeyValuePair<int, DateTime>>.IsCompatibleObject
	|
	|-RVA: 0x29A8D20 Offset: 0x29A8D20 VA: 0x29A8D20
	|-ReadOnlyCollection<KeyValuePair<int, short>>.IsCompatibleObject
	|
	|-RVA: 0x29A9CE8 Offset: 0x29A9CE8 VA: 0x29A9CE8
	|-ReadOnlyCollection<KeyValuePair<int, int>>.IsCompatibleObject
	|
	|-RVA: 0x29AACC0 Offset: 0x29AACC0 VA: 0x29AACC0
	|-ReadOnlyCollection<KeyValuePair<int, object>>.IsCompatibleObject
	|
	|-RVA: 0x29ABC90 Offset: 0x29ABC90 VA: 0x29ABC90
	|-ReadOnlyCollection<KeyValuePair<int, float>>.IsCompatibleObject
	|
	|-RVA: 0x29ACC68 Offset: 0x29ACC68 VA: 0x29ACC68
	|-ReadOnlyCollection<KeyValuePair<object, object>>.IsCompatibleObject
	|
	|-RVA: 0x29ADC48 Offset: 0x29ADC48 VA: 0x29ADC48
	|-ReadOnlyCollection<KeyValuePair<object, float>>.IsCompatibleObject
	|
	|-RVA: 0x29AEC18 Offset: 0x29AEC18 VA: 0x29AEC18
	|-ReadOnlyCollection<KeyValuePair<float, int>>.IsCompatibleObject
	|
	|-RVA: 0x29AFBE0 Offset: 0x29AFBE0 VA: 0x29AFBE0
	|-ReadOnlyCollection<DateTime>.IsCompatibleObject
	|
	|-RVA: 0x29B0BB8 Offset: 0x29B0BB8 VA: 0x29B0BB8
	|-ReadOnlyCollection<DateTimeOffset>.IsCompatibleObject
	|
	|-RVA: 0x29B1B98 Offset: 0x29B1B98 VA: 0x29B1B98
	|-ReadOnlyCollection<Decimal>.IsCompatibleObject
	|
	|-RVA: 0x29B2B68 Offset: 0x29B2B68 VA: 0x29B2B68
	|-ReadOnlyCollection<double>.IsCompatibleObject
	|
	|-RVA: 0x29B3B40 Offset: 0x29B3B40 VA: 0x29B3B40
	|-ReadOnlyCollection<ZipGenericExtraField>.IsCompatibleObject
	|
	|-RVA: 0x29B4B10 Offset: 0x29B4B10 VA: 0x29B4B10
	|-ReadOnlyCollection<short>.IsCompatibleObject
	|
	|-RVA: 0x29B5AD8 Offset: 0x29B5AD8 VA: 0x29B5AD8
	|-ReadOnlyCollection<int>.IsCompatibleObject
	|
	|-RVA: 0x2914FE0 Offset: 0x2914FE0 VA: 0x2914FE0
	|-ReadOnlyCollection<Int32Enum>.IsCompatibleObject
	|
	|-RVA: 0x2915FA8 Offset: 0x2915FA8 VA: 0x2915FA8
	|-ReadOnlyCollection<long>.IsCompatibleObject
	|
	|-RVA: 0x2916F70 Offset: 0x2916F70 VA: 0x2916F70
	|-ReadOnlyCollection<IntPtr>.IsCompatibleObject
	|
	|-RVA: 0x2917F48 Offset: 0x2917F48 VA: 0x2917F48
	|-ReadOnlyCollection<InterpretedFrameInfo>.IsCompatibleObject
	|
	|-RVA: 0x2918EB0 Offset: 0x2918EB0 VA: 0x2918EB0
	|-ReadOnlyCollection<object>.IsCompatibleObject
	|
	|-RVA: 0x2919EF0 Offset: 0x2919EF0 VA: 0x2919EF0
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.IsCompatibleObject
	|
	|-RVA: 0x291AEE0 Offset: 0x291AEE0 VA: 0x291AEE0
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.IsCompatibleObject
	|
	|-RVA: 0x291BEB0 Offset: 0x291BEB0 VA: 0x291BEB0
	|-ReadOnlyCollection<sbyte>.IsCompatibleObject
	|
	|-RVA: 0x291CE78 Offset: 0x291CE78 VA: 0x291CE78
	|-ReadOnlyCollection<float>.IsCompatibleObject
	|
	|-RVA: 0x291DE40 Offset: 0x291DE40 VA: 0x291DE40
	|-ReadOnlyCollection<TimeSpan>.IsCompatibleObject
	|
	|-RVA: 0x291EE08 Offset: 0x291EE08 VA: 0x291EE08
	|-ReadOnlyCollection<ushort>.IsCompatibleObject
	|
	|-RVA: 0x291FDD0 Offset: 0x291FDD0 VA: 0x291FDD0
	|-ReadOnlyCollection<uint>.IsCompatibleObject
	|
	|-RVA: 0x2920D98 Offset: 0x2920D98 VA: 0x2920D98
	|-ReadOnlyCollection<ulong>.IsCompatibleObject
	|
	|-RVA: 0x2921D70 Offset: 0x2921D70 VA: 0x2921D70
	|-ReadOnlyCollection<ValueTuple<int, object>>.IsCompatibleObject
	|
	|-RVA: 0x2922E14 Offset: 0x2922E14 VA: 0x2922E14
	|-ReadOnlyCollection<ValueTuple<object, ValueTuple<object, int>>>.IsCompatibleObject
	|
	|-RVA: 0x2923E04 Offset: 0x2923E04 VA: 0x2923E04
	|-ReadOnlyCollection<RangePositionInfo>.IsCompatibleObject
	|
	|-RVA: 0x2924DE4 Offset: 0x2924DE4 VA: 0x2924DE4
	|-ReadOnlyCollection<XmlSchemaObjectTable.XmlSchemaObjectEntry>.IsCompatibleObject
	|
	|-RVA: 0x2925E88 Offset: 0x2925E88 VA: 0x2925E88
	|-ReadOnlyCollection<TexturePacker.SpriteData>.IsCompatibleObject
	|
	|-RVA: 0x2926F64 Offset: 0x2926F64 VA: 0x2926F64
	|-ReadOnlyCollection<Settings.NotificationProfile>.IsCompatibleObject
	|
	|-RVA: 0x2927F4C Offset: 0x2927F4C VA: 0x2927F4C
	|-ReadOnlyCollection<AnimatorClipInfo>.IsCompatibleObject
	|
	|-RVA: 0x2928F24 Offset: 0x2928F24 VA: 0x2928F24
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.IsCompatibleObject
	|
	|-RVA: 0x2929F0C Offset: 0x2929F0C VA: 0x2929F0C
	|-ReadOnlyCollection<Color32>.IsCompatibleObject
	|
	|-RVA: 0x292AF1C Offset: 0x292AF1C VA: 0x292AF1C
	|-ReadOnlyCollection<Color>.IsCompatibleObject
	|
	|-RVA: 0x292BFE0 Offset: 0x292BFE0 VA: 0x292BFE0
	|-ReadOnlyCollection<RaycastResult>.IsCompatibleObject
	|
	|-RVA: 0x292CFF8 Offset: 0x292CFF8 VA: 0x292CFF8
	|-ReadOnlyCollection<RenderGraphMutableResource>.IsCompatibleObject
	|
	|-RVA: 0x292DFD4 Offset: 0x292DFD4 VA: 0x292DFD4
	|-ReadOnlyCollection<RenderGraphResource>.IsCompatibleObject
	|
	|-RVA: 0x292F070 Offset: 0x292F070 VA: 0x292F070
	|-ReadOnlyCollection<ContourVertex>.IsCompatibleObject
	|
	|-RVA: 0x2930124 Offset: 0x2930124 VA: 0x2930124
	|-ReadOnlyCollection<ShadowUtility.Edge>.IsCompatibleObject
	|
	|-RVA: 0x2931118 Offset: 0x2931118 VA: 0x2931118
	|-ReadOnlyCollection<GradientAlphaKey>.IsCompatibleObject
	|
	|-RVA: 0x29321B4 Offset: 0x29321B4 VA: 0x29321B4
	|-ReadOnlyCollection<GradientColorKey>.IsCompatibleObject
	|
	|-RVA: 0x2933268 Offset: 0x2933268 VA: 0x2933268
	|-ReadOnlyCollection<Matrix4x4>.IsCompatibleObject
	|
	|-RVA: 0x293425C Offset: 0x293425C VA: 0x293425C
	|-ReadOnlyCollection<Playable>.IsCompatibleObject
	|
	|-RVA: 0x27CA500 Offset: 0x27CA500 VA: 0x27CA500
	|-ReadOnlyCollection<PlayableBinding>.IsCompatibleObject
	|
	|-RVA: 0x27CB518 Offset: 0x27CB518 VA: 0x27CB518
	|-ReadOnlyCollection<Quaternion>.IsCompatibleObject
	|
	|-RVA: 0x27CC5D4 Offset: 0x27CC5D4 VA: 0x27CC5D4
	|-ReadOnlyCollection<RaycastHit2D>.IsCompatibleObject
	|
	|-RVA: 0x27CD5D4 Offset: 0x27CD5D4 VA: 0x27CD5D4
	|-ReadOnlyCollection<ShaderTagId>.IsCompatibleObject
	|
	|-RVA: 0x27CE5AC Offset: 0x27CE5AC VA: 0x27CE5AC
	|-ReadOnlyCollection<GlyphRect>.IsCompatibleObject
	|
	|-RVA: 0x27CF660 Offset: 0x27CF660 VA: 0x27CF660
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.IsCompatibleObject
	|
	|-RVA: 0x27D071C Offset: 0x27D071C VA: 0x27D071C
	|-ReadOnlyCollection<IntervalTreeNode>.IsCompatibleObject
	|
	|-RVA: 0x27D17D0 Offset: 0x27D17D0 VA: 0x27D17D0
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.IsCompatibleObject
	|
	|-RVA: 0x27D2884 Offset: 0x27D2884 VA: 0x27D2884
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.IsCompatibleObject
	|
	|-RVA: 0x27D389C Offset: 0x27D389C VA: 0x27D389C
	|-ReadOnlyCollection<UICharInfo>.IsCompatibleObject
	|
	|-RVA: 0x27D4888 Offset: 0x27D4888 VA: 0x27D4888
	|-ReadOnlyCollection<UILineInfo>.IsCompatibleObject
	|
	|-RVA: 0x27D5944 Offset: 0x27D5944 VA: 0x27D5944
	|-ReadOnlyCollection<UIVertex>.IsCompatibleObject
	|
	|-RVA: 0x27D6A00 Offset: 0x27D6A00 VA: 0x27D6A00
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.IsCompatibleObject
	|
	|-RVA: 0x27D79F0 Offset: 0x27D79F0 VA: 0x27D79F0
	|-ReadOnlyCollection<Vector2>.IsCompatibleObject
	|
	|-RVA: 0x27D89F0 Offset: 0x27D89F0 VA: 0x27D89F0
	|-ReadOnlyCollection<Vector3>.IsCompatibleObject
	|
	|-RVA: 0x27D9A14 Offset: 0x27D9A14 VA: 0x27D9A14
	|-ReadOnlyCollection<Vector4>.IsCompatibleObject
	|
	|-RVA: 0x27DAAC0 Offset: 0x27DAAC0 VA: 0x27DAAC0
	|-ReadOnlyCollection<paragraph>.IsCompatibleObject
	*/

	// RVA: -1 Offset: -1 Slot: 21
	private bool System.Collections.IList.Contains(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26954F4 Offset: 0x26954F4 VA: 0x26954F4
	|-ReadOnlyCollection<BidStackData>.System.Collections.IList.Contains
	|
	|-RVA: 0x26964E0 Offset: 0x26964E0 VA: 0x26964E0
	|-ReadOnlyCollection<ButtonInfo>.System.Collections.IList.Contains
	|
	|-RVA: 0x269758C Offset: 0x269758C VA: 0x269758C
	|-ReadOnlyCollection<CandleChartData.CandleValue>.System.Collections.IList.Contains
	|
	|-RVA: 0x2698578 Offset: 0x2698578 VA: 0x2698578
	|-ReadOnlyCollection<DoubleVector2>.System.Collections.IList.Contains
	|
	|-RVA: 0x2699584 Offset: 0x2699584 VA: 0x2699584
	|-ReadOnlyCollection<DoubleVector3>.System.Collections.IList.Contains
	|
	|-RVA: 0x269A654 Offset: 0x269A654 VA: 0x269A654
	|-ReadOnlyCollection<MixedSeriesGenericValue>.System.Collections.IList.Contains
	|
	|-RVA: 0x269B628 Offset: 0x269B628 VA: 0x269B628
	|-ReadOnlyCollection<ChosenLeague.ClubValue>.System.Collections.IList.Contains
	|
	|-RVA: 0x269C608 Offset: 0x269C608 VA: 0x269C608
	|-ReadOnlyCollection<CameraState.CustomBlendable>.System.Collections.IList.Contains
	|
	|-RVA: 0x269D5D0 Offset: 0x269D5D0 VA: 0x269D5D0
	|-ReadOnlyCollection<CinemachineClearShot.Pair>.System.Collections.IList.Contains
	|
	|-RVA: 0x269E598 Offset: 0x269E598 VA: 0x269E598
	|-ReadOnlyCollection<CinemachineStateDrivenCamera.HashPair>.System.Collections.IList.Contains
	|
	|-RVA: 0x269F58C Offset: 0x269F58C VA: 0x269F58C
	|-ReadOnlyCollection<CupTeamsInfo>.System.Collections.IList.Contains
	|
	|-RVA: 0x26A0648 Offset: 0x26A0648 VA: 0x26A0648
	|-ReadOnlyCollection<GifImageDesc>.System.Collections.IList.Contains
	|
	|-RVA: 0x26A161C Offset: 0x26A161C VA: 0x26A161C
	|-ReadOnlyCollection<LeagueWeekNumInfo>.System.Collections.IList.Contains
	|
	|-RVA: 0x2996CD0 Offset: 0x2996CD0 VA: 0x2996CD0
	|-ReadOnlyCollection<JsonPosition>.System.Collections.IList.Contains
	|
	|-RVA: 0x2997CBC Offset: 0x2997CBC VA: 0x2997CBC
	|-ReadOnlyCollection<StructMultiKey<object, object>>.System.Collections.IList.Contains
	|
	|-RVA: 0x2998D64 Offset: 0x2998D64 VA: 0x2998D64
	|-ReadOnlyCollection<BIHNode>.System.Collections.IList.Contains
	|
	|-RVA: 0x2999E1C Offset: 0x2999E1C VA: 0x2999E1C
	|-ReadOnlyCollection<DFNode>.System.Collections.IList.Contains
	|
	|-RVA: 0x299ADF0 Offset: 0x299ADF0 VA: 0x299ADF0
	|-ReadOnlyCollection<HalfEdgeMesh.Face>.System.Collections.IList.Contains
	|
	|-RVA: 0x299BE98 Offset: 0x299BE98 VA: 0x299BE98
	|-ReadOnlyCollection<HalfEdgeMesh.HalfEdge>.System.Collections.IList.Contains
	|
	|-RVA: 0x299CF4C Offset: 0x299CF4C VA: 0x299CF4C
	|-ReadOnlyCollection<HalfEdgeMesh.Vertex>.System.Collections.IList.Contains
	|
	|-RVA: 0x299DF38 Offset: 0x299DF38 VA: 0x299DF38
	|-ReadOnlyCollection<StructuralConstraint>.System.Collections.IList.Contains
	|
	|-RVA: 0x299EF90 Offset: 0x299EF90 VA: 0x299EF90
	|-ReadOnlyCollection<PlayerConcernDebug.ClubConcernCount>.System.Collections.IList.Contains
	|
	|-RVA: 0x299FF6C Offset: 0x299FF6C VA: 0x299FF6C
	|-ReadOnlyCollection<SQLiteConnection.IndexedColumn>.System.Collections.IList.Contains
	|
	|-RVA: 0x29A0F3C Offset: 0x29A0F3C VA: 0x29A0F3C
	|-ReadOnlyCollection<bool>.System.Collections.IList.Contains
	|
	|-RVA: 0x29A1F04 Offset: 0x29A1F04 VA: 0x29A1F04
	|-ReadOnlyCollection<byte>.System.Collections.IList.Contains
	|
	|-RVA: 0x29A2ECC Offset: 0x29A2ECC VA: 0x29A2ECC
	|-ReadOnlyCollection<char>.System.Collections.IList.Contains
	|
	|-RVA: 0x29A3EAC Offset: 0x29A3EAC VA: 0x29A3EAC
	|-ReadOnlyCollection<DictionaryEntry>.System.Collections.IList.Contains
	|
	|-RVA: 0x29A4E8C Offset: 0x29A4E8C VA: 0x29A4E8C
	|-ReadOnlyCollection<KeyValuePair<DateTime, object>>.System.Collections.IList.Contains
	|
	|-RVA: 0x29A5E6C Offset: 0x29A5E6C VA: 0x29A5E6C
	|-ReadOnlyCollection<KeyValuePair<short, object>>.System.Collections.IList.Contains
	|
	|-RVA: 0x29A6E34 Offset: 0x29A6E34 VA: 0x29A6E34
	|-ReadOnlyCollection<KeyValuePair<int, byte>>.System.Collections.IList.Contains
	|
	|-RVA: 0x29A7E14 Offset: 0x29A7E14 VA: 0x29A7E14
	|-ReadOnlyCollection<KeyValuePair<int, DateTime>>.System.Collections.IList.Contains
	|
	|-RVA: 0x29A8DDC Offset: 0x29A8DDC VA: 0x29A8DDC
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.IList.Contains
	|
	|-RVA: 0x29A9DA4 Offset: 0x29A9DA4 VA: 0x29A9DA4
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.IList.Contains
	|
	|-RVA: 0x29AAD84 Offset: 0x29AAD84 VA: 0x29AAD84
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.IList.Contains
	|
	|-RVA: 0x29ABD4C Offset: 0x29ABD4C VA: 0x29ABD4C
	|-ReadOnlyCollection<KeyValuePair<int, float>>.System.Collections.IList.Contains
	|
	|-RVA: 0x29ACD2C Offset: 0x29ACD2C VA: 0x29ACD2C
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.IList.Contains
	|
	|-RVA: 0x29ADD0C Offset: 0x29ADD0C VA: 0x29ADD0C
	|-ReadOnlyCollection<KeyValuePair<object, float>>.System.Collections.IList.Contains
	|
	|-RVA: 0x29AECD4 Offset: 0x29AECD4 VA: 0x29AECD4
	|-ReadOnlyCollection<KeyValuePair<float, int>>.System.Collections.IList.Contains
	|
	|-RVA: 0x29AFC9C Offset: 0x29AFC9C VA: 0x29AFC9C
	|-ReadOnlyCollection<DateTime>.System.Collections.IList.Contains
	|
	|-RVA: 0x29B0C7C Offset: 0x29B0C7C VA: 0x29B0C7C
	|-ReadOnlyCollection<DateTimeOffset>.System.Collections.IList.Contains
	|
	|-RVA: 0x29B1C5C Offset: 0x29B1C5C VA: 0x29B1C5C
	|-ReadOnlyCollection<Decimal>.System.Collections.IList.Contains
	|
	|-RVA: 0x29B2C24 Offset: 0x29B2C24 VA: 0x29B2C24
	|-ReadOnlyCollection<double>.System.Collections.IList.Contains
	|
	|-RVA: 0x29B3C04 Offset: 0x29B3C04 VA: 0x29B3C04
	|-ReadOnlyCollection<ZipGenericExtraField>.System.Collections.IList.Contains
	|
	|-RVA: 0x29B4BCC Offset: 0x29B4BCC VA: 0x29B4BCC
	|-ReadOnlyCollection<short>.System.Collections.IList.Contains
	|
	|-RVA: 0x29B5B94 Offset: 0x29B5B94 VA: 0x29B5B94
	|-ReadOnlyCollection<int>.System.Collections.IList.Contains
	|
	|-RVA: 0x291509C Offset: 0x291509C VA: 0x291509C
	|-ReadOnlyCollection<Int32Enum>.System.Collections.IList.Contains
	|
	|-RVA: 0x2916064 Offset: 0x2916064 VA: 0x2916064
	|-ReadOnlyCollection<long>.System.Collections.IList.Contains
	|
	|-RVA: 0x291702C Offset: 0x291702C VA: 0x291702C
	|-ReadOnlyCollection<IntPtr>.System.Collections.IList.Contains
	|
	|-RVA: 0x291800C Offset: 0x291800C VA: 0x291800C
	|-ReadOnlyCollection<InterpretedFrameInfo>.System.Collections.IList.Contains
	|
	|-RVA: 0x2918F18 Offset: 0x2918F18 VA: 0x2918F18
	|-ReadOnlyCollection<object>.System.Collections.IList.Contains
	|
	|-RVA: 0x2919FB8 Offset: 0x2919FB8 VA: 0x2919FB8
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.IList.Contains
	|
	|-RVA: 0x291AFA4 Offset: 0x291AFA4 VA: 0x291AFA4
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.IList.Contains
	|
	|-RVA: 0x291BF6C Offset: 0x291BF6C VA: 0x291BF6C
	|-ReadOnlyCollection<sbyte>.System.Collections.IList.Contains
	|
	|-RVA: 0x291CF34 Offset: 0x291CF34 VA: 0x291CF34
	|-ReadOnlyCollection<float>.System.Collections.IList.Contains
	|
	|-RVA: 0x291DEFC Offset: 0x291DEFC VA: 0x291DEFC
	|-ReadOnlyCollection<TimeSpan>.System.Collections.IList.Contains
	|
	|-RVA: 0x291EEC4 Offset: 0x291EEC4 VA: 0x291EEC4
	|-ReadOnlyCollection<ushort>.System.Collections.IList.Contains
	|
	|-RVA: 0x291FE8C Offset: 0x291FE8C VA: 0x291FE8C
	|-ReadOnlyCollection<uint>.System.Collections.IList.Contains
	|
	|-RVA: 0x2920E54 Offset: 0x2920E54 VA: 0x2920E54
	|-ReadOnlyCollection<ulong>.System.Collections.IList.Contains
	|
	|-RVA: 0x2921E34 Offset: 0x2921E34 VA: 0x2921E34
	|-ReadOnlyCollection<ValueTuple<int, object>>.System.Collections.IList.Contains
	|
	|-RVA: 0x2922EDC Offset: 0x2922EDC VA: 0x2922EDC
	|-ReadOnlyCollection<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.IList.Contains
	|
	|-RVA: 0x2923EC8 Offset: 0x2923EC8 VA: 0x2923EC8
	|-ReadOnlyCollection<RangePositionInfo>.System.Collections.IList.Contains
	|
	|-RVA: 0x2924EA8 Offset: 0x2924EA8 VA: 0x2924EA8
	|-ReadOnlyCollection<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.IList.Contains
	|
	|-RVA: 0x2925F54 Offset: 0x2925F54 VA: 0x2925F54
	|-ReadOnlyCollection<TexturePacker.SpriteData>.System.Collections.IList.Contains
	|
	|-RVA: 0x2927034 Offset: 0x2927034 VA: 0x2927034
	|-ReadOnlyCollection<Settings.NotificationProfile>.System.Collections.IList.Contains
	|
	|-RVA: 0x2928008 Offset: 0x2928008 VA: 0x2928008
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.IList.Contains
	|
	|-RVA: 0x2928FE8 Offset: 0x2928FE8 VA: 0x2928FE8
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.IList.Contains
	|
	|-RVA: 0x2929FC8 Offset: 0x2929FC8 VA: 0x2929FC8
	|-ReadOnlyCollection<Color32>.System.Collections.IList.Contains
	|
	|-RVA: 0x292AFE0 Offset: 0x292AFE0 VA: 0x292AFE0
	|-ReadOnlyCollection<Color>.System.Collections.IList.Contains
	|
	|-RVA: 0x292C0B0 Offset: 0x292C0B0 VA: 0x292C0B0
	|-ReadOnlyCollection<RaycastResult>.System.Collections.IList.Contains
	|
	|-RVA: 0x292D0C0 Offset: 0x292D0C0 VA: 0x292D0C0
	|-ReadOnlyCollection<RenderGraphMutableResource>.System.Collections.IList.Contains
	|
	|-RVA: 0x292E090 Offset: 0x292E090 VA: 0x292E090
	|-ReadOnlyCollection<RenderGraphResource>.System.Collections.IList.Contains
	|
	|-RVA: 0x292F138 Offset: 0x292F138 VA: 0x292F138
	|-ReadOnlyCollection<ContourVertex>.System.Collections.IList.Contains
	|
	|-RVA: 0x29301F0 Offset: 0x29301F0 VA: 0x29301F0
	|-ReadOnlyCollection<ShadowUtility.Edge>.System.Collections.IList.Contains
	|
	|-RVA: 0x29311D4 Offset: 0x29311D4 VA: 0x29311D4
	|-ReadOnlyCollection<GradientAlphaKey>.System.Collections.IList.Contains
	|
	|-RVA: 0x293227C Offset: 0x293227C VA: 0x293227C
	|-ReadOnlyCollection<GradientColorKey>.System.Collections.IList.Contains
	|
	|-RVA: 0x2933334 Offset: 0x2933334 VA: 0x2933334
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.IList.Contains
	|
	|-RVA: 0x2934320 Offset: 0x2934320 VA: 0x2934320
	|-ReadOnlyCollection<Playable>.System.Collections.IList.Contains
	|
	|-RVA: 0x27CA5C8 Offset: 0x27CA5C8 VA: 0x27CA5C8
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.IList.Contains
	|
	|-RVA: 0x27CB5DC Offset: 0x27CB5DC VA: 0x27CB5DC
	|-ReadOnlyCollection<Quaternion>.System.Collections.IList.Contains
	|
	|-RVA: 0x27CC6A4 Offset: 0x27CC6A4 VA: 0x27CC6A4
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.IList.Contains
	|
	|-RVA: 0x27CD690 Offset: 0x27CD690 VA: 0x27CD690
	|-ReadOnlyCollection<ShaderTagId>.System.Collections.IList.Contains
	|
	|-RVA: 0x27CE670 Offset: 0x27CE670 VA: 0x27CE670
	|-ReadOnlyCollection<GlyphRect>.System.Collections.IList.Contains
	|
	|-RVA: 0x27CF730 Offset: 0x27CF730 VA: 0x27CF730
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.Contains
	|
	|-RVA: 0x27D07E4 Offset: 0x27D07E4 VA: 0x27D07E4
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.IList.Contains
	|
	|-RVA: 0x27D1898 Offset: 0x27D1898 VA: 0x27D1898
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.IList.Contains
	|
	|-RVA: 0x27D294C Offset: 0x27D294C VA: 0x27D294C
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.Contains
	|
	|-RVA: 0x27D3964 Offset: 0x27D3964 VA: 0x27D3964
	|-ReadOnlyCollection<UICharInfo>.System.Collections.IList.Contains
	|
	|-RVA: 0x27D494C Offset: 0x27D494C VA: 0x27D494C
	|-ReadOnlyCollection<UILineInfo>.System.Collections.IList.Contains
	|
	|-RVA: 0x27D5A14 Offset: 0x27D5A14 VA: 0x27D5A14
	|-ReadOnlyCollection<UIVertex>.System.Collections.IList.Contains
	|
	|-RVA: 0x27D6AC8 Offset: 0x27D6AC8 VA: 0x27D6AC8
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.Contains
	|
	|-RVA: 0x27D7AAC Offset: 0x27D7AAC VA: 0x27D7AAC
	|-ReadOnlyCollection<Vector2>.System.Collections.IList.Contains
	|
	|-RVA: 0x27D8AB8 Offset: 0x27D8AB8 VA: 0x27D8AB8
	|-ReadOnlyCollection<Vector3>.System.Collections.IList.Contains
	|
	|-RVA: 0x27D9AD8 Offset: 0x27D9AD8 VA: 0x27D9AD8
	|-ReadOnlyCollection<Vector4>.System.Collections.IList.Contains
	|
	|-RVA: 0x27DAB88 Offset: 0x27DAB88 VA: 0x27DAB88
	|-ReadOnlyCollection<paragraph>.System.Collections.IList.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 25
	private int System.Collections.IList.IndexOf(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26955D4 Offset: 0x26955D4 VA: 0x26955D4
	|-ReadOnlyCollection<BidStackData>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x26965B8 Offset: 0x26965B8 VA: 0x26965B8
	|-ReadOnlyCollection<ButtonInfo>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x269766C Offset: 0x269766C VA: 0x269766C
	|-ReadOnlyCollection<CandleChartData.CandleValue>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2698650 Offset: 0x2698650 VA: 0x2698650
	|-ReadOnlyCollection<DoubleVector2>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2699660 Offset: 0x2699660 VA: 0x2699660
	|-ReadOnlyCollection<DoubleVector3>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x269A734 Offset: 0x269A734 VA: 0x269A734
	|-ReadOnlyCollection<MixedSeriesGenericValue>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x269B700 Offset: 0x269B700 VA: 0x269B700
	|-ReadOnlyCollection<ChosenLeague.ClubValue>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x269C6E0 Offset: 0x269C6E0 VA: 0x269C6E0
	|-ReadOnlyCollection<CameraState.CustomBlendable>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x269D6A8 Offset: 0x269D6A8 VA: 0x269D6A8
	|-ReadOnlyCollection<CinemachineClearShot.Pair>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x269E670 Offset: 0x269E670 VA: 0x269E670
	|-ReadOnlyCollection<CinemachineStateDrivenCamera.HashPair>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x269F66C Offset: 0x269F66C VA: 0x269F66C
	|-ReadOnlyCollection<CupTeamsInfo>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x26A0728 Offset: 0x26A0728 VA: 0x26A0728
	|-ReadOnlyCollection<GifImageDesc>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x26A16F4 Offset: 0x26A16F4 VA: 0x26A16F4
	|-ReadOnlyCollection<LeagueWeekNumInfo>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2996DB0 Offset: 0x2996DB0 VA: 0x2996DB0
	|-ReadOnlyCollection<JsonPosition>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2997D94 Offset: 0x2997D94 VA: 0x2997D94
	|-ReadOnlyCollection<StructMultiKey<object, object>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2998E44 Offset: 0x2998E44 VA: 0x2998E44
	|-ReadOnlyCollection<BIHNode>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2999EFC Offset: 0x2999EFC VA: 0x2999EFC
	|-ReadOnlyCollection<DFNode>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x299AEC8 Offset: 0x299AEC8 VA: 0x299AEC8
	|-ReadOnlyCollection<HalfEdgeMesh.Face>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x299BF78 Offset: 0x299BF78 VA: 0x299BF78
	|-ReadOnlyCollection<HalfEdgeMesh.HalfEdge>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x299D02C Offset: 0x299D02C VA: 0x299D02C
	|-ReadOnlyCollection<HalfEdgeMesh.Vertex>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x299E010 Offset: 0x299E010 VA: 0x299E010
	|-ReadOnlyCollection<StructuralConstraint>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x299F068 Offset: 0x299F068 VA: 0x299F068
	|-ReadOnlyCollection<PlayerConcernDebug.ClubConcernCount>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29A0044 Offset: 0x29A0044 VA: 0x29A0044
	|-ReadOnlyCollection<SQLiteConnection.IndexedColumn>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29A1014 Offset: 0x29A1014 VA: 0x29A1014
	|-ReadOnlyCollection<bool>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29A1FDC Offset: 0x29A1FDC VA: 0x29A1FDC
	|-ReadOnlyCollection<byte>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29A2FA4 Offset: 0x29A2FA4 VA: 0x29A2FA4
	|-ReadOnlyCollection<char>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29A3F84 Offset: 0x29A3F84 VA: 0x29A3F84
	|-ReadOnlyCollection<DictionaryEntry>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29A4F64 Offset: 0x29A4F64 VA: 0x29A4F64
	|-ReadOnlyCollection<KeyValuePair<DateTime, object>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29A5F44 Offset: 0x29A5F44 VA: 0x29A5F44
	|-ReadOnlyCollection<KeyValuePair<short, object>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29A6F0C Offset: 0x29A6F0C VA: 0x29A6F0C
	|-ReadOnlyCollection<KeyValuePair<int, byte>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29A7EEC Offset: 0x29A7EEC VA: 0x29A7EEC
	|-ReadOnlyCollection<KeyValuePair<int, DateTime>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29A8EB4 Offset: 0x29A8EB4 VA: 0x29A8EB4
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29A9E7C Offset: 0x29A9E7C VA: 0x29A9E7C
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29AAE5C Offset: 0x29AAE5C VA: 0x29AAE5C
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29ABE24 Offset: 0x29ABE24 VA: 0x29ABE24
	|-ReadOnlyCollection<KeyValuePair<int, float>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29ACE04 Offset: 0x29ACE04 VA: 0x29ACE04
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29ADDE4 Offset: 0x29ADDE4 VA: 0x29ADDE4
	|-ReadOnlyCollection<KeyValuePair<object, float>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29AEDAC Offset: 0x29AEDAC VA: 0x29AEDAC
	|-ReadOnlyCollection<KeyValuePair<float, int>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29AFD74 Offset: 0x29AFD74 VA: 0x29AFD74
	|-ReadOnlyCollection<DateTime>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29B0D54 Offset: 0x29B0D54 VA: 0x29B0D54
	|-ReadOnlyCollection<DateTimeOffset>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29B1D34 Offset: 0x29B1D34 VA: 0x29B1D34
	|-ReadOnlyCollection<Decimal>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29B2CFC Offset: 0x29B2CFC VA: 0x29B2CFC
	|-ReadOnlyCollection<double>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29B3CDC Offset: 0x29B3CDC VA: 0x29B3CDC
	|-ReadOnlyCollection<ZipGenericExtraField>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29B4CA4 Offset: 0x29B4CA4 VA: 0x29B4CA4
	|-ReadOnlyCollection<short>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29B5C6C Offset: 0x29B5C6C VA: 0x29B5C6C
	|-ReadOnlyCollection<int>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2915174 Offset: 0x2915174 VA: 0x2915174
	|-ReadOnlyCollection<Int32Enum>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x291613C Offset: 0x291613C VA: 0x291613C
	|-ReadOnlyCollection<long>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2917104 Offset: 0x2917104 VA: 0x2917104
	|-ReadOnlyCollection<IntPtr>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29180E4 Offset: 0x29180E4 VA: 0x29180E4
	|-ReadOnlyCollection<InterpretedFrameInfo>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2918FEC Offset: 0x2918FEC VA: 0x2918FEC
	|-ReadOnlyCollection<object>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x291A098 Offset: 0x291A098 VA: 0x291A098
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x291B07C Offset: 0x291B07C VA: 0x291B07C
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x291C044 Offset: 0x291C044 VA: 0x291C044
	|-ReadOnlyCollection<sbyte>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x291D00C Offset: 0x291D00C VA: 0x291D00C
	|-ReadOnlyCollection<float>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x291DFD4 Offset: 0x291DFD4 VA: 0x291DFD4
	|-ReadOnlyCollection<TimeSpan>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x291EF9C Offset: 0x291EF9C VA: 0x291EF9C
	|-ReadOnlyCollection<ushort>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x291FF64 Offset: 0x291FF64 VA: 0x291FF64
	|-ReadOnlyCollection<uint>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2920F2C Offset: 0x2920F2C VA: 0x2920F2C
	|-ReadOnlyCollection<ulong>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2921F0C Offset: 0x2921F0C VA: 0x2921F0C
	|-ReadOnlyCollection<ValueTuple<int, object>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2922FBC Offset: 0x2922FBC VA: 0x2922FBC
	|-ReadOnlyCollection<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2923FA0 Offset: 0x2923FA0 VA: 0x2923FA0
	|-ReadOnlyCollection<RangePositionInfo>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2924F80 Offset: 0x2924F80 VA: 0x2924F80
	|-ReadOnlyCollection<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2926034 Offset: 0x2926034 VA: 0x2926034
	|-ReadOnlyCollection<TexturePacker.SpriteData>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2927114 Offset: 0x2927114 VA: 0x2927114
	|-ReadOnlyCollection<Settings.NotificationProfile>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29280E0 Offset: 0x29280E0 VA: 0x29280E0
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29290C0 Offset: 0x29290C0 VA: 0x29290C0
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x292A0A0 Offset: 0x292A0A0 VA: 0x292A0A0
	|-ReadOnlyCollection<Color32>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x292B0BC Offset: 0x292B0BC VA: 0x292B0BC
	|-ReadOnlyCollection<Color>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x292C190 Offset: 0x292C190 VA: 0x292C190
	|-ReadOnlyCollection<RaycastResult>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x292D19C Offset: 0x292D19C VA: 0x292D19C
	|-ReadOnlyCollection<RenderGraphMutableResource>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x292E168 Offset: 0x292E168 VA: 0x292E168
	|-ReadOnlyCollection<RenderGraphResource>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x292F218 Offset: 0x292F218 VA: 0x292F218
	|-ReadOnlyCollection<ContourVertex>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29302D0 Offset: 0x29302D0 VA: 0x29302D0
	|-ReadOnlyCollection<ShadowUtility.Edge>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29312AC Offset: 0x29312AC VA: 0x29312AC
	|-ReadOnlyCollection<GradientAlphaKey>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x293235C Offset: 0x293235C VA: 0x293235C
	|-ReadOnlyCollection<GradientColorKey>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2933414 Offset: 0x2933414 VA: 0x2933414
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29343F8 Offset: 0x29343F8 VA: 0x29343F8
	|-ReadOnlyCollection<Playable>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x27CA6A0 Offset: 0x27CA6A0 VA: 0x27CA6A0
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x27CB6B8 Offset: 0x27CB6B8 VA: 0x27CB6B8
	|-ReadOnlyCollection<Quaternion>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x27CC784 Offset: 0x27CC784 VA: 0x27CC784
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x27CD768 Offset: 0x27CD768 VA: 0x27CD768
	|-ReadOnlyCollection<ShaderTagId>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x27CE748 Offset: 0x27CE748 VA: 0x27CE748
	|-ReadOnlyCollection<GlyphRect>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x27CF810 Offset: 0x27CF810 VA: 0x27CF810
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x27D08C4 Offset: 0x27D08C4 VA: 0x27D08C4
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x27D1978 Offset: 0x27D1978 VA: 0x27D1978
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x27D2A2C Offset: 0x27D2A2C VA: 0x27D2A2C
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x27D3A40 Offset: 0x27D3A40 VA: 0x27D3A40
	|-ReadOnlyCollection<UICharInfo>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x27D4A24 Offset: 0x27D4A24 VA: 0x27D4A24
	|-ReadOnlyCollection<UILineInfo>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x27D5AF4 Offset: 0x27D5AF4 VA: 0x27D5AF4
	|-ReadOnlyCollection<UIVertex>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x27D6BA8 Offset: 0x27D6BA8 VA: 0x27D6BA8
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x27D7B84 Offset: 0x27D7B84 VA: 0x27D7B84
	|-ReadOnlyCollection<Vector2>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x27D8B94 Offset: 0x27D8B94 VA: 0x27D8B94
	|-ReadOnlyCollection<Vector3>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x27D9BB4 Offset: 0x27D9BB4 VA: 0x27D9BB4
	|-ReadOnlyCollection<Vector4>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x27DAC68 Offset: 0x27DAC68 VA: 0x27DAC68
	|-ReadOnlyCollection<paragraph>.System.Collections.IList.IndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 26
	private void System.Collections.IList.Insert(int index, object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26956B0 Offset: 0x26956B0 VA: 0x26956B0
	|-ReadOnlyCollection<BidStackData>.System.Collections.IList.Insert
	|
	|-RVA: 0x2696690 Offset: 0x2696690 VA: 0x2696690
	|-ReadOnlyCollection<ButtonInfo>.System.Collections.IList.Insert
	|
	|-RVA: 0x2697748 Offset: 0x2697748 VA: 0x2697748
	|-ReadOnlyCollection<CandleChartData.CandleValue>.System.Collections.IList.Insert
	|
	|-RVA: 0x2698728 Offset: 0x2698728 VA: 0x2698728
	|-ReadOnlyCollection<DoubleVector2>.System.Collections.IList.Insert
	|
	|-RVA: 0x269973C Offset: 0x269973C VA: 0x269973C
	|-ReadOnlyCollection<DoubleVector3>.System.Collections.IList.Insert
	|
	|-RVA: 0x269A810 Offset: 0x269A810 VA: 0x269A810
	|-ReadOnlyCollection<MixedSeriesGenericValue>.System.Collections.IList.Insert
	|
	|-RVA: 0x269B7D8 Offset: 0x269B7D8 VA: 0x269B7D8
	|-ReadOnlyCollection<ChosenLeague.ClubValue>.System.Collections.IList.Insert
	|
	|-RVA: 0x269C7B8 Offset: 0x269C7B8 VA: 0x269C7B8
	|-ReadOnlyCollection<CameraState.CustomBlendable>.System.Collections.IList.Insert
	|
	|-RVA: 0x269D780 Offset: 0x269D780 VA: 0x269D780
	|-ReadOnlyCollection<CinemachineClearShot.Pair>.System.Collections.IList.Insert
	|
	|-RVA: 0x269E748 Offset: 0x269E748 VA: 0x269E748
	|-ReadOnlyCollection<CinemachineStateDrivenCamera.HashPair>.System.Collections.IList.Insert
	|
	|-RVA: 0x269F74C Offset: 0x269F74C VA: 0x269F74C
	|-ReadOnlyCollection<CupTeamsInfo>.System.Collections.IList.Insert
	|
	|-RVA: 0x26A0804 Offset: 0x26A0804 VA: 0x26A0804
	|-ReadOnlyCollection<GifImageDesc>.System.Collections.IList.Insert
	|
	|-RVA: 0x26A17CC Offset: 0x26A17CC VA: 0x26A17CC
	|-ReadOnlyCollection<LeagueWeekNumInfo>.System.Collections.IList.Insert
	|
	|-RVA: 0x2996E8C Offset: 0x2996E8C VA: 0x2996E8C
	|-ReadOnlyCollection<JsonPosition>.System.Collections.IList.Insert
	|
	|-RVA: 0x2997E6C Offset: 0x2997E6C VA: 0x2997E6C
	|-ReadOnlyCollection<StructMultiKey<object, object>>.System.Collections.IList.Insert
	|
	|-RVA: 0x2998F20 Offset: 0x2998F20 VA: 0x2998F20
	|-ReadOnlyCollection<BIHNode>.System.Collections.IList.Insert
	|
	|-RVA: 0x2999FD8 Offset: 0x2999FD8 VA: 0x2999FD8
	|-ReadOnlyCollection<DFNode>.System.Collections.IList.Insert
	|
	|-RVA: 0x299AFA0 Offset: 0x299AFA0 VA: 0x299AFA0
	|-ReadOnlyCollection<HalfEdgeMesh.Face>.System.Collections.IList.Insert
	|
	|-RVA: 0x299C054 Offset: 0x299C054 VA: 0x299C054
	|-ReadOnlyCollection<HalfEdgeMesh.HalfEdge>.System.Collections.IList.Insert
	|
	|-RVA: 0x299D108 Offset: 0x299D108 VA: 0x299D108
	|-ReadOnlyCollection<HalfEdgeMesh.Vertex>.System.Collections.IList.Insert
	|
	|-RVA: 0x299E0E8 Offset: 0x299E0E8 VA: 0x299E0E8
	|-ReadOnlyCollection<StructuralConstraint>.System.Collections.IList.Insert
	|
	|-RVA: 0x299F13C Offset: 0x299F13C VA: 0x299F13C
	|-ReadOnlyCollection<PlayerConcernDebug.ClubConcernCount>.System.Collections.IList.Insert
	|
	|-RVA: 0x29A011C Offset: 0x29A011C VA: 0x29A011C
	|-ReadOnlyCollection<SQLiteConnection.IndexedColumn>.System.Collections.IList.Insert
	|
	|-RVA: 0x29A10EC Offset: 0x29A10EC VA: 0x29A10EC
	|-ReadOnlyCollection<bool>.System.Collections.IList.Insert
	|
	|-RVA: 0x29A20B4 Offset: 0x29A20B4 VA: 0x29A20B4
	|-ReadOnlyCollection<byte>.System.Collections.IList.Insert
	|
	|-RVA: 0x29A307C Offset: 0x29A307C VA: 0x29A307C
	|-ReadOnlyCollection<char>.System.Collections.IList.Insert
	|
	|-RVA: 0x29A405C Offset: 0x29A405C VA: 0x29A405C
	|-ReadOnlyCollection<DictionaryEntry>.System.Collections.IList.Insert
	|
	|-RVA: 0x29A503C Offset: 0x29A503C VA: 0x29A503C
	|-ReadOnlyCollection<KeyValuePair<DateTime, object>>.System.Collections.IList.Insert
	|
	|-RVA: 0x29A601C Offset: 0x29A601C VA: 0x29A601C
	|-ReadOnlyCollection<KeyValuePair<short, object>>.System.Collections.IList.Insert
	|
	|-RVA: 0x29A6FE4 Offset: 0x29A6FE4 VA: 0x29A6FE4
	|-ReadOnlyCollection<KeyValuePair<int, byte>>.System.Collections.IList.Insert
	|
	|-RVA: 0x29A7FC4 Offset: 0x29A7FC4 VA: 0x29A7FC4
	|-ReadOnlyCollection<KeyValuePair<int, DateTime>>.System.Collections.IList.Insert
	|
	|-RVA: 0x29A8F8C Offset: 0x29A8F8C VA: 0x29A8F8C
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.IList.Insert
	|
	|-RVA: 0x29A9F54 Offset: 0x29A9F54 VA: 0x29A9F54
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.IList.Insert
	|
	|-RVA: 0x29AAF34 Offset: 0x29AAF34 VA: 0x29AAF34
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.IList.Insert
	|
	|-RVA: 0x29ABEFC Offset: 0x29ABEFC VA: 0x29ABEFC
	|-ReadOnlyCollection<KeyValuePair<int, float>>.System.Collections.IList.Insert
	|
	|-RVA: 0x29ACEDC Offset: 0x29ACEDC VA: 0x29ACEDC
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.IList.Insert
	|
	|-RVA: 0x29ADEBC Offset: 0x29ADEBC VA: 0x29ADEBC
	|-ReadOnlyCollection<KeyValuePair<object, float>>.System.Collections.IList.Insert
	|
	|-RVA: 0x29AEE84 Offset: 0x29AEE84 VA: 0x29AEE84
	|-ReadOnlyCollection<KeyValuePair<float, int>>.System.Collections.IList.Insert
	|
	|-RVA: 0x29AFE4C Offset: 0x29AFE4C VA: 0x29AFE4C
	|-ReadOnlyCollection<DateTime>.System.Collections.IList.Insert
	|
	|-RVA: 0x29B0E2C Offset: 0x29B0E2C VA: 0x29B0E2C
	|-ReadOnlyCollection<DateTimeOffset>.System.Collections.IList.Insert
	|
	|-RVA: 0x29B1E0C Offset: 0x29B1E0C VA: 0x29B1E0C
	|-ReadOnlyCollection<Decimal>.System.Collections.IList.Insert
	|
	|-RVA: 0x29B2DD4 Offset: 0x29B2DD4 VA: 0x29B2DD4
	|-ReadOnlyCollection<double>.System.Collections.IList.Insert
	|
	|-RVA: 0x29B3DB4 Offset: 0x29B3DB4 VA: 0x29B3DB4
	|-ReadOnlyCollection<ZipGenericExtraField>.System.Collections.IList.Insert
	|
	|-RVA: 0x29B4D7C Offset: 0x29B4D7C VA: 0x29B4D7C
	|-ReadOnlyCollection<short>.System.Collections.IList.Insert
	|
	|-RVA: 0x29B5D44 Offset: 0x29B5D44 VA: 0x29B5D44
	|-ReadOnlyCollection<int>.System.Collections.IList.Insert
	|
	|-RVA: 0x291524C Offset: 0x291524C VA: 0x291524C
	|-ReadOnlyCollection<Int32Enum>.System.Collections.IList.Insert
	|
	|-RVA: 0x2916214 Offset: 0x2916214 VA: 0x2916214
	|-ReadOnlyCollection<long>.System.Collections.IList.Insert
	|
	|-RVA: 0x29171DC Offset: 0x29171DC VA: 0x29171DC
	|-ReadOnlyCollection<IntPtr>.System.Collections.IList.Insert
	|
	|-RVA: 0x29181BC Offset: 0x29181BC VA: 0x29181BC
	|-ReadOnlyCollection<InterpretedFrameInfo>.System.Collections.IList.Insert
	|
	|-RVA: 0x29190C0 Offset: 0x29190C0 VA: 0x29190C0
	|-ReadOnlyCollection<object>.System.Collections.IList.Insert
	|
	|-RVA: 0x291A174 Offset: 0x291A174 VA: 0x291A174
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.IList.Insert
	|
	|-RVA: 0x291B154 Offset: 0x291B154 VA: 0x291B154
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.IList.Insert
	|
	|-RVA: 0x291C11C Offset: 0x291C11C VA: 0x291C11C
	|-ReadOnlyCollection<sbyte>.System.Collections.IList.Insert
	|
	|-RVA: 0x291D0E4 Offset: 0x291D0E4 VA: 0x291D0E4
	|-ReadOnlyCollection<float>.System.Collections.IList.Insert
	|
	|-RVA: 0x291E0AC Offset: 0x291E0AC VA: 0x291E0AC
	|-ReadOnlyCollection<TimeSpan>.System.Collections.IList.Insert
	|
	|-RVA: 0x291F074 Offset: 0x291F074 VA: 0x291F074
	|-ReadOnlyCollection<ushort>.System.Collections.IList.Insert
	|
	|-RVA: 0x292003C Offset: 0x292003C VA: 0x292003C
	|-ReadOnlyCollection<uint>.System.Collections.IList.Insert
	|
	|-RVA: 0x2921004 Offset: 0x2921004 VA: 0x2921004
	|-ReadOnlyCollection<ulong>.System.Collections.IList.Insert
	|
	|-RVA: 0x2921FE4 Offset: 0x2921FE4 VA: 0x2921FE4
	|-ReadOnlyCollection<ValueTuple<int, object>>.System.Collections.IList.Insert
	|
	|-RVA: 0x2923098 Offset: 0x2923098 VA: 0x2923098
	|-ReadOnlyCollection<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.IList.Insert
	|
	|-RVA: 0x2924078 Offset: 0x2924078 VA: 0x2924078
	|-ReadOnlyCollection<RangePositionInfo>.System.Collections.IList.Insert
	|
	|-RVA: 0x2925058 Offset: 0x2925058 VA: 0x2925058
	|-ReadOnlyCollection<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.IList.Insert
	|
	|-RVA: 0x2926110 Offset: 0x2926110 VA: 0x2926110
	|-ReadOnlyCollection<TexturePacker.SpriteData>.System.Collections.IList.Insert
	|
	|-RVA: 0x29271F0 Offset: 0x29271F0 VA: 0x29271F0
	|-ReadOnlyCollection<Settings.NotificationProfile>.System.Collections.IList.Insert
	|
	|-RVA: 0x29281B8 Offset: 0x29281B8 VA: 0x29281B8
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.IList.Insert
	|
	|-RVA: 0x2929198 Offset: 0x2929198 VA: 0x2929198
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.IList.Insert
	|
	|-RVA: 0x292A178 Offset: 0x292A178 VA: 0x292A178
	|-ReadOnlyCollection<Color32>.System.Collections.IList.Insert
	|
	|-RVA: 0x292B198 Offset: 0x292B198 VA: 0x292B198
	|-ReadOnlyCollection<Color>.System.Collections.IList.Insert
	|
	|-RVA: 0x292C26C Offset: 0x292C26C VA: 0x292C26C
	|-ReadOnlyCollection<RaycastResult>.System.Collections.IList.Insert
	|
	|-RVA: 0x292D278 Offset: 0x292D278 VA: 0x292D278
	|-ReadOnlyCollection<RenderGraphMutableResource>.System.Collections.IList.Insert
	|
	|-RVA: 0x292E240 Offset: 0x292E240 VA: 0x292E240
	|-ReadOnlyCollection<RenderGraphResource>.System.Collections.IList.Insert
	|
	|-RVA: 0x292F2F4 Offset: 0x292F2F4 VA: 0x292F2F4
	|-ReadOnlyCollection<ContourVertex>.System.Collections.IList.Insert
	|
	|-RVA: 0x29303AC Offset: 0x29303AC VA: 0x29303AC
	|-ReadOnlyCollection<ShadowUtility.Edge>.System.Collections.IList.Insert
	|
	|-RVA: 0x2931384 Offset: 0x2931384 VA: 0x2931384
	|-ReadOnlyCollection<GradientAlphaKey>.System.Collections.IList.Insert
	|
	|-RVA: 0x2932438 Offset: 0x2932438 VA: 0x2932438
	|-ReadOnlyCollection<GradientColorKey>.System.Collections.IList.Insert
	|
	|-RVA: 0x29334F0 Offset: 0x29334F0 VA: 0x29334F0
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.IList.Insert
	|
	|-RVA: 0x29344D0 Offset: 0x29344D0 VA: 0x29344D0
	|-ReadOnlyCollection<Playable>.System.Collections.IList.Insert
	|
	|-RVA: 0x27CA774 Offset: 0x27CA774 VA: 0x27CA774
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.IList.Insert
	|
	|-RVA: 0x27CB794 Offset: 0x27CB794 VA: 0x27CB794
	|-ReadOnlyCollection<Quaternion>.System.Collections.IList.Insert
	|
	|-RVA: 0x27CC860 Offset: 0x27CC860 VA: 0x27CC860
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.IList.Insert
	|
	|-RVA: 0x27CD840 Offset: 0x27CD840 VA: 0x27CD840
	|-ReadOnlyCollection<ShaderTagId>.System.Collections.IList.Insert
	|
	|-RVA: 0x27CE820 Offset: 0x27CE820 VA: 0x27CE820
	|-ReadOnlyCollection<GlyphRect>.System.Collections.IList.Insert
	|
	|-RVA: 0x27CF8EC Offset: 0x27CF8EC VA: 0x27CF8EC
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.Insert
	|
	|-RVA: 0x27D09A0 Offset: 0x27D09A0 VA: 0x27D09A0
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.IList.Insert
	|
	|-RVA: 0x27D1A54 Offset: 0x27D1A54 VA: 0x27D1A54
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.IList.Insert
	|
	|-RVA: 0x27D2B08 Offset: 0x27D2B08 VA: 0x27D2B08
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.Insert
	|
	|-RVA: 0x27D3B1C Offset: 0x27D3B1C VA: 0x27D3B1C
	|-ReadOnlyCollection<UICharInfo>.System.Collections.IList.Insert
	|
	|-RVA: 0x27D4AFC Offset: 0x27D4AFC VA: 0x27D4AFC
	|-ReadOnlyCollection<UILineInfo>.System.Collections.IList.Insert
	|
	|-RVA: 0x27D5BD0 Offset: 0x27D5BD0 VA: 0x27D5BD0
	|-ReadOnlyCollection<UIVertex>.System.Collections.IList.Insert
	|
	|-RVA: 0x27D6C84 Offset: 0x27D6C84 VA: 0x27D6C84
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.Insert
	|
	|-RVA: 0x27D7C5C Offset: 0x27D7C5C VA: 0x27D7C5C
	|-ReadOnlyCollection<Vector2>.System.Collections.IList.Insert
	|
	|-RVA: 0x27D8C70 Offset: 0x27D8C70 VA: 0x27D8C70
	|-ReadOnlyCollection<Vector3>.System.Collections.IList.Insert
	|
	|-RVA: 0x27D9C90 Offset: 0x27D9C90 VA: 0x27D9C90
	|-ReadOnlyCollection<Vector4>.System.Collections.IList.Insert
	|
	|-RVA: 0x27DAD44 Offset: 0x27DAD44 VA: 0x27DAD44
	|-ReadOnlyCollection<paragraph>.System.Collections.IList.Insert
	*/

	// RVA: -1 Offset: -1 Slot: 27
	private void System.Collections.IList.Remove(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26956BC Offset: 0x26956BC VA: 0x26956BC
	|-ReadOnlyCollection<BidStackData>.System.Collections.IList.Remove
	|
	|-RVA: 0x269669C Offset: 0x269669C VA: 0x269669C
	|-ReadOnlyCollection<ButtonInfo>.System.Collections.IList.Remove
	|
	|-RVA: 0x2697754 Offset: 0x2697754 VA: 0x2697754
	|-ReadOnlyCollection<CandleChartData.CandleValue>.System.Collections.IList.Remove
	|
	|-RVA: 0x2698734 Offset: 0x2698734 VA: 0x2698734
	|-ReadOnlyCollection<DoubleVector2>.System.Collections.IList.Remove
	|
	|-RVA: 0x2699748 Offset: 0x2699748 VA: 0x2699748
	|-ReadOnlyCollection<DoubleVector3>.System.Collections.IList.Remove
	|
	|-RVA: 0x269A81C Offset: 0x269A81C VA: 0x269A81C
	|-ReadOnlyCollection<MixedSeriesGenericValue>.System.Collections.IList.Remove
	|
	|-RVA: 0x269B7E4 Offset: 0x269B7E4 VA: 0x269B7E4
	|-ReadOnlyCollection<ChosenLeague.ClubValue>.System.Collections.IList.Remove
	|
	|-RVA: 0x269C7C4 Offset: 0x269C7C4 VA: 0x269C7C4
	|-ReadOnlyCollection<CameraState.CustomBlendable>.System.Collections.IList.Remove
	|
	|-RVA: 0x269D78C Offset: 0x269D78C VA: 0x269D78C
	|-ReadOnlyCollection<CinemachineClearShot.Pair>.System.Collections.IList.Remove
	|
	|-RVA: 0x269E754 Offset: 0x269E754 VA: 0x269E754
	|-ReadOnlyCollection<CinemachineStateDrivenCamera.HashPair>.System.Collections.IList.Remove
	|
	|-RVA: 0x269F758 Offset: 0x269F758 VA: 0x269F758
	|-ReadOnlyCollection<CupTeamsInfo>.System.Collections.IList.Remove
	|
	|-RVA: 0x26A0810 Offset: 0x26A0810 VA: 0x26A0810
	|-ReadOnlyCollection<GifImageDesc>.System.Collections.IList.Remove
	|
	|-RVA: 0x26A17D8 Offset: 0x26A17D8 VA: 0x26A17D8
	|-ReadOnlyCollection<LeagueWeekNumInfo>.System.Collections.IList.Remove
	|
	|-RVA: 0x2996E98 Offset: 0x2996E98 VA: 0x2996E98
	|-ReadOnlyCollection<JsonPosition>.System.Collections.IList.Remove
	|
	|-RVA: 0x2997E78 Offset: 0x2997E78 VA: 0x2997E78
	|-ReadOnlyCollection<StructMultiKey<object, object>>.System.Collections.IList.Remove
	|
	|-RVA: 0x2998F2C Offset: 0x2998F2C VA: 0x2998F2C
	|-ReadOnlyCollection<BIHNode>.System.Collections.IList.Remove
	|
	|-RVA: 0x2999FE4 Offset: 0x2999FE4 VA: 0x2999FE4
	|-ReadOnlyCollection<DFNode>.System.Collections.IList.Remove
	|
	|-RVA: 0x299AFAC Offset: 0x299AFAC VA: 0x299AFAC
	|-ReadOnlyCollection<HalfEdgeMesh.Face>.System.Collections.IList.Remove
	|
	|-RVA: 0x299C060 Offset: 0x299C060 VA: 0x299C060
	|-ReadOnlyCollection<HalfEdgeMesh.HalfEdge>.System.Collections.IList.Remove
	|
	|-RVA: 0x299D114 Offset: 0x299D114 VA: 0x299D114
	|-ReadOnlyCollection<HalfEdgeMesh.Vertex>.System.Collections.IList.Remove
	|
	|-RVA: 0x299E0F4 Offset: 0x299E0F4 VA: 0x299E0F4
	|-ReadOnlyCollection<StructuralConstraint>.System.Collections.IList.Remove
	|
	|-RVA: 0x299F148 Offset: 0x299F148 VA: 0x299F148
	|-ReadOnlyCollection<PlayerConcernDebug.ClubConcernCount>.System.Collections.IList.Remove
	|
	|-RVA: 0x29A0128 Offset: 0x29A0128 VA: 0x29A0128
	|-ReadOnlyCollection<SQLiteConnection.IndexedColumn>.System.Collections.IList.Remove
	|
	|-RVA: 0x29A10F8 Offset: 0x29A10F8 VA: 0x29A10F8
	|-ReadOnlyCollection<bool>.System.Collections.IList.Remove
	|
	|-RVA: 0x29A20C0 Offset: 0x29A20C0 VA: 0x29A20C0
	|-ReadOnlyCollection<byte>.System.Collections.IList.Remove
	|
	|-RVA: 0x29A3088 Offset: 0x29A3088 VA: 0x29A3088
	|-ReadOnlyCollection<char>.System.Collections.IList.Remove
	|
	|-RVA: 0x29A4068 Offset: 0x29A4068 VA: 0x29A4068
	|-ReadOnlyCollection<DictionaryEntry>.System.Collections.IList.Remove
	|
	|-RVA: 0x29A5048 Offset: 0x29A5048 VA: 0x29A5048
	|-ReadOnlyCollection<KeyValuePair<DateTime, object>>.System.Collections.IList.Remove
	|
	|-RVA: 0x29A6028 Offset: 0x29A6028 VA: 0x29A6028
	|-ReadOnlyCollection<KeyValuePair<short, object>>.System.Collections.IList.Remove
	|
	|-RVA: 0x29A6FF0 Offset: 0x29A6FF0 VA: 0x29A6FF0
	|-ReadOnlyCollection<KeyValuePair<int, byte>>.System.Collections.IList.Remove
	|
	|-RVA: 0x29A7FD0 Offset: 0x29A7FD0 VA: 0x29A7FD0
	|-ReadOnlyCollection<KeyValuePair<int, DateTime>>.System.Collections.IList.Remove
	|
	|-RVA: 0x29A8F98 Offset: 0x29A8F98 VA: 0x29A8F98
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.IList.Remove
	|
	|-RVA: 0x29A9F60 Offset: 0x29A9F60 VA: 0x29A9F60
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.IList.Remove
	|
	|-RVA: 0x29AAF40 Offset: 0x29AAF40 VA: 0x29AAF40
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.IList.Remove
	|
	|-RVA: 0x29ABF08 Offset: 0x29ABF08 VA: 0x29ABF08
	|-ReadOnlyCollection<KeyValuePair<int, float>>.System.Collections.IList.Remove
	|
	|-RVA: 0x29ACEE8 Offset: 0x29ACEE8 VA: 0x29ACEE8
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.IList.Remove
	|
	|-RVA: 0x29ADEC8 Offset: 0x29ADEC8 VA: 0x29ADEC8
	|-ReadOnlyCollection<KeyValuePair<object, float>>.System.Collections.IList.Remove
	|
	|-RVA: 0x29AEE90 Offset: 0x29AEE90 VA: 0x29AEE90
	|-ReadOnlyCollection<KeyValuePair<float, int>>.System.Collections.IList.Remove
	|
	|-RVA: 0x29AFE58 Offset: 0x29AFE58 VA: 0x29AFE58
	|-ReadOnlyCollection<DateTime>.System.Collections.IList.Remove
	|
	|-RVA: 0x29B0E38 Offset: 0x29B0E38 VA: 0x29B0E38
	|-ReadOnlyCollection<DateTimeOffset>.System.Collections.IList.Remove
	|
	|-RVA: 0x29B1E18 Offset: 0x29B1E18 VA: 0x29B1E18
	|-ReadOnlyCollection<Decimal>.System.Collections.IList.Remove
	|
	|-RVA: 0x29B2DE0 Offset: 0x29B2DE0 VA: 0x29B2DE0
	|-ReadOnlyCollection<double>.System.Collections.IList.Remove
	|
	|-RVA: 0x29B3DC0 Offset: 0x29B3DC0 VA: 0x29B3DC0
	|-ReadOnlyCollection<ZipGenericExtraField>.System.Collections.IList.Remove
	|
	|-RVA: 0x29B4D88 Offset: 0x29B4D88 VA: 0x29B4D88
	|-ReadOnlyCollection<short>.System.Collections.IList.Remove
	|
	|-RVA: 0x29B5D50 Offset: 0x29B5D50 VA: 0x29B5D50
	|-ReadOnlyCollection<int>.System.Collections.IList.Remove
	|
	|-RVA: 0x2915258 Offset: 0x2915258 VA: 0x2915258
	|-ReadOnlyCollection<Int32Enum>.System.Collections.IList.Remove
	|
	|-RVA: 0x2916220 Offset: 0x2916220 VA: 0x2916220
	|-ReadOnlyCollection<long>.System.Collections.IList.Remove
	|
	|-RVA: 0x29171E8 Offset: 0x29171E8 VA: 0x29171E8
	|-ReadOnlyCollection<IntPtr>.System.Collections.IList.Remove
	|
	|-RVA: 0x29181C8 Offset: 0x29181C8 VA: 0x29181C8
	|-ReadOnlyCollection<InterpretedFrameInfo>.System.Collections.IList.Remove
	|
	|-RVA: 0x29190CC Offset: 0x29190CC VA: 0x29190CC
	|-ReadOnlyCollection<object>.System.Collections.IList.Remove
	|
	|-RVA: 0x291A180 Offset: 0x291A180 VA: 0x291A180
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.IList.Remove
	|
	|-RVA: 0x291B160 Offset: 0x291B160 VA: 0x291B160
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.IList.Remove
	|
	|-RVA: 0x291C128 Offset: 0x291C128 VA: 0x291C128
	|-ReadOnlyCollection<sbyte>.System.Collections.IList.Remove
	|
	|-RVA: 0x291D0F0 Offset: 0x291D0F0 VA: 0x291D0F0
	|-ReadOnlyCollection<float>.System.Collections.IList.Remove
	|
	|-RVA: 0x291E0B8 Offset: 0x291E0B8 VA: 0x291E0B8
	|-ReadOnlyCollection<TimeSpan>.System.Collections.IList.Remove
	|
	|-RVA: 0x291F080 Offset: 0x291F080 VA: 0x291F080
	|-ReadOnlyCollection<ushort>.System.Collections.IList.Remove
	|
	|-RVA: 0x2920048 Offset: 0x2920048 VA: 0x2920048
	|-ReadOnlyCollection<uint>.System.Collections.IList.Remove
	|
	|-RVA: 0x2921010 Offset: 0x2921010 VA: 0x2921010
	|-ReadOnlyCollection<ulong>.System.Collections.IList.Remove
	|
	|-RVA: 0x2921FF0 Offset: 0x2921FF0 VA: 0x2921FF0
	|-ReadOnlyCollection<ValueTuple<int, object>>.System.Collections.IList.Remove
	|
	|-RVA: 0x29230A4 Offset: 0x29230A4 VA: 0x29230A4
	|-ReadOnlyCollection<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.IList.Remove
	|
	|-RVA: 0x2924084 Offset: 0x2924084 VA: 0x2924084
	|-ReadOnlyCollection<RangePositionInfo>.System.Collections.IList.Remove
	|
	|-RVA: 0x2925064 Offset: 0x2925064 VA: 0x2925064
	|-ReadOnlyCollection<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.IList.Remove
	|
	|-RVA: 0x292611C Offset: 0x292611C VA: 0x292611C
	|-ReadOnlyCollection<TexturePacker.SpriteData>.System.Collections.IList.Remove
	|
	|-RVA: 0x29271FC Offset: 0x29271FC VA: 0x29271FC
	|-ReadOnlyCollection<Settings.NotificationProfile>.System.Collections.IList.Remove
	|
	|-RVA: 0x29281C4 Offset: 0x29281C4 VA: 0x29281C4
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.IList.Remove
	|
	|-RVA: 0x29291A4 Offset: 0x29291A4 VA: 0x29291A4
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.IList.Remove
	|
	|-RVA: 0x292A184 Offset: 0x292A184 VA: 0x292A184
	|-ReadOnlyCollection<Color32>.System.Collections.IList.Remove
	|
	|-RVA: 0x292B1A4 Offset: 0x292B1A4 VA: 0x292B1A4
	|-ReadOnlyCollection<Color>.System.Collections.IList.Remove
	|
	|-RVA: 0x292C278 Offset: 0x292C278 VA: 0x292C278
	|-ReadOnlyCollection<RaycastResult>.System.Collections.IList.Remove
	|
	|-RVA: 0x292D284 Offset: 0x292D284 VA: 0x292D284
	|-ReadOnlyCollection<RenderGraphMutableResource>.System.Collections.IList.Remove
	|
	|-RVA: 0x292E24C Offset: 0x292E24C VA: 0x292E24C
	|-ReadOnlyCollection<RenderGraphResource>.System.Collections.IList.Remove
	|
	|-RVA: 0x292F300 Offset: 0x292F300 VA: 0x292F300
	|-ReadOnlyCollection<ContourVertex>.System.Collections.IList.Remove
	|
	|-RVA: 0x29303B8 Offset: 0x29303B8 VA: 0x29303B8
	|-ReadOnlyCollection<ShadowUtility.Edge>.System.Collections.IList.Remove
	|
	|-RVA: 0x2931390 Offset: 0x2931390 VA: 0x2931390
	|-ReadOnlyCollection<GradientAlphaKey>.System.Collections.IList.Remove
	|
	|-RVA: 0x2932444 Offset: 0x2932444 VA: 0x2932444
	|-ReadOnlyCollection<GradientColorKey>.System.Collections.IList.Remove
	|
	|-RVA: 0x29334FC Offset: 0x29334FC VA: 0x29334FC
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.IList.Remove
	|
	|-RVA: 0x29344DC Offset: 0x29344DC VA: 0x29344DC
	|-ReadOnlyCollection<Playable>.System.Collections.IList.Remove
	|
	|-RVA: 0x27CA780 Offset: 0x27CA780 VA: 0x27CA780
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.IList.Remove
	|
	|-RVA: 0x27CB7A0 Offset: 0x27CB7A0 VA: 0x27CB7A0
	|-ReadOnlyCollection<Quaternion>.System.Collections.IList.Remove
	|
	|-RVA: 0x27CC86C Offset: 0x27CC86C VA: 0x27CC86C
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.IList.Remove
	|
	|-RVA: 0x27CD84C Offset: 0x27CD84C VA: 0x27CD84C
	|-ReadOnlyCollection<ShaderTagId>.System.Collections.IList.Remove
	|
	|-RVA: 0x27CE82C Offset: 0x27CE82C VA: 0x27CE82C
	|-ReadOnlyCollection<GlyphRect>.System.Collections.IList.Remove
	|
	|-RVA: 0x27CF8F8 Offset: 0x27CF8F8 VA: 0x27CF8F8
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.Remove
	|
	|-RVA: 0x27D09AC Offset: 0x27D09AC VA: 0x27D09AC
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.IList.Remove
	|
	|-RVA: 0x27D1A60 Offset: 0x27D1A60 VA: 0x27D1A60
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.IList.Remove
	|
	|-RVA: 0x27D2B14 Offset: 0x27D2B14 VA: 0x27D2B14
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.Remove
	|
	|-RVA: 0x27D3B28 Offset: 0x27D3B28 VA: 0x27D3B28
	|-ReadOnlyCollection<UICharInfo>.System.Collections.IList.Remove
	|
	|-RVA: 0x27D4B08 Offset: 0x27D4B08 VA: 0x27D4B08
	|-ReadOnlyCollection<UILineInfo>.System.Collections.IList.Remove
	|
	|-RVA: 0x27D5BDC Offset: 0x27D5BDC VA: 0x27D5BDC
	|-ReadOnlyCollection<UIVertex>.System.Collections.IList.Remove
	|
	|-RVA: 0x27D6C90 Offset: 0x27D6C90 VA: 0x27D6C90
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.Remove
	|
	|-RVA: 0x27D7C68 Offset: 0x27D7C68 VA: 0x27D7C68
	|-ReadOnlyCollection<Vector2>.System.Collections.IList.Remove
	|
	|-RVA: 0x27D8C7C Offset: 0x27D8C7C VA: 0x27D8C7C
	|-ReadOnlyCollection<Vector3>.System.Collections.IList.Remove
	|
	|-RVA: 0x27D9C9C Offset: 0x27D9C9C VA: 0x27D9C9C
	|-ReadOnlyCollection<Vector4>.System.Collections.IList.Remove
	|
	|-RVA: 0x27DAD50 Offset: 0x27DAD50 VA: 0x27DAD50
	|-ReadOnlyCollection<paragraph>.System.Collections.IList.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 28
	private void System.Collections.IList.RemoveAt(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26956C8 Offset: 0x26956C8 VA: 0x26956C8
	|-ReadOnlyCollection<BidStackData>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x26966A8 Offset: 0x26966A8 VA: 0x26966A8
	|-ReadOnlyCollection<ButtonInfo>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x2697760 Offset: 0x2697760 VA: 0x2697760
	|-ReadOnlyCollection<CandleChartData.CandleValue>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x2698740 Offset: 0x2698740 VA: 0x2698740
	|-ReadOnlyCollection<DoubleVector2>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x2699754 Offset: 0x2699754 VA: 0x2699754
	|-ReadOnlyCollection<DoubleVector3>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x269A828 Offset: 0x269A828 VA: 0x269A828
	|-ReadOnlyCollection<MixedSeriesGenericValue>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x269B7F0 Offset: 0x269B7F0 VA: 0x269B7F0
	|-ReadOnlyCollection<ChosenLeague.ClubValue>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x269C7D0 Offset: 0x269C7D0 VA: 0x269C7D0
	|-ReadOnlyCollection<CameraState.CustomBlendable>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x269D798 Offset: 0x269D798 VA: 0x269D798
	|-ReadOnlyCollection<CinemachineClearShot.Pair>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x269E760 Offset: 0x269E760 VA: 0x269E760
	|-ReadOnlyCollection<CinemachineStateDrivenCamera.HashPair>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x269F764 Offset: 0x269F764 VA: 0x269F764
	|-ReadOnlyCollection<CupTeamsInfo>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x26A081C Offset: 0x26A081C VA: 0x26A081C
	|-ReadOnlyCollection<GifImageDesc>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x26A17E4 Offset: 0x26A17E4 VA: 0x26A17E4
	|-ReadOnlyCollection<LeagueWeekNumInfo>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x2996EA4 Offset: 0x2996EA4 VA: 0x2996EA4
	|-ReadOnlyCollection<JsonPosition>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x2997E84 Offset: 0x2997E84 VA: 0x2997E84
	|-ReadOnlyCollection<StructMultiKey<object, object>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x2998F38 Offset: 0x2998F38 VA: 0x2998F38
	|-ReadOnlyCollection<BIHNode>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x2999FF0 Offset: 0x2999FF0 VA: 0x2999FF0
	|-ReadOnlyCollection<DFNode>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x299AFB8 Offset: 0x299AFB8 VA: 0x299AFB8
	|-ReadOnlyCollection<HalfEdgeMesh.Face>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x299C06C Offset: 0x299C06C VA: 0x299C06C
	|-ReadOnlyCollection<HalfEdgeMesh.HalfEdge>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x299D120 Offset: 0x299D120 VA: 0x299D120
	|-ReadOnlyCollection<HalfEdgeMesh.Vertex>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x299E100 Offset: 0x299E100 VA: 0x299E100
	|-ReadOnlyCollection<StructuralConstraint>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x299F154 Offset: 0x299F154 VA: 0x299F154
	|-ReadOnlyCollection<PlayerConcernDebug.ClubConcernCount>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x29A0134 Offset: 0x29A0134 VA: 0x29A0134
	|-ReadOnlyCollection<SQLiteConnection.IndexedColumn>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x29A1104 Offset: 0x29A1104 VA: 0x29A1104
	|-ReadOnlyCollection<bool>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x29A20CC Offset: 0x29A20CC VA: 0x29A20CC
	|-ReadOnlyCollection<byte>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x29A3094 Offset: 0x29A3094 VA: 0x29A3094
	|-ReadOnlyCollection<char>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x29A4074 Offset: 0x29A4074 VA: 0x29A4074
	|-ReadOnlyCollection<DictionaryEntry>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x29A5054 Offset: 0x29A5054 VA: 0x29A5054
	|-ReadOnlyCollection<KeyValuePair<DateTime, object>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x29A6034 Offset: 0x29A6034 VA: 0x29A6034
	|-ReadOnlyCollection<KeyValuePair<short, object>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x29A6FFC Offset: 0x29A6FFC VA: 0x29A6FFC
	|-ReadOnlyCollection<KeyValuePair<int, byte>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x29A7FDC Offset: 0x29A7FDC VA: 0x29A7FDC
	|-ReadOnlyCollection<KeyValuePair<int, DateTime>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x29A8FA4 Offset: 0x29A8FA4 VA: 0x29A8FA4
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x29A9F6C Offset: 0x29A9F6C VA: 0x29A9F6C
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x29AAF4C Offset: 0x29AAF4C VA: 0x29AAF4C
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x29ABF14 Offset: 0x29ABF14 VA: 0x29ABF14
	|-ReadOnlyCollection<KeyValuePair<int, float>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x29ACEF4 Offset: 0x29ACEF4 VA: 0x29ACEF4
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x29ADED4 Offset: 0x29ADED4 VA: 0x29ADED4
	|-ReadOnlyCollection<KeyValuePair<object, float>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x29AEE9C Offset: 0x29AEE9C VA: 0x29AEE9C
	|-ReadOnlyCollection<KeyValuePair<float, int>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x29AFE64 Offset: 0x29AFE64 VA: 0x29AFE64
	|-ReadOnlyCollection<DateTime>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x29B0E44 Offset: 0x29B0E44 VA: 0x29B0E44
	|-ReadOnlyCollection<DateTimeOffset>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x29B1E24 Offset: 0x29B1E24 VA: 0x29B1E24
	|-ReadOnlyCollection<Decimal>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x29B2DEC Offset: 0x29B2DEC VA: 0x29B2DEC
	|-ReadOnlyCollection<double>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x29B3DCC Offset: 0x29B3DCC VA: 0x29B3DCC
	|-ReadOnlyCollection<ZipGenericExtraField>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x29B4D94 Offset: 0x29B4D94 VA: 0x29B4D94
	|-ReadOnlyCollection<short>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x29B5D5C Offset: 0x29B5D5C VA: 0x29B5D5C
	|-ReadOnlyCollection<int>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x2915264 Offset: 0x2915264 VA: 0x2915264
	|-ReadOnlyCollection<Int32Enum>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x291622C Offset: 0x291622C VA: 0x291622C
	|-ReadOnlyCollection<long>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x29171F4 Offset: 0x29171F4 VA: 0x29171F4
	|-ReadOnlyCollection<IntPtr>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x29181D4 Offset: 0x29181D4 VA: 0x29181D4
	|-ReadOnlyCollection<InterpretedFrameInfo>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x29190D8 Offset: 0x29190D8 VA: 0x29190D8
	|-ReadOnlyCollection<object>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x291A18C Offset: 0x291A18C VA: 0x291A18C
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x291B16C Offset: 0x291B16C VA: 0x291B16C
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x291C134 Offset: 0x291C134 VA: 0x291C134
	|-ReadOnlyCollection<sbyte>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x291D0FC Offset: 0x291D0FC VA: 0x291D0FC
	|-ReadOnlyCollection<float>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x291E0C4 Offset: 0x291E0C4 VA: 0x291E0C4
	|-ReadOnlyCollection<TimeSpan>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x291F08C Offset: 0x291F08C VA: 0x291F08C
	|-ReadOnlyCollection<ushort>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x2920054 Offset: 0x2920054 VA: 0x2920054
	|-ReadOnlyCollection<uint>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x292101C Offset: 0x292101C VA: 0x292101C
	|-ReadOnlyCollection<ulong>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x2921FFC Offset: 0x2921FFC VA: 0x2921FFC
	|-ReadOnlyCollection<ValueTuple<int, object>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x29230B0 Offset: 0x29230B0 VA: 0x29230B0
	|-ReadOnlyCollection<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x2924090 Offset: 0x2924090 VA: 0x2924090
	|-ReadOnlyCollection<RangePositionInfo>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x2925070 Offset: 0x2925070 VA: 0x2925070
	|-ReadOnlyCollection<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x2926128 Offset: 0x2926128 VA: 0x2926128
	|-ReadOnlyCollection<TexturePacker.SpriteData>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x2927208 Offset: 0x2927208 VA: 0x2927208
	|-ReadOnlyCollection<Settings.NotificationProfile>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x29281D0 Offset: 0x29281D0 VA: 0x29281D0
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x29291B0 Offset: 0x29291B0 VA: 0x29291B0
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x292A190 Offset: 0x292A190 VA: 0x292A190
	|-ReadOnlyCollection<Color32>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x292B1B0 Offset: 0x292B1B0 VA: 0x292B1B0
	|-ReadOnlyCollection<Color>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x292C284 Offset: 0x292C284 VA: 0x292C284
	|-ReadOnlyCollection<RaycastResult>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x292D290 Offset: 0x292D290 VA: 0x292D290
	|-ReadOnlyCollection<RenderGraphMutableResource>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x292E258 Offset: 0x292E258 VA: 0x292E258
	|-ReadOnlyCollection<RenderGraphResource>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x292F30C Offset: 0x292F30C VA: 0x292F30C
	|-ReadOnlyCollection<ContourVertex>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x29303C4 Offset: 0x29303C4 VA: 0x29303C4
	|-ReadOnlyCollection<ShadowUtility.Edge>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x293139C Offset: 0x293139C VA: 0x293139C
	|-ReadOnlyCollection<GradientAlphaKey>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x2932450 Offset: 0x2932450 VA: 0x2932450
	|-ReadOnlyCollection<GradientColorKey>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x2933508 Offset: 0x2933508 VA: 0x2933508
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x29344E8 Offset: 0x29344E8 VA: 0x29344E8
	|-ReadOnlyCollection<Playable>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x27CA78C Offset: 0x27CA78C VA: 0x27CA78C
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x27CB7AC Offset: 0x27CB7AC VA: 0x27CB7AC
	|-ReadOnlyCollection<Quaternion>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x27CC878 Offset: 0x27CC878 VA: 0x27CC878
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x27CD858 Offset: 0x27CD858 VA: 0x27CD858
	|-ReadOnlyCollection<ShaderTagId>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x27CE838 Offset: 0x27CE838 VA: 0x27CE838
	|-ReadOnlyCollection<GlyphRect>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x27CF904 Offset: 0x27CF904 VA: 0x27CF904
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x27D09B8 Offset: 0x27D09B8 VA: 0x27D09B8
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x27D1A6C Offset: 0x27D1A6C VA: 0x27D1A6C
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x27D2B20 Offset: 0x27D2B20 VA: 0x27D2B20
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x27D3B34 Offset: 0x27D3B34 VA: 0x27D3B34
	|-ReadOnlyCollection<UICharInfo>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x27D4B14 Offset: 0x27D4B14 VA: 0x27D4B14
	|-ReadOnlyCollection<UILineInfo>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x27D5BE8 Offset: 0x27D5BE8 VA: 0x27D5BE8
	|-ReadOnlyCollection<UIVertex>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x27D6C9C Offset: 0x27D6C9C VA: 0x27D6C9C
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x27D7C74 Offset: 0x27D7C74 VA: 0x27D7C74
	|-ReadOnlyCollection<Vector2>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x27D8C88 Offset: 0x27D8C88 VA: 0x27D8C88
	|-ReadOnlyCollection<Vector3>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x27D9CA8 Offset: 0x27D9CA8 VA: 0x27D9CA8
	|-ReadOnlyCollection<Vector4>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x27DAD5C Offset: 0x27DAD5C VA: 0x27DAD5C
	|-ReadOnlyCollection<paragraph>.System.Collections.IList.RemoveAt
	*/
}

// Namespace: System.Collections.ObjectModel
[DebuggerDisplayAttribute] // RVA: 0xD950FC Offset: 0xD950FC VA: 0xD950FC
[DefaultMemberAttribute] // RVA: 0xD950FC Offset: 0xD950FC VA: 0xD950FC
[DebuggerTypeProxyAttribute] // RVA: 0xD950FC Offset: 0xD950FC VA: 0xD950FC
[Serializable]
