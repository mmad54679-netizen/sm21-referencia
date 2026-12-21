// namespace: System
// kind: class
// source: dump.cs lines 45385-46158

public static class Convert // TypeDefIndex: 196
{
	// Fields
	internal static readonly RuntimeType[] ConvertTypes; // 0x0
	private static readonly RuntimeType EnumType; // 0x8
	internal static readonly char[] base64Table; // 0x10
	public static readonly object DBNull; // 0x18

	// Methods

	// RVA: 0x20DAAC8 Offset: 0x20DAAC8 VA: 0x20DAAC8
	public static TypeCode GetTypeCode(object value) { }

	// RVA: 0x20DAB9C Offset: 0x20DAB9C VA: 0x20DAB9C
	public static object ChangeType(object value, TypeCode typeCode, IFormatProvider provider) { }

	// RVA: 0x20DB420 Offset: 0x20DB420 VA: 0x20DB420
	internal static object DefaultToType(IConvertible value, Type targetType, IFormatProvider provider) { }

	// RVA: 0x20DC608 Offset: 0x20DC608 VA: 0x20DC608
	public static object ChangeType(object value, Type conversionType) { }

	// RVA: 0x20DC6A0 Offset: 0x20DC6A0 VA: 0x20DC6A0
	public static object ChangeType(object value, Type conversionType, IFormatProvider provider) { }

	// RVA: 0x20DD688 Offset: 0x20DD688 VA: 0x20DD688
	public static bool ToBoolean(object value) { }

	// RVA: 0x20DD798 Offset: 0x20DD798 VA: 0x20DD798
	public static bool ToBoolean(object value, IFormatProvider provider) { }

	[CLSCompliantAttribute] // RVA: 0xD97358 Offset: 0xD97358 VA: 0xD97358
	// RVA: 0x20DD8AC Offset: 0x20DD8AC VA: 0x20DD8AC
	public static bool ToBoolean(sbyte value) { }

	// RVA: 0x20DD8B8 Offset: 0x20DD8B8 VA: 0x20DD8B8
	public static bool ToBoolean(byte value) { }

	// RVA: 0x20DD8C4 Offset: 0x20DD8C4 VA: 0x20DD8C4
	public static bool ToBoolean(short value) { }

	[CLSCompliantAttribute] // RVA: 0xD9736C Offset: 0xD9736C VA: 0xD9736C
	// RVA: 0x20DD8D0 Offset: 0x20DD8D0 VA: 0x20DD8D0
	public static bool ToBoolean(ushort value) { }

	// RVA: 0x20DD8DC Offset: 0x20DD8DC VA: 0x20DD8DC
	public static bool ToBoolean(int value) { }

	[CLSCompliantAttribute] // RVA: 0xD97380 Offset: 0xD97380 VA: 0xD97380
	// RVA: 0x20DD8E8 Offset: 0x20DD8E8 VA: 0x20DD8E8
	public static bool ToBoolean(uint value) { }

	// RVA: 0x20DD8F4 Offset: 0x20DD8F4 VA: 0x20DD8F4
	public static bool ToBoolean(long value) { }

	[CLSCompliantAttribute] // RVA: 0xD97394 Offset: 0xD97394 VA: 0xD97394
	// RVA: 0x20DD900 Offset: 0x20DD900 VA: 0x20DD900
	public static bool ToBoolean(ulong value) { }

	// RVA: 0x20DD90C Offset: 0x20DD90C VA: 0x20DD90C
	public static bool ToBoolean(string value, IFormatProvider provider) { }

	// RVA: 0x20DD988 Offset: 0x20DD988 VA: 0x20DD988
	public static bool ToBoolean(float value) { }

	// RVA: 0x20DD994 Offset: 0x20DD994 VA: 0x20DD994
	public static bool ToBoolean(double value) { }

	// RVA: 0x20DD9A0 Offset: 0x20DD9A0 VA: 0x20DD9A0
	public static bool ToBoolean(Decimal value) { }

	// RVA: 0x20DDA24 Offset: 0x20DDA24 VA: 0x20DDA24
	public static char ToChar(object value, IFormatProvider provider) { }

	[CLSCompliantAttribute] // RVA: 0xD973A8 Offset: 0xD973A8 VA: 0xD973A8
	// RVA: 0x20DDB38 Offset: 0x20DDB38 VA: 0x20DDB38
	public static char ToChar(sbyte value) { }

	// RVA: 0x20DDBD0 Offset: 0x20DDBD0 VA: 0x20DDBD0
	public static char ToChar(byte value) { }

	// RVA: 0x20DDBD8 Offset: 0x20DDBD8 VA: 0x20DDBD8
	public static char ToChar(short value) { }

	[CLSCompliantAttribute] // RVA: 0xD973BC Offset: 0xD973BC VA: 0xD973BC
	// RVA: 0x20DDC74 Offset: 0x20DDC74 VA: 0x20DDC74
	public static char ToChar(ushort value) { }

	// RVA: 0x20DDC78 Offset: 0x20DDC78 VA: 0x20DDC78
	public static char ToChar(int value) { }

	[CLSCompliantAttribute] // RVA: 0xD973D0 Offset: 0xD973D0 VA: 0xD973D0
	// RVA: 0x20DDD14 Offset: 0x20DDD14 VA: 0x20DDD14
	public static char ToChar(uint value) { }

	// RVA: 0x20DDDB0 Offset: 0x20DDDB0 VA: 0x20DDDB0
	public static char ToChar(long value) { }

	[CLSCompliantAttribute] // RVA: 0xD973E4 Offset: 0xD973E4 VA: 0xD973E4
	// RVA: 0x20DDE4C Offset: 0x20DDE4C VA: 0x20DDE4C
	public static char ToChar(ulong value) { }

