// namespace: UnityEngine.Timeline
// kind: class
// source: dump.cs lines 349618-350017

public abstract class TrackAsset : PlayableAsset, ISerializationCallbackReceiver, IPropertyPreview, ICurvesOwner // TypeDefIndex: 5957
{
	// Fields
	private const int k_LatestVersion = 3;
	[SerializeField] // RVA: 0xE03248 Offset: 0xE03248 VA: 0xE03248
	[HideInInspector] // RVA: 0xE03248 Offset: 0xE03248 VA: 0xE03248
	private int m_Version; // 0x18
	[ObsoleteAttribute] // RVA: 0xE03280 Offset: 0xE03280 VA: 0xE03280
	[SerializeField] // RVA: 0xE03280 Offset: 0xE03280 VA: 0xE03280
	[HideInInspector] // RVA: 0xE03280 Offset: 0xE03280 VA: 0xE03280
	[FormerlySerializedAsAttribute] // RVA: 0xE03280 Offset: 0xE03280 VA: 0xE03280
	internal AnimationClip m_AnimClip; // 0x20
	private static TrackAsset.TransientBuildData s_BuildData; // 0x0
	internal const string kDefaultCurvesName = "Track Parameters";
	[CompilerGeneratedAttribute] // RVA: 0xE03304 Offset: 0xE03304 VA: 0xE03304
	private static Action<TimelineClip, GameObject, Playable> OnClipPlayableCreate; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE03314 Offset: 0xE03314 VA: 0xE03314
	private static Action<TrackAsset, GameObject, Playable> OnTrackAnimationPlayableCreate; // 0x20
	[SerializeField] // RVA: 0xE03324 Offset: 0xE03324 VA: 0xE03324
	[HideInInspector] // RVA: 0xE03324 Offset: 0xE03324 VA: 0xE03324
	private bool m_Locked; // 0x28
	[SerializeField] // RVA: 0xE0335C Offset: 0xE0335C VA: 0xE0335C
	[HideInInspector] // RVA: 0xE0335C Offset: 0xE0335C VA: 0xE0335C
	private bool m_Muted; // 0x29
	[SerializeField] // RVA: 0xE03394 Offset: 0xE03394 VA: 0xE03394
	[HideInInspector] // RVA: 0xE03394 Offset: 0xE03394 VA: 0xE03394
	private string m_CustomPlayableFullTypename; // 0x30
	[SerializeField] // RVA: 0xE033CC Offset: 0xE033CC VA: 0xE033CC
	[HideInInspector] // RVA: 0xE033CC Offset: 0xE033CC VA: 0xE033CC
	private AnimationClip m_Curves; // 0x38
	[SerializeField] // RVA: 0xE03404 Offset: 0xE03404 VA: 0xE03404
	[HideInInspector] // RVA: 0xE03404 Offset: 0xE03404 VA: 0xE03404
	private PlayableAsset m_Parent; // 0x40
	[SerializeField] // RVA: 0xE0343C Offset: 0xE0343C VA: 0xE0343C
	[HideInInspector] // RVA: 0xE0343C Offset: 0xE0343C VA: 0xE0343C
	private List<ScriptableObject> m_Children; // 0x48
	private int m_ItemsHash; // 0x50
	private TimelineClip[] m_ClipsCache; // 0x58
	private DiscreteTime m_Start; // 0x60
	private DiscreteTime m_End; // 0x68
	private bool m_CacheSorted; // 0x70
	private Nullable<bool> m_SupportsNotifications; // 0x71
	private static TrackAsset[] s_EmptyCache; // 0x28
	private IEnumerable<TrackAsset> m_ChildTrackCache; // 0x78
	private static Dictionary<Type, TrackBindingTypeAttribute> s_TrackBindingTypeAttributeCache; // 0x30
	[SerializeField] // RVA: 0xE03474 Offset: 0xE03474 VA: 0xE03474
	[HideInInspector] // RVA: 0xE03474 Offset: 0xE03474 VA: 0xE03474
	protected internal List<TimelineClip> m_Clips; // 0x80
	[SerializeField] // RVA: 0xE034AC Offset: 0xE034AC VA: 0xE034AC
	[HideInInspector] // RVA: 0xE034AC Offset: 0xE034AC VA: 0xE034AC
	private MarkerList m_Markers; // 0x88

