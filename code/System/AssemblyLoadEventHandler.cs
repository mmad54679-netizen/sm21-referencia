// namespace: System
// kind: class
// source: dump.cs lines 54742-54759

public sealed class AssemblyLoadEventHandler : MulticastDelegate // TypeDefIndex: 349
{
	// Methods

	// RVA: 0x1FF869C Offset: 0x1FF869C VA: 0x1FF869C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1FF05B0 Offset: 0x1FF05B0 VA: 0x1FF05B0 Slot: 12
	public virtual void Invoke(object sender, AssemblyLoadEventArgs args) { }

	// RVA: 0x1FF86AC Offset: 0x1FF86AC VA: 0x1FF86AC Slot: 13
	public virtual IAsyncResult BeginInvoke(object sender, AssemblyLoadEventArgs args, AsyncCallback callback, object object) { }

	// RVA: 0x1FF86DC Offset: 0x1FF86DC VA: 0x1FF86DC Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System
