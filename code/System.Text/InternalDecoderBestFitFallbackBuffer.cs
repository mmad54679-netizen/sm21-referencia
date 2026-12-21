// namespace: System.Text
// kind: class
// source: dump.cs lines 58936-58977

internal sealed class InternalDecoderBestFitFallbackBuffer : DecoderFallbackBuffer // TypeDefIndex: 434
{
	// Fields
	internal char cBestFit; // 0x20
	internal int iCount; // 0x24
	internal int iSize; // 0x28
	private InternalDecoderBestFitFallback oFallback; // 0x30
	private static object s_InternalSyncObject; // 0x0

	// Properties
	private static object InternalSyncObject { get; }
	public override int Remaining { get; }

	// Methods

	// RVA: 0x2381004 Offset: 0x2381004 VA: 0x2381004
	private static object get_InternalSyncObject() { }

	// RVA: 0x2380E2C Offset: 0x2380E2C VA: 0x2380E2C
	public void .ctor(InternalDecoderBestFitFallback fallback) { }

	// RVA: 0x2381094 Offset: 0x2381094 VA: 0x2381094 Slot: 4
	public override bool Fallback(byte[] bytesUnknown, int index) { }

	// RVA: 0x238122C Offset: 0x238122C VA: 0x238122C Slot: 5
	public override char GetNextChar() { }

	// RVA: 0x238126C Offset: 0x238126C VA: 0x238126C Slot: 6
	public override int get_Remaining() { }

	// RVA: 0x2381278 Offset: 0x2381278 VA: 0x2381278 Slot: 7
	public override void Reset() { }

	// RVA: 0x2381288 Offset: 0x2381288 VA: 0x2381288 Slot: 9
	internal override int InternalFallback(byte[] bytes, byte* pBytes) { }

	// RVA: 0x23810E0 Offset: 0x23810E0 VA: 0x23810E0
	private char TryBestFit(byte[] bytesCheck) { }
}

// Namespace: System.Text
[Serializable]
