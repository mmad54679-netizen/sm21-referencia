// namespace: UnityEngine.Animations
// kind: struct
// source: dump.cs lines 286269-286309

public struct AnimationMixerPlayable : IPlayable, IEquatable<AnimationMixerPlayable> // TypeDefIndex: 4453
{
	// Fields
	private PlayableHandle m_Handle; // 0x0
	private static readonly AnimationMixerPlayable m_NullPlayable; // 0x0

	// Methods

	// RVA: 0x2B6ADD8 Offset: 0x2B6ADD8 VA: 0x2B6ADD8
	public static AnimationMixerPlayable Create(PlayableGraph graph, int inputCount = 0, bool normalizeWeights = False) { }

	// RVA: 0x2B6AE90 Offset: 0x2B6AE90 VA: 0x2B6AE90
	private static PlayableHandle CreateHandle(PlayableGraph graph, int inputCount = 0, bool normalizeWeights = False) { }

	// RVA: 0xF68238 Offset: 0xF68238 VA: 0xF68238
	internal void .ctor(PlayableHandle handle) { }

	// RVA: 0xF68240 Offset: 0xF68240 VA: 0xF68240 Slot: 4
	public PlayableHandle GetHandle() { }

	// RVA: 0x2B6B108 Offset: 0x2B6B108 VA: 0x2B6B108
	public static Playable op_Implicit(AnimationMixerPlayable playable) { }

	// RVA: 0xF6824C Offset: 0xF6824C VA: 0xF6824C Slot: 5
	public bool Equals(AnimationMixerPlayable other) { }

	[NativeThrowsAttribute] // RVA: 0xDC6E88 Offset: 0xDC6E88 VA: 0xDC6E88
	// RVA: 0x2B6B050 Offset: 0x2B6B050 VA: 0x2B6B050
	private static bool CreateHandleInternal(PlayableGraph graph, bool normalizeWeights, ref PlayableHandle handle) { }

	// RVA: 0x2B6B21C Offset: 0x2B6B21C VA: 0x2B6B21C
	private static void .cctor() { }

	// RVA: 0x2B6B1C4 Offset: 0x2B6B1C4 VA: 0x2B6B1C4
	private static bool CreateHandleInternal_Injected(ref PlayableGraph graph, bool normalizeWeights, ref PlayableHandle handle) { }
}

// Namespace: UnityEngine.Animations
[NativeHeaderAttribute] // RVA: 0xDC5B08 Offset: 0xDC5B08 VA: 0xDC5B08
[StaticAccessorAttribute] // RVA: 0xDC5B08 Offset: 0xDC5B08 VA: 0xDC5B08
[RequiredByNativeCodeAttribute] // RVA: 0xDC5B08 Offset: 0xDC5B08 VA: 0xDC5B08
