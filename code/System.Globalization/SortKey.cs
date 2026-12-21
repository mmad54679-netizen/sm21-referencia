// namespace: System.Globalization
// kind: class
// source: dump.cs lines 74361-74403

public class SortKey // TypeDefIndex: 754
{
	// Fields
	private readonly string source; // 0x10
	private readonly byte[] key; // 0x18
	private readonly CompareOptions options; // 0x20
	private readonly int lcid; // 0x24

	// Properties
	public virtual string OriginalString { get; }
	public virtual byte[] KeyData { get; }

	// Methods

	// RVA: 0x24353A0 Offset: 0x24353A0 VA: 0x24353A0
	public static int Compare(SortKey sortkey1, SortKey sortkey2) { }

	// RVA: 0x2435530 Offset: 0x2435530 VA: 0x2435530
	internal void .ctor(int lcid, string source, CompareOptions opt) { }

	// RVA: 0x2435570 Offset: 0x2435570 VA: 0x2435570
	internal void .ctor(int lcid, string source, byte[] buffer, CompareOptions opt, int lv1Length, int lv2Length, int lv3Length, int kanaSmallLength, int markTypeLength, int katakanaLength, int kanaWidthLength, int identLength) { }

	// RVA: 0x24355BC Offset: 0x24355BC VA: 0x24355BC Slot: 4
	public virtual string get_OriginalString() { }

	// RVA: 0x24355C4 Offset: 0x24355C4 VA: 0x24355C4 Slot: 5
	public virtual byte[] get_KeyData() { }

	// RVA: 0x24355CC Offset: 0x24355CC VA: 0x24355CC Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0x243568C Offset: 0x243568C VA: 0x243568C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x2435700 Offset: 0x2435700 VA: 0x2435700 Slot: 3
	public override string ToString() { }

	// RVA: 0x24358E0 Offset: 0x24358E0 VA: 0x24358E0
	internal void .ctor() { }
}

// Namespace: System.Globalization
