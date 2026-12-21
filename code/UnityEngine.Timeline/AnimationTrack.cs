// namespace: UnityEngine.Timeline
// kind: class
// source: dump.cs lines 348459-348789

public class AnimationTrack : TrackAsset, ILayerable // TypeDefIndex: 5941
{
	// Fields
	private const string k_DefaultInfiniteClipName = "Recorded";
	private const string k_DefaultRecordableClipName = "Recorded";
	[SerializeField] // RVA: 0xE02B54 Offset: 0xE02B54 VA: 0xE02B54
	[FormerlySerializedAsAttribute] // RVA: 0xE02B54 Offset: 0xE02B54 VA: 0xE02B54
	private TimelineClip.ClipExtrapolation m_InfiniteClipPreExtrapolation; // 0xA0
	[SerializeField] // RVA: 0xE02BA0 Offset: 0xE02BA0 VA: 0xE02BA0
	[FormerlySerializedAsAttribute] // RVA: 0xE02BA0 Offset: 0xE02BA0 VA: 0xE02BA0
	private TimelineClip.ClipExtrapolation m_InfiniteClipPostExtrapolation; // 0xA4
	[SerializeField] // RVA: 0xE02BEC Offset: 0xE02BEC VA: 0xE02BEC
	[FormerlySerializedAsAttribute] // RVA: 0xE02BEC Offset: 0xE02BEC VA: 0xE02BEC
	private Vector3 m_InfiniteClipOffsetPosition; // 0xA8
	[SerializeField] // RVA: 0xE02C38 Offset: 0xE02C38 VA: 0xE02C38
	[FormerlySerializedAsAttribute] // RVA: 0xE02C38 Offset: 0xE02C38 VA: 0xE02C38
	private Vector3 m_InfiniteClipOffsetEulerAngles; // 0xB4
	[SerializeField] // RVA: 0xE02C84 Offset: 0xE02C84 VA: 0xE02C84
	[FormerlySerializedAsAttribute] // RVA: 0xE02C84 Offset: 0xE02C84 VA: 0xE02C84
	private double m_InfiniteClipTimeOffset; // 0xC0
	[SerializeField] // RVA: 0xE02CD0 Offset: 0xE02CD0 VA: 0xE02CD0
	[FormerlySerializedAsAttribute] // RVA: 0xE02CD0 Offset: 0xE02CD0 VA: 0xE02CD0
	private bool m_InfiniteClipRemoveOffset; // 0xC8
	[SerializeField] // RVA: 0xE02D1C Offset: 0xE02D1C VA: 0xE02D1C
	private bool m_InfiniteClipApplyFootIK; // 0xC9
	[SerializeField] // RVA: 0xE02D2C Offset: 0xE02D2C VA: 0xE02D2C
	[HideInInspector] // RVA: 0xE02D2C Offset: 0xE02D2C VA: 0xE02D2C
	private AnimationPlayableAsset.LoopMode mInfiniteClipLoop; // 0xCC
	[SerializeField] // RVA: 0xE02D64 Offset: 0xE02D64 VA: 0xE02D64
	private MatchTargetFields m_MatchTargetFields; // 0xD0
	[SerializeField] // RVA: 0xE02D74 Offset: 0xE02D74 VA: 0xE02D74
	private Vector3 m_Position; // 0xD4
	[SerializeField] // RVA: 0xE02D84 Offset: 0xE02D84 VA: 0xE02D84
	private Vector3 m_EulerAngles; // 0xE0
	[SerializeField] // RVA: 0xE02D94 Offset: 0xE02D94 VA: 0xE02D94
	private AvatarMask m_AvatarMask; // 0xF0
	[SerializeField] // RVA: 0xE02DA4 Offset: 0xE02DA4 VA: 0xE02DA4
	private bool m_ApplyAvatarMask; // 0xF8
	[SerializeField] // RVA: 0xE02DB4 Offset: 0xE02DB4 VA: 0xE02DB4
	private TrackOffset m_TrackOffset; // 0xFC
	[SerializeField] // RVA: 0xE02DC4 Offset: 0xE02DC4 VA: 0xE02DC4
	[HideInInspector] // RVA: 0xE02DC4 Offset: 0xE02DC4 VA: 0xE02DC4
	private AnimationClip m_InfiniteClip; // 0x100
	[SerializeField] // RVA: 0xE02DFC Offset: 0xE02DFC VA: 0xE02DFC
	[ObsoleteAttribute] // RVA: 0xE02DFC Offset: 0xE02DFC VA: 0xE02DFC
	[HideInInspector] // RVA: 0xE02DFC Offset: 0xE02DFC VA: 0xE02DFC
	private Quaternion m_OpenClipOffsetRotation; // 0x108
	[SerializeField] // RVA: 0xE02E5C Offset: 0xE02E5C VA: 0xE02E5C
	[ObsoleteAttribute] // RVA: 0xE02E5C Offset: 0xE02E5C VA: 0xE02E5C
	[HideInInspector] // RVA: 0xE02E5C Offset: 0xE02E5C VA: 0xE02E5C
	private Quaternion m_Rotation; // 0x118
	[SerializeField] // RVA: 0xE02EBC Offset: 0xE02EBC VA: 0xE02EBC
	[ObsoleteAttribute] // RVA: 0xE02EBC Offset: 0xE02EBC VA: 0xE02EBC
	[HideInInspector] // RVA: 0xE02EBC Offset: 0xE02EBC VA: 0xE02EBC
	private bool m_ApplyOffsets; // 0x128

