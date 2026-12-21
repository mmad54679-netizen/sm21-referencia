// namespace: System.Dynamic.Utils
// kind: class
// source: dump.cs lines 259597-259749

internal static class TypeUtils // TypeDefIndex: 3734
{
	// Fields
	private static Assembly s_mscorlib; // 0x0

	// Properties
	private static Assembly MsCorLib { get; }

	// Methods

	[ExtensionAttribute] // RVA: 0xDAA324 Offset: 0xDAA324 VA: 0xDAA324
	// RVA: 0x22BAF58 Offset: 0x22BAF58 VA: 0x22BAF58
	public static Type GetNonNullableType(Type type) { }

	[ExtensionAttribute] // RVA: 0xDAA334 Offset: 0xDAA334 VA: 0xDAA334
	// RVA: 0x22BB088 Offset: 0x22BB088 VA: 0x22BB088
	public static Type GetNullableType(Type type) { }

	[ExtensionAttribute] // RVA: 0xDAA344 Offset: 0xDAA344 VA: 0xDAA344
	// RVA: 0x22BAFB8 Offset: 0x22BAFB8 VA: 0x22BAFB8
	public static bool IsNullableType(Type type) { }

	[ExtensionAttribute] // RVA: 0xDAA354 Offset: 0xDAA354 VA: 0xDAA354
	// RVA: 0x22BB1B4 Offset: 0x22BB1B4 VA: 0x22BB1B4
	public static bool IsNullableOrReferenceType(Type type) { }

	[ExtensionAttribute] // RVA: 0xDAA364 Offset: 0xDAA364 VA: 0xDAA364
	// RVA: 0x22BB1F8 Offset: 0x22BB1F8 VA: 0x22BB1F8
	public static bool IsBool(Type type) { }

	[ExtensionAttribute] // RVA: 0xDAA374 Offset: 0xDAA374 VA: 0xDAA374
	// RVA: 0x22BB28C Offset: 0x22BB28C VA: 0x22BB28C
	public static bool IsNumeric(Type type) { }

	[ExtensionAttribute] // RVA: 0xDAA384 Offset: 0xDAA384 VA: 0xDAA384
	// RVA: 0x22BB334 Offset: 0x22BB334 VA: 0x22BB334
	public static bool IsInteger(Type type) { }

	[ExtensionAttribute] // RVA: 0xDAA394 Offset: 0xDAA394 VA: 0xDAA394
	// RVA: 0x22BB3DC Offset: 0x22BB3DC VA: 0x22BB3DC
	public static bool IsArithmetic(Type type) { }

	[ExtensionAttribute] // RVA: 0xDAA3A4 Offset: 0xDAA3A4 VA: 0xDAA3A4
	// RVA: 0x22BB484 Offset: 0x22BB484 VA: 0x22BB484
	public static bool IsUnsignedInt(Type type) { }

	[ExtensionAttribute] // RVA: 0xDAA3B4 Offset: 0xDAA3B4 VA: 0xDAA3B4
	// RVA: 0x22BB530 Offset: 0x22BB530 VA: 0x22BB530
	public static bool IsIntegerOrBool(Type type) { }

	[ExtensionAttribute] // RVA: 0xDAA3C4 Offset: 0xDAA3C4 VA: 0xDAA3C4
	// RVA: 0x22BB5E0 Offset: 0x22BB5E0 VA: 0x22BB5E0
	public static bool IsNumericOrBool(Type type) { }

	// RVA: 0x22BB618 Offset: 0x22BB618 VA: 0x22BB618
	public static bool IsValidInstanceType(MemberInfo member, Type instanceType) { }

	[ExtensionAttribute] // RVA: 0xDAA3D4 Offset: 0xDAA3D4 VA: 0xDAA3D4
	// RVA: 0x22BBA5C Offset: 0x22BBA5C VA: 0x22BBA5C
	public static bool HasIdentityPrimitiveOrNullableConversionTo(Type source, Type dest) { }

	[ExtensionAttribute] // RVA: 0xDAA3E4 Offset: 0xDAA3E4 VA: 0xDAA3E4
	// RVA: 0x22BBCB0 Offset: 0x22BBCB0 VA: 0x22BBCB0
	public static bool HasReferenceConversionTo(Type source, Type dest) { }

	// RVA: 0x22BC148 Offset: 0x22BC148 VA: 0x22BC148
	private static bool IsCovariant(Type t) { }

	// RVA: 0x22BC174 Offset: 0x22BC174 VA: 0x22BC174
	private static bool IsContravariant(Type t) { }

	// RVA: 0x22BC1A0 Offset: 0x22BC1A0 VA: 0x22BC1A0
	private static bool IsInvariant(Type t) { }

