// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 300327-300402

public class LayoutRebuilder : ICanvasElement // TypeDefIndex: 4777
{
	// Fields
	private RectTransform m_ToRebuild; // 0x10
	private int m_CachedHashFromTransform; // 0x18
	private static ObjectPool<LayoutRebuilder> s_Rebuilders; // 0x0

	// Properties
	public Transform transform { get; }

	// Methods

	// RVA: 0x2160B70 Offset: 0x2160B70 VA: 0x2160B70
	private void Initialize(RectTransform controller) { }

	// RVA: 0x2160BB0 Offset: 0x2160BB0 VA: 0x2160BB0
	private void Clear() { }

	// RVA: 0x2160BBC Offset: 0x2160BBC VA: 0x2160BBC
	private static void .cctor() { }

	// RVA: 0x2160CCC Offset: 0x2160CCC VA: 0x2160CCC
	private static void ReapplyDrivenProperties(RectTransform driven) { }

	// RVA: 0x2160D30 Offset: 0x2160D30 VA: 0x2160D30 Slot: 5
	public Transform get_transform() { }

	// RVA: 0x2160D38 Offset: 0x2160D38 VA: 0x2160D38 Slot: 8
	public bool IsDestroyed() { }

	// RVA: 0x2160DA8 Offset: 0x2160DA8 VA: 0x2160DA8
	private static void StripDisabledBehavioursFromList(List<Component> components) { }

	// RVA: 0x2160E9C Offset: 0x2160E9C VA: 0x2160E9C
	public static void ForceRebuildLayoutImmediate(RectTransform layoutRoot) { }

	// RVA: 0x2160F78 Offset: 0x2160F78 VA: 0x2160F78 Slot: 4
	public void Rebuild(CanvasUpdate executing) { }

	// RVA: 0x2161528 Offset: 0x2161528 VA: 0x2161528
	private void PerformLayoutControl(RectTransform rect, UnityAction<Component> action) { }

	// RVA: 0x216125C Offset: 0x216125C VA: 0x216125C
	private void PerformLayoutCalculation(RectTransform rect, UnityAction<Component> action) { }

	// RVA: 0x215F5C0 Offset: 0x215F5C0 VA: 0x215F5C0
	public static void MarkLayoutForRebuild(RectTransform rect) { }

	// RVA: 0x216182C Offset: 0x216182C VA: 0x216182C
	private static bool ValidController(RectTransform layoutRoot, List<Component> comps) { }

	// RVA: 0x2161A08 Offset: 0x2161A08 VA: 0x2161A08
	private static void MarkLayoutRootForRebuild(RectTransform controller) { }

	// RVA: 0x2161B64 Offset: 0x2161B64 VA: 0x2161B64 Slot: 6
	public void LayoutComplete() { }

	// RVA: 0x2161BE8 Offset: 0x2161BE8 VA: 0x2161BE8 Slot: 7
	public void GraphicUpdateComplete() { }

	// RVA: 0x2161BEC Offset: 0x2161BEC VA: 0x2161BEC Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x2161BF4 Offset: 0x2161BF4 VA: 0x2161BF4 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x2161C48 Offset: 0x2161C48 VA: 0x2161C48 Slot: 3
	public override string ToString() { }

	// RVA: 0x2161C9C Offset: 0x2161C9C VA: 0x2161C9C
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDE9DE8 Offset: 0xDE9DE8 VA: 0xDE9DE8
[Serializable]
