// namespace: (global)
// kind: class
// source: dump.cs lines 191984-192019

protected class XmlSerializationReader.CollectionFixup // TypeDefIndex: 2087
{
	// Fields
	private XmlSerializationCollectionFixupCallback callback; // 0x10
	private object collection; // 0x18
	private object collectionItems; // 0x20
	private string id; // 0x28

	// Properties
	public XmlSerializationCollectionFixupCallback Callback { get; }
	public object Collection { get; }
	internal object Id { get; }
	public object CollectionItems { get; set; }

	// Methods

	// RVA: 0x21AD59C Offset: 0x21AD59C VA: 0x21AD59C
	internal void .ctor(object collection, XmlSerializationCollectionFixupCallback callback, string id) { }

	// RVA: 0x21AD5DC Offset: 0x21AD5DC VA: 0x21AD5DC
	public XmlSerializationCollectionFixupCallback get_Callback() { }

	// RVA: 0x21AD5E4 Offset: 0x21AD5E4 VA: 0x21AD5E4
	public object get_Collection() { }

	// RVA: 0x21AD5EC Offset: 0x21AD5EC VA: 0x21AD5EC
	internal object get_Id() { }

	// RVA: 0x21AD5F4 Offset: 0x21AD5F4 VA: 0x21AD5F4
	public object get_CollectionItems() { }

	// RVA: 0x21AD5FC Offset: 0x21AD5FC VA: 0x21AD5FC
	internal void set_CollectionItems(object value) { }
}

// Namespace: 
