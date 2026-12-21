// namespace: (global)
// kind: class
// source: dump.cs lines 80161-80178

private sealed class Task.DelayPromise : Task<VoidTaskResult> // TypeDefIndex: 869
{
	// Fields
	internal readonly CancellationToken Token; // 0x58
	internal CancellationTokenRegistration Registration; // 0x60
	internal Timer Timer; // 0x78

	// Methods

	// RVA: 0x19B3D44 Offset: 0x19B3D44 VA: 0x19B3D44
	internal void .ctor(CancellationToken token) { }

	// RVA: 0x19B458C Offset: 0x19B458C VA: 0x19B458C
	internal void Complete() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xD90A90 Offset: 0xD90A90 VA: 0xD90A90
