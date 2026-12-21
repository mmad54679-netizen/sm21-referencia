// namespace: UnityEngine.Rendering.Universal
// kind: class
// source: dump.cs lines 344041-344243

public class UniversalAdditionalCameraData : MonoBehaviour, ISerializationCallbackReceiver // TypeDefIndex: 5829
{
	// Fields
	[TooltipAttribute] // RVA: 0xE006E8 Offset: 0xE006E8 VA: 0xE006E8
	[FormerlySerializedAsAttribute] // RVA: 0xE006E8 Offset: 0xE006E8 VA: 0xE006E8
	[SerializeField] // RVA: 0xE006E8 Offset: 0xE006E8 VA: 0xE006E8
	private bool m_RenderShadows; // 0x18
	[TooltipAttribute] // RVA: 0xE00758 Offset: 0xE00758 VA: 0xE00758
	[SerializeField] // RVA: 0xE00758 Offset: 0xE00758 VA: 0xE00758
	private CameraOverrideOption m_RequiresDepthTextureOption; // 0x1C
	[TooltipAttribute] // RVA: 0xE007A4 Offset: 0xE007A4 VA: 0xE007A4
	[SerializeField] // RVA: 0xE007A4 Offset: 0xE007A4 VA: 0xE007A4
	private CameraOverrideOption m_RequiresOpaqueTextureOption; // 0x20
	[SerializeField] // RVA: 0xE007F0 Offset: 0xE007F0 VA: 0xE007F0
	private CameraRenderType m_CameraType; // 0x24
	[SerializeField] // RVA: 0xE00800 Offset: 0xE00800 VA: 0xE00800
	private List<Camera> m_Cameras; // 0x28
	[SerializeField] // RVA: 0xE00810 Offset: 0xE00810 VA: 0xE00810
	private int m_RendererIndex; // 0x30
	[SerializeField] // RVA: 0xE00820 Offset: 0xE00820 VA: 0xE00820
	private LayerMask m_VolumeLayerMask; // 0x34
	[SerializeField] // RVA: 0xE00830 Offset: 0xE00830 VA: 0xE00830
	private Transform m_VolumeTrigger; // 0x38
	[SerializeField] // RVA: 0xE00840 Offset: 0xE00840 VA: 0xE00840
	private bool m_RenderPostProcessing; // 0x40
	[SerializeField] // RVA: 0xE00850 Offset: 0xE00850 VA: 0xE00850
	private AntialiasingMode m_Antialiasing; // 0x44
	[SerializeField] // RVA: 0xE00860 Offset: 0xE00860 VA: 0xE00860
	private AntialiasingQuality m_AntialiasingQuality; // 0x48
	[SerializeField] // RVA: 0xE00870 Offset: 0xE00870 VA: 0xE00870
	private bool m_StopNaN; // 0x4C
	[SerializeField] // RVA: 0xE00880 Offset: 0xE00880 VA: 0xE00880
	private bool m_Dithering; // 0x4D
	[SerializeField] // RVA: 0xE00890 Offset: 0xE00890 VA: 0xE00890
	private bool m_ClearDepth; // 0x4E
	[FormerlySerializedAsAttribute] // RVA: 0xE008A0 Offset: 0xE008A0 VA: 0xE008A0
	[SerializeField] // RVA: 0xE008A0 Offset: 0xE008A0 VA: 0xE008A0
	private bool m_RequiresDepthTexture; // 0x4F
	[FormerlySerializedAsAttribute] // RVA: 0xE008EC Offset: 0xE008EC VA: 0xE008EC
	[SerializeField] // RVA: 0xE008EC Offset: 0xE008EC VA: 0xE008EC
	private bool m_RequiresColorTexture; // 0x50
	[HideInInspector] // RVA: 0xE00938 Offset: 0xE00938 VA: 0xE00938
	[SerializeField] // RVA: 0xE00938 Offset: 0xE00938 VA: 0xE00938
	private float m_Version; // 0x54
	private static UniversalAdditionalCameraData s_DefaultAdditionalCameraData; // 0x0

