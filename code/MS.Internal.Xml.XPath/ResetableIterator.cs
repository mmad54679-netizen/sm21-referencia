// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 174785-174808

internal abstract class ResetableIterator : XPathNodeIterator // TypeDefIndex: 1750
{
	// Properties
	public abstract override int CurrentPosition { get; }

	// Methods

	// RVA: 0x24F58EC Offset: 0x24F58EC VA: 0x24F58EC
	public void .ctor() { }

	// RVA: 0x24F5918 Offset: 0x24F5918 VA: 0x24F5918
	protected void .ctor(ResetableIterator other) { }

	// RVA: 0x24EB0C8 Offset: 0x24EB0C8 VA: 0x24EB0C8
	protected void ResetCount() { }

	// RVA: -1 Offset: -1 Slot: 12
	public abstract void Reset();

	// RVA: -1 Offset: -1 Slot: 9
	public abstract override int get_CurrentPosition();
}

// Namespace: MS.Internal.Xml.XPath
