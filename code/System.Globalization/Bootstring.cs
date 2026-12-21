// namespace: System.Globalization
// kind: class
// source: dump.cs lines 75194-75227

internal class Bootstring // TypeDefIndex: 765
{
	// Fields
	private readonly char delimiter; // 0x10
	private readonly int base_num; // 0x14
	private readonly int tmin; // 0x18
	private readonly int tmax; // 0x1C
	private readonly int skew; // 0x20
	private readonly int damp; // 0x24
	private readonly int initial_bias; // 0x28
	private readonly int initial_n; // 0x2C

	// Methods

	// RVA: 0x2127FD4 Offset: 0x2127FD4 VA: 0x2127FD4
	public void .ctor(char delimiter, int baseNum, int tmin, int tmax, int skew, int damp, int initialBias, int initialN) { }

	// RVA: 0x212804C Offset: 0x212804C VA: 0x212804C
	public string Encode(string s, int offset) { }

	// RVA: 0x21283AC Offset: 0x21283AC VA: 0x21283AC
	private char EncodeDigit(int d) { }

	// RVA: 0x212843C Offset: 0x212843C VA: 0x212843C
	private int DecodeDigit(char c) { }

	// RVA: 0x21283C4 Offset: 0x21283C4 VA: 0x21283C4
	private int Adapt(int delta, int numPoints, bool firstTime) { }

	// RVA: 0x212847C Offset: 0x212847C VA: 0x212847C
	public string Decode(string s, int offset) { }
}

// Namespace: System.Globalization
