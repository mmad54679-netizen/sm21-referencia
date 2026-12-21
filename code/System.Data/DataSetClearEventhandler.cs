// namespace: System.Data
// kind: class
// source: dump.cs lines 322582-322600

internal sealed class DataSetClearEventhandler : MulticastDelegate // TypeDefIndex: 5337
{
	// Methods

	// RVA: 0x1823514 Offset: 0x1823514 VA: 0x1823514
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1821DDC Offset: 0x1821DDC VA: 0x1821DDC Slot: 12
	public virtual void Invoke(object sender, DataTable table) { }

	// RVA: 0x1823524 Offset: 0x1823524 VA: 0x1823524 Slot: 13
	public virtual IAsyncResult BeginInvoke(object sender, DataTable table, AsyncCallback callback, object object) { }

	// RVA: 0x1823554 Offset: 0x1823554 VA: 0x1823554 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Data
[FlagsAttribute] // RVA: 0xDF8890 Offset: 0xDF8890 VA: 0xDF8890
