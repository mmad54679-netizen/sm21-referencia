// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 251693-251799

internal sealed class InterpretedFrame // TypeDefIndex: 3434
{
	// Fields
	[ThreadStaticAttribute] // RVA: 0xDA6AFC Offset: 0xDA6AFC VA: 0xDA6AFC
	private static InterpretedFrame s_currentFrame; // 0x80000000
	internal readonly Interpreter Interpreter; // 0x10
	internal InterpretedFrame _parent; // 0x18
	private readonly int[] _continuations; // 0x20
	private int _continuationIndex; // 0x28
	private int _pendingContinuation; // 0x2C
	private object _pendingValue; // 0x30
	public readonly object[] Data; // 0x38
	public readonly IStrongBox[] Closure; // 0x40
	public int StackIndex; // 0x48
	public int InstructionIndex; // 0x4C

	// Properties
	public string Name { get; }
	public InterpretedFrame Parent { get; }

	// Methods

	// RVA: 0x1F5EAD0 Offset: 0x1F5EAD0 VA: 0x1F5EAD0
	internal void .ctor(Interpreter interpreter, IStrongBox[] closure) { }

	// RVA: 0x1F5EBB8 Offset: 0x1F5EBB8 VA: 0x1F5EBB8
	public DebugInfo GetDebugInfo(int instructionIndex) { }

	// RVA: 0x1F5EC40 Offset: 0x1F5EC40 VA: 0x1F5EC40
	public string get_Name() { }

	// RVA: 0x1F5EC5C Offset: 0x1F5EC5C VA: 0x1F5EC5C
	public void Push(object value) { }

	// RVA: 0x1F5ECDC Offset: 0x1F5ECDC VA: 0x1F5ECDC
	public void Push(bool value) { }

	// RVA: 0x1F5EDD8 Offset: 0x1F5EDD8 VA: 0x1F5EDD8
	public void Push(int value) { }

	// RVA: 0x1F5EE64 Offset: 0x1F5EE64 VA: 0x1F5EE64
	public void Push(byte value) { }

	// RVA: 0x1F5EF30 Offset: 0x1F5EF30 VA: 0x1F5EF30
	public void Push(sbyte value) { }

	// RVA: 0x1F5EFFC Offset: 0x1F5EFFC VA: 0x1F5EFFC
	public void Push(short value) { }

	// RVA: 0x1F5F0C8 Offset: 0x1F5F0C8 VA: 0x1F5F0C8
	public void Push(ushort value) { }

	// RVA: 0x1F5F194 Offset: 0x1F5F194 VA: 0x1F5F194
	public object Pop() { }

	// RVA: 0x1F5F1DC Offset: 0x1F5F1DC VA: 0x1F5F1DC
	internal void SetStackDepth(int depth) { }

	// RVA: 0x1F5F200 Offset: 0x1F5F200 VA: 0x1F5F200
	public object Peek() { }

	// RVA: 0x1F5F244 Offset: 0x1F5F244 VA: 0x1F5F244
	public void Dup() { }

	// RVA: 0x1F5F2DC Offset: 0x1F5F2DC VA: 0x1F5F2DC
	public InterpretedFrame get_Parent() { }

	[IteratorStateMachineAttribute] // RVA: 0xDA9628 Offset: 0xDA9628 VA: 0xDA9628
	// RVA: 0x1F5F2E4 Offset: 0x1F5F2E4 VA: 0x1F5F2E4
	public IEnumerable<InterpretedFrameInfo> GetStackTraceDebugInfo() { }

	// RVA: 0x1F5F39C Offset: 0x1F5F39C VA: 0x1F5F39C
	internal void SaveTraceToException(Exception exception) { }

	// RVA: 0x1F5F5E4 Offset: 0x1F5F5E4 VA: 0x1F5F5E4
	internal InterpretedFrame Enter() { }

	// RVA: 0x1F5F654 Offset: 0x1F5F654 VA: 0x1F5F654
	internal void Leave(InterpretedFrame prevFrame) { }

	// RVA: 0x1F5F6A8 Offset: 0x1F5F6A8 VA: 0x1F5F6A8
	internal bool IsJumpHappened() { }

	// RVA: 0x1F5F6B8 Offset: 0x1F5F6B8 VA: 0x1F5F6B8
	public void RemoveContinuation() { }

	// RVA: 0x1F5F6C8 Offset: 0x1F5F6C8 VA: 0x1F5F6C8
	public void PushContinuation(int continuation) { }

	// RVA: 0x1F5F710 Offset: 0x1F5F710 VA: 0x1F5F710
	public int YieldToCurrentContinuation() { }

	// RVA: 0x1F5F794 Offset: 0x1F5F794 VA: 0x1F5F794
	public int YieldToPendingContinuation() { }

	// RVA: 0x1F5F944 Offset: 0x1F5F944 VA: 0x1F5F944
	internal void PushPendingContinuation() { }

	// RVA: 0x1F5F9D4 Offset: 0x1F5F9D4 VA: 0x1F5F9D4
	internal void PopPendingContinuation() { }

	// RVA: 0x1F5FA60 Offset: 0x1F5FA60 VA: 0x1F5FA60
	public int Goto(int labelIndex, object value, bool gotoExceptionHandler) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA606C Offset: 0xDA606C VA: 0xDA606C