	// RVA: 0x20DDEE8 Offset: 0x20DDEE8 VA: 0x20DDEE8
	public static char ToChar(string value, IFormatProvider provider) { }

	[CLSCompliantAttribute] // RVA: 0xD973F8 Offset: 0xD973F8 VA: 0xD973F8
	// RVA: 0x20DDFD0 Offset: 0x20DDFD0 VA: 0x20DDFD0
	public static sbyte ToSByte(object value, IFormatProvider provider) { }

	[CLSCompliantAttribute] // RVA: 0xD9740C Offset: 0xD9740C VA: 0xD9740C
	// RVA: 0x20DE0E4 Offset: 0x20DE0E4 VA: 0x20DE0E4
	public static sbyte ToSByte(bool value) { }

	[CLSCompliantAttribute] // RVA: 0xD97420 Offset: 0xD97420 VA: 0xD97420
	// RVA: 0x20DE0EC Offset: 0x20DE0EC VA: 0x20DE0EC
	public static sbyte ToSByte(char value) { }

	[CLSCompliantAttribute] // RVA: 0xD97434 Offset: 0xD97434 VA: 0xD97434
	// RVA: 0x20DE18C Offset: 0x20DE18C VA: 0x20DE18C
	public static sbyte ToSByte(byte value) { }

	[CLSCompliantAttribute] // RVA: 0xD97448 Offset: 0xD97448 VA: 0xD97448
	// RVA: 0x20DE228 Offset: 0x20DE228 VA: 0x20DE228
	public static sbyte ToSByte(short value) { }

	[CLSCompliantAttribute] // RVA: 0xD9745C Offset: 0xD9745C VA: 0xD9745C
	// RVA: 0x20DE2CC Offset: 0x20DE2CC VA: 0x20DE2CC
	public static sbyte ToSByte(ushort value) { }

	[CLSCompliantAttribute] // RVA: 0xD97470 Offset: 0xD97470 VA: 0xD97470
	// RVA: 0x20DE36C Offset: 0x20DE36C VA: 0x20DE36C
	public static sbyte ToSByte(int value) { }

	[CLSCompliantAttribute] // RVA: 0xD97484 Offset: 0xD97484 VA: 0xD97484
	// RVA: 0x20DE40C Offset: 0x20DE40C VA: 0x20DE40C
	public static sbyte ToSByte(uint value) { }

	[CLSCompliantAttribute] // RVA: 0xD97498 Offset: 0xD97498 VA: 0xD97498
	// RVA: 0x20DE4A8 Offset: 0x20DE4A8 VA: 0x20DE4A8
	public static sbyte ToSByte(long value) { }

	[CLSCompliantAttribute] // RVA: 0xD974AC Offset: 0xD974AC VA: 0xD974AC
	// RVA: 0x20DE548 Offset: 0x20DE548 VA: 0x20DE548
	public static sbyte ToSByte(ulong value) { }

	[CLSCompliantAttribute] // RVA: 0xD974C0 Offset: 0xD974C0 VA: 0xD974C0
	// RVA: 0x20DE5E4 Offset: 0x20DE5E4 VA: 0x20DE5E4
	public static sbyte ToSByte(float value) { }

	[CLSCompliantAttribute] // RVA: 0xD974D4 Offset: 0xD974D4 VA: 0xD974D4
	// RVA: 0x20DE650 Offset: 0x20DE650 VA: 0x20DE650
	public static sbyte ToSByte(double value) { }

	[CLSCompliantAttribute] // RVA: 0xD974E8 Offset: 0xD974E8 VA: 0xD974E8
	// RVA: 0x20DE7D4 Offset: 0x20DE7D4 VA: 0x20DE7D4
	public static sbyte ToSByte(Decimal value) { }

	[CLSCompliantAttribute] // RVA: 0xD974FC Offset: 0xD974FC VA: 0xD974FC
	// RVA: 0x20DE858 Offset: 0x20DE858 VA: 0x20DE858
	public static sbyte ToSByte(string value, IFormatProvider provider) { }

	// RVA: 0x20DE868 Offset: 0x20DE868 VA: 0x20DE868
	public static byte ToByte(object value, IFormatProvider provider) { }

	// RVA: 0x20DE97C Offset: 0x20DE97C VA: 0x20DE97C
	public static byte ToByte(bool value) { }

	// RVA: 0x20DE984 Offset: 0x20DE984 VA: 0x20DE984
	public static byte ToByte(char value) { }

	[CLSCompliantAttribute] // RVA: 0xD97510 Offset: 0xD97510 VA: 0xD97510
	// RVA: 0x20DEA24 Offset: 0x20DEA24 VA: 0x20DEA24
	public static byte ToByte(sbyte value) { }

	// RVA: 0x20DEAC0 Offset: 0x20DEAC0 VA: 0x20DEAC0
	public static byte ToByte(short value) { }

	[CLSCompliantAttribute] // RVA: 0xD97524 Offset: 0xD97524 VA: 0xD97524
	// RVA: 0x20DEB60 Offset: 0x20DEB60 VA: 0x20DEB60
	public static byte ToByte(ushort value) { }

	// RVA: 0x20DEC00 Offset: 0x20DEC00 VA: 0x20DEC00
	public static byte ToByte(int value) { }

	[CLSCompliantAttribute] // RVA: 0xD97538 Offset: 0xD97538 VA: 0xD97538
	// RVA: 0x20DEC9C Offset: 0x20DEC9C VA: 0x20DEC9C
	public static byte ToByte(uint value) { }

	// RVA: 0x20DED38 Offset: 0x20DED38 VA: 0x20DED38
	public static byte ToByte(long value) { }

