// namespace: UnityEngine
// kind: class
// source: dump.cs lines 265120-265435

public sealed class Camera : Behaviour // TypeDefIndex: 3829
{
	// Fields
	public static Camera.CameraCallback onPreCull; // 0x0
	public static Camera.CameraCallback onPreRender; // 0x8
	public static Camera.CameraCallback onPostRender; // 0x10

	// Properties
	[NativePropertyAttribute] // RVA: 0xDBDFD8 Offset: 0xDBDFD8 VA: 0xDBDFD8
	public float nearClipPlane { get; set; }
	[NativePropertyAttribute] // RVA: 0xDBE010 Offset: 0xDBE010 VA: 0xDBE010
	public float farClipPlane { get; set; }
	[NativePropertyAttribute] // RVA: 0xDBE048 Offset: 0xDBE048 VA: 0xDBE048
	public float fieldOfView { get; set; }
	public bool allowHDR { get; }
	public bool allowMSAA { get; }
	public bool allowDynamicResolution { get; }
	public float orthographicSize { get; set; }
	public bool orthographic { get; }
	public OpaqueSortMode opaqueSortMode { get; }
	public TransparencySortMode transparencySortMode { get; }
	public float depth { get; }
	public float aspect { get; }
	public int cullingMask { get; }
	public int eventMask { get; }
	public CameraType cameraType { get; }
	public Color backgroundColor { get; }
	public CameraClearFlags clearFlags { get; }
	public bool usePhysicalProperties { get; set; }
	public Vector2 sensorSize { get; }
	public Vector2 lensShift { get; set; }
	[NativePropertyAttribute] // RVA: 0xDBE080 Offset: 0xDBE080 VA: 0xDBE080
	public Rect rect { get; set; }
	[NativePropertyAttribute] // RVA: 0xDBE0B8 Offset: 0xDBE0B8 VA: 0xDBE0B8
	public Rect pixelRect { get; set; }
	public int pixelWidth { get; }
	public int pixelHeight { get; }
	public RenderTexture targetTexture { get; }
	public int targetDisplay { get; }
	public Matrix4x4 worldToCameraMatrix { get; set; }
	public Matrix4x4 projectionMatrix { get; set; }
	public Matrix4x4 nonJitteredProjectionMatrix { get; }
	public static Camera main { get; }
	public bool stereoEnabled { get; }
	public StereoTargetEyeMask stereoTargetEye { get; }
	public static int allCamerasCount { get; }

	// Methods

	// RVA: 0x230A818 Offset: 0x230A818 VA: 0x230A818
	public float get_nearClipPlane() { }

	// RVA: 0x230A858 Offset: 0x230A858 VA: 0x230A858
	public void set_nearClipPlane(float value) { }

	// RVA: 0x230A8A8 Offset: 0x230A8A8 VA: 0x230A8A8
	public float get_farClipPlane() { }

	// RVA: 0x230A8E8 Offset: 0x230A8E8 VA: 0x230A8E8
	public void set_farClipPlane(float value) { }

	// RVA: 0x230A938 Offset: 0x230A938 VA: 0x230A938
	public float get_fieldOfView() { }

	// RVA: 0x230A978 Offset: 0x230A978 VA: 0x230A978
	public void set_fieldOfView(float value) { }

	// RVA: 0x230A9C8 Offset: 0x230A9C8 VA: 0x230A9C8
	public bool get_allowHDR() { }

	// RVA: 0x230AA08 Offset: 0x230AA08 VA: 0x230AA08
	public bool get_allowMSAA() { }

	// RVA: 0x230AA48 Offset: 0x230AA48 VA: 0x230AA48
	public bool get_allowDynamicResolution() { }

	// RVA: 0x230AA88 Offset: 0x230AA88 VA: 0x230AA88
	public float get_orthographicSize() { }

	// RVA: 0x230AAC8 Offset: 0x230AAC8 VA: 0x230AAC8
	public void set_orthographicSize(float value) { }

	// RVA: 0x230AB18 Offset: 0x230AB18 VA: 0x230AB18
	public bool get_orthographic() { }

	// RVA: 0x230AB58 Offset: 0x230AB58 VA: 0x230AB58
	public OpaqueSortMode get_opaqueSortMode() { }

