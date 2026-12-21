// namespace: System.Dynamic
// kind: class
// source: dump.cs lines 258686-258717

public abstract class GetIndexBinder : DynamicMetaObjectBinder // TypeDefIndex: 3715
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDA6BFC Offset: 0xDA6BFC VA: 0xDA6BFC
	private readonly CallInfo <CallInfo>k__BackingField; // 0x18

	// Properties
	public sealed override Type ReturnType { get; }
	internal sealed override bool IsStandardBinder { get; }

	// Methods

	// RVA: 0x22B86EC Offset: 0x22B86EC VA: 0x22B86EC
	protected void .ctor(CallInfo callInfo) { }

	// RVA: 0x22B8758 Offset: 0x22B8758 VA: 0x22B8758 Slot: 6
	public sealed override Type get_ReturnType() { }

	// RVA: 0x22B87C8 Offset: 0x22B87C8 VA: 0x22B87C8 Slot: 7
	public sealed override DynamicMetaObject Bind(DynamicMetaObject target, DynamicMetaObject[] args) { }

	// RVA: 0x22B8868 Offset: 0x22B8868 VA: 0x22B8868 Slot: 8
	internal sealed override bool get_IsStandardBinder() { }

	// RVA: 0x22B1E38 Offset: 0x22B1E38 VA: 0x22B1E38
	public DynamicMetaObject FallbackGetIndex(DynamicMetaObject target, DynamicMetaObject[] indexes) { }

	// RVA: -1 Offset: -1 Slot: 9
	public abstract DynamicMetaObject FallbackGetIndex(DynamicMetaObject target, DynamicMetaObject[] indexes, DynamicMetaObject errorSuggestion);
}

// Namespace: System.Dynamic