	[CLSCompliantAttribute] // RVA: 0xD9754C Offset: 0xD9754C VA: 0xD9754C
	// RVA: 0x20DEDD4 Offset: 0x20DEDD4 VA: 0x20DEDD4
	public static byte ToByte(ulong value) { }

	// RVA: 0x20DEE70 Offset: 0x20DEE70 VA: 0x20DEE70
	public static byte ToByte(float value) { }

	// RVA: 0x20DEEDC Offset: 0x20DEEDC VA: 0x20DEEDC
	public static byte ToByte(double value) { }

	// RVA: 0x20DEF4C Offset: 0x20DEF4C VA: 0x20DEF4C
	public static byte ToByte(Decimal value) { }

	// RVA: 0x20DEFD0 Offset: 0x20DEFD0 VA: 0x20DEFD0
	public static byte ToByte(string value) { }

	// RVA: 0x20DF058 Offset: 0x20DF058 VA: 0x20DF058
	public static byte ToByte(string value, IFormatProvider provider) { }

	// RVA: 0x20DF070 Offset: 0x20DF070 VA: 0x20DF070
	public static short ToInt16(object value, IFormatProvider provider) { }

	// RVA: 0x20DF184 Offset: 0x20DF184 VA: 0x20DF184
	public static short ToInt16(bool value) { }

	// RVA: 0x20DF18C Offset: 0x20DF18C VA: 0x20DF18C
	public static short ToInt16(char value) { }

	[CLSCompliantAttribute] // RVA: 0xD97560 Offset: 0xD97560 VA: 0xD97560
	// RVA: 0x20DF228 Offset: 0x20DF228 VA: 0x20DF228
	public static short ToInt16(sbyte value) { }

	// RVA: 0x20DF230 Offset: 0x20DF230 VA: 0x20DF230
	public static short ToInt16(byte value) { }

	[CLSCompliantAttribute] // RVA: 0xD97574 Offset: 0xD97574 VA: 0xD97574
	// RVA: 0x20DF238 Offset: 0x20DF238 VA: 0x20DF238
	public static short ToInt16(ushort value) { }

	// RVA: 0x20DF2D4 Offset: 0x20DF2D4 VA: 0x20DF2D4
	public static short ToInt16(int value) { }

	[CLSCompliantAttribute] // RVA: 0xD97588 Offset: 0xD97588 VA: 0xD97588
	// RVA: 0x20DF374 Offset: 0x20DF374 VA: 0x20DF374
	public static short ToInt16(uint value) { }

	// RVA: 0x20DF410 Offset: 0x20DF410 VA: 0x20DF410
	public static short ToInt16(short value) { }

	// RVA: 0x20DF414 Offset: 0x20DF414 VA: 0x20DF414
	public static short ToInt16(long value) { }

	[CLSCompliantAttribute] // RVA: 0xD9759C Offset: 0xD9759C VA: 0xD9759C
	// RVA: 0x20DF4B4 Offset: 0x20DF4B4 VA: 0x20DF4B4
	public static short ToInt16(ulong value) { }

	// RVA: 0x20DF550 Offset: 0x20DF550 VA: 0x20DF550
	public static short ToInt16(float value) { }

	// RVA: 0x20DF5BC Offset: 0x20DF5BC VA: 0x20DF5BC
	public static short ToInt16(double value) { }

	// RVA: 0x20DF62C Offset: 0x20DF62C VA: 0x20DF62C
	public static short ToInt16(Decimal value) { }

	// RVA: 0x20DF6B0 Offset: 0x20DF6B0 VA: 0x20DF6B0
	public static short ToInt16(string value, IFormatProvider provider) { }

	[CLSCompliantAttribute] // RVA: 0xD975B0 Offset: 0xD975B0 VA: 0xD975B0
	// RVA: 0x20DF6C8 Offset: 0x20DF6C8 VA: 0x20DF6C8
	public static ushort ToUInt16(object value, IFormatProvider provider) { }

	[CLSCompliantAttribute] // RVA: 0xD975C4 Offset: 0xD975C4 VA: 0xD975C4
	// RVA: 0x20DF7DC Offset: 0x20DF7DC VA: 0x20DF7DC
	public static ushort ToUInt16(bool value) { }

	[CLSCompliantAttribute] // RVA: 0xD975D8 Offset: 0xD975D8 VA: 0xD975D8
	// RVA: 0x20DF7E4 Offset: 0x20DF7E4 VA: 0x20DF7E4
	public static ushort ToUInt16(char value) { }

	[CLSCompliantAttribute] // RVA: 0xD975EC Offset: 0xD975EC VA: 0xD975EC
	// RVA: 0x20DF7E8 Offset: 0x20DF7E8 VA: 0x20DF7E8
	public static ushort ToUInt16(sbyte value) { }

	[CLSCompliantAttribute] // RVA: 0xD97600 Offset: 0xD97600 VA: 0xD97600
	// RVA: 0x20DF880 Offset: 0x20DF880 VA: 0x20DF880
	public static ushort ToUInt16(byte value) { }

	[CLSCompliantAttribute] // RVA: 0xD97614 Offset: 0xD97614 VA: 0xD97614
	// RVA: 0x20DF888 Offset: 0x20DF888 VA: 0x20DF888
	public static ushort ToUInt16(short value) { }

	[CLSCompliantAttribute] // RVA: 0xD97628 Offset: 0xD97628 VA: 0xD97628
	// RVA: 0x20DF924 Offset: 0x20DF924 VA: 0x20DF924
	public static ushort ToUInt16(int value) { }

	[CLSCompliantAttribute] // RVA: 0xD9763C Offset: 0xD9763C VA: 0xD9763C
	// RVA: 0x20DF9C0 Offset: 0x20DF9C0 VA: 0x20DF9C0
	public static ushort ToUInt16(uint value) { }

