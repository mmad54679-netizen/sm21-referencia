// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: enum
// source: dump.cs lines 370798-370813

internal enum NullableCallLiftKind // TypeDefIndex: 6581
{
	// Fields
	public int value__; // 0x0
	public const NullableCallLiftKind NotLifted = 0;
	public const NullableCallLiftKind Operator = 1;
	public const NullableCallLiftKind EqualityOperator = 2;
	public const NullableCallLiftKind InequalityOperator = 3;
	public const NullableCallLiftKind UserDefinedConversion = 4;
	public const NullableCallLiftKind NullableConversion = 5;
	public const NullableCallLiftKind NullableConversionConstructor = 6;
	public const NullableCallLiftKind NullableIntermediateConversion = 7;
	public const NullableCallLiftKind NotLiftedIntermediateConversion = 8;
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
