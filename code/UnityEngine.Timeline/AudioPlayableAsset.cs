// namespace: UnityEngine.Timeline
// kind: class
// source: dump.cs lines 350175-350234

public class AudioPlayableAsset : PlayableAsset, ITimelineClipAsset // TypeDefIndex: 5966
{
	// Fields
	[SerializeField] // RVA: 0xE03544 Offset: 0xE03544 VA: 0xE03544
	private AudioClip m_Clip; // 0x18
	[SerializeField] // RVA: 0xE03554 Offset: 0xE03554 VA: 0xE03554
	private bool m_Loop; // 0x20
	[SerializeField] // RVA: 0xE03564 Offset: 0xE03564 VA: 0xE03564
	[HideInInspector] // RVA: 0xE03564 Offset: 0xE03564 VA: 0xE03564
	private float m_bufferingTime; // 0x24
	[SerializeField] // RVA: 0xE0359C Offset: 0xE0359C VA: 0xE0359C
	private AudioClipProperties m_ClipProperties; // 0x28

	// Properties
	internal float bufferingTime { get; set; }
	public AudioClip clip { get; set; }
	public bool loop { get; set; }
	public override double duration { get; }
	public override IEnumerable<PlayableBinding> outputs { get; }
	public ClipCaps clipCaps { get; }

	// Methods

	// RVA: 0x1E46CC8 Offset: 0x1E46CC8 VA: 0x1E46CC8
	internal float get_bufferingTime() { }

	// RVA: 0x1E46CD0 Offset: 0x1E46CD0 VA: 0x1E46CD0
	internal void set_bufferingTime(float value) { }

	// RVA: 0x1E46CD8 Offset: 0x1E46CD8 VA: 0x1E46CD8
	public AudioClip get_clip() { }

	// RVA: 0x1E46CE0 Offset: 0x1E46CE0 VA: 0x1E46CE0
	public void set_clip(AudioClip value) { }

	// RVA: 0x1E46CE8 Offset: 0x1E46CE8 VA: 0x1E46CE8
	public bool get_loop() { }

	// RVA: 0x1E46CF0 Offset: 0x1E46CF0 VA: 0x1E46CF0
	public void set_loop(bool value) { }

	// RVA: 0x1E46CFC Offset: 0x1E46CFC VA: 0x1E46CFC Slot: 7
	public override double get_duration() { }

	[IteratorStateMachineAttribute] // RVA: 0xE03B60 Offset: 0xE03B60 VA: 0xE03B60
	// RVA: 0x1E46DC0 Offset: 0x1E46DC0 VA: 0x1E46DC0 Slot: 8
	public override IEnumerable<PlayableBinding> get_outputs() { }

	// RVA: 0x1E46E78 Offset: 0x1E46E78 VA: 0x1E46E78 Slot: 6
	public override Playable CreatePlayable(PlayableGraph graph, GameObject go) { }

	// RVA: 0x1E46FA4 Offset: 0x1E46FA4 VA: 0x1E46FA4 Slot: 9
	public ClipCaps get_clipCaps() { }

	// RVA: 0x1E46FB0 Offset: 0x1E46FB0 VA: 0x1E46FB0
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE0299C Offset: 0xE0299C VA: 0xE0299C
