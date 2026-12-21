// namespace: UnityEngine.Experimental.Rendering.Universal
// kind: class
// source: dump.cs lines 346128-346255

public class PixelPerfectCamera : MonoBehaviour, IPixelPerfectCamera // TypeDefIndex: 5879
{
	// Fields
	[SerializeField] // RVA: 0xE00DE0 Offset: 0xE00DE0 VA: 0xE00DE0
	private int m_AssetsPPU; // 0x18
	[SerializeField] // RVA: 0xE00DF0 Offset: 0xE00DF0 VA: 0xE00DF0
	private int m_RefResolutionX; // 0x1C
	[SerializeField] // RVA: 0xE00E00 Offset: 0xE00E00 VA: 0xE00E00
	private int m_RefResolutionY; // 0x20
	[SerializeField] // RVA: 0xE00E10 Offset: 0xE00E10 VA: 0xE00E10
	private bool m_UpscaleRT; // 0x24
	[SerializeField] // RVA: 0xE00E20 Offset: 0xE00E20 VA: 0xE00E20
	private bool m_PixelSnapping; // 0x25
	[SerializeField] // RVA: 0xE00E30 Offset: 0xE00E30 VA: 0xE00E30
	private bool m_CropFrameX; // 0x26
	[SerializeField] // RVA: 0xE00E40 Offset: 0xE00E40 VA: 0xE00E40
	private bool m_CropFrameY; // 0x27
	[SerializeField] // RVA: 0xE00E50 Offset: 0xE00E50 VA: 0xE00E50
	private bool m_StretchFill; // 0x28
	private Camera m_Camera; // 0x30
	private PixelPerfectCameraInternal m_Internal; // 0x38
	private bool m_CinemachineCompatibilityMode; // 0x40

	// Properties
	public int assetsPPU { get; set; }
	public int refResolutionX { get; set; }
	public int refResolutionY { get; set; }
	public bool upscaleRT { get; set; }
	public bool pixelSnapping { get; set; }
	public bool cropFrameX { get; set; }
	public bool cropFrameY { get; set; }
	public bool stretchFill { get; set; }
	public int pixelRatio { get; }
	internal bool isRunning { get; }
	internal FilterMode finalBlitFilterMode { get; }
	internal Vector2Int offscreenRTSize { get; }

	// Methods

	// RVA: 0x1C2B294 Offset: 0x1C2B294 VA: 0x1C2B294 Slot: 4
	public int get_assetsPPU() { }

	// RVA: 0x1C2B29C Offset: 0x1C2B29C VA: 0x1C2B29C Slot: 5
	public void set_assetsPPU(int value) { }

	// RVA: 0x1C2B2BC Offset: 0x1C2B2BC VA: 0x1C2B2BC Slot: 6
	public int get_refResolutionX() { }

	// RVA: 0x1C2B2C4 Offset: 0x1C2B2C4 VA: 0x1C2B2C4 Slot: 7
	public void set_refResolutionX(int value) { }

	// RVA: 0x1C2B2E4 Offset: 0x1C2B2E4 VA: 0x1C2B2E4 Slot: 8
	public int get_refResolutionY() { }

	// RVA: 0x1C2B2EC Offset: 0x1C2B2EC VA: 0x1C2B2EC Slot: 9
	public void set_refResolutionY(int value) { }

	// RVA: 0x1C2B30C Offset: 0x1C2B30C VA: 0x1C2B30C Slot: 10
	public bool get_upscaleRT() { }

	// RVA: 0x1C2B314 Offset: 0x1C2B314 VA: 0x1C2B314 Slot: 11
	public void set_upscaleRT(bool value) { }

	// RVA: 0x1C2B320 Offset: 0x1C2B320 VA: 0x1C2B320 Slot: 12
	public bool get_pixelSnapping() { }

	// RVA: 0x1C2B328 Offset: 0x1C2B328 VA: 0x1C2B328 Slot: 13
	public void set_pixelSnapping(bool value) { }

	// RVA: 0x1C2B334 Offset: 0x1C2B334 VA: 0x1C2B334 Slot: 14
	public bool get_cropFrameX() { }

	// RVA: 0x1C2B33C Offset: 0x1C2B33C VA: 0x1C2B33C Slot: 15
	public void set_cropFrameX(bool value) { }

	// RVA: 0x1C2B348 Offset: 0x1C2B348 VA: 0x1C2B348 Slot: 16
	public bool get_cropFrameY() { }

	// RVA: 0x1C2B350 Offset: 0x1C2B350 VA: 0x1C2B350 Slot: 17
	public void set_cropFrameY(bool value) { }

	// RVA: 0x1C2B35C Offset: 0x1C2B35C VA: 0x1C2B35C Slot: 18
	public bool get_stretchFill() { }

	// RVA: 0x1C2B364 Offset: 0x1C2B364 VA: 0x1C2B364 Slot: 19
	public void set_stretchFill(bool value) { }

	// RVA: 0x1C2B370 Offset: 0x1C2B370 VA: 0x1C2B370
	public int get_pixelRatio() { }

	// RVA: 0x1C2B3BC Offset: 0x1C2B3BC VA: 0x1C2B3BC
	public Vector3 RoundToPixel(Vector3 position) { }

	// RVA: 0x1C2B5D8 Offset: 0x1C2B5D8 VA: 0x1C2B5D8
	public float CorrectCinemachineOrthoSize(float targetOrthoSize) { }

	// RVA: 0x1C2B930 Offset: 0x1C2B930 VA: 0x1C2B930
	internal bool get_isRunning() { }

	// RVA: 0x1C2B938 Offset: 0x1C2B938 VA: 0x1C2B938
	internal FilterMode get_finalBlitFilterMode() { }

	// RVA: 0x1C2B978 Offset: 0x1C2B978 VA: 0x1C2B978
	internal Vector2Int get_offscreenRTSize() { }

	// RVA: 0x1C2BA24 Offset: 0x1C2BA24 VA: 0x1C2BA24
	private void PixelSnap() { }

	// RVA: 0x1C2BC64 Offset: 0x1C2BC64 VA: 0x1C2BC64
	private void Awake() { }

	// RVA: 0x1C2BD54 Offset: 0x1C2BD54 VA: 0x1C2BD54
	private void OnBeginCameraRendering(ScriptableRenderContext context, Camera camera) { }

	// RVA: 0x1C2CA04 Offset: 0x1C2CA04 VA: 0x1C2CA04
	private void OnEndCameraRendering(ScriptableRenderContext context, Camera camera) { }

	// RVA: 0x1C2CAA0 Offset: 0x1C2CAA0 VA: 0x1C2CAA0
	private void OnEnable() { }

	// RVA: 0x1C2CB78 Offset: 0x1C2CB78 VA: 0x1C2CB78
	internal void OnDisable() { }

	// RVA: 0x1C2CCC4 Offset: 0x1C2CCC4 VA: 0x1C2CCC4
	public void .ctor() { }
}

// Namespace: UnityEngine.Experimental.Rendering.Universal
