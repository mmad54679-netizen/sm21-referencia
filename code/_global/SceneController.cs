// namespace: (global)
// kind: class
// source: dump.cs lines 542148-542197

public class SceneController : DontDestroySingleton<SceneController> // TypeDefIndex: 10703
{
	// Fields
	private static bool runOnce; // 0x0
	private bool eventsEnabled; // 0x18
	public EventSystem events; // 0x20
	public StandaloneInputModule input; // 0x28
	public UniversalRenderPipelineAsset menuQuality; // 0x30
	public UniversalRenderPipelineAsset managerSelectQuality; // 0x38
	public UniversalRenderPipelineAsset facilitiesQuality; // 0x40
	public UniversalRenderPipelineAsset stadiumScreenQuality; // 0x48
	public UniversalRenderPipelineAsset matchQuality; // 0x50
	private SceneController.QualitySetting currentQuality; // 0x58
	private bool cameraFound; // 0x5C
	private Camera mainCamera; // 0x60

	// Properties
	public Camera MainCamera { get; }

	// Methods

	// RVA: 0x18FB4E4 Offset: 0x18FB4E4 VA: 0x18FB4E4
	public Camera get_MainCamera() { }

	// RVA: 0x18FB57C Offset: 0x18FB57C VA: 0x18FB57C
	private void Start() { }

	// RVA: 0x18FB618 Offset: 0x18FB618 VA: 0x18FB618
	private void Init() { }

	// RVA: 0x18FB620 Offset: 0x18FB620 VA: 0x18FB620
	private void InitialiseNotifications() { }

	// RVA: 0x18FB628 Offset: 0x18FB628 VA: 0x18FB628
	public void ResetCameraPosition() { }

	// RVA: 0x18FB6B0 Offset: 0x18FB6B0 VA: 0x18FB6B0
	public void ChangeQuality(SceneController.QualitySetting setting) { }

	// RVA: 0x18FB74C Offset: 0x18FB74C VA: 0x18FB74C
	public void SetEventsEnabled(bool enabled) { }

	// RVA: 0x18FB7B0 Offset: 0x18FB7B0 VA: 0x18FB7B0
	public void .ctor() { }

	// RVA: 0x18FB830 Offset: 0x18FB830 VA: 0x18FB830
	private static void .cctor() { }
}

// Namespace: 
