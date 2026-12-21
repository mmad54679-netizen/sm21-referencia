// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 194214-194258

internal class KeySequence // TypeDefIndex: 2140
{
	// Fields
	private TypedObject[] ks; // 0x10
	private int dim; // 0x18
	private int hashcode; // 0x1C
	private int posline; // 0x20
	private int poscol; // 0x24

	// Properties
	public int PosLine { get; }
	public int PosCol { get; }
	public object Item { get; set; }

	// Methods

	// RVA: 0x15FBE78 Offset: 0x15FBE78 VA: 0x15FBE78
	internal void .ctor(int dim, int line, int col) { }

	// RVA: 0x15FBF08 Offset: 0x15FBF08 VA: 0x15FBF08
	public int get_PosLine() { }

	// RVA: 0x15FBF10 Offset: 0x15FBF10 VA: 0x15FBF10
	public int get_PosCol() { }

	// RVA: 0x15FBF18 Offset: 0x15FBF18 VA: 0x15FBF18
	public object get_Item(int index) { }

	// RVA: 0x15FBF54 Offset: 0x15FBF54 VA: 0x15FBF54
	public void set_Item(int index, object value) { }

	// RVA: 0x15FC05C Offset: 0x15FC05C VA: 0x15FC05C
	internal bool IsQualified() { }

	// RVA: 0x15FC0C8 Offset: 0x15FC0C8 VA: 0x15FC0C8 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x15FC434 Offset: 0x15FC434 VA: 0x15FC434 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0x15FC53C Offset: 0x15FC53C VA: 0x15FC53C Slot: 3
	public override string ToString() { }
}

// Namespace: System.Xml.Schema
