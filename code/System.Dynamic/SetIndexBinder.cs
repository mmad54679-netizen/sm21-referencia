// namespace: System.Dynamic
// kind: class
// source: dump.cs lines 258852-258883

public abstract class SetIndexBinder : DynamicMetaObjectBinder // TypeDefIndex: 3720
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDA6C6C Offset: 0xDA6C6C VA: 0xDA6C6C
	private readonly CallInfo <CallInfo>k__BackingField; // 0x18

	// Properties
	public sealed override Type ReturnType { get; }
	internal sealed override bool IsStandardBinder { get; }

	// Methods

	// RVA: 0x22B8D5C Offset: 0x22B8D5C VA: 0x22B8D5C
	protected void .ctor(CallInfo callInfo) { }

	// RVA: 0x22B8DC8 Offset: 0x22B8DC8 VA: 0x22B8DC8 Slot: 6
	public sealed override Type get_ReturnType() { }

	// RVA: 0x22B8E38 Offset: 0x22B8E38 VA: 0x22B8E38 Slot: 7
	public sealed override DynamicMetaObject Bind(DynamicMetaObject target, DynamicMetaObject[] args) { }

	// RVA: 0x22B8F50 Offset: 0x22B8F50 VA: 0x22B8F50 Slot: 8
	internal sealed override bool get_IsStandardBinder() { }

	// RVA: 0x22B1EDC Offset: 0x22B1EDC VA: 0x22B1EDC
	public DynamicMetaObject FallbackSetIndex(DynamicMetaObject target, DynamicMetaObject[] indexes, DynamicMetaObject value) { }

	// RVA: -1 Offset: -1 Slot: 9
	public abstract DynamicMetaObject FallbackSetIndex(DynamicMetaObject target, DynamicMetaObject[] indexes, DynamicMetaObject value, DynamicMetaObject errorSuggestion);
}

// Namespace: System.Dynamic
