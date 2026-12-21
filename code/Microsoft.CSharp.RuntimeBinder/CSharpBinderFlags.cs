// namespace: Microsoft.CSharp.RuntimeBinder
// kind: enum
// source: dump.cs lines 366805-366822

public enum CSharpBinderFlags // TypeDefIndex: 6486
{
	// Fields
	public int value__; // 0x0
	public const CSharpBinderFlags None = 0;
	public const CSharpBinderFlags CheckedContext = 1;
	public const CSharpBinderFlags InvokeSimpleName = 2;
	public const CSharpBinderFlags InvokeSpecialName = 4;
	public const CSharpBinderFlags BinaryOperationLogical = 8;
	public const CSharpBinderFlags ConvertExplicit = 16;
	public const CSharpBinderFlags ConvertArrayIndex = 32;
	public const CSharpBinderFlags ResultIndexed = 64;
	public const CSharpBinderFlags ValueFromCompoundAssignment = 128;
	public const CSharpBinderFlags ResultDiscarded = 256;
}

// Namespace: Microsoft.CSharp.RuntimeBinder
[FlagsAttribute] // RVA: 0xE10DAC Offset: 0xE10DAC VA: 0xE10DAC
