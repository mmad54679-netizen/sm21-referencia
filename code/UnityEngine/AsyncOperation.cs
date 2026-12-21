// namespace: UnityEngine
// kind: class
// source: dump.cs lines 271987-272034

public class AsyncOperation : YieldInstruction // TypeDefIndex: 3962
{
	// Fields
	internal IntPtr m_Ptr; // 0x10
	private Action<AsyncOperation> m_completeCallback; // 0x18

	// Properties
	public bool isDone { get; }
	public float progress { get; }
	public bool allowSceneActivation { set; }

	// Methods

	[StaticAccessorAttribute] // RVA: 0xDB8714 Offset: 0xDB8714 VA: 0xDB8714
	[NativeMethodAttribute] // RVA: 0xDB8714 Offset: 0xDB8714 VA: 0xDB8714
	// RVA: 0x230892C Offset: 0x230892C VA: 0x230892C
	private static void InternalDestroy(IntPtr ptr) { }

	[NativeMethodAttribute] // RVA: 0xDB8774 Offset: 0xDB8774 VA: 0xDB8774
	// RVA: 0x230896C Offset: 0x230896C VA: 0x230896C
	public bool get_isDone() { }

	[NativeMethodAttribute] // RVA: 0xDB87AC Offset: 0xDB87AC VA: 0xDB87AC
	// RVA: 0x23089AC Offset: 0x23089AC VA: 0x23089AC
	public float get_progress() { }

	[NativeMethodAttribute] // RVA: 0xDB87E4 Offset: 0xDB87E4 VA: 0xDB87E4
	// RVA: 0x23089EC Offset: 0x23089EC VA: 0x23089EC
	public void set_allowSceneActivation(bool value) { }

	// RVA: 0x2308A3C Offset: 0x2308A3C VA: 0x2308A3C Slot: 1
	protected override void Finalize() { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDB881C Offset: 0xDB881C VA: 0xDB881C
	// RVA: 0x2308AD8 Offset: 0x2308AD8 VA: 0x2308AD8
	internal void InvokeCompletionEvent() { }

	// RVA: 0x2308B38 Offset: 0x2308B38 VA: 0x2308B38
	public void add_completed(Action<AsyncOperation> value) { }

	// RVA: 0x2308C10 Offset: 0x2308C10 VA: 0x2308C10
	public void remove_completed(Action<AsyncOperation> value) { }

	// RVA: 0x2308C90 Offset: 0x2308C90 VA: 0x2308C90
	public void .ctor() { }
}

// Namespace: UnityEngine
