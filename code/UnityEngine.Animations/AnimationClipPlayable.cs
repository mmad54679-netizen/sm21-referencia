// namespace: UnityEngine.Animations
// kind: struct
// source: dump.cs lines 286141-286206

public struct AnimationClipPlayable : IPlayable, IEquatable<AnimationClipPlayable> // TypeDefIndex: 4450
{
	// Fields
	private PlayableHandle m_Handle; // 0x0

	// Methods

	// RVA: 0x2B6A134 Offset: 0x2B6A134 VA: 0x2B6A134
	public static AnimationClipPlayable Create(PlayableGraph graph, AnimationClip clip) { }

	// RVA: 0x2B6A170 Offset: 0x2B6A170 VA: 0x2B6A170
	private static PlayableHandle CreateHandle(PlayableGraph graph, AnimationClip clip) { }

	// RVA: 0xF680B8 Offset: 0xF680B8 VA: 0xF680B8
	internal void .ctor(PlayableHandle handle) { }

	// RVA: 0xF680C0 Offset: 0xF680C0 VA: 0xF680C0 Slot: 4
	public PlayableHandle GetHandle() { }

	// RVA: 0x2B6A364 Offset: 0x2B6A364 VA: 0x2B6A364
	public static Playable op_Implicit(AnimationClipPlayable playable) { }

	// RVA: 0xF680CC Offset: 0xF680CC VA: 0xF680CC Slot: 5
	public bool Equals(AnimationClipPlayable other) { }

	// RVA: 0xF680D4 Offset: 0xF680D4 VA: 0xF680D4
	public void SetApplyFootIK(bool value) { }

	// RVA: 0xF68124 Offset: 0xF68124 VA: 0xF68124
	internal void SetRemoveStartOffset(bool value) { }

	// RVA: 0xF68174 Offset: 0xF68174 VA: 0xF68174
	internal void SetOverrideLoopTime(bool value) { }

	// RVA: 0xF681C4 Offset: 0xF681C4 VA: 0xF681C4
	internal void SetLoopTime(bool value) { }

	[NativeThrowsAttribute] // RVA: 0xDC6E18 Offset: 0xDC6E18 VA: 0xDC6E18
	// RVA: 0x2B6A2F0 Offset: 0x2B6A2F0 VA: 0x2B6A2F0
	private static bool CreateHandleInternal(PlayableGraph graph, AnimationClip clip, ref PlayableHandle handle) { }

	[NativeThrowsAttribute] // RVA: 0xDC6E28 Offset: 0xDC6E28 VA: 0xDC6E28
	// RVA: 0x2B6A470 Offset: 0x2B6A470 VA: 0x2B6A470
	private static void SetApplyFootIKInternal(ref PlayableHandle handle, bool value) { }

	[NativeThrowsAttribute] // RVA: 0xDC6E38 Offset: 0xDC6E38 VA: 0xDC6E38
	// RVA: 0x2B6A510 Offset: 0x2B6A510 VA: 0x2B6A510
	private static void SetRemoveStartOffsetInternal(ref PlayableHandle handle, bool value) { }

	[NativeThrowsAttribute] // RVA: 0xDC6E48 Offset: 0xDC6E48 VA: 0xDC6E48
	// RVA: 0x2B6A5B0 Offset: 0x2B6A5B0 VA: 0x2B6A5B0
	private static void SetOverrideLoopTimeInternal(ref PlayableHandle handle, bool value) { }

	[NativeThrowsAttribute] // RVA: 0xDC6E58 Offset: 0xDC6E58 VA: 0xDC6E58
	// RVA: 0x2B6A650 Offset: 0x2B6A650 VA: 0x2B6A650
	private static void SetLoopTimeInternal(ref PlayableHandle handle, bool value) { }

	// RVA: 0x2B6A6A0 Offset: 0x2B6A6A0 VA: 0x2B6A6A0
	private static bool CreateHandleInternal_Injected(ref PlayableGraph graph, AnimationClip clip, ref PlayableHandle handle) { }
}

// Namespace: UnityEngine.Animations
[RequiredByNativeCodeAttribute] // RVA: 0xDC58FC Offset: 0xDC58FC VA: 0xDC58FC
[NativeHeaderAttribute] // RVA: 0xDC58FC Offset: 0xDC58FC VA: 0xDC58FC
[MovedFromAttribute] // RVA: 0xDC58FC Offset: 0xDC58FC VA: 0xDC58FC
[NativeHeaderAttribute] // RVA: 0xDC58FC Offset: 0xDC58FC VA: 0xDC58FC
