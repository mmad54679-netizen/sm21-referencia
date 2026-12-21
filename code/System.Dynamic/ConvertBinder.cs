// namespace: System.Dynamic
// kind: class
// source: dump.cs lines 257962-258005

public abstract class ConvertBinder : DynamicMetaObjectBinder // TypeDefIndex: 3699
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDA6B9C Offset: 0xDA6B9C VA: 0xDA6B9C
	private readonly Type <Type>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xDA6BAC Offset: 0xDA6BAC VA: 0xDA6BAC
	private readonly bool <Explicit>k__BackingField; // 0x20

	// Properties
	public Type Type { get; }
	public bool Explicit { get; }
	internal sealed override bool IsStandardBinder { get; }
	public sealed override Type ReturnType { get; }

	// Methods

	// RVA: 0x22B191C Offset: 0x22B191C VA: 0x22B191C
	protected void .ctor(Type type, bool explicit) { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9D80 Offset: 0xDA9D80 VA: 0xDA9D80
	// RVA: 0x22B19FC Offset: 0x22B19FC VA: 0x22B19FC
	public Type get_Type() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9D90 Offset: 0xDA9D90 VA: 0xDA9D90
	// RVA: 0x22B1A04 Offset: 0x22B1A04 VA: 0x22B1A04
	public bool get_Explicit() { }

	// RVA: 0x22B1A0C Offset: 0x22B1A0C VA: 0x22B1A0C
	public DynamicMetaObject FallbackConvert(DynamicMetaObject target) { }

	// RVA: -1 Offset: -1 Slot: 9
	public abstract DynamicMetaObject FallbackConvert(DynamicMetaObject target, DynamicMetaObject errorSuggestion);

	// RVA: 0x22B1A1C Offset: 0x22B1A1C VA: 0x22B1A1C Slot: 7
	public sealed override DynamicMetaObject Bind(DynamicMetaObject target, DynamicMetaObject[] args) { }

	// RVA: 0x22B1AC0 Offset: 0x22B1AC0 VA: 0x22B1AC0 Slot: 8
	internal sealed override bool get_IsStandardBinder() { }

	// RVA: 0x22B1AC8 Offset: 0x22B1AC8 VA: 0x22B1AC8 Slot: 6
	public sealed override Type get_ReturnType() { }
}

// Namespace: System.Dynamic
