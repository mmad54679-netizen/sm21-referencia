// namespace: UnityEngine.Timeline
// kind: class
// source: dump.cs lines 351757-351784

public class TimeControlPlayable : PlayableBehaviour // TypeDefIndex: 6008
{
	// Fields
	private ITimeControl m_timeControl; // 0x10
	private bool m_started; // 0x18

	// Methods

	// RVA: 0x1E4A450 Offset: 0x1E4A450 VA: 0x1E4A450
	public static ScriptPlayable<TimeControlPlayable> Create(PlayableGraph graph, ITimeControl timeControl) { }

	// RVA: 0x1E522FC Offset: 0x1E522FC VA: 0x1E522FC
	public void Initialize(ITimeControl timeControl) { }

	// RVA: 0x1E52304 Offset: 0x1E52304 VA: 0x1E52304 Slot: 19
	public override void PrepareFrame(Playable playable, FrameData info) { }

	// RVA: 0x1E523FC Offset: 0x1E523FC VA: 0x1E523FC Slot: 17
	public override void OnBehaviourPlay(Playable playable, FrameData info) { }

	// RVA: 0x1E524C0 Offset: 0x1E524C0 VA: 0x1E524C0 Slot: 18
	public override void OnBehaviourPause(Playable playable, FrameData info) { }

	// RVA: 0x1E52580 Offset: 0x1E52580 VA: 0x1E52580
	public void .ctor() { }
}

// Namespace: UnityEngine.Timeline
