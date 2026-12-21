// namespace: System.Data.SqlTypes
// kind: struct
// source: dump.cs lines 330004-330078

public struct SqlGuid : INullable, IComparable, IXmlSerializable // TypeDefIndex: 5452
{
	// Fields
	private static readonly int s_sizeOfGuid; // 0x0
	private static readonly int[] s_rgiGuidOrder; // 0x8
	private byte[] m_value; // 0x0
	public static readonly SqlGuid Null; // 0x10

	// Properties
	public bool IsNull { get; }
	public Guid Value { get; }

	// Methods

	// RVA: 0xF32554 Offset: 0xF32554 VA: 0xF32554
	private void .ctor(bool fNull) { }

	// RVA: 0xF3255C Offset: 0xF3255C VA: 0xF3255C
	public void .ctor(Guid g) { }

	// RVA: 0xF32594 Offset: 0xF32594 VA: 0xF32594 Slot: 4
	public bool get_IsNull() { }

	// RVA: 0xF325A4 Offset: 0xF325A4 VA: 0xF325A4
	public Guid get_Value() { }

	// RVA: 0x1785DA8 Offset: 0x1785DA8 VA: 0x1785DA8
	public static SqlGuid op_Implicit(Guid x) { }

	// RVA: 0xF325AC Offset: 0xF325AC VA: 0xF325AC Slot: 3
	public override string ToString() { }

	// RVA: 0x1785E18 Offset: 0x1785E18 VA: 0x1785E18
	private static EComparison Compare(SqlGuid x, SqlGuid y) { }

	// RVA: 0x1785F30 Offset: 0x1785F30 VA: 0x1785F30
	public static SqlBoolean op_Equality(SqlGuid x, SqlGuid y) { }

	// RVA: 0x1786000 Offset: 0x1786000 VA: 0x1786000
	public static SqlBoolean op_LessThan(SqlGuid x, SqlGuid y) { }

	// RVA: 0x17860D0 Offset: 0x17860D0 VA: 0x17860D0
	public static SqlBoolean op_GreaterThan(SqlGuid x, SqlGuid y) { }

	// RVA: 0xF325B4 Offset: 0xF325B4 VA: 0xF325B4 Slot: 5
	public int CompareTo(object value) { }

	// RVA: 0xF325BC Offset: 0xF325BC VA: 0xF325BC
	public int CompareTo(SqlGuid value) { }

	// RVA: 0xF325C4 Offset: 0xF325C4 VA: 0xF325C4 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0xF325CC Offset: 0xF325CC VA: 0xF325CC Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF325D4 Offset: 0xF325D4 VA: 0xF325D4 Slot: 6
	private XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	// RVA: 0xF325DC Offset: 0xF325DC VA: 0xF325DC Slot: 7
	private void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	// RVA: 0xF325E4 Offset: 0xF325E4 VA: 0xF325E4 Slot: 8
	private void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	// RVA: 0x1786724 Offset: 0x1786724 VA: 0x1786724
	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	// RVA: 0x1786798 Offset: 0x1786798 VA: 0x1786798
	private static void .cctor() { }
}

// Namespace: System.Data.SqlTypes
[XmlSchemaProviderAttribute] // RVA: 0xDF8F54 Offset: 0xDF8F54 VA: 0xDF8F54
[Serializable]
