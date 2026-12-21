// namespace: UnityEngine.Audio
// kind: struct
// source: dump.cs lines 287070-287115

public struct AudioPlayableOutput : IPlayableOutput // TypeDefIndex: 4478
{
	// Fields
	private PlayableOutputHandle m_Handle; // 0x0

	// Properties
	public static AudioPlayableOutput Null { get; }

	// Methods

	// RVA: 0x2BB0024 Offset: 0x2BB0024 VA: 0x2BB0024
	public static AudioPlayableOutput Create(PlayableGraph graph, string name, AudioSource target) { }

	// RVA: 0xF6B730 Offset: 0xF6B730 VA: 0xF6B730
	internal void .ctor(PlayableOutputHandle handle) { }

	// RVA: 0x2BB0164 Offset: 0x2BB0164 VA: 0x2BB0164
	public static AudioPlayableOutput get_Null() { }

	// RVA: 0xF6B738 Offset: 0xF6B738 VA: 0xF6B738 Slot: 4
	public PlayableOutputHandle GetHandle() { }

	// RVA: 0x2BB00D8 Offset: 0x2BB00D8 VA: 0x2BB00D8
	public static PlayableOutput op_Implicit(AudioPlayableOutput output) { }

	// RVA: 0x2BB0304 Offset: 0x2BB0304 VA: 0x2BB0304
	public static AudioPlayableOutput op_Explicit(PlayableOutput output) { }

	// RVA: 0xF6B744 Offset: 0xF6B744 VA: 0xF6B744
	public void SetTarget(AudioSource value) { }

	// RVA: 0xF6B794 Offset: 0xF6B794 VA: 0xF6B794
	public void SetEvaluateOnSeek(bool value) { }

	[NativeThrowsAttribute] // RVA: 0xDC8E18 Offset: 0xDC8E18 VA: 0xDC8E18
	// RVA: 0x2BB034C Offset: 0x2BB034C VA: 0x2BB034C
	private static void InternalSetTarget(ref PlayableOutputHandle output, AudioSource target) { }

	[NativeThrowsAttribute] // RVA: 0xDC8E28 Offset: 0xDC8E28 VA: 0xDC8E28
	// RVA: 0x2BB03EC Offset: 0x2BB03EC VA: 0x2BB03EC
	private static void InternalSetEvaluateOnSeek(ref PlayableOutputHandle output, bool value) { }
}

// Namespace: UnityEngine.Experimental.Audio
[NativeTypeAttribute] // RVA: 0xDC8AA8 Offset: 0xDC8AA8 VA: 0xDC8AA8
[StaticAccessorAttribute] // RVA: 0xDC8AA8 Offset: 0xDC8AA8 VA: 0xDC8AA8