	// Properties
	public double start { get; }
	public double end { get; }
	public sealed override double duration { get; }
	public bool muted { get; set; }
	public bool mutedInHierarchy { get; }
	public TimelineAsset timelineAsset { get; }
	public PlayableAsset parent { get; set; }
	internal TimelineClip[] clips { get; }
	public virtual bool isEmpty { get; }
	public bool hasClips { get; }
	public bool hasCurves { get; }
	public bool isSubTrack { get; }
	public override IEnumerable<PlayableBinding> outputs { get; }
	internal string customPlayableTypename { get; set; }
	public AnimationClip curves { get; set; }
	private string UnityEngine.Timeline.ICurvesOwner.defaultCurvesName { get; }
	private Object UnityEngine.Timeline.ICurvesOwner.asset { get; }
	private Object UnityEngine.Timeline.ICurvesOwner.assetOwner { get; }
	private TrackAsset UnityEngine.Timeline.ICurvesOwner.targetTrack { get; }
	internal List<ScriptableObject> subTracksObjects { get; }
	public bool locked { get; set; }
	public bool lockedInHierarchy { get; }
	public bool supportsNotifications { get; }

	// Methods

	// RVA: 0x2B0DF3C Offset: 0x2B0DF3C VA: 0x2B0DF3C Slot: 20
	protected virtual void OnBeforeTrackSerialize() { }

	// RVA: 0x2B0DF40 Offset: 0x2B0DF40 VA: 0x2B0DF40 Slot: 21
	protected virtual void OnAfterTrackDeserialize() { }

	// RVA: 0x2B0DF44 Offset: 0x2B0DF44 VA: 0x2B0DF44 Slot: 22
	internal virtual void OnUpgradeFromVersion(int oldVersion) { }

	// RVA: 0x2B0DF48 Offset: 0x2B0DF48 VA: 0x2B0DF48 Slot: 9
	private void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	// RVA: 0x2B0E0A8 Offset: 0x2B0E0A8 VA: 0x2B0E0A8 Slot: 10
	private void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	// RVA: 0x2B0E464 Offset: 0x2B0E464 VA: 0x2B0E464
	private void UpgradeToLatestVersion() { }

