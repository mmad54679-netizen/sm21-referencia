// namespace: (global)
// kind: class
// source: dump.cs lines 302998-303015

public sealed class ReflectionMethodsCache.GetRayIntersectionAllNonAllocCallback : MulticastDelegate // TypeDefIndex: 4827
{
	// Methods

	// RVA: 0x21691B0 Offset: 0x21691B0 VA: 0x21691B0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x21691C0 Offset: 0x21691C0 VA: 0x21691C0 Slot: 12
	public virtual int Invoke(Ray r, RaycastHit2D[] results, float f, int i) { }

	// RVA: 0x2169538 Offset: 0x2169538 VA: 0x2169538 Slot: 13
	public virtual IAsyncResult BeginInvoke(Ray r, RaycastHit2D[] results, float f, int i, AsyncCallback callback, object object) { }

	// RVA: 0x2169610 Offset: 0x2169610 VA: 0x2169610 Slot: 14
	public virtual int EndInvoke(IAsyncResult result) { }
}

// Namespace: UnityEngine.UI
