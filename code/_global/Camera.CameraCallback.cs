// namespace: (global)
// kind: class
// source: dump.cs lines 265446-265463

public sealed class Camera.CameraCallback : MulticastDelegate // TypeDefIndex: 3831
{
	// Methods

	// RVA: 0x230C6A0 Offset: 0x230C6A0 VA: 0x230C6A0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x230C174 Offset: 0x230C174 VA: 0x230C174 Slot: 12
	public virtual void Invoke(Camera cam) { }

	// RVA: 0x230C6B0 Offset: 0x230C6B0 VA: 0x230C6B0 Slot: 13
	public virtual IAsyncResult BeginInvoke(Camera cam, AsyncCallback callback, object object) { }

	// RVA: 0x230C6D4 Offset: 0x230C6D4 VA: 0x230C6D4 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: UnityEngine