	[CLSCompliantAttribute] // RVA: 0xD97650 Offset: 0xD97650 VA: 0xD97650
	// RVA: 0x20DFA5C Offset: 0x20DFA5C VA: 0x20DFA5C
	public static ushort ToUInt16(long value) { }

	[CLSCompliantAttribute] // RVA: 0xD97664 Offset: 0xD97664 VA: 0xD97664
	// RVA: 0x20DFAF8 Offset: 0x20DFAF8 VA: 0x20DFAF8
	public static ushort ToUInt16(ulong value) { }

	[CLSCompliantAttribute] // RVA: 0xD97678 Offset: 0xD97678 VA: 0xD97678
	// RVA: 0x20DFB94 Offset: 0x20DFB94 VA: 0x20DFB94
	public static ushort ToUInt16(float value) { }

	[CLSCompliantAttribute] // RVA: 0xD9768C Offset: 0xD9768C VA: 0xD9768C
	// RVA: 0x20DFC00 Offset: 0x20DFC00 VA: 0x20DFC00
	public static ushort ToUInt16(double value) { }

	[CLSCompliantAttribute] // RVA: 0xD976A0 Offset: 0xD976A0 VA: 0xD976A0
	// RVA: 0x20DFC70 Offset: 0x20DFC70 VA: 0x20DFC70
	public static ushort ToUInt16(Decimal value) { }

	[CLSCompliantAttribute] // RVA: 0xD976B4 Offset: 0xD976B4 VA: 0xD976B4
	// RVA: 0x20DFCF4 Offset: 0x20DFCF4 VA: 0x20DFCF4
	public static ushort ToUInt16(string value, IFormatProvider provider) { }

	// RVA: 0x20DFD0C Offset: 0x20DFD0C VA: 0x20DFD0C
	public static int ToInt32(object value) { }

	// RVA: 0x20DFE1C Offset: 0x20DFE1C VA: 0x20DFE1C
	public static int ToInt32(object value, IFormatProvider provider) { }

	// RVA: 0x20DFF30 Offset: 0x20DFF30 VA: 0x20DFF30
	public static int ToInt32(bool value) { }

	// RVA: 0x20DFF38 Offset: 0x20DFF38 VA: 0x20DFF38
	public static int ToInt32(char value) { }

	// RVA: 0x20DFF40 Offset: 0x20DFF40 VA: 0x20DFF40
	public static int ToInt32(byte value) { }

	// RVA: 0x20DFF48 Offset: 0x20DFF48 VA: 0x20DFF48
	public static int ToInt32(short value) { }

	[CLSCompliantAttribute] // RVA: 0xD976C8 Offset: 0xD976C8 VA: 0xD976C8
	// RVA: 0x20DFF50 Offset: 0x20DFF50 VA: 0x20DFF50
	public static int ToInt32(ushort value) { }

	[CLSCompliantAttribute] // RVA: 0xD976DC Offset: 0xD976DC VA: 0xD976DC
	// RVA: 0x20DFF58 Offset: 0x20DFF58 VA: 0x20DFF58
	public static int ToInt32(uint value) { }

	// RVA: 0x20DFFF0 Offset: 0x20DFFF0 VA: 0x20DFFF0
	public static int ToInt32(int value) { }

	// RVA: 0x20DFFF4 Offset: 0x20DFFF4 VA: 0x20DFFF4
	public static int ToInt32(long value) { }

	[CLSCompliantAttribute] // RVA: 0xD976F0 Offset: 0xD976F0 VA: 0xD976F0
	// RVA: 0x20E0094 Offset: 0x20E0094 VA: 0x20E0094
	public static int ToInt32(ulong value) { }

	// RVA: 0x20E0130 Offset: 0x20E0130 VA: 0x20E0130
	public static int ToInt32(float value) { }

	// RVA: 0x20DE6C0 Offset: 0x20DE6C0 VA: 0x20DE6C0
	public static int ToInt32(double value) { }

	// RVA: 0x20E019C Offset: 0x20E019C VA: 0x20E019C
	public static int ToInt32(Decimal value) { }

	// RVA: 0x20E0214 Offset: 0x20E0214 VA: 0x20E0214
	public static int ToInt32(string value) { }

	// RVA: 0x20E029C Offset: 0x20E029C VA: 0x20E029C
	public static int ToInt32(string value, IFormatProvider provider) { }

	[CLSCompliantAttribute] // RVA: 0xD97704 Offset: 0xD97704 VA: 0xD97704
	// RVA: 0x20E02B4 Offset: 0x20E02B4 VA: 0x20E02B4
	public static uint ToUInt32(object value) { }

	[CLSCompliantAttribute] // RVA: 0xD97718 Offset: 0xD97718 VA: 0xD97718
	// RVA: 0x20E03C4 Offset: 0x20E03C4 VA: 0x20E03C4
	public static uint ToUInt32(object value, IFormatProvider provider) { }

	[CLSCompliantAttribute] // RVA: 0xD9772C Offset: 0xD9772C VA: 0xD9772C
	// RVA: 0x20E04D8 Offset: 0x20E04D8 VA: 0x20E04D8
	public static uint ToUInt32(bool value) { }

	[CLSCompliantAttribute] // RVA: 0xD97740 Offset: 0xD97740 VA: 0xD97740
	// RVA: 0x20E04E0 Offset: 0x20E04E0 VA: 0x20E04E0
	public static uint ToUInt32(char value) { }

	[CLSCompliantAttribute] // RVA: 0xD97754 Offset: 0xD97754 VA: 0xD97754
	// RVA: 0x20E04E8 Offset: 0x20E04E8 VA: 0x20E04E8
	public static uint ToUInt32(sbyte value) { }

