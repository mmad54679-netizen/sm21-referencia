// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 194129-194183

internal class TypedObject // TypeDefIndex: 2138
{
	// Fields
	private TypedObject.DecimalStruct dstruct; // 0x10
	private object ovalue; // 0x18
	private string svalue; // 0x20
	private XmlSchemaDatatype xsdtype; // 0x28
	private int dim; // 0x30
	private bool isList; // 0x34

	// Properties
	public int Dim { get; }
	public bool IsList { get; }
	public bool IsDecimal { get; }
	public Decimal[] Dvalue { get; }
	public object Value { get; }
	public XmlSchemaDatatype Type { get; }

	// Methods

	// RVA: 0x1913D84 Offset: 0x1913D84 VA: 0x1913D84
	public int get_Dim() { }

	// RVA: 0x1913D8C Offset: 0x1913D8C VA: 0x1913D8C
	public bool get_IsList() { }

	// RVA: 0x1913D94 Offset: 0x1913D94 VA: 0x1913D94
	public bool get_IsDecimal() { }

	// RVA: 0x1913DB0 Offset: 0x1913DB0 VA: 0x1913DB0
	public Decimal[] get_Dvalue() { }

	// RVA: 0x1913DCC Offset: 0x1913DCC VA: 0x1913DCC
	public object get_Value() { }

	// RVA: 0x1913DD4 Offset: 0x1913DD4 VA: 0x1913DD4
	public XmlSchemaDatatype get_Type() { }

	// RVA: 0x1913DDC Offset: 0x1913DDC VA: 0x1913DDC
	public void .ctor(object obj, string svalue, XmlSchemaDatatype xsdtype) { }

	// RVA: 0x1913F30 Offset: 0x1913F30 VA: 0x1913F30 Slot: 3
	public override string ToString() { }

	// RVA: 0x1913F38 Offset: 0x1913F38 VA: 0x1913F38
	public void SetDecimal() { }

	// RVA: 0x1914284 Offset: 0x1914284 VA: 0x1914284
	private bool ListDValueEquals(TypedObject other) { }

	// RVA: 0x19143B4 Offset: 0x19143B4 VA: 0x19143B4
	public bool Equals(TypedObject other) { }
}

// Namespace: 
