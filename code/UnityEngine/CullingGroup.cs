// namespace: UnityEngine
// kind: class
// source: dump.cs lines 265487-265538

public class CullingGroup : IDisposable // TypeDefIndex: 3834
{
	// Fields
	internal IntPtr m_Ptr; // 0x10
	private CullingGroup.StateChanged m_OnStateChanged; // 0x18

	// Properties
	public Camera targetCamera { set; }

	// Methods

	// RVA: 0x230F4E8 Offset: 0x230F4E8 VA: 0x230F4E8
	public void .ctor() { }

	// RVA: 0x230F57C Offset: 0x230F57C VA: 0x230F57C Slot: 1
	protected override void Finalize() { }

	[FreeFunctionAttribute] // RVA: 0xDB5614 Offset: 0xDB5614 VA: 0xDB5614
	// RVA: 0x230F684 Offset: 0x230F684 VA: 0x230F684
	private void DisposeInternal() { }

	// RVA: 0x230F6C4 Offset: 0x230F6C4 VA: 0x230F6C4 Slot: 4
	public void Dispose() { }

	// RVA: 0x230F730 Offset: 0x230F730 VA: 0x230F730
	public void set_targetCamera(Camera value) { }

	// RVA: 0x230F780 Offset: 0x230F780 VA: 0x230F780
	public void SetBoundingSpheres(BoundingSphere[] array) { }

	// RVA: 0x230F7D0 Offset: 0x230F7D0 VA: 0x230F7D0
	public void SetBoundingSphereCount(int count) { }

	[NativeThrowsAttribute] // RVA: 0xDB5658 Offset: 0xDB5658 VA: 0xDB5658
	[FreeFunctionAttribute] // RVA: 0xDB5658 Offset: 0xDB5658 VA: 0xDB5658
	// RVA: 0x230F820 Offset: 0x230F820 VA: 0x230F820
	public bool IsVisible(int index) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDB56B0 Offset: 0xDB56B0 VA: 0xDB56B0
	// RVA: 0x230F870 Offset: 0x230F870 VA: 0x230F870
	private static void SendEvents(CullingGroup cullingGroup, IntPtr eventsPtr, int count) { }

	[FreeFunctionAttribute] // RVA: 0xDB56C0 Offset: 0xDB56C0 VA: 0xDB56C0
	// RVA: 0x230F53C Offset: 0x230F53C VA: 0x230F53C
	private static IntPtr Init(object scripting) { }

	[FreeFunctionAttribute] // RVA: 0xDB56F8 Offset: 0xDB56F8 VA: 0xDB56F8
	// RVA: 0x230F644 Offset: 0x230F644 VA: 0x230F644
	private void FinalizerFailure() { }
}

// Namespace: 
