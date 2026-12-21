// namespace: Cinemachine
// kind: struct
// source: dump.cs lines 358500-358687

public struct CameraState // TypeDefIndex: 6213
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE0A854 Offset: 0xE0A854 VA: 0xE0A854
	private LensSettings <Lens>k__BackingField; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xE0A864 Offset: 0xE0A864 VA: 0xE0A864
	private Vector3 <ReferenceUp>k__BackingField; // 0x2C
	[CompilerGeneratedAttribute] // RVA: 0xE0A874 Offset: 0xE0A874 VA: 0xE0A874
	private Vector3 <ReferenceLookAt>k__BackingField; // 0x38
	public static Vector3 kNoPoint; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xE0A884 Offset: 0xE0A884 VA: 0xE0A884
	private Vector3 <RawPosition>k__BackingField; // 0x44
	[CompilerGeneratedAttribute] // RVA: 0xE0A894 Offset: 0xE0A894 VA: 0xE0A894
	private Quaternion <RawOrientation>k__BackingField; // 0x50
	[CompilerGeneratedAttribute] // RVA: 0xE0A8A4 Offset: 0xE0A8A4 VA: 0xE0A8A4
	private Vector3 <PositionDampingBypass>k__BackingField; // 0x60
	[CompilerGeneratedAttribute] // RVA: 0xE0A8B4 Offset: 0xE0A8B4 VA: 0xE0A8B4
	private float <ShotQuality>k__BackingField; // 0x6C
	[CompilerGeneratedAttribute] // RVA: 0xE0A8C4 Offset: 0xE0A8C4 VA: 0xE0A8C4
	private Vector3 <PositionCorrection>k__BackingField; // 0x70
	[CompilerGeneratedAttribute] // RVA: 0xE0A8D4 Offset: 0xE0A8D4 VA: 0xE0A8D4
	private Quaternion <OrientationCorrection>k__BackingField; // 0x7C
	[CompilerGeneratedAttribute] // RVA: 0xE0A8E4 Offset: 0xE0A8E4 VA: 0xE0A8E4
	private CameraState.BlendHintValue <BlendHint>k__BackingField; // 0x8C
	private CameraState.CustomBlendable mCustom0; // 0x90
	private CameraState.CustomBlendable mCustom1; // 0xA0
	private CameraState.CustomBlendable mCustom2; // 0xB0
	private CameraState.CustomBlendable mCustom3; // 0xC0
	private List<CameraState.CustomBlendable> m_CustomOverflow; // 0xD0
	[CompilerGeneratedAttribute] // RVA: 0xE0A8F4 Offset: 0xE0A8F4 VA: 0xE0A8F4
	private int <NumCustomBlendables>k__BackingField; // 0xD8

	// Properties
	public LensSettings Lens { get; set; }
	public Vector3 ReferenceUp { get; set; }
	public Vector3 ReferenceLookAt { get; set; }
	public bool HasLookAt { get; }
	public Vector3 RawPosition { get; set; }
	public Quaternion RawOrientation { get; set; }
	public Vector3 PositionDampingBypass { get; set; }
	public float ShotQuality { get; set; }
	public Vector3 PositionCorrection { get; set; }
	public Quaternion OrientationCorrection { get; set; }
	public Vector3 CorrectedPosition { get; }
	public Quaternion CorrectedOrientation { get; }
	public Vector3 FinalPosition { get; }
	public Quaternion FinalOrientation { get; }
	public CameraState.BlendHintValue BlendHint { get; set; }
	public static CameraState Default { get; }
	public int NumCustomBlendables { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE0CC88 Offset: 0xE0CC88 VA: 0xE0CC88
	// RVA: 0xF53490 Offset: 0xF53490 VA: 0xF53490
	public LensSettings get_Lens() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CC98 Offset: 0xE0CC98 VA: 0xE0CC98
	// RVA: 0xF534A4 Offset: 0xF534A4 VA: 0xF534A4
	public void set_Lens(LensSettings value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CCA8 Offset: 0xE0CCA8 VA: 0xE0CCA8
	// RVA: 0xF534C0 Offset: 0xF534C0 VA: 0xF534C0
	public Vector3 get_ReferenceUp() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CCB8 Offset: 0xE0CCB8 VA: 0xE0CCB8
	// RVA: 0xF534CC Offset: 0xF534CC VA: 0xF534CC
	public void set_ReferenceUp(Vector3 value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CCC8 Offset: 0xE0CCC8 VA: 0xE0CCC8
	// RVA: 0xF534D8 Offset: 0xF534D8 VA: 0xF534D8
	public Vector3 get_ReferenceLookAt() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CCD8 Offset: 0xE0CCD8 VA: 0xE0CCD8
	// RVA: 0xF534E4 Offset: 0xF534E4 VA: 0xF534E4
	public void set_ReferenceLookAt(Vector3 value) { }

	// RVA: 0xF534F0 Offset: 0xF534F0 VA: 0xF534F0
	public bool get_HasLookAt() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CCE8 Offset: 0xE0CCE8 VA: 0xE0CCE8
	// RVA: 0xF534F8 Offset: 0xF534F8 VA: 0xF534F8
	public Vector3 get_RawPosition() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CCF8 Offset: 0xE0CCF8 VA: 0xE0CCF8
	// RVA: 0xF53504 Offset: 0xF53504 VA: 0xF53504
	public void set_RawPosition(Vector3 value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CD08 Offset: 0xE0CD08 VA: 0xE0CD08
	// RVA: 0xF53510 Offset: 0xF53510 VA: 0xF53510
	public Quaternion get_RawOrientation() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CD18 Offset: 0xE0CD18 VA: 0xE0CD18
	// RVA: 0xF5351C Offset: 0xF5351C VA: 0xF5351C
	public void set_RawOrientation(Quaternion value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CD28 Offset: 0xE0CD28 VA: 0xE0CD28
	// RVA: 0xF53528 Offset: 0xF53528 VA: 0xF53528
	public Vector3 get_PositionDampingBypass() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CD38 Offset: 0xE0CD38 VA: 0xE0CD38
	// RVA: 0xF53534 Offset: 0xF53534 VA: 0xF53534
	public void set_PositionDampingBypass(Vector3 value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CD48 Offset: 0xE0CD48 VA: 0xE0CD48
	// RVA: 0xF53540 Offset: 0xF53540 VA: 0xF53540
	public float get_ShotQuality() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CD58 Offset: 0xE0CD58 VA: 0xE0CD58
	// RVA: 0xF53548 Offset: 0xF53548 VA: 0xF53548
	public void set_ShotQuality(float value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CD68 Offset: 0xE0CD68 VA: 0xE0CD68
	// RVA: 0xF53550 Offset: 0xF53550 VA: 0xF53550
	public Vector3 get_PositionCorrection() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CD78 Offset: 0xE0CD78 VA: 0xE0CD78
	// RVA: 0xF5355C Offset: 0xF5355C VA: 0xF5355C
	public void set_PositionCorrection(Vector3 value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CD88 Offset: 0xE0CD88 VA: 0xE0CD88
	// RVA: 0xF53568 Offset: 0xF53568 VA: 0xF53568
	public Quaternion get_OrientationCorrection() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CD98 Offset: 0xE0CD98 VA: 0xE0CD98
	// RVA: 0xF53574 Offset: 0xF53574 VA: 0xF53574
	public void set_OrientationCorrection(Quaternion value) { }

	// RVA: 0xF53580 Offset: 0xF53580 VA: 0xF53580
	public Vector3 get_CorrectedPosition() { }

	// RVA: 0xF53588 Offset: 0xF53588 VA: 0xF53588
	public Quaternion get_CorrectedOrientation() { }

	// RVA: 0xF53590 Offset: 0xF53590 VA: 0xF53590
	public Vector3 get_FinalPosition() { }

	// RVA: 0xF53598 Offset: 0xF53598 VA: 0xF53598
	public Quaternion get_FinalOrientation() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CDA8 Offset: 0xE0CDA8 VA: 0xE0CDA8
	// RVA: 0xF535A0 Offset: 0xF535A0 VA: 0xF535A0
	public CameraState.BlendHintValue get_BlendHint() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CDB8 Offset: 0xE0CDB8 VA: 0xE0CDB8
	// RVA: 0xF535A8 Offset: 0xF535A8 VA: 0xF535A8
	public void set_BlendHint(CameraState.BlendHintValue value) { }

	// RVA: 0x227EB74 Offset: 0x227EB74 VA: 0x227EB74
	public static CameraState get_Default() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CDC8 Offset: 0xE0CDC8 VA: 0xE0CDC8
	// RVA: 0xF535B0 Offset: 0xF535B0 VA: 0xF535B0
	public int get_NumCustomBlendables() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CDD8 Offset: 0xE0CDD8 VA: 0xE0CDD8
	// RVA: 0xF535B8 Offset: 0xF535B8 VA: 0xF535B8
	private void set_NumCustomBlendables(int value) { }

	// RVA: 0xF535C0 Offset: 0xF535C0 VA: 0xF535C0
	public CameraState.CustomBlendable GetCustomBlendable(int index) { }

	// RVA: 0xF535C8 Offset: 0xF535C8 VA: 0xF535C8
	private int FindCustomBlendable(Object custom) { }

	// RVA: 0xF535D0 Offset: 0xF535D0 VA: 0xF535D0
	public void AddCustomBlendable(CameraState.CustomBlendable b) { }

	// RVA: 0x227F1CC Offset: 0x227F1CC VA: 0x227F1CC
	public static CameraState Lerp(CameraState stateA, CameraState stateB, float t) { }

	// RVA: 0x2280168 Offset: 0x2280168 VA: 0x2280168
	private static float InterpolateFOV(float fovA, float fovB, float dA, float dB, float t) { }

	// RVA: 0x22800E4 Offset: 0x22800E4 VA: 0x22800E4
	private static Vector3 ApplyPosBlendHint(Vector3 posA, CameraState.BlendHintValue hintA, Vector3 posB, CameraState.BlendHintValue hintB, Vector3 original, Vector3 blended) { }

	// RVA: 0x2280124 Offset: 0x2280124 VA: 0x2280124
	private static Quaternion ApplyRotBlendHint(Quaternion rotA, CameraState.BlendHintValue hintA, Quaternion rotB, CameraState.BlendHintValue hintB, Quaternion original, Quaternion blended) { }

	// RVA: 0xF535D8 Offset: 0xF535D8 VA: 0xF535D8
	private Vector3 InterpolatePosition(Vector3 posA, Vector3 pivotA, Vector3 posB, Vector3 pivotB, float t) { }

	// RVA: 0x2280644 Offset: 0x2280644 VA: 0x2280644
	private static void .cctor() { }
}

// Namespace: 
