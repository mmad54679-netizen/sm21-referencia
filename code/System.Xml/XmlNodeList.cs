// namespace: System.Xml
// kind: class
// source: dump.cs lines 186934-186964

public abstract class XmlNodeList : IEnumerable, IDisposable // TypeDefIndex: 1956
{
	// Properties
	public abstract int Count { get; }
	public virtual XmlNode ItemOf { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 6
	public abstract XmlNode Item(int index);

	// RVA: -1 Offset: -1 Slot: 7
	public abstract int get_Count();

	// RVA: -1 Offset: -1 Slot: 8
	public abstract IEnumerator GetEnumerator();

	// RVA: 0x1E73F04 Offset: 0x1E73F04 VA: 0x1E73F04 Slot: 9
	public virtual XmlNode get_ItemOf(int i) { }

	// RVA: 0x1E73F10 Offset: 0x1E73F10 VA: 0x1E73F10 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1E73F1C Offset: 0x1E73F1C VA: 0x1E73F1C Slot: 10
	protected virtual void PrivateDisposeNodeList() { }

	// RVA: 0x1E73F20 Offset: 0x1E73F20 VA: 0x1E73F20
	protected void .ctor() { }
}

// Namespace: System.Xml
