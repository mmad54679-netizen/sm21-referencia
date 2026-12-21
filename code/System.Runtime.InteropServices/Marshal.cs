// namespace: System.Runtime.InteropServices
// kind: class
// source: dump.cs lines 97481-97669

public static class Marshal // TypeDefIndex: 1393
{
	// Fields
	public static readonly int SystemMaxDBCSCharSize; // 0x0
	public static readonly int SystemDefaultCharSize; // 0x4

	// Methods

	// RVA: 0x19F5214 Offset: 0x19F5214 VA: 0x19F5214
	public static IntPtr AllocCoTaskMem(int cb) { }

	[ReliabilityContractAttribute] // RVA: 0xD9AD10 Offset: 0xD9AD10 VA: 0xD9AD10
	// RVA: 0x19F5218 Offset: 0x19F5218 VA: 0x19F5218
	public static IntPtr AllocHGlobal(IntPtr cb) { }

	[ReliabilityContractAttribute] // RVA: 0xD9AD28 Offset: 0xD9AD28 VA: 0xD9AD28
	// RVA: 0x19F521C Offset: 0x19F521C VA: 0x19F521C
	public static IntPtr AllocHGlobal(int cb) { }

	// RVA: 0x19F5294 Offset: 0x19F5294 VA: 0x19F5294
	internal static void copy_to_unmanaged(Array source, int startIndex, IntPtr destination, int length) { }

	// RVA: 0x19F5298 Offset: 0x19F5298 VA: 0x19F5298
	internal static void copy_from_unmanaged(IntPtr source, int startIndex, Array destination, int length) { }

	// RVA: 0x19F529C Offset: 0x19F529C VA: 0x19F529C
	public static void Copy(byte[] source, int startIndex, IntPtr destination, int length) { }

	// RVA: 0x19F5328 Offset: 0x19F5328 VA: 0x19F5328
	public static void Copy(IntPtr source, byte[] destination, int startIndex, int length) { }

	// RVA: 0x19F53B4 Offset: 0x19F53B4 VA: 0x19F53B4
	public static void Copy(IntPtr source, char[] destination, int startIndex, int length) { }

	// RVA: 0x19F5440 Offset: 0x19F5440 VA: 0x19F5440
	public static void FreeBSTR(IntPtr ptr) { }

	[ReliabilityContractAttribute] // RVA: 0xD9AD40 Offset: 0xD9AD40 VA: 0xD9AD40
	// RVA: 0x19F5444 Offset: 0x19F5444 VA: 0x19F5444
	public static void FreeHGlobal(IntPtr hglobal) { }

	// RVA: 0x19F5448 Offset: 0x19F5448 VA: 0x19F5448
	private static void ClearUnicode(IntPtr ptr) { }

	// RVA: 0x19F5594 Offset: 0x19F5594 VA: 0x19F5594
	public static void ZeroFreeGlobalAllocUnicode(IntPtr s) { }

	// RVA: 0x19F5600 Offset: 0x19F5600 VA: 0x19F5600
	public static int GetHRForException(Exception e) { }

	// RVA: 0x19F560C Offset: 0x19F560C VA: 0x19F560C
	public static bool IsComObject(object o) { }

	[ReliabilityContractAttribute] // RVA: 0xD9AD58 Offset: 0xD9AD58 VA: 0xD9AD58
	// RVA: 0x19F5610 Offset: 0x19F5610 VA: 0x19F5610
	public static int GetLastWin32Error() { }

	// RVA: 0x19F5614 Offset: 0x19F5614 VA: 0x19F5614
	public static string PtrToStringAnsi(IntPtr ptr) { }

	// RVA: 0x19F5618 Offset: 0x19F5618 VA: 0x19F5618
	public static string PtrToStringUni(IntPtr ptr) { }

	[ComVisibleAttribute] // RVA: 0xD9AD70 Offset: 0xD9AD70 VA: 0xD9AD70
	// RVA: 0x19F561C Offset: 0x19F561C VA: 0x19F561C
	public static void PtrToStructure(IntPtr ptr, object structure) { }

	[ComVisibleAttribute] // RVA: 0xD9AD84 Offset: 0xD9AD84 VA: 0xD9AD84
	// RVA: 0x19F5620 Offset: 0x19F5620 VA: 0x19F5620
	public static object PtrToStructure(IntPtr ptr, Type structureType) { }

	// RVA: -1 Offset: -1
	public static void PtrToStructure<T>(IntPtr ptr, T structure) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C5DA50 Offset: 0x1C5DA50 VA: 0x1C5DA50
	|-Marshal.PtrToStructure<object>
	*/

	// RVA: -1 Offset: -1
	public static T PtrToStructure<T>(IntPtr ptr) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1723174 Offset: 0x1723174 VA: 0x1723174
	|-Marshal.PtrToStructure<UnityTls.unitytls_interface_struct>
	|-Marshal.PtrToStructure<object>
	|
	|-RVA: 0x1723064 Offset: 0x1723064 VA: 0x1723064
	|-Marshal.PtrToStructure<Win32_FIXED_INFO>
	*/

	// RVA: 0x19F554C Offset: 0x19F554C VA: 0x19F554C
	public static short ReadInt16(IntPtr ptr, int ofs) { }

