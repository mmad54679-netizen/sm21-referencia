// namespace: System.Xml.Linq
// kind: class
// source: dump.cs lines 337285-337314

public abstract class XNode : XObject // TypeDefIndex: 5618
{
	// Fields
	internal XNode next; // 0x20

	// Methods

	// RVA: 0x2B25890 Offset: 0x2B25890 VA: 0x2B25890
	internal void .ctor() { }

	// RVA: 0x2B2B980 Offset: 0x2B2B980 VA: 0x2B2B980
	public void Remove() { }

	// RVA: 0x2B2BA18 Offset: 0x2B2BA18 VA: 0x2B2BA18 Slot: 3
	public override string ToString() { }

	// RVA: -1 Offset: -1 Slot: 8
	public abstract void WriteTo(XmlWriter writer);

	// RVA: 0x2B2BEAC Offset: 0x2B2BEAC VA: 0x2B2BEAC Slot: 9
	internal virtual void AppendText(StringBuilder sb) { }

	// RVA: -1 Offset: -1 Slot: 10
	internal abstract XNode CloneNode();

	// RVA: 0x2B2BB18 Offset: 0x2B2BB18 VA: 0x2B2BB18
	private string GetXmlString(SaveOptions o) { }
}

// Namespace: System.Xml.Linq
