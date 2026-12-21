// namespace: UnityEngine.Timeline
// kind: class
// source: dump.cs lines 351051-351102

internal class ScheduleRuntimeClip : RuntimeClipBase // TypeDefIndex: 5984
{
	// Fields
	private TimelineClip m_Clip; // 0x18
	private Playable m_Playable; // 0x20
	private Playable m_ParentMixer; // 0x30
	private double m_StartDelay; // 0x40
	private double m_FinishTail; // 0x48
	private bool m_Started; // 0x50

	// Properties
	public override double start { get; }
	public override double duration { get; }
	public TimelineClip clip { get; }
	public Playable mixer { get; }
	public Playable playable { get; }
	public override bool enable { set; }

	// Methods

	// RVA: 0x1E50D6C Offset: 0x1E50D6C VA: 0x1E50D6C Slot: 11
	public override double get_start() { }

	// RVA: 0x1E50DF4 Offset: 0x1E50DF4 VA: 0x1E50DF4 Slot: 12
	public override double get_duration() { }

	// RVA: 0x1E50E44 Offset: 0x1E50E44 VA: 0x1E50E44
	public void SetTime(double time) { }

	// RVA: 0x1E50EA4 Offset: 0x1E50EA4 VA: 0x1E50EA4
	public TimelineClip get_clip() { }

	// RVA: 0x1E50EAC Offset: 0x1E50EAC VA: 0x1E50EAC
	public Playable get_mixer() { }

	// RVA: 0x1E50EB8 Offset: 0x1E50EB8 VA: 0x1E50EB8
	public Playable get_playable() { }

	// RVA: 0x1E4799C Offset: 0x1E4799C VA: 0x1E4799C
	public void .ctor(TimelineClip clip, Playable clipPlayable, Playable parentMixer, double startDelay = 0.2, double finishTail = 0.1) { }

	// RVA: 0x1E50EC4 Offset: 0x1E50EC4 VA: 0x1E50EC4
	private void Create(TimelineClip clip, Playable clipPlayable, Playable parentMixer, double startDelay, double finishTail) { }

	// RVA: 0x1E50F64 Offset: 0x1E50F64 VA: 0x1E50F64 Slot: 8
	public override void set_enable(bool value) { }

	// RVA: 0x1E5105C Offset: 0x1E5105C VA: 0x1E5105C Slot: 9
	public override void EvaluateAt(double localTime, FrameData frameData) { }
}

// Namespace: UnityEngine.Timeline
