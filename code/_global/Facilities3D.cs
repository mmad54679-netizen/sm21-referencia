// namespace: (global)
// kind: class
// source: dump.cs lines 528681-528837

public class Facilities3D : MonoBehaviour // TypeDefIndex: 10362
{
	// Fields
	public FacilitiesOverviewScreen overviewScreen; // 0x18
	public GameObject origin; // 0x20
	private Vector3 defaultOriginRotation; // 0x28
	public Camera cameraRef; // 0x38
	public Camera overlayCameraRef; // 0x40
	public Transform cameraTransform; // 0x48
	public GameObject facilityLabels; // 0x50
	public float rotation; // 0x58
	public float northStandRotationOffset; // 0x5C
	private float targetRotation; // 0x60
	private float rotationDelta; // 0x64
	private float acceleration; // 0x68
	public const float maxSpeed = 0.3;
	private const int swipeLimit = 30;
	private float sensitivity; // 0x6C
	public Vector2 prevMousePos; // 0x70
	private Vector2 startMousePos; // 0x78
	public Vector2 mouseDelta; // 0x80
	private bool isSwiping; // 0x88
	public bool isModalActive; // 0x89
	private bool needsSmoothing; // 0x8A
	private bool needsSnapping; // 0x8B
	public float moveTime; // 0x8C
	public float zoomSpeed; // 0x90
	public float curZoom; // 0x94
	public float zoomCap; // 0x98
	public float zoomDist; // 0x9C
	public bool needsReset; // 0xA0
	public bool enableZoom; // 0xA1
	private bool movingCamera; // 0xA2
	private float cameraLerp; // 0xA4
	private float cameraLerpPow; // 0xA8
	private float cameraLerpRot; // 0xAC
	private float lerpPow; // 0xB0
	private float lerpRot; // 0xB4
	private float lerpRotOverview; // 0xB8
	public AnimationCurve lerpCurvePosition; // 0xC0
	public AnimationCurve lerpCurveRotation; // 0xC8
	public AnimationCurve lerpCurveOverview; // 0xD0
	public Camera[] cameraLocations; // 0xD8
	public FacilitySection.Type currentFacility; // 0xE0
	public FacilitySection.Type nextFacility; // 0xE4
	private Vector3 lerpStartPos; // 0xE8
	private Vector3 lerpEndPos; // 0xF4
	private Quaternion lerpStartRot; // 0x100
	private Quaternion lerpEndRot; // 0x110
	private float lerpStartFOV; // 0x120
	private float lerpEndFOV; // 0x124
	private Vector3 hitPos; // 0x128
	public bool hasHitPos; // 0x134
	public float offsetX; // 0x138
	public float offsetZ; // 0x13C
	private RaycastHit hit; // 0x140
	public float mouseWheelMod; // 0x16C
	public float prevMouseWheelMod; // 0x170
	private bool isZooming; // 0x174
	private bool lockGamecanvas; // 0x175
	private StadiumGenerator.StadiumPos stadiumTarget; // 0x178
	public GameObject trees; // 0x180
	public GameObject extraBuildings; // 0x188
	private float delayAfterInhibiting; // 0x190

	// Properties
	public bool PreventScreenChange { get; }
	private bool ChangingFacility { get; }

	// Methods

	// RVA: 0x16D3178 Offset: 0x16D3178 VA: 0x16D3178
	public bool get_PreventScreenChange() { }

	// RVA: 0x16D3180 Offset: 0x16D3180 VA: 0x16D3180
	private bool get_ChangingFacility() { }

	// RVA: 0x16D3190 Offset: 0x16D3190 VA: 0x16D3190
	private void Awake() { }

	// RVA: 0x16D31D4 Offset: 0x16D31D4 VA: 0x16D31D4
	private void Start() { }

	// RVA: 0x16D32D0 Offset: 0x16D32D0 VA: 0x16D32D0
	public void TranslateHeadings() { }

	// RVA: 0x16D3584 Offset: 0x16D3584 VA: 0x16D3584
	public void SetStadiumExtraLevels(int level) { }

	// RVA: 0x16D37E8 Offset: 0x16D37E8 VA: 0x16D37E8
	public void SetStadiumExtras() { }

	// RVA: 0x16CEA00 Offset: 0x16CEA00 VA: 0x16CEA00
	public void CheckForUpdatedModels() { }

	// RVA: 0x16D396C Offset: 0x16D396C VA: 0x16D396C
	public void UpdateHeadings() { }

	// RVA: 0x16D3BC0 Offset: 0x16D3BC0 VA: 0x16D3BC0
	private int GetTreeIDFromSection(FacilitySection section) { }

	// RVA: 0x16D3D30 Offset: 0x16D3D30 VA: 0x16D3D30
	private bool IsNavigationAllowed() { }

	// RVA: 0x16D3DFC Offset: 0x16D3DFC VA: 0x16D3DFC
	private void Update() { }

	// RVA: 0x16D4848 Offset: 0x16D4848 VA: 0x16D4848
	private void MoveCamera() { }

	// RVA: 0x16D51F0 Offset: 0x16D51F0 VA: 0x16D51F0
	private void StartCameraMoving() { }

	// RVA: 0x16D532C Offset: 0x16D532C VA: 0x16D532C
	private void FinishCameraMoving() { }

	// RVA: 0x16D5344 Offset: 0x16D5344 VA: 0x16D5344
	private void SetGameCanvasAsStatic() { }

	[IteratorStateMachineAttribute] // RVA: 0xE5EFF8 Offset: 0xE5EFF8 VA: 0xE5EFF8
	// RVA: 0x16D529C Offset: 0x16D529C VA: 0x16D529C
	private IEnumerator ChangeScreenAfterTime(byte screen, byte options, float seconds) { }

	[IteratorStateMachineAttribute] // RVA: 0xE5F05C Offset: 0xE5F05C VA: 0xE5F05C
	// RVA: 0x16D521C Offset: 0x16D521C VA: 0x16D521C
	private IEnumerator ChangeScreenAfterTime(byte screen, float seconds) { }

	// RVA: 0x16D5660 Offset: 0x16D5660 VA: 0x16D5660
	public void ResetStadiumSettings() { }

	// RVA: 0x16D56EC Offset: 0x16D56EC VA: 0x16D56EC
	public void ResetCamera() { }

	// RVA: 0x16D45F4 Offset: 0x16D45F4 VA: 0x16D45F4
	public void SmoothCameraMovement() { }

	// RVA: 0x16D46EC Offset: 0x16D46EC VA: 0x16D46EC
	public void SnapCameraToStand() { }

	// RVA: 0x16D5854 Offset: 0x16D5854 VA: 0x16D5854
	private void DrawAllRoads() { }

	// RVA: 0x16D457C Offset: 0x16D457C VA: 0x16D457C
	public void ChangeFacility(FacilitySection.Type facility) { }

	// RVA: 0x16D5924 Offset: 0x16D5924 VA: 0x16D5924
	public void InstantlyJumpToPosition(FacilitySection.Type type) { }

	// RVA: 0x16D4524 Offset: 0x16D4524 VA: 0x16D4524
	private void ClampRotation(ref float value) { }

	// RVA: 0x16D5AB4 Offset: 0x16D5AB4 VA: 0x16D5AB4
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3B908 Offset: 0xE3B908 VA: 0xE3B908
