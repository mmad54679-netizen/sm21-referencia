// namespace: System.IO.Compression
// kind: class
// source: dump.cs lines 306689-306726

internal sealed class DeflaterManaged // TypeDefIndex: 4941
{
	// Fields
	private readonly FastEncoder _deflateEncoder; // 0x10
	private readonly CopyEncoder _copyEncoder; // 0x18
	private readonly DeflateInput _input; // 0x20
	private readonly OutputBuffer _output; // 0x28
	private DeflaterManaged.DeflaterState _processingState; // 0x30
	private DeflateInput _inputFromHistory; // 0x38

	// Methods

	// RVA: 0x26C1144 Offset: 0x26C1144 VA: 0x26C1144
	internal bool NeedsInput() { }

	// RVA: 0x26C0E6C Offset: 0x26C0E6C VA: 0x26C0E6C
	internal void SetInput(byte[] inputBuffer, int startIndex, int count) { }

	// RVA: 0x26C0ED8 Offset: 0x26C0ED8 VA: 0x26C0ED8
	internal int GetDeflateOutput(byte[] outputBuffer) { }

	// RVA: 0x26C1318 Offset: 0x26C1318 VA: 0x26C1318
	internal bool Finish(byte[] outputBuffer, out int bytesRead) { }

	// RVA: 0x26C1F1C Offset: 0x26C1F1C VA: 0x26C1F1C
	private bool UseCompressed(double ratio) { }

	// RVA: 0x26C1F3C Offset: 0x26C1F3C VA: 0x26C1F3C
	private void FlushInputWindows() { }

	// RVA: 0x26C1FE4 Offset: 0x26C1FE4 VA: 0x26C1FE4
	private void WriteFinal() { }

	// RVA: 0x26C1450 Offset: 0x26C1450 VA: 0x26C1450 Slot: 4
	public void Dispose() { }
}

// Namespace: 