	[ReliabilityContractAttribute] // RVA: 0xD9AD98 Offset: 0xD9AD98 VA: 0xD9AD98
	// RVA: 0x19F5624 Offset: 0x19F5624 VA: 0x19F5624
	public static int ReadInt32(IntPtr ptr) { }

	[ReliabilityContractAttribute] // RVA: 0xD9ADB0 Offset: 0xD9ADB0 VA: 0xD9ADB0
	// RVA: 0x19F566C Offset: 0x19F566C VA: 0x19F566C
	public static long ReadInt64(IntPtr ptr) { }

	[ReliabilityContractAttribute] // RVA: 0xD9ADC8 Offset: 0xD9ADC8 VA: 0xD9ADC8
	// RVA: 0x19F56CC Offset: 0x19F56CC VA: 0x19F56CC
	public static IntPtr ReadIntPtr(IntPtr ptr) { }

	[ReliabilityContractAttribute] // RVA: 0xD9ADE0 Offset: 0xD9ADE0 VA: 0xD9ADE0
	// RVA: 0x19F5778 Offset: 0x19F5778 VA: 0x19F5778
	private static int ReleaseInternal(IntPtr pUnk) { }

	[ReliabilityContractAttribute] // RVA: 0xD9ADF8 Offset: 0xD9ADF8 VA: 0xD9ADF8
	// RVA: 0x19F577C Offset: 0x19F577C VA: 0x19F577C
	public static int Release(IntPtr pUnk) { }

	// RVA: 0x19F583C Offset: 0x19F583C VA: 0x19F583C
	public static int SizeOf(Type t) { }

	// RVA: -1 Offset: -1
	public static int SizeOf<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB5388 Offset: 0x1FB5388 VA: 0x1FB5388
	|-Marshal.SizeOf<int>
	|
	|-RVA: 0x1FB542C Offset: 0x1FB542C VA: 0x1FB542C
	|-Marshal.SizeOf<object>
	|
	|-RVA: 0x1FB54D0 Offset: 0x1FB54D0 VA: 0x1FB54D0
	|-Marshal.SizeOf<ShaderInput.LightData>
	|
	|-RVA: 0x1FB5574 Offset: 0x1FB5574 VA: 0x1FB5574
	|-Marshal.SizeOf<ShaderInput.ShadowData>
	*/

	// RVA: 0x19F5840 Offset: 0x19F5840 VA: 0x19F5840
	public static IntPtr SecureStringToCoTaskMemUnicode(SecureString s) { }

	// RVA: 0x19F5AB4 Offset: 0x19F5AB4 VA: 0x19F5AB4
	public static IntPtr SecureStringToGlobalAllocUnicode(SecureString s) { }

	[ComVisibleAttribute] // RVA: 0xD9AE10 Offset: 0xD9AE10 VA: 0xD9AE10
	[ReliabilityContractAttribute] // RVA: 0xD9AE10 Offset: 0xD9AE10 VA: 0xD9AE10
	// RVA: 0x19F5B58 Offset: 0x19F5B58 VA: 0x19F5B58
	public static void StructureToPtr(object structure, IntPtr ptr, bool fDeleteOld) { }

	// RVA: -1 Offset: -1
	public static void StructureToPtr<T>(T structure, IntPtr ptr, bool fDeleteOld) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C5DAC8 Offset: 0x1C5DAC8 VA: 0x1C5DAC8
	|-Marshal.StructureToPtr<object>
	*/

	// RVA: 0x19F5B60 Offset: 0x19F5B60 VA: 0x19F5B60
	public static IntPtr UnsafeAddrOfPinnedArrayElement(Array arr, int index) { }

	// RVA: -1 Offset: -1
	public static IntPtr UnsafeAddrOfPinnedArrayElement<T>(T[] arr, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB8390 Offset: 0x1FB8390 VA: 0x1FB8390
	|-Marshal.UnsafeAddrOfPinnedArrayElement<byte>
	|
	|-RVA: 0x1FB8408 Offset: 0x1FB8408 VA: 0x1FB8408
	|-Marshal.UnsafeAddrOfPinnedArrayElement<object>
	*/

	// RVA: 0x19F54F8 Offset: 0x19F54F8 VA: 0x19F54F8
	public static void WriteInt16(IntPtr ptr, int ofs, short val) { }

	// RVA: 0x19F5B64 Offset: 0x19F5B64 VA: 0x19F5B64
	private static IntPtr GetFunctionPointerForDelegateInternal(Delegate d) { }

	// RVA: -1 Offset: -1
	public static IntPtr GetFunctionPointerForDelegate<TDelegate>(TDelegate d) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB82C4 Offset: 0x1FB82C4 VA: 0x1FB82C4
	|-Marshal.GetFunctionPointerForDelegate<object>
	|-Marshal.GetFunctionPointerForDelegate<OSSpecificSynchronizationContext.InvocationEntryDelegate>
	*/

	// RVA: 0x19F5B68 Offset: 0x19F5B68 VA: 0x19F5B68
	private static void .cctor() { }
}

// Namespace: System.Runtime.InteropServices
[AttributeUsageAttribute] // RVA: 0xD92F1C Offset: 0xD92F1C VA: 0xD92F1C
[ComVisibleAttribute] // RVA: 0xD92F1C Offset: 0xD92F1C VA: 0xD92F1C
