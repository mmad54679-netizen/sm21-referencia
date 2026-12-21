// namespace: Microsoft.CSharp.RuntimeBinder
// kind: interface
// source: dump.cs lines 367444-367467

internal interface ICSharpInvokeOrInvokeMemberBinder : ICSharpBinder // TypeDefIndex: 6502
{
	// Properties
	public abstract bool StaticCall { get; }
	public abstract bool ResultDiscarded { get; }
	public abstract CSharpCallFlags Flags { get; }
	public abstract Type[] TypeArguments { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract bool get_StaticCall();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract bool get_ResultDiscarded();

	// RVA: -1 Offset: -1 Slot: 2
	public abstract CSharpCallFlags get_Flags();

	// RVA: -1 Offset: -1 Slot: 3
	public abstract Type[] get_TypeArguments();
}

// Namespace: Microsoft.CSharp.RuntimeBinder
