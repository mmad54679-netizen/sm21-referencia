// namespace: System.Dynamic
// kind: class
// source: dump.cs lines 258803-258851

public abstract class InvokeMemberBinder : DynamicMetaObjectBinder // TypeDefIndex: 3719
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDA6C3C Offset: 0xDA6C3C VA: 0xDA6C3C
	private readonly string <Name>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xDA6C4C Offset: 0xDA6C4C VA: 0xDA6C4C
	private readonly bool <IgnoreCase>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xDA6C5C Offset: 0xDA6C5C VA: 0xDA6C5C
	private readonly CallInfo <CallInfo>k__BackingField; // 0x28

	// Properties
	public sealed override Type ReturnType { get; }
	public string Name { get; }
	public bool IgnoreCase { get; }
	internal sealed override bool IsStandardBinder { get; }

	// Methods

	// RVA: 0x22B8B98 Offset: 0x22B8B98 VA: 0x22B8B98
	protected void .ctor(string name, bool ignoreCase, CallInfo callInfo) { }

	// RVA: 0x22B8C34 Offset: 0x22B8C34 VA: 0x22B8C34 Slot: 6
	public sealed override Type get_ReturnType() { }

	[CompilerGeneratedAttribute] // RVA: 0xDAA0F0 Offset: 0xDAA0F0 VA: 0xDAA0F0
	// RVA: 0x22B8CA4 Offset: 0x22B8CA4 VA: 0x22B8CA4
	public string get_Name() { }

	[CompilerGeneratedAttribute] // RVA: 0xDAA100 Offset: 0xDAA100 VA: 0xDAA100
	// RVA: 0x22B8CAC Offset: 0x22B8CAC VA: 0x22B8CAC
	public bool get_IgnoreCase() { }

	// RVA: 0x22B8CB4 Offset: 0x22B8CB4 VA: 0x22B8CB4 Slot: 7
	public sealed override DynamicMetaObject Bind(DynamicMetaObject target, DynamicMetaObject[] args) { }

	// RVA: 0x22B8D54 Offset: 0x22B8D54 VA: 0x22B8D54 Slot: 8
	internal sealed override bool get_IsStandardBinder() { }

	// RVA: 0x22B1F70 Offset: 0x22B1F70 VA: 0x22B1F70
	public DynamicMetaObject FallbackInvokeMember(DynamicMetaObject target, DynamicMetaObject[] args) { }

	// RVA: -1 Offset: -1 Slot: 9
	public abstract DynamicMetaObject FallbackInvokeMember(DynamicMetaObject target, DynamicMetaObject[] args, DynamicMetaObject errorSuggestion);

	// RVA: -1 Offset: -1 Slot: 10
	public abstract DynamicMetaObject FallbackInvoke(DynamicMetaObject target, DynamicMetaObject[] args, DynamicMetaObject errorSuggestion);
}

// Namespace: System.Dynamic