	// Properties
	public float version { get; }
	internal static UniversalAdditionalCameraData defaultAdditionalCameraData { get; }
	public bool renderShadows { get; set; }
	public CameraOverrideOption requiresDepthOption { get; set; }
	public CameraOverrideOption requiresColorOption { get; set; }
	public CameraRenderType renderType { get; set; }
	[ObsoleteAttribute] // RVA: 0xE01FE8 Offset: 0xE01FE8 VA: 0xE01FE8
	[EditorBrowsableAttribute] // RVA: 0xE01FE8 Offset: 0xE01FE8 VA: 0xE01FE8
	public CameraOutput cameraOutput { get; set; }
	[ObsoleteAttribute] // RVA: 0xE02038 Offset: 0xE02038 VA: 0xE02038
	[EditorBrowsableAttribute] // RVA: 0xE02038 Offset: 0xE02038 VA: 0xE02038
	public List<Camera> cameras { get; }
	public List<Camera> cameraStack { get; }
	public bool clearDepth { get; }
	public bool requiresDepthTexture { get; set; }
	public bool requiresColorTexture { get; set; }
	public ScriptableRenderer scriptableRenderer { get; }
	public LayerMask volumeLayerMask { get; set; }
	public Transform volumeTrigger { get; set; }
	public bool renderPostProcessing { get; set; }
	public AntialiasingMode antialiasing { get; set; }
	public AntialiasingQuality antialiasingQuality { get; set; }
	public bool stopNaN { get; set; }
	public bool dithering { get; set; }

	// Methods

	// RVA: 0x229CBB8 Offset: 0x229CBB8 VA: 0x229CBB8
	public float get_version() { }

	// RVA: 0x229CBC0 Offset: 0x229CBC0 VA: 0x229CBC0
	internal static UniversalAdditionalCameraData get_defaultAdditionalCameraData() { }

	// RVA: 0x229CD6C Offset: 0x229CD6C VA: 0x229CD6C
	public bool get_renderShadows() { }

	// RVA: 0x229CD74 Offset: 0x229CD74 VA: 0x229CD74
	public void set_renderShadows(bool value) { }

	// RVA: 0x229CD80 Offset: 0x229CD80 VA: 0x229CD80
	public CameraOverrideOption get_requiresDepthOption() { }

	// RVA: 0x229CD88 Offset: 0x229CD88 VA: 0x229CD88
	public void set_requiresDepthOption(CameraOverrideOption value) { }

	// RVA: 0x229CD90 Offset: 0x229CD90 VA: 0x229CD90
	public CameraOverrideOption get_requiresColorOption() { }

	// RVA: 0x229CD98 Offset: 0x229CD98 VA: 0x229CD98
	public void set_requiresColorOption(CameraOverrideOption value) { }

	// RVA: 0x229CDA0 Offset: 0x229CDA0 VA: 0x229CDA0
	public CameraRenderType get_renderType() { }

	// RVA: 0x229CDA8 Offset: 0x229CDA8 VA: 0x229CDA8
	public void set_renderType(CameraRenderType value) { }

	// RVA: 0x229CDB0 Offset: 0x229CDB0 VA: 0x229CDB0
	public CameraOutput get_cameraOutput() { }

	// RVA: 0x229CE78 Offset: 0x229CE78 VA: 0x229CE78
	public void set_cameraOutput(CameraOutput value) { }

	[ObsoleteAttribute] // RVA: 0xE01D10 Offset: 0xE01D10 VA: 0xE01D10
	[EditorBrowsableAttribute] // RVA: 0xE01D10 Offset: 0xE01D10 VA: 0xE01D10
	// RVA: 0x229CE7C Offset: 0x229CE7C VA: 0x229CE7C
	public void AddCamera(Camera camera) { }

	// RVA: 0x229CEE4 Offset: 0x229CEE4 VA: 0x229CEE4
	public List<Camera> get_cameras() { }

