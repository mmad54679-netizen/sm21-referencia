// namespace: UnityEngine
// kind: class
// source: dump.cs lines 272781-273288

public sealed class GameObject : Object // TypeDefIndex: 3986
{
	// Properties
	public Transform transform { get; }
	public int layer { get; set; }
	public bool activeSelf { get; }
	public bool activeInHierarchy { get; }
	public string tag { get; set; }
	public Scene scene { get; }
	public GameObject gameObject { get; }

	// Methods

	// RVA: -1 Offset: -1
	public T GetComponent<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1724308 Offset: 0x1724308 VA: 0x1724308
	|-GameObject.GetComponent<AdsController>
	|-GameObject.GetComponent<AudioController>
	|-GameObject.GetComponent<Car>
	|-GameObject.GetComponent<ChallengeCutScenePlayerCreator>
	|-GameObject.GetComponent<ChallengeResultModal>
	|-GameObject.GetComponent<ChallengeSceneController>
	|-GameObject.GetComponent<ChallengeSelectScreen>
	|-GameObject.GetComponent<AxisGenerator>
	|-GameObject.GetComponent<CanvasAxisGenerator>
	|-GameObject.GetComponent<BarChart>
	|-GameObject.GetComponent<CharItemEffectController>
	|-GameObject.GetComponent<ChartItem>
	|-GameObject.GetComponent<ChartItemEffect>
	|-GameObject.GetComponent<ChartItemEvents>
	|-GameObject.GetComponent<ChartItemNoDelete>
	|-GameObject.GetComponent<ChartMaterialController>
	|-GameObject.GetComponent<FillPathGenerator>
	|-GameObject.GetComponent<GraphChart>
	|-GameObject.GetComponent<GraphChartBase>
	|-GameObject.GetComponent<HorizontalAxis>
	|-GameObject.GetComponent<IBarGenerator>
	|-GameObject.GetComponent<IPieGenerator>
	|-GameObject.GetComponent<ItemLabels>
	|-GameObject.GetComponent<CanvasLegendItem>
	|-GameObject.GetComponent<PathGenerator>
	|-GameObject.GetComponent<PieChart>
	|-GameObject.GetComponent<RadarChart>
	|-GameObject.GetComponent<ScrollableAxisChart>
	|-GameObject.GetComponent<TextDirection>
	|-GameObject.GetComponent<CinemachineBrain>
	|-GameObject.GetComponent<CinemachineVirtualCameraBase>
	|-GameObject.GetComponent<ClubListScreen>
	|-GameObject.GetComponent<ClubPickerModal>
	|-GameObject.GetComponent<ClubPickerScreen>
	|-GameObject.GetComponent<ClubProfileScreen>
	|-GameObject.GetComponent<ClubTransfersScreen>
	|-GameObject.GetComponent<CupDrawScreen>
	|-GameObject.GetComponent<DataPackModal>
	|-GameObject.GetComponent<DebugController>
	|-GameObject.GetComponent<DebugDataTool>
	|-GameObject.GetComponent<ES2AutoSave>
	|-GameObject.GetComponent<Facilities3D>
	|-GameObject.GetComponent<FacilitiesOverviewScreen>
	|-GameObject.GetComponent<FirebaseController>
	|-GameObject.GetComponent<Game>
	|-GameObject.GetComponent<GameEntranceCutSceneController>
	|-GameObject.GetComponent<GoalCelebrationCutSceneController>
	|-GameObject.GetComponent<GraphPreset>
	|-GameObject.GetComponent<HalfTimeCutSceneController>
	|-GameObject.GetComponent<Help>
	|-GameObject.GetComponent<HelpSubmitBetaBugReport>
	|-GameObject.GetComponent<IronSourceEvents>
	|-GameObject.GetComponent<MatchAudio>
	|-GameObject.GetComponent<MatchCameraController>
	|-GameObject.GetComponent<MatchCameraSetting>
	|-GameObject.GetComponent<MatchOverlay>
	|-GameObject.GetComponent<MatchPreviewScreen>
	|-GameObject.GetComponent<MatchReportScreen>
	|-GameObject.GetComponent<MatchdayBoostModal>
	|-GameObject.GetComponent<MatchdayResultsFixturesScreen>
	|-GameObject.GetComponent<MessageResponseRow>
	|-GameObject.GetComponent<NewsFeedController>
	|-GameObject.GetComponent<OverviewScreen>
	|-GameObject.GetComponent<ParticleController>
	|-GameObject.GetComponent<PenaltyShootoutCutSceneController>
	|-GameObject.GetComponent<PitchDecisionObject>
	|-GameObject.GetComponent<PlayerAnimationData>
	|-GameObject.GetComponent<PlayerCard>
	|-GameObject.GetComponent<PlayerCompareScreen>
	|-GameObject.GetComponent<PlayerConcernsDebugger>
	|-GameObject.GetComponent<PlayerDecisionDropdown>
	|-GameObject.GetComponent<PlayerModelGenerator>
	|-GameObject.GetComponent<PlayerProfileScreen>
	|-GameObject.GetComponent<PlayerRow>
	|-GameObject.GetComponent<PostmatchWinCutSceneController>
	|-GameObject.GetComponent<PrematchLineupCutSceneController>
	|-GameObject.GetComponent<PreviewNextMatchModal>
	|-GameObject.GetComponent<ProgressBar>
	|-GameObject.GetComponent<PropertyDrawer>
	|-GameObject.GetComponent<Reporter>
	|-GameObject.GetComponent<ReporterGUI>
	|-GameObject.GetComponent<CharacterThirdPerson>
	|-GameObject.GetComponent<LookAtIK>
	|-GameObject.GetComponent<ScheduleScreen>
	|-GameObject.GetComponent<ScoutActionScreen>
	|-GameObject.GetComponent<ScoutAssignmentSelect>
	|-GameObject.GetComponent<ScreenGroupHorizontal>
	|-GameObject.GetComponent<SeController>
	|-GameObject.GetComponent<SplashLoadingScreen>
	|-GameObject.GetComponent<Squad>
	|-GameObject.GetComponent<SquadList>
	|-GameObject.GetComponent<SquadStatsController>
	|-GameObject.GetComponent<StadiumCrowd>
	|-GameObject.GetComponent<StadiumPieceModel>
	|-GameObject.GetComponent<StadiumScreen>
	|-GameObject.GetComponent<SubsSkinner>
	|-GameObject.GetComponent<TMP_InputField>
	|-GameObject.GetComponent<TMP_SubMesh>
	|-GameObject.GetComponent<TabsBlue>
	|-GameObject.GetComponent<TacticsInstructionsScreen>
	|-GameObject.GetComponent<TacticsScreen>
	|-GameObject.GetComponent<TeamOfTheDurationModal>
	|-GameObject.GetComponent<Toast>
	|-GameObject.GetComponent<ToggleButton>
	|-GameObject.GetComponent<TopBar>
	|-GameObject.GetComponent<TrainingDrillScreen>
	|-GameObject.GetComponent<TrainingReportScreen>
	|-GameObject.GetComponent<TrophyCelebrationCutSceneController>
	|-GameObject.GetComponent<TutorialHolderPanel>
	|-GameObject.GetComponent<UI>
	|-GameObject.GetComponent<Popup>
	|-GameObject.GetComponent<Animation>
	|-GameObject.GetComponent<Animator>
	|-GameObject.GetComponent<AudioListener>
	|-GameObject.GetComponent<Camera>
	|-GameObject.GetComponent<Canvas>
	|-GameObject.GetComponent<CanvasGroup>
	|-GameObject.GetComponent<CanvasRenderer>
	|-GameObject.GetComponent<GameObject>
	|-GameObject.GetComponent<LineRenderer>
	|-GameObject.GetComponent<MeshFilter>
	|-GameObject.GetComponent<MeshRenderer>
	|-GameObject.GetComponent<ParticleSystem>
	|-GameObject.GetComponent<PlayableDirector>
	|-GameObject.GetComponent<RectTransform>
	|-GameObject.GetComponent<Renderer>
	|-GameObject.GetComponent<DebugUIHandlerCanvas>
	|-GameObject.GetComponent<DebugUIHandlerContainer>
	|-GameObject.GetComponent<DebugUIHandlerPanel>
	|-GameObject.GetComponent<DebugUIHandlerPersistentCanvas>
	|-GameObject.GetComponent<DebugUIHandlerValue>
	|-GameObject.GetComponent<DebugUIHandlerWidget>
	|-GameObject.GetComponent<UniversalAdditionalCameraData>
	|-GameObject.GetComponent<Rigidbody>
	|-GameObject.GetComponent<SpriteRenderer>
	|-GameObject.GetComponent<Transform>
	|-GameObject.GetComponent<AspectRatioFitter>
	|-GameObject.GetComponent<Button>
	|-GameObject.GetComponent<CanvasScaler>
	|-GameObject.GetComponent<Dropdown>
	|-GameObject.GetComponent<HorizontalLayoutGroup>
	|-GameObject.GetComponent<Image>
	|-GameObject.GetComponent<InputField>
	|-GameObject.GetComponent<Mask>
	|-GameObject.GetComponent<MaskableGraphic>
	|-GameObject.GetComponent<ScrollRect>
	|-GameObject.GetComponent<Scrollbar>
	|-GameObject.GetComponent<Selectable>
	|-GameObject.GetComponent<Slider>
	|-GameObject.GetComponent<Text>
	|-GameObject.GetComponent<Toggle>
	|-GameObject.GetComponent<VerticalLayoutGroup>
	|-GameObject.GetComponent<UserProfileModal>
	|-GameObject.GetComponent<object>
	*/