	// Properties
	public Vector3 position { get; set; }
	public Quaternion rotation { get; set; }
	public Vector3 eulerAngles { get; set; }
	[ObsoleteAttribute] // RVA: 0xE041AC Offset: 0xE041AC VA: 0xE041AC
	public bool applyOffsets { get; set; }
	public TrackOffset trackOffset { get; set; }
	public MatchTargetFields matchTargetFields { get; set; }
	public AnimationClip infiniteClip { get; set; }
	internal bool infiniteClipRemoveOffset { get; set; }
	public AvatarMask avatarMask { get; set; }
	public bool applyAvatarMask { get; set; }
	public override IEnumerable<PlayableBinding> outputs { get; }
	public bool inClipMode { get; }
	public Vector3 infiniteClipOffsetPosition { get; set; }
	public Quaternion infiniteClipOffsetRotation { get; set; }
	public Vector3 infiniteClipOffsetEulerAngles { get; set; }
	internal bool infiniteClipApplyFootIK { get; set; }
	internal double infiniteClipTimeOffset { get; set; }
	public TimelineClip.ClipExtrapolation infiniteClipPreExtrapolation { get; set; }
	public TimelineClip.ClipExtrapolation infiniteClipPostExtrapolation { get; set; }
	internal AnimationPlayableAsset.LoopMode infiniteClipLoop { get; set; }
	[EditorBrowsableAttribute] // RVA: 0xE041E8 Offset: 0xE041E8 VA: 0xE041E8
	[ObsoleteAttribute] // RVA: 0xE041E8 Offset: 0xE041E8 VA: 0xE041E8
	public Vector3 openClipOffsetPosition { get; set; }
	[EditorBrowsableAttribute] // RVA: 0xE0423C Offset: 0xE0423C VA: 0xE0423C
	[ObsoleteAttribute] // RVA: 0xE0423C Offset: 0xE0423C VA: 0xE0423C
	public Quaternion openClipOffsetRotation { get; set; }
	[EditorBrowsableAttribute] // RVA: 0xE04290 Offset: 0xE04290 VA: 0xE04290
	[ObsoleteAttribute] // RVA: 0xE04290 Offset: 0xE04290 VA: 0xE04290
	public Vector3 openClipOffsetEulerAngles { get; set; }
	[EditorBrowsableAttribute] // RVA: 0xE042E4 Offset: 0xE042E4 VA: 0xE042E4
	[ObsoleteAttribute] // RVA: 0xE042E4 Offset: 0xE042E4 VA: 0xE042E4
	public TimelineClip.ClipExtrapolation openClipPreExtrapolation { get; set; }
	[EditorBrowsableAttribute] // RVA: 0xE04338 Offset: 0xE04338 VA: 0xE04338
	[ObsoleteAttribute] // RVA: 0xE04338 Offset: 0xE04338 VA: 0xE04338
	public TimelineClip.ClipExtrapolation openClipPostExtrapolation { get; set; }

	// Methods

	// RVA: 0x1E43664 Offset: 0x1E43664 VA: 0x1E43664
	public Vector3 get_position() { }

	// RVA: 0x1E43670 Offset: 0x1E43670 VA: 0x1E43670
	public void set_position(Vector3 value) { }

	// RVA: 0x1E4367C Offset: 0x1E4367C VA: 0x1E4367C
	public Quaternion get_rotation() { }

