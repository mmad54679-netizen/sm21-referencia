// namespace: System.Xml.Serialization
// kind: class
// source: dump.cs lines 190459-190476

public sealed class XmlNodeEventHandler : MulticastDelegate // TypeDefIndex: 2039
{
	// Methods

	// RVA: 0x21A1098 Offset: 0x21A1098 VA: 0x21A1098
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x21A10A8 Offset: 0x21A10A8 VA: 0x21A10A8 Slot: 12
	public virtual void Invoke(object sender, XmlNodeEventArgs e) { }

	// RVA: 0x21A1490 Offset: 0x21A1490 VA: 0x21A1490 Slot: 13
	public virtual IAsyncResult BeginInvoke(object sender, XmlNodeEventArgs e, AsyncCallback callback, object object) { }

	// RVA: 0x21A14C0 Offset: 0x21A14C0 VA: 0x21A14C0 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Xml.Serialization