	[FreeFunctionAttribute] // RVA: 0xDB8A7C Offset: 0xDB8A7C VA: 0xDB8A7C
	[TypeInferenceRuleAttribute] // RVA: 0xDB8A7C Offset: 0xDB8A7C VA: 0xDB8A7C
	// RVA: 0x230D790 Offset: 0x230D790 VA: 0x230D790
	public Component GetComponent(Type type) { }

	[FreeFunctionAttribute] // RVA: 0xDB8AD4 Offset: 0xDB8AD4 VA: 0xDB8AD4
	[NativeWritableSelfAttribute] // RVA: 0xDB8AD4 Offset: 0xDB8AD4 VA: 0xDB8AD4
	// RVA: 0x23165C8 Offset: 0x23165C8 VA: 0x23165C8
	internal void GetComponentFastPath(Type type, IntPtr oneFurtherThanResultValue) { }

	[TypeInferenceRuleAttribute] // RVA: 0xDB8B28 Offset: 0xDB8B28 VA: 0xDB8B28
	[FreeFunctionAttribute] // RVA: 0xDB8B28 Offset: 0xDB8B28 VA: 0xDB8B28
	// RVA: 0x230D8C4 Offset: 0x230D8C4 VA: 0x230D8C4
	public Component GetComponentInChildren(Type type, bool includeInactive) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDB8B84 Offset: 0xDB8B84 VA: 0xDB8B84
	// RVA: -1 Offset: -1
	public T GetComponentInChildren<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x17243B8 Offset: 0x17243B8 VA: 0x17243B8
	|-GameObject.GetComponentInChildren<BoardScreen>
	|-GameObject.GetComponentInChildren<ChallengeScreen>
	|-GameObject.GetComponentInChildren<ClubProfileScreen>
	|-GameObject.GetComponentInChildren<ClubSearchScreen>
	|-GameObject.GetComponentInChildren<ClubTransfersScreen>
	|-GameObject.GetComponentInChildren<ClubWorldScreen>
	|-GameObject.GetComponentInChildren<InboxScreen>
	|-GameObject.GetComponentInChildren<OverviewScreen>
	|-GameObject.GetComponentInChildren<PlayerDetailsCircleController>
	|-GameObject.GetComponentInChildren<ScheduleScreen>
	|-GameObject.GetComponentInChildren<SearchClubScreen>
	|-GameObject.GetComponentInChildren<Squad>
	|-GameObject.GetComponentInChildren<StadiumGenerator>
	|-GameObject.GetComponentInChildren<TMP_Dropdown.DropdownItem>
	|-GameObject.GetComponentInChildren<TacticsScreen>
	|-GameObject.GetComponentInChildren<Animator>
	|-GameObject.GetComponentInChildren<RectTransform>
	|-GameObject.GetComponentInChildren<Button>
	|-GameObject.GetComponentInChildren<Dropdown.DropdownItem>
	|-GameObject.GetComponentInChildren<RawImage>
	|-GameObject.GetComponentInChildren<Text>
	|-GameObject.GetComponentInChildren<WorldTransfersScreen>
	|-GameObject.GetComponentInChildren<object>
	*/

