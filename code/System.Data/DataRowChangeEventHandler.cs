// namespace: System.Data
// kind: class
// source: dump.cs lines 322473-322491

public sealed class DataRowChangeEventHandler : MulticastDelegate // TypeDefIndex: 5333
{
	// Methods

	// RVA: 0x18125DC Offset: 0x18125DC VA: 0x18125DC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x18125EC Offset: 0x18125EC VA: 0x18125EC Slot: 12
	public virtual void Invoke(object sender, DataRowChangeEventArgs e) { }

	// RVA: 0x18129D4 Offset: 0x18129D4 VA: 0x18129D4 Slot: 13
	public virtual IAsyncResult BeginInvoke(object sender, DataRowChangeEventArgs e, AsyncCallback callback, object object) { }

	// RVA: 0x1812A04 Offset: 0x1812A04 VA: 0x1812A04 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Data
[DefaultMemberAttribute] // RVA: 0xDF8858 Offset: 0xDF8858 VA: 0xDF8858
