// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 198723-198835

internal abstract class SchemaDeclBase // TypeDefIndex: 2264
{
	// Fields
	protected XmlQualifiedName name; // 0x10
	protected string prefix; // 0x18
	protected bool isDeclaredInExternal; // 0x20
	protected SchemaDeclBase.Use presence; // 0x24
	protected XmlSchemaType schemaType; // 0x28
	protected XmlSchemaDatatype datatype; // 0x30
	protected string defaultValueRaw; // 0x38
	protected object defaultValueTyped; // 0x40
	protected long maxLength; // 0x48
	protected long minLength; // 0x50
	protected List<string> values; // 0x58

	// Properties
	internal XmlQualifiedName Name { get; set; }
	internal string Prefix { get; set; }
	internal bool IsDeclaredInExternal { get; set; }
	internal SchemaDeclBase.Use Presence { get; set; }
	internal long MaxLength { get; set; }
	internal long MinLength { get; set; }
	internal XmlSchemaType SchemaType { get; set; }
	internal XmlSchemaDatatype Datatype { get; set; }
	internal List<string> Values { get; set; }
	internal string DefaultValueRaw { get; set; }
	internal object DefaultValueTyped { get; set; }

	// Methods

	// RVA: 0x190AA20 Offset: 0x190AA20 VA: 0x190AA20
	protected void .ctor(XmlQualifiedName name, string prefix) { }

	// RVA: 0x190AAB8 Offset: 0x190AAB8 VA: 0x190AAB8
	protected void .ctor() { }

	// RVA: 0x190AB30 Offset: 0x190AB30 VA: 0x190AB30
	internal XmlQualifiedName get_Name() { }

	// RVA: 0x190AB38 Offset: 0x190AB38 VA: 0x190AB38
	internal void set_Name(XmlQualifiedName value) { }

	// RVA: 0x190AB40 Offset: 0x190AB40 VA: 0x190AB40
	internal string get_Prefix() { }

	// RVA: 0x190AB9C Offset: 0x190AB9C VA: 0x190AB9C
	internal void set_Prefix(string value) { }

	// RVA: 0x190ABA4 Offset: 0x190ABA4 VA: 0x190ABA4
	internal bool get_IsDeclaredInExternal() { }

	// RVA: 0x190ABAC Offset: 0x190ABAC VA: 0x190ABAC
	internal void set_IsDeclaredInExternal(bool value) { }

	// RVA: 0x190ABB8 Offset: 0x190ABB8 VA: 0x190ABB8
	internal SchemaDeclBase.Use get_Presence() { }

	// RVA: 0x190ABC0 Offset: 0x190ABC0 VA: 0x190ABC0
	internal void set_Presence(SchemaDeclBase.Use value) { }

	// RVA: 0x190ABC8 Offset: 0x190ABC8 VA: 0x190ABC8
	internal long get_MaxLength() { }

	// RVA: 0x190ABD0 Offset: 0x190ABD0 VA: 0x190ABD0
	internal void set_MaxLength(long value) { }

	// RVA: 0x190ABD8 Offset: 0x190ABD8 VA: 0x190ABD8
	internal long get_MinLength() { }

	// RVA: 0x190ABE0 Offset: 0x190ABE0 VA: 0x190ABE0
	internal void set_MinLength(long value) { }

	// RVA: 0x190ABE8 Offset: 0x190ABE8 VA: 0x190ABE8
	internal XmlSchemaType get_SchemaType() { }

	// RVA: 0x190ABF0 Offset: 0x190ABF0 VA: 0x190ABF0
	internal void set_SchemaType(XmlSchemaType value) { }

	// RVA: 0x190ABF8 Offset: 0x190ABF8 VA: 0x190ABF8
	internal XmlSchemaDatatype get_Datatype() { }

	// RVA: 0x190AC00 Offset: 0x190AC00 VA: 0x190AC00
	internal void set_Datatype(XmlSchemaDatatype value) { }

	// RVA: 0x190AC08 Offset: 0x190AC08 VA: 0x190AC08
	internal void AddValue(string value) { }

	// RVA: 0x190ACA0 Offset: 0x190ACA0 VA: 0x190ACA0
	internal List<string> get_Values() { }

	// RVA: 0x190ACA8 Offset: 0x190ACA8 VA: 0x190ACA8
	internal void set_Values(List<string> value) { }

	// RVA: 0x190ACB0 Offset: 0x190ACB0 VA: 0x190ACB0
	internal string get_DefaultValueRaw() { }

	// RVA: 0x190AD0C Offset: 0x190AD0C VA: 0x190AD0C
	internal void set_DefaultValueRaw(string value) { }

	// RVA: 0x190AD14 Offset: 0x190AD14 VA: 0x190AD14
	internal object get_DefaultValueTyped() { }

	// RVA: 0x190AD1C Offset: 0x190AD1C VA: 0x190AD1C
	internal void set_DefaultValueTyped(object value) { }

	// RVA: 0x190AD24 Offset: 0x190AD24 VA: 0x190AD24
	internal bool CheckEnumeration(object pVal) { }

	// RVA: 0x190ADF0 Offset: 0x190ADF0 VA: 0x190ADF0
	internal bool CheckValue(object pVal) { }
}

// Namespace: 
