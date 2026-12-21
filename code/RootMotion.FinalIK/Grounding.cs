// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 426119-426270

public class Grounding // TypeDefIndex: 7934
{
	// Fields
	[TooltipAttribute] // RVA: 0xE2DDA4 Offset: 0xE2DDA4 VA: 0xE2DDA4
	public LayerMask layers; // 0x10
	[TooltipAttribute] // RVA: 0xE2DDDC Offset: 0xE2DDDC VA: 0xE2DDDC
	public float maxStep; // 0x14
	[TooltipAttribute] // RVA: 0xE2DE14 Offset: 0xE2DE14 VA: 0xE2DE14
	public float heightOffset; // 0x18
	[TooltipAttribute] // RVA: 0xE2DE4C Offset: 0xE2DE4C VA: 0xE2DE4C
	public float footSpeed; // 0x1C
	[TooltipAttribute] // RVA: 0xE2DE84 Offset: 0xE2DE84 VA: 0xE2DE84
	public float footRadius; // 0x20
	[TooltipAttribute] // RVA: 0xE2DEBC Offset: 0xE2DEBC VA: 0xE2DEBC
	[HideInInspector] // RVA: 0xE2DEBC Offset: 0xE2DEBC VA: 0xE2DEBC
	public float footCenterOffset; // 0x24
	[TooltipAttribute] // RVA: 0xE2DF08 Offset: 0xE2DF08 VA: 0xE2DF08
	public float prediction; // 0x28
	[TooltipAttribute] // RVA: 0xE2DF40 Offset: 0xE2DF40 VA: 0xE2DF40
	[RangeAttribute] // RVA: 0xE2DF40 Offset: 0xE2DF40 VA: 0xE2DF40
	public float footRotationWeight; // 0x2C
	[TooltipAttribute] // RVA: 0xE2DF94 Offset: 0xE2DF94 VA: 0xE2DF94
	public float footRotationSpeed; // 0x30
	[TooltipAttribute] // RVA: 0xE2DFCC Offset: 0xE2DFCC VA: 0xE2DFCC
	[RangeAttribute] // RVA: 0xE2DFCC Offset: 0xE2DFCC VA: 0xE2DFCC
	public float maxFootRotationAngle; // 0x34
	[TooltipAttribute] // RVA: 0xE2E024 Offset: 0xE2E024 VA: 0xE2E024
	public bool rotateSolver; // 0x38
	[TooltipAttribute] // RVA: 0xE2E05C Offset: 0xE2E05C VA: 0xE2E05C
	public float pelvisSpeed; // 0x3C
	[TooltipAttribute] // RVA: 0xE2E094 Offset: 0xE2E094 VA: 0xE2E094
	[RangeAttribute] // RVA: 0xE2E094 Offset: 0xE2E094 VA: 0xE2E094
	public float pelvisDamper; // 0x40
	[TooltipAttribute] // RVA: 0xE2E0E8 Offset: 0xE2E0E8 VA: 0xE2E0E8
	public float lowerPelvisWeight; // 0x44
	[TooltipAttribute] // RVA: 0xE2E120 Offset: 0xE2E120 VA: 0xE2E120
	public float liftPelvisWeight; // 0x48
	[TooltipAttribute] // RVA: 0xE2E158 Offset: 0xE2E158 VA: 0xE2E158
	public float rootSphereCastRadius; // 0x4C
	[TooltipAttribute] // RVA: 0xE2E190 Offset: 0xE2E190 VA: 0xE2E190
	public bool overstepFallsDown; // 0x50
	[TooltipAttribute] // RVA: 0xE2E1C8 Offset: 0xE2E1C8 VA: 0xE2E1C8
	public Grounding.Quality quality; // 0x54
	[CompilerGeneratedAttribute] // RVA: 0xE2E200 Offset: 0xE2E200 VA: 0xE2E200
	private Grounding.Leg[] <legs>k__BackingField; // 0x58
	[CompilerGeneratedAttribute] // RVA: 0xE2E210 Offset: 0xE2E210 VA: 0xE2E210
	private Grounding.Pelvis <pelvis>k__BackingField; // 0x60
	[CompilerGeneratedAttribute] // RVA: 0xE2E220 Offset: 0xE2E220 VA: 0xE2E220
	private bool <isGrounded>k__BackingField; // 0x68
	[CompilerGeneratedAttribute] // RVA: 0xE2E230 Offset: 0xE2E230 VA: 0xE2E230
	private Transform <root>k__BackingField; // 0x70
	[CompilerGeneratedAttribute] // RVA: 0xE2E240 Offset: 0xE2E240 VA: 0xE2E240
	private RaycastHit <rootHit>k__BackingField; // 0x78
	private bool initiated; // 0xA4

