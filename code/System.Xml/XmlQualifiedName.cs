// namespace: System.Xml
// kind: class
// source: dump.cs lines 189618-189701

public class XmlQualifiedName // TypeDefIndex: 2015
{
	// Fields
	private static XmlQualifiedName.HashCodeOfStringDelegate hashCodeDelegate; // 0x0
	private string name; // 0x10
	private string ns; // 0x18
	private int hash; // 0x20
	public static readonly XmlQualifiedName Empty; // 0x8

	// Properties
	public string Namespace { get; }
	public string Name { get; }
	public bool IsEmpty { get; }

	// Methods

	// RVA: 0x1E78C4C Offset: 0x1E78C4C VA: 0x1E78C4C
	public void .ctor() { }

	// RVA: 0x1E78D44 Offset: 0x1E78D44 VA: 0x1E78D44
	public void .ctor(string name) { }

	// RVA: 0x1E78CA8 Offset: 0x1E78CA8 VA: 0x1E78CA8
	public void .ctor(string name, string ns) { }

	// RVA: 0x1E78DAC Offset: 0x1E78DAC VA: 0x1E78DAC
	public string get_Namespace() { }

	// RVA: 0x1E78DB4 Offset: 0x1E78DB4 VA: 0x1E78DB4
	public string get_Name() { }

	// RVA: 0x1E78DBC Offset: 0x1E78DBC VA: 0x1E78DBC Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1E79424 Offset: 0x1E79424 VA: 0x1E79424
	public bool get_IsEmpty() { }

	// RVA: 0x1E79464 Offset: 0x1E79464 VA: 0x1E79464 Slot: 3
	public override string ToString() { }

	// RVA: 0x1E794DC Offset: 0x1E794DC VA: 0x1E794DC Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0x1E79658 Offset: 0x1E79658 VA: 0x1E79658
	public static bool op_Equality(XmlQualifiedName a, XmlQualifiedName b) { }

	// RVA: 0x1E795D8 Offset: 0x1E795D8 VA: 0x1E795D8
	public static bool op_Inequality(XmlQualifiedName a, XmlQualifiedName b) { }

	// RVA: 0x1E796C4 Offset: 0x1E796C4 VA: 0x1E796C4
	public static string ToString(string name, string ns) { }

	// RVA: 0x1E78E9C Offset: 0x1E78E9C VA: 0x1E78E9C
	private static XmlQualifiedName.HashCodeOfStringDelegate GetHashCodeDelegate() { }

	// RVA: 0x1E79748 Offset: 0x1E79748 VA: 0x1E79748
	private static bool IsRandomizedHashingDisabled() { }

	// RVA: 0x1E79760 Offset: 0x1E79760 VA: 0x1E79760
	private static int GetHashCodeOfString(string s, int length, long additionalEntropy) { }

	// RVA: 0x1E7977C Offset: 0x1E7977C VA: 0x1E7977C
	internal void Init(string name, string ns) { }

	// RVA: 0x1E79788 Offset: 0x1E79788 VA: 0x1E79788
	internal void SetNamespace(string ns) { }

	// RVA: 0x1E79790 Offset: 0x1E79790 VA: 0x1E79790
	internal void Verify() { }

	// RVA: 0x1E7984C Offset: 0x1E7984C VA: 0x1E7984C
	internal void Atomize(XmlNameTable nameTable) { }

	// RVA: 0x1E798A4 Offset: 0x1E798A4 VA: 0x1E798A4
	internal static XmlQualifiedName Parse(string s, IXmlNamespaceResolver nsmgr, out string prefix) { }

	// RVA: 0x1E79A44 Offset: 0x1E79A44 VA: 0x1E79A44
	internal XmlQualifiedName Clone() { }

	// RVA: 0x1E79ACC Offset: 0x1E79ACC VA: 0x1E79ACC
	private static void .cctor() { }
}

// Namespace: 
