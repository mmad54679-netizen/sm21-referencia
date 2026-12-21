// namespace: UnityEngine.Timeline
// kind: class
// source: dump.cs lines 348133-348293

public class AnimationPlayableAsset : PlayableAsset, ITimelineClipAsset, IPropertyPreview, ISerializationCallbackReceiver // TypeDefIndex: 5931
{
	// Fields
	[SerializeField] // RVA: 0xE02A2C Offset: 0xE02A2C VA: 0xE02A2C
	private AnimationClip m_Clip; // 0x18
	[SerializeField] // RVA: 0xE02A3C Offset: 0xE02A3C VA: 0xE02A3C
	private Vector3 m_Position; // 0x20
	[SerializeField] // RVA: 0xE02A4C Offset: 0xE02A4C VA: 0xE02A4C
	private Vector3 m_EulerAngles; // 0x2C
	[SerializeField] // RVA: 0xE02A5C Offset: 0xE02A5C VA: 0xE02A5C
	private bool m_UseTrackMatchFields; // 0x38
	[SerializeField] // RVA: 0xE02A6C Offset: 0xE02A6C VA: 0xE02A6C
	private MatchTargetFields m_MatchTargetFields; // 0x3C
	[SerializeField] // RVA: 0xE02A7C Offset: 0xE02A7C VA: 0xE02A7C
	private bool m_RemoveStartOffset; // 0x40
	[SerializeField] // RVA: 0xE02A8C Offset: 0xE02A8C VA: 0xE02A8C
	private bool m_ApplyFootIK; // 0x41
	[SerializeField] // RVA: 0xE02A9C Offset: 0xE02A9C VA: 0xE02A9C
	private AnimationPlayableAsset.LoopMode m_Loop; // 0x44
	[CompilerGeneratedAttribute] // RVA: 0xE02AAC Offset: 0xE02AAC VA: 0xE02AAC
	private AppliedOffsetMode <appliedOffsetMode>k__BackingField; // 0x48
	private static readonly int k_LatestVersion; // 0x0
	[SerializeField] // RVA: 0xE02ABC Offset: 0xE02ABC VA: 0xE02ABC
	[HideInInspector] // RVA: 0xE02ABC Offset: 0xE02ABC VA: 0xE02ABC
	private int m_Version; // 0x4C
	[SerializeField] // RVA: 0xE02AF4 Offset: 0xE02AF4 VA: 0xE02AF4
	[ObsoleteAttribute] // RVA: 0xE02AF4 Offset: 0xE02AF4 VA: 0xE02AF4
	[HideInInspector] // RVA: 0xE02AF4 Offset: 0xE02AF4 VA: 0xE02AF4
	private Quaternion m_Rotation; // 0x50

	// Properties
	public Vector3 position { get; set; }
	public Quaternion rotation { get; set; }
	public Vector3 eulerAngles { get; set; }
	public bool useTrackMatchFields { get; set; }
	public MatchTargetFields matchTargetFields { get; set; }
	public bool removeStartOffset { get; set; }
	public bool applyFootIK { get; set; }
	public AnimationPlayableAsset.LoopMode loop { get; set; }
	internal bool hasRootTransforms { get; }
	internal AppliedOffsetMode appliedOffsetMode { get; set; }
	public AnimationClip clip { get; set; }
	public override double duration { get; }
	public override IEnumerable<PlayableBinding> outputs { get; }
	public ClipCaps clipCaps { get; }

	// Methods

	// RVA: 0x1E42028 Offset: 0x1E42028 VA: 0x1E42028
	public Vector3 get_position() { }

	// RVA: 0x1E42034 Offset: 0x1E42034 VA: 0x1E42034
	public void set_position(Vector3 value) { }

	// RVA: 0x1E42040 Offset: 0x1E42040 VA: 0x1E42040
	public Quaternion get_rotation() { }

	// RVA: 0x1E420C8 Offset: 0x1E420C8 VA: 0x1E420C8
	public void set_rotation(Quaternion value) { }

	// RVA: 0x1E42108 Offset: 0x1E42108 VA: 0x1E42108
	public Vector3 get_eulerAngles() { }

	// RVA: 0x1E42114 Offset: 0x1E42114 VA: 0x1E42114
	public void set_eulerAngles(Vector3 value) { }

	// RVA: 0x1E42120 Offset: 0x1E42120 VA: 0x1E42120
	public bool get_useTrackMatchFields() { }

	// RVA: 0x1E42128 Offset: 0x1E42128 VA: 0x1E42128
	public void set_useTrackMatchFields(bool value) { }

	// RVA: 0x1E42134 Offset: 0x1E42134 VA: 0x1E42134
	public MatchTargetFields get_matchTargetFields() { }

