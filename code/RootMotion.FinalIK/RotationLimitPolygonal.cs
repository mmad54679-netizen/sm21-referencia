// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 431529-431602

public class RotationLimitPolygonal : RotationLimit // TypeDefIndex: 8033
{
	// Fields
	[RangeAttribute] // RVA: 0xE2F938 Offset: 0xE2F938 VA: 0xE2F938
	public float twistLimit; // 0x38
	[RangeAttribute] // RVA: 0xE2F954 Offset: 0xE2F954 VA: 0xE2F954
	public int smoothIterations; // 0x3C
	[SerializeField] // RVA: 0xE2F96C Offset: 0xE2F96C VA: 0xE2F96C
	[HideInInspector] // RVA: 0xE2F96C Offset: 0xE2F96C VA: 0xE2F96C
	public RotationLimitPolygonal.LimitPoint[] points; // 0x40
	[SerializeField] // RVA: 0xE2F9A4 Offset: 0xE2F9A4 VA: 0xE2F9A4
	[HideInInspector] // RVA: 0xE2F9A4 Offset: 0xE2F9A4 VA: 0xE2F9A4
	public Vector3[] P; // 0x48
	[SerializeField] // RVA: 0xE2F9DC Offset: 0xE2F9DC VA: 0xE2F9DC
	[HideInInspector] // RVA: 0xE2F9DC Offset: 0xE2F9DC VA: 0xE2F9DC
	public RotationLimitPolygonal.ReachCone[] reachCones; // 0x50

	// Methods

	[ContextMenu] // RVA: 0xE36794 Offset: 0xE36794 VA: 0xE36794
	// RVA: 0x1F3831C Offset: 0x1F3831C VA: 0x1F3831C
	private void OpenUserManual() { }

	[ContextMenu] // RVA: 0xE367CC Offset: 0xE367CC VA: 0xE367CC
	// RVA: 0x1F38368 Offset: 0x1F38368 VA: 0x1F38368
	private void OpenScriptReference() { }

	[ContextMenu] // RVA: 0xE36804 Offset: 0xE36804 VA: 0xE36804
	// RVA: 0x1F383B4 Offset: 0x1F383B4 VA: 0x1F383B4
	private void SupportGroup() { }

	[ContextMenu] // RVA: 0xE3683C Offset: 0xE3683C VA: 0xE3683C
	// RVA: 0x1F38400 Offset: 0x1F38400 VA: 0x1F38400
	private void ASThread() { }

	// RVA: 0x1F3844C Offset: 0x1F3844C VA: 0x1F3844C
	public void SetLimitPoints(RotationLimitPolygonal.LimitPoint[] points) { }

	// RVA: 0x1F38934 Offset: 0x1F38934 VA: 0x1F38934 Slot: 4
	protected override Quaternion LimitRotation(Quaternion rotation) { }

	// RVA: 0x1F38A2C Offset: 0x1F38A2C VA: 0x1F38A2C
	private void Start() { }

	// RVA: 0x1F38FEC Offset: 0x1F38FEC VA: 0x1F38FEC
	public void ResetToDefault() { }

	// RVA: 0x1F384EC Offset: 0x1F384EC VA: 0x1F384EC
	public void BuildReachCones() { }

	// RVA: 0x1F39434 Offset: 0x1F39434 VA: 0x1F39434
	private Vector3[] SmoothPoints() { }

	// RVA: 0x1F39D0C Offset: 0x1F39D0C VA: 0x1F39D0C
	private float GetScalar(int k) { }

	// RVA: 0x1F39D50 Offset: 0x1F39D50 VA: 0x1F39D50
	private Vector3 PointToTangentPlane(Vector3 p, float r) { }

	// RVA: 0x1F39E98 Offset: 0x1F39E98 VA: 0x1F39E98
	private Vector3 TangentPointToSphere(Vector3 q, float r) { }

	// RVA: 0x1F38CB0 Offset: 0x1F38CB0 VA: 0x1F38CB0
	private Quaternion LimitSwing(Quaternion rotation) { }

	// RVA: 0x1F3A028 Offset: 0x1F3A028 VA: 0x1F3A028
	private int GetReachCone(Vector3 L) { }

	// RVA: 0x1F3A1D8 Offset: 0x1F3A1D8 VA: 0x1F3A1D8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
