// namespace: (global)
// kind: class
// source: dump.cs lines 281313-281333

public sealed class BatchRendererGroup.OnPerformCulling : MulticastDelegate // TypeDefIndex: 4309
{
	// Methods

	// RVA: 0x22F4D7C Offset: 0x22F4D7C VA: 0x22F4D7C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x22F47F4 Offset: 0x22F47F4 VA: 0x22F47F4 Slot: 12
	public virtual JobHandle Invoke(BatchRendererGroup rendererGroup, BatchCullingContext cullingContext) { }

	// RVA: 0x22F4D8C Offset: 0x22F4D8C VA: 0x22F4D8C Slot: 13
	public virtual IAsyncResult BeginInvoke(BatchRendererGroup rendererGroup, BatchCullingContext cullingContext, AsyncCallback callback, object object) { }

	// RVA: 0x22F4E28 Offset: 0x22F4E28 VA: 0x22F4E28 Slot: 14
	public virtual JobHandle EndInvoke(IAsyncResult result) { }
}

// Namespace: UnityEngine.Rendering
[UsedByNativeCodeAttribute] // RVA: 0xDB1778 Offset: 0xDB1778 VA: 0xDB1778
[NativeHeaderAttribute] // RVA: 0xDB1778 Offset: 0xDB1778 VA: 0xDB1778
[NativeHeaderAttribute] // RVA: 0xDB1778 Offset: 0xDB1778 VA: 0xDB1778