	// RVA: 0x1E43704 Offset: 0x1E43704 VA: 0x1E43704
	public void set_rotation(Quaternion value) { }

	// RVA: 0x1E43744 Offset: 0x1E43744 VA: 0x1E43744
	public Vector3 get_eulerAngles() { }

	// RVA: 0x1E43750 Offset: 0x1E43750 VA: 0x1E43750
	public void set_eulerAngles(Vector3 value) { }

	// RVA: 0x1E4375C Offset: 0x1E4375C VA: 0x1E4375C
	public bool get_applyOffsets() { }

	// RVA: 0x1E43764 Offset: 0x1E43764 VA: 0x1E43764
	public void set_applyOffsets(bool value) { }

	// RVA: 0x1E43768 Offset: 0x1E43768 VA: 0x1E43768
	public TrackOffset get_trackOffset() { }

	// RVA: 0x1E43770 Offset: 0x1E43770 VA: 0x1E43770
	public void set_trackOffset(TrackOffset value) { }

	// RVA: 0x1E43778 Offset: 0x1E43778 VA: 0x1E43778
	public MatchTargetFields get_matchTargetFields() { }

	// RVA: 0x1E43780 Offset: 0x1E43780 VA: 0x1E43780
	public void set_matchTargetFields(MatchTargetFields value) { }

	// RVA: 0x1E43800 Offset: 0x1E43800 VA: 0x1E43800
	public AnimationClip get_infiniteClip() { }

	// RVA: 0x1E43808 Offset: 0x1E43808 VA: 0x1E43808
	internal void set_infiniteClip(AnimationClip value) { }

	// RVA: 0x1E43810 Offset: 0x1E43810 VA: 0x1E43810
	internal bool get_infiniteClipRemoveOffset() { }

	// RVA: 0x1E43818 Offset: 0x1E43818 VA: 0x1E43818
	internal void set_infiniteClipRemoveOffset(bool value) { }

	// RVA: 0x1E43824 Offset: 0x1E43824 VA: 0x1E43824
	public AvatarMask get_avatarMask() { }

	// RVA: 0x1E4382C Offset: 0x1E4382C VA: 0x1E4382C
	public void set_avatarMask(AvatarMask value) { }

	// RVA: 0x1E43834 Offset: 0x1E43834 VA: 0x1E43834
	public bool get_applyAvatarMask() { }

	// RVA: 0x1E4383C Offset: 0x1E4383C VA: 0x1E4383C
	public void set_applyAvatarMask(bool value) { }

	// RVA: 0x1E43848 Offset: 0x1E43848 VA: 0x1E43848 Slot: 33
	internal override bool CanCompileClips() { }

	[IteratorStateMachineAttribute] // RVA: 0xE039BC Offset: 0xE039BC VA: 0xE039BC
	// RVA: 0x1E43908 Offset: 0x1E43908 VA: 0x1E43908 Slot: 8
	public override IEnumerable<PlayableBinding> get_outputs() { }

	// RVA: 0x1E439C0 Offset: 0x1E439C0 VA: 0x1E439C0
	public bool get_inClipMode() { }

	// RVA: 0x1E43A08 Offset: 0x1E43A08 VA: 0x1E43A08
	public Vector3 get_infiniteClipOffsetPosition() { }

	// RVA: 0x1E43A14 Offset: 0x1E43A14 VA: 0x1E43A14
	public void set_infiniteClipOffsetPosition(Vector3 value) { }

	// RVA: 0x1E43A20 Offset: 0x1E43A20 VA: 0x1E43A20
	public Quaternion get_infiniteClipOffsetRotation() { }

	// RVA: 0x1E43AA8 Offset: 0x1E43AA8 VA: 0x1E43AA8
	public void set_infiniteClipOffsetRotation(Quaternion value) { }

	// RVA: 0x1E43AE8 Offset: 0x1E43AE8 VA: 0x1E43AE8
	public Vector3 get_infiniteClipOffsetEulerAngles() { }

	// RVA: 0x1E43AF4 Offset: 0x1E43AF4 VA: 0x1E43AF4
	public void set_infiniteClipOffsetEulerAngles(Vector3 value) { }

	// RVA: 0x1E43B00 Offset: 0x1E43B00 VA: 0x1E43B00
	internal bool get_infiniteClipApplyFootIK() { }

	// RVA: 0x1E43B08 Offset: 0x1E43B08 VA: 0x1E43B08
	internal void set_infiniteClipApplyFootIK(bool value) { }

