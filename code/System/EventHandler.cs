// namespace: System
// kind: class
// source: dump.cs lines 47805-47823

public sealed class EventHandler : MulticastDelegate // TypeDefIndex: 216
{
	// Methods

	// RVA: 0x21265DC Offset: 0x21265DC VA: 0x21265DC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x21265EC Offset: 0x21265EC VA: 0x21265EC Slot: 12
	public virtual void Invoke(object sender, EventArgs e) { }

	// RVA: 0x21269D4 Offset: 0x21269D4 VA: 0x21269D4 Slot: 13
	public virtual IAsyncResult BeginInvoke(object sender, EventArgs e, AsyncCallback callback, object object) { }

	// RVA: 0x2126A04 Offset: 0x2126A04 VA: 0x2126A04 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System
[Serializable]
