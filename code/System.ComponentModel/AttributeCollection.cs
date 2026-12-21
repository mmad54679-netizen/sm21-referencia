// namespace: System.ComponentModel
// kind: class
// source: dump.cs lines 213519-213575

public class AttributeCollection : ICollection, IEnumerable // TypeDefIndex: 2633
{
	// Fields
	public static readonly AttributeCollection Empty; // 0x0
	private static Hashtable _defaultAttributes; // 0x8
	private Attribute[] _attributes; // 0x10
	private static object internalSyncObject; // 0x10
	private AttributeCollection.AttributeEntry[] _foundAttributeTypes; // 0x18
	private int _index; // 0x20

	// Properties
	protected virtual Attribute[] Attributes { get; }
	public int Count { get; }
	public virtual Attribute Item { get; }
	private int System.Collections.ICollection.Count { get; }
	private object System.Collections.ICollection.SyncRoot { get; }

	// Methods

	// RVA: 0x226A054 Offset: 0x226A054 VA: 0x226A054
	public void .ctor(Attribute[] attributes) { }

	// RVA: 0x226A154 Offset: 0x226A154 VA: 0x226A154 Slot: 8
	protected virtual Attribute[] get_Attributes() { }

	// RVA: 0x226A15C Offset: 0x226A15C VA: 0x226A15C
	public int get_Count() { }

	// RVA: 0x226A184 Offset: 0x226A184 VA: 0x226A184 Slot: 9
	public virtual Attribute get_Item(Type attributeType) { }

	// RVA: 0x226AB44 Offset: 0x226AB44 VA: 0x226AB44
	public bool Contains(Attribute attribute) { }

	// RVA: 0x226A6A0 Offset: 0x226A6A0 VA: 0x226A6A0
	protected Attribute GetDefaultAttribute(Type attributeType) { }

	// RVA: 0x226ABB0 Offset: 0x226ABB0 VA: 0x226ABB0
	public IEnumerator GetEnumerator() { }

	// RVA: 0x226ABD8 Offset: 0x226ABD8 VA: 0x226ABD8 Slot: 5
	private int System.Collections.ICollection.get_Count() { }

	// RVA: 0x226AC00 Offset: 0x226AC00 VA: 0x226AC00 Slot: 6
	private object System.Collections.ICollection.get_SyncRoot() { }

	// RVA: 0x226AC08 Offset: 0x226AC08 VA: 0x226AC08 Slot: 4
	public void CopyTo(Array array, int index) { }

	// RVA: 0x226AC78 Offset: 0x226AC78 VA: 0x226AC78 Slot: 7
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x226AC7C Offset: 0x226AC7C VA: 0x226AC7C
	private static void .cctor() { }
}

// Namespace: 