	// RVA: 0x1E43B14 Offset: 0x1E43B14 VA: 0x1E43B14
	internal double get_infiniteClipTimeOffset() { }

	// RVA: 0x1E43B1C Offset: 0x1E43B1C VA: 0x1E43B1C
	internal void set_infiniteClipTimeOffset(double value) { }

	// RVA: 0x1E43B24 Offset: 0x1E43B24 VA: 0x1E43B24
	public TimelineClip.ClipExtrapolation get_infiniteClipPreExtrapolation() { }

	// RVA: 0x1E43B2C Offset: 0x1E43B2C VA: 0x1E43B2C
	public void set_infiniteClipPreExtrapolation(TimelineClip.ClipExtrapolation value) { }

	// RVA: 0x1E43B34 Offset: 0x1E43B34 VA: 0x1E43B34
	public TimelineClip.ClipExtrapolation get_infiniteClipPostExtrapolation() { }

	// RVA: 0x1E43B3C Offset: 0x1E43B3C VA: 0x1E43B3C
	public void set_infiniteClipPostExtrapolation(TimelineClip.ClipExtrapolation value) { }

	// RVA: 0x1E43B44 Offset: 0x1E43B44 VA: 0x1E43B44
	internal AnimationPlayableAsset.LoopMode get_infiniteClipLoop() { }

	// RVA: 0x1E43B4C Offset: 0x1E43B4C VA: 0x1E43B4C
	internal void set_infiniteClipLoop(AnimationPlayableAsset.LoopMode value) { }

	[ContextMenu] // RVA: 0xE03A20 Offset: 0xE03A20 VA: 0xE03A20
	// RVA: 0x1E43B54 Offset: 0x1E43B54 VA: 0x1E43B54
	private void ResetOffsets() { }

	// RVA: 0x1E43BD8 Offset: 0x1E43BD8 VA: 0x1E43BD8
	public TimelineClip CreateClip(AnimationClip clip) { }

	// RVA: 0x1E43EBC Offset: 0x1E43EBC VA: 0x1E43EBC
	public void CreateInfiniteClip(string infiniteClipName) { }

	// RVA: 0x1E43FC0 Offset: 0x1E43FC0 VA: 0x1E43FC0
	public TimelineClip CreateRecordableClip(string animClipName) { }

	// RVA: 0x1E442C0 Offset: 0x1E442C0 VA: 0x1E442C0 Slot: 30
	protected override void OnCreateClip(TimelineClip clip) { }

	// RVA: 0x1E44390 Offset: 0x1E44390 VA: 0x1E44390 Slot: 31
	protected internal override int CalculateItemsHash() { }

	// RVA: 0x1E43BD4 Offset: 0x1E43BD4 VA: 0x1E43BD4
	internal void UpdateClipOffsets() { }

	// RVA: 0x1E44444 Offset: 0x1E44444 VA: 0x1E44444
	private Playable CompileTrackPlayable(PlayableGraph graph, TrackAsset track, GameObject go, IntervalTree<RuntimeElement> tree, AppliedOffsetMode mode) { }

	// RVA: 0x1E44A14 Offset: 0x1E44A14 VA: 0x1E44A14 Slot: 35
	private Playable UnityEngine.Timeline.ILayerable.CreateLayerMixer(PlayableGraph graph, GameObject go, int inputCount) { }

	// RVA: 0x1E44A74 Offset: 0x1E44A74 VA: 0x1E44A74 Slot: 26
	internal override Playable OnCreateClipPlayableGraph(PlayableGraph graph, GameObject go, IntervalTree<RuntimeElement> tree) { }

	// RVA: 0x1E45A28 Offset: 0x1E45A28 VA: 0x1E45A28
	private Playable CreateDefaultBlend(PlayableGraph graph, GameObject go, Playable mixer, bool requireOffset) { }

	// RVA: 0x1E45A4C Offset: 0x1E45A4C VA: 0x1E45A4C
	private Playable AttachOffsetPlayable(PlayableGraph graph, Playable playable, Vector3 pos, Quaternion rot) { }

	// RVA: 0x1E4590C Offset: 0x1E4590C VA: 0x1E4590C
	private bool RequiresMotionXPlayable(AppliedOffsetMode mode, GameObject gameObject) { }

	// RVA: 0x1E45A34 Offset: 0x1E45A34 VA: 0x1E45A34
	private static bool UsesAbsoluteMotion(AppliedOffsetMode mode) { }

