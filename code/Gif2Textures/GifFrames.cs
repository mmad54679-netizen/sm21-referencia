// namespace: Gif2Textures
// kind: class
// source: dump.cs lines 340761-340812

public class GifFrames : IDisposable // TypeDefIndex: 5716
{
	// Fields
	private int m_NextIndex; // 0x10
	private GifFrames.Frame[] m_Frames; // 0x18
	private List<Texture2D> m_Textures; // 0x20
	private int[,] m_TextureSizes; // 0x28
	private int m_FrameWidth; // 0x30
	private int m_FrameHeight; // 0x34
	private Stream m_Stream; // 0x38
	private GifFrames.Config m_Config; // 0x40
	private Queue<GifFrames.TextureColors> m_ColorList; // 0x48
	private GifFrames.LoadingState m_CurrentLoadingState; // 0x50
	private Thread m_Thread; // 0x58

	// Methods

	// RVA: 0x2BA1508 Offset: 0x2BA1508 VA: 0x2BA1508
	public void .ctor() { }

	// RVA: 0x2BA15A8 Offset: 0x2BA15A8 VA: 0x2BA15A8 Slot: 4
	public void Dispose() { }

	// RVA: 0x2BA1710 Offset: 0x2BA1710 VA: 0x2BA1710
	private void LoadInternal() { }

	// RVA: 0x2BA3A28 Offset: 0x2BA3A28 VA: 0x2BA3A28
	private void createTextures() { }

	// RVA: 0x2BA3BA8 Offset: 0x2BA3BA8 VA: 0x2BA3BA8
	public GifFrames.LoadingState Load(Stream stream, GifFrames.Config config) { }

	// RVA: 0x2BA3C6C Offset: 0x2BA3C6C VA: 0x2BA3C6C
	public void LoadAsync(Stream stream, GifFrames.Config config) { }

	// RVA: 0x2BA3D80 Offset: 0x2BA3D80 VA: 0x2BA3D80
	public GifFrames.LoadingState GetCurrentLoadingState() { }

	// RVA: 0x2BA3E08 Offset: 0x2BA3E08 VA: 0x2BA3E08
	public int GetFrameCount() { }

	// RVA: 0x2BA3E20 Offset: 0x2BA3E20 VA: 0x2BA3E20
	public bool GetFrameTexture(int frameIndex, out Texture2D texture, out int offsetX, out int offsetY, out int width, out int height) { }

	// RVA: 0x2BA3FC0 Offset: 0x2BA3FC0 VA: 0x2BA3FC0
	public bool GetFrameDelay(int frameIndex, out float delay) { }

	// RVA: 0x2BA4020 Offset: 0x2BA4020 VA: 0x2BA4020
	public int GetLoadedFrameCount() { }
}

// Namespace: 
