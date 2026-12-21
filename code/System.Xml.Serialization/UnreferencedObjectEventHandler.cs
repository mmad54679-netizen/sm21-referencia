// namespace: System.Xml.Serialization
// kind: class
// source: dump.cs lines 190492-190509

public sealed class UnreferencedObjectEventHandler : MulticastDelegate // TypeDefIndex: 2041
{
	// Methods

	// RVA: 0x1B1D974 Offset: 0x1B1D974 VA: 0x1B1D974
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1B1D984 Offset: 0x1B1D984 VA: 0x1B1D984 Slot: 12
	public virtual void Invoke(object sender, UnreferencedObjectEventArgs e) { }

	// RVA: 0x1B1DD6C Offset: 0x1B1DD6C VA: 0x1B1DD6C Slot: 13
	public virtual IAsyncResult BeginInvoke(object sender, UnreferencedObjectEventArgs e, AsyncCallback callback, object object) { }

	// RVA: 0x1B1DD9C Offset: 0x1B1DD9C VA: 0x1B1DD9C Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Xml.Serialization
