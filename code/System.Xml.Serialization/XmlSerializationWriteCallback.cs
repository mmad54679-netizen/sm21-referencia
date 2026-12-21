// namespace: System.Xml.Serialization
// kind: class
// source: dump.cs lines 192238-192255

public sealed class XmlSerializationWriteCallback : MulticastDelegate // TypeDefIndex: 2093
{
	// Methods

	// RVA: 0x21B2E38 Offset: 0x21B2E38 VA: 0x21B2E38
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x21B2E48 Offset: 0x21B2E48 VA: 0x21B2E48 Slot: 12
	public virtual void Invoke(object o) { }

	// RVA: 0x21B31DC Offset: 0x21B31DC VA: 0x21B31DC Slot: 13
	public virtual IAsyncResult BeginInvoke(object o, AsyncCallback callback, object object) { }

	// RVA: 0x21B3200 Offset: 0x21B3200 VA: 0x21B3200 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Xml.Serialization
