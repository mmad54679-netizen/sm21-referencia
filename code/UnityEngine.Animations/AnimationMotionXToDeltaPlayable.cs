// namespace: UnityEngine.Animations
// kind: struct
// source: dump.cs lines 286310-286359

internal struct AnimationMotionXToDeltaPlayable : IPlayable, IEquatable<AnimationMotionXToDeltaPlayable> // TypeDefIndex: 4454
{
	// Fields
	private PlayableHandle m_Handle; // 0x0
	private static readonly AnimationMotionXToDeltaPlayable m_NullPlayable; // 0x0

	// Methods

	// RVA: 0x2B6B2BC Offset: 0x2B6B2BC VA: 0x2B6B2BC
	public static AnimationMotionXToDeltaPlayable Create(PlayableGraph graph) { }

	// RVA: 0x2B6B35C Offset: 0x2B6B35C VA: 0x2B6B35C
	private static PlayableHandle CreateHandle(PlayableGraph graph) { }

	// RVA: 0xF68254 Offset: 0xF68254 VA: 0xF68254
	private void .ctor(PlayableHandle handle) { }

	// RVA: 0xF6825C Offset: 0xF6825C VA: 0xF6825C Slot: 4
	public PlayableHandle GetHandle() { }

	// RVA: 0x2B6B5B0 Offset: 0x2B6B5B0 VA: 0x2B6B5B0
	public static Playable op_Implicit(AnimationMotionXToDeltaPlayable playable) { }

	// RVA: 0xF68268 Offset: 0xF68268 VA: 0xF68268 Slot: 5
	public bool Equals(AnimationMotionXToDeltaPlayable other) { }

	// RVA: 0xF68270 Offset: 0xF68270 VA: 0xF68270
	public void SetAbsoluteMotion(bool value) { }

	[NativeThrowsAttribute] // RVA: 0xDC6E98 Offset: 0xDC6E98 VA: 0xDC6E98
	// RVA: 0x2B6B508 Offset: 0x2B6B508 VA: 0x2B6B508
	private static bool CreateHandleInternal(PlayableGraph graph, ref PlayableHandle handle) { }

	[NativeThrowsAttribute] // RVA: 0xDC6EA8 Offset: 0xDC6EA8 VA: 0xDC6EA8
	// RVA: 0x2B6B700 Offset: 0x2B6B700 VA: 0x2B6B700
	private static void SetAbsoluteMotionInternal(ref PlayableHandle handle, bool value) { }

	// RVA: 0x2B6B7A0 Offset: 0x2B6B7A0 VA: 0x2B6B7A0
	private static void .cctor() { }

	// RVA: 0x2B6B750 Offset: 0x2B6B750 VA: 0x2B6B750
	private static bool CreateHandleInternal_Injected(ref PlayableGraph graph, ref PlayableHandle handle) { }
}

// Namespace: UnityEngine.Animations
[StaticAccessorAttribute] // RVA: 0xDC5B7C Offset: 0xDC5B7C VA: 0xDC5B7C
[RequiredByNativeCodeAttribute] // RVA: 0xDC5B7C Offset: 0xDC5B7C VA: 0xDC5B7C
[NativeHeaderAttribute] // RVA: 0xDC5B7C Offset: 0xDC5B7C VA: 0xDC5B7C
[NativeHeaderAttribute] // RVA: 0xDC5B7C Offset: 0xDC5B7C VA: 0xDC5B7C
[NativeHeaderAttribute] // RVA: 0xDC5B7C Offset: 0xDC5B7C VA: 0xDC5B7C
