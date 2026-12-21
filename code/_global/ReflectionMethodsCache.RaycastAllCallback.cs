// namespace: (global)
// kind: class
// source: dump.cs lines 302926-302943

public sealed class ReflectionMethodsCache.RaycastAllCallback : MulticastDelegate // TypeDefIndex: 4823
{
	// Methods

	// RVA: 0x216A40C Offset: 0x216A40C VA: 0x216A40C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x216A41C Offset: 0x216A41C VA: 0x216A41C Slot: 12
	public virtual RaycastHit[] Invoke(Ray r, float f, int i) { }

	// RVA: 0x216A778 Offset: 0x216A778 VA: 0x216A778 Slot: 13
	public virtual IAsyncResult BeginInvoke(Ray r, float f, int i, AsyncCallback callback, object object) { }

	// RVA: 0x216A84C Offset: 0x216A84C VA: 0x216A84C Slot: 14
	public virtual RaycastHit[] EndInvoke(IAsyncResult result) { }
}

// Namespace: 
