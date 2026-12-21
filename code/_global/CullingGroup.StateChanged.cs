// namespace: (global)
// kind: class
// source: dump.cs lines 265539-265557

public sealed class CullingGroup.StateChanged : MulticastDelegate // TypeDefIndex: 3835
{
	// Methods

	// RVA: 0x230FB38 Offset: 0x230FB38 VA: 0x230FB38
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x230F8D4 Offset: 0x230F8D4 VA: 0x230F8D4 Slot: 12
	public virtual void Invoke(CullingGroupEvent sphere) { }

	// RVA: 0x230FB48 Offset: 0x230FB48 VA: 0x230FB48 Slot: 13
	public virtual IAsyncResult BeginInvoke(CullingGroupEvent sphere, AsyncCallback callback, object object) { }

	// RVA: 0x230FBD4 Offset: 0x230FBD4 VA: 0x230FBD4 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: UnityEngine
[RequireComponent] // RVA: 0xDAD4DC Offset: 0xDAD4DC VA: 0xDAD4DC