	[CompilerGeneratedAttribute] // RVA: 0xE03ABC Offset: 0xE03ABC VA: 0xE03ABC
	// RVA: 0x2B0E474 Offset: 0x2B0E474 VA: 0x2B0E474
	internal static void add_OnClipPlayableCreate(Action<TimelineClip, GameObject, Playable> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE03ACC Offset: 0xE03ACC VA: 0xE03ACC
	// RVA: 0x2B0E564 Offset: 0x2B0E564 VA: 0x2B0E564
	internal static void remove_OnClipPlayableCreate(Action<TimelineClip, GameObject, Playable> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE03ADC Offset: 0xE03ADC VA: 0xE03ADC
	// RVA: 0x2B0E654 Offset: 0x2B0E654 VA: 0x2B0E654
	internal static void add_OnTrackAnimationPlayableCreate(Action<TrackAsset, GameObject, Playable> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE03AEC Offset: 0xE03AEC VA: 0xE03AEC
	// RVA: 0x2B0E744 Offset: 0x2B0E744 VA: 0x2B0E744
	internal static void remove_OnTrackAnimationPlayableCreate(Action<TrackAsset, GameObject, Playable> value) { }

	// RVA: 0x2B0E834 Offset: 0x2B0E834 VA: 0x2B0E834
	public double get_start() { }

	// RVA: 0x2B0E9B8 Offset: 0x2B0E9B8 VA: 0x2B0E9B8
	public double get_end() { }

	// RVA: 0x2B0EA2C Offset: 0x2B0EA2C VA: 0x2B0EA2C Slot: 7
	public sealed override double get_duration() { }

	// RVA: 0x2B0EAAC Offset: 0x2B0EAAC VA: 0x2B0EAAC
	public bool get_muted() { }

	// RVA: 0x2B0EAB4 Offset: 0x2B0EAB4 VA: 0x2B0EAB4
	public void set_muted(bool value) { }

	// RVA: 0x2B0EAC0 Offset: 0x2B0EAC0 VA: 0x2B0EAC0
	public bool get_mutedInHierarchy() { }

	// RVA: 0x2B0B79C Offset: 0x2B0B79C VA: 0x2B0B79C
	public TimelineAsset get_timelineAsset() { }

	// RVA: 0x2B0EC68 Offset: 0x2B0EC68 VA: 0x2B0EC68
	public PlayableAsset get_parent() { }

	// RVA: 0x2B0EC70 Offset: 0x2B0EC70 VA: 0x2B0EC70
	internal void set_parent(PlayableAsset value) { }

	// RVA: 0x2B0EC78 Offset: 0x2B0EC78 VA: 0x2B0EC78
	public IEnumerable<TimelineClip> GetClips() { }

	// RVA: 0x2B0EC7C Offset: 0x2B0EC7C VA: 0x2B0EC7C
	internal TimelineClip[] get_clips() { }

	// RVA: 0x2B0ED18 Offset: 0x2B0ED18 VA: 0x2B0ED18 Slot: 23
	public virtual bool get_isEmpty() { }

	// RVA: 0x2B0ED90 Offset: 0x2B0ED90 VA: 0x2B0ED90
	public bool get_hasClips() { }

	// RVA: 0x2B0EDEC Offset: 0x2B0EDEC VA: 0x2B0EDEC Slot: 13
	public bool get_hasCurves() { }

	// RVA: 0x2B0BC28 Offset: 0x2B0BC28 VA: 0x2B0BC28
	public bool get_isSubTrack() { }

	[IteratorStateMachineAttribute] // RVA: 0xE03AFC Offset: 0xE03AFC VA: 0xE03AFC
	// RVA: 0x2B0EE94 Offset: 0x2B0EE94 VA: 0x2B0EE94 Slot: 8
	public override IEnumerable<PlayableBinding> get_outputs() { }

	// RVA: 0x2B0EF4C Offset: 0x2B0EF4C VA: 0x2B0EF4C
	public IEnumerable<TrackAsset> GetChildTracks() { }

	// RVA: 0x2B0F110 Offset: 0x2B0F110 VA: 0x2B0F110
	internal string get_customPlayableTypename() { }

	// RVA: 0x2B0F118 Offset: 0x2B0F118 VA: 0x2B0F118
	internal void set_customPlayableTypename(string value) { }

	// RVA: 0x2B0F120 Offset: 0x2B0F120 VA: 0x2B0F120 Slot: 12
	public AnimationClip get_curves() { }

	// RVA: 0x2B0F128 Offset: 0x2B0F128 VA: 0x2B0F128
	internal void set_curves(AnimationClip value) { }

	// RVA: 0x2B0F130 Offset: 0x2B0F130 VA: 0x2B0F130 Slot: 16
	private string UnityEngine.Timeline.ICurvesOwner.get_defaultCurvesName() { }

	// RVA: 0x2B0F178 Offset: 0x2B0F178 VA: 0x2B0F178 Slot: 17
	private Object UnityEngine.Timeline.ICurvesOwner.get_asset() { }

	// RVA: 0x2B0F17C Offset: 0x2B0F17C VA: 0x2B0F17C Slot: 18
	private Object UnityEngine.Timeline.ICurvesOwner.get_assetOwner() { }

	// RVA: 0x2B0F180 Offset: 0x2B0F180 VA: 0x2B0F180 Slot: 19
	private TrackAsset UnityEngine.Timeline.ICurvesOwner.get_targetTrack() { }

	// RVA: 0x2B0F184 Offset: 0x2B0F184 VA: 0x2B0F184
	internal List<ScriptableObject> get_subTracksObjects() { }

	// RVA: 0x2B0F18C Offset: 0x2B0F18C VA: 0x2B0F18C
	public bool get_locked() { }

	// RVA: 0x2B0F194 Offset: 0x2B0F194 VA: 0x2B0F194
	public void set_locked(bool value) { }

	// RVA: 0x2B0F1A0 Offset: 0x2B0F1A0 VA: 0x2B0F1A0
	public bool get_lockedInHierarchy() { }

	// RVA: 0x2B0F348 Offset: 0x2B0F348 VA: 0x2B0F348
	public bool get_supportsNotifications() { }

	// RVA: 0x2B0F3EC Offset: 0x2B0F3EC VA: 0x2B0F3EC
	private void __internalAwake() { }

	// RVA: 0x2B0F490 Offset: 0x2B0F490 VA: 0x2B0F490 Slot: 15
	public void CreateCurves(string curvesClipName) { }

	// RVA: 0x2B0F544 Offset: 0x2B0F544 VA: 0x2B0F544 Slot: 24
	public virtual Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount) { }

	// RVA: 0x2B0F5C4 Offset: 0x2B0F5C4 VA: 0x2B0F5C4 Slot: 6
	public sealed override Playable CreatePlayable(PlayableGraph graph, GameObject go) { }

	// RVA: 0x2B0F624 Offset: 0x2B0F624 VA: 0x2B0F624
	public TimelineClip CreateDefaultClip() { }

	// RVA: -1 Offset: -1
	public TimelineClip CreateClip<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F5DA3C Offset: 0x1F5DA3C VA: 0x1F5DA3C
	|-TrackAsset.CreateClip<object>
	|-TrackAsset.CreateClip<AnimationPlayableAsset>
	*/

	// RVA: 0x2B0F8F8 Offset: 0x2B0F8F8 VA: 0x2B0F8F8
	public IMarker CreateMarker(Type type, double time) { }

	// RVA: -1 Offset: -1
	public T CreateMarker<T>(double time) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F40A28 Offset: 0x1F40A28 VA: 0x1F40A28
	|-TrackAsset.CreateMarker<object>
	*/

	// RVA: 0x2B0F908 Offset: 0x2B0F908 VA: 0x2B0F908
	public bool DeleteMarker(IMarker marker) { }

	// RVA: 0x2B0E468 Offset: 0x2B0E468 VA: 0x2B0E468
	public IEnumerable<IMarker> GetMarkers() { }

	// RVA: 0x2B0EE88 Offset: 0x2B0EE88 VA: 0x2B0EE88
	public int GetMarkerCount() { }

	// RVA: 0x2B0F914 Offset: 0x2B0F914 VA: 0x2B0F914
	public IMarker GetMarker(int idx) { }

	// RVA: 0x2B0F920 Offset: 0x2B0F920 VA: 0x2B0F920
	internal TimelineClip CreateClip(Type requestedType) { }

	// RVA: 0x2B0F8C4 Offset: 0x2B0F8C4 VA: 0x2B0F8C4
	internal TimelineClip CreateAndAddNewClipOfType(Type requestedType) { }

	// RVA: 0x2B0FD1C Offset: 0x2B0FD1C VA: 0x2B0FD1C
	internal TimelineClip CreateClipOfType(Type requestedType) { }

	// RVA: 0x2B10258 Offset: 0x2B10258 VA: 0x2B10258
	internal TimelineClip CreateClipFromPlayableAsset(IPlayableAsset asset) { }

	// RVA: 0x2B0FFB8 Offset: 0x2B0FFB8 VA: 0x2B0FFB8
	private TimelineClip CreateClipFromAsset(ScriptableObject playableAsset) { }

	// RVA: 0x2B10724 Offset: 0x2B10724 VA: 0x2B10724
	internal IEnumerable<ScriptableObject> GetMarkersRaw() { }

	// RVA: 0x2B1072C Offset: 0x2B1072C VA: 0x2B1072C
	internal void ClearMarkers() { }

	// RVA: 0x2B10738 Offset: 0x2B10738 VA: 0x2B10738
	internal void AddMarker(ScriptableObject e) { }

	// RVA: 0x2B10744 Offset: 0x2B10744 VA: 0x2B10744
	internal bool DeleteMarkerRaw(ScriptableObject marker) { }

	// RVA: 0x2B10788 Offset: 0x2B10788 VA: 0x2B10788
	private int GetTimeRangeHash() { }

	// RVA: 0x2B0FF28 Offset: 0x2B0FF28 VA: 0x2B0FF28
	internal void AddClip(TimelineClip newClip) { }

	// RVA: 0x2B10C04 Offset: 0x2B10C04 VA: 0x2B10C04
	private Playable CreateNotificationsPlayable(PlayableGraph graph, Playable mixerPlayable, GameObject go, Playable timelinePlayable) { }

	// RVA: 0x2B0D464 Offset: 0x2B0D464 VA: 0x2B0D464
	internal Playable CreatePlayableGraph(PlayableGraph graph, GameObject go, IntervalTree<RuntimeElement> tree, Playable timelinePlayable) { }

	// RVA: 0x2B113E8 Offset: 0x2B113E8 VA: 0x2B113E8 Slot: 25
	internal virtual Playable CompileClips(PlayableGraph graph, GameObject go, IList<TimelineClip> timelineClips, IntervalTree<RuntimeElement> tree) { }

	// RVA: 0x2B11934 Offset: 0x2B11934 VA: 0x2B11934
	private void GatherCompilableTracks(IList<TrackAsset> tracks) { }

	// RVA: 0x2B10DF4 Offset: 0x2B10DF4 VA: 0x2B10DF4
	private void GatherNotificiations(List<IMarker> markers) { }

	// RVA: 0x2B11CBC Offset: 0x2B11CBC VA: 0x2B11CBC Slot: 26
	internal virtual Playable OnCreateClipPlayableGraph(PlayableGraph graph, GameObject go, IntervalTree<RuntimeElement> tree) { }

	// RVA: 0x2B117E0 Offset: 0x2B117E0 VA: 0x2B117E0
	internal void ConfigureTrackAnimation(IntervalTree<RuntimeElement> tree, GameObject go, Playable blend) { }

	// RVA: 0x2B0C814 Offset: 0x2B0C814 VA: 0x2B0C814
	internal void SortClips() { }

	// RVA: 0x2B12324 Offset: 0x2B12324 VA: 0x2B12324
	internal void ClearClipsInternal() { }

	// RVA: 0x2B12390 Offset: 0x2B12390 VA: 0x2B12390
	internal void ClearSubTracksInternal() { }

	// RVA: 0x2B123FC Offset: 0x2B123FC VA: 0x2B123FC
	internal void OnClipMove() { }

	// RVA: 0x2B104F4 Offset: 0x2B104F4 VA: 0x2B104F4
	internal TimelineClip CreateNewClipContainerInternal() { }

	// RVA: 0x2B12404 Offset: 0x2B12404 VA: 0x2B12404
	internal void AddChild(TrackAsset child) { }

	// RVA: 0x2B124C0 Offset: 0x2B124C0 VA: 0x2B124C0
	internal void MoveLastTrackBefore(TrackAsset asset) { }

	// RVA: 0x2B126EC Offset: 0x2B126EC VA: 0x2B126EC
	internal bool RemoveSubTrack(TrackAsset child) { }

	// RVA: 0x2B12778 Offset: 0x2B12778 VA: 0x2B12778
	internal void RemoveClip(TimelineClip clip) { }

	// RVA: 0x2B127E8 Offset: 0x2B127E8 VA: 0x2B127E8 Slot: 27
	internal virtual void GetEvaluationTime(out double outStart, out double outDuration) { }

	// RVA: 0x2B12D98 Offset: 0x2B12D98 VA: 0x2B12D98 Slot: 28
	internal virtual void GetSequenceTime(out double outStart, out double outDuration) { }

	// RVA: 0x2B12DA8 Offset: 0x2B12DA8 VA: 0x2B12DA8 Slot: 29
	public virtual void GatherProperties(PlayableDirector director, IPropertyCollector driver) { }

	// RVA: 0x2B1343C Offset: 0x2B1343C VA: 0x2B1343C
	internal GameObject GetGameObjectBinding(PlayableDirector director) { }

	// RVA: 0x2B0FAAC Offset: 0x2B0FAAC VA: 0x2B0FAAC
	internal bool ValidateClipType(Type clipType) { }

	// RVA: 0x2B135BC Offset: 0x2B135BC VA: 0x2B135BC Slot: 30
	protected virtual void OnCreateClip(TimelineClip clip) { }

	// RVA: 0x2B0E8A8 Offset: 0x2B0E8A8 VA: 0x2B0E8A8
	private void UpdateDuration() { }

	// RVA: 0x2B135C0 Offset: 0x2B135C0 VA: 0x2B135C0 Slot: 31
	protected internal virtual int CalculateItemsHash() { }

	// RVA: 0x2B13874 Offset: 0x2B13874 VA: 0x2B13874 Slot: 32
	protected virtual Playable CreatePlayable(PlayableGraph graph, GameObject gameObject, TimelineClip clip) { }

	// RVA: 0x2B0E3C0 Offset: 0x2B0E3C0 VA: 0x2B0E3C0
	internal void Invalidate() { }

	// RVA: 0x2B12A44 Offset: 0x2B12A44 VA: 0x2B12A44
	internal double GetNotificationDuration() { }

	// RVA: 0x2B13AF0 Offset: 0x2B13AF0 VA: 0x2B13AF0 Slot: 33
	internal virtual bool CanCompileClips() { }

	// RVA: 0x2B0C494 Offset: 0x2B0C494 VA: 0x2B0C494
	internal bool IsCompilable() { }

	// RVA: 0x2B0EF70 Offset: 0x2B0EF70 VA: 0x2B0EF70
	private void UpdateChildTrackCache() { }

	// RVA: 0x2B13B54 Offset: 0x2B13B54 VA: 0x2B13B54 Slot: 34
	internal virtual int Hash() { }

	// RVA: 0x2B13660 Offset: 0x2B13660 VA: 0x2B13660
	private int GetClipsHash() { }

	// RVA: 0x2B13778 Offset: 0x2B13778 VA: 0x2B13778
	protected static int GetAnimationClipHash(AnimationClip clip) { }

	// RVA: 0x2B12A38 Offset: 0x2B12A38 VA: 0x2B12A38
	private bool HasNotifications() { }

	// RVA: 0x2B11C80 Offset: 0x2B11C80 VA: 0x2B11C80
	private bool CanCompileNotifications() { }

	// RVA: 0x2B110FC Offset: 0x2B110FC VA: 0x2B110FC
	private bool CanCompileClipsRecursive() { }

	// RVA: 0x2B13B94 Offset: 0x2B13B94 VA: 0x2B13B94
	protected void .ctor() { }

	// RVA: 0x2B13C50 Offset: 0x2B13C50 VA: 0x2B13C50
	private static void .cctor() { }
}

// Namespace: 