	// RVA: 0x229CEE8 Offset: 0x229CEE8 VA: 0x229CEE8
	public List<Camera> get_cameraStack() { }

	// RVA: 0x229D0C0 Offset: 0x229D0C0 VA: 0x229D0C0
	public bool get_clearDepth() { }

	// RVA: 0x229D0C8 Offset: 0x229D0C8 VA: 0x229D0C8
	public bool get_requiresDepthTexture() { }

	// RVA: 0x229D1DC Offset: 0x229D1DC VA: 0x229D1DC
	public void set_requiresDepthTexture(bool value) { }

	// RVA: 0x229D1F8 Offset: 0x229D1F8 VA: 0x229D1F8
	public bool get_requiresColorTexture() { }

	// RVA: 0x229D288 Offset: 0x229D288 VA: 0x229D288
	public void set_requiresColorTexture(bool value) { }

	// RVA: 0x229D050 Offset: 0x229D050 VA: 0x229D050
	public ScriptableRenderer get_scriptableRenderer() { }

	// RVA: 0x229D508 Offset: 0x229D508 VA: 0x229D508
	public void SetRenderer(int index) { }

	// RVA: 0x229D510 Offset: 0x229D510 VA: 0x229D510
	public LayerMask get_volumeLayerMask() { }

	// RVA: 0x229D518 Offset: 0x229D518 VA: 0x229D518
	public void set_volumeLayerMask(LayerMask value) { }

	// RVA: 0x229D520 Offset: 0x229D520 VA: 0x229D520
	public Transform get_volumeTrigger() { }

	// RVA: 0x229D528 Offset: 0x229D528 VA: 0x229D528
	public void set_volumeTrigger(Transform value) { }

	// RVA: 0x229D530 Offset: 0x229D530 VA: 0x229D530
	public bool get_renderPostProcessing() { }

	// RVA: 0x229D538 Offset: 0x229D538 VA: 0x229D538
	public void set_renderPostProcessing(bool value) { }

	// RVA: 0x229D544 Offset: 0x229D544 VA: 0x229D544
	public AntialiasingMode get_antialiasing() { }

	// RVA: 0x229D54C Offset: 0x229D54C VA: 0x229D54C
	public void set_antialiasing(AntialiasingMode value) { }

	// RVA: 0x229D554 Offset: 0x229D554 VA: 0x229D554
	public AntialiasingQuality get_antialiasingQuality() { }

	// RVA: 0x229D55C Offset: 0x229D55C VA: 0x229D55C
	public void set_antialiasingQuality(AntialiasingQuality value) { }

	// RVA: 0x229D564 Offset: 0x229D564 VA: 0x229D564
	public bool get_stopNaN() { }

	// RVA: 0x229D56C Offset: 0x229D56C VA: 0x229D56C
	public void set_stopNaN(bool value) { }

	// RVA: 0x229D578 Offset: 0x229D578 VA: 0x229D578
	public bool get_dithering() { }

	// RVA: 0x229D580 Offset: 0x229D580 VA: 0x229D580
	public void set_dithering(bool value) { }

	// RVA: 0x229D58C Offset: 0x229D58C VA: 0x229D58C Slot: 4
	public void OnBeforeSerialize() { }

	// RVA: 0x229D590 Offset: 0x229D590 VA: 0x229D590 Slot: 5
	public void OnAfterDeserialize() { }

	// RVA: 0x229D5B0 Offset: 0x229D5B0 VA: 0x229D5B0
	public void OnDrawGizmos() { }

	// RVA: 0x229CCB8 Offset: 0x229CCB8 VA: 0x229CCB8
	public void .ctor() { }

	// RVA: 0x229D754 Offset: 0x229D754 VA: 0x229D754
	private static void .cctor() { }
}

// Namespace: UnityEngine.Rendering.Universal
[DisallowMultipleComponent] // RVA: 0xDFECCC Offset: 0xDFECCC VA: 0xDFECCC
[RequireComponent] // RVA: 0xDFECCC Offset: 0xDFECCC VA: 0xDFECCC
