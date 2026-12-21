// namespace: System.Threading
// kind: class
// source: dump.cs lines 76673-76693

public sealed class ParameterizedThreadStart : MulticastDelegate // TypeDefIndex: 805
{
	// Methods

	// RVA: 0x2141BD0 Offset: 0x2141BD0 VA: 0x2141BD0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2141BE0 Offset: 0x2141BE0 VA: 0x2141BE0 Slot: 12
	public virtual void Invoke(object obj) { }

	// RVA: 0x2141F74 Offset: 0x2141F74 VA: 0x2141F74 Slot: 13
	public virtual IAsyncResult BeginInvoke(object obj, AsyncCallback callback, object object) { }

	// RVA: 0x2141F98 Offset: 0x2141F98 VA: 0x2141F98 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Threading
[TypeForwardedFromAttribute] // RVA: 0xD90694 Offset: 0xD90694 VA: 0xD90694
[ComVisibleAttribute] // RVA: 0xD90694 Offset: 0xD90694 VA: 0xD90694
[Serializable]
