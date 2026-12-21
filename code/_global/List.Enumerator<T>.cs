// namespace: (global)
// kind: struct
// source: dump.cs lines 166962-169430

public struct List.Enumerator<T> : IEnumerator<T>, IDisposable, IEnumerator // TypeDefIndex: 1525
{
	// Fields
	private List<T> list; // 0x0
	private int index; // 0x0
	private int version; // 0x0
	private T current; // 0x0

	// Properties
	public T Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(List<T> list) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF38444 Offset: 0xF38444 VA: 0xF38444
	|-List.Enumerator<BidStackData>..ctor
	|
	|-RVA: 0xF384C0 Offset: 0xF384C0 VA: 0xF384C0
	|-List.Enumerator<ButtonInfo>..ctor
	|
	|-RVA: 0xF3852C Offset: 0xF3852C VA: 0xF3852C
	|-List.Enumerator<CandleChartData.CandleValue>..ctor
	|
	|-RVA: 0xF385A8 Offset: 0xF385A8 VA: 0xF385A8
	|-List.Enumerator<DoubleVector2>..ctor
	|
	|-RVA: 0xF38610 Offset: 0xF38610 VA: 0xF38610
	|-List.Enumerator<DoubleVector3>..ctor
	|
	|-RVA: 0xF38680 Offset: 0xF38680 VA: 0xF38680
	|-List.Enumerator<MixedSeriesGenericValue>..ctor
	|
	|-RVA: 0xF386FC Offset: 0xF386FC VA: 0xF386FC
	|-List.Enumerator<ChosenLeague.ClubValue>..ctor
	|
	|-RVA: 0xF38764 Offset: 0xF38764 VA: 0xF38764
	|-List.Enumerator<CameraState.CustomBlendable>..ctor
	|
	|-RVA: 0xF387D0 Offset: 0xF387D0 VA: 0xF387D0
	|-List.Enumerator<CinemachineClearShot.Pair>..ctor
	|
	|-RVA: 0xF38838 Offset: 0xF38838 VA: 0xF38838
	|-List.Enumerator<CinemachineStateDrivenCamera.HashPair>..ctor
	|
	|-RVA: 0xF388A0 Offset: 0xF388A0 VA: 0xF388A0
	|-List.Enumerator<CupTeamsInfo>..ctor
	|
	|-RVA: 0xF38910 Offset: 0xF38910 VA: 0xF38910
	|-List.Enumerator<GifImageDesc>..ctor
	|
	|-RVA: 0xF3898C Offset: 0xF3898C VA: 0xF3898C
	|-List.Enumerator<LeagueWeekNumInfo>..ctor
	|
	|-RVA: 0xF389F4 Offset: 0xF389F4 VA: 0xF389F4
	|-List.Enumerator<JsonPosition>..ctor
	|
	|-RVA: 0xF38A6C Offset: 0xF38A6C VA: 0xF38A6C
	|-List.Enumerator<StructMultiKey<object, object>>..ctor
	|
	|-RVA: 0xF38AD8 Offset: 0xF38AD8 VA: 0xF38AD8
	|-List.Enumerator<BIHNode>..ctor
	|
	|-RVA: 0xF38B50 Offset: 0xF38B50 VA: 0xF38B50
	|-List.Enumerator<DFNode>..ctor
	|
	|-RVA: 0xF38BD0 Offset: 0xF38BD0 VA: 0xF38BD0
	|-List.Enumerator<HalfEdgeMesh.Face>..ctor
	|
	|-RVA: 0xF38C38 Offset: 0xF38C38 VA: 0xF38C38
	|-List.Enumerator<HalfEdgeMesh.HalfEdge>..ctor
	|
	|-RVA: 0xF38CB0 Offset: 0xF38CB0 VA: 0xF38CB0
	|-List.Enumerator<HalfEdgeMesh.Vertex>..ctor
	|
	|-RVA: 0xF38D28 Offset: 0xF38D28 VA: 0xF38D28
	|-List.Enumerator<StructuralConstraint>..ctor
	|
	|-RVA: 0xF38D94 Offset: 0xF38D94 VA: 0xF38D94
	|-List.Enumerator<PlayerConcernDebug.ClubConcernCount>..ctor
	|
	|-RVA: 0xF38E04 Offset: 0xF38E04 VA: 0xF38E04
	|-List.Enumerator<SQLiteConnection.IndexedColumn>..ctor
	|
	|-RVA: 0xF38E70 Offset: 0xF38E70 VA: 0xF38E70
	|-List.Enumerator<bool>..ctor
	|
	|-RVA: 0xF38ED8 Offset: 0xF38ED8 VA: 0xF38ED8
	|-List.Enumerator<byte>..ctor
	|
	|-RVA: 0xF38F40 Offset: 0xF38F40 VA: 0xF38F40
	|-List.Enumerator<char>..ctor
	|
	|-RVA: 0xF38FA8 Offset: 0xF38FA8 VA: 0xF38FA8
	|-List.Enumerator<DictionaryEntry>..ctor
	|
	|-RVA: 0xF39014 Offset: 0xF39014 VA: 0xF39014
	|-List.Enumerator<KeyValuePair<DateTime, object>>..ctor
	|
	|-RVA: 0xF39080 Offset: 0xF39080 VA: 0xF39080
	|-List.Enumerator<KeyValuePair<short, object>>..ctor
	|
	|-RVA: 0xF390EC Offset: 0xF390EC VA: 0xF390EC
	|-List.Enumerator<KeyValuePair<int, byte>>..ctor
	|
	|-RVA: 0xF39154 Offset: 0xF39154 VA: 0xF39154
	|-List.Enumerator<KeyValuePair<int, DateTime>>..ctor
	|
	|-RVA: 0xF391C0 Offset: 0xF391C0 VA: 0xF391C0
	|-List.Enumerator<KeyValuePair<int, short>>..ctor
	|
	|-RVA: 0xF39228 Offset: 0xF39228 VA: 0xF39228
	|-List.Enumerator<KeyValuePair<int, int>>..ctor
	|
	|-RVA: 0xF39290 Offset: 0xF39290 VA: 0xF39290
	|-List.Enumerator<KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0xF392FC Offset: 0xF392FC VA: 0xF392FC
	|-List.Enumerator<KeyValuePair<int, float>>..ctor
	|
	|-RVA: 0xF39364 Offset: 0xF39364 VA: 0xF39364
	|-List.Enumerator<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0xF393D0 Offset: 0xF393D0 VA: 0xF393D0
	|-List.Enumerator<KeyValuePair<object, float>>..ctor
	|
	|-RVA: 0xF3943C Offset: 0xF3943C VA: 0xF3943C
	|-List.Enumerator<KeyValuePair<float, int>>..ctor
	|
	|-RVA: 0xF394A4 Offset: 0xF394A4 VA: 0xF394A4
	|-List.Enumerator<DateTime>..ctor
	|
	|-RVA: 0xF3950C Offset: 0xF3950C VA: 0xF3950C
	|-List.Enumerator<DateTimeOffset>..ctor
	|
	|-RVA: 0xF39578 Offset: 0xF39578 VA: 0xF39578
	|-List.Enumerator<Decimal>..ctor
	|
	|-RVA: 0xF395E4 Offset: 0xF395E4 VA: 0xF395E4
	|-List.Enumerator<double>..ctor
	|
	|-RVA: 0xF3964C Offset: 0xF3964C VA: 0xF3964C
	|-List.Enumerator<ZipGenericExtraField>..ctor
	|
	|-RVA: 0xF396B8 Offset: 0xF396B8 VA: 0xF396B8
	|-List.Enumerator<short>..ctor
	|
	|-RVA: 0xF39720 Offset: 0xF39720 VA: 0xF39720
	|-List.Enumerator<int>..ctor
	|
	|-RVA: 0xF39784 Offset: 0xF39784 VA: 0xF39784
	|-List.Enumerator<Int32Enum>..ctor
	|
	|-RVA: 0xF397E8 Offset: 0xF397E8 VA: 0xF397E8
	|-List.Enumerator<long>..ctor
	|
	|-RVA: 0xF474DC Offset: 0xF474DC VA: 0xF474DC
	|-List.Enumerator<IntPtr>..ctor
	|
	|-RVA: 0xF47544 Offset: 0xF47544 VA: 0xF47544
	|-List.Enumerator<InterpretedFrameInfo>..ctor
	|
	|-RVA: 0xF475B0 Offset: 0xF475B0 VA: 0xF475B0
	|-List.Enumerator<object>..ctor
	|
	|-RVA: 0xF47618 Offset: 0xF47618 VA: 0xF47618
	|-List.Enumerator<sbyte>..ctor
	|
	|-RVA: 0xF47680 Offset: 0xF47680 VA: 0xF47680
	|-List.Enumerator<float>..ctor
	|
	|-RVA: 0xF476E4 Offset: 0xF476E4 VA: 0xF476E4
	|-List.Enumerator<TimeSpan>..ctor
	|
	|-RVA: 0xF4774C Offset: 0xF4774C VA: 0xF4774C
	|-List.Enumerator<ushort>..ctor
	|
	|-RVA: 0xF477B4 Offset: 0xF477B4 VA: 0xF477B4
	|-List.Enumerator<uint>..ctor
	|
	|-RVA: 0xF47818 Offset: 0xF47818 VA: 0xF47818
	|-List.Enumerator<ulong>..ctor
	|
	|-RVA: 0xF47880 Offset: 0xF47880 VA: 0xF47880
	|-List.Enumerator<ValueTuple<int, object>>..ctor
	|
	|-RVA: 0xF478EC Offset: 0xF478EC VA: 0xF478EC
	|-List.Enumerator<ValueTuple<object, ValueTuple<object, int>>>..ctor
	|
	|-RVA: 0xF47964 Offset: 0xF47964 VA: 0xF47964
	|-List.Enumerator<RangePositionInfo>..ctor
	|
	|-RVA: 0xF479D0 Offset: 0xF479D0 VA: 0xF479D0
	|-List.Enumerator<XmlSchemaObjectTable.XmlSchemaObjectEntry>..ctor
	|
	|-RVA: 0xF47A3C Offset: 0xF47A3C VA: 0xF47A3C
	|-List.Enumerator<TexturePacker.SpriteData>..ctor
	|
	|-RVA: 0xF47ABC Offset: 0xF47ABC VA: 0xF47ABC
	|-List.Enumerator<Settings.NotificationProfile>..ctor
	|
	|-RVA: 0xF47B38 Offset: 0xF47B38 VA: 0xF47B38
	|-List.Enumerator<AnimatorClipInfo>..ctor
	|
	|-RVA: 0xF47BA0 Offset: 0xF47BA0 VA: 0xF47BA0
	|-List.Enumerator<BeforeRenderHelper.OrderBlock>..ctor
	|
	|-RVA: 0xF47C0C Offset: 0xF47C0C VA: 0xF47C0C
	|-List.Enumerator<Color32>..ctor
	|
	|-RVA: 0xF47C70 Offset: 0xF47C70 VA: 0xF47C70
	|-List.Enumerator<Color>..ctor
	|
	|-RVA: 0xF47CDC Offset: 0xF47CDC VA: 0xF47CDC
	|-List.Enumerator<RaycastResult>..ctor
	|
	|-RVA: 0xF47D58 Offset: 0xF47D58 VA: 0xF47D58
	|-List.Enumerator<RenderGraphMutableResource>..ctor
	|
	|-RVA: 0xF47DCC Offset: 0xF47DCC VA: 0xF47DCC
	|-List.Enumerator<RenderGraphResource>..ctor
	|
	|-RVA: 0xF47E34 Offset: 0xF47E34 VA: 0xF47E34
	|-List.Enumerator<ContourVertex>..ctor
	|
	|-RVA: 0xF47EAC Offset: 0xF47EAC VA: 0xF47EAC
	|-List.Enumerator<ShadowUtility.Edge>..ctor
	|
	|-RVA: 0xF47F28 Offset: 0xF47F28 VA: 0xF47F28
	|-List.Enumerator<GradientAlphaKey>..ctor
	|
	|-RVA: 0xF47F90 Offset: 0xF47F90 VA: 0xF47F90
	|-List.Enumerator<GradientColorKey>..ctor
	|
	|-RVA: 0xF48008 Offset: 0xF48008 VA: 0xF48008
	|-List.Enumerator<Matrix4x4>..ctor
	|
	|-RVA: 0xF48088 Offset: 0xF48088 VA: 0xF48088
	|-List.Enumerator<Playable>..ctor
	|
	|-RVA: 0xF480F4 Offset: 0xF480F4 VA: 0xF480F4
	|-List.Enumerator<PlayableBinding>..ctor
	|
	|-RVA: 0xF48164 Offset: 0xF48164 VA: 0xF48164
	|-List.Enumerator<Quaternion>..ctor
	|
	|-RVA: 0xF481D0 Offset: 0xF481D0 VA: 0xF481D0
	|-List.Enumerator<RaycastHit2D>..ctor
	|
	|-RVA: 0xF4824C Offset: 0xF4824C VA: 0xF4824C
	|-List.Enumerator<ShaderTagId>..ctor
	|
	|-RVA: 0xF482B0 Offset: 0xF482B0 VA: 0xF482B0
	|-List.Enumerator<GlyphRect>..ctor
	|
	|-RVA: 0xF4831C Offset: 0xF4831C VA: 0xF4831C
	|-List.Enumerator<AnimationOutputWeightProcessor.WeightInfo>..ctor
	|
	|-RVA: 0xF48398 Offset: 0xF48398 VA: 0xF48398
	|-List.Enumerator<IntervalTreeNode>..ctor
	|
	|-RVA: 0xF48410 Offset: 0xF48410 VA: 0xF48410
	|-List.Enumerator<IntervalTree.Entry<object>>..ctor
	|
	|-RVA: 0xF48488 Offset: 0xF48488 VA: 0xF48488
	|-List.Enumerator<TimeNotificationBehaviour.NotificationEntry>..ctor
	|
	|-RVA: 0xF48500 Offset: 0xF48500 VA: 0xF48500
	|-List.Enumerator<UICharInfo>..ctor
	|
	|-RVA: 0xF48570 Offset: 0xF48570 VA: 0xF48570
	|-List.Enumerator<UILineInfo>..ctor
	|
	|-RVA: 0xF485DC Offset: 0xF485DC VA: 0xF485DC
	|-List.Enumerator<UIVertex>..ctor
	|
	|-RVA: 0xF48658 Offset: 0xF48658 VA: 0xF48658
	|-List.Enumerator<UnitySynchronizationContext.WorkRequest>..ctor
	|
	|-RVA: 0xF486D0 Offset: 0xF486D0 VA: 0xF486D0
	|-List.Enumerator<Vector2>..ctor
	|
	|-RVA: 0xF48738 Offset: 0xF48738 VA: 0xF48738
	|-List.Enumerator<Vector3>..ctor
	|
	|-RVA: 0xF487A8 Offset: 0xF487A8 VA: 0xF487A8
	|-List.Enumerator<Vector4>..ctor
	|
	|-RVA: 0xF48814 Offset: 0xF48814 VA: 0xF48814
	|-List.Enumerator<paragraph>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF475D8 Offset: 0xF475D8 VA: 0xF475D8
	|-List.Enumerator<Assist>.Dispose
	|-List.Enumerator<AwardsContainer>.Dispose
	|-List.Enumerator<BalanceSheet>.Dispose
	|-List.Enumerator<BillboardText>.Dispose
	|-List.Enumerator<ChosenLeague>.Dispose
	|-List.Enumerator<CinemachineCollider.VcamExtraState>.Dispose
	|-List.Enumerator<Club.PlayedFixtureDetails>.Dispose
	|-List.Enumerator<ClubScheduleInfo>.Dispose
	|-List.Enumerator<ConsoleCommand>.Dispose
	|-List.Enumerator<ContinentalComp>.Dispose
	|-List.Enumerator<Cup.CupBallNumberInfo>.Dispose
	|-List.Enumerator<Cup>.Dispose
	|-List.Enumerator<CupGroup>.Dispose
	|-List.Enumerator<EZThread.EZThreadRunner>.Dispose
	|-List.Enumerator<ES2AutoSave>.Dispose
	|-List.Enumerator<ES2AutoSaveComponentInfo>.Dispose
	|-List.Enumerator<FacilityLevel>.Dispose
	|-List.Enumerator<FacilityUnlock>.Dispose
	|-List.Enumerator<Fixture>.Dispose
	|-List.Enumerator<FixtureSet>.Dispose
	|-List.Enumerator<GameEvent>.Dispose
	|-List.Enumerator<Goal>.Dispose
	|-List.Enumerator<Participant>.Dispose
	|-List.Enumerator<InjuredPlayer>.Dispose
	|-List.Enumerator<Injury>.Dispose
	|-List.Enumerator<LeagueData>.Dispose
	|-List.Enumerator<LoanBid>.Dispose
	|-List.Enumerator<LoanProfile>.Dispose
	|-List.Enumerator<ManagerTrait>.Dispose
	|-List.Enumerator<MatchEditor.EditorFlagData>.Dispose
	|-List.Enumerator<Message>.Dispose
	|-List.Enumerator<MessageResponse>.Dispose
	|-List.Enumerator<MessageResponseRow>.Dispose
	|-List.Enumerator<CType>.Dispose
	|-List.Enumerator<CandidateFunctionMember>.Dispose
	|-List.Enumerator<UdConvInfo>.Dispose
	|-List.Enumerator<Name>.Dispose
	|-List.Enumerator<IXmlNode>.Dispose
	|-List.Enumerator<PathFilter>.Dispose
	|-List.Enumerator<QueryExpression>.Dispose
	|-List.Enumerator<JsonSerializerInternalReader.CreatorPropertyContext>.Dispose
	|-List.Enumerator<SerializationCallback>.Dispose
	|-List.Enumerator<SerializationErrorCallback>.Dispose
	|-List.Enumerator<IObiJobHandle>.Dispose
	|-List.Enumerator<ObiActor>.Dispose
	|-List.Enumerator<ObiAerodynamicConstraintsBatch>.Dispose
	|-List.Enumerator<ObiBendConstraintsBatch>.Dispose
	|-List.Enumerator<ObiBendTwistConstraintsBatch>.Dispose
	|-List.Enumerator<ObiChainConstraintsBatch>.Dispose
	|-List.Enumerator<ObiColliderHandle>.Dispose
	|-List.Enumerator<ObiCollisionMaterialHandle>.Dispose
	|-List.Enumerator<ObiDistanceConstraintsBatch>.Dispose
	|-List.Enumerator<ObiParticleGroup>.Dispose
	|-List.Enumerator<ObiRigidbodyHandle>.Dispose
	|-List.Enumerator<ObiShapeMatchingConstraintsBatch>.Dispose
	|-List.Enumerator<ObiSolver>.Dispose
	|-List.Enumerator<ObiStretchShearConstraintsBatch>.Dispose
	|-List.Enumerator<ObiTetherConstraintsBatch>.Dispose
	|-List.Enumerator<ObiVolumeConstraintsBatch>.Dispose
	|-List.Enumerator<PlayerAnimationData.ClipData>.Dispose
	|-List.Enumerator<PlayerAwardContainer>.Dispose
	|-List.Enumerator<PlayerConcern>.Dispose
	|-List.Enumerator<PlayerData>.Dispose
	|-List.Enumerator<PlayerForBestTeam>.Dispose
	|-List.Enumerator<PlayerTrainingAttributeReport>.Dispose
	|-List.Enumerator<PromoAdDatum>.Dispose
	|-List.Enumerator<PromotionLog>.Dispose
	|-List.Enumerator<PurchasedShopItem>.Dispose
	|-List.Enumerator<RatingBanding>.Dispose
	|-List.Enumerator<SQLiteCommand.Binding>.Dispose
	|-List.Enumerator<SQLiteConnection.ColumnInfo>.Dispose
	|-List.Enumerator<TableMapping.Column>.Dispose
	|-List.Enumerator<ScoutSearch>.Dispose
	|-List.Enumerator<ScoutSearchPlayer>.Dispose
	|-List.Enumerator<SignedUrlPassBack>.Dispose
	|-List.Enumerator<JSONNode>.Dispose
	|-List.Enumerator<Sub>.Dispose
	|-List.Enumerator<Action<bool>>.Dispose
	|-List.Enumerator<HashSet<int>>.Dispose
	|-List.Enumerator<List<object>>.Dispose
	|-List.Enumerator<DataColumn>.Dispose
	|-List.Enumerator<DataRelation>.Dispose
	|-List.Enumerator<DataRow>.Dispose
	|-List.Enumerator<DataTable>.Dispose
	|-List.Enumerator<Index>.Dispose
	|-List.Enumerator<ZipArchiveEntry>.Dispose
	|-List.Enumerator<BranchLabel>.Dispose
	|-List.Enumerator<ByRefUpdater>.Dispose
	|-List.Enumerator<LabelScopeInfo>.Dispose
	|-List.Enumerator<ModifierSpec>.Dispose
	|-List.Enumerator<NameValueHeaderValue>.Dispose
	|-List.Enumerator<RangeItemHeaderValue>.Dispose
	|-List.Enumerator<IPAddress>.Dispose
	|-List.Enumerator<MonoChunkStream.Chunk>.Dispose
	|-List.Enumerator<WebConnection>.Dispose
	|-List.Enumerator<WebConnectionGroup>.Dispose
	|-List.Enumerator<object>.Dispose
	|-List.Enumerator<EventInfo>.Dispose
	|-List.Enumerator<MemberInfo>.Dispose
	|-List.Enumerator<MethodInfo>.Dispose
	|-List.Enumerator<ExceptionDispatchInfo>.Dispose
	|-List.Enumerator<IContextProperty>.Dispose
	|-List.Enumerator<X509CertificateImpl>.Dispose
	|-List.Enumerator<string>.Dispose
	|-List.Enumerator<IAsyncLocal>.Dispose
	|-List.Enumerator<Task>.Dispose
	|-List.Enumerator<Thread>.Dispose
	|-List.Enumerator<Type>.Dispose
	|-List.Enumerator<TypeIdentifier>.Dispose
	|-List.Enumerator<XmlReflectionMember>.Dispose
	|-List.Enumerator<XmlQualifiedName>.Dispose
	|-List.Enumerator<Transfer>.Dispose
	|-List.Enumerator<TransferBid>.Dispose
	|-List.Enumerator<TransferTier>.Dispose
	|-List.Enumerator<TransferWindow>.Dispose
	|-List.Enumerator<Turn>.Dispose
	|-List.Enumerator<JSONNode>.Dispose
	|-List.Enumerator<ScheduledNotification>.Dispose
	|-List.Enumerator<AndroidJavaObject>.Dispose
	|-List.Enumerator<Animator>.Dispose
	|-List.Enumerator<Collider>.Dispose
	|-List.Enumerator<Component>.Dispose
	|-List.Enumerator<PersistentCall>.Dispose
	|-List.Enumerator<IAnimationWindowPreview>.Dispose
	|-List.Enumerator<Light2D>.Dispose
	|-List.Enumerator<GUILayoutEntry>.Dispose
	|-List.Enumerator<GameObject>.Dispose
	|-List.Enumerator<ISubsystem>.Dispose
	|-List.Enumerator<ISubsystemDescriptor>.Dispose
	|-List.Enumerator<ISubsystemDescriptorImpl>.Dispose
	|-List.Enumerator<MaterialPropertyBlock>.Dispose
	|-List.Enumerator<Mesh>.Dispose
	|-List.Enumerator<ProductDescription>.Dispose
	|-List.Enumerator<GooglePurchase>.Dispose
	|-List.Enumerator<DebugUI.Panel>.Dispose
	|-List.Enumerator<DebugUIHandlerIndirectToggle>.Dispose
	|-List.Enumerator<DebugUIHandlerValue>.Dispose
	|-List.Enumerator<DebugUIPrefabBundle>.Dispose
	|-List.Enumerator<ScriptableRendererFeature>.Dispose
	|-List.Enumerator<Volume>.Dispose
	|-List.Enumerator<VolumeComponent>.Dispose
	|-List.Enumerator<ScriptableObject>.Dispose
	|-List.Enumerator<Texture2D>.Dispose
	|-List.Enumerator<RuntimeElement>.Dispose
	|-List.Enumerator<TimelineClip>.Dispose
	|-List.Enumerator<Transform>.Dispose
	|-List.Enumerator<cMatch.CapturedDecisionData>.Dispose
	|-List.Enumerator<cNearest>.Dispose
	|-List.Enumerator<cPlayer>.Dispose
	|-List.Enumerator<cPlayerAction>.Dispose
	|-List.Enumerator<cPlayerAnimation>.Dispose
	|-List.Enumerator<cPlayerSpecificDecisionData>.Dispose
	|-List.Enumerator<cPlayerState>.Dispose
	|-List.Enumerator<cState>.Dispose
	|
	|-RVA: 0xF38474 Offset: 0xF38474 VA: 0xF38474
	|-List.Enumerator<BidStackData>.Dispose
	|
	|-RVA: 0xF384E8 Offset: 0xF384E8 VA: 0xF384E8
	|-List.Enumerator<ButtonInfo>.Dispose
	|
	|-RVA: 0xF3855C Offset: 0xF3855C VA: 0xF3855C
	|-List.Enumerator<CandleChartData.CandleValue>.Dispose
	|
	|-RVA: 0xF385D0 Offset: 0xF385D0 VA: 0xF385D0
	|-List.Enumerator<DoubleVector2>.Dispose
	|
	|-RVA: 0xF3863C Offset: 0xF3863C VA: 0xF3863C
	|-List.Enumerator<DoubleVector3>.Dispose
	|
	|-RVA: 0xF386B4 Offset: 0xF386B4 VA: 0xF386B4
	|-List.Enumerator<MixedSeriesGenericValue>.Dispose
	|
	|-RVA: 0xF38724 Offset: 0xF38724 VA: 0xF38724
	|-List.Enumerator<ChosenLeague.ClubValue>.Dispose
	|
	|-RVA: 0xF3878C Offset: 0xF3878C VA: 0xF3878C
	|-List.Enumerator<CameraState.CustomBlendable>.Dispose
	|
	|-RVA: 0xF387F8 Offset: 0xF387F8 VA: 0xF387F8
	|-List.Enumerator<CinemachineClearShot.Pair>.Dispose
	|
	|-RVA: 0xF38860 Offset: 0xF38860 VA: 0xF38860
	|-List.Enumerator<CinemachineStateDrivenCamera.HashPair>.Dispose
	|
	|-RVA: 0xF388C8 Offset: 0xF388C8 VA: 0xF388C8
	|-List.Enumerator<CupTeamsInfo>.Dispose
	|
	|-RVA: 0xF38940 Offset: 0xF38940 VA: 0xF38940
	|-List.Enumerator<GifImageDesc>.Dispose
	|
	|-RVA: 0xF389B4 Offset: 0xF389B4 VA: 0xF389B4
	|-List.Enumerator<LeagueWeekNumInfo>.Dispose
	|
	|-RVA: 0xF38A20 Offset: 0xF38A20 VA: 0xF38A20
	|-List.Enumerator<JsonPosition>.Dispose
	|
	|-RVA: 0xF38A94 Offset: 0xF38A94 VA: 0xF38A94
	|-List.Enumerator<StructMultiKey<object, object>>.Dispose
	|
	|-RVA: 0xF38B04 Offset: 0xF38B04 VA: 0xF38B04
	|-List.Enumerator<BIHNode>.Dispose
	|
	|-RVA: 0xF38B84 Offset: 0xF38B84 VA: 0xF38B84
	|-List.Enumerator<DFNode>.Dispose
	|
	|-RVA: 0xF38BF8 Offset: 0xF38BF8 VA: 0xF38BF8
	|-List.Enumerator<HalfEdgeMesh.Face>.Dispose
	|
	|-RVA: 0xF38C64 Offset: 0xF38C64 VA: 0xF38C64
	|-List.Enumerator<HalfEdgeMesh.HalfEdge>.Dispose
	|
	|-RVA: 0xF38CDC Offset: 0xF38CDC VA: 0xF38CDC
	|-List.Enumerator<HalfEdgeMesh.Vertex>.Dispose
	|
	|-RVA: 0xF38D50 Offset: 0xF38D50 VA: 0xF38D50
	|-List.Enumerator<StructuralConstraint>.Dispose
	|
	|-RVA: 0xF397A8 Offset: 0xF397A8 VA: 0xF397A8
	|-List.Enumerator<PlayerAnimation>.Dispose
	|-List.Enumerator<SeFixtureInfo.AttributeType>.Dispose
	|-List.Enumerator<SeFixtureInfo.TacticsInstType>.Dispose
	|-List.Enumerator<Int32Enum>.Dispose
	|-List.Enumerator<Training.TrainingSession>.Dispose
	|-List.Enumerator<ePlayerSquadStatus>.Dispose
	|
	|-RVA: 0xF38DC0 Offset: 0xF38DC0 VA: 0xF38DC0
	|-List.Enumerator<PlayerConcernDebug.ClubConcernCount>.Dispose
	|
	|-RVA: 0xF38E2C Offset: 0xF38E2C VA: 0xF38E2C
	|-List.Enumerator<SQLiteConnection.IndexedColumn>.Dispose
	|
	|-RVA: 0xF38E98 Offset: 0xF38E98 VA: 0xF38E98
	|-List.Enumerator<bool>.Dispose
	|
	|-RVA: 0xF38F00 Offset: 0xF38F00 VA: 0xF38F00
	|-List.Enumerator<byte>.Dispose
	|
	|-RVA: 0xF38F68 Offset: 0xF38F68 VA: 0xF38F68
	|-List.Enumerator<char>.Dispose
	|
	|-RVA: 0xF38FD0 Offset: 0xF38FD0 VA: 0xF38FD0
	|-List.Enumerator<DictionaryEntry>.Dispose
	|
	|-RVA: 0xF3903C Offset: 0xF3903C VA: 0xF3903C
	|-List.Enumerator<KeyValuePair<DateTime, object>>.Dispose
	|
	|-RVA: 0xF390A8 Offset: 0xF390A8 VA: 0xF390A8
	|-List.Enumerator<KeyValuePair<short, object>>.Dispose
	|
	|-RVA: 0xF39114 Offset: 0xF39114 VA: 0xF39114
	|-List.Enumerator<KeyValuePair<int, byte>>.Dispose
	|
	|-RVA: 0xF3917C Offset: 0xF3917C VA: 0xF3917C
	|-List.Enumerator<KeyValuePair<int, DateTime>>.Dispose
	|
	|-RVA: 0xF391E8 Offset: 0xF391E8 VA: 0xF391E8
	|-List.Enumerator<KeyValuePair<int, short>>.Dispose
	|
	|-RVA: 0xF39250 Offset: 0xF39250 VA: 0xF39250
	|-List.Enumerator<KeyValuePair<int, int>>.Dispose
	|
	|-RVA: 0xF392B8 Offset: 0xF392B8 VA: 0xF392B8
	|-List.Enumerator<KeyValuePair<int, object>>.Dispose
	|-List.Enumerator<KeyValuePair<int, GameObject>>.Dispose
	|
	|-RVA: 0xF39324 Offset: 0xF39324 VA: 0xF39324
	|-List.Enumerator<KeyValuePair<int, float>>.Dispose
	|
	|-RVA: 0xF3938C Offset: 0xF3938C VA: 0xF3938C
	|-List.Enumerator<KeyValuePair<object, object>>.Dispose
	|
	|-RVA: 0xF393F8 Offset: 0xF393F8 VA: 0xF393F8
	|-List.Enumerator<KeyValuePair<object, float>>.Dispose
	|-List.Enumerator<KeyValuePair<string, float>>.Dispose
	|
	|-RVA: 0xF39464 Offset: 0xF39464 VA: 0xF39464
	|-List.Enumerator<KeyValuePair<float, int>>.Dispose
	|
	|-RVA: 0xF394CC Offset: 0xF394CC VA: 0xF394CC
	|-List.Enumerator<DateTime>.Dispose
	|
	|-RVA: 0xF39534 Offset: 0xF39534 VA: 0xF39534
	|-List.Enumerator<DateTimeOffset>.Dispose
	|
	|-RVA: 0xF395A0 Offset: 0xF395A0 VA: 0xF395A0
	|-List.Enumerator<Decimal>.Dispose
	|
	|-RVA: 0xF3960C Offset: 0xF3960C VA: 0xF3960C
	|-List.Enumerator<double>.Dispose
	|
	|-RVA: 0xF39674 Offset: 0xF39674 VA: 0xF39674
	|-List.Enumerator<ZipGenericExtraField>.Dispose
	|
	|-RVA: 0xF396E0 Offset: 0xF396E0 VA: 0xF396E0
	|-List.Enumerator<short>.Dispose
	|
	|-RVA: 0xF39744 Offset: 0xF39744 VA: 0xF39744
	|-List.Enumerator<int>.Dispose
	|
	|-RVA: 0xF39810 Offset: 0xF39810 VA: 0xF39810
	|-List.Enumerator<long>.Dispose
	|
	|-RVA: 0xF47504 Offset: 0xF47504 VA: 0xF47504
	|-List.Enumerator<IntPtr>.Dispose
	|
	|-RVA: 0xF4756C Offset: 0xF4756C VA: 0xF4756C
	|-List.Enumerator<InterpretedFrameInfo>.Dispose
	|
	|-RVA: 0xF47640 Offset: 0xF47640 VA: 0xF47640
	|-List.Enumerator<sbyte>.Dispose
	|
	|-RVA: 0xF476A4 Offset: 0xF476A4 VA: 0xF476A4
	|-List.Enumerator<float>.Dispose
	|
	|-RVA: 0xF4770C Offset: 0xF4770C VA: 0xF4770C
	|-List.Enumerator<TimeSpan>.Dispose
	|
	|-RVA: 0xF47774 Offset: 0xF47774 VA: 0xF47774
	|-List.Enumerator<ushort>.Dispose
	|
	|-RVA: 0xF477D8 Offset: 0xF477D8 VA: 0xF477D8
	|-List.Enumerator<uint>.Dispose
	|
	|-RVA: 0xF47840 Offset: 0xF47840 VA: 0xF47840
	|-List.Enumerator<ulong>.Dispose
	|
	|-RVA: 0xF478A8 Offset: 0xF478A8 VA: 0xF478A8
	|-List.Enumerator<ValueTuple<int, object>>.Dispose
	|
	|-RVA: 0xF47918 Offset: 0xF47918 VA: 0xF47918
	|-List.Enumerator<ValueTuple<object, ValueTuple<object, int>>>.Dispose
	|-List.Enumerator<ValueTuple<object, ValueTuple<Type, int>>>.Dispose
	|
	|-RVA: 0xF4798C Offset: 0xF4798C VA: 0xF4798C
	|-List.Enumerator<RangePositionInfo>.Dispose
	|
	|-RVA: 0xF479F8 Offset: 0xF479F8 VA: 0xF479F8
	|-List.Enumerator<XmlSchemaObjectTable.XmlSchemaObjectEntry>.Dispose
	|
	|-RVA: 0xF47A70 Offset: 0xF47A70 VA: 0xF47A70
	|-List.Enumerator<TexturePacker.SpriteData>.Dispose
	|
	|-RVA: 0xF47AF0 Offset: 0xF47AF0 VA: 0xF47AF0
	|-List.Enumerator<Settings.NotificationProfile>.Dispose
	|
	|-RVA: 0xF47B60 Offset: 0xF47B60 VA: 0xF47B60
	|-List.Enumerator<AnimatorClipInfo>.Dispose
	|
	|-RVA: 0xF47BC8 Offset: 0xF47BC8 VA: 0xF47BC8
	|-List.Enumerator<BeforeRenderHelper.OrderBlock>.Dispose
	|
	|-RVA: 0xF47C30 Offset: 0xF47C30 VA: 0xF47C30
	|-List.Enumerator<Color32>.Dispose
	|
	|-RVA: 0xF47C98 Offset: 0xF47C98 VA: 0xF47C98
	|-List.Enumerator<Color>.Dispose
	|
	|-RVA: 0xF47D10 Offset: 0xF47D10 VA: 0xF47D10
	|-List.Enumerator<RaycastResult>.Dispose
	|
	|-RVA: 0xF47D84 Offset: 0xF47D84 VA: 0xF47D84
	|-List.Enumerator<RenderGraphMutableResource>.Dispose
	|
	|-RVA: 0xF47DF4 Offset: 0xF47DF4 VA: 0xF47DF4
	|-List.Enumerator<RenderGraphResource>.Dispose
	|
	|-RVA: 0xF47E60 Offset: 0xF47E60 VA: 0xF47E60
	|-List.Enumerator<ContourVertex>.Dispose
	|
	|-RVA: 0xF47EDC Offset: 0xF47EDC VA: 0xF47EDC
	|-List.Enumerator<ShadowUtility.Edge>.Dispose
	|
	|-RVA: 0xF47F50 Offset: 0xF47F50 VA: 0xF47F50
	|-List.Enumerator<GradientAlphaKey>.Dispose
	|
	|-RVA: 0xF47FBC Offset: 0xF47FBC VA: 0xF47FBC
	|-List.Enumerator<GradientColorKey>.Dispose
	|
	|-RVA: 0xF4803C Offset: 0xF4803C VA: 0xF4803C
	|-List.Enumerator<Matrix4x4>.Dispose
	|
	|-RVA: 0xF480B0 Offset: 0xF480B0 VA: 0xF480B0
	|-List.Enumerator<Playable>.Dispose
	|
	|-RVA: 0xF48120 Offset: 0xF48120 VA: 0xF48120
	|-List.Enumerator<PlayableBinding>.Dispose
	|
	|-RVA: 0xF4818C Offset: 0xF4818C VA: 0xF4818C
	|-List.Enumerator<Quaternion>.Dispose
	|
	|-RVA: 0xF48200 Offset: 0xF48200 VA: 0xF48200
	|-List.Enumerator<RaycastHit2D>.Dispose
	|
	|-RVA: 0xF48270 Offset: 0xF48270 VA: 0xF48270
	|-List.Enumerator<ShaderTagId>.Dispose
	|
	|-RVA: 0xF482D8 Offset: 0xF482D8 VA: 0xF482D8
	|-List.Enumerator<GlyphRect>.Dispose
	|
	|-RVA: 0xF4834C Offset: 0xF4834C VA: 0xF4834C
	|-List.Enumerator<AnimationOutputWeightProcessor.WeightInfo>.Dispose
	|
	|-RVA: 0xF483C4 Offset: 0xF483C4 VA: 0xF483C4
	|-List.Enumerator<IntervalTreeNode>.Dispose
	|
	|-RVA: 0xF4843C Offset: 0xF4843C VA: 0xF4843C
	|-List.Enumerator<IntervalTree.Entry<object>>.Dispose
	|
	|-RVA: 0xF484B4 Offset: 0xF484B4 VA: 0xF484B4
	|-List.Enumerator<TimeNotificationBehaviour.NotificationEntry>.Dispose
	|
	|-RVA: 0xF4852C Offset: 0xF4852C VA: 0xF4852C
	|-List.Enumerator<UICharInfo>.Dispose
	|
	|-RVA: 0xF48598 Offset: 0xF48598 VA: 0xF48598
	|-List.Enumerator<UILineInfo>.Dispose
	|
	|-RVA: 0xF48610 Offset: 0xF48610 VA: 0xF48610
	|-List.Enumerator<UIVertex>.Dispose
	|
	|-RVA: 0xF48684 Offset: 0xF48684 VA: 0xF48684
	|-List.Enumerator<UnitySynchronizationContext.WorkRequest>.Dispose
	|
	|-RVA: 0xF486F8 Offset: 0xF486F8 VA: 0xF486F8
	|-List.Enumerator<Vector2>.Dispose
	|
	|-RVA: 0xF48764 Offset: 0xF48764 VA: 0xF48764
	|-List.Enumerator<Vector3>.Dispose
	|
	|-RVA: 0xF487D0 Offset: 0xF487D0 VA: 0xF487D0
	|-List.Enumerator<Vector4>.Dispose
	|
	|-RVA: 0xF48840 Offset: 0xF48840 VA: 0xF48840
	|-List.Enumerator<paragraph>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF475DC Offset: 0xF475DC VA: 0xF475DC
	|-List.Enumerator<Assist>.MoveNext
	|-List.Enumerator<AwardsContainer>.MoveNext
	|-List.Enumerator<BalanceSheet>.MoveNext
	|-List.Enumerator<BillboardText>.MoveNext
	|-List.Enumerator<ChosenLeague>.MoveNext
	|-List.Enumerator<CinemachineCollider.VcamExtraState>.MoveNext
	|-List.Enumerator<Club.PlayedFixtureDetails>.MoveNext
	|-List.Enumerator<ClubScheduleInfo>.MoveNext
	|-List.Enumerator<ConsoleCommand>.MoveNext
	|-List.Enumerator<ContinentalComp>.MoveNext
	|-List.Enumerator<Cup.CupBallNumberInfo>.MoveNext
	|-List.Enumerator<Cup>.MoveNext
	|-List.Enumerator<CupGroup>.MoveNext
	|-List.Enumerator<EZThread.EZThreadRunner>.MoveNext
	|-List.Enumerator<ES2AutoSave>.MoveNext
	|-List.Enumerator<ES2AutoSaveComponentInfo>.MoveNext
	|-List.Enumerator<FacilityLevel>.MoveNext
	|-List.Enumerator<FacilityUnlock>.MoveNext
	|-List.Enumerator<Fixture>.MoveNext
	|-List.Enumerator<FixtureSet>.MoveNext
	|-List.Enumerator<GameEvent>.MoveNext
	|-List.Enumerator<Goal>.MoveNext
	|-List.Enumerator<Participant>.MoveNext
	|-List.Enumerator<InjuredPlayer>.MoveNext
	|-List.Enumerator<Injury>.MoveNext
	|-List.Enumerator<LeagueData>.MoveNext
	|-List.Enumerator<LoanBid>.MoveNext
	|-List.Enumerator<LoanProfile>.MoveNext
	|-List.Enumerator<ManagerTrait>.MoveNext
	|-List.Enumerator<MatchEditor.EditorFlagData>.MoveNext
	|-List.Enumerator<Message>.MoveNext
	|-List.Enumerator<MessageResponse>.MoveNext
	|-List.Enumerator<MessageResponseRow>.MoveNext
	|-List.Enumerator<CType>.MoveNext
	|-List.Enumerator<CandidateFunctionMember>.MoveNext
	|-List.Enumerator<UdConvInfo>.MoveNext
	|-List.Enumerator<Name>.MoveNext
	|-List.Enumerator<IXmlNode>.MoveNext
	|-List.Enumerator<PathFilter>.MoveNext
	|-List.Enumerator<QueryExpression>.MoveNext
	|-List.Enumerator<JsonSerializerInternalReader.CreatorPropertyContext>.MoveNext
	|-List.Enumerator<SerializationCallback>.MoveNext
	|-List.Enumerator<SerializationErrorCallback>.MoveNext
	|-List.Enumerator<IObiJobHandle>.MoveNext
	|-List.Enumerator<ObiActor>.MoveNext
	|-List.Enumerator<ObiAerodynamicConstraintsBatch>.MoveNext
	|-List.Enumerator<ObiBendConstraintsBatch>.MoveNext
	|-List.Enumerator<ObiBendTwistConstraintsBatch>.MoveNext
	|-List.Enumerator<ObiChainConstraintsBatch>.MoveNext
	|-List.Enumerator<ObiColliderHandle>.MoveNext
	|-List.Enumerator<ObiCollisionMaterialHandle>.MoveNext
	|-List.Enumerator<ObiDistanceConstraintsBatch>.MoveNext
	|-List.Enumerator<ObiParticleGroup>.MoveNext
	|-List.Enumerator<ObiRigidbodyHandle>.MoveNext
	|-List.Enumerator<ObiShapeMatchingConstraintsBatch>.MoveNext
	|-List.Enumerator<ObiSolver>.MoveNext
	|-List.Enumerator<ObiStretchShearConstraintsBatch>.MoveNext
	|-List.Enumerator<ObiTetherConstraintsBatch>.MoveNext
	|-List.Enumerator<ObiVolumeConstraintsBatch>.MoveNext
	|-List.Enumerator<PlayerAnimationData.ClipData>.MoveNext
	|-List.Enumerator<PlayerAwardContainer>.MoveNext
	|-List.Enumerator<PlayerConcern>.MoveNext
	|-List.Enumerator<PlayerData>.MoveNext
	|-List.Enumerator<PlayerForBestTeam>.MoveNext
	|-List.Enumerator<PlayerTrainingAttributeReport>.MoveNext
	|-List.Enumerator<PromoAdDatum>.MoveNext
	|-List.Enumerator<PromotionLog>.MoveNext
	|-List.Enumerator<PurchasedShopItem>.MoveNext
	|-List.Enumerator<RatingBanding>.MoveNext
	|-List.Enumerator<SQLiteCommand.Binding>.MoveNext
	|-List.Enumerator<SQLiteConnection.ColumnInfo>.MoveNext
	|-List.Enumerator<TableMapping.Column>.MoveNext
	|-List.Enumerator<ScoutSearch>.MoveNext
	|-List.Enumerator<ScoutSearchPlayer>.MoveNext
	|-List.Enumerator<SignedUrlPassBack>.MoveNext
	|-List.Enumerator<JSONNode>.MoveNext
	|-List.Enumerator<Sub>.MoveNext
	|-List.Enumerator<Action<bool>>.MoveNext
	|-List.Enumerator<HashSet<int>>.MoveNext
	|-List.Enumerator<List<object>>.MoveNext
	|-List.Enumerator<DataColumn>.MoveNext
	|-List.Enumerator<DataRelation>.MoveNext
	|-List.Enumerator<DataRow>.MoveNext
	|-List.Enumerator<DataTable>.MoveNext
	|-List.Enumerator<Index>.MoveNext
	|-List.Enumerator<ZipArchiveEntry>.MoveNext
	|-List.Enumerator<BranchLabel>.MoveNext
	|-List.Enumerator<ByRefUpdater>.MoveNext
	|-List.Enumerator<LabelScopeInfo>.MoveNext
	|-List.Enumerator<ModifierSpec>.MoveNext
	|-List.Enumerator<NameValueHeaderValue>.MoveNext
	|-List.Enumerator<RangeItemHeaderValue>.MoveNext
	|-List.Enumerator<IPAddress>.MoveNext
	|-List.Enumerator<MonoChunkStream.Chunk>.MoveNext
	|-List.Enumerator<WebConnection>.MoveNext
	|-List.Enumerator<WebConnectionGroup>.MoveNext
	|-List.Enumerator<object>.MoveNext
	|-List.Enumerator<EventInfo>.MoveNext
	|-List.Enumerator<MemberInfo>.MoveNext
	|-List.Enumerator<MethodInfo>.MoveNext
	|-List.Enumerator<ExceptionDispatchInfo>.MoveNext
	|-List.Enumerator<IContextProperty>.MoveNext
	|-List.Enumerator<X509CertificateImpl>.MoveNext
	|-List.Enumerator<string>.MoveNext
	|-List.Enumerator<IAsyncLocal>.MoveNext
	|-List.Enumerator<Task>.MoveNext
	|-List.Enumerator<Thread>.MoveNext
	|-List.Enumerator<Type>.MoveNext
	|-List.Enumerator<TypeIdentifier>.MoveNext
	|-List.Enumerator<XmlReflectionMember>.MoveNext
	|-List.Enumerator<XmlQualifiedName>.MoveNext
	|-List.Enumerator<Transfer>.MoveNext
	|-List.Enumerator<TransferBid>.MoveNext
	|-List.Enumerator<TransferTier>.MoveNext
	|-List.Enumerator<TransferWindow>.MoveNext
	|-List.Enumerator<Turn>.MoveNext
	|-List.Enumerator<JSONNode>.MoveNext
	|-List.Enumerator<ScheduledNotification>.MoveNext
	|-List.Enumerator<AndroidJavaObject>.MoveNext
	|-List.Enumerator<Animator>.MoveNext
	|-List.Enumerator<Collider>.MoveNext
	|-List.Enumerator<Component>.MoveNext
	|-List.Enumerator<PersistentCall>.MoveNext
	|-List.Enumerator<IAnimationWindowPreview>.MoveNext
	|-List.Enumerator<Light2D>.MoveNext
	|-List.Enumerator<GUILayoutEntry>.MoveNext
	|-List.Enumerator<GameObject>.MoveNext
	|-List.Enumerator<ISubsystem>.MoveNext
	|-List.Enumerator<ISubsystemDescriptor>.MoveNext
	|-List.Enumerator<ISubsystemDescriptorImpl>.MoveNext
	|-List.Enumerator<MaterialPropertyBlock>.MoveNext
	|-List.Enumerator<Mesh>.MoveNext
	|-List.Enumerator<ProductDescription>.MoveNext
	|-List.Enumerator<GooglePurchase>.MoveNext
	|-List.Enumerator<DebugUI.Panel>.MoveNext
	|-List.Enumerator<DebugUIHandlerIndirectToggle>.MoveNext
	|-List.Enumerator<DebugUIHandlerValue>.MoveNext
	|-List.Enumerator<DebugUIPrefabBundle>.MoveNext
	|-List.Enumerator<ScriptableRendererFeature>.MoveNext
	|-List.Enumerator<Volume>.MoveNext
	|-List.Enumerator<VolumeComponent>.MoveNext
	|-List.Enumerator<ScriptableObject>.MoveNext
	|-List.Enumerator<Texture2D>.MoveNext
	|-List.Enumerator<RuntimeElement>.MoveNext
	|-List.Enumerator<TimelineClip>.MoveNext
	|-List.Enumerator<Transform>.MoveNext
	|-List.Enumerator<cMatch.CapturedDecisionData>.MoveNext
	|-List.Enumerator<cNearest>.MoveNext
	|-List.Enumerator<cPlayer>.MoveNext
	|-List.Enumerator<cPlayerAction>.MoveNext
	|-List.Enumerator<cPlayerAnimation>.MoveNext
	|-List.Enumerator<cPlayerSpecificDecisionData>.MoveNext
	|-List.Enumerator<cPlayerState>.MoveNext
	|-List.Enumerator<cState>.MoveNext
	|
	|-RVA: 0xF38478 Offset: 0xF38478 VA: 0xF38478
	|-List.Enumerator<BidStackData>.MoveNext
	|
	|-RVA: 0xF384EC Offset: 0xF384EC VA: 0xF384EC
	|-List.Enumerator<ButtonInfo>.MoveNext
	|
	|-RVA: 0xF38560 Offset: 0xF38560 VA: 0xF38560
	|-List.Enumerator<CandleChartData.CandleValue>.MoveNext
	|
	|-RVA: 0xF385D4 Offset: 0xF385D4 VA: 0xF385D4
	|-List.Enumerator<DoubleVector2>.MoveNext
	|
	|-RVA: 0xF38640 Offset: 0xF38640 VA: 0xF38640
	|-List.Enumerator<DoubleVector3>.MoveNext
	|
	|-RVA: 0xF386B8 Offset: 0xF386B8 VA: 0xF386B8
	|-List.Enumerator<MixedSeriesGenericValue>.MoveNext
	|
	|-RVA: 0xF38728 Offset: 0xF38728 VA: 0xF38728
	|-List.Enumerator<ChosenLeague.ClubValue>.MoveNext
	|
	|-RVA: 0xF38790 Offset: 0xF38790 VA: 0xF38790
	|-List.Enumerator<CameraState.CustomBlendable>.MoveNext
	|
	|-RVA: 0xF387FC Offset: 0xF387FC VA: 0xF387FC
	|-List.Enumerator<CinemachineClearShot.Pair>.MoveNext
	|
	|-RVA: 0xF38864 Offset: 0xF38864 VA: 0xF38864
	|-List.Enumerator<CinemachineStateDrivenCamera.HashPair>.MoveNext
	|
	|-RVA: 0xF388CC Offset: 0xF388CC VA: 0xF388CC
	|-List.Enumerator<CupTeamsInfo>.MoveNext
	|
	|-RVA: 0xF38944 Offset: 0xF38944 VA: 0xF38944
	|-List.Enumerator<GifImageDesc>.MoveNext
	|
	|-RVA: 0xF389B8 Offset: 0xF389B8 VA: 0xF389B8
	|-List.Enumerator<LeagueWeekNumInfo>.MoveNext
	|
	|-RVA: 0xF38A24 Offset: 0xF38A24 VA: 0xF38A24
	|-List.Enumerator<JsonPosition>.MoveNext
	|
	|-RVA: 0xF38A98 Offset: 0xF38A98 VA: 0xF38A98
	|-List.Enumerator<StructMultiKey<object, object>>.MoveNext
	|
	|-RVA: 0xF38B08 Offset: 0xF38B08 VA: 0xF38B08
	|-List.Enumerator<BIHNode>.MoveNext
	|
	|-RVA: 0xF38B88 Offset: 0xF38B88 VA: 0xF38B88
	|-List.Enumerator<DFNode>.MoveNext
	|
	|-RVA: 0xF38BFC Offset: 0xF38BFC VA: 0xF38BFC
	|-List.Enumerator<HalfEdgeMesh.Face>.MoveNext
	|
	|-RVA: 0xF38C68 Offset: 0xF38C68 VA: 0xF38C68
	|-List.Enumerator<HalfEdgeMesh.HalfEdge>.MoveNext
	|
	|-RVA: 0xF38CE0 Offset: 0xF38CE0 VA: 0xF38CE0
	|-List.Enumerator<HalfEdgeMesh.Vertex>.MoveNext
	|
	|-RVA: 0xF38D54 Offset: 0xF38D54 VA: 0xF38D54
	|-List.Enumerator<StructuralConstraint>.MoveNext
	|
	|-RVA: 0xF397AC Offset: 0xF397AC VA: 0xF397AC
	|-List.Enumerator<PlayerAnimation>.MoveNext
	|-List.Enumerator<SeFixtureInfo.AttributeType>.MoveNext
	|-List.Enumerator<SeFixtureInfo.TacticsInstType>.MoveNext
	|-List.Enumerator<Int32Enum>.MoveNext
	|-List.Enumerator<Training.TrainingSession>.MoveNext
	|-List.Enumerator<ePlayerSquadStatus>.MoveNext
	|
	|-RVA: 0xF38DC4 Offset: 0xF38DC4 VA: 0xF38DC4
	|-List.Enumerator<PlayerConcernDebug.ClubConcernCount>.MoveNext
	|
	|-RVA: 0xF38E30 Offset: 0xF38E30 VA: 0xF38E30
	|-List.Enumerator<SQLiteConnection.IndexedColumn>.MoveNext
	|
	|-RVA: 0xF38E9C Offset: 0xF38E9C VA: 0xF38E9C
	|-List.Enumerator<bool>.MoveNext
	|
	|-RVA: 0xF38F04 Offset: 0xF38F04 VA: 0xF38F04
	|-List.Enumerator<byte>.MoveNext
	|
	|-RVA: 0xF38F6C Offset: 0xF38F6C VA: 0xF38F6C
	|-List.Enumerator<char>.MoveNext
	|
	|-RVA: 0xF38FD4 Offset: 0xF38FD4 VA: 0xF38FD4
	|-List.Enumerator<DictionaryEntry>.MoveNext
	|
	|-RVA: 0xF39040 Offset: 0xF39040 VA: 0xF39040
	|-List.Enumerator<KeyValuePair<DateTime, object>>.MoveNext
	|
	|-RVA: 0xF390AC Offset: 0xF390AC VA: 0xF390AC
	|-List.Enumerator<KeyValuePair<short, object>>.MoveNext
	|
	|-RVA: 0xF39118 Offset: 0xF39118 VA: 0xF39118
	|-List.Enumerator<KeyValuePair<int, byte>>.MoveNext
	|
	|-RVA: 0xF39180 Offset: 0xF39180 VA: 0xF39180
	|-List.Enumerator<KeyValuePair<int, DateTime>>.MoveNext
	|
	|-RVA: 0xF391EC Offset: 0xF391EC VA: 0xF391EC
	|-List.Enumerator<KeyValuePair<int, short>>.MoveNext
	|
	|-RVA: 0xF39254 Offset: 0xF39254 VA: 0xF39254
	|-List.Enumerator<KeyValuePair<int, int>>.MoveNext
	|
	|-RVA: 0xF392BC Offset: 0xF392BC VA: 0xF392BC
	|-List.Enumerator<KeyValuePair<int, object>>.MoveNext
	|-List.Enumerator<KeyValuePair<int, GameObject>>.MoveNext
	|
	|-RVA: 0xF39328 Offset: 0xF39328 VA: 0xF39328
	|-List.Enumerator<KeyValuePair<int, float>>.MoveNext
	|
	|-RVA: 0xF39390 Offset: 0xF39390 VA: 0xF39390
	|-List.Enumerator<KeyValuePair<object, object>>.MoveNext
	|
	|-RVA: 0xF393FC Offset: 0xF393FC VA: 0xF393FC
	|-List.Enumerator<KeyValuePair<object, float>>.MoveNext
	|-List.Enumerator<KeyValuePair<string, float>>.MoveNext
	|
	|-RVA: 0xF39468 Offset: 0xF39468 VA: 0xF39468
	|-List.Enumerator<KeyValuePair<float, int>>.MoveNext
	|
	|-RVA: 0xF394D0 Offset: 0xF394D0 VA: 0xF394D0
	|-List.Enumerator<DateTime>.MoveNext
	|
	|-RVA: 0xF39538 Offset: 0xF39538 VA: 0xF39538
	|-List.Enumerator<DateTimeOffset>.MoveNext
	|
	|-RVA: 0xF395A4 Offset: 0xF395A4 VA: 0xF395A4
	|-List.Enumerator<Decimal>.MoveNext
	|
	|-RVA: 0xF39610 Offset: 0xF39610 VA: 0xF39610
	|-List.Enumerator<double>.MoveNext
	|
	|-RVA: 0xF39678 Offset: 0xF39678 VA: 0xF39678
	|-List.Enumerator<ZipGenericExtraField>.MoveNext
	|
	|-RVA: 0xF396E4 Offset: 0xF396E4 VA: 0xF396E4
	|-List.Enumerator<short>.MoveNext
	|
	|-RVA: 0xF39748 Offset: 0xF39748 VA: 0xF39748
	|-List.Enumerator<int>.MoveNext
	|
	|-RVA: 0xF39814 Offset: 0xF39814 VA: 0xF39814
	|-List.Enumerator<long>.MoveNext
	|
	|-RVA: 0xF47508 Offset: 0xF47508 VA: 0xF47508
	|-List.Enumerator<IntPtr>.MoveNext
	|
	|-RVA: 0xF47570 Offset: 0xF47570 VA: 0xF47570
	|-List.Enumerator<InterpretedFrameInfo>.MoveNext
	|
	|-RVA: 0xF47644 Offset: 0xF47644 VA: 0xF47644
	|-List.Enumerator<sbyte>.MoveNext
	|
	|-RVA: 0xF476A8 Offset: 0xF476A8 VA: 0xF476A8
	|-List.Enumerator<float>.MoveNext
	|
	|-RVA: 0xF47710 Offset: 0xF47710 VA: 0xF47710
	|-List.Enumerator<TimeSpan>.MoveNext
	|
	|-RVA: 0xF47778 Offset: 0xF47778 VA: 0xF47778
	|-List.Enumerator<ushort>.MoveNext
	|
	|-RVA: 0xF477DC Offset: 0xF477DC VA: 0xF477DC
	|-List.Enumerator<uint>.MoveNext
	|
	|-RVA: 0xF47844 Offset: 0xF47844 VA: 0xF47844
	|-List.Enumerator<ulong>.MoveNext
	|
	|-RVA: 0xF478AC Offset: 0xF478AC VA: 0xF478AC
	|-List.Enumerator<ValueTuple<int, object>>.MoveNext
	|
	|-RVA: 0xF4791C Offset: 0xF4791C VA: 0xF4791C
	|-List.Enumerator<ValueTuple<object, ValueTuple<object, int>>>.MoveNext
	|-List.Enumerator<ValueTuple<object, ValueTuple<Type, int>>>.MoveNext
	|
	|-RVA: 0xF47990 Offset: 0xF47990 VA: 0xF47990
	|-List.Enumerator<RangePositionInfo>.MoveNext
	|
	|-RVA: 0xF479FC Offset: 0xF479FC VA: 0xF479FC
	|-List.Enumerator<XmlSchemaObjectTable.XmlSchemaObjectEntry>.MoveNext
	|
	|-RVA: 0xF47A74 Offset: 0xF47A74 VA: 0xF47A74
	|-List.Enumerator<TexturePacker.SpriteData>.MoveNext
	|
	|-RVA: 0xF47AF4 Offset: 0xF47AF4 VA: 0xF47AF4
	|-List.Enumerator<Settings.NotificationProfile>.MoveNext
	|
	|-RVA: 0xF47B64 Offset: 0xF47B64 VA: 0xF47B64
	|-List.Enumerator<AnimatorClipInfo>.MoveNext
	|
	|-RVA: 0xF47BCC Offset: 0xF47BCC VA: 0xF47BCC
	|-List.Enumerator<BeforeRenderHelper.OrderBlock>.MoveNext
	|
	|-RVA: 0xF47C34 Offset: 0xF47C34 VA: 0xF47C34
	|-List.Enumerator<Color32>.MoveNext
	|
	|-RVA: 0xF47C9C Offset: 0xF47C9C VA: 0xF47C9C
	|-List.Enumerator<Color>.MoveNext
	|
	|-RVA: 0xF47D14 Offset: 0xF47D14 VA: 0xF47D14
	|-List.Enumerator<RaycastResult>.MoveNext
	|
	|-RVA: 0xF47D88 Offset: 0xF47D88 VA: 0xF47D88
	|-List.Enumerator<RenderGraphMutableResource>.MoveNext
	|
	|-RVA: 0xF47DF8 Offset: 0xF47DF8 VA: 0xF47DF8
	|-List.Enumerator<RenderGraphResource>.MoveNext
	|
	|-RVA: 0xF47E64 Offset: 0xF47E64 VA: 0xF47E64
	|-List.Enumerator<ContourVertex>.MoveNext
	|
	|-RVA: 0xF47EE0 Offset: 0xF47EE0 VA: 0xF47EE0
	|-List.Enumerator<ShadowUtility.Edge>.MoveNext
	|
	|-RVA: 0xF47F54 Offset: 0xF47F54 VA: 0xF47F54
	|-List.Enumerator<GradientAlphaKey>.MoveNext
	|
	|-RVA: 0xF47FC0 Offset: 0xF47FC0 VA: 0xF47FC0
	|-List.Enumerator<GradientColorKey>.MoveNext
	|
	|-RVA: 0xF48040 Offset: 0xF48040 VA: 0xF48040
	|-List.Enumerator<Matrix4x4>.MoveNext
	|
	|-RVA: 0xF480B4 Offset: 0xF480B4 VA: 0xF480B4
	|-List.Enumerator<Playable>.MoveNext
	|
	|-RVA: 0xF48124 Offset: 0xF48124 VA: 0xF48124
	|-List.Enumerator<PlayableBinding>.MoveNext
	|
	|-RVA: 0xF48190 Offset: 0xF48190 VA: 0xF48190
	|-List.Enumerator<Quaternion>.MoveNext
	|
	|-RVA: 0xF48204 Offset: 0xF48204 VA: 0xF48204
	|-List.Enumerator<RaycastHit2D>.MoveNext
	|
	|-RVA: 0xF48274 Offset: 0xF48274 VA: 0xF48274
	|-List.Enumerator<ShaderTagId>.MoveNext
	|
	|-RVA: 0xF482DC Offset: 0xF482DC VA: 0xF482DC
	|-List.Enumerator<GlyphRect>.MoveNext
	|
	|-RVA: 0xF48350 Offset: 0xF48350 VA: 0xF48350
	|-List.Enumerator<AnimationOutputWeightProcessor.WeightInfo>.MoveNext
	|
	|-RVA: 0xF483C8 Offset: 0xF483C8 VA: 0xF483C8
	|-List.Enumerator<IntervalTreeNode>.MoveNext
	|
	|-RVA: 0xF48440 Offset: 0xF48440 VA: 0xF48440
	|-List.Enumerator<IntervalTree.Entry<object>>.MoveNext
	|
	|-RVA: 0xF484B8 Offset: 0xF484B8 VA: 0xF484B8
	|-List.Enumerator<TimeNotificationBehaviour.NotificationEntry>.MoveNext
	|
	|-RVA: 0xF48530 Offset: 0xF48530 VA: 0xF48530
	|-List.Enumerator<UICharInfo>.MoveNext
	|
	|-RVA: 0xF4859C Offset: 0xF4859C VA: 0xF4859C
	|-List.Enumerator<UILineInfo>.MoveNext
	|
	|-RVA: 0xF48614 Offset: 0xF48614 VA: 0xF48614
	|-List.Enumerator<UIVertex>.MoveNext
	|
	|-RVA: 0xF48688 Offset: 0xF48688 VA: 0xF48688
	|-List.Enumerator<UnitySynchronizationContext.WorkRequest>.MoveNext
	|
	|-RVA: 0xF486FC Offset: 0xF486FC VA: 0xF486FC
	|-List.Enumerator<Vector2>.MoveNext
	|
	|-RVA: 0xF48768 Offset: 0xF48768 VA: 0xF48768
	|-List.Enumerator<Vector3>.MoveNext
	|
	|-RVA: 0xF487D4 Offset: 0xF487D4 VA: 0xF487D4
	|-List.Enumerator<Vector4>.MoveNext
	|
	|-RVA: 0xF48844 Offset: 0xF48844 VA: 0xF48844
	|-List.Enumerator<paragraph>.MoveNext
	*/

