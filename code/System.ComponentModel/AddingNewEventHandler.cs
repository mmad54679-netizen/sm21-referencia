// namespace: System.ComponentModel
// kind: class
// source: dump.cs lines 213461-213478

public sealed class AddingNewEventHandler : MulticastDelegate // TypeDefIndex: 2630
{
	// Methods

	// RVA: 0x22697AC Offset: 0x22697AC VA: 0x22697AC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x22697BC Offset: 0x22697BC VA: 0x22697BC Slot: 12
	public virtual void Invoke(object sender, AddingNewEventArgs e) { }

	// RVA: 0x2269BA4 Offset: 0x2269BA4 VA: 0x2269BA4 Slot: 13
	public virtual IAsyncResult BeginInvoke(object sender, AddingNewEventArgs e, AsyncCallback callback, object object) { }

	// RVA: 0x2269BD4 Offset: 0x2269BD4 VA: 0x2269BD4 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.ComponentModel
