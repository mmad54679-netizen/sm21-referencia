// namespace: UnityEngine.Animations
// kind: struct
// source: dump.cs lines 286219-286268

public struct AnimationLayerMixerPlayable : IPlayable, IEquatable<AnimationLayerMixerPlayable> // TypeDefIndex: 4452
{
	// Fields
	private PlayableHandle m_Handle; // 0x0
	private static readonly AnimationLayerMixerPlayable m_NullPlayable; // 0x0

	// Methods

	// RVA: 0x2B6A6F8 Offset: 0x2B6A6F8 VA: 0x2B6A6F8
	public static AnimationLayerMixerPlayable Create(PlayableGraph graph, int inputCount = 0) { }

	// RVA: 0x2B6A7A0 Offset: 0x2B6A7A0 VA: 0x2B6A7A0
	private static PlayableHandle CreateHandle(PlayableGraph graph, int inputCount = 0) { }

	// RVA: 0xF68214 Offset: 0xF68214 VA: 0xF68214
	internal void .ctor(PlayableHandle handle) { }

	// RVA: 0xF6821C Offset: 0xF6821C VA: 0xF6821C Slot: 4
	public PlayableHandle GetHandle() { }

	// RVA: 0x2B6A9F8 Offset: 0x2B6A9F8 VA: 0x2B6A9F8
	public static Playable op_Implicit(AnimationLayerMixerPlayable playable) { }

	// RVA: 0xF68228 Offset: 0xF68228 VA: 0xF68228 Slot: 5
	public bool Equals(AnimationLayerMixerPlayable other) { }

	// RVA: 0xF68230 Offset: 0xF68230 VA: 0xF68230
	public void SetLayerMaskFromAvatarMask(uint layerIndex, AvatarMask mask) { }

	[NativeThrowsAttribute] // RVA: 0xDC6E68 Offset: 0xDC6E68 VA: 0xDC6E68
	// RVA: 0x2B6A950 Offset: 0x2B6A950 VA: 0x2B6A950
	private static bool CreateHandleInternal(PlayableGraph graph, ref PlayableHandle handle) { }

	[NativeThrowsAttribute] // RVA: 0xDC6E78 Offset: 0xDC6E78 VA: 0xDC6E78
	// RVA: 0x2B6AC90 Offset: 0x2B6AC90 VA: 0x2B6AC90
	private static void SetLayerMaskFromAvatarMaskInternal(ref PlayableHandle handle, uint layerIndex, AvatarMask mask) { }

	// RVA: 0x2B6AD38 Offset: 0x2B6AD38 VA: 0x2B6AD38
	private static void .cctor() { }

	// RVA: 0x2B6ACE8 Offset: 0x2B6ACE8 VA: 0x2B6ACE8
	private static bool CreateHandleInternal_Injected(ref PlayableGraph graph, ref PlayableHandle handle) { }
}

// Namespace: UnityEngine.Animations
[NativeHeaderAttribute] // RVA: 0xDC5A4C Offset: 0xDC5A4C VA: 0xDC5A4C
[StaticAccessorAttribute] // RVA: 0xDC5A4C Offset: 0xDC5A4C VA: 0xDC5A4C
[NativeHeaderAttribute] // RVA: 0xDC5A4C Offset: 0xDC5A4C VA: 0xDC5A4C
[RequiredByNativeCodeAttribute] // RVA: 0xDC5A4C Offset: 0xDC5A4C VA: 0xDC5A4C
[NativeHeaderAttribute] // RVA: 0xDC5A4C Offset: 0xDC5A4C VA: 0xDC5A4C
