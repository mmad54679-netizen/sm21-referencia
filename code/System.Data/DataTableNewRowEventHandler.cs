// namespace: System.Data
// kind: class
// source: dump.cs lines 324013-324030

public sealed class DataTableNewRowEventHandler : MulticastDelegate // TypeDefIndex: 5351
{
	// Methods

	// RVA: 0x1F78F24 Offset: 0x1F78F24 VA: 0x1F78F24
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1F78F34 Offset: 0x1F78F34 VA: 0x1F78F34 Slot: 12
	public virtual void Invoke(object sender, DataTableNewRowEventArgs e) { }

	// RVA: 0x1F7931C Offset: 0x1F7931C VA: 0x1F7931C Slot: 13
	public virtual IAsyncResult BeginInvoke(object sender, DataTableNewRowEventArgs e, AsyncCallback callback, object object) { }

	// RVA: 0x1F7934C Offset: 0x1F7934C VA: 0x1F7934C Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Data
