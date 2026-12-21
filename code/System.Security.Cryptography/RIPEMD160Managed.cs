// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 84736-84788

public class RIPEMD160Managed : RIPEMD160 // TypeDefIndex: 1011
{
	// Fields
	private byte[] _buffer; // 0x28
	private long _count; // 0x30
	private uint[] _stateMD160; // 0x38
	private uint[] _blockDWords; // 0x40

	// Methods

	// RVA: 0x22D3FE4 Offset: 0x22D3FE4 VA: 0x22D3FE4
	public void .ctor() { }

	// RVA: 0x22D9B70 Offset: 0x22D9B70 VA: 0x22D9B70 Slot: 18
	public override void Initialize() { }

	// RVA: 0x22D9BC0 Offset: 0x22D9BC0 VA: 0x22D9BC0 Slot: 19
	protected override void HashCore(byte[] rgb, int ibStart, int cbSize) { }

	// RVA: 0x22D9D74 Offset: 0x22D9D74 VA: 0x22D9D74 Slot: 20
	protected override byte[] HashFinal() { }

	// RVA: 0x22D9AB0 Offset: 0x22D9AB0 VA: 0x22D9AB0
	private void InitializeState() { }

	// RVA: 0x22D9BC4 Offset: 0x22D9BC4 VA: 0x22D9BC4
	private void _HashData(byte[] partIn, int ibStart, int cbSize) { }

	// RVA: 0x22D9D78 Offset: 0x22D9D78 VA: 0x22D9D78
	private byte[] _EndHash() { }

	// RVA: 0x22D9F5C Offset: 0x22D9F5C VA: 0x22D9F5C
	private static void MDTransform(uint* blockDWords, uint* state, byte* block) { }

	// RVA: 0x22DB6AC Offset: 0x22DB6AC VA: 0x22DB6AC
	private static uint F(uint x, uint y, uint z) { }

	// RVA: 0x22DB6B8 Offset: 0x22DB6B8 VA: 0x22DB6B8
	private static uint G(uint x, uint y, uint z) { }

	// RVA: 0x22DB6C8 Offset: 0x22DB6C8 VA: 0x22DB6C8
	private static uint H(uint x, uint y, uint z) { }

	// RVA: 0x22DB6D4 Offset: 0x22DB6D4 VA: 0x22DB6D4
	private static uint I(uint x, uint y, uint z) { }

	// RVA: 0x22DB6E4 Offset: 0x22DB6E4 VA: 0x22DB6E4
	private static uint J(uint x, uint y, uint z) { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD91524 Offset: 0xD91524 VA: 0xD91524
[Serializable]
