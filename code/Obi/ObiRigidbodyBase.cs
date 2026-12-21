// namespace: Obi
// kind: class
// source: dump.cs lines 408259-408285

public abstract class ObiRigidbodyBase : MonoBehaviour // TypeDefIndex: 7555
{
	// Fields
	public bool kinematicForParticles; // 0x18
	public ObiRigidbodyHandle handle; // 0x20
	protected Vector3 velocity; // 0x28
	protected Vector3 angularVelocity; // 0x34

	// Methods

	// RVA: 0x1C7C2E0 Offset: 0x1C7C2E0 VA: 0x1C7C2E0 Slot: 4
	public virtual void Awake() { }

	// RVA: 0x1C7CA18 Offset: 0x1C7CA18 VA: 0x1C7CA18
	public void OnDestroy() { }

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void UpdateIfNeeded();

	// RVA: -1 Offset: -1 Slot: 6
	public abstract void UpdateVelocities(Vector3 linearDelta, Vector3 angularDelta);

	// RVA: 0x1C7C674 Offset: 0x1C7C674 VA: 0x1C7C674
	protected void .ctor() { }
}

// Namespace: Obi