	// RVA: -1 Offset: -1
	public T GetComponentInChildren<T>(bool includeInactive) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x17243DC Offset: 0x17243DC VA: 0x17243DC
	|-GameObject.GetComponentInChildren<StadiumGenerator>
	|-GameObject.GetComponentInChildren<Animator>
	|-GameObject.GetComponentInChildren<object>
	*/

	[TypeInferenceRuleAttribute] // RVA: 0xDB8B94 Offset: 0xDB8B94 VA: 0xDB8B94
	[FreeFunctionAttribute] // RVA: 0xDB8B94 Offset: 0xDB8B94 VA: 0xDB8B94
	// RVA: 0x230D9A0 Offset: 0x230D9A0 VA: 0x230D9A0
	public Component GetComponentInParent(Type type) { }

	[FreeFunctionAttribute] // RVA: 0xDB8BF0 Offset: 0xDB8BF0 VA: 0xDB8BF0
	// RVA: 0x2316620 Offset: 0x2316620 VA: 0x2316620
	private Array GetComponentsInternal(Type type, bool useSearchTypeAsArrayReturnType, bool recursive, bool includeInactive, bool reverse, object resultList) { }

	// RVA: 0x23166A8 Offset: 0x23166A8 VA: 0x23166A8
	public Component[] GetComponents(Type type) { }

