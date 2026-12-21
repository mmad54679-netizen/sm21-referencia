// namespace: (global)
// kind: class
// source: dump.cs lines 431882-431914

public class Amplifier.Body // TypeDefIndex: 8042
{
	// Fields
	[TooltipAttribute] // RVA: 0xE32AE0 Offset: 0xE32AE0 VA: 0xE32AE0
	public Transform transform; // 0x10
	[TooltipAttribute] // RVA: 0xE32B18 Offset: 0xE32B18 VA: 0xE32B18
	public Transform relativeTo; // 0x18
	[TooltipAttribute] // RVA: 0xE32B50 Offset: 0xE32B50 VA: 0xE32B50
	public Amplifier.Body.EffectorLink[] effectorLinks; // 0x20
	[TooltipAttribute] // RVA: 0xE32B88 Offset: 0xE32B88 VA: 0xE32B88
	public float verticalWeight; // 0x28
	[TooltipAttribute] // RVA: 0xE32BC0 Offset: 0xE32BC0 VA: 0xE32BC0
	public float horizontalWeight; // 0x2C
	[TooltipAttribute] // RVA: 0xE32BF8 Offset: 0xE32BF8 VA: 0xE32BF8
	public float speed; // 0x30
	private Vector3 lastRelativePos; // 0x34
	private Vector3 smoothDelta; // 0x40
	private bool firstUpdate; // 0x4C

	// Methods

	// RVA: 0x1D39B90 Offset: 0x1D39B90 VA: 0x1D39B90
	public void Update(IKSolverFullBodyBiped solver, float w, float deltaTime) { }

	// RVA: 0x1D39FFC Offset: 0x1D39FFC VA: 0x1D39FFC
	private static Vector3 Multiply(Vector3 v1, Vector3 v2) { }

	// RVA: 0x1D3A00C Offset: 0x1D3A00C VA: 0x1D3A00C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
