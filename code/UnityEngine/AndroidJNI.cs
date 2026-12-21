// namespace: UnityEngine
// kind: class
// source: dump.cs lines 293115-293772

public static class AndroidJNI // TypeDefIndex: 4626
{
	// Methods

	[ThreadSafeAttribute] // RVA: 0xDDB1D4 Offset: 0xDDB1D4 VA: 0xDDB1D4
	// RVA: 0x2B14998 Offset: 0x2B14998 VA: 0x2B14998
	public static int AttachCurrentThread() { }

	[ThreadSafeAttribute] // RVA: 0xDDB1E4 Offset: 0xDDB1E4 VA: 0xDDB1E4
	// RVA: 0x2B149CC Offset: 0x2B149CC VA: 0x2B149CC
	public static int DetachCurrentThread() { }

	[ThreadSafeAttribute] // RVA: 0xDDB1F4 Offset: 0xDDB1F4 VA: 0xDDB1F4
	// RVA: 0x2B14A00 Offset: 0x2B14A00 VA: 0x2B14A00
	public static int GetVersion() { }

	[ThreadSafeAttribute] // RVA: 0xDDB204 Offset: 0xDDB204 VA: 0xDDB204
	// RVA: 0x2B14A34 Offset: 0x2B14A34 VA: 0x2B14A34
	public static IntPtr FindClass(string name) { }

	[ThreadSafeAttribute] // RVA: 0xDDB214 Offset: 0xDDB214 VA: 0xDDB214
	// RVA: 0x2B14A74 Offset: 0x2B14A74 VA: 0x2B14A74
	public static IntPtr FromReflectedMethod(IntPtr refMethod) { }

	[ThreadSafeAttribute] // RVA: 0xDDB224 Offset: 0xDDB224 VA: 0xDDB224
	// RVA: 0x2B14AB4 Offset: 0x2B14AB4 VA: 0x2B14AB4
	public static IntPtr FromReflectedField(IntPtr refField) { }

	[ThreadSafeAttribute] // RVA: 0xDDB234 Offset: 0xDDB234 VA: 0xDDB234
	// RVA: 0x2B14AF4 Offset: 0x2B14AF4 VA: 0x2B14AF4
	public static IntPtr ToReflectedMethod(IntPtr clazz, IntPtr methodID, bool isStatic) { }

	[ThreadSafeAttribute] // RVA: 0xDDB244 Offset: 0xDDB244 VA: 0xDDB244
	// RVA: 0x2B14B4C Offset: 0x2B14B4C VA: 0x2B14B4C
	public static IntPtr ToReflectedField(IntPtr clazz, IntPtr fieldID, bool isStatic) { }

	[ThreadSafeAttribute] // RVA: 0xDDB254 Offset: 0xDDB254 VA: 0xDDB254
	// RVA: 0x2B14BA4 Offset: 0x2B14BA4 VA: 0x2B14BA4
	public static IntPtr GetSuperclass(IntPtr clazz) { }

	[ThreadSafeAttribute] // RVA: 0xDDB264 Offset: 0xDDB264 VA: 0xDDB264
	// RVA: 0x2B14BE4 Offset: 0x2B14BE4 VA: 0x2B14BE4
	public static bool IsAssignableFrom(IntPtr clazz1, IntPtr clazz2) { }

	[ThreadSafeAttribute] // RVA: 0xDDB274 Offset: 0xDDB274 VA: 0xDDB274
	// RVA: 0x2B14C34 Offset: 0x2B14C34 VA: 0x2B14C34
	public static int Throw(IntPtr obj) { }

	[ThreadSafeAttribute] // RVA: 0xDDB284 Offset: 0xDDB284 VA: 0xDDB284
	// RVA: 0x2B14C74 Offset: 0x2B14C74 VA: 0x2B14C74
	public static int ThrowNew(IntPtr clazz, string message) { }

	[ThreadSafeAttribute] // RVA: 0xDDB294 Offset: 0xDDB294 VA: 0xDDB294
	// RVA: 0x2B14CC4 Offset: 0x2B14CC4 VA: 0x2B14CC4
	public static IntPtr ExceptionOccurred() { }

	[ThreadSafeAttribute] // RVA: 0xDDB2A4 Offset: 0xDDB2A4 VA: 0xDDB2A4
	// RVA: 0x2B14CF8 Offset: 0x2B14CF8 VA: 0x2B14CF8
	public static void ExceptionDescribe() { }

	[ThreadSafeAttribute] // RVA: 0xDDB2B4 Offset: 0xDDB2B4 VA: 0xDDB2B4
	// RVA: 0x2B14D2C Offset: 0x2B14D2C VA: 0x2B14D2C
	public static void ExceptionClear() { }

	[ThreadSafeAttribute] // RVA: 0xDDB2C4 Offset: 0xDDB2C4 VA: 0xDDB2C4
	// RVA: 0x2B14D60 Offset: 0x2B14D60 VA: 0x2B14D60
	public static void FatalError(string message) { }

	[ThreadSafeAttribute] // RVA: 0xDDB2D4 Offset: 0xDDB2D4 VA: 0xDDB2D4
	// RVA: 0x2B14DA0 Offset: 0x2B14DA0 VA: 0x2B14DA0
	public static int PushLocalFrame(int capacity) { }

	[ThreadSafeAttribute] // RVA: 0xDDB2E4 Offset: 0xDDB2E4 VA: 0xDDB2E4
	// RVA: 0x2B14DE0 Offset: 0x2B14DE0 VA: 0x2B14DE0
	public static IntPtr PopLocalFrame(IntPtr ptr) { }

	[ThreadSafeAttribute] // RVA: 0xDDB2F4 Offset: 0xDDB2F4 VA: 0xDDB2F4
	// RVA: 0x2B14E20 Offset: 0x2B14E20 VA: 0x2B14E20
	public static IntPtr NewGlobalRef(IntPtr obj) { }

	[ThreadSafeAttribute] // RVA: 0xDDB304 Offset: 0xDDB304 VA: 0xDDB304
	// RVA: 0x2B14E60 Offset: 0x2B14E60 VA: 0x2B14E60
	public static void DeleteGlobalRef(IntPtr obj) { }

