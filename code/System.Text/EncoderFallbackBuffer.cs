// namespace: System.Text
// kind: class
// source: dump.cs lines 59508-59562

public abstract class EncoderFallbackBuffer // TypeDefIndex: 450
{
	// Fields
	internal char* charStart; // 0x10
	internal char* charEnd; // 0x18
	internal EncoderNLS encoder; // 0x20
	internal bool setEncoder; // 0x28
	internal bool bUsedEncoder; // 0x29
	internal bool bFallingBack; // 0x2A
	internal int iRecursionCount; // 0x2C

	// Properties
	public abstract int Remaining { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 4
	public abstract bool Fallback(char charUnknown, int index);

	// RVA: -1 Offset: -1 Slot: 5
	public abstract bool Fallback(char charUnknownHigh, char charUnknownLow, int index);

	// RVA: -1 Offset: -1 Slot: 6
	public abstract char GetNextChar();

	// RVA: -1 Offset: -1 Slot: 7
	public abstract bool MovePrevious();

	// RVA: -1 Offset: -1 Slot: 8
	public abstract int get_Remaining();

	// RVA: 0x23795B8 Offset: 0x23795B8 VA: 0x23795B8 Slot: 9
	public virtual void Reset() { }

	// RVA: 0x23795EC Offset: 0x23795EC VA: 0x23795EC
	internal void InternalReset() { }

	// RVA: 0x237484C Offset: 0x237484C VA: 0x237484C
	internal void InternalInitialize(char* charStart, char* charEnd, EncoderNLS encoder, bool setEncoder) { }

	// RVA: 0x2374868 Offset: 0x2374868 VA: 0x2374868
	internal char InternalGetNextChar() { }

	// RVA: 0x2379604 Offset: 0x2379604 VA: 0x2379604 Slot: 10
	internal virtual bool InternalFallback(char ch, ref char* chars) { }

	// RVA: 0x23797D4 Offset: 0x23797D4 VA: 0x23797D4
	internal void ThrowLastCharRecursive(int charRecursive) { }

	// RVA: 0x2378BF0 Offset: 0x2378BF0 VA: 0x2378BF0
	protected void .ctor() { }
}

// Namespace: System.Text
[Serializable]
