// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 563395-563474

internal static class PInvokeUtilities // TypeDefIndex: 11257
{
	// Fields
	private static readonly DateTime UnixEpoch; // 0x0

	// Methods

	// RVA: 0x1CD98FC Offset: 0x1CD98FC VA: 0x1CD98FC
	internal static HandleRef CheckNonNull(HandleRef reference) { }

	// RVA: 0x1CD99B0 Offset: 0x1CD99B0 VA: 0x1CD99B0
	internal static bool IsNull(HandleRef reference) { }

	// RVA: 0x1CD9A14 Offset: 0x1CD9A14 VA: 0x1CD9A14
	internal static bool IsNull(IntPtr pointer) { }

	// RVA: 0x1CD9A88 Offset: 0x1CD9A88 VA: 0x1CD9A88
	internal static DateTime FromMillisSinceUnixEpoch(long millisSinceEpoch) { }

	// RVA: 0x1CD9B40 Offset: 0x1CD9B40 VA: 0x1CD9B40
	internal static string OutParamsToString(PInvokeUtilities.OutStringMethod outStringMethod) { }

	// RVA: -1 Offset: -1
	internal static T[] OutParamsToArray<T>(PInvokeUtilities.OutMethod<T> outMethod) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F53508 Offset: 0x1F53508 VA: 0x1F53508
	|-PInvokeUtilities.OutParamsToArray<byte>
	|
	|-RVA: 0x1F53668 Offset: 0x1F53668 VA: 0x1F53668
	|-PInvokeUtilities.OutParamsToArray<IntPtr>
	|
	|-RVA: 0x1F537C8 Offset: 0x1F537C8 VA: 0x1F537C8
	|-PInvokeUtilities.OutParamsToArray<object>
	*/

	[IteratorStateMachineAttribute] // RVA: 0xE63CFC Offset: 0xE63CFC VA: 0xE63CFC
	// RVA: -1 Offset: -1
	internal static IEnumerable<T> ToEnumerable<T>(UIntPtr size, Func<UIntPtr, T> getElement) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x18DF02C Offset: 0x18DF02C VA: 0x18DF02C
	|-PInvokeUtilities.ToEnumerable<MultiplayerInvitation>
	|-PInvokeUtilities.ToEnumerable<MultiplayerParticipant>
	|-PInvokeUtilities.ToEnumerable<NativeSnapshotMetadata>
	|-PInvokeUtilities.ToEnumerable<NativeTurnBasedMatch>
	|-PInvokeUtilities.ToEnumerable<object>
	*/

	// RVA: -1 Offset: -1
	internal static IEnumerator<T> ToEnumerator<T>(UIntPtr size, Func<UIntPtr, T> getElement) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x132A32C Offset: 0x132A32C VA: 0x132A32C
	|-PInvokeUtilities.ToEnumerator<NativeAchievement>
	|-PInvokeUtilities.ToEnumerator<NativePlayer>
	|-PInvokeUtilities.ToEnumerator<NativeScoreEntry>
	|-PInvokeUtilities.ToEnumerator<object>
	|-PInvokeUtilities.ToEnumerator<string>
	*/

	// RVA: -1 Offset: -1
	internal static UIntPtr ArrayToSizeT<T>(T[] array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19246C0 Offset: 0x19246C0 VA: 0x19246C0
	|-PInvokeUtilities.ArrayToSizeT<byte>
	|
	|-RVA: 0x192474C Offset: 0x192474C VA: 0x192474C
	|-PInvokeUtilities.ArrayToSizeT<object>
	*/

	// RVA: 0x1CD9FC4 Offset: 0x1CD9FC4 VA: 0x1CD9FC4
	internal static long ToMilliseconds(TimeSpan span) { }

	// RVA: 0x1CDA080 Offset: 0x1CDA080 VA: 0x1CDA080
	private static void .cctor() { }
}

// Namespace: 
