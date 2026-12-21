// namespace: System.Net
// kind: class
// source: dump.cs lines 222388-222461

internal class MonoChunkStream // TypeDefIndex: 2921
{
	// Fields
	internal WebHeaderCollection headers; // 0x10
	private int chunkSize; // 0x18
	private int chunkRead; // 0x1C
	private int totalWritten; // 0x20
	private MonoChunkStream.State state; // 0x24
	private StringBuilder saved; // 0x28
	private bool sawCR; // 0x30
	private bool gotit; // 0x31
	private int trailerState; // 0x34
	private ArrayList chunks; // 0x38

	// Properties
	public bool WantMore { get; }
	public bool DataAvailable { get; }
	public int ChunkLeft { get; }

	// Methods

	// RVA: 0x1DE2F70 Offset: 0x1DE2F70 VA: 0x1DE2F70
	public void .ctor(byte[] buffer, int offset, int size, WebHeaderCollection headers) { }

	// RVA: 0x1DE2FD0 Offset: 0x1DE2FD0 VA: 0x1DE2FD0
	public void .ctor(WebHeaderCollection headers) { }

	// RVA: 0x1DE30A4 Offset: 0x1DE30A4 VA: 0x1DE30A4
	public void ResetBuffer() { }

	// RVA: 0x1DE30D8 Offset: 0x1DE30D8 VA: 0x1DE30D8
	public void WriteAndReadBack(byte[] buffer, int offset, int size, ref int read) { }

	// RVA: 0x1DE3158 Offset: 0x1DE3158 VA: 0x1DE3158
	public int Read(byte[] buffer, int offset, int size) { }

	// RVA: 0x1DE315C Offset: 0x1DE315C VA: 0x1DE315C
	private int ReadFromChunks(byte[] buffer, int offset, int size) { }

	// RVA: 0x1DE3078 Offset: 0x1DE3078 VA: 0x1DE3078
	public void Write(byte[] buffer, int offset, int size) { }

	// RVA: 0x1DE3424 Offset: 0x1DE3424 VA: 0x1DE3424
	private void InternalWrite(byte[] buffer, ref int offset, int size) { }

	// RVA: 0x1DE3DA0 Offset: 0x1DE3DA0 VA: 0x1DE3DA0
	public bool get_WantMore() { }

	// RVA: 0x1DE3DC8 Offset: 0x1DE3DC8 VA: 0x1DE3DC8
	public bool get_DataAvailable() { }

	// RVA: 0x1DE3ED0 Offset: 0x1DE3ED0 VA: 0x1DE3ED0
	public int get_ChunkLeft() { }

	// RVA: 0x1DE385C Offset: 0x1DE385C VA: 0x1DE385C
	private MonoChunkStream.State ReadBody(byte[] buffer, ref int offset, int size) { }

	// RVA: 0x1DE3564 Offset: 0x1DE3564 VA: 0x1DE3564
	private MonoChunkStream.State GetChunkSize(byte[] buffer, ref int offset, int size) { }

	// RVA: 0x1DE3F7C Offset: 0x1DE3F7C VA: 0x1DE3F7C
	private static string RemoveChunkExtension(string input) { }

	// RVA: 0x1DE398C Offset: 0x1DE398C VA: 0x1DE398C
	private MonoChunkStream.State ReadCRLF(byte[] buffer, ref int offset, int size) { }

	// RVA: 0x1DE3A9C Offset: 0x1DE3A9C VA: 0x1DE3A9C
	private MonoChunkStream.State ReadTrailer(byte[] buffer, ref int offset, int size) { }

	// RVA: 0x1DE3F08 Offset: 0x1DE3F08 VA: 0x1DE3F08
	private static void ThrowProtocolViolation(string message) { }
}

// Namespace: 
