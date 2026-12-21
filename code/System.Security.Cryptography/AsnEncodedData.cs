// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 216819-216874

public class AsnEncodedData // TypeDefIndex: 2761
{
	// Fields
	internal Oid _oid; // 0x10
	internal byte[] _raw; // 0x18

	// Properties
	public Oid Oid { set; }
	public byte[] RawData { get; set; }

	// Methods

	// RVA: 0x1AA2018 Offset: 0x1AA2018 VA: 0x1AA2018
	protected void .ctor() { }

	// RVA: 0x1AA2020 Offset: 0x1AA2020 VA: 0x1AA2020
	public void .ctor(Oid oid, byte[] rawData) { }

	// RVA: 0x1AA2068 Offset: 0x1AA2068 VA: 0x1AA2068
	public void set_Oid(Oid value) { }

	// RVA: 0x1AA2258 Offset: 0x1AA2258 VA: 0x1AA2258
	public byte[] get_RawData() { }

	// RVA: 0x1AA20E0 Offset: 0x1AA20E0 VA: 0x1AA20E0
	public void set_RawData(byte[] value) { }

	// RVA: 0x1AA2260 Offset: 0x1AA2260 VA: 0x1AA2260 Slot: 4
	public virtual void CopyFrom(AsnEncodedData asnEncodedData) { }

	// RVA: 0x1AA2350 Offset: 0x1AA2350 VA: 0x1AA2350 Slot: 5
	internal virtual string ToString(bool multiLine) { }

	// RVA: 0x1AA301C Offset: 0x1AA301C VA: 0x1AA301C
	internal string Default(bool multiLine) { }

	// RVA: 0x1AA24EC Offset: 0x1AA24EC VA: 0x1AA24EC
	internal string BasicConstraintsExtension(bool multiLine) { }

	// RVA: 0x1AA2600 Offset: 0x1AA2600 VA: 0x1AA2600
	internal string EnhancedKeyUsageExtension(bool multiLine) { }

	// RVA: 0x1AA2718 Offset: 0x1AA2718 VA: 0x1AA2718
	internal string KeyUsageExtension(bool multiLine) { }

	// RVA: 0x1AA2830 Offset: 0x1AA2830 VA: 0x1AA2830
	internal string SubjectKeyIdentifierExtension(bool multiLine) { }

	// RVA: 0x1AA2948 Offset: 0x1AA2948 VA: 0x1AA2948
	internal string SubjectAltName(bool multiLine) { }

	// RVA: 0x1AA2CC4 Offset: 0x1AA2CC4 VA: 0x1AA2CC4
	internal string NetscapeCertType(bool multiLine) { }
}

// Namespace: System.Security.Cryptography.X509Certificates
