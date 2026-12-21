// namespace: System.Xml
// kind: class
// source: dump.cs lines 185042-185123

public sealed class XmlAttributeCollection : XmlNamedNodeMap, ICollection, IEnumerable // TypeDefIndex: 1931
{
	// Properties
	public XmlAttribute ItemOf { get; }
	public XmlAttribute ItemOf { get; }
	public XmlAttribute ItemOf { get; }
	private object System.Collections.ICollection.SyncRoot { get; }
	private int System.Collections.ICollection.Count { get; }

	// Methods

	// RVA: 0x1AB9540 Offset: 0x1AB9540 VA: 0x1AB9540
	internal void .ctor(XmlNode parent) { }

	// RVA: 0x1AB9548 Offset: 0x1AB9548 VA: 0x1AB9548
	public XmlAttribute get_ItemOf(int i) { }

	// RVA: 0x1AB969C Offset: 0x1AB969C VA: 0x1AB969C
	public XmlAttribute get_ItemOf(string name) { }

	// RVA: 0x1AB97CC Offset: 0x1AB97CC VA: 0x1AB97CC
	public XmlAttribute get_ItemOf(string localName, string namespaceURI) { }

	// RVA: 0x1AB9934 Offset: 0x1AB9934 VA: 0x1AB9934
	internal int FindNodeOffsetNS(XmlAttribute node) { }

	// RVA: 0x1AB9AC0 Offset: 0x1AB9AC0 VA: 0x1AB9AC0 Slot: 6
	public override XmlNode SetNamedItem(XmlNode node) { }

	// RVA: 0x1AB9D0C Offset: 0x1AB9D0C VA: 0x1AB9D0C
	public XmlAttribute Append(XmlAttribute node) { }

	// RVA: 0x1ABA004 Offset: 0x1ABA004 VA: 0x1ABA004
	public XmlAttribute Remove(XmlAttribute node) { }

	// RVA: 0x1ABA098 Offset: 0x1ABA098 VA: 0x1ABA098
	public XmlAttribute RemoveAt(int i) { }

	// RVA: 0x1ABA154 Offset: 0x1ABA154 VA: 0x1ABA154
	public void RemoveAll() { }

	// RVA: 0x1ABA1A0 Offset: 0x1ABA1A0 VA: 0x1ABA1A0 Slot: 13
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	// RVA: 0x1ABA230 Offset: 0x1ABA230 VA: 0x1ABA230 Slot: 15
	private object System.Collections.ICollection.get_SyncRoot() { }

	// RVA: 0x1ABA234 Offset: 0x1ABA234 VA: 0x1ABA234 Slot: 14
	private int System.Collections.ICollection.get_Count() { }

	// RVA: 0x1ABA23C Offset: 0x1ABA23C VA: 0x1ABA23C Slot: 9
	internal override XmlNode AddNode(XmlNode node) { }

	// RVA: 0x1ABA43C Offset: 0x1ABA43C VA: 0x1ABA43C Slot: 12
	internal override XmlNode InsertNodeAt(int i, XmlNode node) { }

	// RVA: 0x1ABA4F4 Offset: 0x1ABA4F4 VA: 0x1ABA4F4 Slot: 11
	internal override XmlNode RemoveNodeAt(int i) { }

	// RVA: 0x1AB9E50 Offset: 0x1AB9E50 VA: 0x1AB9E50
	internal void Detach(XmlAttribute attr) { }

	// RVA: 0x1AB9EA4 Offset: 0x1AB9EA4 VA: 0x1AB9EA4
	internal void InsertParentIntoElementIdAttrMap(XmlAttribute attr) { }

	// RVA: 0x1ABA69C Offset: 0x1ABA69C VA: 0x1ABA69C
	internal void RemoveParentFromElementIdAttrMap(XmlAttribute attr) { }

	// RVA: 0x1ABA328 Offset: 0x1ABA328 VA: 0x1ABA328
	internal int RemoveDuplicateAttribute(XmlAttribute attr) { }

	// RVA: 0x1AB8A30 Offset: 0x1AB8A30 VA: 0x1AB8A30
	internal bool PrepareParentInElementIdAttrMap(string attrPrefix, string attrLocalName) { }

	// RVA: 0x1AB8B28 Offset: 0x1AB8B28 VA: 0x1AB8B28
	internal void ResetParentInElementIdAttrMap(string oldVal, string newVal) { }

	// RVA: 0x1AB9C5C Offset: 0x1AB9C5C VA: 0x1AB9C5C
	internal XmlAttribute InternalAppendAttribute(XmlAttribute node) { }
}

// Namespace: System.Xml