	// RVA: -1 Offset: -1
	public T[] GetComponents<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F5BBD0 Offset: 0x1F5BBD0 VA: 0x1F5BBD0
	|-GameObject.GetComponents<ChartItemEffect>
	|-GameObject.GetComponents<IAnimationWindowPreview>
	|-GameObject.GetComponents<MonoBehaviour>
	|-GameObject.GetComponents<INotificationReceiver>
	|-GameObject.GetComponents<MaskableGraphic>
	|-GameObject.GetComponents<object>
	*/

	// RVA: -1 Offset: -1
	public void GetComponents<T>(List<T> results) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1939BE8 Offset: 0x1939BE8 VA: 0x1939BE8
	|-GameObject.GetComponents<object>
	|-GameObject.GetComponents<Component>
	|-GameObject.GetComponents<Volume>
	*/

	// RVA: -1 Offset: -1
	public T[] GetComponentsInChildren<T>(bool includeInactive) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F5BCE0 Offset: 0x1F5BCE0 VA: 0x1F5BCE0
	|-GameObject.GetComponentsInChildren<Light>
	|-GameObject.GetComponentsInChildren<ParticleSystem>
	|-GameObject.GetComponentsInChildren<object>
	*/

	// RVA: -1 Offset: -1
	public void GetComponentsInChildren<T>(bool includeInactive, List<T> results) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1939C94 Offset: 0x1939C94 VA: 0x1939C94
	|-GameObject.GetComponentsInChildren<object>
	*/

	// RVA: -1 Offset: -1
	public T[] GetComponentsInChildren<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F5BCBC Offset: 0x1F5BCBC VA: 0x1F5BCBC
	|-GameObject.GetComponentsInChildren<ChartItemEvents>
	|-GameObject.GetComponentsInChildren<ChartMaterialController>
	|-GameObject.GetComponentsInChildren<CanvasLegendItem>
	|-GameObject.GetComponentsInChildren<Animator>
	|-GameObject.GetComponentsInChildren<MeshFilter>
	|-GameObject.GetComponentsInChildren<MonoBehaviour>
	|-GameObject.GetComponentsInChildren<ParticleSystem>
	|-GameObject.GetComponentsInChildren<Transform>
	|-GameObject.GetComponentsInChildren<Button>
	|-GameObject.GetComponentsInChildren<GraphicRaycaster>
	|-GameObject.GetComponentsInChildren<Image>
	|-GameObject.GetComponentsInChildren<object>
	*/

