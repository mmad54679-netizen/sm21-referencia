// namespace: System.Text
// kind: class
// source: dump.cs lines 59083-59126

public abstract class DecoderFallbackBuffer // TypeDefIndex: 439
{
	// Fields
	internal byte* byteStart; // 0x10
	internal char* charEnd; // 0x18

	// Properties
	public abstract int Remaining { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 4
	public abstract bool Fallback(byte[] bytesUnknown, int index);

	// RVA: -1 Offset: -1 Slot: 5
	public abstract char GetNextChar();

	// RVA: -1 Offset: -1 Slot: 6
	public abstract int get_Remaining();

	// RVA: 0x23767A4 Offset: 0x23767A4 VA: 0x23767A4 Slot: 7
	public virtual void Reset() { }

	// RVA: 0x2375274 Offset: 0x2375274 VA: 0x2375274
	internal void InternalReset() { }

	// RVA: 0x2374F44 Offset: 0x2374F44 VA: 0x2374F44
	internal void InternalInitialize(byte* byteStart, char* charEnd) { }

	// RVA: 0x23767D8 Offset: 0x23767D8 VA: 0x23767D8 Slot: 8
	internal virtual bool InternalFallback(byte[] bytes, byte* pBytes, ref char* chars) { }

	// RVA: 0x2376984 Offset: 0x2376984 VA: 0x2376984 Slot: 9
	internal virtual int InternalFallback(byte[] bytes, byte* pBytes) { }

	// RVA: 0x2376B18 Offset: 0x2376B18 VA: 0x2376B18
	internal void ThrowLastBytesRecursive(byte[] bytesUnknown) { }

	// RVA: 0x237658C Offset: 0x237658C VA: 0x237658C
	protected void .ctor() { }
}

// Namespace: System.Text
[Serializable]
