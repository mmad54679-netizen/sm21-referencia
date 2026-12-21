// namespace: System.Xml.Serialization
// kind: class
// source: dump.cs lines 190391-190408

public sealed class XmlAttributeEventHandler : MulticastDelegate // TypeDefIndex: 2035
{
	// Methods

	// RVA: 0x1B1EE34 Offset: 0x1B1EE34 VA: 0x1B1EE34
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1B1EE44 Offset: 0x1B1EE44 VA: 0x1B1EE44 Slot: 12
	public virtual void Invoke(object sender, XmlAttributeEventArgs e) { }

	// RVA: 0x1B1F22C Offset: 0x1B1F22C VA: 0x1B1F22C Slot: 13
	public virtual IAsyncResult BeginInvoke(object sender, XmlAttributeEventArgs e, AsyncCallback callback, object object) { }

	// RVA: 0x1B1F25C Offset: 0x1B1F25C VA: 0x1B1F25C Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Xml.Serialization
