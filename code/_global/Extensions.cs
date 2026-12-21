// namespace: (global)
// kind: class
// source: dump.cs lines 545239-545415

public static class Extensions // TypeDefIndex: 10781
{
	// Fields
	private static GregorianCalendar _gc; // 0x0
	private static Random rng; // 0x8

	// Methods

	[ExtensionAttribute] // RVA: 0xE61A94 Offset: 0xE61A94 VA: 0xE61A94
	// RVA: 0x16CC26C Offset: 0x16CC26C VA: 0x16CC26C
	public static byte GetWeekOfMonth(DateTime time) { }

	[ExtensionAttribute] // RVA: 0xE61AA4 Offset: 0xE61AA4 VA: 0xE61AA4
	// RVA: 0x16CC330 Offset: 0x16CC330 VA: 0x16CC330
	private static byte GetWeekOfYear(DateTime time) { }

	[ExtensionAttribute] // RVA: 0xE61AB4 Offset: 0xE61AB4 VA: 0xE61AB4
	// RVA: 0x16CC3C0 Offset: 0x16CC3C0 VA: 0x16CC3C0
	public static int GetEpochSeconds(DateTime date) { }

	[ExtensionAttribute] // RVA: 0xE61AC4 Offset: 0xE61AC4 VA: 0xE61AC4
	// RVA: 0x16CC468 Offset: 0x16CC468 VA: 0x16CC468
	public static long GetEpochSecondsLong(DateTime date) { }

	[ExtensionAttribute] // RVA: 0xE61AD4 Offset: 0xE61AD4 VA: 0xE61AD4
	// RVA: 0x16CC510 Offset: 0x16CC510 VA: 0x16CC510
	public static DateTime FromEpochSeconds(DateTime date, long EpochSeconds) { }

	[ExtensionAttribute] // RVA: 0xE61AE4 Offset: 0xE61AE4 VA: 0xE61AE4
	// RVA: 0x16CC570 Offset: 0x16CC570 VA: 0x16CC570
	public static DateTime Round(DateTime date, TimeSpan span) { }

	[ExtensionAttribute] // RVA: 0xE61AF4 Offset: 0xE61AF4 VA: 0xE61AF4
	// RVA: 0x16CC5CC Offset: 0x16CC5CC VA: 0x16CC5CC
	public static DateTime Floor(DateTime date, TimeSpan span) { }

	[ExtensionAttribute] // RVA: 0xE61B04 Offset: 0xE61B04 VA: 0xE61B04
	// RVA: 0x16CC618 Offset: 0x16CC618 VA: 0x16CC618
	public static DateTime Ceil(DateTime date, TimeSpan span) { }

	[ExtensionAttribute] // RVA: 0xE61B14 Offset: 0xE61B14 VA: 0xE61B14
	// RVA: -1 Offset: -1
	public static T SelectRandomElement<T>(List<T> list) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x194550C Offset: 0x194550C VA: 0x194550C
	|-Extensions.SelectRandomElement<int>
	|
	|-RVA: 0x19455D0 Offset: 0x19455D0 VA: 0x19455D0
	|-Extensions.SelectRandomElement<object>
	*/

	[ExtensionAttribute] // RVA: 0xE61B24 Offset: 0xE61B24 VA: 0xE61B24
	// RVA: -1 Offset: -1
	public static void Shuffle<T>(IList<T> list) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x188BFE8 Offset: 0x188BFE8 VA: 0x188BFE8
	|-Extensions.Shuffle<byte>
	|
	|-RVA: 0x188C064 Offset: 0x188C064 VA: 0x188C064
	|-Extensions.Shuffle<short>
	|
	|-RVA: 0x188C0E0 Offset: 0x188C0E0 VA: 0x188C0E0
	|-Extensions.Shuffle<int>
	|
	|-RVA: 0x188C15C Offset: 0x188C15C VA: 0x188C15C
	|-Extensions.Shuffle<object>
	*/

	[ExtensionAttribute] // RVA: 0xE61B34 Offset: 0xE61B34 VA: 0xE61B34
	// RVA: -1 Offset: -1
	public static void SeededShuffle<T>(IList<T> list) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x188B218 Offset: 0x188B218 VA: 0x188B218
	|-Extensions.SeededShuffle<byte>
	|
	|-RVA: 0x188B58C Offset: 0x188B58C VA: 0x188B58C
	|-Extensions.SeededShuffle<short>
	|
	|-RVA: 0x188B900 Offset: 0x188B900 VA: 0x188B900
	|-Extensions.SeededShuffle<int>
	|
	|-RVA: 0x188BC74 Offset: 0x188BC74 VA: 0x188BC74
	|-Extensions.SeededShuffle<object>
	*/

