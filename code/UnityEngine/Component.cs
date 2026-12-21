// namespace: UnityEngine
// kind: class
// source: dump.cs lines 272310-272689

public class Component : Object // TypeDefIndex: 3979
{
	// Properties
	public Transform transform { get; }
	public GameObject gameObject { get; }
	public string tag { get; set; }

	// Methods

	[FreeFunctionAttribute] // RVA: 0xDB88E4 Offset: 0xDB88E4 VA: 0xDB88E4
	// RVA: 0x230D68C Offset: 0x230D68C VA: 0x230D68C
	public Transform get_transform() { }

	[FreeFunctionAttribute] // RVA: 0xDB8928 Offset: 0xDB8928 VA: 0xDB8928
	// RVA: 0x230D6CC Offset: 0x230D6CC VA: 0x230D6CC
	public GameObject get_gameObject() { }

	[TypeInferenceRuleAttribute] // RVA: 0xDB896C Offset: 0xDB896C VA: 0xDB896C
	// RVA: 0x230D70C Offset: 0x230D70C VA: 0x230D70C
	public Component GetComponent(Type type) { }

	[FreeFunctionAttribute] // RVA: 0xDB8980 Offset: 0xDB8980 VA: 0xDB8980
	// RVA: 0x230D7E0 Offset: 0x230D7E0 VA: 0x230D7E0
	internal void GetComponentFastPath(Type type, IntPtr oneFurtherThanResultValue) { }

