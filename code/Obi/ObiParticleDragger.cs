// namespace: Obi
// kind: class
// source: dump.cs lines 412882-412914

public class ObiParticleDragger : MonoBehaviour // TypeDefIndex: 7643
{
	// Fields
	public float springStiffness; // 0x18
	public float springDamping; // 0x1C
	public bool drawSpring; // 0x20
	private LineRenderer lineRenderer; // 0x28
	private ObiParticlePicker picker; // 0x30
	private ObiParticlePicker.ParticlePickEventArgs pickArgs; // 0x38

	// Methods

	// RVA: 0x1C7915C Offset: 0x1C7915C VA: 0x1C7915C
	private void OnEnable() { }

	// RVA: 0x1C792BC Offset: 0x1C792BC VA: 0x1C792BC
	private void OnDisable() { }

	// RVA: 0x1C79404 Offset: 0x1C79404 VA: 0x1C79404
	private void FixedUpdate() { }

	// RVA: 0x1C79874 Offset: 0x1C79874 VA: 0x1C79874
	private void Picker_OnParticleDragged(ObiParticlePicker.ParticlePickEventArgs e) { }

	// RVA: 0x1C7987C Offset: 0x1C7987C VA: 0x1C7987C
	private void Picker_OnParticleReleased(ObiParticlePicker.ParticlePickEventArgs e) { }

	// RVA: 0x1C798A4 Offset: 0x1C798A4 VA: 0x1C798A4
	public void .ctor() { }
}

// Namespace: Obi
[RequireComponent] // RVA: 0xE263C4 Offset: 0xE263C4 VA: 0xE263C4
