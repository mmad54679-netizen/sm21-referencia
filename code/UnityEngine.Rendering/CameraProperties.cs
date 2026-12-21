// namespace: UnityEngine.Rendering
// kind: struct
// source: dump.cs lines 279604-279663

public struct CameraProperties : IEquatable<CameraProperties> // TypeDefIndex: 4262
{
	// Fields
	private Rect screenRect; // 0x0
	private Vector3 viewDir; // 0x10
	private float projectionNear; // 0x1C
	private float projectionFar; // 0x20
	private float cameraNear; // 0x24
	private float cameraFar; // 0x28
	private float cameraAspect; // 0x2C
	private Matrix4x4 cameraToWorld; // 0x30
	private Matrix4x4 actualWorldToClip; // 0x70
	private Matrix4x4 cameraClipToWorld; // 0xB0
	private Matrix4x4 cameraWorldToClip; // 0xF0
	private Matrix4x4 implicitProjection; // 0x130
	private Matrix4x4 stereoWorldToClipLeft; // 0x170
	private Matrix4x4 stereoWorldToClipRight; // 0x1B0
	private Matrix4x4 worldToCamera; // 0x1F0
	private Vector3 up; // 0x230
	private Vector3 right; // 0x23C
	private Vector3 transformDirection; // 0x248
	private Vector3 cameraEuler; // 0x254
	private Vector3 velocity; // 0x260
	private float farPlaneWorldSpaceLength; // 0x26C
	private uint rendererCount; // 0x270
	[FixedBufferAttribute] // RVA: 0xDB3DFC Offset: 0xDB3DFC VA: 0xDB3DFC
	internal CameraProperties.<m_ShadowCullPlanes>e__FixedBuffer m_ShadowCullPlanes; // 0x274
	[FixedBufferAttribute] // RVA: 0xDB3E64 Offset: 0xDB3E64 VA: 0xDB3E64
	internal CameraProperties.<m_CameraCullPlanes>e__FixedBuffer m_CameraCullPlanes; // 0x2D4
	private float baseFarDistance; // 0x334
	private Vector3 shadowCullCenter; // 0x338
	[FixedBufferAttribute] // RVA: 0xDB3ECC Offset: 0xDB3ECC VA: 0xDB3ECC
	internal CameraProperties.<layerCullDistances>e__FixedBuffer layerCullDistances; // 0x344
	private int layerCullSpherical; // 0x3C4
	private CoreCameraValues coreCameraValues; // 0x3C8
	private uint cameraType; // 0x3D8
	private int projectionIsOblique; // 0x3DC
	private int isImplicitProjectionMatrix; // 0x3E0

	// Methods

	// RVA: 0xF54088 Offset: 0xF54088 VA: 0xF54088
	public Plane GetShadowCullingPlane(int index) { }

	// RVA: 0xF54090 Offset: 0xF54090 VA: 0xF54090
	public Plane GetCameraCullingPlane(int index) { }

	// RVA: 0xF54098 Offset: 0xF54098 VA: 0xF54098 Slot: 4
	public bool Equals(CameraProperties other) { }

	// RVA: 0xF540D8 Offset: 0xF540D8 VA: 0xF540D8 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF540E0 Offset: 0xF540E0 VA: 0xF540E0 Slot: 2
	public override int GetHashCode() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDB12A4 Offset: 0xDB12A4 VA: 0xDB12A4
[UnsafeValueTypeAttribute] // RVA: 0xDB12A4 Offset: 0xDB12A4 VA: 0xDB12A4
