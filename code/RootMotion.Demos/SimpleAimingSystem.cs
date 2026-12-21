// namespace: RootMotion.Demos
// kind: class
// source: dump.cs lines 422880-422919

public class SimpleAimingSystem : MonoBehaviour // TypeDefIndex: 7836
{
	// Fields
	[TooltipAttribute] // RVA: 0xE2C0D0 Offset: 0xE2C0D0 VA: 0xE2C0D0
	public AimPoser aimPoser; // 0x18
	[TooltipAttribute] // RVA: 0xE2C108 Offset: 0xE2C108 VA: 0xE2C108
	public AimIK aim; // 0x20
	[TooltipAttribute] // RVA: 0xE2C140 Offset: 0xE2C140 VA: 0xE2C140
	public LookAtIK lookAt; // 0x28
	[TooltipAttribute] // RVA: 0xE2C178 Offset: 0xE2C178 VA: 0xE2C178
	public Animator animator; // 0x30
	[TooltipAttribute] // RVA: 0xE2C1B0 Offset: 0xE2C1B0 VA: 0xE2C1B0
	public float crossfadeTime; // 0x38
	[TooltipAttribute] // RVA: 0xE2C1E8 Offset: 0xE2C1E8 VA: 0xE2C1E8
	public float minAimDistance; // 0x3C
	private AimPoser.Pose aimPose; // 0x40
	private AimPoser.Pose lastPose; // 0x48

	// Methods

	// RVA: 0x1D339AC Offset: 0x1D339AC VA: 0x1D339AC
	private void Start() { }

	// RVA: 0x1D339F0 Offset: 0x1D339F0 VA: 0x1D339F0
	private void LateUpdate() { }

	// RVA: 0x1D33B44 Offset: 0x1D33B44 VA: 0x1D33B44
	private void Pose() { }

	// RVA: 0x1D33D40 Offset: 0x1D33D40 VA: 0x1D33D40
	private void LimitAimTarget() { }

	// RVA: 0x1D34080 Offset: 0x1D34080 VA: 0x1D34080
	private void DirectCrossFade(string state, float target) { }

	// RVA: 0x1D34158 Offset: 0x1D34158 VA: 0x1D34158
	public void .ctor() { }
}

// Namespace: RootMotion.Demos