	[CLSCompliantAttribute] // RVA: 0xD97768 Offset: 0xD97768 VA: 0xD97768
	// RVA: 0x20E0580 Offset: 0x20E0580 VA: 0x20E0580
	public static uint ToUInt32(byte value) { }

	[CLSCompliantAttribute] // RVA: 0xD9777C Offset: 0xD9777C VA: 0xD9777C
	// RVA: 0x20E0588 Offset: 0x20E0588 VA: 0x20E0588
	public static uint ToUInt32(short value) { }

	[CLSCompliantAttribute] // RVA: 0xD97790 Offset: 0xD97790 VA: 0xD97790
	// RVA: 0x20E0620 Offset: 0x20E0620 VA: 0x20E0620
	public static uint ToUInt32(ushort value) { }

	[CLSCompliantAttribute] // RVA: 0xD977A4 Offset: 0xD977A4 VA: 0xD977A4
	// RVA: 0x20E0628 Offset: 0x20E0628 VA: 0x20E0628
	public static uint ToUInt32(int value) { }

	[CLSCompliantAttribute] // RVA: 0xD977B8 Offset: 0xD977B8 VA: 0xD977B8
	// RVA: 0x20E06C0 Offset: 0x20E06C0 VA: 0x20E06C0
	public static uint ToUInt32(long value) { }

	[CLSCompliantAttribute] // RVA: 0xD977CC Offset: 0xD977CC VA: 0xD977CC
	// RVA: 0x20E075C Offset: 0x20E075C VA: 0x20E075C
	public static uint ToUInt32(ulong value) { }

	[CLSCompliantAttribute] // RVA: 0xD977E0 Offset: 0xD977E0 VA: 0xD977E0
	// RVA: 0x20E07F8 Offset: 0x20E07F8 VA: 0x20E07F8
	public static uint ToUInt32(float value) { }

	[CLSCompliantAttribute] // RVA: 0xD977F4 Offset: 0xD977F4 VA: 0xD977F4
	// RVA: 0x20E0864 Offset: 0x20E0864 VA: 0x20E0864
	public static uint ToUInt32(double value) { }

	[CLSCompliantAttribute] // RVA: 0xD97808 Offset: 0xD97808 VA: 0xD97808
	// RVA: 0x20E094C Offset: 0x20E094C VA: 0x20E094C
	public static uint ToUInt32(Decimal value) { }

	[CLSCompliantAttribute] // RVA: 0xD9781C Offset: 0xD9781C VA: 0xD9781C
	// RVA: 0x20E09D0 Offset: 0x20E09D0 VA: 0x20E09D0
	public static uint ToUInt32(string value, IFormatProvider provider) { }

	// RVA: 0x20E09E8 Offset: 0x20E09E8 VA: 0x20E09E8
	public static long ToInt64(object value) { }

	// RVA: 0x20E0AF8 Offset: 0x20E0AF8 VA: 0x20E0AF8
	public static long ToInt64(object value, IFormatProvider provider) { }

	// RVA: 0x20E0C0C Offset: 0x20E0C0C VA: 0x20E0C0C
	public static long ToInt64(bool value) { }

	// RVA: 0x20E0C14 Offset: 0x20E0C14 VA: 0x20E0C14
	public static long ToInt64(char value) { }

	[CLSCompliantAttribute] // RVA: 0xD97830 Offset: 0xD97830 VA: 0xD97830
	// RVA: 0x20E0C1C Offset: 0x20E0C1C VA: 0x20E0C1C
	public static long ToInt64(sbyte value) { }

	// RVA: 0x20E0C24 Offset: 0x20E0C24 VA: 0x20E0C24
	public static long ToInt64(byte value) { }

	// RVA: 0x20E0C2C Offset: 0x20E0C2C VA: 0x20E0C2C
	public static long ToInt64(short value) { }

	[CLSCompliantAttribute] // RVA: 0xD97844 Offset: 0xD97844 VA: 0xD97844
	// RVA: 0x20E0C34 Offset: 0x20E0C34 VA: 0x20E0C34
	public static long ToInt64(ushort value) { }

	// RVA: 0x20E0C3C Offset: 0x20E0C3C VA: 0x20E0C3C
	public static long ToInt64(int value) { }

	[CLSCompliantAttribute] // RVA: 0xD97858 Offset: 0xD97858 VA: 0xD97858
	// RVA: 0x20E0C44 Offset: 0x20E0C44 VA: 0x20E0C44
	public static long ToInt64(uint value) { }

	[CLSCompliantAttribute] // RVA: 0xD9786C Offset: 0xD9786C VA: 0xD9786C
	// RVA: 0x20E0C4C Offset: 0x20E0C4C VA: 0x20E0C4C
	public static long ToInt64(ulong value) { }

	// RVA: 0x20E0CE4 Offset: 0x20E0CE4 VA: 0x20E0CE4
	public static long ToInt64(float value) { }

	// RVA: 0x20E0D50 Offset: 0x20E0D50 VA: 0x20E0D50
	public static long ToInt64(double value) { }

	// RVA: 0x20E0E48 Offset: 0x20E0E48 VA: 0x20E0E48
	public static long ToInt64(Decimal value) { }

	// RVA: 0x20E0ECC Offset: 0x20E0ECC VA: 0x20E0ECC
	public static long ToInt64(string value) { }

	// RVA: 0x20E0F54 Offset: 0x20E0F54 VA: 0x20E0F54
	public static long ToInt64(string value, IFormatProvider provider) { }

	[CLSCompliantAttribute] // RVA: 0xD97880 Offset: 0xD97880 VA: 0xD97880
	// RVA: 0x20E0F6C Offset: 0x20E0F6C VA: 0x20E0F6C
	public static ulong ToUInt64(object value, IFormatProvider provider) { }

