// namespace: System.Xml.Serialization
// kind: class
// source: dump.cs lines 192862-192960

internal class XmlTypeMapMember // TypeDefIndex: 2106
{
	// Fields
	private string _name; // 0x10
	private int _index; // 0x18
	private int _globalIndex; // 0x1C
	private int _specifiedGlobalIndex; // 0x20
	private TypeData _typeData; // 0x28
	private MemberInfo _member; // 0x30
	private MemberInfo _specifiedMember; // 0x38
	private MethodInfo _shouldSerialize; // 0x40
	private object _defaultValue; // 0x48
	private int _flags; // 0x50

	// Properties
	public string Name { get; set; }
	public object DefaultValue { get; set; }
	public TypeData TypeData { get; set; }
	public int Index { get; set; }
	public int GlobalIndex { get; set; }
	public bool IsOptionalValueType { get; set; }
	public bool IsReturnValue { get; set; }

	// Methods

	// RVA: 0x1AABEF4 Offset: 0x1AABEF4 VA: 0x1AABEF4
	public void .ctor() { }

	// RVA: 0x1AABF74 Offset: 0x1AABF74 VA: 0x1AABF74
	public string get_Name() { }

	// RVA: 0x1AABF7C Offset: 0x1AABF7C VA: 0x1AABF7C
	public void set_Name(string value) { }

	// RVA: 0x1AABF84 Offset: 0x1AABF84 VA: 0x1AABF84
	public object get_DefaultValue() { }

	// RVA: 0x1AABF8C Offset: 0x1AABF8C VA: 0x1AABF8C
	public void set_DefaultValue(object value) { }

	// RVA: 0x1AABF94 Offset: 0x1AABF94 VA: 0x1AABF94
	public bool IsReadOnly(Type type) { }

	// RVA: 0x1AAC290 Offset: 0x1AAC290 VA: 0x1AAC290
	public static object GetValue(object ob, string name) { }

	// RVA: 0x1AAC3E4 Offset: 0x1AAC3E4 VA: 0x1AAC3E4
	public object GetValue(object ob) { }

	// RVA: 0x1AAC524 Offset: 0x1AAC524 VA: 0x1AAC524
	public void SetValue(object ob, object value) { }

	// RVA: 0x1AAC680 Offset: 0x1AAC680 VA: 0x1AAC680
	public static void SetValue(object ob, string name, object value) { }

	// RVA: 0x1AAC058 Offset: 0x1AAC058 VA: 0x1AAC058
	private void InitMember(Type type) { }

	// RVA: 0x1AAC7DC Offset: 0x1AAC7DC VA: 0x1AAC7DC
	public TypeData get_TypeData() { }

	// RVA: 0x1AAC7E4 Offset: 0x1AAC7E4 VA: 0x1AAC7E4
	public void set_TypeData(TypeData value) { }

	// RVA: 0x1AAC7EC Offset: 0x1AAC7EC VA: 0x1AAC7EC
	public int get_Index() { }

	// RVA: 0x1AAC7F4 Offset: 0x1AAC7F4 VA: 0x1AAC7F4
	public void set_Index(int value) { }

	// RVA: 0x1AAC7FC Offset: 0x1AAC7FC VA: 0x1AAC7FC
	public int get_GlobalIndex() { }

	// RVA: 0x1AAC804 Offset: 0x1AAC804 VA: 0x1AAC804
	public void set_GlobalIndex(int value) { }

	// RVA: 0x1AAC80C Offset: 0x1AAC80C VA: 0x1AAC80C
	public bool get_IsOptionalValueType() { }

	// RVA: 0x1AAC818 Offset: 0x1AAC818 VA: 0x1AAC818
	public void set_IsOptionalValueType(bool value) { }

	// RVA: 0x1AAC844 Offset: 0x1AAC844 VA: 0x1AAC844
	public bool get_IsReturnValue() { }

	// RVA: 0x1AAC850 Offset: 0x1AAC850 VA: 0x1AAC850
	public void set_IsReturnValue(bool value) { }

	// RVA: 0x1AAC87C Offset: 0x1AAC87C VA: 0x1AAC87C
	public void CheckOptionalValueType(Type type) { }

	// RVA: 0x1AAC900 Offset: 0x1AAC900 VA: 0x1AAC900
	public bool GetValueSpecified(object ob) { }

	// RVA: 0x1AACB54 Offset: 0x1AACB54 VA: 0x1AACB54
	public void SetValueSpecified(object ob, bool value) { }
}

// Namespace: System.Xml.Serialization
