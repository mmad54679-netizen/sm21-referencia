// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 432966-432997

public class ShoulderRotator : MonoBehaviour // TypeDefIndex: 8075
{
	// Fields
	[TooltipAttribute] // RVA: 0xE307AC Offset: 0xE307AC VA: 0xE307AC
	public float weight; // 0x18
	[TooltipAttribute] // RVA: 0xE307E4 Offset: 0xE307E4 VA: 0xE307E4
	public float offset; // 0x1C
	private FullBodyBipedIK ik; // 0x20
	private bool skip; // 0x28

	// Methods

	// RVA: 0x1F3A864 Offset: 0x1F3A864 VA: 0x1F3A864
	private void Start() { }

	// RVA: 0x1F3A938 Offset: 0x1F3A938 VA: 0x1F3A938
	private void RotateShoulders() { }

	// RVA: 0x1F3AA24 Offset: 0x1F3AA24 VA: 0x1F3AA24
	private void RotateShoulder(FullBodyBipedChain chain, float weight, float offset) { }

	// RVA: 0x1F3AE6C Offset: 0x1F3AE6C VA: 0x1F3AE6C
	private IKMapping.BoneMap GetParentBoneMap(FullBodyBipedChain chain) { }

	// RVA: 0x1F3AEA4 Offset: 0x1F3AEA4 VA: 0x1F3AEA4
	private void OnDestroy() { }

	// RVA: 0x1F3AF9C Offset: 0x1F3AF9C VA: 0x1F3AF9C
	public void .ctor() { }
}

// Namespace: RootMotion.FinalIK