	[CLSCompliantAttribute] // RVA: 0xD97894 Offset: 0xD97894 VA: 0xD97894
	// RVA: 0x20E1080 Offset: 0x20E1080 VA: 0x20E1080
	public static ulong ToUInt64(bool value) { }

	[CLSCompliantAttribute] // RVA: 0xD978A8 Offset: 0xD978A8 VA: 0xD978A8
	// RVA: 0x20E1088 Offset: 0x20E1088 VA: 0x20E1088
	public static ulong ToUInt64(char value) { }

	[CLSCompliantAttribute] // RVA: 0xD978BC Offset: 0xD978BC VA: 0xD978BC
	// RVA: 0x20E1090 Offset: 0x20E1090 VA: 0x20E1090
	public static ulong ToUInt64(sbyte value) { }

	[CLSCompliantAttribute] // RVA: 0xD978D0 Offset: 0xD978D0 VA: 0xD978D0
	// RVA: 0x20E112C Offset: 0x20E112C VA: 0x20E112C
	public static ulong ToUInt64(byte value) { }

	[CLSCompliantAttribute] // RVA: 0xD978E4 Offset: 0xD978E4 VA: 0xD978E4
	// RVA: 0x20E1134 Offset: 0x20E1134 VA: 0x20E1134
	public static ulong ToUInt64(short value) { }

	[CLSCompliantAttribute] // RVA: 0xD978F8 Offset: 0xD978F8 VA: 0xD978F8
	// RVA: 0x20E11D0 Offset: 0x20E11D0 VA: 0x20E11D0
	public static ulong ToUInt64(ushort value) { }

	[CLSCompliantAttribute] // RVA: 0xD9790C Offset: 0xD9790C VA: 0xD9790C
	// RVA: 0x20E11D8 Offset: 0x20E11D8 VA: 0x20E11D8
	public static ulong ToUInt64(int value) { }

	[CLSCompliantAttribute] // RVA: 0xD97920 Offset: 0xD97920 VA: 0xD97920
	// RVA: 0x20E1270 Offset: 0x20E1270 VA: 0x20E1270
	public static ulong ToUInt64(uint value) { }

	[CLSCompliantAttribute] // RVA: 0xD97934 Offset: 0xD97934 VA: 0xD97934
	// RVA: 0x20E1278 Offset: 0x20E1278 VA: 0x20E1278
	public static ulong ToUInt64(long value) { }

	[CLSCompliantAttribute] // RVA: 0xD97948 Offset: 0xD97948 VA: 0xD97948
	// RVA: 0x20E1310 Offset: 0x20E1310 VA: 0x20E1310
	public static ulong ToUInt64(float value) { }

	[CLSCompliantAttribute] // RVA: 0xD9795C Offset: 0xD9795C VA: 0xD9795C
	// RVA: 0x20E137C Offset: 0x20E137C VA: 0x20E137C
	public static ulong ToUInt64(double value) { }

	[CLSCompliantAttribute] // RVA: 0xD97970 Offset: 0xD97970 VA: 0xD97970
	// RVA: 0x20E1474 Offset: 0x20E1474 VA: 0x20E1474
	public static ulong ToUInt64(Decimal value) { }

	[CLSCompliantAttribute] // RVA: 0xD97984 Offset: 0xD97984 VA: 0xD97984
	// RVA: 0x20E14F8 Offset: 0x20E14F8 VA: 0x20E14F8
	public static ulong ToUInt64(string value, IFormatProvider provider) { }

	// RVA: 0x20E1510 Offset: 0x20E1510 VA: 0x20E1510
	public static float ToSingle(object value, IFormatProvider provider) { }

	[CLSCompliantAttribute] // RVA: 0xD97998 Offset: 0xD97998 VA: 0xD97998
	// RVA: 0x20E1624 Offset: 0x20E1624 VA: 0x20E1624
	public static float ToSingle(sbyte value) { }

	// RVA: 0x20E1630 Offset: 0x20E1630 VA: 0x20E1630
	public static float ToSingle(byte value) { }

	// RVA: 0x20E163C Offset: 0x20E163C VA: 0x20E163C
	public static float ToSingle(short value) { }

	[CLSCompliantAttribute] // RVA: 0xD979AC Offset: 0xD979AC VA: 0xD979AC
	// RVA: 0x20E1648 Offset: 0x20E1648 VA: 0x20E1648
	public static float ToSingle(ushort value) { }

	// RVA: 0x20E1654 Offset: 0x20E1654 VA: 0x20E1654
	public static float ToSingle(int value) { }

	[CLSCompliantAttribute] // RVA: 0xD979C0 Offset: 0xD979C0 VA: 0xD979C0
	// RVA: 0x20E165C Offset: 0x20E165C VA: 0x20E165C
	public static float ToSingle(uint value) { }

	// RVA: 0x20E1668 Offset: 0x20E1668 VA: 0x20E1668
	public static float ToSingle(long value) { }

	[CLSCompliantAttribute] // RVA: 0xD979D4 Offset: 0xD979D4 VA: 0xD979D4
	// RVA: 0x20E1670 Offset: 0x20E1670 VA: 0x20E1670
	public static float ToSingle(ulong value) { }

	// RVA: 0x20E167C Offset: 0x20E167C VA: 0x20E167C
	public static float ToSingle(double value) { }

	// RVA: 0x20E1684 Offset: 0x20E1684 VA: 0x20E1684
	public static float ToSingle(Decimal value) { }

	// RVA: 0x20E16FC Offset: 0x20E16FC VA: 0x20E16FC
	public static float ToSingle(string value, IFormatProvider provider) { }