	// RVA: 0x230AB98 Offset: 0x230AB98 VA: 0x230AB98
	public TransparencySortMode get_transparencySortMode() { }

	// RVA: 0x230ABD8 Offset: 0x230ABD8 VA: 0x230ABD8
	public float get_depth() { }

	// RVA: 0x230AC18 Offset: 0x230AC18 VA: 0x230AC18
	public float get_aspect() { }

	// RVA: 0x230AC58 Offset: 0x230AC58 VA: 0x230AC58
	public int get_cullingMask() { }

	// RVA: 0x230AC98 Offset: 0x230AC98 VA: 0x230AC98
	public int get_eventMask() { }

	// RVA: 0x230ACD8 Offset: 0x230ACD8 VA: 0x230ACD8
	public CameraType get_cameraType() { }

	// RVA: 0x230AD18 Offset: 0x230AD18 VA: 0x230AD18
	public Color get_backgroundColor() { }

	// RVA: 0x230ADC4 Offset: 0x230ADC4 VA: 0x230ADC4
	public CameraClearFlags get_clearFlags() { }

	// RVA: 0x230AE04 Offset: 0x230AE04 VA: 0x230AE04
	public bool get_usePhysicalProperties() { }

	// RVA: 0x230AE44 Offset: 0x230AE44 VA: 0x230AE44
	public void set_usePhysicalProperties(bool value) { }

	// RVA: 0x230AE94 Offset: 0x230AE94 VA: 0x230AE94
	public Vector2 get_sensorSize() { }

	// RVA: 0x230AF3C Offset: 0x230AF3C VA: 0x230AF3C
	public Vector2 get_lensShift() { }

	// RVA: 0x230AFE4 Offset: 0x230AFE4 VA: 0x230AFE4
	public void set_lensShift(Vector2 value) { }

	// RVA: 0x230B088 Offset: 0x230B088 VA: 0x230B088
	public Rect get_rect() { }

	// RVA: 0x230B134 Offset: 0x230B134 VA: 0x230B134
	public void set_rect(Rect value) { }

	// RVA: 0x230B1DC Offset: 0x230B1DC VA: 0x230B1DC
	public Rect get_pixelRect() { }

	// RVA: 0x230B288 Offset: 0x230B288 VA: 0x230B288
	public void set_pixelRect(Rect value) { }

	[FreeFunctionAttribute] // RVA: 0xDB5454 Offset: 0xDB5454 VA: 0xDB5454
	// RVA: 0x230B330 Offset: 0x230B330 VA: 0x230B330
	public int get_pixelWidth() { }

	[FreeFunctionAttribute] // RVA: 0xDB5498 Offset: 0xDB5498 VA: 0xDB5498
	// RVA: 0x230B370 Offset: 0x230B370 VA: 0x230B370
	public int get_pixelHeight() { }

	// RVA: 0x230B3B0 Offset: 0x230B3B0 VA: 0x230B3B0
	public RenderTexture get_targetTexture() { }

	// RVA: 0x230B3F0 Offset: 0x230B3F0 VA: 0x230B3F0
	public int get_targetDisplay() { }

	// RVA: 0x230B430 Offset: 0x230B430 VA: 0x230B430
	public Matrix4x4 get_worldToCameraMatrix() { }

	// RVA: 0x230B4F8 Offset: 0x230B4F8 VA: 0x230B4F8
	public void set_worldToCameraMatrix(Matrix4x4 value) { }

	// RVA: 0x230B598 Offset: 0x230B598 VA: 0x230B598
	public Matrix4x4 get_projectionMatrix() { }

	// RVA: 0x230B660 Offset: 0x230B660 VA: 0x230B660
	public void set_projectionMatrix(Matrix4x4 value) { }

	// RVA: 0x230B700 Offset: 0x230B700 VA: 0x230B700
	public Matrix4x4 get_nonJitteredProjectionMatrix() { }

	// RVA: 0x230B7C8 Offset: 0x230B7C8 VA: 0x230B7C8
	public void ResetWorldToCameraMatrix() { }

	// RVA: 0x230B808 Offset: 0x230B808 VA: 0x230B808
	public void ResetProjectionMatrix() { }

	// RVA: 0x230B848 Offset: 0x230B848 VA: 0x230B848
	public Vector3 WorldToScreenPoint(Vector3 position, Camera.MonoOrStereoscopicEye eye) { }

