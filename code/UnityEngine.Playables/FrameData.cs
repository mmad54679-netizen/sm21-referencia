// namespace: UnityEngine.Playables
// kind: struct
// source: dump.cs lines 281368-281422

public struct FrameData // TypeDefIndex: 4312
{
	// Fields
	internal ulong m_FrameID; // 0x0
	internal double m_DeltaTime; // 0x8
	internal float m_Weight; // 0x10
	internal float m_EffectiveWeight; // 0x14
	internal double m_EffectiveParentDelay; // 0x18
	internal float m_EffectiveParentSpeed; // 0x20
	internal float m_EffectiveSpeed; // 0x24
	internal FrameData.Flags m_Flags; // 0x28
	internal PlayableOutput m_Output; // 0x30

	// Properties
	public float deltaTime { get; }
	public float effectiveSpeed { get; }
	public FrameData.EvaluationType evaluationType { get; }
	public bool seekOccurred { get; }
	public bool timeLooped { get; }
	public bool timeHeld { get; }
	public PlayableOutput output { get; }
	public PlayState effectivePlayState { get; }

	// Methods

	// RVA: 0xF5B400 Offset: 0xF5B400 VA: 0xF5B400
	private bool HasFlags(FrameData.Flags flag) { }

	// RVA: 0xF5B410 Offset: 0xF5B410 VA: 0xF5B410
	public float get_deltaTime() { }

	// RVA: 0xF5B41C Offset: 0xF5B41C VA: 0xF5B41C
	public float get_effectiveSpeed() { }

	// RVA: 0xF5B424 Offset: 0xF5B424 VA: 0xF5B424
	public FrameData.EvaluationType get_evaluationType() { }

	// RVA: 0xF5B434 Offset: 0xF5B434 VA: 0xF5B434
	public bool get_seekOccurred() { }

	// RVA: 0xF5B440 Offset: 0xF5B440 VA: 0xF5B440
	public bool get_timeLooped() { }

	// RVA: 0xF5B44C Offset: 0xF5B44C VA: 0xF5B44C
	public bool get_timeHeld() { }

	// RVA: 0xF5B458 Offset: 0xF5B458 VA: 0xF5B458
	public PlayableOutput get_output() { }

	// RVA: 0xF5B464 Offset: 0xF5B464 VA: 0xF5B464
	public PlayState get_effectivePlayState() { }
}

// Namespace: 
[FlagsAttribute] // RVA: 0xDB17F8 Offset: 0xDB17F8 VA: 0xDB17F8
