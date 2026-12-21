// namespace: Newtonsoft.Json.Utilities
// kind: class
// source: dump.cs lines 381349-381393

internal class ReflectionObject // TypeDefIndex: 6848
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE16F34 Offset: 0xE16F34 VA: 0xE16F34
	[NullableAttribute] // RVA: 0xE16F34 Offset: 0xE16F34 VA: 0xE16F34
	private readonly ObjectConstructor<object> <Creator>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE16FB0 Offset: 0xE16FB0 VA: 0xE16FB0
	private readonly IDictionary<string, ReflectionMember> <Members>k__BackingField; // 0x18

	// Properties
	[NullableAttribute] // RVA: 0xE21BF4 Offset: 0xE21BF4 VA: 0xE21BF4
	public ObjectConstructor<object> Creator { get; }
	public IDictionary<string, ReflectionMember> Members { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE1B128 Offset: 0xE1B128 VA: 0xE1B128
	// RVA: 0x2019844 Offset: 0x2019844 VA: 0x2019844
	public ObjectConstructor<object> get_Creator() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B138 Offset: 0xE1B138 VA: 0xE1B138
	// RVA: 0x201984C Offset: 0x201984C VA: 0x201984C
	public IDictionary<string, ReflectionMember> get_Members() { }

	// RVA: 0x2019854 Offset: 0x2019854 VA: 0x2019854
	private void .ctor(ObjectConstructor<object> creator) { }

	// RVA: 0x20198D4 Offset: 0x20198D4 VA: 0x20198D4
	public object GetValue(object target, string member) { }

	// RVA: 0x20199B8 Offset: 0x20199B8 VA: 0x20199B8
	public void SetValue(object target, string member, object value) { }

	// RVA: 0x2019AAC Offset: 0x2019AAC VA: 0x2019AAC
	public Type GetType(string member) { }

	// RVA: 0x2019B78 Offset: 0x2019B78 VA: 0x2019B78
	public static ReflectionObject Create(Type t, string[] memberNames) { }

	// RVA: 0x2019B84 Offset: 0x2019B84 VA: 0x2019B84
	public static ReflectionObject Create(Type t, MethodBase creator, string[] memberNames) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE13B40 Offset: 0xE13B40 VA: 0xE13B40
