// namespace: UnityEngine
// kind: class
// source: dump.cs lines 293773-294069

internal class AndroidJNISafe // TypeDefIndex: 4627
{
	// Methods

	// RVA: 0x2B1A04C Offset: 0x2B1A04C VA: 0x2B1A04C
	public static void CheckException() { }

	// RVA: 0x2B1A448 Offset: 0x2B1A448 VA: 0x2B1A448
	public static void DeleteGlobalRef(IntPtr globalref) { }

	// RVA: 0x2B1A4CC Offset: 0x2B1A4CC VA: 0x2B1A4CC
	public static void DeleteWeakGlobalRef(IntPtr globalref) { }

	// RVA: 0x2B1A3C4 Offset: 0x2B1A3C4 VA: 0x2B1A3C4
	public static void DeleteLocalRef(IntPtr localref) { }

	// RVA: 0x2B1A550 Offset: 0x2B1A550 VA: 0x2B1A550
	public static IntPtr NewString(string chars) { }

	// RVA: 0x2B1A5CC Offset: 0x2B1A5CC VA: 0x2B1A5CC
	public static string GetStringChars(IntPtr str) { }

	// RVA: 0x2B1A648 Offset: 0x2B1A648 VA: 0x2B1A648
	public static IntPtr GetObjectClass(IntPtr ptr) { }

	// RVA: 0x2B1A6C4 Offset: 0x2B1A6C4 VA: 0x2B1A6C4
	public static IntPtr GetStaticMethodID(IntPtr clazz, string name, string sig) { }

	// RVA: 0x2B1A758 Offset: 0x2B1A758 VA: 0x2B1A758
	public static IntPtr GetMethodID(IntPtr obj, string name, string sig) { }

	// RVA: 0x2B1A7EC Offset: 0x2B1A7EC VA: 0x2B1A7EC
	public static IntPtr GetFieldID(IntPtr clazz, string name, string sig) { }

	// RVA: 0x2B1A880 Offset: 0x2B1A880 VA: 0x2B1A880
	public static IntPtr GetStaticFieldID(IntPtr clazz, string name, string sig) { }

	// RVA: 0x2B1A914 Offset: 0x2B1A914 VA: 0x2B1A914
	public static IntPtr FromReflectedMethod(IntPtr refMethod) { }

	// RVA: 0x2B1A990 Offset: 0x2B1A990 VA: 0x2B1A990
	public static IntPtr FindClass(string name) { }

