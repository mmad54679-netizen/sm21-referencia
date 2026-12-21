// namespace: System.Xml.Linq
// kind: class
// source: dump.cs lines 336812-336887

public sealed class XNamespace // TypeDefIndex: 5605
{
	// Fields
	private static XHashtable<WeakReference> namespaces; // 0x0
	private static WeakReference refNone; // 0x8
	private static WeakReference refXml; // 0x10
	private static WeakReference refXmlns; // 0x18
	private string namespaceName; // 0x10
	private int hashCode; // 0x18
	private XHashtable<XName> names; // 0x20

	// Properties
	public string NamespaceName { get; }
	public static XNamespace None { get; }
	public static XNamespace Xml { get; }
	public static XNamespace Xmlns { get; }

	// Methods

	// RVA: 0x2B2B638 Offset: 0x2B2B638 VA: 0x2B2B638
	internal void .ctor(string namespaceName) { }

	// RVA: 0x2B2B714 Offset: 0x2B2B714 VA: 0x2B2B714
	public string get_NamespaceName() { }

	// RVA: 0x2B27784 Offset: 0x2B27784 VA: 0x2B27784
	public XName GetName(string localName) { }

	// RVA: 0x2B2B71C Offset: 0x2B2B71C VA: 0x2B2B71C Slot: 3
	public override string ToString() { }

	// RVA: 0x2B2B43C Offset: 0x2B2B43C VA: 0x2B2B43C
	public static XNamespace get_None() { }

	// RVA: 0x2B2B804 Offset: 0x2B2B804 VA: 0x2B2B804
	public static XNamespace get_Xml() { }

	// RVA: 0x2B2B860 Offset: 0x2B2B860 VA: 0x2B2B860
	public static XNamespace get_Xmlns() { }

	// RVA: 0x2B238B8 Offset: 0x2B238B8 VA: 0x2B238B8
	public static XNamespace Get(string namespaceName) { }

	[CLSCompliantAttribute] // RVA: 0xDFB9B8 Offset: 0xDFB9B8 VA: 0xDFB9B8
	// RVA: 0x2B2B8BC Offset: 0x2B2B8BC VA: 0x2B2B8BC
	public static XNamespace op_Implicit(string namespaceName) { }

	// RVA: 0x2B2B8C8 Offset: 0x2B2B8C8 VA: 0x2B2B8C8 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x2B2B8D4 Offset: 0x2B2B8D4 VA: 0x2B2B8D4 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x2B23F6C Offset: 0x2B23F6C VA: 0x2B23F6C
	public static bool op_Equality(XNamespace left, XNamespace right) { }

	// RVA: 0x2B2B8DC Offset: 0x2B2B8DC VA: 0x2B2B8DC
	public static bool op_Inequality(XNamespace left, XNamespace right) { }

	// RVA: 0x2B2B344 Offset: 0x2B2B344 VA: 0x2B2B344
	internal XName GetName(string localName, int index, int count) { }

	// RVA: 0x2B2B0C8 Offset: 0x2B2B0C8 VA: 0x2B2B0C8
	internal static XNamespace Get(string namespaceName, int index, int count) { }

	// RVA: 0x2B2B8E8 Offset: 0x2B2B8E8 VA: 0x2B2B8E8
	private static string ExtractLocalName(XName n) { }

	// RVA: 0x2B2B900 Offset: 0x2B2B900 VA: 0x2B2B900
	private static string ExtractNamespace(WeakReference r) { }

	// RVA: 0x2B2B724 Offset: 0x2B2B724 VA: 0x2B2B724
	private static XNamespace EnsureNamespace(ref WeakReference refNmsp, string namespaceName) { }
}

// Namespace: System.Xml.Linq
