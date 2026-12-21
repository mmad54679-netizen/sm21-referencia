// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 313300-313351

public class BufferedRTHandleSystem : IDisposable // TypeDefIndex: 5125
{
	// Fields
	private Dictionary<int, RTHandle[]> m_RTHandles; // 0x10
	private RTHandleSystem m_RTHandleSystem; // 0x18
	private bool m_DisposedValue; // 0x20

	// Properties
	public int maxWidth { get; }
	public int maxHeight { get; }
	public RTHandleProperties rtHandleProperties { get; }

	// Methods

	// RVA: 0x1BE5B08 Offset: 0x1BE5B08 VA: 0x1BE5B08
	public int get_maxWidth() { }

	// RVA: 0x1BE5B24 Offset: 0x1BE5B24 VA: 0x1BE5B24
	public int get_maxHeight() { }

	// RVA: 0x1BE5B40 Offset: 0x1BE5B40 VA: 0x1BE5B40
	public RTHandleProperties get_rtHandleProperties() { }

	// RVA: 0x1BE5B68 Offset: 0x1BE5B68 VA: 0x1BE5B68
	public RTHandle GetFrameRT(int bufferId, int frameIndex) { }

	// RVA: 0x1BE5C24 Offset: 0x1BE5C24 VA: 0x1BE5C24
	public void AllocBuffer(int bufferId, Func<RTHandleSystem, int, RTHandle> allocator, int bufferCount) { }

	// RVA: 0x1BE5DA8 Offset: 0x1BE5DA8 VA: 0x1BE5DA8
	public void ReleaseBuffer(int bufferId) { }

	// RVA: 0x1BE5E9C Offset: 0x1BE5E9C VA: 0x1BE5E9C
	public void SwapAndSetReferenceSize(int width, int height, MSAASamples msaaSamples) { }

	// RVA: 0x1BE5EEC Offset: 0x1BE5EEC VA: 0x1BE5EEC
	private void Swap() { }

	// RVA: 0x1BE6184 Offset: 0x1BE6184 VA: 0x1BE6184
	private void Dispose(bool disposing) { }

	// RVA: 0x1BE6360 Offset: 0x1BE6360 VA: 0x1BE6360 Slot: 4
	public void Dispose() { }

	// RVA: 0x1BE61D4 Offset: 0x1BE61D4 VA: 0x1BE61D4
	public void ReleaseAll() { }

	// RVA: 0x1BE6368 Offset: 0x1BE6368 VA: 0x1BE6368
	public void .ctor() { }
}

// Namespace: UnityEngine.Rendering
