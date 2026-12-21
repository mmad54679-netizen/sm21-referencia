// namespace: (global)
// kind: class
// source: dump.cs lines 432402-432437

public class Inertia.Body // TypeDefIndex: 8058
{
	// Fields
	[TooltipAttribute] // RVA: 0xE33058 Offset: 0xE33058 VA: 0xE33058
	public Transform transform; // 0x10
	[TooltipAttribute] // RVA: 0xE33090 Offset: 0xE33090 VA: 0xE33090
	public Inertia.Body.EffectorLink[] effectorLinks; // 0x18
	[TooltipAttribute] // RVA: 0xE330C8 Offset: 0xE330C8 VA: 0xE330C8
	public float speed; // 0x20
	[TooltipAttribute] // RVA: 0xE33100 Offset: 0xE33100 VA: 0xE33100
	public float acceleration; // 0x24
	[TooltipAttribute] // RVA: 0xE33138 Offset: 0xE33138 VA: 0xE33138
	[RangeAttribute] // RVA: 0xE33138 Offset: 0xE33138 VA: 0xE33138
	public float matchVelocity; // 0x28
	[TooltipAttribute] // RVA: 0xE3318C Offset: 0xE3318C VA: 0xE3318C
	public float gravity; // 0x2C
	private Vector3 delta; // 0x30
	private Vector3 lazyPoint; // 0x3C
	private Vector3 direction; // 0x48
	private Vector3 lastPosition; // 0x54
	private bool firstUpdate; // 0x60

	// Methods

	// RVA: 0x271B288 Offset: 0x271B288 VA: 0x271B288
	public void Reset() { }

	// RVA: 0x271B420 Offset: 0x271B420 VA: 0x271B420
	public void Update(IKSolverFullBodyBiped solver, float weight, float deltaTime) { }

	// RVA: 0x271B7A0 Offset: 0x271B7A0 VA: 0x271B7A0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
