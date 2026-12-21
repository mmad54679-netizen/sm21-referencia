// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 372621-372656

internal sealed class ExprCast : Expr // TypeDefIndex: 6627
{
	// Fields
	private ExprClass _destinationType; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xE113E4 Offset: 0xE113E4 VA: 0xE113E4
	private Expr <Argument>k__BackingField; // 0x50

	// Properties
	public Expr Argument { get; set; }
	public ExprClass DestinationType { get; set; }
	public bool IsBoxingCast { get; }

	// Methods

	// RVA: 0x1CC9020 Offset: 0x1CC9020 VA: 0x1CC9020
	public void .ctor(EXPRFLAG flags, ExprClass destinationType, Expr argument) { }

	[CompilerGeneratedAttribute] // RVA: 0xE11EA8 Offset: 0xE11EA8 VA: 0xE11EA8
	// RVA: 0x1CC9094 Offset: 0x1CC9094 VA: 0x1CC9094
	public Expr get_Argument() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11EB8 Offset: 0xE11EB8 VA: 0xE11EB8
	// RVA: 0x1CC909C Offset: 0x1CC909C VA: 0x1CC909C
	public void set_Argument(Expr value) { }

	// RVA: 0x1CC90A4 Offset: 0x1CC90A4 VA: 0x1CC90A4
	public ExprClass get_DestinationType() { }

	// RVA: 0x1CC9074 Offset: 0x1CC9074 VA: 0x1CC9074
	public void set_DestinationType(ExprClass value) { }

	// RVA: 0x1CC90AC Offset: 0x1CC90AC VA: 0x1CC90AC
	public bool get_IsBoxingCast() { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