	// RVA: 0x20E1718 Offset: 0x20E1718 VA: 0x20E1718
	public static float ToSingle(bool value) { }

	// RVA: 0x20E172C Offset: 0x20E172C VA: 0x20E172C
	public static double ToDouble(object value) { }

	// RVA: 0x20E183C Offset: 0x20E183C VA: 0x20E183C
	public static double ToDouble(object value, IFormatProvider provider) { }

	[CLSCompliantAttribute] // RVA: 0xD979E8 Offset: 0xD979E8 VA: 0xD979E8
	// RVA: 0x20E1950 Offset: 0x20E1950 VA: 0x20E1950
	public static double ToDouble(sbyte value) { }

	// RVA: 0x20E195C Offset: 0x20E195C VA: 0x20E195C
	public static double ToDouble(byte value) { }

	// RVA: 0x20E1968 Offset: 0x20E1968 VA: 0x20E1968
	public static double ToDouble(short value) { }

	[CLSCompliantAttribute] // RVA: 0xD979FC Offset: 0xD979FC VA: 0xD979FC
	// RVA: 0x20E1974 Offset: 0x20E1974 VA: 0x20E1974
	public static double ToDouble(ushort value) { }

	// RVA: 0x20E1980 Offset: 0x20E1980 VA: 0x20E1980
	public static double ToDouble(int value) { }

	[CLSCompliantAttribute] // RVA: 0xD97A10 Offset: 0xD97A10 VA: 0xD97A10
	// RVA: 0x20E1988 Offset: 0x20E1988 VA: 0x20E1988
	public static double ToDouble(uint value) { }

	// RVA: 0x20E1990 Offset: 0x20E1990 VA: 0x20E1990
	public static double ToDouble(long value) { }

	[CLSCompliantAttribute] // RVA: 0xD97A24 Offset: 0xD97A24 VA: 0xD97A24
	// RVA: 0x20E1998 Offset: 0x20E1998 VA: 0x20E1998
	public static double ToDouble(ulong value) { }

	// RVA: 0x20E19A0 Offset: 0x20E19A0 VA: 0x20E19A0
	public static double ToDouble(float value) { }

	// RVA: 0x20E19A8 Offset: 0x20E19A8 VA: 0x20E19A8
	public static double ToDouble(Decimal value) { }

	// RVA: 0x20E1A20 Offset: 0x20E1A20 VA: 0x20E1A20
	public static double ToDouble(string value) { }

	// RVA: 0x20E1AD0 Offset: 0x20E1AD0 VA: 0x20E1AD0
	public static double ToDouble(string value, IFormatProvider provider) { }

	// RVA: 0x20E1B64 Offset: 0x20E1B64 VA: 0x20E1B64
	public static double ToDouble(bool value) { }

	// RVA: 0x20E1B78 Offset: 0x20E1B78 VA: 0x20E1B78
	public static Decimal ToDecimal(object value) { }

	// RVA: 0x20E1CA8 Offset: 0x20E1CA8 VA: 0x20E1CA8
	public static Decimal ToDecimal(object value, IFormatProvider provider) { }

	[CLSCompliantAttribute] // RVA: 0xD97A38 Offset: 0xD97A38 VA: 0xD97A38
	// RVA: 0x20E1DDC Offset: 0x20E1DDC VA: 0x20E1DDC
	public static Decimal ToDecimal(sbyte value) { }

	// RVA: 0x20E1E44 Offset: 0x20E1E44 VA: 0x20E1E44
	public static Decimal ToDecimal(byte value) { }

	// RVA: 0x20E1EAC Offset: 0x20E1EAC VA: 0x20E1EAC
	public static Decimal ToDecimal(short value) { }

	[CLSCompliantAttribute] // RVA: 0xD97A4C Offset: 0xD97A4C VA: 0xD97A4C
	// RVA: 0x20E1F14 Offset: 0x20E1F14 VA: 0x20E1F14
	public static Decimal ToDecimal(ushort value) { }

	// RVA: 0x20E1F7C Offset: 0x20E1F7C VA: 0x20E1F7C
	public static Decimal ToDecimal(int value) { }

	[CLSCompliantAttribute] // RVA: 0xD97A60 Offset: 0xD97A60 VA: 0xD97A60
	// RVA: 0x20E1FE4 Offset: 0x20E1FE4 VA: 0x20E1FE4
	public static Decimal ToDecimal(uint value) { }

	// RVA: 0x20E204C Offset: 0x20E204C VA: 0x20E204C
	public static Decimal ToDecimal(long value) { }

	[CLSCompliantAttribute] // RVA: 0xD97A74 Offset: 0xD97A74 VA: 0xD97A74
	// RVA: 0x20E20B4 Offset: 0x20E20B4 VA: 0x20E20B4
	public static Decimal ToDecimal(ulong value) { }

	// RVA: 0x20E211C Offset: 0x20E211C VA: 0x20E211C
	public static Decimal ToDecimal(float value) { }

	// RVA: 0x20E218C Offset: 0x20E218C VA: 0x20E218C
	public static Decimal ToDecimal(double value) { }

	// RVA: 0x20E21FC Offset: 0x20E21FC VA: 0x20E21FC
	public static Decimal ToDecimal(string value, IFormatProvider provider) { }

	// RVA: 0x20E22A0 Offset: 0x20E22A0 VA: 0x20E22A0
	public static Decimal ToDecimal(Decimal value) { }

	// RVA: 0x20E22A4 Offset: 0x20E22A4 VA: 0x20E22A4
	public static Decimal ToDecimal(bool value) { }

	// RVA: 0x20E2310 Offset: 0x20E2310 VA: 0x20E2310
	public static DateTime ToDateTime(object value, IFormatProvider provider) { }

