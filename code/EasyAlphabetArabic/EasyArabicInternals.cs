// namespace: EasyAlphabetArabic
// kind: class
// source: dump.cs lines 361478-361517

public static class EasyArabicInternals // TypeDefIndex: 6302
{
	// Fields
	private static uint[,] arabicCharsArray; // 0x0
	private static uint[] canConnect_IsolatedArray; // 0x8
	private static uint[] isolated_IsolatedArray; // 0x10
	private static uint[] isolatedCharsArray; // 0x18
	private static uint[,] latinNumsArray; // 0x20
	private static EasyArabicInternals.STATE CurrentState; // 0x28
	private static EasyArabicInternals.STATE NextCharacterState; // 0x2C
	private static EasyArabicInternals.CASE CharacterCase; // 0x30
	private static EasyArabicInternals._NumCase NumCase; // 0x34
	private static char[] tashkeelChars; // 0x38
	private static char[] EnglishNums; // 0x40

	// Methods

	// RVA: 0x2BCCAB4 Offset: 0x2BCCAB4 VA: 0x2BCCAB4
	public static string Correct(char[] inputArray, int numFormat = 0) { }

	// RVA: 0x2BCD624 Offset: 0x2BCD624 VA: 0x2BCD624
	private static char MapChar(char unicodeCharacter, EasyArabicInternals.CASE currCharCase) { }

	// RVA: 0x2BCD2C4 Offset: 0x2BCD2C4 VA: 0x2BCD2C4
	private static char MapNum(char latinNum, EasyArabicInternals._NumCase numCase) { }

	// RVA: 0x2BCD4A8 Offset: 0x2BCD4A8 VA: 0x2BCD4A8
	private static bool If_Isolated(char isolatedChar) { }

	// RVA: 0x2BCD260 Offset: 0x2BCD260 VA: 0x2BCD260
	private static bool _Contains(char[] arr, char character) { }

	// RVA: 0x2BCD5C0 Offset: 0x2BCD5C0 VA: 0x2BCD5C0
	private static bool _Contains(uint[] arr, uint character) { }

	// RVA: 0x2BCD7F4 Offset: 0x2BCD7F4 VA: 0x2BCD7F4
	private static void .cctor() { }
}

// Namespace: 
