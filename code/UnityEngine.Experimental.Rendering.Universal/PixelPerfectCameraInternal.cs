// namespace: UnityEngine.Experimental.Rendering.Universal
// kind: class
// source: dump.cs lines 346321-346361

internal class PixelPerfectCameraInternal : ISerializationCallbackReceiver // TypeDefIndex: 5881
{
	// Fields
	private IPixelPerfectCamera m_Component; // 0x10
	private PixelPerfectCamera m_SerializableComponent; // 0x18
	internal float originalOrthoSize; // 0x20
	internal bool hasPostProcessLayer; // 0x24
	internal bool cropFrameXAndY; // 0x25
	internal bool cropFrameXOrY; // 0x26
	internal bool useStretchFill; // 0x27
	internal int zoom; // 0x28
	internal bool useOffscreenRT; // 0x2C
	internal int offscreenRTWidth; // 0x30
	internal int offscreenRTHeight; // 0x34
	internal Rect pixelRect; // 0x38
	internal float orthoSize; // 0x48
	internal float unitsPerPixel; // 0x4C
	internal int cinemachineVCamZoom; // 0x50

	// Methods

	// RVA: 0x1C2BCF8 Offset: 0x1C2BCF8 VA: 0x1C2BCF8
	internal void .ctor(IPixelPerfectCamera component) { }

	// RVA: 0x1C2CCE0 Offset: 0x1C2CCE0 VA: 0x1C2CCE0 Slot: 4
	public void OnBeforeSerialize() { }

	// RVA: 0x1C2CD68 Offset: 0x1C2CD68 VA: 0x1C2CD68 Slot: 5
	public void OnAfterDeserialize() { }

	// RVA: 0x1C2BF9C Offset: 0x1C2BF9C VA: 0x1C2BF9C
	internal void CalculateCameraProperties(int screenWidth, int screenHeight) { }

	// RVA: 0x1C2C6A8 Offset: 0x1C2C6A8 VA: 0x1C2C6A8
	internal Rect CalculateFinalBlitPixelRect(int screenWidth, int screenHeight) { }

	// RVA: 0x1C2B5F4 Offset: 0x1C2B5F4 VA: 0x1C2B5F4
	internal float CorrectCinemachineOrthoSize(float targetOrthoSize) { }
}

// Namespace: UnityEngine.Experimental.Rendering.Universal