	// Properties
	public Grounding.Leg[] legs { get; set; }
	public Grounding.Pelvis pelvis { get; set; }
	public bool isGrounded { get; set; }
	public Transform root { get; set; }
	public RaycastHit rootHit { get; set; }
	public bool rootGrounded { get; }
	public Vector3 up { get; }
	private bool useRootRotation { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE35260 Offset: 0xE35260 VA: 0xE35260
	// RVA: 0x235419C Offset: 0x235419C VA: 0x235419C
	public Grounding.Leg[] get_legs() { }

	[CompilerGeneratedAttribute] // RVA: 0xE35270 Offset: 0xE35270 VA: 0xE35270
	// RVA: 0x23541A4 Offset: 0x23541A4 VA: 0x23541A4
	private void set_legs(Grounding.Leg[] value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE35280 Offset: 0xE35280 VA: 0xE35280
	// RVA: 0x23541AC Offset: 0x23541AC VA: 0x23541AC
	public Grounding.Pelvis get_pelvis() { }

	[CompilerGeneratedAttribute] // RVA: 0xE35290 Offset: 0xE35290 VA: 0xE35290
	// RVA: 0x23541B4 Offset: 0x23541B4 VA: 0x23541B4
	private void set_pelvis(Grounding.Pelvis value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE352A0 Offset: 0xE352A0 VA: 0xE352A0
	// RVA: 0x23541BC Offset: 0x23541BC VA: 0x23541BC
	public bool get_isGrounded() { }

	[CompilerGeneratedAttribute] // RVA: 0xE352B0 Offset: 0xE352B0 VA: 0xE352B0
	// RVA: 0x23541C4 Offset: 0x23541C4 VA: 0x23541C4
	private void set_isGrounded(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE352C0 Offset: 0xE352C0 VA: 0xE352C0
	// RVA: 0x23541D0 Offset: 0x23541D0 VA: 0x23541D0
	public Transform get_root() { }

	[CompilerGeneratedAttribute] // RVA: 0xE352D0 Offset: 0xE352D0 VA: 0xE352D0
	// RVA: 0x23541D8 Offset: 0x23541D8 VA: 0x23541D8
	private void set_root(Transform value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE352E0 Offset: 0xE352E0 VA: 0xE352E0
	// RVA: 0x23541E0 Offset: 0x23541E0 VA: 0x23541E0
	public RaycastHit get_rootHit() { }

	[CompilerGeneratedAttribute] // RVA: 0xE352F0 Offset: 0xE352F0 VA: 0xE352F0
	// RVA: 0x23541F8 Offset: 0x23541F8 VA: 0x23541F8
	private void set_rootHit(RaycastHit value) { }

	// RVA: 0x2354218 Offset: 0x2354218 VA: 0x2354218
	public bool get_rootGrounded() { }

	// RVA: 0x235426C Offset: 0x235426C VA: 0x235426C
	public RaycastHit GetRootHit(float maxDistanceMlp = 10) { }

	// RVA: 0x235464C Offset: 0x235464C VA: 0x235464C
	public bool IsValid(ref string errorMessage) { }

	// RVA: 0x234DCBC Offset: 0x234DCBC VA: 0x234DCBC
	public void Initiate(Transform root, Transform[] feet) { }

	// RVA: 0x234E4BC Offset: 0x234E4BC VA: 0x234E4BC
	public void Update() { }

	// RVA: 0x2350314 Offset: 0x2350314 VA: 0x2350314
	public Vector3 GetLegsPlaneNormal() { }

	// RVA: 0x234D820 Offset: 0x234D820 VA: 0x234D820
	public void Reset() { }

	// RVA: 0x23548CC Offset: 0x23548CC VA: 0x23548CC
	public void LogWarning(string message) { }

	// RVA: 0x234E7F8 Offset: 0x234E7F8 VA: 0x234E7F8
	public Vector3 get_up() { }

	// RVA: 0x23555F4 Offset: 0x23555F4 VA: 0x23555F4
	public float GetVerticalOffset(Vector3 p1, Vector3 p2) { }

	// RVA: 0x235575C Offset: 0x235575C VA: 0x235575C
	public Vector3 Flatten(Vector3 v) { }

	// RVA: 0x2355524 Offset: 0x2355524 VA: 0x2355524
	private bool get_useRootRotation() { }

	// RVA: 0x2355860 Offset: 0x2355860 VA: 0x2355860
	public Vector3 GetFootCenterOffset() { }

	// RVA: 0x234D460 Offset: 0x234D460 VA: 0x234D460
	public void .ctor() { }
}

// Namespace: 
[Serializable]
