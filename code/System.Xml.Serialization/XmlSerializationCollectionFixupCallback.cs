// namespace: System.Xml.Serialization
// kind: class
// source: dump.cs lines 191715-191732

public sealed class XmlSerializationCollectionFixupCallback : MulticastDelegate // TypeDefIndex: 2081
{
	// Methods

	// RVA: 0x21A8848 Offset: 0x21A8848 VA: 0x21A8848
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x21A8858 Offset: 0x21A8858 VA: 0x21A8858 Slot: 12
	public virtual void Invoke(object collection, object collectionItems) { }

	// RVA: 0x21A8C40 Offset: 0x21A8C40 VA: 0x21A8C40 Slot: 13
	public virtual IAsyncResult BeginInvoke(object collection, object collectionItems, AsyncCallback callback, object object) { }

	// RVA: 0x21A8C70 Offset: 0x21A8C70 VA: 0x21A8C70 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Xml.Serialization