	// RVA: -1 Offset: -1
	public T GetComponent<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1723C68 Offset: 0x1723C68 VA: 0x1723C68
	|-Component.GetComponent<CameraViewportOffsetter>
	|-Component.GetComponent<AnyChart>
	|-Component.GetComponent<BarChart>
	|-Component.GetComponent<CandleChart>
	|-Component.GetComponent<CanvasBarChart>
	|-Component.GetComponent<CharItemEffectController>
	|-Component.GetComponent<ChartItemEvents>
	|-Component.GetComponent<ChartItemMaterialLerpEffect>
	|-Component.GetComponent<ChartMaterialController>
	|-Component.GetComponent<GraphChart>
	|-Component.GetComponent<GraphChartBase>
	|-Component.GetComponent<ItemLabels>
	|-Component.GetComponent<PieChart>
	|-Component.GetComponent<RadarChart>
	|-Component.GetComponent<SensitivityControl>
	|-Component.GetComponent<TextDirection>
	|-Component.GetComponent<CinemachinePipeline>
	|-Component.GetComponent<CinemachineVirtualCamera>
	|-Component.GetComponent<CinemachineVirtualCameraBase>
	|-Component.GetComponent<ICinemachineTargetGroup>
	|-Component.GetComponent<ClubTransfersScreen>
	|-Component.GetComponent<ClubWorldScreen>
	|-Component.GetComponent<ClubZoneActionScreen>
	|-Component.GetComponent<ClubZoneReportScreen>
	|-Component.GetComponent<Console>
	|-Component.GetComponent<DataPackDownloader>
	|-Component.GetComponent<DataPackModal>
	|-Component.GetComponent<DateOfBirthPicker>
	|-Component.GetComponent<ES2AutoSave>
	|-Component.GetComponent<FacilitiesTechTree>
	|-Component.GetComponent<FacilityBuilding>
	|-Component.GetComponent<FacilitySection>
	|-Component.GetComponent<FinanceGraphs>
	|-Component.GetComponent<FinanceOverview>
	|-Component.GetComponent<GradientPalette>
	|-Component.GetComponent<HelpSubmitBugView>
	|-Component.GetComponent<HelpSupportTicketView>
	|-Component.GetComponent<IKControl>
	|-Component.GetComponent<KeeperDiveLength>
	|-Component.GetComponent<MatchBillboardController>
	|-Component.GetComponent<MatchCameraSetting>
	|-Component.GetComponent<ObiActor>
	|-Component.GetComponent<ObiClothBase>
	|-Component.GetComponent<ObiCollider>
	|-Component.GetComponent<ObiColliderBase>
	|-Component.GetComponent<ObiParticlePicker>
	|-Component.GetComponent<ObiRigidbody2D>
	|-Component.GetComponent<ObiRigidbody>
	|-Component.GetComponent<ObiSolver>
	|-Component.GetComponent<PitchDecisionObject>
	|-Component.GetComponent<PlayerCard>
	|-Component.GetComponent<PlayerDetailsCircleController>
	|-Component.GetComponent<PlayerProfileContractScreen>
	|-Component.GetComponent<PlayerRow>
	|-Component.GetComponent<ProgressBar>
	|-Component.GetComponent<PromoAdvertModal>
	|-Component.GetComponent<PropertyDrawer>
	|-Component.GetComponent<AnimatorController3rdPerson>
	|-Component.GetComponent<CharacterBase>
	|-Component.GetComponent<FPSAiming>
	|-Component.GetComponent<AimIK>
	|-Component.GetComponent<FullBodyBipedIK>
	|-Component.GetComponent<IK>
	|-Component.GetComponent<InteractionSystem>
	|-Component.GetComponent<InteractionTarget>
	|-Component.GetComponent<InteractionTrigger>
	|-Component.GetComponent<LimbIK>
	|-Component.GetComponent<Poser>
	|-Component.GetComponent<Recoil>
	|-Component.GetComponent<RotationLimit>
	|-Component.GetComponent<VRIK>
	|-Component.GetComponent<VRIKRootController>
	|-Component.GetComponent<TriggerEventBroadcaster>
	|-Component.GetComponent<ScoutActionScreen>
	|-Component.GetComponent<ScoutReportScreen>
	|-Component.GetComponent<ScreenGroupHorizontal>
	|-Component.GetComponent<ScreenGroupInput>
	|-Component.GetComponent<SquadStatusDropdown>
	|-Component.GetComponent<StadiumBuilder>
	|-Component.GetComponent<StadiumBuilderModel>
	|-Component.GetComponent<StadiumCrowd>
	|-Component.GetComponent<StadiumPieceModel>
	|-Component.GetComponent<TMP_SpriteAnimator>
	|-Component.GetComponent<TMP_Text>
	|-Component.GetComponent<TextMeshPro>
	|-Component.GetComponent<TextMeshProUGUI>
	|-Component.GetComponent<TabsBlue>
	|-Component.GetComponent<TacticsGridSpace>
	|-Component.GetComponent<TacticsInstructionsScreen>
	|-Component.GetComponent<TacticsPlayer>
	|-Component.GetComponent<TacticsScreen>
	|-Component.GetComponent<Toast>
	|-Component.GetComponent<ToggleButton>
	|-Component.GetComponent<TooltipOnHover>
	|-Component.GetComponent<TrainingDrillScreen>
	|-Component.GetComponent<TrainingReportScreen>
	|-Component.GetComponent<Animation>
	|-Component.GetComponent<Animator>
	|-Component.GetComponent<AudioSource>
	|-Component.GetComponent<BoxCollider2D>
	|-Component.GetComponent<BoxCollider>
	|-Component.GetComponent<Camera>
	|-Component.GetComponent<Canvas>
	|-Component.GetComponent<CanvasGroup>
	|-Component.GetComponent<CanvasRenderer>
	|-Component.GetComponent<CharacterController>
	|-Component.GetComponent<CircleCollider2D>
	|-Component.GetComponent<Cloth>
	|-Component.GetComponent<Collider2D>
	|-Component.GetComponent<Collider>
	|-Component.GetComponent<EventSystem>
	|-Component.GetComponent<CompositeShadowCaster2D>
	|-Component.GetComponent<ShadowCaster2D>
	|-Component.GetComponent<Joint>
	|-Component.GetComponent<Light>
	|-Component.GetComponent<LineRenderer>
	|-Component.GetComponent<MeshCollider>
	|-Component.GetComponent<MeshFilter>
	|-Component.GetComponent<MeshRenderer>
	|-Component.GetComponent<ParticleSystem>
	|-Component.GetComponent<RectTransform>
	|-Component.GetComponent<Renderer>
	|-Component.GetComponent<DebugUIHandlerContainer>
	|-Component.GetComponent<DebugUIHandlerWidget>
	|-Component.GetComponent<Rigidbody2D>
	|-Component.GetComponent<Rigidbody>
	|-Component.GetComponent<SkinnedMeshRenderer>
	|-Component.GetComponent<SpriteRenderer>
	|-Component.GetComponent<TextMesh>
	|-Component.GetComponent<Transform>
	|-Component.GetComponent<Button>
	|-Component.GetComponent<CanvasScaler>
	|-Component.GetComponent<Dropdown>
	|-Component.GetComponent<Graphic>
	|-Component.GetComponent<ILayoutController>
	|-Component.GetComponent<Image>
	|-Component.GetComponent<InputField>
	|-Component.GetComponent<LayoutElement>
	|-Component.GetComponent<RawImage>
	|-Component.GetComponent<RectMask2D>
	|-Component.GetComponent<ScrollRect>
	|-Component.GetComponent<Selectable>
	|-Component.GetComponent<Slider>
	|-Component.GetComponent<Text>
	|-Component.GetComponent<Toggle>
	|-Component.GetComponent<Window>
	|-Component.GetComponent<WorldNewsScreen>
	|-Component.GetComponent<YouthActionScreen>
	|-Component.GetComponent<YouthReportScreen>
	|-Component.GetComponent<object>
	*/

