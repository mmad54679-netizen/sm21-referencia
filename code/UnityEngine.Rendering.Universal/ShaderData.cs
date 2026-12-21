// namespace: UnityEngine.Rendering.Universal
// kind: class
// source: dump.cs lines 343771-343828

internal class ShaderData : IDisposable // TypeDefIndex: 5815
{
	// Fields
	private static ShaderData m_Instance; // 0x0
	private ComputeBuffer m_LightDataBuffer; // 0x10
	private ComputeBuffer m_LightIndicesBuffer; // 0x18
	private ComputeBuffer m_ShadowDataBuffer; // 0x20
	private ComputeBuffer m_ShadowIndicesBuffer; // 0x28

	// Properties
	internal static ShaderData instance { get; }

	// Methods

	// RVA: 0x229A8EC Offset: 0x229A8EC VA: 0x229A8EC
	private void .ctor() { }

	// RVA: 0x229A8F4 Offset: 0x229A8F4 VA: 0x229A8F4
	internal static ShaderData get_instance() { }

	// RVA: 0x229A9B8 Offset: 0x229A9B8 VA: 0x229A9B8 Slot: 4
	public void Dispose() { }

	// RVA: 0x229AA54 Offset: 0x229AA54 VA: 0x229AA54
	internal ComputeBuffer GetLightDataBuffer(int size) { }

	// RVA: 0x229AAB8 Offset: 0x229AAB8 VA: 0x229AAB8
	internal ComputeBuffer GetLightIndicesBuffer(int size) { }

	// RVA: 0x229AB1C Offset: 0x229AB1C VA: 0x229AB1C
	internal ComputeBuffer GetShadowDataBuffer(int size) { }

	// RVA: 0x229AB80 Offset: 0x229AB80 VA: 0x229AB80
	internal ComputeBuffer GetShadowIndicesBuffer(int size) { }

	// RVA: -1 Offset: -1
	private ComputeBuffer GetOrUpdateBuffer<T>(ref ComputeBuffer buffer, int size) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F5CFAC Offset: 0x1F5CFAC VA: 0x1F5CFAC
	|-ShaderData.GetOrUpdateBuffer<int>
	|
	|-RVA: 0x1F5D090 Offset: 0x1F5D090 VA: 0x1F5D090
	|-ShaderData.GetOrUpdateBuffer<ShaderInput.LightData>
	|
	|-RVA: 0x1F5D174 Offset: 0x1F5D174 VA: 0x1F5D174
	|-ShaderData.GetOrUpdateBuffer<ShaderInput.ShadowData>
	*/

	// RVA: 0x229AA24 Offset: 0x229AA24 VA: 0x229AA24
	private void DisposeBuffer(ref ComputeBuffer buffer) { }

	// RVA: 0x229ABE4 Offset: 0x229ABE4 VA: 0x229ABE4
	private static void .cctor() { }
}

// Namespace: UnityEngine.Rendering.Universal
[MovedFromAttribute] // RVA: 0xDFEA64 Offset: 0xDFEA64 VA: 0xDFEA64
