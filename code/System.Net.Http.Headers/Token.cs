// namespace: System.Net.Http.Headers
// kind: struct
// source: dump.cs lines 335675-335724

internal struct Token // TypeDefIndex: 5569
{
	// Fields
	public static readonly Token Empty; // 0x0
	private readonly Token.Type type; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xDFAB70 Offset: 0xDFAB70 VA: 0xDFAB70
	private int <StartPosition>k__BackingField; // 0x4
	[CompilerGeneratedAttribute] // RVA: 0xDFAB80 Offset: 0xDFAB80 VA: 0xDFAB80
	private int <EndPosition>k__BackingField; // 0x8

	// Properties
	public int StartPosition { get; set; }
	public int EndPosition { get; set; }
	public Token.Type Kind { get; }

	// Methods

	// RVA: 0xF4283C Offset: 0xF4283C VA: 0xF4283C
	public void .ctor(Token.Type type, int startPosition, int endPosition) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB2BC Offset: 0xDFB2BC VA: 0xDFB2BC
	// RVA: 0xF42848 Offset: 0xF42848 VA: 0xF42848
	public int get_StartPosition() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB2CC Offset: 0xDFB2CC VA: 0xDFB2CC
	// RVA: 0xF42850 Offset: 0xF42850 VA: 0xF42850
	private void set_StartPosition(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB2DC Offset: 0xDFB2DC VA: 0xDFB2DC
	// RVA: 0xF42858 Offset: 0xF42858 VA: 0xF42858
	public int get_EndPosition() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB2EC Offset: 0xDFB2EC VA: 0xDFB2EC
	// RVA: 0xF42860 Offset: 0xF42860 VA: 0xF42860
	private void set_EndPosition(int value) { }

	// RVA: 0xF42868 Offset: 0xF42868 VA: 0xF42868
	public Token.Type get_Kind() { }

	// RVA: 0x1C18E2C Offset: 0x1C18E2C VA: 0x1C18E2C
	public static Token.Type op_Implicit(Token token) { }

	// RVA: 0xF42870 Offset: 0xF42870 VA: 0xF42870 Slot: 3
	public override string ToString() { }

	// RVA: 0x1C18EBC Offset: 0x1C18EBC VA: 0x1C18EBC
	private static void .cctor() { }
}

// Namespace: 
