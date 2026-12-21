// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 203407-203457

public class XmlSchemaObjectCollection : CollectionBase // TypeDefIndex: 2353
{
	// Fields
	private XmlSchemaObject parent; // 0x18

	// Properties
	public virtual XmlSchemaObject Item { get; set; }

	// Methods

	// RVA: 0x1A73900 Offset: 0x1A73900 VA: 0x1A73900
	public void .ctor() { }

	// RVA: 0x1A855F8 Offset: 0x1A855F8 VA: 0x1A855F8 Slot: 28
	public virtual XmlSchemaObject get_Item(int index) { }

	// RVA: 0x1A85704 Offset: 0x1A85704 VA: 0x1A85704 Slot: 29
	public virtual void set_Item(int index, XmlSchemaObject value) { }

	// RVA: 0x1A857DC Offset: 0x1A857DC VA: 0x1A857DC
	public XmlSchemaObjectEnumerator GetEnumerator() { }

	// RVA: 0x1A76890 Offset: 0x1A76890 VA: 0x1A76890
	public int Add(XmlSchemaObject item) { }

	// RVA: 0x1A80AE4 Offset: 0x1A80AE4 VA: 0x1A80AE4
	public void Insert(int index, XmlSchemaObject item) { }

	// RVA: 0x1A85898 Offset: 0x1A85898 VA: 0x1A85898
	public void Remove(XmlSchemaObject item) { }

	// RVA: 0x1A85968 Offset: 0x1A85968 VA: 0x1A85968 Slot: 20
	protected override void OnInsert(int index, object item) { }

	// RVA: 0x1A85984 Offset: 0x1A85984 VA: 0x1A85984 Slot: 19
	protected override void OnSet(int index, object oldValue, object newValue) { }

	// RVA: 0x1A859E4 Offset: 0x1A859E4 VA: 0x1A859E4 Slot: 21
	protected override void OnClear() { }

	// RVA: 0x1A85A00 Offset: 0x1A85A00 VA: 0x1A85A00 Slot: 22
	protected override void OnRemove(int index, object item) { }

	// RVA: 0x1A77C08 Offset: 0x1A77C08 VA: 0x1A77C08
	internal XmlSchemaObjectCollection Clone() { }

	// RVA: 0x1A85A1C Offset: 0x1A85A1C VA: 0x1A85A1C
	private void Add(XmlSchemaObjectCollection collToAdd) { }
}

// Namespace: System.Xml.Schema
