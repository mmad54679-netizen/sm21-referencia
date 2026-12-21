// namespace: UnityEngine
// kind: class
// source: dump.cs lines 295493-295609

public sealed class ParticleSystem : Component // TypeDefIndex: 4671
{
	// Properties
	[ObsoleteAttribute] // RVA: 0xDE42EC Offset: 0xDE42EC VA: 0xDE42EC
	public int maxParticles { get; }
	public float time { get; }
	public uint randomSeed { get; set; }
	public bool useAutoRandomSeed { get; set; }
	public ParticleSystem.MainModule main { get; }
	public ParticleSystem.EmissionModule emission { get; }
	public ParticleSystem.ShapeModule shape { get; }

	// Methods

	[ObsoleteAttribute] // RVA: 0xDE3C9C Offset: 0xDE3C9C VA: 0xDE3C9C
	// RVA: 0x2BC7A50 Offset: 0x2BC7A50 VA: 0x2BC7A50
	public void Emit(Vector3 position, Vector3 velocity, float size, float lifetime, Color32 color) { }

	[ObsoleteAttribute] // RVA: 0xDE3CD8 Offset: 0xDE3CD8 VA: 0xDE3CD8
	// RVA: 0x2BC7DDC Offset: 0x2BC7DDC VA: 0x2BC7DDC
	public void Emit(ParticleSystem.Particle particle) { }

	// RVA: 0x2BC7E2C Offset: 0x2BC7E2C VA: 0x2BC7E2C
	public int get_maxParticles() { }

	[NativeNameAttribute] // RVA: 0xDE3D14 Offset: 0xDE3D14 VA: 0xDE3D14
	// RVA: 0x2BC7EB4 Offset: 0x2BC7EB4 VA: 0x2BC7EB4
	public float get_time() { }

	[NativeNameAttribute] // RVA: 0xDE3D4C Offset: 0xDE3D4C VA: 0xDE3D4C
	// RVA: 0x2BC7EF4 Offset: 0x2BC7EF4 VA: 0x2BC7EF4
	public uint get_randomSeed() { }

	[NativeNameAttribute] // RVA: 0xDE3D84 Offset: 0xDE3D84 VA: 0xDE3D84
	// RVA: 0x2BC7F34 Offset: 0x2BC7F34 VA: 0x2BC7F34
	public void set_randomSeed(uint value) { }

	[NativeNameAttribute] // RVA: 0xDE3DBC Offset: 0xDE3DBC VA: 0xDE3DBC
	// RVA: 0x2BC7F84 Offset: 0x2BC7F84 VA: 0x2BC7F84
	public bool get_useAutoRandomSeed() { }

	[NativeNameAttribute] // RVA: 0xDE3DF4 Offset: 0xDE3DF4 VA: 0xDE3DF4
	// RVA: 0x2BC7FC4 Offset: 0x2BC7FC4 VA: 0x2BC7FC4
	public void set_useAutoRandomSeed(bool value) { }

	[FreeFunctionAttribute] // RVA: 0xDE3E2C Offset: 0xDE3E2C VA: 0xDE3E2C
	// RVA: 0x2BC8014 Offset: 0x2BC8014 VA: 0x2BC8014
	public void SetParticles([Out] ParticleSystem.Particle[] particles, int size, int offset) { }

	// RVA: 0x2BC807C Offset: 0x2BC807C VA: 0x2BC807C
	public void SetParticles([Out] ParticleSystem.Particle[] particles, int size) { }

	[FreeFunctionAttribute] // RVA: 0xDE3E70 Offset: 0xDE3E70 VA: 0xDE3E70
	// RVA: 0x2BC80D8 Offset: 0x2BC80D8 VA: 0x2BC80D8
	public int GetParticles([Out] ParticleSystem.Particle[] particles, int size, int offset) { }

	// RVA: 0x2BC8140 Offset: 0x2BC8140 VA: 0x2BC8140
	public int GetParticles([Out] ParticleSystem.Particle[] particles, int size) { }

	// RVA: 0x2BC819C Offset: 0x2BC819C VA: 0x2BC819C
	public int GetParticles([Out] ParticleSystem.Particle[] particles) { }

	[FreeFunctionAttribute] // RVA: 0xDE3EB4 Offset: 0xDE3EB4 VA: 0xDE3EB4
	// RVA: 0x2BC81F4 Offset: 0x2BC81F4 VA: 0x2BC81F4
	public void Simulate(float t, bool withChildren, bool restart, bool fixedTimeStep) { }

	// RVA: 0x2BC826C Offset: 0x2BC826C VA: 0x2BC826C
	public void Simulate(float t, bool withChildren, bool restart) { }

	[FreeFunctionAttribute] // RVA: 0xDE3EF8 Offset: 0xDE3EF8 VA: 0xDE3EF8
	// RVA: 0x2BC82D8 Offset: 0x2BC82D8 VA: 0x2BC82D8
	public void Play(bool withChildren) { }

	// RVA: 0x2BC8328 Offset: 0x2BC8328 VA: 0x2BC8328
	public void Play() { }

	[FreeFunctionAttribute] // RVA: 0xDE3F3C Offset: 0xDE3F3C VA: 0xDE3F3C
	// RVA: 0x2BC836C Offset: 0x2BC836C VA: 0x2BC836C
	public void Stop(bool withChildren, ParticleSystemStopBehavior stopBehavior) { }

	[FreeFunctionAttribute] // RVA: 0xDE3F80 Offset: 0xDE3F80 VA: 0xDE3F80
	// RVA: 0x2BC83C4 Offset: 0x2BC83C4 VA: 0x2BC83C4
	public bool IsAlive(bool withChildren) { }

	// RVA: 0x2BC8414 Offset: 0x2BC8414 VA: 0x2BC8414
	public bool IsAlive() { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDE3FC4 Offset: 0xDE3FC4 VA: 0xDE3FC4
	// RVA: 0x2BC8458 Offset: 0x2BC8458 VA: 0x2BC8458
	public void Emit(int count) { }

	[NativeNameAttribute] // RVA: 0xDE3FD4 Offset: 0xDE3FD4 VA: 0xDE3FD4
	// RVA: 0x2BC84A8 Offset: 0x2BC84A8 VA: 0x2BC84A8
	private void Emit_Internal(int count) { }

	[NativeNameAttribute] // RVA: 0xDE400C Offset: 0xDE400C VA: 0xDE400C
	// RVA: 0x2BC84F8 Offset: 0x2BC84F8 VA: 0x2BC84F8
	public void Emit(ParticleSystem.EmitParams emitParams, int count) { }

	[NativeNameAttribute] // RVA: 0xDE4044 Offset: 0xDE4044 VA: 0xDE4044
	// RVA: 0x2BC7D8C Offset: 0x2BC7D8C VA: 0x2BC7D8C
	private void EmitOld_Internal(ref ParticleSystem.Particle particle) { }

	// RVA: 0x2BC7E70 Offset: 0x2BC7E70 VA: 0x2BC7E70
	public ParticleSystem.MainModule get_main() { }

	// RVA: 0x2BC85B0 Offset: 0x2BC85B0 VA: 0x2BC85B0
	public ParticleSystem.EmissionModule get_emission() { }

	// RVA: 0x2BC85BC Offset: 0x2BC85BC VA: 0x2BC85BC
	public ParticleSystem.ShapeModule get_shape() { }

	// RVA: 0x2BC8550 Offset: 0x2BC8550 VA: 0x2BC8550
	private void Emit_Injected(ref ParticleSystem.EmitParams emitParams, int count) { }
}

// Namespace: 