	[ThreadSafeAttribute] // RVA: 0xDDB314 Offset: 0xDDB314 VA: 0xDDB314
	// RVA: 0x2B14EA0 Offset: 0x2B14EA0 VA: 0x2B14EA0
	public static IntPtr NewWeakGlobalRef(IntPtr obj) { }

	[ThreadSafeAttribute] // RVA: 0xDDB324 Offset: 0xDDB324 VA: 0xDDB324
	// RVA: 0x2B14EE0 Offset: 0x2B14EE0 VA: 0x2B14EE0
	public static void DeleteWeakGlobalRef(IntPtr obj) { }

	[ThreadSafeAttribute] // RVA: 0xDDB334 Offset: 0xDDB334 VA: 0xDDB334
	// RVA: 0x2B14F20 Offset: 0x2B14F20 VA: 0x2B14F20
	public static IntPtr NewLocalRef(IntPtr obj) { }

	[ThreadSafeAttribute] // RVA: 0xDDB344 Offset: 0xDDB344 VA: 0xDDB344
	// RVA: 0x2B14F60 Offset: 0x2B14F60 VA: 0x2B14F60
	public static void DeleteLocalRef(IntPtr obj) { }

	[ThreadSafeAttribute] // RVA: 0xDDB354 Offset: 0xDDB354 VA: 0xDDB354
	// RVA: 0x2B14FA0 Offset: 0x2B14FA0 VA: 0x2B14FA0
	public static bool IsSameObject(IntPtr obj1, IntPtr obj2) { }

	[ThreadSafeAttribute] // RVA: 0xDDB364 Offset: 0xDDB364 VA: 0xDDB364
	// RVA: 0x2B14FF0 Offset: 0x2B14FF0 VA: 0x2B14FF0
	public static int EnsureLocalCapacity(int capacity) { }

	[ThreadSafeAttribute] // RVA: 0xDDB374 Offset: 0xDDB374 VA: 0xDDB374
	// RVA: 0x2B15030 Offset: 0x2B15030 VA: 0x2B15030
	public static IntPtr AllocObject(IntPtr clazz) { }

