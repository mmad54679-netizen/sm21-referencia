// namespace: System.IO.Compression
// kind: interface
// source: dump.cs lines 306902-306919

internal interface IFileFormatReader // TypeDefIndex: 4947
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract bool ReadHeader(InputBuffer input);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract bool ReadFooter(InputBuffer input);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void UpdateWithBytesRead(byte[] buffer, int offset, int bytesToCopy);

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void Validate();
}

// Namespace: System.IO.Compression
