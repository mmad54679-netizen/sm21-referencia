// namespace: (global)
// kind: class
// source: dump.cs lines 302944-302961

public sealed class ReflectionMethodsCache.GetRaycastNonAllocCallback : MulticastDelegate // TypeDefIndex: 4824
{
	// Methods

	// RVA: 0x216963C Offset: 0x216963C VA: 0x216963C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x216964C Offset: 0x216964C VA: 0x216964C Slot: 12
	public virtual int Invoke(Ray r, RaycastHit[] results, float f, int i) { }

	// RVA: 0x21699C4 Offset: 0x21699C4 VA: 0x21699C4 Slot: 13
	public virtual IAsyncResult BeginInvoke(Ray r, RaycastHit[] results, float f, int i, AsyncCallback callback, object object) { }

	// RVA: 0x2169A9C Offset: 0x2169A9C VA: 0x2169A9C Slot: 14
	public virtual int EndInvoke(IAsyncResult result) { }
}

// Namespace: 
