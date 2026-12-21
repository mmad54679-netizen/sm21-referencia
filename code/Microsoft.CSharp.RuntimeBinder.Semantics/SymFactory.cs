// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 371744-371797

internal sealed class SymFactory // TypeDefIndex: 6606
{
	// Fields
	private readonly SYMTBL _symbolTable; // 0x10

	// Methods

	// RVA: 0x1C6751C Offset: 0x1C6751C VA: 0x1C6751C
	public void .ctor(SYMTBL symtable) { }

	// RVA: 0x1C67548 Offset: 0x1C67548 VA: 0x1C67548
	private Symbol NewBasicSymbol(SYMKIND kind, Name name, ParentSymbol parent) { }

	// RVA: 0x1C67794 Offset: 0x1C67794 VA: 0x1C67794
	public NamespaceSymbol CreateNamespace(Name name, NamespaceSymbol parent) { }

	// RVA: 0x1C67824 Offset: 0x1C67824 VA: 0x1C67824
	public AssemblyQualifiedNamespaceSymbol CreateNamespaceAid(Name name, ParentSymbol parent) { }

	// RVA: 0x1C678A4 Offset: 0x1C678A4 VA: 0x1C678A4
	public AggregateSymbol CreateAggregate(Name name, NamespaceOrAggregateSymbol parent, TypeManager typeManager) { }

	// RVA: 0x1C679A8 Offset: 0x1C679A8 VA: 0x1C679A8
	public AggregateDeclaration CreateAggregateDecl(AggregateSymbol agg, AggregateDeclaration declOuter) { }

	// RVA: 0x1C67A78 Offset: 0x1C67A78 VA: 0x1C67A78
	public FieldSymbol CreateMemberVar(Name name, ParentSymbol parent) { }

	// RVA: 0x1C67B1C Offset: 0x1C67B1C VA: 0x1C67B1C
	public LocalVariableSymbol CreateLocalVar(Name name, ParentSymbol parent, CType type) { }

	// RVA: 0x1C67BB8 Offset: 0x1C67BB8 VA: 0x1C67BB8
	public MethodSymbol CreateMethod(Name name, ParentSymbol parent) { }

	// RVA: 0x1C67C38 Offset: 0x1C67C38 VA: 0x1C67C38
	public PropertySymbol CreateProperty(Name name, ParentSymbol parent) { }

	// RVA: 0x1C67CDC Offset: 0x1C67CDC VA: 0x1C67CDC
	public EventSymbol CreateEvent(Name name, ParentSymbol parent) { }

	// RVA: 0x1C67D5C Offset: 0x1C67D5C VA: 0x1C67D5C
	public TypeParameterSymbol CreateMethodTypeParameter(Name pName, MethodSymbol pParent, int index, int indexTotal) { }

	// RVA: 0x1C67E04 Offset: 0x1C67E04 VA: 0x1C67E04
	public TypeParameterSymbol CreateClassTypeParameter(Name pName, AggregateSymbol pParent, int index, int indexTotal) { }

	// RVA: 0x1C67EAC Offset: 0x1C67EAC VA: 0x1C67EAC
	public Scope CreateScope(Scope parent) { }

	// RVA: 0x1C67F44 Offset: 0x1C67F44 VA: 0x1C67F44
	public IndexerSymbol CreateIndexer(Name name, ParentSymbol parent, Name realName) { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
