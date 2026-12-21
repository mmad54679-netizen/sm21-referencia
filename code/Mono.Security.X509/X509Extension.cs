// namespace: Mono.Security.X509
// kind: class
// source: dump.cs lines 1849-1878

internal class X509Extension // TypeDefIndex: 57
{
	// Fields
	protected string extnOid; // 0x10
	protected bool extnCritical; // 0x18
	protected ASN1 extnValue; // 0x20

	// Methods

	// RVA: 0x1FEB5C0 Offset: 0x1FEB5C0 VA: 0x1FEB5C0
	public void .ctor(ASN1 asn1) { }

	// RVA: 0x1FEB8B0 Offset: 0x1FEB8B0 VA: 0x1FEB8B0 Slot: 4
	protected virtual void Decode() { }

	// RVA: 0x1FEB8B4 Offset: 0x1FEB8B4 VA: 0x1FEB8B4 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1FEBA14 Offset: 0x1FEBA14 VA: 0x1FEBA14 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1FEBA34 Offset: 0x1FEBA34 VA: 0x1FEBA34
	private void WriteLine(StringBuilder sb, int n, int pos) { }

	// RVA: 0x1FEBC8C Offset: 0x1FEBC8C VA: 0x1FEBC8C Slot: 3
	public override string ToString() { }
}

// Namespace: Mono.Security.X509
[DefaultMemberAttribute] // RVA: 0xD8D124 Offset: 0xD8D124 VA: 0xD8D124