	// RVA: -1 Offset: -1
	private bool MoveNextRare() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF38480 Offset: 0xF38480 VA: 0xF38480
	|-List.Enumerator<BidStackData>.MoveNextRare
	|
	|-RVA: 0xF384F4 Offset: 0xF384F4 VA: 0xF384F4
	|-List.Enumerator<ButtonInfo>.MoveNextRare
	|
	|-RVA: 0xF38568 Offset: 0xF38568 VA: 0xF38568
	|-List.Enumerator<CandleChartData.CandleValue>.MoveNextRare
	|
	|-RVA: 0xF385DC Offset: 0xF385DC VA: 0xF385DC
	|-List.Enumerator<DoubleVector2>.MoveNextRare
	|
	|-RVA: 0xF38648 Offset: 0xF38648 VA: 0xF38648
	|-List.Enumerator<DoubleVector3>.MoveNextRare
	|
	|-RVA: 0xF386C0 Offset: 0xF386C0 VA: 0xF386C0
	|-List.Enumerator<MixedSeriesGenericValue>.MoveNextRare
	|
	|-RVA: 0xF38730 Offset: 0xF38730 VA: 0xF38730
	|-List.Enumerator<ChosenLeague.ClubValue>.MoveNextRare
	|
	|-RVA: 0xF38798 Offset: 0xF38798 VA: 0xF38798
	|-List.Enumerator<CameraState.CustomBlendable>.MoveNextRare
	|
	|-RVA: 0xF38804 Offset: 0xF38804 VA: 0xF38804
	|-List.Enumerator<CinemachineClearShot.Pair>.MoveNextRare
	|
	|-RVA: 0xF3886C Offset: 0xF3886C VA: 0xF3886C
	|-List.Enumerator<CinemachineStateDrivenCamera.HashPair>.MoveNextRare
	|
	|-RVA: 0xF388D4 Offset: 0xF388D4 VA: 0xF388D4
	|-List.Enumerator<CupTeamsInfo>.MoveNextRare
	|
	|-RVA: 0xF3894C Offset: 0xF3894C VA: 0xF3894C
	|-List.Enumerator<GifImageDesc>.MoveNextRare
	|
	|-RVA: 0xF389C0 Offset: 0xF389C0 VA: 0xF389C0
	|-List.Enumerator<LeagueWeekNumInfo>.MoveNextRare
	|
	|-RVA: 0xF38A2C Offset: 0xF38A2C VA: 0xF38A2C
	|-List.Enumerator<JsonPosition>.MoveNextRare
	|
	|-RVA: 0xF38AA0 Offset: 0xF38AA0 VA: 0xF38AA0
	|-List.Enumerator<StructMultiKey<object, object>>.MoveNextRare
	|
	|-RVA: 0xF38B10 Offset: 0xF38B10 VA: 0xF38B10
	|-List.Enumerator<BIHNode>.MoveNextRare
	|
	|-RVA: 0xF38B90 Offset: 0xF38B90 VA: 0xF38B90
	|-List.Enumerator<DFNode>.MoveNextRare
	|
	|-RVA: 0xF38C04 Offset: 0xF38C04 VA: 0xF38C04
	|-List.Enumerator<HalfEdgeMesh.Face>.MoveNextRare
	|
	|-RVA: 0xF38C70 Offset: 0xF38C70 VA: 0xF38C70
	|-List.Enumerator<HalfEdgeMesh.HalfEdge>.MoveNextRare
	|
	|-RVA: 0xF38CE8 Offset: 0xF38CE8 VA: 0xF38CE8
	|-List.Enumerator<HalfEdgeMesh.Vertex>.MoveNextRare
	|
	|-RVA: 0xF38D5C Offset: 0xF38D5C VA: 0xF38D5C
	|-List.Enumerator<StructuralConstraint>.MoveNextRare
	|
	|-RVA: 0xF38DCC Offset: 0xF38DCC VA: 0xF38DCC
	|-List.Enumerator<PlayerConcernDebug.ClubConcernCount>.MoveNextRare
	|
	|-RVA: 0xF38E38 Offset: 0xF38E38 VA: 0xF38E38
	|-List.Enumerator<SQLiteConnection.IndexedColumn>.MoveNextRare
	|
	|-RVA: 0xF38EA4 Offset: 0xF38EA4 VA: 0xF38EA4
	|-List.Enumerator<bool>.MoveNextRare
	|
	|-RVA: 0xF38F0C Offset: 0xF38F0C VA: 0xF38F0C
	|-List.Enumerator<byte>.MoveNextRare
	|
	|-RVA: 0xF38F74 Offset: 0xF38F74 VA: 0xF38F74
	|-List.Enumerator<char>.MoveNextRare
	|
	|-RVA: 0xF38FDC Offset: 0xF38FDC VA: 0xF38FDC
	|-List.Enumerator<DictionaryEntry>.MoveNextRare
	|
	|-RVA: 0xF39048 Offset: 0xF39048 VA: 0xF39048
	|-List.Enumerator<KeyValuePair<DateTime, object>>.MoveNextRare
	|
	|-RVA: 0xF390B4 Offset: 0xF390B4 VA: 0xF390B4
	|-List.Enumerator<KeyValuePair<short, object>>.MoveNextRare
	|
	|-RVA: 0xF39120 Offset: 0xF39120 VA: 0xF39120
	|-List.Enumerator<KeyValuePair<int, byte>>.MoveNextRare
	|
	|-RVA: 0xF39188 Offset: 0xF39188 VA: 0xF39188
	|-List.Enumerator<KeyValuePair<int, DateTime>>.MoveNextRare
	|
	|-RVA: 0xF391F4 Offset: 0xF391F4 VA: 0xF391F4
	|-List.Enumerator<KeyValuePair<int, short>>.MoveNextRare
	|
	|-RVA: 0xF3925C Offset: 0xF3925C VA: 0xF3925C
	|-List.Enumerator<KeyValuePair<int, int>>.MoveNextRare
	|
	|-RVA: 0xF392C4 Offset: 0xF392C4 VA: 0xF392C4
	|-List.Enumerator<KeyValuePair<int, object>>.MoveNextRare
	|
	|-RVA: 0xF39330 Offset: 0xF39330 VA: 0xF39330
	|-List.Enumerator<KeyValuePair<int, float>>.MoveNextRare
	|
	|-RVA: 0xF39398 Offset: 0xF39398 VA: 0xF39398
	|-List.Enumerator<KeyValuePair<object, object>>.MoveNextRare
	|
	|-RVA: 0xF39404 Offset: 0xF39404 VA: 0xF39404
	|-List.Enumerator<KeyValuePair<object, float>>.MoveNextRare
	|
	|-RVA: 0xF39470 Offset: 0xF39470 VA: 0xF39470
	|-List.Enumerator<KeyValuePair<float, int>>.MoveNextRare
	|
	|-RVA: 0xF394D8 Offset: 0xF394D8 VA: 0xF394D8
	|-List.Enumerator<DateTime>.MoveNextRare
	|
	|-RVA: 0xF39540 Offset: 0xF39540 VA: 0xF39540
	|-List.Enumerator<DateTimeOffset>.MoveNextRare
	|
	|-RVA: 0xF395AC Offset: 0xF395AC VA: 0xF395AC
	|-List.Enumerator<Decimal>.MoveNextRare
	|
	|-RVA: 0xF39618 Offset: 0xF39618 VA: 0xF39618
	|-List.Enumerator<double>.MoveNextRare
	|
	|-RVA: 0xF39680 Offset: 0xF39680 VA: 0xF39680
	|-List.Enumerator<ZipGenericExtraField>.MoveNextRare
	|
	|-RVA: 0xF396EC Offset: 0xF396EC VA: 0xF396EC
	|-List.Enumerator<short>.MoveNextRare
	|
	|-RVA: 0xF39750 Offset: 0xF39750 VA: 0xF39750
	|-List.Enumerator<int>.MoveNextRare
	|
	|-RVA: 0xF397B4 Offset: 0xF397B4 VA: 0xF397B4
	|-List.Enumerator<Int32Enum>.MoveNextRare
	|
	|-RVA: 0xF3981C Offset: 0xF3981C VA: 0xF3981C
	|-List.Enumerator<long>.MoveNextRare
	|
	|-RVA: 0xF47510 Offset: 0xF47510 VA: 0xF47510
	|-List.Enumerator<IntPtr>.MoveNextRare
	|
	|-RVA: 0xF47578 Offset: 0xF47578 VA: 0xF47578
	|-List.Enumerator<InterpretedFrameInfo>.MoveNextRare
	|
	|-RVA: 0xF475E4 Offset: 0xF475E4 VA: 0xF475E4
	|-List.Enumerator<object>.MoveNextRare
	|
	|-RVA: 0xF4764C Offset: 0xF4764C VA: 0xF4764C
	|-List.Enumerator<sbyte>.MoveNextRare
	|
	|-RVA: 0xF476B0 Offset: 0xF476B0 VA: 0xF476B0
	|-List.Enumerator<float>.MoveNextRare
	|
	|-RVA: 0xF47718 Offset: 0xF47718 VA: 0xF47718
	|-List.Enumerator<TimeSpan>.MoveNextRare
	|
	|-RVA: 0xF47780 Offset: 0xF47780 VA: 0xF47780
	|-List.Enumerator<ushort>.MoveNextRare
	|
	|-RVA: 0xF477E4 Offset: 0xF477E4 VA: 0xF477E4
	|-List.Enumerator<uint>.MoveNextRare
	|
	|-RVA: 0xF4784C Offset: 0xF4784C VA: 0xF4784C
	|-List.Enumerator<ulong>.MoveNextRare
	|
	|-RVA: 0xF478B4 Offset: 0xF478B4 VA: 0xF478B4
	|-List.Enumerator<ValueTuple<int, object>>.MoveNextRare
	|
	|-RVA: 0xF47924 Offset: 0xF47924 VA: 0xF47924
	|-List.Enumerator<ValueTuple<object, ValueTuple<object, int>>>.MoveNextRare
	|
	|-RVA: 0xF47998 Offset: 0xF47998 VA: 0xF47998
	|-List.Enumerator<RangePositionInfo>.MoveNextRare
	|
	|-RVA: 0xF47A04 Offset: 0xF47A04 VA: 0xF47A04
	|-List.Enumerator<XmlSchemaObjectTable.XmlSchemaObjectEntry>.MoveNextRare
	|
	|-RVA: 0xF47A7C Offset: 0xF47A7C VA: 0xF47A7C
	|-List.Enumerator<TexturePacker.SpriteData>.MoveNextRare
	|
	|-RVA: 0xF47AFC Offset: 0xF47AFC VA: 0xF47AFC
	|-List.Enumerator<Settings.NotificationProfile>.MoveNextRare
	|
	|-RVA: 0xF47B6C Offset: 0xF47B6C VA: 0xF47B6C
	|-List.Enumerator<AnimatorClipInfo>.MoveNextRare
	|
	|-RVA: 0xF47BD4 Offset: 0xF47BD4 VA: 0xF47BD4
	|-List.Enumerator<BeforeRenderHelper.OrderBlock>.MoveNextRare
	|
	|-RVA: 0xF47C3C Offset: 0xF47C3C VA: 0xF47C3C
	|-List.Enumerator<Color32>.MoveNextRare
	|
	|-RVA: 0xF47CA4 Offset: 0xF47CA4 VA: 0xF47CA4
	|-List.Enumerator<Color>.MoveNextRare
	|
	|-RVA: 0xF47D1C Offset: 0xF47D1C VA: 0xF47D1C
	|-List.Enumerator<RaycastResult>.MoveNextRare
	|
	|-RVA: 0xF47D90 Offset: 0xF47D90 VA: 0xF47D90
	|-List.Enumerator<RenderGraphMutableResource>.MoveNextRare
	|
	|-RVA: 0xF47E00 Offset: 0xF47E00 VA: 0xF47E00
	|-List.Enumerator<RenderGraphResource>.MoveNextRare
	|
	|-RVA: 0xF47E6C Offset: 0xF47E6C VA: 0xF47E6C
	|-List.Enumerator<ContourVertex>.MoveNextRare
	|
	|-RVA: 0xF47EE8 Offset: 0xF47EE8 VA: 0xF47EE8
	|-List.Enumerator<ShadowUtility.Edge>.MoveNextRare
	|
	|-RVA: 0xF47F5C Offset: 0xF47F5C VA: 0xF47F5C
	|-List.Enumerator<GradientAlphaKey>.MoveNextRare
	|
	|-RVA: 0xF47FC8 Offset: 0xF47FC8 VA: 0xF47FC8
	|-List.Enumerator<GradientColorKey>.MoveNextRare
	|
	|-RVA: 0xF48048 Offset: 0xF48048 VA: 0xF48048
	|-List.Enumerator<Matrix4x4>.MoveNextRare
	|
	|-RVA: 0xF480BC Offset: 0xF480BC VA: 0xF480BC
	|-List.Enumerator<Playable>.MoveNextRare
	|
	|-RVA: 0xF4812C Offset: 0xF4812C VA: 0xF4812C
	|-List.Enumerator<PlayableBinding>.MoveNextRare
	|
	|-RVA: 0xF48198 Offset: 0xF48198 VA: 0xF48198
	|-List.Enumerator<Quaternion>.MoveNextRare
	|
	|-RVA: 0xF4820C Offset: 0xF4820C VA: 0xF4820C
	|-List.Enumerator<RaycastHit2D>.MoveNextRare
	|
	|-RVA: 0xF4827C Offset: 0xF4827C VA: 0xF4827C
	|-List.Enumerator<ShaderTagId>.MoveNextRare
	|
	|-RVA: 0xF482E4 Offset: 0xF482E4 VA: 0xF482E4
	|-List.Enumerator<GlyphRect>.MoveNextRare
	|
	|-RVA: 0xF48358 Offset: 0xF48358 VA: 0xF48358
	|-List.Enumerator<AnimationOutputWeightProcessor.WeightInfo>.MoveNextRare
	|
	|-RVA: 0xF483D0 Offset: 0xF483D0 VA: 0xF483D0
	|-List.Enumerator<IntervalTreeNode>.MoveNextRare
	|
	|-RVA: 0xF48448 Offset: 0xF48448 VA: 0xF48448
	|-List.Enumerator<IntervalTree.Entry<object>>.MoveNextRare
	|
	|-RVA: 0xF484C0 Offset: 0xF484C0 VA: 0xF484C0
	|-List.Enumerator<TimeNotificationBehaviour.NotificationEntry>.MoveNextRare
	|
	|-RVA: 0xF48538 Offset: 0xF48538 VA: 0xF48538
	|-List.Enumerator<UICharInfo>.MoveNextRare
	|
	|-RVA: 0xF485A4 Offset: 0xF485A4 VA: 0xF485A4
	|-List.Enumerator<UILineInfo>.MoveNextRare
	|
	|-RVA: 0xF4861C Offset: 0xF4861C VA: 0xF4861C
	|-List.Enumerator<UIVertex>.MoveNextRare
	|
	|-RVA: 0xF48690 Offset: 0xF48690 VA: 0xF48690
	|-List.Enumerator<UnitySynchronizationContext.WorkRequest>.MoveNextRare
	|
	|-RVA: 0xF48704 Offset: 0xF48704 VA: 0xF48704
	|-List.Enumerator<Vector2>.MoveNextRare
	|
	|-RVA: 0xF48770 Offset: 0xF48770 VA: 0xF48770
	|-List.Enumerator<Vector3>.MoveNextRare
	|
	|-RVA: 0xF487DC Offset: 0xF487DC VA: 0xF487DC
	|-List.Enumerator<Vector4>.MoveNextRare
	|
	|-RVA: 0xF4884C Offset: 0xF4884C VA: 0xF4884C
	|-List.Enumerator<paragraph>.MoveNextRare
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public T get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF47600 Offset: 0xF47600 VA: 0xF47600
	|-List.Enumerator<Assist>.get_Current
	|-List.Enumerator<AwardsContainer>.get_Current
	|-List.Enumerator<BalanceSheet>.get_Current
	|-List.Enumerator<BillboardText>.get_Current
	|-List.Enumerator<ChosenLeague>.get_Current
	|-List.Enumerator<CinemachineCollider.VcamExtraState>.get_Current
	|-List.Enumerator<Club.PlayedFixtureDetails>.get_Current
	|-List.Enumerator<ClubScheduleInfo>.get_Current
	|-List.Enumerator<ConsoleCommand>.get_Current
	|-List.Enumerator<ContinentalComp>.get_Current
	|-List.Enumerator<Cup.CupBallNumberInfo>.get_Current
	|-List.Enumerator<Cup>.get_Current
	|-List.Enumerator<CupGroup>.get_Current
	|-List.Enumerator<EZThread.EZThreadRunner>.get_Current
	|-List.Enumerator<ES2AutoSave>.get_Current
	|-List.Enumerator<ES2AutoSaveComponentInfo>.get_Current
	|-List.Enumerator<FacilityLevel>.get_Current
	|-List.Enumerator<FacilityUnlock>.get_Current
	|-List.Enumerator<Fixture>.get_Current
	|-List.Enumerator<FixtureSet>.get_Current
	|-List.Enumerator<GameEvent>.get_Current
	|-List.Enumerator<Goal>.get_Current
	|-List.Enumerator<Participant>.get_Current
	|-List.Enumerator<InjuredPlayer>.get_Current
	|-List.Enumerator<Injury>.get_Current
	|-List.Enumerator<LeagueData>.get_Current
	|-List.Enumerator<LoanBid>.get_Current
	|-List.Enumerator<LoanProfile>.get_Current
	|-List.Enumerator<ManagerTrait>.get_Current
	|-List.Enumerator<MatchEditor.EditorFlagData>.get_Current
	|-List.Enumerator<Message>.get_Current
	|-List.Enumerator<MessageResponse>.get_Current
	|-List.Enumerator<MessageResponseRow>.get_Current
	|-List.Enumerator<CType>.get_Current
	|-List.Enumerator<CandidateFunctionMember>.get_Current
	|-List.Enumerator<UdConvInfo>.get_Current
	|-List.Enumerator<Name>.get_Current
	|-List.Enumerator<IXmlNode>.get_Current
	|-List.Enumerator<PathFilter>.get_Current
	|-List.Enumerator<QueryExpression>.get_Current
	|-List.Enumerator<JsonSerializerInternalReader.CreatorPropertyContext>.get_Current
	|-List.Enumerator<SerializationCallback>.get_Current
	|-List.Enumerator<SerializationErrorCallback>.get_Current
	|-List.Enumerator<IObiJobHandle>.get_Current
	|-List.Enumerator<ObiActor>.get_Current
	|-List.Enumerator<ObiAerodynamicConstraintsBatch>.get_Current
	|-List.Enumerator<ObiBendConstraintsBatch>.get_Current
	|-List.Enumerator<ObiBendTwistConstraintsBatch>.get_Current
	|-List.Enumerator<ObiChainConstraintsBatch>.get_Current
	|-List.Enumerator<ObiColliderHandle>.get_Current
	|-List.Enumerator<ObiCollisionMaterialHandle>.get_Current
	|-List.Enumerator<ObiDistanceConstraintsBatch>.get_Current
	|-List.Enumerator<ObiParticleGroup>.get_Current
	|-List.Enumerator<ObiRigidbodyHandle>.get_Current
	|-List.Enumerator<ObiShapeMatchingConstraintsBatch>.get_Current
	|-List.Enumerator<ObiSolver>.get_Current
	|-List.Enumerator<ObiStretchShearConstraintsBatch>.get_Current
	|-List.Enumerator<ObiTetherConstraintsBatch>.get_Current
	|-List.Enumerator<ObiVolumeConstraintsBatch>.get_Current
	|-List.Enumerator<PlayerAnimationData.ClipData>.get_Current
	|-List.Enumerator<PlayerAwardContainer>.get_Current
	|-List.Enumerator<PlayerConcern>.get_Current
	|-List.Enumerator<PlayerData>.get_Current
	|-List.Enumerator<PlayerForBestTeam>.get_Current
	|-List.Enumerator<PlayerTrainingAttributeReport>.get_Current
	|-List.Enumerator<PromoAdDatum>.get_Current
	|-List.Enumerator<PromotionLog>.get_Current
	|-List.Enumerator<PurchasedShopItem>.get_Current
	|-List.Enumerator<RatingBanding>.get_Current
	|-List.Enumerator<SQLiteCommand.Binding>.get_Current
	|-List.Enumerator<SQLiteConnection.ColumnInfo>.get_Current
	|-List.Enumerator<TableMapping.Column>.get_Current
	|-List.Enumerator<ScoutSearch>.get_Current
	|-List.Enumerator<ScoutSearchPlayer>.get_Current
	|-List.Enumerator<SignedUrlPassBack>.get_Current
	|-List.Enumerator<JSONNode>.get_Current
	|-List.Enumerator<Sub>.get_Current
	|-List.Enumerator<Action<bool>>.get_Current
	|-List.Enumerator<HashSet<int>>.get_Current
	|-List.Enumerator<List<object>>.get_Current
	|-List.Enumerator<DataColumn>.get_Current
	|-List.Enumerator<DataRelation>.get_Current
	|-List.Enumerator<DataRow>.get_Current
	|-List.Enumerator<DataTable>.get_Current
	|-List.Enumerator<Index>.get_Current
	|-List.Enumerator<ZipArchiveEntry>.get_Current
	|-List.Enumerator<BranchLabel>.get_Current
	|-List.Enumerator<ByRefUpdater>.get_Current
	|-List.Enumerator<LabelScopeInfo>.get_Current
	|-List.Enumerator<NameValueHeaderValue>.get_Current
	|-List.Enumerator<RangeItemHeaderValue>.get_Current
	|-List.Enumerator<IPAddress>.get_Current
	|-List.Enumerator<MonoChunkStream.Chunk>.get_Current
	|-List.Enumerator<WebConnection>.get_Current
	|-List.Enumerator<WebConnectionGroup>.get_Current
	|-List.Enumerator<EventInfo>.get_Current
	|-List.Enumerator<MemberInfo>.get_Current
	|-List.Enumerator<X509CertificateImpl>.get_Current
	|-List.Enumerator<string>.get_Current
	|-List.Enumerator<Thread>.get_Current
	|-List.Enumerator<Type>.get_Current
	|-List.Enumerator<XmlReflectionMember>.get_Current
	|-List.Enumerator<XmlQualifiedName>.get_Current
	|-List.Enumerator<Transfer>.get_Current
	|-List.Enumerator<TransferBid>.get_Current
	|-List.Enumerator<TransferTier>.get_Current
	|-List.Enumerator<TransferWindow>.get_Current
	|-List.Enumerator<Turn>.get_Current
	|-List.Enumerator<JSONNode>.get_Current
	|-List.Enumerator<ScheduledNotification>.get_Current
	|-List.Enumerator<AndroidJavaObject>.get_Current
	|-List.Enumerator<Animator>.get_Current
	|-List.Enumerator<Collider>.get_Current
	|-List.Enumerator<Component>.get_Current
	|-List.Enumerator<PersistentCall>.get_Current
	|-List.Enumerator<IAnimationWindowPreview>.get_Current
	|-List.Enumerator<Light2D>.get_Current
	|-List.Enumerator<GUILayoutEntry>.get_Current
	|-List.Enumerator<GameObject>.get_Current
	|-List.Enumerator<ISubsystem>.get_Current
	|-List.Enumerator<ISubsystemDescriptor>.get_Current
	|-List.Enumerator<ISubsystemDescriptorImpl>.get_Current
	|-List.Enumerator<MaterialPropertyBlock>.get_Current
	|-List.Enumerator<Mesh>.get_Current
	|-List.Enumerator<ProductDescription>.get_Current
	|-List.Enumerator<GooglePurchase>.get_Current
	|-List.Enumerator<DebugUI.Panel>.get_Current
	|-List.Enumerator<DebugUIHandlerIndirectToggle>.get_Current
	|-List.Enumerator<DebugUIHandlerValue>.get_Current
	|-List.Enumerator<DebugUIPrefabBundle>.get_Current
	|-List.Enumerator<ScriptableRendererFeature>.get_Current
	|-List.Enumerator<Volume>.get_Current
	|-List.Enumerator<VolumeComponent>.get_Current
	|-List.Enumerator<ScriptableObject>.get_Current
	|-List.Enumerator<Texture2D>.get_Current
	|-List.Enumerator<RuntimeElement>.get_Current
	|-List.Enumerator<TimelineClip>.get_Current
	|-List.Enumerator<Transform>.get_Current
	|-List.Enumerator<cMatch.CapturedDecisionData>.get_Current
	|-List.Enumerator<cNearest>.get_Current
	|-List.Enumerator<cPlayer>.get_Current
	|-List.Enumerator<cPlayerAction>.get_Current
	|-List.Enumerator<cPlayerAnimation>.get_Current
	|-List.Enumerator<cPlayerSpecificDecisionData>.get_Current
	|-List.Enumerator<cPlayerState>.get_Current
	|-List.Enumerator<cState>.get_Current
	|-List.Enumerator<ModifierSpec>.get_Current
	|-List.Enumerator<object>.get_Current
	|-List.Enumerator<MethodInfo>.get_Current
	|-List.Enumerator<ExceptionDispatchInfo>.get_Current
	|-List.Enumerator<IContextProperty>.get_Current
	|-List.Enumerator<IAsyncLocal>.get_Current
	|-List.Enumerator<Task>.get_Current
	|-List.Enumerator<TypeIdentifier>.get_Current
	|
	|-RVA: 0xF3874C Offset: 0xF3874C VA: 0xF3874C
	|-List.Enumerator<ChosenLeague.ClubValue>.get_Current
	|
	|-RVA: 0xF388F0 Offset: 0xF388F0 VA: 0xF388F0
	|-List.Enumerator<CupTeamsInfo>.get_Current
	|
	|-RVA: 0xF38A48 Offset: 0xF38A48 VA: 0xF38A48
	|-List.Enumerator<JsonPosition>.get_Current
	|
	|-RVA: 0xF38C20 Offset: 0xF38C20 VA: 0xF38C20
	|-List.Enumerator<HalfEdgeMesh.Face>.get_Current
	|
	|-RVA: 0xF397D0 Offset: 0xF397D0 VA: 0xF397D0
	|-List.Enumerator<PlayerAnimation>.get_Current
	|-List.Enumerator<SeFixtureInfo.AttributeType>.get_Current
	|-List.Enumerator<SeFixtureInfo.TacticsInstType>.get_Current
	|-List.Enumerator<Training.TrainingSession>.get_Current
	|-List.Enumerator<ePlayerSquadStatus>.get_Current
	|-List.Enumerator<Int32Enum>.get_Current
	|
	|-RVA: 0xF38DE8 Offset: 0xF38DE8 VA: 0xF38DE8
	|-List.Enumerator<PlayerConcernDebug.ClubConcernCount>.get_Current
	|
	|-RVA: 0xF38F28 Offset: 0xF38F28 VA: 0xF38F28
	|-List.Enumerator<byte>.get_Current
	|
	|-RVA: 0xF392E0 Offset: 0xF392E0 VA: 0xF392E0
	|-List.Enumerator<KeyValuePair<int, GameObject>>.get_Current
	|-List.Enumerator<KeyValuePair<int, object>>.get_Current
	|
	|-RVA: 0xF39420 Offset: 0xF39420 VA: 0xF39420
	|-List.Enumerator<KeyValuePair<string, float>>.get_Current
	|-List.Enumerator<KeyValuePair<object, float>>.get_Current
	|
	|-RVA: 0xF39634 Offset: 0xF39634 VA: 0xF39634
	|-List.Enumerator<double>.get_Current
	|
	|-RVA: 0xF3969C Offset: 0xF3969C VA: 0xF3969C
	|-List.Enumerator<ZipGenericExtraField>.get_Current
	|
	|-RVA: 0xF39708 Offset: 0xF39708 VA: 0xF39708
	|-List.Enumerator<short>.get_Current
	|
	|-RVA: 0xF3976C Offset: 0xF3976C VA: 0xF3976C
	|-List.Enumerator<int>.get_Current
	|
	|-RVA: 0xF476CC Offset: 0xF476CC VA: 0xF476CC
	|-List.Enumerator<float>.get_Current
	|
	|-RVA: 0xF47940 Offset: 0xF47940 VA: 0xF47940
	|-List.Enumerator<ValueTuple<object, ValueTuple<Type, int>>>.get_Current
	|-List.Enumerator<ValueTuple<object, ValueTuple<object, int>>>.get_Current
	|
	|-RVA: 0xF47B18 Offset: 0xF47B18 VA: 0xF47B18
	|-List.Enumerator<Settings.NotificationProfile>.get_Current
	|
	|-RVA: 0xF47DAC Offset: 0xF47DAC VA: 0xF47DAC
	|-List.Enumerator<RenderGraphMutableResource>.get_Current
	|
	|-RVA: 0xF47E1C Offset: 0xF47E1C VA: 0xF47E1C
	|-List.Enumerator<RenderGraphResource>.get_Current
	|
	|-RVA: 0xF48720 Offset: 0xF48720 VA: 0xF48720
	|-List.Enumerator<Vector2>.get_Current
	|
	|-RVA: 0xF3849C Offset: 0xF3849C VA: 0xF3849C
	|-List.Enumerator<BidStackData>.get_Current
	|
	|-RVA: 0xF38510 Offset: 0xF38510 VA: 0xF38510
	|-List.Enumerator<ButtonInfo>.get_Current
	|
	|-RVA: 0xF38584 Offset: 0xF38584 VA: 0xF38584
	|-List.Enumerator<CandleChartData.CandleValue>.get_Current
	|
	|-RVA: 0xF385F8 Offset: 0xF385F8 VA: 0xF385F8
	|-List.Enumerator<DoubleVector2>.get_Current
	|
	|-RVA: 0xF38664 Offset: 0xF38664 VA: 0xF38664
	|-List.Enumerator<DoubleVector3>.get_Current
	|
	|-RVA: 0xF386DC Offset: 0xF386DC VA: 0xF386DC
	|-List.Enumerator<MixedSeriesGenericValue>.get_Current
	|
	|-RVA: 0xF387B4 Offset: 0xF387B4 VA: 0xF387B4
	|-List.Enumerator<CameraState.CustomBlendable>.get_Current
	|
	|-RVA: 0xF38820 Offset: 0xF38820 VA: 0xF38820
	|-List.Enumerator<CinemachineClearShot.Pair>.get_Current
	|
	|-RVA: 0xF38888 Offset: 0xF38888 VA: 0xF38888
	|-List.Enumerator<CinemachineStateDrivenCamera.HashPair>.get_Current
	|
	|-RVA: 0xF38968 Offset: 0xF38968 VA: 0xF38968
	|-List.Enumerator<GifImageDesc>.get_Current
	|
	|-RVA: 0xF389DC Offset: 0xF389DC VA: 0xF389DC
	|-List.Enumerator<LeagueWeekNumInfo>.get_Current
	|
	|-RVA: 0xF38ABC Offset: 0xF38ABC VA: 0xF38ABC
	|-List.Enumerator<StructMultiKey<object, object>>.get_Current
	|
	|-RVA: 0xF38B2C Offset: 0xF38B2C VA: 0xF38B2C
	|-List.Enumerator<BIHNode>.get_Current
	|
	|-RVA: 0xF38BAC Offset: 0xF38BAC VA: 0xF38BAC
	|-List.Enumerator<DFNode>.get_Current
	|
	|-RVA: 0xF38C8C Offset: 0xF38C8C VA: 0xF38C8C
	|-List.Enumerator<HalfEdgeMesh.HalfEdge>.get_Current
	|
	|-RVA: 0xF38D04 Offset: 0xF38D04 VA: 0xF38D04
	|-List.Enumerator<HalfEdgeMesh.Vertex>.get_Current
	|
	|-RVA: 0xF38D78 Offset: 0xF38D78 VA: 0xF38D78
	|-List.Enumerator<StructuralConstraint>.get_Current
	|
	|-RVA: 0xF38E54 Offset: 0xF38E54 VA: 0xF38E54
	|-List.Enumerator<SQLiteConnection.IndexedColumn>.get_Current
	|
	|-RVA: 0xF38EC0 Offset: 0xF38EC0 VA: 0xF38EC0
	|-List.Enumerator<bool>.get_Current
	|
	|-RVA: 0xF38F90 Offset: 0xF38F90 VA: 0xF38F90
	|-List.Enumerator<char>.get_Current
	|
	|-RVA: 0xF38FF8 Offset: 0xF38FF8 VA: 0xF38FF8
	|-List.Enumerator<DictionaryEntry>.get_Current
	|
	|-RVA: 0xF39064 Offset: 0xF39064 VA: 0xF39064
	|-List.Enumerator<KeyValuePair<DateTime, object>>.get_Current
	|
	|-RVA: 0xF390D0 Offset: 0xF390D0 VA: 0xF390D0
	|-List.Enumerator<KeyValuePair<short, object>>.get_Current
	|
	|-RVA: 0xF3913C Offset: 0xF3913C VA: 0xF3913C
	|-List.Enumerator<KeyValuePair<int, byte>>.get_Current
	|
	|-RVA: 0xF391A4 Offset: 0xF391A4 VA: 0xF391A4
	|-List.Enumerator<KeyValuePair<int, DateTime>>.get_Current
	|
	|-RVA: 0xF39210 Offset: 0xF39210 VA: 0xF39210
	|-List.Enumerator<KeyValuePair<int, short>>.get_Current
	|
	|-RVA: 0xF39278 Offset: 0xF39278 VA: 0xF39278
	|-List.Enumerator<KeyValuePair<int, int>>.get_Current
	|
	|-RVA: 0xF3934C Offset: 0xF3934C VA: 0xF3934C
	|-List.Enumerator<KeyValuePair<int, float>>.get_Current
	|
	|-RVA: 0xF393B4 Offset: 0xF393B4 VA: 0xF393B4
	|-List.Enumerator<KeyValuePair<object, object>>.get_Current
	|
	|-RVA: 0xF3948C Offset: 0xF3948C VA: 0xF3948C
	|-List.Enumerator<KeyValuePair<float, int>>.get_Current
	|
	|-RVA: 0xF394F4 Offset: 0xF394F4 VA: 0xF394F4
	|-List.Enumerator<DateTime>.get_Current
	|
	|-RVA: 0xF3955C Offset: 0xF3955C VA: 0xF3955C
	|-List.Enumerator<DateTimeOffset>.get_Current
	|
	|-RVA: 0xF395C8 Offset: 0xF395C8 VA: 0xF395C8
	|-List.Enumerator<Decimal>.get_Current
	|
	|-RVA: 0xF39838 Offset: 0xF39838 VA: 0xF39838
	|-List.Enumerator<long>.get_Current
	|
	|-RVA: 0xF4752C Offset: 0xF4752C VA: 0xF4752C
	|-List.Enumerator<IntPtr>.get_Current
	|
	|-RVA: 0xF47594 Offset: 0xF47594 VA: 0xF47594
	|-List.Enumerator<InterpretedFrameInfo>.get_Current
	|
	|-RVA: 0xF47668 Offset: 0xF47668 VA: 0xF47668
	|-List.Enumerator<sbyte>.get_Current
	|
	|-RVA: 0xF47734 Offset: 0xF47734 VA: 0xF47734
	|-List.Enumerator<TimeSpan>.get_Current
	|
	|-RVA: 0xF4779C Offset: 0xF4779C VA: 0xF4779C
	|-List.Enumerator<ushort>.get_Current
	|
	|-RVA: 0xF47800 Offset: 0xF47800 VA: 0xF47800
	|-List.Enumerator<uint>.get_Current
	|
	|-RVA: 0xF47868 Offset: 0xF47868 VA: 0xF47868
	|-List.Enumerator<ulong>.get_Current
	|
	|-RVA: 0xF478D0 Offset: 0xF478D0 VA: 0xF478D0
	|-List.Enumerator<ValueTuple<int, object>>.get_Current
	|
	|-RVA: 0xF479B4 Offset: 0xF479B4 VA: 0xF479B4
	|-List.Enumerator<RangePositionInfo>.get_Current
	|
	|-RVA: 0xF47A20 Offset: 0xF47A20 VA: 0xF47A20
	|-List.Enumerator<XmlSchemaObjectTable.XmlSchemaObjectEntry>.get_Current
	|
	|-RVA: 0xF47A98 Offset: 0xF47A98 VA: 0xF47A98
	|-List.Enumerator<TexturePacker.SpriteData>.get_Current
	|
	|-RVA: 0xF47B88 Offset: 0xF47B88 VA: 0xF47B88
	|-List.Enumerator<AnimatorClipInfo>.get_Current
	|
	|-RVA: 0xF47BF0 Offset: 0xF47BF0 VA: 0xF47BF0
	|-List.Enumerator<BeforeRenderHelper.OrderBlock>.get_Current
	|
	|-RVA: 0xF47C58 Offset: 0xF47C58 VA: 0xF47C58
	|-List.Enumerator<Color32>.get_Current
	|
	|-RVA: 0xF47CC0 Offset: 0xF47CC0 VA: 0xF47CC0
	|-List.Enumerator<Color>.get_Current
	|
	|-RVA: 0xF47D38 Offset: 0xF47D38 VA: 0xF47D38
	|-List.Enumerator<RaycastResult>.get_Current
	|
	|-RVA: 0xF47E88 Offset: 0xF47E88 VA: 0xF47E88
	|-List.Enumerator<ContourVertex>.get_Current
	|
	|-RVA: 0xF47F04 Offset: 0xF47F04 VA: 0xF47F04
	|-List.Enumerator<ShadowUtility.Edge>.get_Current
	|
	|-RVA: 0xF47F78 Offset: 0xF47F78 VA: 0xF47F78
	|-List.Enumerator<GradientAlphaKey>.get_Current
	|
	|-RVA: 0xF47FE4 Offset: 0xF47FE4 VA: 0xF47FE4
	|-List.Enumerator<GradientColorKey>.get_Current
	|
	|-RVA: 0xF48064 Offset: 0xF48064 VA: 0xF48064
	|-List.Enumerator<Matrix4x4>.get_Current
	|
	|-RVA: 0xF480D8 Offset: 0xF480D8 VA: 0xF480D8
	|-List.Enumerator<Playable>.get_Current
	|
	|-RVA: 0xF48148 Offset: 0xF48148 VA: 0xF48148
	|-List.Enumerator<PlayableBinding>.get_Current
	|
	|-RVA: 0xF481B4 Offset: 0xF481B4 VA: 0xF481B4
	|-List.Enumerator<Quaternion>.get_Current
	|
	|-RVA: 0xF48228 Offset: 0xF48228 VA: 0xF48228
	|-List.Enumerator<RaycastHit2D>.get_Current
	|
	|-RVA: 0xF48298 Offset: 0xF48298 VA: 0xF48298
	|-List.Enumerator<ShaderTagId>.get_Current
	|
	|-RVA: 0xF48300 Offset: 0xF48300 VA: 0xF48300
	|-List.Enumerator<GlyphRect>.get_Current
	|
	|-RVA: 0xF48374 Offset: 0xF48374 VA: 0xF48374
	|-List.Enumerator<AnimationOutputWeightProcessor.WeightInfo>.get_Current
	|
	|-RVA: 0xF483EC Offset: 0xF483EC VA: 0xF483EC
	|-List.Enumerator<IntervalTreeNode>.get_Current
	|
	|-RVA: 0xF48464 Offset: 0xF48464 VA: 0xF48464
	|-List.Enumerator<IntervalTree.Entry<object>>.get_Current
	|
	|-RVA: 0xF484DC Offset: 0xF484DC VA: 0xF484DC
	|-List.Enumerator<TimeNotificationBehaviour.NotificationEntry>.get_Current
	|
	|-RVA: 0xF48554 Offset: 0xF48554 VA: 0xF48554
	|-List.Enumerator<UICharInfo>.get_Current
	|
	|-RVA: 0xF485C0 Offset: 0xF485C0 VA: 0xF485C0
	|-List.Enumerator<UILineInfo>.get_Current
	|
	|-RVA: 0xF48638 Offset: 0xF48638 VA: 0xF48638
	|-List.Enumerator<UIVertex>.get_Current
	|
	|-RVA: 0xF486AC Offset: 0xF486AC VA: 0xF486AC
	|-List.Enumerator<UnitySynchronizationContext.WorkRequest>.get_Current
	|
	|-RVA: 0xF4878C Offset: 0xF4878C VA: 0xF4878C
	|-List.Enumerator<Vector3>.get_Current
	|
	|-RVA: 0xF487F8 Offset: 0xF487F8 VA: 0xF487F8
	|-List.Enumerator<Vector4>.get_Current
	|
	|-RVA: 0xF48868 Offset: 0xF48868 VA: 0xF48868
	|-List.Enumerator<paragraph>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF384B0 Offset: 0xF384B0 VA: 0xF384B0
	|-List.Enumerator<BidStackData>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3851C Offset: 0xF3851C VA: 0xF3851C
	|-List.Enumerator<ButtonInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF38598 Offset: 0xF38598 VA: 0xF38598
	|-List.Enumerator<CandleChartData.CandleValue>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF38600 Offset: 0xF38600 VA: 0xF38600
	|-List.Enumerator<DoubleVector2>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF38670 Offset: 0xF38670 VA: 0xF38670
	|-List.Enumerator<DoubleVector3>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF386EC Offset: 0xF386EC VA: 0xF386EC
	|-List.Enumerator<MixedSeriesGenericValue>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF38754 Offset: 0xF38754 VA: 0xF38754
	|-List.Enumerator<ChosenLeague.ClubValue>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF387C0 Offset: 0xF387C0 VA: 0xF387C0
	|-List.Enumerator<CameraState.CustomBlendable>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF38828 Offset: 0xF38828 VA: 0xF38828
	|-List.Enumerator<CinemachineClearShot.Pair>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF38890 Offset: 0xF38890 VA: 0xF38890
	|-List.Enumerator<CinemachineStateDrivenCamera.HashPair>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF38900 Offset: 0xF38900 VA: 0xF38900
	|-List.Enumerator<CupTeamsInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3897C Offset: 0xF3897C VA: 0xF3897C
	|-List.Enumerator<GifImageDesc>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF389E4 Offset: 0xF389E4 VA: 0xF389E4
	|-List.Enumerator<LeagueWeekNumInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF38A5C Offset: 0xF38A5C VA: 0xF38A5C
	|-List.Enumerator<JsonPosition>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF38AC8 Offset: 0xF38AC8 VA: 0xF38AC8
	|-List.Enumerator<StructMultiKey<object, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF38B40 Offset: 0xF38B40 VA: 0xF38B40
	|-List.Enumerator<BIHNode>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF38BC0 Offset: 0xF38BC0 VA: 0xF38BC0
	|-List.Enumerator<DFNode>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF38C28 Offset: 0xF38C28 VA: 0xF38C28
	|-List.Enumerator<HalfEdgeMesh.Face>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF38CA0 Offset: 0xF38CA0 VA: 0xF38CA0
	|-List.Enumerator<HalfEdgeMesh.HalfEdge>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF38D18 Offset: 0xF38D18 VA: 0xF38D18
	|-List.Enumerator<HalfEdgeMesh.Vertex>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF38D84 Offset: 0xF38D84 VA: 0xF38D84
	|-List.Enumerator<StructuralConstraint>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF38DF4 Offset: 0xF38DF4 VA: 0xF38DF4
	|-List.Enumerator<PlayerConcernDebug.ClubConcernCount>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF38E60 Offset: 0xF38E60 VA: 0xF38E60
	|-List.Enumerator<SQLiteConnection.IndexedColumn>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF38EC8 Offset: 0xF38EC8 VA: 0xF38EC8
	|-List.Enumerator<bool>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF38F30 Offset: 0xF38F30 VA: 0xF38F30
	|-List.Enumerator<byte>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF38F98 Offset: 0xF38F98 VA: 0xF38F98
	|-List.Enumerator<char>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF39004 Offset: 0xF39004 VA: 0xF39004
	|-List.Enumerator<DictionaryEntry>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF39070 Offset: 0xF39070 VA: 0xF39070
	|-List.Enumerator<KeyValuePair<DateTime, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF390DC Offset: 0xF390DC VA: 0xF390DC
	|-List.Enumerator<KeyValuePair<short, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF39144 Offset: 0xF39144 VA: 0xF39144
	|-List.Enumerator<KeyValuePair<int, byte>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF391B0 Offset: 0xF391B0 VA: 0xF391B0
	|-List.Enumerator<KeyValuePair<int, DateTime>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF39218 Offset: 0xF39218 VA: 0xF39218
	|-List.Enumerator<KeyValuePair<int, short>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF39280 Offset: 0xF39280 VA: 0xF39280
	|-List.Enumerator<KeyValuePair<int, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF392EC Offset: 0xF392EC VA: 0xF392EC
	|-List.Enumerator<KeyValuePair<int, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF39354 Offset: 0xF39354 VA: 0xF39354
	|-List.Enumerator<KeyValuePair<int, float>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF393C0 Offset: 0xF393C0 VA: 0xF393C0
	|-List.Enumerator<KeyValuePair<object, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3942C Offset: 0xF3942C VA: 0xF3942C
	|-List.Enumerator<KeyValuePair<object, float>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF39494 Offset: 0xF39494 VA: 0xF39494
	|-List.Enumerator<KeyValuePair<float, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF394FC Offset: 0xF394FC VA: 0xF394FC
	|-List.Enumerator<DateTime>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF39568 Offset: 0xF39568 VA: 0xF39568
	|-List.Enumerator<DateTimeOffset>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF395D4 Offset: 0xF395D4 VA: 0xF395D4
	|-List.Enumerator<Decimal>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF3963C Offset: 0xF3963C VA: 0xF3963C
	|-List.Enumerator<double>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF396A8 Offset: 0xF396A8 VA: 0xF396A8
	|-List.Enumerator<ZipGenericExtraField>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF39710 Offset: 0xF39710 VA: 0xF39710
	|-List.Enumerator<short>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF39774 Offset: 0xF39774 VA: 0xF39774
	|-List.Enumerator<int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF397D8 Offset: 0xF397D8 VA: 0xF397D8
	|-List.Enumerator<Int32Enum>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF39840 Offset: 0xF39840 VA: 0xF39840
	|-List.Enumerator<long>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF47534 Offset: 0xF47534 VA: 0xF47534
	|-List.Enumerator<IntPtr>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF475A0 Offset: 0xF475A0 VA: 0xF475A0
	|-List.Enumerator<InterpretedFrameInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF47608 Offset: 0xF47608 VA: 0xF47608
	|-List.Enumerator<object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF47670 Offset: 0xF47670 VA: 0xF47670
	|-List.Enumerator<sbyte>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF476D4 Offset: 0xF476D4 VA: 0xF476D4
	|-List.Enumerator<float>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4773C Offset: 0xF4773C VA: 0xF4773C
	|-List.Enumerator<TimeSpan>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF477A4 Offset: 0xF477A4 VA: 0xF477A4
	|-List.Enumerator<ushort>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF47808 Offset: 0xF47808 VA: 0xF47808
	|-List.Enumerator<uint>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF47870 Offset: 0xF47870 VA: 0xF47870
	|-List.Enumerator<ulong>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF478DC Offset: 0xF478DC VA: 0xF478DC
	|-List.Enumerator<ValueTuple<int, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF47954 Offset: 0xF47954 VA: 0xF47954
	|-List.Enumerator<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF479C0 Offset: 0xF479C0 VA: 0xF479C0
	|-List.Enumerator<RangePositionInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF47A2C Offset: 0xF47A2C VA: 0xF47A2C
	|-List.Enumerator<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF47AAC Offset: 0xF47AAC VA: 0xF47AAC
	|-List.Enumerator<TexturePacker.SpriteData>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF47B28 Offset: 0xF47B28 VA: 0xF47B28
	|-List.Enumerator<Settings.NotificationProfile>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF47B90 Offset: 0xF47B90 VA: 0xF47B90
	|-List.Enumerator<AnimatorClipInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF47BFC Offset: 0xF47BFC VA: 0xF47BFC
	|-List.Enumerator<BeforeRenderHelper.OrderBlock>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF47C60 Offset: 0xF47C60 VA: 0xF47C60
	|-List.Enumerator<Color32>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF47CCC Offset: 0xF47CCC VA: 0xF47CCC
	|-List.Enumerator<Color>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF47D48 Offset: 0xF47D48 VA: 0xF47D48
	|-List.Enumerator<RaycastResult>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF47DBC Offset: 0xF47DBC VA: 0xF47DBC
	|-List.Enumerator<RenderGraphMutableResource>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF47E24 Offset: 0xF47E24 VA: 0xF47E24
	|-List.Enumerator<RenderGraphResource>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF47E9C Offset: 0xF47E9C VA: 0xF47E9C
	|-List.Enumerator<ContourVertex>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF47F18 Offset: 0xF47F18 VA: 0xF47F18
	|-List.Enumerator<ShadowUtility.Edge>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF47F80 Offset: 0xF47F80 VA: 0xF47F80
	|-List.Enumerator<GradientAlphaKey>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF47FF8 Offset: 0xF47FF8 VA: 0xF47FF8
	|-List.Enumerator<GradientColorKey>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF48078 Offset: 0xF48078 VA: 0xF48078
	|-List.Enumerator<Matrix4x4>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF480E4 Offset: 0xF480E4 VA: 0xF480E4
	|-List.Enumerator<Playable>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF48154 Offset: 0xF48154 VA: 0xF48154
	|-List.Enumerator<PlayableBinding>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF481C0 Offset: 0xF481C0 VA: 0xF481C0
	|-List.Enumerator<Quaternion>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4823C Offset: 0xF4823C VA: 0xF4823C
	|-List.Enumerator<RaycastHit2D>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF482A0 Offset: 0xF482A0 VA: 0xF482A0
	|-List.Enumerator<ShaderTagId>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4830C Offset: 0xF4830C VA: 0xF4830C
	|-List.Enumerator<GlyphRect>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF48388 Offset: 0xF48388 VA: 0xF48388
	|-List.Enumerator<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF48400 Offset: 0xF48400 VA: 0xF48400
	|-List.Enumerator<IntervalTreeNode>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF48478 Offset: 0xF48478 VA: 0xF48478
	|-List.Enumerator<IntervalTree.Entry<object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF484F0 Offset: 0xF484F0 VA: 0xF484F0
	|-List.Enumerator<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF48560 Offset: 0xF48560 VA: 0xF48560
	|-List.Enumerator<UICharInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF485CC Offset: 0xF485CC VA: 0xF485CC
	|-List.Enumerator<UILineInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF48648 Offset: 0xF48648 VA: 0xF48648
	|-List.Enumerator<UIVertex>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF486C0 Offset: 0xF486C0 VA: 0xF486C0
	|-List.Enumerator<UnitySynchronizationContext.WorkRequest>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF48728 Offset: 0xF48728 VA: 0xF48728
	|-List.Enumerator<Vector2>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF48798 Offset: 0xF48798 VA: 0xF48798
	|-List.Enumerator<Vector3>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF48804 Offset: 0xF48804 VA: 0xF48804
	|-List.Enumerator<Vector4>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4887C Offset: 0xF4887C VA: 0xF4887C
	|-List.Enumerator<paragraph>.System.Collections.IEnumerator.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF384B8 Offset: 0xF384B8 VA: 0xF384B8
	|-List.Enumerator<BidStackData>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF38524 Offset: 0xF38524 VA: 0xF38524
	|-List.Enumerator<ButtonInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF385A0 Offset: 0xF385A0 VA: 0xF385A0
	|-List.Enumerator<CandleChartData.CandleValue>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF38608 Offset: 0xF38608 VA: 0xF38608
	|-List.Enumerator<DoubleVector2>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF38678 Offset: 0xF38678 VA: 0xF38678
	|-List.Enumerator<DoubleVector3>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF386F4 Offset: 0xF386F4 VA: 0xF386F4
	|-List.Enumerator<MixedSeriesGenericValue>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3875C Offset: 0xF3875C VA: 0xF3875C
	|-List.Enumerator<ChosenLeague.ClubValue>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF387C8 Offset: 0xF387C8 VA: 0xF387C8
	|-List.Enumerator<CameraState.CustomBlendable>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF38830 Offset: 0xF38830 VA: 0xF38830
	|-List.Enumerator<CinemachineClearShot.Pair>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF38898 Offset: 0xF38898 VA: 0xF38898
	|-List.Enumerator<CinemachineStateDrivenCamera.HashPair>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF38908 Offset: 0xF38908 VA: 0xF38908
	|-List.Enumerator<CupTeamsInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF38984 Offset: 0xF38984 VA: 0xF38984
	|-List.Enumerator<GifImageDesc>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF389EC Offset: 0xF389EC VA: 0xF389EC
	|-List.Enumerator<LeagueWeekNumInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF38A64 Offset: 0xF38A64 VA: 0xF38A64
	|-List.Enumerator<JsonPosition>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF38AD0 Offset: 0xF38AD0 VA: 0xF38AD0
	|-List.Enumerator<StructMultiKey<object, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF38B48 Offset: 0xF38B48 VA: 0xF38B48
	|-List.Enumerator<BIHNode>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF38BC8 Offset: 0xF38BC8 VA: 0xF38BC8
	|-List.Enumerator<DFNode>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF38C30 Offset: 0xF38C30 VA: 0xF38C30
	|-List.Enumerator<HalfEdgeMesh.Face>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF38CA8 Offset: 0xF38CA8 VA: 0xF38CA8
	|-List.Enumerator<HalfEdgeMesh.HalfEdge>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF38D20 Offset: 0xF38D20 VA: 0xF38D20
	|-List.Enumerator<HalfEdgeMesh.Vertex>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF38D8C Offset: 0xF38D8C VA: 0xF38D8C
	|-List.Enumerator<StructuralConstraint>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF38DFC Offset: 0xF38DFC VA: 0xF38DFC
	|-List.Enumerator<PlayerConcernDebug.ClubConcernCount>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF38E68 Offset: 0xF38E68 VA: 0xF38E68
	|-List.Enumerator<SQLiteConnection.IndexedColumn>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF38ED0 Offset: 0xF38ED0 VA: 0xF38ED0
	|-List.Enumerator<bool>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF38F38 Offset: 0xF38F38 VA: 0xF38F38
	|-List.Enumerator<byte>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF38FA0 Offset: 0xF38FA0 VA: 0xF38FA0
	|-List.Enumerator<char>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3900C Offset: 0xF3900C VA: 0xF3900C
	|-List.Enumerator<DictionaryEntry>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF39078 Offset: 0xF39078 VA: 0xF39078
	|-List.Enumerator<KeyValuePair<DateTime, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF390E4 Offset: 0xF390E4 VA: 0xF390E4
	|-List.Enumerator<KeyValuePair<short, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3914C Offset: 0xF3914C VA: 0xF3914C
	|-List.Enumerator<KeyValuePair<int, byte>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF391B8 Offset: 0xF391B8 VA: 0xF391B8
	|-List.Enumerator<KeyValuePair<int, DateTime>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF39220 Offset: 0xF39220 VA: 0xF39220
	|-List.Enumerator<KeyValuePair<int, short>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF39288 Offset: 0xF39288 VA: 0xF39288
	|-List.Enumerator<KeyValuePair<int, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF392F4 Offset: 0xF392F4 VA: 0xF392F4
	|-List.Enumerator<KeyValuePair<int, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3935C Offset: 0xF3935C VA: 0xF3935C
	|-List.Enumerator<KeyValuePair<int, float>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF393C8 Offset: 0xF393C8 VA: 0xF393C8
	|-List.Enumerator<KeyValuePair<object, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF39434 Offset: 0xF39434 VA: 0xF39434
	|-List.Enumerator<KeyValuePair<object, float>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3949C Offset: 0xF3949C VA: 0xF3949C
	|-List.Enumerator<KeyValuePair<float, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF39504 Offset: 0xF39504 VA: 0xF39504
	|-List.Enumerator<DateTime>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF39570 Offset: 0xF39570 VA: 0xF39570
	|-List.Enumerator<DateTimeOffset>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF395DC Offset: 0xF395DC VA: 0xF395DC
	|-List.Enumerator<Decimal>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF39644 Offset: 0xF39644 VA: 0xF39644
	|-List.Enumerator<double>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF396B0 Offset: 0xF396B0 VA: 0xF396B0
	|-List.Enumerator<ZipGenericExtraField>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF39718 Offset: 0xF39718 VA: 0xF39718
	|-List.Enumerator<short>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF3977C Offset: 0xF3977C VA: 0xF3977C
	|-List.Enumerator<int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF397E0 Offset: 0xF397E0 VA: 0xF397E0
	|-List.Enumerator<Int32Enum>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF39848 Offset: 0xF39848 VA: 0xF39848
	|-List.Enumerator<long>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF4753C Offset: 0xF4753C VA: 0xF4753C
	|-List.Enumerator<IntPtr>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF475A8 Offset: 0xF475A8 VA: 0xF475A8
	|-List.Enumerator<InterpretedFrameInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF47610 Offset: 0xF47610 VA: 0xF47610
	|-List.Enumerator<object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF47678 Offset: 0xF47678 VA: 0xF47678
	|-List.Enumerator<sbyte>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF476DC Offset: 0xF476DC VA: 0xF476DC
	|-List.Enumerator<float>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF47744 Offset: 0xF47744 VA: 0xF47744
	|-List.Enumerator<TimeSpan>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF477AC Offset: 0xF477AC VA: 0xF477AC
	|-List.Enumerator<ushort>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF47810 Offset: 0xF47810 VA: 0xF47810
	|-List.Enumerator<uint>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF47878 Offset: 0xF47878 VA: 0xF47878
	|-List.Enumerator<ulong>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF478E4 Offset: 0xF478E4 VA: 0xF478E4
	|-List.Enumerator<ValueTuple<int, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF4795C Offset: 0xF4795C VA: 0xF4795C
	|-List.Enumerator<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF479C8 Offset: 0xF479C8 VA: 0xF479C8
	|-List.Enumerator<RangePositionInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF47A34 Offset: 0xF47A34 VA: 0xF47A34
	|-List.Enumerator<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF47AB4 Offset: 0xF47AB4 VA: 0xF47AB4
	|-List.Enumerator<TexturePacker.SpriteData>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF47B30 Offset: 0xF47B30 VA: 0xF47B30
	|-List.Enumerator<Settings.NotificationProfile>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF47B98 Offset: 0xF47B98 VA: 0xF47B98
	|-List.Enumerator<AnimatorClipInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF47C04 Offset: 0xF47C04 VA: 0xF47C04
	|-List.Enumerator<BeforeRenderHelper.OrderBlock>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF47C68 Offset: 0xF47C68 VA: 0xF47C68
	|-List.Enumerator<Color32>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF47CD4 Offset: 0xF47CD4 VA: 0xF47CD4
	|-List.Enumerator<Color>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF47D50 Offset: 0xF47D50 VA: 0xF47D50
	|-List.Enumerator<RaycastResult>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF47DC4 Offset: 0xF47DC4 VA: 0xF47DC4
	|-List.Enumerator<RenderGraphMutableResource>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF47E2C Offset: 0xF47E2C VA: 0xF47E2C
	|-List.Enumerator<RenderGraphResource>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF47EA4 Offset: 0xF47EA4 VA: 0xF47EA4
	|-List.Enumerator<ContourVertex>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF47F20 Offset: 0xF47F20 VA: 0xF47F20
	|-List.Enumerator<ShadowUtility.Edge>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF47F88 Offset: 0xF47F88 VA: 0xF47F88
	|-List.Enumerator<GradientAlphaKey>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF48000 Offset: 0xF48000 VA: 0xF48000
	|-List.Enumerator<GradientColorKey>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF48080 Offset: 0xF48080 VA: 0xF48080
	|-List.Enumerator<Matrix4x4>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF480EC Offset: 0xF480EC VA: 0xF480EC
	|-List.Enumerator<Playable>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF4815C Offset: 0xF4815C VA: 0xF4815C
	|-List.Enumerator<PlayableBinding>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF481C8 Offset: 0xF481C8 VA: 0xF481C8
	|-List.Enumerator<Quaternion>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF48244 Offset: 0xF48244 VA: 0xF48244
	|-List.Enumerator<RaycastHit2D>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF482A8 Offset: 0xF482A8 VA: 0xF482A8
	|-List.Enumerator<ShaderTagId>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF48314 Offset: 0xF48314 VA: 0xF48314
	|-List.Enumerator<GlyphRect>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF48390 Offset: 0xF48390 VA: 0xF48390
	|-List.Enumerator<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF48408 Offset: 0xF48408 VA: 0xF48408
	|-List.Enumerator<IntervalTreeNode>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF48480 Offset: 0xF48480 VA: 0xF48480
	|-List.Enumerator<IntervalTree.Entry<object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF484F8 Offset: 0xF484F8 VA: 0xF484F8
	|-List.Enumerator<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF48568 Offset: 0xF48568 VA: 0xF48568
	|-List.Enumerator<UICharInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF485D4 Offset: 0xF485D4 VA: 0xF485D4
	|-List.Enumerator<UILineInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF48650 Offset: 0xF48650 VA: 0xF48650
	|-List.Enumerator<UIVertex>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF486C8 Offset: 0xF486C8 VA: 0xF486C8
	|-List.Enumerator<UnitySynchronizationContext.WorkRequest>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF48730 Offset: 0xF48730 VA: 0xF48730
	|-List.Enumerator<Vector2>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF487A0 Offset: 0xF487A0 VA: 0xF487A0
	|-List.Enumerator<Vector3>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF4880C Offset: 0xF4880C VA: 0xF4880C
	|-List.Enumerator<Vector4>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF48884 Offset: 0xF48884 VA: 0xF48884
	|-List.Enumerator<paragraph>.System.Collections.IEnumerator.Reset
	*/
}

// Namespace: System.Diagnostics
[ComVisibleAttribute] // RVA: 0xD95738 Offset: 0xD95738 VA: 0xD95738
[AttributeUsageAttribute] // RVA: 0xD95738 Offset: 0xD95738 VA: 0xD95738
[Serializable]
