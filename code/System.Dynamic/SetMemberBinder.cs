// namespace: System.Dynamic
// kind: class
// source: dump.cs lines 258884-258927

public abstract class SetMemberBinder : DynamicMetaObjectBinder // TypeDefIndex: 3721
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDA6C7C Offset: 0xDA6C7C VA: 0xDA6C7C
	private readonly string <Name>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xDA6C8C Offset: 0xDA6C8C VA: 0xDA6C8C
	private readonly bool <IgnoreCase>k__BackingField; // 0x20

	// Properties
	public sealed override Type ReturnType { get; }
	public string Name { get; }
	public bool IgnoreCase { get; }
	internal sealed override bool IsStandardBinder { get; }

	// Methods

	// RVA: 0x22B8F58 Offset: 0x22B8F58 VA: 0x22B8F58
	protected void .ctor(string name, bool ignoreCase) { }

	// RVA: 0x22B8FD0 Offset: 0x22B8FD0 VA: 0x22B8FD0 Slot: 6
	public sealed override Type get_ReturnType() { }

	[CompilerGeneratedAttribute] // RVA: 0xDAA110 Offset: 0xDAA110 VA: 0xDAA110
	// RVA: 0x22B9040 Offset: 0x22B9040 VA: 0x22B9040
	public string get_Name() { }

	[CompilerGeneratedAttribute] // RVA: 0xDAA120 Offset: 0xDAA120 VA: 0xDAA120
	// RVA: 0x22B9048 Offset: 0x22B9048 VA: 0x22B9048
	public bool get_IgnoreCase() { }

	// RVA: 0x22B9050 Offset: 0x22B9050 VA: 0x22B9050 Slot: 7
	public sealed override DynamicMetaObject Bind(DynamicMetaObject target, DynamicMetaObject[] args) { }

	// RVA: 0x22B9120 Offset: 0x22B9120 VA: 0x22B9120 Slot: 8
	internal sealed override bool get_IsStandardBinder() { }

	// RVA: 0x22B1DA4 Offset: 0x22B1DA4 VA: 0x22B1DA4
	public DynamicMetaObject FallbackSetMember(DynamicMetaObject target, DynamicMetaObject value) { }

	// RVA: -1 Offset: -1 Slot: 9
	public abstract DynamicMetaObject FallbackSetMember(DynamicMetaObject target, DynamicMetaObject value, DynamicMetaObject errorSuggestion);
}

// Namespace: System.Dynamic
