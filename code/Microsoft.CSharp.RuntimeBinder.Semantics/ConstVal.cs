// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: struct
// source: dump.cs lines 369430-369602

internal struct ConstVal // TypeDefIndex: 6548
{
	// Fields
	private static readonly object s_false; // 0x0
	private static readonly object s_true; // 0x8
	private static readonly object s_zeroInt32; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE111B4 Offset: 0xE111B4 VA: 0xE111B4
	private readonly object <ObjectVal>k__BackingField; // 0x0

	// Properties
	public object ObjectVal { get; }
	public bool BooleanVal { get; }
	public sbyte SByteVal { get; }
	public byte ByteVal { get; }
	public short Int16Val { get; }
	public ushort UInt16Val { get; }
	public int Int32Val { get; }
	public uint UInt32Val { get; }
	public long Int64Val { get; }
	public ulong UInt64Val { get; }
	public float SingleVal { get; }
	public double DoubleVal { get; }
	public Decimal DecimalVal { get; }
	public char CharVal { get; }
	public string StringVal { get; }
	public bool IsNullRef { get; }

	// Methods

	// RVA: 0xF43444 Offset: 0xF43444 VA: 0xF43444
	private void .ctor(object value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE11954 Offset: 0xE11954 VA: 0xE11954
	// RVA: 0xF4344C Offset: 0xF4344C VA: 0xF4344C
	public object get_ObjectVal() { }

	// RVA: 0xF43454 Offset: 0xF43454 VA: 0xF43454
	public bool get_BooleanVal() { }

	// RVA: 0xF4345C Offset: 0xF4345C VA: 0xF4345C
	public sbyte get_SByteVal() { }

	// RVA: 0xF43464 Offset: 0xF43464 VA: 0xF43464
	public byte get_ByteVal() { }

	// RVA: 0xF4346C Offset: 0xF4346C VA: 0xF4346C
	public short get_Int16Val() { }

	// RVA: 0xF43474 Offset: 0xF43474 VA: 0xF43474
	public ushort get_UInt16Val() { }

	// RVA: 0xF4347C Offset: 0xF4347C VA: 0xF4347C
	public int get_Int32Val() { }

	// RVA: 0xF43484 Offset: 0xF43484 VA: 0xF43484
	public uint get_UInt32Val() { }

	// RVA: 0xF4348C Offset: 0xF4348C VA: 0xF4348C
	public long get_Int64Val() { }

	// RVA: 0xF43494 Offset: 0xF43494 VA: 0xF43494
	public ulong get_UInt64Val() { }

	// RVA: 0xF4349C Offset: 0xF4349C VA: 0xF4349C
	public float get_SingleVal() { }

	// RVA: 0xF434A4 Offset: 0xF434A4 VA: 0xF434A4
	public double get_DoubleVal() { }

	// RVA: 0xF434AC Offset: 0xF434AC VA: 0xF434AC
	public Decimal get_DecimalVal() { }

	// RVA: 0xF434B4 Offset: 0xF434B4 VA: 0xF434B4
	public char get_CharVal() { }

	// RVA: 0xF434BC Offset: 0xF434BC VA: 0xF434BC
	public string get_StringVal() { }

	// RVA: 0xF434C4 Offset: 0xF434C4 VA: 0xF434C4
	public bool get_IsNullRef() { }

	// RVA: 0xF434D4 Offset: 0xF434D4 VA: 0xF434D4
	public bool IsZero(ConstValKind kind) { }

	// RVA: -1 Offset: -1
	private static T SpecialUnbox<T>(object o) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1759134 Offset: 0x1759134 VA: 0x1759134
	|-ConstVal.SpecialUnbox<bool>
	|
	|-RVA: 0x17592AC Offset: 0x17592AC VA: 0x17592AC
	|-ConstVal.SpecialUnbox<byte>
	|
	|-RVA: 0x175941C Offset: 0x175941C VA: 0x175941C
	|-ConstVal.SpecialUnbox<char>
	|
	|-RVA: 0x175958C Offset: 0x175958C VA: 0x175958C
	|-ConstVal.SpecialUnbox<Decimal>
	|
	|-RVA: 0x1759708 Offset: 0x1759708 VA: 0x1759708
	|-ConstVal.SpecialUnbox<double>
	|
	|-RVA: 0x1759874 Offset: 0x1759874 VA: 0x1759874
	|-ConstVal.SpecialUnbox<short>
	|
	|-RVA: 0x17599E4 Offset: 0x17599E4 VA: 0x17599E4
	|-ConstVal.SpecialUnbox<int>
	|
	|-RVA: 0x1759B54 Offset: 0x1759B54 VA: 0x1759B54
	|-ConstVal.SpecialUnbox<long>
	|
	|-RVA: 0x1759CC4 Offset: 0x1759CC4 VA: 0x1759CC4
	|-ConstVal.SpecialUnbox<object>
	|-ConstVal.SpecialUnbox<string>
	|
	|-RVA: 0x1759E28 Offset: 0x1759E28 VA: 0x1759E28
	|-ConstVal.SpecialUnbox<sbyte>
	|
	|-RVA: 0x1759F98 Offset: 0x1759F98 VA: 0x1759F98
	|-ConstVal.SpecialUnbox<float>
	|
	|-RVA: 0x175A104 Offset: 0x175A104 VA: 0x175A104
	|-ConstVal.SpecialUnbox<ushort>
	|
	|-RVA: 0x175A274 Offset: 0x175A274 VA: 0x175A274
	|-ConstVal.SpecialUnbox<uint>
	|
	|-RVA: 0x175A3E4 Offset: 0x175A3E4 VA: 0x175A3E4
	|-ConstVal.SpecialUnbox<ulong>
	*/

	// RVA: 0x1CC7A3C Offset: 0x1CC7A3C VA: 0x1CC7A3C
	private static bool IsDefault(object o) { }

	// RVA: 0x1CC7C88 Offset: 0x1CC7C88 VA: 0x1CC7C88
	public static ConstVal GetDefaultValue(ConstValKind kind) { }

	// RVA: 0x1CC7DC0 Offset: 0x1CC7DC0 VA: 0x1CC7DC0
	public static ConstVal Get(bool value) { }

	// RVA: 0x1CC7E50 Offset: 0x1CC7E50 VA: 0x1CC7E50
	public static ConstVal Get(int value) { }

	// RVA: 0x1CC7EE4 Offset: 0x1CC7EE4 VA: 0x1CC7EE4
	public static ConstVal Get(uint value) { }

	// RVA: 0x1CC7F44 Offset: 0x1CC7F44 VA: 0x1CC7F44
	public static ConstVal Get(Decimal value) { }

	// RVA: 0x1CC7FB0 Offset: 0x1CC7FB0 VA: 0x1CC7FB0
	public static ConstVal Get(string value) { }

	// RVA: 0x1CC7FB4 Offset: 0x1CC7FB4 VA: 0x1CC7FB4
	public static ConstVal Get(float value) { }

	// RVA: 0x1CC801C Offset: 0x1CC801C VA: 0x1CC801C
	public static ConstVal Get(double value) { }

	// RVA: 0x1CC8084 Offset: 0x1CC8084 VA: 0x1CC8084
	public static ConstVal Get(long value) { }

	// RVA: 0x1CC80E4 Offset: 0x1CC80E4 VA: 0x1CC80E4
	public static ConstVal Get(ulong value) { }

	// RVA: 0x1CC8144 Offset: 0x1CC8144 VA: 0x1CC8144
	public static ConstVal Get(object p) { }

	// RVA: 0x1CC8148 Offset: 0x1CC8148 VA: 0x1CC8148
	private static void .cctor() { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
