// namespace: System
// kind: class
// source: dump.cs lines 45079-45097

public sealed class ConsoleCancelEventHandler : MulticastDelegate // TypeDefIndex: 186
{
	// Methods

	// RVA: 0x20DA684 Offset: 0x20DA684 VA: 0x20DA684
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x20D9AFC Offset: 0x20D9AFC VA: 0x20D9AFC Slot: 12
	public virtual void Invoke(object sender, ConsoleCancelEventArgs e) { }

	// RVA: 0x20DA694 Offset: 0x20DA694 VA: 0x20DA694 Slot: 13
	public virtual IAsyncResult BeginInvoke(object sender, ConsoleCancelEventArgs e, AsyncCallback callback, object object) { }

	// RVA: 0x20DA6C4 Offset: 0x20DA6C4 VA: 0x20DA6C4 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System
[Serializable]
