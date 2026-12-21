// namespace: System
// kind: class
// source: dump.cs lines 57562-57598

internal static class ParameterizedStrings // TypeDefIndex: 394
{
	// Fields
	[ThreadStaticAttribute] // RVA: 0xD95E7C Offset: 0xD95E7C VA: 0xD95E7C
	private static ParameterizedStrings.LowLevelStack _cachedStack; // 0x80000000

	// Methods

	// RVA: 0x1FE4B7C Offset: 0x1FE4B7C VA: 0x1FE4B7C
	public static string Evaluate(string format, ParameterizedStrings.FormatParam[] args) { }

	// RVA: 0x1FE4D40 Offset: 0x1FE4D40 VA: 0x1FE4D40
	private static string EvaluateInternal(string format, ref int pos, ParameterizedStrings.FormatParam[] args, ParameterizedStrings.LowLevelStack stack, ref ParameterizedStrings.FormatParam[] dynamicVars, ref ParameterizedStrings.FormatParam[] staticVars) { }

	// RVA: 0x1FE5B80 Offset: 0x1FE5B80 VA: 0x1FE5B80
	private static bool AsBool(int i) { }

	// RVA: 0x1FE5B78 Offset: 0x1FE5B78 VA: 0x1FE5B78
	private static int AsInt(bool b) { }

	// RVA: 0x1FE5B8C Offset: 0x1FE5B8C VA: 0x1FE5B8C
	private static string StringFromAsciiBytes(byte[] buffer, int offset, int length) { }

	// RVA: 0x1FE5C88 Offset: 0x1FE5C88 VA: 0x1FE5C88
	private static extern int snprintf(byte* str, IntPtr size, string format, string arg1) { }

	// RVA: 0x1FE5D60 Offset: 0x1FE5D60 VA: 0x1FE5D60
	private static extern int snprintf(byte* str, IntPtr size, string format, int arg1) { }

	// RVA: 0x1FE5768 Offset: 0x1FE5768 VA: 0x1FE5768
	private static string FormatPrintF(string format, object arg) { }

	// RVA: 0x1FE5A6C Offset: 0x1FE5A6C VA: 0x1FE5A6C
	private static ParameterizedStrings.FormatParam[] GetDynamicOrStaticVariables(char c, ref ParameterizedStrings.FormatParam[] dynamicVars, ref ParameterizedStrings.FormatParam[] staticVars, out int index) { }
}

// Namespace: 
