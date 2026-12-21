// namespace: System.Data
// kind: class
// source: dump.cs lines 320505-320524

public sealed class DataColumnChangeEventHandler : MulticastDelegate // TypeDefIndex: 5307
{
	// Methods

	// RVA: 0x223C5A0 Offset: 0x223C5A0 VA: 0x223C5A0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x223C5B0 Offset: 0x223C5B0 VA: 0x223C5B0 Slot: 12
	public virtual void Invoke(object sender, DataColumnChangeEventArgs e) { }

	// RVA: 0x223C998 Offset: 0x223C998 VA: 0x223C998 Slot: 13
	public virtual IAsyncResult BeginInvoke(object sender, DataColumnChangeEventArgs e, AsyncCallback callback, object object) { }

	// RVA: 0x223C9C8 Offset: 0x223C9C8 VA: 0x223C9C8 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Data
[DefaultEventAttribute] // RVA: 0xDF8634 Offset: 0xDF8634 VA: 0xDF8634
[DefaultMemberAttribute] // RVA: 0xDF8634 Offset: 0xDF8634 VA: 0xDF8634
