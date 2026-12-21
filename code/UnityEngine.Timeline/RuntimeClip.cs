// namespace: UnityEngine.Timeline
// kind: class
// source: dump.cs lines 350927-350981

internal class RuntimeClip : RuntimeClipBase // TypeDefIndex: 5981
{
	// Fields
	private TimelineClip m_Clip; // 0x18
	private Playable m_Playable; // 0x20
	private Playable m_ParentMixer; // 0x30

	// Properties
	public override double start { get; }
	public override double duration { get; }
	public TimelineClip clip { get; }
	public Playable mixer { get; }
	public Playable playable { get; }
	public override bool enable { set; }

	// Methods

	// RVA: 0x1E502F8 Offset: 0x1E502F8 VA: 0x1E502F8 Slot: 11
	public override double get_start() { }

	// RVA: 0x1E5033C Offset: 0x1E5033C VA: 0x1E5033C Slot: 12
	public override double get_duration() { }

	// RVA: 0x1E4480C Offset: 0x1E4480C VA: 0x1E4480C
	public void .ctor(TimelineClip clip, Playable clipPlayable, Playable parentMixer) { }

	// RVA: 0x1E5035C Offset: 0x1E5035C VA: 0x1E5035C
	private void Create(TimelineClip clip, Playable clipPlayable, Playable parentMixer) { }

	// RVA: 0x1E503E8 Offset: 0x1E503E8 VA: 0x1E503E8
	public TimelineClip get_clip() { }

	// RVA: 0x1E503F0 Offset: 0x1E503F0 VA: 0x1E503F0
	public Playable get_mixer() { }

	// RVA: 0x1E503FC Offset: 0x1E503FC VA: 0x1E503FC
	public Playable get_playable() { }

	// RVA: 0x1E50408 Offset: 0x1E50408 VA: 0x1E50408 Slot: 8
	public override void set_enable(bool value) { }

	// RVA: 0x1E50550 Offset: 0x1E50550 VA: 0x1E50550
	public void SetTime(double time) { }

	// RVA: 0x1E505B0 Offset: 0x1E505B0 VA: 0x1E505B0
	public void SetDuration(double duration) { }

	// RVA: 0x1E50610 Offset: 0x1E50610 VA: 0x1E50610 Slot: 9
	public override void EvaluateAt(double localTime, FrameData frameData) { }

	// RVA: 0x1E50C14 Offset: 0x1E50C14 VA: 0x1E50C14 Slot: 10
	public override void Reset() { }
}

// Namespace: UnityEngine.Timeline
