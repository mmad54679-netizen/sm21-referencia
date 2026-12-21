// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 373956-373976

internal static class TypeBind // TypeDefIndex: 6659
{
	// Methods

	// RVA: 0x1C69E04 Offset: 0x1C69E04 VA: 0x1C69E04
	public static bool CheckConstraints(CSemanticChecker checker, ErrorHandling errHandling, CType type, CheckConstraintsFlags flags) { }

	// RVA: 0x1C6A19C Offset: 0x1C6A19C VA: 0x1C6A19C
	public static void CheckMethConstraints(CSemanticChecker checker, ErrorHandling errCtx, MethWithInst mwi) { }

	// RVA: 0x1C6A070 Offset: 0x1C6A070 VA: 0x1C6A070
	private static bool CheckConstraintsCore(CSemanticChecker checker, ErrorHandling errHandling, Symbol symErr, TypeArray typeVars, TypeArray typeArgs, TypeArray typeArgsCls, TypeArray typeArgsMeth, CheckConstraintsFlags flags) { }

	// RVA: 0x1C6A238 Offset: 0x1C6A238 VA: 0x1C6A238
	private static bool CheckSingleConstraint(CSemanticChecker checker, ErrorHandling errHandling, Symbol symErr, TypeParameterType var, CType arg, TypeArray typeArgsCls, TypeArray typeArgsMeth, CheckConstraintsFlags flags) { }

	// RVA: 0x1C6A9D0 Offset: 0x1C6A9D0 VA: 0x1C6A9D0
	private static bool SatisfiesBound(CSemanticChecker checker, CType arg, CType typeBnd) { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
