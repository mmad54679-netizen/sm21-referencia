// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 193993-194029

internal class CompiledIdentityConstraint // TypeDefIndex: 2132
{
	// Fields
	internal XmlQualifiedName name; // 0x10
	private CompiledIdentityConstraint.ConstraintRole role; // 0x18
	private Asttree selector; // 0x20
	private Asttree[] fields; // 0x28
	internal XmlQualifiedName refer; // 0x30
	public static readonly CompiledIdentityConstraint Empty; // 0x0

	// Properties
	public CompiledIdentityConstraint.ConstraintRole Role { get; }
	public Asttree Selector { get; }
	public Asttree[] Fields { get; }

	// Methods

	// RVA: 0x1953004 Offset: 0x1953004 VA: 0x1953004
	public CompiledIdentityConstraint.ConstraintRole get_Role() { }

	// RVA: 0x195300C Offset: 0x195300C VA: 0x195300C
	public Asttree get_Selector() { }

	// RVA: 0x1953014 Offset: 0x1953014 VA: 0x1953014
	public Asttree[] get_Fields() { }

	// RVA: 0x195301C Offset: 0x195301C VA: 0x195301C
	private void .ctor() { }

	// RVA: 0x19530A0 Offset: 0x19530A0 VA: 0x19530A0
	public void .ctor(XmlSchemaIdentityConstraint constraint, XmlNamespaceManager nsmgr) { }

	// RVA: 0x1953518 Offset: 0x1953518 VA: 0x1953518
	private static void .cctor() { }
}

// Namespace: 
