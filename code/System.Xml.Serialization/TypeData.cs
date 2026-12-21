// namespace: System.Xml.Serialization
// kind: class
// source: dump.cs lines 190686-190787

internal class TypeData // TypeDefIndex: 2051
{
	// Fields
	private Type type; // 0x10
	private string elementName; // 0x18
	private SchemaTypes sType; // 0x20
	private Type listItemType; // 0x28
	private string typeName; // 0x30
	private string fullTypeName; // 0x38
	private TypeData listItemTypeData; // 0x40
	private TypeData mappedType; // 0x48
	private XmlSchemaPatternFacet facet; // 0x50
	private MethodInfo typeConvertor; // 0x58
	private bool hasPublicConstructor; // 0x60
	private bool nullableOverride; // 0x61
	private static string[] keywords; // 0x0

	// Properties
	public string TypeName { get; }
	public string XmlType { get; }
	public Type Type { get; }
	public string FullTypeName { get; }
	public SchemaTypes SchemaType { get; }
	public bool IsListType { get; }
	public bool IsComplexType { get; }
	public bool IsValueType { get; }
	public bool IsNullable { get; set; }
	public TypeData ListItemTypeData { get; }
	public Type ListItemType { get; }
	public bool IsXsdType { get; }
	public bool HasPublicConstructor { get; }

	// Methods

	// RVA: 0x1B18264 Offset: 0x1B18264 VA: 0x1B18264
	public void .ctor(Type type, string elementName, bool isPrimitive) { }

	// RVA: 0x1B18274 Offset: 0x1B18274 VA: 0x1B18274
	public void .ctor(Type type, string elementName, bool isPrimitive, TypeData mappedType, XmlSchemaPatternFacet facet) { }

	// RVA: 0x1B187DC Offset: 0x1B187DC VA: 0x1B187DC
	private void LookupTypeConvertor() { }

	// RVA: 0x1B18884 Offset: 0x1B18884 VA: 0x1B18884
	internal void ConvertForAssignment(ref object value) { }

	// RVA: 0x1B18964 Offset: 0x1B18964 VA: 0x1B18964
	public string get_TypeName() { }

	// RVA: 0x1B1896C Offset: 0x1B1896C VA: 0x1B1896C
	public string get_XmlType() { }

	// RVA: 0x1B18974 Offset: 0x1B18974 VA: 0x1B18974
	public Type get_Type() { }

	// RVA: 0x1B1897C Offset: 0x1B1897C VA: 0x1B1897C
	public string get_FullTypeName() { }

	// RVA: 0x1B18984 Offset: 0x1B18984 VA: 0x1B18984
	public SchemaTypes get_SchemaType() { }

	// RVA: 0x1B143B8 Offset: 0x1B143B8 VA: 0x1B143B8
	public bool get_IsListType() { }

	// RVA: 0x1B1898C Offset: 0x1B1898C VA: 0x1B1898C
	public bool get_IsComplexType() { }

	// RVA: 0x1B189C4 Offset: 0x1B189C4 VA: 0x1B189C4
	public bool get_IsValueType() { }

	// RVA: 0x1B18A68 Offset: 0x1B18A68 VA: 0x1B18A68
	public bool get_IsNullable() { }

	// RVA: 0x1B18B94 Offset: 0x1B18B94 VA: 0x1B18B94
	public void set_IsNullable(bool value) { }

	// RVA: 0x1B18608 Offset: 0x1B18608 VA: 0x1B18608
	public TypeData get_ListItemTypeData() { }

	// RVA: 0x1B18BA0 Offset: 0x1B18BA0 VA: 0x1B18BA0
	public Type get_ListItemType() { }

	// RVA: 0x1B189B4 Offset: 0x1B189B4 VA: 0x1B189B4
	public bool get_IsXsdType() { }

	// RVA: 0x1B196D4 Offset: 0x1B196D4 VA: 0x1B196D4
	public bool get_HasPublicConstructor() { }

	// RVA: 0x1B1947C Offset: 0x1B1947C VA: 0x1B1947C
	public static PropertyInfo GetIndexerProperty(Type collectionType) { }

	// RVA: 0x1B195D0 Offset: 0x1B195D0 VA: 0x1B195D0
	private static InvalidOperationException CreateMissingAddMethodException(Type type, string inheritFrom, Type argumentType) { }

	// RVA: 0x1B1927C Offset: 0x1B1927C VA: 0x1B1927C
	internal static Type GetGenericListItemType(Type type) { }

	// RVA: 0x1B196DC Offset: 0x1B196DC VA: 0x1B196DC
	private static void .cctor() { }
}

// Namespace: System.Xml.Serialization
