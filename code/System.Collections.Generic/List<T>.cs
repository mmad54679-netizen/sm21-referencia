// namespace: System.Collections.Generic
// kind: class
// source: dump.cs lines 147408-166961

public class List<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IList, ICollection, IReadOnlyList<T>, IReadOnlyCollection<T> // TypeDefIndex: 1524
{
	// Fields
	private const int _defaultCapacity = 4;
	private T[] _items; // 0x0
	private int _size; // 0x0
	private int _version; // 0x0
	private object _syncRoot; // 0x0
	private static readonly T[] _emptyArray; // 0x0

	// Properties
	public int Capacity { get; set; }
	public int Count { get; }
	private bool System.Collections.IList.IsFixedSize { get; }
	private bool System.Collections.Generic.ICollection<T>.IsReadOnly { get; }
	private bool System.Collections.IList.IsReadOnly { get; }
	private object System.Collections.ICollection.SyncRoot { get; }
	public T Item { get; set; }
	private object System.Collections.IList.Item { get; set; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2AC3F44 Offset: 0x2AC3F44 VA: 0x2AC3F44
	|-List<Assist>..ctor
	|-List<AwardsContainer>..ctor
	|-List<BalanceSheet>..ctor
	|-List<BillboardText>..ctor
	|-List<CareerEntry>..ctor
	|-List<ChallengeCompleted>..ctor
	|-List<ChallengeData>..ctor
	|-List<ChallengeRewards>..ctor
	|-List<AbstractChartData.Slider>..ctor
	|-List<IAxisGenerator>..ctor
	|-List<BaseSlider>..ctor
	|-List<CandleChartData.SerializedCategory>..ctor
	|-List<CanvasLines.LineSegement>..ctor
	|-List<CharItemEffectController>..ctor
	|-List<ChartItemEffect>..ctor
	|-List<DoubleVector4>..ctor
	|-List<GraphData.SerializedCategory>..ctor
	|-List<LegenedData.LegenedItem>..ctor
	|-List<ChosenLeague>..ctor
	|-List<CinemachineBrain.BrainFrame>..ctor
	|-List<CinemachineBrain>..ctor
	|-List<CinemachineComponentBase>..ctor
	|-List<CinemachineExtension>..ctor
	|-List<CinemachineImpulseManager.ImpulseEvent>..ctor
	|-List<CinemachineStoryboard.CanvasInfo>..ctor
	|-List<CinemachineVirtualCameraBase>..ctor
	|-List<Club.PlayedFixtureDetails>..ctor
	|-List<ClubObjectivesData>..ctor
	|-List<ClubRating>..ctor
	|-List<ClubScheduleInfo>..ctor
	|-List<CompClubObjective>..ctor
	|-List<ConcernsQueueJob>..ctor
	|-List<ConsoleCommand>..ctor
	|-List<ContinentalComp.ClubCoefficientInfo>..ctor
	|-List<ContinentalComp.ContinentalFixtureDetails>..ctor
	|-List<ContinentalComp>..ctor
	|-List<ContinentalCompAssocInfo>..ctor
	|-List<ContinentalRound>..ctor
	|-List<ContinentalSeasonLogDictionary>..ctor
	|-List<ContinentalSecondLegDetails>..ctor
	|-List<ContractInfo>..ctor
	|-List<Cup.CupBallNumberInfo>..ctor
	|-List<Cup>..ctor
	|-List<CupGroup>..ctor
	|-List<DebugConfidenceData>..ctor
	|-List<EZThread.EZThreadRunner>..ctor
	|-List<ES2AutoSave>..ctor
	|-List<ES2AutoSaveComponentInfo>..ctor
	|-List<ES2AutoSaveVariableInfo>..ctor
	|-List<ES2SpreadsheetRow>..ctor
	|-List<EngineQuick_TmStats>..ctor
	|-List<FacilityLevel>..ctor
	|-List<FacilityUnlock>..ctor
	|-List<FinancialObjective>..ctor
	|-List<IUserInfo>..ctor
	|-List<Variant>..ctor
	|-List<FirstFixtureDetails>..ctor
	|-List<Fixture>..ctor
	|-List<FixtureSet>..ctor
	|-List<FormationPosData>..ctor
	|-List<GameEvent>..ctor
	|-List<Goal>..ctor
	|-List<IEvent>..ctor
	|-List<Invitation>..ctor
	|-List<Participant>..ctor
	|-List<Player>..ctor
	|-List<ISavedGameMetadata>..ctor
	|-List<MultiplayerParticipant>..ctor
	|-List<NativePlayer>..ctor
	|-List<PlayGamesScore>..ctor
	|-List<GrowthObjective>..ctor
	|-List<InjuredPlayer>..ctor
	|-List<Injury>..ctor
	|-List<LeagueData>..ctor
	|-List<LiveScoresOutput>..ctor
	|-List<LiveTableOutput>..ctor
	|-List<LoanBid>..ctor
	|-List<LoanProfile>..ctor
	|-List<MainChallenge>..ctor
	|-List<ManagedAttributeChange>..ctor
	|-List<ManagedAttributes>..ctor
	|-List<ManagedRating>..ctor
	|-List<Manager>..ctor
	|-List<ManagersHandbookEntry>..ctor
	|-List<MatchAudio.cMatchSound>..ctor
	|-List<MatchBillboardController.BillboardAdvert>..ctor
	|-List<MatchEditor.EditorFlagData>..ctor
	|-List<MatchMessage>..ctor
	|-List<Message>..ctor
	|-List<MessageResponse>..ctor
	|-List<MessageResponseRow>..ctor
	|-List<MessageTemplate>..ctor
	|-List<AggregateType>..ctor
	|-List<CType>..ctor
	|-List<CandidateFunctionMember>..ctor
	|-List<Expr>..ctor
	|-List<MethPropWithInst>..ctor
	|-List<MethPropWithType>..ctor
	|-List<TypeParameterType>..ctor
	|-List<UdConvInfo>..ctor
	|-List<Name>..ctor
	|-List<Contraction>..ctor
	|-List<Level2Map>..ctor
	|-List<NewsFeedController.InfoData>..ctor
	|-List<DiscriminatedUnionConverter.UnionCase>..ctor
	|-List<IXmlNode>..ctor
	|-List<JsonConverter>..ctor
	|-List<JToken>..ctor
	|-List<PathFilter>..ctor
	|-List<QueryExpression>..ctor
	|-List<JsonSerializerInternalReader.CreatorPropertyContext>..ctor
	|-List<SerializationCallback>..ctor
	|-List<SerializationErrorCallback>..ctor
	|-List<ImmutableCollectionsUtils.ImmutableCollectionTypeInfo>..ctor
	|-List<NextFixtureInfo>..ctor
	|-List<IColliderWorldImpl>..ctor
	|-List<IObiJobHandle>..ctor
	|-List<ObiActor>..ctor
	|-List<ObiColliderHandle>..ctor
	|-List<ObiCollisionMaterialHandle>..ctor
	|-List<ObiParticleGroup>..ctor
	|-List<ObiRigidbodyHandle>..ctor
	|-List<ObiSolver>..ctor
	|-List<ObiStitcher.Stitch>..ctor
	|-List<ObiTriangleSkinMap.SlaveVertex>..ctor
	|-List<OptionalChallenge>..ctor
	|-List<PenaltyWriterCommentary.commentaryData>..ctor
	|-List<PendingTransfer>..ctor
	|-List<PlayerAnimationData.ClipData>..ctor
	|-List<PlayerAttributes>..ctor
	|-List<PlayerConcern>..ctor
	|-List<PlayerForBestTeam>..ctor
	|-List<PlayerMessage>..ctor
	|-List<PlayerPromise>..ctor
	|-List<PlayerRatingHistory>..ctor
	|-List<PlayerTrainingAttributeReport>..ctor
	|-List<Playlist.Song>..ctor
	|-List<PromiseResponseOption>..ctor
	|-List<PromoAdvert>..ctor
	|-List<PromotionLog>..ctor
	|-List<PurchasedShopItem>..ctor
	|-List<RandEvReaction>..ctor
	|-List<RatingBanding>..ctor
	|-List<RatingBandingGroup>..ctor
	|-List<Reporter.Log>..ctor
	|-List<InteractionTarget>..ctor
	|-List<InteractionTrigger>..ctor
	|-List<BaseTableQuery.Ordering>..ctor
	|-List<SQLiteCommand.Binding>..ctor
	|-List<TableMapping.Column>..ctor
	|-List<ScheduledMessage>..ctor
	|-List<ScoutSearch>..ctor
	|-List<ScoutSearchPlayer>..ctor
	|-List<SeController.pitchDebugPoint>..ctor
	|-List<SeFixtureInfo.SePlayerInfo>..ctor
	|-List<Season.SeasonHonours>..ctor
	|-List<SeasonHistory>..ctor
	|-List<SeasonLog>..ctor
	|-List<SignedUrlPassBack>..ctor
	|-List<JSONNode>..ctor
	|-List<Sponsor>..ctor
	|-List<Sub>..ctor
	|-List<SupportMessage>..ctor
	|-List<Action>..ctor
	|-List<Action<bool>>..ctor
	|-List<AggregateException>..ctor
	|-List<Attribute>..ctor
	|-List<byte[]>..ctor
	|-List<Dictionary<string, object>>..ctor
	|-List<Dictionary<string, string>>..ctor
	|-List<HashSet<int>>..ctor
	|-List<List<CinemachineVirtualCameraBase>>..ctor
	|-List<List<short>>..ctor
	|-List<List<Vector2>>..ctor
	|-List<List<Vector3>>..ctor
	|-List<List<cMatchSetup.cCornerPos>>..ctor
	|-List<DataColumn>..ctor
	|-List<DataRelation>..ctor
	|-List<DataRow>..ctor
	|-List<DataTable>..ctor
	|-List<DataView>..ctor
	|-List<DataViewListener>..ctor
	|-List<Index>..ctor
	|-List<StackFrame>..ctor
	|-List<Enum>..ctor
	|-List<Exception>..ctor
	|-List<ZipArchiveEntry>..ctor
	|-List<Directory.SearchData>..ctor
	|-List<short[]>..ctor
	|-List<int[]>..ctor
	|-List<Expression>..ctor
	|-List<BranchLabel>..ctor
	|-List<ByRefUpdater>..ctor
	|-List<DebugInfo>..ctor
	|-List<ExceptionHandler>..ctor
	|-List<Instruction>..ctor
	|-List<LabelScopeInfo>..ctor
	|-List<LocalVariables.VariableScope>..ctor
	|-List<LocalDataStore>..ctor
	|-List<ModifierSpec>..ctor
	|-List<NameValueHeaderValue>..ctor
	|-List<ProductInfoHeaderValue>..ctor
	|-List<RangeItemHeaderValue>..ctor
	|-List<IPAddress>..ctor
	|-List<WebConnection>..ctor
	|-List<WebConnectionGroup>..ctor
	|-List<object>..ctor
	|-List<object[]>..ctor
	|-List<EventInfo>..ctor
	|-List<MemberInfo>..ctor
	|-List<MethodInfo>..ctor
	|-List<IContextProperty>..ctor
	|-List<SerializationFieldInfo>..ctor
	|-List<Claim>..ctor
	|-List<X509CertificateImpl>..ctor
	|-List<float[]>..ctor
	|-List<string>..ctor
	|-List<string[]>..ctor
	|-List<StringBuilder>..ctor
	|-List<IAsyncLocal>..ctor
	|-List<Task>..ctor
	|-List<Thread>..ctor
	|-List<TimeZoneInfo.AdjustmentRule>..ctor
	|-List<TimeZoneInfo>..ctor
	|-List<Type>..ctor
	|-List<TypeIdentifier>..ctor
	|-List<TypeSpec>..ctor
	|-List<WeakReference>..ctor
	|-List<IDtdDefaultAttributeInfo>..ctor
	|-List<XmlSchema>..ctor
	|-List<XmlSchemaElement>..ctor
	|-List<XmlSchemaObject>..ctor
	|-List<XmlReflectionMember>..ctor
	|-List<XPathNavigator>..ctor
	|-List<XmlEventCache.XmlEvent[]>..ctor
	|-List<XmlNode>..ctor
	|-List<XmlQualifiedName>..ctor
	|-List<KerningPair>..ctor
	|-List<TMP_Character>..ctor
	|-List<TMP_Dropdown.DropdownItem>..ctor
	|-List<TMP_Dropdown.OptionData>..ctor
	|-List<TMP_GlyphPairAdjustmentRecord>..ctor
	|-List<TMP_MaterialManager.FallbackMaterial>..ctor
	|-List<TMP_MaterialManager.MaskingMaterial>..ctor
	|-List<TMP_SpriteCharacter>..ctor
	|-List<TMP_SpriteGlyph>..ctor
	|-List<TMP_Text>..ctor
	|-List<TacticsGridSpace>..ctor
	|-List<TacticsPlayer>..ctor
	|-List<TasklistTask>..ctor
	|-List<TextStringDictionary>..ctor
	|-List<Top3Players>..ctor
	|-List<TrainingDrillInfo>..ctor
	|-List<TrainingDrillItem>..ctor
	|-List<TrainingPlayerChanges>..ctor
	|-List<Transfer>..ctor
	|-List<TransferBid>..ctor
	|-List<TransferProfile>..ctor
	|-List<TransferTier>..ctor
	|-List<TransferWindow>..ctor
	|-List<Trophy>..ctor
	|-List<Turn>..ctor
	|-List<TutorialStep>..ctor
	|-List<Button>..ctor
	|-List<JSONNode>..ctor
	|-List<ReceivedNotification>..ctor
	|-List<ScheduledNotification>..ctor
	|-List<AndroidJavaClass>..ctor
	|-List<AndroidJavaObject>..ctor
	|-List<Animator>..ctor
	|-List<Camera>..ctor
	|-List<CanvasGroup>..ctor
	|-List<Collider>..ctor
	|-List<Component>..ctor
	|-List<Coroutine>..ctor
	|-List<BaseInputModule>..ctor
	|-List<BaseRaycaster>..ctor
	|-List<EventSystem>..ctor
	|-List<EventTrigger.Entry>..ctor
	|-List<PointerInputModule.ButtonState>..ctor
	|-List<BaseInvokableCall>..ctor
	|-List<PersistentCall>..ctor
	|-List<UnityEvent>..ctor
	|-List<IAnimationWindowPreview>..ctor
	|-List<RenderGraph.RenderPass>..ctor
	|-List<Light2D>..ctor
	|-List<ShadowCaster2D>..ctor
	|-List<ShadowCasterGroup2D>..ctor
	|-List<GUILayoutEntry>..ctor
	|-List<GameObject>..ctor
	|-List<Gradient>..ctor
	|-List<ISubsystem>..ctor
	|-List<ISubsystemDescriptor>..ctor
	|-List<ISubsystemDescriptorImpl>..ctor
	|-List<KeyCode[]>..ctor
	|-List<Material>..ctor
	|-List<MaterialPropertyBlock>..ctor
	|-List<Mesh>..ctor
	|-List<MeshFilter>..ctor
	|-List<PlayerEditorConnectionEvents.MessageTypeSubscribers>..ctor
	|-List<Object>..ctor
	|-List<ParticleSystem>..ctor
	|-List<ProductDescription>..ctor
	|-List<LocalizedProductDescription>..ctor
	|-List<GooglePurchase>..ctor
	|-List<PayoutDefinition>..ctor
	|-List<Product>..ctor
	|-List<ProductCatalogItem>..ctor
	|-List<ProductCatalogPayout>..ctor
	|-List<ProductDefinition>..ctor
	|-List<AppleInAppPurchaseReceipt>..ctor
	|-List<SignerInfo>..ctor
	|-List<X509Cert>..ctor
	|-List<StoreID>..ctor
	|-List<RectTransform>..ctor
	|-List<DebugUI.Panel>..ctor
	|-List<DebugUI.Widget>..ctor
	|-List<DebugUIHandlerPanel>..ctor
	|-List<DebugUIHandlerValue>..ctor
	|-List<DebugUIHandlerWidget>..ctor
	|-List<DebugUIPrefabBundle>..ctor
	|-List<Volume>..ctor
	|-List<VolumeComponent>..ctor
	|-List<Rigidbody2D>..ctor
	|-List<ScriptableObject>..ctor
	|-List<Achievement>..ctor
	|-List<AchievementDescription>..ctor
	|-List<Leaderboard>..ctor
	|-List<Score>..ctor
	|-List<UserProfile>..ctor
	|-List<Glyph>..ctor
	|-List<Texture2D>..ctor
	|-List<AnimationTrack>..ctor
	|-List<ITimelineEvaluateCallback>..ctor
	|-List<RuntimeElement>..ctor
	|-List<SignalAsset>..ctor
	|-List<TimelineClip>..ctor
	|-List<TrackAsset>..ctor
	|-List<Transform>..ctor
	|-List<Dropdown.DropdownItem>..ctor
	|-List<Dropdown.OptionData>..ctor
	|-List<Graphic>..ctor
	|-List<ICanvasElement>..ctor
	|-List<Image>..ctor
	|-List<RectMask2D>..ctor
	|-List<StencilMaterial.MatEntry>..ctor
	|-List<Text>..ctor
	|-List<Toggle>..ctor
	|-List<XRDisplaySubsystem>..ctor
	|-List<UsersManagerTraits>..ctor
	|-List<cAccelTime>..ctor
	|-List<cChargeRule>..ctor
	|-List<cCurveSection>..ctor
	|-List<cDecisionLine>..ctor
	|-List<cDistanceCircleData>..ctor
	|-List<cDomination>..ctor
	|-List<cEvent>..ctor
	|-List<cInjInfo>..ctor
	|-List<cInjuryData>..ctor
	|-List<cInterceptor>..ctor
	|-List<cManyMatchesBatch>..ctor
	|-List<cMatch.CapturedDecisionData>..ctor
	|-List<cMatch.GradientColour>..ctor
	|-List<cMatchSection>..ctor
	|-List<cMatchSetup.cCorner>..ctor
	|-List<cMatchSetup.cCornerPlayer>..ctor
	|-List<cMatchSetup.cCornerPos>..ctor
	|-List<cNearest>..ctor
	|-List<cNewComm>..ctor
	|-List<cPerson>..ctor
	|-List<cPlayer.FormationMarking>..ctor
	|-List<cPlayer.cOpponent>..ctor
	|-List<cPlayer>..ctor
	|-List<cPlayerAction>..ctor
	|-List<cPlayerAnimation>..ctor
	|-List<cPlayerSpecificDecisionData>..ctor
	|-List<cPlayerState>..ctor
	|-List<cRotSection>..ctor
	|-List<cRun>..ctor
	|-List<cRunSection>..ctor
	|-List<cScorerInfo>..ctor
	|-List<cSpaceBallResult>..ctor
	|-List<cState>..ctor
	|-List<cStoppage>..ctor
	|-List<cSubStats>..ctor
	|-List<cTactics>..ctor
	|-List<p3d>..ctor
	|-List<v2d>..ctor
	|-List<v3d>..ctor
	|
	|-RVA: 0x1E60A68 Offset: 0x1E60A68 VA: 0x1E60A68
	|-List<BidStackData>..ctor
	|
	|-RVA: 0x1E63FF8 Offset: 0x1E63FF8 VA: 0x1E63FF8
	|-List<ButtonInfo>..ctor
	|
	|-RVA: 0x2AB7CA0 Offset: 0x2AB7CA0 VA: 0x2AB7CA0
	|-List<ChallengeOptional>..ctor
	|-List<ClubConfidenceConstants.ConfidenceHighlight>..ctor
	|-List<ClubObjectiveSubType>..ctor
	|-List<InboxScreen.BarType>..ctor
	|-List<MessageID>..ctor
	|-List<PlayerAnimation>..ctor
	|-List<PlayerProfileScreen.PlayerTabs>..ctor
	|-List<SeFixtureInfo.AttributeType>..ctor
	|-List<SeFixtureInfo.TacticsInstType>..ctor
	|-List<Int32Enum>..ctor
	|-List<RegexOptions>..ctor
	|-List<Tactics.PlayerRoles>..ctor
	|-List<TacticsController.TacticsInstructionRole>..ctor
	|-List<Training.TrainingSession>..ctor
	|-List<RuntimePlatform>..ctor
	|-List<cPlayer.Foot>..ctor
	|-List<ePlayerSquadStatus>..ctor
	|
	|-RVA: 0x1E67140 Offset: 0x1E67140 VA: 0x1E67140
	|-List<CandleChartData.CandleValue>..ctor
	|
	|-RVA: 0x1E6A6D0 Offset: 0x1E6A6D0 VA: 0x1E6A6D0
	|-List<DoubleVector2>..ctor
	|
	|-RVA: 0x1E6D80C Offset: 0x1E6D80C VA: 0x1E6D80C
	|-List<DoubleVector3>..ctor
	|
	|-RVA: 0x29D2BDC Offset: 0x29D2BDC VA: 0x29D2BDC
	|-List<MixedSeriesGenericValue>..ctor
	|
	|-RVA: 0x29D6218 Offset: 0x29D6218 VA: 0x29D6218
	|-List<ChosenLeague.ClubValue>..ctor
	|
	|-RVA: 0x29D928C Offset: 0x29D928C VA: 0x29D928C
	|-List<CameraState.CustomBlendable>..ctor
	|
	|-RVA: 0x29DC3D4 Offset: 0x29DC3D4 VA: 0x29DC3D4
	|-List<CinemachineClearShot.Pair>..ctor
	|
	|-RVA: 0x29DF448 Offset: 0x29DF448 VA: 0x29DF448
	|-List<CinemachineStateDrivenCamera.HashPair>..ctor
	|
	|-RVA: 0x29E24BC Offset: 0x29E24BC VA: 0x29E24BC
	|-List<CupTeamsInfo>..ctor
	|
	|-RVA: 0x29E5724 Offset: 0x29E5724 VA: 0x29E5724
	|-List<GifImageDesc>..ctor
	|
	|-RVA: 0x29E8CB4 Offset: 0x29E8CB4 VA: 0x29E8CB4
	|-List<LeagueWeekNumInfo>..ctor
	|
	|-RVA: 0x29EBD28 Offset: 0x29EBD28 VA: 0x29EBD28
	|-List<JsonPosition>..ctor
	|
	|-RVA: 0x29B5D68 Offset: 0x29B5D68 VA: 0x29B5D68
	|-List<StructMultiKey<object, object>>..ctor
	|
	|-RVA: 0x29B8EB0 Offset: 0x29B8EB0 VA: 0x29B8EB0
	|-List<BIHNode>..ctor
	|
	|-RVA: 0x29BC444 Offset: 0x29BC444 VA: 0x29BC444
	|-List<DFNode>..ctor
	|
	|-RVA: 0x29BF9F8 Offset: 0x29BF9F8 VA: 0x29BF9F8
	|-List<HalfEdgeMesh.Face>..ctor
	|
	|-RVA: 0x29C2A6C Offset: 0x29C2A6C VA: 0x29C2A6C
	|-List<HalfEdgeMesh.HalfEdge>..ctor
	|
	|-RVA: 0x29C6000 Offset: 0x29C6000 VA: 0x29C6000
	|-List<HalfEdgeMesh.Vertex>..ctor
	|
	|-RVA: 0x29C9594 Offset: 0x29C9594 VA: 0x29C9594
	|-List<StructuralConstraint>..ctor
	|
	|-RVA: 0x29CC6DC Offset: 0x29CC6DC VA: 0x29CC6DC
	|-List<PlayerConcernDebug.ClubConcernCount>..ctor
	|
	|-RVA: 0x29CFA94 Offset: 0x29CFA94 VA: 0x29CFA94
	|-List<SQLiteConnection.IndexedColumn>..ctor
	|
	|-RVA: 0x29F02BC Offset: 0x29F02BC VA: 0x29F02BC
	|-List<bool>..ctor
	|
	|-RVA: 0x29F3378 Offset: 0x29F3378 VA: 0x29F3378
	|-List<byte>..ctor
	|
	|-RVA: 0x29F640C Offset: 0x29F640C VA: 0x29F640C
	|-List<char>..ctor
	|
	|-RVA: 0x29F9480 Offset: 0x29F9480 VA: 0x29F9480
	|-List<DictionaryEntry>..ctor
	|
	|-RVA: 0x295D7B4 Offset: 0x295D7B4 VA: 0x295D7B4
	|-List<KeyValuePair<Action, float>>..ctor
	|-List<KeyValuePair<object, float>>..ctor
	|-List<KeyValuePair<string, float>>..ctor
	|
	|-RVA: 0x29FC5C8 Offset: 0x29FC5C8 VA: 0x29FC5C8
	|-List<KeyValuePair<DateTime, object>>..ctor
	|
	|-RVA: 0x29FF710 Offset: 0x29FF710 VA: 0x29FF710
	|-List<KeyValuePair<short, object>>..ctor
	|
	|-RVA: 0x2A02858 Offset: 0x2A02858 VA: 0x2A02858
	|-List<KeyValuePair<int, byte>>..ctor
	|
	|-RVA: 0x2A058CC Offset: 0x2A058CC VA: 0x2A058CC
	|-List<KeyValuePair<int, DateTime>>..ctor
	|
	|-RVA: 0x2A08A14 Offset: 0x2A08A14 VA: 0x2A08A14
	|-List<KeyValuePair<int, short>>..ctor
	|
	|-RVA: 0x295143C Offset: 0x295143C VA: 0x295143C
	|-List<KeyValuePair<int, int>>..ctor
	|
	|-RVA: 0x29544B0 Offset: 0x29544B0 VA: 0x29544B0
	|-List<KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0x29575F8 Offset: 0x29575F8 VA: 0x29575F8
	|-List<KeyValuePair<int, float>>..ctor
	|
	|-RVA: 0x295A66C Offset: 0x295A66C VA: 0x295A66C
	|-List<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x29608FC Offset: 0x29608FC VA: 0x29608FC
	|-List<KeyValuePair<float, int>>..ctor
	|
	|-RVA: 0x2963970 Offset: 0x2963970 VA: 0x2963970
	|-List<DateTime>..ctor
	|
	|-RVA: 0x29669E4 Offset: 0x29669E4 VA: 0x29669E4
	|-List<DateTimeOffset>..ctor
	|
	|-RVA: 0x2969B2C Offset: 0x2969B2C VA: 0x2969B2C
	|-List<Decimal>..ctor
	|
	|-RVA: 0x2AAB9D0 Offset: 0x2AAB9D0 VA: 0x2AAB9D0
	|-List<double>..ctor
	|
	|-RVA: 0x2AAEA70 Offset: 0x2AAEA70 VA: 0x2AAEA70
	|-List<ZipGenericExtraField>..ctor
	|
	|-RVA: 0x2AB1BB8 Offset: 0x2AB1BB8 VA: 0x2AB1BB8
	|-List<short>..ctor
	|
	|-RVA: 0x2AB4C2C Offset: 0x2AB4C2C VA: 0x2AB4C2C
	|-List<int>..ctor
	|
	|-RVA: 0x2ABAD14 Offset: 0x2ABAD14 VA: 0x2ABAD14
	|-List<long>..ctor
	|
	|-RVA: 0x2ABDD88 Offset: 0x2ABDD88 VA: 0x2ABDD88
	|-List<IntPtr>..ctor
	|
	|-RVA: 0x2AC0DFC Offset: 0x2AC0DFC VA: 0x2AC0DFC
	|-List<InterpretedFrameInfo>..ctor
	|
	|-RVA: 0x2A4C418 Offset: 0x2A4C418 VA: 0x2A4C418
	|-List<sbyte>..ctor
	|
	|-RVA: 0x2A4F4AC Offset: 0x2A4F4AC VA: 0x2A4F4AC
	|-List<float>..ctor
	|
	|-RVA: 0x2A5254C Offset: 0x2A5254C VA: 0x2A5254C
	|-List<TimeSpan>..ctor
	|
	|-RVA: 0x2A555C0 Offset: 0x2A555C0 VA: 0x2A555C0
	|-List<ushort>..ctor
	|
	|-RVA: 0x2A58634 Offset: 0x2A58634 VA: 0x2A58634
	|-List<uint>..ctor
	|
	|-RVA: 0x2A5B6A8 Offset: 0x2A5B6A8 VA: 0x2A5B6A8
	|-List<ulong>..ctor
	|
	|-RVA: 0x2A5E71C Offset: 0x2A5E71C VA: 0x2A5E71C
	|-List<ValueTuple<int, object>>..ctor
	|-List<ValueTuple<int, RTHandle>>..ctor
	|
	|-RVA: 0x2A61864 Offset: 0x2A61864 VA: 0x2A61864
	|-List<ValueTuple<object, ValueTuple<object, int>>>..ctor
	|-List<ValueTuple<object, ValueTuple<Type, int>>>..ctor
	|
	|-RVA: 0x2A64DF8 Offset: 0x2A64DF8 VA: 0x2A64DF8
	|-List<RangePositionInfo>..ctor
	|
	|-RVA: 0x28C27E0 Offset: 0x28C27E0 VA: 0x28C27E0
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>..ctor
	|
	|-RVA: 0x28C5928 Offset: 0x28C5928 VA: 0x28C5928
	|-List<TexturePacker.SpriteData>..ctor
	|
	|-RVA: 0x28C8EDC Offset: 0x28C8EDC VA: 0x28C8EDC
	|-List<Settings.NotificationProfile>..ctor
	|
	|-RVA: 0x28CC550 Offset: 0x28CC550 VA: 0x28CC550
	|-List<AnimatorClipInfo>..ctor
	|
	|-RVA: 0x28CF5C4 Offset: 0x28CF5C4 VA: 0x28CF5C4
	|-List<BeforeRenderHelper.OrderBlock>..ctor
	|
	|-RVA: 0x28D270C Offset: 0x28D270C VA: 0x28D270C
	|-List<Color32>..ctor
	|
	|-RVA: 0x28D5790 Offset: 0x28D5790 VA: 0x28D5790
	|-List<Color>..ctor
	|
	|-RVA: 0x28D89BC Offset: 0x28D89BC VA: 0x28D89BC
	|-List<RaycastResult>..ctor
	|
	|-RVA: 0x28DBFF8 Offset: 0x28DBFF8 VA: 0x28DBFF8
	|-List<RenderGraphMutableResource>..ctor
	|
	|-RVA: 0x29344F4 Offset: 0x29344F4 VA: 0x29344F4
	|-List<RenderGraphResource>..ctor
	|
	|-RVA: 0x2937568 Offset: 0x2937568 VA: 0x2937568
	|-List<ContourVertex>..ctor
	|
	|-RVA: 0x293AAFC Offset: 0x293AAFC VA: 0x293AAFC
	|-List<ShadowUtility.Edge>..ctor
	|
	|-RVA: 0x293E090 Offset: 0x293E090 VA: 0x293E090
	|-List<GradientAlphaKey>..ctor
	|
	|-RVA: 0x29411C8 Offset: 0x29411C8 VA: 0x29411C8
	|-List<GradientColorKey>..ctor
	|
	|-RVA: 0x294475C Offset: 0x294475C VA: 0x294475C
	|-List<Matrix4x4>..ctor
	|
	|-RVA: 0x2947D10 Offset: 0x2947D10 VA: 0x2947D10
	|-List<Playable>..ctor
	|
	|-RVA: 0x294AE58 Offset: 0x294AE58 VA: 0x294AE58
	|-List<PlayableBinding>..ctor
	|
	|-RVA: 0x294E210 Offset: 0x294E210 VA: 0x294E210
	|-List<Quaternion>..ctor
	|
	|-RVA: 0x2977C1C Offset: 0x2977C1C VA: 0x2977C1C
	|-List<RaycastHit2D>..ctor
	|
	|-RVA: 0x297B1F8 Offset: 0x297B1F8 VA: 0x297B1F8
	|-List<ShaderTagId>..ctor
	|
	|-RVA: 0x297E27C Offset: 0x297E27C VA: 0x297E27C
	|-List<GlyphRect>..ctor
	|
	|-RVA: 0x29813C4 Offset: 0x29813C4 VA: 0x29813C4
	|-List<AnimationOutputWeightProcessor.WeightInfo>..ctor
	|
	|-RVA: 0x29849A0 Offset: 0x29849A0 VA: 0x29849A0
	|-List<IntervalTreeNode>..ctor
	|
	|-RVA: 0x2987F34 Offset: 0x2987F34 VA: 0x2987F34
	|-List<IntervalTree.Entry<object>>..ctor
	|-List<IntervalTree.Entry<RuntimeElement>>..ctor
	|
	|-RVA: 0x298B4C8 Offset: 0x298B4C8 VA: 0x298B4C8
	|-List<TimeNotificationBehaviour.NotificationEntry>..ctor
	|
	|-RVA: 0x298EA5C Offset: 0x298EA5C VA: 0x298EA5C
	|-List<UICharInfo>..ctor
	|
	|-RVA: 0x2991CB4 Offset: 0x2991CB4 VA: 0x2991CB4
	|-List<UILineInfo>..ctor
	|
	|-RVA: 0x263188C Offset: 0x263188C VA: 0x263188C
	|-List<UIVertex>..ctor
	|
	|-RVA: 0x2634EC8 Offset: 0x2634EC8 VA: 0x2634EC8
	|-List<UnitySynchronizationContext.WorkRequest>..ctor
	|
	|-RVA: 0x263845C Offset: 0x263845C VA: 0x263845C
	|-List<Vector2>..ctor
	|
	|-RVA: 0x263B594 Offset: 0x263B594 VA: 0x263B594
	|-List<Vector3>..ctor
	|
	|-RVA: 0x263E7EC Offset: 0x263E7EC VA: 0x263E7EC
	|-List<Vector4>..ctor
	|
	|-RVA: 0x2641A18 Offset: 0x2641A18 VA: 0x2641A18
	|-List<paragraph>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(int capacity) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E60B34 Offset: 0x1E60B34 VA: 0x1E60B34
	|-List<BidStackData>..ctor
	|
	|-RVA: 0x1E640C4 Offset: 0x1E640C4 VA: 0x1E640C4
	|-List<ButtonInfo>..ctor
	|
	|-RVA: 0x1E6720C Offset: 0x1E6720C VA: 0x1E6720C
	|-List<CandleChartData.CandleValue>..ctor
	|
	|-RVA: 0x1E6A79C Offset: 0x1E6A79C VA: 0x1E6A79C
	|-List<DoubleVector2>..ctor
	|
	|-RVA: 0x1E6D8D8 Offset: 0x1E6D8D8 VA: 0x1E6D8D8
	|-List<DoubleVector3>..ctor
	|
	|-RVA: 0x29D2CA8 Offset: 0x29D2CA8 VA: 0x29D2CA8
	|-List<MixedSeriesGenericValue>..ctor
	|
	|-RVA: 0x29D62E4 Offset: 0x29D62E4 VA: 0x29D62E4
	|-List<ChosenLeague.ClubValue>..ctor
	|
	|-RVA: 0x29D9358 Offset: 0x29D9358 VA: 0x29D9358
	|-List<CameraState.CustomBlendable>..ctor
	|
	|-RVA: 0x29DC4A0 Offset: 0x29DC4A0 VA: 0x29DC4A0
	|-List<CinemachineClearShot.Pair>..ctor
	|
	|-RVA: 0x29DF514 Offset: 0x29DF514 VA: 0x29DF514
	|-List<CinemachineStateDrivenCamera.HashPair>..ctor
	|
	|-RVA: 0x29E2588 Offset: 0x29E2588 VA: 0x29E2588
	|-List<CupTeamsInfo>..ctor
	|
	|-RVA: 0x29E57F0 Offset: 0x29E57F0 VA: 0x29E57F0
	|-List<GifImageDesc>..ctor
	|
	|-RVA: 0x29E8D80 Offset: 0x29E8D80 VA: 0x29E8D80
	|-List<LeagueWeekNumInfo>..ctor
	|
	|-RVA: 0x2AC4010 Offset: 0x2AC4010 VA: 0x2AC4010
	|-List<Query>..ctor
	|-List<IXmlNode>..ctor
	|-List<Reporter.Sample>..ctor
	|-List<DataTable>..ctor
	|-List<ParameterExpression>..ctor
	|-List<MonoChunkStream.Chunk>..ctor
	|-List<object>..ctor
	|-List<MemberInfo>..ctor
	|-List<MethodBase>..ctor
	|-List<MethodInfo>..ctor
	|-List<Module>..ctor
	|-List<ExceptionDispatchInfo>..ctor
	|-List<string>..ctor
	|-List<RegexCharClass.SingleRange>..ctor
	|-List<RegexNode>..ctor
	|-List<Timer>..ctor
	|-List<Type>..ctor
	|-List<WeakReference>..ctor
	|-List<TMP_FontAsset>..ctor
	|-List<TMP_GlyphPairAdjustmentRecord>..ctor
	|-List<TMP_Style>..ctor
	|-List<Button>..ctor
	|-List<Collider>..ctor
	|-List<ParticleSystem>..ctor
	|-List<PlayableDirector>..ctor
	|-List<ScriptableRenderPass>..ctor
	|-List<ScriptableRendererFeature>..ctor
	|-List<ScriptableObject>..ctor
	|-List<IMarker>..ctor
	|-List<RuntimeElement>..ctor
	|-List<TimelineClip>..ctor
	|-List<TrackAsset>..ctor
	|-List<Transform>..ctor
	|
	|-RVA: 0x29EBDF4 Offset: 0x29EBDF4 VA: 0x29EBDF4
	|-List<JsonPosition>..ctor
	|
	|-RVA: 0x29B5E34 Offset: 0x29B5E34 VA: 0x29B5E34
	|-List<StructMultiKey<object, object>>..ctor
	|
	|-RVA: 0x29B8F7C Offset: 0x29B8F7C VA: 0x29B8F7C
	|-List<BIHNode>..ctor
	|
	|-RVA: 0x29BC510 Offset: 0x29BC510 VA: 0x29BC510
	|-List<DFNode>..ctor
	|
	|-RVA: 0x29BFAC4 Offset: 0x29BFAC4 VA: 0x29BFAC4
	|-List<HalfEdgeMesh.Face>..ctor
	|
	|-RVA: 0x29C2B38 Offset: 0x29C2B38 VA: 0x29C2B38
	|-List<HalfEdgeMesh.HalfEdge>..ctor
	|
	|-RVA: 0x29C60CC Offset: 0x29C60CC VA: 0x29C60CC
	|-List<HalfEdgeMesh.Vertex>..ctor
	|
	|-RVA: 0x29C9660 Offset: 0x29C9660 VA: 0x29C9660
	|-List<StructuralConstraint>..ctor
	|
	|-RVA: 0x29CC7A8 Offset: 0x29CC7A8 VA: 0x29CC7A8
	|-List<PlayerConcernDebug.ClubConcernCount>..ctor
	|
	|-RVA: 0x29CFB60 Offset: 0x29CFB60 VA: 0x29CFB60
	|-List<SQLiteConnection.IndexedColumn>..ctor
	|
	|-RVA: 0x29F0388 Offset: 0x29F0388 VA: 0x29F0388
	|-List<bool>..ctor
	|
	|-RVA: 0x29F3444 Offset: 0x29F3444 VA: 0x29F3444
	|-List<byte>..ctor
	|
	|-RVA: 0x29F64D8 Offset: 0x29F64D8 VA: 0x29F64D8
	|-List<char>..ctor
	|
	|-RVA: 0x29F954C Offset: 0x29F954C VA: 0x29F954C
	|-List<DictionaryEntry>..ctor
	|
	|-RVA: 0x29FC694 Offset: 0x29FC694 VA: 0x29FC694
	|-List<KeyValuePair<DateTime, object>>..ctor
	|-List<KeyValuePair<DateTime, TimeType>>..ctor
	|
	|-RVA: 0x29FF7DC Offset: 0x29FF7DC VA: 0x29FF7DC
	|-List<KeyValuePair<short, object>>..ctor
	|
	|-RVA: 0x2A02924 Offset: 0x2A02924 VA: 0x2A02924
	|-List<KeyValuePair<int, byte>>..ctor
	|
	|-RVA: 0x2A05998 Offset: 0x2A05998 VA: 0x2A05998
	|-List<KeyValuePair<int, DateTime>>..ctor
	|
	|-RVA: 0x2A08AE0 Offset: 0x2A08AE0 VA: 0x2A08AE0
	|-List<KeyValuePair<int, short>>..ctor
	|
	|-RVA: 0x2951508 Offset: 0x2951508 VA: 0x2951508
	|-List<KeyValuePair<int, int>>..ctor
	|
	|-RVA: 0x295457C Offset: 0x295457C VA: 0x295457C
	|-List<KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0x29576C4 Offset: 0x29576C4 VA: 0x29576C4
	|-List<KeyValuePair<int, float>>..ctor
	|
	|-RVA: 0x295A738 Offset: 0x295A738 VA: 0x295A738
	|-List<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x295D880 Offset: 0x295D880 VA: 0x295D880
	|-List<KeyValuePair<object, float>>..ctor
	|
	|-RVA: 0x29609C8 Offset: 0x29609C8 VA: 0x29609C8
	|-List<KeyValuePair<float, int>>..ctor
	|
	|-RVA: 0x2963A3C Offset: 0x2963A3C VA: 0x2963A3C
	|-List<DateTime>..ctor
	|
	|-RVA: 0x2966AB0 Offset: 0x2966AB0 VA: 0x2966AB0
	|-List<DateTimeOffset>..ctor
	|
	|-RVA: 0x2969BF8 Offset: 0x2969BF8 VA: 0x2969BF8
	|-List<Decimal>..ctor
	|
	|-RVA: 0x2AABA9C Offset: 0x2AABA9C VA: 0x2AABA9C
	|-List<double>..ctor
	|
	|-RVA: 0x2AAEB3C Offset: 0x2AAEB3C VA: 0x2AAEB3C
	|-List<ZipGenericExtraField>..ctor
	|
	|-RVA: 0x2AB1C84 Offset: 0x2AB1C84 VA: 0x2AB1C84
	|-List<short>..ctor
	|
	|-RVA: 0x2AB4CF8 Offset: 0x2AB4CF8 VA: 0x2AB4CF8
	|-List<int>..ctor
	|
	|-RVA: 0x2AB7D6C Offset: 0x2AB7D6C VA: 0x2AB7D6C
	|-List<Int32Enum>..ctor
	|
	|-RVA: 0x2ABADE0 Offset: 0x2ABADE0 VA: 0x2ABADE0
	|-List<long>..ctor
	|
	|-RVA: 0x2ABDE54 Offset: 0x2ABDE54 VA: 0x2ABDE54
	|-List<IntPtr>..ctor
	|
	|-RVA: 0x2AC0EC8 Offset: 0x2AC0EC8 VA: 0x2AC0EC8
	|-List<InterpretedFrameInfo>..ctor
	|
	|-RVA: 0x2A4C4E4 Offset: 0x2A4C4E4 VA: 0x2A4C4E4
	|-List<sbyte>..ctor
	|
	|-RVA: 0x2A4F578 Offset: 0x2A4F578 VA: 0x2A4F578
	|-List<float>..ctor
	|
	|-RVA: 0x2A52618 Offset: 0x2A52618 VA: 0x2A52618
	|-List<TimeSpan>..ctor
	|
	|-RVA: 0x2A5568C Offset: 0x2A5568C VA: 0x2A5568C
	|-List<ushort>..ctor
	|
	|-RVA: 0x2A58700 Offset: 0x2A58700 VA: 0x2A58700
	|-List<uint>..ctor
	|
	|-RVA: 0x2A5B774 Offset: 0x2A5B774 VA: 0x2A5B774
	|-List<ulong>..ctor
	|
	|-RVA: 0x2A5E7E8 Offset: 0x2A5E7E8 VA: 0x2A5E7E8
	|-List<ValueTuple<int, object>>..ctor
	|
	|-RVA: 0x2A61930 Offset: 0x2A61930 VA: 0x2A61930
	|-List<ValueTuple<object, ValueTuple<object, int>>>..ctor
	|
	|-RVA: 0x2A64EC4 Offset: 0x2A64EC4 VA: 0x2A64EC4
	|-List<RangePositionInfo>..ctor
	|
	|-RVA: 0x28C28AC Offset: 0x28C28AC VA: 0x28C28AC
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>..ctor
	|
	|-RVA: 0x28C59F4 Offset: 0x28C59F4 VA: 0x28C59F4
	|-List<TexturePacker.SpriteData>..ctor
	|
	|-RVA: 0x28C8FA8 Offset: 0x28C8FA8 VA: 0x28C8FA8
	|-List<Settings.NotificationProfile>..ctor
	|
	|-RVA: 0x28CC61C Offset: 0x28CC61C VA: 0x28CC61C
	|-List<AnimatorClipInfo>..ctor
	|
	|-RVA: 0x28CF690 Offset: 0x28CF690 VA: 0x28CF690
	|-List<BeforeRenderHelper.OrderBlock>..ctor
	|
	|-RVA: 0x28D27D8 Offset: 0x28D27D8 VA: 0x28D27D8
	|-List<Color32>..ctor
	|
	|-RVA: 0x28D585C Offset: 0x28D585C VA: 0x28D585C
	|-List<Color>..ctor
	|
	|-RVA: 0x28D8A88 Offset: 0x28D8A88 VA: 0x28D8A88
	|-List<RaycastResult>..ctor
	|
	|-RVA: 0x28DC0C4 Offset: 0x28DC0C4 VA: 0x28DC0C4
	|-List<RenderGraphMutableResource>..ctor
	|
	|-RVA: 0x29345C0 Offset: 0x29345C0 VA: 0x29345C0
	|-List<RenderGraphResource>..ctor
	|
	|-RVA: 0x2937634 Offset: 0x2937634 VA: 0x2937634
	|-List<ContourVertex>..ctor
	|
	|-RVA: 0x293ABC8 Offset: 0x293ABC8 VA: 0x293ABC8
	|-List<ShadowUtility.Edge>..ctor
	|
	|-RVA: 0x293E15C Offset: 0x293E15C VA: 0x293E15C
	|-List<GradientAlphaKey>..ctor
	|
	|-RVA: 0x2941294 Offset: 0x2941294 VA: 0x2941294
	|-List<GradientColorKey>..ctor
	|
	|-RVA: 0x2944828 Offset: 0x2944828 VA: 0x2944828
	|-List<Matrix4x4>..ctor
	|
	|-RVA: 0x2947DDC Offset: 0x2947DDC VA: 0x2947DDC
	|-List<Playable>..ctor
	|
	|-RVA: 0x294AF24 Offset: 0x294AF24 VA: 0x294AF24
	|-List<PlayableBinding>..ctor
	|
	|-RVA: 0x294E2DC Offset: 0x294E2DC VA: 0x294E2DC
	|-List<Quaternion>..ctor
	|
	|-RVA: 0x2977CE8 Offset: 0x2977CE8 VA: 0x2977CE8
	|-List<RaycastHit2D>..ctor
	|
	|-RVA: 0x297B2C4 Offset: 0x297B2C4 VA: 0x297B2C4
	|-List<ShaderTagId>..ctor
	|
	|-RVA: 0x297E348 Offset: 0x297E348 VA: 0x297E348
	|-List<GlyphRect>..ctor
	|
	|-RVA: 0x2981490 Offset: 0x2981490 VA: 0x2981490
	|-List<AnimationOutputWeightProcessor.WeightInfo>..ctor
	|
	|-RVA: 0x2984A6C Offset: 0x2984A6C VA: 0x2984A6C
	|-List<IntervalTreeNode>..ctor
	|
	|-RVA: 0x2988000 Offset: 0x2988000 VA: 0x2988000
	|-List<IntervalTree.Entry<object>>..ctor
	|
	|-RVA: 0x298B594 Offset: 0x298B594 VA: 0x298B594
	|-List<TimeNotificationBehaviour.NotificationEntry>..ctor
	|
	|-RVA: 0x298EB28 Offset: 0x298EB28 VA: 0x298EB28
	|-List<UICharInfo>..ctor
	|
	|-RVA: 0x2991D80 Offset: 0x2991D80 VA: 0x2991D80
	|-List<UILineInfo>..ctor
	|
	|-RVA: 0x2631958 Offset: 0x2631958 VA: 0x2631958
	|-List<UIVertex>..ctor
	|
	|-RVA: 0x2634F94 Offset: 0x2634F94 VA: 0x2634F94
	|-List<UnitySynchronizationContext.WorkRequest>..ctor
	|
	|-RVA: 0x2638528 Offset: 0x2638528 VA: 0x2638528
	|-List<Vector2>..ctor
	|
	|-RVA: 0x263B660 Offset: 0x263B660 VA: 0x263B660
	|-List<Vector3>..ctor
	|
	|-RVA: 0x263E8B8 Offset: 0x263E8B8 VA: 0x263E8B8
	|-List<Vector4>..ctor
	|
	|-RVA: 0x2641AE4 Offset: 0x2641AE4 VA: 0x2641AE4
	|-List<paragraph>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(IEnumerable<T> collection) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2AC4130 Offset: 0x2AC4130 VA: 0x2AC4130
	|-List<Assist>..ctor
	|-List<IUserInfo>..ctor
	|-List<Variant>..ctor
	|-List<GameEvent>..ctor
	|-List<Goal>..ctor
	|-List<Injury>..ctor
	|-List<ObiActor>..ctor
	|-List<BaseTableQuery.Ordering>..ctor
	|-List<Sub>..ctor
	|-List<Index>..ctor
	|-List<Exception>..ctor
	|-List<WebConnectionGroup>..ctor
	|-List<object>..ctor
	|-List<MemberInfo>..ctor
	|-List<PropertyInfo>..ctor
	|-List<ExceptionDispatchInfo>..ctor
	|-List<string>..ctor
	|-List<IAsyncLocal>..ctor
	|-List<XPathNavigator>..ctor
	|-List<XmlQualifiedName>..ctor
	|-List<ReceivedNotification>..ctor
	|-List<ProductDescription>..ctor
	|-List<TimelineClip>..ctor
	|-List<TrackAsset>..ctor
	|-List<Selectable>..ctor
	|
	|-RVA: 0x1E60C54 Offset: 0x1E60C54 VA: 0x1E60C54
	|-List<BidStackData>..ctor
	|
	|-RVA: 0x1E641E4 Offset: 0x1E641E4 VA: 0x1E641E4
	|-List<ButtonInfo>..ctor
	|
	|-RVA: 0x1E6732C Offset: 0x1E6732C VA: 0x1E6732C
	|-List<CandleChartData.CandleValue>..ctor
	|
	|-RVA: 0x1E6A8BC Offset: 0x1E6A8BC VA: 0x1E6A8BC
	|-List<DoubleVector2>..ctor
	|
	|-RVA: 0x1E6D9F8 Offset: 0x1E6D9F8 VA: 0x1E6D9F8
	|-List<DoubleVector3>..ctor
	|
	|-RVA: 0x29D2DC8 Offset: 0x29D2DC8 VA: 0x29D2DC8
	|-List<MixedSeriesGenericValue>..ctor
	|
	|-RVA: 0x29D6404 Offset: 0x29D6404 VA: 0x29D6404
	|-List<ChosenLeague.ClubValue>..ctor
	|
	|-RVA: 0x29D9478 Offset: 0x29D9478 VA: 0x29D9478
	|-List<CameraState.CustomBlendable>..ctor
	|
	|-RVA: 0x29DC5C0 Offset: 0x29DC5C0 VA: 0x29DC5C0
	|-List<CinemachineClearShot.Pair>..ctor
	|
	|-RVA: 0x29DF634 Offset: 0x29DF634 VA: 0x29DF634
	|-List<CinemachineStateDrivenCamera.HashPair>..ctor
	|
	|-RVA: 0x29E26A8 Offset: 0x29E26A8 VA: 0x29E26A8
	|-List<CupTeamsInfo>..ctor
	|
	|-RVA: 0x29E5910 Offset: 0x29E5910 VA: 0x29E5910
	|-List<GifImageDesc>..ctor
	|
	|-RVA: 0x29E8EA0 Offset: 0x29E8EA0 VA: 0x29E8EA0
	|-List<LeagueWeekNumInfo>..ctor
	|
	|-RVA: 0x29EBF14 Offset: 0x29EBF14 VA: 0x29EBF14
	|-List<JsonPosition>..ctor
	|
	|-RVA: 0x29B5F54 Offset: 0x29B5F54 VA: 0x29B5F54
	|-List<StructMultiKey<object, object>>..ctor
	|
	|-RVA: 0x29B909C Offset: 0x29B909C VA: 0x29B909C
	|-List<BIHNode>..ctor
	|
	|-RVA: 0x29BC630 Offset: 0x29BC630 VA: 0x29BC630
	|-List<DFNode>..ctor
	|
	|-RVA: 0x29BFBE4 Offset: 0x29BFBE4 VA: 0x29BFBE4
	|-List<HalfEdgeMesh.Face>..ctor
	|
	|-RVA: 0x29C2C58 Offset: 0x29C2C58 VA: 0x29C2C58
	|-List<HalfEdgeMesh.HalfEdge>..ctor
	|
	|-RVA: 0x29C61EC Offset: 0x29C61EC VA: 0x29C61EC
	|-List<HalfEdgeMesh.Vertex>..ctor
	|
	|-RVA: 0x29C9780 Offset: 0x29C9780 VA: 0x29C9780
	|-List<StructuralConstraint>..ctor
	|
	|-RVA: 0x29CC8C8 Offset: 0x29CC8C8 VA: 0x29CC8C8
	|-List<PlayerConcernDebug.ClubConcernCount>..ctor
	|
	|-RVA: 0x29CFC80 Offset: 0x29CFC80 VA: 0x29CFC80
	|-List<SQLiteConnection.IndexedColumn>..ctor
	|
	|-RVA: 0x29F04A8 Offset: 0x29F04A8 VA: 0x29F04A8
	|-List<bool>..ctor
	|
	|-RVA: 0x29F3564 Offset: 0x29F3564 VA: 0x29F3564
	|-List<byte>..ctor
	|
	|-RVA: 0x29F65F8 Offset: 0x29F65F8 VA: 0x29F65F8
	|-List<char>..ctor
	|
	|-RVA: 0x29F966C Offset: 0x29F966C VA: 0x29F966C
	|-List<DictionaryEntry>..ctor
	|
	|-RVA: 0x29FC7B4 Offset: 0x29FC7B4 VA: 0x29FC7B4
	|-List<KeyValuePair<DateTime, object>>..ctor
	|
	|-RVA: 0x29FF8FC Offset: 0x29FF8FC VA: 0x29FF8FC
	|-List<KeyValuePair<short, object>>..ctor
	|
	|-RVA: 0x2A02A44 Offset: 0x2A02A44 VA: 0x2A02A44
	|-List<KeyValuePair<int, byte>>..ctor
	|
	|-RVA: 0x2A05AB8 Offset: 0x2A05AB8 VA: 0x2A05AB8
	|-List<KeyValuePair<int, DateTime>>..ctor
	|
	|-RVA: 0x2A08C00 Offset: 0x2A08C00 VA: 0x2A08C00
	|-List<KeyValuePair<int, short>>..ctor
	|
	|-RVA: 0x2951628 Offset: 0x2951628 VA: 0x2951628
	|-List<KeyValuePair<int, int>>..ctor
	|
	|-RVA: 0x295469C Offset: 0x295469C VA: 0x295469C
	|-List<KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0x29577E4 Offset: 0x29577E4 VA: 0x29577E4
	|-List<KeyValuePair<int, float>>..ctor
	|
	|-RVA: 0x295A858 Offset: 0x295A858 VA: 0x295A858
	|-List<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x295D9A0 Offset: 0x295D9A0 VA: 0x295D9A0
	|-List<KeyValuePair<object, float>>..ctor
	|
	|-RVA: 0x2960AE8 Offset: 0x2960AE8 VA: 0x2960AE8
	|-List<KeyValuePair<float, int>>..ctor
	|
	|-RVA: 0x2963B5C Offset: 0x2963B5C VA: 0x2963B5C
	|-List<DateTime>..ctor
	|
	|-RVA: 0x2966BD0 Offset: 0x2966BD0 VA: 0x2966BD0
	|-List<DateTimeOffset>..ctor
	|
	|-RVA: 0x2969D18 Offset: 0x2969D18 VA: 0x2969D18
	|-List<Decimal>..ctor
	|
	|-RVA: 0x2AABBBC Offset: 0x2AABBBC VA: 0x2AABBBC
	|-List<double>..ctor
	|
	|-RVA: 0x2AAEC5C Offset: 0x2AAEC5C VA: 0x2AAEC5C
	|-List<ZipGenericExtraField>..ctor
	|
	|-RVA: 0x2AB1DA4 Offset: 0x2AB1DA4 VA: 0x2AB1DA4
	|-List<short>..ctor
	|
	|-RVA: 0x2AB4E18 Offset: 0x2AB4E18 VA: 0x2AB4E18
	|-List<int>..ctor
	|
	|-RVA: 0x2AB7E8C Offset: 0x2AB7E8C VA: 0x2AB7E8C
	|-List<Int32Enum>..ctor
	|
	|-RVA: 0x2ABAF00 Offset: 0x2ABAF00 VA: 0x2ABAF00
	|-List<long>..ctor
	|
	|-RVA: 0x2ABDF74 Offset: 0x2ABDF74 VA: 0x2ABDF74
	|-List<IntPtr>..ctor
	|
	|-RVA: 0x2AC0FE8 Offset: 0x2AC0FE8 VA: 0x2AC0FE8
	|-List<InterpretedFrameInfo>..ctor
	|
	|-RVA: 0x2A4C604 Offset: 0x2A4C604 VA: 0x2A4C604
	|-List<sbyte>..ctor
	|
	|-RVA: 0x2A4F698 Offset: 0x2A4F698 VA: 0x2A4F698
	|-List<float>..ctor
	|
	|-RVA: 0x2A52738 Offset: 0x2A52738 VA: 0x2A52738
	|-List<TimeSpan>..ctor
	|
	|-RVA: 0x2A557AC Offset: 0x2A557AC VA: 0x2A557AC
	|-List<ushort>..ctor
	|
	|-RVA: 0x2A58820 Offset: 0x2A58820 VA: 0x2A58820
	|-List<uint>..ctor
	|
	|-RVA: 0x2A5B894 Offset: 0x2A5B894 VA: 0x2A5B894
	|-List<ulong>..ctor
	|
	|-RVA: 0x2A5E908 Offset: 0x2A5E908 VA: 0x2A5E908
	|-List<ValueTuple<int, object>>..ctor
	|
	|-RVA: 0x2A61A50 Offset: 0x2A61A50 VA: 0x2A61A50
	|-List<ValueTuple<object, ValueTuple<object, int>>>..ctor
	|
	|-RVA: 0x2A64FE4 Offset: 0x2A64FE4 VA: 0x2A64FE4
	|-List<RangePositionInfo>..ctor
	|
	|-RVA: 0x28C29CC Offset: 0x28C29CC VA: 0x28C29CC
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>..ctor
	|
	|-RVA: 0x28C5B14 Offset: 0x28C5B14 VA: 0x28C5B14
	|-List<TexturePacker.SpriteData>..ctor
	|
	|-RVA: 0x28C90C8 Offset: 0x28C90C8 VA: 0x28C90C8
	|-List<Settings.NotificationProfile>..ctor
	|
	|-RVA: 0x28CC73C Offset: 0x28CC73C VA: 0x28CC73C
	|-List<AnimatorClipInfo>..ctor
	|
	|-RVA: 0x28CF7B0 Offset: 0x28CF7B0 VA: 0x28CF7B0
	|-List<BeforeRenderHelper.OrderBlock>..ctor
	|
	|-RVA: 0x28D28F8 Offset: 0x28D28F8 VA: 0x28D28F8
	|-List<Color32>..ctor
	|
	|-RVA: 0x28D597C Offset: 0x28D597C VA: 0x28D597C
	|-List<Color>..ctor
	|
	|-RVA: 0x28D8BA8 Offset: 0x28D8BA8 VA: 0x28D8BA8
	|-List<RaycastResult>..ctor
	|
	|-RVA: 0x28DC1E4 Offset: 0x28DC1E4 VA: 0x28DC1E4
	|-List<RenderGraphMutableResource>..ctor
	|
	|-RVA: 0x29346E0 Offset: 0x29346E0 VA: 0x29346E0
	|-List<RenderGraphResource>..ctor
	|
	|-RVA: 0x2937754 Offset: 0x2937754 VA: 0x2937754
	|-List<ContourVertex>..ctor
	|
	|-RVA: 0x293ACE8 Offset: 0x293ACE8 VA: 0x293ACE8
	|-List<ShadowUtility.Edge>..ctor
	|
	|-RVA: 0x293E27C Offset: 0x293E27C VA: 0x293E27C
	|-List<GradientAlphaKey>..ctor
	|
	|-RVA: 0x29413B4 Offset: 0x29413B4 VA: 0x29413B4
	|-List<GradientColorKey>..ctor
	|
	|-RVA: 0x2944948 Offset: 0x2944948 VA: 0x2944948
	|-List<Matrix4x4>..ctor
	|
	|-RVA: 0x2947EFC Offset: 0x2947EFC VA: 0x2947EFC
	|-List<Playable>..ctor
	|
	|-RVA: 0x294B044 Offset: 0x294B044 VA: 0x294B044
	|-List<PlayableBinding>..ctor
	|
	|-RVA: 0x294E3FC Offset: 0x294E3FC VA: 0x294E3FC
	|-List<Quaternion>..ctor
	|
	|-RVA: 0x2977E08 Offset: 0x2977E08 VA: 0x2977E08
	|-List<RaycastHit2D>..ctor
	|
	|-RVA: 0x297B3E4 Offset: 0x297B3E4 VA: 0x297B3E4
	|-List<ShaderTagId>..ctor
	|
	|-RVA: 0x297E468 Offset: 0x297E468 VA: 0x297E468
	|-List<GlyphRect>..ctor
	|
	|-RVA: 0x29815B0 Offset: 0x29815B0 VA: 0x29815B0
	|-List<AnimationOutputWeightProcessor.WeightInfo>..ctor
	|
	|-RVA: 0x2984B8C Offset: 0x2984B8C VA: 0x2984B8C
	|-List<IntervalTreeNode>..ctor
	|
	|-RVA: 0x2988120 Offset: 0x2988120 VA: 0x2988120
	|-List<IntervalTree.Entry<object>>..ctor
	|
	|-RVA: 0x298B6B4 Offset: 0x298B6B4 VA: 0x298B6B4
	|-List<TimeNotificationBehaviour.NotificationEntry>..ctor
	|
	|-RVA: 0x298EC48 Offset: 0x298EC48 VA: 0x298EC48
	|-List<UICharInfo>..ctor
	|
	|-RVA: 0x2991EA0 Offset: 0x2991EA0 VA: 0x2991EA0
	|-List<UILineInfo>..ctor
	|
	|-RVA: 0x2631A78 Offset: 0x2631A78 VA: 0x2631A78
	|-List<UIVertex>..ctor
	|
	|-RVA: 0x26350B4 Offset: 0x26350B4 VA: 0x26350B4
	|-List<UnitySynchronizationContext.WorkRequest>..ctor
	|
	|-RVA: 0x2638648 Offset: 0x2638648 VA: 0x2638648
	|-List<Vector2>..ctor
	|
	|-RVA: 0x263B780 Offset: 0x263B780 VA: 0x263B780
	|-List<Vector3>..ctor
	|
	|-RVA: 0x263E9D8 Offset: 0x263E9D8 VA: 0x263E9D8
	|-List<Vector4>..ctor
	|
	|-RVA: 0x2641C04 Offset: 0x2641C04 VA: 0x2641C04
	|-List<paragraph>..ctor
	*/

	// RVA: -1 Offset: -1
	public int get_Capacity() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E611CC Offset: 0x1E611CC VA: 0x1E611CC
	|-List<BidStackData>.get_Capacity
	|
	|-RVA: 0x1E64748 Offset: 0x1E64748 VA: 0x1E64748
	|-List<ButtonInfo>.get_Capacity
	|
	|-RVA: 0x1E678A4 Offset: 0x1E678A4 VA: 0x1E678A4
	|-List<CandleChartData.CandleValue>.get_Capacity
	|
	|-RVA: 0x1E6AE10 Offset: 0x1E6AE10 VA: 0x1E6AE10
	|-List<DoubleVector2>.get_Capacity
	|
	|-RVA: 0x1E6DF4C Offset: 0x1E6DF4C VA: 0x1E6DF4C
	|-List<DoubleVector3>.get_Capacity
	|
	|-RVA: 0x29D3340 Offset: 0x29D3340 VA: 0x29D3340
	|-List<MixedSeriesGenericValue>.get_Capacity
	|
	|-RVA: 0x29D695C Offset: 0x29D695C VA: 0x29D695C
	|-List<ChosenLeague.ClubValue>.get_Capacity
	|
	|-RVA: 0x29D99DC Offset: 0x29D99DC VA: 0x29D99DC
	|-List<CameraState.CustomBlendable>.get_Capacity
	|
	|-RVA: 0x29DCB18 Offset: 0x29DCB18 VA: 0x29DCB18
	|-List<CinemachineClearShot.Pair>.get_Capacity
	|
	|-RVA: 0x29DFB8C Offset: 0x29DFB8C VA: 0x29DFB8C
	|-List<CinemachineStateDrivenCamera.HashPair>.get_Capacity
	|
	|-RVA: 0x29E2C04 Offset: 0x29E2C04 VA: 0x29E2C04
	|-List<CupTeamsInfo>.get_Capacity
	|
	|-RVA: 0x29E5E88 Offset: 0x29E5E88 VA: 0x29E5E88
	|-List<GifImageDesc>.get_Capacity
	|
	|-RVA: 0x29E93F8 Offset: 0x29E93F8 VA: 0x29E93F8
	|-List<LeagueWeekNumInfo>.get_Capacity
	|
	|-RVA: 0x29EC48C Offset: 0x29EC48C VA: 0x29EC48C
	|-List<JsonPosition>.get_Capacity
	|
	|-RVA: 0x29B64B8 Offset: 0x29B64B8 VA: 0x29B64B8
	|-List<StructMultiKey<object, object>>.get_Capacity
	|
	|-RVA: 0x29B9614 Offset: 0x29B9614 VA: 0x29B9614
	|-List<BIHNode>.get_Capacity
	|
	|-RVA: 0x29BCBA8 Offset: 0x29BCBA8 VA: 0x29BCBA8
	|-List<DFNode>.get_Capacity
	|
	|-RVA: 0x29C013C Offset: 0x29C013C VA: 0x29C013C
	|-List<HalfEdgeMesh.Face>.get_Capacity
	|
	|-RVA: 0x29C31D0 Offset: 0x29C31D0 VA: 0x29C31D0
	|-List<HalfEdgeMesh.HalfEdge>.get_Capacity
	|
	|-RVA: 0x29C6764 Offset: 0x29C6764 VA: 0x29C6764
	|-List<HalfEdgeMesh.Vertex>.get_Capacity
	|
	|-RVA: 0x29C9CE4 Offset: 0x29C9CE4 VA: 0x29C9CE4
	|-List<StructuralConstraint>.get_Capacity
	|
	|-RVA: 0x29CCE38 Offset: 0x29CCE38 VA: 0x29CCE38
	|-List<PlayerConcernDebug.ClubConcernCount>.get_Capacity
	|
	|-RVA: 0x29D01E4 Offset: 0x29D01E4 VA: 0x29D01E4
	|-List<SQLiteConnection.IndexedColumn>.get_Capacity
	|
	|-RVA: 0x29F0A00 Offset: 0x29F0A00 VA: 0x29F0A00
	|-List<bool>.get_Capacity
	|
	|-RVA: 0x29F3ABC Offset: 0x29F3ABC VA: 0x29F3ABC
	|-List<byte>.get_Capacity
	|
	|-RVA: 0x29F6B50 Offset: 0x29F6B50 VA: 0x29F6B50
	|-List<char>.get_Capacity
	|
	|-RVA: 0x29F9BD0 Offset: 0x29F9BD0 VA: 0x29F9BD0
	|-List<DictionaryEntry>.get_Capacity
	|
	|-RVA: 0x29FCD18 Offset: 0x29FCD18 VA: 0x29FCD18
	|-List<KeyValuePair<DateTime, object>>.get_Capacity
	|
	|-RVA: 0x29FFE60 Offset: 0x29FFE60 VA: 0x29FFE60
	|-List<KeyValuePair<short, object>>.get_Capacity
	|
	|-RVA: 0x2A02F9C Offset: 0x2A02F9C VA: 0x2A02F9C
	|-List<KeyValuePair<int, byte>>.get_Capacity
	|
	|-RVA: 0x2A0601C Offset: 0x2A0601C VA: 0x2A0601C
	|-List<KeyValuePair<int, DateTime>>.get_Capacity
	|
	|-RVA: 0x2A09158 Offset: 0x2A09158 VA: 0x2A09158
	|-List<KeyValuePair<int, short>>.get_Capacity
	|
	|-RVA: 0x2951B80 Offset: 0x2951B80 VA: 0x2951B80
	|-List<KeyValuePair<int, int>>.get_Capacity
	|
	|-RVA: 0x2954C00 Offset: 0x2954C00 VA: 0x2954C00
	|-List<KeyValuePair<int, object>>.get_Capacity
	|
	|-RVA: 0x2957D3C Offset: 0x2957D3C VA: 0x2957D3C
	|-List<KeyValuePair<int, float>>.get_Capacity
	|
	|-RVA: 0x295ADBC Offset: 0x295ADBC VA: 0x295ADBC
	|-List<KeyValuePair<object, object>>.get_Capacity
	|
	|-RVA: 0x295DF04 Offset: 0x295DF04 VA: 0x295DF04
	|-List<KeyValuePair<object, float>>.get_Capacity
	|
	|-RVA: 0x2961040 Offset: 0x2961040 VA: 0x2961040
	|-List<KeyValuePair<float, int>>.get_Capacity
	|
	|-RVA: 0x29640B4 Offset: 0x29640B4 VA: 0x29640B4
	|-List<DateTime>.get_Capacity
	|
	|-RVA: 0x2967134 Offset: 0x2967134 VA: 0x2967134
	|-List<DateTimeOffset>.get_Capacity
	|
	|-RVA: 0x296A27C Offset: 0x296A27C VA: 0x296A27C
	|-List<Decimal>.get_Capacity
	|
	|-RVA: 0x2AAC110 Offset: 0x2AAC110 VA: 0x2AAC110
	|-List<double>.get_Capacity
	|
	|-RVA: 0x2AAF1C0 Offset: 0x2AAF1C0 VA: 0x2AAF1C0
	|-List<ZipGenericExtraField>.get_Capacity
	|
	|-RVA: 0x2AB22FC Offset: 0x2AB22FC VA: 0x2AB22FC
	|-List<short>.get_Capacity
	|
	|-RVA: 0x2AB5370 Offset: 0x2AB5370 VA: 0x2AB5370
	|-List<int>.get_Capacity
	|
	|-RVA: 0x2AB83E4 Offset: 0x2AB83E4 VA: 0x2AB83E4
	|-List<Int32Enum>.get_Capacity
	|
	|-RVA: 0x2ABB458 Offset: 0x2ABB458 VA: 0x2ABB458
	|-List<long>.get_Capacity
	|
	|-RVA: 0x2ABE4CC Offset: 0x2ABE4CC VA: 0x2ABE4CC
	|-List<IntPtr>.get_Capacity
	|
	|-RVA: 0x2AC154C Offset: 0x2AC154C VA: 0x2AC154C
	|-List<InterpretedFrameInfo>.get_Capacity
	|
	|-RVA: 0x2AC4688 Offset: 0x2AC4688 VA: 0x2AC4688
	|-List<object>.get_Capacity
	|-List<Timer>.get_Capacity
	|
	|-RVA: 0x2A4CB5C Offset: 0x2A4CB5C VA: 0x2A4CB5C
	|-List<sbyte>.get_Capacity
	|
	|-RVA: 0x2A4FBEC Offset: 0x2A4FBEC VA: 0x2A4FBEC
	|-List<float>.get_Capacity
	|
	|-RVA: 0x2A52C90 Offset: 0x2A52C90 VA: 0x2A52C90
	|-List<TimeSpan>.get_Capacity
	|
	|-RVA: 0x2A55D04 Offset: 0x2A55D04 VA: 0x2A55D04
	|-List<ushort>.get_Capacity
	|
	|-RVA: 0x2A58D78 Offset: 0x2A58D78 VA: 0x2A58D78
	|-List<uint>.get_Capacity
	|
	|-RVA: 0x2A5BDEC Offset: 0x2A5BDEC VA: 0x2A5BDEC
	|-List<ulong>.get_Capacity
	|
	|-RVA: 0x2A5EE6C Offset: 0x2A5EE6C VA: 0x2A5EE6C
	|-List<ValueTuple<int, object>>.get_Capacity
	|
	|-RVA: 0x2A61FC8 Offset: 0x2A61FC8 VA: 0x2A61FC8
	|-List<ValueTuple<object, ValueTuple<object, int>>>.get_Capacity
	|
	|-RVA: 0x2A65548 Offset: 0x2A65548 VA: 0x2A65548
	|-List<RangePositionInfo>.get_Capacity
	|
	|-RVA: 0x28C2F30 Offset: 0x28C2F30 VA: 0x28C2F30
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.get_Capacity
	|
	|-RVA: 0x28C608C Offset: 0x28C608C VA: 0x28C608C
	|-List<TexturePacker.SpriteData>.get_Capacity
	|
	|-RVA: 0x28C9648 Offset: 0x28C9648 VA: 0x28C9648
	|-List<Settings.NotificationProfile>.get_Capacity
	|
	|-RVA: 0x28CCC94 Offset: 0x28CCC94 VA: 0x28CCC94
	|-List<AnimatorClipInfo>.get_Capacity
	|
	|-RVA: 0x28CFD14 Offset: 0x28CFD14 VA: 0x28CFD14
	|-List<BeforeRenderHelper.OrderBlock>.get_Capacity
	|
	|-RVA: 0x28D2E50 Offset: 0x28D2E50 VA: 0x28D2E50
	|-List<Color32>.get_Capacity
	|
	|-RVA: 0x28D5ED0 Offset: 0x28D5ED0 VA: 0x28D5ED0
	|-List<Color>.get_Capacity
	|
	|-RVA: 0x28D9120 Offset: 0x28D9120 VA: 0x28D9120
	|-List<RaycastResult>.get_Capacity
	|
	|-RVA: 0x28DC748 Offset: 0x28DC748 VA: 0x28DC748
	|-List<RenderGraphMutableResource>.get_Capacity
	|
	|-RVA: 0x2934C38 Offset: 0x2934C38 VA: 0x2934C38
	|-List<RenderGraphResource>.get_Capacity
	|
	|-RVA: 0x2937CCC Offset: 0x2937CCC VA: 0x2937CCC
	|-List<ContourVertex>.get_Capacity
	|
	|-RVA: 0x293B260 Offset: 0x293B260 VA: 0x293B260
	|-List<ShadowUtility.Edge>.get_Capacity
	|
	|-RVA: 0x293E7D0 Offset: 0x293E7D0 VA: 0x293E7D0
	|-List<GradientAlphaKey>.get_Capacity
	|
	|-RVA: 0x294192C Offset: 0x294192C VA: 0x294192C
	|-List<GradientColorKey>.get_Capacity
	|
	|-RVA: 0x2944EC0 Offset: 0x2944EC0 VA: 0x2944EC0
	|-List<Matrix4x4>.get_Capacity
	|
	|-RVA: 0x2948460 Offset: 0x2948460 VA: 0x2948460
	|-List<Playable>.get_Capacity
	|
	|-RVA: 0x294B5B4 Offset: 0x294B5B4 VA: 0x294B5B4
	|-List<PlayableBinding>.get_Capacity
	|
	|-RVA: 0x294E950 Offset: 0x294E950 VA: 0x294E950
	|-List<Quaternion>.get_Capacity
	|
	|-RVA: 0x2978384 Offset: 0x2978384 VA: 0x2978384
	|-List<RaycastHit2D>.get_Capacity
	|
	|-RVA: 0x297B93C Offset: 0x297B93C VA: 0x297B93C
	|-List<ShaderTagId>.get_Capacity
	|
	|-RVA: 0x297E9CC Offset: 0x297E9CC VA: 0x297E9CC
	|-List<GlyphRect>.get_Capacity
	|
	|-RVA: 0x2981B2C Offset: 0x2981B2C VA: 0x2981B2C
	|-List<AnimationOutputWeightProcessor.WeightInfo>.get_Capacity
	|
	|-RVA: 0x2985104 Offset: 0x2985104 VA: 0x2985104
	|-List<IntervalTreeNode>.get_Capacity
	|
	|-RVA: 0x2988698 Offset: 0x2988698 VA: 0x2988698
	|-List<IntervalTree.Entry<object>>.get_Capacity
	|
	|-RVA: 0x298BC2C Offset: 0x298BC2C VA: 0x298BC2C
	|-List<TimeNotificationBehaviour.NotificationEntry>.get_Capacity
	|
	|-RVA: 0x298F19C Offset: 0x298F19C VA: 0x298F19C
	|-List<UICharInfo>.get_Capacity
	|
	|-RVA: 0x2992404 Offset: 0x2992404 VA: 0x2992404
	|-List<UILineInfo>.get_Capacity
	|
	|-RVA: 0x2631FF0 Offset: 0x2631FF0 VA: 0x2631FF0
	|-List<UIVertex>.get_Capacity
	|
	|-RVA: 0x263562C Offset: 0x263562C VA: 0x263562C
	|-List<UnitySynchronizationContext.WorkRequest>.get_Capacity
	|
	|-RVA: 0x2638B9C Offset: 0x2638B9C VA: 0x2638B9C
	|-List<Vector2>.get_Capacity
	|
	|-RVA: 0x263BCD4 Offset: 0x263BCD4 VA: 0x263BCD4
	|-List<Vector3>.get_Capacity
	|
	|-RVA: 0x263EF2C Offset: 0x263EF2C VA: 0x263EF2C
	|-List<Vector4>.get_Capacity
	|
	|-RVA: 0x264217C Offset: 0x264217C VA: 0x264217C
	|-List<paragraph>.get_Capacity
	*/

	// RVA: -1 Offset: -1
	public void set_Capacity(int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E611E8 Offset: 0x1E611E8 VA: 0x1E611E8
	|-List<BidStackData>.set_Capacity
	|
	|-RVA: 0x1E64764 Offset: 0x1E64764 VA: 0x1E64764
	|-List<ButtonInfo>.set_Capacity
	|
	|-RVA: 0x1E678C0 Offset: 0x1E678C0 VA: 0x1E678C0
	|-List<CandleChartData.CandleValue>.set_Capacity
	|
	|-RVA: 0x1E6AE2C Offset: 0x1E6AE2C VA: 0x1E6AE2C
	|-List<DoubleVector2>.set_Capacity
	|
	|-RVA: 0x1E6DF68 Offset: 0x1E6DF68 VA: 0x1E6DF68
	|-List<DoubleVector3>.set_Capacity
	|
	|-RVA: 0x29D335C Offset: 0x29D335C VA: 0x29D335C
	|-List<MixedSeriesGenericValue>.set_Capacity
	|
	|-RVA: 0x29D6978 Offset: 0x29D6978 VA: 0x29D6978
	|-List<ChosenLeague.ClubValue>.set_Capacity
	|
	|-RVA: 0x29D99F8 Offset: 0x29D99F8 VA: 0x29D99F8
	|-List<CameraState.CustomBlendable>.set_Capacity
	|
	|-RVA: 0x29DCB34 Offset: 0x29DCB34 VA: 0x29DCB34
	|-List<CinemachineClearShot.Pair>.set_Capacity
	|
	|-RVA: 0x29DFBA8 Offset: 0x29DFBA8 VA: 0x29DFBA8
	|-List<CinemachineStateDrivenCamera.HashPair>.set_Capacity
	|
	|-RVA: 0x29E2C20 Offset: 0x29E2C20 VA: 0x29E2C20
	|-List<CupTeamsInfo>.set_Capacity
	|
	|-RVA: 0x29E5EA4 Offset: 0x29E5EA4 VA: 0x29E5EA4
	|-List<GifImageDesc>.set_Capacity
	|
	|-RVA: 0x29E9414 Offset: 0x29E9414 VA: 0x29E9414
	|-List<LeagueWeekNumInfo>.set_Capacity
	|
	|-RVA: 0x29EC4A8 Offset: 0x29EC4A8 VA: 0x29EC4A8
	|-List<JsonPosition>.set_Capacity
	|
	|-RVA: 0x29B64D4 Offset: 0x29B64D4 VA: 0x29B64D4
	|-List<StructMultiKey<object, object>>.set_Capacity
	|
	|-RVA: 0x29B9630 Offset: 0x29B9630 VA: 0x29B9630
	|-List<BIHNode>.set_Capacity
	|
	|-RVA: 0x29BCBC4 Offset: 0x29BCBC4 VA: 0x29BCBC4
	|-List<DFNode>.set_Capacity
	|
	|-RVA: 0x29C0158 Offset: 0x29C0158 VA: 0x29C0158
	|-List<HalfEdgeMesh.Face>.set_Capacity
	|
	|-RVA: 0x29C31EC Offset: 0x29C31EC VA: 0x29C31EC
	|-List<HalfEdgeMesh.HalfEdge>.set_Capacity
	|
	|-RVA: 0x29C6780 Offset: 0x29C6780 VA: 0x29C6780
	|-List<HalfEdgeMesh.Vertex>.set_Capacity
	|
	|-RVA: 0x2AC46A4 Offset: 0x2AC46A4 VA: 0x2AC46A4
	|-List<ObiColliderHandle>.set_Capacity
	|-List<object>.set_Capacity
	|-List<Timer>.set_Capacity
	|
	|-RVA: 0x29C9D00 Offset: 0x29C9D00 VA: 0x29C9D00
	|-List<StructuralConstraint>.set_Capacity
	|
	|-RVA: 0x29CCE54 Offset: 0x29CCE54 VA: 0x29CCE54
	|-List<PlayerConcernDebug.ClubConcernCount>.set_Capacity
	|
	|-RVA: 0x29D0200 Offset: 0x29D0200 VA: 0x29D0200
	|-List<SQLiteConnection.IndexedColumn>.set_Capacity
	|
	|-RVA: 0x29F0A1C Offset: 0x29F0A1C VA: 0x29F0A1C
	|-List<bool>.set_Capacity
	|
	|-RVA: 0x29F3AD8 Offset: 0x29F3AD8 VA: 0x29F3AD8
	|-List<byte>.set_Capacity
	|
	|-RVA: 0x29F6B6C Offset: 0x29F6B6C VA: 0x29F6B6C
	|-List<char>.set_Capacity
	|
	|-RVA: 0x29F9BEC Offset: 0x29F9BEC VA: 0x29F9BEC
	|-List<DictionaryEntry>.set_Capacity
	|
	|-RVA: 0x29FCD34 Offset: 0x29FCD34 VA: 0x29FCD34
	|-List<KeyValuePair<DateTime, object>>.set_Capacity
	|
	|-RVA: 0x29FFE7C Offset: 0x29FFE7C VA: 0x29FFE7C
	|-List<KeyValuePair<short, object>>.set_Capacity
	|
	|-RVA: 0x2A02FB8 Offset: 0x2A02FB8 VA: 0x2A02FB8
	|-List<KeyValuePair<int, byte>>.set_Capacity
	|
	|-RVA: 0x2A06038 Offset: 0x2A06038 VA: 0x2A06038
	|-List<KeyValuePair<int, DateTime>>.set_Capacity
	|
	|-RVA: 0x2A09174 Offset: 0x2A09174 VA: 0x2A09174
	|-List<KeyValuePair<int, short>>.set_Capacity
	|
	|-RVA: 0x2951B9C Offset: 0x2951B9C VA: 0x2951B9C
	|-List<KeyValuePair<int, int>>.set_Capacity
	|
	|-RVA: 0x2954C1C Offset: 0x2954C1C VA: 0x2954C1C
	|-List<KeyValuePair<int, object>>.set_Capacity
	|
	|-RVA: 0x2957D58 Offset: 0x2957D58 VA: 0x2957D58
	|-List<KeyValuePair<int, float>>.set_Capacity
	|
	|-RVA: 0x295ADD8 Offset: 0x295ADD8 VA: 0x295ADD8
	|-List<KeyValuePair<object, object>>.set_Capacity
	|
	|-RVA: 0x295DF20 Offset: 0x295DF20 VA: 0x295DF20
	|-List<KeyValuePair<object, float>>.set_Capacity
	|
	|-RVA: 0x296105C Offset: 0x296105C VA: 0x296105C
	|-List<KeyValuePair<float, int>>.set_Capacity
	|
	|-RVA: 0x29640D0 Offset: 0x29640D0 VA: 0x29640D0
	|-List<DateTime>.set_Capacity
	|
	|-RVA: 0x2967150 Offset: 0x2967150 VA: 0x2967150
	|-List<DateTimeOffset>.set_Capacity
	|
	|-RVA: 0x296A298 Offset: 0x296A298 VA: 0x296A298
	|-List<Decimal>.set_Capacity
	|
	|-RVA: 0x2AAC12C Offset: 0x2AAC12C VA: 0x2AAC12C
	|-List<double>.set_Capacity
	|
	|-RVA: 0x2AAF1DC Offset: 0x2AAF1DC VA: 0x2AAF1DC
	|-List<ZipGenericExtraField>.set_Capacity
	|
	|-RVA: 0x2AB2318 Offset: 0x2AB2318 VA: 0x2AB2318
	|-List<short>.set_Capacity
	|
	|-RVA: 0x2AB538C Offset: 0x2AB538C VA: 0x2AB538C
	|-List<int>.set_Capacity
	|
	|-RVA: 0x2AB8400 Offset: 0x2AB8400 VA: 0x2AB8400
	|-List<Int32Enum>.set_Capacity
	|
	|-RVA: 0x2ABB474 Offset: 0x2ABB474 VA: 0x2ABB474
	|-List<long>.set_Capacity
	|
	|-RVA: 0x2ABE4E8 Offset: 0x2ABE4E8 VA: 0x2ABE4E8
	|-List<IntPtr>.set_Capacity
	|
	|-RVA: 0x2AC1568 Offset: 0x2AC1568 VA: 0x2AC1568
	|-List<InterpretedFrameInfo>.set_Capacity
	|
	|-RVA: 0x2A4CB78 Offset: 0x2A4CB78 VA: 0x2A4CB78
	|-List<sbyte>.set_Capacity
	|
	|-RVA: 0x2A4FC08 Offset: 0x2A4FC08 VA: 0x2A4FC08
	|-List<float>.set_Capacity
	|
	|-RVA: 0x2A52CAC Offset: 0x2A52CAC VA: 0x2A52CAC
	|-List<TimeSpan>.set_Capacity
	|
	|-RVA: 0x2A55D20 Offset: 0x2A55D20 VA: 0x2A55D20
	|-List<ushort>.set_Capacity
	|
	|-RVA: 0x2A58D94 Offset: 0x2A58D94 VA: 0x2A58D94
	|-List<uint>.set_Capacity
	|
	|-RVA: 0x2A5BE08 Offset: 0x2A5BE08 VA: 0x2A5BE08
	|-List<ulong>.set_Capacity
	|
	|-RVA: 0x2A5EE88 Offset: 0x2A5EE88 VA: 0x2A5EE88
	|-List<ValueTuple<int, object>>.set_Capacity
	|
	|-RVA: 0x2A61FE4 Offset: 0x2A61FE4 VA: 0x2A61FE4
	|-List<ValueTuple<object, ValueTuple<object, int>>>.set_Capacity
	|
	|-RVA: 0x2A65564 Offset: 0x2A65564 VA: 0x2A65564
	|-List<RangePositionInfo>.set_Capacity
	|
	|-RVA: 0x28C2F4C Offset: 0x28C2F4C VA: 0x28C2F4C
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.set_Capacity
	|
	|-RVA: 0x28C60A8 Offset: 0x28C60A8 VA: 0x28C60A8
	|-List<TexturePacker.SpriteData>.set_Capacity
	|
	|-RVA: 0x28C9664 Offset: 0x28C9664 VA: 0x28C9664
	|-List<Settings.NotificationProfile>.set_Capacity
	|
	|-RVA: 0x28CCCB0 Offset: 0x28CCCB0 VA: 0x28CCCB0
	|-List<AnimatorClipInfo>.set_Capacity
	|
	|-RVA: 0x28CFD30 Offset: 0x28CFD30 VA: 0x28CFD30
	|-List<BeforeRenderHelper.OrderBlock>.set_Capacity
	|
	|-RVA: 0x28D2E6C Offset: 0x28D2E6C VA: 0x28D2E6C
	|-List<Color32>.set_Capacity
	|
	|-RVA: 0x28D5EEC Offset: 0x28D5EEC VA: 0x28D5EEC
	|-List<Color>.set_Capacity
	|
	|-RVA: 0x28D913C Offset: 0x28D913C VA: 0x28D913C
	|-List<RaycastResult>.set_Capacity
	|
	|-RVA: 0x28DC764 Offset: 0x28DC764 VA: 0x28DC764
	|-List<RenderGraphMutableResource>.set_Capacity
	|
	|-RVA: 0x2934C54 Offset: 0x2934C54 VA: 0x2934C54
	|-List<RenderGraphResource>.set_Capacity
	|
	|-RVA: 0x2937CE8 Offset: 0x2937CE8 VA: 0x2937CE8
	|-List<ContourVertex>.set_Capacity
	|
	|-RVA: 0x293B27C Offset: 0x293B27C VA: 0x293B27C
	|-List<ShadowUtility.Edge>.set_Capacity
	|
	|-RVA: 0x293E7EC Offset: 0x293E7EC VA: 0x293E7EC
	|-List<GradientAlphaKey>.set_Capacity
	|
	|-RVA: 0x2941948 Offset: 0x2941948 VA: 0x2941948
	|-List<GradientColorKey>.set_Capacity
	|
	|-RVA: 0x2944EDC Offset: 0x2944EDC VA: 0x2944EDC
	|-List<Matrix4x4>.set_Capacity
	|
	|-RVA: 0x294847C Offset: 0x294847C VA: 0x294847C
	|-List<Playable>.set_Capacity
	|
	|-RVA: 0x294B5D0 Offset: 0x294B5D0 VA: 0x294B5D0
	|-List<PlayableBinding>.set_Capacity
	|
	|-RVA: 0x294E96C Offset: 0x294E96C VA: 0x294E96C
	|-List<Quaternion>.set_Capacity
	|
	|-RVA: 0x29783A0 Offset: 0x29783A0 VA: 0x29783A0
	|-List<RaycastHit2D>.set_Capacity
	|
	|-RVA: 0x297B958 Offset: 0x297B958 VA: 0x297B958
	|-List<ShaderTagId>.set_Capacity
	|
	|-RVA: 0x297E9E8 Offset: 0x297E9E8 VA: 0x297E9E8
	|-List<GlyphRect>.set_Capacity
	|
	|-RVA: 0x2981B48 Offset: 0x2981B48 VA: 0x2981B48
	|-List<AnimationOutputWeightProcessor.WeightInfo>.set_Capacity
	|
	|-RVA: 0x2985120 Offset: 0x2985120 VA: 0x2985120
	|-List<IntervalTreeNode>.set_Capacity
	|
	|-RVA: 0x29886B4 Offset: 0x29886B4 VA: 0x29886B4
	|-List<IntervalTree.Entry<object>>.set_Capacity
	|
	|-RVA: 0x298BC48 Offset: 0x298BC48 VA: 0x298BC48
	|-List<TimeNotificationBehaviour.NotificationEntry>.set_Capacity
	|
	|-RVA: 0x298F1B8 Offset: 0x298F1B8 VA: 0x298F1B8
	|-List<UICharInfo>.set_Capacity
	|
	|-RVA: 0x2992420 Offset: 0x2992420 VA: 0x2992420
	|-List<UILineInfo>.set_Capacity
	|
	|-RVA: 0x263200C Offset: 0x263200C VA: 0x263200C
	|-List<UIVertex>.set_Capacity
	|
	|-RVA: 0x2635648 Offset: 0x2635648 VA: 0x2635648
	|-List<UnitySynchronizationContext.WorkRequest>.set_Capacity
	|
	|-RVA: 0x2638BB8 Offset: 0x2638BB8 VA: 0x2638BB8
	|-List<Vector2>.set_Capacity
	|
	|-RVA: 0x263BCF0 Offset: 0x263BCF0 VA: 0x263BCF0
	|-List<Vector3>.set_Capacity
	|
	|-RVA: 0x263EF48 Offset: 0x263EF48 VA: 0x263EF48
	|-List<Vector4>.set_Capacity
	|
	|-RVA: 0x2642198 Offset: 0x2642198 VA: 0x2642198
	|-List<paragraph>.set_Capacity
	*/

	// RVA: -1 Offset: -1 Slot: 33
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2AC47F4 Offset: 0x2AC47F4 VA: 0x2AC47F4
	|-List<Assist>.get_Count
	|-List<AwardsContainer>.get_Count
	|-List<BalanceSheet>.get_Count
	|-List<BillboardText>.get_Count
	|-List<CareerEntry>.get_Count
	|-List<ChallengeCompleted>.get_Count
	|-List<ChallengeData>.get_Count
	|-List<IAxisGenerator>.get_Count
	|-List<BaseSlider>.get_Count
	|-List<CanvasLines.LineSegement>.get_Count
	|-List<ChartItemEffect>.get_Count
	|-List<DoubleVector4>.get_Count
	|-List<ChosenLeague>.get_Count
	|-List<CinemachineBrain.BrainFrame>.get_Count
	|-List<CinemachineBrain>.get_Count
	|-List<CinemachineExtension>.get_Count
	|-List<CinemachineImpulseManager.ImpulseEvent>.get_Count
	|-List<CinemachineStoryboard.CanvasInfo>.get_Count
	|-List<CinemachineVirtualCameraBase>.get_Count
	|-List<CinemachineVolumeSettings.VcamExtraState>.get_Count
	|-List<Club.PlayedFixtureDetails>.get_Count
	|-List<ClubObjectivesData>.get_Count
	|-List<ClubRating>.get_Count
	|-List<ClubScheduleInfo>.get_Count
	|-List<CompClubObjective>.get_Count
	|-List<ConcernsQueueJob>.get_Count
	|-List<ContinentalComp>.get_Count
	|-List<ContinentalCompAssocInfo>.get_Count
	|-List<ContinentalRound>.get_Count
	|-List<Cup.CupBallNumberInfo>.get_Count
	|-List<Cup>.get_Count
	|-List<CupGroup>.get_Count
	|-List<DebugConfidenceData>.get_Count
	|-List<ES2AutoSave>.get_Count
	|-List<ES2AutoSaveComponentInfo>.get_Count
	|-List<ES2AutoSaveVariableInfo>.get_Count
	|-List<ES2SpreadsheetRow>.get_Count
	|-List<FacilityLevel>.get_Count
	|-List<FacilityUnlock>.get_Count
	|-List<FinancialObjective>.get_Count
	|-List<IUserInfo>.get_Count
	|-List<FirstFixtureDetails>.get_Count
	|-List<Fixture>.get_Count
	|-List<FixtureSet>.get_Count
	|-List<GameEvent>.get_Count
	|-List<Goal>.get_Count
	|-List<NativeAppIdentifier>.get_Count
	|-List<PlayGamesScore>.get_Count
	|-List<GrowthObjective>.get_Count
	|-List<Injury>.get_Count
	|-List<LeagueData>.get_Count
	|-List<LiveScoresOutput>.get_Count
	|-List<LiveTableOutput>.get_Count
	|-List<LoanBid>.get_Count
	|-List<MainChallenge>.get_Count
	|-List<ManagedAttributes>.get_Count
	|-List<ManagedRating>.get_Count
	|-List<Manager>.get_Count
	|-List<ManagerTrait>.get_Count
	|-List<MatchAudio.cMatchSound>.get_Count
	|-List<MatchBillboardController.BillboardAdvert>.get_Count
	|-List<Message>.get_Count
	|-List<MessageResponse>.get_Count
	|-List<MessageResponseRow>.get_Count
	|-List<MessageTemplate>.get_Count
	|-List<AggregateType>.get_Count
	|-List<CType>.get_Count
	|-List<CandidateFunctionMember>.get_Count
	|-List<Expr>.get_Count
	|-List<TypeParameterType>.get_Count
	|-List<UdConvInfo>.get_Count
	|-List<NewsFeedController.InfoData>.get_Count
	|-List<IXmlNode>.get_Count
	|-List<JsonWriter.State[]>.get_Count
	|-List<JToken>.get_Count
	|-List<JsonProperty>.get_Count
	|-List<NextFixtureInfo>.get_Count
	|-List<IColliderWorldImpl>.get_Count
	|-List<ObiActor>.get_Count
	|-List<ObiAerodynamicConstraintsBatch>.get_Count
	|-List<ObiBendConstraintsBatch>.get_Count
	|-List<ObiColliderHandle>.get_Count
	|-List<ObiCollisionMaterialHandle>.get_Count
	|-List<ObiDistanceConstraintsBatch>.get_Count
	|-List<ObiParticleGroup>.get_Count
	|-List<ObiRigidbodyHandle>.get_Count
	|-List<ObiStitcher.Stitch>.get_Count
	|-List<ObiTetherConstraintsBatch>.get_Count
	|-List<ObiTriangleSkinMap.SlaveVertex>.get_Count
	|-List<ObiVolumeConstraintsBatch>.get_Count
	|-List<OptionalChallenge>.get_Count
	|-List<PendingTransfer>.get_Count
	|-List<PlayerAttributes>.get_Count
	|-List<PlayerAwardContainer>.get_Count
	|-List<PlayerForBestTeam>.get_Count
	|-List<PlayerMessage>.get_Count
	|-List<PlayerPromise>.get_Count
	|-List<PlayerRatingHistory>.get_Count
	|-List<Playlist.Song>.get_Count
	|-List<PromiseResponseOption>.get_Count
	|-List<PromoAdvert>.get_Count
	|-List<PromotionLog>.get_Count
	|-List<QuestionDetails>.get_Count
	|-List<RandEvReaction>.get_Count
	|-List<RatingBanding>.get_Count
	|-List<Reporter.Log>.get_Count
	|-List<Reporter.Sample>.get_Count
	|-List<InteractionTrigger>.get_Count
	|-List<BaseTableQuery.Ordering>.get_Count
	|-List<SQLiteCommand.Binding>.get_Count
	|-List<SQLiteConnection.ColumnInfo>.get_Count
	|-List<ScheduledMessage>.get_Count
	|-List<ScoutSearch>.get_Count
	|-List<ScoutSearchPlayer>.get_Count
	|-List<SeController.pitchDebugPoint>.get_Count
	|-List<SeasonHistory>.get_Count
	|-List<SeasonLog>.get_Count
	|-List<JSONNode>.get_Count
	|-List<Sponsor>.get_Count
	|-List<Sub>.get_Count
	|-List<SupportMessage>.get_Count
	|-List<Action>.get_Count
	|-List<AggregateException>.get_Count
	|-List<Attribute>.get_Count
	|-List<byte[]>.get_Count
	|-List<Dictionary<string, object>>.get_Count
	|-List<HashSet<int>>.get_Count
	|-List<List<CinemachineVirtualCameraBase>>.get_Count
	|-List<List<short>>.get_Count
	|-List<List<Vector2>>.get_Count
	|-List<DataColumn>.get_Count
	|-List<DataRelation>.get_Count
	|-List<DataRow>.get_Count
	|-List<DataTable>.get_Count
	|-List<DataViewListener>.get_Count
	|-List<Index>.get_Count
	|-List<Exception>.get_Count
	|-List<ZipArchiveEntry>.get_Count
	|-List<Directory.SearchData>.get_Count
	|-List<short[]>.get_Count
	|-List<int[]>.get_Count
	|-List<Instruction>.get_Count
	|-List<LabelScopeInfo>.get_Count
	|-List<IGrouping<short, CareerEntry>>.get_Count
	|-List<LocalDataStore>.get_Count
	|-List<NameValueHeaderValue>.get_Count
	|-List<ProductInfoHeaderValue>.get_Count
	|-List<IPAddress>.get_Count
	|-List<object>.get_Count
	|-List<MemberInfo>.get_Count
	|-List<MethodBase>.get_Count
	|-List<MethodInfo>.get_Count
	|-List<PropertyInfo>.get_Count
	|-List<ExceptionDispatchInfo>.get_Count
	|-List<IContextProperty>.get_Count
	|-List<SerializationFieldInfo>.get_Count
	|-List<Claim>.get_Count
	|-List<X509CertificateImpl>.get_Count
	|-List<string>.get_Count
	|-List<string[]>.get_Count
	|-List<RegexCharClass.SingleRange>.get_Count
	|-List<RegexNode>.get_Count
	|-List<StringBuilder>.get_Count
	|-List<Thread>.get_Count
	|-List<Timer>.get_Count
	|-List<TimeZoneInfo.AdjustmentRule>.get_Count
	|-List<TimeZoneInfo>.get_Count
	|-List<Type>.get_Count
	|-List<TypeSpec>.get_Count
	|-List<WeakReference>.get_Count
	|-List<XmlSchema>.get_Count
	|-List<XmlSchemaElement>.get_Count
	|-List<XmlSchemaObject>.get_Count
	|-List<XPathNavigator>.get_Count
	|-List<XmlEventCache.XmlEvent[]>.get_Count
	|-List<XmlNode>.get_Count
	|-List<XmlQualifiedName>.get_Count
	|-List<KerningPair>.get_Count
	|-List<TMP_Character>.get_Count
	|-List<TMP_Dropdown.DropdownItem>.get_Count
	|-List<TMP_Dropdown.OptionData>.get_Count
	|-List<TMP_FontAsset>.get_Count
	|-List<TMP_Glyph>.get_Count
	|-List<TMP_GlyphPairAdjustmentRecord>.get_Count
	|-List<TMP_MaterialManager.FallbackMaterial>.get_Count
	|-List<TMP_MaterialManager.MaskingMaterial>.get_Count
	|-List<TMP_Sprite>.get_Count
	|-List<TMP_SpriteAsset>.get_Count
	|-List<TMP_SpriteCharacter>.get_Count
	|-List<TMP_SpriteGlyph>.get_Count
	|-List<TMP_Style>.get_Count
	|-List<TMP_Text>.get_Count
	|-List<TacticsPlayer>.get_Count
	|-List<TasklistTask>.get_Count
	|-List<TextStringDictionary>.get_Count
	|-List<TrainingPlayerChanges>.get_Count
	|-List<Transfer>.get_Count
	|-List<TransferBid>.get_Count
	|-List<TransferWindow>.get_Count
	|-List<Trophy>.get_Count
	|-List<Turn>.get_Count
	|-List<TutorialStep>.get_Count
	|-List<JSONNode>.get_Count
	|-List<ReceivedNotification>.get_Count
	|-List<ScheduledNotification>.get_Count
	|-List<AndroidJavaObject>.get_Count
	|-List<AnimationClip>.get_Count
	|-List<AnimationCurve>.get_Count
	|-List<Animator>.get_Count
	|-List<Camera>.get_Count
	|-List<Canvas>.get_Count
	|-List<CanvasGroup>.get_Count
	|-List<Collider>.get_Count
	|-List<Component>.get_Count
	|-List<Coroutine>.get_Count
	|-List<BaseInputModule>.get_Count
	|-List<BaseRaycaster>.get_Count
	|-List<EventSystem>.get_Count
	|-List<EventTrigger.Entry>.get_Count
	|-List<IEventSystemHandler>.get_Count
	|-List<PointerInputModule.ButtonState>.get_Count
	|-List<BaseInvokableCall>.get_Count
	|-List<UnityEvent>.get_Count
	|-List<RenderGraph.RenderPass>.get_Count
	|-List<Light2D>.get_Count
	|-List<ShadowCaster2D>.get_Count
	|-List<ShadowCasterGroup2D>.get_Count
	|-List<GUILayoutEntry>.get_Count
	|-List<GameObject>.get_Count
	|-List<ISubsystem>.get_Count
	|-List<KeyCode[]>.get_Count
	|-List<Material>.get_Count
	|-List<Mesh>.get_Count
	|-List<MeshFilter>.get_Count
	|-List<Object>.get_Count
	|-List<GooglePurchase>.get_Count
	|-List<Product>.get_Count
	|-List<RectTransform>.get_Count
	|-List<DebugUIHandlerIndirectToggle>.get_Count
	|-List<DebugUIHandlerPanel>.get_Count
	|-List<DebugUIHandlerWidget>.get_Count
	|-List<ScriptableRenderPass>.get_Count
	|-List<ScriptableRendererFeature>.get_Count
	|-List<Volume>.get_Count
	|-List<VolumeComponent>.get_Count
	|-List<ScriptableObject>.get_Count
	|-List<Sprite>.get_Count
	|-List<Glyph>.get_Count
	|-List<Texture2D>.get_Count
	|-List<AnimationTrack>.get_Count
	|-List<IMarker>.get_Count
	|-List<ITimelineEvaluateCallback>.get_Count
	|-List<RuntimeElement>.get_Count
	|-List<SignalAsset>.get_Count
	|-List<TimelineClip>.get_Count
	|-List<TrackAsset>.get_Count
	|-List<Transform>.get_Count
	|-List<Dropdown.DropdownItem>.get_Count
	|-List<Dropdown.OptionData>.get_Count
	|-List<Graphic>.get_Count
	|-List<ICanvasElement>.get_Count
	|-List<IMaterialModifier>.get_Count
	|-List<Image>.get_Count
	|-List<Mask>.get_Count
	|-List<RectMask2D>.get_Count
	|-List<StencilMaterial.MatEntry>.get_Count
	|-List<Text>.get_Count
	|-List<Toggle>.get_Count
	|-List<XRDisplaySubsystem>.get_Count
	|-List<cAccelTime>.get_Count
	|-List<cChargeRule>.get_Count
	|-List<cCurveSection>.get_Count
	|-List<cDecisionLine>.get_Count
	|-List<cDistanceCircleData>.get_Count
	|-List<cDomination>.get_Count
	|-List<cEvent>.get_Count
	|-List<cInjInfo>.get_Count
	|-List<cInjuryData>.get_Count
	|-List<cInterceptor>.get_Count
	|-List<cMatch.GradientColour>.get_Count
	|-List<cMatchSection>.get_Count
	|-List<cNearest>.get_Count
	|-List<cNewComm>.get_Count
	|-List<cPerson>.get_Count
	|-List<cPlayer.FormationMarking>.get_Count
	|-List<cPlayer.cOpponent>.get_Count
	|-List<cPlayer>.get_Count
	|-List<cPlayerAnimation>.get_Count
	|-List<cPlayerState>.get_Count
	|-List<cRotSection>.get_Count
	|-List<cRun>.get_Count
	|-List<cRunSection>.get_Count
	|-List<cScoreArrayData>.get_Count
	|-List<cScorerInfo>.get_Count
	|-List<cSpaceBallResult>.get_Count
	|-List<cState>.get_Count
	|-List<cStoppage>.get_Count
	|-List<cSubStats>.get_Count
	|-List<cTactics>.get_Count
	|-List<p3d>.get_Count
	|-List<v2d>.get_Count
	|-List<v3d>.get_Count
	|
	|-RVA: 0x1E61338 Offset: 0x1E61338 VA: 0x1E61338
	|-List<BidStackData>.get_Count
	|
	|-RVA: 0x1E648B4 Offset: 0x1E648B4 VA: 0x1E648B4
	|-List<ButtonInfo>.get_Count
	|
	|-RVA: 0x2AB8550 Offset: 0x2AB8550 VA: 0x2AB8550
	|-List<ChallengeOptional>.get_Count
	|-List<ClubConfidenceConstants.ConfidenceHighlight>.get_Count
	|-List<ClubObjectiveSubType>.get_Count
	|-List<InboxScreen.BarType>.get_Count
	|-List<MessageID>.get_Count
	|-List<Int32Enum>.get_Count
	|-List<RegexOptions>.get_Count
	|-List<Tactics.PlayerRoles>.get_Count
	|-List<TacticsController.TacticsInstructionRole>.get_Count
	|-List<Training.TrainingSession>.get_Count
	|-List<cPlayer.Foot>.get_Count
	|-List<ePlayerSquadStatus>.get_Count
	|
	|-RVA: 0x1E67A10 Offset: 0x1E67A10 VA: 0x1E67A10
	|-List<CandleChartData.CandleValue>.get_Count
	|
	|-RVA: 0x1E6AF7C Offset: 0x1E6AF7C VA: 0x1E6AF7C
	|-List<DoubleVector2>.get_Count
	|
	|-RVA: 0x1E6E0B8 Offset: 0x1E6E0B8 VA: 0x1E6E0B8
	|-List<DoubleVector3>.get_Count
	|
	|-RVA: 0x29D34AC Offset: 0x29D34AC VA: 0x29D34AC
	|-List<MixedSeriesGenericValue>.get_Count
	|
	|-RVA: 0x29D6AC8 Offset: 0x29D6AC8 VA: 0x29D6AC8
	|-List<ChosenLeague.ClubValue>.get_Count
	|
	|-RVA: 0x29D9B48 Offset: 0x29D9B48 VA: 0x29D9B48
	|-List<CameraState.CustomBlendable>.get_Count
	|
	|-RVA: 0x29DCC84 Offset: 0x29DCC84 VA: 0x29DCC84
	|-List<CinemachineClearShot.Pair>.get_Count
	|
	|-RVA: 0x29DFCF8 Offset: 0x29DFCF8 VA: 0x29DFCF8
	|-List<CinemachineStateDrivenCamera.HashPair>.get_Count
	|
	|-RVA: 0x29E2D70 Offset: 0x29E2D70 VA: 0x29E2D70
	|-List<CupTeamsInfo>.get_Count
	|
	|-RVA: 0x29E5FF4 Offset: 0x29E5FF4 VA: 0x29E5FF4
	|-List<GifImageDesc>.get_Count
	|
	|-RVA: 0x29E9564 Offset: 0x29E9564 VA: 0x29E9564
	|-List<LeagueWeekNumInfo>.get_Count
	|
	|-RVA: 0x29EC5F8 Offset: 0x29EC5F8 VA: 0x29EC5F8
	|-List<JsonPosition>.get_Count
	|
	|-RVA: 0x29B6624 Offset: 0x29B6624 VA: 0x29B6624
	|-List<StructMultiKey<object, object>>.get_Count
	|
	|-RVA: 0x29B9780 Offset: 0x29B9780 VA: 0x29B9780
	|-List<BIHNode>.get_Count
	|
	|-RVA: 0x29BCD14 Offset: 0x29BCD14 VA: 0x29BCD14
	|-List<DFNode>.get_Count
	|
	|-RVA: 0x29C02A8 Offset: 0x29C02A8 VA: 0x29C02A8
	|-List<HalfEdgeMesh.Face>.get_Count
	|
	|-RVA: 0x29C333C Offset: 0x29C333C VA: 0x29C333C
	|-List<HalfEdgeMesh.HalfEdge>.get_Count
	|
	|-RVA: 0x29C68D0 Offset: 0x29C68D0 VA: 0x29C68D0
	|-List<HalfEdgeMesh.Vertex>.get_Count
	|
	|-RVA: 0x29C9E50 Offset: 0x29C9E50 VA: 0x29C9E50
	|-List<StructuralConstraint>.get_Count
	|
	|-RVA: 0x29CCFA4 Offset: 0x29CCFA4 VA: 0x29CCFA4
	|-List<PlayerConcernDebug.ClubConcernCount>.get_Count
	|
	|-RVA: 0x29D0350 Offset: 0x29D0350 VA: 0x29D0350
	|-List<SQLiteConnection.IndexedColumn>.get_Count
	|
	|-RVA: 0x29F0B6C Offset: 0x29F0B6C VA: 0x29F0B6C
	|-List<bool>.get_Count
	|
	|-RVA: 0x29F3C28 Offset: 0x29F3C28 VA: 0x29F3C28
	|-List<byte>.get_Count
	|
	|-RVA: 0x29F6CBC Offset: 0x29F6CBC VA: 0x29F6CBC
	|-List<char>.get_Count
	|
	|-RVA: 0x29F9D3C Offset: 0x29F9D3C VA: 0x29F9D3C
	|-List<DictionaryEntry>.get_Count
	|
	|-RVA: 0x295E070 Offset: 0x295E070 VA: 0x295E070
	|-List<KeyValuePair<Action, float>>.get_Count
	|-List<KeyValuePair<object, float>>.get_Count
	|
	|-RVA: 0x29FCE84 Offset: 0x29FCE84 VA: 0x29FCE84
	|-List<KeyValuePair<DateTime, object>>.get_Count
	|-List<KeyValuePair<DateTime, TimeType>>.get_Count
	|
	|-RVA: 0x29FFFCC Offset: 0x29FFFCC VA: 0x29FFFCC
	|-List<KeyValuePair<short, CareerEntry>>.get_Count
	|-List<KeyValuePair<short, object>>.get_Count
	|
	|-RVA: 0x2A03108 Offset: 0x2A03108 VA: 0x2A03108
	|-List<KeyValuePair<int, byte>>.get_Count
	|
	|-RVA: 0x2954D6C Offset: 0x2954D6C VA: 0x2954D6C
	|-List<KeyValuePair<int, List<int>>>.get_Count
	|-List<KeyValuePair<int, object>>.get_Count
	|-List<KeyValuePair<int, string>>.get_Count
	|
	|-RVA: 0x2A06188 Offset: 0x2A06188 VA: 0x2A06188
	|-List<KeyValuePair<int, DateTime>>.get_Count
	|
	|-RVA: 0x2A092C4 Offset: 0x2A092C4 VA: 0x2A092C4
	|-List<KeyValuePair<int, short>>.get_Count
	|
	|-RVA: 0x2951CEC Offset: 0x2951CEC VA: 0x2951CEC
	|-List<KeyValuePair<int, int>>.get_Count
	|
	|-RVA: 0x2957EA8 Offset: 0x2957EA8 VA: 0x2957EA8
	|-List<KeyValuePair<int, float>>.get_Count
	|
	|-RVA: 0x295AF28 Offset: 0x295AF28 VA: 0x295AF28
	|-List<KeyValuePair<object, object>>.get_Count
	|
	|-RVA: 0x29611AC Offset: 0x29611AC VA: 0x29611AC
	|-List<KeyValuePair<float, int>>.get_Count
	|
	|-RVA: 0x2964220 Offset: 0x2964220 VA: 0x2964220
	|-List<DateTime>.get_Count
	|
	|-RVA: 0x29672A0 Offset: 0x29672A0 VA: 0x29672A0
	|-List<DateTimeOffset>.get_Count
	|
	|-RVA: 0x296A3E8 Offset: 0x296A3E8 VA: 0x296A3E8
	|-List<Decimal>.get_Count
	|
	|-RVA: 0x2AAC27C Offset: 0x2AAC27C VA: 0x2AAC27C
	|-List<double>.get_Count
	|
	|-RVA: 0x2AAF32C Offset: 0x2AAF32C VA: 0x2AAF32C
	|-List<ZipGenericExtraField>.get_Count
	|
	|-RVA: 0x2AB2468 Offset: 0x2AB2468 VA: 0x2AB2468
	|-List<short>.get_Count
	|
	|-RVA: 0x2AB54DC Offset: 0x2AB54DC VA: 0x2AB54DC
	|-List<int>.get_Count
	|
	|-RVA: 0x2ABB5C4 Offset: 0x2ABB5C4 VA: 0x2ABB5C4
	|-List<long>.get_Count
	|
	|-RVA: 0x2ABE638 Offset: 0x2ABE638 VA: 0x2ABE638
	|-List<IntPtr>.get_Count
	|
	|-RVA: 0x2AC16B8 Offset: 0x2AC16B8 VA: 0x2AC16B8
	|-List<InterpretedFrameInfo>.get_Count
	|
	|-RVA: 0x2A4CCC8 Offset: 0x2A4CCC8 VA: 0x2A4CCC8
	|-List<sbyte>.get_Count
	|
	|-RVA: 0x2A4FD58 Offset: 0x2A4FD58 VA: 0x2A4FD58
	|-List<float>.get_Count
	|
	|-RVA: 0x2A52DFC Offset: 0x2A52DFC VA: 0x2A52DFC
	|-List<TimeSpan>.get_Count
	|
	|-RVA: 0x2A55E70 Offset: 0x2A55E70 VA: 0x2A55E70
	|-List<ushort>.get_Count
	|
	|-RVA: 0x2A58EE4 Offset: 0x2A58EE4 VA: 0x2A58EE4
	|-List<uint>.get_Count
	|
	|-RVA: 0x2A5BF58 Offset: 0x2A5BF58 VA: 0x2A5BF58
	|-List<ulong>.get_Count
	|
	|-RVA: 0x2A5EFD8 Offset: 0x2A5EFD8 VA: 0x2A5EFD8
	|-List<ValueTuple<int, object>>.get_Count
	|
	|-RVA: 0x2A62134 Offset: 0x2A62134 VA: 0x2A62134
	|-List<ValueTuple<object, ValueTuple<object, int>>>.get_Count
	|
	|-RVA: 0x2A656B4 Offset: 0x2A656B4 VA: 0x2A656B4
	|-List<RangePositionInfo>.get_Count
	|
	|-RVA: 0x28C309C Offset: 0x28C309C VA: 0x28C309C
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.get_Count
	|
	|-RVA: 0x28C61F8 Offset: 0x28C61F8 VA: 0x28C61F8
	|-List<TexturePacker.SpriteData>.get_Count
	|
	|-RVA: 0x28C97B4 Offset: 0x28C97B4 VA: 0x28C97B4
	|-List<Settings.NotificationProfile>.get_Count
	|
	|-RVA: 0x28CCE00 Offset: 0x28CCE00 VA: 0x28CCE00
	|-List<AnimatorClipInfo>.get_Count
	|
	|-RVA: 0x28CFE80 Offset: 0x28CFE80 VA: 0x28CFE80
	|-List<BeforeRenderHelper.OrderBlock>.get_Count
	|
	|-RVA: 0x28D2FBC Offset: 0x28D2FBC VA: 0x28D2FBC
	|-List<Color32>.get_Count
	|
	|-RVA: 0x28D603C Offset: 0x28D603C VA: 0x28D603C
	|-List<Color>.get_Count
	|
	|-RVA: 0x28D928C Offset: 0x28D928C VA: 0x28D928C
	|-List<RaycastResult>.get_Count
	|
	|-RVA: 0x28DC8B4 Offset: 0x28DC8B4 VA: 0x28DC8B4
	|-List<RenderGraphMutableResource>.get_Count
	|
	|-RVA: 0x2934DA4 Offset: 0x2934DA4 VA: 0x2934DA4
	|-List<RenderGraphResource>.get_Count
	|
	|-RVA: 0x2937E38 Offset: 0x2937E38 VA: 0x2937E38
	|-List<ContourVertex>.get_Count
	|
	|-RVA: 0x293B3CC Offset: 0x293B3CC VA: 0x293B3CC
	|-List<ShadowUtility.Edge>.get_Count
	|
	|-RVA: 0x293E93C Offset: 0x293E93C VA: 0x293E93C
	|-List<GradientAlphaKey>.get_Count
	|
	|-RVA: 0x2941A98 Offset: 0x2941A98 VA: 0x2941A98
	|-List<GradientColorKey>.get_Count
	|
	|-RVA: 0x294502C Offset: 0x294502C VA: 0x294502C
	|-List<Matrix4x4>.get_Count
	|
	|-RVA: 0x29485CC Offset: 0x29485CC VA: 0x29485CC
	|-List<Playable>.get_Count
	|
	|-RVA: 0x294B720 Offset: 0x294B720 VA: 0x294B720
	|-List<PlayableBinding>.get_Count
	|
	|-RVA: 0x294EABC Offset: 0x294EABC VA: 0x294EABC
	|-List<Quaternion>.get_Count
	|
	|-RVA: 0x29784F0 Offset: 0x29784F0 VA: 0x29784F0
	|-List<RaycastHit2D>.get_Count
	|
	|-RVA: 0x297BAA8 Offset: 0x297BAA8 VA: 0x297BAA8
	|-List<ShaderTagId>.get_Count
	|
	|-RVA: 0x297EB38 Offset: 0x297EB38 VA: 0x297EB38
	|-List<GlyphRect>.get_Count
	|
	|-RVA: 0x2981C98 Offset: 0x2981C98 VA: 0x2981C98
	|-List<AnimationOutputWeightProcessor.WeightInfo>.get_Count
	|
	|-RVA: 0x2985270 Offset: 0x2985270 VA: 0x2985270
	|-List<IntervalTreeNode>.get_Count
	|
	|-RVA: 0x2988804 Offset: 0x2988804 VA: 0x2988804
	|-List<IntervalTree.Entry<object>>.get_Count
	|
	|-RVA: 0x298BD98 Offset: 0x298BD98 VA: 0x298BD98
	|-List<TimeNotificationBehaviour.NotificationEntry>.get_Count
	|
	|-RVA: 0x298F308 Offset: 0x298F308 VA: 0x298F308
	|-List<UICharInfo>.get_Count
	|
	|-RVA: 0x2992570 Offset: 0x2992570 VA: 0x2992570
	|-List<UILineInfo>.get_Count
	|
	|-RVA: 0x263215C Offset: 0x263215C VA: 0x263215C
	|-List<UIVertex>.get_Count
	|
	|-RVA: 0x2635798 Offset: 0x2635798 VA: 0x2635798
	|-List<UnitySynchronizationContext.WorkRequest>.get_Count
	|
	|-RVA: 0x2638D08 Offset: 0x2638D08 VA: 0x2638D08
	|-List<Vector2>.get_Count
	|
	|-RVA: 0x263BE40 Offset: 0x263BE40 VA: 0x263BE40
	|-List<Vector3>.get_Count
	|
	|-RVA: 0x263F098 Offset: 0x263F098 VA: 0x263F098
	|-List<Vector4>.get_Count
	|
	|-RVA: 0x26422E8 Offset: 0x26422E8 VA: 0x26422E8
	|-List<paragraph>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 24
	private bool System.Collections.IList.get_IsFixedSize() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E61340 Offset: 0x1E61340 VA: 0x1E61340
	|-List<BidStackData>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x1E648BC Offset: 0x1E648BC VA: 0x1E648BC
	|-List<ButtonInfo>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x1E67A18 Offset: 0x1E67A18 VA: 0x1E67A18
	|-List<CandleChartData.CandleValue>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x1E6AF84 Offset: 0x1E6AF84 VA: 0x1E6AF84
	|-List<DoubleVector2>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x1E6E0C0 Offset: 0x1E6E0C0 VA: 0x1E6E0C0
	|-List<DoubleVector3>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29D34B4 Offset: 0x29D34B4 VA: 0x29D34B4
	|-List<MixedSeriesGenericValue>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29D6AD0 Offset: 0x29D6AD0 VA: 0x29D6AD0
	|-List<ChosenLeague.ClubValue>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29D9B50 Offset: 0x29D9B50 VA: 0x29D9B50
	|-List<CameraState.CustomBlendable>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29DCC8C Offset: 0x29DCC8C VA: 0x29DCC8C
	|-List<CinemachineClearShot.Pair>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29DFD00 Offset: 0x29DFD00 VA: 0x29DFD00
	|-List<CinemachineStateDrivenCamera.HashPair>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29E2D78 Offset: 0x29E2D78 VA: 0x29E2D78
	|-List<CupTeamsInfo>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29E5FFC Offset: 0x29E5FFC VA: 0x29E5FFC
	|-List<GifImageDesc>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29E956C Offset: 0x29E956C VA: 0x29E956C
	|-List<LeagueWeekNumInfo>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29EC600 Offset: 0x29EC600 VA: 0x29EC600
	|-List<JsonPosition>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29B662C Offset: 0x29B662C VA: 0x29B662C
	|-List<StructMultiKey<object, object>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29B9788 Offset: 0x29B9788 VA: 0x29B9788
	|-List<BIHNode>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29BCD1C Offset: 0x29BCD1C VA: 0x29BCD1C
	|-List<DFNode>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29C02B0 Offset: 0x29C02B0 VA: 0x29C02B0
	|-List<HalfEdgeMesh.Face>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29C3344 Offset: 0x29C3344 VA: 0x29C3344
	|-List<HalfEdgeMesh.HalfEdge>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29C68D8 Offset: 0x29C68D8 VA: 0x29C68D8
	|-List<HalfEdgeMesh.Vertex>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29C9E58 Offset: 0x29C9E58 VA: 0x29C9E58
	|-List<StructuralConstraint>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29CCFAC Offset: 0x29CCFAC VA: 0x29CCFAC
	|-List<PlayerConcernDebug.ClubConcernCount>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2AC47FC Offset: 0x2AC47FC VA: 0x2AC47FC
	|-List<RatingBanding>.System.Collections.IList.get_IsFixedSize
	|-List<object>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29D0358 Offset: 0x29D0358 VA: 0x29D0358
	|-List<SQLiteConnection.IndexedColumn>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29F0B74 Offset: 0x29F0B74 VA: 0x29F0B74
	|-List<bool>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29F3C30 Offset: 0x29F3C30 VA: 0x29F3C30
	|-List<byte>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29F6CC4 Offset: 0x29F6CC4 VA: 0x29F6CC4
	|-List<char>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29F9D44 Offset: 0x29F9D44 VA: 0x29F9D44
	|-List<DictionaryEntry>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29FCE8C Offset: 0x29FCE8C VA: 0x29FCE8C
	|-List<KeyValuePair<DateTime, object>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29FFFD4 Offset: 0x29FFFD4 VA: 0x29FFFD4
	|-List<KeyValuePair<short, object>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2A03110 Offset: 0x2A03110 VA: 0x2A03110
	|-List<KeyValuePair<int, byte>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2A06190 Offset: 0x2A06190 VA: 0x2A06190
	|-List<KeyValuePair<int, DateTime>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2A092CC Offset: 0x2A092CC VA: 0x2A092CC
	|-List<KeyValuePair<int, short>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2951CF4 Offset: 0x2951CF4 VA: 0x2951CF4
	|-List<KeyValuePair<int, int>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2954D74 Offset: 0x2954D74 VA: 0x2954D74
	|-List<KeyValuePair<int, object>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2957EB0 Offset: 0x2957EB0 VA: 0x2957EB0
	|-List<KeyValuePair<int, float>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x295AF30 Offset: 0x295AF30 VA: 0x295AF30
	|-List<KeyValuePair<object, object>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x295E078 Offset: 0x295E078 VA: 0x295E078
	|-List<KeyValuePair<object, float>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29611B4 Offset: 0x29611B4 VA: 0x29611B4
	|-List<KeyValuePair<float, int>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2964228 Offset: 0x2964228 VA: 0x2964228
	|-List<DateTime>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29672A8 Offset: 0x29672A8 VA: 0x29672A8
	|-List<DateTimeOffset>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x296A3F0 Offset: 0x296A3F0 VA: 0x296A3F0
	|-List<Decimal>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2AAC284 Offset: 0x2AAC284 VA: 0x2AAC284
	|-List<double>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2AAF334 Offset: 0x2AAF334 VA: 0x2AAF334
	|-List<ZipGenericExtraField>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2AB2470 Offset: 0x2AB2470 VA: 0x2AB2470
	|-List<short>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2AB54E4 Offset: 0x2AB54E4 VA: 0x2AB54E4
	|-List<int>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2AB8558 Offset: 0x2AB8558 VA: 0x2AB8558
	|-List<Int32Enum>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2ABB5CC Offset: 0x2ABB5CC VA: 0x2ABB5CC
	|-List<long>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2ABE640 Offset: 0x2ABE640 VA: 0x2ABE640
	|-List<IntPtr>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2AC16C0 Offset: 0x2AC16C0 VA: 0x2AC16C0
	|-List<InterpretedFrameInfo>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2A4CCD0 Offset: 0x2A4CCD0 VA: 0x2A4CCD0
	|-List<sbyte>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2A4FD60 Offset: 0x2A4FD60 VA: 0x2A4FD60
	|-List<float>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2A52E04 Offset: 0x2A52E04 VA: 0x2A52E04
	|-List<TimeSpan>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2A55E78 Offset: 0x2A55E78 VA: 0x2A55E78
	|-List<ushort>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2A58EEC Offset: 0x2A58EEC VA: 0x2A58EEC
	|-List<uint>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2A5BF60 Offset: 0x2A5BF60 VA: 0x2A5BF60
	|-List<ulong>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2A5EFE0 Offset: 0x2A5EFE0 VA: 0x2A5EFE0
	|-List<ValueTuple<int, object>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2A6213C Offset: 0x2A6213C VA: 0x2A6213C
	|-List<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2A656BC Offset: 0x2A656BC VA: 0x2A656BC
	|-List<RangePositionInfo>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x28C30A4 Offset: 0x28C30A4 VA: 0x28C30A4
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x28C6200 Offset: 0x28C6200 VA: 0x28C6200
	|-List<TexturePacker.SpriteData>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x28C97BC Offset: 0x28C97BC VA: 0x28C97BC
	|-List<Settings.NotificationProfile>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x28CCE08 Offset: 0x28CCE08 VA: 0x28CCE08
	|-List<AnimatorClipInfo>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x28CFE88 Offset: 0x28CFE88 VA: 0x28CFE88
	|-List<BeforeRenderHelper.OrderBlock>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x28D2FC4 Offset: 0x28D2FC4 VA: 0x28D2FC4
	|-List<Color32>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x28D6044 Offset: 0x28D6044 VA: 0x28D6044
	|-List<Color>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x28D9294 Offset: 0x28D9294 VA: 0x28D9294
	|-List<RaycastResult>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x28DC8BC Offset: 0x28DC8BC VA: 0x28DC8BC
	|-List<RenderGraphMutableResource>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2934DAC Offset: 0x2934DAC VA: 0x2934DAC
	|-List<RenderGraphResource>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2937E40 Offset: 0x2937E40 VA: 0x2937E40
	|-List<ContourVertex>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x293B3D4 Offset: 0x293B3D4 VA: 0x293B3D4
	|-List<ShadowUtility.Edge>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x293E944 Offset: 0x293E944 VA: 0x293E944
	|-List<GradientAlphaKey>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2941AA0 Offset: 0x2941AA0 VA: 0x2941AA0
	|-List<GradientColorKey>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2945034 Offset: 0x2945034 VA: 0x2945034
	|-List<Matrix4x4>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29485D4 Offset: 0x29485D4 VA: 0x29485D4
	|-List<Playable>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x294B728 Offset: 0x294B728 VA: 0x294B728
	|-List<PlayableBinding>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x294EAC4 Offset: 0x294EAC4 VA: 0x294EAC4
	|-List<Quaternion>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x29784F8 Offset: 0x29784F8 VA: 0x29784F8
	|-List<RaycastHit2D>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x297BAB0 Offset: 0x297BAB0 VA: 0x297BAB0
	|-List<ShaderTagId>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x297EB40 Offset: 0x297EB40 VA: 0x297EB40
	|-List<GlyphRect>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2981CA0 Offset: 0x2981CA0 VA: 0x2981CA0
	|-List<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2985278 Offset: 0x2985278 VA: 0x2985278
	|-List<IntervalTreeNode>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x298880C Offset: 0x298880C VA: 0x298880C
	|-List<IntervalTree.Entry<object>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x298BDA0 Offset: 0x298BDA0 VA: 0x298BDA0
	|-List<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x298F310 Offset: 0x298F310 VA: 0x298F310
	|-List<UICharInfo>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2992578 Offset: 0x2992578 VA: 0x2992578
	|-List<UILineInfo>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2632164 Offset: 0x2632164 VA: 0x2632164
	|-List<UIVertex>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x26357A0 Offset: 0x26357A0 VA: 0x26357A0
	|-List<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x2638D10 Offset: 0x2638D10 VA: 0x2638D10
	|-List<Vector2>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x263BE48 Offset: 0x263BE48 VA: 0x263BE48
	|-List<Vector3>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x263F0A0 Offset: 0x263F0A0 VA: 0x263F0A0
	|-List<Vector4>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x26422F0 Offset: 0x26422F0 VA: 0x26422F0
	|-List<paragraph>.System.Collections.IList.get_IsFixedSize
	*/

	// RVA: -1 Offset: -1 Slot: 10
	private bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E61348 Offset: 0x1E61348 VA: 0x1E61348
	|-List<BidStackData>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x1E648C4 Offset: 0x1E648C4 VA: 0x1E648C4
	|-List<ButtonInfo>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x1E67A20 Offset: 0x1E67A20 VA: 0x1E67A20
	|-List<CandleChartData.CandleValue>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x1E6AF8C Offset: 0x1E6AF8C VA: 0x1E6AF8C
	|-List<DoubleVector2>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x1E6E0C8 Offset: 0x1E6E0C8 VA: 0x1E6E0C8
	|-List<DoubleVector3>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29D34BC Offset: 0x29D34BC VA: 0x29D34BC
	|-List<MixedSeriesGenericValue>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29D6AD8 Offset: 0x29D6AD8 VA: 0x29D6AD8
	|-List<ChosenLeague.ClubValue>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29D9B58 Offset: 0x29D9B58 VA: 0x29D9B58
	|-List<CameraState.CustomBlendable>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29DCC94 Offset: 0x29DCC94 VA: 0x29DCC94
	|-List<CinemachineClearShot.Pair>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29DFD08 Offset: 0x29DFD08 VA: 0x29DFD08
	|-List<CinemachineStateDrivenCamera.HashPair>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29E2D80 Offset: 0x29E2D80 VA: 0x29E2D80
	|-List<CupTeamsInfo>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29E6004 Offset: 0x29E6004 VA: 0x29E6004
	|-List<GifImageDesc>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29E9574 Offset: 0x29E9574 VA: 0x29E9574
	|-List<LeagueWeekNumInfo>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29EC608 Offset: 0x29EC608 VA: 0x29EC608
	|-List<JsonPosition>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29B6634 Offset: 0x29B6634 VA: 0x29B6634
	|-List<StructMultiKey<object, object>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29B9790 Offset: 0x29B9790 VA: 0x29B9790
	|-List<BIHNode>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29BCD24 Offset: 0x29BCD24 VA: 0x29BCD24
	|-List<DFNode>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29C02B8 Offset: 0x29C02B8 VA: 0x29C02B8
	|-List<HalfEdgeMesh.Face>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29C334C Offset: 0x29C334C VA: 0x29C334C
	|-List<HalfEdgeMesh.HalfEdge>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29C68E0 Offset: 0x29C68E0 VA: 0x29C68E0
	|-List<HalfEdgeMesh.Vertex>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29C9E60 Offset: 0x29C9E60 VA: 0x29C9E60
	|-List<StructuralConstraint>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29CCFB4 Offset: 0x29CCFB4 VA: 0x29CCFB4
	|-List<PlayerConcernDebug.ClubConcernCount>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2AC4804 Offset: 0x2AC4804 VA: 0x2AC4804
	|-List<RatingBanding>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|-List<object>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29D0360 Offset: 0x29D0360 VA: 0x29D0360
	|-List<SQLiteConnection.IndexedColumn>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29F0B7C Offset: 0x29F0B7C VA: 0x29F0B7C
	|-List<bool>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29F3C38 Offset: 0x29F3C38 VA: 0x29F3C38
	|-List<byte>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29F6CCC Offset: 0x29F6CCC VA: 0x29F6CCC
	|-List<char>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29F9D4C Offset: 0x29F9D4C VA: 0x29F9D4C
	|-List<DictionaryEntry>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29FCE94 Offset: 0x29FCE94 VA: 0x29FCE94
	|-List<KeyValuePair<DateTime, object>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29FFFDC Offset: 0x29FFFDC VA: 0x29FFFDC
	|-List<KeyValuePair<short, object>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2A03118 Offset: 0x2A03118 VA: 0x2A03118
	|-List<KeyValuePair<int, byte>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2A06198 Offset: 0x2A06198 VA: 0x2A06198
	|-List<KeyValuePair<int, DateTime>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2A092D4 Offset: 0x2A092D4 VA: 0x2A092D4
	|-List<KeyValuePair<int, short>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2951CFC Offset: 0x2951CFC VA: 0x2951CFC
	|-List<KeyValuePair<int, int>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2954D7C Offset: 0x2954D7C VA: 0x2954D7C
	|-List<KeyValuePair<int, object>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2957EB8 Offset: 0x2957EB8 VA: 0x2957EB8
	|-List<KeyValuePair<int, float>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x295AF38 Offset: 0x295AF38 VA: 0x295AF38
	|-List<KeyValuePair<object, object>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x295E080 Offset: 0x295E080 VA: 0x295E080
	|-List<KeyValuePair<object, float>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29611BC Offset: 0x29611BC VA: 0x29611BC
	|-List<KeyValuePair<float, int>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2964230 Offset: 0x2964230 VA: 0x2964230
	|-List<DateTime>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29672B0 Offset: 0x29672B0 VA: 0x29672B0
	|-List<DateTimeOffset>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x296A3F8 Offset: 0x296A3F8 VA: 0x296A3F8
	|-List<Decimal>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2AAC28C Offset: 0x2AAC28C VA: 0x2AAC28C
	|-List<double>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2AAF33C Offset: 0x2AAF33C VA: 0x2AAF33C
	|-List<ZipGenericExtraField>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2AB2478 Offset: 0x2AB2478 VA: 0x2AB2478
	|-List<short>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2AB54EC Offset: 0x2AB54EC VA: 0x2AB54EC
	|-List<int>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2AB8560 Offset: 0x2AB8560 VA: 0x2AB8560
	|-List<Int32Enum>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2ABB5D4 Offset: 0x2ABB5D4 VA: 0x2ABB5D4
	|-List<long>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2ABE648 Offset: 0x2ABE648 VA: 0x2ABE648
	|-List<IntPtr>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2AC16C8 Offset: 0x2AC16C8 VA: 0x2AC16C8
	|-List<InterpretedFrameInfo>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2A4CCD8 Offset: 0x2A4CCD8 VA: 0x2A4CCD8
	|-List<sbyte>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2A4FD68 Offset: 0x2A4FD68 VA: 0x2A4FD68
	|-List<float>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2A52E0C Offset: 0x2A52E0C VA: 0x2A52E0C
	|-List<TimeSpan>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2A55E80 Offset: 0x2A55E80 VA: 0x2A55E80
	|-List<ushort>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2A58EF4 Offset: 0x2A58EF4 VA: 0x2A58EF4
	|-List<uint>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2A5BF68 Offset: 0x2A5BF68 VA: 0x2A5BF68
	|-List<ulong>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2A5EFE8 Offset: 0x2A5EFE8 VA: 0x2A5EFE8
	|-List<ValueTuple<int, object>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2A62144 Offset: 0x2A62144 VA: 0x2A62144
	|-List<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2A656C4 Offset: 0x2A656C4 VA: 0x2A656C4
	|-List<RangePositionInfo>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x28C30AC Offset: 0x28C30AC VA: 0x28C30AC
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x28C6208 Offset: 0x28C6208 VA: 0x28C6208
	|-List<TexturePacker.SpriteData>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x28C97C4 Offset: 0x28C97C4 VA: 0x28C97C4
	|-List<Settings.NotificationProfile>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x28CCE10 Offset: 0x28CCE10 VA: 0x28CCE10
	|-List<AnimatorClipInfo>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x28CFE90 Offset: 0x28CFE90 VA: 0x28CFE90
	|-List<BeforeRenderHelper.OrderBlock>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x28D2FCC Offset: 0x28D2FCC VA: 0x28D2FCC
	|-List<Color32>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x28D604C Offset: 0x28D604C VA: 0x28D604C
	|-List<Color>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x28D929C Offset: 0x28D929C VA: 0x28D929C
	|-List<RaycastResult>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x28DC8C4 Offset: 0x28DC8C4 VA: 0x28DC8C4
	|-List<RenderGraphMutableResource>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2934DB4 Offset: 0x2934DB4 VA: 0x2934DB4
	|-List<RenderGraphResource>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2937E48 Offset: 0x2937E48 VA: 0x2937E48
	|-List<ContourVertex>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x293B3DC Offset: 0x293B3DC VA: 0x293B3DC
	|-List<ShadowUtility.Edge>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x293E94C Offset: 0x293E94C VA: 0x293E94C
	|-List<GradientAlphaKey>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2941AA8 Offset: 0x2941AA8 VA: 0x2941AA8
	|-List<GradientColorKey>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x294503C Offset: 0x294503C VA: 0x294503C
	|-List<Matrix4x4>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29485DC Offset: 0x29485DC VA: 0x29485DC
	|-List<Playable>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x294B730 Offset: 0x294B730 VA: 0x294B730
	|-List<PlayableBinding>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x294EACC Offset: 0x294EACC VA: 0x294EACC
	|-List<Quaternion>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2978500 Offset: 0x2978500 VA: 0x2978500
	|-List<RaycastHit2D>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x297BAB8 Offset: 0x297BAB8 VA: 0x297BAB8
	|-List<ShaderTagId>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x297EB48 Offset: 0x297EB48 VA: 0x297EB48
	|-List<GlyphRect>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2981CA8 Offset: 0x2981CA8 VA: 0x2981CA8
	|-List<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2985280 Offset: 0x2985280 VA: 0x2985280
	|-List<IntervalTreeNode>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2988814 Offset: 0x2988814 VA: 0x2988814
	|-List<IntervalTree.Entry<object>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x298BDA8 Offset: 0x298BDA8 VA: 0x298BDA8
	|-List<TimeNotificationBehaviour.NotificationEntry>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x298F318 Offset: 0x298F318 VA: 0x298F318
	|-List<UICharInfo>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2992580 Offset: 0x2992580 VA: 0x2992580
	|-List<UILineInfo>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x263216C Offset: 0x263216C VA: 0x263216C
	|-List<UIVertex>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x26357A8 Offset: 0x26357A8 VA: 0x26357A8
	|-List<UnitySynchronizationContext.WorkRequest>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2638D18 Offset: 0x2638D18 VA: 0x2638D18
	|-List<Vector2>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x263BE50 Offset: 0x263BE50 VA: 0x263BE50
	|-List<Vector3>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x263F0A8 Offset: 0x263F0A8 VA: 0x263F0A8
	|-List<Vector4>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x26422F8 Offset: 0x26422F8 VA: 0x26422F8
	|-List<paragraph>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 23
	private bool System.Collections.IList.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E61350 Offset: 0x1E61350 VA: 0x1E61350
	|-List<BidStackData>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x1E648CC Offset: 0x1E648CC VA: 0x1E648CC
	|-List<ButtonInfo>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x1E67A28 Offset: 0x1E67A28 VA: 0x1E67A28
	|-List<CandleChartData.CandleValue>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x1E6AF94 Offset: 0x1E6AF94 VA: 0x1E6AF94
	|-List<DoubleVector2>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x1E6E0D0 Offset: 0x1E6E0D0 VA: 0x1E6E0D0
	|-List<DoubleVector3>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29D34C4 Offset: 0x29D34C4 VA: 0x29D34C4
	|-List<MixedSeriesGenericValue>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29D6AE0 Offset: 0x29D6AE0 VA: 0x29D6AE0
	|-List<ChosenLeague.ClubValue>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29D9B60 Offset: 0x29D9B60 VA: 0x29D9B60
	|-List<CameraState.CustomBlendable>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29DCC9C Offset: 0x29DCC9C VA: 0x29DCC9C
	|-List<CinemachineClearShot.Pair>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29DFD10 Offset: 0x29DFD10 VA: 0x29DFD10
	|-List<CinemachineStateDrivenCamera.HashPair>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29E2D88 Offset: 0x29E2D88 VA: 0x29E2D88
	|-List<CupTeamsInfo>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29E600C Offset: 0x29E600C VA: 0x29E600C
	|-List<GifImageDesc>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29E957C Offset: 0x29E957C VA: 0x29E957C
	|-List<LeagueWeekNumInfo>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29EC610 Offset: 0x29EC610 VA: 0x29EC610
	|-List<JsonPosition>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29B663C Offset: 0x29B663C VA: 0x29B663C
	|-List<StructMultiKey<object, object>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29B9798 Offset: 0x29B9798 VA: 0x29B9798
	|-List<BIHNode>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29BCD2C Offset: 0x29BCD2C VA: 0x29BCD2C
	|-List<DFNode>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29C02C0 Offset: 0x29C02C0 VA: 0x29C02C0
	|-List<HalfEdgeMesh.Face>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29C3354 Offset: 0x29C3354 VA: 0x29C3354
	|-List<HalfEdgeMesh.HalfEdge>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29C68E8 Offset: 0x29C68E8 VA: 0x29C68E8
	|-List<HalfEdgeMesh.Vertex>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29C9E68 Offset: 0x29C9E68 VA: 0x29C9E68
	|-List<StructuralConstraint>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29CCFBC Offset: 0x29CCFBC VA: 0x29CCFBC
	|-List<PlayerConcernDebug.ClubConcernCount>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2AC480C Offset: 0x2AC480C VA: 0x2AC480C
	|-List<RatingBanding>.System.Collections.IList.get_IsReadOnly
	|-List<object>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29D0368 Offset: 0x29D0368 VA: 0x29D0368
	|-List<SQLiteConnection.IndexedColumn>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29F0B84 Offset: 0x29F0B84 VA: 0x29F0B84
	|-List<bool>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29F3C40 Offset: 0x29F3C40 VA: 0x29F3C40
	|-List<byte>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29F6CD4 Offset: 0x29F6CD4 VA: 0x29F6CD4
	|-List<char>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29F9D54 Offset: 0x29F9D54 VA: 0x29F9D54
	|-List<DictionaryEntry>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29FCE9C Offset: 0x29FCE9C VA: 0x29FCE9C
	|-List<KeyValuePair<DateTime, object>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29FFFE4 Offset: 0x29FFFE4 VA: 0x29FFFE4
	|-List<KeyValuePair<short, object>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2A03120 Offset: 0x2A03120 VA: 0x2A03120
	|-List<KeyValuePair<int, byte>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2A061A0 Offset: 0x2A061A0 VA: 0x2A061A0
	|-List<KeyValuePair<int, DateTime>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2A092DC Offset: 0x2A092DC VA: 0x2A092DC
	|-List<KeyValuePair<int, short>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2951D04 Offset: 0x2951D04 VA: 0x2951D04
	|-List<KeyValuePair<int, int>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2954D84 Offset: 0x2954D84 VA: 0x2954D84
	|-List<KeyValuePair<int, object>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2957EC0 Offset: 0x2957EC0 VA: 0x2957EC0
	|-List<KeyValuePair<int, float>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x295AF40 Offset: 0x295AF40 VA: 0x295AF40
	|-List<KeyValuePair<object, object>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x295E088 Offset: 0x295E088 VA: 0x295E088
	|-List<KeyValuePair<object, float>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29611C4 Offset: 0x29611C4 VA: 0x29611C4
	|-List<KeyValuePair<float, int>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2964238 Offset: 0x2964238 VA: 0x2964238
	|-List<DateTime>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29672B8 Offset: 0x29672B8 VA: 0x29672B8
	|-List<DateTimeOffset>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x296A400 Offset: 0x296A400 VA: 0x296A400
	|-List<Decimal>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2AAC294 Offset: 0x2AAC294 VA: 0x2AAC294
	|-List<double>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2AAF344 Offset: 0x2AAF344 VA: 0x2AAF344
	|-List<ZipGenericExtraField>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2AB2480 Offset: 0x2AB2480 VA: 0x2AB2480
	|-List<short>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2AB54F4 Offset: 0x2AB54F4 VA: 0x2AB54F4
	|-List<int>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2AB8568 Offset: 0x2AB8568 VA: 0x2AB8568
	|-List<Int32Enum>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2ABB5DC Offset: 0x2ABB5DC VA: 0x2ABB5DC
	|-List<long>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2ABE650 Offset: 0x2ABE650 VA: 0x2ABE650
	|-List<IntPtr>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2AC16D0 Offset: 0x2AC16D0 VA: 0x2AC16D0
	|-List<InterpretedFrameInfo>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2A4CCE0 Offset: 0x2A4CCE0 VA: 0x2A4CCE0
	|-List<sbyte>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2A4FD70 Offset: 0x2A4FD70 VA: 0x2A4FD70
	|-List<float>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2A52E14 Offset: 0x2A52E14 VA: 0x2A52E14
	|-List<TimeSpan>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2A55E88 Offset: 0x2A55E88 VA: 0x2A55E88
	|-List<ushort>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2A58EFC Offset: 0x2A58EFC VA: 0x2A58EFC
	|-List<uint>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2A5BF70 Offset: 0x2A5BF70 VA: 0x2A5BF70
	|-List<ulong>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2A5EFF0 Offset: 0x2A5EFF0 VA: 0x2A5EFF0
	|-List<ValueTuple<int, object>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2A6214C Offset: 0x2A6214C VA: 0x2A6214C
	|-List<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2A656CC Offset: 0x2A656CC VA: 0x2A656CC
	|-List<RangePositionInfo>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x28C30B4 Offset: 0x28C30B4 VA: 0x28C30B4
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x28C6210 Offset: 0x28C6210 VA: 0x28C6210
	|-List<TexturePacker.SpriteData>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x28C97CC Offset: 0x28C97CC VA: 0x28C97CC
	|-List<Settings.NotificationProfile>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x28CCE18 Offset: 0x28CCE18 VA: 0x28CCE18
	|-List<AnimatorClipInfo>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x28CFE98 Offset: 0x28CFE98 VA: 0x28CFE98
	|-List<BeforeRenderHelper.OrderBlock>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x28D2FD4 Offset: 0x28D2FD4 VA: 0x28D2FD4
	|-List<Color32>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x28D6054 Offset: 0x28D6054 VA: 0x28D6054
	|-List<Color>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x28D92A4 Offset: 0x28D92A4 VA: 0x28D92A4
	|-List<RaycastResult>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x28DC8CC Offset: 0x28DC8CC VA: 0x28DC8CC
	|-List<RenderGraphMutableResource>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2934DBC Offset: 0x2934DBC VA: 0x2934DBC
	|-List<RenderGraphResource>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2937E50 Offset: 0x2937E50 VA: 0x2937E50
	|-List<ContourVertex>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x293B3E4 Offset: 0x293B3E4 VA: 0x293B3E4
	|-List<ShadowUtility.Edge>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x293E954 Offset: 0x293E954 VA: 0x293E954
	|-List<GradientAlphaKey>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2941AB0 Offset: 0x2941AB0 VA: 0x2941AB0
	|-List<GradientColorKey>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2945044 Offset: 0x2945044 VA: 0x2945044
	|-List<Matrix4x4>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x29485E4 Offset: 0x29485E4 VA: 0x29485E4
	|-List<Playable>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x294B738 Offset: 0x294B738 VA: 0x294B738
	|-List<PlayableBinding>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x294EAD4 Offset: 0x294EAD4 VA: 0x294EAD4
	|-List<Quaternion>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2978508 Offset: 0x2978508 VA: 0x2978508
	|-List<RaycastHit2D>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x297BAC0 Offset: 0x297BAC0 VA: 0x297BAC0
	|-List<ShaderTagId>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x297EB50 Offset: 0x297EB50 VA: 0x297EB50
	|-List<GlyphRect>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2981CB0 Offset: 0x2981CB0 VA: 0x2981CB0
	|-List<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2985288 Offset: 0x2985288 VA: 0x2985288
	|-List<IntervalTreeNode>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x298881C Offset: 0x298881C VA: 0x298881C
	|-List<IntervalTree.Entry<object>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x298BDB0 Offset: 0x298BDB0 VA: 0x298BDB0
	|-List<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x298F320 Offset: 0x298F320 VA: 0x298F320
	|-List<UICharInfo>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2992588 Offset: 0x2992588 VA: 0x2992588
	|-List<UILineInfo>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2632174 Offset: 0x2632174 VA: 0x2632174
	|-List<UIVertex>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x26357B0 Offset: 0x26357B0 VA: 0x26357B0
	|-List<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2638D20 Offset: 0x2638D20 VA: 0x2638D20
	|-List<Vector2>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x263BE58 Offset: 0x263BE58 VA: 0x263BE58
	|-List<Vector3>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x263F0B0 Offset: 0x263F0B0 VA: 0x263F0B0
	|-List<Vector4>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x2642300 Offset: 0x2642300 VA: 0x2642300
	|-List<paragraph>.System.Collections.IList.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 31
	private object System.Collections.ICollection.get_SyncRoot() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E61358 Offset: 0x1E61358 VA: 0x1E61358
	|-List<BidStackData>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x1E648D4 Offset: 0x1E648D4 VA: 0x1E648D4
	|-List<ButtonInfo>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x1E67A30 Offset: 0x1E67A30 VA: 0x1E67A30
	|-List<CandleChartData.CandleValue>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x1E6AF9C Offset: 0x1E6AF9C VA: 0x1E6AF9C
	|-List<DoubleVector2>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x1E6E0D8 Offset: 0x1E6E0D8 VA: 0x1E6E0D8
	|-List<DoubleVector3>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29D34CC Offset: 0x29D34CC VA: 0x29D34CC
	|-List<MixedSeriesGenericValue>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29D6AE8 Offset: 0x29D6AE8 VA: 0x29D6AE8
	|-List<ChosenLeague.ClubValue>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29D9B68 Offset: 0x29D9B68 VA: 0x29D9B68
	|-List<CameraState.CustomBlendable>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29DCCA4 Offset: 0x29DCCA4 VA: 0x29DCCA4
	|-List<CinemachineClearShot.Pair>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29DFD18 Offset: 0x29DFD18 VA: 0x29DFD18
	|-List<CinemachineStateDrivenCamera.HashPair>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29E2D90 Offset: 0x29E2D90 VA: 0x29E2D90
	|-List<CupTeamsInfo>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29E6014 Offset: 0x29E6014 VA: 0x29E6014
	|-List<GifImageDesc>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29E9584 Offset: 0x29E9584 VA: 0x29E9584
	|-List<LeagueWeekNumInfo>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29EC618 Offset: 0x29EC618 VA: 0x29EC618
	|-List<JsonPosition>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29B6644 Offset: 0x29B6644 VA: 0x29B6644
	|-List<StructMultiKey<object, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29B97A0 Offset: 0x29B97A0 VA: 0x29B97A0
	|-List<BIHNode>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29BCD34 Offset: 0x29BCD34 VA: 0x29BCD34
	|-List<DFNode>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29C02C8 Offset: 0x29C02C8 VA: 0x29C02C8
	|-List<HalfEdgeMesh.Face>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29C335C Offset: 0x29C335C VA: 0x29C335C
	|-List<HalfEdgeMesh.HalfEdge>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29C68F0 Offset: 0x29C68F0 VA: 0x29C68F0
	|-List<HalfEdgeMesh.Vertex>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29C9E70 Offset: 0x29C9E70 VA: 0x29C9E70
	|-List<StructuralConstraint>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29CCFC4 Offset: 0x29CCFC4 VA: 0x29CCFC4
	|-List<PlayerConcernDebug.ClubConcernCount>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2AC4814 Offset: 0x2AC4814 VA: 0x2AC4814
	|-List<RatingBanding>.System.Collections.ICollection.get_SyncRoot
	|-List<object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29D0370 Offset: 0x29D0370 VA: 0x29D0370
	|-List<SQLiteConnection.IndexedColumn>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29F0B8C Offset: 0x29F0B8C VA: 0x29F0B8C
	|-List<bool>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29F3C48 Offset: 0x29F3C48 VA: 0x29F3C48
	|-List<byte>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29F6CDC Offset: 0x29F6CDC VA: 0x29F6CDC
	|-List<char>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29F9D5C Offset: 0x29F9D5C VA: 0x29F9D5C
	|-List<DictionaryEntry>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29FCEA4 Offset: 0x29FCEA4 VA: 0x29FCEA4
	|-List<KeyValuePair<DateTime, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29FFFEC Offset: 0x29FFFEC VA: 0x29FFFEC
	|-List<KeyValuePair<short, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2A03128 Offset: 0x2A03128 VA: 0x2A03128
	|-List<KeyValuePair<int, byte>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2A061A8 Offset: 0x2A061A8 VA: 0x2A061A8
	|-List<KeyValuePair<int, DateTime>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2A092E4 Offset: 0x2A092E4 VA: 0x2A092E4
	|-List<KeyValuePair<int, short>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2951D0C Offset: 0x2951D0C VA: 0x2951D0C
	|-List<KeyValuePair<int, int>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2954D8C Offset: 0x2954D8C VA: 0x2954D8C
	|-List<KeyValuePair<int, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2957EC8 Offset: 0x2957EC8 VA: 0x2957EC8
	|-List<KeyValuePair<int, float>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x295AF48 Offset: 0x295AF48 VA: 0x295AF48
	|-List<KeyValuePair<object, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x295E090 Offset: 0x295E090 VA: 0x295E090
	|-List<KeyValuePair<object, float>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29611CC Offset: 0x29611CC VA: 0x29611CC
	|-List<KeyValuePair<float, int>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2964240 Offset: 0x2964240 VA: 0x2964240
	|-List<DateTime>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29672C0 Offset: 0x29672C0 VA: 0x29672C0
	|-List<DateTimeOffset>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x296A408 Offset: 0x296A408 VA: 0x296A408
	|-List<Decimal>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2AAC29C Offset: 0x2AAC29C VA: 0x2AAC29C
	|-List<double>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2AAF34C Offset: 0x2AAF34C VA: 0x2AAF34C
	|-List<ZipGenericExtraField>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2AB2488 Offset: 0x2AB2488 VA: 0x2AB2488
	|-List<short>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2AB54FC Offset: 0x2AB54FC VA: 0x2AB54FC
	|-List<int>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2AB8570 Offset: 0x2AB8570 VA: 0x2AB8570
	|-List<Int32Enum>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2ABB5E4 Offset: 0x2ABB5E4 VA: 0x2ABB5E4
	|-List<long>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2ABE658 Offset: 0x2ABE658 VA: 0x2ABE658
	|-List<IntPtr>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2AC16D8 Offset: 0x2AC16D8 VA: 0x2AC16D8
	|-List<InterpretedFrameInfo>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2A4CCE8 Offset: 0x2A4CCE8 VA: 0x2A4CCE8
	|-List<sbyte>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2A4FD78 Offset: 0x2A4FD78 VA: 0x2A4FD78
	|-List<float>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2A52E1C Offset: 0x2A52E1C VA: 0x2A52E1C
	|-List<TimeSpan>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2A55E90 Offset: 0x2A55E90 VA: 0x2A55E90
	|-List<ushort>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2A58F04 Offset: 0x2A58F04 VA: 0x2A58F04
	|-List<uint>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2A5BF78 Offset: 0x2A5BF78 VA: 0x2A5BF78
	|-List<ulong>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2A5EFF8 Offset: 0x2A5EFF8 VA: 0x2A5EFF8
	|-List<ValueTuple<int, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2A62154 Offset: 0x2A62154 VA: 0x2A62154
	|-List<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2A656D4 Offset: 0x2A656D4 VA: 0x2A656D4
	|-List<RangePositionInfo>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x28C30BC Offset: 0x28C30BC VA: 0x28C30BC
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x28C6218 Offset: 0x28C6218 VA: 0x28C6218
	|-List<TexturePacker.SpriteData>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x28C97D4 Offset: 0x28C97D4 VA: 0x28C97D4
	|-List<Settings.NotificationProfile>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x28CCE20 Offset: 0x28CCE20 VA: 0x28CCE20
	|-List<AnimatorClipInfo>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x28CFEA0 Offset: 0x28CFEA0 VA: 0x28CFEA0
	|-List<BeforeRenderHelper.OrderBlock>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x28D2FDC Offset: 0x28D2FDC VA: 0x28D2FDC
	|-List<Color32>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x28D605C Offset: 0x28D605C VA: 0x28D605C
	|-List<Color>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x28D92AC Offset: 0x28D92AC VA: 0x28D92AC
	|-List<RaycastResult>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x28DC8D4 Offset: 0x28DC8D4 VA: 0x28DC8D4
	|-List<RenderGraphMutableResource>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2934DC4 Offset: 0x2934DC4 VA: 0x2934DC4
	|-List<RenderGraphResource>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2937E58 Offset: 0x2937E58 VA: 0x2937E58
	|-List<ContourVertex>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x293B3EC Offset: 0x293B3EC VA: 0x293B3EC
	|-List<ShadowUtility.Edge>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x293E95C Offset: 0x293E95C VA: 0x293E95C
	|-List<GradientAlphaKey>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2941AB8 Offset: 0x2941AB8 VA: 0x2941AB8
	|-List<GradientColorKey>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x294504C Offset: 0x294504C VA: 0x294504C
	|-List<Matrix4x4>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x29485EC Offset: 0x29485EC VA: 0x29485EC
	|-List<Playable>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x294B740 Offset: 0x294B740 VA: 0x294B740
	|-List<PlayableBinding>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x294EADC Offset: 0x294EADC VA: 0x294EADC
	|-List<Quaternion>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2978510 Offset: 0x2978510 VA: 0x2978510
	|-List<RaycastHit2D>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x297BAC8 Offset: 0x297BAC8 VA: 0x297BAC8
	|-List<ShaderTagId>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x297EB58 Offset: 0x297EB58 VA: 0x297EB58
	|-List<GlyphRect>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2981CB8 Offset: 0x2981CB8 VA: 0x2981CB8
	|-List<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2985290 Offset: 0x2985290 VA: 0x2985290
	|-List<IntervalTreeNode>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2988824 Offset: 0x2988824 VA: 0x2988824
	|-List<IntervalTree.Entry<object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x298BDB8 Offset: 0x298BDB8 VA: 0x298BDB8
	|-List<TimeNotificationBehaviour.NotificationEntry>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x298F328 Offset: 0x298F328 VA: 0x298F328
	|-List<UICharInfo>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2992590 Offset: 0x2992590 VA: 0x2992590
	|-List<UILineInfo>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x263217C Offset: 0x263217C VA: 0x263217C
	|-List<UIVertex>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x26357B8 Offset: 0x26357B8 VA: 0x26357B8
	|-List<UnitySynchronizationContext.WorkRequest>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2638D28 Offset: 0x2638D28 VA: 0x2638D28
	|-List<Vector2>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x263BE60 Offset: 0x263BE60 VA: 0x263BE60
	|-List<Vector3>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x263F0B8 Offset: 0x263F0B8 VA: 0x263F0B8
	|-List<Vector4>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2642308 Offset: 0x2642308 VA: 0x2642308
	|-List<paragraph>.System.Collections.ICollection.get_SyncRoot
	*/

	// RVA: -1 Offset: -1 Slot: 32
	public T get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2AC488C Offset: 0x2AC488C VA: 0x2AC488C
	|-List<Assist>.get_Item
	|-List<AwardsContainer>.get_Item
	|-List<BalanceSheet>.get_Item
	|-List<BillboardText>.get_Item
	|-List<CareerEntry>.get_Item
	|-List<ChallengeCompleted>.get_Item
	|-List<ChallengeData>.get_Item
	|-List<IAxisGenerator>.get_Item
	|-List<BaseSlider>.get_Item
	|-List<CanvasLines.LineSegement>.get_Item
	|-List<ChartItemEffect>.get_Item
	|-List<DoubleVector4>.get_Item
	|-List<ChosenLeague>.get_Item
	|-List<CinemachineBrain.BrainFrame>.get_Item
	|-List<CinemachineBrain>.get_Item
	|-List<CinemachineExtension>.get_Item
	|-List<CinemachineImpulseManager.ImpulseEvent>.get_Item
	|-List<CinemachineStoryboard.CanvasInfo>.get_Item
	|-List<CinemachineVirtualCameraBase>.get_Item
	|-List<CinemachineVolumeSettings.VcamExtraState>.get_Item
	|-List<Club.PlayedFixtureDetails>.get_Item
	|-List<ClubObjectivesData>.get_Item
	|-List<ClubRating>.get_Item
	|-List<ClubScheduleInfo>.get_Item
	|-List<CompClubObjective>.get_Item
	|-List<ConcernsQueueJob>.get_Item
	|-List<ContinentalComp.ClubCoefficientInfo>.get_Item
	|-List<ContinentalComp>.get_Item
	|-List<ContinentalCompAssocInfo>.get_Item
	|-List<ContinentalRound>.get_Item
	|-List<ContinentalSeasonLogDictionary>.get_Item
	|-List<Cup.CupBallNumberInfo>.get_Item
	|-List<Cup>.get_Item
	|-List<CupGroup>.get_Item
	|-List<DebugConfidenceData>.get_Item
	|-List<ES2AutoSave>.get_Item
	|-List<ES2AutoSaveComponentInfo>.get_Item
	|-List<ES2AutoSaveVariableInfo>.get_Item
	|-List<ES2SpreadsheetRow>.get_Item
	|-List<EngineQuick_TmStats>.get_Item
	|-List<FacilityLevel>.get_Item
	|-List<FacilityUnlock>.get_Item
	|-List<FinancialObjective>.get_Item
	|-List<IUserInfo>.get_Item
	|-List<FirstFixtureDetails>.get_Item
	|-List<Fixture>.get_Item
	|-List<FixtureSet>.get_Item
	|-List<GameEvent>.get_Item
	|-List<Goal>.get_Item
	|-List<GrowthObjective>.get_Item
	|-List<Injury>.get_Item
	|-List<LeagueData>.get_Item
	|-List<LiveScoresOutput>.get_Item
	|-List<LiveTableOutput>.get_Item
	|-List<LoanBid>.get_Item
	|-List<MainChallenge>.get_Item
	|-List<ManagedAttributes>.get_Item
	|-List<ManagedRating>.get_Item
	|-List<Manager>.get_Item
	|-List<ManagerTrait>.get_Item
	|-List<ManagerTraitLevel>.get_Item
	|-List<ManagersHandbookEntry>.get_Item
	|-List<MatchAudio.cMatchSound>.get_Item
	|-List<MatchBillboardController.BillboardAdvert>.get_Item
	|-List<MatchMessage>.get_Item
	|-List<Message>.get_Item
	|-List<MessageResponse>.get_Item
	|-List<MessageResponseRow>.get_Item
	|-List<MessageTemplate>.get_Item
	|-List<AggregateType>.get_Item
	|-List<CandidateFunctionMember>.get_Item
	|-List<Expr>.get_Item
	|-List<TypeParameterType>.get_Item
	|-List<UdConvInfo>.get_Item
	|-List<NewsFeedController.InfoData>.get_Item
	|-List<IXmlNode>.get_Item
	|-List<JToken>.get_Item
	|-List<JsonProperty>.get_Item
	|-List<NextFixtureInfo>.get_Item
	|-List<IColliderWorldImpl>.get_Item
	|-List<ObiActor>.get_Item
	|-List<ObiAerodynamicConstraintsBatch>.get_Item
	|-List<ObiBendConstraintsBatch>.get_Item
	|-List<ObiColliderHandle>.get_Item
	|-List<ObiCollisionMaterialHandle>.get_Item
	|-List<ObiDistanceConstraintsBatch>.get_Item
	|-List<ObiParticleGroup>.get_Item
	|-List<ObiRigidbodyHandle>.get_Item
	|-List<ObiSkinConstraintsBatch>.get_Item
	|-List<ObiStitcher.Stitch>.get_Item
	|-List<ObiTetherConstraintsBatch>.get_Item
	|-List<ObiTriangleSkinMap.SlaveVertex>.get_Item
	|-List<ObiVolumeConstraintsBatch>.get_Item
	|-List<OptionalChallenge>.get_Item
	|-List<PendingTransfer>.get_Item
	|-List<PlayerAttributes>.get_Item
	|-List<PlayerAwardContainer>.get_Item
	|-List<PlayerForBestTeam>.get_Item
	|-List<PlayerMessage>.get_Item
	|-List<PlayerPromise>.get_Item
	|-List<PlayerRatingHistory>.get_Item
	|-List<Playlist.Song>.get_Item
	|-List<PromiseResponseOption>.get_Item
	|-List<PromoAdvert>.get_Item
	|-List<PromotionLog>.get_Item
	|-List<QuestionDetails>.get_Item
	|-List<RandEvReaction>.get_Item
	|-List<RatingBanding>.get_Item
	|-List<Reporter.Log>.get_Item
	|-List<Reporter.Sample>.get_Item
	|-List<InteractionTrigger>.get_Item
	|-List<ScheduledMessage>.get_Item
	|-List<ScoutSearch>.get_Item
	|-List<ScoutSearchPlayer>.get_Item
	|-List<SeController.pitchDebugPoint>.get_Item
	|-List<SeFixtureInfo.SePlayerInfo>.get_Item
	|-List<SeasonHistory>.get_Item
	|-List<SeasonLog>.get_Item
	|-List<JSONNode>.get_Item
	|-List<Sponsor>.get_Item
	|-List<Sub>.get_Item
	|-List<SupportMessage>.get_Item
	|-List<Action>.get_Item
	|-List<byte[]>.get_Item
	|-List<HashSet<int>>.get_Item
	|-List<List<CinemachineVirtualCameraBase>>.get_Item
	|-List<List<short>>.get_Item
	|-List<List<Vector2>>.get_Item
	|-List<List<cMatchSetup.cCornerPos>>.get_Item
	|-List<DataColumn>.get_Item
	|-List<DataTable>.get_Item
	|-List<DataViewListener>.get_Item
	|-List<Index>.get_Item
	|-List<Exception>.get_Item
	|-List<short[]>.get_Item
	|-List<int[]>.get_Item
	|-List<Instruction>.get_Item
	|-List<LocalVariables.VariableScope>.get_Item
	|-List<RangeItemHeaderValue>.get_Item
	|-List<PropertyInfo>.get_Item
	|-List<X509CertificateImpl>.get_Item
	|-List<float[]>.get_Item
	|-List<string[]>.get_Item
	|-List<RegexCharClass.SingleRange>.get_Item
	|-List<RegexNode>.get_Item
	|-List<StringBuilder>.get_Item
	|-List<Thread>.get_Item
	|-List<WeakReference>.get_Item
	|-List<XmlSchema>.get_Item
	|-List<XmlSchemaElement>.get_Item
	|-List<XmlSchemaObject>.get_Item
	|-List<XPathNavigator>.get_Item
	|-List<XmlEventCache.XmlEvent[]>.get_Item
	|-List<XmlNode>.get_Item
	|-List<KerningPair>.get_Item
	|-List<TMP_Character>.get_Item
	|-List<TMP_Dropdown.DropdownItem>.get_Item
	|-List<TMP_Dropdown.OptionData>.get_Item
	|-List<TMP_FontAsset>.get_Item
	|-List<TMP_Glyph>.get_Item
	|-List<TMP_GlyphPairAdjustmentRecord>.get_Item
	|-List<TMP_MaterialManager.FallbackMaterial>.get_Item
	|-List<TMP_MaterialManager.MaskingMaterial>.get_Item
	|-List<TMP_Sprite>.get_Item
	|-List<TMP_SpriteAsset>.get_Item
	|-List<TMP_SpriteCharacter>.get_Item
	|-List<TMP_SpriteGlyph>.get_Item
	|-List<TMP_Style>.get_Item
	|-List<TMP_Text>.get_Item
	|-List<TacticsPlayer>.get_Item
	|-List<TasklistTask>.get_Item
	|-List<TextStringDictionary>.get_Item
	|-List<Top3Players>.get_Item
	|-List<TrainingDrillInfo>.get_Item
	|-List<TrainingDrillItem>.get_Item
	|-List<TrainingPlayerChanges>.get_Item
	|-List<Transfer>.get_Item
	|-List<TransferBid>.get_Item
	|-List<TransferTier>.get_Item
	|-List<TransferWindow>.get_Item
	|-List<Trophy>.get_Item
	|-List<Turn>.get_Item
	|-List<TutorialStep>.get_Item
	|-List<JSONNode>.get_Item
	|-List<ReceivedNotification>.get_Item
	|-List<AndroidJavaObject>.get_Item
	|-List<AnimationClip>.get_Item
	|-List<AnimationCurve>.get_Item
	|-List<Animator>.get_Item
	|-List<Camera>.get_Item
	|-List<Canvas>.get_Item
	|-List<CanvasGroup>.get_Item
	|-List<Collider>.get_Item
	|-List<Component>.get_Item
	|-List<Coroutine>.get_Item
	|-List<BaseInputModule>.get_Item
	|-List<BaseRaycaster>.get_Item
	|-List<EventSystem>.get_Item
	|-List<EventTrigger.Entry>.get_Item
	|-List<IEventSystemHandler>.get_Item
	|-List<PointerInputModule.ButtonState>.get_Item
	|-List<BaseInvokableCall>.get_Item
	|-List<UnityEvent>.get_Item
	|-List<RenderGraph.RenderPass>.get_Item
	|-List<Light2D>.get_Item
	|-List<ShadowCaster2D>.get_Item
	|-List<ShadowCasterGroup2D>.get_Item
	|-List<GUILayoutEntry>.get_Item
	|-List<GameObject>.get_Item
	|-List<Gradient>.get_Item
	|-List<ISubsystem>.get_Item
	|-List<KeyCode[]>.get_Item
	|-List<Material>.get_Item
	|-List<Mesh>.get_Item
	|-List<MeshFilter>.get_Item
	|-List<Object>.get_Item
	|-List<ProductDescription>.get_Item
	|-List<RectTransform>.get_Item
	|-List<DebugUIHandlerIndirectToggle>.get_Item
	|-List<DebugUIHandlerPanel>.get_Item
	|-List<DebugUIHandlerValue>.get_Item
	|-List<DebugUIHandlerWidget>.get_Item
	|-List<ScriptableRenderPass>.get_Item
	|-List<ScriptableRendererFeature>.get_Item
	|-List<Volume>.get_Item
	|-List<VolumeComponent>.get_Item
	|-List<ScriptableObject>.get_Item
	|-List<Sprite>.get_Item
	|-List<Glyph>.get_Item
	|-List<Texture2D>.get_Item
	|-List<AnimationTrack>.get_Item
	|-List<IMarker>.get_Item
	|-List<ITimelineEvaluateCallback>.get_Item
	|-List<RuntimeElement>.get_Item
	|-List<SignalAsset>.get_Item
	|-List<TimelineClip>.get_Item
	|-List<TrackAsset>.get_Item
	|-List<Transform>.get_Item
	|-List<Dropdown.DropdownItem>.get_Item
	|-List<Dropdown.OptionData>.get_Item
	|-List<Graphic>.get_Item
	|-List<ICanvasElement>.get_Item
	|-List<IMaterialModifier>.get_Item
	|-List<Image>.get_Item
	|-List<Mask>.get_Item
	|-List<RectMask2D>.get_Item
	|-List<StencilMaterial.MatEntry>.get_Item
	|-List<Text>.get_Item
	|-List<Toggle>.get_Item
	|-List<XRDisplaySubsystem>.get_Item
	|-List<cAccelTime>.get_Item
	|-List<cChargeRule>.get_Item
	|-List<cCurveSection>.get_Item
	|-List<cDecisionLine>.get_Item
	|-List<cDistanceCircleData>.get_Item
	|-List<cDomination>.get_Item
	|-List<cEvent>.get_Item
	|-List<cInjInfo>.get_Item
	|-List<cInjuryData>.get_Item
	|-List<cManyMatchesBatch>.get_Item
	|-List<cMatch.GradientColour>.get_Item
	|-List<cMatchSection>.get_Item
	|-List<cMatchSetup.cCorner>.get_Item
	|-List<cMatchSetup.cCornerPlayer>.get_Item
	|-List<cMatchSetup.cCornerPos>.get_Item
	|-List<cNearest>.get_Item
	|-List<cNewComm>.get_Item
	|-List<cPerson>.get_Item
	|-List<cPlayer.FormationMarking>.get_Item
	|-List<cPlayer.cOpponent>.get_Item
	|-List<cPlayer>.get_Item
	|-List<cPlayerAction>.get_Item
	|-List<cPlayerAnimation>.get_Item
	|-List<cPlayerState>.get_Item
	|-List<cRotSection>.get_Item
	|-List<cRun>.get_Item
	|-List<cRunSection>.get_Item
	|-List<cScoreArrayData>.get_Item
	|-List<cScorerInfo>.get_Item
	|-List<cSpaceBallResult>.get_Item
	|-List<cState>.get_Item
	|-List<cStoppage>.get_Item
	|-List<cSubStats>.get_Item
	|-List<cTactics>.get_Item
	|-List<p3d>.get_Item
	|-List<v2d>.get_Item
	|-List<v3d>.get_Item
	|-List<AggregateException>.get_Item
	|-List<Directory.SearchData>.get_Item
	|-List<LocalDataStore>.get_Item
	|-List<object>.get_Item
	|-List<ExceptionDispatchInfo>.get_Item
	|-List<IContextProperty>.get_Item
	|-List<Claim>.get_Item
	|-List<string>.get_Item
	|-List<Timer>.get_Item
	|-List<Type>.get_Item
	|-List<TypeSpec>.get_Item
	|
	|-RVA: 0x1E613D0 Offset: 0x1E613D0 VA: 0x1E613D0
	|-List<BidStackData>.get_Item
	|
	|-RVA: 0x1E6494C Offset: 0x1E6494C VA: 0x1E6494C
	|-List<ButtonInfo>.get_Item
	|
	|-RVA: 0x2AB85E8 Offset: 0x2AB85E8 VA: 0x2AB85E8
	|-List<ChallengeOptional>.get_Item
	|-List<ClubConfidenceConstants.ConfidenceHighlight>.get_Item
	|-List<ClubObjectiveSubType>.get_Item
	|-List<InboxScreen.BarType>.get_Item
	|-List<MessageID>.get_Item
	|-List<RegexOptions>.get_Item
	|-List<Tactics.PlayerRoles>.get_Item
	|-List<TacticsController.TacticsInstructionRole>.get_Item
	|-List<Training.TrainingSession>.get_Item
	|-List<cPlayer.Foot>.get_Item
	|-List<ePlayerSquadStatus>.get_Item
	|-List<Int32Enum>.get_Item
	|
	|-RVA: 0x1E67AA8 Offset: 0x1E67AA8 VA: 0x1E67AA8
	|-List<CandleChartData.CandleValue>.get_Item
	|
	|-RVA: 0x1E6B014 Offset: 0x1E6B014 VA: 0x1E6B014
	|-List<DoubleVector2>.get_Item
	|
	|-RVA: 0x1E6E150 Offset: 0x1E6E150 VA: 0x1E6E150
	|-List<DoubleVector3>.get_Item
	|
	|-RVA: 0x29D9BE0 Offset: 0x29D9BE0 VA: 0x29D9BE0
	|-List<CameraState.CustomBlendable>.get_Item
	|
	|-RVA: 0x29DFD90 Offset: 0x29DFD90 VA: 0x29DFD90
	|-List<CinemachineStateDrivenCamera.HashPair>.get_Item
	|
	|-RVA: 0x29E2E08 Offset: 0x29E2E08 VA: 0x29E2E08
	|-List<CupTeamsInfo>.get_Item
	|
	|-RVA: 0x29E608C Offset: 0x29E608C VA: 0x29E608C
	|-List<GifImageDesc>.get_Item
	|
	|-RVA: 0x29E95FC Offset: 0x29E95FC VA: 0x29E95FC
	|-List<LeagueWeekNumInfo>.get_Item
	|
	|-RVA: 0x29EC690 Offset: 0x29EC690 VA: 0x29EC690
	|-List<JsonPosition>.get_Item
	|
	|-RVA: 0x29B9818 Offset: 0x29B9818 VA: 0x29B9818
	|-List<BIHNode>.get_Item
	|
	|-RVA: 0x29BCDAC Offset: 0x29BCDAC VA: 0x29BCDAC
	|-List<DFNode>.get_Item
	|
	|-RVA: 0x29C0340 Offset: 0x29C0340 VA: 0x29C0340
	|-List<HalfEdgeMesh.Face>.get_Item
	|
	|-RVA: 0x29C33D4 Offset: 0x29C33D4 VA: 0x29C33D4
	|-List<HalfEdgeMesh.HalfEdge>.get_Item
	|
	|-RVA: 0x29C6968 Offset: 0x29C6968 VA: 0x29C6968
	|-List<HalfEdgeMesh.Vertex>.get_Item
	|
	|-RVA: 0x29C9EE8 Offset: 0x29C9EE8 VA: 0x29C9EE8
	|-List<StructuralConstraint>.get_Item
	|
	|-RVA: 0x29D03E8 Offset: 0x29D03E8 VA: 0x29D03E8
	|-List<SQLiteConnection.IndexedColumn>.get_Item
	|
	|-RVA: 0x29F0C04 Offset: 0x29F0C04 VA: 0x29F0C04
	|-List<bool>.get_Item
	|
	|-RVA: 0x29F3CC0 Offset: 0x29F3CC0 VA: 0x29F3CC0
	|-List<byte>.get_Item
	|
	|-RVA: 0x295E108 Offset: 0x295E108 VA: 0x295E108
	|-List<KeyValuePair<Action, float>>.get_Item
	|-List<KeyValuePair<object, float>>.get_Item
	|
	|-RVA: 0x2A00064 Offset: 0x2A00064 VA: 0x2A00064
	|-List<KeyValuePair<short, Club>>.get_Item
	|-List<KeyValuePair<short, object>>.get_Item
	|
	|-RVA: 0x2954E04 Offset: 0x2954E04 VA: 0x2954E04
	|-List<KeyValuePair<int, ContinentalComp>>.get_Item
	|-List<KeyValuePair<int, CupData>>.get_Item
	|-List<KeyValuePair<int, LeagueData>>.get_Item
	|-List<KeyValuePair<int, PlayerData>>.get_Item
	|-List<KeyValuePair<int, List<int>>>.get_Item
	|-List<KeyValuePair<int, string>>.get_Item
	|-List<KeyValuePair<int, object>>.get_Item
	|
	|-RVA: 0x2951D84 Offset: 0x2951D84 VA: 0x2951D84
	|-List<KeyValuePair<int, int>>.get_Item
	|
	|-RVA: 0x2957F40 Offset: 0x2957F40 VA: 0x2957F40
	|-List<KeyValuePair<int, float>>.get_Item
	|
	|-RVA: 0x2961244 Offset: 0x2961244 VA: 0x2961244
	|-List<KeyValuePair<float, int>>.get_Item
	|
	|-RVA: 0x29642B8 Offset: 0x29642B8 VA: 0x29642B8
	|-List<DateTime>.get_Item
	|
	|-RVA: 0x2AAC314 Offset: 0x2AAC314 VA: 0x2AAC314
	|-List<double>.get_Item
	|
	|-RVA: 0x2AB2500 Offset: 0x2AB2500 VA: 0x2AB2500
	|-List<short>.get_Item
	|
	|-RVA: 0x2AB5574 Offset: 0x2AB5574 VA: 0x2AB5574
	|-List<int>.get_Item
	|
	|-RVA: 0x2ABB65C Offset: 0x2ABB65C VA: 0x2ABB65C
	|-List<long>.get_Item
	|
	|-RVA: 0x2A4CD60 Offset: 0x2A4CD60 VA: 0x2A4CD60
	|-List<sbyte>.get_Item
	|
	|-RVA: 0x2A4FDF0 Offset: 0x2A4FDF0 VA: 0x2A4FDF0
	|-List<float>.get_Item
	|
	|-RVA: 0x2A58F7C Offset: 0x2A58F7C VA: 0x2A58F7C
	|-List<uint>.get_Item
	|
	|-RVA: 0x2A6574C Offset: 0x2A6574C VA: 0x2A6574C
	|-List<RangePositionInfo>.get_Item
	|
	|-RVA: 0x28C3134 Offset: 0x28C3134 VA: 0x28C3134
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.get_Item
	|
	|-RVA: 0x28C984C Offset: 0x28C984C VA: 0x28C984C
	|-List<Settings.NotificationProfile>.get_Item
	|
	|-RVA: 0x28CCE98 Offset: 0x28CCE98 VA: 0x28CCE98
	|-List<AnimatorClipInfo>.get_Item
	|
	|-RVA: 0x28CFF18 Offset: 0x28CFF18 VA: 0x28CFF18
	|-List<BeforeRenderHelper.OrderBlock>.get_Item
	|
	|-RVA: 0x28D3054 Offset: 0x28D3054 VA: 0x28D3054
	|-List<Color32>.get_Item
	|
	|-RVA: 0x28D60D4 Offset: 0x28D60D4 VA: 0x28D60D4
	|-List<Color>.get_Item
	|
	|-RVA: 0x28D9324 Offset: 0x28D9324 VA: 0x28D9324
	|-List<RaycastResult>.get_Item
	|
	|-RVA: 0x293B464 Offset: 0x293B464 VA: 0x293B464
	|-List<ShadowUtility.Edge>.get_Item
	|
	|-RVA: 0x2948664 Offset: 0x2948664 VA: 0x2948664
	|-List<Playable>.get_Item
	|
	|-RVA: 0x294EB54 Offset: 0x294EB54 VA: 0x294EB54
	|-List<Quaternion>.get_Item
	|
	|-RVA: 0x297BB40 Offset: 0x297BB40 VA: 0x297BB40
	|-List<ShaderTagId>.get_Item
	|
	|-RVA: 0x297EBD0 Offset: 0x297EBD0 VA: 0x297EBD0
	|-List<GlyphRect>.get_Item
	|
	|-RVA: 0x2981D30 Offset: 0x2981D30 VA: 0x2981D30
	|-List<AnimationOutputWeightProcessor.WeightInfo>.get_Item
	|
	|-RVA: 0x298BE30 Offset: 0x298BE30 VA: 0x298BE30
	|-List<TimeNotificationBehaviour.NotificationEntry>.get_Item
	|
	|-RVA: 0x26321F4 Offset: 0x26321F4 VA: 0x26321F4
	|-List<UIVertex>.get_Item
	|
	|-RVA: 0x2635830 Offset: 0x2635830 VA: 0x2635830
	|-List<UnitySynchronizationContext.WorkRequest>.get_Item
	|
	|-RVA: 0x2638DA0 Offset: 0x2638DA0 VA: 0x2638DA0
	|-List<Vector2>.get_Item
	|
	|-RVA: 0x263BED8 Offset: 0x263BED8 VA: 0x263BED8
	|-List<Vector3>.get_Item
	|
	|-RVA: 0x263F130 Offset: 0x263F130 VA: 0x263F130
	|-List<Vector4>.get_Item
	|
	|-RVA: 0x29D3544 Offset: 0x29D3544 VA: 0x29D3544
	|-List<MixedSeriesGenericValue>.get_Item
	|
	|-RVA: 0x29D6B60 Offset: 0x29D6B60 VA: 0x29D6B60
	|-List<ChosenLeague.ClubValue>.get_Item
	|
	|-RVA: 0x29DCD1C Offset: 0x29DCD1C VA: 0x29DCD1C
	|-List<CinemachineClearShot.Pair>.get_Item
	|
	|-RVA: 0x29B66BC Offset: 0x29B66BC VA: 0x29B66BC
	|-List<StructMultiKey<object, object>>.get_Item
	|
	|-RVA: 0x29CD03C Offset: 0x29CD03C VA: 0x29CD03C
	|-List<PlayerConcernDebug.ClubConcernCount>.get_Item
	|
	|-RVA: 0x29F6D54 Offset: 0x29F6D54 VA: 0x29F6D54
	|-List<char>.get_Item
	|
	|-RVA: 0x29F9DD4 Offset: 0x29F9DD4 VA: 0x29F9DD4
	|-List<DictionaryEntry>.get_Item
	|
	|-RVA: 0x29FCF1C Offset: 0x29FCF1C VA: 0x29FCF1C
	|-List<KeyValuePair<DateTime, object>>.get_Item
	|-List<KeyValuePair<DateTime, TimeType>>.get_Item
	|
	|-RVA: 0x2A031A0 Offset: 0x2A031A0 VA: 0x2A031A0
	|-List<KeyValuePair<int, byte>>.get_Item
	|
	|-RVA: 0x2A06220 Offset: 0x2A06220 VA: 0x2A06220
	|-List<KeyValuePair<int, DateTime>>.get_Item
	|
	|-RVA: 0x2A0935C Offset: 0x2A0935C VA: 0x2A0935C
	|-List<KeyValuePair<int, short>>.get_Item
	|
	|-RVA: 0x295AFC0 Offset: 0x295AFC0 VA: 0x295AFC0
	|-List<KeyValuePair<object, object>>.get_Item
	|
	|-RVA: 0x2967338 Offset: 0x2967338 VA: 0x2967338
	|-List<DateTimeOffset>.get_Item
	|
	|-RVA: 0x296A480 Offset: 0x296A480 VA: 0x296A480
	|-List<Decimal>.get_Item
	|
	|-RVA: 0x2AAF3C4 Offset: 0x2AAF3C4 VA: 0x2AAF3C4
	|-List<ZipGenericExtraField>.get_Item
	|
	|-RVA: 0x2ABE6D0 Offset: 0x2ABE6D0 VA: 0x2ABE6D0
	|-List<IntPtr>.get_Item
	|
	|-RVA: 0x2AC1750 Offset: 0x2AC1750 VA: 0x2AC1750
	|-List<InterpretedFrameInfo>.get_Item
	|
	|-RVA: 0x2A52E94 Offset: 0x2A52E94 VA: 0x2A52E94
	|-List<TimeSpan>.get_Item
	|
	|-RVA: 0x2A55F08 Offset: 0x2A55F08 VA: 0x2A55F08
	|-List<ushort>.get_Item
	|
	|-RVA: 0x2A5BFF0 Offset: 0x2A5BFF0 VA: 0x2A5BFF0
	|-List<ulong>.get_Item
	|
	|-RVA: 0x2A5F070 Offset: 0x2A5F070 VA: 0x2A5F070
	|-List<ValueTuple<int, object>>.get_Item
	|
	|-RVA: 0x2A621CC Offset: 0x2A621CC VA: 0x2A621CC
	|-List<ValueTuple<object, ValueTuple<object, int>>>.get_Item
	|
	|-RVA: 0x28C6290 Offset: 0x28C6290 VA: 0x28C6290
	|-List<TexturePacker.SpriteData>.get_Item
	|
	|-RVA: 0x28DC94C Offset: 0x28DC94C VA: 0x28DC94C
	|-List<RenderGraphMutableResource>.get_Item
	|
	|-RVA: 0x2934E3C Offset: 0x2934E3C VA: 0x2934E3C
	|-List<RenderGraphResource>.get_Item
	|
	|-RVA: 0x2937ED0 Offset: 0x2937ED0 VA: 0x2937ED0
	|-List<ContourVertex>.get_Item
	|
	|-RVA: 0x293E9D4 Offset: 0x293E9D4 VA: 0x293E9D4
	|-List<GradientAlphaKey>.get_Item
	|
	|-RVA: 0x2941B30 Offset: 0x2941B30 VA: 0x2941B30
	|-List<GradientColorKey>.get_Item
	|
	|-RVA: 0x29450C4 Offset: 0x29450C4 VA: 0x29450C4
	|-List<Matrix4x4>.get_Item
	|
	|-RVA: 0x294B7B8 Offset: 0x294B7B8 VA: 0x294B7B8
	|-List<PlayableBinding>.get_Item
	|
	|-RVA: 0x2978588 Offset: 0x2978588 VA: 0x2978588
	|-List<RaycastHit2D>.get_Item
	|
	|-RVA: 0x2985308 Offset: 0x2985308 VA: 0x2985308
	|-List<IntervalTreeNode>.get_Item
	|
	|-RVA: 0x298889C Offset: 0x298889C VA: 0x298889C
	|-List<IntervalTree.Entry<object>>.get_Item
	|
	|-RVA: 0x298F3A0 Offset: 0x298F3A0 VA: 0x298F3A0
	|-List<UICharInfo>.get_Item
	|
	|-RVA: 0x2992608 Offset: 0x2992608 VA: 0x2992608
	|-List<UILineInfo>.get_Item
	|
	|-RVA: 0x2642380 Offset: 0x2642380 VA: 0x2642380
	|-List<paragraph>.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void set_Item(int index, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2AC48CC Offset: 0x2AC48CC VA: 0x2AC48CC
	|-List<AwardsContainer>.set_Item
	|-List<CareerEntry>.set_Item
	|-List<DoubleVector4>.set_Item
	|-List<ContinentalSeasonLogDictionary>.set_Item
	|-List<ES2SpreadsheetRow>.set_Item
	|-List<FixtureSet>.set_Item
	|-List<ManagedAttributes>.set_Item
	|-List<ManagedRating>.set_Item
	|-List<Manager>.set_Item
	|-List<Expr>.set_Item
	|-List<PlayerForBestTeam>.set_Item
	|-List<RatingBanding>.set_Item
	|-List<SeasonLog>.set_Item
	|-List<JSONNode>.set_Item
	|-List<Instruction>.set_Item
	|-List<object>.set_Item
	|-List<PropertyInfo>.set_Item
	|-List<string>.set_Item
	|-List<RegexCharClass.SingleRange>.set_Item
	|-List<RegexNode>.set_Item
	|-List<TransferWindow>.set_Item
	|-List<JSONNode>.set_Item
	|-List<ReceivedNotification>.set_Item
	|-List<UnityEvent>.set_Item
	|-List<ProductDescription>.set_Item
	|-List<ScriptableRenderPass>.set_Item
	|-List<Volume>.set_Item
	|-List<ScriptableObject>.set_Item
	|-List<SignalAsset>.set_Item
	|
	|-RVA: 0x1E61430 Offset: 0x1E61430 VA: 0x1E61430
	|-List<BidStackData>.set_Item
	|
	|-RVA: 0x1E6498C Offset: 0x1E6498C VA: 0x1E6498C
	|-List<ButtonInfo>.set_Item
	|
	|-RVA: 0x1E67B08 Offset: 0x1E67B08 VA: 0x1E67B08
	|-List<CandleChartData.CandleValue>.set_Item
	|
	|-RVA: 0x1E6B054 Offset: 0x1E6B054 VA: 0x1E6B054
	|-List<DoubleVector2>.set_Item
	|
	|-RVA: 0x1E6E19C Offset: 0x1E6E19C VA: 0x1E6E19C
	|-List<DoubleVector3>.set_Item
	|
	|-RVA: 0x29D35A0 Offset: 0x29D35A0 VA: 0x29D35A0
	|-List<MixedSeriesGenericValue>.set_Item
	|
	|-RVA: 0x29D6BA0 Offset: 0x29D6BA0 VA: 0x29D6BA0
	|-List<ChosenLeague.ClubValue>.set_Item
	|
	|-RVA: 0x29D9C20 Offset: 0x29D9C20 VA: 0x29D9C20
	|-List<CameraState.CustomBlendable>.set_Item
	|
	|-RVA: 0x29DCD5C Offset: 0x29DCD5C VA: 0x29DCD5C
	|-List<CinemachineClearShot.Pair>.set_Item
	|
	|-RVA: 0x29DFDD0 Offset: 0x29DFDD0 VA: 0x29DFDD0
	|-List<CinemachineStateDrivenCamera.HashPair>.set_Item
	|
	|-RVA: 0x29E2E58 Offset: 0x29E2E58 VA: 0x29E2E58
	|-List<CupTeamsInfo>.set_Item
	|
	|-RVA: 0x29E60EC Offset: 0x29E60EC VA: 0x29E60EC
	|-List<GifImageDesc>.set_Item
	|
	|-RVA: 0x29E963C Offset: 0x29E963C VA: 0x29E963C
	|-List<LeagueWeekNumInfo>.set_Item
	|
	|-RVA: 0x29EC6F0 Offset: 0x29EC6F0 VA: 0x29EC6F0
	|-List<JsonPosition>.set_Item
	|
	|-RVA: 0x29B66FC Offset: 0x29B66FC VA: 0x29B66FC
	|-List<StructMultiKey<object, object>>.set_Item
	|
	|-RVA: 0x29B9878 Offset: 0x29B9878 VA: 0x29B9878
	|-List<BIHNode>.set_Item
	|
	|-RVA: 0x29BCE08 Offset: 0x29BCE08 VA: 0x29BCE08
	|-List<DFNode>.set_Item
	|
	|-RVA: 0x29C0380 Offset: 0x29C0380 VA: 0x29C0380
	|-List<HalfEdgeMesh.Face>.set_Item
	|
	|-RVA: 0x29C3434 Offset: 0x29C3434 VA: 0x29C3434
	|-List<HalfEdgeMesh.HalfEdge>.set_Item
	|
	|-RVA: 0x29C69C8 Offset: 0x29C69C8 VA: 0x29C69C8
	|-List<HalfEdgeMesh.Vertex>.set_Item
	|
	|-RVA: 0x29C9F28 Offset: 0x29C9F28 VA: 0x29C9F28
	|-List<StructuralConstraint>.set_Item
	|
	|-RVA: 0x29CD090 Offset: 0x29CD090 VA: 0x29CD090
	|-List<PlayerConcernDebug.ClubConcernCount>.set_Item
	|
	|-RVA: 0x29D0428 Offset: 0x29D0428 VA: 0x29D0428
	|-List<SQLiteConnection.IndexedColumn>.set_Item
	|
	|-RVA: 0x29F0C44 Offset: 0x29F0C44 VA: 0x29F0C44
	|-List<bool>.set_Item
	|
	|-RVA: 0x29F3D00 Offset: 0x29F3D00 VA: 0x29F3D00
	|-List<byte>.set_Item
	|
	|-RVA: 0x29F6D94 Offset: 0x29F6D94 VA: 0x29F6D94
	|-List<char>.set_Item
	|
	|-RVA: 0x29F9E14 Offset: 0x29F9E14 VA: 0x29F9E14
	|-List<DictionaryEntry>.set_Item
	|
	|-RVA: 0x295E148 Offset: 0x295E148 VA: 0x295E148
	|-List<KeyValuePair<Action, float>>.set_Item
	|-List<KeyValuePair<object, float>>.set_Item
	|
	|-RVA: 0x29FCF5C Offset: 0x29FCF5C VA: 0x29FCF5C
	|-List<KeyValuePair<DateTime, object>>.set_Item
	|
	|-RVA: 0x2A000A4 Offset: 0x2A000A4 VA: 0x2A000A4
	|-List<KeyValuePair<short, object>>.set_Item
	|
	|-RVA: 0x2A031E0 Offset: 0x2A031E0 VA: 0x2A031E0
	|-List<KeyValuePair<int, byte>>.set_Item
	|
	|-RVA: 0x2A06260 Offset: 0x2A06260 VA: 0x2A06260
	|-List<KeyValuePair<int, DateTime>>.set_Item
	|
	|-RVA: 0x2A0939C Offset: 0x2A0939C VA: 0x2A0939C
	|-List<KeyValuePair<int, short>>.set_Item
	|
	|-RVA: 0x2951DC4 Offset: 0x2951DC4 VA: 0x2951DC4
	|-List<KeyValuePair<int, int>>.set_Item
	|
	|-RVA: 0x2954E44 Offset: 0x2954E44 VA: 0x2954E44
	|-List<KeyValuePair<int, object>>.set_Item
	|
	|-RVA: 0x2957F80 Offset: 0x2957F80 VA: 0x2957F80
	|-List<KeyValuePair<int, float>>.set_Item
	|
	|-RVA: 0x295B000 Offset: 0x295B000 VA: 0x295B000
	|-List<KeyValuePair<object, object>>.set_Item
	|
	|-RVA: 0x2961284 Offset: 0x2961284 VA: 0x2961284
	|-List<KeyValuePair<float, int>>.set_Item
	|
	|-RVA: 0x29642F8 Offset: 0x29642F8 VA: 0x29642F8
	|-List<DateTime>.set_Item
	|
	|-RVA: 0x2967378 Offset: 0x2967378 VA: 0x2967378
	|-List<DateTimeOffset>.set_Item
	|
	|-RVA: 0x296A4C0 Offset: 0x296A4C0 VA: 0x296A4C0
	|-List<Decimal>.set_Item
	|
	|-RVA: 0x2AAC354 Offset: 0x2AAC354 VA: 0x2AAC354
	|-List<double>.set_Item
	|
	|-RVA: 0x2AAF404 Offset: 0x2AAF404 VA: 0x2AAF404
	|-List<ZipGenericExtraField>.set_Item
	|
	|-RVA: 0x2AB2540 Offset: 0x2AB2540 VA: 0x2AB2540
	|-List<short>.set_Item
	|
	|-RVA: 0x2AB55B4 Offset: 0x2AB55B4 VA: 0x2AB55B4
	|-List<int>.set_Item
	|
	|-RVA: 0x2AB8628 Offset: 0x2AB8628 VA: 0x2AB8628
	|-List<Int32Enum>.set_Item
	|-List<Training.TrainingSession>.set_Item
	|
	|-RVA: 0x2ABB69C Offset: 0x2ABB69C VA: 0x2ABB69C
	|-List<long>.set_Item
	|
	|-RVA: 0x2ABE710 Offset: 0x2ABE710 VA: 0x2ABE710
	|-List<IntPtr>.set_Item
	|
	|-RVA: 0x2AC1790 Offset: 0x2AC1790 VA: 0x2AC1790
	|-List<InterpretedFrameInfo>.set_Item
	|
	|-RVA: 0x2A4CDA0 Offset: 0x2A4CDA0 VA: 0x2A4CDA0
	|-List<sbyte>.set_Item
	|
	|-RVA: 0x2A4FE30 Offset: 0x2A4FE30 VA: 0x2A4FE30
	|-List<float>.set_Item
	|
	|-RVA: 0x2A52ED4 Offset: 0x2A52ED4 VA: 0x2A52ED4
	|-List<TimeSpan>.set_Item
	|
	|-RVA: 0x2A55F48 Offset: 0x2A55F48 VA: 0x2A55F48
	|-List<ushort>.set_Item
	|
	|-RVA: 0x2A58FBC Offset: 0x2A58FBC VA: 0x2A58FBC
	|-List<uint>.set_Item
	|
	|-RVA: 0x2A5C030 Offset: 0x2A5C030 VA: 0x2A5C030
	|-List<ulong>.set_Item
	|
	|-RVA: 0x2A5F0B0 Offset: 0x2A5F0B0 VA: 0x2A5F0B0
	|-List<ValueTuple<int, object>>.set_Item
	|
	|-RVA: 0x2A6222C Offset: 0x2A6222C VA: 0x2A6222C
	|-List<ValueTuple<object, ValueTuple<object, int>>>.set_Item
	|
	|-RVA: 0x2A6578C Offset: 0x2A6578C VA: 0x2A6578C
	|-List<RangePositionInfo>.set_Item
	|
	|-RVA: 0x28C3174 Offset: 0x28C3174 VA: 0x28C3174
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.set_Item
	|
	|-RVA: 0x28C62EC Offset: 0x28C62EC VA: 0x28C62EC
	|-List<TexturePacker.SpriteData>.set_Item
	|
	|-RVA: 0x28C98A8 Offset: 0x28C98A8 VA: 0x28C98A8
	|-List<Settings.NotificationProfile>.set_Item
	|
	|-RVA: 0x28CCED8 Offset: 0x28CCED8 VA: 0x28CCED8
	|-List<AnimatorClipInfo>.set_Item
	|
	|-RVA: 0x28CFF58 Offset: 0x28CFF58 VA: 0x28CFF58
	|-List<BeforeRenderHelper.OrderBlock>.set_Item
	|
	|-RVA: 0x28D3094 Offset: 0x28D3094 VA: 0x28D3094
	|-List<Color32>.set_Item
	|
	|-RVA: 0x28D6118 Offset: 0x28D6118 VA: 0x28D6118
	|-List<Color>.set_Item
	|
	|-RVA: 0x28D9380 Offset: 0x28D9380 VA: 0x28D9380
	|-List<RaycastResult>.set_Item
	|
	|-RVA: 0x28DC998 Offset: 0x28DC998 VA: 0x28DC998
	|-List<RenderGraphMutableResource>.set_Item
	|
	|-RVA: 0x2934E7C Offset: 0x2934E7C VA: 0x2934E7C
	|-List<RenderGraphResource>.set_Item
	|
	|-RVA: 0x2937F30 Offset: 0x2937F30 VA: 0x2937F30
	|-List<ContourVertex>.set_Item
	|
	|-RVA: 0x293B4C4 Offset: 0x293B4C4 VA: 0x293B4C4
	|-List<ShadowUtility.Edge>.set_Item
	|
	|-RVA: 0x293EA14 Offset: 0x293EA14 VA: 0x293EA14
	|-List<GradientAlphaKey>.set_Item
	|
	|-RVA: 0x2941B90 Offset: 0x2941B90 VA: 0x2941B90
	|-List<GradientColorKey>.set_Item
	|
	|-RVA: 0x2945120 Offset: 0x2945120 VA: 0x2945120
	|-List<Matrix4x4>.set_Item
	|
	|-RVA: 0x29486A4 Offset: 0x29486A4 VA: 0x29486A4
	|-List<Playable>.set_Item
	|
	|-RVA: 0x294B80C Offset: 0x294B80C VA: 0x294B80C
	|-List<PlayableBinding>.set_Item
	|
	|-RVA: 0x294EB98 Offset: 0x294EB98 VA: 0x294EB98
	|-List<Quaternion>.set_Item
	|
	|-RVA: 0x29785E8 Offset: 0x29785E8 VA: 0x29785E8
	|-List<RaycastHit2D>.set_Item
	|
	|-RVA: 0x297BB80 Offset: 0x297BB80 VA: 0x297BB80
	|-List<ShaderTagId>.set_Item
	|
	|-RVA: 0x297EC10 Offset: 0x297EC10 VA: 0x297EC10
	|-List<GlyphRect>.set_Item
	|
	|-RVA: 0x2981D90 Offset: 0x2981D90 VA: 0x2981D90
	|-List<AnimationOutputWeightProcessor.WeightInfo>.set_Item
	|
	|-RVA: 0x2985368 Offset: 0x2985368 VA: 0x2985368
	|-List<IntervalTreeNode>.set_Item
	|
	|-RVA: 0x29888FC Offset: 0x29888FC VA: 0x29888FC
	|-List<IntervalTree.Entry<object>>.set_Item
	|
	|-RVA: 0x298BE90 Offset: 0x298BE90 VA: 0x298BE90
	|-List<TimeNotificationBehaviour.NotificationEntry>.set_Item
	|
	|-RVA: 0x298F3EC Offset: 0x298F3EC VA: 0x298F3EC
	|-List<UICharInfo>.set_Item
	|
	|-RVA: 0x2992648 Offset: 0x2992648 VA: 0x2992648
	|-List<UILineInfo>.set_Item
	|
	|-RVA: 0x2632250 Offset: 0x2632250 VA: 0x2632250
	|-List<UIVertex>.set_Item
	|
	|-RVA: 0x2635890 Offset: 0x2635890 VA: 0x2635890
	|-List<UnitySynchronizationContext.WorkRequest>.set_Item
	|
	|-RVA: 0x2638DE0 Offset: 0x2638DE0 VA: 0x2638DE0
	|-List<Vector2>.set_Item
	|
	|-RVA: 0x263BF24 Offset: 0x263BF24 VA: 0x263BF24
	|-List<Vector3>.set_Item
	|
	|-RVA: 0x263F174 Offset: 0x263F174 VA: 0x263F174
	|-List<Vector4>.set_Item
	|
	|-RVA: 0x26423E0 Offset: 0x26423E0 VA: 0x26423E0
	|-List<paragraph>.set_Item
	*/

	// RVA: -1 Offset: -1
	private static bool IsCompatibleObject(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E614E0 Offset: 0x1E614E0 VA: 0x1E614E0
	|-List<BidStackData>.IsCompatibleObject
	|
	|-RVA: 0x1E64A0C Offset: 0x1E64A0C VA: 0x1E64A0C
	|-List<ButtonInfo>.IsCompatibleObject
	|
	|-RVA: 0x1E67BB8 Offset: 0x1E67BB8 VA: 0x1E67BB8
	|-List<CandleChartData.CandleValue>.IsCompatibleObject
	|
	|-RVA: 0x1E6B0D4 Offset: 0x1E6B0D4 VA: 0x1E6B0D4
	|-List<DoubleVector2>.IsCompatibleObject
	|
	|-RVA: 0x1E6E230 Offset: 0x1E6E230 VA: 0x1E6E230
	|-List<DoubleVector3>.IsCompatibleObject
	|
	|-RVA: 0x29D3650 Offset: 0x29D3650 VA: 0x29D3650
	|-List<MixedSeriesGenericValue>.IsCompatibleObject
	|
	|-RVA: 0x29D6C18 Offset: 0x29D6C18 VA: 0x29D6C18
	|-List<ChosenLeague.ClubValue>.IsCompatibleObject
	|
	|-RVA: 0x29D9CA0 Offset: 0x29D9CA0 VA: 0x29D9CA0
	|-List<CameraState.CustomBlendable>.IsCompatibleObject
	|
	|-RVA: 0x29DCDD4 Offset: 0x29DCDD4 VA: 0x29DCDD4
	|-List<CinemachineClearShot.Pair>.IsCompatibleObject
	|
	|-RVA: 0x29DFE48 Offset: 0x29DFE48 VA: 0x29DFE48
	|-List<CinemachineStateDrivenCamera.HashPair>.IsCompatibleObject
	|
	|-RVA: 0x29E2EDC Offset: 0x29E2EDC VA: 0x29E2EDC
	|-List<CupTeamsInfo>.IsCompatibleObject
	|
	|-RVA: 0x29E619C Offset: 0x29E619C VA: 0x29E619C
	|-List<GifImageDesc>.IsCompatibleObject
	|
	|-RVA: 0x29E96B4 Offset: 0x29E96B4 VA: 0x29E96B4
	|-List<LeagueWeekNumInfo>.IsCompatibleObject
	|
	|-RVA: 0x29EC7A0 Offset: 0x29EC7A0 VA: 0x29EC7A0
	|-List<JsonPosition>.IsCompatibleObject
	|
	|-RVA: 0x29B677C Offset: 0x29B677C VA: 0x29B677C
	|-List<StructMultiKey<object, object>>.IsCompatibleObject
	|
	|-RVA: 0x29B9928 Offset: 0x29B9928 VA: 0x29B9928
	|-List<BIHNode>.IsCompatibleObject
	|
	|-RVA: 0x29BCEB8 Offset: 0x29BCEB8 VA: 0x29BCEB8
	|-List<DFNode>.IsCompatibleObject
	|
	|-RVA: 0x29C03F8 Offset: 0x29C03F8 VA: 0x29C03F8
	|-List<HalfEdgeMesh.Face>.IsCompatibleObject
	|
	|-RVA: 0x29C34E4 Offset: 0x29C34E4 VA: 0x29C34E4
	|-List<HalfEdgeMesh.HalfEdge>.IsCompatibleObject
	|
	|-RVA: 0x29C6A78 Offset: 0x29C6A78 VA: 0x29C6A78
	|-List<HalfEdgeMesh.Vertex>.IsCompatibleObject
	|
	|-RVA: 0x29C9FA8 Offset: 0x29C9FA8 VA: 0x29C9FA8
	|-List<StructuralConstraint>.IsCompatibleObject
	|
	|-RVA: 0x29CD128 Offset: 0x29CD128 VA: 0x29CD128
	|-List<PlayerConcernDebug.ClubConcernCount>.IsCompatibleObject
	|
	|-RVA: 0x29D04A8 Offset: 0x29D04A8 VA: 0x29D04A8
	|-List<SQLiteConnection.IndexedColumn>.IsCompatibleObject
	|
	|-RVA: 0x29F0CC0 Offset: 0x29F0CC0 VA: 0x29F0CC0
	|-List<bool>.IsCompatibleObject
	|
	|-RVA: 0x29F3D78 Offset: 0x29F3D78 VA: 0x29F3D78
	|-List<byte>.IsCompatibleObject
	|
	|-RVA: 0x29F6E0C Offset: 0x29F6E0C VA: 0x29F6E0C
	|-List<char>.IsCompatibleObject
	|
	|-RVA: 0x29F9E94 Offset: 0x29F9E94 VA: 0x29F9E94
	|-List<DictionaryEntry>.IsCompatibleObject
	|
	|-RVA: 0x29FCFDC Offset: 0x29FCFDC VA: 0x29FCFDC
	|-List<KeyValuePair<DateTime, object>>.IsCompatibleObject
	|
	|-RVA: 0x2A00124 Offset: 0x2A00124 VA: 0x2A00124
	|-List<KeyValuePair<short, object>>.IsCompatibleObject
	|
	|-RVA: 0x2A03258 Offset: 0x2A03258 VA: 0x2A03258
	|-List<KeyValuePair<int, byte>>.IsCompatibleObject
	|
	|-RVA: 0x2A062E0 Offset: 0x2A062E0 VA: 0x2A062E0
	|-List<KeyValuePair<int, DateTime>>.IsCompatibleObject
	|
	|-RVA: 0x2A09414 Offset: 0x2A09414 VA: 0x2A09414
	|-List<KeyValuePair<int, short>>.IsCompatibleObject
	|
	|-RVA: 0x2951E3C Offset: 0x2951E3C VA: 0x2951E3C
	|-List<KeyValuePair<int, int>>.IsCompatibleObject
	|
	|-RVA: 0x2954EC4 Offset: 0x2954EC4 VA: 0x2954EC4
	|-List<KeyValuePair<int, object>>.IsCompatibleObject
	|
	|-RVA: 0x2957FF8 Offset: 0x2957FF8 VA: 0x2957FF8
	|-List<KeyValuePair<int, float>>.IsCompatibleObject
	|
	|-RVA: 0x295B080 Offset: 0x295B080 VA: 0x295B080
	|-List<KeyValuePair<object, object>>.IsCompatibleObject
	|
	|-RVA: 0x295E1C8 Offset: 0x295E1C8 VA: 0x295E1C8
	|-List<KeyValuePair<object, float>>.IsCompatibleObject
	|
	|-RVA: 0x29612FC Offset: 0x29612FC VA: 0x29612FC
	|-List<KeyValuePair<float, int>>.IsCompatibleObject
	|
	|-RVA: 0x2964370 Offset: 0x2964370 VA: 0x2964370
	|-List<DateTime>.IsCompatibleObject
	|
	|-RVA: 0x29673F8 Offset: 0x29673F8 VA: 0x29673F8
	|-List<DateTimeOffset>.IsCompatibleObject
	|
	|-RVA: 0x296A540 Offset: 0x296A540 VA: 0x296A540
	|-List<Decimal>.IsCompatibleObject
	|
	|-RVA: 0x2AAC3CC Offset: 0x2AAC3CC VA: 0x2AAC3CC
	|-List<double>.IsCompatibleObject
	|
	|-RVA: 0x2AAF484 Offset: 0x2AAF484 VA: 0x2AAF484
	|-List<ZipGenericExtraField>.IsCompatibleObject
	|
	|-RVA: 0x2AB25B8 Offset: 0x2AB25B8 VA: 0x2AB25B8
	|-List<short>.IsCompatibleObject
	|
	|-RVA: 0x2AB562C Offset: 0x2AB562C VA: 0x2AB562C
	|-List<int>.IsCompatibleObject
	|
	|-RVA: 0x2AB86A0 Offset: 0x2AB86A0 VA: 0x2AB86A0
	|-List<Int32Enum>.IsCompatibleObject
	|
	|-RVA: 0x2ABB714 Offset: 0x2ABB714 VA: 0x2ABB714
	|-List<long>.IsCompatibleObject
	|
	|-RVA: 0x2ABE788 Offset: 0x2ABE788 VA: 0x2ABE788
	|-List<IntPtr>.IsCompatibleObject
	|
	|-RVA: 0x2AC1810 Offset: 0x2AC1810 VA: 0x2AC1810
	|-List<InterpretedFrameInfo>.IsCompatibleObject
	|
	|-RVA: 0x2AC4944 Offset: 0x2AC4944 VA: 0x2AC4944
	|-List<object>.IsCompatibleObject
	|
	|-RVA: 0x2A4CE18 Offset: 0x2A4CE18 VA: 0x2A4CE18
	|-List<sbyte>.IsCompatibleObject
	|
	|-RVA: 0x2A4FEA8 Offset: 0x2A4FEA8 VA: 0x2A4FEA8
	|-List<float>.IsCompatibleObject
	|
	|-RVA: 0x2A52F4C Offset: 0x2A52F4C VA: 0x2A52F4C
	|-List<TimeSpan>.IsCompatibleObject
	|
	|-RVA: 0x2A55FC0 Offset: 0x2A55FC0 VA: 0x2A55FC0
	|-List<ushort>.IsCompatibleObject
	|
	|-RVA: 0x2A59034 Offset: 0x2A59034 VA: 0x2A59034
	|-List<uint>.IsCompatibleObject
	|
	|-RVA: 0x2A5C0A8 Offset: 0x2A5C0A8 VA: 0x2A5C0A8
	|-List<ulong>.IsCompatibleObject
	|
	|-RVA: 0x2A5F130 Offset: 0x2A5F130 VA: 0x2A5F130
	|-List<ValueTuple<int, object>>.IsCompatibleObject
	|
	|-RVA: 0x2A622DC Offset: 0x2A622DC VA: 0x2A622DC
	|-List<ValueTuple<object, ValueTuple<object, int>>>.IsCompatibleObject
	|
	|-RVA: 0x2A6580C Offset: 0x2A6580C VA: 0x2A6580C
	|-List<RangePositionInfo>.IsCompatibleObject
	|
	|-RVA: 0x28C31F4 Offset: 0x28C31F4 VA: 0x28C31F4
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.IsCompatibleObject
	|
	|-RVA: 0x28C639C Offset: 0x28C639C VA: 0x28C639C
	|-List<TexturePacker.SpriteData>.IsCompatibleObject
	|
	|-RVA: 0x28C9958 Offset: 0x28C9958 VA: 0x28C9958
	|-List<Settings.NotificationProfile>.IsCompatibleObject
	|
	|-RVA: 0x28CCF50 Offset: 0x28CCF50 VA: 0x28CCF50
	|-List<AnimatorClipInfo>.IsCompatibleObject
	|
	|-RVA: 0x28CFFD8 Offset: 0x28CFFD8 VA: 0x28CFFD8
	|-List<BeforeRenderHelper.OrderBlock>.IsCompatibleObject
	|
	|-RVA: 0x28D310C Offset: 0x28D310C VA: 0x28D310C
	|-List<Color32>.IsCompatibleObject
	|
	|-RVA: 0x28D61AC Offset: 0x28D61AC VA: 0x28D61AC
	|-List<Color>.IsCompatibleObject
	|
	|-RVA: 0x28D9430 Offset: 0x28D9430 VA: 0x28D9430
	|-List<RaycastResult>.IsCompatibleObject
	|
	|-RVA: 0x28DCA20 Offset: 0x28DCA20 VA: 0x28DCA20
	|-List<RenderGraphMutableResource>.IsCompatibleObject
	|
	|-RVA: 0x2934EF4 Offset: 0x2934EF4 VA: 0x2934EF4
	|-List<RenderGraphResource>.IsCompatibleObject
	|
	|-RVA: 0x2937FE0 Offset: 0x2937FE0 VA: 0x2937FE0
	|-List<ContourVertex>.IsCompatibleObject
	|
	|-RVA: 0x293B574 Offset: 0x293B574 VA: 0x293B574
	|-List<ShadowUtility.Edge>.IsCompatibleObject
	|
	|-RVA: 0x293EA94 Offset: 0x293EA94 VA: 0x293EA94
	|-List<GradientAlphaKey>.IsCompatibleObject
	|
	|-RVA: 0x2941C40 Offset: 0x2941C40 VA: 0x2941C40
	|-List<GradientColorKey>.IsCompatibleObject
	|
	|-RVA: 0x29451D0 Offset: 0x29451D0 VA: 0x29451D0
	|-List<Matrix4x4>.IsCompatibleObject
	|
	|-RVA: 0x2948724 Offset: 0x2948724 VA: 0x2948724
	|-List<Playable>.IsCompatibleObject
	|
	|-RVA: 0x294B8A4 Offset: 0x294B8A4 VA: 0x294B8A4
	|-List<PlayableBinding>.IsCompatibleObject
	|
	|-RVA: 0x294EC2C Offset: 0x294EC2C VA: 0x294EC2C
	|-List<Quaternion>.IsCompatibleObject
	|
	|-RVA: 0x2978698 Offset: 0x2978698 VA: 0x2978698
	|-List<RaycastHit2D>.IsCompatibleObject
	|
	|-RVA: 0x297BBF8 Offset: 0x297BBF8 VA: 0x297BBF8
	|-List<ShaderTagId>.IsCompatibleObject
	|
	|-RVA: 0x297EC90 Offset: 0x297EC90 VA: 0x297EC90
	|-List<GlyphRect>.IsCompatibleObject
	|
	|-RVA: 0x2981E40 Offset: 0x2981E40 VA: 0x2981E40
	|-List<AnimationOutputWeightProcessor.WeightInfo>.IsCompatibleObject
	|
	|-RVA: 0x2985418 Offset: 0x2985418 VA: 0x2985418
	|-List<IntervalTreeNode>.IsCompatibleObject
	|
	|-RVA: 0x29889AC Offset: 0x29889AC VA: 0x29889AC
	|-List<IntervalTree.Entry<object>>.IsCompatibleObject
	|
	|-RVA: 0x298BF40 Offset: 0x298BF40 VA: 0x298BF40
	|-List<TimeNotificationBehaviour.NotificationEntry>.IsCompatibleObject
	|
	|-RVA: 0x298F480 Offset: 0x298F480 VA: 0x298F480
	|-List<UICharInfo>.IsCompatibleObject
	|
	|-RVA: 0x29926C8 Offset: 0x29926C8 VA: 0x29926C8
	|-List<UILineInfo>.IsCompatibleObject
	|
	|-RVA: 0x2632300 Offset: 0x2632300 VA: 0x2632300
	|-List<UIVertex>.IsCompatibleObject
	|
	|-RVA: 0x2635940 Offset: 0x2635940 VA: 0x2635940
	|-List<UnitySynchronizationContext.WorkRequest>.IsCompatibleObject
	|
	|-RVA: 0x2638E60 Offset: 0x2638E60 VA: 0x2638E60
	|-List<Vector2>.IsCompatibleObject
	|
	|-RVA: 0x263BFB8 Offset: 0x263BFB8 VA: 0x263BFB8
	|-List<Vector3>.IsCompatibleObject
	|
	|-RVA: 0x263F208 Offset: 0x263F208 VA: 0x263F208
	|-List<Vector4>.IsCompatibleObject
	|
	|-RVA: 0x2642490 Offset: 0x2642490 VA: 0x2642490
	|-List<paragraph>.IsCompatibleObject
	*/

	// RVA: -1 Offset: -1 Slot: 18
	private object System.Collections.IList.get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E615AC Offset: 0x1E615AC VA: 0x1E615AC
	|-List<BidStackData>.System.Collections.IList.get_Item
	|
	|-RVA: 0x1E64AD0 Offset: 0x1E64AD0 VA: 0x1E64AD0
	|-List<ButtonInfo>.System.Collections.IList.get_Item
	|
	|-RVA: 0x1E67C84 Offset: 0x1E67C84 VA: 0x1E67C84
	|-List<CandleChartData.CandleValue>.System.Collections.IList.get_Item
	|
	|-RVA: 0x1E6B198 Offset: 0x1E6B198 VA: 0x1E6B198
	|-List<DoubleVector2>.System.Collections.IList.get_Item
	|
	|-RVA: 0x1E6E2F8 Offset: 0x1E6E2F8 VA: 0x1E6E2F8
	|-List<DoubleVector3>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29D3720 Offset: 0x29D3720 VA: 0x29D3720
	|-List<MixedSeriesGenericValue>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29D6CD4 Offset: 0x29D6CD4 VA: 0x29D6CD4
	|-List<ChosenLeague.ClubValue>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29D9D64 Offset: 0x29D9D64 VA: 0x29D9D64
	|-List<CameraState.CustomBlendable>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29DCE90 Offset: 0x29DCE90 VA: 0x29DCE90
	|-List<CinemachineClearShot.Pair>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29DFF04 Offset: 0x29DFF04 VA: 0x29DFF04
	|-List<CinemachineStateDrivenCamera.HashPair>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29E2F9C Offset: 0x29E2F9C VA: 0x29E2F9C
	|-List<CupTeamsInfo>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29E6268 Offset: 0x29E6268 VA: 0x29E6268
	|-List<GifImageDesc>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29E9770 Offset: 0x29E9770 VA: 0x29E9770
	|-List<LeagueWeekNumInfo>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29EC868 Offset: 0x29EC868 VA: 0x29EC868
	|-List<JsonPosition>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29B6840 Offset: 0x29B6840 VA: 0x29B6840
	|-List<StructMultiKey<object, object>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29B99F0 Offset: 0x29B99F0 VA: 0x29B99F0
	|-List<BIHNode>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29BCF84 Offset: 0x29BCF84 VA: 0x29BCF84
	|-List<DFNode>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29C04B4 Offset: 0x29C04B4 VA: 0x29C04B4
	|-List<HalfEdgeMesh.Face>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29C35AC Offset: 0x29C35AC VA: 0x29C35AC
	|-List<HalfEdgeMesh.HalfEdge>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29C6B40 Offset: 0x29C6B40 VA: 0x29C6B40
	|-List<HalfEdgeMesh.Vertex>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29CA06C Offset: 0x29CA06C VA: 0x29CA06C
	|-List<StructuralConstraint>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29CD1F0 Offset: 0x29CD1F0 VA: 0x29CD1F0
	|-List<PlayerConcernDebug.ClubConcernCount>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2AC49AC Offset: 0x2AC49AC VA: 0x2AC49AC
	|-List<RatingBanding>.System.Collections.IList.get_Item
	|-List<object>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29D056C Offset: 0x29D056C VA: 0x29D056C
	|-List<SQLiteConnection.IndexedColumn>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29F0D7C Offset: 0x29F0D7C VA: 0x29F0D7C
	|-List<bool>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29F3E34 Offset: 0x29F3E34 VA: 0x29F3E34
	|-List<byte>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29F6EC8 Offset: 0x29F6EC8 VA: 0x29F6EC8
	|-List<char>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29F9F58 Offset: 0x29F9F58 VA: 0x29F9F58
	|-List<DictionaryEntry>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29FD0A0 Offset: 0x29FD0A0 VA: 0x29FD0A0
	|-List<KeyValuePair<DateTime, object>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2A001E8 Offset: 0x2A001E8 VA: 0x2A001E8
	|-List<KeyValuePair<short, object>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2A03314 Offset: 0x2A03314 VA: 0x2A03314
	|-List<KeyValuePair<int, byte>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2A063A4 Offset: 0x2A063A4 VA: 0x2A063A4
	|-List<KeyValuePair<int, DateTime>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2A094D0 Offset: 0x2A094D0 VA: 0x2A094D0
	|-List<KeyValuePair<int, short>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2951EF8 Offset: 0x2951EF8 VA: 0x2951EF8
	|-List<KeyValuePair<int, int>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2954F88 Offset: 0x2954F88 VA: 0x2954F88
	|-List<KeyValuePair<int, object>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29580B4 Offset: 0x29580B4 VA: 0x29580B4
	|-List<KeyValuePair<int, float>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x295B144 Offset: 0x295B144 VA: 0x295B144
	|-List<KeyValuePair<object, object>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x295E28C Offset: 0x295E28C VA: 0x295E28C
	|-List<KeyValuePair<object, float>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29613B8 Offset: 0x29613B8 VA: 0x29613B8
	|-List<KeyValuePair<float, int>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x296442C Offset: 0x296442C VA: 0x296442C
	|-List<DateTime>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29674BC Offset: 0x29674BC VA: 0x29674BC
	|-List<DateTimeOffset>.System.Collections.IList.get_Item
	|
	|-RVA: 0x296A604 Offset: 0x296A604 VA: 0x296A604
	|-List<Decimal>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2AAC488 Offset: 0x2AAC488 VA: 0x2AAC488
	|-List<double>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2AAF548 Offset: 0x2AAF548 VA: 0x2AAF548
	|-List<ZipGenericExtraField>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2AB2674 Offset: 0x2AB2674 VA: 0x2AB2674
	|-List<short>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2AB56E8 Offset: 0x2AB56E8 VA: 0x2AB56E8
	|-List<int>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2AB875C Offset: 0x2AB875C VA: 0x2AB875C
	|-List<Int32Enum>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2ABB7D0 Offset: 0x2ABB7D0 VA: 0x2ABB7D0
	|-List<long>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2ABE844 Offset: 0x2ABE844 VA: 0x2ABE844
	|-List<IntPtr>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2AC18D4 Offset: 0x2AC18D4 VA: 0x2AC18D4
	|-List<InterpretedFrameInfo>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2A4CED4 Offset: 0x2A4CED4 VA: 0x2A4CED4
	|-List<sbyte>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2A4FF64 Offset: 0x2A4FF64 VA: 0x2A4FF64
	|-List<float>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2A53008 Offset: 0x2A53008 VA: 0x2A53008
	|-List<TimeSpan>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2A5607C Offset: 0x2A5607C VA: 0x2A5607C
	|-List<ushort>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2A590F0 Offset: 0x2A590F0 VA: 0x2A590F0
	|-List<uint>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2A5C164 Offset: 0x2A5C164 VA: 0x2A5C164
	|-List<ulong>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2A5F1F4 Offset: 0x2A5F1F4 VA: 0x2A5F1F4
	|-List<ValueTuple<int, object>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2A623A4 Offset: 0x2A623A4 VA: 0x2A623A4
	|-List<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2A658D0 Offset: 0x2A658D0 VA: 0x2A658D0
	|-List<RangePositionInfo>.System.Collections.IList.get_Item
	|
	|-RVA: 0x28C32B8 Offset: 0x28C32B8 VA: 0x28C32B8
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.IList.get_Item
	|
	|-RVA: 0x28C6468 Offset: 0x28C6468 VA: 0x28C6468
	|-List<TexturePacker.SpriteData>.System.Collections.IList.get_Item
	|
	|-RVA: 0x28C9A28 Offset: 0x28C9A28 VA: 0x28C9A28
	|-List<Settings.NotificationProfile>.System.Collections.IList.get_Item
	|
	|-RVA: 0x28CD00C Offset: 0x28CD00C VA: 0x28CD00C
	|-List<AnimatorClipInfo>.System.Collections.IList.get_Item
	|
	|-RVA: 0x28D009C Offset: 0x28D009C VA: 0x28D009C
	|-List<BeforeRenderHelper.OrderBlock>.System.Collections.IList.get_Item
	|
	|-RVA: 0x28D31C8 Offset: 0x28D31C8 VA: 0x28D31C8
	|-List<Color32>.System.Collections.IList.get_Item
	|
	|-RVA: 0x28D6270 Offset: 0x28D6270 VA: 0x28D6270
	|-List<Color>.System.Collections.IList.get_Item
	|
	|-RVA: 0x28D9500 Offset: 0x28D9500 VA: 0x28D9500
	|-List<RaycastResult>.System.Collections.IList.get_Item
	|
	|-RVA: 0x28DCAE8 Offset: 0x28DCAE8 VA: 0x28DCAE8
	|-List<RenderGraphMutableResource>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2934FB0 Offset: 0x2934FB0 VA: 0x2934FB0
	|-List<RenderGraphResource>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29380A8 Offset: 0x29380A8 VA: 0x29380A8
	|-List<ContourVertex>.System.Collections.IList.get_Item
	|
	|-RVA: 0x293B640 Offset: 0x293B640 VA: 0x293B640
	|-List<ShadowUtility.Edge>.System.Collections.IList.get_Item
	|
	|-RVA: 0x293EB50 Offset: 0x293EB50 VA: 0x293EB50
	|-List<GradientAlphaKey>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2941D08 Offset: 0x2941D08 VA: 0x2941D08
	|-List<GradientColorKey>.System.Collections.IList.get_Item
	|
	|-RVA: 0x294529C Offset: 0x294529C VA: 0x294529C
	|-List<Matrix4x4>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29487E8 Offset: 0x29487E8 VA: 0x29487E8
	|-List<Playable>.System.Collections.IList.get_Item
	|
	|-RVA: 0x294B96C Offset: 0x294B96C VA: 0x294B96C
	|-List<PlayableBinding>.System.Collections.IList.get_Item
	|
	|-RVA: 0x294ECF0 Offset: 0x294ECF0 VA: 0x294ECF0
	|-List<Quaternion>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2978768 Offset: 0x2978768 VA: 0x2978768
	|-List<RaycastHit2D>.System.Collections.IList.get_Item
	|
	|-RVA: 0x297BCB4 Offset: 0x297BCB4 VA: 0x297BCB4
	|-List<ShaderTagId>.System.Collections.IList.get_Item
	|
	|-RVA: 0x297ED54 Offset: 0x297ED54 VA: 0x297ED54
	|-List<GlyphRect>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2981F10 Offset: 0x2981F10 VA: 0x2981F10
	|-List<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.get_Item
	|
	|-RVA: 0x29854E0 Offset: 0x29854E0 VA: 0x29854E0
	|-List<IntervalTreeNode>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2988A74 Offset: 0x2988A74 VA: 0x2988A74
	|-List<IntervalTree.Entry<object>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x298C008 Offset: 0x298C008 VA: 0x298C008
	|-List<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.get_Item
	|
	|-RVA: 0x298F548 Offset: 0x298F548 VA: 0x298F548
	|-List<UICharInfo>.System.Collections.IList.get_Item
	|
	|-RVA: 0x299278C Offset: 0x299278C VA: 0x299278C
	|-List<UILineInfo>.System.Collections.IList.get_Item
	|
	|-RVA: 0x26323D0 Offset: 0x26323D0 VA: 0x26323D0
	|-List<UIVertex>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2635A08 Offset: 0x2635A08 VA: 0x2635A08
	|-List<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2638F1C Offset: 0x2638F1C VA: 0x2638F1C
	|-List<Vector2>.System.Collections.IList.get_Item
	|
	|-RVA: 0x263C080 Offset: 0x263C080 VA: 0x263C080
	|-List<Vector3>.System.Collections.IList.get_Item
	|
	|-RVA: 0x263F2CC Offset: 0x263F2CC VA: 0x263F2CC
	|-List<Vector4>.System.Collections.IList.get_Item
	|
	|-RVA: 0x2642558 Offset: 0x2642558 VA: 0x2642558
	|-List<paragraph>.System.Collections.IList.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 19
	private void System.Collections.IList.set_Item(int index, object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E61628 Offset: 0x1E61628 VA: 0x1E61628
	|-List<BidStackData>.System.Collections.IList.set_Item
	|
	|-RVA: 0x1E64B3C Offset: 0x1E64B3C VA: 0x1E64B3C
	|-List<ButtonInfo>.System.Collections.IList.set_Item
	|
	|-RVA: 0x1E67D00 Offset: 0x1E67D00 VA: 0x1E67D00
	|-List<CandleChartData.CandleValue>.System.Collections.IList.set_Item
	|
	|-RVA: 0x1E6B204 Offset: 0x1E6B204 VA: 0x1E6B204
	|-List<DoubleVector2>.System.Collections.IList.set_Item
	|
	|-RVA: 0x1E6E368 Offset: 0x1E6E368 VA: 0x1E6E368
	|-List<DoubleVector3>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29D379C Offset: 0x29D379C VA: 0x29D379C
	|-List<MixedSeriesGenericValue>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29D6D38 Offset: 0x29D6D38 VA: 0x29D6D38
	|-List<ChosenLeague.ClubValue>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29D9DD0 Offset: 0x29D9DD0 VA: 0x29D9DD0
	|-List<CameraState.CustomBlendable>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29DCEF4 Offset: 0x29DCEF4 VA: 0x29DCEF4
	|-List<CinemachineClearShot.Pair>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29DFF68 Offset: 0x29DFF68 VA: 0x29DFF68
	|-List<CinemachineStateDrivenCamera.HashPair>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29E3008 Offset: 0x29E3008 VA: 0x29E3008
	|-List<CupTeamsInfo>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29E62E4 Offset: 0x29E62E4 VA: 0x29E62E4
	|-List<GifImageDesc>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29E97D4 Offset: 0x29E97D4 VA: 0x29E97D4
	|-List<LeagueWeekNumInfo>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29EC8E4 Offset: 0x29EC8E4 VA: 0x29EC8E4
	|-List<JsonPosition>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29B68AC Offset: 0x29B68AC VA: 0x29B68AC
	|-List<StructMultiKey<object, object>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29B9A6C Offset: 0x29B9A6C VA: 0x29B9A6C
	|-List<BIHNode>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29BD000 Offset: 0x29BD000 VA: 0x29BD000
	|-List<DFNode>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29C0518 Offset: 0x29C0518 VA: 0x29C0518
	|-List<HalfEdgeMesh.Face>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29C3628 Offset: 0x29C3628 VA: 0x29C3628
	|-List<HalfEdgeMesh.HalfEdge>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29C6BBC Offset: 0x29C6BBC VA: 0x29C6BBC
	|-List<HalfEdgeMesh.Vertex>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29CA0D8 Offset: 0x29CA0D8 VA: 0x29CA0D8
	|-List<StructuralConstraint>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29CD264 Offset: 0x29CD264 VA: 0x29CD264
	|-List<PlayerConcernDebug.ClubConcernCount>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2AC49D0 Offset: 0x2AC49D0 VA: 0x2AC49D0
	|-List<RatingBanding>.System.Collections.IList.set_Item
	|-List<object>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29D05D8 Offset: 0x29D05D8 VA: 0x29D05D8
	|-List<SQLiteConnection.IndexedColumn>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29F0DE4 Offset: 0x29F0DE4 VA: 0x29F0DE4
	|-List<bool>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29F3E98 Offset: 0x29F3E98 VA: 0x29F3E98
	|-List<byte>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29F6F2C Offset: 0x29F6F2C VA: 0x29F6F2C
	|-List<char>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29F9FC4 Offset: 0x29F9FC4 VA: 0x29F9FC4
	|-List<DictionaryEntry>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29FD10C Offset: 0x29FD10C VA: 0x29FD10C
	|-List<KeyValuePair<DateTime, object>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2A00254 Offset: 0x2A00254 VA: 0x2A00254
	|-List<KeyValuePair<short, object>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2A03378 Offset: 0x2A03378 VA: 0x2A03378
	|-List<KeyValuePair<int, byte>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2A06410 Offset: 0x2A06410 VA: 0x2A06410
	|-List<KeyValuePair<int, DateTime>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2A09534 Offset: 0x2A09534 VA: 0x2A09534
	|-List<KeyValuePair<int, short>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2951F5C Offset: 0x2951F5C VA: 0x2951F5C
	|-List<KeyValuePair<int, int>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2954FF4 Offset: 0x2954FF4 VA: 0x2954FF4
	|-List<KeyValuePair<int, object>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2958118 Offset: 0x2958118 VA: 0x2958118
	|-List<KeyValuePair<int, float>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x295B1B0 Offset: 0x295B1B0 VA: 0x295B1B0
	|-List<KeyValuePair<object, object>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x295E2F8 Offset: 0x295E2F8 VA: 0x295E2F8
	|-List<KeyValuePair<object, float>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x296141C Offset: 0x296141C VA: 0x296141C
	|-List<KeyValuePair<float, int>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2964490 Offset: 0x2964490 VA: 0x2964490
	|-List<DateTime>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2967528 Offset: 0x2967528 VA: 0x2967528
	|-List<DateTimeOffset>.System.Collections.IList.set_Item
	|
	|-RVA: 0x296A670 Offset: 0x296A670 VA: 0x296A670
	|-List<Decimal>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2AAC4EC Offset: 0x2AAC4EC VA: 0x2AAC4EC
	|-List<double>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2AAF5B4 Offset: 0x2AAF5B4 VA: 0x2AAF5B4
	|-List<ZipGenericExtraField>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2AB26D8 Offset: 0x2AB26D8 VA: 0x2AB26D8
	|-List<short>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2AB574C Offset: 0x2AB574C VA: 0x2AB574C
	|-List<int>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2AB87C0 Offset: 0x2AB87C0 VA: 0x2AB87C0
	|-List<Int32Enum>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2ABB834 Offset: 0x2ABB834 VA: 0x2ABB834
	|-List<long>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2ABE8A8 Offset: 0x2ABE8A8 VA: 0x2ABE8A8
	|-List<IntPtr>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2AC1940 Offset: 0x2AC1940 VA: 0x2AC1940
	|-List<InterpretedFrameInfo>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2A4CF38 Offset: 0x2A4CF38 VA: 0x2A4CF38
	|-List<sbyte>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2A4FFC8 Offset: 0x2A4FFC8 VA: 0x2A4FFC8
	|-List<float>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2A5306C Offset: 0x2A5306C VA: 0x2A5306C
	|-List<TimeSpan>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2A560E0 Offset: 0x2A560E0 VA: 0x2A560E0
	|-List<ushort>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2A59154 Offset: 0x2A59154 VA: 0x2A59154
	|-List<uint>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2A5C1C8 Offset: 0x2A5C1C8 VA: 0x2A5C1C8
	|-List<ulong>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2A5F260 Offset: 0x2A5F260 VA: 0x2A5F260
	|-List<ValueTuple<int, object>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2A62420 Offset: 0x2A62420 VA: 0x2A62420
	|-List<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2A6593C Offset: 0x2A6593C VA: 0x2A6593C
	|-List<RangePositionInfo>.System.Collections.IList.set_Item
	|
	|-RVA: 0x28C3324 Offset: 0x28C3324 VA: 0x28C3324
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.IList.set_Item
	|
	|-RVA: 0x28C64E4 Offset: 0x28C64E4 VA: 0x28C64E4
	|-List<TexturePacker.SpriteData>.System.Collections.IList.set_Item
	|
	|-RVA: 0x28C9AA4 Offset: 0x28C9AA4 VA: 0x28C9AA4
	|-List<Settings.NotificationProfile>.System.Collections.IList.set_Item
	|
	|-RVA: 0x28CD070 Offset: 0x28CD070 VA: 0x28CD070
	|-List<AnimatorClipInfo>.System.Collections.IList.set_Item
	|
	|-RVA: 0x28D0108 Offset: 0x28D0108 VA: 0x28D0108
	|-List<BeforeRenderHelper.OrderBlock>.System.Collections.IList.set_Item
	|
	|-RVA: 0x28D322C Offset: 0x28D322C VA: 0x28D322C
	|-List<Color32>.System.Collections.IList.set_Item
	|
	|-RVA: 0x28D62E0 Offset: 0x28D62E0 VA: 0x28D62E0
	|-List<Color>.System.Collections.IList.set_Item
	|
	|-RVA: 0x28D957C Offset: 0x28D957C VA: 0x28D957C
	|-List<RaycastResult>.System.Collections.IList.set_Item
	|
	|-RVA: 0x28DCB58 Offset: 0x28DCB58 VA: 0x28DCB58
	|-List<RenderGraphMutableResource>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2935014 Offset: 0x2935014 VA: 0x2935014
	|-List<RenderGraphResource>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2938124 Offset: 0x2938124 VA: 0x2938124
	|-List<ContourVertex>.System.Collections.IList.set_Item
	|
	|-RVA: 0x293B6BC Offset: 0x293B6BC VA: 0x293B6BC
	|-List<ShadowUtility.Edge>.System.Collections.IList.set_Item
	|
	|-RVA: 0x293EBB4 Offset: 0x293EBB4 VA: 0x293EBB4
	|-List<GradientAlphaKey>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2941D84 Offset: 0x2941D84 VA: 0x2941D84
	|-List<GradientColorKey>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2945318 Offset: 0x2945318 VA: 0x2945318
	|-List<Matrix4x4>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2948854 Offset: 0x2948854 VA: 0x2948854
	|-List<Playable>.System.Collections.IList.set_Item
	|
	|-RVA: 0x294B9E0 Offset: 0x294B9E0 VA: 0x294B9E0
	|-List<PlayableBinding>.System.Collections.IList.set_Item
	|
	|-RVA: 0x294ED60 Offset: 0x294ED60 VA: 0x294ED60
	|-List<Quaternion>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29787E8 Offset: 0x29787E8 VA: 0x29787E8
	|-List<RaycastHit2D>.System.Collections.IList.set_Item
	|
	|-RVA: 0x297BD18 Offset: 0x297BD18 VA: 0x297BD18
	|-List<ShaderTagId>.System.Collections.IList.set_Item
	|
	|-RVA: 0x297EDC0 Offset: 0x297EDC0 VA: 0x297EDC0
	|-List<GlyphRect>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2981F90 Offset: 0x2981F90 VA: 0x2981F90
	|-List<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.set_Item
	|
	|-RVA: 0x298555C Offset: 0x298555C VA: 0x298555C
	|-List<IntervalTreeNode>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2988AF0 Offset: 0x2988AF0 VA: 0x2988AF0
	|-List<IntervalTree.Entry<object>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x298C084 Offset: 0x298C084 VA: 0x298C084
	|-List<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.set_Item
	|
	|-RVA: 0x298F5B8 Offset: 0x298F5B8 VA: 0x298F5B8
	|-List<UICharInfo>.System.Collections.IList.set_Item
	|
	|-RVA: 0x29927F8 Offset: 0x29927F8 VA: 0x29927F8
	|-List<UILineInfo>.System.Collections.IList.set_Item
	|
	|-RVA: 0x263244C Offset: 0x263244C VA: 0x263244C
	|-List<UIVertex>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2635A84 Offset: 0x2635A84 VA: 0x2635A84
	|-List<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.set_Item
	|
	|-RVA: 0x2638F80 Offset: 0x2638F80 VA: 0x2638F80
	|-List<Vector2>.System.Collections.IList.set_Item
	|
	|-RVA: 0x263C0F0 Offset: 0x263C0F0 VA: 0x263C0F0
	|-List<Vector3>.System.Collections.IList.set_Item
	|
	|-RVA: 0x263F33C Offset: 0x263F33C VA: 0x263F33C
	|-List<Vector4>.System.Collections.IList.set_Item
	|
	|-RVA: 0x26425D4 Offset: 0x26425D4 VA: 0x26425D4
	|-List<paragraph>.System.Collections.IList.set_Item
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public void Add(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2AC4B78 Offset: 0x2AC4B78 VA: 0x2AC4B78
	|-List<Assist>.Add
	|-List<AwardsContainer>.Add
	|-List<BalanceSheet>.Add
	|-List<BillboardText>.Add
	|-List<CareerEntry>.Add
	|-List<ChallengeCompleted>.Add
	|-List<ChallengeRewards>.Add
	|-List<AbstractChartData.Slider>.Add
	|-List<IAxisGenerator>.Add
	|-List<BaseSlider>.Add
	|-List<CandleChartData.SerializedCategory>.Add
	|-List<CanvasLines.LineSegement>.Add
	|-List<CharItemEffectController>.Add
	|-List<ChartItemEffect>.Add
	|-List<DoubleVector4>.Add
	|-List<GraphData.SerializedCategory>.Add
	|-List<LegenedData.LegenedItem>.Add
	|-List<ChosenLeague>.Add
	|-List<CinemachineBrain.BrainFrame>.Add
	|-List<CinemachineComponentBase>.Add
	|-List<CinemachineExtension>.Add
	|-List<CinemachineImpulseManager.ImpulseEvent>.Add
	|-List<CinemachineStoryboard.CanvasInfo>.Add
	|-List<CinemachineVirtualCameraBase>.Add
	|-List<Club.PlayedFixtureDetails>.Add
	|-List<ClubObjectivesData>.Add
	|-List<ClubRating>.Add
	|-List<ClubScheduleInfo>.Add
	|-List<CompClubObjective>.Add
	|-List<ConcernsQueueJob>.Add
	|-List<ConsoleCommand>.Add
	|-List<ContinentalComp.ClubCoefficientInfo>.Add
	|-List<ContinentalComp>.Add
	|-List<ContinentalCompAssocInfo>.Add
	|-List<ContinentalRound>.Add
	|-List<ContinentalSeasonLogDictionary>.Add
	|-List<ContractInfo>.Add
	|-List<Cup.CupBallNumberInfo>.Add
	|-List<Cup>.Add
	|-List<CupGroup>.Add
	|-List<DebugConfidenceData>.Add
	|-List<EZThread.EZThreadRunner>.Add
	|-List<ES2AutoSave>.Add
	|-List<ES2AutoSaveComponentInfo>.Add
	|-List<ES2AutoSaveVariableInfo>.Add
	|-List<EngineQuick_TmStats>.Add
	|-List<FacilityLevel>.Add
	|-List<FacilityUnlock>.Add
	|-List<FinancialObjective>.Add
	|-List<IUserInfo>.Add
	|-List<FirstFixtureDetails>.Add
	|-List<Fixture>.Add
	|-List<FixtureSet>.Add
	|-List<GameEvent>.Add
	|-List<Goal>.Add
	|-List<Invitation>.Add
	|-List<Participant>.Add
	|-List<Player>.Add
	|-List<MultiplayerParticipant>.Add
	|-List<NativePlayer>.Add
	|-List<PlayGamesScore>.Add
	|-List<GrowthObjective>.Add
	|-List<InjuredPlayer>.Add
	|-List<Injury>.Add
	|-List<LeagueData>.Add
	|-List<LiveScoresOutput>.Add
	|-List<LiveTableOutput>.Add
	|-List<LoanBid>.Add
	|-List<Query>.Add
	|-List<ManagedAttributes>.Add
	|-List<ManagedRating>.Add
	|-List<Manager>.Add
	|-List<ManagersHandbookEntry>.Add
	|-List<MatchAudio.cMatchSound>.Add
	|-List<MatchBillboardController.BillboardAdvert>.Add
	|-List<MatchEditor.EditorFlagData>.Add
	|-List<MatchMessage>.Add
	|-List<Message>.Add
	|-List<MessageResponseRow>.Add
	|-List<AggregateType>.Add
	|-List<CType>.Add
	|-List<CandidateFunctionMember>.Add
	|-List<Expr>.Add
	|-List<MethPropWithInst>.Add
	|-List<MethPropWithType>.Add
	|-List<TypeParameterType>.Add
	|-List<UdConvInfo>.Add
	|-List<Name>.Add
	|-List<Contraction>.Add
	|-List<Level2Map>.Add
	|-List<NewsFeedController.InfoData>.Add
	|-List<BsonProperty>.Add
	|-List<BsonToken>.Add
	|-List<DiscriminatedUnionConverter.UnionCase>.Add
	|-List<IXmlNode>.Add
	|-List<JsonWriter.State[]>.Add
	|-List<PathFilter>.Add
	|-List<QueryExpression>.Add
	|-List<JsonSerializerInternalReader.CreatorPropertyContext>.Add
	|-List<SerializationCallback>.Add
	|-List<SerializationErrorCallback>.Add
	|-List<ImmutableCollectionsUtils.ImmutableCollectionTypeInfo>.Add
	|-List<NextFixtureInfo>.Add
	|-List<IColliderWorldImpl>.Add
	|-List<IObiJobHandle>.Add
	|-List<ObiActor>.Add
	|-List<ObiColliderHandle>.Add
	|-List<ObiCollisionMaterialHandle>.Add
	|-List<ObiRigidbodyHandle>.Add
	|-List<ObiStitcher.Stitch>.Add
	|-List<ObiTriangleSkinMap.SlaveVertex>.Add
	|-List<PenaltyWriterCommentary.commentaryData>.Add
	|-List<PendingTransfer>.Add
	|-List<PlayerAnimationData.ClipData>.Add
	|-List<PlayerAttributes>.Add
	|-List<PlayerConcern>.Add
	|-List<PlayerForBestTeam>.Add
	|-List<PlayerMessage>.Add
	|-List<PlayerPromise>.Add
	|-List<PlayerRatingHistory>.Add
	|-List<Playlist.Song>.Add
	|-List<PromiseResponseOption>.Add
	|-List<PromoAdvert>.Add
	|-List<PromotionLog>.Add
	|-List<RandEvReaction>.Add
	|-List<RatingBanding>.Add
	|-List<RatingBandingGroup>.Add
	|-List<Reporter.Log>.Add
	|-List<Reporter.Sample>.Add
	|-List<InteractionTarget>.Add
	|-List<InteractionTrigger>.Add
	|-List<BaseTableQuery.Ordering>.Add
	|-List<SQLiteCommand.Binding>.Add
	|-List<TableMapping.Column>.Add
	|-List<ScoutSearch>.Add
	|-List<ScoutSearchPlayer>.Add
	|-List<SeController.pitchDebugPoint>.Add
	|-List<SeFixtureInfo.SePlayerInfo>.Add
	|-List<Season.SeasonHonours>.Add
	|-List<SeasonLog>.Add
	|-List<JSONNode>.Add
	|-List<Sponsor>.Add
	|-List<Sub>.Add
	|-List<Action>.Add
	|-List<Action<bool>>.Add
	|-List<AggregateException>.Add
	|-List<Attribute>.Add
	|-List<byte[]>.Add
	|-List<Dictionary<string, object>>.Add
	|-List<Dictionary<string, string>>.Add
	|-List<HashSet<int>>.Add
	|-List<List<CinemachineVirtualCameraBase>>.Add
	|-List<List<short>>.Add
	|-List<List<Vector2>>.Add
	|-List<List<Vector3>>.Add
	|-List<List<cMatchSetup.cCornerPos>>.Add
	|-List<DataColumn>.Add
	|-List<DataRelation>.Add
	|-List<DataTable>.Add
	|-List<DataViewListener>.Add
	|-List<Index>.Add
	|-List<StackFrame>.Add
	|-List<Enum>.Add
	|-List<Exception>.Add
	|-List<ZipArchiveEntry>.Add
	|-List<Directory.SearchData>.Add
	|-List<short[]>.Add
	|-List<int[]>.Add
	|-List<Expression>.Add
	|-List<BranchLabel>.Add
	|-List<ByRefUpdater>.Add
	|-List<DebugInfo>.Add
	|-List<ExceptionHandler>.Add
	|-List<Instruction>.Add
	|-List<LabelScopeInfo>.Add
	|-List<LocalVariables.VariableScope>.Add
	|-List<ParameterExpression>.Add
	|-List<LocalDataStore>.Add
	|-List<ModifierSpec>.Add
	|-List<NameValueHeaderValue>.Add
	|-List<ProductInfoHeaderValue>.Add
	|-List<IPAddress>.Add
	|-List<MonoChunkStream.Chunk>.Add
	|-List<WebConnection>.Add
	|-List<WebConnectionGroup>.Add
	|-List<object>.Add
	|-List<object[]>.Add
	|-List<EventInfo>.Add
	|-List<MemberInfo>.Add
	|-List<MethodBase>.Add
	|-List<MethodInfo>.Add
	|-List<Module>.Add
	|-List<ExceptionDispatchInfo>.Add
	|-List<IContextProperty>.Add
	|-List<SerializationFieldInfo>.Add
	|-List<Claim>.Add
	|-List<X509CertificateImpl>.Add
	|-List<float[]>.Add
	|-List<string>.Add
	|-List<string[]>.Add
	|-List<RegexCharClass.SingleRange>.Add
	|-List<RegexNode>.Add
	|-List<StringBuilder>.Add
	|-List<IAsyncLocal>.Add
	|-List<Task>.Add
	|-List<Thread>.Add
	|-List<Timer>.Add
	|-List<TimeZoneInfo.AdjustmentRule>.Add
	|-List<TimeZoneInfo>.Add
	|-List<Type>.Add
	|-List<TypeIdentifier>.Add
	|-List<TypeSpec>.Add
	|-List<WeakReference>.Add
	|-List<IDtdDefaultAttributeInfo>.Add
	|-List<XmlSchemaElement>.Add
	|-List<XmlSchemaObject>.Add
	|-List<XmlReflectionMember>.Add
	|-List<XPathNavigator>.Add
	|-List<XmlEventCache.XmlEvent[]>.Add
	|-List<XmlNode>.Add
	|-List<XmlQualifiedName>.Add
	|-List<KerningPair>.Add
	|-List<TMP_Character>.Add
	|-List<TMP_Dropdown.DropdownItem>.Add
	|-List<TMP_Dropdown.OptionData>.Add
	|-List<TMP_FontAsset>.Add
	|-List<TMP_GlyphPairAdjustmentRecord>.Add
	|-List<TMP_MaterialManager.FallbackMaterial>.Add
	|-List<TMP_MaterialManager.MaskingMaterial>.Add
	|-List<TMP_SpriteCharacter>.Add
	|-List<TMP_SpriteGlyph>.Add
	|-List<TMP_Text>.Add
	|-List<TacticsGridSpace>.Add
	|-List<TacticsPlayer>.Add
	|-List<TasklistTask>.Add
	|-List<Top3Players>.Add
	|-List<TrainingDrillInfo>.Add
	|-List<TrainingDrillItem>.Add
	|-List<TrainingPlayerChanges>.Add
	|-List<Transfer>.Add
	|-List<TransferBid>.Add
	|-List<TransferProfile>.Add
	|-List<TransferTier>.Add
	|-List<TransferWindow>.Add
	|-List<Trophy>.Add
	|-List<Turn>.Add
	|-List<TutorialStep>.Add
	|-List<Button>.Add
	|-List<JSONNode>.Add
	|-List<ReceivedNotification>.Add
	|-List<ScheduledNotification>.Add
	|-List<AndroidJavaObject>.Add
	|-List<AnimationClip>.Add
	|-List<Animator>.Add
	|-List<Camera>.Add
	|-List<Component>.Add
	|-List<Coroutine>.Add
	|-List<BaseRaycaster>.Add
	|-List<EventSystem>.Add
	|-List<PointerInputModule.ButtonState>.Add
	|-List<BaseInvokableCall>.Add
	|-List<UnityEvent>.Add
	|-List<RenderGraph.RenderPass>.Add
	|-List<ShadowCaster2D>.Add
	|-List<GUILayoutEntry>.Add
	|-List<GameObject>.Add
	|-List<ISubsystem>.Add
	|-List<ISubsystemDescriptor>.Add
	|-List<ISubsystemDescriptorImpl>.Add
	|-List<KeyCode[]>.Add
	|-List<MaterialPropertyBlock>.Add
	|-List<Mesh>.Add
	|-List<MeshFilter>.Add
	|-List<PlayerEditorConnectionEvents.MessageTypeSubscribers>.Add
	|-List<Object>.Add
	|-List<ProductDescription>.Add
	|-List<GooglePurchase>.Add
	|-List<Product>.Add
	|-List<ProductDefinition>.Add
	|-List<AppleInAppPurchaseReceipt>.Add
	|-List<SignerInfo>.Add
	|-List<X509Cert>.Add
	|-List<RectTransform>.Add
	|-List<DebugUI.Panel>.Add
	|-List<DebugUI.Widget>.Add
	|-List<DebugUIHandlerPanel>.Add
	|-List<DebugUIHandlerValue>.Add
	|-List<DebugUIHandlerWidget>.Add
	|-List<ScriptableRenderPass>.Add
	|-List<ScriptableRendererFeature>.Add
	|-List<Volume>.Add
	|-List<VolumeComponent>.Add
	|-List<ScriptableObject>.Add
	|-List<AchievementDescription>.Add
	|-List<Leaderboard>.Add
	|-List<Score>.Add
	|-List<UserProfile>.Add
	|-List<Glyph>.Add
	|-List<Texture2D>.Add
	|-List<AnimationTrack>.Add
	|-List<IMarker>.Add
	|-List<ITimelineEvaluateCallback>.Add
	|-List<RuntimeElement>.Add
	|-List<SignalAsset>.Add
	|-List<TimelineClip>.Add
	|-List<TrackAsset>.Add
	|-List<Transform>.Add
	|-List<Dropdown.DropdownItem>.Add
	|-List<Dropdown.OptionData>.Add
	|-List<Graphic>.Add
	|-List<ICanvasElement>.Add
	|-List<Image>.Add
	|-List<RectMask2D>.Add
	|-List<StencilMaterial.MatEntry>.Add
	|-List<Text>.Add
	|-List<Toggle>.Add
	|-List<UsersManagerTraits>.Add
	|-List<cAccelTime>.Add
	|-List<cCurveSection>.Add
	|-List<cDistanceCircleData>.Add
	|-List<cDomination>.Add
	|-List<cEvent>.Add
	|-List<cInjInfo>.Add
	|-List<cInjuryData>.Add
	|-List<cInterceptor>.Add
	|-List<cManyMatchesBatch>.Add
	|-List<cMatch.CapturedDecisionData>.Add
	|-List<cMatch.GradientColour>.Add
	|-List<cMatchSection>.Add
	|-List<cMatchSetup.cCorner>.Add
	|-List<cMatchSetup.cCornerPlayer>.Add
	|-List<cMatchSetup.cCornerPos>.Add
	|-List<cNearest>.Add
	|-List<cNewComm>.Add
	|-List<cPerson>.Add
	|-List<cPlayer.FormationMarking>.Add
	|-List<cPlayer.cOpponent>.Add
	|-List<cPlayer>.Add
	|-List<cPlayerAction>.Add
	|-List<cPlayerAnimation>.Add
	|-List<cPlayerState>.Add
	|-List<cRotSection>.Add
	|-List<cRun>.Add
	|-List<cRunSection>.Add
	|-List<cScorerInfo>.Add
	|-List<cSpaceBallResult>.Add
	|-List<cState>.Add
	|-List<cStoppage>.Add
	|-List<cSubStats>.Add
	|-List<cTactics>.Add
	|-List<p3d>.Add
	|-List<v2d>.Add
	|-List<v3d>.Add
	|
	|-RVA: 0x1E617E8 Offset: 0x1E617E8 VA: 0x1E617E8
	|-List<BidStackData>.Add
	|
	|-RVA: 0x1E64CF0 Offset: 0x1E64CF0 VA: 0x1E64CF0
	|-List<ButtonInfo>.Add
	|
	|-RVA: 0x2AB8974 Offset: 0x2AB8974 VA: 0x2AB8974
	|-List<ChallengeOptional>.Add
	|-List<ClubConfidenceConstants.ConfidenceHighlight>.Add
	|-List<ClubObjectiveSubType>.Add
	|-List<MessageID>.Add
	|-List<PlayerAnimation>.Add
	|-List<PlayerProfileScreen.PlayerTabs>.Add
	|-List<Int32Enum>.Add
	|-List<RegexOptions>.Add
	|-List<TacticsController.TacticsInstructionRole>.Add
	|-List<Training.TrainingSession>.Add
	|-List<RuntimePlatform>.Add
	|-List<cPlayer.Foot>.Add
	|-List<ePlayerSquadStatus>.Add
	|
	|-RVA: 0x1E67EC0 Offset: 0x1E67EC0 VA: 0x1E67EC0
	|-List<CandleChartData.CandleValue>.Add
	|
	|-RVA: 0x1E6B3B8 Offset: 0x1E6B3B8 VA: 0x1E6B3B8
	|-List<DoubleVector2>.Add
	|
	|-RVA: 0x1E6E520 Offset: 0x1E6E520 VA: 0x1E6E520
	|-List<DoubleVector3>.Add
	|
	|-RVA: 0x29D395C Offset: 0x29D395C VA: 0x29D395C
	|-List<MixedSeriesGenericValue>.Add
	|
	|-RVA: 0x29D6EEC Offset: 0x29D6EEC VA: 0x29D6EEC
	|-List<ChosenLeague.ClubValue>.Add
	|
	|-RVA: 0x29D9F84 Offset: 0x29D9F84 VA: 0x29D9F84
	|-List<CameraState.CustomBlendable>.Add
	|
	|-RVA: 0x29DD0A8 Offset: 0x29DD0A8 VA: 0x29DD0A8
	|-List<CinemachineClearShot.Pair>.Add
	|
	|-RVA: 0x29E011C Offset: 0x29E011C VA: 0x29E011C
	|-List<CinemachineStateDrivenCamera.HashPair>.Add
	|
	|-RVA: 0x29E31C4 Offset: 0x29E31C4 VA: 0x29E31C4
	|-List<CupTeamsInfo>.Add
	|
	|-RVA: 0x29E64A4 Offset: 0x29E64A4 VA: 0x29E64A4
	|-List<GifImageDesc>.Add
	|
	|-RVA: 0x29E9988 Offset: 0x29E9988 VA: 0x29E9988
	|-List<LeagueWeekNumInfo>.Add
	|
	|-RVA: 0x29ECAA4 Offset: 0x29ECAA4 VA: 0x29ECAA4
	|-List<JsonPosition>.Add
	|
	|-RVA: 0x29B6A60 Offset: 0x29B6A60 VA: 0x29B6A60
	|-List<StructMultiKey<object, object>>.Add
	|
	|-RVA: 0x29B9C2C Offset: 0x29B9C2C VA: 0x29B9C2C
	|-List<BIHNode>.Add
	|
	|-RVA: 0x29BD1C0 Offset: 0x29BD1C0 VA: 0x29BD1C0
	|-List<DFNode>.Add
	|
	|-RVA: 0x29C06CC Offset: 0x29C06CC VA: 0x29C06CC
	|-List<HalfEdgeMesh.Face>.Add
	|
	|-RVA: 0x29C37E8 Offset: 0x29C37E8 VA: 0x29C37E8
	|-List<HalfEdgeMesh.HalfEdge>.Add
	|
	|-RVA: 0x29C6D7C Offset: 0x29C6D7C VA: 0x29C6D7C
	|-List<HalfEdgeMesh.Vertex>.Add
	|
	|-RVA: 0x29CA28C Offset: 0x29CA28C VA: 0x29CA28C
	|-List<StructuralConstraint>.Add
	|
	|-RVA: 0x29CD41C Offset: 0x29CD41C VA: 0x29CD41C
	|-List<PlayerConcernDebug.ClubConcernCount>.Add
	|
	|-RVA: 0x29D078C Offset: 0x29D078C VA: 0x29D078C
	|-List<SQLiteConnection.IndexedColumn>.Add
	|
	|-RVA: 0x29F0F98 Offset: 0x29F0F98 VA: 0x29F0F98
	|-List<bool>.Add
	|
	|-RVA: 0x29F404C Offset: 0x29F404C VA: 0x29F404C
	|-List<byte>.Add
	|
	|-RVA: 0x29F70E0 Offset: 0x29F70E0 VA: 0x29F70E0
	|-List<char>.Add
	|
	|-RVA: 0x29FA178 Offset: 0x29FA178 VA: 0x29FA178
	|-List<DictionaryEntry>.Add
	|
	|-RVA: 0x295E4AC Offset: 0x295E4AC VA: 0x295E4AC
	|-List<KeyValuePair<Action, float>>.Add
	|-List<KeyValuePair<object, float>>.Add
	|
	|-RVA: 0x29FD2C0 Offset: 0x29FD2C0 VA: 0x29FD2C0
	|-List<KeyValuePair<DateTime, object>>.Add
	|-List<KeyValuePair<DateTime, TimeType>>.Add
	|
	|-RVA: 0x2A00408 Offset: 0x2A00408 VA: 0x2A00408
	|-List<KeyValuePair<short, object>>.Add
	|
	|-RVA: 0x2A0352C Offset: 0x2A0352C VA: 0x2A0352C
	|-List<KeyValuePair<int, byte>>.Add
	|
	|-RVA: 0x2A065C4 Offset: 0x2A065C4 VA: 0x2A065C4
	|-List<KeyValuePair<int, DateTime>>.Add
	|
	|-RVA: 0x2A096E8 Offset: 0x2A096E8 VA: 0x2A096E8
	|-List<KeyValuePair<int, short>>.Add
	|
	|-RVA: 0x2952110 Offset: 0x2952110 VA: 0x2952110
	|-List<KeyValuePair<int, int>>.Add
	|
	|-RVA: 0x29551A8 Offset: 0x29551A8 VA: 0x29551A8
	|-List<KeyValuePair<int, object>>.Add
	|
	|-RVA: 0x29582CC Offset: 0x29582CC VA: 0x29582CC
	|-List<KeyValuePair<int, float>>.Add
	|
	|-RVA: 0x295B364 Offset: 0x295B364 VA: 0x295B364
	|-List<KeyValuePair<object, object>>.Add
	|
	|-RVA: 0x29615D0 Offset: 0x29615D0 VA: 0x29615D0
	|-List<KeyValuePair<float, int>>.Add
	|
	|-RVA: 0x2964644 Offset: 0x2964644 VA: 0x2964644
	|-List<DateTime>.Add
	|
	|-RVA: 0x29676DC Offset: 0x29676DC VA: 0x29676DC
	|-List<DateTimeOffset>.Add
	|
	|-RVA: 0x296A824 Offset: 0x296A824 VA: 0x296A824
	|-List<Decimal>.Add
	|
	|-RVA: 0x2AAC6A0 Offset: 0x2AAC6A0 VA: 0x2AAC6A0
	|-List<double>.Add
	|
	|-RVA: 0x2AAF768 Offset: 0x2AAF768 VA: 0x2AAF768
	|-List<ZipGenericExtraField>.Add
	|
	|-RVA: 0x2AB288C Offset: 0x2AB288C VA: 0x2AB288C
	|-List<short>.Add
	|
	|-RVA: 0x2AB5900 Offset: 0x2AB5900 VA: 0x2AB5900
	|-List<int>.Add
	|
	|-RVA: 0x2ABB9E8 Offset: 0x2ABB9E8 VA: 0x2ABB9E8
	|-List<long>.Add
	|
	|-RVA: 0x2ABEA5C Offset: 0x2ABEA5C VA: 0x2ABEA5C
	|-List<IntPtr>.Add
	|
	|-RVA: 0x2AC1AF4 Offset: 0x2AC1AF4 VA: 0x2AC1AF4
	|-List<InterpretedFrameInfo>.Add
	|
	|-RVA: 0x2A4D0EC Offset: 0x2A4D0EC VA: 0x2A4D0EC
	|-List<sbyte>.Add
	|
	|-RVA: 0x2A5017C Offset: 0x2A5017C VA: 0x2A5017C
	|-List<float>.Add
	|
	|-RVA: 0x2A53220 Offset: 0x2A53220 VA: 0x2A53220
	|-List<TimeSpan>.Add
	|
	|-RVA: 0x2A56294 Offset: 0x2A56294 VA: 0x2A56294
	|-List<ushort>.Add
	|
	|-RVA: 0x2A59308 Offset: 0x2A59308 VA: 0x2A59308
	|-List<uint>.Add
	|
	|-RVA: 0x2A5C37C Offset: 0x2A5C37C VA: 0x2A5C37C
	|-List<ulong>.Add
	|
	|-RVA: 0x2A5F414 Offset: 0x2A5F414 VA: 0x2A5F414
	|-List<ValueTuple<int, object>>.Add
	|
	|-RVA: 0x2A625E0 Offset: 0x2A625E0 VA: 0x2A625E0
	|-List<ValueTuple<object, ValueTuple<object, int>>>.Add
	|-List<ValueTuple<object, ValueTuple<Type, int>>>.Add
	|
	|-RVA: 0x2A65AF0 Offset: 0x2A65AF0 VA: 0x2A65AF0
	|-List<RangePositionInfo>.Add
	|
	|-RVA: 0x28C34D8 Offset: 0x28C34D8 VA: 0x28C34D8
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.Add
	|
	|-RVA: 0x28C66A4 Offset: 0x28C66A4 VA: 0x28C66A4
	|-List<TexturePacker.SpriteData>.Add
	|
	|-RVA: 0x28C9C64 Offset: 0x28C9C64 VA: 0x28C9C64
	|-List<Settings.NotificationProfile>.Add
	|
	|-RVA: 0x28CD224 Offset: 0x28CD224 VA: 0x28CD224
	|-List<AnimatorClipInfo>.Add
	|
	|-RVA: 0x28D02BC Offset: 0x28D02BC VA: 0x28D02BC
	|-List<BeforeRenderHelper.OrderBlock>.Add
	|
	|-RVA: 0x28D33E0 Offset: 0x28D33E0 VA: 0x28D33E0
	|-List<Color32>.Add
	|
	|-RVA: 0x28D6498 Offset: 0x28D6498 VA: 0x28D6498
	|-List<Color>.Add
	|
	|-RVA: 0x28D973C Offset: 0x28D973C VA: 0x28D973C
	|-List<RaycastResult>.Add
	|
	|-RVA: 0x28DCD10 Offset: 0x28DCD10 VA: 0x28DCD10
	|-List<RenderGraphMutableResource>.Add
	|
	|-RVA: 0x29351C8 Offset: 0x29351C8 VA: 0x29351C8
	|-List<RenderGraphResource>.Add
	|
	|-RVA: 0x29382E4 Offset: 0x29382E4 VA: 0x29382E4
	|-List<ContourVertex>.Add
	|
	|-RVA: 0x293B87C Offset: 0x293B87C VA: 0x293B87C
	|-List<ShadowUtility.Edge>.Add
	|
	|-RVA: 0x293ED68 Offset: 0x293ED68 VA: 0x293ED68
	|-List<GradientAlphaKey>.Add
	|
	|-RVA: 0x2941F44 Offset: 0x2941F44 VA: 0x2941F44
	|-List<GradientColorKey>.Add
	|
	|-RVA: 0x29454D8 Offset: 0x29454D8 VA: 0x29454D8
	|-List<Matrix4x4>.Add
	|
	|-RVA: 0x2948A08 Offset: 0x2948A08 VA: 0x2948A08
	|-List<Playable>.Add
	|
	|-RVA: 0x294BB98 Offset: 0x294BB98 VA: 0x294BB98
	|-List<PlayableBinding>.Add
	|
	|-RVA: 0x294EF18 Offset: 0x294EF18 VA: 0x294EF18
	|-List<Quaternion>.Add
	|
	|-RVA: 0x29789A8 Offset: 0x29789A8 VA: 0x29789A8
	|-List<RaycastHit2D>.Add
	|
	|-RVA: 0x297BECC Offset: 0x297BECC VA: 0x297BECC
	|-List<ShaderTagId>.Add
	|
	|-RVA: 0x297EF74 Offset: 0x297EF74 VA: 0x297EF74
	|-List<GlyphRect>.Add
	|
	|-RVA: 0x2982150 Offset: 0x2982150 VA: 0x2982150
	|-List<AnimationOutputWeightProcessor.WeightInfo>.Add
	|
	|-RVA: 0x298571C Offset: 0x298571C VA: 0x298571C
	|-List<IntervalTreeNode>.Add
	|
	|-RVA: 0x2988CB0 Offset: 0x2988CB0 VA: 0x2988CB0
	|-List<IntervalTree.Entry<object>>.Add
	|
	|-RVA: 0x298C244 Offset: 0x298C244 VA: 0x298C244
	|-List<TimeNotificationBehaviour.NotificationEntry>.Add
	|
	|-RVA: 0x298F770 Offset: 0x298F770 VA: 0x298F770
	|-List<UICharInfo>.Add
	|
	|-RVA: 0x29929AC Offset: 0x29929AC VA: 0x29929AC
	|-List<UILineInfo>.Add
	|
	|-RVA: 0x263260C Offset: 0x263260C VA: 0x263260C
	|-List<UIVertex>.Add
	|
	|-RVA: 0x2635C44 Offset: 0x2635C44 VA: 0x2635C44
	|-List<UnitySynchronizationContext.WorkRequest>.Add
	|
	|-RVA: 0x2639134 Offset: 0x2639134 VA: 0x2639134
	|-List<Vector2>.Add
	|
	|-RVA: 0x263C2A8 Offset: 0x263C2A8 VA: 0x263C2A8
	|-List<Vector3>.Add
	|
	|-RVA: 0x263F4F4 Offset: 0x263F4F4 VA: 0x263F4F4
	|-List<Vector4>.Add
	|
	|-RVA: 0x2642794 Offset: 0x2642794 VA: 0x2642794
	|-List<paragraph>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 20
	private int System.Collections.IList.Add(object item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E618B8 Offset: 0x1E618B8 VA: 0x1E618B8
	|-List<BidStackData>.System.Collections.IList.Add
	|
	|-RVA: 0x1E64DA0 Offset: 0x1E64DA0 VA: 0x1E64DA0
	|-List<ButtonInfo>.System.Collections.IList.Add
	|
	|-RVA: 0x1E67F90 Offset: 0x1E67F90 VA: 0x1E67F90
	|-List<CandleChartData.CandleValue>.System.Collections.IList.Add
	|
	|-RVA: 0x1E6B468 Offset: 0x1E6B468 VA: 0x1E6B468
	|-List<DoubleVector2>.System.Collections.IList.Add
	|
	|-RVA: 0x1E6E5E4 Offset: 0x1E6E5E4 VA: 0x1E6E5E4
	|-List<DoubleVector3>.System.Collections.IList.Add
	|
	|-RVA: 0x29D3A34 Offset: 0x29D3A34 VA: 0x29D3A34
	|-List<MixedSeriesGenericValue>.System.Collections.IList.Add
	|
	|-RVA: 0x29D6F8C Offset: 0x29D6F8C VA: 0x29D6F8C
	|-List<ChosenLeague.ClubValue>.System.Collections.IList.Add
	|
	|-RVA: 0x29DA034 Offset: 0x29DA034 VA: 0x29DA034
	|-List<CameraState.CustomBlendable>.System.Collections.IList.Add
	|
	|-RVA: 0x29DD148 Offset: 0x29DD148 VA: 0x29DD148
	|-List<CinemachineClearShot.Pair>.System.Collections.IList.Add
	|
	|-RVA: 0x29E01BC Offset: 0x29E01BC VA: 0x29E01BC
	|-List<CinemachineStateDrivenCamera.HashPair>.System.Collections.IList.Add
	|
	|-RVA: 0x29E3270 Offset: 0x29E3270 VA: 0x29E3270
	|-List<CupTeamsInfo>.System.Collections.IList.Add
	|
	|-RVA: 0x29E6574 Offset: 0x29E6574 VA: 0x29E6574
	|-List<GifImageDesc>.System.Collections.IList.Add
	|
	|-RVA: 0x29E9A28 Offset: 0x29E9A28 VA: 0x29E9A28
	|-List<LeagueWeekNumInfo>.System.Collections.IList.Add
	|
	|-RVA: 0x29ECB74 Offset: 0x29ECB74 VA: 0x29ECB74
	|-List<JsonPosition>.System.Collections.IList.Add
	|
	|-RVA: 0x29B6B10 Offset: 0x29B6B10 VA: 0x29B6B10
	|-List<StructMultiKey<object, object>>.System.Collections.IList.Add
	|
	|-RVA: 0x29B9CFC Offset: 0x29B9CFC VA: 0x29B9CFC
	|-List<BIHNode>.System.Collections.IList.Add
	|
	|-RVA: 0x29BD290 Offset: 0x29BD290 VA: 0x29BD290
	|-List<DFNode>.System.Collections.IList.Add
	|
	|-RVA: 0x29C076C Offset: 0x29C076C VA: 0x29C076C
	|-List<HalfEdgeMesh.Face>.System.Collections.IList.Add
	|
	|-RVA: 0x29C38B8 Offset: 0x29C38B8 VA: 0x29C38B8
	|-List<HalfEdgeMesh.HalfEdge>.System.Collections.IList.Add
	|
	|-RVA: 0x29C6E4C Offset: 0x29C6E4C VA: 0x29C6E4C
	|-List<HalfEdgeMesh.Vertex>.System.Collections.IList.Add
	|
	|-RVA: 0x29CA33C Offset: 0x29CA33C VA: 0x29CA33C
	|-List<StructuralConstraint>.System.Collections.IList.Add
	|
	|-RVA: 0x29CD4D4 Offset: 0x29CD4D4 VA: 0x29CD4D4
	|-List<PlayerConcernDebug.ClubConcernCount>.System.Collections.IList.Add
	|
	|-RVA: 0x2AC4C18 Offset: 0x2AC4C18 VA: 0x2AC4C18
	|-List<RatingBanding>.System.Collections.IList.Add
	|-List<object>.System.Collections.IList.Add
	|
	|-RVA: 0x29D083C Offset: 0x29D083C VA: 0x29D083C
	|-List<SQLiteConnection.IndexedColumn>.System.Collections.IList.Add
	|
	|-RVA: 0x29F103C Offset: 0x29F103C VA: 0x29F103C
	|-List<bool>.System.Collections.IList.Add
	|
	|-RVA: 0x29F40EC Offset: 0x29F40EC VA: 0x29F40EC
	|-List<byte>.System.Collections.IList.Add
	|
	|-RVA: 0x29F7180 Offset: 0x29F7180 VA: 0x29F7180
	|-List<char>.System.Collections.IList.Add
	|
	|-RVA: 0x29FA228 Offset: 0x29FA228 VA: 0x29FA228
	|-List<DictionaryEntry>.System.Collections.IList.Add
	|
	|-RVA: 0x29FD370 Offset: 0x29FD370 VA: 0x29FD370
	|-List<KeyValuePair<DateTime, object>>.System.Collections.IList.Add
	|
	|-RVA: 0x2A004B8 Offset: 0x2A004B8 VA: 0x2A004B8
	|-List<KeyValuePair<short, object>>.System.Collections.IList.Add
	|
	|-RVA: 0x2A035CC Offset: 0x2A035CC VA: 0x2A035CC
	|-List<KeyValuePair<int, byte>>.System.Collections.IList.Add
	|
	|-RVA: 0x2A06674 Offset: 0x2A06674 VA: 0x2A06674
	|-List<KeyValuePair<int, DateTime>>.System.Collections.IList.Add
	|
	|-RVA: 0x2A09788 Offset: 0x2A09788 VA: 0x2A09788
	|-List<KeyValuePair<int, short>>.System.Collections.IList.Add
	|
	|-RVA: 0x29521B0 Offset: 0x29521B0 VA: 0x29521B0
	|-List<KeyValuePair<int, int>>.System.Collections.IList.Add
	|
	|-RVA: 0x2955258 Offset: 0x2955258 VA: 0x2955258
	|-List<KeyValuePair<int, object>>.System.Collections.IList.Add
	|
	|-RVA: 0x295836C Offset: 0x295836C VA: 0x295836C
	|-List<KeyValuePair<int, float>>.System.Collections.IList.Add
	|
	|-RVA: 0x295B414 Offset: 0x295B414 VA: 0x295B414
	|-List<KeyValuePair<object, object>>.System.Collections.IList.Add
	|
	|-RVA: 0x295E55C Offset: 0x295E55C VA: 0x295E55C
	|-List<KeyValuePair<object, float>>.System.Collections.IList.Add
	|
	|-RVA: 0x2961670 Offset: 0x2961670 VA: 0x2961670
	|-List<KeyValuePair<float, int>>.System.Collections.IList.Add
	|
	|-RVA: 0x29646E4 Offset: 0x29646E4 VA: 0x29646E4
	|-List<DateTime>.System.Collections.IList.Add
	|
	|-RVA: 0x296778C Offset: 0x296778C VA: 0x296778C
	|-List<DateTimeOffset>.System.Collections.IList.Add
	|
	|-RVA: 0x296A8D4 Offset: 0x296A8D4 VA: 0x296A8D4
	|-List<Decimal>.System.Collections.IList.Add
	|
	|-RVA: 0x2AAC748 Offset: 0x2AAC748 VA: 0x2AAC748
	|-List<double>.System.Collections.IList.Add
	|
	|-RVA: 0x2AAF818 Offset: 0x2AAF818 VA: 0x2AAF818
	|-List<ZipGenericExtraField>.System.Collections.IList.Add
	|
	|-RVA: 0x2AB292C Offset: 0x2AB292C VA: 0x2AB292C
	|-List<short>.System.Collections.IList.Add
	|
	|-RVA: 0x2AB59A0 Offset: 0x2AB59A0 VA: 0x2AB59A0
	|-List<int>.System.Collections.IList.Add
	|
	|-RVA: 0x2AB8A14 Offset: 0x2AB8A14 VA: 0x2AB8A14
	|-List<Int32Enum>.System.Collections.IList.Add
	|
	|-RVA: 0x2ABBA88 Offset: 0x2ABBA88 VA: 0x2ABBA88
	|-List<long>.System.Collections.IList.Add
	|
	|-RVA: 0x2ABEAFC Offset: 0x2ABEAFC VA: 0x2ABEAFC
	|-List<IntPtr>.System.Collections.IList.Add
	|
	|-RVA: 0x2AC1BA4 Offset: 0x2AC1BA4 VA: 0x2AC1BA4
	|-List<InterpretedFrameInfo>.System.Collections.IList.Add
	|
	|-RVA: 0x2A4D18C Offset: 0x2A4D18C VA: 0x2A4D18C
	|-List<sbyte>.System.Collections.IList.Add
	|
	|-RVA: 0x2A50224 Offset: 0x2A50224 VA: 0x2A50224
	|-List<float>.System.Collections.IList.Add
	|
	|-RVA: 0x2A532C0 Offset: 0x2A532C0 VA: 0x2A532C0
	|-List<TimeSpan>.System.Collections.IList.Add
	|
	|-RVA: 0x2A56334 Offset: 0x2A56334 VA: 0x2A56334
	|-List<ushort>.System.Collections.IList.Add
	|
	|-RVA: 0x2A593A8 Offset: 0x2A593A8 VA: 0x2A593A8
	|-List<uint>.System.Collections.IList.Add
	|
	|-RVA: 0x2A5C41C Offset: 0x2A5C41C VA: 0x2A5C41C
	|-List<ulong>.System.Collections.IList.Add
	|
	|-RVA: 0x2A5F4C4 Offset: 0x2A5F4C4 VA: 0x2A5F4C4
	|-List<ValueTuple<int, object>>.System.Collections.IList.Add
	|
	|-RVA: 0x2A626B0 Offset: 0x2A626B0 VA: 0x2A626B0
	|-List<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.IList.Add
	|
	|-RVA: 0x2A65BA0 Offset: 0x2A65BA0 VA: 0x2A65BA0
	|-List<RangePositionInfo>.System.Collections.IList.Add
	|
	|-RVA: 0x28C3588 Offset: 0x28C3588 VA: 0x28C3588
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.IList.Add
	|
	|-RVA: 0x28C6774 Offset: 0x28C6774 VA: 0x28C6774
	|-List<TexturePacker.SpriteData>.System.Collections.IList.Add
	|
	|-RVA: 0x28C9D3C Offset: 0x28C9D3C VA: 0x28C9D3C
	|-List<Settings.NotificationProfile>.System.Collections.IList.Add
	|
	|-RVA: 0x28CD2C4 Offset: 0x28CD2C4 VA: 0x28CD2C4
	|-List<AnimatorClipInfo>.System.Collections.IList.Add
	|
	|-RVA: 0x28D036C Offset: 0x28D036C VA: 0x28D036C
	|-List<BeforeRenderHelper.OrderBlock>.System.Collections.IList.Add
	|
	|-RVA: 0x28D3480 Offset: 0x28D3480 VA: 0x28D3480
	|-List<Color32>.System.Collections.IList.Add
	|
	|-RVA: 0x28D655C Offset: 0x28D655C VA: 0x28D655C
	|-List<Color>.System.Collections.IList.Add
	|
	|-RVA: 0x28D9814 Offset: 0x28D9814 VA: 0x28D9814
	|-List<RaycastResult>.System.Collections.IList.Add
	|
	|-RVA: 0x28DCDC8 Offset: 0x28DCDC8 VA: 0x28DCDC8
	|-List<RenderGraphMutableResource>.System.Collections.IList.Add
	|
	|-RVA: 0x2935268 Offset: 0x2935268 VA: 0x2935268
	|-List<RenderGraphResource>.System.Collections.IList.Add
	|
	|-RVA: 0x29383B4 Offset: 0x29383B4 VA: 0x29383B4
	|-List<ContourVertex>.System.Collections.IList.Add
	|
	|-RVA: 0x293B94C Offset: 0x293B94C VA: 0x293B94C
	|-List<ShadowUtility.Edge>.System.Collections.IList.Add
	|
	|-RVA: 0x293EE18 Offset: 0x293EE18 VA: 0x293EE18
	|-List<GradientAlphaKey>.System.Collections.IList.Add
	|
	|-RVA: 0x2942014 Offset: 0x2942014 VA: 0x2942014
	|-List<GradientColorKey>.System.Collections.IList.Add
	|
	|-RVA: 0x29455A8 Offset: 0x29455A8 VA: 0x29455A8
	|-List<Matrix4x4>.System.Collections.IList.Add
	|
	|-RVA: 0x2948AB8 Offset: 0x2948AB8 VA: 0x2948AB8
	|-List<Playable>.System.Collections.IList.Add
	|
	|-RVA: 0x294BC50 Offset: 0x294BC50 VA: 0x294BC50
	|-List<PlayableBinding>.System.Collections.IList.Add
	|
	|-RVA: 0x294EFDC Offset: 0x294EFDC VA: 0x294EFDC
	|-List<Quaternion>.System.Collections.IList.Add
	|
	|-RVA: 0x2978A78 Offset: 0x2978A78 VA: 0x2978A78
	|-List<RaycastHit2D>.System.Collections.IList.Add
	|
	|-RVA: 0x297BF6C Offset: 0x297BF6C VA: 0x297BF6C
	|-List<ShaderTagId>.System.Collections.IList.Add
	|
	|-RVA: 0x297F024 Offset: 0x297F024 VA: 0x297F024
	|-List<GlyphRect>.System.Collections.IList.Add
	|
	|-RVA: 0x2982220 Offset: 0x2982220 VA: 0x2982220
	|-List<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.Add
	|
	|-RVA: 0x29857EC Offset: 0x29857EC VA: 0x29857EC
	|-List<IntervalTreeNode>.System.Collections.IList.Add
	|
	|-RVA: 0x2988D80 Offset: 0x2988D80 VA: 0x2988D80
	|-List<IntervalTree.Entry<object>>.System.Collections.IList.Add
	|
	|-RVA: 0x298C314 Offset: 0x298C314 VA: 0x298C314
	|-List<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.Add
	|
	|-RVA: 0x298F834 Offset: 0x298F834 VA: 0x298F834
	|-List<UICharInfo>.System.Collections.IList.Add
	|
	|-RVA: 0x2992A5C Offset: 0x2992A5C VA: 0x2992A5C
	|-List<UILineInfo>.System.Collections.IList.Add
	|
	|-RVA: 0x26326E4 Offset: 0x26326E4 VA: 0x26326E4
	|-List<UIVertex>.System.Collections.IList.Add
	|
	|-RVA: 0x2635D14 Offset: 0x2635D14 VA: 0x2635D14
	|-List<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.Add
	|
	|-RVA: 0x26391E4 Offset: 0x26391E4 VA: 0x26391E4
	|-List<Vector2>.System.Collections.IList.Add
	|
	|-RVA: 0x263C36C Offset: 0x263C36C VA: 0x263C36C
	|-List<Vector3>.System.Collections.IList.Add
	|
	|-RVA: 0x263F5B8 Offset: 0x263F5B8 VA: 0x263F5B8
	|-List<Vector4>.System.Collections.IList.Add
	|
	|-RVA: 0x2642864 Offset: 0x2642864 VA: 0x2642864
	|-List<paragraph>.System.Collections.IList.Add
	*/

	// RVA: -1 Offset: -1
	public void AddRange(IEnumerable<T> collection) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E61A90 Offset: 0x1E61A90 VA: 0x1E61A90
	|-List<BidStackData>.AddRange
	|
	|-RVA: 0x1E64F60 Offset: 0x1E64F60 VA: 0x1E64F60
	|-List<ButtonInfo>.AddRange
	|
	|-RVA: 0x1E68168 Offset: 0x1E68168 VA: 0x1E68168
	|-List<CandleChartData.CandleValue>.AddRange
	|
	|-RVA: 0x1E6B628 Offset: 0x1E6B628 VA: 0x1E6B628
	|-List<DoubleVector2>.AddRange
	|
	|-RVA: 0x1E6E7A8 Offset: 0x1E6E7A8 VA: 0x1E6E7A8
	|-List<DoubleVector3>.AddRange
	|
	|-RVA: 0x29D3C0C Offset: 0x29D3C0C VA: 0x29D3C0C
	|-List<MixedSeriesGenericValue>.AddRange
	|
	|-RVA: 0x29D714C Offset: 0x29D714C VA: 0x29D714C
	|-List<ChosenLeague.ClubValue>.AddRange
	|
	|-RVA: 0x2AC4DCC Offset: 0x2AC4DCC VA: 0x2AC4DCC
	|-List<ChosenLeague>.AddRange
	|-List<ClubObjectivesData>.AddRange
	|-List<ES2SpreadsheetRow>.AddRange
	|-List<Fixture>.AddRange
	|-List<Action>.AddRange
	|-List<object>.AddRange
	|-List<MemberInfo>.AddRange
	|-List<PropertyInfo>.AddRange
	|-List<ExceptionDispatchInfo>.AddRange
	|-List<string>.AddRange
	|-List<TimeZoneInfo.AdjustmentRule>.AddRange
	|-List<TimeZoneInfo>.AddRange
	|-List<WeakReference>.AddRange
	|-List<TMP_Dropdown.OptionData>.AddRange
	|-List<Transfer>.AddRange
	|-List<BaseInvokableCall>.AddRange
	|-List<IAnimationWindowPreview>.AddRange
	|-List<ProductDescription>.AddRange
	|-List<GooglePurchase>.AddRange
	|-List<PayoutDefinition>.AddRange
	|-List<IMarker>.AddRange
	|-List<TimelineClip>.AddRange
	|-List<TrackAsset>.AddRange
	|-List<Dropdown.OptionData>.AddRange
	|
	|-RVA: 0x29DA1F4 Offset: 0x29DA1F4 VA: 0x29DA1F4
	|-List<CameraState.CustomBlendable>.AddRange
	|
	|-RVA: 0x29DD308 Offset: 0x29DD308 VA: 0x29DD308
	|-List<CinemachineClearShot.Pair>.AddRange
	|
	|-RVA: 0x29E037C Offset: 0x29E037C VA: 0x29E037C
	|-List<CinemachineStateDrivenCamera.HashPair>.AddRange
	|
	|-RVA: 0x29E3438 Offset: 0x29E3438 VA: 0x29E3438
	|-List<CupTeamsInfo>.AddRange
	|
	|-RVA: 0x29E674C Offset: 0x29E674C VA: 0x29E674C
	|-List<GifImageDesc>.AddRange
	|
	|-RVA: 0x29E9BE8 Offset: 0x29E9BE8 VA: 0x29E9BE8
	|-List<LeagueWeekNumInfo>.AddRange
	|
	|-RVA: 0x29ECD4C Offset: 0x29ECD4C VA: 0x29ECD4C
	|-List<JsonPosition>.AddRange
	|
	|-RVA: 0x29B6CD0 Offset: 0x29B6CD0 VA: 0x29B6CD0
	|-List<StructMultiKey<object, object>>.AddRange
	|
	|-RVA: 0x29B9ED4 Offset: 0x29B9ED4 VA: 0x29B9ED4
	|-List<BIHNode>.AddRange
	|
	|-RVA: 0x29BD468 Offset: 0x29BD468 VA: 0x29BD468
	|-List<DFNode>.AddRange
	|
	|-RVA: 0x29C092C Offset: 0x29C092C VA: 0x29C092C
	|-List<HalfEdgeMesh.Face>.AddRange
	|
	|-RVA: 0x29C3A90 Offset: 0x29C3A90 VA: 0x29C3A90
	|-List<HalfEdgeMesh.HalfEdge>.AddRange
	|
	|-RVA: 0x29C7024 Offset: 0x29C7024 VA: 0x29C7024
	|-List<HalfEdgeMesh.Vertex>.AddRange
	|
	|-RVA: 0x29CA4FC Offset: 0x29CA4FC VA: 0x29CA4FC
	|-List<StructuralConstraint>.AddRange
	|
	|-RVA: 0x29CD6A4 Offset: 0x29CD6A4 VA: 0x29CD6A4
	|-List<PlayerConcernDebug.ClubConcernCount>.AddRange
	|
	|-RVA: 0x29D09FC Offset: 0x29D09FC VA: 0x29D09FC
	|-List<SQLiteConnection.IndexedColumn>.AddRange
	|
	|-RVA: 0x29F11FC Offset: 0x29F11FC VA: 0x29F11FC
	|-List<bool>.AddRange
	|
	|-RVA: 0x29F42AC Offset: 0x29F42AC VA: 0x29F42AC
	|-List<byte>.AddRange
	|
	|-RVA: 0x29F7340 Offset: 0x29F7340 VA: 0x29F7340
	|-List<char>.AddRange
	|
	|-RVA: 0x29FA3E8 Offset: 0x29FA3E8 VA: 0x29FA3E8
	|-List<DictionaryEntry>.AddRange
	|
	|-RVA: 0x29FD530 Offset: 0x29FD530 VA: 0x29FD530
	|-List<KeyValuePair<DateTime, object>>.AddRange
	|
	|-RVA: 0x2A00678 Offset: 0x2A00678 VA: 0x2A00678
	|-List<KeyValuePair<short, object>>.AddRange
	|
	|-RVA: 0x2A0378C Offset: 0x2A0378C VA: 0x2A0378C
	|-List<KeyValuePair<int, byte>>.AddRange
	|
	|-RVA: 0x2A06834 Offset: 0x2A06834 VA: 0x2A06834
	|-List<KeyValuePair<int, DateTime>>.AddRange
	|
	|-RVA: 0x2A09948 Offset: 0x2A09948 VA: 0x2A09948
	|-List<KeyValuePair<int, short>>.AddRange
	|
	|-RVA: 0x2952370 Offset: 0x2952370 VA: 0x2952370
	|-List<KeyValuePair<int, int>>.AddRange
	|
	|-RVA: 0x2955418 Offset: 0x2955418 VA: 0x2955418
	|-List<KeyValuePair<int, object>>.AddRange
	|
	|-RVA: 0x295852C Offset: 0x295852C VA: 0x295852C
	|-List<KeyValuePair<int, float>>.AddRange
	|
	|-RVA: 0x295B5D4 Offset: 0x295B5D4 VA: 0x295B5D4
	|-List<KeyValuePair<object, object>>.AddRange
	|
	|-RVA: 0x295E71C Offset: 0x295E71C VA: 0x295E71C
	|-List<KeyValuePair<object, float>>.AddRange
	|
	|-RVA: 0x2961830 Offset: 0x2961830 VA: 0x2961830
	|-List<KeyValuePair<float, int>>.AddRange
	|
	|-RVA: 0x29648A4 Offset: 0x29648A4 VA: 0x29648A4
	|-List<DateTime>.AddRange
	|
	|-RVA: 0x296794C Offset: 0x296794C VA: 0x296794C
	|-List<DateTimeOffset>.AddRange
	|
	|-RVA: 0x296AA94 Offset: 0x296AA94 VA: 0x296AA94
	|-List<Decimal>.AddRange
	|
	|-RVA: 0x2AAC908 Offset: 0x2AAC908 VA: 0x2AAC908
	|-List<double>.AddRange
	|
	|-RVA: 0x2AAF9D8 Offset: 0x2AAF9D8 VA: 0x2AAF9D8
	|-List<ZipGenericExtraField>.AddRange
	|
	|-RVA: 0x2AB2AEC Offset: 0x2AB2AEC VA: 0x2AB2AEC
	|-List<short>.AddRange
	|
	|-RVA: 0x2AB5B60 Offset: 0x2AB5B60 VA: 0x2AB5B60
	|-List<int>.AddRange
	|
	|-RVA: 0x2AB8BD4 Offset: 0x2AB8BD4 VA: 0x2AB8BD4
	|-List<Int32Enum>.AddRange
	|-List<TacticsController.TacticsInstructionRole>.AddRange
	|
	|-RVA: 0x2ABBC48 Offset: 0x2ABBC48 VA: 0x2ABBC48
	|-List<long>.AddRange
	|
	|-RVA: 0x2ABECBC Offset: 0x2ABECBC VA: 0x2ABECBC
	|-List<IntPtr>.AddRange
	|
	|-RVA: 0x2AC1D64 Offset: 0x2AC1D64 VA: 0x2AC1D64
	|-List<InterpretedFrameInfo>.AddRange
	|
	|-RVA: 0x2A4D34C Offset: 0x2A4D34C VA: 0x2A4D34C
	|-List<sbyte>.AddRange
	|
	|-RVA: 0x2A503E4 Offset: 0x2A503E4 VA: 0x2A503E4
	|-List<float>.AddRange
	|
	|-RVA: 0x2A53480 Offset: 0x2A53480 VA: 0x2A53480
	|-List<TimeSpan>.AddRange
	|
	|-RVA: 0x2A564F4 Offset: 0x2A564F4 VA: 0x2A564F4
	|-List<ushort>.AddRange
	|
	|-RVA: 0x2A59568 Offset: 0x2A59568 VA: 0x2A59568
	|-List<uint>.AddRange
	|
	|-RVA: 0x2A5C5DC Offset: 0x2A5C5DC VA: 0x2A5C5DC
	|-List<ulong>.AddRange
	|
	|-RVA: 0x2A5F684 Offset: 0x2A5F684 VA: 0x2A5F684
	|-List<ValueTuple<int, object>>.AddRange
	|
	|-RVA: 0x2A62888 Offset: 0x2A62888 VA: 0x2A62888
	|-List<ValueTuple<object, ValueTuple<object, int>>>.AddRange
	|
	|-RVA: 0x2A65D60 Offset: 0x2A65D60 VA: 0x2A65D60
	|-List<RangePositionInfo>.AddRange
	|
	|-RVA: 0x28C3748 Offset: 0x28C3748 VA: 0x28C3748
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.AddRange
	|
	|-RVA: 0x28C694C Offset: 0x28C694C VA: 0x28C694C
	|-List<TexturePacker.SpriteData>.AddRange
	|
	|-RVA: 0x28C9F14 Offset: 0x28C9F14 VA: 0x28C9F14
	|-List<Settings.NotificationProfile>.AddRange
	|
	|-RVA: 0x28CD484 Offset: 0x28CD484 VA: 0x28CD484
	|-List<AnimatorClipInfo>.AddRange
	|
	|-RVA: 0x28D052C Offset: 0x28D052C VA: 0x28D052C
	|-List<BeforeRenderHelper.OrderBlock>.AddRange
	|
	|-RVA: 0x28D3640 Offset: 0x28D3640 VA: 0x28D3640
	|-List<Color32>.AddRange
	|
	|-RVA: 0x28D6720 Offset: 0x28D6720 VA: 0x28D6720
	|-List<Color>.AddRange
	|
	|-RVA: 0x28D99EC Offset: 0x28D99EC VA: 0x28D99EC
	|-List<RaycastResult>.AddRange
	|
	|-RVA: 0x28DCF8C Offset: 0x28DCF8C VA: 0x28DCF8C
	|-List<RenderGraphMutableResource>.AddRange
	|
	|-RVA: 0x2935428 Offset: 0x2935428 VA: 0x2935428
	|-List<RenderGraphResource>.AddRange
	|
	|-RVA: 0x293858C Offset: 0x293858C VA: 0x293858C
	|-List<ContourVertex>.AddRange
	|
	|-RVA: 0x293BB24 Offset: 0x293BB24 VA: 0x293BB24
	|-List<ShadowUtility.Edge>.AddRange
	|
	|-RVA: 0x293EFD8 Offset: 0x293EFD8 VA: 0x293EFD8
	|-List<GradientAlphaKey>.AddRange
	|
	|-RVA: 0x29421EC Offset: 0x29421EC VA: 0x29421EC
	|-List<GradientColorKey>.AddRange
	|
	|-RVA: 0x2945780 Offset: 0x2945780 VA: 0x2945780
	|-List<Matrix4x4>.AddRange
	|
	|-RVA: 0x2948C78 Offset: 0x2948C78 VA: 0x2948C78
	|-List<Playable>.AddRange
	|
	|-RVA: 0x294BE20 Offset: 0x294BE20 VA: 0x294BE20
	|-List<PlayableBinding>.AddRange
	|
	|-RVA: 0x294F1A0 Offset: 0x294F1A0 VA: 0x294F1A0
	|-List<Quaternion>.AddRange
	|
	|-RVA: 0x2978C50 Offset: 0x2978C50 VA: 0x2978C50
	|-List<RaycastHit2D>.AddRange
	|
	|-RVA: 0x297C12C Offset: 0x297C12C VA: 0x297C12C
	|-List<ShaderTagId>.AddRange
	|
	|-RVA: 0x297F1E4 Offset: 0x297F1E4 VA: 0x297F1E4
	|-List<GlyphRect>.AddRange
	|
	|-RVA: 0x29823F8 Offset: 0x29823F8 VA: 0x29823F8
	|-List<AnimationOutputWeightProcessor.WeightInfo>.AddRange
	|
	|-RVA: 0x29859C4 Offset: 0x29859C4 VA: 0x29859C4
	|-List<IntervalTreeNode>.AddRange
	|
	|-RVA: 0x2988F58 Offset: 0x2988F58 VA: 0x2988F58
	|-List<IntervalTree.Entry<object>>.AddRange
	|
	|-RVA: 0x298C4EC Offset: 0x298C4EC VA: 0x298C4EC
	|-List<TimeNotificationBehaviour.NotificationEntry>.AddRange
	|
	|-RVA: 0x298F9F8 Offset: 0x298F9F8 VA: 0x298F9F8
	|-List<UICharInfo>.AddRange
	|
	|-RVA: 0x2992C1C Offset: 0x2992C1C VA: 0x2992C1C
	|-List<UILineInfo>.AddRange
	|
	|-RVA: 0x26328BC Offset: 0x26328BC VA: 0x26328BC
	|-List<UIVertex>.AddRange
	|
	|-RVA: 0x2635EEC Offset: 0x2635EEC VA: 0x2635EEC
	|-List<UnitySynchronizationContext.WorkRequest>.AddRange
	|
	|-RVA: 0x26393A4 Offset: 0x26393A4 VA: 0x26393A4
	|-List<Vector2>.AddRange
	|
	|-RVA: 0x263C530 Offset: 0x263C530 VA: 0x263C530
	|-List<Vector3>.AddRange
	|
	|-RVA: 0x263F77C Offset: 0x263F77C VA: 0x263F77C
	|-List<Vector4>.AddRange
	|
	|-RVA: 0x2642A3C Offset: 0x2642A3C VA: 0x2642A3C
	|-List<paragraph>.AddRange
	*/

	// RVA: -1 Offset: -1
	public ReadOnlyCollection<T> AsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2AC4DFC Offset: 0x2AC4DFC VA: 0x2AC4DFC
	|-List<ObiStitcher.Stitch>.AsReadOnly
	|-List<Mesh>.AsReadOnly
	|-List<ProductDefinition>.AsReadOnly
	|-List<DebugUI.Panel>.AsReadOnly
	|-List<VolumeParameter>.AsReadOnly
	|-List<object>.AsReadOnly
	|
	|-RVA: 0x1E61AC0 Offset: 0x1E61AC0 VA: 0x1E61AC0
	|-List<BidStackData>.AsReadOnly
	|
	|-RVA: 0x1E64F90 Offset: 0x1E64F90 VA: 0x1E64F90
	|-List<ButtonInfo>.AsReadOnly
	|
	|-RVA: 0x1E68198 Offset: 0x1E68198 VA: 0x1E68198
	|-List<CandleChartData.CandleValue>.AsReadOnly
	|
	|-RVA: 0x1E6B658 Offset: 0x1E6B658 VA: 0x1E6B658
	|-List<DoubleVector2>.AsReadOnly
	|
	|-RVA: 0x1E6E7D8 Offset: 0x1E6E7D8 VA: 0x1E6E7D8
	|-List<DoubleVector3>.AsReadOnly
	|
	|-RVA: 0x29D3C3C Offset: 0x29D3C3C VA: 0x29D3C3C
	|-List<MixedSeriesGenericValue>.AsReadOnly
	|
	|-RVA: 0x29D717C Offset: 0x29D717C VA: 0x29D717C
	|-List<ChosenLeague.ClubValue>.AsReadOnly
	|
	|-RVA: 0x29DA224 Offset: 0x29DA224 VA: 0x29DA224
	|-List<CameraState.CustomBlendable>.AsReadOnly
	|
	|-RVA: 0x29DD338 Offset: 0x29DD338 VA: 0x29DD338
	|-List<CinemachineClearShot.Pair>.AsReadOnly
	|
	|-RVA: 0x29E03AC Offset: 0x29E03AC VA: 0x29E03AC
	|-List<CinemachineStateDrivenCamera.HashPair>.AsReadOnly
	|
	|-RVA: 0x29E3468 Offset: 0x29E3468 VA: 0x29E3468
	|-List<CupTeamsInfo>.AsReadOnly
	|
	|-RVA: 0x29E677C Offset: 0x29E677C VA: 0x29E677C
	|-List<GifImageDesc>.AsReadOnly
	|
	|-RVA: 0x29E9C18 Offset: 0x29E9C18 VA: 0x29E9C18
	|-List<LeagueWeekNumInfo>.AsReadOnly
	|
	|-RVA: 0x29ECD7C Offset: 0x29ECD7C VA: 0x29ECD7C
	|-List<JsonPosition>.AsReadOnly
	|
	|-RVA: 0x29B6D00 Offset: 0x29B6D00 VA: 0x29B6D00
	|-List<StructMultiKey<object, object>>.AsReadOnly
	|
	|-RVA: 0x29B9F04 Offset: 0x29B9F04 VA: 0x29B9F04
	|-List<BIHNode>.AsReadOnly
	|
	|-RVA: 0x29BD498 Offset: 0x29BD498 VA: 0x29BD498
	|-List<DFNode>.AsReadOnly
	|
	|-RVA: 0x29C095C Offset: 0x29C095C VA: 0x29C095C
	|-List<HalfEdgeMesh.Face>.AsReadOnly
	|
	|-RVA: 0x29C3AC0 Offset: 0x29C3AC0 VA: 0x29C3AC0
	|-List<HalfEdgeMesh.HalfEdge>.AsReadOnly
	|
	|-RVA: 0x29C7054 Offset: 0x29C7054 VA: 0x29C7054
	|-List<HalfEdgeMesh.Vertex>.AsReadOnly
	|
	|-RVA: 0x29CA52C Offset: 0x29CA52C VA: 0x29CA52C
	|-List<StructuralConstraint>.AsReadOnly
	|
	|-RVA: 0x29CD6D4 Offset: 0x29CD6D4 VA: 0x29CD6D4
	|-List<PlayerConcernDebug.ClubConcernCount>.AsReadOnly
	|
	|-RVA: 0x29D0A2C Offset: 0x29D0A2C VA: 0x29D0A2C
	|-List<SQLiteConnection.IndexedColumn>.AsReadOnly
	|
	|-RVA: 0x29F122C Offset: 0x29F122C VA: 0x29F122C
	|-List<bool>.AsReadOnly
	|
	|-RVA: 0x29F42DC Offset: 0x29F42DC VA: 0x29F42DC
	|-List<byte>.AsReadOnly
	|
	|-RVA: 0x29F7370 Offset: 0x29F7370 VA: 0x29F7370
	|-List<char>.AsReadOnly
	|
	|-RVA: 0x29FA418 Offset: 0x29FA418 VA: 0x29FA418
	|-List<DictionaryEntry>.AsReadOnly
	|
	|-RVA: 0x29FD560 Offset: 0x29FD560 VA: 0x29FD560
	|-List<KeyValuePair<DateTime, object>>.AsReadOnly
	|
	|-RVA: 0x2A006A8 Offset: 0x2A006A8 VA: 0x2A006A8
	|-List<KeyValuePair<short, object>>.AsReadOnly
	|
	|-RVA: 0x2A037BC Offset: 0x2A037BC VA: 0x2A037BC
	|-List<KeyValuePair<int, byte>>.AsReadOnly
	|
	|-RVA: 0x2A06864 Offset: 0x2A06864 VA: 0x2A06864
	|-List<KeyValuePair<int, DateTime>>.AsReadOnly
	|
	|-RVA: 0x2A09978 Offset: 0x2A09978 VA: 0x2A09978
	|-List<KeyValuePair<int, short>>.AsReadOnly
	|
	|-RVA: 0x29523A0 Offset: 0x29523A0 VA: 0x29523A0
	|-List<KeyValuePair<int, int>>.AsReadOnly
	|
	|-RVA: 0x2955448 Offset: 0x2955448 VA: 0x2955448
	|-List<KeyValuePair<int, object>>.AsReadOnly
	|
	|-RVA: 0x295855C Offset: 0x295855C VA: 0x295855C
	|-List<KeyValuePair<int, float>>.AsReadOnly
	|
	|-RVA: 0x295B604 Offset: 0x295B604 VA: 0x295B604
	|-List<KeyValuePair<object, object>>.AsReadOnly
	|
	|-RVA: 0x295E74C Offset: 0x295E74C VA: 0x295E74C
	|-List<KeyValuePair<object, float>>.AsReadOnly
	|
	|-RVA: 0x2961860 Offset: 0x2961860 VA: 0x2961860
	|-List<KeyValuePair<float, int>>.AsReadOnly
	|
	|-RVA: 0x29648D4 Offset: 0x29648D4 VA: 0x29648D4
	|-List<DateTime>.AsReadOnly
	|
	|-RVA: 0x296797C Offset: 0x296797C VA: 0x296797C
	|-List<DateTimeOffset>.AsReadOnly
	|
	|-RVA: 0x296AAC4 Offset: 0x296AAC4 VA: 0x296AAC4
	|-List<Decimal>.AsReadOnly
	|
	|-RVA: 0x2AAC938 Offset: 0x2AAC938 VA: 0x2AAC938
	|-List<double>.AsReadOnly
	|
	|-RVA: 0x2AAFA08 Offset: 0x2AAFA08 VA: 0x2AAFA08
	|-List<ZipGenericExtraField>.AsReadOnly
	|
	|-RVA: 0x2AB2B1C Offset: 0x2AB2B1C VA: 0x2AB2B1C
	|-List<short>.AsReadOnly
	|
	|-RVA: 0x2AB5B90 Offset: 0x2AB5B90 VA: 0x2AB5B90
	|-List<int>.AsReadOnly
	|
	|-RVA: 0x2AB8C04 Offset: 0x2AB8C04 VA: 0x2AB8C04
	|-List<Int32Enum>.AsReadOnly
	|
	|-RVA: 0x2ABBC78 Offset: 0x2ABBC78 VA: 0x2ABBC78
	|-List<long>.AsReadOnly
	|
	|-RVA: 0x2ABECEC Offset: 0x2ABECEC VA: 0x2ABECEC
	|-List<IntPtr>.AsReadOnly
	|
	|-RVA: 0x2AC1D94 Offset: 0x2AC1D94 VA: 0x2AC1D94
	|-List<InterpretedFrameInfo>.AsReadOnly
	|
	|-RVA: 0x2A4D37C Offset: 0x2A4D37C VA: 0x2A4D37C
	|-List<sbyte>.AsReadOnly
	|
	|-RVA: 0x2A50414 Offset: 0x2A50414 VA: 0x2A50414
	|-List<float>.AsReadOnly
	|
	|-RVA: 0x2A534B0 Offset: 0x2A534B0 VA: 0x2A534B0
	|-List<TimeSpan>.AsReadOnly
	|
	|-RVA: 0x2A56524 Offset: 0x2A56524 VA: 0x2A56524
	|-List<ushort>.AsReadOnly
	|
	|-RVA: 0x2A59598 Offset: 0x2A59598 VA: 0x2A59598
	|-List<uint>.AsReadOnly
	|
	|-RVA: 0x2A5C60C Offset: 0x2A5C60C VA: 0x2A5C60C
	|-List<ulong>.AsReadOnly
	|
	|-RVA: 0x2A5F6B4 Offset: 0x2A5F6B4 VA: 0x2A5F6B4
	|-List<ValueTuple<int, object>>.AsReadOnly
	|
	|-RVA: 0x2A628B8 Offset: 0x2A628B8 VA: 0x2A628B8
	|-List<ValueTuple<object, ValueTuple<object, int>>>.AsReadOnly
	|
	|-RVA: 0x2A65D90 Offset: 0x2A65D90 VA: 0x2A65D90
	|-List<RangePositionInfo>.AsReadOnly
	|
	|-RVA: 0x28C3778 Offset: 0x28C3778 VA: 0x28C3778
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.AsReadOnly
	|
	|-RVA: 0x28C697C Offset: 0x28C697C VA: 0x28C697C
	|-List<TexturePacker.SpriteData>.AsReadOnly
	|
	|-RVA: 0x28C9F44 Offset: 0x28C9F44 VA: 0x28C9F44
	|-List<Settings.NotificationProfile>.AsReadOnly
	|
	|-RVA: 0x28CD4B4 Offset: 0x28CD4B4 VA: 0x28CD4B4
	|-List<AnimatorClipInfo>.AsReadOnly
	|
	|-RVA: 0x28D055C Offset: 0x28D055C VA: 0x28D055C
	|-List<BeforeRenderHelper.OrderBlock>.AsReadOnly
	|
	|-RVA: 0x28D3670 Offset: 0x28D3670 VA: 0x28D3670
	|-List<Color32>.AsReadOnly
	|
	|-RVA: 0x28D6750 Offset: 0x28D6750 VA: 0x28D6750
	|-List<Color>.AsReadOnly
	|
	|-RVA: 0x28D9A1C Offset: 0x28D9A1C VA: 0x28D9A1C
	|-List<RaycastResult>.AsReadOnly
	|
	|-RVA: 0x28DCFBC Offset: 0x28DCFBC VA: 0x28DCFBC
	|-List<RenderGraphMutableResource>.AsReadOnly
	|
	|-RVA: 0x2935458 Offset: 0x2935458 VA: 0x2935458
	|-List<RenderGraphResource>.AsReadOnly
	|
	|-RVA: 0x29385BC Offset: 0x29385BC VA: 0x29385BC
	|-List<ContourVertex>.AsReadOnly
	|
	|-RVA: 0x293BB54 Offset: 0x293BB54 VA: 0x293BB54
	|-List<ShadowUtility.Edge>.AsReadOnly
	|
	|-RVA: 0x293F008 Offset: 0x293F008 VA: 0x293F008
	|-List<GradientAlphaKey>.AsReadOnly
	|
	|-RVA: 0x294221C Offset: 0x294221C VA: 0x294221C
	|-List<GradientColorKey>.AsReadOnly
	|
	|-RVA: 0x29457B0 Offset: 0x29457B0 VA: 0x29457B0
	|-List<Matrix4x4>.AsReadOnly
	|
	|-RVA: 0x2948CA8 Offset: 0x2948CA8 VA: 0x2948CA8
	|-List<Playable>.AsReadOnly
	|
	|-RVA: 0x294BE50 Offset: 0x294BE50 VA: 0x294BE50
	|-List<PlayableBinding>.AsReadOnly
	|
	|-RVA: 0x294F1D0 Offset: 0x294F1D0 VA: 0x294F1D0
	|-List<Quaternion>.AsReadOnly
	|
	|-RVA: 0x2978C80 Offset: 0x2978C80 VA: 0x2978C80
	|-List<RaycastHit2D>.AsReadOnly
	|
	|-RVA: 0x297C15C Offset: 0x297C15C VA: 0x297C15C
	|-List<ShaderTagId>.AsReadOnly
	|
	|-RVA: 0x297F214 Offset: 0x297F214 VA: 0x297F214
	|-List<GlyphRect>.AsReadOnly
	|
	|-RVA: 0x2982428 Offset: 0x2982428 VA: 0x2982428
	|-List<AnimationOutputWeightProcessor.WeightInfo>.AsReadOnly
	|
	|-RVA: 0x29859F4 Offset: 0x29859F4 VA: 0x29859F4
	|-List<IntervalTreeNode>.AsReadOnly
	|
	|-RVA: 0x2988F88 Offset: 0x2988F88 VA: 0x2988F88
	|-List<IntervalTree.Entry<object>>.AsReadOnly
	|
	|-RVA: 0x298C51C Offset: 0x298C51C VA: 0x298C51C
	|-List<TimeNotificationBehaviour.NotificationEntry>.AsReadOnly
	|
	|-RVA: 0x298FA28 Offset: 0x298FA28 VA: 0x298FA28
	|-List<UICharInfo>.AsReadOnly
	|
	|-RVA: 0x2992C4C Offset: 0x2992C4C VA: 0x2992C4C
	|-List<UILineInfo>.AsReadOnly
	|
	|-RVA: 0x26328EC Offset: 0x26328EC VA: 0x26328EC
	|-List<UIVertex>.AsReadOnly
	|
	|-RVA: 0x2635F1C Offset: 0x2635F1C VA: 0x2635F1C
	|-List<UnitySynchronizationContext.WorkRequest>.AsReadOnly
	|
	|-RVA: 0x26393D4 Offset: 0x26393D4 VA: 0x26393D4
	|-List<Vector2>.AsReadOnly
	|
	|-RVA: 0x263C560 Offset: 0x263C560 VA: 0x263C560
	|-List<Vector3>.AsReadOnly
	|
	|-RVA: 0x263F7AC Offset: 0x263F7AC VA: 0x263F7AC
	|-List<Vector4>.AsReadOnly
	|
	|-RVA: 0x2642A6C Offset: 0x2642A6C VA: 0x2642A6C
	|-List<paragraph>.AsReadOnly
	*/

	// RVA: -1 Offset: -1
	public int BinarySearch(int index, int count, T item, IComparer<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E61B2C Offset: 0x1E61B2C VA: 0x1E61B2C
	|-List<BidStackData>.BinarySearch
	|
	|-RVA: 0x1E64FFC Offset: 0x1E64FFC VA: 0x1E64FFC
	|-List<ButtonInfo>.BinarySearch
	|
	|-RVA: 0x1E68204 Offset: 0x1E68204 VA: 0x1E68204
	|-List<CandleChartData.CandleValue>.BinarySearch
	|
	|-RVA: 0x1E6B6C4 Offset: 0x1E6B6C4 VA: 0x1E6B6C4
	|-List<DoubleVector2>.BinarySearch
	|
	|-RVA: 0x1E6E844 Offset: 0x1E6E844 VA: 0x1E6E844
	|-List<DoubleVector3>.BinarySearch
	|
	|-RVA: 0x29D3CA8 Offset: 0x29D3CA8 VA: 0x29D3CA8
	|-List<MixedSeriesGenericValue>.BinarySearch
	|
	|-RVA: 0x29D71E8 Offset: 0x29D71E8 VA: 0x29D71E8
	|-List<ChosenLeague.ClubValue>.BinarySearch
	|
	|-RVA: 0x29DA290 Offset: 0x29DA290 VA: 0x29DA290
	|-List<CameraState.CustomBlendable>.BinarySearch
	|
	|-RVA: 0x29DD3A4 Offset: 0x29DD3A4 VA: 0x29DD3A4
	|-List<CinemachineClearShot.Pair>.BinarySearch
	|
	|-RVA: 0x29E0418 Offset: 0x29E0418 VA: 0x29E0418
	|-List<CinemachineStateDrivenCamera.HashPair>.BinarySearch
	|
	|-RVA: 0x29E34D4 Offset: 0x29E34D4 VA: 0x29E34D4
	|-List<CupTeamsInfo>.BinarySearch
	|
	|-RVA: 0x29E67E8 Offset: 0x29E67E8 VA: 0x29E67E8
	|-List<GifImageDesc>.BinarySearch
	|
	|-RVA: 0x29E9C84 Offset: 0x29E9C84 VA: 0x29E9C84
	|-List<LeagueWeekNumInfo>.BinarySearch
	|
	|-RVA: 0x29ECDE8 Offset: 0x29ECDE8 VA: 0x29ECDE8
	|-List<JsonPosition>.BinarySearch
	|
	|-RVA: 0x29B6D6C Offset: 0x29B6D6C VA: 0x29B6D6C
	|-List<StructMultiKey<object, object>>.BinarySearch
	|
	|-RVA: 0x29B9F70 Offset: 0x29B9F70 VA: 0x29B9F70
	|-List<BIHNode>.BinarySearch
	|
	|-RVA: 0x29BD504 Offset: 0x29BD504 VA: 0x29BD504
	|-List<DFNode>.BinarySearch
	|
	|-RVA: 0x29C09C8 Offset: 0x29C09C8 VA: 0x29C09C8
	|-List<HalfEdgeMesh.Face>.BinarySearch
	|
	|-RVA: 0x29C3B2C Offset: 0x29C3B2C VA: 0x29C3B2C
	|-List<HalfEdgeMesh.HalfEdge>.BinarySearch
	|
	|-RVA: 0x29C70C0 Offset: 0x29C70C0 VA: 0x29C70C0
	|-List<HalfEdgeMesh.Vertex>.BinarySearch
	|
	|-RVA: 0x29CA598 Offset: 0x29CA598 VA: 0x29CA598
	|-List<StructuralConstraint>.BinarySearch
	|
	|-RVA: 0x29CD740 Offset: 0x29CD740 VA: 0x29CD740
	|-List<PlayerConcernDebug.ClubConcernCount>.BinarySearch
	|
	|-RVA: 0x29D0A98 Offset: 0x29D0A98 VA: 0x29D0A98
	|-List<SQLiteConnection.IndexedColumn>.BinarySearch
	|
	|-RVA: 0x29F1298 Offset: 0x29F1298 VA: 0x29F1298
	|-List<bool>.BinarySearch
	|
	|-RVA: 0x29F4348 Offset: 0x29F4348 VA: 0x29F4348
	|-List<byte>.BinarySearch
	|
	|-RVA: 0x29F73DC Offset: 0x29F73DC VA: 0x29F73DC
	|-List<char>.BinarySearch
	|
	|-RVA: 0x29FA484 Offset: 0x29FA484 VA: 0x29FA484
	|-List<DictionaryEntry>.BinarySearch
	|
	|-RVA: 0x29FD5CC Offset: 0x29FD5CC VA: 0x29FD5CC
	|-List<KeyValuePair<DateTime, object>>.BinarySearch
	|
	|-RVA: 0x2A00714 Offset: 0x2A00714 VA: 0x2A00714
	|-List<KeyValuePair<short, object>>.BinarySearch
	|
	|-RVA: 0x2A03828 Offset: 0x2A03828 VA: 0x2A03828
	|-List<KeyValuePair<int, byte>>.BinarySearch
	|
	|-RVA: 0x2A068D0 Offset: 0x2A068D0 VA: 0x2A068D0
	|-List<KeyValuePair<int, DateTime>>.BinarySearch
	|
	|-RVA: 0x2A099E4 Offset: 0x2A099E4 VA: 0x2A099E4
	|-List<KeyValuePair<int, short>>.BinarySearch
	|
	|-RVA: 0x295240C Offset: 0x295240C VA: 0x295240C
	|-List<KeyValuePair<int, int>>.BinarySearch
	|
	|-RVA: 0x29554B4 Offset: 0x29554B4 VA: 0x29554B4
	|-List<KeyValuePair<int, object>>.BinarySearch
	|
	|-RVA: 0x29585C8 Offset: 0x29585C8 VA: 0x29585C8
	|-List<KeyValuePair<int, float>>.BinarySearch
	|
	|-RVA: 0x295B670 Offset: 0x295B670 VA: 0x295B670
	|-List<KeyValuePair<object, object>>.BinarySearch
	|
	|-RVA: 0x295E7B8 Offset: 0x295E7B8 VA: 0x295E7B8
	|-List<KeyValuePair<object, float>>.BinarySearch
	|
	|-RVA: 0x29618CC Offset: 0x29618CC VA: 0x29618CC
	|-List<KeyValuePair<float, int>>.BinarySearch
	|
	|-RVA: 0x2964940 Offset: 0x2964940 VA: 0x2964940
	|-List<DateTime>.BinarySearch
	|
	|-RVA: 0x29679E8 Offset: 0x29679E8 VA: 0x29679E8
	|-List<DateTimeOffset>.BinarySearch
	|
	|-RVA: 0x296AB30 Offset: 0x296AB30 VA: 0x296AB30
	|-List<Decimal>.BinarySearch
	|
	|-RVA: 0x2AAC9A4 Offset: 0x2AAC9A4 VA: 0x2AAC9A4
	|-List<double>.BinarySearch
	|
	|-RVA: 0x2AAFA74 Offset: 0x2AAFA74 VA: 0x2AAFA74
	|-List<ZipGenericExtraField>.BinarySearch
	|
	|-RVA: 0x2AB2B88 Offset: 0x2AB2B88 VA: 0x2AB2B88
	|-List<short>.BinarySearch
	|
	|-RVA: 0x2AB5BFC Offset: 0x2AB5BFC VA: 0x2AB5BFC
	|-List<int>.BinarySearch
	|
	|-RVA: 0x2AB8C70 Offset: 0x2AB8C70 VA: 0x2AB8C70
	|-List<Int32Enum>.BinarySearch
	|
	|-RVA: 0x2ABBCE4 Offset: 0x2ABBCE4 VA: 0x2ABBCE4
	|-List<long>.BinarySearch
	|
	|-RVA: 0x2ABED58 Offset: 0x2ABED58 VA: 0x2ABED58
	|-List<IntPtr>.BinarySearch
	|
	|-RVA: 0x2AC1E00 Offset: 0x2AC1E00 VA: 0x2AC1E00
	|-List<InterpretedFrameInfo>.BinarySearch
	|
	|-RVA: 0x2AC4E68 Offset: 0x2AC4E68 VA: 0x2AC4E68
	|-List<object>.BinarySearch
	|
	|-RVA: 0x2A4D3E8 Offset: 0x2A4D3E8 VA: 0x2A4D3E8
	|-List<sbyte>.BinarySearch
	|
	|-RVA: 0x2A50480 Offset: 0x2A50480 VA: 0x2A50480
	|-List<float>.BinarySearch
	|
	|-RVA: 0x2A5351C Offset: 0x2A5351C VA: 0x2A5351C
	|-List<TimeSpan>.BinarySearch
	|
	|-RVA: 0x2A56590 Offset: 0x2A56590 VA: 0x2A56590
	|-List<ushort>.BinarySearch
	|
	|-RVA: 0x2A59604 Offset: 0x2A59604 VA: 0x2A59604
	|-List<uint>.BinarySearch
	|
	|-RVA: 0x2A5C678 Offset: 0x2A5C678 VA: 0x2A5C678
	|-List<ulong>.BinarySearch
	|
	|-RVA: 0x2A5F720 Offset: 0x2A5F720 VA: 0x2A5F720
	|-List<ValueTuple<int, object>>.BinarySearch
	|
	|-RVA: 0x2A62924 Offset: 0x2A62924 VA: 0x2A62924
	|-List<ValueTuple<object, ValueTuple<object, int>>>.BinarySearch
	|
	|-RVA: 0x2A65DFC Offset: 0x2A65DFC VA: 0x2A65DFC
	|-List<RangePositionInfo>.BinarySearch
	|
	|-RVA: 0x28C37E4 Offset: 0x28C37E4 VA: 0x28C37E4
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.BinarySearch
	|
	|-RVA: 0x28C69E8 Offset: 0x28C69E8 VA: 0x28C69E8
	|-List<TexturePacker.SpriteData>.BinarySearch
	|
	|-RVA: 0x28C9FB0 Offset: 0x28C9FB0 VA: 0x28C9FB0
	|-List<Settings.NotificationProfile>.BinarySearch
	|
	|-RVA: 0x28CD520 Offset: 0x28CD520 VA: 0x28CD520
	|-List<AnimatorClipInfo>.BinarySearch
	|
	|-RVA: 0x28D05C8 Offset: 0x28D05C8 VA: 0x28D05C8
	|-List<BeforeRenderHelper.OrderBlock>.BinarySearch
	|
	|-RVA: 0x28D36DC Offset: 0x28D36DC VA: 0x28D36DC
	|-List<Color32>.BinarySearch
	|
	|-RVA: 0x28D67BC Offset: 0x28D67BC VA: 0x28D67BC
	|-List<Color>.BinarySearch
	|
	|-RVA: 0x28D9A88 Offset: 0x28D9A88 VA: 0x28D9A88
	|-List<RaycastResult>.BinarySearch
	|
	|-RVA: 0x28DD028 Offset: 0x28DD028 VA: 0x28DD028
	|-List<RenderGraphMutableResource>.BinarySearch
	|
	|-RVA: 0x29354C4 Offset: 0x29354C4 VA: 0x29354C4
	|-List<RenderGraphResource>.BinarySearch
	|
	|-RVA: 0x2938628 Offset: 0x2938628 VA: 0x2938628
	|-List<ContourVertex>.BinarySearch
	|
	|-RVA: 0x293BBC0 Offset: 0x293BBC0 VA: 0x293BBC0
	|-List<ShadowUtility.Edge>.BinarySearch
	|
	|-RVA: 0x293F074 Offset: 0x293F074 VA: 0x293F074
	|-List<GradientAlphaKey>.BinarySearch
	|
	|-RVA: 0x2942288 Offset: 0x2942288 VA: 0x2942288
	|-List<GradientColorKey>.BinarySearch
	|
	|-RVA: 0x294581C Offset: 0x294581C VA: 0x294581C
	|-List<Matrix4x4>.BinarySearch
	|
	|-RVA: 0x2948D14 Offset: 0x2948D14 VA: 0x2948D14
	|-List<Playable>.BinarySearch
	|
	|-RVA: 0x294BEBC Offset: 0x294BEBC VA: 0x294BEBC
	|-List<PlayableBinding>.BinarySearch
	|
	|-RVA: 0x294F23C Offset: 0x294F23C VA: 0x294F23C
	|-List<Quaternion>.BinarySearch
	|
	|-RVA: 0x2978CEC Offset: 0x2978CEC VA: 0x2978CEC
	|-List<RaycastHit2D>.BinarySearch
	|
	|-RVA: 0x297C1C8 Offset: 0x297C1C8 VA: 0x297C1C8
	|-List<ShaderTagId>.BinarySearch
	|
	|-RVA: 0x297F280 Offset: 0x297F280 VA: 0x297F280
	|-List<GlyphRect>.BinarySearch
	|
	|-RVA: 0x2982494 Offset: 0x2982494 VA: 0x2982494
	|-List<AnimationOutputWeightProcessor.WeightInfo>.BinarySearch
	|
	|-RVA: 0x2985A60 Offset: 0x2985A60 VA: 0x2985A60
	|-List<IntervalTreeNode>.BinarySearch
	|
	|-RVA: 0x2988FF4 Offset: 0x2988FF4 VA: 0x2988FF4
	|-List<IntervalTree.Entry<object>>.BinarySearch
	|
	|-RVA: 0x298C588 Offset: 0x298C588 VA: 0x298C588
	|-List<TimeNotificationBehaviour.NotificationEntry>.BinarySearch
	|
	|-RVA: 0x298FA94 Offset: 0x298FA94 VA: 0x298FA94
	|-List<UICharInfo>.BinarySearch
	|
	|-RVA: 0x2992CB8 Offset: 0x2992CB8 VA: 0x2992CB8
	|-List<UILineInfo>.BinarySearch
	|
	|-RVA: 0x2632958 Offset: 0x2632958 VA: 0x2632958
	|-List<UIVertex>.BinarySearch
	|
	|-RVA: 0x2635F88 Offset: 0x2635F88 VA: 0x2635F88
	|-List<UnitySynchronizationContext.WorkRequest>.BinarySearch
	|
	|-RVA: 0x2639440 Offset: 0x2639440 VA: 0x2639440
	|-List<Vector2>.BinarySearch
	|
	|-RVA: 0x263C5CC Offset: 0x263C5CC VA: 0x263C5CC
	|-List<Vector3>.BinarySearch
	|
	|-RVA: 0x263F818 Offset: 0x263F818 VA: 0x263F818
	|-List<Vector4>.BinarySearch
	|
	|-RVA: 0x2642AD8 Offset: 0x2642AD8 VA: 0x2642AD8
	|-List<paragraph>.BinarySearch
	*/

	// RVA: -1 Offset: -1
	public int BinarySearch(T item, IComparer<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E61C0C Offset: 0x1E61C0C VA: 0x1E61C0C
	|-List<BidStackData>.BinarySearch
	|
	|-RVA: 0x1E650BC Offset: 0x1E650BC VA: 0x1E650BC
	|-List<ButtonInfo>.BinarySearch
	|
	|-RVA: 0x1E682E4 Offset: 0x1E682E4 VA: 0x1E682E4
	|-List<CandleChartData.CandleValue>.BinarySearch
	|
	|-RVA: 0x1E6B784 Offset: 0x1E6B784 VA: 0x1E6B784
	|-List<DoubleVector2>.BinarySearch
	|
	|-RVA: 0x1E6E914 Offset: 0x1E6E914 VA: 0x1E6E914
	|-List<DoubleVector3>.BinarySearch
	|
	|-RVA: 0x29D3D8C Offset: 0x29D3D8C VA: 0x29D3D8C
	|-List<MixedSeriesGenericValue>.BinarySearch
	|
	|-RVA: 0x29D7298 Offset: 0x29D7298 VA: 0x29D7298
	|-List<ChosenLeague.ClubValue>.BinarySearch
	|
	|-RVA: 0x29DA350 Offset: 0x29DA350 VA: 0x29DA350
	|-List<CameraState.CustomBlendable>.BinarySearch
	|
	|-RVA: 0x29DD454 Offset: 0x29DD454 VA: 0x29DD454
	|-List<CinemachineClearShot.Pair>.BinarySearch
	|
	|-RVA: 0x29E04C8 Offset: 0x29E04C8 VA: 0x29E04C8
	|-List<CinemachineStateDrivenCamera.HashPair>.BinarySearch
	|
	|-RVA: 0x29E3584 Offset: 0x29E3584 VA: 0x29E3584
	|-List<CupTeamsInfo>.BinarySearch
	|
	|-RVA: 0x29E68C8 Offset: 0x29E68C8 VA: 0x29E68C8
	|-List<GifImageDesc>.BinarySearch
	|
	|-RVA: 0x29E9D34 Offset: 0x29E9D34 VA: 0x29E9D34
	|-List<LeagueWeekNumInfo>.BinarySearch
	|
	|-RVA: 0x29ECEC8 Offset: 0x29ECEC8 VA: 0x29ECEC8
	|-List<JsonPosition>.BinarySearch
	|
	|-RVA: 0x29B6E2C Offset: 0x29B6E2C VA: 0x29B6E2C
	|-List<StructMultiKey<object, object>>.BinarySearch
	|
	|-RVA: 0x29BA050 Offset: 0x29BA050 VA: 0x29BA050
	|-List<BIHNode>.BinarySearch
	|
	|-RVA: 0x29BD5E4 Offset: 0x29BD5E4 VA: 0x29BD5E4
	|-List<DFNode>.BinarySearch
	|
	|-RVA: 0x29C0A78 Offset: 0x29C0A78 VA: 0x29C0A78
	|-List<HalfEdgeMesh.Face>.BinarySearch
	|
	|-RVA: 0x29C3C0C Offset: 0x29C3C0C VA: 0x29C3C0C
	|-List<HalfEdgeMesh.HalfEdge>.BinarySearch
	|
	|-RVA: 0x29C71A0 Offset: 0x29C71A0 VA: 0x29C71A0
	|-List<HalfEdgeMesh.Vertex>.BinarySearch
	|
	|-RVA: 0x29CA658 Offset: 0x29CA658 VA: 0x29CA658
	|-List<StructuralConstraint>.BinarySearch
	|
	|-RVA: 0x29CD810 Offset: 0x29CD810 VA: 0x29CD810
	|-List<PlayerConcernDebug.ClubConcernCount>.BinarySearch
	|
	|-RVA: 0x29D0B58 Offset: 0x29D0B58 VA: 0x29D0B58
	|-List<SQLiteConnection.IndexedColumn>.BinarySearch
	|
	|-RVA: 0x29F1348 Offset: 0x29F1348 VA: 0x29F1348
	|-List<bool>.BinarySearch
	|
	|-RVA: 0x29F43F8 Offset: 0x29F43F8 VA: 0x29F43F8
	|-List<byte>.BinarySearch
	|
	|-RVA: 0x29F748C Offset: 0x29F748C VA: 0x29F748C
	|-List<char>.BinarySearch
	|
	|-RVA: 0x29FA544 Offset: 0x29FA544 VA: 0x29FA544
	|-List<DictionaryEntry>.BinarySearch
	|
	|-RVA: 0x29FD68C Offset: 0x29FD68C VA: 0x29FD68C
	|-List<KeyValuePair<DateTime, object>>.BinarySearch
	|
	|-RVA: 0x2A007D4 Offset: 0x2A007D4 VA: 0x2A007D4
	|-List<KeyValuePair<short, object>>.BinarySearch
	|
	|-RVA: 0x2A038D8 Offset: 0x2A038D8 VA: 0x2A038D8
	|-List<KeyValuePair<int, byte>>.BinarySearch
	|
	|-RVA: 0x2A06990 Offset: 0x2A06990 VA: 0x2A06990
	|-List<KeyValuePair<int, DateTime>>.BinarySearch
	|
	|-RVA: 0x2A09A94 Offset: 0x2A09A94 VA: 0x2A09A94
	|-List<KeyValuePair<int, short>>.BinarySearch
	|
	|-RVA: 0x29524BC Offset: 0x29524BC VA: 0x29524BC
	|-List<KeyValuePair<int, int>>.BinarySearch
	|
	|-RVA: 0x2955574 Offset: 0x2955574 VA: 0x2955574
	|-List<KeyValuePair<int, object>>.BinarySearch
	|
	|-RVA: 0x2958678 Offset: 0x2958678 VA: 0x2958678
	|-List<KeyValuePair<int, float>>.BinarySearch
	|
	|-RVA: 0x295B730 Offset: 0x295B730 VA: 0x295B730
	|-List<KeyValuePair<object, object>>.BinarySearch
	|
	|-RVA: 0x295E878 Offset: 0x295E878 VA: 0x295E878
	|-List<KeyValuePair<object, float>>.BinarySearch
	|
	|-RVA: 0x296197C Offset: 0x296197C VA: 0x296197C
	|-List<KeyValuePair<float, int>>.BinarySearch
	|
	|-RVA: 0x29649F0 Offset: 0x29649F0 VA: 0x29649F0
	|-List<DateTime>.BinarySearch
	|
	|-RVA: 0x2967AA8 Offset: 0x2967AA8 VA: 0x2967AA8
	|-List<DateTimeOffset>.BinarySearch
	|
	|-RVA: 0x296ABF0 Offset: 0x296ABF0 VA: 0x296ABF0
	|-List<Decimal>.BinarySearch
	|
	|-RVA: 0x2AACA5C Offset: 0x2AACA5C VA: 0x2AACA5C
	|-List<double>.BinarySearch
	|
	|-RVA: 0x2AAFB34 Offset: 0x2AAFB34 VA: 0x2AAFB34
	|-List<ZipGenericExtraField>.BinarySearch
	|
	|-RVA: 0x2AB2C38 Offset: 0x2AB2C38 VA: 0x2AB2C38
	|-List<short>.BinarySearch
	|
	|-RVA: 0x2AB5CAC Offset: 0x2AB5CAC VA: 0x2AB5CAC
	|-List<int>.BinarySearch
	|
	|-RVA: 0x2AB8D20 Offset: 0x2AB8D20 VA: 0x2AB8D20
	|-List<Int32Enum>.BinarySearch
	|
	|-RVA: 0x2ABBD94 Offset: 0x2ABBD94 VA: 0x2ABBD94
	|-List<long>.BinarySearch
	|
	|-RVA: 0x2ABEE08 Offset: 0x2ABEE08 VA: 0x2ABEE08
	|-List<IntPtr>.BinarySearch
	|
	|-RVA: 0x2AC1EC0 Offset: 0x2AC1EC0 VA: 0x2AC1EC0
	|-List<InterpretedFrameInfo>.BinarySearch
	|
	|-RVA: 0x2AC4F18 Offset: 0x2AC4F18 VA: 0x2AC4F18
	|-List<object>.BinarySearch
	|
	|-RVA: 0x2A4D498 Offset: 0x2A4D498 VA: 0x2A4D498
	|-List<sbyte>.BinarySearch
	|
	|-RVA: 0x2A50538 Offset: 0x2A50538 VA: 0x2A50538
	|-List<float>.BinarySearch
	|
	|-RVA: 0x2A535CC Offset: 0x2A535CC VA: 0x2A535CC
	|-List<TimeSpan>.BinarySearch
	|
	|-RVA: 0x2A56640 Offset: 0x2A56640 VA: 0x2A56640
	|-List<ushort>.BinarySearch
	|
	|-RVA: 0x2A596B4 Offset: 0x2A596B4 VA: 0x2A596B4
	|-List<uint>.BinarySearch
	|
	|-RVA: 0x2A5C728 Offset: 0x2A5C728 VA: 0x2A5C728
	|-List<ulong>.BinarySearch
	|
	|-RVA: 0x2A5F7E0 Offset: 0x2A5F7E0 VA: 0x2A5F7E0
	|-List<ValueTuple<int, object>>.BinarySearch
	|
	|-RVA: 0x2A62A04 Offset: 0x2A62A04 VA: 0x2A62A04
	|-List<ValueTuple<object, ValueTuple<object, int>>>.BinarySearch
	|
	|-RVA: 0x2A65EBC Offset: 0x2A65EBC VA: 0x2A65EBC
	|-List<RangePositionInfo>.BinarySearch
	|
	|-RVA: 0x28C38A4 Offset: 0x28C38A4 VA: 0x28C38A4
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.BinarySearch
	|
	|-RVA: 0x28C6AC8 Offset: 0x28C6AC8 VA: 0x28C6AC8
	|-List<TexturePacker.SpriteData>.BinarySearch
	|
	|-RVA: 0x28CA09C Offset: 0x28CA09C VA: 0x28CA09C
	|-List<Settings.NotificationProfile>.BinarySearch
	|
	|-RVA: 0x28CD5D0 Offset: 0x28CD5D0 VA: 0x28CD5D0
	|-List<AnimatorClipInfo>.BinarySearch
	|
	|-RVA: 0x28D0688 Offset: 0x28D0688 VA: 0x28D0688
	|-List<BeforeRenderHelper.OrderBlock>.BinarySearch
	|
	|-RVA: 0x28D378C Offset: 0x28D378C VA: 0x28D378C
	|-List<Color32>.BinarySearch
	|
	|-RVA: 0x28D6894 Offset: 0x28D6894 VA: 0x28D6894
	|-List<Color>.BinarySearch
	|
	|-RVA: 0x28D9B6C Offset: 0x28D9B6C VA: 0x28D9B6C
	|-List<RaycastResult>.BinarySearch
	|
	|-RVA: 0x28DD0E8 Offset: 0x28DD0E8 VA: 0x28DD0E8
	|-List<RenderGraphMutableResource>.BinarySearch
	|
	|-RVA: 0x2935574 Offset: 0x2935574 VA: 0x2935574
	|-List<RenderGraphResource>.BinarySearch
	|
	|-RVA: 0x2938708 Offset: 0x2938708 VA: 0x2938708
	|-List<ContourVertex>.BinarySearch
	|
	|-RVA: 0x293BCA0 Offset: 0x293BCA0 VA: 0x293BCA0
	|-List<ShadowUtility.Edge>.BinarySearch
	|
	|-RVA: 0x293F134 Offset: 0x293F134 VA: 0x293F134
	|-List<GradientAlphaKey>.BinarySearch
	|
	|-RVA: 0x2942368 Offset: 0x2942368 VA: 0x2942368
	|-List<GradientColorKey>.BinarySearch
	|
	|-RVA: 0x29458FC Offset: 0x29458FC VA: 0x29458FC
	|-List<Matrix4x4>.BinarySearch
	|
	|-RVA: 0x2948DD4 Offset: 0x2948DD4 VA: 0x2948DD4
	|-List<Playable>.BinarySearch
	|
	|-RVA: 0x294BF8C Offset: 0x294BF8C VA: 0x294BF8C
	|-List<PlayableBinding>.BinarySearch
	|
	|-RVA: 0x294F314 Offset: 0x294F314 VA: 0x294F314
	|-List<Quaternion>.BinarySearch
	|
	|-RVA: 0x2978DCC Offset: 0x2978DCC VA: 0x2978DCC
	|-List<RaycastHit2D>.BinarySearch
	|
	|-RVA: 0x297C278 Offset: 0x297C278 VA: 0x297C278
	|-List<ShaderTagId>.BinarySearch
	|
	|-RVA: 0x297F340 Offset: 0x297F340 VA: 0x297F340
	|-List<GlyphRect>.BinarySearch
	|
	|-RVA: 0x2982574 Offset: 0x2982574 VA: 0x2982574
	|-List<AnimationOutputWeightProcessor.WeightInfo>.BinarySearch
	|
	|-RVA: 0x2985B40 Offset: 0x2985B40 VA: 0x2985B40
	|-List<IntervalTreeNode>.BinarySearch
	|
	|-RVA: 0x29890D4 Offset: 0x29890D4 VA: 0x29890D4
	|-List<IntervalTree.Entry<object>>.BinarySearch
	|
	|-RVA: 0x298C668 Offset: 0x298C668 VA: 0x298C668
	|-List<TimeNotificationBehaviour.NotificationEntry>.BinarySearch
	|
	|-RVA: 0x298FB64 Offset: 0x298FB64 VA: 0x298FB64
	|-List<UICharInfo>.BinarySearch
	|
	|-RVA: 0x2992D78 Offset: 0x2992D78 VA: 0x2992D78
	|-List<UILineInfo>.BinarySearch
	|
	|-RVA: 0x2632A3C Offset: 0x2632A3C VA: 0x2632A3C
	|-List<UIVertex>.BinarySearch
	|
	|-RVA: 0x2636068 Offset: 0x2636068 VA: 0x2636068
	|-List<UnitySynchronizationContext.WorkRequest>.BinarySearch
	|
	|-RVA: 0x2639500 Offset: 0x2639500 VA: 0x2639500
	|-List<Vector2>.BinarySearch
	|
	|-RVA: 0x263C69C Offset: 0x263C69C VA: 0x263C69C
	|-List<Vector3>.BinarySearch
	|
	|-RVA: 0x263F8F0 Offset: 0x263F8F0 VA: 0x263F8F0
	|-List<Vector4>.BinarySearch
	|
	|-RVA: 0x2642BB8 Offset: 0x2642BB8 VA: 0x2642BB8
	|-List<paragraph>.BinarySearch
	*/

	// RVA: -1 Offset: -1 Slot: 22
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2AC4F88 Offset: 0x2AC4F88 VA: 0x2AC4F88
	|-List<BalanceSheet>.Clear
	|-List<BillboardText>.Clear
	|-List<IAxisGenerator>.Clear
	|-List<BaseSlider>.Clear
	|-List<ChartItemEffect>.Clear
	|-List<DoubleVector4>.Clear
	|-List<CinemachineBrain.BrainFrame>.Clear
	|-List<CinemachineImpulseManager.ImpulseEvent>.Clear
	|-List<CinemachineStoryboard.CanvasInfo>.Clear
	|-List<ClubObjectivesData>.Clear
	|-List<EZThread.EZThreadRunner>.Clear
	|-List<FixtureSet>.Clear
	|-List<ManagersHandbookEntry>.Clear
	|-List<Expr>.Clear
	|-List<NewsFeedController.InfoData>.Clear
	|-List<ObiColliderHandle>.Clear
	|-List<ObiParticleGroup>.Clear
	|-List<ObiStitcher.Stitch>.Clear
	|-List<ObiTriangleSkinMap.SlaveVertex>.Clear
	|-List<PlayerAttributes>.Clear
	|-List<RatingBanding>.Clear
	|-List<Reporter.Log>.Clear
	|-List<Reporter.Sample>.Clear
	|-List<InteractionTrigger>.Clear
	|-List<ScheduledMessage>.Clear
	|-List<ScoutSearch>.Clear
	|-List<Sponsor>.Clear
	|-List<Action>.Clear
	|-List<Index>.Clear
	|-List<Exception>.Clear
	|-List<object>.Clear
	|-List<X509CertificateImpl>.Clear
	|-List<float[]>.Clear
	|-List<string>.Clear
	|-List<Timer>.Clear
	|-List<WeakReference>.Clear
	|-List<XPathNavigator>.Clear
	|-List<XmlQualifiedName>.Clear
	|-List<TMP_Character>.Clear
	|-List<TMP_Dropdown.DropdownItem>.Clear
	|-List<TMP_Dropdown.OptionData>.Clear
	|-List<TMP_GlyphPairAdjustmentRecord>.Clear
	|-List<TMP_MaterialManager.FallbackMaterial>.Clear
	|-List<TMP_SpriteCharacter>.Clear
	|-List<TMP_SpriteGlyph>.Clear
	|-List<TMP_Text>.Clear
	|-List<TacticsGridSpace>.Clear
	|-List<TacticsPlayer>.Clear
	|-List<Top3Players>.Clear
	|-List<Transfer>.Clear
	|-List<ReceivedNotification>.Clear
	|-List<ScheduledNotification>.Clear
	|-List<Animator>.Clear
	|-List<Collider>.Clear
	|-List<IEventSystemHandler>.Clear
	|-List<BaseInvokableCall>.Clear
	|-List<RenderGraph.RenderPass>.Clear
	|-List<GameObject>.Clear
	|-List<ISubsystem>.Clear
	|-List<ISubsystemDescriptorImpl>.Clear
	|-List<MaterialPropertyBlock>.Clear
	|-List<Mesh>.Clear
	|-List<Object>.Clear
	|-List<PayoutDefinition>.Clear
	|-List<RectTransform>.Clear
	|-List<DebugUIHandlerPanel>.Clear
	|-List<DebugUIHandlerValue>.Clear
	|-List<ScriptableRenderPass>.Clear
	|-List<Volume>.Clear
	|-List<VolumeComponent>.Clear
	|-List<ScriptableObject>.Clear
	|-List<Glyph>.Clear
	|-List<Texture2D>.Clear
	|-List<IMarker>.Clear
	|-List<ITimelineEvaluateCallback>.Clear
	|-List<RuntimeElement>.Clear
	|-List<TimelineClip>.Clear
	|-List<TrackAsset>.Clear
	|-List<Transform>.Clear
	|-List<Dropdown.DropdownItem>.Clear
	|-List<Dropdown.OptionData>.Clear
	|-List<Graphic>.Clear
	|-List<ICanvasElement>.Clear
	|-List<RectMask2D>.Clear
	|-List<StencilMaterial.MatEntry>.Clear
	|-List<Text>.Clear
	|-List<UsersManagerTraits>.Clear
	|-List<cPlayer.FormationMarking>.Clear
	|-List<cSpaceBallResult>.Clear
	|
	|-RVA: 0x1E61CAC Offset: 0x1E61CAC VA: 0x1E61CAC
	|-List<BidStackData>.Clear
	|
	|-RVA: 0x1E6513C Offset: 0x1E6513C VA: 0x1E6513C
	|-List<ButtonInfo>.Clear
	|
	|-RVA: 0x1E68384 Offset: 0x1E68384 VA: 0x1E68384
	|-List<CandleChartData.CandleValue>.Clear
	|
	|-RVA: 0x1E6B804 Offset: 0x1E6B804 VA: 0x1E6B804
	|-List<DoubleVector2>.Clear
	|
	|-RVA: 0x1E6E9A4 Offset: 0x1E6E9A4 VA: 0x1E6E9A4
	|-List<DoubleVector3>.Clear
	|
	|-RVA: 0x29D3E38 Offset: 0x29D3E38 VA: 0x29D3E38
	|-List<MixedSeriesGenericValue>.Clear
	|
	|-RVA: 0x29D7308 Offset: 0x29D7308 VA: 0x29D7308
	|-List<ChosenLeague.ClubValue>.Clear
	|
	|-RVA: 0x29DA3D0 Offset: 0x29DA3D0 VA: 0x29DA3D0
	|-List<CameraState.CustomBlendable>.Clear
	|
	|-RVA: 0x29DD4C4 Offset: 0x29DD4C4 VA: 0x29DD4C4
	|-List<CinemachineClearShot.Pair>.Clear
	|
	|-RVA: 0x29E0538 Offset: 0x29E0538 VA: 0x29E0538
	|-List<CinemachineStateDrivenCamera.HashPair>.Clear
	|
	|-RVA: 0x29E35F4 Offset: 0x29E35F4 VA: 0x29E35F4
	|-List<CupTeamsInfo>.Clear
	|
	|-RVA: 0x29E6968 Offset: 0x29E6968 VA: 0x29E6968
	|-List<GifImageDesc>.Clear
	|
	|-RVA: 0x29E9DA4 Offset: 0x29E9DA4 VA: 0x29E9DA4
	|-List<LeagueWeekNumInfo>.Clear
	|
	|-RVA: 0x29ECF68 Offset: 0x29ECF68 VA: 0x29ECF68
	|-List<JsonPosition>.Clear
	|
	|-RVA: 0x29B6EAC Offset: 0x29B6EAC VA: 0x29B6EAC
	|-List<StructMultiKey<object, object>>.Clear
	|
	|-RVA: 0x29BA0F0 Offset: 0x29BA0F0 VA: 0x29BA0F0
	|-List<BIHNode>.Clear
	|
	|-RVA: 0x29BD684 Offset: 0x29BD684 VA: 0x29BD684
	|-List<DFNode>.Clear
	|
	|-RVA: 0x29C0AE8 Offset: 0x29C0AE8 VA: 0x29C0AE8
	|-List<HalfEdgeMesh.Face>.Clear
	|
	|-RVA: 0x29C3CAC Offset: 0x29C3CAC VA: 0x29C3CAC
	|-List<HalfEdgeMesh.HalfEdge>.Clear
	|
	|-RVA: 0x29C7240 Offset: 0x29C7240 VA: 0x29C7240
	|-List<HalfEdgeMesh.Vertex>.Clear
	|
	|-RVA: 0x29CA6D8 Offset: 0x29CA6D8 VA: 0x29CA6D8
	|-List<StructuralConstraint>.Clear
	|
	|-RVA: 0x29CD8A0 Offset: 0x29CD8A0 VA: 0x29CD8A0
	|-List<PlayerConcernDebug.ClubConcernCount>.Clear
	|
	|-RVA: 0x29D0BD8 Offset: 0x29D0BD8 VA: 0x29D0BD8
	|-List<SQLiteConnection.IndexedColumn>.Clear
	|
	|-RVA: 0x29F13B8 Offset: 0x29F13B8 VA: 0x29F13B8
	|-List<bool>.Clear
	|
	|-RVA: 0x29F4468 Offset: 0x29F4468 VA: 0x29F4468
	|-List<byte>.Clear
	|
	|-RVA: 0x29F74FC Offset: 0x29F74FC VA: 0x29F74FC
	|-List<char>.Clear
	|
	|-RVA: 0x29FA5C4 Offset: 0x29FA5C4 VA: 0x29FA5C4
	|-List<DictionaryEntry>.Clear
	|
	|-RVA: 0x295E8F8 Offset: 0x295E8F8 VA: 0x295E8F8
	|-List<KeyValuePair<Action, float>>.Clear
	|-List<KeyValuePair<object, float>>.Clear
	|
	|-RVA: 0x29FD70C Offset: 0x29FD70C VA: 0x29FD70C
	|-List<KeyValuePair<DateTime, object>>.Clear
	|
	|-RVA: 0x2A00854 Offset: 0x2A00854 VA: 0x2A00854
	|-List<KeyValuePair<short, object>>.Clear
	|
	|-RVA: 0x2A03948 Offset: 0x2A03948 VA: 0x2A03948
	|-List<KeyValuePair<int, byte>>.Clear
	|
	|-RVA: 0x2A06A10 Offset: 0x2A06A10 VA: 0x2A06A10
	|-List<KeyValuePair<int, DateTime>>.Clear
	|
	|-RVA: 0x2A09B04 Offset: 0x2A09B04 VA: 0x2A09B04
	|-List<KeyValuePair<int, short>>.Clear
	|
	|-RVA: 0x295252C Offset: 0x295252C VA: 0x295252C
	|-List<KeyValuePair<int, int>>.Clear
	|
	|-RVA: 0x29555F4 Offset: 0x29555F4 VA: 0x29555F4
	|-List<KeyValuePair<int, object>>.Clear
	|
	|-RVA: 0x29586E8 Offset: 0x29586E8 VA: 0x29586E8
	|-List<KeyValuePair<int, float>>.Clear
	|
	|-RVA: 0x295B7B0 Offset: 0x295B7B0 VA: 0x295B7B0
	|-List<KeyValuePair<object, object>>.Clear
	|
	|-RVA: 0x29619EC Offset: 0x29619EC VA: 0x29619EC
	|-List<KeyValuePair<float, int>>.Clear
	|
	|-RVA: 0x2964A60 Offset: 0x2964A60 VA: 0x2964A60
	|-List<DateTime>.Clear
	|
	|-RVA: 0x2967B28 Offset: 0x2967B28 VA: 0x2967B28
	|-List<DateTimeOffset>.Clear
	|
	|-RVA: 0x296AC70 Offset: 0x296AC70 VA: 0x296AC70
	|-List<Decimal>.Clear
	|
	|-RVA: 0x2AACAD4 Offset: 0x2AACAD4 VA: 0x2AACAD4
	|-List<double>.Clear
	|
	|-RVA: 0x2AAFBB4 Offset: 0x2AAFBB4 VA: 0x2AAFBB4
	|-List<ZipGenericExtraField>.Clear
	|
	|-RVA: 0x2AB2CA8 Offset: 0x2AB2CA8 VA: 0x2AB2CA8
	|-List<short>.Clear
	|
	|-RVA: 0x2AB5D1C Offset: 0x2AB5D1C VA: 0x2AB5D1C
	|-List<int>.Clear
	|
	|-RVA: 0x2AB8D90 Offset: 0x2AB8D90 VA: 0x2AB8D90
	|-List<Int32Enum>.Clear
	|-List<Tactics.PlayerRoles>.Clear
	|
	|-RVA: 0x2ABBE04 Offset: 0x2ABBE04 VA: 0x2ABBE04
	|-List<long>.Clear
	|
	|-RVA: 0x2ABEE78 Offset: 0x2ABEE78 VA: 0x2ABEE78
	|-List<IntPtr>.Clear
	|
	|-RVA: 0x2AC1F40 Offset: 0x2AC1F40 VA: 0x2AC1F40
	|-List<InterpretedFrameInfo>.Clear
	|
	|-RVA: 0x2A4D508 Offset: 0x2A4D508 VA: 0x2A4D508
	|-List<sbyte>.Clear
	|
	|-RVA: 0x2A505B0 Offset: 0x2A505B0 VA: 0x2A505B0
	|-List<float>.Clear
	|
	|-RVA: 0x2A5363C Offset: 0x2A5363C VA: 0x2A5363C
	|-List<TimeSpan>.Clear
	|
	|-RVA: 0x2A566B0 Offset: 0x2A566B0 VA: 0x2A566B0
	|-List<ushort>.Clear
	|
	|-RVA: 0x2A59724 Offset: 0x2A59724 VA: 0x2A59724
	|-List<uint>.Clear
	|
	|-RVA: 0x2A5C798 Offset: 0x2A5C798 VA: 0x2A5C798
	|-List<ulong>.Clear
	|
	|-RVA: 0x2A5F860 Offset: 0x2A5F860 VA: 0x2A5F860
	|-List<ValueTuple<int, object>>.Clear
	|
	|-RVA: 0x2A62AA4 Offset: 0x2A62AA4 VA: 0x2A62AA4
	|-List<ValueTuple<object, ValueTuple<object, int>>>.Clear
	|-List<ValueTuple<object, ValueTuple<Type, int>>>.Clear
	|
	|-RVA: 0x2A65F3C Offset: 0x2A65F3C VA: 0x2A65F3C
	|-List<RangePositionInfo>.Clear
	|
	|-RVA: 0x28C3924 Offset: 0x28C3924 VA: 0x28C3924
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.Clear
	|
	|-RVA: 0x28C6B68 Offset: 0x28C6B68 VA: 0x28C6B68
	|-List<TexturePacker.SpriteData>.Clear
	|
	|-RVA: 0x28CA148 Offset: 0x28CA148 VA: 0x28CA148
	|-List<Settings.NotificationProfile>.Clear
	|
	|-RVA: 0x28CD640 Offset: 0x28CD640 VA: 0x28CD640
	|-List<AnimatorClipInfo>.Clear
	|
	|-RVA: 0x28D0708 Offset: 0x28D0708 VA: 0x28D0708
	|-List<BeforeRenderHelper.OrderBlock>.Clear
	|
	|-RVA: 0x28D37FC Offset: 0x28D37FC VA: 0x28D37FC
	|-List<Color32>.Clear
	|
	|-RVA: 0x28D692C Offset: 0x28D692C VA: 0x28D692C
	|-List<Color>.Clear
	|
	|-RVA: 0x28D9C18 Offset: 0x28D9C18 VA: 0x28D9C18
	|-List<RaycastResult>.Clear
	|
	|-RVA: 0x28DD168 Offset: 0x28DD168 VA: 0x28DD168
	|-List<RenderGraphMutableResource>.Clear
	|
	|-RVA: 0x29355E4 Offset: 0x29355E4 VA: 0x29355E4
	|-List<RenderGraphResource>.Clear
	|
	|-RVA: 0x29387A8 Offset: 0x29387A8 VA: 0x29387A8
	|-List<ContourVertex>.Clear
	|
	|-RVA: 0x293BD40 Offset: 0x293BD40 VA: 0x293BD40
	|-List<ShadowUtility.Edge>.Clear
	|
	|-RVA: 0x293F1B4 Offset: 0x293F1B4 VA: 0x293F1B4
	|-List<GradientAlphaKey>.Clear
	|
	|-RVA: 0x2942408 Offset: 0x2942408 VA: 0x2942408
	|-List<GradientColorKey>.Clear
	|
	|-RVA: 0x294599C Offset: 0x294599C VA: 0x294599C
	|-List<Matrix4x4>.Clear
	|
	|-RVA: 0x2948E54 Offset: 0x2948E54 VA: 0x2948E54
	|-List<Playable>.Clear
	|
	|-RVA: 0x294C01C Offset: 0x294C01C VA: 0x294C01C
	|-List<PlayableBinding>.Clear
	|
	|-RVA: 0x294F3AC Offset: 0x294F3AC VA: 0x294F3AC
	|-List<Quaternion>.Clear
	|
	|-RVA: 0x2978E6C Offset: 0x2978E6C VA: 0x2978E6C
	|-List<RaycastHit2D>.Clear
	|
	|-RVA: 0x297C2E8 Offset: 0x297C2E8 VA: 0x297C2E8
	|-List<ShaderTagId>.Clear
	|
	|-RVA: 0x297F3C0 Offset: 0x297F3C0 VA: 0x297F3C0
	|-List<GlyphRect>.Clear
	|
	|-RVA: 0x2982614 Offset: 0x2982614 VA: 0x2982614
	|-List<AnimationOutputWeightProcessor.WeightInfo>.Clear
	|
	|-RVA: 0x2985BE0 Offset: 0x2985BE0 VA: 0x2985BE0
	|-List<IntervalTreeNode>.Clear
	|
	|-RVA: 0x2989174 Offset: 0x2989174 VA: 0x2989174
	|-List<IntervalTree.Entry<object>>.Clear
	|
	|-RVA: 0x298C708 Offset: 0x298C708 VA: 0x298C708
	|-List<TimeNotificationBehaviour.NotificationEntry>.Clear
	|
	|-RVA: 0x298FBF4 Offset: 0x298FBF4 VA: 0x298FBF4
	|-List<UICharInfo>.Clear
	|
	|-RVA: 0x2992DF8 Offset: 0x2992DF8 VA: 0x2992DF8
	|-List<UILineInfo>.Clear
	|
	|-RVA: 0x2632AE8 Offset: 0x2632AE8 VA: 0x2632AE8
	|-List<UIVertex>.Clear
	|
	|-RVA: 0x2636108 Offset: 0x2636108 VA: 0x2636108
	|-List<UnitySynchronizationContext.WorkRequest>.Clear
	|
	|-RVA: 0x2639580 Offset: 0x2639580 VA: 0x2639580
	|-List<Vector2>.Clear
	|
	|-RVA: 0x263C72C Offset: 0x263C72C VA: 0x263C72C
	|-List<Vector3>.Clear
	|
	|-RVA: 0x263F988 Offset: 0x263F988 VA: 0x263F988
	|-List<Vector4>.Clear
	|
	|-RVA: 0x2642C58 Offset: 0x2642C58 VA: 0x2642C58
	|-List<paragraph>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public bool Contains(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E61CF4 Offset: 0x1E61CF4 VA: 0x1E61CF4
	|-List<BidStackData>.Contains
	|
	|-RVA: 0x1E65184 Offset: 0x1E65184 VA: 0x1E65184
	|-List<ButtonInfo>.Contains
	|
	|-RVA: 0x1E683CC Offset: 0x1E683CC VA: 0x1E683CC
	|-List<CandleChartData.CandleValue>.Contains
	|
	|-RVA: 0x2AC4FD0 Offset: 0x2AC4FD0 VA: 0x2AC4FD0
	|-List<ChartItemEffect>.Contains
	|-List<Fixture>.Contains
	|-List<AggregateType>.Contains
	|-List<CType>.Contains
	|-List<Name>.Contains
	|-List<IColliderWorldImpl>.Contains
	|-List<RatingBanding>.Contains
	|-List<InteractionTrigger>.Contains
	|-List<ScoutSearch>.Contains
	|-List<Action<bool>>.Contains
	|-List<DataColumn>.Contains
	|-List<DataRow>.Contains
	|-List<DataTable>.Contains
	|-List<object>.Contains
	|-List<MemberInfo>.Contains
	|-List<string>.Contains
	|-List<Type>.Contains
	|-List<XmlQualifiedName>.Contains
	|-List<TacticsGridSpace>.Contains
	|-List<TacticsPlayer>.Contains
	|-List<BaseRaycaster>.Contains
	|-List<Light2D>.Contains
	|-List<GameObject>.Contains
	|-List<ScriptableObject>.Contains
	|-List<SignalAsset>.Contains
	|-List<TimelineClip>.Contains
	|-List<Toggle>.Contains
	|
	|-RVA: 0x1E6B84C Offset: 0x1E6B84C VA: 0x1E6B84C
	|-List<DoubleVector2>.Contains
	|
	|-RVA: 0x1E6E9EC Offset: 0x1E6E9EC VA: 0x1E6E9EC
	|-List<DoubleVector3>.Contains
	|
	|-RVA: 0x29D3E80 Offset: 0x29D3E80 VA: 0x29D3E80
	|-List<MixedSeriesGenericValue>.Contains
	|
	|-RVA: 0x29D7350 Offset: 0x29D7350 VA: 0x29D7350
	|-List<ChosenLeague.ClubValue>.Contains
	|
	|-RVA: 0x29DA418 Offset: 0x29DA418 VA: 0x29DA418
	|-List<CameraState.CustomBlendable>.Contains
	|
	|-RVA: 0x29DD50C Offset: 0x29DD50C VA: 0x29DD50C
	|-List<CinemachineClearShot.Pair>.Contains
	|
	|-RVA: 0x29E0580 Offset: 0x29E0580 VA: 0x29E0580
	|-List<CinemachineStateDrivenCamera.HashPair>.Contains
	|
	|-RVA: 0x2AB8DD8 Offset: 0x2AB8DD8 VA: 0x2AB8DD8
	|-List<ClubConfidenceConstants.ConfidenceHighlight>.Contains
	|-List<ClubObjectiveSubType>.Contains
	|-List<PlayerProfileScreen.PlayerTabs>.Contains
	|-List<ResponseEffectID>.Contains
	|-List<Int32Enum>.Contains
	|-List<TacticsController.TacticsInstructionRole>.Contains
	|-List<RuntimePlatform>.Contains
	|-List<ePlayerSquadStatus>.Contains
	|
	|-RVA: 0x29E363C Offset: 0x29E363C VA: 0x29E363C
	|-List<CupTeamsInfo>.Contains
	|
	|-RVA: 0x29E69B0 Offset: 0x29E69B0 VA: 0x29E69B0
	|-List<GifImageDesc>.Contains
	|
	|-RVA: 0x29E9DEC Offset: 0x29E9DEC VA: 0x29E9DEC
	|-List<LeagueWeekNumInfo>.Contains
	|
	|-RVA: 0x29ECFB0 Offset: 0x29ECFB0 VA: 0x29ECFB0
	|-List<JsonPosition>.Contains
	|
	|-RVA: 0x29B6EF4 Offset: 0x29B6EF4 VA: 0x29B6EF4
	|-List<StructMultiKey<object, object>>.Contains
	|
	|-RVA: 0x29BA138 Offset: 0x29BA138 VA: 0x29BA138
	|-List<BIHNode>.Contains
	|
	|-RVA: 0x29BD6CC Offset: 0x29BD6CC VA: 0x29BD6CC
	|-List<DFNode>.Contains
	|
	|-RVA: 0x29C0B30 Offset: 0x29C0B30 VA: 0x29C0B30
	|-List<HalfEdgeMesh.Face>.Contains
	|
	|-RVA: 0x29C3CF4 Offset: 0x29C3CF4 VA: 0x29C3CF4
	|-List<HalfEdgeMesh.HalfEdge>.Contains
	|
	|-RVA: 0x29C7288 Offset: 0x29C7288 VA: 0x29C7288
	|-List<HalfEdgeMesh.Vertex>.Contains
	|
	|-RVA: 0x29CA720 Offset: 0x29CA720 VA: 0x29CA720
	|-List<StructuralConstraint>.Contains
	|
	|-RVA: 0x29CD8E8 Offset: 0x29CD8E8 VA: 0x29CD8E8
	|-List<PlayerConcernDebug.ClubConcernCount>.Contains
	|
	|-RVA: 0x29D0C20 Offset: 0x29D0C20 VA: 0x29D0C20
	|-List<SQLiteConnection.IndexedColumn>.Contains
	|
	|-RVA: 0x29F1400 Offset: 0x29F1400 VA: 0x29F1400
	|-List<bool>.Contains
	|
	|-RVA: 0x29F44B0 Offset: 0x29F44B0 VA: 0x29F44B0
	|-List<byte>.Contains
	|
	|-RVA: 0x29F7544 Offset: 0x29F7544 VA: 0x29F7544
	|-List<char>.Contains
	|
	|-RVA: 0x29FA60C Offset: 0x29FA60C VA: 0x29FA60C
	|-List<DictionaryEntry>.Contains
	|
	|-RVA: 0x29FD754 Offset: 0x29FD754 VA: 0x29FD754
	|-List<KeyValuePair<DateTime, object>>.Contains
	|
	|-RVA: 0x2A0089C Offset: 0x2A0089C VA: 0x2A0089C
	|-List<KeyValuePair<short, object>>.Contains
	|
	|-RVA: 0x2A03990 Offset: 0x2A03990 VA: 0x2A03990
	|-List<KeyValuePair<int, byte>>.Contains
	|
	|-RVA: 0x2A06A58 Offset: 0x2A06A58 VA: 0x2A06A58
	|-List<KeyValuePair<int, DateTime>>.Contains
	|
	|-RVA: 0x2A09B4C Offset: 0x2A09B4C VA: 0x2A09B4C
	|-List<KeyValuePair<int, short>>.Contains
	|
	|-RVA: 0x2952574 Offset: 0x2952574 VA: 0x2952574
	|-List<KeyValuePair<int, int>>.Contains
	|
	|-RVA: 0x295563C Offset: 0x295563C VA: 0x295563C
	|-List<KeyValuePair<int, object>>.Contains
	|
	|-RVA: 0x2958730 Offset: 0x2958730 VA: 0x2958730
	|-List<KeyValuePair<int, float>>.Contains
	|
	|-RVA: 0x295B7F8 Offset: 0x295B7F8 VA: 0x295B7F8
	|-List<KeyValuePair<object, object>>.Contains
	|
	|-RVA: 0x295E940 Offset: 0x295E940 VA: 0x295E940
	|-List<KeyValuePair<object, float>>.Contains
	|
	|-RVA: 0x2961A34 Offset: 0x2961A34 VA: 0x2961A34
	|-List<KeyValuePair<float, int>>.Contains
	|
	|-RVA: 0x2964AA8 Offset: 0x2964AA8 VA: 0x2964AA8
	|-List<DateTime>.Contains
	|
	|-RVA: 0x2967B70 Offset: 0x2967B70 VA: 0x2967B70
	|-List<DateTimeOffset>.Contains
	|
	|-RVA: 0x296ACB8 Offset: 0x296ACB8 VA: 0x296ACB8
	|-List<Decimal>.Contains
	|
	|-RVA: 0x2AACB1C Offset: 0x2AACB1C VA: 0x2AACB1C
	|-List<double>.Contains
	|
	|-RVA: 0x2AAFBFC Offset: 0x2AAFBFC VA: 0x2AAFBFC
	|-List<ZipGenericExtraField>.Contains
	|
	|-RVA: 0x2AB2CF0 Offset: 0x2AB2CF0 VA: 0x2AB2CF0
	|-List<short>.Contains
	|
	|-RVA: 0x2AB5D64 Offset: 0x2AB5D64 VA: 0x2AB5D64
	|-List<int>.Contains
	|
	|-RVA: 0x2ABBE4C Offset: 0x2ABBE4C VA: 0x2ABBE4C
	|-List<long>.Contains
	|
	|-RVA: 0x2ABEEC0 Offset: 0x2ABEEC0 VA: 0x2ABEEC0
	|-List<IntPtr>.Contains
	|
	|-RVA: 0x2AC1F88 Offset: 0x2AC1F88 VA: 0x2AC1F88
	|-List<InterpretedFrameInfo>.Contains
	|
	|-RVA: 0x2A4D550 Offset: 0x2A4D550 VA: 0x2A4D550
	|-List<sbyte>.Contains
	|
	|-RVA: 0x2A505F8 Offset: 0x2A505F8 VA: 0x2A505F8
	|-List<float>.Contains
	|
	|-RVA: 0x2A53684 Offset: 0x2A53684 VA: 0x2A53684
	|-List<TimeSpan>.Contains
	|
	|-RVA: 0x2A566F8 Offset: 0x2A566F8 VA: 0x2A566F8
	|-List<ushort>.Contains
	|
	|-RVA: 0x2A5976C Offset: 0x2A5976C VA: 0x2A5976C
	|-List<uint>.Contains
	|
	|-RVA: 0x2A5C7E0 Offset: 0x2A5C7E0 VA: 0x2A5C7E0
	|-List<ulong>.Contains
	|
	|-RVA: 0x2A5F8A8 Offset: 0x2A5F8A8 VA: 0x2A5F8A8
	|-List<ValueTuple<int, object>>.Contains
	|
	|-RVA: 0x2A62AEC Offset: 0x2A62AEC VA: 0x2A62AEC
	|-List<ValueTuple<object, ValueTuple<object, int>>>.Contains
	|
	|-RVA: 0x2A65F84 Offset: 0x2A65F84 VA: 0x2A65F84
	|-List<RangePositionInfo>.Contains
	|
	|-RVA: 0x28C396C Offset: 0x28C396C VA: 0x28C396C
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.Contains
	|
	|-RVA: 0x28C6BB0 Offset: 0x28C6BB0 VA: 0x28C6BB0
	|-List<TexturePacker.SpriteData>.Contains
	|
	|-RVA: 0x28CA190 Offset: 0x28CA190 VA: 0x28CA190
	|-List<Settings.NotificationProfile>.Contains
	|
	|-RVA: 0x28CD688 Offset: 0x28CD688 VA: 0x28CD688
	|-List<AnimatorClipInfo>.Contains
	|
	|-RVA: 0x28D0750 Offset: 0x28D0750 VA: 0x28D0750
	|-List<BeforeRenderHelper.OrderBlock>.Contains
	|
	|-RVA: 0x28D3844 Offset: 0x28D3844 VA: 0x28D3844
	|-List<Color32>.Contains
	|
	|-RVA: 0x28D6974 Offset: 0x28D6974 VA: 0x28D6974
	|-List<Color>.Contains
	|
	|-RVA: 0x28D9C60 Offset: 0x28D9C60 VA: 0x28D9C60
	|-List<RaycastResult>.Contains
	|
	|-RVA: 0x28DD1B0 Offset: 0x28DD1B0 VA: 0x28DD1B0
	|-List<RenderGraphMutableResource>.Contains
	|
	|-RVA: 0x293562C Offset: 0x293562C VA: 0x293562C
	|-List<RenderGraphResource>.Contains
	|
	|-RVA: 0x29387F0 Offset: 0x29387F0 VA: 0x29387F0
	|-List<ContourVertex>.Contains
	|
	|-RVA: 0x293BD88 Offset: 0x293BD88 VA: 0x293BD88
	|-List<ShadowUtility.Edge>.Contains
	|
	|-RVA: 0x293F1FC Offset: 0x293F1FC VA: 0x293F1FC
	|-List<GradientAlphaKey>.Contains
	|
	|-RVA: 0x2942450 Offset: 0x2942450 VA: 0x2942450
	|-List<GradientColorKey>.Contains
	|
	|-RVA: 0x29459E4 Offset: 0x29459E4 VA: 0x29459E4
	|-List<Matrix4x4>.Contains
	|
	|-RVA: 0x2948E9C Offset: 0x2948E9C VA: 0x2948E9C
	|-List<Playable>.Contains
	|
	|-RVA: 0x294C064 Offset: 0x294C064 VA: 0x294C064
	|-List<PlayableBinding>.Contains
	|
	|-RVA: 0x294F3F4 Offset: 0x294F3F4 VA: 0x294F3F4
	|-List<Quaternion>.Contains
	|
	|-RVA: 0x2978EB4 Offset: 0x2978EB4 VA: 0x2978EB4
	|-List<RaycastHit2D>.Contains
	|
	|-RVA: 0x297C330 Offset: 0x297C330 VA: 0x297C330
	|-List<ShaderTagId>.Contains
	|
	|-RVA: 0x297F408 Offset: 0x297F408 VA: 0x297F408
	|-List<GlyphRect>.Contains
	|
	|-RVA: 0x298265C Offset: 0x298265C VA: 0x298265C
	|-List<AnimationOutputWeightProcessor.WeightInfo>.Contains
	|
	|-RVA: 0x2985C28 Offset: 0x2985C28 VA: 0x2985C28
	|-List<IntervalTreeNode>.Contains
	|
	|-RVA: 0x29891BC Offset: 0x29891BC VA: 0x29891BC
	|-List<IntervalTree.Entry<object>>.Contains
	|
	|-RVA: 0x298C750 Offset: 0x298C750 VA: 0x298C750
	|-List<TimeNotificationBehaviour.NotificationEntry>.Contains
	|
	|-RVA: 0x298FC3C Offset: 0x298FC3C VA: 0x298FC3C
	|-List<UICharInfo>.Contains
	|
	|-RVA: 0x2992E40 Offset: 0x2992E40 VA: 0x2992E40
	|-List<UILineInfo>.Contains
	|
	|-RVA: 0x2632B30 Offset: 0x2632B30 VA: 0x2632B30
	|-List<UIVertex>.Contains
	|
	|-RVA: 0x2636150 Offset: 0x2636150 VA: 0x2636150
	|-List<UnitySynchronizationContext.WorkRequest>.Contains
	|
	|-RVA: 0x26395C8 Offset: 0x26395C8 VA: 0x26395C8
	|-List<Vector2>.Contains
	|
	|-RVA: 0x263C774 Offset: 0x263C774 VA: 0x263C774
	|-List<Vector3>.Contains
	|
	|-RVA: 0x263F9D0 Offset: 0x263F9D0 VA: 0x263F9D0
	|-List<Vector4>.Contains
	|
	|-RVA: 0x2642CA0 Offset: 0x2642CA0 VA: 0x2642CA0
	|-List<paragraph>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 21
	private bool System.Collections.IList.Contains(object item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E61E04 Offset: 0x1E61E04 VA: 0x1E61E04
	|-List<BidStackData>.System.Collections.IList.Contains
	|
	|-RVA: 0x1E65254 Offset: 0x1E65254 VA: 0x1E65254
	|-List<ButtonInfo>.System.Collections.IList.Contains
	|
	|-RVA: 0x1E684DC Offset: 0x1E684DC VA: 0x1E684DC
	|-List<CandleChartData.CandleValue>.System.Collections.IList.Contains
	|
	|-RVA: 0x1E6B91C Offset: 0x1E6B91C VA: 0x1E6B91C
	|-List<DoubleVector2>.System.Collections.IList.Contains
	|
	|-RVA: 0x1E6EAD0 Offset: 0x1E6EAD0 VA: 0x1E6EAD0
	|-List<DoubleVector3>.System.Collections.IList.Contains
	|
	|-RVA: 0x29D3F98 Offset: 0x29D3F98 VA: 0x29D3F98
	|-List<MixedSeriesGenericValue>.System.Collections.IList.Contains
	|
	|-RVA: 0x29D7408 Offset: 0x29D7408 VA: 0x29D7408
	|-List<ChosenLeague.ClubValue>.System.Collections.IList.Contains
	|
	|-RVA: 0x29DA4E8 Offset: 0x29DA4E8 VA: 0x29DA4E8
	|-List<CameraState.CustomBlendable>.System.Collections.IList.Contains
	|
	|-RVA: 0x29DD5C4 Offset: 0x29DD5C4 VA: 0x29DD5C4
	|-List<CinemachineClearShot.Pair>.System.Collections.IList.Contains
	|
	|-RVA: 0x29E0638 Offset: 0x29E0638 VA: 0x29E0638
	|-List<CinemachineStateDrivenCamera.HashPair>.System.Collections.IList.Contains
	|
	|-RVA: 0x29E3710 Offset: 0x29E3710 VA: 0x29E3710
	|-List<CupTeamsInfo>.System.Collections.IList.Contains
	|
	|-RVA: 0x29E6AC0 Offset: 0x29E6AC0 VA: 0x29E6AC0
	|-List<GifImageDesc>.System.Collections.IList.Contains
	|
	|-RVA: 0x29E9EA4 Offset: 0x29E9EA4 VA: 0x29E9EA4
	|-List<LeagueWeekNumInfo>.System.Collections.IList.Contains
	|
	|-RVA: 0x29ED0C4 Offset: 0x29ED0C4 VA: 0x29ED0C4
	|-List<JsonPosition>.System.Collections.IList.Contains
	|
	|-RVA: 0x29B6FC4 Offset: 0x29B6FC4 VA: 0x29B6FC4
	|-List<StructMultiKey<object, object>>.System.Collections.IList.Contains
	|
	|-RVA: 0x29BA24C Offset: 0x29BA24C VA: 0x29BA24C
	|-List<BIHNode>.System.Collections.IList.Contains
	|
	|-RVA: 0x29BD7E0 Offset: 0x29BD7E0 VA: 0x29BD7E0
	|-List<DFNode>.System.Collections.IList.Contains
	|
	|-RVA: 0x29C0BE8 Offset: 0x29C0BE8 VA: 0x29C0BE8
	|-List<HalfEdgeMesh.Face>.System.Collections.IList.Contains
	|
	|-RVA: 0x29C3E08 Offset: 0x29C3E08 VA: 0x29C3E08
	|-List<HalfEdgeMesh.HalfEdge>.System.Collections.IList.Contains
	|
	|-RVA: 0x29C739C Offset: 0x29C739C VA: 0x29C739C
	|-List<HalfEdgeMesh.Vertex>.System.Collections.IList.Contains
	|
	|-RVA: 0x29CA7F0 Offset: 0x29CA7F0 VA: 0x29CA7F0
	|-List<StructuralConstraint>.System.Collections.IList.Contains
	|
	|-RVA: 0x29CD9DC Offset: 0x29CD9DC VA: 0x29CD9DC
	|-List<PlayerConcernDebug.ClubConcernCount>.System.Collections.IList.Contains
	|
	|-RVA: 0x2AC50C8 Offset: 0x2AC50C8 VA: 0x2AC50C8
	|-List<RatingBanding>.System.Collections.IList.Contains
	|-List<object>.System.Collections.IList.Contains
	|
	|-RVA: 0x29D0CF0 Offset: 0x29D0CF0 VA: 0x29D0CF0
	|-List<SQLiteConnection.IndexedColumn>.System.Collections.IList.Contains
	|
	|-RVA: 0x29F14C0 Offset: 0x29F14C0 VA: 0x29F14C0
	|-List<bool>.System.Collections.IList.Contains
	|
	|-RVA: 0x29F456C Offset: 0x29F456C VA: 0x29F456C
	|-List<byte>.System.Collections.IList.Contains
	|
	|-RVA: 0x29F75FC Offset: 0x29F75FC VA: 0x29F75FC
	|-List<char>.System.Collections.IList.Contains
	|
	|-RVA: 0x29FA6DC Offset: 0x29FA6DC VA: 0x29FA6DC
	|-List<DictionaryEntry>.System.Collections.IList.Contains
	|
	|-RVA: 0x29FD824 Offset: 0x29FD824 VA: 0x29FD824
	|-List<KeyValuePair<DateTime, object>>.System.Collections.IList.Contains
	|
	|-RVA: 0x2A0096C Offset: 0x2A0096C VA: 0x2A0096C
	|-List<KeyValuePair<short, object>>.System.Collections.IList.Contains
	|
	|-RVA: 0x2A03A48 Offset: 0x2A03A48 VA: 0x2A03A48
	|-List<KeyValuePair<int, byte>>.System.Collections.IList.Contains
	|
	|-RVA: 0x2A06B28 Offset: 0x2A06B28 VA: 0x2A06B28
	|-List<KeyValuePair<int, DateTime>>.System.Collections.IList.Contains
	|
	|-RVA: 0x2A09C04 Offset: 0x2A09C04 VA: 0x2A09C04
	|-List<KeyValuePair<int, short>>.System.Collections.IList.Contains
	|
	|-RVA: 0x295262C Offset: 0x295262C VA: 0x295262C
	|-List<KeyValuePair<int, int>>.System.Collections.IList.Contains
	|
	|-RVA: 0x295570C Offset: 0x295570C VA: 0x295570C
	|-List<KeyValuePair<int, object>>.System.Collections.IList.Contains
	|
	|-RVA: 0x29587E8 Offset: 0x29587E8 VA: 0x29587E8
	|-List<KeyValuePair<int, float>>.System.Collections.IList.Contains
	|
	|-RVA: 0x295B8C8 Offset: 0x295B8C8 VA: 0x295B8C8
	|-List<KeyValuePair<object, object>>.System.Collections.IList.Contains
	|
	|-RVA: 0x295EA10 Offset: 0x295EA10 VA: 0x295EA10
	|-List<KeyValuePair<object, float>>.System.Collections.IList.Contains
	|
	|-RVA: 0x2961AEC Offset: 0x2961AEC VA: 0x2961AEC
	|-List<KeyValuePair<float, int>>.System.Collections.IList.Contains
	|
	|-RVA: 0x2964B60 Offset: 0x2964B60 VA: 0x2964B60
	|-List<DateTime>.System.Collections.IList.Contains
	|
	|-RVA: 0x2967C40 Offset: 0x2967C40 VA: 0x2967C40
	|-List<DateTimeOffset>.System.Collections.IList.Contains
	|
	|-RVA: 0x296AD88 Offset: 0x296AD88 VA: 0x296AD88
	|-List<Decimal>.System.Collections.IList.Contains
	|
	|-RVA: 0x2AACBDC Offset: 0x2AACBDC VA: 0x2AACBDC
	|-List<double>.System.Collections.IList.Contains
	|
	|-RVA: 0x2AAFCCC Offset: 0x2AAFCCC VA: 0x2AAFCCC
	|-List<ZipGenericExtraField>.System.Collections.IList.Contains
	|
	|-RVA: 0x2AB2DA8 Offset: 0x2AB2DA8 VA: 0x2AB2DA8
	|-List<short>.System.Collections.IList.Contains
	|
	|-RVA: 0x2AB5E1C Offset: 0x2AB5E1C VA: 0x2AB5E1C
	|-List<int>.System.Collections.IList.Contains
	|
	|-RVA: 0x2AB8E90 Offset: 0x2AB8E90 VA: 0x2AB8E90
	|-List<Int32Enum>.System.Collections.IList.Contains
	|
	|-RVA: 0x2ABBF04 Offset: 0x2ABBF04 VA: 0x2ABBF04
	|-List<long>.System.Collections.IList.Contains
	|
	|-RVA: 0x2ABEF78 Offset: 0x2ABEF78 VA: 0x2ABEF78
	|-List<IntPtr>.System.Collections.IList.Contains
	|
	|-RVA: 0x2AC2058 Offset: 0x2AC2058 VA: 0x2AC2058
	|-List<InterpretedFrameInfo>.System.Collections.IList.Contains
	|
	|-RVA: 0x2A4D60C Offset: 0x2A4D60C VA: 0x2A4D60C
	|-List<sbyte>.System.Collections.IList.Contains
	|
	|-RVA: 0x2A506B8 Offset: 0x2A506B8 VA: 0x2A506B8
	|-List<float>.System.Collections.IList.Contains
	|
	|-RVA: 0x2A5373C Offset: 0x2A5373C VA: 0x2A5373C
	|-List<TimeSpan>.System.Collections.IList.Contains
	|
	|-RVA: 0x2A567B0 Offset: 0x2A567B0 VA: 0x2A567B0
	|-List<ushort>.System.Collections.IList.Contains
	|
	|-RVA: 0x2A59824 Offset: 0x2A59824 VA: 0x2A59824
	|-List<uint>.System.Collections.IList.Contains
	|
	|-RVA: 0x2A5C898 Offset: 0x2A5C898 VA: 0x2A5C898
	|-List<ulong>.System.Collections.IList.Contains
	|
	|-RVA: 0x2A5F978 Offset: 0x2A5F978 VA: 0x2A5F978
	|-List<ValueTuple<int, object>>.System.Collections.IList.Contains
	|
	|-RVA: 0x2A62C00 Offset: 0x2A62C00 VA: 0x2A62C00
	|-List<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.IList.Contains
	|
	|-RVA: 0x2A66054 Offset: 0x2A66054 VA: 0x2A66054
	|-List<RangePositionInfo>.System.Collections.IList.Contains
	|
	|-RVA: 0x28C3A3C Offset: 0x28C3A3C VA: 0x28C3A3C
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.IList.Contains
	|
	|-RVA: 0x28C6CC4 Offset: 0x28C6CC4 VA: 0x28C6CC4
	|-List<TexturePacker.SpriteData>.System.Collections.IList.Contains
	|
	|-RVA: 0x28CA2A8 Offset: 0x28CA2A8 VA: 0x28CA2A8
	|-List<Settings.NotificationProfile>.System.Collections.IList.Contains
	|
	|-RVA: 0x28CD740 Offset: 0x28CD740 VA: 0x28CD740
	|-List<AnimatorClipInfo>.System.Collections.IList.Contains
	|
	|-RVA: 0x28D0820 Offset: 0x28D0820 VA: 0x28D0820
	|-List<BeforeRenderHelper.OrderBlock>.System.Collections.IList.Contains
	|
	|-RVA: 0x28D3900 Offset: 0x28D3900 VA: 0x28D3900
	|-List<Color32>.System.Collections.IList.Contains
	|
	|-RVA: 0x28D6A60 Offset: 0x28D6A60 VA: 0x28D6A60
	|-List<Color>.System.Collections.IList.Contains
	|
	|-RVA: 0x28D9D78 Offset: 0x28D9D78 VA: 0x28D9D78
	|-List<RaycastResult>.System.Collections.IList.Contains
	|
	|-RVA: 0x28DD288 Offset: 0x28DD288 VA: 0x28DD288
	|-List<RenderGraphMutableResource>.System.Collections.IList.Contains
	|
	|-RVA: 0x29356E4 Offset: 0x29356E4 VA: 0x29356E4
	|-List<RenderGraphResource>.System.Collections.IList.Contains
	|
	|-RVA: 0x2938904 Offset: 0x2938904 VA: 0x2938904
	|-List<ContourVertex>.System.Collections.IList.Contains
	|
	|-RVA: 0x293BE9C Offset: 0x293BE9C VA: 0x293BE9C
	|-List<ShadowUtility.Edge>.System.Collections.IList.Contains
	|
	|-RVA: 0x293F2CC Offset: 0x293F2CC VA: 0x293F2CC
	|-List<GradientAlphaKey>.System.Collections.IList.Contains
	|
	|-RVA: 0x2942564 Offset: 0x2942564 VA: 0x2942564
	|-List<GradientColorKey>.System.Collections.IList.Contains
	|
	|-RVA: 0x2945AF8 Offset: 0x2945AF8 VA: 0x2945AF8
	|-List<Matrix4x4>.System.Collections.IList.Contains
	|
	|-RVA: 0x2948F6C Offset: 0x2948F6C VA: 0x2948F6C
	|-List<Playable>.System.Collections.IList.Contains
	|
	|-RVA: 0x294C158 Offset: 0x294C158 VA: 0x294C158
	|-List<PlayableBinding>.System.Collections.IList.Contains
	|
	|-RVA: 0x294F4E0 Offset: 0x294F4E0 VA: 0x294F4E0
	|-List<Quaternion>.System.Collections.IList.Contains
	|
	|-RVA: 0x2978FC8 Offset: 0x2978FC8 VA: 0x2978FC8
	|-List<RaycastHit2D>.System.Collections.IList.Contains
	|
	|-RVA: 0x297C3EC Offset: 0x297C3EC VA: 0x297C3EC
	|-List<ShaderTagId>.System.Collections.IList.Contains
	|
	|-RVA: 0x297F4D8 Offset: 0x297F4D8 VA: 0x297F4D8
	|-List<GlyphRect>.System.Collections.IList.Contains
	|
	|-RVA: 0x2982770 Offset: 0x2982770 VA: 0x2982770
	|-List<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.Contains
	|
	|-RVA: 0x2985D3C Offset: 0x2985D3C VA: 0x2985D3C
	|-List<IntervalTreeNode>.System.Collections.IList.Contains
	|
	|-RVA: 0x29892D0 Offset: 0x29892D0 VA: 0x29892D0
	|-List<IntervalTree.Entry<object>>.System.Collections.IList.Contains
	|
	|-RVA: 0x298C864 Offset: 0x298C864 VA: 0x298C864
	|-List<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.Contains
	|
	|-RVA: 0x298FD20 Offset: 0x298FD20 VA: 0x298FD20
	|-List<UICharInfo>.System.Collections.IList.Contains
	|
	|-RVA: 0x2992F10 Offset: 0x2992F10 VA: 0x2992F10
	|-List<UILineInfo>.System.Collections.IList.Contains
	|
	|-RVA: 0x2632C48 Offset: 0x2632C48 VA: 0x2632C48
	|-List<UIVertex>.System.Collections.IList.Contains
	|
	|-RVA: 0x2636264 Offset: 0x2636264 VA: 0x2636264
	|-List<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.Contains
	|
	|-RVA: 0x2639698 Offset: 0x2639698 VA: 0x2639698
	|-List<Vector2>.System.Collections.IList.Contains
	|
	|-RVA: 0x263C858 Offset: 0x263C858 VA: 0x263C858
	|-List<Vector3>.System.Collections.IList.Contains
	|
	|-RVA: 0x263FABC Offset: 0x263FABC VA: 0x263FABC
	|-List<Vector4>.System.Collections.IList.Contains
	|
	|-RVA: 0x2642DB4 Offset: 0x2642DB4 VA: 0x2642DB4
	|-List<paragraph>.System.Collections.IList.Contains
	*/

	// RVA: -1 Offset: -1
	public List<TOutput> ConvertAll<TOutput>(Converter<T, TOutput> converter) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C91480 Offset: 0x1C91480 VA: 0x1C91480
	|-List<ManagerTrait>.ConvertAll<UsersManagerTraits>
	|-List<object>.ConvertAll<object>
	*/

	// RVA: -1 Offset: -1
	public void CopyTo(T[] array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E61F50 Offset: 0x1E61F50 VA: 0x1E61F50
	|-List<BidStackData>.CopyTo
	|
	|-RVA: 0x1E65398 Offset: 0x1E65398 VA: 0x1E65398
	|-List<ButtonInfo>.CopyTo
	|
	|-RVA: 0x1E68628 Offset: 0x1E68628 VA: 0x1E68628
	|-List<CandleChartData.CandleValue>.CopyTo
	|
	|-RVA: 0x1E6BA60 Offset: 0x1E6BA60 VA: 0x1E6BA60
	|-List<DoubleVector2>.CopyTo
	|
	|-RVA: 0x1E6EC18 Offset: 0x1E6EC18 VA: 0x1E6EC18
	|-List<DoubleVector3>.CopyTo
	|
	|-RVA: 0x29D40E4 Offset: 0x29D40E4 VA: 0x29D40E4
	|-List<MixedSeriesGenericValue>.CopyTo
	|
	|-RVA: 0x29D754C Offset: 0x29D754C VA: 0x29D754C
	|-List<ChosenLeague.ClubValue>.CopyTo
	|
	|-RVA: 0x29DA62C Offset: 0x29DA62C VA: 0x29DA62C
	|-List<CameraState.CustomBlendable>.CopyTo
	|
	|-RVA: 0x29DD708 Offset: 0x29DD708 VA: 0x29DD708
	|-List<CinemachineClearShot.Pair>.CopyTo
	|
	|-RVA: 0x29E077C Offset: 0x29E077C VA: 0x29E077C
	|-List<CinemachineStateDrivenCamera.HashPair>.CopyTo
	|
	|-RVA: 0x29E385C Offset: 0x29E385C VA: 0x29E385C
	|-List<CupTeamsInfo>.CopyTo
	|
	|-RVA: 0x29E6C0C Offset: 0x29E6C0C VA: 0x29E6C0C
	|-List<GifImageDesc>.CopyTo
	|
	|-RVA: 0x2AC5208 Offset: 0x2AC5208 VA: 0x2AC5208
	|-List<PlayGamesScore>.CopyTo
	|-List<Action>.CopyTo
	|-List<object>.CopyTo
	|-List<MethodBase>.CopyTo
	|-List<MethodInfo>.CopyTo
	|
	|-RVA: 0x29E9FE8 Offset: 0x29E9FE8 VA: 0x29E9FE8
	|-List<LeagueWeekNumInfo>.CopyTo
	|
	|-RVA: 0x29ED210 Offset: 0x29ED210 VA: 0x29ED210
	|-List<JsonPosition>.CopyTo
	|
	|-RVA: 0x29B7108 Offset: 0x29B7108 VA: 0x29B7108
	|-List<StructMultiKey<object, object>>.CopyTo
	|
	|-RVA: 0x29BA398 Offset: 0x29BA398 VA: 0x29BA398
	|-List<BIHNode>.CopyTo
	|
	|-RVA: 0x29BD92C Offset: 0x29BD92C VA: 0x29BD92C
	|-List<DFNode>.CopyTo
	|
	|-RVA: 0x29C0D2C Offset: 0x29C0D2C VA: 0x29C0D2C
	|-List<HalfEdgeMesh.Face>.CopyTo
	|
	|-RVA: 0x29C3F54 Offset: 0x29C3F54 VA: 0x29C3F54
	|-List<HalfEdgeMesh.HalfEdge>.CopyTo
	|
	|-RVA: 0x29C74E8 Offset: 0x29C74E8 VA: 0x29C74E8
	|-List<HalfEdgeMesh.Vertex>.CopyTo
	|
	|-RVA: 0x29CA934 Offset: 0x29CA934 VA: 0x29CA934
	|-List<StructuralConstraint>.CopyTo
	|
	|-RVA: 0x29CDB20 Offset: 0x29CDB20 VA: 0x29CDB20
	|-List<PlayerConcernDebug.ClubConcernCount>.CopyTo
	|
	|-RVA: 0x29D0E34 Offset: 0x29D0E34 VA: 0x29D0E34
	|-List<SQLiteConnection.IndexedColumn>.CopyTo
	|
	|-RVA: 0x29F1604 Offset: 0x29F1604 VA: 0x29F1604
	|-List<bool>.CopyTo
	|
	|-RVA: 0x29F46B0 Offset: 0x29F46B0 VA: 0x29F46B0
	|-List<byte>.CopyTo
	|
	|-RVA: 0x29F7740 Offset: 0x29F7740 VA: 0x29F7740
	|-List<char>.CopyTo
	|
	|-RVA: 0x29FA820 Offset: 0x29FA820 VA: 0x29FA820
	|-List<DictionaryEntry>.CopyTo
	|
	|-RVA: 0x29FD968 Offset: 0x29FD968 VA: 0x29FD968
	|-List<KeyValuePair<DateTime, object>>.CopyTo
	|
	|-RVA: 0x2A00AB0 Offset: 0x2A00AB0 VA: 0x2A00AB0
	|-List<KeyValuePair<short, object>>.CopyTo
	|
	|-RVA: 0x2A03B8C Offset: 0x2A03B8C VA: 0x2A03B8C
	|-List<KeyValuePair<int, byte>>.CopyTo
	|
	|-RVA: 0x2A06C6C Offset: 0x2A06C6C VA: 0x2A06C6C
	|-List<KeyValuePair<int, DateTime>>.CopyTo
	|
	|-RVA: 0x2A09D48 Offset: 0x2A09D48 VA: 0x2A09D48
	|-List<KeyValuePair<int, short>>.CopyTo
	|
	|-RVA: 0x2952770 Offset: 0x2952770 VA: 0x2952770
	|-List<KeyValuePair<int, int>>.CopyTo
	|
	|-RVA: 0x2955850 Offset: 0x2955850 VA: 0x2955850
	|-List<KeyValuePair<int, object>>.CopyTo
	|
	|-RVA: 0x295892C Offset: 0x295892C VA: 0x295892C
	|-List<KeyValuePair<int, float>>.CopyTo
	|
	|-RVA: 0x295BA0C Offset: 0x295BA0C VA: 0x295BA0C
	|-List<KeyValuePair<object, object>>.CopyTo
	|
	|-RVA: 0x295EB54 Offset: 0x295EB54 VA: 0x295EB54
	|-List<KeyValuePair<object, float>>.CopyTo
	|
	|-RVA: 0x2961C30 Offset: 0x2961C30 VA: 0x2961C30
	|-List<KeyValuePair<float, int>>.CopyTo
	|
	|-RVA: 0x2964CA4 Offset: 0x2964CA4 VA: 0x2964CA4
	|-List<DateTime>.CopyTo
	|
	|-RVA: 0x2967D84 Offset: 0x2967D84 VA: 0x2967D84
	|-List<DateTimeOffset>.CopyTo
	|
	|-RVA: 0x296AECC Offset: 0x296AECC VA: 0x296AECC
	|-List<Decimal>.CopyTo
	|
	|-RVA: 0x2AACD20 Offset: 0x2AACD20 VA: 0x2AACD20
	|-List<double>.CopyTo
	|
	|-RVA: 0x2AAFE10 Offset: 0x2AAFE10 VA: 0x2AAFE10
	|-List<ZipGenericExtraField>.CopyTo
	|
	|-RVA: 0x2AB2EEC Offset: 0x2AB2EEC VA: 0x2AB2EEC
	|-List<short>.CopyTo
	|
	|-RVA: 0x2AB5F60 Offset: 0x2AB5F60 VA: 0x2AB5F60
	|-List<int>.CopyTo
	|
	|-RVA: 0x2AB8FD4 Offset: 0x2AB8FD4 VA: 0x2AB8FD4
	|-List<Int32Enum>.CopyTo
	|
	|-RVA: 0x2ABC048 Offset: 0x2ABC048 VA: 0x2ABC048
	|-List<long>.CopyTo
	|
	|-RVA: 0x2ABF0BC Offset: 0x2ABF0BC VA: 0x2ABF0BC
	|-List<IntPtr>.CopyTo
	|
	|-RVA: 0x2AC219C Offset: 0x2AC219C VA: 0x2AC219C
	|-List<InterpretedFrameInfo>.CopyTo
	|
	|-RVA: 0x2A4D750 Offset: 0x2A4D750 VA: 0x2A4D750
	|-List<sbyte>.CopyTo
	|
	|-RVA: 0x2A507FC Offset: 0x2A507FC VA: 0x2A507FC
	|-List<float>.CopyTo
	|
	|-RVA: 0x2A53880 Offset: 0x2A53880 VA: 0x2A53880
	|-List<TimeSpan>.CopyTo
	|
	|-RVA: 0x2A568F4 Offset: 0x2A568F4 VA: 0x2A568F4
	|-List<ushort>.CopyTo
	|
	|-RVA: 0x2A59968 Offset: 0x2A59968 VA: 0x2A59968
	|-List<uint>.CopyTo
	|
	|-RVA: 0x2A5C9DC Offset: 0x2A5C9DC VA: 0x2A5C9DC
	|-List<ulong>.CopyTo
	|
	|-RVA: 0x2A5FABC Offset: 0x2A5FABC VA: 0x2A5FABC
	|-List<ValueTuple<int, object>>.CopyTo
	|
	|-RVA: 0x2A62D4C Offset: 0x2A62D4C VA: 0x2A62D4C
	|-List<ValueTuple<object, ValueTuple<object, int>>>.CopyTo
	|
	|-RVA: 0x2A66198 Offset: 0x2A66198 VA: 0x2A66198
	|-List<RangePositionInfo>.CopyTo
	|
	|-RVA: 0x28C3B80 Offset: 0x28C3B80 VA: 0x28C3B80
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.CopyTo
	|
	|-RVA: 0x28C6E10 Offset: 0x28C6E10 VA: 0x28C6E10
	|-List<TexturePacker.SpriteData>.CopyTo
	|
	|-RVA: 0x28CA3F4 Offset: 0x28CA3F4 VA: 0x28CA3F4
	|-List<Settings.NotificationProfile>.CopyTo
	|
	|-RVA: 0x28CD884 Offset: 0x28CD884 VA: 0x28CD884
	|-List<AnimatorClipInfo>.CopyTo
	|
	|-RVA: 0x28D0964 Offset: 0x28D0964 VA: 0x28D0964
	|-List<BeforeRenderHelper.OrderBlock>.CopyTo
	|
	|-RVA: 0x28D3A44 Offset: 0x28D3A44 VA: 0x28D3A44
	|-List<Color32>.CopyTo
	|
	|-RVA: 0x28D6BA8 Offset: 0x28D6BA8 VA: 0x28D6BA8
	|-List<Color>.CopyTo
	|
	|-RVA: 0x28D9EC4 Offset: 0x28D9EC4 VA: 0x28D9EC4
	|-List<RaycastResult>.CopyTo
	|
	|-RVA: 0x28DD3D0 Offset: 0x28DD3D0 VA: 0x28DD3D0
	|-List<RenderGraphMutableResource>.CopyTo
	|
	|-RVA: 0x2935828 Offset: 0x2935828 VA: 0x2935828
	|-List<RenderGraphResource>.CopyTo
	|
	|-RVA: 0x2938A50 Offset: 0x2938A50 VA: 0x2938A50
	|-List<ContourVertex>.CopyTo
	|
	|-RVA: 0x293BFE8 Offset: 0x293BFE8 VA: 0x293BFE8
	|-List<ShadowUtility.Edge>.CopyTo
	|
	|-RVA: 0x293F410 Offset: 0x293F410 VA: 0x293F410
	|-List<GradientAlphaKey>.CopyTo
	|
	|-RVA: 0x29426B0 Offset: 0x29426B0 VA: 0x29426B0
	|-List<GradientColorKey>.CopyTo
	|
	|-RVA: 0x2945C44 Offset: 0x2945C44 VA: 0x2945C44
	|-List<Matrix4x4>.CopyTo
	|
	|-RVA: 0x29490B0 Offset: 0x29490B0 VA: 0x29490B0
	|-List<Playable>.CopyTo
	|
	|-RVA: 0x294C29C Offset: 0x294C29C VA: 0x294C29C
	|-List<PlayableBinding>.CopyTo
	|
	|-RVA: 0x294F628 Offset: 0x294F628 VA: 0x294F628
	|-List<Quaternion>.CopyTo
	|
	|-RVA: 0x2979114 Offset: 0x2979114 VA: 0x2979114
	|-List<RaycastHit2D>.CopyTo
	|
	|-RVA: 0x297C530 Offset: 0x297C530 VA: 0x297C530
	|-List<ShaderTagId>.CopyTo
	|
	|-RVA: 0x297F61C Offset: 0x297F61C VA: 0x297F61C
	|-List<GlyphRect>.CopyTo
	|
	|-RVA: 0x29828BC Offset: 0x29828BC VA: 0x29828BC
	|-List<AnimationOutputWeightProcessor.WeightInfo>.CopyTo
	|
	|-RVA: 0x2985E88 Offset: 0x2985E88 VA: 0x2985E88
	|-List<IntervalTreeNode>.CopyTo
	|
	|-RVA: 0x298941C Offset: 0x298941C VA: 0x298941C
	|-List<IntervalTree.Entry<object>>.CopyTo
	|
	|-RVA: 0x298C9B0 Offset: 0x298C9B0 VA: 0x298C9B0
	|-List<TimeNotificationBehaviour.NotificationEntry>.CopyTo
	|
	|-RVA: 0x298FE68 Offset: 0x298FE68 VA: 0x298FE68
	|-List<UICharInfo>.CopyTo
	|
	|-RVA: 0x2993054 Offset: 0x2993054 VA: 0x2993054
	|-List<UILineInfo>.CopyTo
	|
	|-RVA: 0x2632D94 Offset: 0x2632D94 VA: 0x2632D94
	|-List<UIVertex>.CopyTo
	|
	|-RVA: 0x26363B0 Offset: 0x26363B0 VA: 0x26363B0
	|-List<UnitySynchronizationContext.WorkRequest>.CopyTo
	|
	|-RVA: 0x26397DC Offset: 0x26397DC VA: 0x26397DC
	|-List<Vector2>.CopyTo
	|
	|-RVA: 0x263C9A0 Offset: 0x263C9A0 VA: 0x263C9A0
	|-List<Vector3>.CopyTo
	|
	|-RVA: 0x263FC04 Offset: 0x263FC04 VA: 0x263FC04
	|-List<Vector4>.CopyTo
	|
	|-RVA: 0x2642F00 Offset: 0x2642F00 VA: 0x2642F00
	|-List<paragraph>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 29
	private void System.Collections.ICollection.CopyTo(Array array, int arrayIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E61F78 Offset: 0x1E61F78 VA: 0x1E61F78
	|-List<BidStackData>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x1E653C0 Offset: 0x1E653C0 VA: 0x1E653C0
	|-List<ButtonInfo>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x1E68650 Offset: 0x1E68650 VA: 0x1E68650
	|-List<CandleChartData.CandleValue>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x1E6BA88 Offset: 0x1E6BA88 VA: 0x1E6BA88
	|-List<DoubleVector2>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x1E6EC40 Offset: 0x1E6EC40 VA: 0x1E6EC40
	|-List<DoubleVector3>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29D410C Offset: 0x29D410C VA: 0x29D410C
	|-List<MixedSeriesGenericValue>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29D7574 Offset: 0x29D7574 VA: 0x29D7574
	|-List<ChosenLeague.ClubValue>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29DA654 Offset: 0x29DA654 VA: 0x29DA654
	|-List<CameraState.CustomBlendable>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29DD730 Offset: 0x29DD730 VA: 0x29DD730
	|-List<CinemachineClearShot.Pair>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29E07A4 Offset: 0x29E07A4 VA: 0x29E07A4
	|-List<CinemachineStateDrivenCamera.HashPair>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29E3884 Offset: 0x29E3884 VA: 0x29E3884
	|-List<CupTeamsInfo>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29E6C34 Offset: 0x29E6C34 VA: 0x29E6C34
	|-List<GifImageDesc>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29EA010 Offset: 0x29EA010 VA: 0x29EA010
	|-List<LeagueWeekNumInfo>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29ED238 Offset: 0x29ED238 VA: 0x29ED238
	|-List<JsonPosition>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29B7130 Offset: 0x29B7130 VA: 0x29B7130
	|-List<StructMultiKey<object, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29BA3C0 Offset: 0x29BA3C0 VA: 0x29BA3C0
	|-List<BIHNode>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29BD954 Offset: 0x29BD954 VA: 0x29BD954
	|-List<DFNode>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29C0D54 Offset: 0x29C0D54 VA: 0x29C0D54
	|-List<HalfEdgeMesh.Face>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29C3F7C Offset: 0x29C3F7C VA: 0x29C3F7C
	|-List<HalfEdgeMesh.HalfEdge>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29C7510 Offset: 0x29C7510 VA: 0x29C7510
	|-List<HalfEdgeMesh.Vertex>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29CA95C Offset: 0x29CA95C VA: 0x29CA95C
	|-List<StructuralConstraint>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29CDB48 Offset: 0x29CDB48 VA: 0x29CDB48
	|-List<PlayerConcernDebug.ClubConcernCount>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2AC5230 Offset: 0x2AC5230 VA: 0x2AC5230
	|-List<RatingBanding>.System.Collections.ICollection.CopyTo
	|-List<object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29D0E5C Offset: 0x29D0E5C VA: 0x29D0E5C
	|-List<SQLiteConnection.IndexedColumn>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29F162C Offset: 0x29F162C VA: 0x29F162C
	|-List<bool>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29F46D8 Offset: 0x29F46D8 VA: 0x29F46D8
	|-List<byte>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29F7768 Offset: 0x29F7768 VA: 0x29F7768
	|-List<char>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29FA848 Offset: 0x29FA848 VA: 0x29FA848
	|-List<DictionaryEntry>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29FD990 Offset: 0x29FD990 VA: 0x29FD990
	|-List<KeyValuePair<DateTime, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2A00AD8 Offset: 0x2A00AD8 VA: 0x2A00AD8
	|-List<KeyValuePair<short, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2A03BB4 Offset: 0x2A03BB4 VA: 0x2A03BB4
	|-List<KeyValuePair<int, byte>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2A06C94 Offset: 0x2A06C94 VA: 0x2A06C94
	|-List<KeyValuePair<int, DateTime>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2A09D70 Offset: 0x2A09D70 VA: 0x2A09D70
	|-List<KeyValuePair<int, short>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2952798 Offset: 0x2952798 VA: 0x2952798
	|-List<KeyValuePair<int, int>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2955878 Offset: 0x2955878 VA: 0x2955878
	|-List<KeyValuePair<int, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2958954 Offset: 0x2958954 VA: 0x2958954
	|-List<KeyValuePair<int, float>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x295BA34 Offset: 0x295BA34 VA: 0x295BA34
	|-List<KeyValuePair<object, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x295EB7C Offset: 0x295EB7C VA: 0x295EB7C
	|-List<KeyValuePair<object, float>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2961C58 Offset: 0x2961C58 VA: 0x2961C58
	|-List<KeyValuePair<float, int>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2964CCC Offset: 0x2964CCC VA: 0x2964CCC
	|-List<DateTime>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2967DAC Offset: 0x2967DAC VA: 0x2967DAC
	|-List<DateTimeOffset>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x296AEF4 Offset: 0x296AEF4 VA: 0x296AEF4
	|-List<Decimal>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2AACD48 Offset: 0x2AACD48 VA: 0x2AACD48
	|-List<double>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2AAFE38 Offset: 0x2AAFE38 VA: 0x2AAFE38
	|-List<ZipGenericExtraField>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2AB2F14 Offset: 0x2AB2F14 VA: 0x2AB2F14
	|-List<short>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2AB5F88 Offset: 0x2AB5F88 VA: 0x2AB5F88
	|-List<int>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2AB8FFC Offset: 0x2AB8FFC VA: 0x2AB8FFC
	|-List<Int32Enum>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2ABC070 Offset: 0x2ABC070 VA: 0x2ABC070
	|-List<long>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2ABF0E4 Offset: 0x2ABF0E4 VA: 0x2ABF0E4
	|-List<IntPtr>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2AC21C4 Offset: 0x2AC21C4 VA: 0x2AC21C4
	|-List<InterpretedFrameInfo>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2A4D778 Offset: 0x2A4D778 VA: 0x2A4D778
	|-List<sbyte>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2A50824 Offset: 0x2A50824 VA: 0x2A50824
	|-List<float>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2A538A8 Offset: 0x2A538A8 VA: 0x2A538A8
	|-List<TimeSpan>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2A5691C Offset: 0x2A5691C VA: 0x2A5691C
	|-List<ushort>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2A59990 Offset: 0x2A59990 VA: 0x2A59990
	|-List<uint>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2A5CA04 Offset: 0x2A5CA04 VA: 0x2A5CA04
	|-List<ulong>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2A5FAE4 Offset: 0x2A5FAE4 VA: 0x2A5FAE4
	|-List<ValueTuple<int, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2A62D74 Offset: 0x2A62D74 VA: 0x2A62D74
	|-List<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2A661C0 Offset: 0x2A661C0 VA: 0x2A661C0
	|-List<RangePositionInfo>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x28C3BA8 Offset: 0x28C3BA8 VA: 0x28C3BA8
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x28C6E38 Offset: 0x28C6E38 VA: 0x28C6E38
	|-List<TexturePacker.SpriteData>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x28CA41C Offset: 0x28CA41C VA: 0x28CA41C
	|-List<Settings.NotificationProfile>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x28CD8AC Offset: 0x28CD8AC VA: 0x28CD8AC
	|-List<AnimatorClipInfo>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x28D098C Offset: 0x28D098C VA: 0x28D098C
	|-List<BeforeRenderHelper.OrderBlock>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x28D3A6C Offset: 0x28D3A6C VA: 0x28D3A6C
	|-List<Color32>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x28D6BD0 Offset: 0x28D6BD0 VA: 0x28D6BD0
	|-List<Color>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x28D9EEC Offset: 0x28D9EEC VA: 0x28D9EEC
	|-List<RaycastResult>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x28DD3F8 Offset: 0x28DD3F8 VA: 0x28DD3F8
	|-List<RenderGraphMutableResource>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2935850 Offset: 0x2935850 VA: 0x2935850
	|-List<RenderGraphResource>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2938A78 Offset: 0x2938A78 VA: 0x2938A78
	|-List<ContourVertex>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x293C010 Offset: 0x293C010 VA: 0x293C010
	|-List<ShadowUtility.Edge>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x293F438 Offset: 0x293F438 VA: 0x293F438
	|-List<GradientAlphaKey>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29426D8 Offset: 0x29426D8 VA: 0x29426D8
	|-List<GradientColorKey>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2945C6C Offset: 0x2945C6C VA: 0x2945C6C
	|-List<Matrix4x4>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29490D8 Offset: 0x29490D8 VA: 0x29490D8
	|-List<Playable>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x294C2C4 Offset: 0x294C2C4 VA: 0x294C2C4
	|-List<PlayableBinding>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x294F650 Offset: 0x294F650 VA: 0x294F650
	|-List<Quaternion>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x297913C Offset: 0x297913C VA: 0x297913C
	|-List<RaycastHit2D>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x297C558 Offset: 0x297C558 VA: 0x297C558
	|-List<ShaderTagId>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x297F644 Offset: 0x297F644 VA: 0x297F644
	|-List<GlyphRect>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x29828E4 Offset: 0x29828E4 VA: 0x29828E4
	|-List<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2985EB0 Offset: 0x2985EB0 VA: 0x2985EB0
	|-List<IntervalTreeNode>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2989444 Offset: 0x2989444 VA: 0x2989444
	|-List<IntervalTree.Entry<object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x298C9D8 Offset: 0x298C9D8 VA: 0x298C9D8
	|-List<TimeNotificationBehaviour.NotificationEntry>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x298FE90 Offset: 0x298FE90 VA: 0x298FE90
	|-List<UICharInfo>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x299307C Offset: 0x299307C VA: 0x299307C
	|-List<UILineInfo>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2632DBC Offset: 0x2632DBC VA: 0x2632DBC
	|-List<UIVertex>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x26363D8 Offset: 0x26363D8 VA: 0x26363D8
	|-List<UnitySynchronizationContext.WorkRequest>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2639804 Offset: 0x2639804 VA: 0x2639804
	|-List<Vector2>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x263C9C8 Offset: 0x263C9C8 VA: 0x263C9C8
	|-List<Vector3>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x263FC2C Offset: 0x263FC2C VA: 0x263FC2C
	|-List<Vector4>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2642F28 Offset: 0x2642F28 VA: 0x2642F28
	|-List<paragraph>.System.Collections.ICollection.CopyTo
	*/

	// RVA: -1 Offset: -1
	public void CopyTo(int index, T[] array, int arrayIndex, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E6208C Offset: 0x1E6208C VA: 0x1E6208C
	|-List<BidStackData>.CopyTo
	|
	|-RVA: 0x1E654D4 Offset: 0x1E654D4 VA: 0x1E654D4
	|-List<ButtonInfo>.CopyTo
	|
	|-RVA: 0x1E68764 Offset: 0x1E68764 VA: 0x1E68764
	|-List<CandleChartData.CandleValue>.CopyTo
	|
	|-RVA: 0x1E6BB9C Offset: 0x1E6BB9C VA: 0x1E6BB9C
	|-List<DoubleVector2>.CopyTo
	|
	|-RVA: 0x1E6ED54 Offset: 0x1E6ED54 VA: 0x1E6ED54
	|-List<DoubleVector3>.CopyTo
	|
	|-RVA: 0x29D4220 Offset: 0x29D4220 VA: 0x29D4220
	|-List<MixedSeriesGenericValue>.CopyTo
	|
	|-RVA: 0x29D7688 Offset: 0x29D7688 VA: 0x29D7688
	|-List<ChosenLeague.ClubValue>.CopyTo
	|
	|-RVA: 0x29DA768 Offset: 0x29DA768 VA: 0x29DA768
	|-List<CameraState.CustomBlendable>.CopyTo
	|
	|-RVA: 0x29DD844 Offset: 0x29DD844 VA: 0x29DD844
	|-List<CinemachineClearShot.Pair>.CopyTo
	|
	|-RVA: 0x29E08B8 Offset: 0x29E08B8 VA: 0x29E08B8
	|-List<CinemachineStateDrivenCamera.HashPair>.CopyTo
	|
	|-RVA: 0x29E3998 Offset: 0x29E3998 VA: 0x29E3998
	|-List<CupTeamsInfo>.CopyTo
	|
	|-RVA: 0x29E6D48 Offset: 0x29E6D48 VA: 0x29E6D48
	|-List<GifImageDesc>.CopyTo
	|
	|-RVA: 0x29EA124 Offset: 0x29EA124 VA: 0x29EA124
	|-List<LeagueWeekNumInfo>.CopyTo
	|
	|-RVA: 0x29ED34C Offset: 0x29ED34C VA: 0x29ED34C
	|-List<JsonPosition>.CopyTo
	|
	|-RVA: 0x29B7244 Offset: 0x29B7244 VA: 0x29B7244
	|-List<StructMultiKey<object, object>>.CopyTo
	|
	|-RVA: 0x29BA4D4 Offset: 0x29BA4D4 VA: 0x29BA4D4
	|-List<BIHNode>.CopyTo
	|
	|-RVA: 0x29BDA68 Offset: 0x29BDA68 VA: 0x29BDA68
	|-List<DFNode>.CopyTo
	|
	|-RVA: 0x29C0E68 Offset: 0x29C0E68 VA: 0x29C0E68
	|-List<HalfEdgeMesh.Face>.CopyTo
	|
	|-RVA: 0x29C4090 Offset: 0x29C4090 VA: 0x29C4090
	|-List<HalfEdgeMesh.HalfEdge>.CopyTo
	|
	|-RVA: 0x29C7624 Offset: 0x29C7624 VA: 0x29C7624
	|-List<HalfEdgeMesh.Vertex>.CopyTo
	|
	|-RVA: 0x29CAA70 Offset: 0x29CAA70 VA: 0x29CAA70
	|-List<StructuralConstraint>.CopyTo
	|
	|-RVA: 0x29CDC5C Offset: 0x29CDC5C VA: 0x29CDC5C
	|-List<PlayerConcernDebug.ClubConcernCount>.CopyTo
	|
	|-RVA: 0x29D0F70 Offset: 0x29D0F70 VA: 0x29D0F70
	|-List<SQLiteConnection.IndexedColumn>.CopyTo
	|
	|-RVA: 0x29F1740 Offset: 0x29F1740 VA: 0x29F1740
	|-List<bool>.CopyTo
	|
	|-RVA: 0x29F47EC Offset: 0x29F47EC VA: 0x29F47EC
	|-List<byte>.CopyTo
	|
	|-RVA: 0x29F787C Offset: 0x29F787C VA: 0x29F787C
	|-List<char>.CopyTo
	|
	|-RVA: 0x29FA95C Offset: 0x29FA95C VA: 0x29FA95C
	|-List<DictionaryEntry>.CopyTo
	|
	|-RVA: 0x29FDAA4 Offset: 0x29FDAA4 VA: 0x29FDAA4
	|-List<KeyValuePair<DateTime, object>>.CopyTo
	|
	|-RVA: 0x2A00BEC Offset: 0x2A00BEC VA: 0x2A00BEC
	|-List<KeyValuePair<short, object>>.CopyTo
	|
	|-RVA: 0x2A03CC8 Offset: 0x2A03CC8 VA: 0x2A03CC8
	|-List<KeyValuePair<int, byte>>.CopyTo
	|
	|-RVA: 0x2A06DA8 Offset: 0x2A06DA8 VA: 0x2A06DA8
	|-List<KeyValuePair<int, DateTime>>.CopyTo
	|
	|-RVA: 0x2A09E84 Offset: 0x2A09E84 VA: 0x2A09E84
	|-List<KeyValuePair<int, short>>.CopyTo
	|
	|-RVA: 0x29528AC Offset: 0x29528AC VA: 0x29528AC
	|-List<KeyValuePair<int, int>>.CopyTo
	|
	|-RVA: 0x295598C Offset: 0x295598C VA: 0x295598C
	|-List<KeyValuePair<int, object>>.CopyTo
	|
	|-RVA: 0x2958A68 Offset: 0x2958A68 VA: 0x2958A68
	|-List<KeyValuePair<int, float>>.CopyTo
	|
	|-RVA: 0x295BB48 Offset: 0x295BB48 VA: 0x295BB48
	|-List<KeyValuePair<object, object>>.CopyTo
	|
	|-RVA: 0x295EC90 Offset: 0x295EC90 VA: 0x295EC90
	|-List<KeyValuePair<object, float>>.CopyTo
	|
	|-RVA: 0x2961D6C Offset: 0x2961D6C VA: 0x2961D6C
	|-List<KeyValuePair<float, int>>.CopyTo
	|
	|-RVA: 0x2964DE0 Offset: 0x2964DE0 VA: 0x2964DE0
	|-List<DateTime>.CopyTo
	|
	|-RVA: 0x2967EC0 Offset: 0x2967EC0 VA: 0x2967EC0
	|-List<DateTimeOffset>.CopyTo
	|
	|-RVA: 0x296B008 Offset: 0x296B008 VA: 0x296B008
	|-List<Decimal>.CopyTo
	|
	|-RVA: 0x2AACE5C Offset: 0x2AACE5C VA: 0x2AACE5C
	|-List<double>.CopyTo
	|
	|-RVA: 0x2AAFF4C Offset: 0x2AAFF4C VA: 0x2AAFF4C
	|-List<ZipGenericExtraField>.CopyTo
	|
	|-RVA: 0x2AB3028 Offset: 0x2AB3028 VA: 0x2AB3028
	|-List<short>.CopyTo
	|
	|-RVA: 0x2AB609C Offset: 0x2AB609C VA: 0x2AB609C
	|-List<int>.CopyTo
	|
	|-RVA: 0x2AB9110 Offset: 0x2AB9110 VA: 0x2AB9110
	|-List<Int32Enum>.CopyTo
	|
	|-RVA: 0x2ABC184 Offset: 0x2ABC184 VA: 0x2ABC184
	|-List<long>.CopyTo
	|
	|-RVA: 0x2ABF1F8 Offset: 0x2ABF1F8 VA: 0x2ABF1F8
	|-List<IntPtr>.CopyTo
	|
	|-RVA: 0x2AC22D8 Offset: 0x2AC22D8 VA: 0x2AC22D8
	|-List<InterpretedFrameInfo>.CopyTo
	|
	|-RVA: 0x2AC5344 Offset: 0x2AC5344 VA: 0x2AC5344
	|-List<object>.CopyTo
	|-List<string>.CopyTo
	|
	|-RVA: 0x2A4D88C Offset: 0x2A4D88C VA: 0x2A4D88C
	|-List<sbyte>.CopyTo
	|
	|-RVA: 0x2A50938 Offset: 0x2A50938 VA: 0x2A50938
	|-List<float>.CopyTo
	|
	|-RVA: 0x2A539BC Offset: 0x2A539BC VA: 0x2A539BC
	|-List<TimeSpan>.CopyTo
	|
	|-RVA: 0x2A56A30 Offset: 0x2A56A30 VA: 0x2A56A30
	|-List<ushort>.CopyTo
	|
	|-RVA: 0x2A59AA4 Offset: 0x2A59AA4 VA: 0x2A59AA4
	|-List<uint>.CopyTo
	|
	|-RVA: 0x2A5CB18 Offset: 0x2A5CB18 VA: 0x2A5CB18
	|-List<ulong>.CopyTo
	|
	|-RVA: 0x2A5FBF8 Offset: 0x2A5FBF8 VA: 0x2A5FBF8
	|-List<ValueTuple<int, object>>.CopyTo
	|
	|-RVA: 0x2A62E88 Offset: 0x2A62E88 VA: 0x2A62E88
	|-List<ValueTuple<object, ValueTuple<object, int>>>.CopyTo
	|
	|-RVA: 0x2A662D4 Offset: 0x2A662D4 VA: 0x2A662D4
	|-List<RangePositionInfo>.CopyTo
	|
	|-RVA: 0x28C3CBC Offset: 0x28C3CBC VA: 0x28C3CBC
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.CopyTo
	|
	|-RVA: 0x28C6F4C Offset: 0x28C6F4C VA: 0x28C6F4C
	|-List<TexturePacker.SpriteData>.CopyTo
	|
	|-RVA: 0x28CA530 Offset: 0x28CA530 VA: 0x28CA530
	|-List<Settings.NotificationProfile>.CopyTo
	|
	|-RVA: 0x28CD9C0 Offset: 0x28CD9C0 VA: 0x28CD9C0
	|-List<AnimatorClipInfo>.CopyTo
	|
	|-RVA: 0x28D0AA0 Offset: 0x28D0AA0 VA: 0x28D0AA0
	|-List<BeforeRenderHelper.OrderBlock>.CopyTo
	|
	|-RVA: 0x28D3B80 Offset: 0x28D3B80 VA: 0x28D3B80
	|-List<Color32>.CopyTo
	|
	|-RVA: 0x28D6CE4 Offset: 0x28D6CE4 VA: 0x28D6CE4
	|-List<Color>.CopyTo
	|
	|-RVA: 0x28DA000 Offset: 0x28DA000 VA: 0x28DA000
	|-List<RaycastResult>.CopyTo
	|
	|-RVA: 0x28DD50C Offset: 0x28DD50C VA: 0x28DD50C
	|-List<RenderGraphMutableResource>.CopyTo
	|
	|-RVA: 0x2935964 Offset: 0x2935964 VA: 0x2935964
	|-List<RenderGraphResource>.CopyTo
	|
	|-RVA: 0x2938B8C Offset: 0x2938B8C VA: 0x2938B8C
	|-List<ContourVertex>.CopyTo
	|
	|-RVA: 0x293C124 Offset: 0x293C124 VA: 0x293C124
	|-List<ShadowUtility.Edge>.CopyTo
	|
	|-RVA: 0x293F54C Offset: 0x293F54C VA: 0x293F54C
	|-List<GradientAlphaKey>.CopyTo
	|
	|-RVA: 0x29427EC Offset: 0x29427EC VA: 0x29427EC
	|-List<GradientColorKey>.CopyTo
	|
	|-RVA: 0x2945D80 Offset: 0x2945D80 VA: 0x2945D80
	|-List<Matrix4x4>.CopyTo
	|
	|-RVA: 0x29491EC Offset: 0x29491EC VA: 0x29491EC
	|-List<Playable>.CopyTo
	|
	|-RVA: 0x294C3D8 Offset: 0x294C3D8 VA: 0x294C3D8
	|-List<PlayableBinding>.CopyTo
	|
	|-RVA: 0x294F764 Offset: 0x294F764 VA: 0x294F764
	|-List<Quaternion>.CopyTo
	|
	|-RVA: 0x2979250 Offset: 0x2979250 VA: 0x2979250
	|-List<RaycastHit2D>.CopyTo
	|
	|-RVA: 0x297C66C Offset: 0x297C66C VA: 0x297C66C
	|-List<ShaderTagId>.CopyTo
	|
	|-RVA: 0x297F758 Offset: 0x297F758 VA: 0x297F758
	|-List<GlyphRect>.CopyTo
	|
	|-RVA: 0x29829F8 Offset: 0x29829F8 VA: 0x29829F8
	|-List<AnimationOutputWeightProcessor.WeightInfo>.CopyTo
	|
	|-RVA: 0x2985FC4 Offset: 0x2985FC4 VA: 0x2985FC4
	|-List<IntervalTreeNode>.CopyTo
	|
	|-RVA: 0x2989558 Offset: 0x2989558 VA: 0x2989558
	|-List<IntervalTree.Entry<object>>.CopyTo
	|
	|-RVA: 0x298CAEC Offset: 0x298CAEC VA: 0x298CAEC
	|-List<TimeNotificationBehaviour.NotificationEntry>.CopyTo
	|
	|-RVA: 0x298FFA4 Offset: 0x298FFA4 VA: 0x298FFA4
	|-List<UICharInfo>.CopyTo
	|
	|-RVA: 0x2993190 Offset: 0x2993190 VA: 0x2993190
	|-List<UILineInfo>.CopyTo
	|
	|-RVA: 0x2632ED0 Offset: 0x2632ED0 VA: 0x2632ED0
	|-List<UIVertex>.CopyTo
	|
	|-RVA: 0x26364EC Offset: 0x26364EC VA: 0x26364EC
	|-List<UnitySynchronizationContext.WorkRequest>.CopyTo
	|
	|-RVA: 0x2639918 Offset: 0x2639918 VA: 0x2639918
	|-List<Vector2>.CopyTo
	|
	|-RVA: 0x263CADC Offset: 0x263CADC VA: 0x263CADC
	|-List<Vector3>.CopyTo
	|
	|-RVA: 0x263FD40 Offset: 0x263FD40 VA: 0x263FD40
	|-List<Vector4>.CopyTo
	|
	|-RVA: 0x264303C Offset: 0x264303C VA: 0x264303C
	|-List<paragraph>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public void CopyTo(T[] array, int arrayIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E620FC Offset: 0x1E620FC VA: 0x1E620FC
	|-List<BidStackData>.CopyTo
	|
	|-RVA: 0x1E65544 Offset: 0x1E65544 VA: 0x1E65544
	|-List<ButtonInfo>.CopyTo
	|
	|-RVA: 0x1E687D4 Offset: 0x1E687D4 VA: 0x1E687D4
	|-List<CandleChartData.CandleValue>.CopyTo
	|
	|-RVA: 0x1E6BC0C Offset: 0x1E6BC0C VA: 0x1E6BC0C
	|-List<DoubleVector2>.CopyTo
	|
	|-RVA: 0x1E6EDC4 Offset: 0x1E6EDC4 VA: 0x1E6EDC4
	|-List<DoubleVector3>.CopyTo
	|
	|-RVA: 0x29D4290 Offset: 0x29D4290 VA: 0x29D4290
	|-List<MixedSeriesGenericValue>.CopyTo
	|
	|-RVA: 0x29D76F8 Offset: 0x29D76F8 VA: 0x29D76F8
	|-List<ChosenLeague.ClubValue>.CopyTo
	|
	|-RVA: 0x29DA7D8 Offset: 0x29DA7D8 VA: 0x29DA7D8
	|-List<CameraState.CustomBlendable>.CopyTo
	|
	|-RVA: 0x29DD8B4 Offset: 0x29DD8B4 VA: 0x29DD8B4
	|-List<CinemachineClearShot.Pair>.CopyTo
	|
	|-RVA: 0x29E0928 Offset: 0x29E0928 VA: 0x29E0928
	|-List<CinemachineStateDrivenCamera.HashPair>.CopyTo
	|
	|-RVA: 0x29E3A08 Offset: 0x29E3A08 VA: 0x29E3A08
	|-List<CupTeamsInfo>.CopyTo
	|
	|-RVA: 0x29E6DB8 Offset: 0x29E6DB8 VA: 0x29E6DB8
	|-List<GifImageDesc>.CopyTo
	|
	|-RVA: 0x29EA194 Offset: 0x29EA194 VA: 0x29EA194
	|-List<LeagueWeekNumInfo>.CopyTo
	|
	|-RVA: 0x29ED3BC Offset: 0x29ED3BC VA: 0x29ED3BC
	|-List<JsonPosition>.CopyTo
	|
	|-RVA: 0x29B72B4 Offset: 0x29B72B4 VA: 0x29B72B4
	|-List<StructMultiKey<object, object>>.CopyTo
	|
	|-RVA: 0x29BA544 Offset: 0x29BA544 VA: 0x29BA544
	|-List<BIHNode>.CopyTo
	|
	|-RVA: 0x29BDAD8 Offset: 0x29BDAD8 VA: 0x29BDAD8
	|-List<DFNode>.CopyTo
	|
	|-RVA: 0x29C0ED8 Offset: 0x29C0ED8 VA: 0x29C0ED8
	|-List<HalfEdgeMesh.Face>.CopyTo
	|
	|-RVA: 0x29C4100 Offset: 0x29C4100 VA: 0x29C4100
	|-List<HalfEdgeMesh.HalfEdge>.CopyTo
	|
	|-RVA: 0x29C7694 Offset: 0x29C7694 VA: 0x29C7694
	|-List<HalfEdgeMesh.Vertex>.CopyTo
	|
	|-RVA: 0x29CAAE0 Offset: 0x29CAAE0 VA: 0x29CAAE0
	|-List<StructuralConstraint>.CopyTo
	|
	|-RVA: 0x29CDCCC Offset: 0x29CDCCC VA: 0x29CDCCC
	|-List<PlayerConcernDebug.ClubConcernCount>.CopyTo
	|
	|-RVA: 0x2AC53B4 Offset: 0x2AC53B4 VA: 0x2AC53B4
	|-List<RatingBanding>.CopyTo
	|-List<Attribute>.CopyTo
	|-List<object>.CopyTo
	|
	|-RVA: 0x29D0FE0 Offset: 0x29D0FE0 VA: 0x29D0FE0
	|-List<SQLiteConnection.IndexedColumn>.CopyTo
	|
	|-RVA: 0x29F17B0 Offset: 0x29F17B0 VA: 0x29F17B0
	|-List<bool>.CopyTo
	|
	|-RVA: 0x29F485C Offset: 0x29F485C VA: 0x29F485C
	|-List<byte>.CopyTo
	|
	|-RVA: 0x29F78EC Offset: 0x29F78EC VA: 0x29F78EC
	|-List<char>.CopyTo
	|
	|-RVA: 0x29FA9CC Offset: 0x29FA9CC VA: 0x29FA9CC
	|-List<DictionaryEntry>.CopyTo
	|
	|-RVA: 0x29FDB14 Offset: 0x29FDB14 VA: 0x29FDB14
	|-List<KeyValuePair<DateTime, object>>.CopyTo
	|
	|-RVA: 0x2A00C5C Offset: 0x2A00C5C VA: 0x2A00C5C
	|-List<KeyValuePair<short, object>>.CopyTo
	|
	|-RVA: 0x2A03D38 Offset: 0x2A03D38 VA: 0x2A03D38
	|-List<KeyValuePair<int, byte>>.CopyTo
	|
	|-RVA: 0x2A06E18 Offset: 0x2A06E18 VA: 0x2A06E18
	|-List<KeyValuePair<int, DateTime>>.CopyTo
	|
	|-RVA: 0x2A09EF4 Offset: 0x2A09EF4 VA: 0x2A09EF4
	|-List<KeyValuePair<int, short>>.CopyTo
	|
	|-RVA: 0x295291C Offset: 0x295291C VA: 0x295291C
	|-List<KeyValuePair<int, int>>.CopyTo
	|
	|-RVA: 0x29559FC Offset: 0x29559FC VA: 0x29559FC
	|-List<KeyValuePair<int, object>>.CopyTo
	|
	|-RVA: 0x2958AD8 Offset: 0x2958AD8 VA: 0x2958AD8
	|-List<KeyValuePair<int, float>>.CopyTo
	|
	|-RVA: 0x295BBB8 Offset: 0x295BBB8 VA: 0x295BBB8
	|-List<KeyValuePair<object, object>>.CopyTo
	|
	|-RVA: 0x295ED00 Offset: 0x295ED00 VA: 0x295ED00
	|-List<KeyValuePair<object, float>>.CopyTo
	|
	|-RVA: 0x2961DDC Offset: 0x2961DDC VA: 0x2961DDC
	|-List<KeyValuePair<float, int>>.CopyTo
	|
	|-RVA: 0x2964E50 Offset: 0x2964E50 VA: 0x2964E50
	|-List<DateTime>.CopyTo
	|
	|-RVA: 0x2967F30 Offset: 0x2967F30 VA: 0x2967F30
	|-List<DateTimeOffset>.CopyTo
	|
	|-RVA: 0x296B078 Offset: 0x296B078 VA: 0x296B078
	|-List<Decimal>.CopyTo
	|
	|-RVA: 0x2AACECC Offset: 0x2AACECC VA: 0x2AACECC
	|-List<double>.CopyTo
	|
	|-RVA: 0x2AAFFBC Offset: 0x2AAFFBC VA: 0x2AAFFBC
	|-List<ZipGenericExtraField>.CopyTo
	|
	|-RVA: 0x2AB3098 Offset: 0x2AB3098 VA: 0x2AB3098
	|-List<short>.CopyTo
	|
	|-RVA: 0x2AB610C Offset: 0x2AB610C VA: 0x2AB610C
	|-List<int>.CopyTo
	|
	|-RVA: 0x2AB9180 Offset: 0x2AB9180 VA: 0x2AB9180
	|-List<Int32Enum>.CopyTo
	|
	|-RVA: 0x2ABC1F4 Offset: 0x2ABC1F4 VA: 0x2ABC1F4
	|-List<long>.CopyTo
	|
	|-RVA: 0x2ABF268 Offset: 0x2ABF268 VA: 0x2ABF268
	|-List<IntPtr>.CopyTo
	|
	|-RVA: 0x2AC2348 Offset: 0x2AC2348 VA: 0x2AC2348
	|-List<InterpretedFrameInfo>.CopyTo
	|
	|-RVA: 0x2A4D8FC Offset: 0x2A4D8FC VA: 0x2A4D8FC
	|-List<sbyte>.CopyTo
	|
	|-RVA: 0x2A509A8 Offset: 0x2A509A8 VA: 0x2A509A8
	|-List<float>.CopyTo
	|
	|-RVA: 0x2A53A2C Offset: 0x2A53A2C VA: 0x2A53A2C
	|-List<TimeSpan>.CopyTo
	|
	|-RVA: 0x2A56AA0 Offset: 0x2A56AA0 VA: 0x2A56AA0
	|-List<ushort>.CopyTo
	|
	|-RVA: 0x2A59B14 Offset: 0x2A59B14 VA: 0x2A59B14
	|-List<uint>.CopyTo
	|
	|-RVA: 0x2A5CB88 Offset: 0x2A5CB88 VA: 0x2A5CB88
	|-List<ulong>.CopyTo
	|
	|-RVA: 0x2A5FC68 Offset: 0x2A5FC68 VA: 0x2A5FC68
	|-List<ValueTuple<int, object>>.CopyTo
	|
	|-RVA: 0x2A62EF8 Offset: 0x2A62EF8 VA: 0x2A62EF8
	|-List<ValueTuple<object, ValueTuple<object, int>>>.CopyTo
	|
	|-RVA: 0x2A66344 Offset: 0x2A66344 VA: 0x2A66344
	|-List<RangePositionInfo>.CopyTo
	|
	|-RVA: 0x28C3D2C Offset: 0x28C3D2C VA: 0x28C3D2C
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.CopyTo
	|
	|-RVA: 0x28C6FBC Offset: 0x28C6FBC VA: 0x28C6FBC
	|-List<TexturePacker.SpriteData>.CopyTo
	|
	|-RVA: 0x28CA5A0 Offset: 0x28CA5A0 VA: 0x28CA5A0
	|-List<Settings.NotificationProfile>.CopyTo
	|
	|-RVA: 0x28CDA30 Offset: 0x28CDA30 VA: 0x28CDA30
	|-List<AnimatorClipInfo>.CopyTo
	|
	|-RVA: 0x28D0B10 Offset: 0x28D0B10 VA: 0x28D0B10
	|-List<BeforeRenderHelper.OrderBlock>.CopyTo
	|
	|-RVA: 0x28D3BF0 Offset: 0x28D3BF0 VA: 0x28D3BF0
	|-List<Color32>.CopyTo
	|
	|-RVA: 0x28D6D54 Offset: 0x28D6D54 VA: 0x28D6D54
	|-List<Color>.CopyTo
	|
	|-RVA: 0x28DA070 Offset: 0x28DA070 VA: 0x28DA070
	|-List<RaycastResult>.CopyTo
	|
	|-RVA: 0x28DD57C Offset: 0x28DD57C VA: 0x28DD57C
	|-List<RenderGraphMutableResource>.CopyTo
	|
	|-RVA: 0x29359D4 Offset: 0x29359D4 VA: 0x29359D4
	|-List<RenderGraphResource>.CopyTo
	|
	|-RVA: 0x2938BFC Offset: 0x2938BFC VA: 0x2938BFC
	|-List<ContourVertex>.CopyTo
	|
	|-RVA: 0x293C194 Offset: 0x293C194 VA: 0x293C194
	|-List<ShadowUtility.Edge>.CopyTo
	|
	|-RVA: 0x293F5BC Offset: 0x293F5BC VA: 0x293F5BC
	|-List<GradientAlphaKey>.CopyTo
	|
	|-RVA: 0x294285C Offset: 0x294285C VA: 0x294285C
	|-List<GradientColorKey>.CopyTo
	|
	|-RVA: 0x2945DF0 Offset: 0x2945DF0 VA: 0x2945DF0
	|-List<Matrix4x4>.CopyTo
	|
	|-RVA: 0x294925C Offset: 0x294925C VA: 0x294925C
	|-List<Playable>.CopyTo
	|
	|-RVA: 0x294C448 Offset: 0x294C448 VA: 0x294C448
	|-List<PlayableBinding>.CopyTo
	|
	|-RVA: 0x294F7D4 Offset: 0x294F7D4 VA: 0x294F7D4
	|-List<Quaternion>.CopyTo
	|
	|-RVA: 0x29792C0 Offset: 0x29792C0 VA: 0x29792C0
	|-List<RaycastHit2D>.CopyTo
	|
	|-RVA: 0x297C6DC Offset: 0x297C6DC VA: 0x297C6DC
	|-List<ShaderTagId>.CopyTo
	|
	|-RVA: 0x297F7C8 Offset: 0x297F7C8 VA: 0x297F7C8
	|-List<GlyphRect>.CopyTo
	|
	|-RVA: 0x2982A68 Offset: 0x2982A68 VA: 0x2982A68
	|-List<AnimationOutputWeightProcessor.WeightInfo>.CopyTo
	|
	|-RVA: 0x2986034 Offset: 0x2986034 VA: 0x2986034
	|-List<IntervalTreeNode>.CopyTo
	|
	|-RVA: 0x29895C8 Offset: 0x29895C8 VA: 0x29895C8
	|-List<IntervalTree.Entry<object>>.CopyTo
	|
	|-RVA: 0x298CB5C Offset: 0x298CB5C VA: 0x298CB5C
	|-List<TimeNotificationBehaviour.NotificationEntry>.CopyTo
	|
	|-RVA: 0x2990014 Offset: 0x2990014 VA: 0x2990014
	|-List<UICharInfo>.CopyTo
	|
	|-RVA: 0x2993200 Offset: 0x2993200 VA: 0x2993200
	|-List<UILineInfo>.CopyTo
	|
	|-RVA: 0x2632F40 Offset: 0x2632F40 VA: 0x2632F40
	|-List<UIVertex>.CopyTo
	|
	|-RVA: 0x263655C Offset: 0x263655C VA: 0x263655C
	|-List<UnitySynchronizationContext.WorkRequest>.CopyTo
	|
	|-RVA: 0x2639988 Offset: 0x2639988 VA: 0x2639988
	|-List<Vector2>.CopyTo
	|
	|-RVA: 0x263CB4C Offset: 0x263CB4C VA: 0x263CB4C
	|-List<Vector3>.CopyTo
	|
	|-RVA: 0x263FDB0 Offset: 0x263FDB0 VA: 0x263FDB0
	|-List<Vector4>.CopyTo
	|
	|-RVA: 0x26430AC Offset: 0x26430AC VA: 0x26430AC
	|-List<paragraph>.CopyTo
	*/

	// RVA: -1 Offset: -1
	private void EnsureCapacity(int min) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E6211C Offset: 0x1E6211C VA: 0x1E6211C
	|-List<BidStackData>.EnsureCapacity
	|
	|-RVA: 0x1E65564 Offset: 0x1E65564 VA: 0x1E65564
	|-List<ButtonInfo>.EnsureCapacity
	|
	|-RVA: 0x1E687F4 Offset: 0x1E687F4 VA: 0x1E687F4
	|-List<CandleChartData.CandleValue>.EnsureCapacity
	|
	|-RVA: 0x1E6BC2C Offset: 0x1E6BC2C VA: 0x1E6BC2C
	|-List<DoubleVector2>.EnsureCapacity
	|
	|-RVA: 0x1E6EDE4 Offset: 0x1E6EDE4 VA: 0x1E6EDE4
	|-List<DoubleVector3>.EnsureCapacity
	|
	|-RVA: 0x29D42B0 Offset: 0x29D42B0 VA: 0x29D42B0
	|-List<MixedSeriesGenericValue>.EnsureCapacity
	|
	|-RVA: 0x29D7718 Offset: 0x29D7718 VA: 0x29D7718
	|-List<ChosenLeague.ClubValue>.EnsureCapacity
	|
	|-RVA: 0x29DA7F8 Offset: 0x29DA7F8 VA: 0x29DA7F8
	|-List<CameraState.CustomBlendable>.EnsureCapacity
	|
	|-RVA: 0x29DD8D4 Offset: 0x29DD8D4 VA: 0x29DD8D4
	|-List<CinemachineClearShot.Pair>.EnsureCapacity
	|
	|-RVA: 0x29E0948 Offset: 0x29E0948 VA: 0x29E0948
	|-List<CinemachineStateDrivenCamera.HashPair>.EnsureCapacity
	|
	|-RVA: 0x29E3A28 Offset: 0x29E3A28 VA: 0x29E3A28
	|-List<CupTeamsInfo>.EnsureCapacity
	|
	|-RVA: 0x29E6DD8 Offset: 0x29E6DD8 VA: 0x29E6DD8
	|-List<GifImageDesc>.EnsureCapacity
	|
	|-RVA: 0x29EA1B4 Offset: 0x29EA1B4 VA: 0x29EA1B4
	|-List<LeagueWeekNumInfo>.EnsureCapacity
	|
	|-RVA: 0x29ED3DC Offset: 0x29ED3DC VA: 0x29ED3DC
	|-List<JsonPosition>.EnsureCapacity
	|
	|-RVA: 0x29B72D4 Offset: 0x29B72D4 VA: 0x29B72D4
	|-List<StructMultiKey<object, object>>.EnsureCapacity
	|
	|-RVA: 0x29BA564 Offset: 0x29BA564 VA: 0x29BA564
	|-List<BIHNode>.EnsureCapacity
	|
	|-RVA: 0x29BDAF8 Offset: 0x29BDAF8 VA: 0x29BDAF8
	|-List<DFNode>.EnsureCapacity
	|
	|-RVA: 0x29C0EF8 Offset: 0x29C0EF8 VA: 0x29C0EF8
	|-List<HalfEdgeMesh.Face>.EnsureCapacity
	|
	|-RVA: 0x29C4120 Offset: 0x29C4120 VA: 0x29C4120
	|-List<HalfEdgeMesh.HalfEdge>.EnsureCapacity
	|
	|-RVA: 0x29C76B4 Offset: 0x29C76B4 VA: 0x29C76B4
	|-List<HalfEdgeMesh.Vertex>.EnsureCapacity
	|
	|-RVA: 0x29CAB00 Offset: 0x29CAB00 VA: 0x29CAB00
	|-List<StructuralConstraint>.EnsureCapacity
	|
	|-RVA: 0x29CDCEC Offset: 0x29CDCEC VA: 0x29CDCEC
	|-List<PlayerConcernDebug.ClubConcernCount>.EnsureCapacity
	|
	|-RVA: 0x29D1000 Offset: 0x29D1000 VA: 0x29D1000
	|-List<SQLiteConnection.IndexedColumn>.EnsureCapacity
	|
	|-RVA: 0x29F17D0 Offset: 0x29F17D0 VA: 0x29F17D0
	|-List<bool>.EnsureCapacity
	|
	|-RVA: 0x29F487C Offset: 0x29F487C VA: 0x29F487C
	|-List<byte>.EnsureCapacity
	|
	|-RVA: 0x29F790C Offset: 0x29F790C VA: 0x29F790C
	|-List<char>.EnsureCapacity
	|
	|-RVA: 0x29FA9EC Offset: 0x29FA9EC VA: 0x29FA9EC
	|-List<DictionaryEntry>.EnsureCapacity
	|
	|-RVA: 0x29FDB34 Offset: 0x29FDB34 VA: 0x29FDB34
	|-List<KeyValuePair<DateTime, object>>.EnsureCapacity
	|
	|-RVA: 0x2A00C7C Offset: 0x2A00C7C VA: 0x2A00C7C
	|-List<KeyValuePair<short, object>>.EnsureCapacity
	|
	|-RVA: 0x2A03D58 Offset: 0x2A03D58 VA: 0x2A03D58
	|-List<KeyValuePair<int, byte>>.EnsureCapacity
	|
	|-RVA: 0x2A06E38 Offset: 0x2A06E38 VA: 0x2A06E38
	|-List<KeyValuePair<int, DateTime>>.EnsureCapacity
	|
	|-RVA: 0x2A09F14 Offset: 0x2A09F14 VA: 0x2A09F14
	|-List<KeyValuePair<int, short>>.EnsureCapacity
	|
	|-RVA: 0x295293C Offset: 0x295293C VA: 0x295293C
	|-List<KeyValuePair<int, int>>.EnsureCapacity
	|
	|-RVA: 0x2955A1C Offset: 0x2955A1C VA: 0x2955A1C
	|-List<KeyValuePair<int, object>>.EnsureCapacity
	|
	|-RVA: 0x2958AF8 Offset: 0x2958AF8 VA: 0x2958AF8
	|-List<KeyValuePair<int, float>>.EnsureCapacity
	|
	|-RVA: 0x295BBD8 Offset: 0x295BBD8 VA: 0x295BBD8
	|-List<KeyValuePair<object, object>>.EnsureCapacity
	|
	|-RVA: 0x295ED20 Offset: 0x295ED20 VA: 0x295ED20
	|-List<KeyValuePair<object, float>>.EnsureCapacity
	|
	|-RVA: 0x2961DFC Offset: 0x2961DFC VA: 0x2961DFC
	|-List<KeyValuePair<float, int>>.EnsureCapacity
	|
	|-RVA: 0x2964E70 Offset: 0x2964E70 VA: 0x2964E70
	|-List<DateTime>.EnsureCapacity
	|
	|-RVA: 0x2967F50 Offset: 0x2967F50 VA: 0x2967F50
	|-List<DateTimeOffset>.EnsureCapacity
	|
	|-RVA: 0x296B098 Offset: 0x296B098 VA: 0x296B098
	|-List<Decimal>.EnsureCapacity
	|
	|-RVA: 0x2AACEEC Offset: 0x2AACEEC VA: 0x2AACEEC
	|-List<double>.EnsureCapacity
	|
	|-RVA: 0x2AAFFDC Offset: 0x2AAFFDC VA: 0x2AAFFDC
	|-List<ZipGenericExtraField>.EnsureCapacity
	|
	|-RVA: 0x2AB30B8 Offset: 0x2AB30B8 VA: 0x2AB30B8
	|-List<short>.EnsureCapacity
	|
	|-RVA: 0x2AB612C Offset: 0x2AB612C VA: 0x2AB612C
	|-List<int>.EnsureCapacity
	|
	|-RVA: 0x2AB91A0 Offset: 0x2AB91A0 VA: 0x2AB91A0
	|-List<Int32Enum>.EnsureCapacity
	|
	|-RVA: 0x2ABC214 Offset: 0x2ABC214 VA: 0x2ABC214
	|-List<long>.EnsureCapacity
	|
	|-RVA: 0x2ABF288 Offset: 0x2ABF288 VA: 0x2ABF288
	|-List<IntPtr>.EnsureCapacity
	|
	|-RVA: 0x2AC2368 Offset: 0x2AC2368 VA: 0x2AC2368
	|-List<InterpretedFrameInfo>.EnsureCapacity
	|
	|-RVA: 0x2AC53D4 Offset: 0x2AC53D4 VA: 0x2AC53D4
	|-List<object>.EnsureCapacity
	|
	|-RVA: 0x2A4D91C Offset: 0x2A4D91C VA: 0x2A4D91C
	|-List<sbyte>.EnsureCapacity
	|
	|-RVA: 0x2A509C8 Offset: 0x2A509C8 VA: 0x2A509C8
	|-List<float>.EnsureCapacity
	|
	|-RVA: 0x2A53A4C Offset: 0x2A53A4C VA: 0x2A53A4C
	|-List<TimeSpan>.EnsureCapacity
	|
	|-RVA: 0x2A56AC0 Offset: 0x2A56AC0 VA: 0x2A56AC0
	|-List<ushort>.EnsureCapacity
	|
	|-RVA: 0x2A59B34 Offset: 0x2A59B34 VA: 0x2A59B34
	|-List<uint>.EnsureCapacity
	|
	|-RVA: 0x2A5CBA8 Offset: 0x2A5CBA8 VA: 0x2A5CBA8
	|-List<ulong>.EnsureCapacity
	|
	|-RVA: 0x2A5FC88 Offset: 0x2A5FC88 VA: 0x2A5FC88
	|-List<ValueTuple<int, object>>.EnsureCapacity
	|
	|-RVA: 0x2A62F18 Offset: 0x2A62F18 VA: 0x2A62F18
	|-List<ValueTuple<object, ValueTuple<object, int>>>.EnsureCapacity
	|
	|-RVA: 0x2A66364 Offset: 0x2A66364 VA: 0x2A66364
	|-List<RangePositionInfo>.EnsureCapacity
	|
	|-RVA: 0x28C3D4C Offset: 0x28C3D4C VA: 0x28C3D4C
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.EnsureCapacity
	|
	|-RVA: 0x28C6FDC Offset: 0x28C6FDC VA: 0x28C6FDC
	|-List<TexturePacker.SpriteData>.EnsureCapacity
	|
	|-RVA: 0x28CA5C0 Offset: 0x28CA5C0 VA: 0x28CA5C0
	|-List<Settings.NotificationProfile>.EnsureCapacity
	|
	|-RVA: 0x28CDA50 Offset: 0x28CDA50 VA: 0x28CDA50
	|-List<AnimatorClipInfo>.EnsureCapacity
	|
	|-RVA: 0x28D0B30 Offset: 0x28D0B30 VA: 0x28D0B30
	|-List<BeforeRenderHelper.OrderBlock>.EnsureCapacity
	|
	|-RVA: 0x28D3C10 Offset: 0x28D3C10 VA: 0x28D3C10
	|-List<Color32>.EnsureCapacity
	|
	|-RVA: 0x28D6D74 Offset: 0x28D6D74 VA: 0x28D6D74
	|-List<Color>.EnsureCapacity
	|
	|-RVA: 0x28DA090 Offset: 0x28DA090 VA: 0x28DA090
	|-List<RaycastResult>.EnsureCapacity
	|
	|-RVA: 0x28DD59C Offset: 0x28DD59C VA: 0x28DD59C
	|-List<RenderGraphMutableResource>.EnsureCapacity
	|
	|-RVA: 0x29359F4 Offset: 0x29359F4 VA: 0x29359F4
	|-List<RenderGraphResource>.EnsureCapacity
	|
	|-RVA: 0x2938C1C Offset: 0x2938C1C VA: 0x2938C1C
	|-List<ContourVertex>.EnsureCapacity
	|
	|-RVA: 0x293C1B4 Offset: 0x293C1B4 VA: 0x293C1B4
	|-List<ShadowUtility.Edge>.EnsureCapacity
	|
	|-RVA: 0x293F5DC Offset: 0x293F5DC VA: 0x293F5DC
	|-List<GradientAlphaKey>.EnsureCapacity
	|
	|-RVA: 0x294287C Offset: 0x294287C VA: 0x294287C
	|-List<GradientColorKey>.EnsureCapacity
	|
	|-RVA: 0x2945E10 Offset: 0x2945E10 VA: 0x2945E10
	|-List<Matrix4x4>.EnsureCapacity
	|
	|-RVA: 0x294927C Offset: 0x294927C VA: 0x294927C
	|-List<Playable>.EnsureCapacity
	|
	|-RVA: 0x294C468 Offset: 0x294C468 VA: 0x294C468
	|-List<PlayableBinding>.EnsureCapacity
	|
	|-RVA: 0x294F7F4 Offset: 0x294F7F4 VA: 0x294F7F4
	|-List<Quaternion>.EnsureCapacity
	|
	|-RVA: 0x29792E0 Offset: 0x29792E0 VA: 0x29792E0
	|-List<RaycastHit2D>.EnsureCapacity
	|
	|-RVA: 0x297C6FC Offset: 0x297C6FC VA: 0x297C6FC
	|-List<ShaderTagId>.EnsureCapacity
	|
	|-RVA: 0x297F7E8 Offset: 0x297F7E8 VA: 0x297F7E8
	|-List<GlyphRect>.EnsureCapacity
	|
	|-RVA: 0x2982A88 Offset: 0x2982A88 VA: 0x2982A88
	|-List<AnimationOutputWeightProcessor.WeightInfo>.EnsureCapacity
	|
	|-RVA: 0x2986054 Offset: 0x2986054 VA: 0x2986054
	|-List<IntervalTreeNode>.EnsureCapacity
	|
	|-RVA: 0x29895E8 Offset: 0x29895E8 VA: 0x29895E8
	|-List<IntervalTree.Entry<object>>.EnsureCapacity
	|
	|-RVA: 0x298CB7C Offset: 0x298CB7C VA: 0x298CB7C
	|-List<TimeNotificationBehaviour.NotificationEntry>.EnsureCapacity
	|
	|-RVA: 0x2990034 Offset: 0x2990034 VA: 0x2990034
	|-List<UICharInfo>.EnsureCapacity
	|
	|-RVA: 0x2993220 Offset: 0x2993220 VA: 0x2993220
	|-List<UILineInfo>.EnsureCapacity
	|
	|-RVA: 0x2632F60 Offset: 0x2632F60 VA: 0x2632F60
	|-List<UIVertex>.EnsureCapacity
	|
	|-RVA: 0x263657C Offset: 0x263657C VA: 0x263657C
	|-List<UnitySynchronizationContext.WorkRequest>.EnsureCapacity
	|
	|-RVA: 0x26399A8 Offset: 0x26399A8 VA: 0x26399A8
	|-List<Vector2>.EnsureCapacity
	|
	|-RVA: 0x263CB6C Offset: 0x263CB6C VA: 0x263CB6C
	|-List<Vector3>.EnsureCapacity
	|
	|-RVA: 0x263FDD0 Offset: 0x263FDD0 VA: 0x263FDD0
	|-List<Vector4>.EnsureCapacity
	|
	|-RVA: 0x26430CC Offset: 0x26430CC VA: 0x26430CC
	|-List<paragraph>.EnsureCapacity
	*/

	// RVA: -1 Offset: -1
	public bool Exists(Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E62178 Offset: 0x1E62178 VA: 0x1E62178
	|-List<BidStackData>.Exists
	|
	|-RVA: 0x1E655C0 Offset: 0x1E655C0 VA: 0x1E655C0
	|-List<ButtonInfo>.Exists
	|
	|-RVA: 0x1E68850 Offset: 0x1E68850 VA: 0x1E68850
	|-List<CandleChartData.CandleValue>.Exists
	|
	|-RVA: 0x1E6BC88 Offset: 0x1E6BC88 VA: 0x1E6BC88
	|-List<DoubleVector2>.Exists
	|
	|-RVA: 0x1E6EE40 Offset: 0x1E6EE40 VA: 0x1E6EE40
	|-List<DoubleVector3>.Exists
	|
	|-RVA: 0x29D430C Offset: 0x29D430C VA: 0x29D430C
	|-List<MixedSeriesGenericValue>.Exists
	|
	|-RVA: 0x29D7774 Offset: 0x29D7774 VA: 0x29D7774
	|-List<ChosenLeague.ClubValue>.Exists
	|
	|-RVA: 0x29DA854 Offset: 0x29DA854 VA: 0x29DA854
	|-List<CameraState.CustomBlendable>.Exists
	|
	|-RVA: 0x29DD930 Offset: 0x29DD930 VA: 0x29DD930
	|-List<CinemachineClearShot.Pair>.Exists
	|
	|-RVA: 0x29E09A4 Offset: 0x29E09A4 VA: 0x29E09A4
	|-List<CinemachineStateDrivenCamera.HashPair>.Exists
	|
	|-RVA: 0x2AC5430 Offset: 0x2AC5430 VA: 0x2AC5430
	|-List<ConsoleCommand>.Exists
	|-List<Fixture>.Exists
	|-List<object>.Exists
	|-List<ScriptableObject>.Exists
	|-List<cSubStats>.Exists
	|
	|-RVA: 0x29E3A84 Offset: 0x29E3A84 VA: 0x29E3A84
	|-List<CupTeamsInfo>.Exists
	|
	|-RVA: 0x29E6E34 Offset: 0x29E6E34 VA: 0x29E6E34
	|-List<GifImageDesc>.Exists
	|
	|-RVA: 0x29EA210 Offset: 0x29EA210 VA: 0x29EA210
	|-List<LeagueWeekNumInfo>.Exists
	|
	|-RVA: 0x29ED438 Offset: 0x29ED438 VA: 0x29ED438
	|-List<JsonPosition>.Exists
	|
	|-RVA: 0x29B7330 Offset: 0x29B7330 VA: 0x29B7330
	|-List<StructMultiKey<object, object>>.Exists
	|
	|-RVA: 0x29BA5C0 Offset: 0x29BA5C0 VA: 0x29BA5C0
	|-List<BIHNode>.Exists
	|
	|-RVA: 0x29BDB54 Offset: 0x29BDB54 VA: 0x29BDB54
	|-List<DFNode>.Exists
	|
	|-RVA: 0x29C0F54 Offset: 0x29C0F54 VA: 0x29C0F54
	|-List<HalfEdgeMesh.Face>.Exists
	|
	|-RVA: 0x29C417C Offset: 0x29C417C VA: 0x29C417C
	|-List<HalfEdgeMesh.HalfEdge>.Exists
	|
	|-RVA: 0x29C7710 Offset: 0x29C7710 VA: 0x29C7710
	|-List<HalfEdgeMesh.Vertex>.Exists
	|
	|-RVA: 0x29CAB5C Offset: 0x29CAB5C VA: 0x29CAB5C
	|-List<StructuralConstraint>.Exists
	|
	|-RVA: 0x29CDD48 Offset: 0x29CDD48 VA: 0x29CDD48
	|-List<PlayerConcernDebug.ClubConcernCount>.Exists
	|
	|-RVA: 0x29D105C Offset: 0x29D105C VA: 0x29D105C
	|-List<SQLiteConnection.IndexedColumn>.Exists
	|
	|-RVA: 0x29F182C Offset: 0x29F182C VA: 0x29F182C
	|-List<bool>.Exists
	|
	|-RVA: 0x29F48D8 Offset: 0x29F48D8 VA: 0x29F48D8
	|-List<byte>.Exists
	|
	|-RVA: 0x29F7968 Offset: 0x29F7968 VA: 0x29F7968
	|-List<char>.Exists
	|
	|-RVA: 0x29FAA48 Offset: 0x29FAA48 VA: 0x29FAA48
	|-List<DictionaryEntry>.Exists
	|
	|-RVA: 0x29FDB90 Offset: 0x29FDB90 VA: 0x29FDB90
	|-List<KeyValuePair<DateTime, object>>.Exists
	|
	|-RVA: 0x2A00CD8 Offset: 0x2A00CD8 VA: 0x2A00CD8
	|-List<KeyValuePair<short, object>>.Exists
	|
	|-RVA: 0x2A03DB4 Offset: 0x2A03DB4 VA: 0x2A03DB4
	|-List<KeyValuePair<int, byte>>.Exists
	|
	|-RVA: 0x2A06E94 Offset: 0x2A06E94 VA: 0x2A06E94
	|-List<KeyValuePair<int, DateTime>>.Exists
	|
	|-RVA: 0x2A09F70 Offset: 0x2A09F70 VA: 0x2A09F70
	|-List<KeyValuePair<int, short>>.Exists
	|
	|-RVA: 0x2952998 Offset: 0x2952998 VA: 0x2952998
	|-List<KeyValuePair<int, int>>.Exists
	|
	|-RVA: 0x2955A78 Offset: 0x2955A78 VA: 0x2955A78
	|-List<KeyValuePair<int, object>>.Exists
	|
	|-RVA: 0x2958B54 Offset: 0x2958B54 VA: 0x2958B54
	|-List<KeyValuePair<int, float>>.Exists
	|
	|-RVA: 0x295BC34 Offset: 0x295BC34 VA: 0x295BC34
	|-List<KeyValuePair<object, object>>.Exists
	|
	|-RVA: 0x295ED7C Offset: 0x295ED7C VA: 0x295ED7C
	|-List<KeyValuePair<object, float>>.Exists
	|
	|-RVA: 0x2961E58 Offset: 0x2961E58 VA: 0x2961E58
	|-List<KeyValuePair<float, int>>.Exists
	|
	|-RVA: 0x2964ECC Offset: 0x2964ECC VA: 0x2964ECC
	|-List<DateTime>.Exists
	|
	|-RVA: 0x2967FAC Offset: 0x2967FAC VA: 0x2967FAC
	|-List<DateTimeOffset>.Exists
	|
	|-RVA: 0x296B0F4 Offset: 0x296B0F4 VA: 0x296B0F4
	|-List<Decimal>.Exists
	|
	|-RVA: 0x2AACF48 Offset: 0x2AACF48 VA: 0x2AACF48
	|-List<double>.Exists
	|
	|-RVA: 0x2AB0038 Offset: 0x2AB0038 VA: 0x2AB0038
	|-List<ZipGenericExtraField>.Exists
	|
	|-RVA: 0x2AB3114 Offset: 0x2AB3114 VA: 0x2AB3114
	|-List<short>.Exists
	|
	|-RVA: 0x2AB6188 Offset: 0x2AB6188 VA: 0x2AB6188
	|-List<int>.Exists
	|
	|-RVA: 0x2AB91FC Offset: 0x2AB91FC VA: 0x2AB91FC
	|-List<Int32Enum>.Exists
	|
	|-RVA: 0x2ABC270 Offset: 0x2ABC270 VA: 0x2ABC270
	|-List<long>.Exists
	|
	|-RVA: 0x2ABF2E4 Offset: 0x2ABF2E4 VA: 0x2ABF2E4
	|-List<IntPtr>.Exists
	|
	|-RVA: 0x2AC23C4 Offset: 0x2AC23C4 VA: 0x2AC23C4
	|-List<InterpretedFrameInfo>.Exists
	|
	|-RVA: 0x2A4D978 Offset: 0x2A4D978 VA: 0x2A4D978
	|-List<sbyte>.Exists
	|
	|-RVA: 0x2A50A24 Offset: 0x2A50A24 VA: 0x2A50A24
	|-List<float>.Exists
	|
	|-RVA: 0x2A53AA8 Offset: 0x2A53AA8 VA: 0x2A53AA8
	|-List<TimeSpan>.Exists
	|
	|-RVA: 0x2A56B1C Offset: 0x2A56B1C VA: 0x2A56B1C
	|-List<ushort>.Exists
	|
	|-RVA: 0x2A59B90 Offset: 0x2A59B90 VA: 0x2A59B90
	|-List<uint>.Exists
	|
	|-RVA: 0x2A5CC04 Offset: 0x2A5CC04 VA: 0x2A5CC04
	|-List<ulong>.Exists
	|
	|-RVA: 0x2A5FCE4 Offset: 0x2A5FCE4 VA: 0x2A5FCE4
	|-List<ValueTuple<int, object>>.Exists
	|
	|-RVA: 0x2A62F74 Offset: 0x2A62F74 VA: 0x2A62F74
	|-List<ValueTuple<object, ValueTuple<object, int>>>.Exists
	|
	|-RVA: 0x2A663C0 Offset: 0x2A663C0 VA: 0x2A663C0
	|-List<RangePositionInfo>.Exists
	|
	|-RVA: 0x28C3DA8 Offset: 0x28C3DA8 VA: 0x28C3DA8
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.Exists
	|
	|-RVA: 0x28C7038 Offset: 0x28C7038 VA: 0x28C7038
	|-List<TexturePacker.SpriteData>.Exists
	|
	|-RVA: 0x28CA61C Offset: 0x28CA61C VA: 0x28CA61C
	|-List<Settings.NotificationProfile>.Exists
	|
	|-RVA: 0x28CDAAC Offset: 0x28CDAAC VA: 0x28CDAAC
	|-List<AnimatorClipInfo>.Exists
	|
	|-RVA: 0x28D0B8C Offset: 0x28D0B8C VA: 0x28D0B8C
	|-List<BeforeRenderHelper.OrderBlock>.Exists
	|
	|-RVA: 0x28D3C6C Offset: 0x28D3C6C VA: 0x28D3C6C
	|-List<Color32>.Exists
	|
	|-RVA: 0x28D6DD0 Offset: 0x28D6DD0 VA: 0x28D6DD0
	|-List<Color>.Exists
	|
	|-RVA: 0x28DA0EC Offset: 0x28DA0EC VA: 0x28DA0EC
	|-List<RaycastResult>.Exists
	|
	|-RVA: 0x28DD5F8 Offset: 0x28DD5F8 VA: 0x28DD5F8
	|-List<RenderGraphMutableResource>.Exists
	|
	|-RVA: 0x2935A50 Offset: 0x2935A50 VA: 0x2935A50
	|-List<RenderGraphResource>.Exists
	|
	|-RVA: 0x2938C78 Offset: 0x2938C78 VA: 0x2938C78
	|-List<ContourVertex>.Exists
	|
	|-RVA: 0x293C210 Offset: 0x293C210 VA: 0x293C210
	|-List<ShadowUtility.Edge>.Exists
	|
	|-RVA: 0x293F638 Offset: 0x293F638 VA: 0x293F638
	|-List<GradientAlphaKey>.Exists
	|
	|-RVA: 0x29428D8 Offset: 0x29428D8 VA: 0x29428D8
	|-List<GradientColorKey>.Exists
	|
	|-RVA: 0x2945E6C Offset: 0x2945E6C VA: 0x2945E6C
	|-List<Matrix4x4>.Exists
	|
	|-RVA: 0x29492D8 Offset: 0x29492D8 VA: 0x29492D8
	|-List<Playable>.Exists
	|
	|-RVA: 0x294C4C4 Offset: 0x294C4C4 VA: 0x294C4C4
	|-List<PlayableBinding>.Exists
	|
	|-RVA: 0x294F850 Offset: 0x294F850 VA: 0x294F850
	|-List<Quaternion>.Exists
	|
	|-RVA: 0x297933C Offset: 0x297933C VA: 0x297933C
	|-List<RaycastHit2D>.Exists
	|
	|-RVA: 0x297C758 Offset: 0x297C758 VA: 0x297C758
	|-List<ShaderTagId>.Exists
	|
	|-RVA: 0x297F844 Offset: 0x297F844 VA: 0x297F844
	|-List<GlyphRect>.Exists
	|
	|-RVA: 0x2982AE4 Offset: 0x2982AE4 VA: 0x2982AE4
	|-List<AnimationOutputWeightProcessor.WeightInfo>.Exists
	|
	|-RVA: 0x29860B0 Offset: 0x29860B0 VA: 0x29860B0
	|-List<IntervalTreeNode>.Exists
	|
	|-RVA: 0x2989644 Offset: 0x2989644 VA: 0x2989644
	|-List<IntervalTree.Entry<object>>.Exists
	|
	|-RVA: 0x298CBD8 Offset: 0x298CBD8 VA: 0x298CBD8
	|-List<TimeNotificationBehaviour.NotificationEntry>.Exists
	|
	|-RVA: 0x2990090 Offset: 0x2990090 VA: 0x2990090
	|-List<UICharInfo>.Exists
	|
	|-RVA: 0x299327C Offset: 0x299327C VA: 0x299327C
	|-List<UILineInfo>.Exists
	|
	|-RVA: 0x2632FBC Offset: 0x2632FBC VA: 0x2632FBC
	|-List<UIVertex>.Exists
	|
	|-RVA: 0x26365D8 Offset: 0x26365D8 VA: 0x26365D8
	|-List<UnitySynchronizationContext.WorkRequest>.Exists
	|
	|-RVA: 0x2639A04 Offset: 0x2639A04 VA: 0x2639A04
	|-List<Vector2>.Exists
	|
	|-RVA: 0x263CBC8 Offset: 0x263CBC8 VA: 0x263CBC8
	|-List<Vector3>.Exists
	|
	|-RVA: 0x263FE2C Offset: 0x263FE2C VA: 0x263FE2C
	|-List<Vector4>.Exists
	|
	|-RVA: 0x2643128 Offset: 0x2643128 VA: 0x2643128
	|-List<paragraph>.Exists
	*/

	// RVA: -1 Offset: -1
	public T Find(Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2AC5464 Offset: 0x2AC5464 VA: 0x2AC5464
	|-List<ChallengeCompleted>.Find
	|-List<ChallengeRewards>.Find
	|-List<ConsoleCommand>.Find
	|-List<NameValueHeaderValue>.Find
	|-List<ReceivedNotification>.Find
	|-List<ScriptableRenderPass>.Find
	|-List<Toggle>.Find
	|-List<object>.Find
	|
	|-RVA: 0x1E621AC Offset: 0x1E621AC VA: 0x1E621AC
	|-List<BidStackData>.Find
	|
	|-RVA: 0x1E655F4 Offset: 0x1E655F4 VA: 0x1E655F4
	|-List<ButtonInfo>.Find
	|
	|-RVA: 0x1E68884 Offset: 0x1E68884 VA: 0x1E68884
	|-List<CandleChartData.CandleValue>.Find
	|
	|-RVA: 0x1E6BCBC Offset: 0x1E6BCBC VA: 0x1E6BCBC
	|-List<DoubleVector2>.Find
	|
	|-RVA: 0x1E6EE74 Offset: 0x1E6EE74 VA: 0x1E6EE74
	|-List<DoubleVector3>.Find
	|
	|-RVA: 0x29D4340 Offset: 0x29D4340 VA: 0x29D4340
	|-List<MixedSeriesGenericValue>.Find
	|
	|-RVA: 0x29D77A8 Offset: 0x29D77A8 VA: 0x29D77A8
	|-List<ChosenLeague.ClubValue>.Find
	|
	|-RVA: 0x29DA888 Offset: 0x29DA888 VA: 0x29DA888
	|-List<CameraState.CustomBlendable>.Find
	|
	|-RVA: 0x29DD964 Offset: 0x29DD964 VA: 0x29DD964
	|-List<CinemachineClearShot.Pair>.Find
	|
	|-RVA: 0x29E09D8 Offset: 0x29E09D8 VA: 0x29E09D8
	|-List<CinemachineStateDrivenCamera.HashPair>.Find
	|
	|-RVA: 0x29E3AB8 Offset: 0x29E3AB8 VA: 0x29E3AB8
	|-List<CupTeamsInfo>.Find
	|
	|-RVA: 0x29E6E68 Offset: 0x29E6E68 VA: 0x29E6E68
	|-List<GifImageDesc>.Find
	|
	|-RVA: 0x29EA244 Offset: 0x29EA244 VA: 0x29EA244
	|-List<LeagueWeekNumInfo>.Find
	|
	|-RVA: 0x29ED46C Offset: 0x29ED46C VA: 0x29ED46C
	|-List<JsonPosition>.Find
	|
	|-RVA: 0x29B7364 Offset: 0x29B7364 VA: 0x29B7364
	|-List<StructMultiKey<object, object>>.Find
	|
	|-RVA: 0x29BA5F4 Offset: 0x29BA5F4 VA: 0x29BA5F4
	|-List<BIHNode>.Find
	|
	|-RVA: 0x29BDB88 Offset: 0x29BDB88 VA: 0x29BDB88
	|-List<DFNode>.Find
	|
	|-RVA: 0x29C0F88 Offset: 0x29C0F88 VA: 0x29C0F88
	|-List<HalfEdgeMesh.Face>.Find
	|
	|-RVA: 0x29C41B0 Offset: 0x29C41B0 VA: 0x29C41B0
	|-List<HalfEdgeMesh.HalfEdge>.Find
	|
	|-RVA: 0x29C7744 Offset: 0x29C7744 VA: 0x29C7744
	|-List<HalfEdgeMesh.Vertex>.Find
	|
	|-RVA: 0x29CAB90 Offset: 0x29CAB90 VA: 0x29CAB90
	|-List<StructuralConstraint>.Find
	|
	|-RVA: 0x29CDD7C Offset: 0x29CDD7C VA: 0x29CDD7C
	|-List<PlayerConcernDebug.ClubConcernCount>.Find
	|
	|-RVA: 0x29D1090 Offset: 0x29D1090 VA: 0x29D1090
	|-List<SQLiteConnection.IndexedColumn>.Find
	|
	|-RVA: 0x29F1860 Offset: 0x29F1860 VA: 0x29F1860
	|-List<bool>.Find
	|
	|-RVA: 0x29F490C Offset: 0x29F490C VA: 0x29F490C
	|-List<byte>.Find
	|
	|-RVA: 0x29F799C Offset: 0x29F799C VA: 0x29F799C
	|-List<char>.Find
	|
	|-RVA: 0x29FAA7C Offset: 0x29FAA7C VA: 0x29FAA7C
	|-List<DictionaryEntry>.Find
	|
	|-RVA: 0x29FDBC4 Offset: 0x29FDBC4 VA: 0x29FDBC4
	|-List<KeyValuePair<DateTime, object>>.Find
	|
	|-RVA: 0x2A00D0C Offset: 0x2A00D0C VA: 0x2A00D0C
	|-List<KeyValuePair<short, object>>.Find
	|
	|-RVA: 0x2A03DE8 Offset: 0x2A03DE8 VA: 0x2A03DE8
	|-List<KeyValuePair<int, byte>>.Find
	|
	|-RVA: 0x2A06EC8 Offset: 0x2A06EC8 VA: 0x2A06EC8
	|-List<KeyValuePair<int, DateTime>>.Find
	|
	|-RVA: 0x2A09FA4 Offset: 0x2A09FA4 VA: 0x2A09FA4
	|-List<KeyValuePair<int, short>>.Find
	|
	|-RVA: 0x29529CC Offset: 0x29529CC VA: 0x29529CC
	|-List<KeyValuePair<int, int>>.Find
	|
	|-RVA: 0x2955AAC Offset: 0x2955AAC VA: 0x2955AAC
	|-List<KeyValuePair<int, object>>.Find
	|
	|-RVA: 0x2958B88 Offset: 0x2958B88 VA: 0x2958B88
	|-List<KeyValuePair<int, float>>.Find
	|
	|-RVA: 0x295BC68 Offset: 0x295BC68 VA: 0x295BC68
	|-List<KeyValuePair<object, object>>.Find
	|
	|-RVA: 0x295EDB0 Offset: 0x295EDB0 VA: 0x295EDB0
	|-List<KeyValuePair<object, float>>.Find
	|
	|-RVA: 0x2961E8C Offset: 0x2961E8C VA: 0x2961E8C
	|-List<KeyValuePair<float, int>>.Find
	|
	|-RVA: 0x2964F00 Offset: 0x2964F00 VA: 0x2964F00
	|-List<DateTime>.Find
	|
	|-RVA: 0x2967FE0 Offset: 0x2967FE0 VA: 0x2967FE0
	|-List<DateTimeOffset>.Find
	|
	|-RVA: 0x296B128 Offset: 0x296B128 VA: 0x296B128
	|-List<Decimal>.Find
	|
	|-RVA: 0x2AACF7C Offset: 0x2AACF7C VA: 0x2AACF7C
	|-List<double>.Find
	|
	|-RVA: 0x2AB006C Offset: 0x2AB006C VA: 0x2AB006C
	|-List<ZipGenericExtraField>.Find
	|
	|-RVA: 0x2AB3148 Offset: 0x2AB3148 VA: 0x2AB3148
	|-List<short>.Find
	|
	|-RVA: 0x2AB61BC Offset: 0x2AB61BC VA: 0x2AB61BC
	|-List<int>.Find
	|
	|-RVA: 0x2AB9230 Offset: 0x2AB9230 VA: 0x2AB9230
	|-List<Int32Enum>.Find
	|
	|-RVA: 0x2ABC2A4 Offset: 0x2ABC2A4 VA: 0x2ABC2A4
	|-List<long>.Find
	|
	|-RVA: 0x2ABF318 Offset: 0x2ABF318 VA: 0x2ABF318
	|-List<IntPtr>.Find
	|
	|-RVA: 0x2AC23F8 Offset: 0x2AC23F8 VA: 0x2AC23F8
	|-List<InterpretedFrameInfo>.Find
	|
	|-RVA: 0x2A4D9AC Offset: 0x2A4D9AC VA: 0x2A4D9AC
	|-List<sbyte>.Find
	|
	|-RVA: 0x2A50A58 Offset: 0x2A50A58 VA: 0x2A50A58
	|-List<float>.Find
	|
	|-RVA: 0x2A53ADC Offset: 0x2A53ADC VA: 0x2A53ADC
	|-List<TimeSpan>.Find
	|
	|-RVA: 0x2A56B50 Offset: 0x2A56B50 VA: 0x2A56B50
	|-List<ushort>.Find
	|
	|-RVA: 0x2A59BC4 Offset: 0x2A59BC4 VA: 0x2A59BC4
	|-List<uint>.Find
	|
	|-RVA: 0x2A5CC38 Offset: 0x2A5CC38 VA: 0x2A5CC38
	|-List<ulong>.Find
	|
	|-RVA: 0x2A5FD18 Offset: 0x2A5FD18 VA: 0x2A5FD18
	|-List<ValueTuple<int, object>>.Find
	|
	|-RVA: 0x2A62FA8 Offset: 0x2A62FA8 VA: 0x2A62FA8
	|-List<ValueTuple<object, ValueTuple<object, int>>>.Find
	|
	|-RVA: 0x2A663F4 Offset: 0x2A663F4 VA: 0x2A663F4
	|-List<RangePositionInfo>.Find
	|
	|-RVA: 0x28C3DDC Offset: 0x28C3DDC VA: 0x28C3DDC
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.Find
	|
	|-RVA: 0x28C706C Offset: 0x28C706C VA: 0x28C706C
	|-List<TexturePacker.SpriteData>.Find
	|
	|-RVA: 0x28CA650 Offset: 0x28CA650 VA: 0x28CA650
	|-List<Settings.NotificationProfile>.Find
	|
	|-RVA: 0x28CDAE0 Offset: 0x28CDAE0 VA: 0x28CDAE0
	|-List<AnimatorClipInfo>.Find
	|
	|-RVA: 0x28D0BC0 Offset: 0x28D0BC0 VA: 0x28D0BC0
	|-List<BeforeRenderHelper.OrderBlock>.Find
	|
	|-RVA: 0x28D3CA0 Offset: 0x28D3CA0 VA: 0x28D3CA0
	|-List<Color32>.Find
	|
	|-RVA: 0x28D6E04 Offset: 0x28D6E04 VA: 0x28D6E04
	|-List<Color>.Find
	|
	|-RVA: 0x28DA120 Offset: 0x28DA120 VA: 0x28DA120
	|-List<RaycastResult>.Find
	|
	|-RVA: 0x28DD62C Offset: 0x28DD62C VA: 0x28DD62C
	|-List<RenderGraphMutableResource>.Find
	|
	|-RVA: 0x2935A84 Offset: 0x2935A84 VA: 0x2935A84
	|-List<RenderGraphResource>.Find
	|
	|-RVA: 0x2938CAC Offset: 0x2938CAC VA: 0x2938CAC
	|-List<ContourVertex>.Find
	|
	|-RVA: 0x293C244 Offset: 0x293C244 VA: 0x293C244
	|-List<ShadowUtility.Edge>.Find
	|
	|-RVA: 0x293F66C Offset: 0x293F66C VA: 0x293F66C
	|-List<GradientAlphaKey>.Find
	|
	|-RVA: 0x294290C Offset: 0x294290C VA: 0x294290C
	|-List<GradientColorKey>.Find
	|
	|-RVA: 0x2945EA0 Offset: 0x2945EA0 VA: 0x2945EA0
	|-List<Matrix4x4>.Find
	|
	|-RVA: 0x294930C Offset: 0x294930C VA: 0x294930C
	|-List<Playable>.Find
	|
	|-RVA: 0x294C4F8 Offset: 0x294C4F8 VA: 0x294C4F8
	|-List<PlayableBinding>.Find
	|
	|-RVA: 0x294F884 Offset: 0x294F884 VA: 0x294F884
	|-List<Quaternion>.Find
	|
	|-RVA: 0x2979370 Offset: 0x2979370 VA: 0x2979370
	|-List<RaycastHit2D>.Find
	|
	|-RVA: 0x297C78C Offset: 0x297C78C VA: 0x297C78C
	|-List<ShaderTagId>.Find
	|
	|-RVA: 0x297F878 Offset: 0x297F878 VA: 0x297F878
	|-List<GlyphRect>.Find
	|
	|-RVA: 0x2982B18 Offset: 0x2982B18 VA: 0x2982B18
	|-List<AnimationOutputWeightProcessor.WeightInfo>.Find
	|
	|-RVA: 0x29860E4 Offset: 0x29860E4 VA: 0x29860E4
	|-List<IntervalTreeNode>.Find
	|
	|-RVA: 0x2989678 Offset: 0x2989678 VA: 0x2989678
	|-List<IntervalTree.Entry<object>>.Find
	|
	|-RVA: 0x298CC0C Offset: 0x298CC0C VA: 0x298CC0C
	|-List<TimeNotificationBehaviour.NotificationEntry>.Find
	|
	|-RVA: 0x29900C4 Offset: 0x29900C4 VA: 0x29900C4
	|-List<UICharInfo>.Find
	|
	|-RVA: 0x29932B0 Offset: 0x29932B0 VA: 0x29932B0
	|-List<UILineInfo>.Find
	|
	|-RVA: 0x2632FF0 Offset: 0x2632FF0 VA: 0x2632FF0
	|-List<UIVertex>.Find
	|
	|-RVA: 0x263660C Offset: 0x263660C VA: 0x263660C
	|-List<UnitySynchronizationContext.WorkRequest>.Find
	|
	|-RVA: 0x2639A38 Offset: 0x2639A38 VA: 0x2639A38
	|-List<Vector2>.Find
	|
	|-RVA: 0x263CBFC Offset: 0x263CBFC VA: 0x263CBFC
	|-List<Vector3>.Find
	|
	|-RVA: 0x263FE60 Offset: 0x263FE60 VA: 0x263FE60
	|-List<Vector4>.Find
	|
	|-RVA: 0x264315C Offset: 0x264315C VA: 0x264315C
	|-List<paragraph>.Find
	*/

	// RVA: -1 Offset: -1
	public List<T> FindAll(Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2AC552C Offset: 0x2AC552C VA: 0x2AC552C
	|-List<ChallengeCompleted>.FindAll
	|-List<Fixture>.FindAll
	|-List<ManagerTrait>.FindAll
	|-List<object>.FindAll
	|
	|-RVA: 0x1E622C8 Offset: 0x1E622C8 VA: 0x1E622C8
	|-List<BidStackData>.FindAll
	|
	|-RVA: 0x1E656D0 Offset: 0x1E656D0 VA: 0x1E656D0
	|-List<ButtonInfo>.FindAll
	|
	|-RVA: 0x1E689A0 Offset: 0x1E689A0 VA: 0x1E689A0
	|-List<CandleChartData.CandleValue>.FindAll
	|
	|-RVA: 0x1E6BDA4 Offset: 0x1E6BDA4 VA: 0x1E6BDA4
	|-List<DoubleVector2>.FindAll
	|
	|-RVA: 0x1E6EF68 Offset: 0x1E6EF68 VA: 0x1E6EF68
	|-List<DoubleVector3>.FindAll
	|
	|-RVA: 0x29D4460 Offset: 0x29D4460 VA: 0x29D4460
	|-List<MixedSeriesGenericValue>.FindAll
	|
	|-RVA: 0x29D7870 Offset: 0x29D7870 VA: 0x29D7870
	|-List<ChosenLeague.ClubValue>.FindAll
	|
	|-RVA: 0x29DA964 Offset: 0x29DA964 VA: 0x29DA964
	|-List<CameraState.CustomBlendable>.FindAll
	|
	|-RVA: 0x29DDA2C Offset: 0x29DDA2C VA: 0x29DDA2C
	|-List<CinemachineClearShot.Pair>.FindAll
	|
	|-RVA: 0x29E0AA0 Offset: 0x29E0AA0 VA: 0x29E0AA0
	|-List<CinemachineStateDrivenCamera.HashPair>.FindAll
	|
	|-RVA: 0x29E3BB0 Offset: 0x29E3BB0 VA: 0x29E3BB0
	|-List<CupTeamsInfo>.FindAll
	|
	|-RVA: 0x29E6F84 Offset: 0x29E6F84 VA: 0x29E6F84
	|-List<GifImageDesc>.FindAll
	|
	|-RVA: 0x29EA30C Offset: 0x29EA30C VA: 0x29EA30C
	|-List<LeagueWeekNumInfo>.FindAll
	|
	|-RVA: 0x29ED584 Offset: 0x29ED584 VA: 0x29ED584
	|-List<JsonPosition>.FindAll
	|
	|-RVA: 0x29B7440 Offset: 0x29B7440 VA: 0x29B7440
	|-List<StructMultiKey<object, object>>.FindAll
	|
	|-RVA: 0x29BA70C Offset: 0x29BA70C VA: 0x29BA70C
	|-List<BIHNode>.FindAll
	|
	|-RVA: 0x29BDCA4 Offset: 0x29BDCA4 VA: 0x29BDCA4
	|-List<DFNode>.FindAll
	|
	|-RVA: 0x29C1050 Offset: 0x29C1050 VA: 0x29C1050
	|-List<HalfEdgeMesh.Face>.FindAll
	|
	|-RVA: 0x29C42C8 Offset: 0x29C42C8 VA: 0x29C42C8
	|-List<HalfEdgeMesh.HalfEdge>.FindAll
	|
	|-RVA: 0x29C785C Offset: 0x29C785C VA: 0x29C785C
	|-List<HalfEdgeMesh.Vertex>.FindAll
	|
	|-RVA: 0x29CAC6C Offset: 0x29CAC6C VA: 0x29CAC6C
	|-List<StructuralConstraint>.FindAll
	|
	|-RVA: 0x29CDE7C Offset: 0x29CDE7C VA: 0x29CDE7C
	|-List<PlayerConcernDebug.ClubConcernCount>.FindAll
	|
	|-RVA: 0x29D116C Offset: 0x29D116C VA: 0x29D116C
	|-List<SQLiteConnection.IndexedColumn>.FindAll
	|
	|-RVA: 0x29F1930 Offset: 0x29F1930 VA: 0x29F1930
	|-List<bool>.FindAll
	|
	|-RVA: 0x29F49D4 Offset: 0x29F49D4 VA: 0x29F49D4
	|-List<byte>.FindAll
	|
	|-RVA: 0x29F7A64 Offset: 0x29F7A64 VA: 0x29F7A64
	|-List<char>.FindAll
	|
	|-RVA: 0x29FAB58 Offset: 0x29FAB58 VA: 0x29FAB58
	|-List<DictionaryEntry>.FindAll
	|
	|-RVA: 0x29FDCA0 Offset: 0x29FDCA0 VA: 0x29FDCA0
	|-List<KeyValuePair<DateTime, object>>.FindAll
	|
	|-RVA: 0x2A00DE8 Offset: 0x2A00DE8 VA: 0x2A00DE8
	|-List<KeyValuePair<short, object>>.FindAll
	|
	|-RVA: 0x2A03EB0 Offset: 0x2A03EB0 VA: 0x2A03EB0
	|-List<KeyValuePair<int, byte>>.FindAll
	|
	|-RVA: 0x2A06FA4 Offset: 0x2A06FA4 VA: 0x2A06FA4
	|-List<KeyValuePair<int, DateTime>>.FindAll
	|
	|-RVA: 0x2A0A06C Offset: 0x2A0A06C VA: 0x2A0A06C
	|-List<KeyValuePair<int, short>>.FindAll
	|
	|-RVA: 0x2952A94 Offset: 0x2952A94 VA: 0x2952A94
	|-List<KeyValuePair<int, int>>.FindAll
	|
	|-RVA: 0x2955B88 Offset: 0x2955B88 VA: 0x2955B88
	|-List<KeyValuePair<int, object>>.FindAll
	|
	|-RVA: 0x2958C50 Offset: 0x2958C50 VA: 0x2958C50
	|-List<KeyValuePair<int, float>>.FindAll
	|
	|-RVA: 0x295BD44 Offset: 0x295BD44 VA: 0x295BD44
	|-List<KeyValuePair<object, object>>.FindAll
	|
	|-RVA: 0x295EE8C Offset: 0x295EE8C VA: 0x295EE8C
	|-List<KeyValuePair<object, float>>.FindAll
	|
	|-RVA: 0x2961F54 Offset: 0x2961F54 VA: 0x2961F54
	|-List<KeyValuePair<float, int>>.FindAll
	|
	|-RVA: 0x2964FC8 Offset: 0x2964FC8 VA: 0x2964FC8
	|-List<DateTime>.FindAll
	|
	|-RVA: 0x29680BC Offset: 0x29680BC VA: 0x29680BC
	|-List<DateTimeOffset>.FindAll
	|
	|-RVA: 0x296B204 Offset: 0x296B204 VA: 0x296B204
	|-List<Decimal>.FindAll
	|
	|-RVA: 0x2AAD050 Offset: 0x2AAD050 VA: 0x2AAD050
	|-List<double>.FindAll
	|
	|-RVA: 0x2AB0148 Offset: 0x2AB0148 VA: 0x2AB0148
	|-List<ZipGenericExtraField>.FindAll
	|
	|-RVA: 0x2AB3210 Offset: 0x2AB3210 VA: 0x2AB3210
	|-List<short>.FindAll
	|
	|-RVA: 0x2AB6284 Offset: 0x2AB6284 VA: 0x2AB6284
	|-List<int>.FindAll
	|
	|-RVA: 0x2AB92F8 Offset: 0x2AB92F8 VA: 0x2AB92F8
	|-List<Int32Enum>.FindAll
	|
	|-RVA: 0x2ABC36C Offset: 0x2ABC36C VA: 0x2ABC36C
	|-List<long>.FindAll
	|
	|-RVA: 0x2ABF3E0 Offset: 0x2ABF3E0 VA: 0x2ABF3E0
	|-List<IntPtr>.FindAll
	|
	|-RVA: 0x2AC24D4 Offset: 0x2AC24D4 VA: 0x2AC24D4
	|-List<InterpretedFrameInfo>.FindAll
	|
	|-RVA: 0x2A4DA74 Offset: 0x2A4DA74 VA: 0x2A4DA74
	|-List<sbyte>.FindAll
	|
	|-RVA: 0x2A50B2C Offset: 0x2A50B2C VA: 0x2A50B2C
	|-List<float>.FindAll
	|
	|-RVA: 0x2A53BA4 Offset: 0x2A53BA4 VA: 0x2A53BA4
	|-List<TimeSpan>.FindAll
	|
	|-RVA: 0x2A56C18 Offset: 0x2A56C18 VA: 0x2A56C18
	|-List<ushort>.FindAll
	|
	|-RVA: 0x2A59C8C Offset: 0x2A59C8C VA: 0x2A59C8C
	|-List<uint>.FindAll
	|
	|-RVA: 0x2A5CD00 Offset: 0x2A5CD00 VA: 0x2A5CD00
	|-List<ulong>.FindAll
	|
	|-RVA: 0x2A5FDF4 Offset: 0x2A5FDF4 VA: 0x2A5FDF4
	|-List<ValueTuple<int, object>>.FindAll
	|
	|-RVA: 0x2A630C0 Offset: 0x2A630C0 VA: 0x2A630C0
	|-List<ValueTuple<object, ValueTuple<object, int>>>.FindAll
	|
	|-RVA: 0x2A664D0 Offset: 0x2A664D0 VA: 0x2A664D0
	|-List<RangePositionInfo>.FindAll
	|
	|-RVA: 0x28C3EB8 Offset: 0x28C3EB8 VA: 0x28C3EB8
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.FindAll
	|
	|-RVA: 0x28C7188 Offset: 0x28C7188 VA: 0x28C7188
	|-List<TexturePacker.SpriteData>.FindAll
	|
	|-RVA: 0x28CA778 Offset: 0x28CA778 VA: 0x28CA778
	|-List<Settings.NotificationProfile>.FindAll
	|
	|-RVA: 0x28CDBA8 Offset: 0x28CDBA8 VA: 0x28CDBA8
	|-List<AnimatorClipInfo>.FindAll
	|
	|-RVA: 0x28D0C9C Offset: 0x28D0C9C VA: 0x28D0C9C
	|-List<BeforeRenderHelper.OrderBlock>.FindAll
	|
	|-RVA: 0x28D3D68 Offset: 0x28D3D68 VA: 0x28D3D68
	|-List<Color32>.FindAll
	|
	|-RVA: 0x28D6EFC Offset: 0x28D6EFC VA: 0x28D6EFC
	|-List<Color>.FindAll
	|
	|-RVA: 0x28DA240 Offset: 0x28DA240 VA: 0x28DA240
	|-List<RaycastResult>.FindAll
	|
	|-RVA: 0x28DD71C Offset: 0x28DD71C VA: 0x28DD71C
	|-List<RenderGraphMutableResource>.FindAll
	|
	|-RVA: 0x2935B4C Offset: 0x2935B4C VA: 0x2935B4C
	|-List<RenderGraphResource>.FindAll
	|
	|-RVA: 0x2938DC4 Offset: 0x2938DC4 VA: 0x2938DC4
	|-List<ContourVertex>.FindAll
	|
	|-RVA: 0x293C360 Offset: 0x293C360 VA: 0x293C360
	|-List<ShadowUtility.Edge>.FindAll
	|
	|-RVA: 0x293F754 Offset: 0x293F754 VA: 0x293F754
	|-List<GradientAlphaKey>.FindAll
	|
	|-RVA: 0x2942A24 Offset: 0x2942A24 VA: 0x2942A24
	|-List<GradientColorKey>.FindAll
	|
	|-RVA: 0x2945FBC Offset: 0x2945FBC VA: 0x2945FBC
	|-List<Matrix4x4>.FindAll
	|
	|-RVA: 0x29493E8 Offset: 0x29493E8 VA: 0x29493E8
	|-List<Playable>.FindAll
	|
	|-RVA: 0x294C5F8 Offset: 0x294C5F8 VA: 0x294C5F8
	|-List<PlayableBinding>.FindAll
	|
	|-RVA: 0x294F97C Offset: 0x294F97C VA: 0x294F97C
	|-List<Quaternion>.FindAll
	|
	|-RVA: 0x297948C Offset: 0x297948C VA: 0x297948C
	|-List<RaycastHit2D>.FindAll
	|
	|-RVA: 0x297C854 Offset: 0x297C854 VA: 0x297C854
	|-List<ShaderTagId>.FindAll
	|
	|-RVA: 0x297F954 Offset: 0x297F954 VA: 0x297F954
	|-List<GlyphRect>.FindAll
	|
	|-RVA: 0x2982C34 Offset: 0x2982C34 VA: 0x2982C34
	|-List<AnimationOutputWeightProcessor.WeightInfo>.FindAll
	|
	|-RVA: 0x29861FC Offset: 0x29861FC VA: 0x29861FC
	|-List<IntervalTreeNode>.FindAll
	|
	|-RVA: 0x2989790 Offset: 0x2989790 VA: 0x2989790
	|-List<IntervalTree.Entry<object>>.FindAll
	|
	|-RVA: 0x298CD24 Offset: 0x298CD24 VA: 0x298CD24
	|-List<TimeNotificationBehaviour.NotificationEntry>.FindAll
	|
	|-RVA: 0x29901B8 Offset: 0x29901B8 VA: 0x29901B8
	|-List<UICharInfo>.FindAll
	|
	|-RVA: 0x299338C Offset: 0x299338C VA: 0x299338C
	|-List<UILineInfo>.FindAll
	|
	|-RVA: 0x2633110 Offset: 0x2633110 VA: 0x2633110
	|-List<UIVertex>.FindAll
	|
	|-RVA: 0x2636724 Offset: 0x2636724 VA: 0x2636724
	|-List<UnitySynchronizationContext.WorkRequest>.FindAll
	|
	|-RVA: 0x2639B20 Offset: 0x2639B20 VA: 0x2639B20
	|-List<Vector2>.FindAll
	|
	|-RVA: 0x263CCF0 Offset: 0x263CCF0 VA: 0x263CCF0
	|-List<Vector3>.FindAll
	|
	|-RVA: 0x263FF58 Offset: 0x263FF58 VA: 0x263FF58
	|-List<Vector4>.FindAll
	|
	|-RVA: 0x2643274 Offset: 0x2643274 VA: 0x2643274
	|-List<paragraph>.FindAll
	*/

	// RVA: -1 Offset: -1
	public int FindIndex(Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E62444 Offset: 0x1E62444 VA: 0x1E62444
	|-List<BidStackData>.FindIndex
	|
	|-RVA: 0x1E657FC Offset: 0x1E657FC VA: 0x1E657FC
	|-List<ButtonInfo>.FindIndex
	|
	|-RVA: 0x2AC5650 Offset: 0x2AC5650 VA: 0x2AC5650
	|-List<CareerEntry>.FindIndex
	|-List<ChosenLeague>.FindIndex
	|-List<CupGroup>.FindIndex
	|-List<OptionalChallenge>.FindIndex
	|-List<object>.FindIndex
	|-List<float[]>.FindIndex
	|-List<KerningPair>.FindIndex
	|-List<TMP_MaterialManager.MaskingMaterial>.FindIndex
	|-List<DebugUIHandlerValue>.FindIndex
	|
	|-RVA: 0x1E68B1C Offset: 0x1E68B1C VA: 0x1E68B1C
	|-List<CandleChartData.CandleValue>.FindIndex
	|
	|-RVA: 0x1E6BED0 Offset: 0x1E6BED0 VA: 0x1E6BED0
	|-List<DoubleVector2>.FindIndex
	|
	|-RVA: 0x1E6F09C Offset: 0x1E6F09C VA: 0x1E6F09C
	|-List<DoubleVector3>.FindIndex
	|
	|-RVA: 0x29D45E4 Offset: 0x29D45E4 VA: 0x29D45E4
	|-List<MixedSeriesGenericValue>.FindIndex
	|
	|-RVA: 0x29D7994 Offset: 0x29D7994 VA: 0x29D7994
	|-List<ChosenLeague.ClubValue>.FindIndex
	|
	|-RVA: 0x29DAA90 Offset: 0x29DAA90 VA: 0x29DAA90
	|-List<CameraState.CustomBlendable>.FindIndex
	|
	|-RVA: 0x29DDB50 Offset: 0x29DDB50 VA: 0x29DDB50
	|-List<CinemachineClearShot.Pair>.FindIndex
	|
	|-RVA: 0x29E0BC4 Offset: 0x29E0BC4 VA: 0x29E0BC4
	|-List<CinemachineStateDrivenCamera.HashPair>.FindIndex
	|
	|-RVA: 0x29E3D0C Offset: 0x29E3D0C VA: 0x29E3D0C
	|-List<CupTeamsInfo>.FindIndex
	|
	|-RVA: 0x29E7100 Offset: 0x29E7100 VA: 0x29E7100
	|-List<GifImageDesc>.FindIndex
	|
	|-RVA: 0x29EA430 Offset: 0x29EA430 VA: 0x29EA430
	|-List<LeagueWeekNumInfo>.FindIndex
	|
	|-RVA: 0x29ED700 Offset: 0x29ED700 VA: 0x29ED700
	|-List<JsonPosition>.FindIndex
	|
	|-RVA: 0x29B756C Offset: 0x29B756C VA: 0x29B756C
	|-List<StructMultiKey<object, object>>.FindIndex
	|
	|-RVA: 0x29BA888 Offset: 0x29BA888 VA: 0x29BA888
	|-List<BIHNode>.FindIndex
	|
	|-RVA: 0x29BDE28 Offset: 0x29BDE28 VA: 0x29BDE28
	|-List<DFNode>.FindIndex
	|
	|-RVA: 0x29C1174 Offset: 0x29C1174 VA: 0x29C1174
	|-List<HalfEdgeMesh.Face>.FindIndex
	|
	|-RVA: 0x29C4444 Offset: 0x29C4444 VA: 0x29C4444
	|-List<HalfEdgeMesh.HalfEdge>.FindIndex
	|
	|-RVA: 0x29C79D8 Offset: 0x29C79D8 VA: 0x29C79D8
	|-List<HalfEdgeMesh.Vertex>.FindIndex
	|
	|-RVA: 0x29CAD98 Offset: 0x29CAD98 VA: 0x29CAD98
	|-List<StructuralConstraint>.FindIndex
	|
	|-RVA: 0x29CDFD8 Offset: 0x29CDFD8 VA: 0x29CDFD8
	|-List<PlayerConcernDebug.ClubConcernCount>.FindIndex
	|
	|-RVA: 0x29D1298 Offset: 0x29D1298 VA: 0x29D1298
	|-List<SQLiteConnection.IndexedColumn>.FindIndex
	|
	|-RVA: 0x29F1A54 Offset: 0x29F1A54 VA: 0x29F1A54
	|-List<bool>.FindIndex
	|
	|-RVA: 0x29F4AF8 Offset: 0x29F4AF8 VA: 0x29F4AF8
	|-List<byte>.FindIndex
	|
	|-RVA: 0x29F7B88 Offset: 0x29F7B88 VA: 0x29F7B88
	|-List<char>.FindIndex
	|
	|-RVA: 0x29FAC84 Offset: 0x29FAC84 VA: 0x29FAC84
	|-List<DictionaryEntry>.FindIndex
	|
	|-RVA: 0x29FDDCC Offset: 0x29FDDCC VA: 0x29FDDCC
	|-List<KeyValuePair<DateTime, object>>.FindIndex
	|
	|-RVA: 0x2A00F14 Offset: 0x2A00F14 VA: 0x2A00F14
	|-List<KeyValuePair<short, object>>.FindIndex
	|
	|-RVA: 0x2A03FD4 Offset: 0x2A03FD4 VA: 0x2A03FD4
	|-List<KeyValuePair<int, byte>>.FindIndex
	|
	|-RVA: 0x2A070D0 Offset: 0x2A070D0 VA: 0x2A070D0
	|-List<KeyValuePair<int, DateTime>>.FindIndex
	|
	|-RVA: 0x2A0A190 Offset: 0x2A0A190 VA: 0x2A0A190
	|-List<KeyValuePair<int, short>>.FindIndex
	|
	|-RVA: 0x2952BB8 Offset: 0x2952BB8 VA: 0x2952BB8
	|-List<KeyValuePair<int, int>>.FindIndex
	|
	|-RVA: 0x2955CB4 Offset: 0x2955CB4 VA: 0x2955CB4
	|-List<KeyValuePair<int, object>>.FindIndex
	|
	|-RVA: 0x2958D74 Offset: 0x2958D74 VA: 0x2958D74
	|-List<KeyValuePair<int, float>>.FindIndex
	|
	|-RVA: 0x295BE70 Offset: 0x295BE70 VA: 0x295BE70
	|-List<KeyValuePair<object, object>>.FindIndex
	|
	|-RVA: 0x295EFB8 Offset: 0x295EFB8 VA: 0x295EFB8
	|-List<KeyValuePair<object, float>>.FindIndex
	|
	|-RVA: 0x2962078 Offset: 0x2962078 VA: 0x2962078
	|-List<KeyValuePair<float, int>>.FindIndex
	|
	|-RVA: 0x29650EC Offset: 0x29650EC VA: 0x29650EC
	|-List<DateTime>.FindIndex
	|
	|-RVA: 0x29681E8 Offset: 0x29681E8 VA: 0x29681E8
	|-List<DateTimeOffset>.FindIndex
	|
	|-RVA: 0x296B330 Offset: 0x296B330 VA: 0x296B330
	|-List<Decimal>.FindIndex
	|
	|-RVA: 0x2AAD174 Offset: 0x2AAD174 VA: 0x2AAD174
	|-List<double>.FindIndex
	|
	|-RVA: 0x2AB0274 Offset: 0x2AB0274 VA: 0x2AB0274
	|-List<ZipGenericExtraField>.FindIndex
	|
	|-RVA: 0x2AB3334 Offset: 0x2AB3334 VA: 0x2AB3334
	|-List<short>.FindIndex
	|
	|-RVA: 0x2AB63A8 Offset: 0x2AB63A8 VA: 0x2AB63A8
	|-List<int>.FindIndex
	|
	|-RVA: 0x2AB941C Offset: 0x2AB941C VA: 0x2AB941C
	|-List<Int32Enum>.FindIndex
	|
	|-RVA: 0x2ABC490 Offset: 0x2ABC490 VA: 0x2ABC490
	|-List<long>.FindIndex
	|
	|-RVA: 0x2ABF504 Offset: 0x2ABF504 VA: 0x2ABF504
	|-List<IntPtr>.FindIndex
	|
	|-RVA: 0x2AC2600 Offset: 0x2AC2600 VA: 0x2AC2600
	|-List<InterpretedFrameInfo>.FindIndex
	|
	|-RVA: 0x2A4DB98 Offset: 0x2A4DB98 VA: 0x2A4DB98
	|-List<sbyte>.FindIndex
	|
	|-RVA: 0x2A50C50 Offset: 0x2A50C50 VA: 0x2A50C50
	|-List<float>.FindIndex
	|
	|-RVA: 0x2A53CC8 Offset: 0x2A53CC8 VA: 0x2A53CC8
	|-List<TimeSpan>.FindIndex
	|
	|-RVA: 0x2A56D3C Offset: 0x2A56D3C VA: 0x2A56D3C
	|-List<ushort>.FindIndex
	|
	|-RVA: 0x2A59DB0 Offset: 0x2A59DB0 VA: 0x2A59DB0
	|-List<uint>.FindIndex
	|
	|-RVA: 0x2A5CE24 Offset: 0x2A5CE24 VA: 0x2A5CE24
	|-List<ulong>.FindIndex
	|
	|-RVA: 0x2A5FF20 Offset: 0x2A5FF20 VA: 0x2A5FF20
	|-List<ValueTuple<int, object>>.FindIndex
	|
	|-RVA: 0x2A6323C Offset: 0x2A6323C VA: 0x2A6323C
	|-List<ValueTuple<object, ValueTuple<object, int>>>.FindIndex
	|
	|-RVA: 0x2A665FC Offset: 0x2A665FC VA: 0x2A665FC
	|-List<RangePositionInfo>.FindIndex
	|
	|-RVA: 0x28C3FE4 Offset: 0x28C3FE4 VA: 0x28C3FE4
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.FindIndex
	|
	|-RVA: 0x28C730C Offset: 0x28C730C VA: 0x28C730C
	|-List<TexturePacker.SpriteData>.FindIndex
	|
	|-RVA: 0x28CA8FC Offset: 0x28CA8FC VA: 0x28CA8FC
	|-List<Settings.NotificationProfile>.FindIndex
	|
	|-RVA: 0x28CDCCC Offset: 0x28CDCCC VA: 0x28CDCCC
	|-List<AnimatorClipInfo>.FindIndex
	|
	|-RVA: 0x28D0DC8 Offset: 0x28D0DC8 VA: 0x28D0DC8
	|-List<BeforeRenderHelper.OrderBlock>.FindIndex
	|
	|-RVA: 0x28D3E8C Offset: 0x28D3E8C VA: 0x28D3E8C
	|-List<Color32>.FindIndex
	|
	|-RVA: 0x28D7030 Offset: 0x28D7030 VA: 0x28D7030
	|-List<Color>.FindIndex
	|
	|-RVA: 0x28DA3C4 Offset: 0x28DA3C4 VA: 0x28DA3C4
	|-List<RaycastResult>.FindIndex
	|
	|-RVA: 0x28DD870 Offset: 0x28DD870 VA: 0x28DD870
	|-List<RenderGraphMutableResource>.FindIndex
	|
	|-RVA: 0x2935C70 Offset: 0x2935C70 VA: 0x2935C70
	|-List<RenderGraphResource>.FindIndex
	|
	|-RVA: 0x2938F40 Offset: 0x2938F40 VA: 0x2938F40
	|-List<ContourVertex>.FindIndex
	|
	|-RVA: 0x293C4DC Offset: 0x293C4DC VA: 0x293C4DC
	|-List<ShadowUtility.Edge>.FindIndex
	|
	|-RVA: 0x293F880 Offset: 0x293F880 VA: 0x293F880
	|-List<GradientAlphaKey>.FindIndex
	|
	|-RVA: 0x2942BA0 Offset: 0x2942BA0 VA: 0x2942BA0
	|-List<GradientColorKey>.FindIndex
	|
	|-RVA: 0x2946140 Offset: 0x2946140 VA: 0x2946140
	|-List<Matrix4x4>.FindIndex
	|
	|-RVA: 0x2949514 Offset: 0x2949514 VA: 0x2949514
	|-List<Playable>.FindIndex
	|
	|-RVA: 0x294C754 Offset: 0x294C754 VA: 0x294C754
	|-List<PlayableBinding>.FindIndex
	|
	|-RVA: 0x294FAB0 Offset: 0x294FAB0 VA: 0x294FAB0
	|-List<Quaternion>.FindIndex
	|
	|-RVA: 0x2979608 Offset: 0x2979608 VA: 0x2979608
	|-List<RaycastHit2D>.FindIndex
	|
	|-RVA: 0x297C978 Offset: 0x297C978 VA: 0x297C978
	|-List<ShaderTagId>.FindIndex
	|
	|-RVA: 0x297FA80 Offset: 0x297FA80 VA: 0x297FA80
	|-List<GlyphRect>.FindIndex
	|
	|-RVA: 0x2982DB0 Offset: 0x2982DB0 VA: 0x2982DB0
	|-List<AnimationOutputWeightProcessor.WeightInfo>.FindIndex
	|
	|-RVA: 0x2986378 Offset: 0x2986378 VA: 0x2986378
	|-List<IntervalTreeNode>.FindIndex
	|
	|-RVA: 0x298990C Offset: 0x298990C VA: 0x298990C
	|-List<IntervalTree.Entry<object>>.FindIndex
	|
	|-RVA: 0x298CEA0 Offset: 0x298CEA0 VA: 0x298CEA0
	|-List<TimeNotificationBehaviour.NotificationEntry>.FindIndex
	|
	|-RVA: 0x29902EC Offset: 0x29902EC VA: 0x29902EC
	|-List<UICharInfo>.FindIndex
	|
	|-RVA: 0x29934B8 Offset: 0x29934B8 VA: 0x29934B8
	|-List<UILineInfo>.FindIndex
	|
	|-RVA: 0x2633294 Offset: 0x2633294 VA: 0x2633294
	|-List<UIVertex>.FindIndex
	|
	|-RVA: 0x26368A0 Offset: 0x26368A0 VA: 0x26368A0
	|-List<UnitySynchronizationContext.WorkRequest>.FindIndex
	|
	|-RVA: 0x2639C4C Offset: 0x2639C4C VA: 0x2639C4C
	|-List<Vector2>.FindIndex
	|
	|-RVA: 0x263CE24 Offset: 0x263CE24 VA: 0x263CE24
	|-List<Vector3>.FindIndex
	|
	|-RVA: 0x264008C Offset: 0x264008C VA: 0x264008C
	|-List<Vector4>.FindIndex
	|
	|-RVA: 0x26433F0 Offset: 0x26433F0 VA: 0x26433F0
	|-List<paragraph>.FindIndex
	*/

	// RVA: -1 Offset: -1
	public int FindIndex(int startIndex, int count, Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E62474 Offset: 0x1E62474 VA: 0x1E62474
	|-List<BidStackData>.FindIndex
	|
	|-RVA: 0x1E6582C Offset: 0x1E6582C VA: 0x1E6582C
	|-List<ButtonInfo>.FindIndex
	|
	|-RVA: 0x1E68B4C Offset: 0x1E68B4C VA: 0x1E68B4C
	|-List<CandleChartData.CandleValue>.FindIndex
	|
	|-RVA: 0x1E6BF00 Offset: 0x1E6BF00 VA: 0x1E6BF00
	|-List<DoubleVector2>.FindIndex
	|
	|-RVA: 0x1E6F0CC Offset: 0x1E6F0CC VA: 0x1E6F0CC
	|-List<DoubleVector3>.FindIndex
	|
	|-RVA: 0x29D4614 Offset: 0x29D4614 VA: 0x29D4614
	|-List<MixedSeriesGenericValue>.FindIndex
	|
	|-RVA: 0x29D79C4 Offset: 0x29D79C4 VA: 0x29D79C4
	|-List<ChosenLeague.ClubValue>.FindIndex
	|
	|-RVA: 0x29DAAC0 Offset: 0x29DAAC0 VA: 0x29DAAC0
	|-List<CameraState.CustomBlendable>.FindIndex
	|
	|-RVA: 0x29DDB80 Offset: 0x29DDB80 VA: 0x29DDB80
	|-List<CinemachineClearShot.Pair>.FindIndex
	|
	|-RVA: 0x29E0BF4 Offset: 0x29E0BF4 VA: 0x29E0BF4
	|-List<CinemachineStateDrivenCamera.HashPair>.FindIndex
	|
	|-RVA: 0x29E3D3C Offset: 0x29E3D3C VA: 0x29E3D3C
	|-List<CupTeamsInfo>.FindIndex
	|
	|-RVA: 0x29E7130 Offset: 0x29E7130 VA: 0x29E7130
	|-List<GifImageDesc>.FindIndex
	|
	|-RVA: 0x29EA460 Offset: 0x29EA460 VA: 0x29EA460
	|-List<LeagueWeekNumInfo>.FindIndex
	|
	|-RVA: 0x29ED730 Offset: 0x29ED730 VA: 0x29ED730
	|-List<JsonPosition>.FindIndex
	|
	|-RVA: 0x29B759C Offset: 0x29B759C VA: 0x29B759C
	|-List<StructMultiKey<object, object>>.FindIndex
	|
	|-RVA: 0x29BA8B8 Offset: 0x29BA8B8 VA: 0x29BA8B8
	|-List<BIHNode>.FindIndex
	|
	|-RVA: 0x29BDE58 Offset: 0x29BDE58 VA: 0x29BDE58
	|-List<DFNode>.FindIndex
	|
	|-RVA: 0x29C11A4 Offset: 0x29C11A4 VA: 0x29C11A4
	|-List<HalfEdgeMesh.Face>.FindIndex
	|
	|-RVA: 0x29C4474 Offset: 0x29C4474 VA: 0x29C4474
	|-List<HalfEdgeMesh.HalfEdge>.FindIndex
	|
	|-RVA: 0x29C7A08 Offset: 0x29C7A08 VA: 0x29C7A08
	|-List<HalfEdgeMesh.Vertex>.FindIndex
	|
	|-RVA: 0x29CADC8 Offset: 0x29CADC8 VA: 0x29CADC8
	|-List<StructuralConstraint>.FindIndex
	|
	|-RVA: 0x29CE008 Offset: 0x29CE008 VA: 0x29CE008
	|-List<PlayerConcernDebug.ClubConcernCount>.FindIndex
	|
	|-RVA: 0x29D12C8 Offset: 0x29D12C8 VA: 0x29D12C8
	|-List<SQLiteConnection.IndexedColumn>.FindIndex
	|
	|-RVA: 0x29F1A84 Offset: 0x29F1A84 VA: 0x29F1A84
	|-List<bool>.FindIndex
	|
	|-RVA: 0x29F4B28 Offset: 0x29F4B28 VA: 0x29F4B28
	|-List<byte>.FindIndex
	|
	|-RVA: 0x29F7BB8 Offset: 0x29F7BB8 VA: 0x29F7BB8
	|-List<char>.FindIndex
	|
	|-RVA: 0x29FACB4 Offset: 0x29FACB4 VA: 0x29FACB4
	|-List<DictionaryEntry>.FindIndex
	|
	|-RVA: 0x29FDDFC Offset: 0x29FDDFC VA: 0x29FDDFC
	|-List<KeyValuePair<DateTime, object>>.FindIndex
	|
	|-RVA: 0x2A00F44 Offset: 0x2A00F44 VA: 0x2A00F44
	|-List<KeyValuePair<short, object>>.FindIndex
	|
	|-RVA: 0x2A04004 Offset: 0x2A04004 VA: 0x2A04004
	|-List<KeyValuePair<int, byte>>.FindIndex
	|
	|-RVA: 0x2A07100 Offset: 0x2A07100 VA: 0x2A07100
	|-List<KeyValuePair<int, DateTime>>.FindIndex
	|
	|-RVA: 0x2A0A1C0 Offset: 0x2A0A1C0 VA: 0x2A0A1C0
	|-List<KeyValuePair<int, short>>.FindIndex
	|
	|-RVA: 0x2952BE8 Offset: 0x2952BE8 VA: 0x2952BE8
	|-List<KeyValuePair<int, int>>.FindIndex
	|
	|-RVA: 0x2955CE4 Offset: 0x2955CE4 VA: 0x2955CE4
	|-List<KeyValuePair<int, object>>.FindIndex
	|
	|-RVA: 0x2958DA4 Offset: 0x2958DA4 VA: 0x2958DA4
	|-List<KeyValuePair<int, float>>.FindIndex
	|
	|-RVA: 0x295BEA0 Offset: 0x295BEA0 VA: 0x295BEA0
	|-List<KeyValuePair<object, object>>.FindIndex
	|
	|-RVA: 0x295EFE8 Offset: 0x295EFE8 VA: 0x295EFE8
	|-List<KeyValuePair<object, float>>.FindIndex
	|
	|-RVA: 0x29620A8 Offset: 0x29620A8 VA: 0x29620A8
	|-List<KeyValuePair<float, int>>.FindIndex
	|
	|-RVA: 0x296511C Offset: 0x296511C VA: 0x296511C
	|-List<DateTime>.FindIndex
	|
	|-RVA: 0x2968218 Offset: 0x2968218 VA: 0x2968218
	|-List<DateTimeOffset>.FindIndex
	|
	|-RVA: 0x296B360 Offset: 0x296B360 VA: 0x296B360
	|-List<Decimal>.FindIndex
	|
	|-RVA: 0x2AAD1A4 Offset: 0x2AAD1A4 VA: 0x2AAD1A4
	|-List<double>.FindIndex
	|
	|-RVA: 0x2AB02A4 Offset: 0x2AB02A4 VA: 0x2AB02A4
	|-List<ZipGenericExtraField>.FindIndex
	|
	|-RVA: 0x2AB3364 Offset: 0x2AB3364 VA: 0x2AB3364
	|-List<short>.FindIndex
	|
	|-RVA: 0x2AB63D8 Offset: 0x2AB63D8 VA: 0x2AB63D8
	|-List<int>.FindIndex
	|
	|-RVA: 0x2AB944C Offset: 0x2AB944C VA: 0x2AB944C
	|-List<Int32Enum>.FindIndex
	|
	|-RVA: 0x2ABC4C0 Offset: 0x2ABC4C0 VA: 0x2ABC4C0
	|-List<long>.FindIndex
	|
	|-RVA: 0x2ABF534 Offset: 0x2ABF534 VA: 0x2ABF534
	|-List<IntPtr>.FindIndex
	|
	|-RVA: 0x2AC2630 Offset: 0x2AC2630 VA: 0x2AC2630
	|-List<InterpretedFrameInfo>.FindIndex
	|
	|-RVA: 0x2AC5680 Offset: 0x2AC5680 VA: 0x2AC5680
	|-List<object>.FindIndex
	|
	|-RVA: 0x2A4DBC8 Offset: 0x2A4DBC8 VA: 0x2A4DBC8
	|-List<sbyte>.FindIndex
	|
	|-RVA: 0x2A50C80 Offset: 0x2A50C80 VA: 0x2A50C80
	|-List<float>.FindIndex
	|
	|-RVA: 0x2A53CF8 Offset: 0x2A53CF8 VA: 0x2A53CF8
	|-List<TimeSpan>.FindIndex
	|
	|-RVA: 0x2A56D6C Offset: 0x2A56D6C VA: 0x2A56D6C
	|-List<ushort>.FindIndex
	|
	|-RVA: 0x2A59DE0 Offset: 0x2A59DE0 VA: 0x2A59DE0
	|-List<uint>.FindIndex
	|
	|-RVA: 0x2A5CE54 Offset: 0x2A5CE54 VA: 0x2A5CE54
	|-List<ulong>.FindIndex
	|
	|-RVA: 0x2A5FF50 Offset: 0x2A5FF50 VA: 0x2A5FF50
	|-List<ValueTuple<int, object>>.FindIndex
	|
	|-RVA: 0x2A6326C Offset: 0x2A6326C VA: 0x2A6326C
	|-List<ValueTuple<object, ValueTuple<object, int>>>.FindIndex
	|
	|-RVA: 0x2A6662C Offset: 0x2A6662C VA: 0x2A6662C
	|-List<RangePositionInfo>.FindIndex
	|
	|-RVA: 0x28C4014 Offset: 0x28C4014 VA: 0x28C4014
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.FindIndex
	|
	|-RVA: 0x28C733C Offset: 0x28C733C VA: 0x28C733C
	|-List<TexturePacker.SpriteData>.FindIndex
	|
	|-RVA: 0x28CA92C Offset: 0x28CA92C VA: 0x28CA92C
	|-List<Settings.NotificationProfile>.FindIndex
	|
	|-RVA: 0x28CDCFC Offset: 0x28CDCFC VA: 0x28CDCFC
	|-List<AnimatorClipInfo>.FindIndex
	|
	|-RVA: 0x28D0DF8 Offset: 0x28D0DF8 VA: 0x28D0DF8
	|-List<BeforeRenderHelper.OrderBlock>.FindIndex
	|
	|-RVA: 0x28D3EBC Offset: 0x28D3EBC VA: 0x28D3EBC
	|-List<Color32>.FindIndex
	|
	|-RVA: 0x28D7060 Offset: 0x28D7060 VA: 0x28D7060
	|-List<Color>.FindIndex
	|
	|-RVA: 0x28DA3F4 Offset: 0x28DA3F4 VA: 0x28DA3F4
	|-List<RaycastResult>.FindIndex
	|
	|-RVA: 0x28DD8A0 Offset: 0x28DD8A0 VA: 0x28DD8A0
	|-List<RenderGraphMutableResource>.FindIndex
	|
	|-RVA: 0x2935CA0 Offset: 0x2935CA0 VA: 0x2935CA0
	|-List<RenderGraphResource>.FindIndex
	|
	|-RVA: 0x2938F70 Offset: 0x2938F70 VA: 0x2938F70
	|-List<ContourVertex>.FindIndex
	|
	|-RVA: 0x293C50C Offset: 0x293C50C VA: 0x293C50C
	|-List<ShadowUtility.Edge>.FindIndex
	|
	|-RVA: 0x293F8B0 Offset: 0x293F8B0 VA: 0x293F8B0
	|-List<GradientAlphaKey>.FindIndex
	|
	|-RVA: 0x2942BD0 Offset: 0x2942BD0 VA: 0x2942BD0
	|-List<GradientColorKey>.FindIndex
	|
	|-RVA: 0x2946170 Offset: 0x2946170 VA: 0x2946170
	|-List<Matrix4x4>.FindIndex
	|
	|-RVA: 0x2949544 Offset: 0x2949544 VA: 0x2949544
	|-List<Playable>.FindIndex
	|
	|-RVA: 0x294C784 Offset: 0x294C784 VA: 0x294C784
	|-List<PlayableBinding>.FindIndex
	|
	|-RVA: 0x294FAE0 Offset: 0x294FAE0 VA: 0x294FAE0
	|-List<Quaternion>.FindIndex
	|
	|-RVA: 0x2979638 Offset: 0x2979638 VA: 0x2979638
	|-List<RaycastHit2D>.FindIndex
	|
	|-RVA: 0x297C9A8 Offset: 0x297C9A8 VA: 0x297C9A8
	|-List<ShaderTagId>.FindIndex
	|
	|-RVA: 0x297FAB0 Offset: 0x297FAB0 VA: 0x297FAB0
	|-List<GlyphRect>.FindIndex
	|
	|-RVA: 0x2982DE0 Offset: 0x2982DE0 VA: 0x2982DE0
	|-List<AnimationOutputWeightProcessor.WeightInfo>.FindIndex
	|
	|-RVA: 0x29863A8 Offset: 0x29863A8 VA: 0x29863A8
	|-List<IntervalTreeNode>.FindIndex
	|
	|-RVA: 0x298993C Offset: 0x298993C VA: 0x298993C
	|-List<IntervalTree.Entry<object>>.FindIndex
	|
	|-RVA: 0x298CED0 Offset: 0x298CED0 VA: 0x298CED0
	|-List<TimeNotificationBehaviour.NotificationEntry>.FindIndex
	|
	|-RVA: 0x299031C Offset: 0x299031C VA: 0x299031C
	|-List<UICharInfo>.FindIndex
	|
	|-RVA: 0x29934E8 Offset: 0x29934E8 VA: 0x29934E8
	|-List<UILineInfo>.FindIndex
	|
	|-RVA: 0x26332C4 Offset: 0x26332C4 VA: 0x26332C4
	|-List<UIVertex>.FindIndex
	|
	|-RVA: 0x26368D0 Offset: 0x26368D0 VA: 0x26368D0
	|-List<UnitySynchronizationContext.WorkRequest>.FindIndex
	|
	|-RVA: 0x2639C7C Offset: 0x2639C7C VA: 0x2639C7C
	|-List<Vector2>.FindIndex
	|
	|-RVA: 0x263CE54 Offset: 0x263CE54 VA: 0x263CE54
	|-List<Vector3>.FindIndex
	|
	|-RVA: 0x26400BC Offset: 0x26400BC VA: 0x26400BC
	|-List<Vector4>.FindIndex
	|
	|-RVA: 0x2643420 Offset: 0x2643420 VA: 0x2643420
	|-List<paragraph>.FindIndex
	*/

	// RVA: -1 Offset: -1
	public int FindLastIndex(Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E625B0 Offset: 0x1E625B0 VA: 0x1E625B0
	|-List<BidStackData>.FindLastIndex
	|
	|-RVA: 0x1E65934 Offset: 0x1E65934 VA: 0x1E65934
	|-List<ButtonInfo>.FindLastIndex
	|
	|-RVA: 0x1E68C88 Offset: 0x1E68C88 VA: 0x1E68C88
	|-List<CandleChartData.CandleValue>.FindLastIndex
	|
	|-RVA: 0x1E6C008 Offset: 0x1E6C008 VA: 0x1E6C008
	|-List<DoubleVector2>.FindLastIndex
	|
	|-RVA: 0x1E6F1E0 Offset: 0x1E6F1E0 VA: 0x1E6F1E0
	|-List<DoubleVector3>.FindLastIndex
	|
	|-RVA: 0x29D4754 Offset: 0x29D4754 VA: 0x29D4754
	|-List<MixedSeriesGenericValue>.FindLastIndex
	|
	|-RVA: 0x29D7AC4 Offset: 0x29D7AC4 VA: 0x29D7AC4
	|-List<ChosenLeague.ClubValue>.FindLastIndex
	|
	|-RVA: 0x29DABC8 Offset: 0x29DABC8 VA: 0x29DABC8
	|-List<CameraState.CustomBlendable>.FindLastIndex
	|
	|-RVA: 0x29DDC80 Offset: 0x29DDC80 VA: 0x29DDC80
	|-List<CinemachineClearShot.Pair>.FindLastIndex
	|
	|-RVA: 0x29E0CF4 Offset: 0x29E0CF4 VA: 0x29E0CF4
	|-List<CinemachineStateDrivenCamera.HashPair>.FindLastIndex
	|
	|-RVA: 0x29E3E68 Offset: 0x29E3E68 VA: 0x29E3E68
	|-List<CupTeamsInfo>.FindLastIndex
	|
	|-RVA: 0x29E726C Offset: 0x29E726C VA: 0x29E726C
	|-List<GifImageDesc>.FindLastIndex
	|
	|-RVA: 0x29EA560 Offset: 0x29EA560 VA: 0x29EA560
	|-List<LeagueWeekNumInfo>.FindLastIndex
	|
	|-RVA: 0x29ED86C Offset: 0x29ED86C VA: 0x29ED86C
	|-List<JsonPosition>.FindLastIndex
	|
	|-RVA: 0x29B76A4 Offset: 0x29B76A4 VA: 0x29B76A4
	|-List<StructMultiKey<object, object>>.FindLastIndex
	|
	|-RVA: 0x29BA9F4 Offset: 0x29BA9F4 VA: 0x29BA9F4
	|-List<BIHNode>.FindLastIndex
	|
	|-RVA: 0x29BDF90 Offset: 0x29BDF90 VA: 0x29BDF90
	|-List<DFNode>.FindLastIndex
	|
	|-RVA: 0x29C12A4 Offset: 0x29C12A4 VA: 0x29C12A4
	|-List<HalfEdgeMesh.Face>.FindLastIndex
	|
	|-RVA: 0x29C45B0 Offset: 0x29C45B0 VA: 0x29C45B0
	|-List<HalfEdgeMesh.HalfEdge>.FindLastIndex
	|
	|-RVA: 0x29C7B44 Offset: 0x29C7B44 VA: 0x29C7B44
	|-List<HalfEdgeMesh.Vertex>.FindLastIndex
	|
	|-RVA: 0x29CAED0 Offset: 0x29CAED0 VA: 0x29CAED0
	|-List<StructuralConstraint>.FindLastIndex
	|
	|-RVA: 0x29CE130 Offset: 0x29CE130 VA: 0x29CE130
	|-List<PlayerConcernDebug.ClubConcernCount>.FindLastIndex
	|
	|-RVA: 0x29D13D0 Offset: 0x29D13D0 VA: 0x29D13D0
	|-List<SQLiteConnection.IndexedColumn>.FindLastIndex
	|
	|-RVA: 0x29F1B8C Offset: 0x29F1B8C VA: 0x29F1B8C
	|-List<bool>.FindLastIndex
	|
	|-RVA: 0x29F4C30 Offset: 0x29F4C30 VA: 0x29F4C30
	|-List<byte>.FindLastIndex
	|
	|-RVA: 0x29F7CB8 Offset: 0x29F7CB8 VA: 0x29F7CB8
	|-List<char>.FindLastIndex
	|
	|-RVA: 0x29FADBC Offset: 0x29FADBC VA: 0x29FADBC
	|-List<DictionaryEntry>.FindLastIndex
	|
	|-RVA: 0x29FDF04 Offset: 0x29FDF04 VA: 0x29FDF04
	|-List<KeyValuePair<DateTime, object>>.FindLastIndex
	|
	|-RVA: 0x2A0104C Offset: 0x2A0104C VA: 0x2A0104C
	|-List<KeyValuePair<short, object>>.FindLastIndex
	|
	|-RVA: 0x2A04104 Offset: 0x2A04104 VA: 0x2A04104
	|-List<KeyValuePair<int, byte>>.FindLastIndex
	|
	|-RVA: 0x2A07208 Offset: 0x2A07208 VA: 0x2A07208
	|-List<KeyValuePair<int, DateTime>>.FindLastIndex
	|
	|-RVA: 0x2A0A2C0 Offset: 0x2A0A2C0 VA: 0x2A0A2C0
	|-List<KeyValuePair<int, short>>.FindLastIndex
	|
	|-RVA: 0x2952CE8 Offset: 0x2952CE8 VA: 0x2952CE8
	|-List<KeyValuePair<int, int>>.FindLastIndex
	|
	|-RVA: 0x2955DEC Offset: 0x2955DEC VA: 0x2955DEC
	|-List<KeyValuePair<int, object>>.FindLastIndex
	|
	|-RVA: 0x2958EA4 Offset: 0x2958EA4 VA: 0x2958EA4
	|-List<KeyValuePair<int, float>>.FindLastIndex
	|
	|-RVA: 0x295BFA8 Offset: 0x295BFA8 VA: 0x295BFA8
	|-List<KeyValuePair<object, object>>.FindLastIndex
	|
	|-RVA: 0x295F0F0 Offset: 0x295F0F0 VA: 0x295F0F0
	|-List<KeyValuePair<object, float>>.FindLastIndex
	|
	|-RVA: 0x29621A8 Offset: 0x29621A8 VA: 0x29621A8
	|-List<KeyValuePair<float, int>>.FindLastIndex
	|
	|-RVA: 0x296521C Offset: 0x296521C VA: 0x296521C
	|-List<DateTime>.FindLastIndex
	|
	|-RVA: 0x2968320 Offset: 0x2968320 VA: 0x2968320
	|-List<DateTimeOffset>.FindLastIndex
	|
	|-RVA: 0x296B468 Offset: 0x296B468 VA: 0x296B468
	|-List<Decimal>.FindLastIndex
	|
	|-RVA: 0x2AAD2A4 Offset: 0x2AAD2A4 VA: 0x2AAD2A4
	|-List<double>.FindLastIndex
	|
	|-RVA: 0x2AB03AC Offset: 0x2AB03AC VA: 0x2AB03AC
	|-List<ZipGenericExtraField>.FindLastIndex
	|
	|-RVA: 0x2AB3464 Offset: 0x2AB3464 VA: 0x2AB3464
	|-List<short>.FindLastIndex
	|
	|-RVA: 0x2AB64D8 Offset: 0x2AB64D8 VA: 0x2AB64D8
	|-List<int>.FindLastIndex
	|
	|-RVA: 0x2AB954C Offset: 0x2AB954C VA: 0x2AB954C
	|-List<Int32Enum>.FindLastIndex
	|
	|-RVA: 0x2ABC5C0 Offset: 0x2ABC5C0 VA: 0x2ABC5C0
	|-List<long>.FindLastIndex
	|
	|-RVA: 0x2ABF634 Offset: 0x2ABF634 VA: 0x2ABF634
	|-List<IntPtr>.FindLastIndex
	|
	|-RVA: 0x2AC2738 Offset: 0x2AC2738 VA: 0x2AC2738
	|-List<InterpretedFrameInfo>.FindLastIndex
	|
	|-RVA: 0x2AC5780 Offset: 0x2AC5780 VA: 0x2AC5780
	|-List<object>.FindLastIndex
	|-List<ProductDescription>.FindLastIndex
	|
	|-RVA: 0x2A4DCD0 Offset: 0x2A4DCD0 VA: 0x2A4DCD0
	|-List<sbyte>.FindLastIndex
	|
	|-RVA: 0x2A50D80 Offset: 0x2A50D80 VA: 0x2A50D80
	|-List<float>.FindLastIndex
	|
	|-RVA: 0x2A53DF8 Offset: 0x2A53DF8 VA: 0x2A53DF8
	|-List<TimeSpan>.FindLastIndex
	|
	|-RVA: 0x2A56E6C Offset: 0x2A56E6C VA: 0x2A56E6C
	|-List<ushort>.FindLastIndex
	|
	|-RVA: 0x2A59EE0 Offset: 0x2A59EE0 VA: 0x2A59EE0
	|-List<uint>.FindLastIndex
	|
	|-RVA: 0x2A5CF54 Offset: 0x2A5CF54 VA: 0x2A5CF54
	|-List<ulong>.FindLastIndex
	|
	|-RVA: 0x2A60058 Offset: 0x2A60058 VA: 0x2A60058
	|-List<ValueTuple<int, object>>.FindLastIndex
	|
	|-RVA: 0x2A633A8 Offset: 0x2A633A8 VA: 0x2A633A8
	|-List<ValueTuple<object, ValueTuple<object, int>>>.FindLastIndex
	|
	|-RVA: 0x2A66734 Offset: 0x2A66734 VA: 0x2A66734
	|-List<RangePositionInfo>.FindLastIndex
	|
	|-RVA: 0x28C411C Offset: 0x28C411C VA: 0x28C411C
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.FindLastIndex
	|
	|-RVA: 0x28C7474 Offset: 0x28C7474 VA: 0x28C7474
	|-List<TexturePacker.SpriteData>.FindLastIndex
	|
	|-RVA: 0x28CAA74 Offset: 0x28CAA74 VA: 0x28CAA74
	|-List<Settings.NotificationProfile>.FindLastIndex
	|
	|-RVA: 0x28CDDFC Offset: 0x28CDDFC VA: 0x28CDDFC
	|-List<AnimatorClipInfo>.FindLastIndex
	|
	|-RVA: 0x28D0F00 Offset: 0x28D0F00 VA: 0x28D0F00
	|-List<BeforeRenderHelper.OrderBlock>.FindLastIndex
	|
	|-RVA: 0x28D3FBC Offset: 0x28D3FBC VA: 0x28D3FBC
	|-List<Color32>.FindLastIndex
	|
	|-RVA: 0x28D716C Offset: 0x28D716C VA: 0x28D716C
	|-List<Color>.FindLastIndex
	|
	|-RVA: 0x28DA534 Offset: 0x28DA534 VA: 0x28DA534
	|-List<RaycastResult>.FindLastIndex
	|
	|-RVA: 0x28DD9C8 Offset: 0x28DD9C8 VA: 0x28DD9C8
	|-List<RenderGraphMutableResource>.FindLastIndex
	|
	|-RVA: 0x2935DA0 Offset: 0x2935DA0 VA: 0x2935DA0
	|-List<RenderGraphResource>.FindLastIndex
	|
	|-RVA: 0x29390AC Offset: 0x29390AC VA: 0x29390AC
	|-List<ContourVertex>.FindLastIndex
	|
	|-RVA: 0x293C648 Offset: 0x293C648 VA: 0x293C648
	|-List<ShadowUtility.Edge>.FindLastIndex
	|
	|-RVA: 0x293F9B8 Offset: 0x293F9B8 VA: 0x293F9B8
	|-List<GradientAlphaKey>.FindLastIndex
	|
	|-RVA: 0x2942D0C Offset: 0x2942D0C VA: 0x2942D0C
	|-List<GradientColorKey>.FindLastIndex
	|
	|-RVA: 0x29462A8 Offset: 0x29462A8 VA: 0x29462A8
	|-List<Matrix4x4>.FindLastIndex
	|
	|-RVA: 0x294964C Offset: 0x294964C VA: 0x294964C
	|-List<Playable>.FindLastIndex
	|
	|-RVA: 0x294C8AC Offset: 0x294C8AC VA: 0x294C8AC
	|-List<PlayableBinding>.FindLastIndex
	|
	|-RVA: 0x294FBEC Offset: 0x294FBEC VA: 0x294FBEC
	|-List<Quaternion>.FindLastIndex
	|
	|-RVA: 0x2979774 Offset: 0x2979774 VA: 0x2979774
	|-List<RaycastHit2D>.FindLastIndex
	|
	|-RVA: 0x297CAA8 Offset: 0x297CAA8 VA: 0x297CAA8
	|-List<ShaderTagId>.FindLastIndex
	|
	|-RVA: 0x297FBB8 Offset: 0x297FBB8 VA: 0x297FBB8
	|-List<GlyphRect>.FindLastIndex
	|
	|-RVA: 0x2982F1C Offset: 0x2982F1C VA: 0x2982F1C
	|-List<AnimationOutputWeightProcessor.WeightInfo>.FindLastIndex
	|
	|-RVA: 0x29864E4 Offset: 0x29864E4 VA: 0x29864E4
	|-List<IntervalTreeNode>.FindLastIndex
	|
	|-RVA: 0x2989A78 Offset: 0x2989A78 VA: 0x2989A78
	|-List<IntervalTree.Entry<object>>.FindLastIndex
	|
	|-RVA: 0x298D00C Offset: 0x298D00C VA: 0x298D00C
	|-List<TimeNotificationBehaviour.NotificationEntry>.FindLastIndex
	|
	|-RVA: 0x2990430 Offset: 0x2990430 VA: 0x2990430
	|-List<UICharInfo>.FindLastIndex
	|
	|-RVA: 0x29935F0 Offset: 0x29935F0 VA: 0x29935F0
	|-List<UILineInfo>.FindLastIndex
	|
	|-RVA: 0x2633404 Offset: 0x2633404 VA: 0x2633404
	|-List<UIVertex>.FindLastIndex
	|
	|-RVA: 0x2636A0C Offset: 0x2636A0C VA: 0x2636A0C
	|-List<UnitySynchronizationContext.WorkRequest>.FindLastIndex
	|
	|-RVA: 0x2639D84 Offset: 0x2639D84 VA: 0x2639D84
	|-List<Vector2>.FindLastIndex
	|
	|-RVA: 0x263CF68 Offset: 0x263CF68 VA: 0x263CF68
	|-List<Vector3>.FindLastIndex
	|
	|-RVA: 0x26401C8 Offset: 0x26401C8 VA: 0x26401C8
	|-List<Vector4>.FindLastIndex
	|
	|-RVA: 0x264355C Offset: 0x264355C VA: 0x264355C
	|-List<paragraph>.FindLastIndex
	*/

	// RVA: -1 Offset: -1
	public int FindLastIndex(int startIndex, int count, Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E625E0 Offset: 0x1E625E0 VA: 0x1E625E0
	|-List<BidStackData>.FindLastIndex
	|
	|-RVA: 0x1E65964 Offset: 0x1E65964 VA: 0x1E65964
	|-List<ButtonInfo>.FindLastIndex
	|
	|-RVA: 0x1E68CB8 Offset: 0x1E68CB8 VA: 0x1E68CB8
	|-List<CandleChartData.CandleValue>.FindLastIndex
	|
	|-RVA: 0x1E6C038 Offset: 0x1E6C038 VA: 0x1E6C038
	|-List<DoubleVector2>.FindLastIndex
	|
	|-RVA: 0x1E6F210 Offset: 0x1E6F210 VA: 0x1E6F210
	|-List<DoubleVector3>.FindLastIndex
	|
	|-RVA: 0x29D4784 Offset: 0x29D4784 VA: 0x29D4784
	|-List<MixedSeriesGenericValue>.FindLastIndex
	|
	|-RVA: 0x29D7AF4 Offset: 0x29D7AF4 VA: 0x29D7AF4
	|-List<ChosenLeague.ClubValue>.FindLastIndex
	|
	|-RVA: 0x29DABF8 Offset: 0x29DABF8 VA: 0x29DABF8
	|-List<CameraState.CustomBlendable>.FindLastIndex
	|
	|-RVA: 0x29DDCB0 Offset: 0x29DDCB0 VA: 0x29DDCB0
	|-List<CinemachineClearShot.Pair>.FindLastIndex
	|
	|-RVA: 0x29E0D24 Offset: 0x29E0D24 VA: 0x29E0D24
	|-List<CinemachineStateDrivenCamera.HashPair>.FindLastIndex
	|
	|-RVA: 0x29E3E98 Offset: 0x29E3E98 VA: 0x29E3E98
	|-List<CupTeamsInfo>.FindLastIndex
	|
	|-RVA: 0x29E729C Offset: 0x29E729C VA: 0x29E729C
	|-List<GifImageDesc>.FindLastIndex
	|
	|-RVA: 0x29EA590 Offset: 0x29EA590 VA: 0x29EA590
	|-List<LeagueWeekNumInfo>.FindLastIndex
	|
	|-RVA: 0x29ED89C Offset: 0x29ED89C VA: 0x29ED89C
	|-List<JsonPosition>.FindLastIndex
	|
	|-RVA: 0x29B76D4 Offset: 0x29B76D4 VA: 0x29B76D4
	|-List<StructMultiKey<object, object>>.FindLastIndex
	|
	|-RVA: 0x29BAA24 Offset: 0x29BAA24 VA: 0x29BAA24
	|-List<BIHNode>.FindLastIndex
	|
	|-RVA: 0x29BDFC0 Offset: 0x29BDFC0 VA: 0x29BDFC0
	|-List<DFNode>.FindLastIndex
	|
	|-RVA: 0x29C12D4 Offset: 0x29C12D4 VA: 0x29C12D4
	|-List<HalfEdgeMesh.Face>.FindLastIndex
	|
	|-RVA: 0x29C45E0 Offset: 0x29C45E0 VA: 0x29C45E0
	|-List<HalfEdgeMesh.HalfEdge>.FindLastIndex
	|
	|-RVA: 0x29C7B74 Offset: 0x29C7B74 VA: 0x29C7B74
	|-List<HalfEdgeMesh.Vertex>.FindLastIndex
	|
	|-RVA: 0x29CAF00 Offset: 0x29CAF00 VA: 0x29CAF00
	|-List<StructuralConstraint>.FindLastIndex
	|
	|-RVA: 0x29CE160 Offset: 0x29CE160 VA: 0x29CE160
	|-List<PlayerConcernDebug.ClubConcernCount>.FindLastIndex
	|
	|-RVA: 0x29D1400 Offset: 0x29D1400 VA: 0x29D1400
	|-List<SQLiteConnection.IndexedColumn>.FindLastIndex
	|
	|-RVA: 0x29F1BBC Offset: 0x29F1BBC VA: 0x29F1BBC
	|-List<bool>.FindLastIndex
	|
	|-RVA: 0x29F4C60 Offset: 0x29F4C60 VA: 0x29F4C60
	|-List<byte>.FindLastIndex
	|
	|-RVA: 0x29F7CE8 Offset: 0x29F7CE8 VA: 0x29F7CE8
	|-List<char>.FindLastIndex
	|
	|-RVA: 0x29FADEC Offset: 0x29FADEC VA: 0x29FADEC
	|-List<DictionaryEntry>.FindLastIndex
	|
	|-RVA: 0x29FDF34 Offset: 0x29FDF34 VA: 0x29FDF34
	|-List<KeyValuePair<DateTime, object>>.FindLastIndex
	|
	|-RVA: 0x2A0107C Offset: 0x2A0107C VA: 0x2A0107C
	|-List<KeyValuePair<short, object>>.FindLastIndex
	|
	|-RVA: 0x2A04134 Offset: 0x2A04134 VA: 0x2A04134
	|-List<KeyValuePair<int, byte>>.FindLastIndex
	|
	|-RVA: 0x2A07238 Offset: 0x2A07238 VA: 0x2A07238
	|-List<KeyValuePair<int, DateTime>>.FindLastIndex
	|
	|-RVA: 0x2A0A2F0 Offset: 0x2A0A2F0 VA: 0x2A0A2F0
	|-List<KeyValuePair<int, short>>.FindLastIndex
	|
	|-RVA: 0x2952D18 Offset: 0x2952D18 VA: 0x2952D18
	|-List<KeyValuePair<int, int>>.FindLastIndex
	|
	|-RVA: 0x2955E1C Offset: 0x2955E1C VA: 0x2955E1C
	|-List<KeyValuePair<int, object>>.FindLastIndex
	|
	|-RVA: 0x2958ED4 Offset: 0x2958ED4 VA: 0x2958ED4
	|-List<KeyValuePair<int, float>>.FindLastIndex
	|
	|-RVA: 0x295BFD8 Offset: 0x295BFD8 VA: 0x295BFD8
	|-List<KeyValuePair<object, object>>.FindLastIndex
	|
	|-RVA: 0x295F120 Offset: 0x295F120 VA: 0x295F120
	|-List<KeyValuePair<object, float>>.FindLastIndex
	|
	|-RVA: 0x29621D8 Offset: 0x29621D8 VA: 0x29621D8
	|-List<KeyValuePair<float, int>>.FindLastIndex
	|
	|-RVA: 0x296524C Offset: 0x296524C VA: 0x296524C
	|-List<DateTime>.FindLastIndex
	|
	|-RVA: 0x2968350 Offset: 0x2968350 VA: 0x2968350
	|-List<DateTimeOffset>.FindLastIndex
	|
	|-RVA: 0x296B498 Offset: 0x296B498 VA: 0x296B498
	|-List<Decimal>.FindLastIndex
	|
	|-RVA: 0x2AAD2D4 Offset: 0x2AAD2D4 VA: 0x2AAD2D4
	|-List<double>.FindLastIndex
	|
	|-RVA: 0x2AB03DC Offset: 0x2AB03DC VA: 0x2AB03DC
	|-List<ZipGenericExtraField>.FindLastIndex
	|
	|-RVA: 0x2AB3494 Offset: 0x2AB3494 VA: 0x2AB3494
	|-List<short>.FindLastIndex
	|
	|-RVA: 0x2AB6508 Offset: 0x2AB6508 VA: 0x2AB6508
	|-List<int>.FindLastIndex
	|
	|-RVA: 0x2AB957C Offset: 0x2AB957C VA: 0x2AB957C
	|-List<Int32Enum>.FindLastIndex
	|
	|-RVA: 0x2ABC5F0 Offset: 0x2ABC5F0 VA: 0x2ABC5F0
	|-List<long>.FindLastIndex
	|
	|-RVA: 0x2ABF664 Offset: 0x2ABF664 VA: 0x2ABF664
	|-List<IntPtr>.FindLastIndex
	|
	|-RVA: 0x2AC2768 Offset: 0x2AC2768 VA: 0x2AC2768
	|-List<InterpretedFrameInfo>.FindLastIndex
	|
	|-RVA: 0x2AC57B0 Offset: 0x2AC57B0 VA: 0x2AC57B0
	|-List<object>.FindLastIndex
	|
	|-RVA: 0x2A4DD00 Offset: 0x2A4DD00 VA: 0x2A4DD00
	|-List<sbyte>.FindLastIndex
	|
	|-RVA: 0x2A50DB0 Offset: 0x2A50DB0 VA: 0x2A50DB0
	|-List<float>.FindLastIndex
	|
	|-RVA: 0x2A53E28 Offset: 0x2A53E28 VA: 0x2A53E28
	|-List<TimeSpan>.FindLastIndex
	|
	|-RVA: 0x2A56E9C Offset: 0x2A56E9C VA: 0x2A56E9C
	|-List<ushort>.FindLastIndex
	|
	|-RVA: 0x2A59F10 Offset: 0x2A59F10 VA: 0x2A59F10
	|-List<uint>.FindLastIndex
	|
	|-RVA: 0x2A5CF84 Offset: 0x2A5CF84 VA: 0x2A5CF84
	|-List<ulong>.FindLastIndex
	|
	|-RVA: 0x2A60088 Offset: 0x2A60088 VA: 0x2A60088
	|-List<ValueTuple<int, object>>.FindLastIndex
	|
	|-RVA: 0x2A633D8 Offset: 0x2A633D8 VA: 0x2A633D8
	|-List<ValueTuple<object, ValueTuple<object, int>>>.FindLastIndex
	|
	|-RVA: 0x2A66764 Offset: 0x2A66764 VA: 0x2A66764
	|-List<RangePositionInfo>.FindLastIndex
	|
	|-RVA: 0x28C414C Offset: 0x28C414C VA: 0x28C414C
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.FindLastIndex
	|
	|-RVA: 0x28C74A4 Offset: 0x28C74A4 VA: 0x28C74A4
	|-List<TexturePacker.SpriteData>.FindLastIndex
	|
	|-RVA: 0x28CAAA4 Offset: 0x28CAAA4 VA: 0x28CAAA4
	|-List<Settings.NotificationProfile>.FindLastIndex
	|
	|-RVA: 0x28CDE2C Offset: 0x28CDE2C VA: 0x28CDE2C
	|-List<AnimatorClipInfo>.FindLastIndex
	|
	|-RVA: 0x28D0F30 Offset: 0x28D0F30 VA: 0x28D0F30
	|-List<BeforeRenderHelper.OrderBlock>.FindLastIndex
	|
	|-RVA: 0x28D3FEC Offset: 0x28D3FEC VA: 0x28D3FEC
	|-List<Color32>.FindLastIndex
	|
	|-RVA: 0x28D719C Offset: 0x28D719C VA: 0x28D719C
	|-List<Color>.FindLastIndex
	|
	|-RVA: 0x28DA564 Offset: 0x28DA564 VA: 0x28DA564
	|-List<RaycastResult>.FindLastIndex
	|
	|-RVA: 0x28DD9F8 Offset: 0x28DD9F8 VA: 0x28DD9F8
	|-List<RenderGraphMutableResource>.FindLastIndex
	|
	|-RVA: 0x2935DD0 Offset: 0x2935DD0 VA: 0x2935DD0
	|-List<RenderGraphResource>.FindLastIndex
	|
	|-RVA: 0x29390DC Offset: 0x29390DC VA: 0x29390DC
	|-List<ContourVertex>.FindLastIndex
	|
	|-RVA: 0x293C678 Offset: 0x293C678 VA: 0x293C678
	|-List<ShadowUtility.Edge>.FindLastIndex
	|
	|-RVA: 0x293F9E8 Offset: 0x293F9E8 VA: 0x293F9E8
	|-List<GradientAlphaKey>.FindLastIndex
	|
	|-RVA: 0x2942D3C Offset: 0x2942D3C VA: 0x2942D3C
	|-List<GradientColorKey>.FindLastIndex
	|
	|-RVA: 0x29462D8 Offset: 0x29462D8 VA: 0x29462D8
	|-List<Matrix4x4>.FindLastIndex
	|
	|-RVA: 0x294967C Offset: 0x294967C VA: 0x294967C
	|-List<Playable>.FindLastIndex
	|
	|-RVA: 0x294C8DC Offset: 0x294C8DC VA: 0x294C8DC
	|-List<PlayableBinding>.FindLastIndex
	|
	|-RVA: 0x294FC1C Offset: 0x294FC1C VA: 0x294FC1C
	|-List<Quaternion>.FindLastIndex
	|
	|-RVA: 0x29797A4 Offset: 0x29797A4 VA: 0x29797A4
	|-List<RaycastHit2D>.FindLastIndex
	|
	|-RVA: 0x297CAD8 Offset: 0x297CAD8 VA: 0x297CAD8
	|-List<ShaderTagId>.FindLastIndex
	|
	|-RVA: 0x297FBE8 Offset: 0x297FBE8 VA: 0x297FBE8
	|-List<GlyphRect>.FindLastIndex
	|
	|-RVA: 0x2982F4C Offset: 0x2982F4C VA: 0x2982F4C
	|-List<AnimationOutputWeightProcessor.WeightInfo>.FindLastIndex
	|
	|-RVA: 0x2986514 Offset: 0x2986514 VA: 0x2986514
	|-List<IntervalTreeNode>.FindLastIndex
	|
	|-RVA: 0x2989AA8 Offset: 0x2989AA8 VA: 0x2989AA8
	|-List<IntervalTree.Entry<object>>.FindLastIndex
	|
	|-RVA: 0x298D03C Offset: 0x298D03C VA: 0x298D03C
	|-List<TimeNotificationBehaviour.NotificationEntry>.FindLastIndex
	|
	|-RVA: 0x2990460 Offset: 0x2990460 VA: 0x2990460
	|-List<UICharInfo>.FindLastIndex
	|
	|-RVA: 0x2993620 Offset: 0x2993620 VA: 0x2993620
	|-List<UILineInfo>.FindLastIndex
	|
	|-RVA: 0x2633434 Offset: 0x2633434 VA: 0x2633434
	|-List<UIVertex>.FindLastIndex
	|
	|-RVA: 0x2636A3C Offset: 0x2636A3C VA: 0x2636A3C
	|-List<UnitySynchronizationContext.WorkRequest>.FindLastIndex
	|
	|-RVA: 0x2639DB4 Offset: 0x2639DB4 VA: 0x2639DB4
	|-List<Vector2>.FindLastIndex
	|
	|-RVA: 0x263CF98 Offset: 0x263CF98 VA: 0x263CF98
	|-List<Vector3>.FindLastIndex
	|
	|-RVA: 0x26401F8 Offset: 0x26401F8 VA: 0x26401F8
	|-List<Vector4>.FindLastIndex
	|
	|-RVA: 0x264358C Offset: 0x264358C VA: 0x264358C
	|-List<paragraph>.FindLastIndex
	*/

	// RVA: -1 Offset: -1
	public void ForEach(Action<T> action) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E62728 Offset: 0x1E62728 VA: 0x1E62728
	|-List<BidStackData>.ForEach
	|
	|-RVA: 0x1E65A78 Offset: 0x1E65A78 VA: 0x1E65A78
	|-List<ButtonInfo>.ForEach
	|
	|-RVA: 0x2AC58BC Offset: 0x2AC58BC VA: 0x2AC58BC
	|-List<ChallengeData>.ForEach
	|-List<MainChallenge>.ForEach
	|-List<OptionalChallenge>.ForEach
	|-List<object>.ForEach
	|-List<string>.ForEach
	|-List<GameObject>.ForEach
	|-List<DebugUIHandlerPanel>.ForEach
	|
	|-RVA: 0x1E68E00 Offset: 0x1E68E00 VA: 0x1E68E00
	|-List<CandleChartData.CandleValue>.ForEach
	|
	|-RVA: 0x1E6C14C Offset: 0x1E6C14C VA: 0x1E6C14C
	|-List<DoubleVector2>.ForEach
	|
	|-RVA: 0x1E6F330 Offset: 0x1E6F330 VA: 0x1E6F330
	|-List<DoubleVector3>.ForEach
	|
	|-RVA: 0x29D48D0 Offset: 0x29D48D0 VA: 0x29D48D0
	|-List<MixedSeriesGenericValue>.ForEach
	|
	|-RVA: 0x29D7C00 Offset: 0x29D7C00 VA: 0x29D7C00
	|-List<ChosenLeague.ClubValue>.ForEach
	|
	|-RVA: 0x29DAD0C Offset: 0x29DAD0C VA: 0x29DAD0C
	|-List<CameraState.CustomBlendable>.ForEach
	|
	|-RVA: 0x29DDDBC Offset: 0x29DDDBC VA: 0x29DDDBC
	|-List<CinemachineClearShot.Pair>.ForEach
	|
	|-RVA: 0x29E0E30 Offset: 0x29E0E30 VA: 0x29E0E30
	|-List<CinemachineStateDrivenCamera.HashPair>.ForEach
	|
	|-RVA: 0x29E3FD0 Offset: 0x29E3FD0 VA: 0x29E3FD0
	|-List<CupTeamsInfo>.ForEach
	|
	|-RVA: 0x29E73E4 Offset: 0x29E73E4 VA: 0x29E73E4
	|-List<GifImageDesc>.ForEach
	|
	|-RVA: 0x29EA69C Offset: 0x29EA69C VA: 0x29EA69C
	|-List<LeagueWeekNumInfo>.ForEach
	|
	|-RVA: 0x29ED9E4 Offset: 0x29ED9E4 VA: 0x29ED9E4
	|-List<JsonPosition>.ForEach
	|
	|-RVA: 0x29B77E8 Offset: 0x29B77E8 VA: 0x29B77E8
	|-List<StructMultiKey<object, object>>.ForEach
	|
	|-RVA: 0x29BAB6C Offset: 0x29BAB6C VA: 0x29BAB6C
	|-List<BIHNode>.ForEach
	|
	|-RVA: 0x29BE104 Offset: 0x29BE104 VA: 0x29BE104
	|-List<DFNode>.ForEach
	|
	|-RVA: 0x29C13E0 Offset: 0x29C13E0 VA: 0x29C13E0
	|-List<HalfEdgeMesh.Face>.ForEach
	|
	|-RVA: 0x29C4728 Offset: 0x29C4728 VA: 0x29C4728
	|-List<HalfEdgeMesh.HalfEdge>.ForEach
	|
	|-RVA: 0x29C7CBC Offset: 0x29C7CBC VA: 0x29C7CBC
	|-List<HalfEdgeMesh.Vertex>.ForEach
	|
	|-RVA: 0x29CB014 Offset: 0x29CB014 VA: 0x29CB014
	|-List<StructuralConstraint>.ForEach
	|
	|-RVA: 0x29CE294 Offset: 0x29CE294 VA: 0x29CE294
	|-List<PlayerConcernDebug.ClubConcernCount>.ForEach
	|
	|-RVA: 0x29D1514 Offset: 0x29D1514 VA: 0x29D1514
	|-List<SQLiteConnection.IndexedColumn>.ForEach
	|
	|-RVA: 0x29F1CD0 Offset: 0x29F1CD0 VA: 0x29F1CD0
	|-List<bool>.ForEach
	|
	|-RVA: 0x29F4D74 Offset: 0x29F4D74 VA: 0x29F4D74
	|-List<byte>.ForEach
	|
	|-RVA: 0x29F7DF4 Offset: 0x29F7DF4 VA: 0x29F7DF4
	|-List<char>.ForEach
	|
	|-RVA: 0x29FAF00 Offset: 0x29FAF00 VA: 0x29FAF00
	|-List<DictionaryEntry>.ForEach
	|
	|-RVA: 0x29FE048 Offset: 0x29FE048 VA: 0x29FE048
	|-List<KeyValuePair<DateTime, object>>.ForEach
	|
	|-RVA: 0x2A01190 Offset: 0x2A01190 VA: 0x2A01190
	|-List<KeyValuePair<short, object>>.ForEach
	|
	|-RVA: 0x2A04240 Offset: 0x2A04240 VA: 0x2A04240
	|-List<KeyValuePair<int, byte>>.ForEach
	|
	|-RVA: 0x2A0734C Offset: 0x2A0734C VA: 0x2A0734C
	|-List<KeyValuePair<int, DateTime>>.ForEach
	|
	|-RVA: 0x2A0A3FC Offset: 0x2A0A3FC VA: 0x2A0A3FC
	|-List<KeyValuePair<int, short>>.ForEach
	|
	|-RVA: 0x2952E24 Offset: 0x2952E24 VA: 0x2952E24
	|-List<KeyValuePair<int, int>>.ForEach
	|
	|-RVA: 0x2955F30 Offset: 0x2955F30 VA: 0x2955F30
	|-List<KeyValuePair<int, object>>.ForEach
	|
	|-RVA: 0x2958FE0 Offset: 0x2958FE0 VA: 0x2958FE0
	|-List<KeyValuePair<int, float>>.ForEach
	|
	|-RVA: 0x295C0EC Offset: 0x295C0EC VA: 0x295C0EC
	|-List<KeyValuePair<object, object>>.ForEach
	|
	|-RVA: 0x295F234 Offset: 0x295F234 VA: 0x295F234
	|-List<KeyValuePair<object, float>>.ForEach
	|
	|-RVA: 0x29622E4 Offset: 0x29622E4 VA: 0x29622E4
	|-List<KeyValuePair<float, int>>.ForEach
	|
	|-RVA: 0x2965358 Offset: 0x2965358 VA: 0x2965358
	|-List<DateTime>.ForEach
	|
	|-RVA: 0x2968464 Offset: 0x2968464 VA: 0x2968464
	|-List<DateTimeOffset>.ForEach
	|
	|-RVA: 0x296B5AC Offset: 0x296B5AC VA: 0x296B5AC
	|-List<Decimal>.ForEach
	|
	|-RVA: 0x2AAD3E0 Offset: 0x2AAD3E0 VA: 0x2AAD3E0
	|-List<double>.ForEach
	|
	|-RVA: 0x2AB04F0 Offset: 0x2AB04F0 VA: 0x2AB04F0
	|-List<ZipGenericExtraField>.ForEach
	|
	|-RVA: 0x2AB35A0 Offset: 0x2AB35A0 VA: 0x2AB35A0
	|-List<short>.ForEach
	|
	|-RVA: 0x2AB6614 Offset: 0x2AB6614 VA: 0x2AB6614
	|-List<int>.ForEach
	|
	|-RVA: 0x2AB9688 Offset: 0x2AB9688 VA: 0x2AB9688
	|-List<Int32Enum>.ForEach
	|
	|-RVA: 0x2ABC6FC Offset: 0x2ABC6FC VA: 0x2ABC6FC
	|-List<long>.ForEach
	|
	|-RVA: 0x2ABF770 Offset: 0x2ABF770 VA: 0x2ABF770
	|-List<IntPtr>.ForEach
	|
	|-RVA: 0x2AC287C Offset: 0x2AC287C VA: 0x2AC287C
	|-List<InterpretedFrameInfo>.ForEach
	|
	|-RVA: 0x2A4DE14 Offset: 0x2A4DE14 VA: 0x2A4DE14
	|-List<sbyte>.ForEach
	|
	|-RVA: 0x2A50EBC Offset: 0x2A50EBC VA: 0x2A50EBC
	|-List<float>.ForEach
	|
	|-RVA: 0x2A53F34 Offset: 0x2A53F34 VA: 0x2A53F34
	|-List<TimeSpan>.ForEach
	|
	|-RVA: 0x2A56FA8 Offset: 0x2A56FA8 VA: 0x2A56FA8
	|-List<ushort>.ForEach
	|
	|-RVA: 0x2A5A01C Offset: 0x2A5A01C VA: 0x2A5A01C
	|-List<uint>.ForEach
	|
	|-RVA: 0x2A5D090 Offset: 0x2A5D090 VA: 0x2A5D090
	|-List<ulong>.ForEach
	|
	|-RVA: 0x2A6019C Offset: 0x2A6019C VA: 0x2A6019C
	|-List<ValueTuple<int, object>>.ForEach
	|
	|-RVA: 0x2A63520 Offset: 0x2A63520 VA: 0x2A63520
	|-List<ValueTuple<object, ValueTuple<object, int>>>.ForEach
	|
	|-RVA: 0x2A66878 Offset: 0x2A66878 VA: 0x2A66878
	|-List<RangePositionInfo>.ForEach
	|
	|-RVA: 0x28C4260 Offset: 0x28C4260 VA: 0x28C4260
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.ForEach
	|
	|-RVA: 0x28C75E8 Offset: 0x28C75E8 VA: 0x28C75E8
	|-List<TexturePacker.SpriteData>.ForEach
	|
	|-RVA: 0x28CABF8 Offset: 0x28CABF8 VA: 0x28CABF8
	|-List<Settings.NotificationProfile>.ForEach
	|
	|-RVA: 0x28CDF38 Offset: 0x28CDF38 VA: 0x28CDF38
	|-List<AnimatorClipInfo>.ForEach
	|
	|-RVA: 0x28D1044 Offset: 0x28D1044 VA: 0x28D1044
	|-List<BeforeRenderHelper.OrderBlock>.ForEach
	|
	|-RVA: 0x28D40F8 Offset: 0x28D40F8 VA: 0x28D40F8
	|-List<Color32>.ForEach
	|
	|-RVA: 0x28D72B4 Offset: 0x28D72B4 VA: 0x28D72B4
	|-List<Color>.ForEach
	|
	|-RVA: 0x28DA6B0 Offset: 0x28DA6B0 VA: 0x28DA6B0
	|-List<RaycastResult>.ForEach
	|
	|-RVA: 0x28DDB2C Offset: 0x28DDB2C VA: 0x28DDB2C
	|-List<RenderGraphMutableResource>.ForEach
	|
	|-RVA: 0x2935EDC Offset: 0x2935EDC VA: 0x2935EDC
	|-List<RenderGraphResource>.ForEach
	|
	|-RVA: 0x2939224 Offset: 0x2939224 VA: 0x2939224
	|-List<ContourVertex>.ForEach
	|
	|-RVA: 0x293C7C0 Offset: 0x293C7C0 VA: 0x293C7C0
	|-List<ShadowUtility.Edge>.ForEach
	|
	|-RVA: 0x293FAFC Offset: 0x293FAFC VA: 0x293FAFC
	|-List<GradientAlphaKey>.ForEach
	|
	|-RVA: 0x2942E84 Offset: 0x2942E84 VA: 0x2942E84
	|-List<GradientColorKey>.ForEach
	|
	|-RVA: 0x294641C Offset: 0x294641C VA: 0x294641C
	|-List<Matrix4x4>.ForEach
	|
	|-RVA: 0x2949790 Offset: 0x2949790 VA: 0x2949790
	|-List<Playable>.ForEach
	|
	|-RVA: 0x294CA10 Offset: 0x294CA10 VA: 0x294CA10
	|-List<PlayableBinding>.ForEach
	|
	|-RVA: 0x294FD34 Offset: 0x294FD34 VA: 0x294FD34
	|-List<Quaternion>.ForEach
	|
	|-RVA: 0x29798EC Offset: 0x29798EC VA: 0x29798EC
	|-List<RaycastHit2D>.ForEach
	|
	|-RVA: 0x297CBE4 Offset: 0x297CBE4 VA: 0x297CBE4
	|-List<ShaderTagId>.ForEach
	|
	|-RVA: 0x297FCFC Offset: 0x297FCFC VA: 0x297FCFC
	|-List<GlyphRect>.ForEach
	|
	|-RVA: 0x2983094 Offset: 0x2983094 VA: 0x2983094
	|-List<AnimationOutputWeightProcessor.WeightInfo>.ForEach
	|
	|-RVA: 0x298665C Offset: 0x298665C VA: 0x298665C
	|-List<IntervalTreeNode>.ForEach
	|
	|-RVA: 0x2989BF0 Offset: 0x2989BF0 VA: 0x2989BF0
	|-List<IntervalTree.Entry<object>>.ForEach
	|
	|-RVA: 0x298D184 Offset: 0x298D184 VA: 0x298D184
	|-List<TimeNotificationBehaviour.NotificationEntry>.ForEach
	|
	|-RVA: 0x2990580 Offset: 0x2990580 VA: 0x2990580
	|-List<UICharInfo>.ForEach
	|
	|-RVA: 0x2993734 Offset: 0x2993734 VA: 0x2993734
	|-List<UILineInfo>.ForEach
	|
	|-RVA: 0x2633580 Offset: 0x2633580 VA: 0x2633580
	|-List<UIVertex>.ForEach
	|
	|-RVA: 0x2636B84 Offset: 0x2636B84 VA: 0x2636B84
	|-List<UnitySynchronizationContext.WorkRequest>.ForEach
	|
	|-RVA: 0x2639EC8 Offset: 0x2639EC8 VA: 0x2639EC8
	|-List<Vector2>.ForEach
	|
	|-RVA: 0x263D0B8 Offset: 0x263D0B8 VA: 0x263D0B8
	|-List<Vector3>.ForEach
	|
	|-RVA: 0x2640310 Offset: 0x2640310 VA: 0x2640310
	|-List<Vector4>.ForEach
	|
	|-RVA: 0x26436D4 Offset: 0x26436D4 VA: 0x26436D4
	|-List<paragraph>.ForEach
	*/

	// RVA: -1 Offset: -1
	public List.Enumerator<T> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2AC5A24 Offset: 0x2AC5A24 VA: 0x2AC5A24
	|-List<Assist>.GetEnumerator
	|-List<AwardsContainer>.GetEnumerator
	|-List<BalanceSheet>.GetEnumerator
	|-List<BillboardText>.GetEnumerator
	|-List<ChosenLeague>.GetEnumerator
	|-List<CinemachineCollider.VcamExtraState>.GetEnumerator
	|-List<Club.PlayedFixtureDetails>.GetEnumerator
	|-List<ClubScheduleInfo>.GetEnumerator
	|-List<ConsoleCommand>.GetEnumerator
	|-List<ContinentalComp>.GetEnumerator
	|-List<Cup.CupBallNumberInfo>.GetEnumerator
	|-List<Cup>.GetEnumerator
	|-List<CupGroup>.GetEnumerator
	|-List<EZThread.EZThreadRunner>.GetEnumerator
	|-List<ES2AutoSave>.GetEnumerator
	|-List<ES2AutoSaveComponentInfo>.GetEnumerator
	|-List<FacilityLevel>.GetEnumerator
	|-List<FacilityUnlock>.GetEnumerator
	|-List<Fixture>.GetEnumerator
	|-List<FixtureSet>.GetEnumerator
	|-List<GameEvent>.GetEnumerator
	|-List<Goal>.GetEnumerator
	|-List<Participant>.GetEnumerator
	|-List<InjuredPlayer>.GetEnumerator
	|-List<Injury>.GetEnumerator
	|-List<LeagueData>.GetEnumerator
	|-List<LoanBid>.GetEnumerator
	|-List<LoanProfile>.GetEnumerator
	|-List<ManagerTrait>.GetEnumerator
	|-List<MatchEditor.EditorFlagData>.GetEnumerator
	|-List<Message>.GetEnumerator
	|-List<MessageResponse>.GetEnumerator
	|-List<MessageResponseRow>.GetEnumerator
	|-List<CType>.GetEnumerator
	|-List<CandidateFunctionMember>.GetEnumerator
	|-List<UdConvInfo>.GetEnumerator
	|-List<Name>.GetEnumerator
	|-List<IXmlNode>.GetEnumerator
	|-List<PathFilter>.GetEnumerator
	|-List<QueryExpression>.GetEnumerator
	|-List<JsonSerializerInternalReader.CreatorPropertyContext>.GetEnumerator
	|-List<SerializationCallback>.GetEnumerator
	|-List<SerializationErrorCallback>.GetEnumerator
	|-List<IObiJobHandle>.GetEnumerator
	|-List<ObiActor>.GetEnumerator
	|-List<ObiAerodynamicConstraintsBatch>.GetEnumerator
	|-List<ObiBendConstraintsBatch>.GetEnumerator
	|-List<ObiBendTwistConstraintsBatch>.GetEnumerator
	|-List<ObiChainConstraintsBatch>.GetEnumerator
	|-List<ObiColliderHandle>.GetEnumerator
	|-List<ObiCollisionMaterialHandle>.GetEnumerator
	|-List<ObiDistanceConstraintsBatch>.GetEnumerator
	|-List<ObiParticleGroup>.GetEnumerator
	|-List<ObiRigidbodyHandle>.GetEnumerator
	|-List<ObiShapeMatchingConstraintsBatch>.GetEnumerator
	|-List<ObiSolver>.GetEnumerator
	|-List<ObiStretchShearConstraintsBatch>.GetEnumerator
	|-List<ObiTetherConstraintsBatch>.GetEnumerator
	|-List<ObiVolumeConstraintsBatch>.GetEnumerator
	|-List<PlayerAnimationData.ClipData>.GetEnumerator
	|-List<PlayerAwardContainer>.GetEnumerator
	|-List<PlayerConcern>.GetEnumerator
	|-List<PlayerData>.GetEnumerator
	|-List<PlayerForBestTeam>.GetEnumerator
	|-List<PlayerTrainingAttributeReport>.GetEnumerator
	|-List<PromoAdDatum>.GetEnumerator
	|-List<PromotionLog>.GetEnumerator
	|-List<PurchasedShopItem>.GetEnumerator
	|-List<RatingBanding>.GetEnumerator
	|-List<SQLiteCommand.Binding>.GetEnumerator
	|-List<SQLiteConnection.ColumnInfo>.GetEnumerator
	|-List<TableMapping.Column>.GetEnumerator
	|-List<ScoutSearch>.GetEnumerator
	|-List<ScoutSearchPlayer>.GetEnumerator
	|-List<SignedUrlPassBack>.GetEnumerator
	|-List<JSONNode>.GetEnumerator
	|-List<Sub>.GetEnumerator
	|-List<Action<bool>>.GetEnumerator
	|-List<HashSet<int>>.GetEnumerator
	|-List<List<object>>.GetEnumerator
	|-List<DataColumn>.GetEnumerator
	|-List<DataRelation>.GetEnumerator
	|-List<DataRow>.GetEnumerator
	|-List<DataTable>.GetEnumerator
	|-List<Index>.GetEnumerator
	|-List<ZipArchiveEntry>.GetEnumerator
	|-List<BranchLabel>.GetEnumerator
	|-List<ByRefUpdater>.GetEnumerator
	|-List<LabelScopeInfo>.GetEnumerator
	|-List<NameValueHeaderValue>.GetEnumerator
	|-List<RangeItemHeaderValue>.GetEnumerator
	|-List<IPAddress>.GetEnumerator
	|-List<MonoChunkStream.Chunk>.GetEnumerator
	|-List<WebConnection>.GetEnumerator
	|-List<WebConnectionGroup>.GetEnumerator
	|-List<EventInfo>.GetEnumerator
	|-List<MemberInfo>.GetEnumerator
	|-List<X509CertificateImpl>.GetEnumerator
	|-List<string>.GetEnumerator
	|-List<Thread>.GetEnumerator
	|-List<Type>.GetEnumerator
	|-List<XmlReflectionMember>.GetEnumerator
	|-List<XmlQualifiedName>.GetEnumerator
	|-List<Transfer>.GetEnumerator
	|-List<TransferBid>.GetEnumerator
	|-List<TransferTier>.GetEnumerator
	|-List<TransferWindow>.GetEnumerator
	|-List<Turn>.GetEnumerator
	|-List<JSONNode>.GetEnumerator
	|-List<ScheduledNotification>.GetEnumerator
	|-List<AndroidJavaObject>.GetEnumerator
	|-List<Animator>.GetEnumerator
	|-List<Collider>.GetEnumerator
	|-List<Component>.GetEnumerator
	|-List<PersistentCall>.GetEnumerator
	|-List<IAnimationWindowPreview>.GetEnumerator
	|-List<Light2D>.GetEnumerator
	|-List<GUILayoutEntry>.GetEnumerator
	|-List<GameObject>.GetEnumerator
	|-List<ISubsystem>.GetEnumerator
	|-List<ISubsystemDescriptor>.GetEnumerator
	|-List<ISubsystemDescriptorImpl>.GetEnumerator
	|-List<MaterialPropertyBlock>.GetEnumerator
	|-List<Mesh>.GetEnumerator
	|-List<ProductDescription>.GetEnumerator
	|-List<GooglePurchase>.GetEnumerator
	|-List<DebugUI.Panel>.GetEnumerator
	|-List<DebugUIHandlerIndirectToggle>.GetEnumerator
	|-List<DebugUIHandlerValue>.GetEnumerator
	|-List<DebugUIPrefabBundle>.GetEnumerator
	|-List<ScriptableRendererFeature>.GetEnumerator
	|-List<Volume>.GetEnumerator
	|-List<VolumeComponent>.GetEnumerator
	|-List<ScriptableObject>.GetEnumerator
	|-List<Texture2D>.GetEnumerator
	|-List<RuntimeElement>.GetEnumerator
	|-List<TimelineClip>.GetEnumerator
	|-List<Transform>.GetEnumerator
	|-List<cMatch.CapturedDecisionData>.GetEnumerator
	|-List<cNearest>.GetEnumerator
	|-List<cPlayer>.GetEnumerator
	|-List<cPlayerAction>.GetEnumerator
	|-List<cPlayerAnimation>.GetEnumerator
	|-List<cPlayerSpecificDecisionData>.GetEnumerator
	|-List<cPlayerState>.GetEnumerator
	|-List<cState>.GetEnumerator
	|-List<ModifierSpec>.GetEnumerator
	|-List<object>.GetEnumerator
	|-List<MethodInfo>.GetEnumerator
	|-List<ExceptionDispatchInfo>.GetEnumerator
	|-List<IContextProperty>.GetEnumerator
	|-List<IAsyncLocal>.GetEnumerator
	|-List<Task>.GetEnumerator
	|-List<TypeIdentifier>.GetEnumerator
	|
	|-RVA: 0x29D7D68 Offset: 0x29D7D68 VA: 0x29D7D68
	|-List<ChosenLeague.ClubValue>.GetEnumerator
	|
	|-RVA: 0x29E4160 Offset: 0x29E4160 VA: 0x29E4160
	|-List<CupTeamsInfo>.GetEnumerator
	|
	|-RVA: 0x29EDB78 Offset: 0x29EDB78 VA: 0x29EDB78
	|-List<JsonPosition>.GetEnumerator
	|
	|-RVA: 0x29C1548 Offset: 0x29C1548 VA: 0x29C1548
	|-List<HalfEdgeMesh.Face>.GetEnumerator
	|
	|-RVA: 0x2AB97F0 Offset: 0x2AB97F0 VA: 0x2AB97F0
	|-List<PlayerAnimation>.GetEnumerator
	|-List<SeFixtureInfo.AttributeType>.GetEnumerator
	|-List<SeFixtureInfo.TacticsInstType>.GetEnumerator
	|-List<Training.TrainingSession>.GetEnumerator
	|-List<ePlayerSquadStatus>.GetEnumerator
	|-List<Int32Enum>.GetEnumerator
	|
	|-RVA: 0x29CE418 Offset: 0x29CE418 VA: 0x29CE418
	|-List<PlayerConcernDebug.ClubConcernCount>.GetEnumerator
	|
	|-RVA: 0x29F4EE0 Offset: 0x29F4EE0 VA: 0x29F4EE0
	|-List<byte>.GetEnumerator
	|
	|-RVA: 0x29560AC Offset: 0x29560AC VA: 0x29560AC
	|-List<KeyValuePair<int, GameObject>>.GetEnumerator
	|-List<KeyValuePair<int, object>>.GetEnumerator
	|
	|-RVA: 0x295F3B0 Offset: 0x295F3B0 VA: 0x295F3B0
	|-List<KeyValuePair<string, float>>.GetEnumerator
	|-List<KeyValuePair<object, float>>.GetEnumerator
	|
	|-RVA: 0x2AAD548 Offset: 0x2AAD548 VA: 0x2AAD548
	|-List<double>.GetEnumerator
	|
	|-RVA: 0x2AB066C Offset: 0x2AB066C VA: 0x2AB066C
	|-List<ZipGenericExtraField>.GetEnumerator
	|
	|-RVA: 0x2AB3708 Offset: 0x2AB3708 VA: 0x2AB3708
	|-List<short>.GetEnumerator
	|
	|-RVA: 0x2AB677C Offset: 0x2AB677C VA: 0x2AB677C
	|-List<int>.GetEnumerator
	|
	|-RVA: 0x2A51024 Offset: 0x2A51024 VA: 0x2A51024
	|-List<float>.GetEnumerator
	|
	|-RVA: 0x2A636B4 Offset: 0x2A636B4 VA: 0x2A636B4
	|-List<ValueTuple<object, ValueTuple<Type, int>>>.GetEnumerator
	|-List<ValueTuple<object, ValueTuple<object, int>>>.GetEnumerator
	|
	|-RVA: 0x28CAD90 Offset: 0x28CAD90 VA: 0x28CAD90
	|-List<Settings.NotificationProfile>.GetEnumerator
	|
	|-RVA: 0x28DDCB8 Offset: 0x28DDCB8 VA: 0x28DDCB8
	|-List<RenderGraphMutableResource>.GetEnumerator
	|
	|-RVA: 0x2936044 Offset: 0x2936044 VA: 0x2936044
	|-List<RenderGraphResource>.GetEnumerator
	|
	|-RVA: 0x263A044 Offset: 0x263A044 VA: 0x263A044
	|-List<Vector2>.GetEnumerator
	|
	|-RVA: 0x1E628BC Offset: 0x1E628BC VA: 0x1E628BC
	|-List<BidStackData>.GetEnumerator
	|
	|-RVA: 0x1E65BF4 Offset: 0x1E65BF4 VA: 0x1E65BF4
	|-List<ButtonInfo>.GetEnumerator
	|
	|-RVA: 0x1E68F94 Offset: 0x1E68F94 VA: 0x1E68F94
	|-List<CandleChartData.CandleValue>.GetEnumerator
	|
	|-RVA: 0x1E6C2C8 Offset: 0x1E6C2C8 VA: 0x1E6C2C8
	|-List<DoubleVector2>.GetEnumerator
	|
	|-RVA: 0x1E6F4B0 Offset: 0x1E6F4B0 VA: 0x1E6F4B0
	|-List<DoubleVector3>.GetEnumerator
	|
	|-RVA: 0x29D4A68 Offset: 0x29D4A68 VA: 0x29D4A68
	|-List<MixedSeriesGenericValue>.GetEnumerator
	|
	|-RVA: 0x29DAE88 Offset: 0x29DAE88 VA: 0x29DAE88
	|-List<CameraState.CustomBlendable>.GetEnumerator
	|
	|-RVA: 0x29DDF24 Offset: 0x29DDF24 VA: 0x29DDF24
	|-List<CinemachineClearShot.Pair>.GetEnumerator
	|
	|-RVA: 0x29E0F98 Offset: 0x29E0F98 VA: 0x29E0F98
	|-List<CinemachineStateDrivenCamera.HashPair>.GetEnumerator
	|
	|-RVA: 0x29E7578 Offset: 0x29E7578 VA: 0x29E7578
	|-List<GifImageDesc>.GetEnumerator
	|
	|-RVA: 0x29EA804 Offset: 0x29EA804 VA: 0x29EA804
	|-List<LeagueWeekNumInfo>.GetEnumerator
	|
	|-RVA: 0x29B7964 Offset: 0x29B7964 VA: 0x29B7964
	|-List<StructMultiKey<object, object>>.GetEnumerator
	|
	|-RVA: 0x29BAD00 Offset: 0x29BAD00 VA: 0x29BAD00
	|-List<BIHNode>.GetEnumerator
	|
	|-RVA: 0x29BE298 Offset: 0x29BE298 VA: 0x29BE298
	|-List<DFNode>.GetEnumerator
	|
	|-RVA: 0x29C48BC Offset: 0x29C48BC VA: 0x29C48BC
	|-List<HalfEdgeMesh.HalfEdge>.GetEnumerator
	|
	|-RVA: 0x29C7E50 Offset: 0x29C7E50 VA: 0x29C7E50
	|-List<HalfEdgeMesh.Vertex>.GetEnumerator
	|
	|-RVA: 0x29CB190 Offset: 0x29CB190 VA: 0x29CB190
	|-List<StructuralConstraint>.GetEnumerator
	|
	|-RVA: 0x29D1690 Offset: 0x29D1690 VA: 0x29D1690
	|-List<SQLiteConnection.IndexedColumn>.GetEnumerator
	|
	|-RVA: 0x29F1E3C Offset: 0x29F1E3C VA: 0x29F1E3C
	|-List<bool>.GetEnumerator
	|
	|-RVA: 0x29F7F5C Offset: 0x29F7F5C VA: 0x29F7F5C
	|-List<char>.GetEnumerator
	|
	|-RVA: 0x29FB07C Offset: 0x29FB07C VA: 0x29FB07C
	|-List<DictionaryEntry>.GetEnumerator
	|
	|-RVA: 0x29FE1C4 Offset: 0x29FE1C4 VA: 0x29FE1C4
	|-List<KeyValuePair<DateTime, object>>.GetEnumerator
	|
	|-RVA: 0x2A0130C Offset: 0x2A0130C VA: 0x2A0130C
	|-List<KeyValuePair<short, object>>.GetEnumerator
	|
	|-RVA: 0x2A043A8 Offset: 0x2A043A8 VA: 0x2A043A8
	|-List<KeyValuePair<int, byte>>.GetEnumerator
	|
	|-RVA: 0x2A074C8 Offset: 0x2A074C8 VA: 0x2A074C8
	|-List<KeyValuePair<int, DateTime>>.GetEnumerator
	|
	|-RVA: 0x2A0A564 Offset: 0x2A0A564 VA: 0x2A0A564
	|-List<KeyValuePair<int, short>>.GetEnumerator
	|
	|-RVA: 0x2952F8C Offset: 0x2952F8C VA: 0x2952F8C
	|-List<KeyValuePair<int, int>>.GetEnumerator
	|
	|-RVA: 0x2959148 Offset: 0x2959148 VA: 0x2959148
	|-List<KeyValuePair<int, float>>.GetEnumerator
	|
	|-RVA: 0x295C268 Offset: 0x295C268 VA: 0x295C268
	|-List<KeyValuePair<object, object>>.GetEnumerator
	|
	|-RVA: 0x296244C Offset: 0x296244C VA: 0x296244C
	|-List<KeyValuePair<float, int>>.GetEnumerator
	|
	|-RVA: 0x29654C0 Offset: 0x29654C0 VA: 0x29654C0
	|-List<DateTime>.GetEnumerator
	|
	|-RVA: 0x29685E0 Offset: 0x29685E0 VA: 0x29685E0
	|-List<DateTimeOffset>.GetEnumerator
	|
	|-RVA: 0x296B728 Offset: 0x296B728 VA: 0x296B728
	|-List<Decimal>.GetEnumerator
	|
	|-RVA: 0x2ABC864 Offset: 0x2ABC864 VA: 0x2ABC864
	|-List<long>.GetEnumerator
	|
	|-RVA: 0x2ABF8D8 Offset: 0x2ABF8D8 VA: 0x2ABF8D8
	|-List<IntPtr>.GetEnumerator
	|
	|-RVA: 0x2AC29F8 Offset: 0x2AC29F8 VA: 0x2AC29F8
	|-List<InterpretedFrameInfo>.GetEnumerator
	|
	|-RVA: 0x2A4DF80 Offset: 0x2A4DF80 VA: 0x2A4DF80
	|-List<sbyte>.GetEnumerator
	|
	|-RVA: 0x2A5409C Offset: 0x2A5409C VA: 0x2A5409C
	|-List<TimeSpan>.GetEnumerator
	|
	|-RVA: 0x2A57110 Offset: 0x2A57110 VA: 0x2A57110
	|-List<ushort>.GetEnumerator
	|
	|-RVA: 0x2A5A184 Offset: 0x2A5A184 VA: 0x2A5A184
	|-List<uint>.GetEnumerator
	|
	|-RVA: 0x2A5D1F8 Offset: 0x2A5D1F8 VA: 0x2A5D1F8
	|-List<ulong>.GetEnumerator
	|
	|-RVA: 0x2A60318 Offset: 0x2A60318 VA: 0x2A60318
	|-List<ValueTuple<int, object>>.GetEnumerator
	|
	|-RVA: 0x2A669F4 Offset: 0x2A669F4 VA: 0x2A669F4
	|-List<RangePositionInfo>.GetEnumerator
	|
	|-RVA: 0x28C43DC Offset: 0x28C43DC VA: 0x28C43DC
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.GetEnumerator
	|
	|-RVA: 0x28C777C Offset: 0x28C777C VA: 0x28C777C
	|-List<TexturePacker.SpriteData>.GetEnumerator
	|
	|-RVA: 0x28CE0A0 Offset: 0x28CE0A0 VA: 0x28CE0A0
	|-List<AnimatorClipInfo>.GetEnumerator
	|
	|-RVA: 0x28D11C0 Offset: 0x28D11C0 VA: 0x28D11C0
	|-List<BeforeRenderHelper.OrderBlock>.GetEnumerator
	|
	|-RVA: 0x28D4260 Offset: 0x28D4260 VA: 0x28D4260
	|-List<Color32>.GetEnumerator
	|
	|-RVA: 0x28D7434 Offset: 0x28D7434 VA: 0x28D7434
	|-List<Color>.GetEnumerator
	|
	|-RVA: 0x28DA848 Offset: 0x28DA848 VA: 0x28DA848
	|-List<RaycastResult>.GetEnumerator
	|
	|-RVA: 0x29393B8 Offset: 0x29393B8 VA: 0x29393B8
	|-List<ContourVertex>.GetEnumerator
	|
	|-RVA: 0x293C954 Offset: 0x293C954 VA: 0x293C954
	|-List<ShadowUtility.Edge>.GetEnumerator
	|
	|-RVA: 0x293FC78 Offset: 0x293FC78 VA: 0x293FC78
	|-List<GradientAlphaKey>.GetEnumerator
	|
	|-RVA: 0x2943018 Offset: 0x2943018 VA: 0x2943018
	|-List<GradientColorKey>.GetEnumerator
	|
	|-RVA: 0x29465B0 Offset: 0x29465B0 VA: 0x29465B0
	|-List<Matrix4x4>.GetEnumerator
	|
	|-RVA: 0x294990C Offset: 0x294990C VA: 0x294990C
	|-List<Playable>.GetEnumerator
	|
	|-RVA: 0x294CB94 Offset: 0x294CB94 VA: 0x294CB94
	|-List<PlayableBinding>.GetEnumerator
	|
	|-RVA: 0x294FEB4 Offset: 0x294FEB4 VA: 0x294FEB4
	|-List<Quaternion>.GetEnumerator
	|
	|-RVA: 0x2979A80 Offset: 0x2979A80 VA: 0x2979A80
	|-List<RaycastHit2D>.GetEnumerator
	|
	|-RVA: 0x297CD4C Offset: 0x297CD4C VA: 0x297CD4C
	|-List<ShaderTagId>.GetEnumerator
	|
	|-RVA: 0x297FE78 Offset: 0x297FE78 VA: 0x297FE78
	|-List<GlyphRect>.GetEnumerator
	|
	|-RVA: 0x2983228 Offset: 0x2983228 VA: 0x2983228
	|-List<AnimationOutputWeightProcessor.WeightInfo>.GetEnumerator
	|
	|-RVA: 0x29867F0 Offset: 0x29867F0 VA: 0x29867F0
	|-List<IntervalTreeNode>.GetEnumerator
	|
	|-RVA: 0x2989D84 Offset: 0x2989D84 VA: 0x2989D84
	|-List<IntervalTree.Entry<object>>.GetEnumerator
	|
	|-RVA: 0x298D318 Offset: 0x298D318 VA: 0x298D318
	|-List<TimeNotificationBehaviour.NotificationEntry>.GetEnumerator
	|
	|-RVA: 0x2990700 Offset: 0x2990700 VA: 0x2990700
	|-List<UICharInfo>.GetEnumerator
	|
	|-RVA: 0x29938B0 Offset: 0x29938B0 VA: 0x29938B0
	|-List<UILineInfo>.GetEnumerator
	|
	|-RVA: 0x2633718 Offset: 0x2633718 VA: 0x2633718
	|-List<UIVertex>.GetEnumerator
	|
	|-RVA: 0x2636D18 Offset: 0x2636D18 VA: 0x2636D18
	|-List<UnitySynchronizationContext.WorkRequest>.GetEnumerator
	|
	|-RVA: 0x263D238 Offset: 0x263D238 VA: 0x263D238
	|-List<Vector3>.GetEnumerator
	|
	|-RVA: 0x2640490 Offset: 0x2640490 VA: 0x2640490
	|-List<Vector4>.GetEnumerator
	|
	|-RVA: 0x2643868 Offset: 0x2643868 VA: 0x2643868
	|-List<paragraph>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 16
	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E62918 Offset: 0x1E62918 VA: 0x1E62918
	|-List<BidStackData>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x1E65C44 Offset: 0x1E65C44 VA: 0x1E65C44
	|-List<ButtonInfo>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x1E68FF0 Offset: 0x1E68FF0 VA: 0x1E68FF0
	|-List<CandleChartData.CandleValue>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x1E6C318 Offset: 0x1E6C318 VA: 0x1E6C318
	|-List<DoubleVector2>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x1E6F510 Offset: 0x1E6F510 VA: 0x1E6F510
	|-List<DoubleVector3>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x29D4AD4 Offset: 0x29D4AD4 VA: 0x29D4AD4
	|-List<MixedSeriesGenericValue>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x29D7DBC Offset: 0x29D7DBC VA: 0x29D7DBC
	|-List<ChosenLeague.ClubValue>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x29DAED8 Offset: 0x29DAED8 VA: 0x29DAED8
	|-List<CameraState.CustomBlendable>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x29DDF78 Offset: 0x29DDF78 VA: 0x29DDF78
	|-List<CinemachineClearShot.Pair>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x29E0FEC Offset: 0x29E0FEC VA: 0x29E0FEC
	|-List<CinemachineStateDrivenCamera.HashPair>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x29E41B4 Offset: 0x29E41B4 VA: 0x29E41B4
	|-List<CupTeamsInfo>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x29E75D4 Offset: 0x29E75D4 VA: 0x29E75D4
	|-List<GifImageDesc>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x29EA858 Offset: 0x29EA858 VA: 0x29EA858
	|-List<LeagueWeekNumInfo>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x29EDBD8 Offset: 0x29EDBD8 VA: 0x29EDBD8
	|-List<JsonPosition>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x29B79B4 Offset: 0x29B79B4 VA: 0x29B79B4
	|-List<StructMultiKey<object, object>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x29BAD60 Offset: 0x29BAD60 VA: 0x29BAD60
	|-List<BIHNode>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x29BE304 Offset: 0x29BE304 VA: 0x29BE304
	|-List<DFNode>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x29C159C Offset: 0x29C159C VA: 0x29C159C
	|-List<HalfEdgeMesh.Face>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x29C491C Offset: 0x29C491C VA: 0x29C491C
	|-List<HalfEdgeMesh.HalfEdge>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x29C7EB0 Offset: 0x29C7EB0 VA: 0x29C7EB0
	|-List<HalfEdgeMesh.Vertex>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x29CB1E0 Offset: 0x29CB1E0 VA: 0x29CB1E0
	|-List<StructuralConstraint>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x29CE474 Offset: 0x29CE474 VA: 0x29CE474
	|-List<PlayerConcernDebug.ClubConcernCount>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2AC5A78 Offset: 0x2AC5A78 VA: 0x2AC5A78
	|-List<RatingBanding>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|-List<object>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x29D16E0 Offset: 0x29D16E0 VA: 0x29D16E0
	|-List<SQLiteConnection.IndexedColumn>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x29F1E90 Offset: 0x29F1E90 VA: 0x29F1E90
	|-List<bool>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x29F4F34 Offset: 0x29F4F34 VA: 0x29F4F34
	|-List<byte>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x29F7FB0 Offset: 0x29F7FB0 VA: 0x29F7FB0
	|-List<char>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x29FB0CC Offset: 0x29FB0CC VA: 0x29FB0CC
	|-List<DictionaryEntry>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x29FE214 Offset: 0x29FE214 VA: 0x29FE214
	|-List<KeyValuePair<DateTime, object>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2A0135C Offset: 0x2A0135C VA: 0x2A0135C
	|-List<KeyValuePair<short, object>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2A043FC Offset: 0x2A043FC VA: 0x2A043FC
	|-List<KeyValuePair<int, byte>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2A07518 Offset: 0x2A07518 VA: 0x2A07518
	|-List<KeyValuePair<int, DateTime>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2A0A5B8 Offset: 0x2A0A5B8 VA: 0x2A0A5B8
	|-List<KeyValuePair<int, short>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2952FE0 Offset: 0x2952FE0 VA: 0x2952FE0
	|-List<KeyValuePair<int, int>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x29560FC Offset: 0x29560FC VA: 0x29560FC
	|-List<KeyValuePair<int, object>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x295919C Offset: 0x295919C VA: 0x295919C
	|-List<KeyValuePair<int, float>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x295C2B8 Offset: 0x295C2B8 VA: 0x295C2B8
	|-List<KeyValuePair<object, object>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x295F400 Offset: 0x295F400 VA: 0x295F400
	|-List<KeyValuePair<object, float>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x29624A0 Offset: 0x29624A0 VA: 0x29624A0
	|-List<KeyValuePair<float, int>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2965514 Offset: 0x2965514 VA: 0x2965514
	|-List<DateTime>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2968630 Offset: 0x2968630 VA: 0x2968630
	|-List<DateTimeOffset>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x296B778 Offset: 0x296B778 VA: 0x296B778
	|-List<Decimal>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2AAD59C Offset: 0x2AAD59C VA: 0x2AAD59C
	|-List<double>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2AB06BC Offset: 0x2AB06BC VA: 0x2AB06BC
	|-List<ZipGenericExtraField>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2AB375C Offset: 0x2AB375C VA: 0x2AB375C
	|-List<short>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2AB67D0 Offset: 0x2AB67D0 VA: 0x2AB67D0
	|-List<int>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2AB9844 Offset: 0x2AB9844 VA: 0x2AB9844
	|-List<Int32Enum>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2ABC8B8 Offset: 0x2ABC8B8 VA: 0x2ABC8B8
	|-List<long>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2ABF92C Offset: 0x2ABF92C VA: 0x2ABF92C
	|-List<IntPtr>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2AC2A48 Offset: 0x2AC2A48 VA: 0x2AC2A48
	|-List<InterpretedFrameInfo>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2A4DFD4 Offset: 0x2A4DFD4 VA: 0x2A4DFD4
	|-List<sbyte>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2A51078 Offset: 0x2A51078 VA: 0x2A51078
	|-List<float>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2A540F0 Offset: 0x2A540F0 VA: 0x2A540F0
	|-List<TimeSpan>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2A57164 Offset: 0x2A57164 VA: 0x2A57164
	|-List<ushort>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2A5A1D8 Offset: 0x2A5A1D8 VA: 0x2A5A1D8
	|-List<uint>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2A5D24C Offset: 0x2A5D24C VA: 0x2A5D24C
	|-List<ulong>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2A60368 Offset: 0x2A60368 VA: 0x2A60368
	|-List<ValueTuple<int, object>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2A63714 Offset: 0x2A63714 VA: 0x2A63714
	|-List<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2A66A44 Offset: 0x2A66A44 VA: 0x2A66A44
	|-List<RangePositionInfo>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x28C442C Offset: 0x28C442C VA: 0x28C442C
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x28C77E8 Offset: 0x28C77E8 VA: 0x28C77E8
	|-List<TexturePacker.SpriteData>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x28CADFC Offset: 0x28CADFC VA: 0x28CADFC
	|-List<Settings.NotificationProfile>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x28CE0F4 Offset: 0x28CE0F4 VA: 0x28CE0F4
	|-List<AnimatorClipInfo>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x28D1210 Offset: 0x28D1210 VA: 0x28D1210
	|-List<BeforeRenderHelper.OrderBlock>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x28D42B4 Offset: 0x28D42B4 VA: 0x28D42B4
	|-List<Color32>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x28D7484 Offset: 0x28D7484 VA: 0x28D7484
	|-List<Color>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x28DA8B4 Offset: 0x28DA8B4 VA: 0x28DA8B4
	|-List<RaycastResult>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x28DDD08 Offset: 0x28DDD08 VA: 0x28DDD08
	|-List<RenderGraphMutableResource>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2936098 Offset: 0x2936098 VA: 0x2936098
	|-List<RenderGraphResource>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2939418 Offset: 0x2939418 VA: 0x2939418
	|-List<ContourVertex>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x293C9B0 Offset: 0x293C9B0 VA: 0x293C9B0
	|-List<ShadowUtility.Edge>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x293FCCC Offset: 0x293FCCC VA: 0x293FCCC
	|-List<GradientAlphaKey>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2943078 Offset: 0x2943078 VA: 0x2943078
	|-List<GradientColorKey>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x294661C Offset: 0x294661C VA: 0x294661C
	|-List<Matrix4x4>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x294995C Offset: 0x294995C VA: 0x294995C
	|-List<Playable>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x294CBF0 Offset: 0x294CBF0 VA: 0x294CBF0
	|-List<PlayableBinding>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x294FF04 Offset: 0x294FF04 VA: 0x294FF04
	|-List<Quaternion>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2979AEC Offset: 0x2979AEC VA: 0x2979AEC
	|-List<RaycastHit2D>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x297CDA0 Offset: 0x297CDA0 VA: 0x297CDA0
	|-List<ShaderTagId>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x297FEC8 Offset: 0x297FEC8 VA: 0x297FEC8
	|-List<GlyphRect>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2983294 Offset: 0x2983294 VA: 0x2983294
	|-List<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2986850 Offset: 0x2986850 VA: 0x2986850
	|-List<IntervalTreeNode>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2989DE4 Offset: 0x2989DE4 VA: 0x2989DE4
	|-List<IntervalTree.Entry<object>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x298D378 Offset: 0x298D378 VA: 0x298D378
	|-List<TimeNotificationBehaviour.NotificationEntry>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2990750 Offset: 0x2990750 VA: 0x2990750
	|-List<UICharInfo>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2993900 Offset: 0x2993900 VA: 0x2993900
	|-List<UILineInfo>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2633784 Offset: 0x2633784 VA: 0x2633784
	|-List<UIVertex>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2636D78 Offset: 0x2636D78 VA: 0x2636D78
	|-List<UnitySynchronizationContext.WorkRequest>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x263A098 Offset: 0x263A098 VA: 0x263A098
	|-List<Vector2>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x263D288 Offset: 0x263D288 VA: 0x263D288
	|-List<Vector3>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x26404E0 Offset: 0x26404E0 VA: 0x26404E0
	|-List<Vector4>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x26438C8 Offset: 0x26438C8 VA: 0x26438C8
	|-List<paragraph>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 17
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E62998 Offset: 0x1E62998 VA: 0x1E62998
	|-List<BidStackData>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x1E65CB8 Offset: 0x1E65CB8 VA: 0x1E65CB8
	|-List<ButtonInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x1E69070 Offset: 0x1E69070 VA: 0x1E69070
	|-List<CandleChartData.CandleValue>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x1E6C38C Offset: 0x1E6C38C VA: 0x1E6C38C
	|-List<DoubleVector2>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x1E6F594 Offset: 0x1E6F594 VA: 0x1E6F594
	|-List<DoubleVector3>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29D4B5C Offset: 0x29D4B5C VA: 0x29D4B5C
	|-List<MixedSeriesGenericValue>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29D7E34 Offset: 0x29D7E34 VA: 0x29D7E34
	|-List<ChosenLeague.ClubValue>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29DAF4C Offset: 0x29DAF4C VA: 0x29DAF4C
	|-List<CameraState.CustomBlendable>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29DDFF0 Offset: 0x29DDFF0 VA: 0x29DDFF0
	|-List<CinemachineClearShot.Pair>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29E1064 Offset: 0x29E1064 VA: 0x29E1064
	|-List<CinemachineStateDrivenCamera.HashPair>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29E422C Offset: 0x29E422C VA: 0x29E422C
	|-List<CupTeamsInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29E7654 Offset: 0x29E7654 VA: 0x29E7654
	|-List<GifImageDesc>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29EA8D0 Offset: 0x29EA8D0 VA: 0x29EA8D0
	|-List<LeagueWeekNumInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29EDC5C Offset: 0x29EDC5C VA: 0x29EDC5C
	|-List<JsonPosition>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29B7A28 Offset: 0x29B7A28 VA: 0x29B7A28
	|-List<StructMultiKey<object, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29BADE4 Offset: 0x29BADE4 VA: 0x29BADE4
	|-List<BIHNode>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29BE38C Offset: 0x29BE38C VA: 0x29BE38C
	|-List<DFNode>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29C1614 Offset: 0x29C1614 VA: 0x29C1614
	|-List<HalfEdgeMesh.Face>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29C49A0 Offset: 0x29C49A0 VA: 0x29C49A0
	|-List<HalfEdgeMesh.HalfEdge>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29C7F34 Offset: 0x29C7F34 VA: 0x29C7F34
	|-List<HalfEdgeMesh.Vertex>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29CB254 Offset: 0x29CB254 VA: 0x29CB254
	|-List<StructuralConstraint>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29CE4F4 Offset: 0x29CE4F4 VA: 0x29CE4F4
	|-List<PlayerConcernDebug.ClubConcernCount>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2AC5AF0 Offset: 0x2AC5AF0 VA: 0x2AC5AF0
	|-List<RatingBanding>.System.Collections.IEnumerable.GetEnumerator
	|-List<object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29D1754 Offset: 0x29D1754 VA: 0x29D1754
	|-List<SQLiteConnection.IndexedColumn>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29F1F08 Offset: 0x29F1F08 VA: 0x29F1F08
	|-List<bool>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29F4FAC Offset: 0x29F4FAC VA: 0x29F4FAC
	|-List<byte>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29F8028 Offset: 0x29F8028 VA: 0x29F8028
	|-List<char>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29FB140 Offset: 0x29FB140 VA: 0x29FB140
	|-List<DictionaryEntry>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29FE288 Offset: 0x29FE288 VA: 0x29FE288
	|-List<KeyValuePair<DateTime, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2A013D0 Offset: 0x2A013D0 VA: 0x2A013D0
	|-List<KeyValuePair<short, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2A04474 Offset: 0x2A04474 VA: 0x2A04474
	|-List<KeyValuePair<int, byte>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2A0758C Offset: 0x2A0758C VA: 0x2A0758C
	|-List<KeyValuePair<int, DateTime>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2A0A630 Offset: 0x2A0A630 VA: 0x2A0A630
	|-List<KeyValuePair<int, short>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2953058 Offset: 0x2953058 VA: 0x2953058
	|-List<KeyValuePair<int, int>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2956170 Offset: 0x2956170 VA: 0x2956170
	|-List<KeyValuePair<int, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2959214 Offset: 0x2959214 VA: 0x2959214
	|-List<KeyValuePair<int, float>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x295C32C Offset: 0x295C32C VA: 0x295C32C
	|-List<KeyValuePair<object, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x295F474 Offset: 0x295F474 VA: 0x295F474
	|-List<KeyValuePair<object, float>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2962518 Offset: 0x2962518 VA: 0x2962518
	|-List<KeyValuePair<float, int>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x296558C Offset: 0x296558C VA: 0x296558C
	|-List<DateTime>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29686A4 Offset: 0x29686A4 VA: 0x29686A4
	|-List<DateTimeOffset>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x296B7EC Offset: 0x296B7EC VA: 0x296B7EC
	|-List<Decimal>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2AAD614 Offset: 0x2AAD614 VA: 0x2AAD614
	|-List<double>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2AB0730 Offset: 0x2AB0730 VA: 0x2AB0730
	|-List<ZipGenericExtraField>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2AB37D4 Offset: 0x2AB37D4 VA: 0x2AB37D4
	|-List<short>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2AB6848 Offset: 0x2AB6848 VA: 0x2AB6848
	|-List<int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2AB98BC Offset: 0x2AB98BC VA: 0x2AB98BC
	|-List<Int32Enum>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2ABC930 Offset: 0x2ABC930 VA: 0x2ABC930
	|-List<long>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2ABF9A4 Offset: 0x2ABF9A4 VA: 0x2ABF9A4
	|-List<IntPtr>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2AC2ABC Offset: 0x2AC2ABC VA: 0x2AC2ABC
	|-List<InterpretedFrameInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2A4E04C Offset: 0x2A4E04C VA: 0x2A4E04C
	|-List<sbyte>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2A510F0 Offset: 0x2A510F0 VA: 0x2A510F0
	|-List<float>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2A54168 Offset: 0x2A54168 VA: 0x2A54168
	|-List<TimeSpan>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2A571DC Offset: 0x2A571DC VA: 0x2A571DC
	|-List<ushort>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2A5A250 Offset: 0x2A5A250 VA: 0x2A5A250
	|-List<uint>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2A5D2C4 Offset: 0x2A5D2C4 VA: 0x2A5D2C4
	|-List<ulong>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2A603DC Offset: 0x2A603DC VA: 0x2A603DC
	|-List<ValueTuple<int, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2A63798 Offset: 0x2A63798 VA: 0x2A63798
	|-List<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2A66AB8 Offset: 0x2A66AB8 VA: 0x2A66AB8
	|-List<RangePositionInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x28C44A0 Offset: 0x28C44A0 VA: 0x28C44A0
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x28C7870 Offset: 0x28C7870 VA: 0x28C7870
	|-List<TexturePacker.SpriteData>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x28CAE8C Offset: 0x28CAE8C VA: 0x28CAE8C
	|-List<Settings.NotificationProfile>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x28CE16C Offset: 0x28CE16C VA: 0x28CE16C
	|-List<AnimatorClipInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x28D1284 Offset: 0x28D1284 VA: 0x28D1284
	|-List<BeforeRenderHelper.OrderBlock>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x28D432C Offset: 0x28D432C VA: 0x28D432C
	|-List<Color32>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x28D74F8 Offset: 0x28D74F8 VA: 0x28D74F8
	|-List<Color>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x28DA93C Offset: 0x28DA93C VA: 0x28DA93C
	|-List<RaycastResult>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x28DDD7C Offset: 0x28DDD7C VA: 0x28DDD7C
	|-List<RenderGraphMutableResource>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2936110 Offset: 0x2936110 VA: 0x2936110
	|-List<RenderGraphResource>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x293949C Offset: 0x293949C VA: 0x293949C
	|-List<ContourVertex>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x293CA30 Offset: 0x293CA30 VA: 0x293CA30
	|-List<ShadowUtility.Edge>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x293FD44 Offset: 0x293FD44 VA: 0x293FD44
	|-List<GradientAlphaKey>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29430FC Offset: 0x29430FC VA: 0x29430FC
	|-List<GradientColorKey>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29466A4 Offset: 0x29466A4 VA: 0x29466A4
	|-List<Matrix4x4>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29499D0 Offset: 0x29499D0 VA: 0x29499D0
	|-List<Playable>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x294CC70 Offset: 0x294CC70 VA: 0x294CC70
	|-List<PlayableBinding>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x294FF78 Offset: 0x294FF78 VA: 0x294FF78
	|-List<Quaternion>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2979B7C Offset: 0x2979B7C VA: 0x2979B7C
	|-List<RaycastHit2D>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x297CE18 Offset: 0x297CE18 VA: 0x297CE18
	|-List<ShaderTagId>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x297FF3C Offset: 0x297FF3C VA: 0x297FF3C
	|-List<GlyphRect>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2983324 Offset: 0x2983324 VA: 0x2983324
	|-List<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29868D4 Offset: 0x29868D4 VA: 0x29868D4
	|-List<IntervalTreeNode>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2989E68 Offset: 0x2989E68 VA: 0x2989E68
	|-List<IntervalTree.Entry<object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x298D3FC Offset: 0x298D3FC VA: 0x298D3FC
	|-List<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x29907C4 Offset: 0x29907C4 VA: 0x29907C4
	|-List<UICharInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2993974 Offset: 0x2993974 VA: 0x2993974
	|-List<UILineInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x263380C Offset: 0x263380C VA: 0x263380C
	|-List<UIVertex>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2636DFC Offset: 0x2636DFC VA: 0x2636DFC
	|-List<UnitySynchronizationContext.WorkRequest>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x263A110 Offset: 0x263A110 VA: 0x263A110
	|-List<Vector2>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x263D2FC Offset: 0x263D2FC VA: 0x263D2FC
	|-List<Vector3>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2640554 Offset: 0x2640554 VA: 0x2640554
	|-List<Vector4>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x264394C Offset: 0x264394C VA: 0x264394C
	|-List<paragraph>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1
	public List<T> GetRange(int index, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2AB68C0 Offset: 0x2AB68C0 VA: 0x2AB68C0
	|-List<int>.GetRange
	|
	|-RVA: 0x1E62A18 Offset: 0x1E62A18 VA: 0x1E62A18
	|-List<BidStackData>.GetRange
	|
	|-RVA: 0x1E65D2C Offset: 0x1E65D2C VA: 0x1E65D2C
	|-List<ButtonInfo>.GetRange
	|
	|-RVA: 0x1E690F0 Offset: 0x1E690F0 VA: 0x1E690F0
	|-List<CandleChartData.CandleValue>.GetRange
	|
	|-RVA: 0x1E6C400 Offset: 0x1E6C400 VA: 0x1E6C400
	|-List<DoubleVector2>.GetRange
	|
	|-RVA: 0x1E6F618 Offset: 0x1E6F618 VA: 0x1E6F618
	|-List<DoubleVector3>.GetRange
	|
	|-RVA: 0x29D4BE4 Offset: 0x29D4BE4 VA: 0x29D4BE4
	|-List<MixedSeriesGenericValue>.GetRange
	|
	|-RVA: 0x29D7EAC Offset: 0x29D7EAC VA: 0x29D7EAC
	|-List<ChosenLeague.ClubValue>.GetRange
	|
	|-RVA: 0x29DAFC0 Offset: 0x29DAFC0 VA: 0x29DAFC0
	|-List<CameraState.CustomBlendable>.GetRange
	|
	|-RVA: 0x29DE068 Offset: 0x29DE068 VA: 0x29DE068
	|-List<CinemachineClearShot.Pair>.GetRange
	|
	|-RVA: 0x29E10DC Offset: 0x29E10DC VA: 0x29E10DC
	|-List<CinemachineStateDrivenCamera.HashPair>.GetRange
	|
	|-RVA: 0x29E42A4 Offset: 0x29E42A4 VA: 0x29E42A4
	|-List<CupTeamsInfo>.GetRange
	|
	|-RVA: 0x29E76D4 Offset: 0x29E76D4 VA: 0x29E76D4
	|-List<GifImageDesc>.GetRange
	|
	|-RVA: 0x29EA948 Offset: 0x29EA948 VA: 0x29EA948
	|-List<LeagueWeekNumInfo>.GetRange
	|
	|-RVA: 0x29EDCE0 Offset: 0x29EDCE0 VA: 0x29EDCE0
	|-List<JsonPosition>.GetRange
	|
	|-RVA: 0x29B7A9C Offset: 0x29B7A9C VA: 0x29B7A9C
	|-List<StructMultiKey<object, object>>.GetRange
	|
	|-RVA: 0x29BAE68 Offset: 0x29BAE68 VA: 0x29BAE68
	|-List<BIHNode>.GetRange
	|
	|-RVA: 0x29BE414 Offset: 0x29BE414 VA: 0x29BE414
	|-List<DFNode>.GetRange
	|
	|-RVA: 0x29C168C Offset: 0x29C168C VA: 0x29C168C
	|-List<HalfEdgeMesh.Face>.GetRange
	|
	|-RVA: 0x29C4A24 Offset: 0x29C4A24 VA: 0x29C4A24
	|-List<HalfEdgeMesh.HalfEdge>.GetRange
	|
	|-RVA: 0x29C7FB8 Offset: 0x29C7FB8 VA: 0x29C7FB8
	|-List<HalfEdgeMesh.Vertex>.GetRange
	|
	|-RVA: 0x29CB2C8 Offset: 0x29CB2C8 VA: 0x29CB2C8
	|-List<StructuralConstraint>.GetRange
	|
	|-RVA: 0x29CE574 Offset: 0x29CE574 VA: 0x29CE574
	|-List<PlayerConcernDebug.ClubConcernCount>.GetRange
	|
	|-RVA: 0x29D17C8 Offset: 0x29D17C8 VA: 0x29D17C8
	|-List<SQLiteConnection.IndexedColumn>.GetRange
	|
	|-RVA: 0x29F1F80 Offset: 0x29F1F80 VA: 0x29F1F80
	|-List<bool>.GetRange
	|
	|-RVA: 0x29F5024 Offset: 0x29F5024 VA: 0x29F5024
	|-List<byte>.GetRange
	|
	|-RVA: 0x29F80A0 Offset: 0x29F80A0 VA: 0x29F80A0
	|-List<char>.GetRange
	|
	|-RVA: 0x29FB1B4 Offset: 0x29FB1B4 VA: 0x29FB1B4
	|-List<DictionaryEntry>.GetRange
	|
	|-RVA: 0x29FE2FC Offset: 0x29FE2FC VA: 0x29FE2FC
	|-List<KeyValuePair<DateTime, object>>.GetRange
	|
	|-RVA: 0x2A01444 Offset: 0x2A01444 VA: 0x2A01444
	|-List<KeyValuePair<short, object>>.GetRange
	|
	|-RVA: 0x2A044EC Offset: 0x2A044EC VA: 0x2A044EC
	|-List<KeyValuePair<int, byte>>.GetRange
	|
	|-RVA: 0x2A07600 Offset: 0x2A07600 VA: 0x2A07600
	|-List<KeyValuePair<int, DateTime>>.GetRange
	|
	|-RVA: 0x2A0A6A8 Offset: 0x2A0A6A8 VA: 0x2A0A6A8
	|-List<KeyValuePair<int, short>>.GetRange
	|
	|-RVA: 0x29530D0 Offset: 0x29530D0 VA: 0x29530D0
	|-List<KeyValuePair<int, int>>.GetRange
	|
	|-RVA: 0x29561E4 Offset: 0x29561E4 VA: 0x29561E4
	|-List<KeyValuePair<int, object>>.GetRange
	|
	|-RVA: 0x295928C Offset: 0x295928C VA: 0x295928C
	|-List<KeyValuePair<int, float>>.GetRange
	|
	|-RVA: 0x295C3A0 Offset: 0x295C3A0 VA: 0x295C3A0
	|-List<KeyValuePair<object, object>>.GetRange
	|
	|-RVA: 0x295F4E8 Offset: 0x295F4E8 VA: 0x295F4E8
	|-List<KeyValuePair<object, float>>.GetRange
	|
	|-RVA: 0x2962590 Offset: 0x2962590 VA: 0x2962590
	|-List<KeyValuePair<float, int>>.GetRange
	|
	|-RVA: 0x2965604 Offset: 0x2965604 VA: 0x2965604
	|-List<DateTime>.GetRange
	|
	|-RVA: 0x2968718 Offset: 0x2968718 VA: 0x2968718
	|-List<DateTimeOffset>.GetRange
	|
	|-RVA: 0x296B860 Offset: 0x296B860 VA: 0x296B860
	|-List<Decimal>.GetRange
	|
	|-RVA: 0x2AAD68C Offset: 0x2AAD68C VA: 0x2AAD68C
	|-List<double>.GetRange
	|
	|-RVA: 0x2AB07A4 Offset: 0x2AB07A4 VA: 0x2AB07A4
	|-List<ZipGenericExtraField>.GetRange
	|
	|-RVA: 0x2AB384C Offset: 0x2AB384C VA: 0x2AB384C
	|-List<short>.GetRange
	|
	|-RVA: 0x2AB9934 Offset: 0x2AB9934 VA: 0x2AB9934
	|-List<Int32Enum>.GetRange
	|
	|-RVA: 0x2ABC9A8 Offset: 0x2ABC9A8 VA: 0x2ABC9A8
	|-List<long>.GetRange
	|
	|-RVA: 0x2ABFA1C Offset: 0x2ABFA1C VA: 0x2ABFA1C
	|-List<IntPtr>.GetRange
	|
	|-RVA: 0x2AC2B30 Offset: 0x2AC2B30 VA: 0x2AC2B30
	|-List<InterpretedFrameInfo>.GetRange
	|
	|-RVA: 0x2AC5B68 Offset: 0x2AC5B68 VA: 0x2AC5B68
	|-List<object>.GetRange
	|
	|-RVA: 0x2A4E0C4 Offset: 0x2A4E0C4 VA: 0x2A4E0C4
	|-List<sbyte>.GetRange
	|
	|-RVA: 0x2A51168 Offset: 0x2A51168 VA: 0x2A51168
	|-List<float>.GetRange
	|
	|-RVA: 0x2A541E0 Offset: 0x2A541E0 VA: 0x2A541E0
	|-List<TimeSpan>.GetRange
	|
	|-RVA: 0x2A57254 Offset: 0x2A57254 VA: 0x2A57254
	|-List<ushort>.GetRange
	|
	|-RVA: 0x2A5A2C8 Offset: 0x2A5A2C8 VA: 0x2A5A2C8
	|-List<uint>.GetRange
	|
	|-RVA: 0x2A5D33C Offset: 0x2A5D33C VA: 0x2A5D33C
	|-List<ulong>.GetRange
	|
	|-RVA: 0x2A60450 Offset: 0x2A60450 VA: 0x2A60450
	|-List<ValueTuple<int, object>>.GetRange
	|
	|-RVA: 0x2A6381C Offset: 0x2A6381C VA: 0x2A6381C
	|-List<ValueTuple<object, ValueTuple<object, int>>>.GetRange
	|
	|-RVA: 0x2A66B2C Offset: 0x2A66B2C VA: 0x2A66B2C
	|-List<RangePositionInfo>.GetRange
	|
	|-RVA: 0x28C4514 Offset: 0x28C4514 VA: 0x28C4514
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.GetRange
	|
	|-RVA: 0x28C78F8 Offset: 0x28C78F8 VA: 0x28C78F8
	|-List<TexturePacker.SpriteData>.GetRange
	|
	|-RVA: 0x28CAF1C Offset: 0x28CAF1C VA: 0x28CAF1C
	|-List<Settings.NotificationProfile>.GetRange
	|
	|-RVA: 0x28CE1E4 Offset: 0x28CE1E4 VA: 0x28CE1E4
	|-List<AnimatorClipInfo>.GetRange
	|
	|-RVA: 0x28D12F8 Offset: 0x28D12F8 VA: 0x28D12F8
	|-List<BeforeRenderHelper.OrderBlock>.GetRange
	|
	|-RVA: 0x28D43A4 Offset: 0x28D43A4 VA: 0x28D43A4
	|-List<Color32>.GetRange
	|
	|-RVA: 0x28D756C Offset: 0x28D756C VA: 0x28D756C
	|-List<Color>.GetRange
	|
	|-RVA: 0x28DA9C4 Offset: 0x28DA9C4 VA: 0x28DA9C4
	|-List<RaycastResult>.GetRange
	|
	|-RVA: 0x28DDDF0 Offset: 0x28DDDF0 VA: 0x28DDDF0
	|-List<RenderGraphMutableResource>.GetRange
	|
	|-RVA: 0x2936188 Offset: 0x2936188 VA: 0x2936188
	|-List<RenderGraphResource>.GetRange
	|
	|-RVA: 0x2939520 Offset: 0x2939520 VA: 0x2939520
	|-List<ContourVertex>.GetRange
	|
	|-RVA: 0x293CAB0 Offset: 0x293CAB0 VA: 0x293CAB0
	|-List<ShadowUtility.Edge>.GetRange
	|
	|-RVA: 0x293FDBC Offset: 0x293FDBC VA: 0x293FDBC
	|-List<GradientAlphaKey>.GetRange
	|
	|-RVA: 0x2943180 Offset: 0x2943180 VA: 0x2943180
	|-List<GradientColorKey>.GetRange
	|
	|-RVA: 0x294672C Offset: 0x294672C VA: 0x294672C
	|-List<Matrix4x4>.GetRange
	|
	|-RVA: 0x2949A44 Offset: 0x2949A44 VA: 0x2949A44
	|-List<Playable>.GetRange
	|
	|-RVA: 0x294CCF0 Offset: 0x294CCF0 VA: 0x294CCF0
	|-List<PlayableBinding>.GetRange
	|
	|-RVA: 0x294FFEC Offset: 0x294FFEC VA: 0x294FFEC
	|-List<Quaternion>.GetRange
	|
	|-RVA: 0x2979C0C Offset: 0x2979C0C VA: 0x2979C0C
	|-List<RaycastHit2D>.GetRange
	|
	|-RVA: 0x297CE90 Offset: 0x297CE90 VA: 0x297CE90
	|-List<ShaderTagId>.GetRange
	|
	|-RVA: 0x297FFB0 Offset: 0x297FFB0 VA: 0x297FFB0
	|-List<GlyphRect>.GetRange
	|
	|-RVA: 0x29833B4 Offset: 0x29833B4 VA: 0x29833B4
	|-List<AnimationOutputWeightProcessor.WeightInfo>.GetRange
	|
	|-RVA: 0x2986958 Offset: 0x2986958 VA: 0x2986958
	|-List<IntervalTreeNode>.GetRange
	|
	|-RVA: 0x2989EEC Offset: 0x2989EEC VA: 0x2989EEC
	|-List<IntervalTree.Entry<object>>.GetRange
	|
	|-RVA: 0x298D480 Offset: 0x298D480 VA: 0x298D480
	|-List<TimeNotificationBehaviour.NotificationEntry>.GetRange
	|
	|-RVA: 0x2990838 Offset: 0x2990838 VA: 0x2990838
	|-List<UICharInfo>.GetRange
	|
	|-RVA: 0x29939E8 Offset: 0x29939E8 VA: 0x29939E8
	|-List<UILineInfo>.GetRange
	|
	|-RVA: 0x2633894 Offset: 0x2633894 VA: 0x2633894
	|-List<UIVertex>.GetRange
	|
	|-RVA: 0x2636E80 Offset: 0x2636E80 VA: 0x2636E80
	|-List<UnitySynchronizationContext.WorkRequest>.GetRange
	|
	|-RVA: 0x263A188 Offset: 0x263A188 VA: 0x263A188
	|-List<Vector2>.GetRange
	|
	|-RVA: 0x263D370 Offset: 0x263D370 VA: 0x263D370
	|-List<Vector3>.GetRange
	|
	|-RVA: 0x26405C8 Offset: 0x26405C8 VA: 0x26405C8
	|-List<Vector4>.GetRange
	|
	|-RVA: 0x26439D0 Offset: 0x26439D0 VA: 0x26439D0
	|-List<paragraph>.GetRange
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public int IndexOf(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E62B08 Offset: 0x1E62B08 VA: 0x1E62B08
	|-List<BidStackData>.IndexOf
	|
	|-RVA: 0x1E65E1C Offset: 0x1E65E1C VA: 0x1E65E1C
	|-List<ButtonInfo>.IndexOf
	|
	|-RVA: 0x1E691E0 Offset: 0x1E691E0 VA: 0x1E691E0
	|-List<CandleChartData.CandleValue>.IndexOf
	|
	|-RVA: 0x1E6C4F0 Offset: 0x1E6C4F0 VA: 0x1E6C4F0
	|-List<DoubleVector2>.IndexOf
	|
	|-RVA: 0x1E6F708 Offset: 0x1E6F708 VA: 0x1E6F708
	|-List<DoubleVector3>.IndexOf
	|
	|-RVA: 0x29D4CD4 Offset: 0x29D4CD4 VA: 0x29D4CD4
	|-List<MixedSeriesGenericValue>.IndexOf
	|
	|-RVA: 0x29D7F9C Offset: 0x29D7F9C VA: 0x29D7F9C
	|-List<ChosenLeague.ClubValue>.IndexOf
	|
	|-RVA: 0x29DB0B0 Offset: 0x29DB0B0 VA: 0x29DB0B0
	|-List<CameraState.CustomBlendable>.IndexOf
	|
	|-RVA: 0x29DE158 Offset: 0x29DE158 VA: 0x29DE158
	|-List<CinemachineClearShot.Pair>.IndexOf
	|
	|-RVA: 0x29E11CC Offset: 0x29E11CC VA: 0x29E11CC
	|-List<CinemachineStateDrivenCamera.HashPair>.IndexOf
	|
	|-RVA: 0x2AC5C58 Offset: 0x2AC5C58 VA: 0x2AC5C58
	|-List<ClubObjectivesData>.IndexOf
	|-List<Name>.IndexOf
	|-List<ObiActor>.IndexOf
	|-List<RatingBanding>.IndexOf
	|-List<Reporter.Log>.IndexOf
	|-List<object>.IndexOf
	|-List<string>.IndexOf
	|-List<Thread>.IndexOf
	|-List<EventSystem>.IndexOf
	|-List<SignalAsset>.IndexOf
	|
	|-RVA: 0x29E4394 Offset: 0x29E4394 VA: 0x29E4394
	|-List<CupTeamsInfo>.IndexOf
	|
	|-RVA: 0x29E77C4 Offset: 0x29E77C4 VA: 0x29E77C4
	|-List<GifImageDesc>.IndexOf
	|
	|-RVA: 0x29EAA38 Offset: 0x29EAA38 VA: 0x29EAA38
	|-List<LeagueWeekNumInfo>.IndexOf
	|
	|-RVA: 0x29EDDD0 Offset: 0x29EDDD0 VA: 0x29EDDD0
	|-List<JsonPosition>.IndexOf
	|
	|-RVA: 0x29B7B8C Offset: 0x29B7B8C VA: 0x29B7B8C
	|-List<StructMultiKey<object, object>>.IndexOf
	|
	|-RVA: 0x29BAF58 Offset: 0x29BAF58 VA: 0x29BAF58
	|-List<BIHNode>.IndexOf
	|
	|-RVA: 0x29BE504 Offset: 0x29BE504 VA: 0x29BE504
	|-List<DFNode>.IndexOf
	|
	|-RVA: 0x29C177C Offset: 0x29C177C VA: 0x29C177C
	|-List<HalfEdgeMesh.Face>.IndexOf
	|
	|-RVA: 0x29C4B14 Offset: 0x29C4B14 VA: 0x29C4B14
	|-List<HalfEdgeMesh.HalfEdge>.IndexOf
	|
	|-RVA: 0x29C80A8 Offset: 0x29C80A8 VA: 0x29C80A8
	|-List<HalfEdgeMesh.Vertex>.IndexOf
	|
	|-RVA: 0x29CB3B8 Offset: 0x29CB3B8 VA: 0x29CB3B8
	|-List<StructuralConstraint>.IndexOf
	|
	|-RVA: 0x29CE664 Offset: 0x29CE664 VA: 0x29CE664
	|-List<PlayerConcernDebug.ClubConcernCount>.IndexOf
	|
	|-RVA: 0x29D18B8 Offset: 0x29D18B8 VA: 0x29D18B8
	|-List<SQLiteConnection.IndexedColumn>.IndexOf
	|
	|-RVA: 0x29F2070 Offset: 0x29F2070 VA: 0x29F2070
	|-List<bool>.IndexOf
	|
	|-RVA: 0x29F5114 Offset: 0x29F5114 VA: 0x29F5114
	|-List<byte>.IndexOf
	|
	|-RVA: 0x29F8190 Offset: 0x29F8190 VA: 0x29F8190
	|-List<char>.IndexOf
	|
	|-RVA: 0x29FB2A4 Offset: 0x29FB2A4 VA: 0x29FB2A4
	|-List<DictionaryEntry>.IndexOf
	|
	|-RVA: 0x29FE3EC Offset: 0x29FE3EC VA: 0x29FE3EC
	|-List<KeyValuePair<DateTime, object>>.IndexOf
	|
	|-RVA: 0x2A01534 Offset: 0x2A01534 VA: 0x2A01534
	|-List<KeyValuePair<short, object>>.IndexOf
	|
	|-RVA: 0x2A045DC Offset: 0x2A045DC VA: 0x2A045DC
	|-List<KeyValuePair<int, byte>>.IndexOf
	|
	|-RVA: 0x2A076F0 Offset: 0x2A076F0 VA: 0x2A076F0
	|-List<KeyValuePair<int, DateTime>>.IndexOf
	|
	|-RVA: 0x2A0A798 Offset: 0x2A0A798 VA: 0x2A0A798
	|-List<KeyValuePair<int, short>>.IndexOf
	|
	|-RVA: 0x29531C0 Offset: 0x29531C0 VA: 0x29531C0
	|-List<KeyValuePair<int, int>>.IndexOf
	|
	|-RVA: 0x29562D4 Offset: 0x29562D4 VA: 0x29562D4
	|-List<KeyValuePair<int, object>>.IndexOf
	|
	|-RVA: 0x295937C Offset: 0x295937C VA: 0x295937C
	|-List<KeyValuePair<int, float>>.IndexOf
	|
	|-RVA: 0x295C490 Offset: 0x295C490 VA: 0x295C490
	|-List<KeyValuePair<object, object>>.IndexOf
	|
	|-RVA: 0x295F5D8 Offset: 0x295F5D8 VA: 0x295F5D8
	|-List<KeyValuePair<object, float>>.IndexOf
	|
	|-RVA: 0x2962680 Offset: 0x2962680 VA: 0x2962680
	|-List<KeyValuePair<float, int>>.IndexOf
	|
	|-RVA: 0x29656F4 Offset: 0x29656F4 VA: 0x29656F4
	|-List<DateTime>.IndexOf
	|
	|-RVA: 0x2968808 Offset: 0x2968808 VA: 0x2968808
	|-List<DateTimeOffset>.IndexOf
	|
	|-RVA: 0x296B950 Offset: 0x296B950 VA: 0x296B950
	|-List<Decimal>.IndexOf
	|
	|-RVA: 0x2AAD77C Offset: 0x2AAD77C VA: 0x2AAD77C
	|-List<double>.IndexOf
	|
	|-RVA: 0x2AB0894 Offset: 0x2AB0894 VA: 0x2AB0894
	|-List<ZipGenericExtraField>.IndexOf
	|
	|-RVA: 0x2AB393C Offset: 0x2AB393C VA: 0x2AB393C
	|-List<short>.IndexOf
	|
	|-RVA: 0x2AB69B0 Offset: 0x2AB69B0 VA: 0x2AB69B0
	|-List<int>.IndexOf
	|
	|-RVA: 0x2AB9A24 Offset: 0x2AB9A24 VA: 0x2AB9A24
	|-List<Int32Enum>.IndexOf
	|-List<ePlayerSquadStatus>.IndexOf
	|
	|-RVA: 0x2ABCA98 Offset: 0x2ABCA98 VA: 0x2ABCA98
	|-List<long>.IndexOf
	|
	|-RVA: 0x2ABFB0C Offset: 0x2ABFB0C VA: 0x2ABFB0C
	|-List<IntPtr>.IndexOf
	|
	|-RVA: 0x2AC2C20 Offset: 0x2AC2C20 VA: 0x2AC2C20
	|-List<InterpretedFrameInfo>.IndexOf
	|
	|-RVA: 0x2A4E1B4 Offset: 0x2A4E1B4 VA: 0x2A4E1B4
	|-List<sbyte>.IndexOf
	|
	|-RVA: 0x2A51258 Offset: 0x2A51258 VA: 0x2A51258
	|-List<float>.IndexOf
	|
	|-RVA: 0x2A542D0 Offset: 0x2A542D0 VA: 0x2A542D0
	|-List<TimeSpan>.IndexOf
	|
	|-RVA: 0x2A57344 Offset: 0x2A57344 VA: 0x2A57344
	|-List<ushort>.IndexOf
	|
	|-RVA: 0x2A5A3B8 Offset: 0x2A5A3B8 VA: 0x2A5A3B8
	|-List<uint>.IndexOf
	|
	|-RVA: 0x2A5D42C Offset: 0x2A5D42C VA: 0x2A5D42C
	|-List<ulong>.IndexOf
	|
	|-RVA: 0x2A60540 Offset: 0x2A60540 VA: 0x2A60540
	|-List<ValueTuple<int, object>>.IndexOf
	|
	|-RVA: 0x2A6390C Offset: 0x2A6390C VA: 0x2A6390C
	|-List<ValueTuple<object, ValueTuple<object, int>>>.IndexOf
	|
	|-RVA: 0x2A66C1C Offset: 0x2A66C1C VA: 0x2A66C1C
	|-List<RangePositionInfo>.IndexOf
	|
	|-RVA: 0x28C4604 Offset: 0x28C4604 VA: 0x28C4604
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.IndexOf
	|
	|-RVA: 0x28C79E8 Offset: 0x28C79E8 VA: 0x28C79E8
	|-List<TexturePacker.SpriteData>.IndexOf
	|
	|-RVA: 0x28CB00C Offset: 0x28CB00C VA: 0x28CB00C
	|-List<Settings.NotificationProfile>.IndexOf
	|
	|-RVA: 0x28CE2D4 Offset: 0x28CE2D4 VA: 0x28CE2D4
	|-List<AnimatorClipInfo>.IndexOf
	|
	|-RVA: 0x28D13E8 Offset: 0x28D13E8 VA: 0x28D13E8
	|-List<BeforeRenderHelper.OrderBlock>.IndexOf
	|
	|-RVA: 0x28D4494 Offset: 0x28D4494 VA: 0x28D4494
	|-List<Color32>.IndexOf
	|
	|-RVA: 0x28D765C Offset: 0x28D765C VA: 0x28D765C
	|-List<Color>.IndexOf
	|
	|-RVA: 0x28DAAB4 Offset: 0x28DAAB4 VA: 0x28DAAB4
	|-List<RaycastResult>.IndexOf
	|
	|-RVA: 0x28DDEE0 Offset: 0x28DDEE0 VA: 0x28DDEE0
	|-List<RenderGraphMutableResource>.IndexOf
	|
	|-RVA: 0x2936278 Offset: 0x2936278 VA: 0x2936278
	|-List<RenderGraphResource>.IndexOf
	|
	|-RVA: 0x2939610 Offset: 0x2939610 VA: 0x2939610
	|-List<ContourVertex>.IndexOf
	|
	|-RVA: 0x293CBA0 Offset: 0x293CBA0 VA: 0x293CBA0
	|-List<ShadowUtility.Edge>.IndexOf
	|
	|-RVA: 0x293FEAC Offset: 0x293FEAC VA: 0x293FEAC
	|-List<GradientAlphaKey>.IndexOf
	|
	|-RVA: 0x2943270 Offset: 0x2943270 VA: 0x2943270
	|-List<GradientColorKey>.IndexOf
	|
	|-RVA: 0x294681C Offset: 0x294681C VA: 0x294681C
	|-List<Matrix4x4>.IndexOf
	|
	|-RVA: 0x2949B34 Offset: 0x2949B34 VA: 0x2949B34
	|-List<Playable>.IndexOf
	|
	|-RVA: 0x294CDE0 Offset: 0x294CDE0 VA: 0x294CDE0
	|-List<PlayableBinding>.IndexOf
	|
	|-RVA: 0x29500DC Offset: 0x29500DC VA: 0x29500DC
	|-List<Quaternion>.IndexOf
	|
	|-RVA: 0x2979CFC Offset: 0x2979CFC VA: 0x2979CFC
	|-List<RaycastHit2D>.IndexOf
	|
	|-RVA: 0x297CF80 Offset: 0x297CF80 VA: 0x297CF80
	|-List<ShaderTagId>.IndexOf
	|
	|-RVA: 0x29800A0 Offset: 0x29800A0 VA: 0x29800A0
	|-List<GlyphRect>.IndexOf
	|
	|-RVA: 0x29834A4 Offset: 0x29834A4 VA: 0x29834A4
	|-List<AnimationOutputWeightProcessor.WeightInfo>.IndexOf
	|
	|-RVA: 0x2986A48 Offset: 0x2986A48 VA: 0x2986A48
	|-List<IntervalTreeNode>.IndexOf
	|
	|-RVA: 0x2989FDC Offset: 0x2989FDC VA: 0x2989FDC
	|-List<IntervalTree.Entry<object>>.IndexOf
	|
	|-RVA: 0x298D570 Offset: 0x298D570 VA: 0x298D570
	|-List<TimeNotificationBehaviour.NotificationEntry>.IndexOf
	|
	|-RVA: 0x2990928 Offset: 0x2990928 VA: 0x2990928
	|-List<UICharInfo>.IndexOf
	|
	|-RVA: 0x2993AD8 Offset: 0x2993AD8 VA: 0x2993AD8
	|-List<UILineInfo>.IndexOf
	|
	|-RVA: 0x2633984 Offset: 0x2633984 VA: 0x2633984
	|-List<UIVertex>.IndexOf
	|
	|-RVA: 0x2636F70 Offset: 0x2636F70 VA: 0x2636F70
	|-List<UnitySynchronizationContext.WorkRequest>.IndexOf
	|
	|-RVA: 0x263A278 Offset: 0x263A278 VA: 0x263A278
	|-List<Vector2>.IndexOf
	|
	|-RVA: 0x263D460 Offset: 0x263D460 VA: 0x263D460
	|-List<Vector3>.IndexOf
	|
	|-RVA: 0x26406B8 Offset: 0x26406B8 VA: 0x26406B8
	|-List<Vector4>.IndexOf
	|
	|-RVA: 0x2643AC0 Offset: 0x2643AC0 VA: 0x2643AC0
	|-List<paragraph>.IndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 25
	private int System.Collections.IList.IndexOf(object item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E62B6C Offset: 0x1E62B6C VA: 0x1E62B6C
	|-List<BidStackData>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x1E65E40 Offset: 0x1E65E40 VA: 0x1E65E40
	|-List<ButtonInfo>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x1E69244 Offset: 0x1E69244 VA: 0x1E69244
	|-List<CandleChartData.CandleValue>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x1E6C514 Offset: 0x1E6C514 VA: 0x1E6C514
	|-List<DoubleVector2>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x1E6F72C Offset: 0x1E6F72C VA: 0x1E6F72C
	|-List<DoubleVector3>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29D4D50 Offset: 0x29D4D50 VA: 0x29D4D50
	|-List<MixedSeriesGenericValue>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29D7FC0 Offset: 0x29D7FC0 VA: 0x29D7FC0
	|-List<ChosenLeague.ClubValue>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29DB0D4 Offset: 0x29DB0D4 VA: 0x29DB0D4
	|-List<CameraState.CustomBlendable>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29DE17C Offset: 0x29DE17C VA: 0x29DE17C
	|-List<CinemachineClearShot.Pair>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29E11F0 Offset: 0x29E11F0 VA: 0x29E11F0
	|-List<CinemachineStateDrivenCamera.HashPair>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29E43BC Offset: 0x29E43BC VA: 0x29E43BC
	|-List<CupTeamsInfo>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29E7828 Offset: 0x29E7828 VA: 0x29E7828
	|-List<GifImageDesc>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29EAA5C Offset: 0x29EAA5C VA: 0x29EAA5C
	|-List<LeagueWeekNumInfo>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29EDE34 Offset: 0x29EDE34 VA: 0x29EDE34
	|-List<JsonPosition>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29B7BB0 Offset: 0x29B7BB0 VA: 0x29B7BB0
	|-List<StructMultiKey<object, object>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29BAFBC Offset: 0x29BAFBC VA: 0x29BAFBC
	|-List<BIHNode>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29BE568 Offset: 0x29BE568 VA: 0x29BE568
	|-List<DFNode>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29C17A0 Offset: 0x29C17A0 VA: 0x29C17A0
	|-List<HalfEdgeMesh.Face>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29C4B78 Offset: 0x29C4B78 VA: 0x29C4B78
	|-List<HalfEdgeMesh.HalfEdge>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29C810C Offset: 0x29C810C VA: 0x29C810C
	|-List<HalfEdgeMesh.Vertex>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29CB3DC Offset: 0x29CB3DC VA: 0x29CB3DC
	|-List<StructuralConstraint>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29CE6B8 Offset: 0x29CE6B8 VA: 0x29CE6B8
	|-List<PlayerConcernDebug.ClubConcernCount>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2AC5C7C Offset: 0x2AC5C7C VA: 0x2AC5C7C
	|-List<RatingBanding>.System.Collections.IList.IndexOf
	|-List<object>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29D18DC Offset: 0x29D18DC VA: 0x29D18DC
	|-List<SQLiteConnection.IndexedColumn>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29F2098 Offset: 0x29F2098 VA: 0x29F2098
	|-List<bool>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29F5138 Offset: 0x29F5138 VA: 0x29F5138
	|-List<byte>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29F81B4 Offset: 0x29F81B4 VA: 0x29F81B4
	|-List<char>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29FB2C8 Offset: 0x29FB2C8 VA: 0x29FB2C8
	|-List<DictionaryEntry>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29FE410 Offset: 0x29FE410 VA: 0x29FE410
	|-List<KeyValuePair<DateTime, object>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2A01558 Offset: 0x2A01558 VA: 0x2A01558
	|-List<KeyValuePair<short, object>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2A04600 Offset: 0x2A04600 VA: 0x2A04600
	|-List<KeyValuePair<int, byte>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2A07714 Offset: 0x2A07714 VA: 0x2A07714
	|-List<KeyValuePair<int, DateTime>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2A0A7BC Offset: 0x2A0A7BC VA: 0x2A0A7BC
	|-List<KeyValuePair<int, short>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29531E4 Offset: 0x29531E4 VA: 0x29531E4
	|-List<KeyValuePair<int, int>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29562F8 Offset: 0x29562F8 VA: 0x29562F8
	|-List<KeyValuePair<int, object>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29593A0 Offset: 0x29593A0 VA: 0x29593A0
	|-List<KeyValuePair<int, float>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x295C4B4 Offset: 0x295C4B4 VA: 0x295C4B4
	|-List<KeyValuePair<object, object>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x295F5FC Offset: 0x295F5FC VA: 0x295F5FC
	|-List<KeyValuePair<object, float>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29626A4 Offset: 0x29626A4 VA: 0x29626A4
	|-List<KeyValuePair<float, int>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2965718 Offset: 0x2965718 VA: 0x2965718
	|-List<DateTime>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x296882C Offset: 0x296882C VA: 0x296882C
	|-List<DateTimeOffset>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x296B974 Offset: 0x296B974 VA: 0x296B974
	|-List<Decimal>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2AAD7A0 Offset: 0x2AAD7A0 VA: 0x2AAD7A0
	|-List<double>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2AB08B8 Offset: 0x2AB08B8 VA: 0x2AB08B8
	|-List<ZipGenericExtraField>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2AB3960 Offset: 0x2AB3960 VA: 0x2AB3960
	|-List<short>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2AB69D4 Offset: 0x2AB69D4 VA: 0x2AB69D4
	|-List<int>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2AB9A48 Offset: 0x2AB9A48 VA: 0x2AB9A48
	|-List<Int32Enum>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2ABCABC Offset: 0x2ABCABC VA: 0x2ABCABC
	|-List<long>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2ABFB30 Offset: 0x2ABFB30 VA: 0x2ABFB30
	|-List<IntPtr>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2AC2C44 Offset: 0x2AC2C44 VA: 0x2AC2C44
	|-List<InterpretedFrameInfo>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2A4E1D8 Offset: 0x2A4E1D8 VA: 0x2A4E1D8
	|-List<sbyte>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2A5127C Offset: 0x2A5127C VA: 0x2A5127C
	|-List<float>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2A542F4 Offset: 0x2A542F4 VA: 0x2A542F4
	|-List<TimeSpan>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2A57368 Offset: 0x2A57368 VA: 0x2A57368
	|-List<ushort>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2A5A3DC Offset: 0x2A5A3DC VA: 0x2A5A3DC
	|-List<uint>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2A5D450 Offset: 0x2A5D450 VA: 0x2A5D450
	|-List<ulong>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2A60564 Offset: 0x2A60564 VA: 0x2A60564
	|-List<ValueTuple<int, object>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2A63970 Offset: 0x2A63970 VA: 0x2A63970
	|-List<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2A66C40 Offset: 0x2A66C40 VA: 0x2A66C40
	|-List<RangePositionInfo>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x28C4628 Offset: 0x28C4628 VA: 0x28C4628
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x28C7A4C Offset: 0x28C7A4C VA: 0x28C7A4C
	|-List<TexturePacker.SpriteData>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x28CB088 Offset: 0x28CB088 VA: 0x28CB088
	|-List<Settings.NotificationProfile>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x28CE2F8 Offset: 0x28CE2F8 VA: 0x28CE2F8
	|-List<AnimatorClipInfo>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x28D140C Offset: 0x28D140C VA: 0x28D140C
	|-List<BeforeRenderHelper.OrderBlock>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x28D44BC Offset: 0x28D44BC VA: 0x28D44BC
	|-List<Color32>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x28D7680 Offset: 0x28D7680 VA: 0x28D7680
	|-List<Color>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x28DAB30 Offset: 0x28DAB30 VA: 0x28DAB30
	|-List<RaycastResult>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x28DDF08 Offset: 0x28DDF08 VA: 0x28DDF08
	|-List<RenderGraphMutableResource>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x293629C Offset: 0x293629C VA: 0x293629C
	|-List<RenderGraphResource>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2939674 Offset: 0x2939674 VA: 0x2939674
	|-List<ContourVertex>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x293CC04 Offset: 0x293CC04 VA: 0x293CC04
	|-List<ShadowUtility.Edge>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x293FED0 Offset: 0x293FED0 VA: 0x293FED0
	|-List<GradientAlphaKey>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29432D4 Offset: 0x29432D4 VA: 0x29432D4
	|-List<GradientColorKey>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2946880 Offset: 0x2946880 VA: 0x2946880
	|-List<Matrix4x4>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2949B58 Offset: 0x2949B58 VA: 0x2949B58
	|-List<Playable>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x294CE34 Offset: 0x294CE34 VA: 0x294CE34
	|-List<PlayableBinding>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2950100 Offset: 0x2950100 VA: 0x2950100
	|-List<Quaternion>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2979D60 Offset: 0x2979D60 VA: 0x2979D60
	|-List<RaycastHit2D>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x297CFA8 Offset: 0x297CFA8 VA: 0x297CFA8
	|-List<ShaderTagId>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x29800C4 Offset: 0x29800C4 VA: 0x29800C4
	|-List<GlyphRect>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2983508 Offset: 0x2983508 VA: 0x2983508
	|-List<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2986AAC Offset: 0x2986AAC VA: 0x2986AAC
	|-List<IntervalTreeNode>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x298A040 Offset: 0x298A040 VA: 0x298A040
	|-List<IntervalTree.Entry<object>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x298D5D4 Offset: 0x298D5D4 VA: 0x298D5D4
	|-List<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x299094C Offset: 0x299094C VA: 0x299094C
	|-List<UICharInfo>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2993AFC Offset: 0x2993AFC VA: 0x2993AFC
	|-List<UILineInfo>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2633A00 Offset: 0x2633A00 VA: 0x2633A00
	|-List<UIVertex>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2636FD4 Offset: 0x2636FD4 VA: 0x2636FD4
	|-List<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x263A29C Offset: 0x263A29C VA: 0x263A29C
	|-List<Vector2>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x263D484 Offset: 0x263D484 VA: 0x263D484
	|-List<Vector3>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x26406DC Offset: 0x26406DC VA: 0x26406DC
	|-List<Vector4>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x2643B24 Offset: 0x2643B24 VA: 0x2643B24
	|-List<paragraph>.System.Collections.IList.IndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public void Insert(int index, T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2AC5DBC Offset: 0x2AC5DBC VA: 0x2AC5DBC
	|-List<AwardsContainer>.Insert
	|-List<ChosenLeague>.Insert
	|-List<CinemachineBrain>.Insert
	|-List<CinemachineVirtualCameraBase>.Insert
	|-List<ClubObjectivesData>.Insert
	|-List<Cup>.Insert
	|-List<FixtureSet>.Insert
	|-List<ManagedAttributes>.Insert
	|-List<ManagedRating>.Insert
	|-List<Manager>.Insert
	|-List<IXmlNode>.Insert
	|-List<ObiParticleGroup>.Insert
	|-List<RatingBanding>.Insert
	|-List<ScheduledMessage>.Insert
	|-List<SeasonLog>.Insert
	|-List<Directory.SearchData>.Insert
	|-List<object>.Insert
	|-List<string>.Insert
	|-List<XPathNavigator>.Insert
	|-List<EventSystem>.Insert
	|-List<Light2D>.Insert
	|-List<ShadowCasterGroup2D>.Insert
	|-List<cEvent>.Insert
	|-List<cPerson>.Insert
	|
	|-RVA: 0x1E62CB4 Offset: 0x1E62CB4 VA: 0x1E62CB4
	|-List<BidStackData>.Insert
	|
	|-RVA: 0x1E65F84 Offset: 0x1E65F84 VA: 0x1E65F84
	|-List<ButtonInfo>.Insert
	|
	|-RVA: 0x1E6938C Offset: 0x1E6938C VA: 0x1E6938C
	|-List<CandleChartData.CandleValue>.Insert
	|
	|-RVA: 0x1E6C658 Offset: 0x1E6C658 VA: 0x1E6C658
	|-List<DoubleVector2>.Insert
	|
	|-RVA: 0x1E6F874 Offset: 0x1E6F874 VA: 0x1E6F874
	|-List<DoubleVector3>.Insert
	|
	|-RVA: 0x29D4E98 Offset: 0x29D4E98 VA: 0x29D4E98
	|-List<MixedSeriesGenericValue>.Insert
	|
	|-RVA: 0x29D8104 Offset: 0x29D8104 VA: 0x29D8104
	|-List<ChosenLeague.ClubValue>.Insert
	|
	|-RVA: 0x29DB218 Offset: 0x29DB218 VA: 0x29DB218
	|-List<CameraState.CustomBlendable>.Insert
	|
	|-RVA: 0x29DE2C0 Offset: 0x29DE2C0 VA: 0x29DE2C0
	|-List<CinemachineClearShot.Pair>.Insert
	|
	|-RVA: 0x29E1334 Offset: 0x29E1334 VA: 0x29E1334
	|-List<CinemachineStateDrivenCamera.HashPair>.Insert
	|
	|-RVA: 0x29E4508 Offset: 0x29E4508 VA: 0x29E4508
	|-List<CupTeamsInfo>.Insert
	|
	|-RVA: 0x29E7970 Offset: 0x29E7970 VA: 0x29E7970
	|-List<GifImageDesc>.Insert
	|
	|-RVA: 0x29EABA0 Offset: 0x29EABA0 VA: 0x29EABA0
	|-List<LeagueWeekNumInfo>.Insert
	|
	|-RVA: 0x29EDF7C Offset: 0x29EDF7C VA: 0x29EDF7C
	|-List<JsonPosition>.Insert
	|
	|-RVA: 0x29B7CF4 Offset: 0x29B7CF4 VA: 0x29B7CF4
	|-List<StructMultiKey<object, object>>.Insert
	|
	|-RVA: 0x29BB104 Offset: 0x29BB104 VA: 0x29BB104
	|-List<BIHNode>.Insert
	|
	|-RVA: 0x29BE6B0 Offset: 0x29BE6B0 VA: 0x29BE6B0
	|-List<DFNode>.Insert
	|
	|-RVA: 0x29C18E4 Offset: 0x29C18E4 VA: 0x29C18E4
	|-List<HalfEdgeMesh.Face>.Insert
	|
	|-RVA: 0x29C4CC0 Offset: 0x29C4CC0 VA: 0x29C4CC0
	|-List<HalfEdgeMesh.HalfEdge>.Insert
	|
	|-RVA: 0x29C8254 Offset: 0x29C8254 VA: 0x29C8254
	|-List<HalfEdgeMesh.Vertex>.Insert
	|
	|-RVA: 0x29CB520 Offset: 0x29CB520 VA: 0x29CB520
	|-List<StructuralConstraint>.Insert
	|
	|-RVA: 0x29CE7F8 Offset: 0x29CE7F8 VA: 0x29CE7F8
	|-List<PlayerConcernDebug.ClubConcernCount>.Insert
	|
	|-RVA: 0x29D1A20 Offset: 0x29D1A20 VA: 0x29D1A20
	|-List<SQLiteConnection.IndexedColumn>.Insert
	|
	|-RVA: 0x29F21DC Offset: 0x29F21DC VA: 0x29F21DC
	|-List<bool>.Insert
	|
	|-RVA: 0x29F527C Offset: 0x29F527C VA: 0x29F527C
	|-List<byte>.Insert
	|
	|-RVA: 0x29F82F8 Offset: 0x29F82F8 VA: 0x29F82F8
	|-List<char>.Insert
	|
	|-RVA: 0x29FB40C Offset: 0x29FB40C VA: 0x29FB40C
	|-List<DictionaryEntry>.Insert
	|
	|-RVA: 0x29FE554 Offset: 0x29FE554 VA: 0x29FE554
	|-List<KeyValuePair<DateTime, object>>.Insert
	|
	|-RVA: 0x2A0169C Offset: 0x2A0169C VA: 0x2A0169C
	|-List<KeyValuePair<short, object>>.Insert
	|
	|-RVA: 0x2A04744 Offset: 0x2A04744 VA: 0x2A04744
	|-List<KeyValuePair<int, byte>>.Insert
	|
	|-RVA: 0x2A07858 Offset: 0x2A07858 VA: 0x2A07858
	|-List<KeyValuePair<int, DateTime>>.Insert
	|
	|-RVA: 0x2A0A900 Offset: 0x2A0A900 VA: 0x2A0A900
	|-List<KeyValuePair<int, short>>.Insert
	|
	|-RVA: 0x2953328 Offset: 0x2953328 VA: 0x2953328
	|-List<KeyValuePair<int, int>>.Insert
	|
	|-RVA: 0x295643C Offset: 0x295643C VA: 0x295643C
	|-List<KeyValuePair<int, object>>.Insert
	|
	|-RVA: 0x29594E4 Offset: 0x29594E4 VA: 0x29594E4
	|-List<KeyValuePair<int, float>>.Insert
	|
	|-RVA: 0x295C5F8 Offset: 0x295C5F8 VA: 0x295C5F8
	|-List<KeyValuePair<object, object>>.Insert
	|
	|-RVA: 0x295F740 Offset: 0x295F740 VA: 0x295F740
	|-List<KeyValuePair<object, float>>.Insert
	|
	|-RVA: 0x29627E8 Offset: 0x29627E8 VA: 0x29627E8
	|-List<KeyValuePair<float, int>>.Insert
	|
	|-RVA: 0x296585C Offset: 0x296585C VA: 0x296585C
	|-List<DateTime>.Insert
	|
	|-RVA: 0x2968970 Offset: 0x2968970 VA: 0x2968970
	|-List<DateTimeOffset>.Insert
	|
	|-RVA: 0x296BAB8 Offset: 0x296BAB8 VA: 0x296BAB8
	|-List<Decimal>.Insert
	|
	|-RVA: 0x2AAD8E4 Offset: 0x2AAD8E4 VA: 0x2AAD8E4
	|-List<double>.Insert
	|
	|-RVA: 0x2AB09FC Offset: 0x2AB09FC VA: 0x2AB09FC
	|-List<ZipGenericExtraField>.Insert
	|
	|-RVA: 0x2AB3AA4 Offset: 0x2AB3AA4 VA: 0x2AB3AA4
	|-List<short>.Insert
	|
	|-RVA: 0x2AB6B18 Offset: 0x2AB6B18 VA: 0x2AB6B18
	|-List<int>.Insert
	|
	|-RVA: 0x2AB9B8C Offset: 0x2AB9B8C VA: 0x2AB9B8C
	|-List<Int32Enum>.Insert
	|
	|-RVA: 0x2ABCC00 Offset: 0x2ABCC00 VA: 0x2ABCC00
	|-List<long>.Insert
	|
	|-RVA: 0x2ABFC74 Offset: 0x2ABFC74 VA: 0x2ABFC74
	|-List<IntPtr>.Insert
	|
	|-RVA: 0x2AC2D88 Offset: 0x2AC2D88 VA: 0x2AC2D88
	|-List<InterpretedFrameInfo>.Insert
	|
	|-RVA: 0x2A4E31C Offset: 0x2A4E31C VA: 0x2A4E31C
	|-List<sbyte>.Insert
	|
	|-RVA: 0x2A513C0 Offset: 0x2A513C0 VA: 0x2A513C0
	|-List<float>.Insert
	|
	|-RVA: 0x2A54438 Offset: 0x2A54438 VA: 0x2A54438
	|-List<TimeSpan>.Insert
	|
	|-RVA: 0x2A574AC Offset: 0x2A574AC VA: 0x2A574AC
	|-List<ushort>.Insert
	|
	|-RVA: 0x2A5A520 Offset: 0x2A5A520 VA: 0x2A5A520
	|-List<uint>.Insert
	|
	|-RVA: 0x2A5D594 Offset: 0x2A5D594 VA: 0x2A5D594
	|-List<ulong>.Insert
	|
	|-RVA: 0x2A606A8 Offset: 0x2A606A8 VA: 0x2A606A8
	|-List<ValueTuple<int, object>>.Insert
	|
	|-RVA: 0x2A63AB8 Offset: 0x2A63AB8 VA: 0x2A63AB8
	|-List<ValueTuple<object, ValueTuple<object, int>>>.Insert
	|
	|-RVA: 0x2A66D84 Offset: 0x2A66D84 VA: 0x2A66D84
	|-List<RangePositionInfo>.Insert
	|
	|-RVA: 0x28C476C Offset: 0x28C476C VA: 0x28C476C
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.Insert
	|
	|-RVA: 0x28C7B94 Offset: 0x28C7B94 VA: 0x28C7B94
	|-List<TexturePacker.SpriteData>.Insert
	|
	|-RVA: 0x28CB1D0 Offset: 0x28CB1D0 VA: 0x28CB1D0
	|-List<Settings.NotificationProfile>.Insert
	|
	|-RVA: 0x28CE43C Offset: 0x28CE43C VA: 0x28CE43C
	|-List<AnimatorClipInfo>.Insert
	|
	|-RVA: 0x28D1550 Offset: 0x28D1550 VA: 0x28D1550
	|-List<BeforeRenderHelper.OrderBlock>.Insert
	|
	|-RVA: 0x28D4600 Offset: 0x28D4600 VA: 0x28D4600
	|-List<Color32>.Insert
	|
	|-RVA: 0x28D77C8 Offset: 0x28D77C8 VA: 0x28D77C8
	|-List<Color>.Insert
	|
	|-RVA: 0x28DAC78 Offset: 0x28DAC78 VA: 0x28DAC78
	|-List<RaycastResult>.Insert
	|
	|-RVA: 0x28DE050 Offset: 0x28DE050 VA: 0x28DE050
	|-List<RenderGraphMutableResource>.Insert
	|
	|-RVA: 0x29363E0 Offset: 0x29363E0 VA: 0x29363E0
	|-List<RenderGraphResource>.Insert
	|
	|-RVA: 0x29397BC Offset: 0x29397BC VA: 0x29397BC
	|-List<ContourVertex>.Insert
	|
	|-RVA: 0x293CD4C Offset: 0x293CD4C VA: 0x293CD4C
	|-List<ShadowUtility.Edge>.Insert
	|
	|-RVA: 0x2940014 Offset: 0x2940014 VA: 0x2940014
	|-List<GradientAlphaKey>.Insert
	|
	|-RVA: 0x294341C Offset: 0x294341C VA: 0x294341C
	|-List<GradientColorKey>.Insert
	|
	|-RVA: 0x29469C8 Offset: 0x29469C8 VA: 0x29469C8
	|-List<Matrix4x4>.Insert
	|
	|-RVA: 0x2949C9C Offset: 0x2949C9C VA: 0x2949C9C
	|-List<Playable>.Insert
	|
	|-RVA: 0x294CF74 Offset: 0x294CF74 VA: 0x294CF74
	|-List<PlayableBinding>.Insert
	|
	|-RVA: 0x2950248 Offset: 0x2950248 VA: 0x2950248
	|-List<Quaternion>.Insert
	|
	|-RVA: 0x2979EA8 Offset: 0x2979EA8 VA: 0x2979EA8
	|-List<RaycastHit2D>.Insert
	|
	|-RVA: 0x297D0EC Offset: 0x297D0EC VA: 0x297D0EC
	|-List<ShaderTagId>.Insert
	|
	|-RVA: 0x2980208 Offset: 0x2980208 VA: 0x2980208
	|-List<GlyphRect>.Insert
	|
	|-RVA: 0x2983650 Offset: 0x2983650 VA: 0x2983650
	|-List<AnimationOutputWeightProcessor.WeightInfo>.Insert
	|
	|-RVA: 0x2986BF4 Offset: 0x2986BF4 VA: 0x2986BF4
	|-List<IntervalTreeNode>.Insert
	|
	|-RVA: 0x298A188 Offset: 0x298A188 VA: 0x298A188
	|-List<IntervalTree.Entry<object>>.Insert
	|
	|-RVA: 0x298D71C Offset: 0x298D71C VA: 0x298D71C
	|-List<TimeNotificationBehaviour.NotificationEntry>.Insert
	|
	|-RVA: 0x2990A94 Offset: 0x2990A94 VA: 0x2990A94
	|-List<UICharInfo>.Insert
	|
	|-RVA: 0x2993C40 Offset: 0x2993C40 VA: 0x2993C40
	|-List<UILineInfo>.Insert
	|
	|-RVA: 0x2633B48 Offset: 0x2633B48 VA: 0x2633B48
	|-List<UIVertex>.Insert
	|
	|-RVA: 0x263711C Offset: 0x263711C VA: 0x263711C
	|-List<UnitySynchronizationContext.WorkRequest>.Insert
	|
	|-RVA: 0x263A3E0 Offset: 0x263A3E0 VA: 0x263A3E0
	|-List<Vector2>.Insert
	|
	|-RVA: 0x263D5CC Offset: 0x263D5CC VA: 0x263D5CC
	|-List<Vector3>.Insert
	|
	|-RVA: 0x2640824 Offset: 0x2640824 VA: 0x2640824
	|-List<Vector4>.Insert
	|
	|-RVA: 0x2643C6C Offset: 0x2643C6C VA: 0x2643C6C
	|-List<paragraph>.Insert
	*/

	// RVA: -1 Offset: -1 Slot: 26
	private void System.Collections.IList.Insert(int index, object item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E62DCC Offset: 0x1E62DCC VA: 0x1E62DCC
	|-List<BidStackData>.System.Collections.IList.Insert
	|
	|-RVA: 0x1E66074 Offset: 0x1E66074 VA: 0x1E66074
	|-List<ButtonInfo>.System.Collections.IList.Insert
	|
	|-RVA: 0x1E694A4 Offset: 0x1E694A4 VA: 0x1E694A4
	|-List<CandleChartData.CandleValue>.System.Collections.IList.Insert
	|
	|-RVA: 0x1E6C748 Offset: 0x1E6C748 VA: 0x1E6C748
	|-List<DoubleVector2>.System.Collections.IList.Insert
	|
	|-RVA: 0x1E6F978 Offset: 0x1E6F978 VA: 0x1E6F978
	|-List<DoubleVector3>.System.Collections.IList.Insert
	|
	|-RVA: 0x29D4FB0 Offset: 0x29D4FB0 VA: 0x29D4FB0
	|-List<MixedSeriesGenericValue>.System.Collections.IList.Insert
	|
	|-RVA: 0x29D81E4 Offset: 0x29D81E4 VA: 0x29D81E4
	|-List<ChosenLeague.ClubValue>.System.Collections.IList.Insert
	|
	|-RVA: 0x29DB308 Offset: 0x29DB308 VA: 0x29DB308
	|-List<CameraState.CustomBlendable>.System.Collections.IList.Insert
	|
	|-RVA: 0x29DE3A0 Offset: 0x29DE3A0 VA: 0x29DE3A0
	|-List<CinemachineClearShot.Pair>.System.Collections.IList.Insert
	|
	|-RVA: 0x29E1414 Offset: 0x29E1414 VA: 0x29E1414
	|-List<CinemachineStateDrivenCamera.HashPair>.System.Collections.IList.Insert
	|
	|-RVA: 0x29E45F4 Offset: 0x29E45F4 VA: 0x29E45F4
	|-List<CupTeamsInfo>.System.Collections.IList.Insert
	|
	|-RVA: 0x29E7A88 Offset: 0x29E7A88 VA: 0x29E7A88
	|-List<GifImageDesc>.System.Collections.IList.Insert
	|
	|-RVA: 0x29EAC80 Offset: 0x29EAC80 VA: 0x29EAC80
	|-List<LeagueWeekNumInfo>.System.Collections.IList.Insert
	|
	|-RVA: 0x29EE094 Offset: 0x29EE094 VA: 0x29EE094
	|-List<JsonPosition>.System.Collections.IList.Insert
	|
	|-RVA: 0x29B7DE4 Offset: 0x29B7DE4 VA: 0x29B7DE4
	|-List<StructMultiKey<object, object>>.System.Collections.IList.Insert
	|
	|-RVA: 0x29BB21C Offset: 0x29BB21C VA: 0x29BB21C
	|-List<BIHNode>.System.Collections.IList.Insert
	|
	|-RVA: 0x29BE7C8 Offset: 0x29BE7C8 VA: 0x29BE7C8
	|-List<DFNode>.System.Collections.IList.Insert
	|
	|-RVA: 0x29C19C4 Offset: 0x29C19C4 VA: 0x29C19C4
	|-List<HalfEdgeMesh.Face>.System.Collections.IList.Insert
	|
	|-RVA: 0x29C4DD8 Offset: 0x29C4DD8 VA: 0x29C4DD8
	|-List<HalfEdgeMesh.HalfEdge>.System.Collections.IList.Insert
	|
	|-RVA: 0x29C836C Offset: 0x29C836C VA: 0x29C836C
	|-List<HalfEdgeMesh.Vertex>.System.Collections.IList.Insert
	|
	|-RVA: 0x29CB610 Offset: 0x29CB610 VA: 0x29CB610
	|-List<StructuralConstraint>.System.Collections.IList.Insert
	|
	|-RVA: 0x29CE8F8 Offset: 0x29CE8F8 VA: 0x29CE8F8
	|-List<PlayerConcernDebug.ClubConcernCount>.System.Collections.IList.Insert
	|
	|-RVA: 0x2AC5E9C Offset: 0x2AC5E9C VA: 0x2AC5E9C
	|-List<RatingBanding>.System.Collections.IList.Insert
	|-List<object>.System.Collections.IList.Insert
	|
	|-RVA: 0x29D1B10 Offset: 0x29D1B10 VA: 0x29D1B10
	|-List<SQLiteConnection.IndexedColumn>.System.Collections.IList.Insert
	|
	|-RVA: 0x29F22C0 Offset: 0x29F22C0 VA: 0x29F22C0
	|-List<bool>.System.Collections.IList.Insert
	|
	|-RVA: 0x29F535C Offset: 0x29F535C VA: 0x29F535C
	|-List<byte>.System.Collections.IList.Insert
	|
	|-RVA: 0x29F83D8 Offset: 0x29F83D8 VA: 0x29F83D8
	|-List<char>.System.Collections.IList.Insert
	|
	|-RVA: 0x29FB4FC Offset: 0x29FB4FC VA: 0x29FB4FC
	|-List<DictionaryEntry>.System.Collections.IList.Insert
	|
	|-RVA: 0x29FE644 Offset: 0x29FE644 VA: 0x29FE644
	|-List<KeyValuePair<DateTime, object>>.System.Collections.IList.Insert
	|
	|-RVA: 0x2A0178C Offset: 0x2A0178C VA: 0x2A0178C
	|-List<KeyValuePair<short, object>>.System.Collections.IList.Insert
	|
	|-RVA: 0x2A04824 Offset: 0x2A04824 VA: 0x2A04824
	|-List<KeyValuePair<int, byte>>.System.Collections.IList.Insert
	|
	|-RVA: 0x2A07948 Offset: 0x2A07948 VA: 0x2A07948
	|-List<KeyValuePair<int, DateTime>>.System.Collections.IList.Insert
	|
	|-RVA: 0x2A0A9E0 Offset: 0x2A0A9E0 VA: 0x2A0A9E0
	|-List<KeyValuePair<int, short>>.System.Collections.IList.Insert
	|
	|-RVA: 0x2953408 Offset: 0x2953408 VA: 0x2953408
	|-List<KeyValuePair<int, int>>.System.Collections.IList.Insert
	|
	|-RVA: 0x295652C Offset: 0x295652C VA: 0x295652C
	|-List<KeyValuePair<int, object>>.System.Collections.IList.Insert
	|
	|-RVA: 0x29595C4 Offset: 0x29595C4 VA: 0x29595C4
	|-List<KeyValuePair<int, float>>.System.Collections.IList.Insert
	|
	|-RVA: 0x295C6E8 Offset: 0x295C6E8 VA: 0x295C6E8
	|-List<KeyValuePair<object, object>>.System.Collections.IList.Insert
	|
	|-RVA: 0x295F830 Offset: 0x295F830 VA: 0x295F830
	|-List<KeyValuePair<object, float>>.System.Collections.IList.Insert
	|
	|-RVA: 0x29628C8 Offset: 0x29628C8 VA: 0x29628C8
	|-List<KeyValuePair<float, int>>.System.Collections.IList.Insert
	|
	|-RVA: 0x296593C Offset: 0x296593C VA: 0x296593C
	|-List<DateTime>.System.Collections.IList.Insert
	|
	|-RVA: 0x2968A60 Offset: 0x2968A60 VA: 0x2968A60
	|-List<DateTimeOffset>.System.Collections.IList.Insert
	|
	|-RVA: 0x296BBA8 Offset: 0x296BBA8 VA: 0x296BBA8
	|-List<Decimal>.System.Collections.IList.Insert
	|
	|-RVA: 0x2AAD9CC Offset: 0x2AAD9CC VA: 0x2AAD9CC
	|-List<double>.System.Collections.IList.Insert
	|
	|-RVA: 0x2AB0AEC Offset: 0x2AB0AEC VA: 0x2AB0AEC
	|-List<ZipGenericExtraField>.System.Collections.IList.Insert
	|
	|-RVA: 0x2AB3B84 Offset: 0x2AB3B84 VA: 0x2AB3B84
	|-List<short>.System.Collections.IList.Insert
	|
	|-RVA: 0x2AB6BF8 Offset: 0x2AB6BF8 VA: 0x2AB6BF8
	|-List<int>.System.Collections.IList.Insert
	|
	|-RVA: 0x2AB9C6C Offset: 0x2AB9C6C VA: 0x2AB9C6C
	|-List<Int32Enum>.System.Collections.IList.Insert
	|
	|-RVA: 0x2ABCCE0 Offset: 0x2ABCCE0 VA: 0x2ABCCE0
	|-List<long>.System.Collections.IList.Insert
	|
	|-RVA: 0x2ABFD54 Offset: 0x2ABFD54 VA: 0x2ABFD54
	|-List<IntPtr>.System.Collections.IList.Insert
	|
	|-RVA: 0x2AC2E78 Offset: 0x2AC2E78 VA: 0x2AC2E78
	|-List<InterpretedFrameInfo>.System.Collections.IList.Insert
	|
	|-RVA: 0x2A4E3FC Offset: 0x2A4E3FC VA: 0x2A4E3FC
	|-List<sbyte>.System.Collections.IList.Insert
	|
	|-RVA: 0x2A514A8 Offset: 0x2A514A8 VA: 0x2A514A8
	|-List<float>.System.Collections.IList.Insert
	|
	|-RVA: 0x2A54518 Offset: 0x2A54518 VA: 0x2A54518
	|-List<TimeSpan>.System.Collections.IList.Insert
	|
	|-RVA: 0x2A5758C Offset: 0x2A5758C VA: 0x2A5758C
	|-List<ushort>.System.Collections.IList.Insert
	|
	|-RVA: 0x2A5A600 Offset: 0x2A5A600 VA: 0x2A5A600
	|-List<uint>.System.Collections.IList.Insert
	|
	|-RVA: 0x2A5D674 Offset: 0x2A5D674 VA: 0x2A5D674
	|-List<ulong>.System.Collections.IList.Insert
	|
	|-RVA: 0x2A60798 Offset: 0x2A60798 VA: 0x2A60798
	|-List<ValueTuple<int, object>>.System.Collections.IList.Insert
	|
	|-RVA: 0x2A63BD0 Offset: 0x2A63BD0 VA: 0x2A63BD0
	|-List<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.IList.Insert
	|
	|-RVA: 0x2A66E74 Offset: 0x2A66E74 VA: 0x2A66E74
	|-List<RangePositionInfo>.System.Collections.IList.Insert
	|
	|-RVA: 0x28C485C Offset: 0x28C485C VA: 0x28C485C
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.IList.Insert
	|
	|-RVA: 0x28C7CAC Offset: 0x28C7CAC VA: 0x28C7CAC
	|-List<TexturePacker.SpriteData>.System.Collections.IList.Insert
	|
	|-RVA: 0x28CB2E8 Offset: 0x28CB2E8 VA: 0x28CB2E8
	|-List<Settings.NotificationProfile>.System.Collections.IList.Insert
	|
	|-RVA: 0x28CE51C Offset: 0x28CE51C VA: 0x28CE51C
	|-List<AnimatorClipInfo>.System.Collections.IList.Insert
	|
	|-RVA: 0x28D1640 Offset: 0x28D1640 VA: 0x28D1640
	|-List<BeforeRenderHelper.OrderBlock>.System.Collections.IList.Insert
	|
	|-RVA: 0x28D46E0 Offset: 0x28D46E0 VA: 0x28D46E0
	|-List<Color32>.System.Collections.IList.Insert
	|
	|-RVA: 0x28D78CC Offset: 0x28D78CC VA: 0x28D78CC
	|-List<Color>.System.Collections.IList.Insert
	|
	|-RVA: 0x28DAD90 Offset: 0x28DAD90 VA: 0x28DAD90
	|-List<RaycastResult>.System.Collections.IList.Insert
	|
	|-RVA: 0x28DE148 Offset: 0x28DE148 VA: 0x28DE148
	|-List<RenderGraphMutableResource>.System.Collections.IList.Insert
	|
	|-RVA: 0x29364C0 Offset: 0x29364C0 VA: 0x29364C0
	|-List<RenderGraphResource>.System.Collections.IList.Insert
	|
	|-RVA: 0x29398D4 Offset: 0x29398D4 VA: 0x29398D4
	|-List<ContourVertex>.System.Collections.IList.Insert
	|
	|-RVA: 0x293CE64 Offset: 0x293CE64 VA: 0x293CE64
	|-List<ShadowUtility.Edge>.System.Collections.IList.Insert
	|
	|-RVA: 0x2940104 Offset: 0x2940104 VA: 0x2940104
	|-List<GradientAlphaKey>.System.Collections.IList.Insert
	|
	|-RVA: 0x2943534 Offset: 0x2943534 VA: 0x2943534
	|-List<GradientColorKey>.System.Collections.IList.Insert
	|
	|-RVA: 0x2946AE0 Offset: 0x2946AE0 VA: 0x2946AE0
	|-List<Matrix4x4>.System.Collections.IList.Insert
	|
	|-RVA: 0x2949D8C Offset: 0x2949D8C VA: 0x2949D8C
	|-List<Playable>.System.Collections.IList.Insert
	|
	|-RVA: 0x294D074 Offset: 0x294D074 VA: 0x294D074
	|-List<PlayableBinding>.System.Collections.IList.Insert
	|
	|-RVA: 0x295034C Offset: 0x295034C VA: 0x295034C
	|-List<Quaternion>.System.Collections.IList.Insert
	|
	|-RVA: 0x2979FC0 Offset: 0x2979FC0 VA: 0x2979FC0
	|-List<RaycastHit2D>.System.Collections.IList.Insert
	|
	|-RVA: 0x297D1CC Offset: 0x297D1CC VA: 0x297D1CC
	|-List<ShaderTagId>.System.Collections.IList.Insert
	|
	|-RVA: 0x29802F8 Offset: 0x29802F8 VA: 0x29802F8
	|-List<GlyphRect>.System.Collections.IList.Insert
	|
	|-RVA: 0x2983768 Offset: 0x2983768 VA: 0x2983768
	|-List<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.Insert
	|
	|-RVA: 0x2986D0C Offset: 0x2986D0C VA: 0x2986D0C
	|-List<IntervalTreeNode>.System.Collections.IList.Insert
	|
	|-RVA: 0x298A2A0 Offset: 0x298A2A0 VA: 0x298A2A0
	|-List<IntervalTree.Entry<object>>.System.Collections.IList.Insert
	|
	|-RVA: 0x298D834 Offset: 0x298D834 VA: 0x298D834
	|-List<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.Insert
	|
	|-RVA: 0x2990B98 Offset: 0x2990B98 VA: 0x2990B98
	|-List<UICharInfo>.System.Collections.IList.Insert
	|
	|-RVA: 0x2993D30 Offset: 0x2993D30 VA: 0x2993D30
	|-List<UILineInfo>.System.Collections.IList.Insert
	|
	|-RVA: 0x2633C60 Offset: 0x2633C60 VA: 0x2633C60
	|-List<UIVertex>.System.Collections.IList.Insert
	|
	|-RVA: 0x2637234 Offset: 0x2637234 VA: 0x2637234
	|-List<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.Insert
	|
	|-RVA: 0x263A4D0 Offset: 0x263A4D0 VA: 0x263A4D0
	|-List<Vector2>.System.Collections.IList.Insert
	|
	|-RVA: 0x263D6D0 Offset: 0x263D6D0 VA: 0x263D6D0
	|-List<Vector3>.System.Collections.IList.Insert
	|
	|-RVA: 0x2640928 Offset: 0x2640928 VA: 0x2640928
	|-List<Vector4>.System.Collections.IList.Insert
	|
	|-RVA: 0x2643D84 Offset: 0x2643D84 VA: 0x2643D84
	|-List<paragraph>.System.Collections.IList.Insert
	*/

	// RVA: -1 Offset: -1
	public void InsertRange(int index, IEnumerable<T> collection) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E62F8C Offset: 0x1E62F8C VA: 0x1E62F8C
	|-List<BidStackData>.InsertRange
	|
	|-RVA: 0x1E66228 Offset: 0x1E66228 VA: 0x1E66228
	|-List<ButtonInfo>.InsertRange
	|
	|-RVA: 0x1E69664 Offset: 0x1E69664 VA: 0x1E69664
	|-List<CandleChartData.CandleValue>.InsertRange
	|
	|-RVA: 0x1E6C8FC Offset: 0x1E6C8FC VA: 0x1E6C8FC
	|-List<DoubleVector2>.InsertRange
	|
	|-RVA: 0x1E6FB30 Offset: 0x1E6FB30 VA: 0x1E6FB30
	|-List<DoubleVector3>.InsertRange
	|
	|-RVA: 0x29D5170 Offset: 0x29D5170 VA: 0x29D5170
	|-List<MixedSeriesGenericValue>.InsertRange
	|
	|-RVA: 0x29D8398 Offset: 0x29D8398 VA: 0x29D8398
	|-List<ChosenLeague.ClubValue>.InsertRange
	|
	|-RVA: 0x29DB4BC Offset: 0x29DB4BC VA: 0x29DB4BC
	|-List<CameraState.CustomBlendable>.InsertRange
	|
	|-RVA: 0x29DE554 Offset: 0x29DE554 VA: 0x29DE554
	|-List<CinemachineClearShot.Pair>.InsertRange
	|
	|-RVA: 0x29E15C8 Offset: 0x29E15C8 VA: 0x29E15C8
	|-List<CinemachineStateDrivenCamera.HashPair>.InsertRange
	|
	|-RVA: 0x29E47B0 Offset: 0x29E47B0 VA: 0x29E47B0
	|-List<CupTeamsInfo>.InsertRange
	|
	|-RVA: 0x29E7C48 Offset: 0x29E7C48 VA: 0x29E7C48
	|-List<GifImageDesc>.InsertRange
	|
	|-RVA: 0x29EAE34 Offset: 0x29EAE34 VA: 0x29EAE34
	|-List<LeagueWeekNumInfo>.InsertRange
	|
	|-RVA: 0x29EE254 Offset: 0x29EE254 VA: 0x29EE254
	|-List<JsonPosition>.InsertRange
	|
	|-RVA: 0x29B7F98 Offset: 0x29B7F98 VA: 0x29B7F98
	|-List<StructMultiKey<object, object>>.InsertRange
	|
	|-RVA: 0x29BB3DC Offset: 0x29BB3DC VA: 0x29BB3DC
	|-List<BIHNode>.InsertRange
	|
	|-RVA: 0x29BE988 Offset: 0x29BE988 VA: 0x29BE988
	|-List<DFNode>.InsertRange
	|
	|-RVA: 0x29C1B78 Offset: 0x29C1B78 VA: 0x29C1B78
	|-List<HalfEdgeMesh.Face>.InsertRange
	|
	|-RVA: 0x29C4F98 Offset: 0x29C4F98 VA: 0x29C4F98
	|-List<HalfEdgeMesh.HalfEdge>.InsertRange
	|
	|-RVA: 0x29C852C Offset: 0x29C852C VA: 0x29C852C
	|-List<HalfEdgeMesh.Vertex>.InsertRange
	|
	|-RVA: 0x29CB7C4 Offset: 0x29CB7C4 VA: 0x29CB7C4
	|-List<StructuralConstraint>.InsertRange
	|
	|-RVA: 0x29CEAB0 Offset: 0x29CEAB0 VA: 0x29CEAB0
	|-List<PlayerConcernDebug.ClubConcernCount>.InsertRange
	|
	|-RVA: 0x29D1CC4 Offset: 0x29D1CC4 VA: 0x29D1CC4
	|-List<SQLiteConnection.IndexedColumn>.InsertRange
	|
	|-RVA: 0x29F2474 Offset: 0x29F2474 VA: 0x29F2474
	|-List<bool>.InsertRange
	|
	|-RVA: 0x29F5510 Offset: 0x29F5510 VA: 0x29F5510
	|-List<byte>.InsertRange
	|
	|-RVA: 0x29F858C Offset: 0x29F858C VA: 0x29F858C
	|-List<char>.InsertRange
	|
	|-RVA: 0x29FB6B0 Offset: 0x29FB6B0 VA: 0x29FB6B0
	|-List<DictionaryEntry>.InsertRange
	|
	|-RVA: 0x29FE7F8 Offset: 0x29FE7F8 VA: 0x29FE7F8
	|-List<KeyValuePair<DateTime, object>>.InsertRange
	|
	|-RVA: 0x2A01940 Offset: 0x2A01940 VA: 0x2A01940
	|-List<KeyValuePair<short, object>>.InsertRange
	|
	|-RVA: 0x2A049D8 Offset: 0x2A049D8 VA: 0x2A049D8
	|-List<KeyValuePair<int, byte>>.InsertRange
	|
	|-RVA: 0x2A07AFC Offset: 0x2A07AFC VA: 0x2A07AFC
	|-List<KeyValuePair<int, DateTime>>.InsertRange
	|
	|-RVA: 0x2A0AB94 Offset: 0x2A0AB94 VA: 0x2A0AB94
	|-List<KeyValuePair<int, short>>.InsertRange
	|
	|-RVA: 0x29535BC Offset: 0x29535BC VA: 0x29535BC
	|-List<KeyValuePair<int, int>>.InsertRange
	|
	|-RVA: 0x29566E0 Offset: 0x29566E0 VA: 0x29566E0
	|-List<KeyValuePair<int, object>>.InsertRange
	|
	|-RVA: 0x2959778 Offset: 0x2959778 VA: 0x2959778
	|-List<KeyValuePair<int, float>>.InsertRange
	|
	|-RVA: 0x295C89C Offset: 0x295C89C VA: 0x295C89C
	|-List<KeyValuePair<object, object>>.InsertRange
	|
	|-RVA: 0x295F9E4 Offset: 0x295F9E4 VA: 0x295F9E4
	|-List<KeyValuePair<object, float>>.InsertRange
	|
	|-RVA: 0x2962A7C Offset: 0x2962A7C VA: 0x2962A7C
	|-List<KeyValuePair<float, int>>.InsertRange
	|
	|-RVA: 0x2AC6044 Offset: 0x2AC6044 VA: 0x2AC6044
	|-List<DataRow>.InsertRange
	|-List<object>.InsertRange
	|-List<RegexNode>.InsertRange
	|
	|-RVA: 0x2965AF0 Offset: 0x2965AF0 VA: 0x2965AF0
	|-List<DateTime>.InsertRange
	|
	|-RVA: 0x2968C14 Offset: 0x2968C14 VA: 0x2968C14
	|-List<DateTimeOffset>.InsertRange
	|
	|-RVA: 0x296BD5C Offset: 0x296BD5C VA: 0x296BD5C
	|-List<Decimal>.InsertRange
	|
	|-RVA: 0x2AADB80 Offset: 0x2AADB80 VA: 0x2AADB80
	|-List<double>.InsertRange
	|
	|-RVA: 0x2AB0CA0 Offset: 0x2AB0CA0 VA: 0x2AB0CA0
	|-List<ZipGenericExtraField>.InsertRange
	|
	|-RVA: 0x2AB3D38 Offset: 0x2AB3D38 VA: 0x2AB3D38
	|-List<short>.InsertRange
	|
	|-RVA: 0x2AB6DAC Offset: 0x2AB6DAC VA: 0x2AB6DAC
	|-List<int>.InsertRange
	|
	|-RVA: 0x2AB9E20 Offset: 0x2AB9E20 VA: 0x2AB9E20
	|-List<Int32Enum>.InsertRange
	|
	|-RVA: 0x2ABCE94 Offset: 0x2ABCE94 VA: 0x2ABCE94
	|-List<long>.InsertRange
	|
	|-RVA: 0x2ABFF08 Offset: 0x2ABFF08 VA: 0x2ABFF08
	|-List<IntPtr>.InsertRange
	|
	|-RVA: 0x2AC302C Offset: 0x2AC302C VA: 0x2AC302C
	|-List<InterpretedFrameInfo>.InsertRange
	|
	|-RVA: 0x2A4E5B0 Offset: 0x2A4E5B0 VA: 0x2A4E5B0
	|-List<sbyte>.InsertRange
	|
	|-RVA: 0x2A5165C Offset: 0x2A5165C VA: 0x2A5165C
	|-List<float>.InsertRange
	|
	|-RVA: 0x2A546CC Offset: 0x2A546CC VA: 0x2A546CC
	|-List<TimeSpan>.InsertRange
	|
	|-RVA: 0x2A57740 Offset: 0x2A57740 VA: 0x2A57740
	|-List<ushort>.InsertRange
	|
	|-RVA: 0x2A5A7B4 Offset: 0x2A5A7B4 VA: 0x2A5A7B4
	|-List<uint>.InsertRange
	|
	|-RVA: 0x2A5D828 Offset: 0x2A5D828 VA: 0x2A5D828
	|-List<ulong>.InsertRange
	|
	|-RVA: 0x2A6094C Offset: 0x2A6094C VA: 0x2A6094C
	|-List<ValueTuple<int, object>>.InsertRange
	|
	|-RVA: 0x2A63D90 Offset: 0x2A63D90 VA: 0x2A63D90
	|-List<ValueTuple<object, ValueTuple<object, int>>>.InsertRange
	|
	|-RVA: 0x2A67028 Offset: 0x2A67028 VA: 0x2A67028
	|-List<RangePositionInfo>.InsertRange
	|
	|-RVA: 0x28C4A10 Offset: 0x28C4A10 VA: 0x28C4A10
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.InsertRange
	|
	|-RVA: 0x28C7E6C Offset: 0x28C7E6C VA: 0x28C7E6C
	|-List<TexturePacker.SpriteData>.InsertRange
	|
	|-RVA: 0x28CB4A8 Offset: 0x28CB4A8 VA: 0x28CB4A8
	|-List<Settings.NotificationProfile>.InsertRange
	|
	|-RVA: 0x28CE6D0 Offset: 0x28CE6D0 VA: 0x28CE6D0
	|-List<AnimatorClipInfo>.InsertRange
	|
	|-RVA: 0x28D17F4 Offset: 0x28D17F4 VA: 0x28D17F4
	|-List<BeforeRenderHelper.OrderBlock>.InsertRange
	|
	|-RVA: 0x28D4894 Offset: 0x28D4894 VA: 0x28D4894
	|-List<Color32>.InsertRange
	|
	|-RVA: 0x28D7A84 Offset: 0x28D7A84 VA: 0x28D7A84
	|-List<Color>.InsertRange
	|
	|-RVA: 0x28DAF50 Offset: 0x28DAF50 VA: 0x28DAF50
	|-List<RaycastResult>.InsertRange
	|
	|-RVA: 0x28DE300 Offset: 0x28DE300 VA: 0x28DE300
	|-List<RenderGraphMutableResource>.InsertRange
	|
	|-RVA: 0x2936674 Offset: 0x2936674 VA: 0x2936674
	|-List<RenderGraphResource>.InsertRange
	|
	|-RVA: 0x2939A94 Offset: 0x2939A94 VA: 0x2939A94
	|-List<ContourVertex>.InsertRange
	|
	|-RVA: 0x293D024 Offset: 0x293D024 VA: 0x293D024
	|-List<ShadowUtility.Edge>.InsertRange
	|
	|-RVA: 0x29402B8 Offset: 0x29402B8 VA: 0x29402B8
	|-List<GradientAlphaKey>.InsertRange
	|
	|-RVA: 0x29436F4 Offset: 0x29436F4 VA: 0x29436F4
	|-List<GradientColorKey>.InsertRange
	|
	|-RVA: 0x2946CA0 Offset: 0x2946CA0 VA: 0x2946CA0
	|-List<Matrix4x4>.InsertRange
	|
	|-RVA: 0x2949F40 Offset: 0x2949F40 VA: 0x2949F40
	|-List<Playable>.InsertRange
	|
	|-RVA: 0x294D22C Offset: 0x294D22C VA: 0x294D22C
	|-List<PlayableBinding>.InsertRange
	|
	|-RVA: 0x2950504 Offset: 0x2950504 VA: 0x2950504
	|-List<Quaternion>.InsertRange
	|
	|-RVA: 0x297A180 Offset: 0x297A180 VA: 0x297A180
	|-List<RaycastHit2D>.InsertRange
	|
	|-RVA: 0x297D380 Offset: 0x297D380 VA: 0x297D380
	|-List<ShaderTagId>.InsertRange
	|
	|-RVA: 0x29804AC Offset: 0x29804AC VA: 0x29804AC
	|-List<GlyphRect>.InsertRange
	|
	|-RVA: 0x2983928 Offset: 0x2983928 VA: 0x2983928
	|-List<AnimationOutputWeightProcessor.WeightInfo>.InsertRange
	|
	|-RVA: 0x2986ECC Offset: 0x2986ECC VA: 0x2986ECC
	|-List<IntervalTreeNode>.InsertRange
	|
	|-RVA: 0x298A460 Offset: 0x298A460 VA: 0x298A460
	|-List<IntervalTree.Entry<object>>.InsertRange
	|
	|-RVA: 0x298D9F4 Offset: 0x298D9F4 VA: 0x298D9F4
	|-List<TimeNotificationBehaviour.NotificationEntry>.InsertRange
	|
	|-RVA: 0x2990D50 Offset: 0x2990D50 VA: 0x2990D50
	|-List<UICharInfo>.InsertRange
	|
	|-RVA: 0x2993EE4 Offset: 0x2993EE4 VA: 0x2993EE4
	|-List<UILineInfo>.InsertRange
	|
	|-RVA: 0x2633E20 Offset: 0x2633E20 VA: 0x2633E20
	|-List<UIVertex>.InsertRange
	|
	|-RVA: 0x26373F4 Offset: 0x26373F4 VA: 0x26373F4
	|-List<UnitySynchronizationContext.WorkRequest>.InsertRange
	|
	|-RVA: 0x263A684 Offset: 0x263A684 VA: 0x263A684
	|-List<Vector2>.InsertRange
	|
	|-RVA: 0x263D888 Offset: 0x263D888 VA: 0x263D888
	|-List<Vector3>.InsertRange
	|
	|-RVA: 0x2640AE0 Offset: 0x2640AE0 VA: 0x2640AE0
	|-List<Vector4>.InsertRange
	|
	|-RVA: 0x2643F44 Offset: 0x2643F44 VA: 0x2643F44
	|-List<paragraph>.InsertRange
	*/

	// RVA: -1 Offset: -1
	public int LastIndexOf(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E63480 Offset: 0x1E63480 VA: 0x1E63480
	|-List<BidStackData>.LastIndexOf
	|
	|-RVA: 0x1E666FC Offset: 0x1E666FC VA: 0x1E666FC
	|-List<ButtonInfo>.LastIndexOf
	|
	|-RVA: 0x1E69B58 Offset: 0x1E69B58 VA: 0x1E69B58
	|-List<CandleChartData.CandleValue>.LastIndexOf
	|
	|-RVA: 0x1E6CDC8 Offset: 0x1E6CDC8 VA: 0x1E6CDC8
	|-List<DoubleVector2>.LastIndexOf
	|
	|-RVA: 0x1E6FFFC Offset: 0x1E6FFFC VA: 0x1E6FFFC
	|-List<DoubleVector3>.LastIndexOf
	|
	|-RVA: 0x29D566C Offset: 0x29D566C VA: 0x29D566C
	|-List<MixedSeriesGenericValue>.LastIndexOf
	|
	|-RVA: 0x29D8868 Offset: 0x29D8868 VA: 0x29D8868
	|-List<ChosenLeague.ClubValue>.LastIndexOf
	|
	|-RVA: 0x29DB990 Offset: 0x29DB990 VA: 0x29DB990
	|-List<CameraState.CustomBlendable>.LastIndexOf
	|
	|-RVA: 0x29DEA24 Offset: 0x29DEA24 VA: 0x29DEA24
	|-List<CinemachineClearShot.Pair>.LastIndexOf
	|
	|-RVA: 0x29E1A98 Offset: 0x29E1A98 VA: 0x29E1A98
	|-List<CinemachineStateDrivenCamera.HashPair>.LastIndexOf
	|
	|-RVA: 0x29E4C8C Offset: 0x29E4C8C VA: 0x29E4C8C
	|-List<CupTeamsInfo>.LastIndexOf
	|
	|-RVA: 0x29E813C Offset: 0x29E813C VA: 0x29E813C
	|-List<GifImageDesc>.LastIndexOf
	|
	|-RVA: 0x29EB304 Offset: 0x29EB304 VA: 0x29EB304
	|-List<LeagueWeekNumInfo>.LastIndexOf
	|
	|-RVA: 0x29EE748 Offset: 0x29EE748 VA: 0x29EE748
	|-List<JsonPosition>.LastIndexOf
	|
	|-RVA: 0x29B846C Offset: 0x29B846C VA: 0x29B846C
	|-List<StructMultiKey<object, object>>.LastIndexOf
	|
	|-RVA: 0x29BB8D0 Offset: 0x29BB8D0 VA: 0x29BB8D0
	|-List<BIHNode>.LastIndexOf
	|
	|-RVA: 0x29BEE7C Offset: 0x29BEE7C VA: 0x29BEE7C
	|-List<DFNode>.LastIndexOf
	|
	|-RVA: 0x29C2048 Offset: 0x29C2048 VA: 0x29C2048
	|-List<HalfEdgeMesh.Face>.LastIndexOf
	|
	|-RVA: 0x29C548C Offset: 0x29C548C VA: 0x29C548C
	|-List<HalfEdgeMesh.HalfEdge>.LastIndexOf
	|
	|-RVA: 0x29C8A20 Offset: 0x29C8A20 VA: 0x29C8A20
	|-List<HalfEdgeMesh.Vertex>.LastIndexOf
	|
	|-RVA: 0x29CBC98 Offset: 0x29CBC98 VA: 0x29CBC98
	|-List<StructuralConstraint>.LastIndexOf
	|
	|-RVA: 0x29CEF9C Offset: 0x29CEF9C VA: 0x29CEF9C
	|-List<PlayerConcernDebug.ClubConcernCount>.LastIndexOf
	|
	|-RVA: 0x29D2198 Offset: 0x29D2198 VA: 0x29D2198
	|-List<SQLiteConnection.IndexedColumn>.LastIndexOf
	|
	|-RVA: 0x29F2944 Offset: 0x29F2944 VA: 0x29F2944
	|-List<bool>.LastIndexOf
	|
	|-RVA: 0x29F59E0 Offset: 0x29F59E0 VA: 0x29F59E0
	|-List<byte>.LastIndexOf
	|
	|-RVA: 0x29F8A5C Offset: 0x29F8A5C VA: 0x29F8A5C
	|-List<char>.LastIndexOf
	|
	|-RVA: 0x29FBB84 Offset: 0x29FBB84 VA: 0x29FBB84
	|-List<DictionaryEntry>.LastIndexOf
	|
	|-RVA: 0x29FECCC Offset: 0x29FECCC VA: 0x29FECCC
	|-List<KeyValuePair<DateTime, object>>.LastIndexOf
	|
	|-RVA: 0x2A01E14 Offset: 0x2A01E14 VA: 0x2A01E14
	|-List<KeyValuePair<short, object>>.LastIndexOf
	|
	|-RVA: 0x2A04EA8 Offset: 0x2A04EA8 VA: 0x2A04EA8
	|-List<KeyValuePair<int, byte>>.LastIndexOf
	|
	|-RVA: 0x2A07FD0 Offset: 0x2A07FD0 VA: 0x2A07FD0
	|-List<KeyValuePair<int, DateTime>>.LastIndexOf
	|
	|-RVA: 0x2A0B064 Offset: 0x2A0B064 VA: 0x2A0B064
	|-List<KeyValuePair<int, short>>.LastIndexOf
	|
	|-RVA: 0x2953A8C Offset: 0x2953A8C VA: 0x2953A8C
	|-List<KeyValuePair<int, int>>.LastIndexOf
	|
	|-RVA: 0x2956BB4 Offset: 0x2956BB4 VA: 0x2956BB4
	|-List<KeyValuePair<int, object>>.LastIndexOf
	|
	|-RVA: 0x2959C48 Offset: 0x2959C48 VA: 0x2959C48
	|-List<KeyValuePair<int, float>>.LastIndexOf
	|
	|-RVA: 0x295CD70 Offset: 0x295CD70 VA: 0x295CD70
	|-List<KeyValuePair<object, object>>.LastIndexOf
	|
	|-RVA: 0x295FEB8 Offset: 0x295FEB8 VA: 0x295FEB8
	|-List<KeyValuePair<object, float>>.LastIndexOf
	|
	|-RVA: 0x2962F4C Offset: 0x2962F4C VA: 0x2962F4C
	|-List<KeyValuePair<float, int>>.LastIndexOf
	|
	|-RVA: 0x2965FC0 Offset: 0x2965FC0 VA: 0x2965FC0
	|-List<DateTime>.LastIndexOf
	|
	|-RVA: 0x29690E8 Offset: 0x29690E8 VA: 0x29690E8
	|-List<DateTimeOffset>.LastIndexOf
	|
	|-RVA: 0x296C230 Offset: 0x296C230 VA: 0x296C230
	|-List<Decimal>.LastIndexOf
	|
	|-RVA: 0x2AAE04C Offset: 0x2AAE04C VA: 0x2AAE04C
	|-List<double>.LastIndexOf
	|
	|-RVA: 0x2AB1174 Offset: 0x2AB1174 VA: 0x2AB1174
	|-List<ZipGenericExtraField>.LastIndexOf
	|
	|-RVA: 0x2AB4208 Offset: 0x2AB4208 VA: 0x2AB4208
	|-List<short>.LastIndexOf
	|
	|-RVA: 0x2AB727C Offset: 0x2AB727C VA: 0x2AB727C
	|-List<int>.LastIndexOf
	|
	|-RVA: 0x2ABA2F0 Offset: 0x2ABA2F0 VA: 0x2ABA2F0
	|-List<Int32Enum>.LastIndexOf
	|
	|-RVA: 0x2ABD364 Offset: 0x2ABD364 VA: 0x2ABD364
	|-List<long>.LastIndexOf
	|
	|-RVA: 0x2AC03D8 Offset: 0x2AC03D8 VA: 0x2AC03D8
	|-List<IntPtr>.LastIndexOf
	|
	|-RVA: 0x2AC3500 Offset: 0x2AC3500 VA: 0x2AC3500
	|-List<InterpretedFrameInfo>.LastIndexOf
	|
	|-RVA: 0x2AC6514 Offset: 0x2AC6514 VA: 0x2AC6514
	|-List<object>.LastIndexOf
	|
	|-RVA: 0x2A4EA80 Offset: 0x2A4EA80 VA: 0x2A4EA80
	|-List<sbyte>.LastIndexOf
	|
	|-RVA: 0x2A51B28 Offset: 0x2A51B28 VA: 0x2A51B28
	|-List<float>.LastIndexOf
	|
	|-RVA: 0x2A54B9C Offset: 0x2A54B9C VA: 0x2A54B9C
	|-List<TimeSpan>.LastIndexOf
	|
	|-RVA: 0x2A57C10 Offset: 0x2A57C10 VA: 0x2A57C10
	|-List<ushort>.LastIndexOf
	|
	|-RVA: 0x2A5AC84 Offset: 0x2A5AC84 VA: 0x2A5AC84
	|-List<uint>.LastIndexOf
	|
	|-RVA: 0x2A5DCF8 Offset: 0x2A5DCF8 VA: 0x2A5DCF8
	|-List<ulong>.LastIndexOf
	|
	|-RVA: 0x2A60E20 Offset: 0x2A60E20 VA: 0x2A60E20
	|-List<ValueTuple<int, object>>.LastIndexOf
	|
	|-RVA: 0x2A64284 Offset: 0x2A64284 VA: 0x2A64284
	|-List<ValueTuple<object, ValueTuple<object, int>>>.LastIndexOf
	|
	|-RVA: 0x2A674FC Offset: 0x2A674FC VA: 0x2A674FC
	|-List<RangePositionInfo>.LastIndexOf
	|
	|-RVA: 0x28C4EE4 Offset: 0x28C4EE4 VA: 0x28C4EE4
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.LastIndexOf
	|
	|-RVA: 0x28C8360 Offset: 0x28C8360 VA: 0x28C8360
	|-List<TexturePacker.SpriteData>.LastIndexOf
	|
	|-RVA: 0x28CB9A4 Offset: 0x28CB9A4 VA: 0x28CB9A4
	|-List<Settings.NotificationProfile>.LastIndexOf
	|
	|-RVA: 0x28CEBA0 Offset: 0x28CEBA0 VA: 0x28CEBA0
	|-List<AnimatorClipInfo>.LastIndexOf
	|
	|-RVA: 0x28D1CC8 Offset: 0x28D1CC8 VA: 0x28D1CC8
	|-List<BeforeRenderHelper.OrderBlock>.LastIndexOf
	|
	|-RVA: 0x28D4D64 Offset: 0x28D4D64 VA: 0x28D4D64
	|-List<Color32>.LastIndexOf
	|
	|-RVA: 0x28D7F50 Offset: 0x28D7F50 VA: 0x28D7F50
	|-List<Color>.LastIndexOf
	|
	|-RVA: 0x28DB44C Offset: 0x28DB44C VA: 0x28DB44C
	|-List<RaycastResult>.LastIndexOf
	|
	|-RVA: 0x28DE7E0 Offset: 0x28DE7E0 VA: 0x28DE7E0
	|-List<RenderGraphMutableResource>.LastIndexOf
	|
	|-RVA: 0x2936B44 Offset: 0x2936B44 VA: 0x2936B44
	|-List<RenderGraphResource>.LastIndexOf
	|
	|-RVA: 0x2939F88 Offset: 0x2939F88 VA: 0x2939F88
	|-List<ContourVertex>.LastIndexOf
	|
	|-RVA: 0x293D518 Offset: 0x293D518 VA: 0x293D518
	|-List<ShadowUtility.Edge>.LastIndexOf
	|
	|-RVA: 0x2940784 Offset: 0x2940784 VA: 0x2940784
	|-List<GradientAlphaKey>.LastIndexOf
	|
	|-RVA: 0x2943BE8 Offset: 0x2943BE8 VA: 0x2943BE8
	|-List<GradientColorKey>.LastIndexOf
	|
	|-RVA: 0x2947194 Offset: 0x2947194 VA: 0x2947194
	|-List<Matrix4x4>.LastIndexOf
	|
	|-RVA: 0x294A414 Offset: 0x294A414 VA: 0x294A414
	|-List<Playable>.LastIndexOf
	|
	|-RVA: 0x294D718 Offset: 0x294D718 VA: 0x294D718
	|-List<PlayableBinding>.LastIndexOf
	|
	|-RVA: 0x29509D0 Offset: 0x29509D0 VA: 0x29509D0
	|-List<Quaternion>.LastIndexOf
	|
	|-RVA: 0x297A678 Offset: 0x297A678 VA: 0x297A678
	|-List<RaycastHit2D>.LastIndexOf
	|
	|-RVA: 0x297D850 Offset: 0x297D850 VA: 0x297D850
	|-List<ShaderTagId>.LastIndexOf
	|
	|-RVA: 0x2980980 Offset: 0x2980980 VA: 0x2980980
	|-List<GlyphRect>.LastIndexOf
	|
	|-RVA: 0x2983E20 Offset: 0x2983E20 VA: 0x2983E20
	|-List<AnimationOutputWeightProcessor.WeightInfo>.LastIndexOf
	|
	|-RVA: 0x29873C0 Offset: 0x29873C0 VA: 0x29873C0
	|-List<IntervalTreeNode>.LastIndexOf
	|
	|-RVA: 0x298A954 Offset: 0x298A954 VA: 0x298A954
	|-List<IntervalTree.Entry<object>>.LastIndexOf
	|
	|-RVA: 0x298DEE8 Offset: 0x298DEE8 VA: 0x298DEE8
	|-List<TimeNotificationBehaviour.NotificationEntry>.LastIndexOf
	|
	|-RVA: 0x299121C Offset: 0x299121C VA: 0x299121C
	|-List<UICharInfo>.LastIndexOf
	|
	|-RVA: 0x29943B8 Offset: 0x29943B8 VA: 0x29943B8
	|-List<UILineInfo>.LastIndexOf
	|
	|-RVA: 0x263431C Offset: 0x263431C VA: 0x263431C
	|-List<UIVertex>.LastIndexOf
	|
	|-RVA: 0x26378E8 Offset: 0x26378E8 VA: 0x26378E8
	|-List<UnitySynchronizationContext.WorkRequest>.LastIndexOf
	|
	|-RVA: 0x263AB50 Offset: 0x263AB50 VA: 0x263AB50
	|-List<Vector2>.LastIndexOf
	|
	|-RVA: 0x263DD54 Offset: 0x263DD54 VA: 0x263DD54
	|-List<Vector3>.LastIndexOf
	|
	|-RVA: 0x2640FAC Offset: 0x2640FAC VA: 0x2640FAC
	|-List<Vector4>.LastIndexOf
	|
	|-RVA: 0x2644438 Offset: 0x2644438 VA: 0x2644438
	|-List<paragraph>.LastIndexOf
	*/

	// RVA: -1 Offset: -1
	public int LastIndexOf(T item, int index, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E634E8 Offset: 0x1E634E8 VA: 0x1E634E8
	|-List<BidStackData>.LastIndexOf
	|
	|-RVA: 0x1E66724 Offset: 0x1E66724 VA: 0x1E66724
	|-List<ButtonInfo>.LastIndexOf
	|
	|-RVA: 0x1E69BC0 Offset: 0x1E69BC0 VA: 0x1E69BC0
	|-List<CandleChartData.CandleValue>.LastIndexOf
	|
	|-RVA: 0x1E6CDF0 Offset: 0x1E6CDF0 VA: 0x1E6CDF0
	|-List<DoubleVector2>.LastIndexOf
	|
	|-RVA: 0x1E70024 Offset: 0x1E70024 VA: 0x1E70024
	|-List<DoubleVector3>.LastIndexOf
	|
	|-RVA: 0x29D56F0 Offset: 0x29D56F0 VA: 0x29D56F0
	|-List<MixedSeriesGenericValue>.LastIndexOf
	|
	|-RVA: 0x29D8890 Offset: 0x29D8890 VA: 0x29D8890
	|-List<ChosenLeague.ClubValue>.LastIndexOf
	|
	|-RVA: 0x29DB9B8 Offset: 0x29DB9B8 VA: 0x29DB9B8
	|-List<CameraState.CustomBlendable>.LastIndexOf
	|
	|-RVA: 0x29DEA4C Offset: 0x29DEA4C VA: 0x29DEA4C
	|-List<CinemachineClearShot.Pair>.LastIndexOf
	|
	|-RVA: 0x29E1AC0 Offset: 0x29E1AC0 VA: 0x29E1AC0
	|-List<CinemachineStateDrivenCamera.HashPair>.LastIndexOf
	|
	|-RVA: 0x29E4CB8 Offset: 0x29E4CB8 VA: 0x29E4CB8
	|-List<CupTeamsInfo>.LastIndexOf
	|
	|-RVA: 0x29E81A4 Offset: 0x29E81A4 VA: 0x29E81A4
	|-List<GifImageDesc>.LastIndexOf
	|
	|-RVA: 0x29EB32C Offset: 0x29EB32C VA: 0x29EB32C
	|-List<LeagueWeekNumInfo>.LastIndexOf
	|
	|-RVA: 0x29EE7B0 Offset: 0x29EE7B0 VA: 0x29EE7B0
	|-List<JsonPosition>.LastIndexOf
	|
	|-RVA: 0x29B8494 Offset: 0x29B8494 VA: 0x29B8494
	|-List<StructMultiKey<object, object>>.LastIndexOf
	|
	|-RVA: 0x29BB938 Offset: 0x29BB938 VA: 0x29BB938
	|-List<BIHNode>.LastIndexOf
	|
	|-RVA: 0x29BEEE4 Offset: 0x29BEEE4 VA: 0x29BEEE4
	|-List<DFNode>.LastIndexOf
	|
	|-RVA: 0x29C2070 Offset: 0x29C2070 VA: 0x29C2070
	|-List<HalfEdgeMesh.Face>.LastIndexOf
	|
	|-RVA: 0x29C54F4 Offset: 0x29C54F4 VA: 0x29C54F4
	|-List<HalfEdgeMesh.HalfEdge>.LastIndexOf
	|
	|-RVA: 0x29C8A88 Offset: 0x29C8A88 VA: 0x29C8A88
	|-List<HalfEdgeMesh.Vertex>.LastIndexOf
	|
	|-RVA: 0x29CBCC0 Offset: 0x29CBCC0 VA: 0x29CBCC0
	|-List<StructuralConstraint>.LastIndexOf
	|
	|-RVA: 0x29CEFF4 Offset: 0x29CEFF4 VA: 0x29CEFF4
	|-List<PlayerConcernDebug.ClubConcernCount>.LastIndexOf
	|
	|-RVA: 0x29D21C0 Offset: 0x29D21C0 VA: 0x29D21C0
	|-List<SQLiteConnection.IndexedColumn>.LastIndexOf
	|
	|-RVA: 0x29F2970 Offset: 0x29F2970 VA: 0x29F2970
	|-List<bool>.LastIndexOf
	|
	|-RVA: 0x29F5A08 Offset: 0x29F5A08 VA: 0x29F5A08
	|-List<byte>.LastIndexOf
	|
	|-RVA: 0x29F8A84 Offset: 0x29F8A84 VA: 0x29F8A84
	|-List<char>.LastIndexOf
	|
	|-RVA: 0x29FBBAC Offset: 0x29FBBAC VA: 0x29FBBAC
	|-List<DictionaryEntry>.LastIndexOf
	|
	|-RVA: 0x29FECF4 Offset: 0x29FECF4 VA: 0x29FECF4
	|-List<KeyValuePair<DateTime, object>>.LastIndexOf
	|
	|-RVA: 0x2A01E3C Offset: 0x2A01E3C VA: 0x2A01E3C
	|-List<KeyValuePair<short, object>>.LastIndexOf
	|
	|-RVA: 0x2A04ED0 Offset: 0x2A04ED0 VA: 0x2A04ED0
	|-List<KeyValuePair<int, byte>>.LastIndexOf
	|
	|-RVA: 0x2A07FF8 Offset: 0x2A07FF8 VA: 0x2A07FF8
	|-List<KeyValuePair<int, DateTime>>.LastIndexOf
	|
	|-RVA: 0x2A0B08C Offset: 0x2A0B08C VA: 0x2A0B08C
	|-List<KeyValuePair<int, short>>.LastIndexOf
	|
	|-RVA: 0x2953AB4 Offset: 0x2953AB4 VA: 0x2953AB4
	|-List<KeyValuePair<int, int>>.LastIndexOf
	|
	|-RVA: 0x2956BDC Offset: 0x2956BDC VA: 0x2956BDC
	|-List<KeyValuePair<int, object>>.LastIndexOf
	|
	|-RVA: 0x2959C70 Offset: 0x2959C70 VA: 0x2959C70
	|-List<KeyValuePair<int, float>>.LastIndexOf
	|
	|-RVA: 0x295CD98 Offset: 0x295CD98 VA: 0x295CD98
	|-List<KeyValuePair<object, object>>.LastIndexOf
	|
	|-RVA: 0x295FEE0 Offset: 0x295FEE0 VA: 0x295FEE0
	|-List<KeyValuePair<object, float>>.LastIndexOf
	|
	|-RVA: 0x2962F74 Offset: 0x2962F74 VA: 0x2962F74
	|-List<KeyValuePair<float, int>>.LastIndexOf
	|
	|-RVA: 0x2965FE8 Offset: 0x2965FE8 VA: 0x2965FE8
	|-List<DateTime>.LastIndexOf
	|
	|-RVA: 0x2969110 Offset: 0x2969110 VA: 0x2969110
	|-List<DateTimeOffset>.LastIndexOf
	|
	|-RVA: 0x296C258 Offset: 0x296C258 VA: 0x296C258
	|-List<Decimal>.LastIndexOf
	|
	|-RVA: 0x2AAE074 Offset: 0x2AAE074 VA: 0x2AAE074
	|-List<double>.LastIndexOf
	|
	|-RVA: 0x2AB119C Offset: 0x2AB119C VA: 0x2AB119C
	|-List<ZipGenericExtraField>.LastIndexOf
	|
	|-RVA: 0x2AB4230 Offset: 0x2AB4230 VA: 0x2AB4230
	|-List<short>.LastIndexOf
	|
	|-RVA: 0x2AB72A4 Offset: 0x2AB72A4 VA: 0x2AB72A4
	|-List<int>.LastIndexOf
	|
	|-RVA: 0x2ABA318 Offset: 0x2ABA318 VA: 0x2ABA318
	|-List<Int32Enum>.LastIndexOf
	|
	|-RVA: 0x2ABD38C Offset: 0x2ABD38C VA: 0x2ABD38C
	|-List<long>.LastIndexOf
	|
	|-RVA: 0x2AC0400 Offset: 0x2AC0400 VA: 0x2AC0400
	|-List<IntPtr>.LastIndexOf
	|
	|-RVA: 0x2AC3528 Offset: 0x2AC3528 VA: 0x2AC3528
	|-List<InterpretedFrameInfo>.LastIndexOf
	|
	|-RVA: 0x2AC653C Offset: 0x2AC653C VA: 0x2AC653C
	|-List<object>.LastIndexOf
	|
	|-RVA: 0x2A4EAA8 Offset: 0x2A4EAA8 VA: 0x2A4EAA8
	|-List<sbyte>.LastIndexOf
	|
	|-RVA: 0x2A51B50 Offset: 0x2A51B50 VA: 0x2A51B50
	|-List<float>.LastIndexOf
	|
	|-RVA: 0x2A54BC4 Offset: 0x2A54BC4 VA: 0x2A54BC4
	|-List<TimeSpan>.LastIndexOf
	|
	|-RVA: 0x2A57C38 Offset: 0x2A57C38 VA: 0x2A57C38
	|-List<ushort>.LastIndexOf
	|
	|-RVA: 0x2A5ACAC Offset: 0x2A5ACAC VA: 0x2A5ACAC
	|-List<uint>.LastIndexOf
	|
	|-RVA: 0x2A5DD20 Offset: 0x2A5DD20 VA: 0x2A5DD20
	|-List<ulong>.LastIndexOf
	|
	|-RVA: 0x2A60E48 Offset: 0x2A60E48 VA: 0x2A60E48
	|-List<ValueTuple<int, object>>.LastIndexOf
	|
	|-RVA: 0x2A642EC Offset: 0x2A642EC VA: 0x2A642EC
	|-List<ValueTuple<object, ValueTuple<object, int>>>.LastIndexOf
	|
	|-RVA: 0x2A67524 Offset: 0x2A67524 VA: 0x2A67524
	|-List<RangePositionInfo>.LastIndexOf
	|
	|-RVA: 0x28C4F0C Offset: 0x28C4F0C VA: 0x28C4F0C
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.LastIndexOf
	|
	|-RVA: 0x28C83C8 Offset: 0x28C83C8 VA: 0x28C83C8
	|-List<TexturePacker.SpriteData>.LastIndexOf
	|
	|-RVA: 0x28CBA28 Offset: 0x28CBA28 VA: 0x28CBA28
	|-List<Settings.NotificationProfile>.LastIndexOf
	|
	|-RVA: 0x28CEBC8 Offset: 0x28CEBC8 VA: 0x28CEBC8
	|-List<AnimatorClipInfo>.LastIndexOf
	|
	|-RVA: 0x28D1CF0 Offset: 0x28D1CF0 VA: 0x28D1CF0
	|-List<BeforeRenderHelper.OrderBlock>.LastIndexOf
	|
	|-RVA: 0x28D4D90 Offset: 0x28D4D90 VA: 0x28D4D90
	|-List<Color32>.LastIndexOf
	|
	|-RVA: 0x28D7F78 Offset: 0x28D7F78 VA: 0x28D7F78
	|-List<Color>.LastIndexOf
	|
	|-RVA: 0x28DB4D0 Offset: 0x28DB4D0 VA: 0x28DB4D0
	|-List<RaycastResult>.LastIndexOf
	|
	|-RVA: 0x28DE80C Offset: 0x28DE80C VA: 0x28DE80C
	|-List<RenderGraphMutableResource>.LastIndexOf
	|
	|-RVA: 0x2936B6C Offset: 0x2936B6C VA: 0x2936B6C
	|-List<RenderGraphResource>.LastIndexOf
	|
	|-RVA: 0x2939FF0 Offset: 0x2939FF0 VA: 0x2939FF0
	|-List<ContourVertex>.LastIndexOf
	|
	|-RVA: 0x293D580 Offset: 0x293D580 VA: 0x293D580
	|-List<ShadowUtility.Edge>.LastIndexOf
	|
	|-RVA: 0x29407AC Offset: 0x29407AC VA: 0x29407AC
	|-List<GradientAlphaKey>.LastIndexOf
	|
	|-RVA: 0x2943C50 Offset: 0x2943C50 VA: 0x2943C50
	|-List<GradientColorKey>.LastIndexOf
	|
	|-RVA: 0x29471FC Offset: 0x29471FC VA: 0x29471FC
	|-List<Matrix4x4>.LastIndexOf
	|
	|-RVA: 0x294A43C Offset: 0x294A43C VA: 0x294A43C
	|-List<Playable>.LastIndexOf
	|
	|-RVA: 0x294D770 Offset: 0x294D770 VA: 0x294D770
	|-List<PlayableBinding>.LastIndexOf
	|
	|-RVA: 0x29509F8 Offset: 0x29509F8 VA: 0x29509F8
	|-List<Quaternion>.LastIndexOf
	|
	|-RVA: 0x297A6E0 Offset: 0x297A6E0 VA: 0x297A6E0
	|-List<RaycastHit2D>.LastIndexOf
	|
	|-RVA: 0x297D87C Offset: 0x297D87C VA: 0x297D87C
	|-List<ShaderTagId>.LastIndexOf
	|
	|-RVA: 0x29809A8 Offset: 0x29809A8 VA: 0x29809A8
	|-List<GlyphRect>.LastIndexOf
	|
	|-RVA: 0x2983E88 Offset: 0x2983E88 VA: 0x2983E88
	|-List<AnimationOutputWeightProcessor.WeightInfo>.LastIndexOf
	|
	|-RVA: 0x2987428 Offset: 0x2987428 VA: 0x2987428
	|-List<IntervalTreeNode>.LastIndexOf
	|
	|-RVA: 0x298A9BC Offset: 0x298A9BC VA: 0x298A9BC
	|-List<IntervalTree.Entry<object>>.LastIndexOf
	|
	|-RVA: 0x298DF50 Offset: 0x298DF50 VA: 0x298DF50
	|-List<TimeNotificationBehaviour.NotificationEntry>.LastIndexOf
	|
	|-RVA: 0x2991244 Offset: 0x2991244 VA: 0x2991244
	|-List<UICharInfo>.LastIndexOf
	|
	|-RVA: 0x29943E0 Offset: 0x29943E0 VA: 0x29943E0
	|-List<UILineInfo>.LastIndexOf
	|
	|-RVA: 0x26343A0 Offset: 0x26343A0 VA: 0x26343A0
	|-List<UIVertex>.LastIndexOf
	|
	|-RVA: 0x2637950 Offset: 0x2637950 VA: 0x2637950
	|-List<UnitySynchronizationContext.WorkRequest>.LastIndexOf
	|
	|-RVA: 0x263AB78 Offset: 0x263AB78 VA: 0x263AB78
	|-List<Vector2>.LastIndexOf
	|
	|-RVA: 0x263DD7C Offset: 0x263DD7C VA: 0x263DD7C
	|-List<Vector3>.LastIndexOf
	|
	|-RVA: 0x2640FD4 Offset: 0x2640FD4 VA: 0x2640FD4
	|-List<Vector4>.LastIndexOf
	|
	|-RVA: 0x26444A0 Offset: 0x26444A0 VA: 0x26444A0
	|-List<paragraph>.LastIndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public bool Remove(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E6361C Offset: 0x1E6361C VA: 0x1E6361C
	|-List<BidStackData>.Remove
	|
	|-RVA: 0x1E66840 Offset: 0x1E66840 VA: 0x1E66840
	|-List<ButtonInfo>.Remove
	|
	|-RVA: 0x2AC6650 Offset: 0x2AC6650 VA: 0x2AC6650
	|-List<ChallengeCompleted>.Remove
	|-List<ChartItemEffect>.Remove
	|-List<CinemachineBrain>.Remove
	|-List<CinemachineExtension>.Remove
	|-List<CinemachineVirtualCameraBase>.Remove
	|-List<ClubObjectivesData>.Remove
	|-List<ConsoleCommand>.Remove
	|-List<Cup>.Remove
	|-List<EZThread.EZThreadRunner>.Remove
	|-List<ES2AutoSaveVariableInfo>.Remove
	|-List<Fixture>.Remove
	|-List<LoanBid>.Remove
	|-List<CType>.Remove
	|-List<IColliderWorldImpl>.Remove
	|-List<RatingBanding>.Remove
	|-List<InteractionTrigger>.Remove
	|-List<ScoutSearch>.Remove
	|-List<JSONNode>.Remove
	|-List<Action<bool>>.Remove
	|-List<DataColumn>.Remove
	|-List<DataViewListener>.Remove
	|-List<Index>.Remove
	|-List<ZipArchiveEntry>.Remove
	|-List<LocalDataStore>.Remove
	|-List<object>.Remove
	|-List<string>.Remove
	|-List<Thread>.Remove
	|-List<TimeZoneInfo.AdjustmentRule>.Remove
	|-List<TMP_Text>.Remove
	|-List<TasklistTask>.Remove
	|-List<Transfer>.Remove
	|-List<TransferBid>.Remove
	|-List<JSONNode>.Remove
	|-List<Animator>.Remove
	|-List<BaseRaycaster>.Remove
	|-List<EventSystem>.Remove
	|-List<Light2D>.Remove
	|-List<ShadowCaster2D>.Remove
	|-List<ShadowCasterGroup2D>.Remove
	|-List<GameObject>.Remove
	|-List<PlayerEditorConnectionEvents.MessageTypeSubscribers>.Remove
	|-List<DebugUI.Panel>.Remove
	|-List<Volume>.Remove
	|-List<ScriptableObject>.Remove
	|-List<TimelineClip>.Remove
	|-List<ICanvasElement>.Remove
	|-List<Image>.Remove
	|-List<Toggle>.Remove
	|
	|-RVA: 0x1E69CF4 Offset: 0x1E69CF4 VA: 0x1E69CF4
	|-List<CandleChartData.CandleValue>.Remove
	|
	|-RVA: 0x1E6CF0C Offset: 0x1E6CF0C VA: 0x1E6CF0C
	|-List<DoubleVector2>.Remove
	|
	|-RVA: 0x1E70154 Offset: 0x1E70154 VA: 0x1E70154
	|-List<DoubleVector3>.Remove
	|
	|-RVA: 0x29D5828 Offset: 0x29D5828 VA: 0x29D5828
	|-List<MixedSeriesGenericValue>.Remove
	|
	|-RVA: 0x29D89A4 Offset: 0x29D89A4 VA: 0x29D89A4
	|-List<ChosenLeague.ClubValue>.Remove
	|
	|-RVA: 0x29DBAD4 Offset: 0x29DBAD4 VA: 0x29DBAD4
	|-List<CameraState.CustomBlendable>.Remove
	|
	|-RVA: 0x29DEB60 Offset: 0x29DEB60 VA: 0x29DEB60
	|-List<CinemachineClearShot.Pair>.Remove
	|
	|-RVA: 0x29E1BD4 Offset: 0x29E1BD4 VA: 0x29E1BD4
	|-List<CinemachineStateDrivenCamera.HashPair>.Remove
	|
	|-RVA: 0x2ABA42C Offset: 0x2ABA42C VA: 0x2ABA42C
	|-List<ClubConfidenceConstants.ConfidenceHighlight>.Remove
	|-List<Int32Enum>.Remove
	|-List<TacticsController.TacticsInstructionRole>.Remove
	|
	|-RVA: 0x29E4DCC Offset: 0x29E4DCC VA: 0x29E4DCC
	|-List<CupTeamsInfo>.Remove
	|
	|-RVA: 0x29E82D8 Offset: 0x29E82D8 VA: 0x29E82D8
	|-List<GifImageDesc>.Remove
	|
	|-RVA: 0x29EB440 Offset: 0x29EB440 VA: 0x29EB440
	|-List<LeagueWeekNumInfo>.Remove
	|
	|-RVA: 0x29EE8E4 Offset: 0x29EE8E4 VA: 0x29EE8E4
	|-List<JsonPosition>.Remove
	|
	|-RVA: 0x29B85B0 Offset: 0x29B85B0 VA: 0x29B85B0
	|-List<StructMultiKey<object, object>>.Remove
	|
	|-RVA: 0x29BBA6C Offset: 0x29BBA6C VA: 0x29BBA6C
	|-List<BIHNode>.Remove
	|
	|-RVA: 0x29BF018 Offset: 0x29BF018 VA: 0x29BF018
	|-List<DFNode>.Remove
	|
	|-RVA: 0x29C2184 Offset: 0x29C2184 VA: 0x29C2184
	|-List<HalfEdgeMesh.Face>.Remove
	|
	|-RVA: 0x29C5628 Offset: 0x29C5628 VA: 0x29C5628
	|-List<HalfEdgeMesh.HalfEdge>.Remove
	|
	|-RVA: 0x29C8BBC Offset: 0x29C8BBC VA: 0x29C8BBC
	|-List<HalfEdgeMesh.Vertex>.Remove
	|
	|-RVA: 0x29CBDDC Offset: 0x29CBDDC VA: 0x29CBDDC
	|-List<StructuralConstraint>.Remove
	|
	|-RVA: 0x29CF118 Offset: 0x29CF118 VA: 0x29CF118
	|-List<PlayerConcernDebug.ClubConcernCount>.Remove
	|
	|-RVA: 0x29D22DC Offset: 0x29D22DC VA: 0x29D22DC
	|-List<SQLiteConnection.IndexedColumn>.Remove
	|
	|-RVA: 0x29F2A84 Offset: 0x29F2A84 VA: 0x29F2A84
	|-List<bool>.Remove
	|
	|-RVA: 0x29F5B1C Offset: 0x29F5B1C VA: 0x29F5B1C
	|-List<byte>.Remove
	|
	|-RVA: 0x29F8B98 Offset: 0x29F8B98 VA: 0x29F8B98
	|-List<char>.Remove
	|
	|-RVA: 0x29FBCC8 Offset: 0x29FBCC8 VA: 0x29FBCC8
	|-List<DictionaryEntry>.Remove
	|
	|-RVA: 0x29FEE10 Offset: 0x29FEE10 VA: 0x29FEE10
	|-List<KeyValuePair<DateTime, object>>.Remove
	|
	|-RVA: 0x2A01F58 Offset: 0x2A01F58 VA: 0x2A01F58
	|-List<KeyValuePair<short, object>>.Remove
	|
	|-RVA: 0x2A04FE4 Offset: 0x2A04FE4 VA: 0x2A04FE4
	|-List<KeyValuePair<int, byte>>.Remove
	|
	|-RVA: 0x2A08114 Offset: 0x2A08114 VA: 0x2A08114
	|-List<KeyValuePair<int, DateTime>>.Remove
	|
	|-RVA: 0x2A0B1A0 Offset: 0x2A0B1A0 VA: 0x2A0B1A0
	|-List<KeyValuePair<int, short>>.Remove
	|
	|-RVA: 0x2953BC8 Offset: 0x2953BC8 VA: 0x2953BC8
	|-List<KeyValuePair<int, int>>.Remove
	|
	|-RVA: 0x2956CF8 Offset: 0x2956CF8 VA: 0x2956CF8
	|-List<KeyValuePair<int, object>>.Remove
	|
	|-RVA: 0x2959D84 Offset: 0x2959D84 VA: 0x2959D84
	|-List<KeyValuePair<int, float>>.Remove
	|
	|-RVA: 0x295CEB4 Offset: 0x295CEB4 VA: 0x295CEB4
	|-List<KeyValuePair<object, object>>.Remove
	|
	|-RVA: 0x295FFFC Offset: 0x295FFFC VA: 0x295FFFC
	|-List<KeyValuePair<object, float>>.Remove
	|
	|-RVA: 0x2963088 Offset: 0x2963088 VA: 0x2963088
	|-List<KeyValuePair<float, int>>.Remove
	|
	|-RVA: 0x29660FC Offset: 0x29660FC VA: 0x29660FC
	|-List<DateTime>.Remove
	|
	|-RVA: 0x296922C Offset: 0x296922C VA: 0x296922C
	|-List<DateTimeOffset>.Remove
	|
	|-RVA: 0x296C374 Offset: 0x296C374 VA: 0x296C374
	|-List<Decimal>.Remove
	|
	|-RVA: 0x2AAE188 Offset: 0x2AAE188 VA: 0x2AAE188
	|-List<double>.Remove
	|
	|-RVA: 0x2AB12B8 Offset: 0x2AB12B8 VA: 0x2AB12B8
	|-List<ZipGenericExtraField>.Remove
	|
	|-RVA: 0x2AB4344 Offset: 0x2AB4344 VA: 0x2AB4344
	|-List<short>.Remove
	|
	|-RVA: 0x2AB73B8 Offset: 0x2AB73B8 VA: 0x2AB73B8
	|-List<int>.Remove
	|
	|-RVA: 0x2ABD4A0 Offset: 0x2ABD4A0 VA: 0x2ABD4A0
	|-List<long>.Remove
	|
	|-RVA: 0x2AC0514 Offset: 0x2AC0514 VA: 0x2AC0514
	|-List<IntPtr>.Remove
	|
	|-RVA: 0x2AC3644 Offset: 0x2AC3644 VA: 0x2AC3644
	|-List<InterpretedFrameInfo>.Remove
	|
	|-RVA: 0x2A4EBBC Offset: 0x2A4EBBC VA: 0x2A4EBBC
	|-List<sbyte>.Remove
	|
	|-RVA: 0x2A51C64 Offset: 0x2A51C64 VA: 0x2A51C64
	|-List<float>.Remove
	|
	|-RVA: 0x2A54CD8 Offset: 0x2A54CD8 VA: 0x2A54CD8
	|-List<TimeSpan>.Remove
	|
	|-RVA: 0x2A57D4C Offset: 0x2A57D4C VA: 0x2A57D4C
	|-List<ushort>.Remove
	|
	|-RVA: 0x2A5ADC0 Offset: 0x2A5ADC0 VA: 0x2A5ADC0
	|-List<uint>.Remove
	|
	|-RVA: 0x2A5DE34 Offset: 0x2A5DE34 VA: 0x2A5DE34
	|-List<ulong>.Remove
	|
	|-RVA: 0x2A60F64 Offset: 0x2A60F64 VA: 0x2A60F64
	|-List<ValueTuple<int, object>>.Remove
	|
	|-RVA: 0x2A64420 Offset: 0x2A64420 VA: 0x2A64420
	|-List<ValueTuple<object, ValueTuple<object, int>>>.Remove
	|
	|-RVA: 0x2A67640 Offset: 0x2A67640 VA: 0x2A67640
	|-List<RangePositionInfo>.Remove
	|
	|-RVA: 0x28C5028 Offset: 0x28C5028 VA: 0x28C5028
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.Remove
	|
	|-RVA: 0x28C84FC Offset: 0x28C84FC VA: 0x28C84FC
	|-List<TexturePacker.SpriteData>.Remove
	|
	|-RVA: 0x28CBB60 Offset: 0x28CBB60 VA: 0x28CBB60
	|-List<Settings.NotificationProfile>.Remove
	|
	|-RVA: 0x28CECDC Offset: 0x28CECDC VA: 0x28CECDC
	|-List<AnimatorClipInfo>.Remove
	|
	|-RVA: 0x28D1E0C Offset: 0x28D1E0C VA: 0x28D1E0C
	|-List<BeforeRenderHelper.OrderBlock>.Remove
	|
	|-RVA: 0x28D4EA4 Offset: 0x28D4EA4 VA: 0x28D4EA4
	|-List<Color32>.Remove
	|
	|-RVA: 0x28D80B0 Offset: 0x28D80B0 VA: 0x28D80B0
	|-List<Color>.Remove
	|
	|-RVA: 0x28DB608 Offset: 0x28DB608 VA: 0x28DB608
	|-List<RaycastResult>.Remove
	|
	|-RVA: 0x28DE928 Offset: 0x28DE928 VA: 0x28DE928
	|-List<RenderGraphMutableResource>.Remove
	|
	|-RVA: 0x2936C80 Offset: 0x2936C80 VA: 0x2936C80
	|-List<RenderGraphResource>.Remove
	|
	|-RVA: 0x293A124 Offset: 0x293A124 VA: 0x293A124
	|-List<ContourVertex>.Remove
	|
	|-RVA: 0x293D6B4 Offset: 0x293D6B4 VA: 0x293D6B4
	|-List<ShadowUtility.Edge>.Remove
	|
	|-RVA: 0x29408C8 Offset: 0x29408C8 VA: 0x29408C8
	|-List<GradientAlphaKey>.Remove
	|
	|-RVA: 0x2943D84 Offset: 0x2943D84 VA: 0x2943D84
	|-List<GradientColorKey>.Remove
	|
	|-RVA: 0x2947330 Offset: 0x2947330 VA: 0x2947330
	|-List<Matrix4x4>.Remove
	|
	|-RVA: 0x294A558 Offset: 0x294A558 VA: 0x294A558
	|-List<Playable>.Remove
	|
	|-RVA: 0x294D894 Offset: 0x294D894 VA: 0x294D894
	|-List<PlayableBinding>.Remove
	|
	|-RVA: 0x2950B30 Offset: 0x2950B30 VA: 0x2950B30
	|-List<Quaternion>.Remove
	|
	|-RVA: 0x297A814 Offset: 0x297A814 VA: 0x297A814
	|-List<RaycastHit2D>.Remove
	|
	|-RVA: 0x297D990 Offset: 0x297D990 VA: 0x297D990
	|-List<ShaderTagId>.Remove
	|
	|-RVA: 0x2980AC4 Offset: 0x2980AC4 VA: 0x2980AC4
	|-List<GlyphRect>.Remove
	|
	|-RVA: 0x2983FBC Offset: 0x2983FBC VA: 0x2983FBC
	|-List<AnimationOutputWeightProcessor.WeightInfo>.Remove
	|
	|-RVA: 0x298755C Offset: 0x298755C VA: 0x298755C
	|-List<IntervalTreeNode>.Remove
	|
	|-RVA: 0x298AAF0 Offset: 0x298AAF0 VA: 0x298AAF0
	|-List<IntervalTree.Entry<object>>.Remove
	|
	|-RVA: 0x298E084 Offset: 0x298E084 VA: 0x298E084
	|-List<TimeNotificationBehaviour.NotificationEntry>.Remove
	|
	|-RVA: 0x2991374 Offset: 0x2991374 VA: 0x2991374
	|-List<UICharInfo>.Remove
	|
	|-RVA: 0x29944FC Offset: 0x29944FC VA: 0x29944FC
	|-List<UILineInfo>.Remove
	|
	|-RVA: 0x26344D8 Offset: 0x26344D8 VA: 0x26344D8
	|-List<UIVertex>.Remove
	|
	|-RVA: 0x2637A84 Offset: 0x2637A84 VA: 0x2637A84
	|-List<UnitySynchronizationContext.WorkRequest>.Remove
	|
	|-RVA: 0x263AC94 Offset: 0x263AC94 VA: 0x263AC94
	|-List<Vector2>.Remove
	|
	|-RVA: 0x263DEAC Offset: 0x263DEAC VA: 0x263DEAC
	|-List<Vector3>.Remove
	|
	|-RVA: 0x264110C Offset: 0x264110C VA: 0x264110C
	|-List<Vector4>.Remove
	|
	|-RVA: 0x26445D4 Offset: 0x26445D4 VA: 0x26445D4
	|-List<paragraph>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 27
	private void System.Collections.IList.Remove(object item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E636B4 Offset: 0x1E636B4 VA: 0x1E636B4
	|-List<BidStackData>.System.Collections.IList.Remove
	|
	|-RVA: 0x1E668A8 Offset: 0x1E668A8 VA: 0x1E668A8
	|-List<ButtonInfo>.System.Collections.IList.Remove
	|
	|-RVA: 0x1E69D8C Offset: 0x1E69D8C VA: 0x1E69D8C
	|-List<CandleChartData.CandleValue>.System.Collections.IList.Remove
	|
	|-RVA: 0x1E6CF74 Offset: 0x1E6CF74 VA: 0x1E6CF74
	|-List<DoubleVector2>.System.Collections.IList.Remove
	|
	|-RVA: 0x1E701BC Offset: 0x1E701BC VA: 0x1E701BC
	|-List<DoubleVector3>.System.Collections.IList.Remove
	|
	|-RVA: 0x29D58C8 Offset: 0x29D58C8 VA: 0x29D58C8
	|-List<MixedSeriesGenericValue>.System.Collections.IList.Remove
	|
	|-RVA: 0x29D8A0C Offset: 0x29D8A0C VA: 0x29D8A0C
	|-List<ChosenLeague.ClubValue>.System.Collections.IList.Remove
	|
	|-RVA: 0x29DBB3C Offset: 0x29DBB3C VA: 0x29DBB3C
	|-List<CameraState.CustomBlendable>.System.Collections.IList.Remove
	|
	|-RVA: 0x29DEBC8 Offset: 0x29DEBC8 VA: 0x29DEBC8
	|-List<CinemachineClearShot.Pair>.System.Collections.IList.Remove
	|
	|-RVA: 0x29E1C3C Offset: 0x29E1C3C VA: 0x29E1C3C
	|-List<CinemachineStateDrivenCamera.HashPair>.System.Collections.IList.Remove
	|
	|-RVA: 0x29E4E38 Offset: 0x29E4E38 VA: 0x29E4E38
	|-List<CupTeamsInfo>.System.Collections.IList.Remove
	|
	|-RVA: 0x29E8370 Offset: 0x29E8370 VA: 0x29E8370
	|-List<GifImageDesc>.System.Collections.IList.Remove
	|
	|-RVA: 0x29EB4A8 Offset: 0x29EB4A8 VA: 0x29EB4A8
	|-List<LeagueWeekNumInfo>.System.Collections.IList.Remove
	|
	|-RVA: 0x29EE97C Offset: 0x29EE97C VA: 0x29EE97C
	|-List<JsonPosition>.System.Collections.IList.Remove
	|
	|-RVA: 0x29B8618 Offset: 0x29B8618 VA: 0x29B8618
	|-List<StructMultiKey<object, object>>.System.Collections.IList.Remove
	|
	|-RVA: 0x29BBB04 Offset: 0x29BBB04 VA: 0x29BBB04
	|-List<BIHNode>.System.Collections.IList.Remove
	|
	|-RVA: 0x29BF0B0 Offset: 0x29BF0B0 VA: 0x29BF0B0
	|-List<DFNode>.System.Collections.IList.Remove
	|
	|-RVA: 0x29C21EC Offset: 0x29C21EC VA: 0x29C21EC
	|-List<HalfEdgeMesh.Face>.System.Collections.IList.Remove
	|
	|-RVA: 0x29C56C0 Offset: 0x29C56C0 VA: 0x29C56C0
	|-List<HalfEdgeMesh.HalfEdge>.System.Collections.IList.Remove
	|
	|-RVA: 0x29C8C54 Offset: 0x29C8C54 VA: 0x29C8C54
	|-List<HalfEdgeMesh.Vertex>.System.Collections.IList.Remove
	|
	|-RVA: 0x29CBE44 Offset: 0x29CBE44 VA: 0x29CBE44
	|-List<StructuralConstraint>.System.Collections.IList.Remove
	|
	|-RVA: 0x29CF1A0 Offset: 0x29CF1A0 VA: 0x29CF1A0
	|-List<PlayerConcernDebug.ClubConcernCount>.System.Collections.IList.Remove
	|
	|-RVA: 0x2AC66B8 Offset: 0x2AC66B8 VA: 0x2AC66B8
	|-List<RatingBanding>.System.Collections.IList.Remove
	|-List<object>.System.Collections.IList.Remove
	|
	|-RVA: 0x29D2344 Offset: 0x29D2344 VA: 0x29D2344
	|-List<SQLiteConnection.IndexedColumn>.System.Collections.IList.Remove
	|
	|-RVA: 0x29F2AF0 Offset: 0x29F2AF0 VA: 0x29F2AF0
	|-List<bool>.System.Collections.IList.Remove
	|
	|-RVA: 0x29F5B84 Offset: 0x29F5B84 VA: 0x29F5B84
	|-List<byte>.System.Collections.IList.Remove
	|
	|-RVA: 0x29F8C00 Offset: 0x29F8C00 VA: 0x29F8C00
	|-List<char>.System.Collections.IList.Remove
	|
	|-RVA: 0x29FBD30 Offset: 0x29FBD30 VA: 0x29FBD30
	|-List<DictionaryEntry>.System.Collections.IList.Remove
	|
	|-RVA: 0x29FEE78 Offset: 0x29FEE78 VA: 0x29FEE78
	|-List<KeyValuePair<DateTime, object>>.System.Collections.IList.Remove
	|
	|-RVA: 0x2A01FC0 Offset: 0x2A01FC0 VA: 0x2A01FC0
	|-List<KeyValuePair<short, object>>.System.Collections.IList.Remove
	|
	|-RVA: 0x2A0504C Offset: 0x2A0504C VA: 0x2A0504C
	|-List<KeyValuePair<int, byte>>.System.Collections.IList.Remove
	|
	|-RVA: 0x2A0817C Offset: 0x2A0817C VA: 0x2A0817C
	|-List<KeyValuePair<int, DateTime>>.System.Collections.IList.Remove
	|
	|-RVA: 0x2A0B208 Offset: 0x2A0B208 VA: 0x2A0B208
	|-List<KeyValuePair<int, short>>.System.Collections.IList.Remove
	|
	|-RVA: 0x2953C30 Offset: 0x2953C30 VA: 0x2953C30
	|-List<KeyValuePair<int, int>>.System.Collections.IList.Remove
	|
	|-RVA: 0x2956D60 Offset: 0x2956D60 VA: 0x2956D60
	|-List<KeyValuePair<int, object>>.System.Collections.IList.Remove
	|
	|-RVA: 0x2959DEC Offset: 0x2959DEC VA: 0x2959DEC
	|-List<KeyValuePair<int, float>>.System.Collections.IList.Remove
	|
	|-RVA: 0x295CF1C Offset: 0x295CF1C VA: 0x295CF1C
	|-List<KeyValuePair<object, object>>.System.Collections.IList.Remove
	|
	|-RVA: 0x2960064 Offset: 0x2960064 VA: 0x2960064
	|-List<KeyValuePair<object, float>>.System.Collections.IList.Remove
	|
	|-RVA: 0x29630F0 Offset: 0x29630F0 VA: 0x29630F0
	|-List<KeyValuePair<float, int>>.System.Collections.IList.Remove
	|
	|-RVA: 0x2966164 Offset: 0x2966164 VA: 0x2966164
	|-List<DateTime>.System.Collections.IList.Remove
	|
	|-RVA: 0x2969294 Offset: 0x2969294 VA: 0x2969294
	|-List<DateTimeOffset>.System.Collections.IList.Remove
	|
	|-RVA: 0x296C3DC Offset: 0x296C3DC VA: 0x296C3DC
	|-List<Decimal>.System.Collections.IList.Remove
	|
	|-RVA: 0x2AAE1F0 Offset: 0x2AAE1F0 VA: 0x2AAE1F0
	|-List<double>.System.Collections.IList.Remove
	|
	|-RVA: 0x2AB1320 Offset: 0x2AB1320 VA: 0x2AB1320
	|-List<ZipGenericExtraField>.System.Collections.IList.Remove
	|
	|-RVA: 0x2AB43AC Offset: 0x2AB43AC VA: 0x2AB43AC
	|-List<short>.System.Collections.IList.Remove
	|
	|-RVA: 0x2AB7420 Offset: 0x2AB7420 VA: 0x2AB7420
	|-List<int>.System.Collections.IList.Remove
	|
	|-RVA: 0x2ABA494 Offset: 0x2ABA494 VA: 0x2ABA494
	|-List<Int32Enum>.System.Collections.IList.Remove
	|
	|-RVA: 0x2ABD508 Offset: 0x2ABD508 VA: 0x2ABD508
	|-List<long>.System.Collections.IList.Remove
	|
	|-RVA: 0x2AC057C Offset: 0x2AC057C VA: 0x2AC057C
	|-List<IntPtr>.System.Collections.IList.Remove
	|
	|-RVA: 0x2AC36AC Offset: 0x2AC36AC VA: 0x2AC36AC
	|-List<InterpretedFrameInfo>.System.Collections.IList.Remove
	|
	|-RVA: 0x2A4EC24 Offset: 0x2A4EC24 VA: 0x2A4EC24
	|-List<sbyte>.System.Collections.IList.Remove
	|
	|-RVA: 0x2A51CCC Offset: 0x2A51CCC VA: 0x2A51CCC
	|-List<float>.System.Collections.IList.Remove
	|
	|-RVA: 0x2A54D40 Offset: 0x2A54D40 VA: 0x2A54D40
	|-List<TimeSpan>.System.Collections.IList.Remove
	|
	|-RVA: 0x2A57DB4 Offset: 0x2A57DB4 VA: 0x2A57DB4
	|-List<ushort>.System.Collections.IList.Remove
	|
	|-RVA: 0x2A5AE28 Offset: 0x2A5AE28 VA: 0x2A5AE28
	|-List<uint>.System.Collections.IList.Remove
	|
	|-RVA: 0x2A5DE9C Offset: 0x2A5DE9C VA: 0x2A5DE9C
	|-List<ulong>.System.Collections.IList.Remove
	|
	|-RVA: 0x2A60FCC Offset: 0x2A60FCC VA: 0x2A60FCC
	|-List<ValueTuple<int, object>>.System.Collections.IList.Remove
	|
	|-RVA: 0x2A644B8 Offset: 0x2A644B8 VA: 0x2A644B8
	|-List<ValueTuple<object, ValueTuple<object, int>>>.System.Collections.IList.Remove
	|
	|-RVA: 0x2A676A8 Offset: 0x2A676A8 VA: 0x2A676A8
	|-List<RangePositionInfo>.System.Collections.IList.Remove
	|
	|-RVA: 0x28C5090 Offset: 0x28C5090 VA: 0x28C5090
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.System.Collections.IList.Remove
	|
	|-RVA: 0x28C8594 Offset: 0x28C8594 VA: 0x28C8594
	|-List<TexturePacker.SpriteData>.System.Collections.IList.Remove
	|
	|-RVA: 0x28CBC00 Offset: 0x28CBC00 VA: 0x28CBC00
	|-List<Settings.NotificationProfile>.System.Collections.IList.Remove
	|
	|-RVA: 0x28CED44 Offset: 0x28CED44 VA: 0x28CED44
	|-List<AnimatorClipInfo>.System.Collections.IList.Remove
	|
	|-RVA: 0x28D1E74 Offset: 0x28D1E74 VA: 0x28D1E74
	|-List<BeforeRenderHelper.OrderBlock>.System.Collections.IList.Remove
	|
	|-RVA: 0x28D4F10 Offset: 0x28D4F10 VA: 0x28D4F10
	|-List<Color32>.System.Collections.IList.Remove
	|
	|-RVA: 0x28D8118 Offset: 0x28D8118 VA: 0x28D8118
	|-List<Color>.System.Collections.IList.Remove
	|
	|-RVA: 0x28DB6A8 Offset: 0x28DB6A8 VA: 0x28DB6A8
	|-List<RaycastResult>.System.Collections.IList.Remove
	|
	|-RVA: 0x28DE994 Offset: 0x28DE994 VA: 0x28DE994
	|-List<RenderGraphMutableResource>.System.Collections.IList.Remove
	|
	|-RVA: 0x2936CE8 Offset: 0x2936CE8 VA: 0x2936CE8
	|-List<RenderGraphResource>.System.Collections.IList.Remove
	|
	|-RVA: 0x293A1BC Offset: 0x293A1BC VA: 0x293A1BC
	|-List<ContourVertex>.System.Collections.IList.Remove
	|
	|-RVA: 0x293D74C Offset: 0x293D74C VA: 0x293D74C
	|-List<ShadowUtility.Edge>.System.Collections.IList.Remove
	|
	|-RVA: 0x2940930 Offset: 0x2940930 VA: 0x2940930
	|-List<GradientAlphaKey>.System.Collections.IList.Remove
	|
	|-RVA: 0x2943E1C Offset: 0x2943E1C VA: 0x2943E1C
	|-List<GradientColorKey>.System.Collections.IList.Remove
	|
	|-RVA: 0x29473C8 Offset: 0x29473C8 VA: 0x29473C8
	|-List<Matrix4x4>.System.Collections.IList.Remove
	|
	|-RVA: 0x294A5C0 Offset: 0x294A5C0 VA: 0x294A5C0
	|-List<Playable>.System.Collections.IList.Remove
	|
	|-RVA: 0x294D91C Offset: 0x294D91C VA: 0x294D91C
	|-List<PlayableBinding>.System.Collections.IList.Remove
	|
	|-RVA: 0x2950B98 Offset: 0x2950B98 VA: 0x2950B98
	|-List<Quaternion>.System.Collections.IList.Remove
	|
	|-RVA: 0x297A8AC Offset: 0x297A8AC VA: 0x297A8AC
	|-List<RaycastHit2D>.System.Collections.IList.Remove
	|
	|-RVA: 0x297D9FC Offset: 0x297D9FC VA: 0x297D9FC
	|-List<ShaderTagId>.System.Collections.IList.Remove
	|
	|-RVA: 0x2980B2C Offset: 0x2980B2C VA: 0x2980B2C
	|-List<GlyphRect>.System.Collections.IList.Remove
	|
	|-RVA: 0x2984054 Offset: 0x2984054 VA: 0x2984054
	|-List<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.Remove
	|
	|-RVA: 0x29875F4 Offset: 0x29875F4 VA: 0x29875F4
	|-List<IntervalTreeNode>.System.Collections.IList.Remove
	|
	|-RVA: 0x298AB88 Offset: 0x298AB88 VA: 0x298AB88
	|-List<IntervalTree.Entry<object>>.System.Collections.IList.Remove
	|
	|-RVA: 0x298E11C Offset: 0x298E11C VA: 0x298E11C
	|-List<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.Remove
	|
	|-RVA: 0x29913DC Offset: 0x29913DC VA: 0x29913DC
	|-List<UICharInfo>.System.Collections.IList.Remove
	|
	|-RVA: 0x2994564 Offset: 0x2994564 VA: 0x2994564
	|-List<UILineInfo>.System.Collections.IList.Remove
	|
	|-RVA: 0x2634578 Offset: 0x2634578 VA: 0x2634578
	|-List<UIVertex>.System.Collections.IList.Remove
	|
	|-RVA: 0x2637B1C Offset: 0x2637B1C VA: 0x2637B1C
	|-List<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.Remove
	|
	|-RVA: 0x263ACFC Offset: 0x263ACFC VA: 0x263ACFC
	|-List<Vector2>.System.Collections.IList.Remove
	|
	|-RVA: 0x263DF14 Offset: 0x263DF14 VA: 0x263DF14
	|-List<Vector3>.System.Collections.IList.Remove
	|
	|-RVA: 0x2641174 Offset: 0x2641174 VA: 0x2641174
	|-List<Vector4>.System.Collections.IList.Remove
	|
	|-RVA: 0x264466C Offset: 0x264466C VA: 0x264466C
	|-List<paragraph>.System.Collections.IList.Remove
	*/

	// RVA: -1 Offset: -1
	public int RemoveAll(Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E637F4 Offset: 0x1E637F4 VA: 0x1E637F4
	|-List<BidStackData>.RemoveAll
	|
	|-RVA: 0x2AC67F4 Offset: 0x2AC67F4 VA: 0x2AC67F4
	|-List<BillboardText>.RemoveAll
	|-List<AbstractChartData.Slider>.RemoveAll
	|-List<BaseSlider>.RemoveAll
	|-List<CharItemEffectController>.RemoveAll
	|-List<ClubObjectivesData>.RemoveAll
	|-List<Fixture>.RemoveAll
	|-List<FixtureSet>.RemoveAll
	|-List<object>.RemoveAll
	|-List<Task>.RemoveAll
	|-List<ReceivedNotification>.RemoveAll
	|-List<ScheduledNotification>.RemoveAll
	|-List<Component>.RemoveAll
	|-List<BaseInvokableCall>.RemoveAll
	|-List<VolumeComponent>.RemoveAll
	|
	|-RVA: 0x1E669E8 Offset: 0x1E669E8 VA: 0x1E669E8
	|-List<ButtonInfo>.RemoveAll
	|
	|-RVA: 0x1E69ECC Offset: 0x1E69ECC VA: 0x1E69ECC
	|-List<CandleChartData.CandleValue>.RemoveAll
	|
	|-RVA: 0x1E6D0B4 Offset: 0x1E6D0B4 VA: 0x1E6D0B4
	|-List<DoubleVector2>.RemoveAll
	|
	|-RVA: 0x1E70300 Offset: 0x1E70300 VA: 0x1E70300
	|-List<DoubleVector3>.RemoveAll
	|
	|-RVA: 0x29D5A08 Offset: 0x29D5A08 VA: 0x29D5A08
	|-List<MixedSeriesGenericValue>.RemoveAll
	|
	|-RVA: 0x29D8B4C Offset: 0x29D8B4C VA: 0x29D8B4C
	|-List<ChosenLeague.ClubValue>.RemoveAll
	|
	|-RVA: 0x29DBC7C Offset: 0x29DBC7C VA: 0x29DBC7C
	|-List<CameraState.CustomBlendable>.RemoveAll
	|
	|-RVA: 0x29DED08 Offset: 0x29DED08 VA: 0x29DED08
	|-List<CinemachineClearShot.Pair>.RemoveAll
	|
	|-RVA: 0x29E1D7C Offset: 0x29E1D7C VA: 0x29E1D7C
	|-List<CinemachineStateDrivenCamera.HashPair>.RemoveAll
	|
	|-RVA: 0x2ABA5D4 Offset: 0x2ABA5D4 VA: 0x2ABA5D4
	|-List<ClubConfidenceConstants.ConfidenceHighlight>.RemoveAll
	|-List<Int32Enum>.RemoveAll
	|
	|-RVA: 0x29E4F80 Offset: 0x29E4F80 VA: 0x29E4F80
	|-List<CupTeamsInfo>.RemoveAll
	|
	|-RVA: 0x29E84B0 Offset: 0x29E84B0 VA: 0x29E84B0
	|-List<GifImageDesc>.RemoveAll
	|
	|-RVA: 0x29EB5E8 Offset: 0x29EB5E8 VA: 0x29EB5E8
	|-List<LeagueWeekNumInfo>.RemoveAll
	|
	|-RVA: 0x29EEABC Offset: 0x29EEABC VA: 0x29EEABC
	|-List<JsonPosition>.RemoveAll
	|
	|-RVA: 0x29B8758 Offset: 0x29B8758 VA: 0x29B8758
	|-List<StructMultiKey<object, object>>.RemoveAll
	|
	|-RVA: 0x29BBC44 Offset: 0x29BBC44 VA: 0x29BBC44
	|-List<BIHNode>.RemoveAll
	|
	|-RVA: 0x29BF1F0 Offset: 0x29BF1F0 VA: 0x29BF1F0
	|-List<DFNode>.RemoveAll
	|
	|-RVA: 0x29C232C Offset: 0x29C232C VA: 0x29C232C
	|-List<HalfEdgeMesh.Face>.RemoveAll
	|
	|-RVA: 0x29C5800 Offset: 0x29C5800 VA: 0x29C5800
	|-List<HalfEdgeMesh.HalfEdge>.RemoveAll
	|
	|-RVA: 0x29C8D94 Offset: 0x29C8D94 VA: 0x29C8D94
	|-List<HalfEdgeMesh.Vertex>.RemoveAll
	|
	|-RVA: 0x29CBF84 Offset: 0x29CBF84 VA: 0x29CBF84
	|-List<StructuralConstraint>.RemoveAll
	|
	|-RVA: 0x29CF2D8 Offset: 0x29CF2D8 VA: 0x29CF2D8
	|-List<PlayerConcernDebug.ClubConcernCount>.RemoveAll
	|
	|-RVA: 0x29D2484 Offset: 0x29D2484 VA: 0x29D2484
	|-List<SQLiteConnection.IndexedColumn>.RemoveAll
	|
	|-RVA: 0x29F2C30 Offset: 0x29F2C30 VA: 0x29F2C30
	|-List<bool>.RemoveAll
	|
	|-RVA: 0x29F5CC4 Offset: 0x29F5CC4 VA: 0x29F5CC4
	|-List<byte>.RemoveAll
	|
	|-RVA: 0x29F8D40 Offset: 0x29F8D40 VA: 0x29F8D40
	|-List<char>.RemoveAll
	|
	|-RVA: 0x29FBE70 Offset: 0x29FBE70 VA: 0x29FBE70
	|-List<DictionaryEntry>.RemoveAll
	|
	|-RVA: 0x29FEFB8 Offset: 0x29FEFB8 VA: 0x29FEFB8
	|-List<KeyValuePair<DateTime, object>>.RemoveAll
	|
	|-RVA: 0x2A02100 Offset: 0x2A02100 VA: 0x2A02100
	|-List<KeyValuePair<short, object>>.RemoveAll
	|
	|-RVA: 0x2A0518C Offset: 0x2A0518C VA: 0x2A0518C
	|-List<KeyValuePair<int, byte>>.RemoveAll
	|
	|-RVA: 0x2A082BC Offset: 0x2A082BC VA: 0x2A082BC
	|-List<KeyValuePair<int, DateTime>>.RemoveAll
	|
	|-RVA: 0x2A0B348 Offset: 0x2A0B348 VA: 0x2A0B348
	|-List<KeyValuePair<int, short>>.RemoveAll
	|
	|-RVA: 0x2953D70 Offset: 0x2953D70 VA: 0x2953D70
	|-List<KeyValuePair<int, int>>.RemoveAll
	|
	|-RVA: 0x2956EA0 Offset: 0x2956EA0 VA: 0x2956EA0
	|-List<KeyValuePair<int, object>>.RemoveAll
	|
	|-RVA: 0x2959F2C Offset: 0x2959F2C VA: 0x2959F2C
	|-List<KeyValuePair<int, float>>.RemoveAll
	|
	|-RVA: 0x295D05C Offset: 0x295D05C VA: 0x295D05C
	|-List<KeyValuePair<object, object>>.RemoveAll
	|
	|-RVA: 0x29601A4 Offset: 0x29601A4 VA: 0x29601A4
	|-List<KeyValuePair<object, float>>.RemoveAll
	|
	|-RVA: 0x2963230 Offset: 0x2963230 VA: 0x2963230
	|-List<KeyValuePair<float, int>>.RemoveAll
	|
	|-RVA: 0x29662A4 Offset: 0x29662A4 VA: 0x29662A4
	|-List<DateTime>.RemoveAll
	|
	|-RVA: 0x29693D4 Offset: 0x29693D4 VA: 0x29693D4
	|-List<DateTimeOffset>.RemoveAll
	|
	|-RVA: 0x296C51C Offset: 0x296C51C VA: 0x296C51C
	|-List<Decimal>.RemoveAll
	|
	|-RVA: 0x2AAE330 Offset: 0x2AAE330 VA: 0x2AAE330
	|-List<double>.RemoveAll
	|
	|-RVA: 0x2AB1460 Offset: 0x2AB1460 VA: 0x2AB1460
	|-List<ZipGenericExtraField>.RemoveAll
	|
	|-RVA: 0x2AB44EC Offset: 0x2AB44EC VA: 0x2AB44EC
	|-List<short>.RemoveAll
	|
	|-RVA: 0x2AB7560 Offset: 0x2AB7560 VA: 0x2AB7560
	|-List<int>.RemoveAll
	|
	|-RVA: 0x2ABD648 Offset: 0x2ABD648 VA: 0x2ABD648
	|-List<long>.RemoveAll
	|
	|-RVA: 0x2AC06BC Offset: 0x2AC06BC VA: 0x2AC06BC
	|-List<IntPtr>.RemoveAll
	|
	|-RVA: 0x2AC37EC Offset: 0x2AC37EC VA: 0x2AC37EC
	|-List<InterpretedFrameInfo>.RemoveAll
	|
	|-RVA: 0x2A4ED64 Offset: 0x2A4ED64 VA: 0x2A4ED64
	|-List<sbyte>.RemoveAll
	|
	|-RVA: 0x2A51E0C Offset: 0x2A51E0C VA: 0x2A51E0C
	|-List<float>.RemoveAll
	|
	|-RVA: 0x2A54E80 Offset: 0x2A54E80 VA: 0x2A54E80
	|-List<TimeSpan>.RemoveAll
	|
	|-RVA: 0x2A57EF4 Offset: 0x2A57EF4 VA: 0x2A57EF4
	|-List<ushort>.RemoveAll
	|
	|-RVA: 0x2A5AF68 Offset: 0x2A5AF68 VA: 0x2A5AF68
	|-List<uint>.RemoveAll
	|
	|-RVA: 0x2A5DFDC Offset: 0x2A5DFDC VA: 0x2A5DFDC
	|-List<ulong>.RemoveAll
	|
	|-RVA: 0x2A6110C Offset: 0x2A6110C VA: 0x2A6110C
	|-List<ValueTuple<int, object>>.RemoveAll
	|
	|-RVA: 0x2A645F8 Offset: 0x2A645F8 VA: 0x2A645F8
	|-List<ValueTuple<object, ValueTuple<object, int>>>.RemoveAll
	|
	|-RVA: 0x2A677E8 Offset: 0x2A677E8 VA: 0x2A677E8
	|-List<RangePositionInfo>.RemoveAll
	|
	|-RVA: 0x28C51D0 Offset: 0x28C51D0 VA: 0x28C51D0
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.RemoveAll
	|
	|-RVA: 0x28C86D4 Offset: 0x28C86D4 VA: 0x28C86D4
	|-List<TexturePacker.SpriteData>.RemoveAll
	|
	|-RVA: 0x28CBD40 Offset: 0x28CBD40 VA: 0x28CBD40
	|-List<Settings.NotificationProfile>.RemoveAll
	|
	|-RVA: 0x28CEE84 Offset: 0x28CEE84 VA: 0x28CEE84
	|-List<AnimatorClipInfo>.RemoveAll
	|
	|-RVA: 0x28D1FB4 Offset: 0x28D1FB4 VA: 0x28D1FB4
	|-List<BeforeRenderHelper.OrderBlock>.RemoveAll
	|
	|-RVA: 0x28D5050 Offset: 0x28D5050 VA: 0x28D5050
	|-List<Color32>.RemoveAll
	|
	|-RVA: 0x28D825C Offset: 0x28D825C VA: 0x28D825C
	|-List<Color>.RemoveAll
	|
	|-RVA: 0x28DB7E8 Offset: 0x28DB7E8 VA: 0x28DB7E8
	|-List<RaycastResult>.RemoveAll
	|
	|-RVA: 0x28DEAD8 Offset: 0x28DEAD8 VA: 0x28DEAD8
	|-List<RenderGraphMutableResource>.RemoveAll
	|
	|-RVA: 0x2936E28 Offset: 0x2936E28 VA: 0x2936E28
	|-List<RenderGraphResource>.RemoveAll
	|
	|-RVA: 0x293A2FC Offset: 0x293A2FC VA: 0x293A2FC
	|-List<ContourVertex>.RemoveAll
	|
	|-RVA: 0x293D88C Offset: 0x293D88C VA: 0x293D88C
	|-List<ShadowUtility.Edge>.RemoveAll
	|
	|-RVA: 0x2940A70 Offset: 0x2940A70 VA: 0x2940A70
	|-List<GradientAlphaKey>.RemoveAll
	|
	|-RVA: 0x2943F5C Offset: 0x2943F5C VA: 0x2943F5C
	|-List<GradientColorKey>.RemoveAll
	|
	|-RVA: 0x2947508 Offset: 0x2947508 VA: 0x2947508
	|-List<Matrix4x4>.RemoveAll
	|
	|-RVA: 0x294A700 Offset: 0x294A700 VA: 0x294A700
	|-List<Playable>.RemoveAll
	|
	|-RVA: 0x294DA54 Offset: 0x294DA54 VA: 0x294DA54
	|-List<PlayableBinding>.RemoveAll
	|
	|-RVA: 0x2950CDC Offset: 0x2950CDC VA: 0x2950CDC
	|-List<Quaternion>.RemoveAll
	|
	|-RVA: 0x297A9EC Offset: 0x297A9EC VA: 0x297A9EC
	|-List<RaycastHit2D>.RemoveAll
	|
	|-RVA: 0x297DB3C Offset: 0x297DB3C VA: 0x297DB3C
	|-List<ShaderTagId>.RemoveAll
	|
	|-RVA: 0x2980C6C Offset: 0x2980C6C VA: 0x2980C6C
	|-List<GlyphRect>.RemoveAll
	|
	|-RVA: 0x2984194 Offset: 0x2984194 VA: 0x2984194
	|-List<AnimationOutputWeightProcessor.WeightInfo>.RemoveAll
	|
	|-RVA: 0x2987734 Offset: 0x2987734 VA: 0x2987734
	|-List<IntervalTreeNode>.RemoveAll
	|
	|-RVA: 0x298ACC8 Offset: 0x298ACC8 VA: 0x298ACC8
	|-List<IntervalTree.Entry<object>>.RemoveAll
	|
	|-RVA: 0x298E25C Offset: 0x298E25C VA: 0x298E25C
	|-List<TimeNotificationBehaviour.NotificationEntry>.RemoveAll
	|
	|-RVA: 0x2991520 Offset: 0x2991520 VA: 0x2991520
	|-List<UICharInfo>.RemoveAll
	|
	|-RVA: 0x29946A4 Offset: 0x29946A4 VA: 0x29946A4
	|-List<UILineInfo>.RemoveAll
	|
	|-RVA: 0x26346B8 Offset: 0x26346B8 VA: 0x26346B8
	|-List<UIVertex>.RemoveAll
	|
	|-RVA: 0x2637C5C Offset: 0x2637C5C VA: 0x2637C5C
	|-List<UnitySynchronizationContext.WorkRequest>.RemoveAll
	|
	|-RVA: 0x263AE3C Offset: 0x263AE3C VA: 0x263AE3C
	|-List<Vector2>.RemoveAll
	|
	|-RVA: 0x263E058 Offset: 0x263E058 VA: 0x263E058
	|-List<Vector3>.RemoveAll
	|
	|-RVA: 0x26412B8 Offset: 0x26412B8 VA: 0x26412B8
	|-List<Vector4>.RemoveAll
	|
	|-RVA: 0x26447AC Offset: 0x26447AC VA: 0x26447AC
	|-List<paragraph>.RemoveAll
	*/

	// RVA: -1 Offset: -1 Slot: 28
	public void RemoveAt(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E63A18 Offset: 0x1E63A18 VA: 0x1E63A18
	|-List<BidStackData>.RemoveAt
	|
	|-RVA: 0x2AC6988 Offset: 0x2AC6988 VA: 0x2AC6988
	|-List<BillboardText>.RemoveAt
	|-List<ChartItemEffect>.RemoveAt
	|-List<CinemachineBrain.BrainFrame>.RemoveAt
	|-List<CinemachineExtension>.RemoveAt
	|-List<CinemachineImpulseManager.ImpulseEvent>.RemoveAt
	|-List<CinemachineVirtualCameraBase>.RemoveAt
	|-List<ConcernsQueueJob>.RemoveAt
	|-List<FacilityUnlock>.RemoveAt
	|-List<Fixture>.RemoveAt
	|-List<LoanBid>.RemoveAt
	|-List<MatchAudio.cMatchSound>.RemoveAt
	|-List<Message>.RemoveAt
	|-List<MessageResponse>.RemoveAt
	|-List<ObiActor>.RemoveAt
	|-List<ObiColliderHandle>.RemoveAt
	|-List<ObiCollisionMaterialHandle>.RemoveAt
	|-List<ObiParticleGroup>.RemoveAt
	|-List<ObiRigidbodyHandle>.RemoveAt
	|-List<ObiStitcher.Stitch>.RemoveAt
	|-List<PendingTransfer>.RemoveAt
	|-List<PlayerAwardContainer>.RemoveAt
	|-List<PlayerPromise>.RemoveAt
	|-List<PromoAdvert>.RemoveAt
	|-List<RatingBanding>.RemoveAt
	|-List<ScoutSearch>.RemoveAt
	|-List<ScoutSearchPlayer>.RemoveAt
	|-List<JSONNode>.RemoveAt
	|-List<HashSet<int>>.RemoveAt
	|-List<DataViewListener>.RemoveAt
	|-List<Directory.SearchData>.RemoveAt
	|-List<Instruction>.RemoveAt
	|-List<object>.RemoveAt
	|-List<string>.RemoveAt
	|-List<StringBuilder>.RemoveAt
	|-List<WeakReference>.RemoveAt
	|-List<KerningPair>.RemoveAt
	|-List<TMP_MaterialManager.MaskingMaterial>.RemoveAt
	|-List<Transfer>.RemoveAt
	|-List<TransferBid>.RemoveAt
	|-List<JSONNode>.RemoveAt
	|-List<BaseInputModule>.RemoveAt
	|-List<EventSystem>.RemoveAt
	|-List<UnityEvent>.RemoveAt
	|-List<GameObject>.RemoveAt
	|-List<ISubsystem>.RemoveAt
	|-List<DebugUIHandlerValue>.RemoveAt
	|-List<ScriptableRenderPass>.RemoveAt
	|-List<VolumeComponent>.RemoveAt
	|-List<SignalAsset>.RemoveAt
	|-List<Image>.RemoveAt
	|-List<StencilMaterial.MatEntry>.RemoveAt
	|-List<cCurveSection>.RemoveAt
	|-List<cDomination>.RemoveAt
	|-List<cEvent>.RemoveAt
	|-List<cInjuryData>.RemoveAt
	|-List<cMatchSection>.RemoveAt
	|-List<cNearest>.RemoveAt
	|-List<cPerson>.RemoveAt
	|-List<cPlayerAnimation>.RemoveAt
	|-List<cRotSection>.RemoveAt
	|-List<cRunSection>.RemoveAt
	|-List<cState>.RemoveAt
	|-List<cTactics>.RemoveAt
	|-List<p3d>.RemoveAt
	|
	|-RVA: 0x1E66B94 Offset: 0x1E66B94 VA: 0x1E66B94
	|-List<ButtonInfo>.RemoveAt
	|
	|-RVA: 0x1E6A0F0 Offset: 0x1E6A0F0 VA: 0x1E6A0F0
	|-List<CandleChartData.CandleValue>.RemoveAt
	|
	|-RVA: 0x1E6D260 Offset: 0x1E6D260 VA: 0x1E6D260
	|-List<DoubleVector2>.RemoveAt
	|
	|-RVA: 0x1E704DC Offset: 0x1E704DC VA: 0x1E704DC
	|-List<DoubleVector3>.RemoveAt
	|
	|-RVA: 0x29D5C2C Offset: 0x29D5C2C VA: 0x29D5C2C
	|-List<MixedSeriesGenericValue>.RemoveAt
	|
	|-RVA: 0x29D8CE0 Offset: 0x29D8CE0 VA: 0x29D8CE0
	|-List<ChosenLeague.ClubValue>.RemoveAt
	|
	|-RVA: 0x29DBE28 Offset: 0x29DBE28 VA: 0x29DBE28
	|-List<CameraState.CustomBlendable>.RemoveAt
	|
	|-RVA: 0x29DEE9C Offset: 0x29DEE9C VA: 0x29DEE9C
	|-List<CinemachineClearShot.Pair>.RemoveAt
	|
	|-RVA: 0x29E1F10 Offset: 0x29E1F10 VA: 0x29E1F10
	|-List<CinemachineStateDrivenCamera.HashPair>.RemoveAt
	|
	|-RVA: 0x29E5170 Offset: 0x29E5170 VA: 0x29E5170
	|-List<CupTeamsInfo>.RemoveAt
	|
	|-RVA: 0x29E86D4 Offset: 0x29E86D4 VA: 0x29E86D4
	|-List<GifImageDesc>.RemoveAt
	|
	|-RVA: 0x29EB77C Offset: 0x29EB77C VA: 0x29EB77C
	|-List<LeagueWeekNumInfo>.RemoveAt
	|
	|-RVA: 0x29EECE0 Offset: 0x29EECE0 VA: 0x29EECE0
	|-List<JsonPosition>.RemoveAt
	|
	|-RVA: 0x29B8904 Offset: 0x29B8904 VA: 0x29B8904
	|-List<StructMultiKey<object, object>>.RemoveAt
	|
	|-RVA: 0x29BBE68 Offset: 0x29BBE68 VA: 0x29BBE68
	|-List<BIHNode>.RemoveAt
	|
	|-RVA: 0x29BF418 Offset: 0x29BF418 VA: 0x29BF418
	|-List<DFNode>.RemoveAt
	|
	|-RVA: 0x29C24C0 Offset: 0x29C24C0 VA: 0x29C24C0
	|-List<HalfEdgeMesh.Face>.RemoveAt
	|
	|-RVA: 0x29C5A24 Offset: 0x29C5A24 VA: 0x29C5A24
	|-List<HalfEdgeMesh.HalfEdge>.RemoveAt
	|
	|-RVA: 0x29C8FB8 Offset: 0x29C8FB8 VA: 0x29C8FB8
	|-List<HalfEdgeMesh.Vertex>.RemoveAt
	|
	|-RVA: 0x29CC130 Offset: 0x29CC130 VA: 0x29CC130
	|-List<StructuralConstraint>.RemoveAt
	|
	|-RVA: 0x29CF4C8 Offset: 0x29CF4C8 VA: 0x29CF4C8
	|-List<PlayerConcernDebug.ClubConcernCount>.RemoveAt
	|
	|-RVA: 0x29D2630 Offset: 0x29D2630 VA: 0x29D2630
	|-List<SQLiteConnection.IndexedColumn>.RemoveAt
	|
	|-RVA: 0x29F2DCC Offset: 0x29F2DCC VA: 0x29F2DCC
	|-List<bool>.RemoveAt
	|
	|-RVA: 0x29F5E60 Offset: 0x29F5E60 VA: 0x29F5E60
	|-List<byte>.RemoveAt
	|
	|-RVA: 0x29F8ED4 Offset: 0x29F8ED4 VA: 0x29F8ED4
	|-List<char>.RemoveAt
	|
	|-RVA: 0x29FC01C Offset: 0x29FC01C VA: 0x29FC01C
	|-List<DictionaryEntry>.RemoveAt
	|
	|-RVA: 0x2960350 Offset: 0x2960350 VA: 0x2960350
	|-List<KeyValuePair<Action, float>>.RemoveAt
	|-List<KeyValuePair<object, float>>.RemoveAt
	|
	|-RVA: 0x29FF164 Offset: 0x29FF164 VA: 0x29FF164
	|-List<KeyValuePair<DateTime, object>>.RemoveAt
	|
	|-RVA: 0x2A022AC Offset: 0x2A022AC VA: 0x2A022AC
	|-List<KeyValuePair<short, object>>.RemoveAt
	|
	|-RVA: 0x2A05320 Offset: 0x2A05320 VA: 0x2A05320
	|-List<KeyValuePair<int, byte>>.RemoveAt
	|
	|-RVA: 0x2A08468 Offset: 0x2A08468 VA: 0x2A08468
	|-List<KeyValuePair<int, DateTime>>.RemoveAt
	|
	|-RVA: 0x2A0B4DC Offset: 0x2A0B4DC VA: 0x2A0B4DC
	|-List<KeyValuePair<int, short>>.RemoveAt
	|
	|-RVA: 0x2953F04 Offset: 0x2953F04 VA: 0x2953F04
	|-List<KeyValuePair<int, int>>.RemoveAt
	|
	|-RVA: 0x295704C Offset: 0x295704C VA: 0x295704C
	|-List<KeyValuePair<int, object>>.RemoveAt
	|
	|-RVA: 0x295A0C0 Offset: 0x295A0C0 VA: 0x295A0C0
	|-List<KeyValuePair<int, float>>.RemoveAt
	|
	|-RVA: 0x295D208 Offset: 0x295D208 VA: 0x295D208
	|-List<KeyValuePair<object, object>>.RemoveAt
	|
	|-RVA: 0x29633C4 Offset: 0x29633C4 VA: 0x29633C4
	|-List<KeyValuePair<float, int>>.RemoveAt
	|
	|-RVA: 0x2966438 Offset: 0x2966438 VA: 0x2966438
	|-List<DateTime>.RemoveAt
	|
	|-RVA: 0x2969580 Offset: 0x2969580 VA: 0x2969580
	|-List<DateTimeOffset>.RemoveAt
	|
	|-RVA: 0x296C6C8 Offset: 0x296C6C8 VA: 0x296C6C8
	|-List<Decimal>.RemoveAt
	|
	|-RVA: 0x2AAE4C4 Offset: 0x2AAE4C4 VA: 0x2AAE4C4
	|-List<double>.RemoveAt
	|
	|-RVA: 0x2AB160C Offset: 0x2AB160C VA: 0x2AB160C
	|-List<ZipGenericExtraField>.RemoveAt
	|
	|-RVA: 0x2AB4680 Offset: 0x2AB4680 VA: 0x2AB4680
	|-List<short>.RemoveAt
	|
	|-RVA: 0x2AB76F4 Offset: 0x2AB76F4 VA: 0x2AB76F4
	|-List<int>.RemoveAt
	|
	|-RVA: 0x2ABA768 Offset: 0x2ABA768 VA: 0x2ABA768
	|-List<Int32Enum>.RemoveAt
	|-List<RegexOptions>.RemoveAt
	|
	|-RVA: 0x2ABD7DC Offset: 0x2ABD7DC VA: 0x2ABD7DC
	|-List<long>.RemoveAt
	|
	|-RVA: 0x2AC0850 Offset: 0x2AC0850 VA: 0x2AC0850
	|-List<IntPtr>.RemoveAt
	|
	|-RVA: 0x2AC3998 Offset: 0x2AC3998 VA: 0x2AC3998
	|-List<InterpretedFrameInfo>.RemoveAt
	|
	|-RVA: 0x2A4EF00 Offset: 0x2A4EF00 VA: 0x2A4EF00
	|-List<sbyte>.RemoveAt
	|
	|-RVA: 0x2A51FA0 Offset: 0x2A51FA0 VA: 0x2A51FA0
	|-List<float>.RemoveAt
	|
	|-RVA: 0x2A55014 Offset: 0x2A55014 VA: 0x2A55014
	|-List<TimeSpan>.RemoveAt
	|
	|-RVA: 0x2A58088 Offset: 0x2A58088 VA: 0x2A58088
	|-List<ushort>.RemoveAt
	|
	|-RVA: 0x2A5B0FC Offset: 0x2A5B0FC VA: 0x2A5B0FC
	|-List<uint>.RemoveAt
	|
	|-RVA: 0x2A5E170 Offset: 0x2A5E170 VA: 0x2A5E170
	|-List<ulong>.RemoveAt
	|
	|-RVA: 0x2A612B8 Offset: 0x2A612B8 VA: 0x2A612B8
	|-List<ValueTuple<int, object>>.RemoveAt
	|
	|-RVA: 0x2A6481C Offset: 0x2A6481C VA: 0x2A6481C
	|-List<ValueTuple<object, ValueTuple<object, int>>>.RemoveAt
	|
	|-RVA: 0x2A67994 Offset: 0x2A67994 VA: 0x2A67994
	|-List<RangePositionInfo>.RemoveAt
	|
	|-RVA: 0x28C537C Offset: 0x28C537C VA: 0x28C537C
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.RemoveAt
	|
	|-RVA: 0x28C88FC Offset: 0x28C88FC VA: 0x28C88FC
	|-List<TexturePacker.SpriteData>.RemoveAt
	|
	|-RVA: 0x28CBF64 Offset: 0x28CBF64 VA: 0x28CBF64
	|-List<Settings.NotificationProfile>.RemoveAt
	|
	|-RVA: 0x28CF018 Offset: 0x28CF018 VA: 0x28CF018
	|-List<AnimatorClipInfo>.RemoveAt
	|
	|-RVA: 0x28D2160 Offset: 0x28D2160 VA: 0x28D2160
	|-List<BeforeRenderHelper.OrderBlock>.RemoveAt
	|
	|-RVA: 0x28D51E4 Offset: 0x28D51E4 VA: 0x28D51E4
	|-List<Color32>.RemoveAt
	|
	|-RVA: 0x28D8410 Offset: 0x28D8410 VA: 0x28D8410
	|-List<Color>.RemoveAt
	|
	|-RVA: 0x28DBA0C Offset: 0x28DBA0C VA: 0x28DBA0C
	|-List<RaycastResult>.RemoveAt
	|
	|-RVA: 0x28DECCC Offset: 0x28DECCC VA: 0x28DECCC
	|-List<RenderGraphMutableResource>.RemoveAt
	|
	|-RVA: 0x2936FBC Offset: 0x2936FBC VA: 0x2936FBC
	|-List<RenderGraphResource>.RemoveAt
	|
	|-RVA: 0x293A520 Offset: 0x293A520 VA: 0x293A520
	|-List<ContourVertex>.RemoveAt
	|
	|-RVA: 0x293DAB0 Offset: 0x293DAB0 VA: 0x293DAB0
	|-List<ShadowUtility.Edge>.RemoveAt
	|
	|-RVA: 0x2940C1C Offset: 0x2940C1C VA: 0x2940C1C
	|-List<GradientAlphaKey>.RemoveAt
	|
	|-RVA: 0x2944180 Offset: 0x2944180 VA: 0x2944180
	|-List<GradientColorKey>.RemoveAt
	|
	|-RVA: 0x2947730 Offset: 0x2947730 VA: 0x2947730
	|-List<Matrix4x4>.RemoveAt
	|
	|-RVA: 0x294A8AC Offset: 0x294A8AC VA: 0x294A8AC
	|-List<Playable>.RemoveAt
	|
	|-RVA: 0x294DC44 Offset: 0x294DC44 VA: 0x294DC44
	|-List<PlayableBinding>.RemoveAt
	|
	|-RVA: 0x2950E90 Offset: 0x2950E90 VA: 0x2950E90
	|-List<Quaternion>.RemoveAt
	|
	|-RVA: 0x297AC10 Offset: 0x297AC10 VA: 0x297AC10
	|-List<RaycastHit2D>.RemoveAt
	|
	|-RVA: 0x297DCD0 Offset: 0x297DCD0 VA: 0x297DCD0
	|-List<ShaderTagId>.RemoveAt
	|
	|-RVA: 0x2980E18 Offset: 0x2980E18 VA: 0x2980E18
	|-List<GlyphRect>.RemoveAt
	|
	|-RVA: 0x29843B8 Offset: 0x29843B8 VA: 0x29843B8
	|-List<AnimationOutputWeightProcessor.WeightInfo>.RemoveAt
	|
	|-RVA: 0x2987958 Offset: 0x2987958 VA: 0x2987958
	|-List<IntervalTreeNode>.RemoveAt
	|
	|-RVA: 0x298AEEC Offset: 0x298AEEC VA: 0x298AEEC
	|-List<IntervalTree.Entry<object>>.RemoveAt
	|
	|-RVA: 0x298E480 Offset: 0x298E480 VA: 0x298E480
	|-List<TimeNotificationBehaviour.NotificationEntry>.RemoveAt
	|
	|-RVA: 0x29916FC Offset: 0x29916FC VA: 0x29916FC
	|-List<UICharInfo>.RemoveAt
	|
	|-RVA: 0x2994850 Offset: 0x2994850 VA: 0x2994850
	|-List<UILineInfo>.RemoveAt
	|
	|-RVA: 0x26348DC Offset: 0x26348DC VA: 0x26348DC
	|-List<UIVertex>.RemoveAt
	|
	|-RVA: 0x2637E80 Offset: 0x2637E80 VA: 0x2637E80
	|-List<UnitySynchronizationContext.WorkRequest>.RemoveAt
	|
	|-RVA: 0x263AFE8 Offset: 0x263AFE8 VA: 0x263AFE8
	|-List<Vector2>.RemoveAt
	|
	|-RVA: 0x263E234 Offset: 0x263E234 VA: 0x263E234
	|-List<Vector3>.RemoveAt
	|
	|-RVA: 0x264146C Offset: 0x264146C VA: 0x264146C
	|-List<Vector4>.RemoveAt
	|
	|-RVA: 0x26449D0 Offset: 0x26449D0 VA: 0x26449D0
	|-List<paragraph>.RemoveAt
	*/

	// RVA: -1 Offset: -1
	public void RemoveRange(int index, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2AC6A24 Offset: 0x2AC6A24 VA: 0x2AC6A24
	|-List<AwardsContainer>.RemoveRange
	|-List<Message>.RemoveRange
	|-List<RandEvReaction>.RemoveRange
	|-List<ScheduledMessage>.RemoveRange
	|-List<object>.RemoveRange
	|-List<string>.RemoveRange
	|-List<RegexCharClass.SingleRange>.RemoveRange
	|-List<RegexNode>.RemoveRange
	|
	|-RVA: 0x1E63AE8 Offset: 0x1E63AE8 VA: 0x1E63AE8
	|-List<BidStackData>.RemoveRange
	|
	|-RVA: 0x1E66C30 Offset: 0x1E66C30 VA: 0x1E66C30
	|-List<ButtonInfo>.RemoveRange
	|
	|-RVA: 0x1E6A1C0 Offset: 0x1E6A1C0 VA: 0x1E6A1C0
	|-List<CandleChartData.CandleValue>.RemoveRange
	|
	|-RVA: 0x1E6D2FC Offset: 0x1E6D2FC VA: 0x1E6D2FC
	|-List<DoubleVector2>.RemoveRange
	|
	|-RVA: 0x1E70580 Offset: 0x1E70580 VA: 0x1E70580
	|-List<DoubleVector3>.RemoveRange
	|
	|-RVA: 0x29D5D08 Offset: 0x29D5D08 VA: 0x29D5D08
	|-List<MixedSeriesGenericValue>.RemoveRange
	|
	|-RVA: 0x29D8D7C Offset: 0x29D8D7C VA: 0x29D8D7C
	|-List<ChosenLeague.ClubValue>.RemoveRange
	|
	|-RVA: 0x29DBEC4 Offset: 0x29DBEC4 VA: 0x29DBEC4
	|-List<CameraState.CustomBlendable>.RemoveRange
	|
	|-RVA: 0x29DEF38 Offset: 0x29DEF38 VA: 0x29DEF38
	|-List<CinemachineClearShot.Pair>.RemoveRange
	|
	|-RVA: 0x29E1FAC Offset: 0x29E1FAC VA: 0x29E1FAC
	|-List<CinemachineStateDrivenCamera.HashPair>.RemoveRange
	|
	|-RVA: 0x29E5214 Offset: 0x29E5214 VA: 0x29E5214
	|-List<CupTeamsInfo>.RemoveRange
	|
	|-RVA: 0x29E87A4 Offset: 0x29E87A4 VA: 0x29E87A4
	|-List<GifImageDesc>.RemoveRange
	|
	|-RVA: 0x29EB818 Offset: 0x29EB818 VA: 0x29EB818
	|-List<LeagueWeekNumInfo>.RemoveRange
	|
	|-RVA: 0x29EEDAC Offset: 0x29EEDAC VA: 0x29EEDAC
	|-List<JsonPosition>.RemoveRange
	|
	|-RVA: 0x29B89A0 Offset: 0x29B89A0 VA: 0x29B89A0
	|-List<StructMultiKey<object, object>>.RemoveRange
	|
	|-RVA: 0x29BBF34 Offset: 0x29BBF34 VA: 0x29BBF34
	|-List<BIHNode>.RemoveRange
	|
	|-RVA: 0x29BF4E8 Offset: 0x29BF4E8 VA: 0x29BF4E8
	|-List<DFNode>.RemoveRange
	|
	|-RVA: 0x29C255C Offset: 0x29C255C VA: 0x29C255C
	|-List<HalfEdgeMesh.Face>.RemoveRange
	|
	|-RVA: 0x29C5AF0 Offset: 0x29C5AF0 VA: 0x29C5AF0
	|-List<HalfEdgeMesh.HalfEdge>.RemoveRange
	|
	|-RVA: 0x29C9084 Offset: 0x29C9084 VA: 0x29C9084
	|-List<HalfEdgeMesh.Vertex>.RemoveRange
	|
	|-RVA: 0x29CC1CC Offset: 0x29CC1CC VA: 0x29CC1CC
	|-List<StructuralConstraint>.RemoveRange
	|
	|-RVA: 0x29CF584 Offset: 0x29CF584 VA: 0x29CF584
	|-List<PlayerConcernDebug.ClubConcernCount>.RemoveRange
	|
	|-RVA: 0x29D26CC Offset: 0x29D26CC VA: 0x29D26CC
	|-List<SQLiteConnection.IndexedColumn>.RemoveRange
	|
	|-RVA: 0x29F2E68 Offset: 0x29F2E68 VA: 0x29F2E68
	|-List<bool>.RemoveRange
	|
	|-RVA: 0x29F5EFC Offset: 0x29F5EFC VA: 0x29F5EFC
	|-List<byte>.RemoveRange
	|
	|-RVA: 0x29F8F70 Offset: 0x29F8F70 VA: 0x29F8F70
	|-List<char>.RemoveRange
	|
	|-RVA: 0x29FC0B8 Offset: 0x29FC0B8 VA: 0x29FC0B8
	|-List<DictionaryEntry>.RemoveRange
	|
	|-RVA: 0x29FF200 Offset: 0x29FF200 VA: 0x29FF200
	|-List<KeyValuePair<DateTime, object>>.RemoveRange
	|
	|-RVA: 0x2A02348 Offset: 0x2A02348 VA: 0x2A02348
	|-List<KeyValuePair<short, object>>.RemoveRange
	|
	|-RVA: 0x2A053BC Offset: 0x2A053BC VA: 0x2A053BC
	|-List<KeyValuePair<int, byte>>.RemoveRange
	|
	|-RVA: 0x2A08504 Offset: 0x2A08504 VA: 0x2A08504
	|-List<KeyValuePair<int, DateTime>>.RemoveRange
	|
	|-RVA: 0x2A0B578 Offset: 0x2A0B578 VA: 0x2A0B578
	|-List<KeyValuePair<int, short>>.RemoveRange
	|
	|-RVA: 0x2953FA0 Offset: 0x2953FA0 VA: 0x2953FA0
	|-List<KeyValuePair<int, int>>.RemoveRange
	|
	|-RVA: 0x29570E8 Offset: 0x29570E8 VA: 0x29570E8
	|-List<KeyValuePair<int, object>>.RemoveRange
	|
	|-RVA: 0x295A15C Offset: 0x295A15C VA: 0x295A15C
	|-List<KeyValuePair<int, float>>.RemoveRange
	|
	|-RVA: 0x295D2A4 Offset: 0x295D2A4 VA: 0x295D2A4
	|-List<KeyValuePair<object, object>>.RemoveRange
	|
	|-RVA: 0x29603EC Offset: 0x29603EC VA: 0x29603EC
	|-List<KeyValuePair<object, float>>.RemoveRange
	|
	|-RVA: 0x2963460 Offset: 0x2963460 VA: 0x2963460
	|-List<KeyValuePair<float, int>>.RemoveRange
	|
	|-RVA: 0x29664D4 Offset: 0x29664D4 VA: 0x29664D4
	|-List<DateTime>.RemoveRange
	|
	|-RVA: 0x296961C Offset: 0x296961C VA: 0x296961C
	|-List<DateTimeOffset>.RemoveRange
	|
	|-RVA: 0x296C764 Offset: 0x296C764 VA: 0x296C764
	|-List<Decimal>.RemoveRange
	|
	|-RVA: 0x2AAE560 Offset: 0x2AAE560 VA: 0x2AAE560
	|-List<double>.RemoveRange
	|
	|-RVA: 0x2AB16A8 Offset: 0x2AB16A8 VA: 0x2AB16A8
	|-List<ZipGenericExtraField>.RemoveRange
	|
	|-RVA: 0x2AB471C Offset: 0x2AB471C VA: 0x2AB471C
	|-List<short>.RemoveRange
	|
	|-RVA: 0x2AB7790 Offset: 0x2AB7790 VA: 0x2AB7790
	|-List<int>.RemoveRange
	|
	|-RVA: 0x2ABA804 Offset: 0x2ABA804 VA: 0x2ABA804
	|-List<Int32Enum>.RemoveRange
	|-List<RegexOptions>.RemoveRange
	|
	|-RVA: 0x2ABD878 Offset: 0x2ABD878 VA: 0x2ABD878
	|-List<long>.RemoveRange
	|
	|-RVA: 0x2AC08EC Offset: 0x2AC08EC VA: 0x2AC08EC
	|-List<IntPtr>.RemoveRange
	|
	|-RVA: 0x2AC3A34 Offset: 0x2AC3A34 VA: 0x2AC3A34
	|-List<InterpretedFrameInfo>.RemoveRange
	|
	|-RVA: 0x2A4EF9C Offset: 0x2A4EF9C VA: 0x2A4EF9C
	|-List<sbyte>.RemoveRange
	|
	|-RVA: 0x2A5203C Offset: 0x2A5203C VA: 0x2A5203C
	|-List<float>.RemoveRange
	|
	|-RVA: 0x2A550B0 Offset: 0x2A550B0 VA: 0x2A550B0
	|-List<TimeSpan>.RemoveRange
	|
	|-RVA: 0x2A58124 Offset: 0x2A58124 VA: 0x2A58124
	|-List<ushort>.RemoveRange
	|
	|-RVA: 0x2A5B198 Offset: 0x2A5B198 VA: 0x2A5B198
	|-List<uint>.RemoveRange
	|
	|-RVA: 0x2A5E20C Offset: 0x2A5E20C VA: 0x2A5E20C
	|-List<ulong>.RemoveRange
	|
	|-RVA: 0x2A61354 Offset: 0x2A61354 VA: 0x2A61354
	|-List<ValueTuple<int, object>>.RemoveRange
	|
	|-RVA: 0x2A648E8 Offset: 0x2A648E8 VA: 0x2A648E8
	|-List<ValueTuple<object, ValueTuple<object, int>>>.RemoveRange
	|
	|-RVA: 0x2A67A30 Offset: 0x2A67A30 VA: 0x2A67A30
	|-List<RangePositionInfo>.RemoveRange
	|
	|-RVA: 0x28C5418 Offset: 0x28C5418 VA: 0x28C5418
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.RemoveRange
	|
	|-RVA: 0x28C89CC Offset: 0x28C89CC VA: 0x28C89CC
	|-List<TexturePacker.SpriteData>.RemoveRange
	|
	|-RVA: 0x28CC040 Offset: 0x28CC040 VA: 0x28CC040
	|-List<Settings.NotificationProfile>.RemoveRange
	|
	|-RVA: 0x28CF0B4 Offset: 0x28CF0B4 VA: 0x28CF0B4
	|-List<AnimatorClipInfo>.RemoveRange
	|
	|-RVA: 0x28D21FC Offset: 0x28D21FC VA: 0x28D21FC
	|-List<BeforeRenderHelper.OrderBlock>.RemoveRange
	|
	|-RVA: 0x28D5280 Offset: 0x28D5280 VA: 0x28D5280
	|-List<Color32>.RemoveRange
	|
	|-RVA: 0x28D84AC Offset: 0x28D84AC VA: 0x28D84AC
	|-List<Color>.RemoveRange
	|
	|-RVA: 0x28DBAE8 Offset: 0x28DBAE8 VA: 0x28DBAE8
	|-List<RaycastResult>.RemoveRange
	|
	|-RVA: 0x28DED74 Offset: 0x28DED74 VA: 0x28DED74
	|-List<RenderGraphMutableResource>.RemoveRange
	|
	|-RVA: 0x2937058 Offset: 0x2937058 VA: 0x2937058
	|-List<RenderGraphResource>.RemoveRange
	|
	|-RVA: 0x293A5EC Offset: 0x293A5EC VA: 0x293A5EC
	|-List<ContourVertex>.RemoveRange
	|
	|-RVA: 0x293DB80 Offset: 0x293DB80 VA: 0x293DB80
	|-List<ShadowUtility.Edge>.RemoveRange
	|
	|-RVA: 0x2940CB8 Offset: 0x2940CB8 VA: 0x2940CB8
	|-List<GradientAlphaKey>.RemoveRange
	|
	|-RVA: 0x294424C Offset: 0x294424C VA: 0x294424C
	|-List<GradientColorKey>.RemoveRange
	|
	|-RVA: 0x2947800 Offset: 0x2947800 VA: 0x2947800
	|-List<Matrix4x4>.RemoveRange
	|
	|-RVA: 0x294A948 Offset: 0x294A948 VA: 0x294A948
	|-List<Playable>.RemoveRange
	|
	|-RVA: 0x294DD00 Offset: 0x294DD00 VA: 0x294DD00
	|-List<PlayableBinding>.RemoveRange
	|
	|-RVA: 0x2950F2C Offset: 0x2950F2C VA: 0x2950F2C
	|-List<Quaternion>.RemoveRange
	|
	|-RVA: 0x297ACE8 Offset: 0x297ACE8 VA: 0x297ACE8
	|-List<RaycastHit2D>.RemoveRange
	|
	|-RVA: 0x297DD6C Offset: 0x297DD6C VA: 0x297DD6C
	|-List<ShaderTagId>.RemoveRange
	|
	|-RVA: 0x2980EB4 Offset: 0x2980EB4 VA: 0x2980EB4
	|-List<GlyphRect>.RemoveRange
	|
	|-RVA: 0x2984490 Offset: 0x2984490 VA: 0x2984490
	|-List<AnimationOutputWeightProcessor.WeightInfo>.RemoveRange
	|
	|-RVA: 0x2987A24 Offset: 0x2987A24 VA: 0x2987A24
	|-List<IntervalTreeNode>.RemoveRange
	|
	|-RVA: 0x298AFB8 Offset: 0x298AFB8 VA: 0x298AFB8
	|-List<IntervalTree.Entry<object>>.RemoveRange
	|
	|-RVA: 0x298E54C Offset: 0x298E54C VA: 0x298E54C
	|-List<TimeNotificationBehaviour.NotificationEntry>.RemoveRange
	|
	|-RVA: 0x29917A4 Offset: 0x29917A4 VA: 0x29917A4
	|-List<UICharInfo>.RemoveRange
	|
	|-RVA: 0x29948EC Offset: 0x29948EC VA: 0x29948EC
	|-List<UILineInfo>.RemoveRange
	|
	|-RVA: 0x26349B8 Offset: 0x26349B8 VA: 0x26349B8
	|-List<UIVertex>.RemoveRange
	|
	|-RVA: 0x2637F4C Offset: 0x2637F4C VA: 0x2637F4C
	|-List<UnitySynchronizationContext.WorkRequest>.RemoveRange
	|
	|-RVA: 0x263B084 Offset: 0x263B084 VA: 0x263B084
	|-List<Vector2>.RemoveRange
	|
	|-RVA: 0x263E2DC Offset: 0x263E2DC VA: 0x263E2DC
	|-List<Vector3>.RemoveRange
	|
	|-RVA: 0x2641508 Offset: 0x2641508 VA: 0x2641508
	|-List<Vector4>.RemoveRange
	|
	|-RVA: 0x2644A9C Offset: 0x2644A9C VA: 0x2644A9C
	|-List<paragraph>.RemoveRange
	*/

	// RVA: -1 Offset: -1
	public void Reverse() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E63BB4 Offset: 0x1E63BB4 VA: 0x1E63BB4
	|-List<BidStackData>.Reverse
	|
	|-RVA: 0x1E66CFC Offset: 0x1E66CFC VA: 0x1E66CFC
	|-List<ButtonInfo>.Reverse
	|
	|-RVA: 0x1E6A28C Offset: 0x1E6A28C VA: 0x1E6A28C
	|-List<CandleChartData.CandleValue>.Reverse
	|
	|-RVA: 0x1E6D3C8 Offset: 0x1E6D3C8 VA: 0x1E6D3C8
	|-List<DoubleVector2>.Reverse
	|
	|-RVA: 0x1E7064C Offset: 0x1E7064C VA: 0x1E7064C
	|-List<DoubleVector3>.Reverse
	|
	|-RVA: 0x29D5DD4 Offset: 0x29D5DD4 VA: 0x29D5DD4
	|-List<MixedSeriesGenericValue>.Reverse
	|
	|-RVA: 0x29D8E48 Offset: 0x29D8E48 VA: 0x29D8E48
	|-List<ChosenLeague.ClubValue>.Reverse
	|
	|-RVA: 0x29DBF90 Offset: 0x29DBF90 VA: 0x29DBF90
	|-List<CameraState.CustomBlendable>.Reverse
	|
	|-RVA: 0x29DF004 Offset: 0x29DF004 VA: 0x29DF004
	|-List<CinemachineClearShot.Pair>.Reverse
	|
	|-RVA: 0x29E2078 Offset: 0x29E2078 VA: 0x29E2078
	|-List<CinemachineStateDrivenCamera.HashPair>.Reverse
	|
	|-RVA: 0x29E52E0 Offset: 0x29E52E0 VA: 0x29E52E0
	|-List<CupTeamsInfo>.Reverse
	|
	|-RVA: 0x2AC6AF0 Offset: 0x2AC6AF0 VA: 0x2AC6AF0
	|-List<Fixture>.Reverse
	|-List<IXmlNode>.Reverse
	|-List<object>.Reverse
	|-List<MethodInfo>.Reverse
	|-List<string>.Reverse
	|-List<Type>.Reverse
	|
	|-RVA: 0x29E8870 Offset: 0x29E8870 VA: 0x29E8870
	|-List<GifImageDesc>.Reverse
	|
	|-RVA: 0x29EB8E4 Offset: 0x29EB8E4 VA: 0x29EB8E4
	|-List<LeagueWeekNumInfo>.Reverse
	|
	|-RVA: 0x29EEE78 Offset: 0x29EEE78 VA: 0x29EEE78
	|-List<JsonPosition>.Reverse
	|
	|-RVA: 0x29B8A6C Offset: 0x29B8A6C VA: 0x29B8A6C
	|-List<StructMultiKey<object, object>>.Reverse
	|
	|-RVA: 0x29BC000 Offset: 0x29BC000 VA: 0x29BC000
	|-List<BIHNode>.Reverse
	|
	|-RVA: 0x29BF5B4 Offset: 0x29BF5B4 VA: 0x29BF5B4
	|-List<DFNode>.Reverse
	|
	|-RVA: 0x29C2628 Offset: 0x29C2628 VA: 0x29C2628
	|-List<HalfEdgeMesh.Face>.Reverse
	|
	|-RVA: 0x29C5BBC Offset: 0x29C5BBC VA: 0x29C5BBC
	|-List<HalfEdgeMesh.HalfEdge>.Reverse
	|
	|-RVA: 0x29C9150 Offset: 0x29C9150 VA: 0x29C9150
	|-List<HalfEdgeMesh.Vertex>.Reverse
	|
	|-RVA: 0x29CC298 Offset: 0x29CC298 VA: 0x29CC298
	|-List<StructuralConstraint>.Reverse
	|
	|-RVA: 0x29CF650 Offset: 0x29CF650 VA: 0x29CF650
	|-List<PlayerConcernDebug.ClubConcernCount>.Reverse
	|
	|-RVA: 0x29D2798 Offset: 0x29D2798 VA: 0x29D2798
	|-List<SQLiteConnection.IndexedColumn>.Reverse
	|
	|-RVA: 0x29F2F34 Offset: 0x29F2F34 VA: 0x29F2F34
	|-List<bool>.Reverse
	|
	|-RVA: 0x29F5FC8 Offset: 0x29F5FC8 VA: 0x29F5FC8
	|-List<byte>.Reverse
	|
	|-RVA: 0x29F903C Offset: 0x29F903C VA: 0x29F903C
	|-List<char>.Reverse
	|
	|-RVA: 0x29FC184 Offset: 0x29FC184 VA: 0x29FC184
	|-List<DictionaryEntry>.Reverse
	|
	|-RVA: 0x29FF2CC Offset: 0x29FF2CC VA: 0x29FF2CC
	|-List<KeyValuePair<DateTime, object>>.Reverse
	|
	|-RVA: 0x2A02414 Offset: 0x2A02414 VA: 0x2A02414
	|-List<KeyValuePair<short, object>>.Reverse
	|
	|-RVA: 0x2A05488 Offset: 0x2A05488 VA: 0x2A05488
	|-List<KeyValuePair<int, byte>>.Reverse
	|
	|-RVA: 0x2A085D0 Offset: 0x2A085D0 VA: 0x2A085D0
	|-List<KeyValuePair<int, DateTime>>.Reverse
	|
	|-RVA: 0x2A0B644 Offset: 0x2A0B644 VA: 0x2A0B644
	|-List<KeyValuePair<int, short>>.Reverse
	|
	|-RVA: 0x295406C Offset: 0x295406C VA: 0x295406C
	|-List<KeyValuePair<int, int>>.Reverse
	|
	|-RVA: 0x29571B4 Offset: 0x29571B4 VA: 0x29571B4
	|-List<KeyValuePair<int, object>>.Reverse
	|
	|-RVA: 0x295A228 Offset: 0x295A228 VA: 0x295A228
	|-List<KeyValuePair<int, float>>.Reverse
	|
	|-RVA: 0x295D370 Offset: 0x295D370 VA: 0x295D370
	|-List<KeyValuePair<object, object>>.Reverse
	|
	|-RVA: 0x29604B8 Offset: 0x29604B8 VA: 0x29604B8
	|-List<KeyValuePair<object, float>>.Reverse
	|
	|-RVA: 0x296352C Offset: 0x296352C VA: 0x296352C
	|-List<KeyValuePair<float, int>>.Reverse
	|
	|-RVA: 0x29665A0 Offset: 0x29665A0 VA: 0x29665A0
	|-List<DateTime>.Reverse
	|
	|-RVA: 0x29696E8 Offset: 0x29696E8 VA: 0x29696E8
	|-List<DateTimeOffset>.Reverse
	|
	|-RVA: 0x296C830 Offset: 0x296C830 VA: 0x296C830
	|-List<Decimal>.Reverse
	|
	|-RVA: 0x2AAE62C Offset: 0x2AAE62C VA: 0x2AAE62C
	|-List<double>.Reverse
	|
	|-RVA: 0x2AB1774 Offset: 0x2AB1774 VA: 0x2AB1774
	|-List<ZipGenericExtraField>.Reverse
	|
	|-RVA: 0x2AB47E8 Offset: 0x2AB47E8 VA: 0x2AB47E8
	|-List<short>.Reverse
	|
	|-RVA: 0x2AB785C Offset: 0x2AB785C VA: 0x2AB785C
	|-List<int>.Reverse
	|
	|-RVA: 0x2ABA8D0 Offset: 0x2ABA8D0 VA: 0x2ABA8D0
	|-List<Int32Enum>.Reverse
	|
	|-RVA: 0x2ABD944 Offset: 0x2ABD944 VA: 0x2ABD944
	|-List<long>.Reverse
	|
	|-RVA: 0x2AC09B8 Offset: 0x2AC09B8 VA: 0x2AC09B8
	|-List<IntPtr>.Reverse
	|
	|-RVA: 0x2AC3B00 Offset: 0x2AC3B00 VA: 0x2AC3B00
	|-List<InterpretedFrameInfo>.Reverse
	|
	|-RVA: 0x2A4F068 Offset: 0x2A4F068 VA: 0x2A4F068
	|-List<sbyte>.Reverse
	|
	|-RVA: 0x2A52108 Offset: 0x2A52108 VA: 0x2A52108
	|-List<float>.Reverse
	|
	|-RVA: 0x2A5517C Offset: 0x2A5517C VA: 0x2A5517C
	|-List<TimeSpan>.Reverse
	|
	|-RVA: 0x2A581F0 Offset: 0x2A581F0 VA: 0x2A581F0
	|-List<ushort>.Reverse
	|
	|-RVA: 0x2A5B264 Offset: 0x2A5B264 VA: 0x2A5B264
	|-List<uint>.Reverse
	|
	|-RVA: 0x2A5E2D8 Offset: 0x2A5E2D8 VA: 0x2A5E2D8
	|-List<ulong>.Reverse
	|
	|-RVA: 0x2A61420 Offset: 0x2A61420 VA: 0x2A61420
	|-List<ValueTuple<int, object>>.Reverse
	|
	|-RVA: 0x2A649B4 Offset: 0x2A649B4 VA: 0x2A649B4
	|-List<ValueTuple<object, ValueTuple<object, int>>>.Reverse
	|
	|-RVA: 0x2A67AFC Offset: 0x2A67AFC VA: 0x2A67AFC
	|-List<RangePositionInfo>.Reverse
	|
	|-RVA: 0x28C54E4 Offset: 0x28C54E4 VA: 0x28C54E4
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.Reverse
	|
	|-RVA: 0x28C8A98 Offset: 0x28C8A98 VA: 0x28C8A98
	|-List<TexturePacker.SpriteData>.Reverse
	|
	|-RVA: 0x28CC10C Offset: 0x28CC10C VA: 0x28CC10C
	|-List<Settings.NotificationProfile>.Reverse
	|
	|-RVA: 0x28CF180 Offset: 0x28CF180 VA: 0x28CF180
	|-List<AnimatorClipInfo>.Reverse
	|
	|-RVA: 0x28D22C8 Offset: 0x28D22C8 VA: 0x28D22C8
	|-List<BeforeRenderHelper.OrderBlock>.Reverse
	|
	|-RVA: 0x28D534C Offset: 0x28D534C VA: 0x28D534C
	|-List<Color32>.Reverse
	|
	|-RVA: 0x28D8578 Offset: 0x28D8578 VA: 0x28D8578
	|-List<Color>.Reverse
	|
	|-RVA: 0x28DBBB4 Offset: 0x28DBBB4 VA: 0x28DBBB4
	|-List<RaycastResult>.Reverse
	|
	|-RVA: 0x28DEE40 Offset: 0x28DEE40 VA: 0x28DEE40
	|-List<RenderGraphMutableResource>.Reverse
	|
	|-RVA: 0x2937124 Offset: 0x2937124 VA: 0x2937124
	|-List<RenderGraphResource>.Reverse
	|
	|-RVA: 0x293A6B8 Offset: 0x293A6B8 VA: 0x293A6B8
	|-List<ContourVertex>.Reverse
	|
	|-RVA: 0x293DC4C Offset: 0x293DC4C VA: 0x293DC4C
	|-List<ShadowUtility.Edge>.Reverse
	|
	|-RVA: 0x2940D84 Offset: 0x2940D84 VA: 0x2940D84
	|-List<GradientAlphaKey>.Reverse
	|
	|-RVA: 0x2944318 Offset: 0x2944318 VA: 0x2944318
	|-List<GradientColorKey>.Reverse
	|
	|-RVA: 0x29478CC Offset: 0x29478CC VA: 0x29478CC
	|-List<Matrix4x4>.Reverse
	|
	|-RVA: 0x294AA14 Offset: 0x294AA14 VA: 0x294AA14
	|-List<Playable>.Reverse
	|
	|-RVA: 0x294DDCC Offset: 0x294DDCC VA: 0x294DDCC
	|-List<PlayableBinding>.Reverse
	|
	|-RVA: 0x2950FF8 Offset: 0x2950FF8 VA: 0x2950FF8
	|-List<Quaternion>.Reverse
	|
	|-RVA: 0x297ADB4 Offset: 0x297ADB4 VA: 0x297ADB4
	|-List<RaycastHit2D>.Reverse
	|
	|-RVA: 0x297DE38 Offset: 0x297DE38 VA: 0x297DE38
	|-List<ShaderTagId>.Reverse
	|
	|-RVA: 0x2980F80 Offset: 0x2980F80 VA: 0x2980F80
	|-List<GlyphRect>.Reverse
	|
	|-RVA: 0x298455C Offset: 0x298455C VA: 0x298455C
	|-List<AnimationOutputWeightProcessor.WeightInfo>.Reverse
	|
	|-RVA: 0x2987AF0 Offset: 0x2987AF0 VA: 0x2987AF0
	|-List<IntervalTreeNode>.Reverse
	|
	|-RVA: 0x298B084 Offset: 0x298B084 VA: 0x298B084
	|-List<IntervalTree.Entry<object>>.Reverse
	|
	|-RVA: 0x298E618 Offset: 0x298E618 VA: 0x298E618
	|-List<TimeNotificationBehaviour.NotificationEntry>.Reverse
	|
	|-RVA: 0x2991870 Offset: 0x2991870 VA: 0x2991870
	|-List<UICharInfo>.Reverse
	|
	|-RVA: 0x29949B8 Offset: 0x29949B8 VA: 0x29949B8
	|-List<UILineInfo>.Reverse
	|
	|-RVA: 0x2634A84 Offset: 0x2634A84 VA: 0x2634A84
	|-List<UIVertex>.Reverse
	|
	|-RVA: 0x2638018 Offset: 0x2638018 VA: 0x2638018
	|-List<UnitySynchronizationContext.WorkRequest>.Reverse
	|
	|-RVA: 0x263B150 Offset: 0x263B150 VA: 0x263B150
	|-List<Vector2>.Reverse
	|
	|-RVA: 0x263E3A8 Offset: 0x263E3A8 VA: 0x263E3A8
	|-List<Vector3>.Reverse
	|
	|-RVA: 0x26415D4 Offset: 0x26415D4 VA: 0x26415D4
	|-List<Vector4>.Reverse
	|
	|-RVA: 0x2644B68 Offset: 0x2644B68 VA: 0x2644B68
	|-List<paragraph>.Reverse
	*/

	// RVA: -1 Offset: -1
	public void Reverse(int index, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E63C0C Offset: 0x1E63C0C VA: 0x1E63C0C
	|-List<BidStackData>.Reverse
	|
	|-RVA: 0x1E66D54 Offset: 0x1E66D54 VA: 0x1E66D54
	|-List<ButtonInfo>.Reverse
	|
	|-RVA: 0x1E6A2E4 Offset: 0x1E6A2E4 VA: 0x1E6A2E4
	|-List<CandleChartData.CandleValue>.Reverse
	|
	|-RVA: 0x1E6D420 Offset: 0x1E6D420 VA: 0x1E6D420
	|-List<DoubleVector2>.Reverse
	|
	|-RVA: 0x1E706A4 Offset: 0x1E706A4 VA: 0x1E706A4
	|-List<DoubleVector3>.Reverse
	|
	|-RVA: 0x29D5E2C Offset: 0x29D5E2C VA: 0x29D5E2C
	|-List<MixedSeriesGenericValue>.Reverse
	|
	|-RVA: 0x29D8EA0 Offset: 0x29D8EA0 VA: 0x29D8EA0
	|-List<ChosenLeague.ClubValue>.Reverse
	|
	|-RVA: 0x29DBFE8 Offset: 0x29DBFE8 VA: 0x29DBFE8
	|-List<CameraState.CustomBlendable>.Reverse
	|
	|-RVA: 0x29DF05C Offset: 0x29DF05C VA: 0x29DF05C
	|-List<CinemachineClearShot.Pair>.Reverse
	|
	|-RVA: 0x29E20D0 Offset: 0x29E20D0 VA: 0x29E20D0
	|-List<CinemachineStateDrivenCamera.HashPair>.Reverse
	|
	|-RVA: 0x29E5338 Offset: 0x29E5338 VA: 0x29E5338
	|-List<CupTeamsInfo>.Reverse
	|
	|-RVA: 0x29E88C8 Offset: 0x29E88C8 VA: 0x29E88C8
	|-List<GifImageDesc>.Reverse
	|
	|-RVA: 0x29EB93C Offset: 0x29EB93C VA: 0x29EB93C
	|-List<LeagueWeekNumInfo>.Reverse
	|
	|-RVA: 0x29EEED0 Offset: 0x29EEED0 VA: 0x29EEED0
	|-List<JsonPosition>.Reverse
	|
	|-RVA: 0x29B8AC4 Offset: 0x29B8AC4 VA: 0x29B8AC4
	|-List<StructMultiKey<object, object>>.Reverse
	|
	|-RVA: 0x29BC058 Offset: 0x29BC058 VA: 0x29BC058
	|-List<BIHNode>.Reverse
	|
	|-RVA: 0x29BF60C Offset: 0x29BF60C VA: 0x29BF60C
	|-List<DFNode>.Reverse
	|
	|-RVA: 0x29C2680 Offset: 0x29C2680 VA: 0x29C2680
	|-List<HalfEdgeMesh.Face>.Reverse
	|
	|-RVA: 0x29C5C14 Offset: 0x29C5C14 VA: 0x29C5C14
	|-List<HalfEdgeMesh.HalfEdge>.Reverse
	|
	|-RVA: 0x29C91A8 Offset: 0x29C91A8 VA: 0x29C91A8
	|-List<HalfEdgeMesh.Vertex>.Reverse
	|
	|-RVA: 0x29CC2F0 Offset: 0x29CC2F0 VA: 0x29CC2F0
	|-List<StructuralConstraint>.Reverse
	|
	|-RVA: 0x29CF6A8 Offset: 0x29CF6A8 VA: 0x29CF6A8
	|-List<PlayerConcernDebug.ClubConcernCount>.Reverse
	|
	|-RVA: 0x29D27F0 Offset: 0x29D27F0 VA: 0x29D27F0
	|-List<SQLiteConnection.IndexedColumn>.Reverse
	|
	|-RVA: 0x29F2F8C Offset: 0x29F2F8C VA: 0x29F2F8C
	|-List<bool>.Reverse
	|
	|-RVA: 0x29F6020 Offset: 0x29F6020 VA: 0x29F6020
	|-List<byte>.Reverse
	|
	|-RVA: 0x29F9094 Offset: 0x29F9094 VA: 0x29F9094
	|-List<char>.Reverse
	|
	|-RVA: 0x29FC1DC Offset: 0x29FC1DC VA: 0x29FC1DC
	|-List<DictionaryEntry>.Reverse
	|
	|-RVA: 0x29FF324 Offset: 0x29FF324 VA: 0x29FF324
	|-List<KeyValuePair<DateTime, object>>.Reverse
	|
	|-RVA: 0x2A0246C Offset: 0x2A0246C VA: 0x2A0246C
	|-List<KeyValuePair<short, object>>.Reverse
	|
	|-RVA: 0x2A054E0 Offset: 0x2A054E0 VA: 0x2A054E0
	|-List<KeyValuePair<int, byte>>.Reverse
	|
	|-RVA: 0x2A08628 Offset: 0x2A08628 VA: 0x2A08628
	|-List<KeyValuePair<int, DateTime>>.Reverse
	|
	|-RVA: 0x2A0B69C Offset: 0x2A0B69C VA: 0x2A0B69C
	|-List<KeyValuePair<int, short>>.Reverse
	|
	|-RVA: 0x29540C4 Offset: 0x29540C4 VA: 0x29540C4
	|-List<KeyValuePair<int, int>>.Reverse
	|
	|-RVA: 0x295720C Offset: 0x295720C VA: 0x295720C
	|-List<KeyValuePair<int, object>>.Reverse
	|
	|-RVA: 0x295A280 Offset: 0x295A280 VA: 0x295A280
	|-List<KeyValuePair<int, float>>.Reverse
	|
	|-RVA: 0x295D3C8 Offset: 0x295D3C8 VA: 0x295D3C8
	|-List<KeyValuePair<object, object>>.Reverse
	|
	|-RVA: 0x2960510 Offset: 0x2960510 VA: 0x2960510
	|-List<KeyValuePair<object, float>>.Reverse
	|
	|-RVA: 0x2963584 Offset: 0x2963584 VA: 0x2963584
	|-List<KeyValuePair<float, int>>.Reverse
	|
	|-RVA: 0x29665F8 Offset: 0x29665F8 VA: 0x29665F8
	|-List<DateTime>.Reverse
	|
	|-RVA: 0x2969740 Offset: 0x2969740 VA: 0x2969740
	|-List<DateTimeOffset>.Reverse
	|
	|-RVA: 0x296C888 Offset: 0x296C888 VA: 0x296C888
	|-List<Decimal>.Reverse
	|
	|-RVA: 0x2AAE684 Offset: 0x2AAE684 VA: 0x2AAE684
	|-List<double>.Reverse
	|
	|-RVA: 0x2AB17CC Offset: 0x2AB17CC VA: 0x2AB17CC
	|-List<ZipGenericExtraField>.Reverse
	|
	|-RVA: 0x2AB4840 Offset: 0x2AB4840 VA: 0x2AB4840
	|-List<short>.Reverse
	|
	|-RVA: 0x2AB78B4 Offset: 0x2AB78B4 VA: 0x2AB78B4
	|-List<int>.Reverse
	|
	|-RVA: 0x2ABA928 Offset: 0x2ABA928 VA: 0x2ABA928
	|-List<Int32Enum>.Reverse
	|
	|-RVA: 0x2ABD99C Offset: 0x2ABD99C VA: 0x2ABD99C
	|-List<long>.Reverse
	|
	|-RVA: 0x2AC0A10 Offset: 0x2AC0A10 VA: 0x2AC0A10
	|-List<IntPtr>.Reverse
	|
	|-RVA: 0x2AC3B58 Offset: 0x2AC3B58 VA: 0x2AC3B58
	|-List<InterpretedFrameInfo>.Reverse
	|
	|-RVA: 0x2AC6B48 Offset: 0x2AC6B48 VA: 0x2AC6B48
	|-List<object>.Reverse
	|-List<RegexNode>.Reverse
	|
	|-RVA: 0x2A4F0C0 Offset: 0x2A4F0C0 VA: 0x2A4F0C0
	|-List<sbyte>.Reverse
	|
	|-RVA: 0x2A52160 Offset: 0x2A52160 VA: 0x2A52160
	|-List<float>.Reverse
	|
	|-RVA: 0x2A551D4 Offset: 0x2A551D4 VA: 0x2A551D4
	|-List<TimeSpan>.Reverse
	|
	|-RVA: 0x2A58248 Offset: 0x2A58248 VA: 0x2A58248
	|-List<ushort>.Reverse
	|
	|-RVA: 0x2A5B2BC Offset: 0x2A5B2BC VA: 0x2A5B2BC
	|-List<uint>.Reverse
	|
	|-RVA: 0x2A5E330 Offset: 0x2A5E330 VA: 0x2A5E330
	|-List<ulong>.Reverse
	|
	|-RVA: 0x2A61478 Offset: 0x2A61478 VA: 0x2A61478
	|-List<ValueTuple<int, object>>.Reverse
	|
	|-RVA: 0x2A64A0C Offset: 0x2A64A0C VA: 0x2A64A0C
	|-List<ValueTuple<object, ValueTuple<object, int>>>.Reverse
	|
	|-RVA: 0x2A67B54 Offset: 0x2A67B54 VA: 0x2A67B54
	|-List<RangePositionInfo>.Reverse
	|
	|-RVA: 0x28C553C Offset: 0x28C553C VA: 0x28C553C
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.Reverse
	|
	|-RVA: 0x28C8AF0 Offset: 0x28C8AF0 VA: 0x28C8AF0
	|-List<TexturePacker.SpriteData>.Reverse
	|
	|-RVA: 0x28CC164 Offset: 0x28CC164 VA: 0x28CC164
	|-List<Settings.NotificationProfile>.Reverse
	|
	|-RVA: 0x28CF1D8 Offset: 0x28CF1D8 VA: 0x28CF1D8
	|-List<AnimatorClipInfo>.Reverse
	|
	|-RVA: 0x28D2320 Offset: 0x28D2320 VA: 0x28D2320
	|-List<BeforeRenderHelper.OrderBlock>.Reverse
	|
	|-RVA: 0x28D53A4 Offset: 0x28D53A4 VA: 0x28D53A4
	|-List<Color32>.Reverse
	|
	|-RVA: 0x28D85D0 Offset: 0x28D85D0 VA: 0x28D85D0
	|-List<Color>.Reverse
	|
	|-RVA: 0x28DBC0C Offset: 0x28DBC0C VA: 0x28DBC0C
	|-List<RaycastResult>.Reverse
	|
	|-RVA: 0x28DEE98 Offset: 0x28DEE98 VA: 0x28DEE98
	|-List<RenderGraphMutableResource>.Reverse
	|
	|-RVA: 0x293717C Offset: 0x293717C VA: 0x293717C
	|-List<RenderGraphResource>.Reverse
	|
	|-RVA: 0x293A710 Offset: 0x293A710 VA: 0x293A710
	|-List<ContourVertex>.Reverse
	|
	|-RVA: 0x293DCA4 Offset: 0x293DCA4 VA: 0x293DCA4
	|-List<ShadowUtility.Edge>.Reverse
	|
	|-RVA: 0x2940DDC Offset: 0x2940DDC VA: 0x2940DDC
	|-List<GradientAlphaKey>.Reverse
	|
	|-RVA: 0x2944370 Offset: 0x2944370 VA: 0x2944370
	|-List<GradientColorKey>.Reverse
	|
	|-RVA: 0x2947924 Offset: 0x2947924 VA: 0x2947924
	|-List<Matrix4x4>.Reverse
	|
	|-RVA: 0x294AA6C Offset: 0x294AA6C VA: 0x294AA6C
	|-List<Playable>.Reverse
	|
	|-RVA: 0x294DE24 Offset: 0x294DE24 VA: 0x294DE24
	|-List<PlayableBinding>.Reverse
	|
	|-RVA: 0x2951050 Offset: 0x2951050 VA: 0x2951050
	|-List<Quaternion>.Reverse
	|
	|-RVA: 0x297AE0C Offset: 0x297AE0C VA: 0x297AE0C
	|-List<RaycastHit2D>.Reverse
	|
	|-RVA: 0x297DE90 Offset: 0x297DE90 VA: 0x297DE90
	|-List<ShaderTagId>.Reverse
	|
	|-RVA: 0x2980FD8 Offset: 0x2980FD8 VA: 0x2980FD8
	|-List<GlyphRect>.Reverse
	|
	|-RVA: 0x29845B4 Offset: 0x29845B4 VA: 0x29845B4
	|-List<AnimationOutputWeightProcessor.WeightInfo>.Reverse
	|
	|-RVA: 0x2987B48 Offset: 0x2987B48 VA: 0x2987B48
	|-List<IntervalTreeNode>.Reverse
	|
	|-RVA: 0x298B0DC Offset: 0x298B0DC VA: 0x298B0DC
	|-List<IntervalTree.Entry<object>>.Reverse
	|
	|-RVA: 0x298E670 Offset: 0x298E670 VA: 0x298E670
	|-List<TimeNotificationBehaviour.NotificationEntry>.Reverse
	|
	|-RVA: 0x29918C8 Offset: 0x29918C8 VA: 0x29918C8
	|-List<UICharInfo>.Reverse
	|
	|-RVA: 0x2994A10 Offset: 0x2994A10 VA: 0x2994A10
	|-List<UILineInfo>.Reverse
	|
	|-RVA: 0x2634ADC Offset: 0x2634ADC VA: 0x2634ADC
	|-List<UIVertex>.Reverse
	|
	|-RVA: 0x2638070 Offset: 0x2638070 VA: 0x2638070
	|-List<UnitySynchronizationContext.WorkRequest>.Reverse
	|
	|-RVA: 0x263B1A8 Offset: 0x263B1A8 VA: 0x263B1A8
	|-List<Vector2>.Reverse
	|
	|-RVA: 0x263E400 Offset: 0x263E400 VA: 0x263E400
	|-List<Vector3>.Reverse
	|
	|-RVA: 0x264162C Offset: 0x264162C VA: 0x264162C
	|-List<Vector4>.Reverse
	|
	|-RVA: 0x2644BC0 Offset: 0x2644BC0 VA: 0x2644BC0
	|-List<paragraph>.Reverse
	*/

	// RVA: -1 Offset: -1
	public void Sort() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E63CB4 Offset: 0x1E63CB4 VA: 0x1E63CB4
	|-List<BidStackData>.Sort
	|
	|-RVA: 0x1E66DFC Offset: 0x1E66DFC VA: 0x1E66DFC
	|-List<ButtonInfo>.Sort
	|
	|-RVA: 0x1E6A38C Offset: 0x1E6A38C VA: 0x1E6A38C
	|-List<CandleChartData.CandleValue>.Sort
	|
	|-RVA: 0x1E6D4C8 Offset: 0x1E6D4C8 VA: 0x1E6D4C8
	|-List<DoubleVector2>.Sort
	|
	|-RVA: 0x1E7074C Offset: 0x1E7074C VA: 0x1E7074C
	|-List<DoubleVector3>.Sort
	|
	|-RVA: 0x29D5ED4 Offset: 0x29D5ED4 VA: 0x29D5ED4
	|-List<MixedSeriesGenericValue>.Sort
	|
	|-RVA: 0x29D8F48 Offset: 0x29D8F48 VA: 0x29D8F48
	|-List<ChosenLeague.ClubValue>.Sort
	|
	|-RVA: 0x29DC090 Offset: 0x29DC090 VA: 0x29DC090
	|-List<CameraState.CustomBlendable>.Sort
	|
	|-RVA: 0x29DF104 Offset: 0x29DF104 VA: 0x29DF104
	|-List<CinemachineClearShot.Pair>.Sort
	|
	|-RVA: 0x29E2178 Offset: 0x29E2178 VA: 0x29E2178
	|-List<CinemachineStateDrivenCamera.HashPair>.Sort
	|
	|-RVA: 0x29E53E0 Offset: 0x29E53E0 VA: 0x29E53E0
	|-List<CupTeamsInfo>.Sort
	|
	|-RVA: 0x29E8970 Offset: 0x29E8970 VA: 0x29E8970
	|-List<GifImageDesc>.Sort
	|
	|-RVA: 0x2AC6BF0 Offset: 0x2AC6BF0 VA: 0x2AC6BF0
	|-List<Participant>.Sort
	|-List<object>.Sort
	|-List<string>.Sort
	|-List<DebugUI.Panel>.Sort
	|
	|-RVA: 0x29EB9E4 Offset: 0x29EB9E4 VA: 0x29EB9E4
	|-List<LeagueWeekNumInfo>.Sort
	|
	|-RVA: 0x29EEF78 Offset: 0x29EEF78 VA: 0x29EEF78
	|-List<JsonPosition>.Sort
	|
	|-RVA: 0x29B8B6C Offset: 0x29B8B6C VA: 0x29B8B6C
	|-List<StructMultiKey<object, object>>.Sort
	|
	|-RVA: 0x29BC100 Offset: 0x29BC100 VA: 0x29BC100
	|-List<BIHNode>.Sort
	|
	|-RVA: 0x29BF6B4 Offset: 0x29BF6B4 VA: 0x29BF6B4
	|-List<DFNode>.Sort
	|
	|-RVA: 0x29C2728 Offset: 0x29C2728 VA: 0x29C2728
	|-List<HalfEdgeMesh.Face>.Sort
	|
	|-RVA: 0x29C5CBC Offset: 0x29C5CBC VA: 0x29C5CBC
	|-List<HalfEdgeMesh.HalfEdge>.Sort
	|
	|-RVA: 0x29C9250 Offset: 0x29C9250 VA: 0x29C9250
	|-List<HalfEdgeMesh.Vertex>.Sort
	|
	|-RVA: 0x29CC398 Offset: 0x29CC398 VA: 0x29CC398
	|-List<StructuralConstraint>.Sort
	|
	|-RVA: 0x29CF750 Offset: 0x29CF750 VA: 0x29CF750
	|-List<PlayerConcernDebug.ClubConcernCount>.Sort
	|
	|-RVA: 0x29D2898 Offset: 0x29D2898 VA: 0x29D2898
	|-List<SQLiteConnection.IndexedColumn>.Sort
	|
	|-RVA: 0x29F3034 Offset: 0x29F3034 VA: 0x29F3034
	|-List<bool>.Sort
	|
	|-RVA: 0x29F60C8 Offset: 0x29F60C8 VA: 0x29F60C8
	|-List<byte>.Sort
	|
	|-RVA: 0x29F913C Offset: 0x29F913C VA: 0x29F913C
	|-List<char>.Sort
	|
	|-RVA: 0x29FC284 Offset: 0x29FC284 VA: 0x29FC284
	|-List<DictionaryEntry>.Sort
	|
	|-RVA: 0x29FF3CC Offset: 0x29FF3CC VA: 0x29FF3CC
	|-List<KeyValuePair<DateTime, object>>.Sort
	|
	|-RVA: 0x2A02514 Offset: 0x2A02514 VA: 0x2A02514
	|-List<KeyValuePair<short, object>>.Sort
	|
	|-RVA: 0x2A05588 Offset: 0x2A05588 VA: 0x2A05588
	|-List<KeyValuePair<int, byte>>.Sort
	|
	|-RVA: 0x2A086D0 Offset: 0x2A086D0 VA: 0x2A086D0
	|-List<KeyValuePair<int, DateTime>>.Sort
	|
	|-RVA: 0x2A0B744 Offset: 0x2A0B744 VA: 0x2A0B744
	|-List<KeyValuePair<int, short>>.Sort
	|
	|-RVA: 0x295416C Offset: 0x295416C VA: 0x295416C
	|-List<KeyValuePair<int, int>>.Sort
	|
	|-RVA: 0x29572B4 Offset: 0x29572B4 VA: 0x29572B4
	|-List<KeyValuePair<int, object>>.Sort
	|
	|-RVA: 0x295A328 Offset: 0x295A328 VA: 0x295A328
	|-List<KeyValuePair<int, float>>.Sort
	|
	|-RVA: 0x295D470 Offset: 0x295D470 VA: 0x295D470
	|-List<KeyValuePair<object, object>>.Sort
	|
	|-RVA: 0x29605B8 Offset: 0x29605B8 VA: 0x29605B8
	|-List<KeyValuePair<object, float>>.Sort
	|
	|-RVA: 0x296362C Offset: 0x296362C VA: 0x296362C
	|-List<KeyValuePair<float, int>>.Sort
	|
	|-RVA: 0x29666A0 Offset: 0x29666A0 VA: 0x29666A0
	|-List<DateTime>.Sort
	|
	|-RVA: 0x29697E8 Offset: 0x29697E8 VA: 0x29697E8
	|-List<DateTimeOffset>.Sort
	|
	|-RVA: 0x296C930 Offset: 0x296C930 VA: 0x296C930
	|-List<Decimal>.Sort
	|
	|-RVA: 0x2AAE72C Offset: 0x2AAE72C VA: 0x2AAE72C
	|-List<double>.Sort
	|
	|-RVA: 0x2AB1874 Offset: 0x2AB1874 VA: 0x2AB1874
	|-List<ZipGenericExtraField>.Sort
	|
	|-RVA: 0x2AB48E8 Offset: 0x2AB48E8 VA: 0x2AB48E8
	|-List<short>.Sort
	|
	|-RVA: 0x2AB795C Offset: 0x2AB795C VA: 0x2AB795C
	|-List<int>.Sort
	|
	|-RVA: 0x2ABA9D0 Offset: 0x2ABA9D0 VA: 0x2ABA9D0
	|-List<Int32Enum>.Sort
	|
	|-RVA: 0x2ABDA44 Offset: 0x2ABDA44 VA: 0x2ABDA44
	|-List<long>.Sort
	|
	|-RVA: 0x2AC0AB8 Offset: 0x2AC0AB8 VA: 0x2AC0AB8
	|-List<IntPtr>.Sort
	|
	|-RVA: 0x2AC3C00 Offset: 0x2AC3C00 VA: 0x2AC3C00
	|-List<InterpretedFrameInfo>.Sort
	|
	|-RVA: 0x2A4F168 Offset: 0x2A4F168 VA: 0x2A4F168
	|-List<sbyte>.Sort
	|
	|-RVA: 0x2A52208 Offset: 0x2A52208 VA: 0x2A52208
	|-List<float>.Sort
	|
	|-RVA: 0x2A5527C Offset: 0x2A5527C VA: 0x2A5527C
	|-List<TimeSpan>.Sort
	|
	|-RVA: 0x2A582F0 Offset: 0x2A582F0 VA: 0x2A582F0
	|-List<ushort>.Sort
	|
	|-RVA: 0x2A5B364 Offset: 0x2A5B364 VA: 0x2A5B364
	|-List<uint>.Sort
	|
	|-RVA: 0x2A5E3D8 Offset: 0x2A5E3D8 VA: 0x2A5E3D8
	|-List<ulong>.Sort
	|
	|-RVA: 0x2A61520 Offset: 0x2A61520 VA: 0x2A61520
	|-List<ValueTuple<int, object>>.Sort
	|
	|-RVA: 0x2A64AB4 Offset: 0x2A64AB4 VA: 0x2A64AB4
	|-List<ValueTuple<object, ValueTuple<object, int>>>.Sort
	|
	|-RVA: 0x2A67BFC Offset: 0x2A67BFC VA: 0x2A67BFC
	|-List<RangePositionInfo>.Sort
	|
	|-RVA: 0x28C55E4 Offset: 0x28C55E4 VA: 0x28C55E4
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.Sort
	|
	|-RVA: 0x28C8B98 Offset: 0x28C8B98 VA: 0x28C8B98
	|-List<TexturePacker.SpriteData>.Sort
	|
	|-RVA: 0x28CC20C Offset: 0x28CC20C VA: 0x28CC20C
	|-List<Settings.NotificationProfile>.Sort
	|
	|-RVA: 0x28CF280 Offset: 0x28CF280 VA: 0x28CF280
	|-List<AnimatorClipInfo>.Sort
	|
	|-RVA: 0x28D23C8 Offset: 0x28D23C8 VA: 0x28D23C8
	|-List<BeforeRenderHelper.OrderBlock>.Sort
	|
	|-RVA: 0x28D544C Offset: 0x28D544C VA: 0x28D544C
	|-List<Color32>.Sort
	|
	|-RVA: 0x28D8678 Offset: 0x28D8678 VA: 0x28D8678
	|-List<Color>.Sort
	|
	|-RVA: 0x28DBCB4 Offset: 0x28DBCB4 VA: 0x28DBCB4
	|-List<RaycastResult>.Sort
	|
	|-RVA: 0x28DEF40 Offset: 0x28DEF40 VA: 0x28DEF40
	|-List<RenderGraphMutableResource>.Sort
	|
	|-RVA: 0x2937224 Offset: 0x2937224 VA: 0x2937224
	|-List<RenderGraphResource>.Sort
	|
	|-RVA: 0x293A7B8 Offset: 0x293A7B8 VA: 0x293A7B8
	|-List<ContourVertex>.Sort
	|
	|-RVA: 0x293DD4C Offset: 0x293DD4C VA: 0x293DD4C
	|-List<ShadowUtility.Edge>.Sort
	|
	|-RVA: 0x2940E84 Offset: 0x2940E84 VA: 0x2940E84
	|-List<GradientAlphaKey>.Sort
	|
	|-RVA: 0x2944418 Offset: 0x2944418 VA: 0x2944418
	|-List<GradientColorKey>.Sort
	|
	|-RVA: 0x29479CC Offset: 0x29479CC VA: 0x29479CC
	|-List<Matrix4x4>.Sort
	|
	|-RVA: 0x294AB14 Offset: 0x294AB14 VA: 0x294AB14
	|-List<Playable>.Sort
	|
	|-RVA: 0x294DECC Offset: 0x294DECC VA: 0x294DECC
	|-List<PlayableBinding>.Sort
	|
	|-RVA: 0x29510F8 Offset: 0x29510F8 VA: 0x29510F8
	|-List<Quaternion>.Sort
	|
	|-RVA: 0x297AEB4 Offset: 0x297AEB4 VA: 0x297AEB4
	|-List<RaycastHit2D>.Sort
	|
	|-RVA: 0x297DF38 Offset: 0x297DF38 VA: 0x297DF38
	|-List<ShaderTagId>.Sort
	|
	|-RVA: 0x2981080 Offset: 0x2981080 VA: 0x2981080
	|-List<GlyphRect>.Sort
	|
	|-RVA: 0x298465C Offset: 0x298465C VA: 0x298465C
	|-List<AnimationOutputWeightProcessor.WeightInfo>.Sort
	|
	|-RVA: 0x2987BF0 Offset: 0x2987BF0 VA: 0x2987BF0
	|-List<IntervalTreeNode>.Sort
	|
	|-RVA: 0x298B184 Offset: 0x298B184 VA: 0x298B184
	|-List<IntervalTree.Entry<object>>.Sort
	|
	|-RVA: 0x298E718 Offset: 0x298E718 VA: 0x298E718
	|-List<TimeNotificationBehaviour.NotificationEntry>.Sort
	|
	|-RVA: 0x2991970 Offset: 0x2991970 VA: 0x2991970
	|-List<UICharInfo>.Sort
	|
	|-RVA: 0x2994AB8 Offset: 0x2994AB8 VA: 0x2994AB8
	|-List<UILineInfo>.Sort
	|
	|-RVA: 0x2634B84 Offset: 0x2634B84 VA: 0x2634B84
	|-List<UIVertex>.Sort
	|
	|-RVA: 0x2638118 Offset: 0x2638118 VA: 0x2638118
	|-List<UnitySynchronizationContext.WorkRequest>.Sort
	|
	|-RVA: 0x263B250 Offset: 0x263B250 VA: 0x263B250
	|-List<Vector2>.Sort
	|
	|-RVA: 0x263E4A8 Offset: 0x263E4A8 VA: 0x263E4A8
	|-List<Vector3>.Sort
	|
	|-RVA: 0x26416D4 Offset: 0x26416D4 VA: 0x26416D4
	|-List<Vector4>.Sort
	|
	|-RVA: 0x2644C68 Offset: 0x2644C68 VA: 0x2644C68
	|-List<paragraph>.Sort
	*/

	// RVA: -1 Offset: -1
	public void Sort(IComparer<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E63D10 Offset: 0x1E63D10 VA: 0x1E63D10
	|-List<BidStackData>.Sort
	|
	|-RVA: 0x1E66E58 Offset: 0x1E66E58 VA: 0x1E66E58
	|-List<ButtonInfo>.Sort
	|
	|-RVA: 0x1E6A3E8 Offset: 0x1E6A3E8 VA: 0x1E6A3E8
	|-List<CandleChartData.CandleValue>.Sort
	|
	|-RVA: 0x1E6D524 Offset: 0x1E6D524 VA: 0x1E6D524
	|-List<DoubleVector2>.Sort
	|
	|-RVA: 0x1E707A8 Offset: 0x1E707A8 VA: 0x1E707A8
	|-List<DoubleVector3>.Sort
	|
	|-RVA: 0x29D5F30 Offset: 0x29D5F30 VA: 0x29D5F30
	|-List<MixedSeriesGenericValue>.Sort
	|
	|-RVA: 0x29D8FA4 Offset: 0x29D8FA4 VA: 0x29D8FA4
	|-List<ChosenLeague.ClubValue>.Sort
	|
	|-RVA: 0x29DC0EC Offset: 0x29DC0EC VA: 0x29DC0EC
	|-List<CameraState.CustomBlendable>.Sort
	|
	|-RVA: 0x29DF160 Offset: 0x29DF160 VA: 0x29DF160
	|-List<CinemachineClearShot.Pair>.Sort
	|
	|-RVA: 0x29E21D4 Offset: 0x29E21D4 VA: 0x29E21D4
	|-List<CinemachineStateDrivenCamera.HashPair>.Sort
	|
	|-RVA: 0x29E543C Offset: 0x29E543C VA: 0x29E543C
	|-List<CupTeamsInfo>.Sort
	|
	|-RVA: 0x29E89CC Offset: 0x29E89CC VA: 0x29E89CC
	|-List<GifImageDesc>.Sort
	|
	|-RVA: 0x29EBA40 Offset: 0x29EBA40 VA: 0x29EBA40
	|-List<LeagueWeekNumInfo>.Sort
	|
	|-RVA: 0x2AC6C4C Offset: 0x2AC6C4C VA: 0x2AC6C4C
	|-List<Contraction>.Sort
	|-List<object>.Sort
	|
	|-RVA: 0x29EEFD4 Offset: 0x29EEFD4 VA: 0x29EEFD4
	|-List<JsonPosition>.Sort
	|
	|-RVA: 0x29B8BC8 Offset: 0x29B8BC8 VA: 0x29B8BC8
	|-List<StructMultiKey<object, object>>.Sort
	|
	|-RVA: 0x29BC15C Offset: 0x29BC15C VA: 0x29BC15C
	|-List<BIHNode>.Sort
	|
	|-RVA: 0x29BF710 Offset: 0x29BF710 VA: 0x29BF710
	|-List<DFNode>.Sort
	|
	|-RVA: 0x29C2784 Offset: 0x29C2784 VA: 0x29C2784
	|-List<HalfEdgeMesh.Face>.Sort
	|
	|-RVA: 0x29C5D18 Offset: 0x29C5D18 VA: 0x29C5D18
	|-List<HalfEdgeMesh.HalfEdge>.Sort
	|
	|-RVA: 0x29C92AC Offset: 0x29C92AC VA: 0x29C92AC
	|-List<HalfEdgeMesh.Vertex>.Sort
	|
	|-RVA: 0x29CC3F4 Offset: 0x29CC3F4 VA: 0x29CC3F4
	|-List<StructuralConstraint>.Sort
	|
	|-RVA: 0x29CF7AC Offset: 0x29CF7AC VA: 0x29CF7AC
	|-List<PlayerConcernDebug.ClubConcernCount>.Sort
	|
	|-RVA: 0x29D28F4 Offset: 0x29D28F4 VA: 0x29D28F4
	|-List<SQLiteConnection.IndexedColumn>.Sort
	|
	|-RVA: 0x29F3090 Offset: 0x29F3090 VA: 0x29F3090
	|-List<bool>.Sort
	|
	|-RVA: 0x29F6124 Offset: 0x29F6124 VA: 0x29F6124
	|-List<byte>.Sort
	|
	|-RVA: 0x29F9198 Offset: 0x29F9198 VA: 0x29F9198
	|-List<char>.Sort
	|
	|-RVA: 0x29FC2E0 Offset: 0x29FC2E0 VA: 0x29FC2E0
	|-List<DictionaryEntry>.Sort
	|
	|-RVA: 0x29FF428 Offset: 0x29FF428 VA: 0x29FF428
	|-List<KeyValuePair<DateTime, object>>.Sort
	|
	|-RVA: 0x2A02570 Offset: 0x2A02570 VA: 0x2A02570
	|-List<KeyValuePair<short, object>>.Sort
	|
	|-RVA: 0x2A055E4 Offset: 0x2A055E4 VA: 0x2A055E4
	|-List<KeyValuePair<int, byte>>.Sort
	|
	|-RVA: 0x2A0872C Offset: 0x2A0872C VA: 0x2A0872C
	|-List<KeyValuePair<int, DateTime>>.Sort
	|
	|-RVA: 0x2A0B7A0 Offset: 0x2A0B7A0 VA: 0x2A0B7A0
	|-List<KeyValuePair<int, short>>.Sort
	|
	|-RVA: 0x29541C8 Offset: 0x29541C8 VA: 0x29541C8
	|-List<KeyValuePair<int, int>>.Sort
	|
	|-RVA: 0x2957310 Offset: 0x2957310 VA: 0x2957310
	|-List<KeyValuePair<int, object>>.Sort
	|
	|-RVA: 0x295A384 Offset: 0x295A384 VA: 0x295A384
	|-List<KeyValuePair<int, float>>.Sort
	|
	|-RVA: 0x295D4CC Offset: 0x295D4CC VA: 0x295D4CC
	|-List<KeyValuePair<object, object>>.Sort
	|
	|-RVA: 0x2960614 Offset: 0x2960614 VA: 0x2960614
	|-List<KeyValuePair<object, float>>.Sort
	|
	|-RVA: 0x2963688 Offset: 0x2963688 VA: 0x2963688
	|-List<KeyValuePair<float, int>>.Sort
	|
	|-RVA: 0x29666FC Offset: 0x29666FC VA: 0x29666FC
	|-List<DateTime>.Sort
	|
	|-RVA: 0x2969844 Offset: 0x2969844 VA: 0x2969844
	|-List<DateTimeOffset>.Sort
	|
	|-RVA: 0x296C98C Offset: 0x296C98C VA: 0x296C98C
	|-List<Decimal>.Sort
	|
	|-RVA: 0x2AAE788 Offset: 0x2AAE788 VA: 0x2AAE788
	|-List<double>.Sort
	|
	|-RVA: 0x2AB18D0 Offset: 0x2AB18D0 VA: 0x2AB18D0
	|-List<ZipGenericExtraField>.Sort
	|
	|-RVA: 0x2AB4944 Offset: 0x2AB4944 VA: 0x2AB4944
	|-List<short>.Sort
	|
	|-RVA: 0x2AB79B8 Offset: 0x2AB79B8 VA: 0x2AB79B8
	|-List<int>.Sort
	|
	|-RVA: 0x2ABAA2C Offset: 0x2ABAA2C VA: 0x2ABAA2C
	|-List<Int32Enum>.Sort
	|
	|-RVA: 0x2ABDAA0 Offset: 0x2ABDAA0 VA: 0x2ABDAA0
	|-List<long>.Sort
	|
	|-RVA: 0x2AC0B14 Offset: 0x2AC0B14 VA: 0x2AC0B14
	|-List<IntPtr>.Sort
	|
	|-RVA: 0x2AC3C5C Offset: 0x2AC3C5C VA: 0x2AC3C5C
	|-List<InterpretedFrameInfo>.Sort
	|
	|-RVA: 0x2A4F1C4 Offset: 0x2A4F1C4 VA: 0x2A4F1C4
	|-List<sbyte>.Sort
	|
	|-RVA: 0x2A52264 Offset: 0x2A52264 VA: 0x2A52264
	|-List<float>.Sort
	|
	|-RVA: 0x2A552D8 Offset: 0x2A552D8 VA: 0x2A552D8
	|-List<TimeSpan>.Sort
	|
	|-RVA: 0x2A5834C Offset: 0x2A5834C VA: 0x2A5834C
	|-List<ushort>.Sort
	|
	|-RVA: 0x2A5B3C0 Offset: 0x2A5B3C0 VA: 0x2A5B3C0
	|-List<uint>.Sort
	|
	|-RVA: 0x2A5E434 Offset: 0x2A5E434 VA: 0x2A5E434
	|-List<ulong>.Sort
	|
	|-RVA: 0x2A6157C Offset: 0x2A6157C VA: 0x2A6157C
	|-List<ValueTuple<int, object>>.Sort
	|
	|-RVA: 0x2A64B10 Offset: 0x2A64B10 VA: 0x2A64B10
	|-List<ValueTuple<object, ValueTuple<object, int>>>.Sort
	|
	|-RVA: 0x2A67C58 Offset: 0x2A67C58 VA: 0x2A67C58
	|-List<RangePositionInfo>.Sort
	|
	|-RVA: 0x28C5640 Offset: 0x28C5640 VA: 0x28C5640
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.Sort
	|
	|-RVA: 0x28C8BF4 Offset: 0x28C8BF4 VA: 0x28C8BF4
	|-List<TexturePacker.SpriteData>.Sort
	|
	|-RVA: 0x28CC268 Offset: 0x28CC268 VA: 0x28CC268
	|-List<Settings.NotificationProfile>.Sort
	|
	|-RVA: 0x28CF2DC Offset: 0x28CF2DC VA: 0x28CF2DC
	|-List<AnimatorClipInfo>.Sort
	|
	|-RVA: 0x28D2424 Offset: 0x28D2424 VA: 0x28D2424
	|-List<BeforeRenderHelper.OrderBlock>.Sort
	|
	|-RVA: 0x28D54A8 Offset: 0x28D54A8 VA: 0x28D54A8
	|-List<Color32>.Sort
	|
	|-RVA: 0x28D86D4 Offset: 0x28D86D4 VA: 0x28D86D4
	|-List<Color>.Sort
	|
	|-RVA: 0x28DBD10 Offset: 0x28DBD10 VA: 0x28DBD10
	|-List<RaycastResult>.Sort
	|
	|-RVA: 0x28DEF9C Offset: 0x28DEF9C VA: 0x28DEF9C
	|-List<RenderGraphMutableResource>.Sort
	|
	|-RVA: 0x2937280 Offset: 0x2937280 VA: 0x2937280
	|-List<RenderGraphResource>.Sort
	|
	|-RVA: 0x293A814 Offset: 0x293A814 VA: 0x293A814
	|-List<ContourVertex>.Sort
	|
	|-RVA: 0x293DDA8 Offset: 0x293DDA8 VA: 0x293DDA8
	|-List<ShadowUtility.Edge>.Sort
	|
	|-RVA: 0x2940EE0 Offset: 0x2940EE0 VA: 0x2940EE0
	|-List<GradientAlphaKey>.Sort
	|
	|-RVA: 0x2944474 Offset: 0x2944474 VA: 0x2944474
	|-List<GradientColorKey>.Sort
	|
	|-RVA: 0x2947A28 Offset: 0x2947A28 VA: 0x2947A28
	|-List<Matrix4x4>.Sort
	|
	|-RVA: 0x294AB70 Offset: 0x294AB70 VA: 0x294AB70
	|-List<Playable>.Sort
	|
	|-RVA: 0x294DF28 Offset: 0x294DF28 VA: 0x294DF28
	|-List<PlayableBinding>.Sort
	|
	|-RVA: 0x2951154 Offset: 0x2951154 VA: 0x2951154
	|-List<Quaternion>.Sort
	|
	|-RVA: 0x297AF10 Offset: 0x297AF10 VA: 0x297AF10
	|-List<RaycastHit2D>.Sort
	|
	|-RVA: 0x297DF94 Offset: 0x297DF94 VA: 0x297DF94
	|-List<ShaderTagId>.Sort
	|
	|-RVA: 0x29810DC Offset: 0x29810DC VA: 0x29810DC
	|-List<GlyphRect>.Sort
	|
	|-RVA: 0x29846B8 Offset: 0x29846B8 VA: 0x29846B8
	|-List<AnimationOutputWeightProcessor.WeightInfo>.Sort
	|
	|-RVA: 0x2987C4C Offset: 0x2987C4C VA: 0x2987C4C
	|-List<IntervalTreeNode>.Sort
	|
	|-RVA: 0x298B1E0 Offset: 0x298B1E0 VA: 0x298B1E0
	|-List<IntervalTree.Entry<object>>.Sort
	|
	|-RVA: 0x298E774 Offset: 0x298E774 VA: 0x298E774
	|-List<TimeNotificationBehaviour.NotificationEntry>.Sort
	|
	|-RVA: 0x29919CC Offset: 0x29919CC VA: 0x29919CC
	|-List<UICharInfo>.Sort
	|
	|-RVA: 0x2994B14 Offset: 0x2994B14 VA: 0x2994B14
	|-List<UILineInfo>.Sort
	|
	|-RVA: 0x2634BE0 Offset: 0x2634BE0 VA: 0x2634BE0
	|-List<UIVertex>.Sort
	|
	|-RVA: 0x2638174 Offset: 0x2638174 VA: 0x2638174
	|-List<UnitySynchronizationContext.WorkRequest>.Sort
	|
	|-RVA: 0x263B2AC Offset: 0x263B2AC VA: 0x263B2AC
	|-List<Vector2>.Sort
	|
	|-RVA: 0x263E504 Offset: 0x263E504 VA: 0x263E504
	|-List<Vector3>.Sort
	|
	|-RVA: 0x2641730 Offset: 0x2641730 VA: 0x2641730
	|-List<Vector4>.Sort
	|
	|-RVA: 0x2644CC4 Offset: 0x2644CC4 VA: 0x2644CC4
	|-List<paragraph>.Sort
	*/

	// RVA: -1 Offset: -1
	public void Sort(int index, int count, IComparer<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E63D78 Offset: 0x1E63D78 VA: 0x1E63D78
	|-List<BidStackData>.Sort
	|
	|-RVA: 0x1E66EC0 Offset: 0x1E66EC0 VA: 0x1E66EC0
	|-List<ButtonInfo>.Sort
	|
	|-RVA: 0x1E6A450 Offset: 0x1E6A450 VA: 0x1E6A450
	|-List<CandleChartData.CandleValue>.Sort
	|
	|-RVA: 0x1E6D58C Offset: 0x1E6D58C VA: 0x1E6D58C
	|-List<DoubleVector2>.Sort
	|
	|-RVA: 0x1E70810 Offset: 0x1E70810 VA: 0x1E70810
	|-List<DoubleVector3>.Sort
	|
	|-RVA: 0x29D5F98 Offset: 0x29D5F98 VA: 0x29D5F98
	|-List<MixedSeriesGenericValue>.Sort
	|
	|-RVA: 0x29D900C Offset: 0x29D900C VA: 0x29D900C
	|-List<ChosenLeague.ClubValue>.Sort
	|
	|-RVA: 0x29DC154 Offset: 0x29DC154 VA: 0x29DC154
	|-List<CameraState.CustomBlendable>.Sort
	|
	|-RVA: 0x29DF1C8 Offset: 0x29DF1C8 VA: 0x29DF1C8
	|-List<CinemachineClearShot.Pair>.Sort
	|
	|-RVA: 0x29E223C Offset: 0x29E223C VA: 0x29E223C
	|-List<CinemachineStateDrivenCamera.HashPair>.Sort
	|
	|-RVA: 0x29E54A4 Offset: 0x29E54A4 VA: 0x29E54A4
	|-List<CupTeamsInfo>.Sort
	|
	|-RVA: 0x29E8A34 Offset: 0x29E8A34 VA: 0x29E8A34
	|-List<GifImageDesc>.Sort
	|
	|-RVA: 0x29EBAA8 Offset: 0x29EBAA8 VA: 0x29EBAA8
	|-List<LeagueWeekNumInfo>.Sort
	|
	|-RVA: 0x29EF03C Offset: 0x29EF03C VA: 0x29EF03C
	|-List<JsonPosition>.Sort
	|
	|-RVA: 0x29B8C30 Offset: 0x29B8C30 VA: 0x29B8C30
	|-List<StructMultiKey<object, object>>.Sort
	|
	|-RVA: 0x29BC1C4 Offset: 0x29BC1C4 VA: 0x29BC1C4
	|-List<BIHNode>.Sort
	|
	|-RVA: 0x29BF778 Offset: 0x29BF778 VA: 0x29BF778
	|-List<DFNode>.Sort
	|
	|-RVA: 0x29C27EC Offset: 0x29C27EC VA: 0x29C27EC
	|-List<HalfEdgeMesh.Face>.Sort
	|
	|-RVA: 0x29C5D80 Offset: 0x29C5D80 VA: 0x29C5D80
	|-List<HalfEdgeMesh.HalfEdge>.Sort
	|
	|-RVA: 0x29C9314 Offset: 0x29C9314 VA: 0x29C9314
	|-List<HalfEdgeMesh.Vertex>.Sort
	|
	|-RVA: 0x29CC45C Offset: 0x29CC45C VA: 0x29CC45C
	|-List<StructuralConstraint>.Sort
	|
	|-RVA: 0x29CF814 Offset: 0x29CF814 VA: 0x29CF814
	|-List<PlayerConcernDebug.ClubConcernCount>.Sort
	|
	|-RVA: 0x29D295C Offset: 0x29D295C VA: 0x29D295C
	|-List<SQLiteConnection.IndexedColumn>.Sort
	|
	|-RVA: 0x29F30F8 Offset: 0x29F30F8 VA: 0x29F30F8
	|-List<bool>.Sort
	|
	|-RVA: 0x29F618C Offset: 0x29F618C VA: 0x29F618C
	|-List<byte>.Sort
	|
	|-RVA: 0x29F9200 Offset: 0x29F9200 VA: 0x29F9200
	|-List<char>.Sort
	|
	|-RVA: 0x29FC348 Offset: 0x29FC348 VA: 0x29FC348
	|-List<DictionaryEntry>.Sort
	|
	|-RVA: 0x29FF490 Offset: 0x29FF490 VA: 0x29FF490
	|-List<KeyValuePair<DateTime, object>>.Sort
	|
	|-RVA: 0x2A025D8 Offset: 0x2A025D8 VA: 0x2A025D8
	|-List<KeyValuePair<short, object>>.Sort
	|
	|-RVA: 0x2A0564C Offset: 0x2A0564C VA: 0x2A0564C
	|-List<KeyValuePair<int, byte>>.Sort
	|
	|-RVA: 0x2A08794 Offset: 0x2A08794 VA: 0x2A08794
	|-List<KeyValuePair<int, DateTime>>.Sort
	|
	|-RVA: 0x2A0B808 Offset: 0x2A0B808 VA: 0x2A0B808
	|-List<KeyValuePair<int, short>>.Sort
	|
	|-RVA: 0x2954230 Offset: 0x2954230 VA: 0x2954230
	|-List<KeyValuePair<int, int>>.Sort
	|
	|-RVA: 0x2957378 Offset: 0x2957378 VA: 0x2957378
	|-List<KeyValuePair<int, object>>.Sort
	|
	|-RVA: 0x295A3EC Offset: 0x295A3EC VA: 0x295A3EC
	|-List<KeyValuePair<int, float>>.Sort
	|
	|-RVA: 0x295D534 Offset: 0x295D534 VA: 0x295D534
	|-List<KeyValuePair<object, object>>.Sort
	|
	|-RVA: 0x296067C Offset: 0x296067C VA: 0x296067C
	|-List<KeyValuePair<object, float>>.Sort
	|
	|-RVA: 0x29636F0 Offset: 0x29636F0 VA: 0x29636F0
	|-List<KeyValuePair<float, int>>.Sort
	|
	|-RVA: 0x2966764 Offset: 0x2966764 VA: 0x2966764
	|-List<DateTime>.Sort
	|
	|-RVA: 0x29698AC Offset: 0x29698AC VA: 0x29698AC
	|-List<DateTimeOffset>.Sort
	|
	|-RVA: 0x296C9F4 Offset: 0x296C9F4 VA: 0x296C9F4
	|-List<Decimal>.Sort
	|
	|-RVA: 0x2AAE7F0 Offset: 0x2AAE7F0 VA: 0x2AAE7F0
	|-List<double>.Sort
	|
	|-RVA: 0x2AB1938 Offset: 0x2AB1938 VA: 0x2AB1938
	|-List<ZipGenericExtraField>.Sort
	|
	|-RVA: 0x2AB49AC Offset: 0x2AB49AC VA: 0x2AB49AC
	|-List<short>.Sort
	|
	|-RVA: 0x2AB7A20 Offset: 0x2AB7A20 VA: 0x2AB7A20
	|-List<int>.Sort
	|
	|-RVA: 0x2ABAA94 Offset: 0x2ABAA94 VA: 0x2ABAA94
	|-List<Int32Enum>.Sort
	|
	|-RVA: 0x2ABDB08 Offset: 0x2ABDB08 VA: 0x2ABDB08
	|-List<long>.Sort
	|
	|-RVA: 0x2AC0B7C Offset: 0x2AC0B7C VA: 0x2AC0B7C
	|-List<IntPtr>.Sort
	|
	|-RVA: 0x2AC3CC4 Offset: 0x2AC3CC4 VA: 0x2AC3CC4
	|-List<InterpretedFrameInfo>.Sort
	|
	|-RVA: 0x2AC6CB4 Offset: 0x2AC6CB4 VA: 0x2AC6CB4
	|-List<object>.Sort
	|-List<RegexCharClass.SingleRange>.Sort
	|
	|-RVA: 0x2A4F22C Offset: 0x2A4F22C VA: 0x2A4F22C
	|-List<sbyte>.Sort
	|
	|-RVA: 0x2A522CC Offset: 0x2A522CC VA: 0x2A522CC
	|-List<float>.Sort
	|
	|-RVA: 0x2A55340 Offset: 0x2A55340 VA: 0x2A55340
	|-List<TimeSpan>.Sort
	|
	|-RVA: 0x2A583B4 Offset: 0x2A583B4 VA: 0x2A583B4
	|-List<ushort>.Sort
	|
	|-RVA: 0x2A5B428 Offset: 0x2A5B428 VA: 0x2A5B428
	|-List<uint>.Sort
	|
	|-RVA: 0x2A5E49C Offset: 0x2A5E49C VA: 0x2A5E49C
	|-List<ulong>.Sort
	|
	|-RVA: 0x2A615E4 Offset: 0x2A615E4 VA: 0x2A615E4
	|-List<ValueTuple<int, object>>.Sort
	|
	|-RVA: 0x2A64B78 Offset: 0x2A64B78 VA: 0x2A64B78
	|-List<ValueTuple<object, ValueTuple<object, int>>>.Sort
	|
	|-RVA: 0x2A67CC0 Offset: 0x2A67CC0 VA: 0x2A67CC0
	|-List<RangePositionInfo>.Sort
	|
	|-RVA: 0x28C56A8 Offset: 0x28C56A8 VA: 0x28C56A8
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.Sort
	|
	|-RVA: 0x28C8C5C Offset: 0x28C8C5C VA: 0x28C8C5C
	|-List<TexturePacker.SpriteData>.Sort
	|
	|-RVA: 0x28CC2D0 Offset: 0x28CC2D0 VA: 0x28CC2D0
	|-List<Settings.NotificationProfile>.Sort
	|
	|-RVA: 0x28CF344 Offset: 0x28CF344 VA: 0x28CF344
	|-List<AnimatorClipInfo>.Sort
	|
	|-RVA: 0x28D248C Offset: 0x28D248C VA: 0x28D248C
	|-List<BeforeRenderHelper.OrderBlock>.Sort
	|
	|-RVA: 0x28D5510 Offset: 0x28D5510 VA: 0x28D5510
	|-List<Color32>.Sort
	|
	|-RVA: 0x28D873C Offset: 0x28D873C VA: 0x28D873C
	|-List<Color>.Sort
	|
	|-RVA: 0x28DBD78 Offset: 0x28DBD78 VA: 0x28DBD78
	|-List<RaycastResult>.Sort
	|
	|-RVA: 0x28DF004 Offset: 0x28DF004 VA: 0x28DF004
	|-List<RenderGraphMutableResource>.Sort
	|
	|-RVA: 0x29372E8 Offset: 0x29372E8 VA: 0x29372E8
	|-List<RenderGraphResource>.Sort
	|
	|-RVA: 0x293A87C Offset: 0x293A87C VA: 0x293A87C
	|-List<ContourVertex>.Sort
	|
	|-RVA: 0x293DE10 Offset: 0x293DE10 VA: 0x293DE10
	|-List<ShadowUtility.Edge>.Sort
	|
	|-RVA: 0x2940F48 Offset: 0x2940F48 VA: 0x2940F48
	|-List<GradientAlphaKey>.Sort
	|
	|-RVA: 0x29444DC Offset: 0x29444DC VA: 0x29444DC
	|-List<GradientColorKey>.Sort
	|
	|-RVA: 0x2947A90 Offset: 0x2947A90 VA: 0x2947A90
	|-List<Matrix4x4>.Sort
	|
	|-RVA: 0x294ABD8 Offset: 0x294ABD8 VA: 0x294ABD8
	|-List<Playable>.Sort
	|
	|-RVA: 0x294DF90 Offset: 0x294DF90 VA: 0x294DF90
	|-List<PlayableBinding>.Sort
	|
	|-RVA: 0x29511BC Offset: 0x29511BC VA: 0x29511BC
	|-List<Quaternion>.Sort
	|
	|-RVA: 0x297AF78 Offset: 0x297AF78 VA: 0x297AF78
	|-List<RaycastHit2D>.Sort
	|
	|-RVA: 0x297DFFC Offset: 0x297DFFC VA: 0x297DFFC
	|-List<ShaderTagId>.Sort
	|
	|-RVA: 0x2981144 Offset: 0x2981144 VA: 0x2981144
	|-List<GlyphRect>.Sort
	|
	|-RVA: 0x2984720 Offset: 0x2984720 VA: 0x2984720
	|-List<AnimationOutputWeightProcessor.WeightInfo>.Sort
	|
	|-RVA: 0x2987CB4 Offset: 0x2987CB4 VA: 0x2987CB4
	|-List<IntervalTreeNode>.Sort
	|
	|-RVA: 0x298B248 Offset: 0x298B248 VA: 0x298B248
	|-List<IntervalTree.Entry<object>>.Sort
	|
	|-RVA: 0x298E7DC Offset: 0x298E7DC VA: 0x298E7DC
	|-List<TimeNotificationBehaviour.NotificationEntry>.Sort
	|
	|-RVA: 0x2991A34 Offset: 0x2991A34 VA: 0x2991A34
	|-List<UICharInfo>.Sort
	|
	|-RVA: 0x2994B7C Offset: 0x2994B7C VA: 0x2994B7C
	|-List<UILineInfo>.Sort
	|
	|-RVA: 0x2634C48 Offset: 0x2634C48 VA: 0x2634C48
	|-List<UIVertex>.Sort
	|
	|-RVA: 0x26381DC Offset: 0x26381DC VA: 0x26381DC
	|-List<UnitySynchronizationContext.WorkRequest>.Sort
	|
	|-RVA: 0x263B314 Offset: 0x263B314 VA: 0x263B314
	|-List<Vector2>.Sort
	|
	|-RVA: 0x263E56C Offset: 0x263E56C VA: 0x263E56C
	|-List<Vector3>.Sort
	|
	|-RVA: 0x2641798 Offset: 0x2641798 VA: 0x2641798
	|-List<Vector4>.Sort
	|
	|-RVA: 0x2644D2C Offset: 0x2644D2C VA: 0x2644D2C
	|-List<paragraph>.Sort
	*/

	// RVA: -1 Offset: -1
	public void Sort(Comparison<T> comparison) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E63E30 Offset: 0x1E63E30 VA: 0x1E63E30
	|-List<BidStackData>.Sort
	|
	|-RVA: 0x1E66F78 Offset: 0x1E66F78 VA: 0x1E66F78
	|-List<ButtonInfo>.Sort
	|
	|-RVA: 0x1E6A508 Offset: 0x1E6A508 VA: 0x1E6A508
	|-List<CandleChartData.CandleValue>.Sort
	|
	|-RVA: 0x1E6D644 Offset: 0x1E6D644 VA: 0x1E6D644
	|-List<DoubleVector2>.Sort
	|
	|-RVA: 0x1E708C8 Offset: 0x1E708C8 VA: 0x1E708C8
	|-List<DoubleVector3>.Sort
	|
	|-RVA: 0x29D6050 Offset: 0x29D6050 VA: 0x29D6050
	|-List<MixedSeriesGenericValue>.Sort
	|
	|-RVA: 0x29D90C4 Offset: 0x29D90C4 VA: 0x29D90C4
	|-List<ChosenLeague.ClubValue>.Sort
	|
	|-RVA: 0x29DC20C Offset: 0x29DC20C VA: 0x29DC20C
	|-List<CameraState.CustomBlendable>.Sort
	|
	|-RVA: 0x29DF280 Offset: 0x29DF280 VA: 0x29DF280
	|-List<CinemachineClearShot.Pair>.Sort
	|
	|-RVA: 0x2AC6D6C Offset: 0x2AC6D6C VA: 0x2AC6D6C
	|-List<CinemachineComponentBase>.Sort
	|-List<Goal>.Sort
	|-List<Level2Map>.Sort
	|-List<NewsFeedController.InfoData>.Sort
	|-List<short[]>.Sort
	|-List<int[]>.Sort
	|-List<object>.Sort
	|-List<TimeZoneInfo.AdjustmentRule>.Sort
	|-List<XmlReflectionMember>.Sort
	|-List<Graphic>.Sort
	|-List<cNearest>.Sort
	|-List<cPlayer.cOpponent>.Sort
	|-List<cPlayer>.Sort
	|
	|-RVA: 0x29E22F4 Offset: 0x29E22F4 VA: 0x29E22F4
	|-List<CinemachineStateDrivenCamera.HashPair>.Sort
	|
	|-RVA: 0x29E555C Offset: 0x29E555C VA: 0x29E555C
	|-List<CupTeamsInfo>.Sort
	|
	|-RVA: 0x29E8AEC Offset: 0x29E8AEC VA: 0x29E8AEC
	|-List<GifImageDesc>.Sort
	|
	|-RVA: 0x29EBB60 Offset: 0x29EBB60 VA: 0x29EBB60
	|-List<LeagueWeekNumInfo>.Sort
	|
	|-RVA: 0x29EF0F4 Offset: 0x29EF0F4 VA: 0x29EF0F4
	|-List<JsonPosition>.Sort
	|
	|-RVA: 0x29B8CE8 Offset: 0x29B8CE8 VA: 0x29B8CE8
	|-List<StructMultiKey<object, object>>.Sort
	|
	|-RVA: 0x29BC27C Offset: 0x29BC27C VA: 0x29BC27C
	|-List<BIHNode>.Sort
	|
	|-RVA: 0x29BF830 Offset: 0x29BF830 VA: 0x29BF830
	|-List<DFNode>.Sort
	|
	|-RVA: 0x29C28A4 Offset: 0x29C28A4 VA: 0x29C28A4
	|-List<HalfEdgeMesh.Face>.Sort
	|
	|-RVA: 0x29C5E38 Offset: 0x29C5E38 VA: 0x29C5E38
	|-List<HalfEdgeMesh.HalfEdge>.Sort
	|
	|-RVA: 0x29C93CC Offset: 0x29C93CC VA: 0x29C93CC
	|-List<HalfEdgeMesh.Vertex>.Sort
	|
	|-RVA: 0x29CC514 Offset: 0x29CC514 VA: 0x29CC514
	|-List<StructuralConstraint>.Sort
	|
	|-RVA: 0x29CF8CC Offset: 0x29CF8CC VA: 0x29CF8CC
	|-List<PlayerConcernDebug.ClubConcernCount>.Sort
	|
	|-RVA: 0x29D2A14 Offset: 0x29D2A14 VA: 0x29D2A14
	|-List<SQLiteConnection.IndexedColumn>.Sort
	|
	|-RVA: 0x29F31B0 Offset: 0x29F31B0 VA: 0x29F31B0
	|-List<bool>.Sort
	|
	|-RVA: 0x29F6244 Offset: 0x29F6244 VA: 0x29F6244
	|-List<byte>.Sort
	|
	|-RVA: 0x29F92B8 Offset: 0x29F92B8 VA: 0x29F92B8
	|-List<char>.Sort
	|
	|-RVA: 0x29FC400 Offset: 0x29FC400 VA: 0x29FC400
	|-List<DictionaryEntry>.Sort
	|
	|-RVA: 0x29FF548 Offset: 0x29FF548 VA: 0x29FF548
	|-List<KeyValuePair<DateTime, object>>.Sort
	|
	|-RVA: 0x2A02690 Offset: 0x2A02690 VA: 0x2A02690
	|-List<KeyValuePair<short, object>>.Sort
	|
	|-RVA: 0x2A05704 Offset: 0x2A05704 VA: 0x2A05704
	|-List<KeyValuePair<int, byte>>.Sort
	|
	|-RVA: 0x2957430 Offset: 0x2957430 VA: 0x2957430
	|-List<KeyValuePair<int, List<int>>>.Sort
	|-List<KeyValuePair<int, object>>.Sort
	|-List<KeyValuePair<int, string>>.Sort
	|
	|-RVA: 0x2A0884C Offset: 0x2A0884C VA: 0x2A0884C
	|-List<KeyValuePair<int, DateTime>>.Sort
	|
	|-RVA: 0x2A0B8C0 Offset: 0x2A0B8C0 VA: 0x2A0B8C0
	|-List<KeyValuePair<int, short>>.Sort
	|
	|-RVA: 0x29542E8 Offset: 0x29542E8 VA: 0x29542E8
	|-List<KeyValuePair<int, int>>.Sort
	|
	|-RVA: 0x295A4A4 Offset: 0x295A4A4 VA: 0x295A4A4
	|-List<KeyValuePair<int, float>>.Sort
	|
	|-RVA: 0x295D5EC Offset: 0x295D5EC VA: 0x295D5EC
	|-List<KeyValuePair<object, object>>.Sort
	|
	|-RVA: 0x2960734 Offset: 0x2960734 VA: 0x2960734
	|-List<KeyValuePair<object, float>>.Sort
	|
	|-RVA: 0x29637A8 Offset: 0x29637A8 VA: 0x29637A8
	|-List<KeyValuePair<float, int>>.Sort
	|
	|-RVA: 0x296681C Offset: 0x296681C VA: 0x296681C
	|-List<DateTime>.Sort
	|
	|-RVA: 0x2969964 Offset: 0x2969964 VA: 0x2969964
	|-List<DateTimeOffset>.Sort
	|
	|-RVA: 0x296CAAC Offset: 0x296CAAC VA: 0x296CAAC
	|-List<Decimal>.Sort
	|
	|-RVA: 0x2AAE8A8 Offset: 0x2AAE8A8 VA: 0x2AAE8A8
	|-List<double>.Sort
	|
	|-RVA: 0x2AB19F0 Offset: 0x2AB19F0 VA: 0x2AB19F0
	|-List<ZipGenericExtraField>.Sort
	|
	|-RVA: 0x2AB4A64 Offset: 0x2AB4A64 VA: 0x2AB4A64
	|-List<short>.Sort
	|
	|-RVA: 0x2AB7AD8 Offset: 0x2AB7AD8 VA: 0x2AB7AD8
	|-List<int>.Sort
	|
	|-RVA: 0x2ABAB4C Offset: 0x2ABAB4C VA: 0x2ABAB4C
	|-List<Int32Enum>.Sort
	|
	|-RVA: 0x2ABDBC0 Offset: 0x2ABDBC0 VA: 0x2ABDBC0
	|-List<long>.Sort
	|
	|-RVA: 0x2AC0C34 Offset: 0x2AC0C34 VA: 0x2AC0C34
	|-List<IntPtr>.Sort
	|
	|-RVA: 0x2AC3D7C Offset: 0x2AC3D7C VA: 0x2AC3D7C
	|-List<InterpretedFrameInfo>.Sort
	|
	|-RVA: 0x2A4F2E4 Offset: 0x2A4F2E4 VA: 0x2A4F2E4
	|-List<sbyte>.Sort
	|
	|-RVA: 0x2A52384 Offset: 0x2A52384 VA: 0x2A52384
	|-List<float>.Sort
	|
	|-RVA: 0x2A553F8 Offset: 0x2A553F8 VA: 0x2A553F8
	|-List<TimeSpan>.Sort
	|
	|-RVA: 0x2A5846C Offset: 0x2A5846C VA: 0x2A5846C
	|-List<ushort>.Sort
	|
	|-RVA: 0x2A5B4E0 Offset: 0x2A5B4E0 VA: 0x2A5B4E0
	|-List<uint>.Sort
	|
	|-RVA: 0x2A5E554 Offset: 0x2A5E554 VA: 0x2A5E554
	|-List<ulong>.Sort
	|
	|-RVA: 0x2A6169C Offset: 0x2A6169C VA: 0x2A6169C
	|-List<ValueTuple<int, object>>.Sort
	|
	|-RVA: 0x2A64C30 Offset: 0x2A64C30 VA: 0x2A64C30
	|-List<ValueTuple<object, ValueTuple<object, int>>>.Sort
	|
	|-RVA: 0x2A67D78 Offset: 0x2A67D78 VA: 0x2A67D78
	|-List<RangePositionInfo>.Sort
	|
	|-RVA: 0x28C5760 Offset: 0x28C5760 VA: 0x28C5760
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.Sort
	|
	|-RVA: 0x28C8D14 Offset: 0x28C8D14 VA: 0x28C8D14
	|-List<TexturePacker.SpriteData>.Sort
	|
	|-RVA: 0x28CC388 Offset: 0x28CC388 VA: 0x28CC388
	|-List<Settings.NotificationProfile>.Sort
	|
	|-RVA: 0x28CF3FC Offset: 0x28CF3FC VA: 0x28CF3FC
	|-List<AnimatorClipInfo>.Sort
	|
	|-RVA: 0x28D2544 Offset: 0x28D2544 VA: 0x28D2544
	|-List<BeforeRenderHelper.OrderBlock>.Sort
	|
	|-RVA: 0x28D55C8 Offset: 0x28D55C8 VA: 0x28D55C8
	|-List<Color32>.Sort
	|
	|-RVA: 0x28D87F4 Offset: 0x28D87F4 VA: 0x28D87F4
	|-List<Color>.Sort
	|
	|-RVA: 0x28DBE30 Offset: 0x28DBE30 VA: 0x28DBE30
	|-List<RaycastResult>.Sort
	|
	|-RVA: 0x28DF0BC Offset: 0x28DF0BC VA: 0x28DF0BC
	|-List<RenderGraphMutableResource>.Sort
	|
	|-RVA: 0x29373A0 Offset: 0x29373A0 VA: 0x29373A0
	|-List<RenderGraphResource>.Sort
	|
	|-RVA: 0x293A934 Offset: 0x293A934 VA: 0x293A934
	|-List<ContourVertex>.Sort
	|
	|-RVA: 0x293DEC8 Offset: 0x293DEC8 VA: 0x293DEC8
	|-List<ShadowUtility.Edge>.Sort
	|
	|-RVA: 0x2941000 Offset: 0x2941000 VA: 0x2941000
	|-List<GradientAlphaKey>.Sort
	|
	|-RVA: 0x2944594 Offset: 0x2944594 VA: 0x2944594
	|-List<GradientColorKey>.Sort
	|
	|-RVA: 0x2947B48 Offset: 0x2947B48 VA: 0x2947B48
	|-List<Matrix4x4>.Sort
	|
	|-RVA: 0x294AC90 Offset: 0x294AC90 VA: 0x294AC90
	|-List<Playable>.Sort
	|
	|-RVA: 0x294E048 Offset: 0x294E048 VA: 0x294E048
	|-List<PlayableBinding>.Sort
	|
	|-RVA: 0x2951274 Offset: 0x2951274 VA: 0x2951274
	|-List<Quaternion>.Sort
	|
	|-RVA: 0x297B030 Offset: 0x297B030 VA: 0x297B030
	|-List<RaycastHit2D>.Sort
	|
	|-RVA: 0x297E0B4 Offset: 0x297E0B4 VA: 0x297E0B4
	|-List<ShaderTagId>.Sort
	|
	|-RVA: 0x29811FC Offset: 0x29811FC VA: 0x29811FC
	|-List<GlyphRect>.Sort
	|
	|-RVA: 0x29847D8 Offset: 0x29847D8 VA: 0x29847D8
	|-List<AnimationOutputWeightProcessor.WeightInfo>.Sort
	|
	|-RVA: 0x2987D6C Offset: 0x2987D6C VA: 0x2987D6C
	|-List<IntervalTreeNode>.Sort
	|
	|-RVA: 0x298B300 Offset: 0x298B300 VA: 0x298B300
	|-List<IntervalTree.Entry<object>>.Sort
	|
	|-RVA: 0x298E894 Offset: 0x298E894 VA: 0x298E894
	|-List<TimeNotificationBehaviour.NotificationEntry>.Sort
	|
	|-RVA: 0x2991AEC Offset: 0x2991AEC VA: 0x2991AEC
	|-List<UICharInfo>.Sort
	|
	|-RVA: 0x2994C34 Offset: 0x2994C34 VA: 0x2994C34
	|-List<UILineInfo>.Sort
	|
	|-RVA: 0x2634D00 Offset: 0x2634D00 VA: 0x2634D00
	|-List<UIVertex>.Sort
	|
	|-RVA: 0x2638294 Offset: 0x2638294 VA: 0x2638294
	|-List<UnitySynchronizationContext.WorkRequest>.Sort
	|
	|-RVA: 0x263B3CC Offset: 0x263B3CC VA: 0x263B3CC
	|-List<Vector2>.Sort
	|
	|-RVA: 0x263E624 Offset: 0x263E624 VA: 0x263E624
	|-List<Vector3>.Sort
	|
	|-RVA: 0x2641850 Offset: 0x2641850 VA: 0x2641850
	|-List<Vector4>.Sort
	|
	|-RVA: 0x2644DE4 Offset: 0x2644DE4 VA: 0x2644DE4
	|-List<paragraph>.Sort
	*/

	// RVA: -1 Offset: -1
	public T[] ToArray() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E6A578 Offset: 0x1E6A578 VA: 0x1E6A578
	|-List<CandleChartData.CandleValue>.ToArray
	|
	|-RVA: 0x2AC6DDC Offset: 0x2AC6DDC VA: 0x2AC6DDC
	|-List<CandleChartData.SerializedCategory>.ToArray
	|-List<CinemachineComponentBase>.ToArray
	|-List<CinemachineVirtualCameraBase>.ToArray
	|-List<Invitation>.ToArray
	|-List<Player>.ToArray
	|-List<NativePlayer>.ToArray
	|-List<PlayGamesScore>.ToArray
	|-List<AggregateType>.ToArray
	|-List<CType>.ToArray
	|-List<JsonWriter.State[]>.ToArray
	|-List<InteractionTarget>.ToArray
	|-List<TableMapping.Column>.ToArray
	|-List<Dictionary<string, string>>.ToArray
	|-List<DataColumn>.ToArray
	|-List<DataRelation>.ToArray
	|-List<DataTable>.ToArray
	|-List<Enum>.ToArray
	|-List<Exception>.ToArray
	|-List<Expression>.ToArray
	|-List<ByRefUpdater>.ToArray
	|-List<DebugInfo>.ToArray
	|-List<ExceptionHandler>.ToArray
	|-List<Instruction>.ToArray
	|-List<object[]>.ToArray
	|-List<Type>.ToArray
	|-List<AppleInAppPurchaseReceipt>.ToArray
	|-List<DebugUI.Widget>.ToArray
	|-List<Score>.ToArray
	|-List<TimelineClip>.ToArray
	|-List<TrackAsset>.ToArray
	|-List<Contraction>.ToArray
	|-List<Level2Map>.ToArray
	|-List<StackFrame>.ToArray
	|-List<object>.ToArray
	|-List<Module>.ToArray
	|-List<IContextProperty>.ToArray
	|-List<string>.ToArray
	|-List<TimeZoneInfo.AdjustmentRule>.ToArray
	|
	|-RVA: 0x1E70938 Offset: 0x1E70938 VA: 0x1E70938
	|-List<DoubleVector3>.ToArray
	|
	|-RVA: 0x29DF2F0 Offset: 0x29DF2F0 VA: 0x29DF2F0
	|-List<CinemachineClearShot.Pair>.ToArray
	|
	|-RVA: 0x29F62B4 Offset: 0x29F62B4 VA: 0x29F62B4
	|-List<byte>.ToArray
	|
	|-RVA: 0x29F9328 Offset: 0x29F9328 VA: 0x29F9328
	|-List<char>.ToArray
	|
	|-RVA: 0x2AC3DEC Offset: 0x2AC3DEC VA: 0x2AC3DEC
	|-List<InterpretedFrameInfo>.ToArray
	|
	|-RVA: 0x2A5B550 Offset: 0x2A5B550 VA: 0x2A5B550
	|-List<uint>.ToArray
	|
	|-RVA: 0x28D8864 Offset: 0x28D8864 VA: 0x28D8864
	|-List<Color>.ToArray
	|
	|-RVA: 0x2941070 Offset: 0x2941070 VA: 0x2941070
	|-List<GradientAlphaKey>.ToArray
	|
	|-RVA: 0x2944604 Offset: 0x2944604 VA: 0x2944604
	|-List<GradientColorKey>.ToArray
	|
	|-RVA: 0x263B43C Offset: 0x263B43C VA: 0x263B43C
	|-List<Vector2>.ToArray
	|
	|-RVA: 0x263E694 Offset: 0x263E694 VA: 0x263E694
	|-List<Vector3>.ToArray
	|
	|-RVA: 0x26418C0 Offset: 0x26418C0 VA: 0x26418C0
	|-List<Vector4>.ToArray
	|
	|-RVA: 0x1E63EA0 Offset: 0x1E63EA0 VA: 0x1E63EA0
	|-List<BidStackData>.ToArray
	|
	|-RVA: 0x1E66FE8 Offset: 0x1E66FE8 VA: 0x1E66FE8
	|-List<ButtonInfo>.ToArray
	|
	|-RVA: 0x1E6D6B4 Offset: 0x1E6D6B4 VA: 0x1E6D6B4
	|-List<DoubleVector2>.ToArray
	|
	|-RVA: 0x29D60C0 Offset: 0x29D60C0 VA: 0x29D60C0
	|-List<MixedSeriesGenericValue>.ToArray
	|
	|-RVA: 0x29D9134 Offset: 0x29D9134 VA: 0x29D9134
	|-List<ChosenLeague.ClubValue>.ToArray
	|
	|-RVA: 0x29DC27C Offset: 0x29DC27C VA: 0x29DC27C
	|-List<CameraState.CustomBlendable>.ToArray
	|
	|-RVA: 0x29E2364 Offset: 0x29E2364 VA: 0x29E2364
	|-List<CinemachineStateDrivenCamera.HashPair>.ToArray
	|
	|-RVA: 0x29E55CC Offset: 0x29E55CC VA: 0x29E55CC
	|-List<CupTeamsInfo>.ToArray
	|
	|-RVA: 0x29E8B5C Offset: 0x29E8B5C VA: 0x29E8B5C
	|-List<GifImageDesc>.ToArray
	|
	|-RVA: 0x29EBBD0 Offset: 0x29EBBD0 VA: 0x29EBBD0
	|-List<LeagueWeekNumInfo>.ToArray
	|
	|-RVA: 0x29EF164 Offset: 0x29EF164 VA: 0x29EF164
	|-List<JsonPosition>.ToArray
	|
	|-RVA: 0x29B8D58 Offset: 0x29B8D58 VA: 0x29B8D58
	|-List<StructMultiKey<object, object>>.ToArray
	|
	|-RVA: 0x29BC2EC Offset: 0x29BC2EC VA: 0x29BC2EC
	|-List<BIHNode>.ToArray
	|
	|-RVA: 0x29BF8A0 Offset: 0x29BF8A0 VA: 0x29BF8A0
	|-List<DFNode>.ToArray
	|
	|-RVA: 0x29C2914 Offset: 0x29C2914 VA: 0x29C2914
	|-List<HalfEdgeMesh.Face>.ToArray
	|
	|-RVA: 0x29C5EA8 Offset: 0x29C5EA8 VA: 0x29C5EA8
	|-List<HalfEdgeMesh.HalfEdge>.ToArray
	|
	|-RVA: 0x29C943C Offset: 0x29C943C VA: 0x29C943C
	|-List<HalfEdgeMesh.Vertex>.ToArray
	|
	|-RVA: 0x29CC584 Offset: 0x29CC584 VA: 0x29CC584
	|-List<StructuralConstraint>.ToArray
	|
	|-RVA: 0x29CF93C Offset: 0x29CF93C VA: 0x29CF93C
	|-List<PlayerConcernDebug.ClubConcernCount>.ToArray
	|
	|-RVA: 0x29D2A84 Offset: 0x29D2A84 VA: 0x29D2A84
	|-List<SQLiteConnection.IndexedColumn>.ToArray
	|
	|-RVA: 0x29F3220 Offset: 0x29F3220 VA: 0x29F3220
	|-List<bool>.ToArray
	|
	|-RVA: 0x29FC470 Offset: 0x29FC470 VA: 0x29FC470
	|-List<DictionaryEntry>.ToArray
	|
	|-RVA: 0x29FF5B8 Offset: 0x29FF5B8 VA: 0x29FF5B8
	|-List<KeyValuePair<DateTime, object>>.ToArray
	|
	|-RVA: 0x2A02700 Offset: 0x2A02700 VA: 0x2A02700
	|-List<KeyValuePair<short, object>>.ToArray
	|
	|-RVA: 0x2A05774 Offset: 0x2A05774 VA: 0x2A05774
	|-List<KeyValuePair<int, byte>>.ToArray
	|
	|-RVA: 0x2A088BC Offset: 0x2A088BC VA: 0x2A088BC
	|-List<KeyValuePair<int, DateTime>>.ToArray
	|
	|-RVA: 0x2A0B930 Offset: 0x2A0B930 VA: 0x2A0B930
	|-List<KeyValuePair<int, short>>.ToArray
	|
	|-RVA: 0x2954358 Offset: 0x2954358 VA: 0x2954358
	|-List<KeyValuePair<int, int>>.ToArray
	|
	|-RVA: 0x29574A0 Offset: 0x29574A0 VA: 0x29574A0
	|-List<KeyValuePair<int, object>>.ToArray
	|
	|-RVA: 0x295A514 Offset: 0x295A514 VA: 0x295A514
	|-List<KeyValuePair<int, float>>.ToArray
	|
	|-RVA: 0x295D65C Offset: 0x295D65C VA: 0x295D65C
	|-List<KeyValuePair<object, object>>.ToArray
	|
	|-RVA: 0x29607A4 Offset: 0x29607A4 VA: 0x29607A4
	|-List<KeyValuePair<object, float>>.ToArray
	|
	|-RVA: 0x2963818 Offset: 0x2963818 VA: 0x2963818
	|-List<KeyValuePair<float, int>>.ToArray
	|
	|-RVA: 0x296688C Offset: 0x296688C VA: 0x296688C
	|-List<DateTime>.ToArray
	|
	|-RVA: 0x29699D4 Offset: 0x29699D4 VA: 0x29699D4
	|-List<DateTimeOffset>.ToArray
	|
	|-RVA: 0x296CB1C Offset: 0x296CB1C VA: 0x296CB1C
	|-List<Decimal>.ToArray
	|
	|-RVA: 0x2AAE918 Offset: 0x2AAE918 VA: 0x2AAE918
	|-List<double>.ToArray
	|
	|-RVA: 0x2AB1A60 Offset: 0x2AB1A60 VA: 0x2AB1A60
	|-List<ZipGenericExtraField>.ToArray
	|
	|-RVA: 0x2AB4AD4 Offset: 0x2AB4AD4 VA: 0x2AB4AD4
	|-List<short>.ToArray
	|
	|-RVA: 0x2AB7B48 Offset: 0x2AB7B48 VA: 0x2AB7B48
	|-List<int>.ToArray
	|
	|-RVA: 0x2ABABBC Offset: 0x2ABABBC VA: 0x2ABABBC
	|-List<Int32Enum>.ToArray
	|
	|-RVA: 0x2ABDC30 Offset: 0x2ABDC30 VA: 0x2ABDC30
	|-List<long>.ToArray
	|
	|-RVA: 0x2AC0CA4 Offset: 0x2AC0CA4 VA: 0x2AC0CA4
	|-List<IntPtr>.ToArray
	|
	|-RVA: 0x2A4F354 Offset: 0x2A4F354 VA: 0x2A4F354
	|-List<sbyte>.ToArray
	|
	|-RVA: 0x2A523F4 Offset: 0x2A523F4 VA: 0x2A523F4
	|-List<float>.ToArray
	|
	|-RVA: 0x2A55468 Offset: 0x2A55468 VA: 0x2A55468
	|-List<TimeSpan>.ToArray
	|
	|-RVA: 0x2A584DC Offset: 0x2A584DC VA: 0x2A584DC
	|-List<ushort>.ToArray
	|
	|-RVA: 0x2A5E5C4 Offset: 0x2A5E5C4 VA: 0x2A5E5C4
	|-List<ulong>.ToArray
	|
	|-RVA: 0x2A6170C Offset: 0x2A6170C VA: 0x2A6170C
	|-List<ValueTuple<int, object>>.ToArray
	|
	|-RVA: 0x2A64CA0 Offset: 0x2A64CA0 VA: 0x2A64CA0
	|-List<ValueTuple<object, ValueTuple<object, int>>>.ToArray
	|
	|-RVA: 0x2A67DE8 Offset: 0x2A67DE8 VA: 0x2A67DE8
	|-List<RangePositionInfo>.ToArray
	|
	|-RVA: 0x28C57D0 Offset: 0x28C57D0 VA: 0x28C57D0
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.ToArray
	|
	|-RVA: 0x28C8D84 Offset: 0x28C8D84 VA: 0x28C8D84
	|-List<TexturePacker.SpriteData>.ToArray
	|
	|-RVA: 0x28CC3F8 Offset: 0x28CC3F8 VA: 0x28CC3F8
	|-List<Settings.NotificationProfile>.ToArray
	|
	|-RVA: 0x28CF46C Offset: 0x28CF46C VA: 0x28CF46C
	|-List<AnimatorClipInfo>.ToArray
	|
	|-RVA: 0x28D25B4 Offset: 0x28D25B4 VA: 0x28D25B4
	|-List<BeforeRenderHelper.OrderBlock>.ToArray
	|
	|-RVA: 0x28D5638 Offset: 0x28D5638 VA: 0x28D5638
	|-List<Color32>.ToArray
	|
	|-RVA: 0x28DBEA0 Offset: 0x28DBEA0 VA: 0x28DBEA0
	|-List<RaycastResult>.ToArray
	|
	|-RVA: 0x28DF12C Offset: 0x28DF12C VA: 0x28DF12C
	|-List<RenderGraphMutableResource>.ToArray
	|
	|-RVA: 0x2937410 Offset: 0x2937410 VA: 0x2937410
	|-List<RenderGraphResource>.ToArray
	|
	|-RVA: 0x293A9A4 Offset: 0x293A9A4 VA: 0x293A9A4
	|-List<ContourVertex>.ToArray
	|
	|-RVA: 0x293DF38 Offset: 0x293DF38 VA: 0x293DF38
	|-List<ShadowUtility.Edge>.ToArray
	|
	|-RVA: 0x2947BB8 Offset: 0x2947BB8 VA: 0x2947BB8
	|-List<Matrix4x4>.ToArray
	|
	|-RVA: 0x294AD00 Offset: 0x294AD00 VA: 0x294AD00
	|-List<Playable>.ToArray
	|
	|-RVA: 0x294E0B8 Offset: 0x294E0B8 VA: 0x294E0B8
	|-List<PlayableBinding>.ToArray
	|
	|-RVA: 0x29512E4 Offset: 0x29512E4 VA: 0x29512E4
	|-List<Quaternion>.ToArray
	|
	|-RVA: 0x297B0A0 Offset: 0x297B0A0 VA: 0x297B0A0
	|-List<RaycastHit2D>.ToArray
	|
	|-RVA: 0x297E124 Offset: 0x297E124 VA: 0x297E124
	|-List<ShaderTagId>.ToArray
	|
	|-RVA: 0x298126C Offset: 0x298126C VA: 0x298126C
	|-List<GlyphRect>.ToArray
	|
	|-RVA: 0x2984848 Offset: 0x2984848 VA: 0x2984848
	|-List<AnimationOutputWeightProcessor.WeightInfo>.ToArray
	|
	|-RVA: 0x2987DDC Offset: 0x2987DDC VA: 0x2987DDC
	|-List<IntervalTreeNode>.ToArray
	|
	|-RVA: 0x298B370 Offset: 0x298B370 VA: 0x298B370
	|-List<IntervalTree.Entry<object>>.ToArray
	|
	|-RVA: 0x298E904 Offset: 0x298E904 VA: 0x298E904
	|-List<TimeNotificationBehaviour.NotificationEntry>.ToArray
	|
	|-RVA: 0x2991B5C Offset: 0x2991B5C VA: 0x2991B5C
	|-List<UICharInfo>.ToArray
	|
	|-RVA: 0x2994CA4 Offset: 0x2994CA4 VA: 0x2994CA4
	|-List<UILineInfo>.ToArray
	|
	|-RVA: 0x2634D70 Offset: 0x2634D70 VA: 0x2634D70
	|-List<UIVertex>.ToArray
	|
	|-RVA: 0x2638304 Offset: 0x2638304 VA: 0x2638304
	|-List<UnitySynchronizationContext.WorkRequest>.ToArray
	|
	|-RVA: 0x2644E54 Offset: 0x2644E54 VA: 0x2644E54
	|-List<paragraph>.ToArray
	*/

	// RVA: -1 Offset: -1
	public void TrimExcess() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E63F18 Offset: 0x1E63F18 VA: 0x1E63F18
	|-List<BidStackData>.TrimExcess
	|
	|-RVA: 0x1E67060 Offset: 0x1E67060 VA: 0x1E67060
	|-List<ButtonInfo>.TrimExcess
	|
	|-RVA: 0x1E6A5F0 Offset: 0x1E6A5F0 VA: 0x1E6A5F0
	|-List<CandleChartData.CandleValue>.TrimExcess
	|
	|-RVA: 0x1E6D72C Offset: 0x1E6D72C VA: 0x1E6D72C
	|-List<DoubleVector2>.TrimExcess
	|
	|-RVA: 0x1E709B0 Offset: 0x1E709B0 VA: 0x1E709B0
	|-List<DoubleVector3>.TrimExcess
	|
	|-RVA: 0x29D6138 Offset: 0x29D6138 VA: 0x29D6138
	|-List<MixedSeriesGenericValue>.TrimExcess
	|
	|-RVA: 0x29D91AC Offset: 0x29D91AC VA: 0x29D91AC
	|-List<ChosenLeague.ClubValue>.TrimExcess
	|
	|-RVA: 0x29DC2F4 Offset: 0x29DC2F4 VA: 0x29DC2F4
	|-List<CameraState.CustomBlendable>.TrimExcess
	|
	|-RVA: 0x29DF368 Offset: 0x29DF368 VA: 0x29DF368
	|-List<CinemachineClearShot.Pair>.TrimExcess
	|
	|-RVA: 0x29E23DC Offset: 0x29E23DC VA: 0x29E23DC
	|-List<CinemachineStateDrivenCamera.HashPair>.TrimExcess
	|
	|-RVA: 0x29E5644 Offset: 0x29E5644 VA: 0x29E5644
	|-List<CupTeamsInfo>.TrimExcess
	|
	|-RVA: 0x29E8BD4 Offset: 0x29E8BD4 VA: 0x29E8BD4
	|-List<GifImageDesc>.TrimExcess
	|
	|-RVA: 0x29EBC48 Offset: 0x29EBC48 VA: 0x29EBC48
	|-List<LeagueWeekNumInfo>.TrimExcess
	|
	|-RVA: 0x29EF1DC Offset: 0x29EF1DC VA: 0x29EF1DC
	|-List<JsonPosition>.TrimExcess
	|
	|-RVA: 0x29B8DD0 Offset: 0x29B8DD0 VA: 0x29B8DD0
	|-List<StructMultiKey<object, object>>.TrimExcess
	|
	|-RVA: 0x29BC364 Offset: 0x29BC364 VA: 0x29BC364
	|-List<BIHNode>.TrimExcess
	|
	|-RVA: 0x29BF918 Offset: 0x29BF918 VA: 0x29BF918
	|-List<DFNode>.TrimExcess
	|
	|-RVA: 0x29C298C Offset: 0x29C298C VA: 0x29C298C
	|-List<HalfEdgeMesh.Face>.TrimExcess
	|
	|-RVA: 0x29C5F20 Offset: 0x29C5F20 VA: 0x29C5F20
	|-List<HalfEdgeMesh.HalfEdge>.TrimExcess
	|
	|-RVA: 0x29C94B4 Offset: 0x29C94B4 VA: 0x29C94B4
	|-List<HalfEdgeMesh.Vertex>.TrimExcess
	|
	|-RVA: 0x29CC5FC Offset: 0x29CC5FC VA: 0x29CC5FC
	|-List<StructuralConstraint>.TrimExcess
	|
	|-RVA: 0x29CF9B4 Offset: 0x29CF9B4 VA: 0x29CF9B4
	|-List<PlayerConcernDebug.ClubConcernCount>.TrimExcess
	|
	|-RVA: 0x29D2AFC Offset: 0x29D2AFC VA: 0x29D2AFC
	|-List<SQLiteConnection.IndexedColumn>.TrimExcess
	|
	|-RVA: 0x29F3298 Offset: 0x29F3298 VA: 0x29F3298
	|-List<bool>.TrimExcess
	|
	|-RVA: 0x29F632C Offset: 0x29F632C VA: 0x29F632C
	|-List<byte>.TrimExcess
	|
	|-RVA: 0x29F93A0 Offset: 0x29F93A0 VA: 0x29F93A0
	|-List<char>.TrimExcess
	|
	|-RVA: 0x29FC4E8 Offset: 0x29FC4E8 VA: 0x29FC4E8
	|-List<DictionaryEntry>.TrimExcess
	|
	|-RVA: 0x29FF630 Offset: 0x29FF630 VA: 0x29FF630
	|-List<KeyValuePair<DateTime, object>>.TrimExcess
	|
	|-RVA: 0x2A02778 Offset: 0x2A02778 VA: 0x2A02778
	|-List<KeyValuePair<short, object>>.TrimExcess
	|
	|-RVA: 0x2A057EC Offset: 0x2A057EC VA: 0x2A057EC
	|-List<KeyValuePair<int, byte>>.TrimExcess
	|
	|-RVA: 0x2A08934 Offset: 0x2A08934 VA: 0x2A08934
	|-List<KeyValuePair<int, DateTime>>.TrimExcess
	|
	|-RVA: 0x2A0B9A8 Offset: 0x2A0B9A8 VA: 0x2A0B9A8
	|-List<KeyValuePair<int, short>>.TrimExcess
	|
	|-RVA: 0x29543D0 Offset: 0x29543D0 VA: 0x29543D0
	|-List<KeyValuePair<int, int>>.TrimExcess
	|
	|-RVA: 0x2957518 Offset: 0x2957518 VA: 0x2957518
	|-List<KeyValuePair<int, object>>.TrimExcess
	|
	|-RVA: 0x295A58C Offset: 0x295A58C VA: 0x295A58C
	|-List<KeyValuePair<int, float>>.TrimExcess
	|
	|-RVA: 0x295D6D4 Offset: 0x295D6D4 VA: 0x295D6D4
	|-List<KeyValuePair<object, object>>.TrimExcess
	|
	|-RVA: 0x296081C Offset: 0x296081C VA: 0x296081C
	|-List<KeyValuePair<object, float>>.TrimExcess
	|
	|-RVA: 0x2963890 Offset: 0x2963890 VA: 0x2963890
	|-List<KeyValuePair<float, int>>.TrimExcess
	|
	|-RVA: 0x2966904 Offset: 0x2966904 VA: 0x2966904
	|-List<DateTime>.TrimExcess
	|
	|-RVA: 0x2969A4C Offset: 0x2969A4C VA: 0x2969A4C
	|-List<DateTimeOffset>.TrimExcess
	|
	|-RVA: 0x296CB94 Offset: 0x296CB94 VA: 0x296CB94
	|-List<Decimal>.TrimExcess
	|
	|-RVA: 0x2AAE990 Offset: 0x2AAE990 VA: 0x2AAE990
	|-List<double>.TrimExcess
	|
	|-RVA: 0x2AB1AD8 Offset: 0x2AB1AD8 VA: 0x2AB1AD8
	|-List<ZipGenericExtraField>.TrimExcess
	|
	|-RVA: 0x2AB4B4C Offset: 0x2AB4B4C VA: 0x2AB4B4C
	|-List<short>.TrimExcess
	|
	|-RVA: 0x2AB7BC0 Offset: 0x2AB7BC0 VA: 0x2AB7BC0
	|-List<int>.TrimExcess
	|
	|-RVA: 0x2ABAC34 Offset: 0x2ABAC34 VA: 0x2ABAC34
	|-List<Int32Enum>.TrimExcess
	|
	|-RVA: 0x2ABDCA8 Offset: 0x2ABDCA8 VA: 0x2ABDCA8
	|-List<long>.TrimExcess
	|
	|-RVA: 0x2AC0D1C Offset: 0x2AC0D1C VA: 0x2AC0D1C
	|-List<IntPtr>.TrimExcess
	|
	|-RVA: 0x2AC3E64 Offset: 0x2AC3E64 VA: 0x2AC3E64
	|-List<InterpretedFrameInfo>.TrimExcess
	|
	|-RVA: 0x2AC6E54 Offset: 0x2AC6E54 VA: 0x2AC6E54
	|-List<object>.TrimExcess
	|-List<WeakReference>.TrimExcess
	|
	|-RVA: 0x2A4F3CC Offset: 0x2A4F3CC VA: 0x2A4F3CC
	|-List<sbyte>.TrimExcess
	|
	|-RVA: 0x2A5246C Offset: 0x2A5246C VA: 0x2A5246C
	|-List<float>.TrimExcess
	|
	|-RVA: 0x2A554E0 Offset: 0x2A554E0 VA: 0x2A554E0
	|-List<TimeSpan>.TrimExcess
	|
	|-RVA: 0x2A58554 Offset: 0x2A58554 VA: 0x2A58554
	|-List<ushort>.TrimExcess
	|
	|-RVA: 0x2A5B5C8 Offset: 0x2A5B5C8 VA: 0x2A5B5C8
	|-List<uint>.TrimExcess
	|
	|-RVA: 0x2A5E63C Offset: 0x2A5E63C VA: 0x2A5E63C
	|-List<ulong>.TrimExcess
	|
	|-RVA: 0x2A61784 Offset: 0x2A61784 VA: 0x2A61784
	|-List<ValueTuple<int, object>>.TrimExcess
	|
	|-RVA: 0x2A64D18 Offset: 0x2A64D18 VA: 0x2A64D18
	|-List<ValueTuple<object, ValueTuple<object, int>>>.TrimExcess
	|
	|-RVA: 0x2A67E60 Offset: 0x2A67E60 VA: 0x2A67E60
	|-List<RangePositionInfo>.TrimExcess
	|
	|-RVA: 0x28C5848 Offset: 0x28C5848 VA: 0x28C5848
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>.TrimExcess
	|
	|-RVA: 0x28C8DFC Offset: 0x28C8DFC VA: 0x28C8DFC
	|-List<TexturePacker.SpriteData>.TrimExcess
	|
	|-RVA: 0x28CC470 Offset: 0x28CC470 VA: 0x28CC470
	|-List<Settings.NotificationProfile>.TrimExcess
	|
	|-RVA: 0x28CF4E4 Offset: 0x28CF4E4 VA: 0x28CF4E4
	|-List<AnimatorClipInfo>.TrimExcess
	|
	|-RVA: 0x28D262C Offset: 0x28D262C VA: 0x28D262C
	|-List<BeforeRenderHelper.OrderBlock>.TrimExcess
	|
	|-RVA: 0x28D56B0 Offset: 0x28D56B0 VA: 0x28D56B0
	|-List<Color32>.TrimExcess
	|
	|-RVA: 0x28D88DC Offset: 0x28D88DC VA: 0x28D88DC
	|-List<Color>.TrimExcess
	|
	|-RVA: 0x28DBF18 Offset: 0x28DBF18 VA: 0x28DBF18
	|-List<RaycastResult>.TrimExcess
	|
	|-RVA: 0x28DF1A4 Offset: 0x28DF1A4 VA: 0x28DF1A4
	|-List<RenderGraphMutableResource>.TrimExcess
	|
	|-RVA: 0x2937488 Offset: 0x2937488 VA: 0x2937488
	|-List<RenderGraphResource>.TrimExcess
	|
	|-RVA: 0x293AA1C Offset: 0x293AA1C VA: 0x293AA1C
	|-List<ContourVertex>.TrimExcess
	|
	|-RVA: 0x293DFB0 Offset: 0x293DFB0 VA: 0x293DFB0
	|-List<ShadowUtility.Edge>.TrimExcess
	|
	|-RVA: 0x29410E8 Offset: 0x29410E8 VA: 0x29410E8
	|-List<GradientAlphaKey>.TrimExcess
	|
	|-RVA: 0x294467C Offset: 0x294467C VA: 0x294467C
	|-List<GradientColorKey>.TrimExcess
	|
	|-RVA: 0x2947C30 Offset: 0x2947C30 VA: 0x2947C30
	|-List<Matrix4x4>.TrimExcess
	|
	|-RVA: 0x294AD78 Offset: 0x294AD78 VA: 0x294AD78
	|-List<Playable>.TrimExcess
	|
	|-RVA: 0x294E130 Offset: 0x294E130 VA: 0x294E130
	|-List<PlayableBinding>.TrimExcess
	|
	|-RVA: 0x295135C Offset: 0x295135C VA: 0x295135C
	|-List<Quaternion>.TrimExcess
	|
	|-RVA: 0x297B118 Offset: 0x297B118 VA: 0x297B118
	|-List<RaycastHit2D>.TrimExcess
	|
	|-RVA: 0x297E19C Offset: 0x297E19C VA: 0x297E19C
	|-List<ShaderTagId>.TrimExcess
	|
	|-RVA: 0x29812E4 Offset: 0x29812E4 VA: 0x29812E4
	|-List<GlyphRect>.TrimExcess
	|
	|-RVA: 0x29848C0 Offset: 0x29848C0 VA: 0x29848C0
	|-List<AnimationOutputWeightProcessor.WeightInfo>.TrimExcess
	|
	|-RVA: 0x2987E54 Offset: 0x2987E54 VA: 0x2987E54
	|-List<IntervalTreeNode>.TrimExcess
	|
	|-RVA: 0x298B3E8 Offset: 0x298B3E8 VA: 0x298B3E8
	|-List<IntervalTree.Entry<object>>.TrimExcess
	|
	|-RVA: 0x298E97C Offset: 0x298E97C VA: 0x298E97C
	|-List<TimeNotificationBehaviour.NotificationEntry>.TrimExcess
	|
	|-RVA: 0x2991BD4 Offset: 0x2991BD4 VA: 0x2991BD4
	|-List<UICharInfo>.TrimExcess
	|
	|-RVA: 0x2994D1C Offset: 0x2994D1C VA: 0x2994D1C
	|-List<UILineInfo>.TrimExcess
	|
	|-RVA: 0x2634DE8 Offset: 0x2634DE8 VA: 0x2634DE8
	|-List<UIVertex>.TrimExcess
	|
	|-RVA: 0x263837C Offset: 0x263837C VA: 0x263837C
	|-List<UnitySynchronizationContext.WorkRequest>.TrimExcess
	|
	|-RVA: 0x263B4B4 Offset: 0x263B4B4 VA: 0x263B4B4
	|-List<Vector2>.TrimExcess
	|
	|-RVA: 0x263E70C Offset: 0x263E70C VA: 0x263E70C
	|-List<Vector3>.TrimExcess
	|
	|-RVA: 0x2641938 Offset: 0x2641938 VA: 0x2641938
	|-List<Vector4>.TrimExcess
	|
	|-RVA: 0x2644ECC Offset: 0x2644ECC VA: 0x2644ECC
	|-List<paragraph>.TrimExcess
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1E63F6C Offset: 0x1E63F6C VA: 0x1E63F6C
	|-List<BidStackData>..cctor
	|
	|-RVA: 0x1E670B4 Offset: 0x1E670B4 VA: 0x1E670B4
	|-List<ButtonInfo>..cctor
	|
	|-RVA: 0x1E6A644 Offset: 0x1E6A644 VA: 0x1E6A644
	|-List<CandleChartData.CandleValue>..cctor
	|
	|-RVA: 0x1E6D780 Offset: 0x1E6D780 VA: 0x1E6D780
	|-List<DoubleVector2>..cctor
	|
	|-RVA: 0x1E70A04 Offset: 0x1E70A04 VA: 0x1E70A04
	|-List<DoubleVector3>..cctor
	|
	|-RVA: 0x29D618C Offset: 0x29D618C VA: 0x29D618C
	|-List<MixedSeriesGenericValue>..cctor
	|
	|-RVA: 0x29D9200 Offset: 0x29D9200 VA: 0x29D9200
	|-List<ChosenLeague.ClubValue>..cctor
	|
	|-RVA: 0x29DC348 Offset: 0x29DC348 VA: 0x29DC348
	|-List<CameraState.CustomBlendable>..cctor
	|
	|-RVA: 0x29DF3BC Offset: 0x29DF3BC VA: 0x29DF3BC
	|-List<CinemachineClearShot.Pair>..cctor
	|
	|-RVA: 0x29E2430 Offset: 0x29E2430 VA: 0x29E2430
	|-List<CinemachineStateDrivenCamera.HashPair>..cctor
	|
	|-RVA: 0x29E5698 Offset: 0x29E5698 VA: 0x29E5698
	|-List<CupTeamsInfo>..cctor
	|
	|-RVA: 0x29E8C28 Offset: 0x29E8C28 VA: 0x29E8C28
	|-List<GifImageDesc>..cctor
	|
	|-RVA: 0x29EBC9C Offset: 0x29EBC9C VA: 0x29EBC9C
	|-List<LeagueWeekNumInfo>..cctor
	|
	|-RVA: 0x29EF230 Offset: 0x29EF230 VA: 0x29EF230
	|-List<JsonPosition>..cctor
	|
	|-RVA: 0x29B8E24 Offset: 0x29B8E24 VA: 0x29B8E24
	|-List<StructMultiKey<object, object>>..cctor
	|
	|-RVA: 0x29BC3B8 Offset: 0x29BC3B8 VA: 0x29BC3B8
	|-List<BIHNode>..cctor
	|
	|-RVA: 0x29BF96C Offset: 0x29BF96C VA: 0x29BF96C
	|-List<DFNode>..cctor
	|
	|-RVA: 0x29C29E0 Offset: 0x29C29E0 VA: 0x29C29E0
	|-List<HalfEdgeMesh.Face>..cctor
	|
	|-RVA: 0x29C5F74 Offset: 0x29C5F74 VA: 0x29C5F74
	|-List<HalfEdgeMesh.HalfEdge>..cctor
	|
	|-RVA: 0x29C9508 Offset: 0x29C9508 VA: 0x29C9508
	|-List<HalfEdgeMesh.Vertex>..cctor
	|
	|-RVA: 0x29CC650 Offset: 0x29CC650 VA: 0x29CC650
	|-List<StructuralConstraint>..cctor
	|
	|-RVA: 0x29CFA08 Offset: 0x29CFA08 VA: 0x29CFA08
	|-List<PlayerConcernDebug.ClubConcernCount>..cctor
	|
	|-RVA: 0x29D2B50 Offset: 0x29D2B50 VA: 0x29D2B50
	|-List<SQLiteConnection.IndexedColumn>..cctor
	|
	|-RVA: 0x29F32EC Offset: 0x29F32EC VA: 0x29F32EC
	|-List<bool>..cctor
	|
	|-RVA: 0x29F6380 Offset: 0x29F6380 VA: 0x29F6380
	|-List<byte>..cctor
	|
	|-RVA: 0x29F93F4 Offset: 0x29F93F4 VA: 0x29F93F4
	|-List<char>..cctor
	|
	|-RVA: 0x29FC53C Offset: 0x29FC53C VA: 0x29FC53C
	|-List<DictionaryEntry>..cctor
	|
	|-RVA: 0x29FF684 Offset: 0x29FF684 VA: 0x29FF684
	|-List<KeyValuePair<DateTime, object>>..cctor
	|
	|-RVA: 0x2A027CC Offset: 0x2A027CC VA: 0x2A027CC
	|-List<KeyValuePair<short, object>>..cctor
	|
	|-RVA: 0x2A05840 Offset: 0x2A05840 VA: 0x2A05840
	|-List<KeyValuePair<int, byte>>..cctor
	|
	|-RVA: 0x2A08988 Offset: 0x2A08988 VA: 0x2A08988
	|-List<KeyValuePair<int, DateTime>>..cctor
	|
	|-RVA: 0x2A0B9FC Offset: 0x2A0B9FC VA: 0x2A0B9FC
	|-List<KeyValuePair<int, short>>..cctor
	|
	|-RVA: 0x2954424 Offset: 0x2954424 VA: 0x2954424
	|-List<KeyValuePair<int, int>>..cctor
	|
	|-RVA: 0x295756C Offset: 0x295756C VA: 0x295756C
	|-List<KeyValuePair<int, object>>..cctor
	|
	|-RVA: 0x295A5E0 Offset: 0x295A5E0 VA: 0x295A5E0
	|-List<KeyValuePair<int, float>>..cctor
	|
	|-RVA: 0x295D728 Offset: 0x295D728 VA: 0x295D728
	|-List<KeyValuePair<object, object>>..cctor
	|
	|-RVA: 0x2960870 Offset: 0x2960870 VA: 0x2960870
	|-List<KeyValuePair<object, float>>..cctor
	|
	|-RVA: 0x29638E4 Offset: 0x29638E4 VA: 0x29638E4
	|-List<KeyValuePair<float, int>>..cctor
	|
	|-RVA: 0x2966958 Offset: 0x2966958 VA: 0x2966958
	|-List<DateTime>..cctor
	|
	|-RVA: 0x2969AA0 Offset: 0x2969AA0 VA: 0x2969AA0
	|-List<DateTimeOffset>..cctor
	|
	|-RVA: 0x296CBE8 Offset: 0x296CBE8 VA: 0x296CBE8
	|-List<Decimal>..cctor
	|
	|-RVA: 0x2AAE9E4 Offset: 0x2AAE9E4 VA: 0x2AAE9E4
	|-List<double>..cctor
	|
	|-RVA: 0x2AB1B2C Offset: 0x2AB1B2C VA: 0x2AB1B2C
	|-List<ZipGenericExtraField>..cctor
	|
	|-RVA: 0x2AB4BA0 Offset: 0x2AB4BA0 VA: 0x2AB4BA0
	|-List<short>..cctor
	|
	|-RVA: 0x2AB7C14 Offset: 0x2AB7C14 VA: 0x2AB7C14
	|-List<int>..cctor
	|
	|-RVA: 0x2ABAC88 Offset: 0x2ABAC88 VA: 0x2ABAC88
	|-List<Int32Enum>..cctor
	|
	|-RVA: 0x2ABDCFC Offset: 0x2ABDCFC VA: 0x2ABDCFC
	|-List<long>..cctor
	|
	|-RVA: 0x2AC0D70 Offset: 0x2AC0D70 VA: 0x2AC0D70
	|-List<IntPtr>..cctor
	|
	|-RVA: 0x2AC3EB8 Offset: 0x2AC3EB8 VA: 0x2AC3EB8
	|-List<InterpretedFrameInfo>..cctor
	|
	|-RVA: 0x2AC6EA8 Offset: 0x2AC6EA8 VA: 0x2AC6EA8
	|-List<object>..cctor
	|
	|-RVA: 0x2A4F420 Offset: 0x2A4F420 VA: 0x2A4F420
	|-List<sbyte>..cctor
	|
	|-RVA: 0x2A524C0 Offset: 0x2A524C0 VA: 0x2A524C0
	|-List<float>..cctor
	|
	|-RVA: 0x2A55534 Offset: 0x2A55534 VA: 0x2A55534
	|-List<TimeSpan>..cctor
	|
	|-RVA: 0x2A585A8 Offset: 0x2A585A8 VA: 0x2A585A8
	|-List<ushort>..cctor
	|
	|-RVA: 0x2A5B61C Offset: 0x2A5B61C VA: 0x2A5B61C
	|-List<uint>..cctor
	|
	|-RVA: 0x2A5E690 Offset: 0x2A5E690 VA: 0x2A5E690
	|-List<ulong>..cctor
	|
	|-RVA: 0x2A617D8 Offset: 0x2A617D8 VA: 0x2A617D8
	|-List<ValueTuple<int, object>>..cctor
	|
	|-RVA: 0x2A64D6C Offset: 0x2A64D6C VA: 0x2A64D6C
	|-List<ValueTuple<object, ValueTuple<object, int>>>..cctor
	|
	|-RVA: 0x2A67EB4 Offset: 0x2A67EB4 VA: 0x2A67EB4
	|-List<RangePositionInfo>..cctor
	|
	|-RVA: 0x28C589C Offset: 0x28C589C VA: 0x28C589C
	|-List<XmlSchemaObjectTable.XmlSchemaObjectEntry>..cctor
	|
	|-RVA: 0x28C8E50 Offset: 0x28C8E50 VA: 0x28C8E50
	|-List<TexturePacker.SpriteData>..cctor
	|
	|-RVA: 0x28CC4C4 Offset: 0x28CC4C4 VA: 0x28CC4C4
	|-List<Settings.NotificationProfile>..cctor
	|
	|-RVA: 0x28CF538 Offset: 0x28CF538 VA: 0x28CF538
	|-List<AnimatorClipInfo>..cctor
	|
	|-RVA: 0x28D2680 Offset: 0x28D2680 VA: 0x28D2680
	|-List<BeforeRenderHelper.OrderBlock>..cctor
	|
	|-RVA: 0x28D5704 Offset: 0x28D5704 VA: 0x28D5704
	|-List<Color32>..cctor
	|
	|-RVA: 0x28D8930 Offset: 0x28D8930 VA: 0x28D8930
	|-List<Color>..cctor
	|
	|-RVA: 0x28DBF6C Offset: 0x28DBF6C VA: 0x28DBF6C
	|-List<RaycastResult>..cctor
	|
	|-RVA: 0x28DF1F8 Offset: 0x28DF1F8 VA: 0x28DF1F8
	|-List<RenderGraphMutableResource>..cctor
	|
	|-RVA: 0x29374DC Offset: 0x29374DC VA: 0x29374DC
	|-List<RenderGraphResource>..cctor
	|
	|-RVA: 0x293AA70 Offset: 0x293AA70 VA: 0x293AA70
	|-List<ContourVertex>..cctor
	|
	|-RVA: 0x293E004 Offset: 0x293E004 VA: 0x293E004
	|-List<ShadowUtility.Edge>..cctor
	|
	|-RVA: 0x294113C Offset: 0x294113C VA: 0x294113C
	|-List<GradientAlphaKey>..cctor
	|
	|-RVA: 0x29446D0 Offset: 0x29446D0 VA: 0x29446D0
	|-List<GradientColorKey>..cctor
	|
	|-RVA: 0x2947C84 Offset: 0x2947C84 VA: 0x2947C84
	|-List<Matrix4x4>..cctor
	|
	|-RVA: 0x294ADCC Offset: 0x294ADCC VA: 0x294ADCC
	|-List<Playable>..cctor
	|
	|-RVA: 0x294E184 Offset: 0x294E184 VA: 0x294E184
	|-List<PlayableBinding>..cctor
	|
	|-RVA: 0x29513B0 Offset: 0x29513B0 VA: 0x29513B0
	|-List<Quaternion>..cctor
	|
	|-RVA: 0x297B16C Offset: 0x297B16C VA: 0x297B16C
	|-List<RaycastHit2D>..cctor
	|
	|-RVA: 0x297E1F0 Offset: 0x297E1F0 VA: 0x297E1F0
	|-List<ShaderTagId>..cctor
	|
	|-RVA: 0x2981338 Offset: 0x2981338 VA: 0x2981338
	|-List<GlyphRect>..cctor
	|
	|-RVA: 0x2984914 Offset: 0x2984914 VA: 0x2984914
	|-List<AnimationOutputWeightProcessor.WeightInfo>..cctor
	|
	|-RVA: 0x2987EA8 Offset: 0x2987EA8 VA: 0x2987EA8
	|-List<IntervalTreeNode>..cctor
	|
	|-RVA: 0x298B43C Offset: 0x298B43C VA: 0x298B43C
	|-List<IntervalTree.Entry<object>>..cctor
	|
	|-RVA: 0x298E9D0 Offset: 0x298E9D0 VA: 0x298E9D0
	|-List<TimeNotificationBehaviour.NotificationEntry>..cctor
	|
	|-RVA: 0x2991C28 Offset: 0x2991C28 VA: 0x2991C28
	|-List<UICharInfo>..cctor
	|
	|-RVA: 0x2994D70 Offset: 0x2994D70 VA: 0x2994D70
	|-List<UILineInfo>..cctor
	|
	|-RVA: 0x2634E3C Offset: 0x2634E3C VA: 0x2634E3C
	|-List<UIVertex>..cctor
	|
	|-RVA: 0x26383D0 Offset: 0x26383D0 VA: 0x26383D0
	|-List<UnitySynchronizationContext.WorkRequest>..cctor
	|
	|-RVA: 0x263B508 Offset: 0x263B508 VA: 0x263B508
	|-List<Vector2>..cctor
	|
	|-RVA: 0x263E760 Offset: 0x263E760 VA: 0x263E760
	|-List<Vector3>..cctor
	|
	|-RVA: 0x264198C Offset: 0x264198C VA: 0x264198C
	|-List<Vector4>..cctor
	|
	|-RVA: 0x2644F20 Offset: 0x2644F20 VA: 0x2644F20
	|-List<paragraph>..cctor
	*/
}

// Namespace: 
[Serializable]
