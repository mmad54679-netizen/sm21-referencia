// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 246168-246248

public abstract class LambdaExpression : Expression, IParameterProvider // TypeDefIndex: 3225
{
	// Fields
	private readonly Expression _body; // 0x10

	// Properties
	public sealed override Type Type { get; }
	internal abstract Type TypeCore { get; }
	internal abstract Type PublicType { get; }
	public sealed override ExpressionType NodeType { get; }
	public string Name { get; }
	internal virtual string NameCore { get; }
	public Expression Body { get; }
	public Type ReturnType { get; }
	public bool TailCall { get; }
	internal virtual bool TailCallCore { get; }
	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDAA614 Offset: 0xDAA614 VA: 0xDAA614
	private int System.Linq.Expressions.IParameterProvider.ParameterCount { get; }
	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDAA624 Offset: 0xDAA624 VA: 0xDAA624
	internal virtual int ParameterCount { get; }

	// Methods

	// RVA: 0x210DE30 Offset: 0x210DE30 VA: 0x210DE30
	internal void .ctor(Expression body) { }

	// RVA: 0x210DEAC Offset: 0x210DEAC VA: 0x210DEAC Slot: 5
	public sealed override Type get_Type() { }

	// RVA: -1 Offset: -1 Slot: 12
	internal abstract Type get_TypeCore();

	// RVA: -1 Offset: -1 Slot: 13
	internal abstract Type get_PublicType();

	// RVA: 0x210DEB8 Offset: 0x210DEB8 VA: 0x210DEB8 Slot: 4
	public sealed override ExpressionType get_NodeType() { }

	// RVA: 0x210DEC0 Offset: 0x210DEC0 VA: 0x210DEC0
	public string get_Name() { }

	// RVA: 0x210DED0 Offset: 0x210DED0 VA: 0x210DED0 Slot: 14
	internal virtual string get_NameCore() { }

	// RVA: 0x210DED8 Offset: 0x210DED8 VA: 0x210DED8
	public Expression get_Body() { }

	// RVA: 0x210DEE0 Offset: 0x210DEE0 VA: 0x210DEE0
	public Type get_ReturnType() { }

	// RVA: 0x210DF18 Offset: 0x210DF18 VA: 0x210DF18
	public bool get_TailCall() { }

	// RVA: 0x210DF28 Offset: 0x210DF28 VA: 0x210DF28 Slot: 15
	internal virtual bool get_TailCallCore() { }

	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDA92D8 Offset: 0xDA92D8 VA: 0xDA92D8
	// RVA: 0x210DF30 Offset: 0x210DF30 VA: 0x210DF30 Slot: 10
	private ParameterExpression System.Linq.Expressions.IParameterProvider.GetParameter(int index) { }

	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDA92E8 Offset: 0xDA92E8 VA: 0xDA92E8
	// RVA: 0x210DF40 Offset: 0x210DF40 VA: 0x210DF40 Slot: 16
	internal virtual ParameterExpression GetParameter(int index) { }

	// RVA: 0x210DF88 Offset: 0x210DF88 VA: 0x210DF88 Slot: 11
	private int System.Linq.Expressions.IParameterProvider.get_ParameterCount() { }

	// RVA: 0x210DF98 Offset: 0x210DF98 VA: 0x210DF98 Slot: 17
	internal virtual int get_ParameterCount() { }

	// RVA: 0x210DFE0 Offset: 0x210DFE0 VA: 0x210DFE0
	public Delegate Compile() { }

	// RVA: 0x210DFE8 Offset: 0x210DFE8 VA: 0x210DFE8
	public Delegate Compile(bool preferInterpretation) { }

	// RVA: 0x210E064 Offset: 0x210E064 VA: 0x210E064
	public Delegate Compile(DebugInfoGenerator debugInfoGenerator) { }
}

// Namespace: System.Linq.Expressions
