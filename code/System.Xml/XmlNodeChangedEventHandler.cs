// namespace: System.Xml
// kind: class
// source: dump.cs lines 186915-186933

public sealed class XmlNodeChangedEventHandler : MulticastDelegate // TypeDefIndex: 1955
{
	// Methods

	// RVA: 0x1E73AD0 Offset: 0x1E73AD0 VA: 0x1E73AD0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1E73AE0 Offset: 0x1E73AE0 VA: 0x1E73AE0 Slot: 12
	public virtual void Invoke(object sender, XmlNodeChangedEventArgs e) { }

	// RVA: 0x1E73EC8 Offset: 0x1E73EC8 VA: 0x1E73EC8 Slot: 13
	public virtual IAsyncResult BeginInvoke(object sender, XmlNodeChangedEventArgs e, AsyncCallback callback, object object) { }

	// RVA: 0x1E73EF8 Offset: 0x1E73EF8 VA: 0x1E73EF8 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Xml
[DefaultMemberAttribute] // RVA: 0xD9DA04 Offset: 0xD9DA04 VA: 0xD9DA04
