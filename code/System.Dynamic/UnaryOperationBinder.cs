// namespace: System.Dynamic
// kind: class
// source: dump.cs lines 258928-258954

public abstract class UnaryOperationBinder : DynamicMetaObjectBinder // TypeDefIndex: 3722
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDA6C9C Offset: 0xDA6C9C VA: 0xDA6C9C
	private readonly ExpressionType <Operation>k__BackingField; // 0x18

	// Properties
	public ExpressionType Operation { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDAA130 Offset: 0xDAA130 VA: 0xDAA130
	// RVA: 0x22B9128 Offset: 0x22B9128 VA: 0x22B9128
	public ExpressionType get_Operation() { }

	// RVA: 0x22B2090 Offset: 0x22B2090 VA: 0x22B2090
	public DynamicMetaObject FallbackUnaryOperation(DynamicMetaObject target) { }

	// RVA: -1 Offset: -1 Slot: 9
	public abstract DynamicMetaObject FallbackUnaryOperation(DynamicMetaObject target, DynamicMetaObject errorSuggestion);

	// RVA: 0x22B9130 Offset: 0x22B9130 VA: 0x22B9130 Slot: 7
	public sealed override DynamicMetaObject Bind(DynamicMetaObject target, DynamicMetaObject[] args) { }
}

// Namespace: System.Dynamic.Utils
[DefaultMemberAttribute] // RVA: 0xDA646C Offset: 0xDA646C VA: 0xDA646C