	// RVA: 0x1E45D90 Offset: 0x1E45D90 VA: 0x1E45D90
	private bool HasController(GameObject gameObject) { }

	// RVA: 0x1E45B9C Offset: 0x1E45B9C VA: 0x1E45B9C
	internal Animator GetBinding(PlayableDirector director) { }

	// RVA: 0x1E455D0 Offset: 0x1E455D0 VA: 0x1E455D0
	private static AnimationLayerMixerPlayable CreateGroupMixer(PlayableGraph graph, GameObject go, int inputCount) { }

	// RVA: 0x1E45650 Offset: 0x1E45650 VA: 0x1E45650
	private Playable CreateInfiniteTrackPlayable(PlayableGraph graph, GameObject go, IntervalTree<RuntimeElement> tree, AppliedOffsetMode mode) { }

	// RVA: 0x1E4486C Offset: 0x1E4486C VA: 0x1E4486C
	private Playable ApplyTrackOffset(PlayableGraph graph, Playable root, GameObject go, AppliedOffsetMode mode) { }

	// RVA: 0x1E45EFC Offset: 0x1E45EFC VA: 0x1E45EFC Slot: 27
	internal override void GetEvaluationTime(out double outStart, out double outDuration) { }

	// RVA: 0x1E45FAC Offset: 0x1E45FAC VA: 0x1E45FAC Slot: 28
	internal override void GetSequenceTime(out double outStart, out double outDuration) { }

	// RVA: 0x1E43C84 Offset: 0x1E43C84 VA: 0x1E43C84
	private void AssignAnimationClip(TimelineClip clip, AnimationClip animClip) { }

	// RVA: 0x1E460AC Offset: 0x1E460AC VA: 0x1E460AC Slot: 29
	public override void GatherProperties(PlayableDirector director, IPropertyCollector driver) { }

	// RVA: 0x1E460B0 Offset: 0x1E460B0 VA: 0x1E460B0
	private void GetAnimationClips(List<AnimationClip> animClips) { }

	// RVA: 0x1E4555C Offset: 0x1E4555C VA: 0x1E4555C
	private AppliedOffsetMode GetOffsetMode(GameObject go, bool animatesRootTransform) { }

	// RVA: 0x1E451C4 Offset: 0x1E451C4 VA: 0x1E451C4
	internal bool AnimatesRootTransform() { }

	// RVA: 0x1E46520 Offset: 0x1E46520 VA: 0x1E46520
	public Vector3 get_openClipOffsetPosition() { }

	// RVA: 0x1E4652C Offset: 0x1E4652C VA: 0x1E4652C
	public void set_openClipOffsetPosition(Vector3 value) { }

	// RVA: 0x1E46538 Offset: 0x1E46538 VA: 0x1E46538
	public Quaternion get_openClipOffsetRotation() { }

	// RVA: 0x1E4653C Offset: 0x1E4653C VA: 0x1E4653C
	public void set_openClipOffsetRotation(Quaternion value) { }

	// RVA: 0x1E4657C Offset: 0x1E4657C VA: 0x1E4657C
	public Vector3 get_openClipOffsetEulerAngles() { }

	// RVA: 0x1E46588 Offset: 0x1E46588 VA: 0x1E46588
	public void set_openClipOffsetEulerAngles(Vector3 value) { }

	// RVA: 0x1E46594 Offset: 0x1E46594 VA: 0x1E46594
	public TimelineClip.ClipExtrapolation get_openClipPreExtrapolation() { }

	// RVA: 0x1E4659C Offset: 0x1E4659C VA: 0x1E4659C
	public void set_openClipPreExtrapolation(TimelineClip.ClipExtrapolation value) { }

	// RVA: 0x1E465A4 Offset: 0x1E465A4 VA: 0x1E465A4
	public TimelineClip.ClipExtrapolation get_openClipPostExtrapolation() { }

	// RVA: 0x1E465AC Offset: 0x1E465AC VA: 0x1E465AC
	public void set_openClipPostExtrapolation(TimelineClip.ClipExtrapolation value) { }

	// RVA: 0x1E465B4 Offset: 0x1E465B4 VA: 0x1E465B4 Slot: 22
	internal override void OnUpgradeFromVersion(int oldVersion) { }

	// RVA: 0x1E46714 Offset: 0x1E46714 VA: 0x1E46714
	public void .ctor() { }
}

// Namespace: 