	// RVA: -1 Offset: -1
	public bool TryGetComponent<T>(out T component) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16AAB18 Offset: 0x16AAB18 VA: 0x16AAB18
	|-Component.TryGetComponent<object>
	|-Component.TryGetComponent<Camera>
	|-Component.TryGetComponent<PixelPerfectCamera>
	|-Component.TryGetComponent<UniversalAdditionalCameraData>
	*/

	[TypeInferenceRuleAttribute] // RVA: 0xDB89B4 Offset: 0xDB89B4 VA: 0xDB89B4
	// RVA: 0x230D838 Offset: 0x230D838 VA: 0x230D838
	public Component GetComponentInChildren(Type t, bool includeInactive) { }

	// RVA: -1 Offset: -1
	public T GetComponentInChildren<T>(bool includeInactive) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1723DF4 Offset: 0x1723DF4 VA: 0x1723DF4
	|-Component.GetComponentInChildren<CinemachineVirtualCamera>
	|-Component.GetComponentInChildren<StadiumBuilder>
	|-Component.GetComponentInChildren<StadiumBuilderModel>
	|-Component.GetComponentInChildren<StadiumGenerator>
	|-Component.GetComponentInChildren<Camera>
	|-Component.GetComponentInChildren<MeshFilter>
	|-Component.GetComponentInChildren<Mask>
	|-Component.GetComponentInChildren<object>
	*/

	[ExcludeFromDocsAttribute] // RVA: 0xDB89C8 Offset: 0xDB89C8 VA: 0xDB89C8
	// RVA: -1 Offset: -1
	public T GetComponentInChildren<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1723D18 Offset: 0x1723D18 VA: 0x1723D18
	|-Component.GetComponentInChildren<FullBodyBipedIK>
	|-Component.GetComponentInChildren<VRIK>
	|-Component.GetComponentInChildren<Animation>
	|-Component.GetComponentInChildren<Animator>
	|-Component.GetComponentInChildren<Camera>
	|-Component.GetComponentInChildren<GraphicRaycaster>
	|-Component.GetComponentInChildren<Image>
	|-Component.GetComponentInChildren<Text>
	|-Component.GetComponentInChildren<Toggle>
	|-Component.GetComponentInChildren<object>
	*/

	// RVA: -1 Offset: -1
	public T[] GetComponentsInChildren<T>(bool includeInactive) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F5B5CC Offset: 0x1F5B5CC VA: 0x1F5B5CC
	|-Component.GetComponentsInChildren<ChartItem>
	|-Component.GetComponentsInChildren<CinemachineVirtualCameraBase>
	|-Component.GetComponentsInChildren<RoadMeshCreator>
	|-Component.GetComponentsInChildren<MeshFilter>
	|-Component.GetComponentsInChildren<MeshRenderer>
	|-Component.GetComponentsInChildren<ScrollRect>
	|-Component.GetComponentsInChildren<object>
	*/