	// RVA: 0x1E4213C Offset: 0x1E4213C VA: 0x1E4213C
	public void set_matchTargetFields(MatchTargetFields value) { }

	// RVA: 0x1E42144 Offset: 0x1E42144 VA: 0x1E42144
	public bool get_removeStartOffset() { }

	// RVA: 0x1E4214C Offset: 0x1E4214C VA: 0x1E4214C
	public void set_removeStartOffset(bool value) { }

	// RVA: 0x1E42158 Offset: 0x1E42158 VA: 0x1E42158
	public bool get_applyFootIK() { }

	// RVA: 0x1E42160 Offset: 0x1E42160 VA: 0x1E42160
	public void set_applyFootIK(bool value) { }

	// RVA: 0x1E4216C Offset: 0x1E4216C VA: 0x1E4216C
	public AnimationPlayableAsset.LoopMode get_loop() { }

	// RVA: 0x1E42174 Offset: 0x1E42174 VA: 0x1E42174
	public void set_loop(AnimationPlayableAsset.LoopMode value) { }

	// RVA: 0x1E4217C Offset: 0x1E4217C VA: 0x1E4217C
	internal bool get_hasRootTransforms() { }

	[CompilerGeneratedAttribute] // RVA: 0xE03918 Offset: 0xE03918 VA: 0xE03918
	// RVA: 0x1E42308 Offset: 0x1E42308 VA: 0x1E42308
	internal AppliedOffsetMode get_appliedOffsetMode() { }

	[CompilerGeneratedAttribute] // RVA: 0xE03928 Offset: 0xE03928 VA: 0xE03928
	// RVA: 0x1E42310 Offset: 0x1E42310 VA: 0x1E42310
	internal void set_appliedOffsetMode(AppliedOffsetMode value) { }

	// RVA: 0x1E42318 Offset: 0x1E42318 VA: 0x1E42318
	public AnimationClip get_clip() { }

	// RVA: 0x1E42320 Offset: 0x1E42320 VA: 0x1E42320
	public void set_clip(AnimationClip value) { }

	// RVA: 0x1E423E4 Offset: 0x1E423E4 VA: 0x1E423E4 Slot: 7
	public override double get_duration() { }

	[IteratorStateMachineAttribute] // RVA: 0xE03938 Offset: 0xE03938 VA: 0xE03938
	// RVA: 0x1E42614 Offset: 0x1E42614 VA: 0x1E42614 Slot: 8
	public override IEnumerable<PlayableBinding> get_outputs() { }

	// RVA: 0x1E426CC Offset: 0x1E426CC VA: 0x1E426CC Slot: 6
	public override Playable CreatePlayable(PlayableGraph graph, GameObject go) { }

	// RVA: 0x1E427BC Offset: 0x1E427BC VA: 0x1E427BC
	internal static Playable CreatePlayable(PlayableGraph graph, AnimationClip clip, Vector3 positionOffset, Vector3 eulerOffset, bool removeStartOffset, AppliedOffsetMode mode, bool applyFootIK, AnimationPlayableAsset.LoopMode loop) { }

	// RVA: 0x1E42B94 Offset: 0x1E42B94 VA: 0x1E42B94
	private static bool ShouldApplyOffset(AppliedOffsetMode mode, AnimationClip clip) { }

	// RVA: 0x1E42B74 Offset: 0x1E42B74 VA: 0x1E42B74
	private static bool ShouldApplyScaleRemove(AppliedOffsetMode mode) { }

	// RVA: 0x1E42C24 Offset: 0x1E42C24 VA: 0x1E42C24 Slot: 9
	public ClipCaps get_clipCaps() { }

	// RVA: 0x1E42D24 Offset: 0x1E42D24 VA: 0x1E42D24
	public void ResetOffsets() { }

	// RVA: 0x1E42DA4 Offset: 0x1E42DA4 VA: 0x1E42DA4 Slot: 10
	public void GatherProperties(PlayableDirector director, IPropertyCollector driver) { }

	// RVA: 0x1E4222C Offset: 0x1E4222C VA: 0x1E4222C
	internal static bool HasRootTransforms(AnimationClip clip) { }

	// RVA: 0x1E42E68 Offset: 0x1E42E68 VA: 0x1E42E68 Slot: 11
	private void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	// RVA: 0x1E42ED8 Offset: 0x1E42ED8 VA: 0x1E42ED8 Slot: 12
	private void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	// RVA: 0x1E42F78 Offset: 0x1E42F78 VA: 0x1E42F78
	private void OnUpgradeFromVersion(int oldVersion) { }

	// RVA: 0x1E42FC0 Offset: 0x1E42FC0 VA: 0x1E42FC0
	public void .ctor() { }

	// RVA: 0x1E430B8 Offset: 0x1E430B8 VA: 0x1E430B8
	private static void .cctor() { }
}

// Namespace: 
