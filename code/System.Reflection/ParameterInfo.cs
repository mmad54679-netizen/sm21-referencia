// namespace: System.Reflection
// kind: class
// source: dump.cs lines 65007-65097

public class ParameterInfo : ICustomAttributeProvider, IObjectReference, _ParameterInfo // TypeDefIndex: 593
{
	// Fields
	protected Type ClassImpl; // 0x10
	protected object DefaultValueImpl; // 0x18
	protected MemberInfo MemberImpl; // 0x20
	protected string NameImpl; // 0x28
	protected int PositionImpl; // 0x30
	protected ParameterAttributes AttrsImpl; // 0x34
	internal MarshalAsAttribute marshalAs; // 0x38

	// Properties
	public virtual Type ParameterType { get; }
	public virtual ParameterAttributes Attributes { get; }
	public bool IsIn { get; }
	public bool IsOptional { get; }
	public bool IsOut { get; }
	public bool IsRetval { get; }
	public virtual MemberInfo Member { get; }
	public virtual string Name { get; }
	public virtual int Position { get; }
	public virtual object DefaultValue { get; }

	// Methods

	// RVA: 0x23E2C0C Offset: 0x23E2C0C VA: 0x23E2C0C
	protected void .ctor() { }

	// RVA: 0x23E2C14 Offset: 0x23E2C14 VA: 0x23E2C14 Slot: 3
	public override string ToString() { }

	// RVA: 0x23E2DE8 Offset: 0x23E2DE8 VA: 0x23E2DE8
	internal static void FormatParameters(StringBuilder sb, ParameterInfo[] p, CallingConventions callingConvention, bool serialization) { }

	// RVA: 0x23E2FE8 Offset: 0x23E2FE8 VA: 0x23E2FE8 Slot: 8
	public virtual Type get_ParameterType() { }

	// RVA: 0x23E2FF0 Offset: 0x23E2FF0 VA: 0x23E2FF0 Slot: 9
	public virtual ParameterAttributes get_Attributes() { }

	// RVA: 0x23E2FF8 Offset: 0x23E2FF8 VA: 0x23E2FF8
	public bool get_IsIn() { }

	// RVA: 0x23E3018 Offset: 0x23E3018 VA: 0x23E3018
	public bool get_IsOptional() { }

	// RVA: 0x23E3038 Offset: 0x23E3038 VA: 0x23E3038
	public bool get_IsOut() { }

	// RVA: 0x23E2DC8 Offset: 0x23E2DC8 VA: 0x23E2DC8
	public bool get_IsRetval() { }

	// RVA: 0x23E3058 Offset: 0x23E3058 VA: 0x23E3058 Slot: 10
	public virtual MemberInfo get_Member() { }

	// RVA: 0x23E3060 Offset: 0x23E3060 VA: 0x23E3060 Slot: 11
	public virtual string get_Name() { }

	// RVA: 0x23E3068 Offset: 0x23E3068 VA: 0x23E3068 Slot: 12
	public virtual int get_Position() { }

	// RVA: 0x23E3070 Offset: 0x23E3070 VA: 0x23E3070
	internal object[] GetPseudoCustomAttributes() { }

	// RVA: 0x23E32B8 Offset: 0x23E32B8 VA: 0x23E32B8
	internal object GetDefaultValueImpl() { }

	// RVA: 0x23E32C0 Offset: 0x23E32C0 VA: 0x23E32C0 Slot: 13
	public virtual object get_DefaultValue() { }

	// RVA: 0x23E3320 Offset: 0x23E3320 VA: 0x23E3320 Slot: 14
	public virtual object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x23E336C Offset: 0x23E336C VA: 0x23E336C Slot: 15
	public virtual object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x23E33B8 Offset: 0x23E33B8 VA: 0x23E33B8 Slot: 7
	public object GetRealObject(StreamingContext context) { }

	// RVA: 0x23E3418 Offset: 0x23E3418 VA: 0x23E3418 Slot: 16
	public virtual bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x23E1D34 Offset: 0x23E1D34 VA: 0x23E1D34
	internal static ParameterInfo New(ParameterInfo pinfo, MemberInfo member) { }
}

// Namespace: System.Reflection
[ComVisibleAttribute] // RVA: 0xD8FC78 Offset: 0xD8FC78 VA: 0xD8FC78
[ClassInterfaceAttribute] // RVA: 0xD8FC78 Offset: 0xD8FC78 VA: 0xD8FC78
[ComDefaultInterfaceAttribute] // RVA: 0xD8FC78 Offset: 0xD8FC78 VA: 0xD8FC78
[Serializable]