	// RVA: -1 Offset: -1
	public void GetComponentsInParent<T>(bool includeInactive, List<T> results) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1939D4C Offset: 0x1939D4C VA: 0x1939D4C
	|-GameObject.GetComponentsInParent<object>
	|-GameObject.GetComponentsInParent<Canvas>
	|-GameObject.GetComponentsInParent<RectMask2D>
	*/

	// RVA: -1 Offset: -1
	public T[] GetComponentsInParent<T>(bool includeInactive) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F5BDD0 Offset: 0x1F5BDD0 VA: 0x1F5BDD0
	|-GameObject.GetComponentsInParent<object>
	*/

	// RVA: -1 Offset: -1
	public bool TryGetComponent<T>(out T component) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16AB11C Offset: 0x16AB11C VA: 0x16AB11C
	|-GameObject.TryGetComponent<object>
	|-GameObject.TryGetComponent<Camera>
	|-GameObject.TryGetComponent<UniversalAdditionalCameraData>
	|-GameObject.TryGetComponent<UniversalAdditionalLightData>
	*/

	[FreeFunctionAttribute] // RVA: 0xDB8C34 Offset: 0xDB8C34 VA: 0xDB8C34
	[NativeWritableSelfAttribute] // RVA: 0xDB8C34 Offset: 0xDB8C34 VA: 0xDB8C34
	// RVA: 0x2316760 Offset: 0x2316760 VA: 0x2316760
	internal void TryGetComponentFastPath(Type type, IntPtr oneFurtherThanResultValue) { }

	[FreeFunctionAttribute] // RVA: 0xDB8C88 Offset: 0xDB8C88 VA: 0xDB8C88
	// RVA: 0x23167B8 Offset: 0x23167B8 VA: 0x23167B8
	private Component Internal_AddComponentWithType(Type componentType) { }

	[TypeInferenceRuleAttribute] // RVA: 0xDB8CCC Offset: 0xDB8CCC VA: 0xDB8CCC
	// RVA: 0x2316808 Offset: 0x2316808 VA: 0x2316808
	public Component AddComponent(Type componentType) { }

