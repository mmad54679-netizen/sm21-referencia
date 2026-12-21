// namespace: Mono
// kind: struct
// source: dump.cs lines 189-216

internal struct RuntimeGenericParamInfoHandle // TypeDefIndex: 6
{
	// Fields
	private RuntimeStructs.GenericParamInfo* value; // 0x0

	// Properties
	internal Type[] Constraints { get; }
	internal GenericParameterAttributes Attributes { get; }

	// Methods

	// RVA: 0xF4ED70 Offset: 0xF4ED70 VA: 0xF4ED70
	internal void .ctor(IntPtr ptr) { }

	// RVA: 0xF4ED9C Offset: 0xF4ED9C VA: 0xF4ED9C
	internal Type[] get_Constraints() { }

	// RVA: 0xF4EDA4 Offset: 0xF4EDA4 VA: 0xF4EDA4
	internal GenericParameterAttributes get_Attributes() { }

	// RVA: 0xF4EDC0 Offset: 0xF4EDC0 VA: 0xF4EDC0
	private Type[] GetConstraints() { }

	// RVA: 0xF4EDC8 Offset: 0xF4EDC8 VA: 0xF4EDC8
	private int GetConstraintsCount() { }
}

// Namespace: Mono
