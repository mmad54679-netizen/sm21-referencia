// namespace: System.Dynamic
// kind: class
// source: dump.cs lines 258771-258802

public abstract class InvokeBinder : DynamicMetaObjectBinder // TypeDefIndex: 3718
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDA6C2C Offset: 0xDA6C2C VA: 0xDA6C2C
	private readonly CallInfo <CallInfo>k__BackingField; // 0x18

	// Properties
	public sealed override Type ReturnType { get; }
	internal sealed override bool IsStandardBinder { get; }

	// Methods

	// RVA: 0x22B8A14 Offset: 0x22B8A14 VA: 0x22B8A14
	protected void .ctor(CallInfo callInfo) { }

	// RVA: 0x22B8A80 Offset: 0x22B8A80 VA: 0x22B8A80 Slot: 6
	public sealed override Type get_ReturnType() { }

	// RVA: 0x22B2004 Offset: 0x22B2004 VA: 0x22B2004
	public DynamicMetaObject FallbackInvoke(DynamicMetaObject target, DynamicMetaObject[] args) { }

	// RVA: -1 Offset: -1 Slot: 9
	public abstract DynamicMetaObject FallbackInvoke(DynamicMetaObject target, DynamicMetaObject[] args, DynamicMetaObject errorSuggestion);

	// RVA: 0x22B8AF0 Offset: 0x22B8AF0 VA: 0x22B8AF0 Slot: 7
	public sealed override DynamicMetaObject Bind(DynamicMetaObject target, DynamicMetaObject[] args) { }

	// RVA: 0x22B8B90 Offset: 0x22B8B90 VA: 0x22B8B90 Slot: 8
	internal sealed override bool get_IsStandardBinder() { }
}

// Namespace: System.Dynamic
