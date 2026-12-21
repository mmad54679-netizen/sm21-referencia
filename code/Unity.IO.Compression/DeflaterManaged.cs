// namespace: Unity.IO.Compression
// kind: class
// source: dump.cs lines 420960-421010

internal class DeflaterManaged : IDeflater, IDisposable // TypeDefIndex: 7783
{
	// Fields
	private const int MinBlockSize = 256;
	private const int MaxHeaderFooterGoo = 120;
	private const int CleanCopySize = 8072;
	private const double BadCompressionThreshold = 1;
	private FastEncoder deflateEncoder; // 0x10
	private CopyEncoder copyEncoder; // 0x18
	private DeflateInput input; // 0x20
	private OutputBuffer output; // 0x28
	private DeflaterManaged.DeflaterState processingState; // 0x30
	private DeflateInput inputFromHistory; // 0x38

	// Methods

	// RVA: 0x2AEAFE4 Offset: 0x2AEAFE4 VA: 0x2AEAFE4
	internal void .ctor() { }

	// RVA: 0x2AED86C Offset: 0x2AED86C VA: 0x2AED86C
	private bool NeedsInput() { }

	// RVA: 0x2AED910 Offset: 0x2AED910 VA: 0x2AED910 Slot: 4
	private bool Unity.IO.Compression.IDeflater.NeedsInput() { }

	// RVA: 0x2AED978 Offset: 0x2AED978 VA: 0x2AED978 Slot: 5
	private void Unity.IO.Compression.IDeflater.SetInput(byte[] inputBuffer, int startIndex, int count) { }

	// RVA: 0x2AED9E4 Offset: 0x2AED9E4 VA: 0x2AED9E4 Slot: 6
	private int Unity.IO.Compression.IDeflater.GetDeflateOutput(byte[] outputBuffer) { }

	// RVA: 0x2AEDD40 Offset: 0x2AEDD40 VA: 0x2AEDD40 Slot: 7
	private bool Unity.IO.Compression.IDeflater.Finish(byte[] outputBuffer, out int bytesRead) { }

	// RVA: 0x2AEDDF0 Offset: 0x2AEDDF0 VA: 0x2AEDDF0 Slot: 8
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2AEDDF4 Offset: 0x2AEDDF4 VA: 0x2AEDDF4
	protected void Dispose(bool disposing) { }

	// RVA: 0x2AEDC78 Offset: 0x2AEDC78 VA: 0x2AEDC78
	private bool UseCompressed(double ratio) { }

	// RVA: 0x2AEDC98 Offset: 0x2AEDC98 VA: 0x2AEDC98
	private void FlushInputWindows() { }

	// RVA: 0x2AEDDC8 Offset: 0x2AEDDC8 VA: 0x2AEDDC8
	private void WriteFinal() { }
}

// Namespace: 
