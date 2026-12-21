// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 246249-246316

public class Expression<TDelegate> : LambdaExpression // TypeDefIndex: 3226
{
	// Properties
	internal sealed override Type TypeCore { get; }
	internal override Type PublicType { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(Expression body) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EB164 Offset: 0x22EB164 VA: 0x22EB164
	|-Expression<object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 12
	internal sealed override Type get_TypeCore() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EB17C Offset: 0x22EB17C VA: 0x22EB17C
	|-Expression<object>.get_TypeCore
	*/

	// RVA: -1 Offset: -1 Slot: 13
	internal override Type get_PublicType() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EB1F0 Offset: 0x22EB1F0 VA: 0x22EB1F0
	|-Expression<object>.get_PublicType
	*/

	// RVA: -1 Offset: -1
	public TDelegate Compile() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EB264 Offset: 0x22EB264 VA: 0x22EB264
	|-Expression<Func<MemberInfo, MemberInfo, bool>>.Compile
	|-Expression<object>.Compile
	*/

	// RVA: -1 Offset: -1
	public TDelegate Compile(bool preferInterpretation) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EB28C Offset: 0x22EB28C VA: 0x22EB28C
	|-Expression<object>.Compile
	*/

	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDA92F8 Offset: 0xDA92F8 VA: 0xDA92F8
	// RVA: -1 Offset: -1 Slot: 18
	internal virtual Expression<TDelegate> Rewrite(Expression body, ParameterExpression[] parameters) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EB35C Offset: 0x22EB35C VA: 0x22EB35C
	|-Expression<object>.Rewrite
	*/

	// RVA: -1 Offset: -1 Slot: 9
	protected internal override Expression Accept(ExpressionVisitor visitor) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EB3A4 Offset: 0x22EB3A4 VA: 0x22EB3A4
	|-Expression<object>.Accept
	*/
}

// Namespace: System.Linq.Expressions
