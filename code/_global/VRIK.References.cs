// namespace: (global)
// kind: class
// source: dump.cs lines 426946-427007

public class VRIK.References // TypeDefIndex: 7951
{
	// Fields
	public Transform root; // 0x10
	public Transform pelvis; // 0x18
	public Transform spine; // 0x20
	[TooltipAttribute] // RVA: 0xE30C04 Offset: 0xE30C04 VA: 0xE30C04
	public Transform chest; // 0x28
	[TooltipAttribute] // RVA: 0xE30C3C Offset: 0xE30C3C VA: 0xE30C3C
	public Transform neck; // 0x30
	public Transform head; // 0x38
	[TooltipAttribute] // RVA: 0xE30C74 Offset: 0xE30C74 VA: 0xE30C74
	public Transform leftShoulder; // 0x40
	public Transform leftUpperArm; // 0x48
	public Transform leftForearm; // 0x50
	public Transform leftHand; // 0x58
	[TooltipAttribute] // RVA: 0xE30CAC Offset: 0xE30CAC VA: 0xE30CAC
	public Transform rightShoulder; // 0x60
	public Transform rightUpperArm; // 0x68
	public Transform rightForearm; // 0x70
	public Transform rightHand; // 0x78
	[TooltipAttribute] // RVA: 0xE30CE4 Offset: 0xE30CE4 VA: 0xE30CE4
	public Transform leftThigh; // 0x80
	[TooltipAttribute] // RVA: 0xE30D1C Offset: 0xE30D1C VA: 0xE30D1C
	public Transform leftCalf; // 0x88
	[TooltipAttribute] // RVA: 0xE30D54 Offset: 0xE30D54 VA: 0xE30D54
	public Transform leftFoot; // 0x90
	[TooltipAttribute] // RVA: 0xE30D8C Offset: 0xE30D8C VA: 0xE30D8C
	public Transform leftToes; // 0x98
	[TooltipAttribute] // RVA: 0xE30DC4 Offset: 0xE30DC4 VA: 0xE30DC4
	public Transform rightThigh; // 0xA0
	[TooltipAttribute] // RVA: 0xE30DFC Offset: 0xE30DFC VA: 0xE30DFC
	public Transform rightCalf; // 0xA8
	[TooltipAttribute] // RVA: 0xE30E34 Offset: 0xE30E34 VA: 0xE30E34
	public Transform rightFoot; // 0xB0
	[TooltipAttribute] // RVA: 0xE30E6C Offset: 0xE30E6C VA: 0xE30E6C
	public Transform rightToes; // 0xB8

	// Properties
	public bool isFilled { get; }
	public bool isEmpty { get; }

	// Methods

	// RVA: 0x1F3CCAC Offset: 0x1F3CCAC VA: 0x1F3CCAC
	public Transform[] GetTransforms() { }

	// RVA: 0x1F3C628 Offset: 0x1F3C628 VA: 0x1F3C628
	public bool get_isFilled() { }

	// RVA: 0x1F3C1AC Offset: 0x1F3C1AC VA: 0x1F3C1AC
	public bool get_isEmpty() { }

	// RVA: 0x1F3BD98 Offset: 0x1F3BD98 VA: 0x1F3BD98
	public static bool AutoDetectReferences(Transform root, out VRIK.References references) { }

	// RVA: 0x1F3CCA4 Offset: 0x1F3CCA4 VA: 0x1F3CCA4
	public void .ctor() { }
}

// Namespace: RootMotion.FinalIK
[Serializable]
