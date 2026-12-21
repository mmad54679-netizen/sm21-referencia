// namespace: Mono
// kind: struct
// source: dump.cs lines 141-173

internal struct RuntimeClassHandle // TypeDefIndex: 4
{
	// Fields
	private RuntimeStructs.MonoClass* value; // 0x0

	// Properties
	internal RuntimeStructs.MonoClass* Value { get; }

	// Methods

	// RVA: 0xF4EC74 Offset: 0xF4EC74 VA: 0xF4EC74
	internal void .ctor(RuntimeStructs.MonoClass* value) { }

	// RVA: 0xF4EC7C Offset: 0xF4EC7C VA: 0xF4EC7C
	internal void .ctor(IntPtr ptr) { }

	// RVA: 0xF4ECA8 Offset: 0xF4ECA8 VA: 0xF4ECA8
	internal RuntimeStructs.MonoClass* get_Value() { }

	// RVA: 0xF4ECB0 Offset: 0xF4ECB0 VA: 0xF4ECB0 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF4ECB8 Offset: 0xF4ECB8 VA: 0xF4ECB8 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x20FBE98 Offset: 0x20FBE98 VA: 0x20FBE98
	internal static IntPtr GetTypeFromClass(RuntimeStructs.MonoClass* klass) { }

	// RVA: 0xF4ECEC Offset: 0xF4ECEC VA: 0xF4ECEC
	internal RuntimeTypeHandle GetTypeHandle() { }
}

// Namespace: Mono