	// RVA: 0x22BC1D0 Offset: 0x22BC1D0 VA: 0x22BC1D0
	private static bool IsDelegate(Type t) { }

	// RVA: 0x22BBEB8 Offset: 0x22BBEB8 VA: 0x22BBEB8
	public static bool IsLegalExplicitVariantDelegateConversion(Type source, Type dest) { }

	[ExtensionAttribute] // RVA: 0xDAA3F4 Offset: 0xDAA3F4 VA: 0xDAA3F4
	// RVA: 0x22BBC0C Offset: 0x22BBC0C VA: 0x22BBC0C
	public static bool IsConvertible(Type type) { }

	// RVA: 0x22BC264 Offset: 0x22BC264 VA: 0x22BC264
	public static bool HasReferenceEquality(Type left, Type right) { }

	// RVA: 0x22BC2FC Offset: 0x22BC2FC VA: 0x22BC2FC
	public static bool HasBuiltInEqualityOperator(Type left, Type right) { }

	[ExtensionAttribute] // RVA: 0xDAA404 Offset: 0xDAA404 VA: 0xDAA404
	// RVA: 0x22BC484 Offset: 0x22BC484 VA: 0x22BC484
	public static bool IsImplicitlyConvertibleTo(Type source, Type destination) { }

	// RVA: 0x22BC840 Offset: 0x22BC840 VA: 0x22BC840
	public static MethodInfo GetUserDefinedCoercionMethod(Type convertFrom, Type convertToType) { }

	// RVA: 0x22BC9A8 Offset: 0x22BC9A8 VA: 0x22BC9A8
	private static MethodInfo FindConversionOperator(MethodInfo[] methods, Type typeFrom, Type typeTo) { }

	// RVA: 0x22BC508 Offset: 0x22BC508 VA: 0x22BC508
	private static bool IsImplicitNumericConversion(Type source, Type destination) { }

	// RVA: 0x22BC650 Offset: 0x22BC650 VA: 0x22BC650
	private static bool IsImplicitReferenceConversion(Type source, Type destination) { }

	// RVA: 0x22BC67C Offset: 0x22BC67C VA: 0x22BC67C
	private static bool IsImplicitBoxingConversion(Type source, Type destination) { }

	// RVA: 0x22BC7E8 Offset: 0x22BC7E8 VA: 0x22BC7E8
	private static bool IsImplicitNullableConversion(Type source, Type destination) { }

	// RVA: 0x22BCB20 Offset: 0x22BCB20 VA: 0x22BCB20
	public static Type FindGenericType(Type definition, Type type) { }

	// RVA: 0x22BCF50 Offset: 0x22BCF50 VA: 0x22BCF50
	public static MethodInfo GetBooleanOperator(Type type, string name) { }

	[ExtensionAttribute] // RVA: 0xDAA414 Offset: 0xDAA414 VA: 0xDAA414
	// RVA: 0x22BD0CC Offset: 0x22BD0CC VA: 0x22BD0CC
	public static Type GetNonRefType(Type type) { }

	// RVA: 0x22B1538 Offset: 0x22B1538 VA: 0x22B1538
	public static bool AreEquivalent(Type t1, Type t2) { }

	// RVA: 0x22B2B98 Offset: 0x22B2B98 VA: 0x22B2B98
	public static bool AreReferenceAssignable(Type dest, Type src) { }

	// RVA: 0x22BA0EC Offset: 0x22BA0EC VA: 0x22BA0EC
	public static bool IsSameOrSubclass(Type type, Type subType) { }

	// RVA: 0x22BD11C Offset: 0x22BD11C VA: 0x22BD11C
	public static void ValidateType(Type type, string paramName) { }

	// RVA: 0x22B9E5C Offset: 0x22B9E5C VA: 0x22B9E5C
	public static void ValidateType(Type type, string paramName, bool allowByRef, bool allowPointer) { }

	// RVA: 0x22BD128 Offset: 0x22BD128 VA: 0x22BD128
	public static bool ValidateType(Type type, string paramName, int index) { }

	// RVA: 0x22BD39C Offset: 0x22BD39C VA: 0x22BD39C
	private static Assembly get_MsCorLib() { }

	[ExtensionAttribute] // RVA: 0xDAA424 Offset: 0xDAA424 VA: 0xDAA424
	// RVA: 0x22BAE00 Offset: 0x22BAE00 VA: 0x22BAE00
	public static bool CanCache(Type t) { }

	[ExtensionAttribute] // RVA: 0xDAA434 Offset: 0xDAA434 VA: 0xDAA434
	// RVA: 0x22BD44C Offset: 0x22BD44C VA: 0x22BD44C
	public static MethodInfo GetInvokeMethod(Type delegateType) { }
}

// Namespace: System.Collections.Generic
