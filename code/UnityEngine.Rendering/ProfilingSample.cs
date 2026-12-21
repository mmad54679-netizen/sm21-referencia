// namespace: UnityEngine.Rendering
// kind: struct
// source: dump.cs lines 313140-313166

public struct ProfilingSample : IDisposable // TypeDefIndex: 5115
{
	// Fields
	private readonly CommandBuffer m_Cmd; // 0x0
	private readonly string m_Name; // 0x8
	private bool m_Disposed; // 0x10
	private CustomSampler m_Sampler; // 0x18

	// Methods

	// RVA: 0xF45A20 Offset: 0xF45A20 VA: 0xF45A20
	public void .ctor(CommandBuffer cmd, string name, CustomSampler sampler) { }

	// RVA: 0xF45A28 Offset: 0xF45A28 VA: 0xF45A28
	public void .ctor(CommandBuffer cmd, string format, object arg) { }

	// RVA: 0xF45A68 Offset: 0xF45A68 VA: 0xF45A68
	public void .ctor(CommandBuffer cmd, string format, object[] args) { }

	// RVA: 0xF45AA8 Offset: 0xF45AA8 VA: 0xF45AA8 Slot: 4
	public void Dispose() { }

	// RVA: 0xF45AB4 Offset: 0xF45AB4 VA: 0xF45AB4
	private void Dispose(bool disposing) { }
}

// Namespace: UnityEngine.Rendering
