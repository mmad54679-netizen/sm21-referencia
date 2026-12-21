// namespace: (global)
// kind: class
// source: dump.cs lines 302908-302925

public sealed class ReflectionMethodsCache.Raycast3DCallback : MulticastDelegate // TypeDefIndex: 4822
{
	// Methods

	// RVA: 0x2169F54 Offset: 0x2169F54 VA: 0x2169F54
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2169F64 Offset: 0x2169F64 VA: 0x2169F64 Slot: 12
	public virtual bool Invoke(Ray r, out RaycastHit hit, float f, int i) { }

	// RVA: 0x216A2E0 Offset: 0x216A2E0 VA: 0x216A2E0 Slot: 13
	public virtual IAsyncResult BeginInvoke(Ray r, out RaycastHit hit, float f, int i, AsyncCallback callback, object object) { }

	// RVA: 0x216A3D4 Offset: 0x216A3D4 VA: 0x216A3D4 Slot: 14
	public virtual bool EndInvoke(out RaycastHit hit, IAsyncResult result) { }
}

// Namespace: 
