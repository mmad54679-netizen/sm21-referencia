// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 84366-84396

public abstract class RandomNumberGenerator : IDisposable // TypeDefIndex: 1002
{
	// Methods

	// RVA: 0x248C504 Offset: 0x248C504 VA: 0x248C504
	protected void .ctor() { }

	// RVA: 0x2492154 Offset: 0x2492154 VA: 0x2492154
	public static RandomNumberGenerator Create() { }

	// RVA: 0x2493A2C Offset: 0x2493A2C VA: 0x2493A2C
	public static RandomNumberGenerator Create(string rngName) { }

	// RVA: 0x2493AB4 Offset: 0x2493AB4 VA: 0x2493AB4 Slot: 4
	public void Dispose() { }

	// RVA: 0x248CB94 Offset: 0x248CB94 VA: 0x248CB94 Slot: 5
	protected virtual void Dispose(bool disposing) { }

	// RVA: -1 Offset: -1 Slot: 6
	public abstract void GetBytes(byte[] data);

	// RVA: 0x2493B30 Offset: 0x2493B30 VA: 0x2493B30 Slot: 7
	public virtual void GetBytes(byte[] data, int offset, int count) { }

	// RVA: 0x2493D18 Offset: 0x2493D18 VA: 0x2493D18 Slot: 8
	public virtual void GetNonZeroBytes(byte[] data) { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD91484 Offset: 0xD91484 VA: 0xD91484