	// RVA: 0x230B92C Offset: 0x230B92C VA: 0x230B92C
	public Vector3 WorldToViewportPoint(Vector3 position, Camera.MonoOrStereoscopicEye eye) { }

	// RVA: 0x230BA10 Offset: 0x230BA10 VA: 0x230BA10
	public Vector3 ViewportToWorldPoint(Vector3 position, Camera.MonoOrStereoscopicEye eye) { }

	// RVA: 0x230BAF4 Offset: 0x230BAF4 VA: 0x230BAF4
	public Vector3 ScreenToWorldPoint(Vector3 position, Camera.MonoOrStereoscopicEye eye) { }

	// RVA: 0x230BBD8 Offset: 0x230BBD8 VA: 0x230BBD8
	public Vector3 WorldToScreenPoint(Vector3 position) { }

	// RVA: 0x230BBE0 Offset: 0x230BBE0 VA: 0x230BBE0
	public Vector3 WorldToViewportPoint(Vector3 position) { }

	// RVA: 0x230BBE8 Offset: 0x230BBE8 VA: 0x230BBE8
	public Vector3 ViewportToWorldPoint(Vector3 position) { }

	// RVA: 0x230BBF0 Offset: 0x230BBF0 VA: 0x230BBF0
	public Vector3 ScreenToWorldPoint(Vector3 position) { }

	// RVA: 0x230BBF8 Offset: 0x230BBF8 VA: 0x230BBF8
	public Vector3 ScreenToViewportPoint(Vector3 position) { }

	// RVA: 0x230BCBC Offset: 0x230BCBC VA: 0x230BCBC
	private Ray ScreenPointToRay(Vector2 pos, Camera.MonoOrStereoscopicEye eye) { }

	// RVA: 0x230BDA8 Offset: 0x230BDA8 VA: 0x230BDA8
	public Ray ScreenPointToRay(Vector3 pos, Camera.MonoOrStereoscopicEye eye) { }

	// RVA: 0x230BE78 Offset: 0x230BE78 VA: 0x230BE78
	public Ray ScreenPointToRay(Vector3 pos) { }

	[FreeFunctionAttribute] // RVA: 0xDB54DC Offset: 0xDB54DC VA: 0xDB54DC
	// RVA: 0x230BEBC Offset: 0x230BEBC VA: 0x230BEBC
	public static Camera get_main() { }

	// RVA: 0x230BEF0 Offset: 0x230BEF0 VA: 0x230BEF0
	public bool get_stereoEnabled() { }

	// RVA: 0x230BF30 Offset: 0x230BF30 VA: 0x230BF30
	public StereoTargetEyeMask get_stereoTargetEye() { }

	[FreeFunctionAttribute] // RVA: 0xDB5514 Offset: 0xDB5514 VA: 0xDB5514
	// RVA: 0x230BF70 Offset: 0x230BF70 VA: 0x230BF70
	private static int GetAllCamerasCount() { }

	[FreeFunctionAttribute] // RVA: 0xDB554C Offset: 0xDB554C VA: 0xDB554C
	// RVA: 0x230BFA4 Offset: 0x230BFA4 VA: 0x230BFA4
	private static int GetAllCamerasImpl([Out] Camera[] cam) { }

	// RVA: 0x230BFE4 Offset: 0x230BFE4 VA: 0x230BFE4
	public static int get_allCamerasCount() { }

	// RVA: 0x230C018 Offset: 0x230C018 VA: 0x230C018
	public static int GetAllCameras(Camera[] cameras) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDB5584 Offset: 0xDB5584 VA: 0xDB5584
	// RVA: 0x230C10C Offset: 0x230C10C VA: 0x230C10C
	private static void FireOnPreCull(Camera cam) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDB5594 Offset: 0xDB5594 VA: 0xDB5594
	// RVA: 0x230C508 Offset: 0x230C508 VA: 0x230C508
	private static void FireOnPreRender(Camera cam) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDB55A4 Offset: 0xDB55A4 VA: 0xDB55A4
	// RVA: 0x230C570 Offset: 0x230C570 VA: 0x230C570
	private static void FireOnPostRender(Camera cam) { }

	// RVA: 0x230C5D8 Offset: 0x230C5D8 VA: 0x230C5D8
	public bool TryGetCullingParameters(bool stereoAware, out ScriptableCullingParameters cullingParameters) { }

