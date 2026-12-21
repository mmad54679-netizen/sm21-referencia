// namespace: (global)
// kind: struct
// source: dump.cs lines 73987-74022

private struct TimeSpanParse.TimeSpanTokenizer // TypeDefIndex: 747
{
	// Fields
	private int m_pos; // 0x0
	private string m_value; // 0x8

	// Properties
	internal bool EOL { get; }
	internal char NextChar { get; }
	internal char CurrentChar { get; }

	// Methods

	// RVA: 0xF47050 Offset: 0xF47050 VA: 0xF47050
	internal void Init(string input) { }

	// RVA: 0xF4705C Offset: 0xF4705C VA: 0xF4705C
	internal void Init(string input, int startPosition) { }

	// RVA: 0xF47068 Offset: 0xF47068 VA: 0xF47068
	internal TimeSpanParse.TimeSpanToken GetNextToken() { }

	// RVA: 0xF47070 Offset: 0xF47070 VA: 0xF47070
	internal bool get_EOL() { }

	// RVA: 0xF4709C Offset: 0xF4709C VA: 0xF4709C
	internal void BackOne() { }

	// RVA: 0xF470B0 Offset: 0xF470B0 VA: 0xF470B0
	internal char get_NextChar() { }

	// RVA: 0xF470C0 Offset: 0xF470C0 VA: 0xF470C0
	internal char get_CurrentChar() { }
}

// Namespace: 
