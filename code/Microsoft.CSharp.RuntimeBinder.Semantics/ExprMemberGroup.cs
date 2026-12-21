// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 373115-373184

internal sealed class ExprMemberGroup : ExprWithType // TypeDefIndex: 6643
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE11584 Offset: 0xE11584 VA: 0xE11584
	private readonly Name <Name>k__BackingField; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xE11594 Offset: 0xE11594 VA: 0xE11594
	private readonly TypeArray <TypeArgs>k__BackingField; // 0x50
	[CompilerGeneratedAttribute] // RVA: 0xE115A4 Offset: 0xE115A4 VA: 0xE115A4
	private readonly SYMKIND <SymKind>k__BackingField; // 0x58
	[CompilerGeneratedAttribute] // RVA: 0xE115B4 Offset: 0xE115B4 VA: 0xE115B4
	private Expr <OptionalObject>k__BackingField; // 0x60
	[CompilerGeneratedAttribute] // RVA: 0xE115C4 Offset: 0xE115C4 VA: 0xE115C4
	private Expr <OptionalLHS>k__BackingField; // 0x68
	[CompilerGeneratedAttribute] // RVA: 0xE115D4 Offset: 0xE115D4 VA: 0xE115D4
	private readonly CMemberLookupResults <MemberLookupResults>k__BackingField; // 0x70
	[CompilerGeneratedAttribute] // RVA: 0xE115E4 Offset: 0xE115E4 VA: 0xE115E4
	private readonly CType <ParentType>k__BackingField; // 0x78

	// Properties
	public Name Name { get; }
	public TypeArray TypeArgs { get; }
	public SYMKIND SymKind { get; }
	public Expr OptionalObject { get; set; }
	public Expr OptionalLHS { set; }
	public CMemberLookupResults MemberLookupResults { get; }
	public CType ParentType { get; }
	public bool IsDelegate { get; }

	// Methods

	// RVA: 0x1CC9770 Offset: 0x1CC9770 VA: 0x1CC9770
	public void .ctor(CType type, EXPRFLAG flags, Name name, TypeArray typeArgs, SYMKIND symKind, CType parentType, MethodOrPropertySymbol pMPS, Expr optionalObject, CMemberLookupResults memberLookupResults) { }

	[CompilerGeneratedAttribute] // RVA: 0xE12158 Offset: 0xE12158 VA: 0xE12158
	// RVA: 0x1CCB02C Offset: 0x1CCB02C VA: 0x1CCB02C
	public Name get_Name() { }

	[CompilerGeneratedAttribute] // RVA: 0xE12168 Offset: 0xE12168 VA: 0xE12168
	// RVA: 0x1CCB034 Offset: 0x1CCB034 VA: 0x1CCB034
	public TypeArray get_TypeArgs() { }

	[CompilerGeneratedAttribute] // RVA: 0xE12178 Offset: 0xE12178 VA: 0xE12178
	// RVA: 0x1CCB03C Offset: 0x1CCB03C VA: 0x1CCB03C
	public SYMKIND get_SymKind() { }

	[CompilerGeneratedAttribute] // RVA: 0xE12188 Offset: 0xE12188 VA: 0xE12188
	// RVA: 0x1CCB044 Offset: 0x1CCB044 VA: 0x1CCB044 Slot: 4
	public Expr get_OptionalObject() { }

	[CompilerGeneratedAttribute] // RVA: 0xE12198 Offset: 0xE12198 VA: 0xE12198
	// RVA: 0x1CCB04C Offset: 0x1CCB04C VA: 0x1CCB04C Slot: 5
	public void set_OptionalObject(Expr value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE121A8 Offset: 0xE121A8 VA: 0xE121A8
	// RVA: 0x1CCB054 Offset: 0x1CCB054 VA: 0x1CCB054
	public void set_OptionalLHS(Expr value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE121B8 Offset: 0xE121B8 VA: 0xE121B8
	// RVA: 0x1CCB05C Offset: 0x1CCB05C VA: 0x1CCB05C
	public CMemberLookupResults get_MemberLookupResults() { }

	[CompilerGeneratedAttribute] // RVA: 0xE121C8 Offset: 0xE121C8 VA: 0xE121C8
	// RVA: 0x1CCB064 Offset: 0x1CCB064 VA: 0x1CCB064
	public CType get_ParentType() { }

	// RVA: 0x1CCB06C Offset: 0x1CCB06C VA: 0x1CCB06C
	public bool get_IsDelegate() { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
