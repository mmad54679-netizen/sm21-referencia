// namespace: (global)
// kind: class
// source: dump.cs lines 427991-428034

public class IKSolver.Bone : IKSolver.Point // TypeDefIndex: 7969
{
	// Fields
	public float length; // 0x54
	public float sqrMag; // 0x58
	public Vector3 axis; // 0x5C
	private RotationLimit _rotationLimit; // 0x68
	private bool isLimited; // 0x70

	// Properties
	public RotationLimit rotationLimit { get; set; }

	// Methods

	// RVA: 0x26D70D0 Offset: 0x26D70D0 VA: 0x26D70D0
	public RotationLimit get_rotationLimit() { }

	// RVA: 0x26D71C4 Offset: 0x26D71C4 VA: 0x26D71C4
	public void set_rotationLimit(RotationLimit value) { }

	// RVA: 0x26D724C Offset: 0x26D724C VA: 0x26D724C
	public void Swing(Vector3 swingTarget, float weight = 1) { }

	// RVA: 0x26D750C Offset: 0x26D750C VA: 0x26D750C
	public static void SolverSwing(IKSolver.Bone[] bones, int index, Vector3 swingTarget, float weight = 1) { }

	// RVA: 0x26D77EC Offset: 0x26D77EC VA: 0x26D77EC
	public void Swing2D(Vector3 swingTarget, float weight = 1) { }

	// RVA: 0x26D7A54 Offset: 0x26D7A54 VA: 0x26D7A54
	public void SetToSolverPosition() { }

	// RVA: 0x26D7A7C Offset: 0x26D7A7C VA: 0x26D7A7C
	public void .ctor() { }

	// RVA: 0x26D7B80 Offset: 0x26D7B80 VA: 0x26D7B80
	public void .ctor(Transform transform) { }

	// RVA: 0x26D7C18 Offset: 0x26D7C18 VA: 0x26D7C18
	public void .ctor(Transform transform, float weight) { }
}

// Namespace: 
[Serializable]
