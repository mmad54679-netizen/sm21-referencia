// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 247390-247430

public class ParameterExpression : Expression // TypeDefIndex: 3263
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDA698C Offset: 0xDA698C VA: 0xDA698C
	private readonly string <Name>k__BackingField; // 0x10

	// Properties
	public override Type Type { get; }
	public sealed override ExpressionType NodeType { get; }
	public string Name { get; }
	public bool IsByRef { get; }

	// Methods

	// RVA: 0x21102BC Offset: 0x21102BC VA: 0x21102BC
	internal void .ctor(string name) { }

	// RVA: 0x2110338 Offset: 0x2110338 VA: 0x2110338
	internal static ParameterExpression Make(Type type, string name, bool isByRef) { }

	// RVA: 0x2110830 Offset: 0x2110830 VA: 0x2110830 Slot: 5
	public override Type get_Type() { }

	// RVA: 0x21108A0 Offset: 0x21108A0 VA: 0x21108A0 Slot: 4
	public sealed override ExpressionType get_NodeType() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9478 Offset: 0xDA9478 VA: 0xDA9478
	// RVA: 0x21108A8 Offset: 0x21108A8 VA: 0x21108A8
	public string get_Name() { }

	// RVA: 0x21108B0 Offset: 0x21108B0 VA: 0x21108B0
	public bool get_IsByRef() { }

	// RVA: 0x21108BC Offset: 0x21108BC VA: 0x21108BC Slot: 10
	internal virtual bool GetIsByRef() { }

	// RVA: 0x21108C4 Offset: 0x21108C4 VA: 0x21108C4 Slot: 9
	protected internal override Expression Accept(ExpressionVisitor visitor) { }
}

// Namespace: System.Linq.Expressions
