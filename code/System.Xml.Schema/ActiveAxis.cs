// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 193531-193563

internal class ActiveAxis // TypeDefIndex: 2123
{
	// Fields
	private int currentDepth; // 0x10
	private bool isActive; // 0x14
	private Asttree axisTree; // 0x18
	private ArrayList axisStack; // 0x20

	// Properties
	public int CurrentDepth { get; }

	// Methods

	// RVA: 0x194D398 Offset: 0x194D398 VA: 0x194D398
	public int get_CurrentDepth() { }

	// RVA: 0x194D3A0 Offset: 0x194D3A0 VA: 0x194D3A0
	internal void Reactivate() { }

	// RVA: 0x194D3B4 Offset: 0x194D3B4 VA: 0x194D3B4
	internal void .ctor(Asttree axisTree) { }

	// RVA: 0x194D5FC Offset: 0x194D5FC VA: 0x194D5FC
	public bool MoveToStartElement(string localname, string URN) { }

	// RVA: 0x194D894 Offset: 0x194D894 VA: 0x194D894 Slot: 4
	public virtual bool EndElement(string localname, string URN) { }

	// RVA: 0x194DB04 Offset: 0x194DB04 VA: 0x194DB04
	public bool MoveToAttribute(string localname, string URN) { }
}

// Namespace: System.Xml.Schema