	// RVA: 0x2B1AA0C Offset: 0x2B1AA0C VA: 0x2B1AA0C
	public static IntPtr NewObject(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	// RVA: 0x2B1AAA0 Offset: 0x2B1AAA0 VA: 0x2B1AAA0
	public static void SetStaticObjectField(IntPtr clazz, IntPtr fieldID, IntPtr val) { }

	// RVA: 0x2B1AB38 Offset: 0x2B1AB38 VA: 0x2B1AB38
	public static void SetStaticStringField(IntPtr clazz, IntPtr fieldID, string val) { }

	// RVA: 0x2B1ABD0 Offset: 0x2B1ABD0 VA: 0x2B1ABD0
	public static void SetStaticCharField(IntPtr clazz, IntPtr fieldID, char val) { }

	// RVA: 0x2B1AC68 Offset: 0x2B1AC68 VA: 0x2B1AC68
	public static void SetStaticDoubleField(IntPtr clazz, IntPtr fieldID, double val) { }

	// RVA: 0x2B1AD0C Offset: 0x2B1AD0C VA: 0x2B1AD0C
	public static void SetStaticFloatField(IntPtr clazz, IntPtr fieldID, float val) { }

	// RVA: 0x2B1ADB0 Offset: 0x2B1ADB0 VA: 0x2B1ADB0
	public static void SetStaticLongField(IntPtr clazz, IntPtr fieldID, long val) { }

	// RVA: 0x2B1AE48 Offset: 0x2B1AE48 VA: 0x2B1AE48
	public static void SetStaticShortField(IntPtr clazz, IntPtr fieldID, short val) { }

	// RVA: 0x2B1AEE0 Offset: 0x2B1AEE0 VA: 0x2B1AEE0
	public static void SetStaticSByteField(IntPtr clazz, IntPtr fieldID, sbyte val) { }

	// RVA: 0x2B1AF78 Offset: 0x2B1AF78 VA: 0x2B1AF78
	public static void SetStaticBooleanField(IntPtr clazz, IntPtr fieldID, bool val) { }

	// RVA: 0x2B1B010 Offset: 0x2B1B010 VA: 0x2B1B010
	public static void SetStaticIntField(IntPtr clazz, IntPtr fieldID, int val) { }

	// RVA: 0x2B1B0A8 Offset: 0x2B1B0A8 VA: 0x2B1B0A8
	public static IntPtr GetStaticObjectField(IntPtr clazz, IntPtr fieldID) { }

	// RVA: 0x2B1B134 Offset: 0x2B1B134 VA: 0x2B1B134
	public static string GetStaticStringField(IntPtr clazz, IntPtr fieldID) { }

	// RVA: 0x2B1B1C0 Offset: 0x2B1B1C0 VA: 0x2B1B1C0
	public static char GetStaticCharField(IntPtr clazz, IntPtr fieldID) { }

	// RVA: 0x2B1B24C Offset: 0x2B1B24C VA: 0x2B1B24C
	public static double GetStaticDoubleField(IntPtr clazz, IntPtr fieldID) { }

	// RVA: 0x2B1B2E4 Offset: 0x2B1B2E4 VA: 0x2B1B2E4
	public static float GetStaticFloatField(IntPtr clazz, IntPtr fieldID) { }

	// RVA: 0x2B1B37C Offset: 0x2B1B37C VA: 0x2B1B37C
	public static long GetStaticLongField(IntPtr clazz, IntPtr fieldID) { }

	// RVA: 0x2B1B408 Offset: 0x2B1B408 VA: 0x2B1B408
	public static short GetStaticShortField(IntPtr clazz, IntPtr fieldID) { }

	// RVA: 0x2B1B494 Offset: 0x2B1B494 VA: 0x2B1B494
	public static sbyte GetStaticSByteField(IntPtr clazz, IntPtr fieldID) { }

	// RVA: 0x2B1B520 Offset: 0x2B1B520 VA: 0x2B1B520
	public static bool GetStaticBooleanField(IntPtr clazz, IntPtr fieldID) { }

	// RVA: 0x2B1B5AC Offset: 0x2B1B5AC VA: 0x2B1B5AC
	public static int GetStaticIntField(IntPtr clazz, IntPtr fieldID) { }

	// RVA: 0x2B1B638 Offset: 0x2B1B638 VA: 0x2B1B638
	public static void CallStaticVoidMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	// RVA: 0x2B1B6D0 Offset: 0x2B1B6D0 VA: 0x2B1B6D0
	public static IntPtr CallStaticObjectMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	// RVA: 0x2B1B764 Offset: 0x2B1B764 VA: 0x2B1B764
	public static string CallStaticStringMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	// RVA: 0x2B1B7F8 Offset: 0x2B1B7F8 VA: 0x2B1B7F8
	public static char CallStaticCharMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	// RVA: 0x2B1B88C Offset: 0x2B1B88C VA: 0x2B1B88C
	public static double CallStaticDoubleMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	// RVA: 0x2B1B92C Offset: 0x2B1B92C VA: 0x2B1B92C
	public static float CallStaticFloatMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	// RVA: 0x2B1B9CC Offset: 0x2B1B9CC VA: 0x2B1B9CC
	public static long CallStaticLongMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	// RVA: 0x2B1BA60 Offset: 0x2B1BA60 VA: 0x2B1BA60
	public static short CallStaticShortMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	// RVA: 0x2B1BAF4 Offset: 0x2B1BAF4 VA: 0x2B1BAF4
	public static sbyte CallStaticSByteMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	// RVA: 0x2B1BB88 Offset: 0x2B1BB88 VA: 0x2B1BB88
	public static bool CallStaticBooleanMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	// RVA: 0x2B1BC1C Offset: 0x2B1BC1C VA: 0x2B1BC1C
	public static int CallStaticIntMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	// RVA: 0x2B1BCB0 Offset: 0x2B1BCB0 VA: 0x2B1BCB0
	public static void SetObjectField(IntPtr obj, IntPtr fieldID, IntPtr val) { }

	// RVA: 0x2B1BD48 Offset: 0x2B1BD48 VA: 0x2B1BD48
	public static void SetStringField(IntPtr obj, IntPtr fieldID, string val) { }

	// RVA: 0x2B1BDE0 Offset: 0x2B1BDE0 VA: 0x2B1BDE0
	public static void SetCharField(IntPtr obj, IntPtr fieldID, char val) { }

	// RVA: 0x2B1BE78 Offset: 0x2B1BE78 VA: 0x2B1BE78
	public static void SetDoubleField(IntPtr obj, IntPtr fieldID, double val) { }

	// RVA: 0x2B1BF1C Offset: 0x2B1BF1C VA: 0x2B1BF1C
	public static void SetFloatField(IntPtr obj, IntPtr fieldID, float val) { }

	// RVA: 0x2B1BFC0 Offset: 0x2B1BFC0 VA: 0x2B1BFC0
	public static void SetLongField(IntPtr obj, IntPtr fieldID, long val) { }

	// RVA: 0x2B1C058 Offset: 0x2B1C058 VA: 0x2B1C058
	public static void SetShortField(IntPtr obj, IntPtr fieldID, short val) { }

	// RVA: 0x2B1C0F0 Offset: 0x2B1C0F0 VA: 0x2B1C0F0
	public static void SetSByteField(IntPtr obj, IntPtr fieldID, sbyte val) { }

	// RVA: 0x2B1C188 Offset: 0x2B1C188 VA: 0x2B1C188
	public static void SetBooleanField(IntPtr obj, IntPtr fieldID, bool val) { }

	// RVA: 0x2B1C220 Offset: 0x2B1C220 VA: 0x2B1C220
	public static void SetIntField(IntPtr obj, IntPtr fieldID, int val) { }

	// RVA: 0x2B1C2B8 Offset: 0x2B1C2B8 VA: 0x2B1C2B8
	public static IntPtr GetObjectField(IntPtr obj, IntPtr fieldID) { }

	// RVA: 0x2B1C344 Offset: 0x2B1C344 VA: 0x2B1C344
	public static string GetStringField(IntPtr obj, IntPtr fieldID) { }

	// RVA: 0x2B1C3D0 Offset: 0x2B1C3D0 VA: 0x2B1C3D0
	public static char GetCharField(IntPtr obj, IntPtr fieldID) { }

	// RVA: 0x2B1C45C Offset: 0x2B1C45C VA: 0x2B1C45C
	public static double GetDoubleField(IntPtr obj, IntPtr fieldID) { }

	// RVA: 0x2B1C4F4 Offset: 0x2B1C4F4 VA: 0x2B1C4F4
	public static float GetFloatField(IntPtr obj, IntPtr fieldID) { }

	// RVA: 0x2B1C58C Offset: 0x2B1C58C VA: 0x2B1C58C
	public static long GetLongField(IntPtr obj, IntPtr fieldID) { }

	// RVA: 0x2B1C618 Offset: 0x2B1C618 VA: 0x2B1C618
	public static short GetShortField(IntPtr obj, IntPtr fieldID) { }

	// RVA: 0x2B1C6A4 Offset: 0x2B1C6A4 VA: 0x2B1C6A4
	public static sbyte GetSByteField(IntPtr obj, IntPtr fieldID) { }

	// RVA: 0x2B1C730 Offset: 0x2B1C730 VA: 0x2B1C730
	public static bool GetBooleanField(IntPtr obj, IntPtr fieldID) { }

	// RVA: 0x2B1C7BC Offset: 0x2B1C7BC VA: 0x2B1C7BC
	public static int GetIntField(IntPtr obj, IntPtr fieldID) { }

	// RVA: 0x2B1C848 Offset: 0x2B1C848 VA: 0x2B1C848
	public static void CallVoidMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	// RVA: 0x2B1C8E0 Offset: 0x2B1C8E0 VA: 0x2B1C8E0
	public static IntPtr CallObjectMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	// RVA: 0x2B1C974 Offset: 0x2B1C974 VA: 0x2B1C974
	public static string CallStringMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	// RVA: 0x2B1CA08 Offset: 0x2B1CA08 VA: 0x2B1CA08
	public static char CallCharMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	// RVA: 0x2B1CA9C Offset: 0x2B1CA9C VA: 0x2B1CA9C
	public static double CallDoubleMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	// RVA: 0x2B1CB3C Offset: 0x2B1CB3C VA: 0x2B1CB3C
	public static float CallFloatMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	// RVA: 0x2B1CBDC Offset: 0x2B1CBDC VA: 0x2B1CBDC
	public static long CallLongMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	// RVA: 0x2B1CC70 Offset: 0x2B1CC70 VA: 0x2B1CC70
	public static short CallShortMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	// RVA: 0x2B1CD04 Offset: 0x2B1CD04 VA: 0x2B1CD04
	public static sbyte CallSByteMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	// RVA: 0x2B1CD98 Offset: 0x2B1CD98 VA: 0x2B1CD98
	public static bool CallBooleanMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	// RVA: 0x2B1CE2C Offset: 0x2B1CE2C VA: 0x2B1CE2C
	public static int CallIntMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	// RVA: 0x2B1CEC0 Offset: 0x2B1CEC0 VA: 0x2B1CEC0
	public static char[] FromCharArray(IntPtr array) { }

	// RVA: 0x2B1CF3C Offset: 0x2B1CF3C VA: 0x2B1CF3C
	public static double[] FromDoubleArray(IntPtr array) { }

	// RVA: 0x2B1CFB8 Offset: 0x2B1CFB8 VA: 0x2B1CFB8
	public static float[] FromFloatArray(IntPtr array) { }

	// RVA: 0x2B1D034 Offset: 0x2B1D034 VA: 0x2B1D034
	public static long[] FromLongArray(IntPtr array) { }

	// RVA: 0x2B1D0B0 Offset: 0x2B1D0B0 VA: 0x2B1D0B0
	public static short[] FromShortArray(IntPtr array) { }

	// RVA: 0x2B1D12C Offset: 0x2B1D12C VA: 0x2B1D12C
	public static byte[] FromByteArray(IntPtr array) { }

	// RVA: 0x2B1D1A8 Offset: 0x2B1D1A8 VA: 0x2B1D1A8
	public static sbyte[] FromSByteArray(IntPtr array) { }

	// RVA: 0x2B1D224 Offset: 0x2B1D224 VA: 0x2B1D224
	public static bool[] FromBooleanArray(IntPtr array) { }

	// RVA: 0x2B1D2A0 Offset: 0x2B1D2A0 VA: 0x2B1D2A0
	public static int[] FromIntArray(IntPtr array) { }

	// RVA: 0x2B1D31C Offset: 0x2B1D31C VA: 0x2B1D31C
	public static IntPtr ToObjectArray(IntPtr[] array, IntPtr type) { }

	// RVA: 0x2B1D3A8 Offset: 0x2B1D3A8 VA: 0x2B1D3A8
	public static IntPtr ToCharArray(char[] array) { }

	// RVA: 0x2B1D424 Offset: 0x2B1D424 VA: 0x2B1D424
	public static IntPtr ToDoubleArray(double[] array) { }

	// RVA: 0x2B1D4A0 Offset: 0x2B1D4A0 VA: 0x2B1D4A0
	public static IntPtr ToFloatArray(float[] array) { }

	// RVA: 0x2B1D51C Offset: 0x2B1D51C VA: 0x2B1D51C
	public static IntPtr ToLongArray(long[] array) { }

	// RVA: 0x2B1D598 Offset: 0x2B1D598 VA: 0x2B1D598
	public static IntPtr ToShortArray(short[] array) { }

	// RVA: 0x2B1D614 Offset: 0x2B1D614 VA: 0x2B1D614
	public static IntPtr ToByteArray(byte[] array) { }

	// RVA: 0x2B1D690 Offset: 0x2B1D690 VA: 0x2B1D690
	public static IntPtr ToSByteArray(sbyte[] array) { }

	// RVA: 0x2B1D70C Offset: 0x2B1D70C VA: 0x2B1D70C
	public static IntPtr ToBooleanArray(bool[] array) { }

	// RVA: 0x2B1D788 Offset: 0x2B1D788 VA: 0x2B1D788
	public static IntPtr ToIntArray(int[] array) { }

	// RVA: 0x2B1D804 Offset: 0x2B1D804 VA: 0x2B1D804
	public static IntPtr GetObjectArrayElement(IntPtr array, int index) { }

	// RVA: 0x2B1D890 Offset: 0x2B1D890 VA: 0x2B1D890
	public static int GetArrayLength(IntPtr array) { }
}

// Namespace: UnityEngine
