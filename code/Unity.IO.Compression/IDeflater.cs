// namespace: Unity.IO.Compression
// kind: interface
// source: dump.cs lines 421479-421496

internal interface IDeflater : IDisposable // TypeDefIndex: 7797
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract bool NeedsInput();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void SetInput(byte[] inputBuffer, int startIndex, int count);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract int GetDeflateOutput(byte[] outputBuffer);

	// RVA: -1 Offset: -1 Slot: 3
	public abstract bool Finish(byte[] outputBuffer, out int bytesRead);
}

// Namespace: Unity.IO.Compression