	// RVA: -1 Offset: -1
	public T AddComponent<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1724208 Offset: 0x1724208 VA: 0x1724208
	|-GameObject.AddComponent<AdsController>
	|-GameObject.AddComponent<AnimRecorder>
	|-GameObject.AddComponent<AudioController>
	|-GameObject.AddComponent<BillboardText>
	|-GameObject.AddComponent<AxisGenerator>
	|-GameObject.AddComponent<CanvasAxisGenerator>
	|-GameObject.AddComponent<BarInfo>
	|-GameObject.AddComponent<CanvasCandle>
	|-GameObject.AddComponent<CanvasCandleGraphic>
	|-GameObject.AddComponent<CanvasLines>
	|-GameObject.AddComponent<CharItemEffectController>
	|-GameObject.AddComponent<ChartItem>
	|-GameObject.AddComponent<ChartItemNoDelete>
	|-GameObject.AddComponent<RadarFill>
	|-GameObject.AddComponent<RadarFillGenerator>
	|-GameObject.AddComponent<CinemachineComposer>
	|-GameObject.AddComponent<CinemachineOrbitalTransposer>
	|-GameObject.AddComponent<CinemachinePipeline>
	|-GameObject.AddComponent<CinemachineVirtualCamera>
	|-GameObject.AddComponent<ContactEditor>
	|-GameObject.AddComponent<EZThread>
	|-GameObject.AddComponent<ES2AutoSave>
	|-GameObject.AddComponent<FirebaseMonoBehaviour>
	|-GameObject.AddComponent<UnitySynchronizationContext.SynchronizationContextBehavoir>
	|-GameObject.AddComponent<PlayGamesHelperObject>
	|-GameObject.AddComponent<IKControl>
	|-GameObject.AddComponent<MatchTimeOfDay>
	|-GameObject.AddComponent<ObiRigidbody2D>
	|-GameObject.AddComponent<ObiRigidbody>
	|-GameObject.AddComponent<PlayerConcernsDebugger>
	|-GameObject.AddComponent<ReporterGUI>
	|-GameObject.AddComponent<VRIKRootController>
	|-GameObject.AddComponent<TriggerEventBroadcaster>
	|-GameObject.AddComponent<TMP_Dropdown.DropdownItem>
	|-GameObject.AddComponent<TMP_Dropdown>
	|-GameObject.AddComponent<TMP_InputField>
	|-GameObject.AddComponent<TMP_SelectionCaret>
	|-GameObject.AddComponent<TMP_SpriteAnimator>
	|-GameObject.AddComponent<TMP_SubMeshUI>
	|-GameObject.AddComponent<TextMeshProUGUI>
	|-GameObject.AddComponent<TextController>
	|-GameObject.AddComponent<ManagerImpl>
	|-GameObject.AddComponent<AudioSource>
	|-GameObject.AddComponent<Canvas>
	|-GameObject.AddComponent<CanvasGroup>
	|-GameObject.AddComponent<CanvasRenderer>
	|-GameObject.AddComponent<BaseInput>
	|-GameObject.AddComponent<StandaloneInputModule>
	|-GameObject.AddComponent<FixedJoint>
	|-GameObject.AddComponent<MeshFilter>
	|-GameObject.AddComponent<MeshRenderer>
	|-GameObject.AddComponent<AsyncWebUtil>
	|-GameObject.AddComponent<UnityUtil>
	|-GameObject.AddComponent<UIFakeStore.LifecycleNotifier>
	|-GameObject.AddComponent<RectTransform>
	|-GameObject.AddComponent<Renderer>
	|-GameObject.AddComponent<DebugUpdater>
	|-GameObject.AddComponent<UniversalAdditionalCameraData>
	|-GameObject.AddComponent<Volume>
	|-GameObject.AddComponent<Rigidbody>
	|-GameObject.AddComponent<SphereCollider>
	|-GameObject.AddComponent<Button>
	|-GameObject.AddComponent<CanvasScaler>
	|-GameObject.AddComponent<Dropdown.DropdownItem>
	|-GameObject.AddComponent<GraphicRaycaster>
	|-GameObject.AddComponent<Image>
	|-GameObject.AddComponent<LayoutElement>
	|-GameObject.AddComponent<Mask>
	|-GameObject.AddComponent<RawImage>
	|-GameObject.AddComponent<RectMask2D>
	|-GameObject.AddComponent<ScrollRect>
	|-GameObject.AddComponent<Scrollbar>
	|-GameObject.AddComponent<Toggle>
	|-GameObject.AddComponent<object>
	*/

	[FreeFunctionAttribute] // RVA: 0xDB8CE0 Offset: 0xDB8CE0 VA: 0xDB8CE0
	// RVA: 0x2316858 Offset: 0x2316858 VA: 0x2316858
	public Transform get_transform() { }

	// RVA: 0x2316898 Offset: 0x2316898 VA: 0x2316898
	public int get_layer() { }

	// RVA: 0x23168D8 Offset: 0x23168D8 VA: 0x23168D8
	public void set_layer(int value) { }

	[NativeMethodAttribute] // RVA: 0xDB8D24 Offset: 0xDB8D24 VA: 0xDB8D24
	// RVA: 0x2316928 Offset: 0x2316928 VA: 0x2316928
	public void SetActive(bool value) { }

	[NativeMethodAttribute] // RVA: 0xDB8D60 Offset: 0xDB8D60 VA: 0xDB8D60
	// RVA: 0x2316978 Offset: 0x2316978 VA: 0x2316978
	public bool get_activeSelf() { }

