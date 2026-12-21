// namespace: System.Xml.XPath
// kind: class
// source: dump.cs lines 190248-190285

public abstract class XPathNodeIterator : ICloneable, IEnumerable // TypeDefIndex: 2030
{
	// Fields
	internal int count; // 0x10

	// Properties
	public abstract XPathNavigator Current { get; }
	public abstract int CurrentPosition { get; }
	public virtual int Count { get; }

	// Methods

	// RVA: 0x1AB58A4 Offset: 0x1AB58A4 VA: 0x1AB58A4 Slot: 4
	private object System.ICloneable.Clone() { }

	// RVA: -1 Offset: -1 Slot: 6
	public abstract XPathNodeIterator Clone();

	// RVA: -1 Offset: -1 Slot: 7
	public abstract bool MoveNext();

	// RVA: -1 Offset: -1 Slot: 8
	public abstract XPathNavigator get_Current();

	// RVA: -1 Offset: -1 Slot: 9
	public abstract int get_CurrentPosition();

	// RVA: 0x1AB58B0 Offset: 0x1AB58B0 VA: 0x1AB58B0 Slot: 10
	public virtual int get_Count() { }

	// RVA: 0x1AB591C Offset: 0x1AB591C VA: 0x1AB591C Slot: 11
	public virtual IEnumerator GetEnumerator() { }

	// RVA: 0x1AB59C0 Offset: 0x1AB59C0 VA: 0x1AB59C0
	protected void .ctor() { }
}

// Namespace: 
