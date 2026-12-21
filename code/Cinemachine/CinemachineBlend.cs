// namespace: Cinemachine
// kind: class
// source: dump.cs lines 358717-358812

public class CinemachineBlend // TypeDefIndex: 6216
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE0A904 Offset: 0xE0A904 VA: 0xE0A904
	private ICinemachineCamera <CamA>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE0A914 Offset: 0xE0A914 VA: 0xE0A914
	private ICinemachineCamera <CamB>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE0A924 Offset: 0xE0A924 VA: 0xE0A924
	private AnimationCurve <BlendCurve>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE0A934 Offset: 0xE0A934 VA: 0xE0A934
	private float <TimeInBlend>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE0A944 Offset: 0xE0A944 VA: 0xE0A944
	private float <Duration>k__BackingField; // 0x2C

	// Properties
	public ICinemachineCamera CamA { get; set; }
	public ICinemachineCamera CamB { get; set; }
	public AnimationCurve BlendCurve { get; set; }
	public float TimeInBlend { get; set; }
	public float BlendWeight { get; }
	public bool IsValid { get; }
	public float Duration { get; set; }
	public bool IsComplete { get; }
	public string Description { get; }
	public CameraState State { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE0CDE8 Offset: 0xE0CDE8 VA: 0xE0CDE8
	// RVA: 0x2280D48 Offset: 0x2280D48 VA: 0x2280D48
	public ICinemachineCamera get_CamA() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CDF8 Offset: 0xE0CDF8 VA: 0xE0CDF8
	// RVA: 0x2280D50 Offset: 0x2280D50 VA: 0x2280D50
	public void set_CamA(ICinemachineCamera value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CE08 Offset: 0xE0CE08 VA: 0xE0CE08
	// RVA: 0x2280D58 Offset: 0x2280D58 VA: 0x2280D58
	public ICinemachineCamera get_CamB() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CE18 Offset: 0xE0CE18 VA: 0xE0CE18
	// RVA: 0x2280D60 Offset: 0x2280D60 VA: 0x2280D60
	public void set_CamB(ICinemachineCamera value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CE28 Offset: 0xE0CE28 VA: 0xE0CE28
	// RVA: 0x2280D68 Offset: 0x2280D68 VA: 0x2280D68
	public AnimationCurve get_BlendCurve() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CE38 Offset: 0xE0CE38 VA: 0xE0CE38
	// RVA: 0x2280D70 Offset: 0x2280D70 VA: 0x2280D70
	public void set_BlendCurve(AnimationCurve value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CE48 Offset: 0xE0CE48 VA: 0xE0CE48
	// RVA: 0x2280D78 Offset: 0x2280D78 VA: 0x2280D78
	public float get_TimeInBlend() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CE58 Offset: 0xE0CE58 VA: 0xE0CE58
	// RVA: 0x2280D80 Offset: 0x2280D80 VA: 0x2280D80
	public void set_TimeInBlend(float value) { }

	// RVA: 0x2280D88 Offset: 0x2280D88 VA: 0x2280D88
	public float get_BlendWeight() { }

	// RVA: 0x227DE1C Offset: 0x227DE1C VA: 0x227DE1C
	public bool get_IsValid() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CE68 Offset: 0xE0CE68 VA: 0xE0CE68
	// RVA: 0x2280E8C Offset: 0x2280E8C VA: 0x2280E8C
	public float get_Duration() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CE78 Offset: 0xE0CE78 VA: 0xE0CE78
	// RVA: 0x2280E94 Offset: 0x2280E94 VA: 0x2280E94
	public void set_Duration(float value) { }

	// RVA: 0x2280E5C Offset: 0x2280E5C VA: 0x2280E5C
	public bool get_IsComplete() { }

	// RVA: 0x227DA78 Offset: 0x227DA78 VA: 0x227DA78
	public string get_Description() { }

	// RVA: 0x2280E9C Offset: 0x2280E9C VA: 0x2280E9C
	public bool Uses(ICinemachineCamera cam) { }

	// RVA: 0x2280FAC Offset: 0x2280FAC VA: 0x2280FAC
	public void .ctor(ICinemachineCamera a, ICinemachineCamera b, AnimationCurve curve, float duration, float t) { }

	// RVA: 0x227DFFC Offset: 0x227DFFC VA: 0x227DFFC
	public void UpdateCameraState(Vector3 worldUp, float deltaTime) { }

	// RVA: 0x227E264 Offset: 0x227E264 VA: 0x227E264
	public CameraState get_State() { }
}

// Namespace: Cinemachine
[DocumentationSortingAttribute] // RVA: 0xE06374 Offset: 0xE06374 VA: 0xE06374
[Serializable]