	[ExtensionAttribute] // RVA: 0xE61B44 Offset: 0xE61B44 VA: 0xE61B44
	// RVA: -1 Offset: -1
	public static IEnumerable<T> Slice<T>(IEnumerable<T> collection, int start, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x18DEF34 Offset: 0x18DEF34 VA: 0x18DEF34
	|-Extensions.Slice<int>
	|
	|-RVA: 0x18DEF74 Offset: 0x18DEF74 VA: 0x18DEF74
	|-Extensions.Slice<object>
	*/

	[ExtensionAttribute] // RVA: 0xE61B54 Offset: 0xE61B54 VA: 0xE61B54
	// RVA: -1 Offset: -1
	public static List<T> Splice<T>(List<T> source, int index, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C911F4 Offset: 0x1C911F4 VA: 0x1C911F4
	|-Extensions.Splice<Message>
	|-Extensions.Splice<object>
	|-Extensions.Splice<string>
	|-Extensions.Splice<TransferBid>
	|
	|-RVA: 0x1C9111C Offset: 0x1C9111C VA: 0x1C9111C
	|-Extensions.Splice<short>
	|
	|-RVA: 0x1C91188 Offset: 0x1C91188 VA: 0x1C91188
	|-Extensions.Splice<int>
	*/

	[IteratorStateMachineAttribute] // RVA: 0xE61B64 Offset: 0xE61B64 VA: 0xE61B64
	[ExtensionAttribute] // RVA: 0xE61B64 Offset: 0xE61B64 VA: 0xE61B64
	// RVA: -1 Offset: -1
	public static IEnumerable<T> SliceRow<T>(T[,] array, int row) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x18DEFB4 Offset: 0x18DEFB4 VA: 0x18DEFB4
	|-Extensions.SliceRow<object>
	*/

	[ExtensionAttribute] // RVA: 0xE61BD8 Offset: 0xE61BD8 VA: 0xE61BD8
	// RVA: -1 Offset: -1
	public static T Pop<T>(List<T> list) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1945260 Offset: 0x1945260 VA: 0x1945260
	|-Extensions.Pop<CupTeamsInfo>
	|
	|-RVA: 0x1945344 Offset: 0x1945344 VA: 0x1945344
	|-Extensions.Pop<short>
	|
	|-RVA: 0x1945428 Offset: 0x1945428 VA: 0x1945428
	|-Extensions.Pop<object>
	*/

	[ExtensionAttribute] // RVA: 0xE61BE8 Offset: 0xE61BE8 VA: 0xE61BE8
	// RVA: -1 Offset: -1
	public static T Clamp<T>(T value, T min, T max) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1944F4C Offset: 0x1944F4C VA: 0x1944F4C
	|-Extensions.Clamp<int>
	|
	|-RVA: 0x1945028 Offset: 0x1945028 VA: 0x1945028
	|-Extensions.Clamp<object>
	*/

	[ExtensionAttribute] // RVA: 0xE61BF8 Offset: 0xE61BF8 VA: 0xE61BF8
	// RVA: 0x16CC66C Offset: 0x16CC66C VA: 0x16CC66C
	public static string FirstLetterToUpperCaseOrConvertNullToEmptyString(string s) { }

	[ExtensionAttribute] // RVA: 0xE61C08 Offset: 0xE61C08 VA: 0xE61C08
	// RVA: 0x16CC754 Offset: 0x16CC754 VA: 0x16CC754
	public static char CheckForEmoji(char c) { }

	[ExtensionAttribute] // RVA: 0xE61C18 Offset: 0xE61C18 VA: 0xE61C18
	// RVA: 0x16CC7F8 Offset: 0x16CC7F8 VA: 0x16CC7F8
	public static void ScrollToTop(ScrollRect scrollRect) { }

	[ExtensionAttribute] // RVA: 0xE61C28 Offset: 0xE61C28 VA: 0xE61C28
	// RVA: 0x16CC844 Offset: 0x16CC844 VA: 0x16CC844
	public static void ScrollToBottom(ScrollRect scrollRect) { }

	// RVA: 0x16CC890 Offset: 0x16CC890 VA: 0x16CC890
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3C798 Offset: 0xE3C798 VA: 0xE3C798
