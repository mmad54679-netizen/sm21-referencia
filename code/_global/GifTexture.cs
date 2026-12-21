// namespace: (global)
// kind: class
// source: dump.cs lines 420525-420575

public class GifTexture : MonoBehaviour // TypeDefIndex: 7770
{
	// Fields
	public string m_GifFileNameOrUrl; // 0x18
	public bool m_EnableAsyncLoading; // 0x20
	public bool m_EnableAtlas; // 0x21
	public int m_MaxTextureSize; // 0x24
	public bool m_ShrinkFrameToFitTexture; // 0x28
	public int m_MaxTextureCount; // 0x2C
	public bool m_ExcludeFirstFrameFromAtlas; // 0x30
	[RangeAttribute] // RVA: 0xE2BF0C Offset: 0xE2BF0C VA: 0xE2BF0C
	public float m_Speed; // 0x34
	private float m_Timer; // 0x38
	private int m_CurrentFrameIndex; // 0x3C
	private float m_CurrentDelay; // 0x40
	private GifFrames m_GifFrames; // 0x48
	private Dictionary<int, Sprite> m_Sprites; // 0x50

	// Properties
	public GifFrames gifFrames { get; }

	// Methods

	// RVA: 0x1EABCB0 Offset: 0x1EABCB0 VA: 0x1EABCB0
	public GifFrames get_gifFrames() { }

	[IteratorStateMachineAttribute] // RVA: 0xE34ABC Offset: 0xE34ABC VA: 0xE34ABC
	// RVA: 0x1EABCB8 Offset: 0x1EABCB8 VA: 0x1EABCB8
	public IEnumerator Start() { }

	// RVA: 0x1EABD54 Offset: 0x1EABD54 VA: 0x1EABD54
	private void CreateGifFrames(Stream glfStream) { }

	// RVA: 0x1EABE58 Offset: 0x1EABE58 VA: 0x1EABE58
	private void Update() { }

	// RVA: 0x1EABF44 Offset: 0x1EABF44 VA: 0x1EABF44
	private void ApplyFrame(int frameIndex) { }

	// RVA: 0x1EAC484 Offset: 0x1EAC484 VA: 0x1EAC484
	private Vector2 calculateSizeDelta(Vector2 oldSize, int texWidth, int texHeight) { }

	// RVA: 0x1EAC4D8 Offset: 0x1EAC4D8 VA: 0x1EAC4D8
	private void OnDestroy() { }

	// RVA: 0x1EAC508 Offset: 0x1EAC508 VA: 0x1EAC508
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE2BA94 Offset: 0xE2BA94 VA: 0xE2BA94