	[NativeMethodAttribute] // RVA: 0xDB8D9C Offset: 0xDB8D9C VA: 0xDB8D9C
	// RVA: 0x23169B8 Offset: 0x23169B8 VA: 0x23169B8
	public bool get_activeInHierarchy() { }

	[FreeFunctionAttribute] // RVA: 0xDB8DD8 Offset: 0xDB8DD8 VA: 0xDB8DD8
	// RVA: 0x230DB14 Offset: 0x230DB14 VA: 0x230DB14
	public string get_tag() { }

	[FreeFunctionAttribute] // RVA: 0xDB8E1C Offset: 0xDB8E1C VA: 0xDB8E1C
	// RVA: 0x230DBD8 Offset: 0x230DBD8 VA: 0x230DBD8
	public void set_tag(string value) { }

	[FreeFunctionAttribute] // RVA: 0xDB8E60 Offset: 0xDB8E60 VA: 0xDB8E60
	// RVA: 0x230DCAC Offset: 0x230DCAC VA: 0x230DCAC
	public bool CompareTag(string tag) { }

	[FreeFunctionAttribute] // RVA: 0xDB8EA4 Offset: 0xDB8EA4 VA: 0xDB8EA4
	// RVA: 0x23169F8 Offset: 0x23169F8 VA: 0x23169F8
	public static GameObject[] FindGameObjectsWithTag(string tag) { }

	[FreeFunctionAttribute] // RVA: 0xDB8EE8 Offset: 0xDB8EE8 VA: 0xDB8EE8
	// RVA: 0x2316A38 Offset: 0x2316A38 VA: 0x2316A38
	public void SendMessage(string methodName, object value, SendMessageOptions options) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDB8F2C Offset: 0xDB8F2C VA: 0xDB8F2C
	// RVA: 0x2316AA0 Offset: 0x2316AA0 VA: 0x2316AA0
	public void SendMessage(string methodName, object value) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDB8F3C Offset: 0xDB8F3C VA: 0xDB8F3C
	// RVA: 0x2316AFC Offset: 0x2316AFC VA: 0x2316AFC
	public void SendMessage(string methodName) { }

	// RVA: 0x2316B54 Offset: 0x2316B54 VA: 0x2316B54
	public void .ctor(string name) { }

	// RVA: 0x2316C44 Offset: 0x2316C44 VA: 0x2316C44
	public void .ctor() { }

	// RVA: 0x2316CD8 Offset: 0x2316CD8 VA: 0x2316CD8
	public void .ctor(string name, Type[] components) { }

	[FreeFunctionAttribute] // RVA: 0xDB8F4C Offset: 0xDB8F4C VA: 0xDB8F4C
	// RVA: 0x2316BF4 Offset: 0x2316BF4 VA: 0x2316BF4
	private static void Internal_CreateGameObject(GameObject self, string name) { }

	[FreeFunctionAttribute] // RVA: 0xDB8F88 Offset: 0xDB8F88 VA: 0xDB8F88
	// RVA: 0x2316E08 Offset: 0x2316E08 VA: 0x2316E08
	public static GameObject Find(string name) { }

	[FreeFunctionAttribute] // RVA: 0xDB8FC4 Offset: 0xDB8FC4 VA: 0xDB8FC4
	// RVA: 0x2316E48 Offset: 0x2316E48 VA: 0x2316E48
	public Scene get_scene() { }

	// RVA: 0x2316EF0 Offset: 0x2316EF0 VA: 0x2316EF0
	public GameObject get_gameObject() { }

	// RVA: 0x2316EA0 Offset: 0x2316EA0 VA: 0x2316EA0
	private void get_scene_Injected(out Scene ret) { }
}

// Namespace: UnityEngine
[NativeHeaderAttribute] // RVA: 0xDAF75C Offset: 0xDAF75C VA: 0xDAF75C
[NativeClassAttribute] // RVA: 0xDAF75C Offset: 0xDAF75C VA: 0xDAF75C
[RequiredByNativeCodeAttribute] // RVA: 0xDAF75C Offset: 0xDAF75C VA: 0xDAF75C
[NativeHeaderAttribute] // RVA: 0xDAF75C Offset: 0xDAF75C VA: 0xDAF75C
