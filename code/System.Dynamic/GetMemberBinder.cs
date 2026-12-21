// namespace: System.Dynamic
// kind: class
// source: dump.cs lines 258718-258761

public abstract class GetMemberBinder : DynamicMetaObjectBinder // TypeDefIndex: 3716
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDA6C0C Offset: 0xDA6C0C VA: 0xDA6C0C
	private readonly string <Name>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xDA6C1C Offset: 0xDA6C1C VA: 0xDA6C1C
	private readonly bool <IgnoreCase>k__BackingField; // 0x20

	// Properties
	public sealed override Type ReturnType { get; }
	public string Name { get; }
	public bool IgnoreCase { get; }
	internal sealed override bool IsStandardBinder { get; }

	// Methods

	// RVA: 0x22B8870 Offset: 0x22B8870 VA: 0x22B8870
	protected void .ctor(string name, bool ignoreCase) { }

	// RVA: 0x22B88E8 Offset: 0x22B88E8 VA: 0x22B88E8 Slot: 6
	public sealed override Type get_ReturnType() { }

	[CompilerGeneratedAttribute] // RVA: 0xDAA0D0 Offset: 0xDAA0D0 VA: 0xDAA0D0
	// RVA: 0x22B8958 Offset: 0x22B8958 VA: 0x22B8958
	public string get_Name() { }

	[CompilerGeneratedAttribute] // RVA: 0xDAA0E0 Offset: 0xDAA0E0 VA: 0xDAA0E0
	// RVA: 0x22B8960 Offset: 0x22B8960 VA: 0x22B8960
	public bool get_IgnoreCase() { }

	// RVA: 0x22B1D10 Offset: 0x22B1D10 VA: 0x22B1D10
	public DynamicMetaObject FallbackGetMember(DynamicMetaObject target) { }

	// RVA: -1 Offset: -1 Slot: 9
	public abstract DynamicMetaObject FallbackGetMember(DynamicMetaObject target, DynamicMetaObject errorSuggestion);

	// RVA: 0x22B8968 Offset: 0x22B8968 VA: 0x22B8968 Slot: 7
	public sealed override DynamicMetaObject Bind(DynamicMetaObject target, DynamicMetaObject[] args) { }

	// RVA: 0x22B8A0C Offset: 0x22B8A0C VA: 0x22B8A0C Slot: 8
	internal sealed override bool get_IsStandardBinder() { }
}

// Namespace: System.Dynamic
