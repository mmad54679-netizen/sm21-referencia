// namespace: UnityEngine
// kind: class
// source: dump.cs lines 287685-287720

internal sealed class GUIClip // TypeDefIndex: 4488
{
	// Properties
	internal static Rect visibleRect { get; }

	// Methods

	[FreeFunctionAttribute] // RVA: 0xDCB7C4 Offset: 0xDCB7C4 VA: 0xDCB7C4
	// RVA: 0x2673B5C Offset: 0x2673B5C VA: 0x2673B5C
	internal static Rect get_visibleRect() { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDCB7FC Offset: 0xDCB7FC VA: 0xDCB7FC
	// RVA: 0x2677AA4 Offset: 0x2677AA4 VA: 0x2677AA4
	internal static void Internal_Push(Rect screenRect, Vector2 scrollOffset, Vector2 renderOffset, bool resetOffset) { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDCB874 Offset: 0xDCB874 VA: 0xDCB874
	// RVA: 0x2675600 Offset: 0x2675600 VA: 0x2675600
	internal static void Internal_Pop() { }

	// RVA: 0x26755C0 Offset: 0x26755C0 VA: 0x26755C0
	internal static void Push(Rect screenRect, Vector2 scrollOffset, Vector2 renderOffset, bool resetOffset) { }

	// RVA: 0x2676BF8 Offset: 0x2676BF8 VA: 0x2676BF8
	internal static void Pop() { }

	// RVA: 0x2677A64 Offset: 0x2677A64 VA: 0x2677A64
	private static void get_visibleRect_Injected(out Rect ret) { }

	// RVA: 0x2677B0C Offset: 0x2677B0C VA: 0x2677B0C
	private static void Internal_Push_Injected(ref Rect screenRect, ref Vector2 scrollOffset, ref Vector2 renderOffset, bool resetOffset) { }
}

// Namespace: UnityEngine
[RequiredByNativeCodeAttribute] // RVA: 0xDCA47C Offset: 0xDCA47C VA: 0xDCA47C
[NativeHeaderAttribute] // RVA: 0xDCA47C Offset: 0xDCA47C VA: 0xDCA47C
[Serializable]
