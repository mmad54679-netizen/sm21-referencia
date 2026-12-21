// namespace: Obi
// kind: interface
// source: dump.cs lines 404452-404491

public interface IObiParticleCollection // TypeDefIndex: 7453
{
	// Properties
	public abstract int particleCount { get; }
	public abstract int activeParticleCount { get; }
	public abstract bool usesOrientedParticles { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract int get_particleCount();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract int get_activeParticleCount();

	// RVA: -1 Offset: -1 Slot: 2
	public abstract bool get_usesOrientedParticles();

	// RVA: -1 Offset: -1 Slot: 3
	public abstract int GetParticleRuntimeIndex(int index);

	// RVA: -1 Offset: -1 Slot: 4
	public abstract Vector3 GetParticlePosition(int index);

	// RVA: -1 Offset: -1 Slot: 5
	public abstract Quaternion GetParticleOrientation(int index);

	// RVA: -1 Offset: -1 Slot: 6
	public abstract void GetParticleAnisotropy(int index, ref Vector4 b1, ref Vector4 b2, ref Vector4 b3);

	// RVA: -1 Offset: -1 Slot: 7
	public abstract float GetParticleMaxRadius(int index);

	// RVA: -1 Offset: -1 Slot: 8
	public abstract Color GetParticleColor(int index);
}

// Namespace: Obi
[ExecuteInEditMode] // RVA: 0xE25B50 Offset: 0xE25B50 VA: 0xE25B50
[DisallowMultipleComponent] // RVA: 0xE25B50 Offset: 0xE25B50 VA: 0xE25B50