	// RVA: 0x20E244C Offset: 0x20E244C VA: 0x20E244C
	public static DateTime ToDateTime(string value, IFormatProvider provider) { }

	// RVA: 0x20E24EC Offset: 0x20E24EC VA: 0x20E24EC
	public static string ToString(object value, IFormatProvider provider) { }

	// RVA: 0x20E268C Offset: 0x20E268C VA: 0x20E268C
	public static string ToString(char value, IFormatProvider provider) { }

	// RVA: 0x20E26B4 Offset: 0x20E26B4 VA: 0x20E26B4
	public static string ToString(int value) { }

	// RVA: 0x20E272C Offset: 0x20E272C VA: 0x20E272C
	public static string ToString(int value, IFormatProvider provider) { }

	// RVA: 0x20E2754 Offset: 0x20E2754 VA: 0x20E2754
	public static byte ToByte(string value, int fromBase) { }

	[CLSCompliantAttribute] // RVA: 0xD97A88 Offset: 0xD97A88 VA: 0xD97A88
	// RVA: 0x20E2870 Offset: 0x20E2870 VA: 0x20E2870
	public static sbyte ToSByte(string value, int fromBase) { }

	// RVA: 0x20E29A8 Offset: 0x20E29A8 VA: 0x20E29A8
	public static short ToInt16(string value, int fromBase) { }

	[CLSCompliantAttribute] // RVA: 0xD97A9C Offset: 0xD97A9C VA: 0xD97A9C
	// RVA: 0x20E2AE0 Offset: 0x20E2AE0 VA: 0x20E2AE0
	public static ushort ToUInt16(string value, int fromBase) { }

	// RVA: 0x20E2BFC Offset: 0x20E2BFC VA: 0x20E2BFC
	public static int ToInt32(string value, int fromBase) { }

	[CLSCompliantAttribute] // RVA: 0xD97AB0 Offset: 0xD97AB0 VA: 0xD97AB0
	// RVA: 0x20E2CCC Offset: 0x20E2CCC VA: 0x20E2CCC
	public static uint ToUInt32(string value, int fromBase) { }

	// RVA: 0x20E2D9C Offset: 0x20E2D9C VA: 0x20E2D9C
	public static long ToInt64(string value, int fromBase) { }

	[CLSCompliantAttribute] // RVA: 0xD97AC4 Offset: 0xD97AC4 VA: 0xD97AC4
	// RVA: 0x20E2E6C Offset: 0x20E2E6C VA: 0x20E2E6C
	public static ulong ToUInt64(string value, int fromBase) { }

	// RVA: 0x20E2F3C Offset: 0x20E2F3C VA: 0x20E2F3C
	public static string ToString(byte value, int toBase) { }

	// RVA: 0x20E3014 Offset: 0x20E3014 VA: 0x20E3014
	public static string ToString(int value, int toBase) { }

	// RVA: 0x20E30EC Offset: 0x20E30EC VA: 0x20E30EC
	public static string ToString(long value, int toBase) { }

	// RVA: 0x20E31C4 Offset: 0x20E31C4 VA: 0x20E31C4
	public static string ToBase64String(byte[] inArray) { }

	// RVA: 0x20E352C Offset: 0x20E352C VA: 0x20E352C
	public static string ToBase64String(byte[] inArray, int offset, int length) { }

	[ComVisibleAttribute] // RVA: 0xD97AD8 Offset: 0xD97AD8 VA: 0xD97AD8
	// RVA: 0x20E3274 Offset: 0x20E3274 VA: 0x20E3274
	public static string ToBase64String(byte[] inArray, int offset, int length, Base64FormattingOptions options) { }

	// RVA: 0x20E38EC Offset: 0x20E38EC VA: 0x20E38EC
	public static int ToBase64CharArray(byte[] inArray, int offsetIn, int length, char[] outArray, int offsetOut) { }

	[ComVisibleAttribute] // RVA: 0xD97AEC Offset: 0xD97AEC VA: 0xD97AEC
	// RVA: 0x20E3984 Offset: 0x20E3984 VA: 0x20E3984
	public static int ToBase64CharArray(byte[] inArray, int offsetIn, int length, char[] outArray, int offsetOut, Base64FormattingOptions options) { }

	// RVA: 0x20E369C Offset: 0x20E369C VA: 0x20E369C
	private static int ConvertToBase64Array(char* outChars, byte* inData, int offset, int length, bool insertLineBreaks) { }

	// RVA: 0x20E35AC Offset: 0x20E35AC VA: 0x20E35AC
	private static int ToBase64_CalculateAndValidateOutputLength(int inputLength, bool insertLineBreaks) { }

	// RVA: 0x20E3CC0 Offset: 0x20E3CC0 VA: 0x20E3CC0
	public static byte[] FromBase64String(string s) { }

	// RVA: 0x20E3EB4 Offset: 0x20E3EB4 VA: 0x20E3EB4
	public static byte[] FromBase64CharArray(char[] inArray, int offset, int length) { }

	// RVA: 0x20E3D7C Offset: 0x20E3D7C VA: 0x20E3D7C
	private static byte[] FromBase64CharPtr(char* inputPtr, int inputLength) { }

	// RVA: 0x20E4134 Offset: 0x20E4134 VA: 0x20E4134
	private static int FromBase64_Decode(char* startInputPtr, int inputLength, byte* startDestPtr, int destLength) { }

	// RVA: 0x20E4030 Offset: 0x20E4030 VA: 0x20E4030
	private static int FromBase64_ComputeResultLength(char* inputPtr, int inputLength) { }

	// RVA: 0x20E4398 Offset: 0x20E4398 VA: 0x20E4398
	private static void .cctor() { }
}

// Namespace: System
[Serializable]