	[NativeHeaderAttribute] // RVA: 0xDB55B4 Offset: 0xDB55B4 VA: 0xDB55B4
	[FreeFunctionAttribute] // RVA: 0xDB55B4 Offset: 0xDB55B4 VA: 0xDB55B4
	// RVA: 0x230C634 Offset: 0x230C634 VA: 0x230C634
	private static bool GetCullingParameters_Internal(Camera camera, bool stereoAware, out ScriptableCullingParameters cullingParameters, int managedCullingParametersSize) { }

	// RVA: 0x230C69C Offset: 0x230C69C VA: 0x230C69C
	public void .ctor() { }

	// RVA: 0x230AD74 Offset: 0x230AD74 VA: 0x230AD74
	private void get_backgroundColor_Injected(out Color ret) { }

	// RVA: 0x230AEEC Offset: 0x230AEEC VA: 0x230AEEC
	private void get_sensorSize_Injected(out Vector2 ret) { }

	// RVA: 0x230AF94 Offset: 0x230AF94 VA: 0x230AF94
	private void get_lensShift_Injected(out Vector2 ret) { }

	// RVA: 0x230B038 Offset: 0x230B038 VA: 0x230B038
	private void set_lensShift_Injected(ref Vector2 value) { }

	// RVA: 0x230B0E4 Offset: 0x230B0E4 VA: 0x230B0E4
	private void get_rect_Injected(out Rect ret) { }

	// RVA: 0x230B18C Offset: 0x230B18C VA: 0x230B18C
	private void set_rect_Injected(ref Rect value) { }

	// RVA: 0x230B238 Offset: 0x230B238 VA: 0x230B238
	private void get_pixelRect_Injected(out Rect ret) { }

	// RVA: 0x230B2E0 Offset: 0x230B2E0 VA: 0x230B2E0
	private void set_pixelRect_Injected(ref Rect value) { }

	// RVA: 0x230B4A8 Offset: 0x230B4A8 VA: 0x230B4A8
	private void get_worldToCameraMatrix_Injected(out Matrix4x4 ret) { }

	// RVA: 0x230B548 Offset: 0x230B548 VA: 0x230B548
	private void set_worldToCameraMatrix_Injected(ref Matrix4x4 value) { }

	// RVA: 0x230B610 Offset: 0x230B610 VA: 0x230B610
	private void get_projectionMatrix_Injected(out Matrix4x4 ret) { }

	// RVA: 0x230B6B0 Offset: 0x230B6B0 VA: 0x230B6B0
	private void set_projectionMatrix_Injected(ref Matrix4x4 value) { }

	// RVA: 0x230B778 Offset: 0x230B778 VA: 0x230B778
	private void get_nonJitteredProjectionMatrix_Injected(out Matrix4x4 ret) { }

	// RVA: 0x230B8C4 Offset: 0x230B8C4 VA: 0x230B8C4
	private void WorldToScreenPoint_Injected(ref Vector3 position, Camera.MonoOrStereoscopicEye eye, out Vector3 ret) { }

	// RVA: 0x230B9A8 Offset: 0x230B9A8 VA: 0x230B9A8
	private void WorldToViewportPoint_Injected(ref Vector3 position, Camera.MonoOrStereoscopicEye eye, out Vector3 ret) { }

	// RVA: 0x230BA8C Offset: 0x230BA8C VA: 0x230BA8C
	private void ViewportToWorldPoint_Injected(ref Vector3 position, Camera.MonoOrStereoscopicEye eye, out Vector3 ret) { }

	// RVA: 0x230BB70 Offset: 0x230BB70 VA: 0x230BB70
	private void ScreenToWorldPoint_Injected(ref Vector3 position, Camera.MonoOrStereoscopicEye eye, out Vector3 ret) { }

	// RVA: 0x230BC64 Offset: 0x230BC64 VA: 0x230BC64
	private void ScreenToViewportPoint_Injected(ref Vector3 position, out Vector3 ret) { }

	// RVA: 0x230BD40 Offset: 0x230BD40 VA: 0x230BD40
	private void ScreenPointToRay_Injected(ref Vector2 pos, Camera.MonoOrStereoscopicEye eye, out Ray ret) { }
}

// Namespace: 
