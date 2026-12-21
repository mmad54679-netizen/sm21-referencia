// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 331038-331108

internal static class ADP // TypeDefIndex: 5467
{
	// Fields
	private static readonly Type s_stackOverflowType; // 0x0
	private static readonly Type s_outOfMemoryType; // 0x8
	private static readonly Type s_threadAbortType; // 0x10
	private static readonly Type s_nullReferenceType; // 0x18
	private static readonly Type s_accessViolationType; // 0x20
	private static readonly Type s_securityType; // 0x28
	internal static readonly bool IsWindowsNT; // 0x30
	internal static readonly bool IsPlatformNT5; // 0x31
	internal static readonly string StrEmpty; // 0x38
	internal static readonly string[] AzureSqlServerEndpoints; // 0x40
	internal static readonly IntPtr PtrZero; // 0x48
	internal static readonly int PtrSize; // 0x50

	// Methods

	// RVA: 0x202A440 Offset: 0x202A440 VA: 0x202A440
	private static void TraceException(string trace, Exception e) { }

	// RVA: 0x202A4E8 Offset: 0x202A4E8 VA: 0x202A4E8
	internal static void TraceExceptionAsReturnValue(Exception e) { }

	// RVA: 0x202A558 Offset: 0x202A558 VA: 0x202A558
	internal static void TraceExceptionWithoutRethrow(Exception e) { }

	// RVA: 0x202A5C8 Offset: 0x202A5C8 VA: 0x202A5C8
	internal static ArgumentException Argument(string error) { }

	// RVA: 0x202A654 Offset: 0x202A654 VA: 0x202A654
	internal static ArgumentOutOfRangeException ArgumentOutOfRange(string parameterName) { }

	// RVA: 0x202A6E0 Offset: 0x202A6E0 VA: 0x202A6E0
	internal static ArgumentOutOfRangeException ArgumentOutOfRange(string message, string parameterName) { }

	// RVA: 0x202A77C Offset: 0x202A77C VA: 0x202A77C
	internal static InvalidOperationException InvalidOperation(string error) { }

	// RVA: 0x202A808 Offset: 0x202A808 VA: 0x202A808
	internal static NotSupportedException NotSupported(string error) { }

	// RVA: 0x202A894 Offset: 0x202A894 VA: 0x202A894
	internal static bool IsCatchableExceptionType(Exception e) { }

	// RVA: 0x202AAF4 Offset: 0x202AAF4 VA: 0x202AAF4
	internal static bool IsCatchableOrSecurityExceptionType(Exception e) { }

	// RVA: 0x202AD14 Offset: 0x202AD14 VA: 0x202AD14
	internal static ArgumentOutOfRangeException InvalidEnumerationValue(Type type, int value) { }

	// RVA: 0x202AE1C Offset: 0x202AE1C VA: 0x202AE1C
	internal static Exception InvalidSeekOrigin(string parameterName) { }

	// RVA: 0x202AE8C Offset: 0x202AE8C VA: 0x202AE8C
	internal static ArgumentOutOfRangeException InvalidAcceptRejectRule(AcceptRejectRule value) { }

	// RVA: 0x202AF34 Offset: 0x202AF34 VA: 0x202AF34
	internal static ArgumentOutOfRangeException InvalidMissingSchemaAction(MissingSchemaAction value) { }

	// RVA: 0x202AFDC Offset: 0x202AFDC VA: 0x202AFDC
	internal static ArgumentOutOfRangeException InvalidRule(Rule value) { }

	// RVA: 0x202B084 Offset: 0x202B084 VA: 0x202B084
	internal static Exception WrongType(Type got, Type expected) { }

	// RVA: 0x202B148 Offset: 0x202B148 VA: 0x202B148
	private static void .cctor() { }
}

// Namespace: System.Data.Common