	[ThreadSafeAttribute] // RVA: 0xDDB384 Offset: 0xDDB384 VA: 0xDDB384
	// RVA: 0x2B15070 Offset: 0x2B15070 VA: 0x2B15070
	public static IntPtr NewObject(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	[ThreadSafeAttribute] // RVA: 0xDDB394 Offset: 0xDDB394 VA: 0xDDB394
	// RVA: 0x2B150C8 Offset: 0x2B150C8 VA: 0x2B150C8
	public static IntPtr GetObjectClass(IntPtr obj) { }

	[ThreadSafeAttribute] // RVA: 0xDDB3A4 Offset: 0xDDB3A4 VA: 0xDDB3A4
	// RVA: 0x2B15108 Offset: 0x2B15108 VA: 0x2B15108
	public static bool IsInstanceOf(IntPtr obj, IntPtr clazz) { }

	[ThreadSafeAttribute] // RVA: 0xDDB3B4 Offset: 0xDDB3B4 VA: 0xDDB3B4
	// RVA: 0x2B15158 Offset: 0x2B15158 VA: 0x2B15158
	public static IntPtr GetMethodID(IntPtr clazz, string name, string sig) { }

	[ThreadSafeAttribute] // RVA: 0xDDB3C4 Offset: 0xDDB3C4 VA: 0xDDB3C4
	// RVA: 0x2B151B0 Offset: 0x2B151B0 VA: 0x2B151B0
	public static IntPtr GetFieldID(IntPtr clazz, string name, string sig) { }

	[ThreadSafeAttribute] // RVA: 0xDDB3D4 Offset: 0xDDB3D4 VA: 0xDDB3D4
	// RVA: 0x2B15208 Offset: 0x2B15208 VA: 0x2B15208
	public static IntPtr GetStaticMethodID(IntPtr clazz, string name, string sig) { }

	[ThreadSafeAttribute] // RVA: 0xDDB3E4 Offset: 0xDDB3E4 VA: 0xDDB3E4
	// RVA: 0x2B15260 Offset: 0x2B15260 VA: 0x2B15260
	public static IntPtr GetStaticFieldID(IntPtr clazz, string name, string sig) { }

	// RVA: 0x2B152B8 Offset: 0x2B152B8 VA: 0x2B152B8
	public static IntPtr NewString(string chars) { }

	[ThreadSafeAttribute] // RVA: 0xDDB3F4 Offset: 0xDDB3F4 VA: 0xDDB3F4
	// RVA: 0x2B152F8 Offset: 0x2B152F8 VA: 0x2B152F8
	private static IntPtr NewStringFromStr(string chars) { }

	[ThreadSafeAttribute] // RVA: 0xDDB404 Offset: 0xDDB404 VA: 0xDDB404
	// RVA: 0x2B15338 Offset: 0x2B15338 VA: 0x2B15338
	public static IntPtr NewString(char[] chars) { }

	[ThreadSafeAttribute] // RVA: 0xDDB414 Offset: 0xDDB414 VA: 0xDDB414
	// RVA: 0x2B15378 Offset: 0x2B15378 VA: 0x2B15378
	public static IntPtr NewStringUTF(string bytes) { }

	[ThreadSafeAttribute] // RVA: 0xDDB424 Offset: 0xDDB424 VA: 0xDDB424
	// RVA: 0x2B153B8 Offset: 0x2B153B8 VA: 0x2B153B8
	public static string GetStringChars(IntPtr str) { }

	[ThreadSafeAttribute] // RVA: 0xDDB434 Offset: 0xDDB434 VA: 0xDDB434
	// RVA: 0x2B153F8 Offset: 0x2B153F8 VA: 0x2B153F8
	public static int GetStringLength(IntPtr str) { }

	[ThreadSafeAttribute] // RVA: 0xDDB444 Offset: 0xDDB444 VA: 0xDDB444
	// RVA: 0x2B15438 Offset: 0x2B15438 VA: 0x2B15438
	public static int GetStringUTFLength(IntPtr str) { }

	[ThreadSafeAttribute] // RVA: 0xDDB454 Offset: 0xDDB454 VA: 0xDDB454
	// RVA: 0x2B15478 Offset: 0x2B15478 VA: 0x2B15478
	public static string GetStringUTFChars(IntPtr str) { }

	[ThreadSafeAttribute] // RVA: 0xDDB464 Offset: 0xDDB464 VA: 0xDDB464
	// RVA: 0x2B154B8 Offset: 0x2B154B8 VA: 0x2B154B8
	public static string CallStringMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	[ThreadSafeAttribute] // RVA: 0xDDB474 Offset: 0xDDB474 VA: 0xDDB474
	// RVA: 0x2B15510 Offset: 0x2B15510 VA: 0x2B15510
	public static IntPtr CallObjectMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	[ThreadSafeAttribute] // RVA: 0xDDB484 Offset: 0xDDB484 VA: 0xDDB484
	// RVA: 0x2B15568 Offset: 0x2B15568 VA: 0x2B15568
	public static int CallIntMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	[ThreadSafeAttribute] // RVA: 0xDDB494 Offset: 0xDDB494 VA: 0xDDB494
	// RVA: 0x2B155C0 Offset: 0x2B155C0 VA: 0x2B155C0
	public static bool CallBooleanMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	[ThreadSafeAttribute] // RVA: 0xDDB4A4 Offset: 0xDDB4A4 VA: 0xDDB4A4
	// RVA: 0x2B15618 Offset: 0x2B15618 VA: 0x2B15618
	public static short CallShortMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	[ObsoleteAttribute] // RVA: 0xDDB4B4 Offset: 0xDDB4B4 VA: 0xDDB4B4
	// RVA: 0x2B15670 Offset: 0x2B15670 VA: 0x2B15670
	public static byte CallByteMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	[ThreadSafeAttribute] // RVA: 0xDDB4EC Offset: 0xDDB4EC VA: 0xDDB4EC
	// RVA: 0x2B156C8 Offset: 0x2B156C8 VA: 0x2B156C8
	public static sbyte CallSByteMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	[ThreadSafeAttribute] // RVA: 0xDDB4FC Offset: 0xDDB4FC VA: 0xDDB4FC
	// RVA: 0x2B15720 Offset: 0x2B15720 VA: 0x2B15720
	public static char CallCharMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	[ThreadSafeAttribute] // RVA: 0xDDB50C Offset: 0xDDB50C VA: 0xDDB50C
	// RVA: 0x2B15778 Offset: 0x2B15778 VA: 0x2B15778
	public static float CallFloatMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	[ThreadSafeAttribute] // RVA: 0xDDB51C Offset: 0xDDB51C VA: 0xDDB51C
	// RVA: 0x2B157D0 Offset: 0x2B157D0 VA: 0x2B157D0
	public static double CallDoubleMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	[ThreadSafeAttribute] // RVA: 0xDDB52C Offset: 0xDDB52C VA: 0xDDB52C
	// RVA: 0x2B15828 Offset: 0x2B15828 VA: 0x2B15828
	public static long CallLongMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	[ThreadSafeAttribute] // RVA: 0xDDB53C Offset: 0xDDB53C VA: 0xDDB53C
	// RVA: 0x2B15880 Offset: 0x2B15880 VA: 0x2B15880
	public static void CallVoidMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	[ThreadSafeAttribute] // RVA: 0xDDB54C Offset: 0xDDB54C VA: 0xDDB54C
	// RVA: 0x2B158D8 Offset: 0x2B158D8 VA: 0x2B158D8
	public static string GetStringField(IntPtr obj, IntPtr fieldID) { }

	[ThreadSafeAttribute] // RVA: 0xDDB55C Offset: 0xDDB55C VA: 0xDDB55C
	// RVA: 0x2B15928 Offset: 0x2B15928 VA: 0x2B15928
	public static IntPtr GetObjectField(IntPtr obj, IntPtr fieldID) { }

	[ThreadSafeAttribute] // RVA: 0xDDB56C Offset: 0xDDB56C VA: 0xDDB56C
	// RVA: 0x2B15978 Offset: 0x2B15978 VA: 0x2B15978
	public static bool GetBooleanField(IntPtr obj, IntPtr fieldID) { }

	[ObsoleteAttribute] // RVA: 0xDDB57C Offset: 0xDDB57C VA: 0xDDB57C
	// RVA: 0x2B159C8 Offset: 0x2B159C8 VA: 0x2B159C8
	public static byte GetByteField(IntPtr obj, IntPtr fieldID) { }

	[ThreadSafeAttribute] // RVA: 0xDDB5B4 Offset: 0xDDB5B4 VA: 0xDDB5B4
	// RVA: 0x2B15A18 Offset: 0x2B15A18 VA: 0x2B15A18
	public static sbyte GetSByteField(IntPtr obj, IntPtr fieldID) { }

	[ThreadSafeAttribute] // RVA: 0xDDB5C4 Offset: 0xDDB5C4 VA: 0xDDB5C4
	// RVA: 0x2B15A68 Offset: 0x2B15A68 VA: 0x2B15A68
	public static char GetCharField(IntPtr obj, IntPtr fieldID) { }

	[ThreadSafeAttribute] // RVA: 0xDDB5D4 Offset: 0xDDB5D4 VA: 0xDDB5D4
	// RVA: 0x2B15AB8 Offset: 0x2B15AB8 VA: 0x2B15AB8
	public static short GetShortField(IntPtr obj, IntPtr fieldID) { }

	[ThreadSafeAttribute] // RVA: 0xDDB5E4 Offset: 0xDDB5E4 VA: 0xDDB5E4
	// RVA: 0x2B15B08 Offset: 0x2B15B08 VA: 0x2B15B08
	public static int GetIntField(IntPtr obj, IntPtr fieldID) { }

	[ThreadSafeAttribute] // RVA: 0xDDB5F4 Offset: 0xDDB5F4 VA: 0xDDB5F4
	// RVA: 0x2B15B58 Offset: 0x2B15B58 VA: 0x2B15B58
	public static long GetLongField(IntPtr obj, IntPtr fieldID) { }

	[ThreadSafeAttribute] // RVA: 0xDDB604 Offset: 0xDDB604 VA: 0xDDB604
	// RVA: 0x2B15BA8 Offset: 0x2B15BA8 VA: 0x2B15BA8
	public static float GetFloatField(IntPtr obj, IntPtr fieldID) { }

	[ThreadSafeAttribute] // RVA: 0xDDB614 Offset: 0xDDB614 VA: 0xDDB614
	// RVA: 0x2B15BF8 Offset: 0x2B15BF8 VA: 0x2B15BF8
	public static double GetDoubleField(IntPtr obj, IntPtr fieldID) { }

	[ThreadSafeAttribute] // RVA: 0xDDB624 Offset: 0xDDB624 VA: 0xDDB624
	// RVA: 0x2B15C48 Offset: 0x2B15C48 VA: 0x2B15C48
	public static void SetStringField(IntPtr obj, IntPtr fieldID, string val) { }

	[ThreadSafeAttribute] // RVA: 0xDDB634 Offset: 0xDDB634 VA: 0xDDB634
	// RVA: 0x2B15CA0 Offset: 0x2B15CA0 VA: 0x2B15CA0
	public static void SetObjectField(IntPtr obj, IntPtr fieldID, IntPtr val) { }

	[ThreadSafeAttribute] // RVA: 0xDDB644 Offset: 0xDDB644 VA: 0xDDB644
	// RVA: 0x2B15CF8 Offset: 0x2B15CF8 VA: 0x2B15CF8
	public static void SetBooleanField(IntPtr obj, IntPtr fieldID, bool val) { }

	[ObsoleteAttribute] // RVA: 0xDDB654 Offset: 0xDDB654 VA: 0xDDB654
	// RVA: 0x2B15D50 Offset: 0x2B15D50 VA: 0x2B15D50
	public static void SetByteField(IntPtr obj, IntPtr fieldID, byte val) { }

	[ThreadSafeAttribute] // RVA: 0xDDB68C Offset: 0xDDB68C VA: 0xDDB68C
	// RVA: 0x2B15DA8 Offset: 0x2B15DA8 VA: 0x2B15DA8
	public static void SetSByteField(IntPtr obj, IntPtr fieldID, sbyte val) { }

	[ThreadSafeAttribute] // RVA: 0xDDB69C Offset: 0xDDB69C VA: 0xDDB69C
	// RVA: 0x2B15E00 Offset: 0x2B15E00 VA: 0x2B15E00
	public static void SetCharField(IntPtr obj, IntPtr fieldID, char val) { }

	[ThreadSafeAttribute] // RVA: 0xDDB6AC Offset: 0xDDB6AC VA: 0xDDB6AC
	// RVA: 0x2B15E58 Offset: 0x2B15E58 VA: 0x2B15E58
	public static void SetShortField(IntPtr obj, IntPtr fieldID, short val) { }

	[ThreadSafeAttribute] // RVA: 0xDDB6BC Offset: 0xDDB6BC VA: 0xDDB6BC
	// RVA: 0x2B15EB0 Offset: 0x2B15EB0 VA: 0x2B15EB0
	public static void SetIntField(IntPtr obj, IntPtr fieldID, int val) { }

	[ThreadSafeAttribute] // RVA: 0xDDB6CC Offset: 0xDDB6CC VA: 0xDDB6CC
	// RVA: 0x2B15F08 Offset: 0x2B15F08 VA: 0x2B15F08
	public static void SetLongField(IntPtr obj, IntPtr fieldID, long val) { }

	[ThreadSafeAttribute] // RVA: 0xDDB6DC Offset: 0xDDB6DC VA: 0xDDB6DC
	// RVA: 0x2B15F60 Offset: 0x2B15F60 VA: 0x2B15F60
	public static void SetFloatField(IntPtr obj, IntPtr fieldID, float val) { }

	[ThreadSafeAttribute] // RVA: 0xDDB6EC Offset: 0xDDB6EC VA: 0xDDB6EC
	// RVA: 0x2B15FC0 Offset: 0x2B15FC0 VA: 0x2B15FC0
	public static void SetDoubleField(IntPtr obj, IntPtr fieldID, double val) { }

	[ThreadSafeAttribute] // RVA: 0xDDB6FC Offset: 0xDDB6FC VA: 0xDDB6FC
	// RVA: 0x2B16020 Offset: 0x2B16020 VA: 0x2B16020
	public static string CallStaticStringMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	[ThreadSafeAttribute] // RVA: 0xDDB70C Offset: 0xDDB70C VA: 0xDDB70C
	// RVA: 0x2B16078 Offset: 0x2B16078 VA: 0x2B16078
	public static IntPtr CallStaticObjectMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	[ThreadSafeAttribute] // RVA: 0xDDB71C Offset: 0xDDB71C VA: 0xDDB71C
	// RVA: 0x2B160D0 Offset: 0x2B160D0 VA: 0x2B160D0
	public static int CallStaticIntMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	[ThreadSafeAttribute] // RVA: 0xDDB72C Offset: 0xDDB72C VA: 0xDDB72C
	// RVA: 0x2B16128 Offset: 0x2B16128 VA: 0x2B16128
	public static bool CallStaticBooleanMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	[ThreadSafeAttribute] // RVA: 0xDDB73C Offset: 0xDDB73C VA: 0xDDB73C
	// RVA: 0x2B16180 Offset: 0x2B16180 VA: 0x2B16180
	public static short CallStaticShortMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	[ObsoleteAttribute] // RVA: 0xDDB74C Offset: 0xDDB74C VA: 0xDDB74C
	// RVA: 0x2B161D8 Offset: 0x2B161D8 VA: 0x2B161D8
	public static byte CallStaticByteMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	[ThreadSafeAttribute] // RVA: 0xDDB784 Offset: 0xDDB784 VA: 0xDDB784
	// RVA: 0x2B16230 Offset: 0x2B16230 VA: 0x2B16230
	public static sbyte CallStaticSByteMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	[ThreadSafeAttribute] // RVA: 0xDDB794 Offset: 0xDDB794 VA: 0xDDB794
	// RVA: 0x2B16288 Offset: 0x2B16288 VA: 0x2B16288
	public static char CallStaticCharMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	[ThreadSafeAttribute] // RVA: 0xDDB7A4 Offset: 0xDDB7A4 VA: 0xDDB7A4
	// RVA: 0x2B162E0 Offset: 0x2B162E0 VA: 0x2B162E0
	public static float CallStaticFloatMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	[ThreadSafeAttribute] // RVA: 0xDDB7B4 Offset: 0xDDB7B4 VA: 0xDDB7B4
	// RVA: 0x2B16338 Offset: 0x2B16338 VA: 0x2B16338
	public static double CallStaticDoubleMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	[ThreadSafeAttribute] // RVA: 0xDDB7C4 Offset: 0xDDB7C4 VA: 0xDDB7C4
	// RVA: 0x2B16390 Offset: 0x2B16390 VA: 0x2B16390
	public static long CallStaticLongMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	[ThreadSafeAttribute] // RVA: 0xDDB7D4 Offset: 0xDDB7D4 VA: 0xDDB7D4
	// RVA: 0x2B163E8 Offset: 0x2B163E8 VA: 0x2B163E8
	public static void CallStaticVoidMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	[ThreadSafeAttribute] // RVA: 0xDDB7E4 Offset: 0xDDB7E4 VA: 0xDDB7E4
	// RVA: 0x2B16440 Offset: 0x2B16440 VA: 0x2B16440
	public static string GetStaticStringField(IntPtr clazz, IntPtr fieldID) { }

	[ThreadSafeAttribute] // RVA: 0xDDB7F4 Offset: 0xDDB7F4 VA: 0xDDB7F4
	// RVA: 0x2B16490 Offset: 0x2B16490 VA: 0x2B16490
	public static IntPtr GetStaticObjectField(IntPtr clazz, IntPtr fieldID) { }

	[ThreadSafeAttribute] // RVA: 0xDDB804 Offset: 0xDDB804 VA: 0xDDB804
	// RVA: 0x2B164E0 Offset: 0x2B164E0 VA: 0x2B164E0
	public static bool GetStaticBooleanField(IntPtr clazz, IntPtr fieldID) { }

	[ObsoleteAttribute] // RVA: 0xDDB814 Offset: 0xDDB814 VA: 0xDDB814
	// RVA: 0x2B16530 Offset: 0x2B16530 VA: 0x2B16530
	public static byte GetStaticByteField(IntPtr clazz, IntPtr fieldID) { }

	[ThreadSafeAttribute] // RVA: 0xDDB84C Offset: 0xDDB84C VA: 0xDDB84C
	// RVA: 0x2B16580 Offset: 0x2B16580 VA: 0x2B16580
	public static sbyte GetStaticSByteField(IntPtr clazz, IntPtr fieldID) { }

	[ThreadSafeAttribute] // RVA: 0xDDB85C Offset: 0xDDB85C VA: 0xDDB85C
	// RVA: 0x2B165D0 Offset: 0x2B165D0 VA: 0x2B165D0
	public static char GetStaticCharField(IntPtr clazz, IntPtr fieldID) { }

	[ThreadSafeAttribute] // RVA: 0xDDB86C Offset: 0xDDB86C VA: 0xDDB86C
	// RVA: 0x2B16620 Offset: 0x2B16620 VA: 0x2B16620
	public static short GetStaticShortField(IntPtr clazz, IntPtr fieldID) { }

	[ThreadSafeAttribute] // RVA: 0xDDB87C Offset: 0xDDB87C VA: 0xDDB87C
	// RVA: 0x2B16670 Offset: 0x2B16670 VA: 0x2B16670
	public static int GetStaticIntField(IntPtr clazz, IntPtr fieldID) { }

	[ThreadSafeAttribute] // RVA: 0xDDB88C Offset: 0xDDB88C VA: 0xDDB88C
	// RVA: 0x2B166C0 Offset: 0x2B166C0 VA: 0x2B166C0
	public static long GetStaticLongField(IntPtr clazz, IntPtr fieldID) { }

	[ThreadSafeAttribute] // RVA: 0xDDB89C Offset: 0xDDB89C VA: 0xDDB89C
	// RVA: 0x2B16710 Offset: 0x2B16710 VA: 0x2B16710
	public static float GetStaticFloatField(IntPtr clazz, IntPtr fieldID) { }

	[ThreadSafeAttribute] // RVA: 0xDDB8AC Offset: 0xDDB8AC VA: 0xDDB8AC
	// RVA: 0x2B16760 Offset: 0x2B16760 VA: 0x2B16760
	public static double GetStaticDoubleField(IntPtr clazz, IntPtr fieldID) { }

	[ThreadSafeAttribute] // RVA: 0xDDB8BC Offset: 0xDDB8BC VA: 0xDDB8BC
	// RVA: 0x2B167B0 Offset: 0x2B167B0 VA: 0x2B167B0
	public static void SetStaticStringField(IntPtr clazz, IntPtr fieldID, string val) { }

	[ThreadSafeAttribute] // RVA: 0xDDB8CC Offset: 0xDDB8CC VA: 0xDDB8CC
	// RVA: 0x2B16808 Offset: 0x2B16808 VA: 0x2B16808
	public static void SetStaticObjectField(IntPtr clazz, IntPtr fieldID, IntPtr val) { }

	[ThreadSafeAttribute] // RVA: 0xDDB8DC Offset: 0xDDB8DC VA: 0xDDB8DC
	// RVA: 0x2B16860 Offset: 0x2B16860 VA: 0x2B16860
	public static void SetStaticBooleanField(IntPtr clazz, IntPtr fieldID, bool val) { }

	[ObsoleteAttribute] // RVA: 0xDDB8EC Offset: 0xDDB8EC VA: 0xDDB8EC
	// RVA: 0x2B168B8 Offset: 0x2B168B8 VA: 0x2B168B8
	public static void SetStaticByteField(IntPtr clazz, IntPtr fieldID, byte val) { }

	[ThreadSafeAttribute] // RVA: 0xDDB924 Offset: 0xDDB924 VA: 0xDDB924
	// RVA: 0x2B16910 Offset: 0x2B16910 VA: 0x2B16910
	public static void SetStaticSByteField(IntPtr clazz, IntPtr fieldID, sbyte val) { }

	[ThreadSafeAttribute] // RVA: 0xDDB934 Offset: 0xDDB934 VA: 0xDDB934
	// RVA: 0x2B16968 Offset: 0x2B16968 VA: 0x2B16968
	public static void SetStaticCharField(IntPtr clazz, IntPtr fieldID, char val) { }

	[ThreadSafeAttribute] // RVA: 0xDDB944 Offset: 0xDDB944 VA: 0xDDB944
	// RVA: 0x2B169C0 Offset: 0x2B169C0 VA: 0x2B169C0
	public static void SetStaticShortField(IntPtr clazz, IntPtr fieldID, short val) { }

	[ThreadSafeAttribute] // RVA: 0xDDB954 Offset: 0xDDB954 VA: 0xDDB954
	// RVA: 0x2B16A18 Offset: 0x2B16A18 VA: 0x2B16A18
	public static void SetStaticIntField(IntPtr clazz, IntPtr fieldID, int val) { }

	[ThreadSafeAttribute] // RVA: 0xDDB964 Offset: 0xDDB964 VA: 0xDDB964
	// RVA: 0x2B16A70 Offset: 0x2B16A70 VA: 0x2B16A70
	public static void SetStaticLongField(IntPtr clazz, IntPtr fieldID, long val) { }

	[ThreadSafeAttribute] // RVA: 0xDDB974 Offset: 0xDDB974 VA: 0xDDB974
	// RVA: 0x2B16AC8 Offset: 0x2B16AC8 VA: 0x2B16AC8
	public static void SetStaticFloatField(IntPtr clazz, IntPtr fieldID, float val) { }

	[ThreadSafeAttribute] // RVA: 0xDDB984 Offset: 0xDDB984 VA: 0xDDB984
	// RVA: 0x2B16B28 Offset: 0x2B16B28 VA: 0x2B16B28
	public static void SetStaticDoubleField(IntPtr clazz, IntPtr fieldID, double val) { }

	[ThreadSafeAttribute] // RVA: 0xDDB994 Offset: 0xDDB994 VA: 0xDDB994
	// RVA: 0x2B16B88 Offset: 0x2B16B88 VA: 0x2B16B88
	public static IntPtr ToBooleanArray(bool[] array) { }

	[ObsoleteAttribute] // RVA: 0xDDB9A4 Offset: 0xDDB9A4 VA: 0xDDB9A4
	[ThreadSafeAttribute] // RVA: 0xDDB9A4 Offset: 0xDDB9A4 VA: 0xDDB9A4
	// RVA: 0x2B16BC8 Offset: 0x2B16BC8 VA: 0x2B16BC8
	public static IntPtr ToByteArray(byte[] array) { }

	[ThreadSafeAttribute] // RVA: 0xDDB9F0 Offset: 0xDDB9F0 VA: 0xDDB9F0
	// RVA: 0x2B16C08 Offset: 0x2B16C08 VA: 0x2B16C08
	public static IntPtr ToSByteArray(sbyte[] array) { }

	[ThreadSafeAttribute] // RVA: 0xDDBA00 Offset: 0xDDBA00 VA: 0xDDBA00
	// RVA: 0x2B16C48 Offset: 0x2B16C48 VA: 0x2B16C48
	public static IntPtr ToCharArray(char[] array) { }

	[ThreadSafeAttribute] // RVA: 0xDDBA10 Offset: 0xDDBA10 VA: 0xDDBA10
	// RVA: 0x2B16C88 Offset: 0x2B16C88 VA: 0x2B16C88
	public static IntPtr ToShortArray(short[] array) { }

	[ThreadSafeAttribute] // RVA: 0xDDBA20 Offset: 0xDDBA20 VA: 0xDDBA20
	// RVA: 0x2B16CC8 Offset: 0x2B16CC8 VA: 0x2B16CC8
	public static IntPtr ToIntArray(int[] array) { }

	[ThreadSafeAttribute] // RVA: 0xDDBA30 Offset: 0xDDBA30 VA: 0xDDBA30
	// RVA: 0x2B16D08 Offset: 0x2B16D08 VA: 0x2B16D08
	public static IntPtr ToLongArray(long[] array) { }

	[ThreadSafeAttribute] // RVA: 0xDDBA40 Offset: 0xDDBA40 VA: 0xDDBA40
	// RVA: 0x2B16D48 Offset: 0x2B16D48 VA: 0x2B16D48
	public static IntPtr ToFloatArray(float[] array) { }

	[ThreadSafeAttribute] // RVA: 0xDDBA50 Offset: 0xDDBA50 VA: 0xDDBA50
	// RVA: 0x2B16D88 Offset: 0x2B16D88 VA: 0x2B16D88
	public static IntPtr ToDoubleArray(double[] array) { }

	[ThreadSafeAttribute] // RVA: 0xDDBA60 Offset: 0xDDBA60 VA: 0xDDBA60
	// RVA: 0x2B16DC8 Offset: 0x2B16DC8 VA: 0x2B16DC8
	public static IntPtr ToObjectArray(IntPtr[] array, IntPtr arrayClass) { }

	// RVA: 0x2B16E18 Offset: 0x2B16E18 VA: 0x2B16E18
	public static IntPtr ToObjectArray(IntPtr[] array) { }

	[ThreadSafeAttribute] // RVA: 0xDDBA70 Offset: 0xDDBA70 VA: 0xDDBA70
	// RVA: 0x2B16E80 Offset: 0x2B16E80 VA: 0x2B16E80
	public static bool[] FromBooleanArray(IntPtr array) { }

	[ThreadSafeAttribute] // RVA: 0xDDBA80 Offset: 0xDDBA80 VA: 0xDDBA80
	[ObsoleteAttribute] // RVA: 0xDDBA80 Offset: 0xDDBA80 VA: 0xDDBA80
	// RVA: 0x2B16EC0 Offset: 0x2B16EC0 VA: 0x2B16EC0
	public static byte[] FromByteArray(IntPtr array) { }

	[ThreadSafeAttribute] // RVA: 0xDDBACC Offset: 0xDDBACC VA: 0xDDBACC
	// RVA: 0x2B16F00 Offset: 0x2B16F00 VA: 0x2B16F00
	public static sbyte[] FromSByteArray(IntPtr array) { }

	[ThreadSafeAttribute] // RVA: 0xDDBADC Offset: 0xDDBADC VA: 0xDDBADC
	// RVA: 0x2B16F40 Offset: 0x2B16F40 VA: 0x2B16F40
	public static char[] FromCharArray(IntPtr array) { }

	[ThreadSafeAttribute] // RVA: 0xDDBAEC Offset: 0xDDBAEC VA: 0xDDBAEC
	// RVA: 0x2B16F80 Offset: 0x2B16F80 VA: 0x2B16F80
	public static short[] FromShortArray(IntPtr array) { }

	[ThreadSafeAttribute] // RVA: 0xDDBAFC Offset: 0xDDBAFC VA: 0xDDBAFC
	// RVA: 0x2B16FC0 Offset: 0x2B16FC0 VA: 0x2B16FC0
	public static int[] FromIntArray(IntPtr array) { }

	[ThreadSafeAttribute] // RVA: 0xDDBB0C Offset: 0xDDBB0C VA: 0xDDBB0C
	// RVA: 0x2B17000 Offset: 0x2B17000 VA: 0x2B17000
	public static long[] FromLongArray(IntPtr array) { }

	[ThreadSafeAttribute] // RVA: 0xDDBB1C Offset: 0xDDBB1C VA: 0xDDBB1C
	// RVA: 0x2B17040 Offset: 0x2B17040 VA: 0x2B17040
	public static float[] FromFloatArray(IntPtr array) { }

	[ThreadSafeAttribute] // RVA: 0xDDBB2C Offset: 0xDDBB2C VA: 0xDDBB2C
	// RVA: 0x2B17080 Offset: 0x2B17080 VA: 0x2B17080
	public static double[] FromDoubleArray(IntPtr array) { }

	[ThreadSafeAttribute] // RVA: 0xDDBB3C Offset: 0xDDBB3C VA: 0xDDBB3C
	// RVA: 0x2B170C0 Offset: 0x2B170C0 VA: 0x2B170C0
	public static IntPtr[] FromObjectArray(IntPtr array) { }

	[ThreadSafeAttribute] // RVA: 0xDDBB4C Offset: 0xDDBB4C VA: 0xDDBB4C
	// RVA: 0x2B17100 Offset: 0x2B17100 VA: 0x2B17100
	public static int GetArrayLength(IntPtr array) { }

	[ThreadSafeAttribute] // RVA: 0xDDBB5C Offset: 0xDDBB5C VA: 0xDDBB5C
	// RVA: 0x2B17140 Offset: 0x2B17140 VA: 0x2B17140
	public static IntPtr NewBooleanArray(int size) { }

	[ObsoleteAttribute] // RVA: 0xDDBB6C Offset: 0xDDBB6C VA: 0xDDBB6C
	// RVA: 0x2B17180 Offset: 0x2B17180 VA: 0x2B17180
	public static IntPtr NewByteArray(int size) { }

	[ThreadSafeAttribute] // RVA: 0xDDBBA4 Offset: 0xDDBBA4 VA: 0xDDBBA4
	// RVA: 0x2B171C0 Offset: 0x2B171C0 VA: 0x2B171C0
	public static IntPtr NewSByteArray(int size) { }

	[ThreadSafeAttribute] // RVA: 0xDDBBB4 Offset: 0xDDBBB4 VA: 0xDDBBB4
	// RVA: 0x2B17200 Offset: 0x2B17200 VA: 0x2B17200
	public static IntPtr NewCharArray(int size) { }

	[ThreadSafeAttribute] // RVA: 0xDDBBC4 Offset: 0xDDBBC4 VA: 0xDDBBC4
	// RVA: 0x2B17240 Offset: 0x2B17240 VA: 0x2B17240
	public static IntPtr NewShortArray(int size) { }

	[ThreadSafeAttribute] // RVA: 0xDDBBD4 Offset: 0xDDBBD4 VA: 0xDDBBD4
	// RVA: 0x2B17280 Offset: 0x2B17280 VA: 0x2B17280
	public static IntPtr NewIntArray(int size) { }

	[ThreadSafeAttribute] // RVA: 0xDDBBE4 Offset: 0xDDBBE4 VA: 0xDDBBE4
	// RVA: 0x2B172C0 Offset: 0x2B172C0 VA: 0x2B172C0
	public static IntPtr NewLongArray(int size) { }

	[ThreadSafeAttribute] // RVA: 0xDDBBF4 Offset: 0xDDBBF4 VA: 0xDDBBF4
	// RVA: 0x2B17300 Offset: 0x2B17300 VA: 0x2B17300
	public static IntPtr NewFloatArray(int size) { }

	[ThreadSafeAttribute] // RVA: 0xDDBC04 Offset: 0xDDBC04 VA: 0xDDBC04
	// RVA: 0x2B17340 Offset: 0x2B17340 VA: 0x2B17340
	public static IntPtr NewDoubleArray(int size) { }

	[ThreadSafeAttribute] // RVA: 0xDDBC14 Offset: 0xDDBC14 VA: 0xDDBC14
	// RVA: 0x2B17380 Offset: 0x2B17380 VA: 0x2B17380
	public static IntPtr NewObjectArray(int size, IntPtr clazz, IntPtr obj) { }

	[ThreadSafeAttribute] // RVA: 0xDDBC24 Offset: 0xDDBC24 VA: 0xDDBC24
	// RVA: 0x2B173D8 Offset: 0x2B173D8 VA: 0x2B173D8
	public static bool GetBooleanArrayElement(IntPtr array, int index) { }

	[ObsoleteAttribute] // RVA: 0xDDBC34 Offset: 0xDDBC34 VA: 0xDDBC34
	// RVA: 0x2B17428 Offset: 0x2B17428 VA: 0x2B17428
	public static byte GetByteArrayElement(IntPtr array, int index) { }

	[ThreadSafeAttribute] // RVA: 0xDDBC6C Offset: 0xDDBC6C VA: 0xDDBC6C
	// RVA: 0x2B17478 Offset: 0x2B17478 VA: 0x2B17478
	public static sbyte GetSByteArrayElement(IntPtr array, int index) { }

	[ThreadSafeAttribute] // RVA: 0xDDBC7C Offset: 0xDDBC7C VA: 0xDDBC7C
	// RVA: 0x2B174C8 Offset: 0x2B174C8 VA: 0x2B174C8
	public static char GetCharArrayElement(IntPtr array, int index) { }

	[ThreadSafeAttribute] // RVA: 0xDDBC8C Offset: 0xDDBC8C VA: 0xDDBC8C
	// RVA: 0x2B17518 Offset: 0x2B17518 VA: 0x2B17518
	public static short GetShortArrayElement(IntPtr array, int index) { }

	[ThreadSafeAttribute] // RVA: 0xDDBC9C Offset: 0xDDBC9C VA: 0xDDBC9C
	// RVA: 0x2B17568 Offset: 0x2B17568 VA: 0x2B17568
	public static int GetIntArrayElement(IntPtr array, int index) { }

	[ThreadSafeAttribute] // RVA: 0xDDBCAC Offset: 0xDDBCAC VA: 0xDDBCAC
	// RVA: 0x2B175B8 Offset: 0x2B175B8 VA: 0x2B175B8
	public static long GetLongArrayElement(IntPtr array, int index) { }

	[ThreadSafeAttribute] // RVA: 0xDDBCBC Offset: 0xDDBCBC VA: 0xDDBCBC
	// RVA: 0x2B17608 Offset: 0x2B17608 VA: 0x2B17608
	public static float GetFloatArrayElement(IntPtr array, int index) { }

	[ThreadSafeAttribute] // RVA: 0xDDBCCC Offset: 0xDDBCCC VA: 0xDDBCCC
	// RVA: 0x2B17658 Offset: 0x2B17658 VA: 0x2B17658
	public static double GetDoubleArrayElement(IntPtr array, int index) { }

	[ThreadSafeAttribute] // RVA: 0xDDBCDC Offset: 0xDDBCDC VA: 0xDDBCDC
	// RVA: 0x2B176A8 Offset: 0x2B176A8 VA: 0x2B176A8
	public static IntPtr GetObjectArrayElement(IntPtr array, int index) { }

	[ObsoleteAttribute] // RVA: 0xDDBCEC Offset: 0xDDBCEC VA: 0xDDBCEC
	// RVA: 0x2B176F8 Offset: 0x2B176F8 VA: 0x2B176F8
	public static void SetBooleanArrayElement(IntPtr array, int index, byte val) { }

	[ThreadSafeAttribute] // RVA: 0xDDBD24 Offset: 0xDDBD24 VA: 0xDDBD24
	// RVA: 0x2B17754 Offset: 0x2B17754 VA: 0x2B17754
	public static void SetBooleanArrayElement(IntPtr array, int index, bool val) { }

	[ObsoleteAttribute] // RVA: 0xDDBD34 Offset: 0xDDBD34 VA: 0xDDBD34
	// RVA: 0x2B177AC Offset: 0x2B177AC VA: 0x2B177AC
	public static void SetByteArrayElement(IntPtr array, int index, sbyte val) { }

	[ThreadSafeAttribute] // RVA: 0xDDBD6C Offset: 0xDDBD6C VA: 0xDDBD6C
	// RVA: 0x2B17804 Offset: 0x2B17804 VA: 0x2B17804
	public static void SetSByteArrayElement(IntPtr array, int index, sbyte val) { }

	[ThreadSafeAttribute] // RVA: 0xDDBD7C Offset: 0xDDBD7C VA: 0xDDBD7C
	// RVA: 0x2B1785C Offset: 0x2B1785C VA: 0x2B1785C
	public static void SetCharArrayElement(IntPtr array, int index, char val) { }

	[ThreadSafeAttribute] // RVA: 0xDDBD8C Offset: 0xDDBD8C VA: 0xDDBD8C
	// RVA: 0x2B178B4 Offset: 0x2B178B4 VA: 0x2B178B4
	public static void SetShortArrayElement(IntPtr array, int index, short val) { }

	[ThreadSafeAttribute] // RVA: 0xDDBD9C Offset: 0xDDBD9C VA: 0xDDBD9C
	// RVA: 0x2B1790C Offset: 0x2B1790C VA: 0x2B1790C
	public static void SetIntArrayElement(IntPtr array, int index, int val) { }

	[ThreadSafeAttribute] // RVA: 0xDDBDAC Offset: 0xDDBDAC VA: 0xDDBDAC
	// RVA: 0x2B17964 Offset: 0x2B17964 VA: 0x2B17964
	public static void SetLongArrayElement(IntPtr array, int index, long val) { }

	[ThreadSafeAttribute] // RVA: 0xDDBDBC Offset: 0xDDBDBC VA: 0xDDBDBC
	// RVA: 0x2B179BC Offset: 0x2B179BC VA: 0x2B179BC
	public static void SetFloatArrayElement(IntPtr array, int index, float val) { }

	[ThreadSafeAttribute] // RVA: 0xDDBDCC Offset: 0xDDBDCC VA: 0xDDBDCC
	// RVA: 0x2B17A1C Offset: 0x2B17A1C VA: 0x2B17A1C
	public static void SetDoubleArrayElement(IntPtr array, int index, double val) { }

	[ThreadSafeAttribute] // RVA: 0xDDBDDC Offset: 0xDDBDDC VA: 0xDDBDDC
	// RVA: 0x2B17A7C Offset: 0x2B17A7C VA: 0x2B17A7C
	public static void SetObjectArrayElement(IntPtr array, int index, IntPtr obj) { }
}

// Namespace: UnityEngine
