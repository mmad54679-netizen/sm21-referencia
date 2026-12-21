// namespace: UnityEngine.Animations
// kind: struct
// source: dump.cs lines 286444-286492

public struct AnimationPlayableOutput : IPlayableOutput // TypeDefIndex: 4458
{
	// Fields
	private PlayableOutputHandle m_Handle; // 0x0

	// Properties
	public static AnimationPlayableOutput Null { get; }

	// Methods

	// RVA: 0x2B6BF68 Offset: 0x2B6BF68 VA: 0x2B6BF68
	public static AnimationPlayableOutput Create(PlayableGraph graph, string name, Animator target) { }

	// RVA: 0xF68298 Offset: 0xF68298 VA: 0xF68298
	internal void .ctor(PlayableOutputHandle handle) { }

	// RVA: 0x2B6C0F8 Offset: 0x2B6C0F8 VA: 0x2B6C0F8
	public static AnimationPlayableOutput get_Null() { }

	// RVA: 0xF682A0 Offset: 0xF682A0 VA: 0xF682A0 Slot: 4
	public PlayableOutputHandle GetHandle() { }

	// RVA: 0x2B6C01C Offset: 0x2B6C01C VA: 0x2B6C01C
	public static PlayableOutput op_Implicit(AnimationPlayableOutput output) { }

	// RVA: 0x2B6C298 Offset: 0x2B6C298 VA: 0x2B6C298
	public static AnimationPlayableOutput op_Explicit(PlayableOutput output) { }

	// RVA: 0xF682AC Offset: 0xF682AC VA: 0xF682AC
	public Animator GetTarget() { }

	// RVA: 0xF682EC Offset: 0xF682EC VA: 0xF682EC
	public void SetTarget(Animator value) { }

	[NativeThrowsAttribute] // RVA: 0xDC6EF8 Offset: 0xDC6EF8 VA: 0xDC6EF8
	// RVA: 0x2B6C320 Offset: 0x2B6C320 VA: 0x2B6C320
	private static Animator InternalGetTarget(ref PlayableOutputHandle handle) { }

	[NativeThrowsAttribute] // RVA: 0xDC6F08 Offset: 0xDC6F08 VA: 0xDC6F08
	// RVA: 0x2B6C360 Offset: 0x2B6C360 VA: 0x2B6C360
	private static void InternalSetTarget(ref PlayableOutputHandle handle, Animator target) { }
}

// Namespace: UnityEngine.Animations
[RequiredByNativeCodeAttribute] // RVA: 0xDC5EB0 Offset: 0xDC5EB0 VA: 0xDC5EB0
[StaticAccessorAttribute] // RVA: 0xDC5EB0 Offset: 0xDC5EB0 VA: 0xDC5EB0
[NativeHeaderAttribute] // RVA: 0xDC5EB0 Offset: 0xDC5EB0 VA: 0xDC5EB0
[NativeHeaderAttribute] // RVA: 0xDC5EB0 Offset: 0xDC5EB0 VA: 0xDC5EB0
[NativeHeaderAttribute] // RVA: 0xDC5EB0 Offset: 0xDC5EB0 VA: 0xDC5EB0
