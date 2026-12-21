// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 430103-430147

public class TwistRelaxer : MonoBehaviour // TypeDefIndex: 8002
{
	// Fields
	public IK ik; // 0x18
	[TooltipAttribute] // RVA: 0xE2EF88 Offset: 0xE2EF88 VA: 0xE2EF88
	public Transform parent; // 0x20
	[TooltipAttribute] // RVA: 0xE2EFC0 Offset: 0xE2EFC0 VA: 0xE2EFC0
	public Transform child; // 0x28
	[TooltipAttribute] // RVA: 0xE2EFF8 Offset: 0xE2EFF8 VA: 0xE2EFF8
	[RangeAttribute] // RVA: 0xE2EFF8 Offset: 0xE2EFF8 VA: 0xE2EFF8
	public float weight; // 0x30
	[TooltipAttribute] // RVA: 0xE2F04C Offset: 0xE2F04C VA: 0xE2F04C
	[RangeAttribute] // RVA: 0xE2F04C Offset: 0xE2F04C VA: 0xE2F04C
	public float parentChildCrossfade; // 0x34
	[TooltipAttribute] // RVA: 0xE2F0A0 Offset: 0xE2F0A0 VA: 0xE2F0A0
	[RangeAttribute] // RVA: 0xE2F0A0 Offset: 0xE2F0A0 VA: 0xE2F0A0
	public float twistAngleOffset; // 0x38
	private Vector3 twistAxis; // 0x3C
	private Vector3 axis; // 0x48
	private Vector3 axisRelativeToParentDefault; // 0x54
	private Vector3 axisRelativeToChildDefault; // 0x60

	// Methods

	// RVA: 0x1F3B150 Offset: 0x1F3B150 VA: 0x1F3B150
	public void Relax() { }

	// RVA: 0x1F3B530 Offset: 0x1F3B530 VA: 0x1F3B530
	private void Start() { }

	// RVA: 0x1F3B9A4 Offset: 0x1F3B9A4 VA: 0x1F3B9A4
	private void OnPostUpdate() { }

	// RVA: 0x1F3BA2C Offset: 0x1F3BA2C VA: 0x1F3BA2C
	private void LateUpdate() { }

	// RVA: 0x1F3BAB4 Offset: 0x1F3BAB4 VA: 0x1F3BAB4
	private void OnDestroy() { }

	// RVA: 0x1F3BBB8 Offset: 0x1F3BBB8 VA: 0x1F3BBB8
	public void .ctor() { }
}

// Namespace: RootMotion.FinalIK
[Serializable]
