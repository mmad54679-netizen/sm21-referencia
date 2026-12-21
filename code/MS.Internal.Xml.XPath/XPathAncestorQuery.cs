// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 175075-175106

internal sealed class XPathAncestorQuery : CacheAxisQuery // TypeDefIndex: 1758
{
	// Fields
	private bool matchSelf; // 0x60

	// Properties
	public override int CurrentPosition { get; }
	public override QueryProps Properties { get; }

	// Methods

	// RVA: 0x24F63F8 Offset: 0x24F63F8 VA: 0x24F63F8
	public void .ctor(Query qyInput, string name, string prefix, XPathNodeType typeTest, bool matchSelf) { }

	// RVA: 0x24F9CA4 Offset: 0x24F9CA4 VA: 0x24F9CA4
	private void .ctor(XPathAncestorQuery other) { }

	// RVA: 0x24F9CD8 Offset: 0x24F9CD8 VA: 0x24F9CD8 Slot: 14
	public override object Evaluate(XPathNodeIterator context) { }

	// RVA: 0x24F9DE4 Offset: 0x24F9DE4 VA: 0x24F9DE4 Slot: 6
	public override XPathNodeIterator Clone() { }

	// RVA: 0x24F9E44 Offset: 0x24F9E44 VA: 0x24F9E44 Slot: 9
	public override int get_CurrentPosition() { }

	// RVA: 0x24F9EA0 Offset: 0x24F9EA0 VA: 0x24F9EA0 Slot: 17
	public override QueryProps get_Properties() { }
}

// Namespace: MS.Internal.Xml.XPath
[DebuggerDisplayAttribute] // RVA: 0xD9D748 Offset: 0xD9D748 VA: 0xD9D748
