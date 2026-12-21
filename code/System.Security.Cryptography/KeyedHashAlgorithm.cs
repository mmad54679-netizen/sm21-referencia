// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 84082-84112

public abstract class KeyedHashAlgorithm : HashAlgorithm // TypeDefIndex: 995
{
	// Fields
	protected byte[] KeyValue; // 0x28

	// Properties
	public virtual byte[] Key { get; set; }

	// Methods

	// RVA: 0x22D3CF0 Offset: 0x22D3CF0 VA: 0x22D3CF0
	protected void .ctor() { }

	// RVA: 0x22D3B1C Offset: 0x22D3B1C VA: 0x22D3B1C Slot: 17
	protected override void Dispose(bool disposing) { }

	// RVA: 0x22D4C84 Offset: 0x22D4C84 VA: 0x22D4C84 Slot: 21
	public virtual byte[] get_Key() { }

	// RVA: 0x22D4D04 Offset: 0x22D4D04 VA: 0x22D4D04 Slot: 22
	public virtual void set_Key(byte[] value) { }

	// RVA: 0x22D4DE8 Offset: 0x22D4DE8 VA: 0x22D4DE8
	public static KeyedHashAlgorithm Create() { }

	// RVA: 0x22D4E40 Offset: 0x22D4E40 VA: 0x22D4E40
	public static KeyedHashAlgorithm Create(string algName) { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD9140C Offset: 0xD9140C VA: 0xD9140C
