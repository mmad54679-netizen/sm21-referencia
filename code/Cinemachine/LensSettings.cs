// namespace: Cinemachine
// kind: struct
// source: dump.cs lines 360024-360106

public struct LensSettings // TypeDefIndex: 6252
{
	// Fields
	public static LensSettings Default; // 0x0
	[RangeAttribute] // RVA: 0xE0AEE8 Offset: 0xE0AEE8 VA: 0xE0AEE8
	[TooltipAttribute] // RVA: 0xE0AEE8 Offset: 0xE0AEE8 VA: 0xE0AEE8
	public float FieldOfView; // 0x0
	[TooltipAttribute] // RVA: 0xE0AF40 Offset: 0xE0AF40 VA: 0xE0AF40
	public float OrthographicSize; // 0x4
	[TooltipAttribute] // RVA: 0xE0AF78 Offset: 0xE0AF78 VA: 0xE0AF78
	public float NearClipPlane; // 0x8
	[TooltipAttribute] // RVA: 0xE0AFB0 Offset: 0xE0AFB0 VA: 0xE0AFB0
	public float FarClipPlane; // 0xC
	[RangeAttribute] // RVA: 0xE0AFE8 Offset: 0xE0AFE8 VA: 0xE0AFE8
	[TooltipAttribute] // RVA: 0xE0AFE8 Offset: 0xE0AFE8 VA: 0xE0AFE8
	public float Dutch; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE0B044 Offset: 0xE0B044 VA: 0xE0B044
	private bool <Orthographic>k__BackingField; // 0x14
	[CompilerGeneratedAttribute] // RVA: 0xE0B054 Offset: 0xE0B054 VA: 0xE0B054
	private Vector2 <SensorSize>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE0B064 Offset: 0xE0B064 VA: 0xE0B064
	private bool <IsPhysicalCamera>k__BackingField; // 0x20
	public Vector2 LensShift; // 0x24

	// Properties
	public bool Orthographic { get; set; }
	public Vector2 SensorSize { get; set; }
	public float Aspect { get; }
	public bool IsPhysicalCamera { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE0D058 Offset: 0xE0D058 VA: 0xE0D058
	// RVA: 0xF5E970 Offset: 0xF5E970 VA: 0xF5E970
	public bool get_Orthographic() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0D068 Offset: 0xE0D068 VA: 0xE0D068
	// RVA: 0xF5E978 Offset: 0xF5E978 VA: 0xF5E978
	public void set_Orthographic(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0D078 Offset: 0xE0D078 VA: 0xE0D078
	// RVA: 0xF5E984 Offset: 0xF5E984 VA: 0xF5E984
	public Vector2 get_SensorSize() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0D088 Offset: 0xE0D088 VA: 0xE0D088
	// RVA: 0xF5E98C Offset: 0xF5E98C VA: 0xF5E98C
	public void set_SensorSize(Vector2 value) { }

	// RVA: 0xF5E994 Offset: 0xF5E994 VA: 0xF5E994
	public float get_Aspect() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0D098 Offset: 0xE0D098 VA: 0xE0D098
	// RVA: 0xF5E9AC Offset: 0xF5E9AC VA: 0xF5E9AC
	public bool get_IsPhysicalCamera() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0D0A8 Offset: 0xE0D0A8 VA: 0xE0D0A8
	// RVA: 0xF5E9B4 Offset: 0xF5E9B4 VA: 0xF5E9B4
	public void set_IsPhysicalCamera(bool value) { }

	// RVA: 0x27F1CF4 Offset: 0x27F1CF4 VA: 0x27F1CF4
	public static LensSettings FromCamera(Camera fromCamera) { }

	// RVA: 0xF5E9C0 Offset: 0xF5E9C0 VA: 0xF5E9C0
	public void SnapshotCameraReadOnlyProperties(Camera camera) { }

	// RVA: 0xF5E9C8 Offset: 0xF5E9C8 VA: 0xF5E9C8
	public void SnapshotCameraReadOnlyProperties(ref LensSettings lens) { }

	// RVA: 0xF5E9D0 Offset: 0xF5E9D0 VA: 0xF5E9D0
	public void .ctor(float fov, float orthographicSize, float nearClip, float farClip, float dutch) { }

	// RVA: 0x27F1EE8 Offset: 0x27F1EE8 VA: 0x27F1EE8
	public static LensSettings Lerp(LensSettings lensA, LensSettings lensB, float t) { }

	// RVA: 0xF5E9EC Offset: 0xF5E9EC VA: 0xF5E9EC
	public void Validate() { }

	// RVA: 0x27F20BC Offset: 0x27F20BC VA: 0x27F20BC
	private static void .cctor() { }
}

// Namespace: Cinemachine
[DocumentationSortingAttribute] // RVA: 0xE063FC Offset: 0xE063FC VA: 0xE063FC
