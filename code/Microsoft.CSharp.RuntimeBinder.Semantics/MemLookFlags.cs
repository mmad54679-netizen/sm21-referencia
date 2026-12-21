// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: enum
// source: dump.cs lines 370332-370347

internal enum MemLookFlags // TypeDefIndex: 6572
{
	// Fields
	public uint value__; // 0x0
	public const MemLookFlags None = 0;
	public const MemLookFlags Ctor = 2;
	public const MemLookFlags NewObj = 16;
	public const MemLookFlags Operator = 8;
	public const MemLookFlags Indexer = 4;
	public const MemLookFlags UserCallable = 256;
	public const MemLookFlags BaseCall = 64;
	public const MemLookFlags MustBeInvocable = 536870912;
	public const MemLookFlags All = 536871262;
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
