// namespace: System.ComponentModel
// kind: class
// source: dump.cs lines 214813-214830

public sealed class ListChangedEventHandler : MulticastDelegate // TypeDefIndex: 2691
{
	// Methods

	// RVA: 0x22734B8 Offset: 0x22734B8 VA: 0x22734B8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x22734C8 Offset: 0x22734C8 VA: 0x22734C8 Slot: 12
	public virtual void Invoke(object sender, ListChangedEventArgs e) { }

	// RVA: 0x22738B0 Offset: 0x22738B0 VA: 0x22738B0 Slot: 13
	public virtual IAsyncResult BeginInvoke(object sender, ListChangedEventArgs e, AsyncCallback callback, object object) { }

	// RVA: 0x22738E0 Offset: 0x22738E0 VA: 0x22738E0 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.ComponentModel
