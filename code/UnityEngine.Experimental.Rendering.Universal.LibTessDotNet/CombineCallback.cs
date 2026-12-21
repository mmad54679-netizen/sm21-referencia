// namespace: UnityEngine.Experimental.Rendering.Universal.LibTessDotNet
// kind: class
// source: dump.cs lines 347962-347980

internal sealed class CombineCallback : MulticastDelegate // TypeDefIndex: 5921
{
	// Methods

	// RVA: 0x1C20688 Offset: 0x1C20688 VA: 0x1C20688
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1C20698 Offset: 0x1C20698 VA: 0x1C20698 Slot: 12
	public virtual object Invoke(Vec3 position, object[] data, float[] weights) { }

	// RVA: 0x1C20978 Offset: 0x1C20978 VA: 0x1C20978 Slot: 13
	public virtual IAsyncResult BeginInvoke(Vec3 position, object[] data, float[] weights, AsyncCallback callback, object object) { }

	// RVA: 0x1C20A1C Offset: 0x1C20A1C VA: 0x1C20A1C Slot: 14
	public virtual object EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDFF214 Offset: 0xDFF214 VA: 0xDFF214
