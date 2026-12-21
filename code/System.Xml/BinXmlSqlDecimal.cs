// namespace: System.Xml
// kind: struct
// source: dump.cs lines 176412-176473

internal struct BinXmlSqlDecimal // TypeDefIndex: 1791
{
	// Fields
	internal byte m_bLen; // 0x0
	internal byte m_bPrec; // 0x1
	internal byte m_bScale; // 0x2
	internal byte m_bSign; // 0x3
	internal uint m_data1; // 0x4
	internal uint m_data2; // 0x8
	internal uint m_data3; // 0xC
	internal uint m_data4; // 0x10
	private static readonly byte NUMERIC_MAX_PRECISION; // 0x0
	private static readonly byte MaxPrecision; // 0x1
	private static readonly byte MaxScale; // 0x2
	private static readonly int x_cNumeMax; // 0x4
	private static readonly long x_lInt32Base; // 0x8
	private static readonly ulong x_ulInt32Base; // 0x10
	private static readonly ulong x_ulInt32BaseForMod; // 0x18
	internal static readonly ulong x_llMax; // 0x20
	private static readonly double DUINT_BASE; // 0x28
	private static readonly double DUINT_BASE2; // 0x30
	private static readonly double DUINT_BASE3; // 0x38
	private static readonly uint[] x_rgulShiftBase; // 0x40
	private static readonly byte[] rgCLenFromPrec; // 0x48

	// Properties
	public bool IsPositive { get; }

	// Methods

	// RVA: 0xF49858 Offset: 0xF49858 VA: 0xF49858
	public bool get_IsPositive() { }

	// RVA: 0xF49868 Offset: 0xF49868 VA: 0xF49868
	public void .ctor(byte[] data, int offset, bool trim) { }

	// RVA: 0x1EF55AC Offset: 0x1EF55AC VA: 0x1EF55AC
	private static uint UIntFromByteArray(byte[] data, int offset) { }

	// RVA: 0x1EF5810 Offset: 0x1EF5810 VA: 0x1EF5810
	private static void MpDiv1(uint[] rgulU, ref int ciulU, uint iulD, out uint iulR) { }

	// RVA: 0x1EF5910 Offset: 0x1EF5910 VA: 0x1EF5910
	private static void MpNormalize(uint[] rgulU, ref int ciulU) { }

	// RVA: 0x1EF5968 Offset: 0x1EF5968 VA: 0x1EF5968
	private static char ChFromDigit(uint uiDigit) { }

	// RVA: 0xF49874 Offset: 0xF49874 VA: 0xF49874
	public Decimal ToDecimal() { }

	// RVA: 0xF4987C Offset: 0xF4987C VA: 0xF4987C
	private void TrimTrailingZeros() { }

	// RVA: 0xF49884 Offset: 0xF49884 VA: 0xF49884 Slot: 3
	public override string ToString() { }

	// RVA: 0x1EF5CF4 Offset: 0x1EF5CF4 VA: 0x1EF5CF4
	private static void .cctor() { }
}

// Namespace: System.Xml
