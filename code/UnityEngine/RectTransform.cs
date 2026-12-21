// namespace: UnityEngine
// kind: class
// source: dump.cs lines 274947-275077

public sealed class RectTransform : Transform // TypeDefIndex: 4034
{
	// Fields
	[DebuggerBrowsableAttribute] // RVA: 0xDB326C Offset: 0xDB326C VA: 0xDB326C
	[CompilerGeneratedAttribute] // RVA: 0xDB326C Offset: 0xDB326C VA: 0xDB326C
	private static RectTransform.ReapplyDrivenProperties reapplyDrivenProperties; // 0x0

	// Properties
	public Rect rect { get; }
	public Vector2 anchorMin { get; set; }
	public Vector2 anchorMax { get; set; }
	public Vector2 anchoredPosition { get; set; }
	public Vector2 sizeDelta { get; set; }
	public Vector2 pivot { get; set; }
	public Vector3 anchoredPosition3D { set; }
	public Vector2 offsetMin { get; set; }
	public Vector2 offsetMax { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDBA114 Offset: 0xDBA114 VA: 0xDBA114
	// RVA: 0x24E4A90 Offset: 0x24E4A90 VA: 0x24E4A90
	public static void add_reapplyDrivenProperties(RectTransform.ReapplyDrivenProperties value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDBA124 Offset: 0xDBA124 VA: 0xDBA124
	// RVA: 0x24E4B44 Offset: 0x24E4B44 VA: 0x24E4B44
	public static void remove_reapplyDrivenProperties(RectTransform.ReapplyDrivenProperties value) { }

	// RVA: 0x24E4BF8 Offset: 0x24E4BF8 VA: 0x24E4BF8
	public Rect get_rect() { }

	// RVA: 0x24E4CA4 Offset: 0x24E4CA4 VA: 0x24E4CA4
	public Vector2 get_anchorMin() { }

	// RVA: 0x24E4D4C Offset: 0x24E4D4C VA: 0x24E4D4C
	public void set_anchorMin(Vector2 value) { }

	// RVA: 0x24E4DF0 Offset: 0x24E4DF0 VA: 0x24E4DF0
	public Vector2 get_anchorMax() { }

	// RVA: 0x24E4E98 Offset: 0x24E4E98 VA: 0x24E4E98
	public void set_anchorMax(Vector2 value) { }

	// RVA: 0x24E4F3C Offset: 0x24E4F3C VA: 0x24E4F3C
	public Vector2 get_anchoredPosition() { }

	// RVA: 0x24E4FE4 Offset: 0x24E4FE4 VA: 0x24E4FE4
	public void set_anchoredPosition(Vector2 value) { }

	// RVA: 0x24E5088 Offset: 0x24E5088 VA: 0x24E5088
	public Vector2 get_sizeDelta() { }

	// RVA: 0x24E5130 Offset: 0x24E5130 VA: 0x24E5130
	public void set_sizeDelta(Vector2 value) { }

	// RVA: 0x24E51D4 Offset: 0x24E51D4 VA: 0x24E51D4
	public Vector2 get_pivot() { }

	// RVA: 0x24E527C Offset: 0x24E527C VA: 0x24E527C
	public void set_pivot(Vector2 value) { }

	// RVA: 0x24E5320 Offset: 0x24E5320 VA: 0x24E5320
	public void set_anchoredPosition3D(Vector3 value) { }

	// RVA: 0x24E5388 Offset: 0x24E5388 VA: 0x24E5388
	public Vector2 get_offsetMin() { }

	// RVA: 0x24E545C Offset: 0x24E545C VA: 0x24E545C
	public void set_offsetMin(Vector2 value) { }

	// RVA: 0x24E55F8 Offset: 0x24E55F8 VA: 0x24E55F8
	public Vector2 get_offsetMax() { }

	// RVA: 0x24E56EC Offset: 0x24E56EC VA: 0x24E56EC
	public void set_offsetMax(Vector2 value) { }

	[NativeMethodAttribute] // RVA: 0xDBA134 Offset: 0xDBA134 VA: 0xDBA134
	// RVA: 0x24E5880 Offset: 0x24E5880 VA: 0x24E5880
	public void ForceUpdateRectTransforms() { }

	// RVA: 0x24E58C0 Offset: 0x24E58C0 VA: 0x24E58C0
	public void GetLocalCorners(Vector3[] fourCornersArray) { }

	// RVA: 0x24E5A90 Offset: 0x24E5A90 VA: 0x24E5A90
	public void GetWorldCorners(Vector3[] fourCornersArray) { }

	// RVA: 0x24E5BB8 Offset: 0x24E5BB8 VA: 0x24E5BB8
	public void SetSizeWithCurrentAnchors(RectTransform.Axis axis, float size) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDBA16C Offset: 0xDBA16C VA: 0xDBA16C
	// RVA: 0x24E5D7C Offset: 0x24E5D7C VA: 0x24E5D7C
	internal static void SendReapplyDrivenProperties(RectTransform driven) { }

	// RVA: 0x24E5C80 Offset: 0x24E5C80 VA: 0x24E5C80
	private Vector2 GetParentSize() { }

	// RVA: 0x24E4C54 Offset: 0x24E4C54 VA: 0x24E4C54
	private void get_rect_Injected(out Rect ret) { }

	// RVA: 0x24E4CFC Offset: 0x24E4CFC VA: 0x24E4CFC
	private void get_anchorMin_Injected(out Vector2 ret) { }

	// RVA: 0x24E4DA0 Offset: 0x24E4DA0 VA: 0x24E4DA0
	private void set_anchorMin_Injected(ref Vector2 value) { }

	// RVA: 0x24E4E48 Offset: 0x24E4E48 VA: 0x24E4E48
	private void get_anchorMax_Injected(out Vector2 ret) { }

	// RVA: 0x24E4EEC Offset: 0x24E4EEC VA: 0x24E4EEC
	private void set_anchorMax_Injected(ref Vector2 value) { }

	// RVA: 0x24E4F94 Offset: 0x24E4F94 VA: 0x24E4F94
	private void get_anchoredPosition_Injected(out Vector2 ret) { }

	// RVA: 0x24E5038 Offset: 0x24E5038 VA: 0x24E5038
	private void set_anchoredPosition_Injected(ref Vector2 value) { }

	// RVA: 0x24E50E0 Offset: 0x24E50E0 VA: 0x24E50E0
	private void get_sizeDelta_Injected(out Vector2 ret) { }

	// RVA: 0x24E5184 Offset: 0x24E5184 VA: 0x24E5184
	private void set_sizeDelta_Injected(ref Vector2 value) { }

	// RVA: 0x24E522C Offset: 0x24E522C VA: 0x24E522C
	private void get_pivot_Injected(out Vector2 ret) { }

	// RVA: 0x24E52D0 Offset: 0x24E52D0 VA: 0x24E52D0
	private void set_pivot_Injected(ref Vector2 value) { }
}

// Namespace: 
