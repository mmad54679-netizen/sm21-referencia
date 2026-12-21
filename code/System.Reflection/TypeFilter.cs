// namespace: System.Reflection
// kind: class
// source: dump.cs lines 63086-63105

public sealed class TypeFilter : MulticastDelegate // TypeDefIndex: 550
{
	// Methods

	// RVA: 0x23DE40C Offset: 0x23DE40C VA: 0x23DE40C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x23E5A3C Offset: 0x23E5A3C VA: 0x23E5A3C Slot: 12
	public virtual bool Invoke(Type m, object filterCriteria) { }

	// RVA: 0x23E5E30 Offset: 0x23E5E30 VA: 0x23E5E30 Slot: 13
	public virtual IAsyncResult BeginInvoke(Type m, object filterCriteria, AsyncCallback callback, object object) { }

	// RVA: 0x23E5E60 Offset: 0x23E5E60 VA: 0x23E5E60 Slot: 14
	public virtual bool EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Reflection
[ComVisibleAttribute] // RVA: 0xD8F650 Offset: 0xD8F650 VA: 0xD8F650
[Serializable]
