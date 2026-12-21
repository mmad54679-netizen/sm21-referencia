// namespace: UnityEngine.Networking
// kind: class
// source: dump.cs lines 292022-292045

public class CertificateHandler // TypeDefIndex: 4584
{
	// Fields
	internal IntPtr m_Ptr; // 0x10

	// Methods

	[NativeMethodAttribute] // RVA: 0xDD6514 Offset: 0xDD6514 VA: 0xDD6514
	// RVA: 0x2B6F144 Offset: 0x2B6F144 VA: 0x2B6F144
	private void Release() { }

	// RVA: 0x2B6F184 Offset: 0x2B6F184 VA: 0x2B6F184 Slot: 4
	protected virtual bool ValidateCertificate(byte[] certificateData) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDD6548 Offset: 0xDD6548 VA: 0xDD6548
	// RVA: 0x2B6F18C Offset: 0x2B6F18C VA: 0x2B6F18C
	internal bool ValidateCertificateNative(byte[] certificateData) { }

	// RVA: 0x2B6F198 Offset: 0x2B6F198 VA: 0x2B6F198 Slot: 5
	public void Dispose() { }
}

// Namespace: UnityEngine.Networking
[NativeHeaderAttribute] // RVA: 0xDD606C Offset: 0xDD606C VA: 0xDD606C
