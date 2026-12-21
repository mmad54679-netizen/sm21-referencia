// namespace: System.Xml.Serialization
// kind: class
// source: dump.cs lines 190425-190442

public sealed class XmlElementEventHandler : MulticastDelegate // TypeDefIndex: 2037
{
	// Methods

	// RVA: 0x21A0A4C Offset: 0x21A0A4C VA: 0x21A0A4C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x21A0A5C Offset: 0x21A0A5C VA: 0x21A0A5C Slot: 12
	public virtual void Invoke(object sender, XmlElementEventArgs e) { }

	// RVA: 0x21A0E44 Offset: 0x21A0E44 VA: 0x21A0E44 Slot: 13
	public virtual IAsyncResult BeginInvoke(object sender, XmlElementEventArgs e, AsyncCallback callback, object object) { }

	// RVA: 0x21A0E74 Offset: 0x21A0E74 VA: 0x21A0E74 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Xml.Serialization