	// RVA: -1 Offset: -1
	public void GetComponentsInChildren<T>(bool includeInactive, List<T> result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193647C Offset: 0x193647C VA: 0x193647C
	|-Component.GetComponentsInChildren<object>
	*/

	// RVA: -1 Offset: -1
	public T[] GetComponentsInChildren<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F5B5A8 Offset: 0x1F5B5A8 VA: 0x1F5B5A8
	|-Component.GetComponentsInChildren<ChartItem>
	|-Component.GetComponentsInChildren<IK>
	|-Component.GetComponentsInChildren<InteractionTarget>
	|-Component.GetComponentsInChildren<TMP_SubMesh>
	|-Component.GetComponentsInChildren<TMP_SubMeshUI>
	|-Component.GetComponentsInChildren<CanvasRenderer>
	|-Component.GetComponentsInChildren<Collider>
	|-Component.GetComponentsInChildren<DebugUIHandlerWidget>
	|-Component.GetComponentsInChildren<Rigidbody>
	|-Component.GetComponentsInChildren<Transform>
	|-Component.GetComponentsInChildren<Button>
	|-Component.GetComponentsInChildren<object>
	*/

	// RVA: -1 Offset: -1
	public void GetComponentsInChildren<T>(List<T> results) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19364D0 Offset: 0x19364D0 VA: 0x19364D0
	|-Component.GetComponentsInChildren<object>
	|-Component.GetComponentsInChildren<Component>
	*/

	[TypeInferenceRuleAttribute] // RVA: 0xDB89D8 Offset: 0xDB89D8 VA: 0xDB89D8
	// RVA: 0x230D91C Offset: 0x230D91C VA: 0x230D91C
	public Component GetComponentInParent(Type t) { }

	// RVA: -1 Offset: -1
	public T GetComponentInParent<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1723ED4 Offset: 0x1723ED4 VA: 0x1723ED4
	|-Component.GetComponentInParent<ObiSolver>
	|-Component.GetComponentInParent<FullBodyBipedIK>
	|-Component.GetComponentInParent<VRIK>
	|-Component.GetComponentInParent<TMP_Dropdown>
	|-Component.GetComponentInParent<Canvas>
	|-Component.GetComponentInParent<Rigidbody2D>
	|-Component.GetComponentInParent<Rigidbody>
	|-Component.GetComponentInParent<CanvasScaler>
	|-Component.GetComponentInParent<Dropdown>
	|-Component.GetComponentInParent<GraphicRaycaster>
	|-Component.GetComponentInParent<object>
	*/

	// RVA: -1 Offset: -1
	public T[] GetComponentsInParent<T>(bool includeInactive) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F5B634 Offset: 0x1F5B634 VA: 0x1F5B634
	|-Component.GetComponentsInParent<object>
	*/

	// RVA: -1 Offset: -1
	public void GetComponentsInParent<T>(bool includeInactive, List<T> results) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19364FC Offset: 0x19364FC VA: 0x19364FC
	|-Component.GetComponentsInParent<object>
	|-Component.GetComponentsInParent<Canvas>
	|-Component.GetComponentsInParent<RectMask2D>
	*/

	// RVA: -1 Offset: -1
	public T[] GetComponentsInParent<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F5B610 Offset: 0x1F5B610 VA: 0x1F5B610
	|-Component.GetComponentsInParent<BaseRaycaster>
	|-Component.GetComponentsInParent<object>
	*/

	[FreeFunctionAttribute] // RVA: 0xDB89EC Offset: 0xDB89EC VA: 0xDB89EC
	// RVA: 0x230D9F0 Offset: 0x230D9F0 VA: 0x230D9F0
	private void GetComponentsForListInternal(Type searchType, object resultList) { }

	// RVA: 0x230DA48 Offset: 0x230DA48 VA: 0x230DA48
	public void GetComponents(Type type, List<Component> results) { }

	// RVA: -1 Offset: -1
	public void GetComponents<T>(List<T> results) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19363E0 Offset: 0x19363E0 VA: 0x19363E0
	|-Component.GetComponents<object>
	|-Component.GetComponents<CanvasGroup>
	|-Component.GetComponents<Collider>
	|-Component.GetComponents<Component>
	|-Component.GetComponents<BaseInputModule>
	|-Component.GetComponents<IMaterialModifier>
	|-Component.GetComponents<Mask>
	*/

	// RVA: 0x230DAA0 Offset: 0x230DAA0 VA: 0x230DAA0
	public string get_tag() { }

	// RVA: 0x230DB54 Offset: 0x230DB54 VA: 0x230DB54
	public void set_tag(string value) { }

	// RVA: -1 Offset: -1
	public T[] GetComponents<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F5B56C Offset: 0x1F5B56C VA: 0x1F5B56C
	|-Component.GetComponents<CinemachineComponentBase>
	|-Component.GetComponents<CinemachineVirtualCameraBase>
	|-Component.GetComponents<Component>
	|-Component.GetComponents<BaseInput>
	|-Component.GetComponents<BaseRaycaster>
	|-Component.GetComponents<Shadow>
	|-Component.GetComponents<object>
	*/

	// RVA: 0x230DC28 Offset: 0x230DC28 VA: 0x230DC28
	public bool CompareTag(string tag) { }

	// RVA: 0x230971C Offset: 0x230971C VA: 0x230971C
	public void .ctor() { }
}

// Namespace: UnityEngine
[NativeHeaderAttribute] // RVA: 0xDAF5D0 Offset: 0xDAF5D0 VA: 0xDAF5D0
[RequiredByNativeCodeAttribute] // RVA: 0xDAF5D0 Offset: 0xDAF5D0 VA: 0xDAF5D0
