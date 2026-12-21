// namespace: System.Reflection
// kind: class
// source: dump.cs lines 62461-62482

public sealed class MemberFilter : MulticastDelegate // TypeDefIndex: 531
{
	// Methods

	// RVA: 0x23DB898 Offset: 0x23DB898 VA: 0x23DB898
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x23DB8A8 Offset: 0x23DB8A8 VA: 0x23DB8A8 Slot: 12
	public virtual bool Invoke(MemberInfo m, object filterCriteria) { }

	// RVA: 0x23DBC9C Offset: 0x23DBC9C VA: 0x23DBC9C Slot: 13
	public virtual IAsyncResult BeginInvoke(MemberInfo m, object filterCriteria, AsyncCallback callback, object object) { }

	// RVA: 0x23DBCCC Offset: 0x23DBCCC VA: 0x23DBCCC Slot: 14
	public virtual bool EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Reflection
[ClassInterfaceAttribute] // RVA: 0xD8F228 Offset: 0xD8F228 VA: 0xD8F228
[ComVisibleAttribute] // RVA: 0xD8F228 Offset: 0xD8F228 VA: 0xD8F228
[ComDefaultInterfaceAttribute] // RVA: 0xD8F228 Offset: 0xD8F228 VA: 0xD8F228
[Serializable]
