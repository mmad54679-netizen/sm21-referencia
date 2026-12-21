// namespace: UnityEngine.Animations
// kind: struct
// source: dump.cs lines 286360-286401

internal struct AnimationOffsetPlayable : IPlayable, IEquatable<AnimationOffsetPlayable> // TypeDefIndex: 4455
{
	// Fields
	private PlayableHandle m_Handle; // 0x0
	private static readonly AnimationOffsetPlayable m_NullPlayable; // 0x0

	// Methods

	// RVA: 0x2B6B840 Offset: 0x2B6B840 VA: 0x2B6B840
	public static AnimationOffsetPlayable Create(PlayableGraph graph, Vector3 position, Quaternion rotation, int inputCount) { }

	// RVA: 0x2B6B940 Offset: 0x2B6B940 VA: 0x2B6B940
	private static PlayableHandle CreateHandle(PlayableGraph graph, Vector3 position, Quaternion rotation, int inputCount) { }

	// RVA: 0xF6827C Offset: 0xF6827C VA: 0xF6827C
	internal void .ctor(PlayableHandle handle) { }

	// RVA: 0xF68284 Offset: 0xF68284 VA: 0xF68284 Slot: 4
	public PlayableHandle GetHandle() { }

	// RVA: 0x2B6BC08 Offset: 0x2B6BC08 VA: 0x2B6BC08
	public static Playable op_Implicit(AnimationOffsetPlayable playable) { }

	// RVA: 0xF68290 Offset: 0xF68290 VA: 0xF68290 Slot: 5
	public bool Equals(AnimationOffsetPlayable other) { }

	[NativeThrowsAttribute] // RVA: 0xDC6EB8 Offset: 0xDC6EB8 VA: 0xDC6EB8
	// RVA: 0x2B6BB48 Offset: 0x2B6BB48 VA: 0x2B6BB48
	private static bool CreateHandleInternal(PlayableGraph graph, Vector3 position, Quaternion rotation, ref PlayableHandle handle) { }

	// RVA: 0x2B6BD64 Offset: 0x2B6BD64 VA: 0x2B6BD64
	private static void .cctor() { }

	// RVA: 0x2B6BCFC Offset: 0x2B6BCFC VA: 0x2B6BCFC
	private static bool CreateHandleInternal_Injected(ref PlayableGraph graph, ref Vector3 position, ref Quaternion rotation, ref PlayableHandle handle) { }
}

// Namespace: UnityEngine.Animations
[ExtensionAttribute] // RVA: 0xDC5C38 Offset: 0xDC5C38 VA: 0xDC5C38
[NativeHeaderAttribute] // RVA: 0xDC5C38 Offset: 0xDC5C38 VA: 0xDC5C38
[NativeHeaderAttribute] // RVA: 0xDC5C38 Offset: 0xDC5C38 VA: 0xDC5C38
[NativeHeaderAttribute] // RVA: 0xDC5C38 Offset: 0xDC5C38 VA: 0xDC5C38
