// namespace: Firebase
// kind: class
// source: dump.cs lines 338429-338753

internal class AppUtilPINVOKE // TypeDefIndex: 5657
{
	// Fields
	protected static AppUtilPINVOKE.SWIGExceptionHelper swigExceptionHelper; // 0x0
	protected static AppUtilPINVOKE.SWIGStringHelper swigStringHelper; // 0x8

	// Methods

	// RVA: 0x281C628 Offset: 0x281C628 VA: 0x281C628
	private static void .cctor() { }

	// RVA: 0x281C6CC Offset: 0x281C6CC VA: 0x281C6CC
	public static extern void delete_FutureBase(HandleRef jarg1) { }

	// RVA: 0x281C74C Offset: 0x281C74C VA: 0x281C74C
	public static extern int FutureBase_status(HandleRef jarg1) { }

	// RVA: 0x281C7CC Offset: 0x281C7CC VA: 0x281C7CC
	public static extern int FutureBase_error(HandleRef jarg1) { }

	// RVA: 0x281C84C Offset: 0x281C84C VA: 0x281C84C
	public static extern string FutureBase_error_message(HandleRef jarg1) { }

	// RVA: 0x281C8E4 Offset: 0x281C8E4 VA: 0x281C8E4
	public static extern IntPtr new_StringStringMap__SWIG_0() { }

	// RVA: 0x281C958 Offset: 0x281C958 VA: 0x281C958
	public static extern uint StringStringMap_size(HandleRef jarg1) { }

	// RVA: 0x281C9D8 Offset: 0x281C9D8 VA: 0x281C9D8
	public static extern void StringStringMap_Clear(HandleRef jarg1) { }

	// RVA: 0x281CA58 Offset: 0x281CA58 VA: 0x281CA58
	public static extern string StringStringMap_getitem(HandleRef jarg1, string jarg2) { }

	// RVA: 0x281CB14 Offset: 0x281CB14 VA: 0x281CB14
	public static extern void StringStringMap_setitem(HandleRef jarg1, string jarg2, string jarg3) { }

	// RVA: 0x281CBD4 Offset: 0x281CBD4 VA: 0x281CBD4
	public static extern bool StringStringMap_ContainsKey(HandleRef jarg1, string jarg2) { }

	// RVA: 0x281CC84 Offset: 0x281CC84 VA: 0x281CC84
	public static extern void StringStringMap_Add(HandleRef jarg1, string jarg2, string jarg3) { }

	// RVA: 0x281CD44 Offset: 0x281CD44 VA: 0x281CD44
	public static extern bool StringStringMap_Remove(HandleRef jarg1, string jarg2) { }

	// RVA: 0x281CDF4 Offset: 0x281CDF4 VA: 0x281CDF4
	public static extern IntPtr StringStringMap_create_iterator_begin(HandleRef jarg1) { }

	// RVA: 0x281CE74 Offset: 0x281CE74 VA: 0x281CE74
	public static extern string StringStringMap_get_next_key(HandleRef jarg1, IntPtr jarg2) { }

	// RVA: 0x281CF1C Offset: 0x281CF1C VA: 0x281CF1C
	public static extern void StringStringMap_destroy_iterator(HandleRef jarg1, IntPtr jarg2) { }

	// RVA: 0x281CFAC Offset: 0x281CFAC VA: 0x281CFAC
	public static extern void delete_StringStringMap(HandleRef jarg1) { }

	// RVA: 0x281D02C Offset: 0x281D02C VA: 0x281D02C
	public static extern void StringList_Clear(HandleRef jarg1) { }

	// RVA: 0x281D0AC Offset: 0x281D0AC VA: 0x281D0AC
	public static extern void StringList_Add(HandleRef jarg1, string jarg2) { }

	// RVA: 0x281D150 Offset: 0x281D150 VA: 0x281D150
	public static extern uint StringList_size(HandleRef jarg1) { }

	// RVA: 0x281D1D0 Offset: 0x281D1D0 VA: 0x281D1D0
	public static extern IntPtr new_StringList__SWIG_0() { }

	// RVA: 0x281D244 Offset: 0x281D244 VA: 0x281D244
	public static extern string StringList_getitemcopy(HandleRef jarg1, int jarg2) { }

	// RVA: 0x281D2EC Offset: 0x281D2EC VA: 0x281D2EC
	public static extern string StringList_getitem(HandleRef jarg1, int jarg2) { }

	// RVA: 0x281D394 Offset: 0x281D394 VA: 0x281D394
	public static extern void StringList_setitem(HandleRef jarg1, int jarg2, string jarg3) { }

	// RVA: 0x281D43C Offset: 0x281D43C VA: 0x281D43C
	public static extern void StringList_Insert(HandleRef jarg1, int jarg2, string jarg3) { }

	// RVA: 0x281D4E4 Offset: 0x281D4E4 VA: 0x281D4E4
	public static extern void StringList_RemoveAt(HandleRef jarg1, int jarg2) { }

	// RVA: 0x281D574 Offset: 0x281D574 VA: 0x281D574
	public static extern bool StringList_Contains(HandleRef jarg1, string jarg2) { }

	// RVA: 0x281D624 Offset: 0x281D624 VA: 0x281D624
	public static extern int StringList_IndexOf(HandleRef jarg1, string jarg2) { }

	// RVA: 0x281D6D0 Offset: 0x281D6D0 VA: 0x281D6D0
	public static extern bool StringList_Remove(HandleRef jarg1, string jarg2) { }

	// RVA: 0x281D780 Offset: 0x281D780 VA: 0x281D780
	public static extern void delete_StringList(HandleRef jarg1) { }

	// RVA: 0x281D800 Offset: 0x281D800 VA: 0x281D800
	public static extern void CharVector_Clear(HandleRef jarg1) { }

	// RVA: 0x281D880 Offset: 0x281D880 VA: 0x281D880
	public static extern void CharVector_Add(HandleRef jarg1, byte jarg2) { }

	// RVA: 0x281D910 Offset: 0x281D910 VA: 0x281D910
	public static extern uint CharVector_size(HandleRef jarg1) { }

	// RVA: 0x281D990 Offset: 0x281D990 VA: 0x281D990
	public static extern byte CharVector_getitemcopy(HandleRef jarg1, int jarg2) { }

	// RVA: 0x281DA20 Offset: 0x281DA20 VA: 0x281DA20
	public static extern byte CharVector_getitem(HandleRef jarg1, int jarg2) { }

	// RVA: 0x281DAB0 Offset: 0x281DAB0 VA: 0x281DAB0
	public static extern void CharVector_setitem(HandleRef jarg1, int jarg2, byte jarg3) { }

	// RVA: 0x281DB48 Offset: 0x281DB48 VA: 0x281DB48
	public static extern void CharVector_Insert(HandleRef jarg1, int jarg2, byte jarg3) { }

	// RVA: 0x281DBE0 Offset: 0x281DBE0 VA: 0x281DBE0
	public static extern void CharVector_RemoveAt(HandleRef jarg1, int jarg2) { }

	// RVA: 0x281DC70 Offset: 0x281DC70 VA: 0x281DC70
	public static extern bool CharVector_Contains(HandleRef jarg1, byte jarg2) { }

	// RVA: 0x281DD08 Offset: 0x281DD08 VA: 0x281DD08
	public static extern int CharVector_IndexOf(HandleRef jarg1, byte jarg2) { }

	// RVA: 0x281DD98 Offset: 0x281DD98 VA: 0x281DD98
	public static extern bool CharVector_Remove(HandleRef jarg1, byte jarg2) { }

	// RVA: 0x281DE30 Offset: 0x281DE30 VA: 0x281DE30
	public static extern void delete_CharVector(HandleRef jarg1) { }

	// RVA: 0x281DEB0 Offset: 0x281DEB0 VA: 0x281DEB0
	public static extern IntPtr FutureString_SWIG_OnCompletion(HandleRef jarg1, FutureString.SWIG_CompletionDelegate jarg2, int jarg3) { }

	// RVA: 0x281DF4C Offset: 0x281DF4C VA: 0x281DF4C
	public static extern void FutureString_SWIG_FreeCompletionData(HandleRef jarg1, IntPtr jarg2) { }

	// RVA: 0x281DFDC Offset: 0x281DFDC VA: 0x281DFDC
	public static extern string FutureString_GetResult(HandleRef jarg1) { }

	// RVA: 0x281E074 Offset: 0x281E074 VA: 0x281E074
	public static extern void delete_FutureString(HandleRef jarg1) { }

	// RVA: 0x281E0F4 Offset: 0x281E0F4 VA: 0x281E0F4
	public static extern IntPtr FutureVoid_SWIG_OnCompletion(HandleRef jarg1, FutureVoid.SWIG_CompletionDelegate jarg2, int jarg3) { }

	// RVA: 0x281E190 Offset: 0x281E190 VA: 0x281E190
	public static extern void FutureVoid_SWIG_FreeCompletionData(HandleRef jarg1, IntPtr jarg2) { }

	// RVA: 0x281E220 Offset: 0x281E220 VA: 0x281E220
	public static extern void delete_FutureVoid(HandleRef jarg1) { }

	// RVA: 0x281AF90 Offset: 0x281AF90 VA: 0x281AF90
	internal static extern IntPtr new_AppOptionsInternal() { }

	// RVA: 0x281B570 Offset: 0x281B570 VA: 0x281B570
	internal static extern void AppOptionsInternal_SetDatabaseUrlInternal(HandleRef jarg1, string jarg2) { }

	// RVA: 0x281B614 Offset: 0x281B614 VA: 0x281B614
	public static extern void AppOptionsInternal_AppId_set(HandleRef jarg1, string jarg2) { }

	// RVA: 0x281B6B8 Offset: 0x281B6B8 VA: 0x281B6B8
	public static extern void AppOptionsInternal_ApiKey_set(HandleRef jarg1, string jarg2) { }

	// RVA: 0x281B75C Offset: 0x281B75C VA: 0x281B75C
	public static extern void AppOptionsInternal_MessageSenderId_set(HandleRef jarg1, string jarg2) { }

	// RVA: 0x281B800 Offset: 0x281B800 VA: 0x281B800
	public static extern void AppOptionsInternal_StorageBucket_set(HandleRef jarg1, string jarg2) { }

	// RVA: 0x281B8A4 Offset: 0x281B8A4 VA: 0x281B8A4
	public static extern void AppOptionsInternal_ProjectId_set(HandleRef jarg1, string jarg2) { }

	// RVA: 0x281B948 Offset: 0x281B948 VA: 0x281B948
	public static extern void AppOptionsInternal_PackageName_set(HandleRef jarg1, string jarg2) { }

	// RVA: 0x281B3B0 Offset: 0x281B3B0 VA: 0x281B3B0
	internal static extern void delete_AppOptionsInternal(HandleRef jarg1) { }

	// RVA: 0x281E2A0 Offset: 0x281E2A0 VA: 0x281E2A0
	public static extern string FirebaseApp_NameInternal_get(HandleRef jarg1) { }

	// RVA: 0x281E338 Offset: 0x281E338 VA: 0x281E338
	public static extern IntPtr FirebaseApp_CreateInternal__SWIG_0() { }

	// RVA: 0x281E3AC Offset: 0x281E3AC VA: 0x281E3AC
	public static extern IntPtr FirebaseApp_CreateInternal__SWIG_2(HandleRef jarg1, string jarg2) { }

	// RVA: 0x281E458 Offset: 0x281E458 VA: 0x281E458
	internal static extern void FirebaseApp_ReleaseReferenceInternal(HandleRef jarg1) { }

	// RVA: 0x281E4D8 Offset: 0x281E4D8 VA: 0x281E4D8
	internal static extern int FirebaseApp_GetLogLevelInternal() { }

	// RVA: 0x281E54C Offset: 0x281E54C VA: 0x281E54C
	internal static extern void FirebaseApp_RegisterLibraryInternal(string jarg1, string jarg2) { }

	// RVA: 0x281E604 Offset: 0x281E604 VA: 0x281E604
	public static extern void FirebaseApp_AppSetDefaultConfigPath(string jarg1) { }

	// RVA: 0x281E694 Offset: 0x281E694 VA: 0x281E694
	public static extern string FirebaseApp_DefaultName_get() { }

	// RVA: 0x281BA68 Offset: 0x281BA68 VA: 0x281BA68
	public static extern void PollCallbacks() { }

	// RVA: 0x281BB5C Offset: 0x281BB5C VA: 0x281BB5C
	public static extern void AppEnableLogCallback(bool jarg1) { }

	// RVA: 0x281BC60 Offset: 0x281BC60 VA: 0x281BC60
	public static extern void SetEnabledAllAppCallbacks(bool jarg1) { }

	// RVA: 0x281BD74 Offset: 0x281BD74 VA: 0x281BD74
	public static extern void SetEnabledAppCallbackByName(string jarg1, bool jarg2) { }

	// RVA: 0x281BEA0 Offset: 0x281BEA0 VA: 0x281BEA0
	public static extern bool GetEnabledAppCallbackByName(string jarg1) { }

	// RVA: 0x281BFC0 Offset: 0x281BFC0 VA: 0x281BFC0
	public static extern void SetLogFunction(LogUtil.LogMessageDelegate jarg1) { }

	// RVA: 0x281C0C8 Offset: 0x281C0C8 VA: 0x281C0C8
	public static extern int CheckAndroidDependencies() { }

	// RVA: 0x281C1E8 Offset: 0x281C1E8 VA: 0x281C1E8
	public static extern IntPtr FixAndroidDependencies() { }

	// RVA: 0x281C4CC Offset: 0x281C4CC VA: 0x281C4CC
	internal static extern void InitializePlayServicesInternal() { }

	// RVA: 0x281C5B8 Offset: 0x281C5B8 VA: 0x281C5B8
	internal static extern void TerminatePlayServicesInternal() { }

	// RVA: 0x281E720 Offset: 0x281E720 VA: 0x281E720
	public static extern uint VariantVariantMap_size(HandleRef jarg1) { }

	// RVA: 0x281E7A0 Offset: 0x281E7A0 VA: 0x281E7A0
	public static extern void VariantVariantMap_Clear(HandleRef jarg1) { }

	// RVA: 0x281E820 Offset: 0x281E820 VA: 0x281E820
	public static extern IntPtr VariantVariantMap_getitem(HandleRef jarg1, HandleRef jarg2) { }

	// RVA: 0x281E8B0 Offset: 0x281E8B0 VA: 0x281E8B0
	public static extern void VariantVariantMap_setitem(HandleRef jarg1, HandleRef jarg2, HandleRef jarg3) { }

	// RVA: 0x281E948 Offset: 0x281E948 VA: 0x281E948
	public static extern bool VariantVariantMap_ContainsKey(HandleRef jarg1, HandleRef jarg2) { }

	// RVA: 0x281E9E0 Offset: 0x281E9E0 VA: 0x281E9E0
	public static extern void VariantVariantMap_Add(HandleRef jarg1, HandleRef jarg2, HandleRef jarg3) { }

	// RVA: 0x281EA78 Offset: 0x281EA78 VA: 0x281EA78
	public static extern bool VariantVariantMap_Remove(HandleRef jarg1, HandleRef jarg2) { }

	// RVA: 0x281EB10 Offset: 0x281EB10 VA: 0x281EB10
	public static extern IntPtr VariantVariantMap_create_iterator_begin(HandleRef jarg1) { }

	// RVA: 0x281EB90 Offset: 0x281EB90 VA: 0x281EB90
	public static extern IntPtr VariantVariantMap_get_next_key(HandleRef jarg1, IntPtr jarg2) { }

	// RVA: 0x281EC20 Offset: 0x281EC20 VA: 0x281EC20
	public static extern void VariantVariantMap_destroy_iterator(HandleRef jarg1, IntPtr jarg2) { }

	// RVA: 0x281ECB0 Offset: 0x281ECB0 VA: 0x281ECB0
	public static extern void delete_VariantVariantMap(HandleRef jarg1) { }

	// RVA: 0x281ED30 Offset: 0x281ED30 VA: 0x281ED30
	public static extern uint VariantList_size(HandleRef jarg1) { }

	// RVA: 0x281EDB0 Offset: 0x281EDB0 VA: 0x281EDB0
	public static extern IntPtr VariantList_getitem(HandleRef jarg1, int jarg2) { }

	// RVA: 0x281EE40 Offset: 0x281EE40 VA: 0x281EE40
	public static extern void delete_VariantList(HandleRef jarg1) { }

	// RVA: 0x281EEC0 Offset: 0x281EEC0 VA: 0x281EEC0
	public static extern void delete_Variant(HandleRef jarg1) { }

	// RVA: 0x281EF40 Offset: 0x281EF40 VA: 0x281EF40
	public static extern int Variant_type(HandleRef jarg1) { }

	// RVA: 0x281EFC0 Offset: 0x281EFC0 VA: 0x281EFC0
	public static extern bool Variant_is_string(HandleRef jarg1) { }

	// RVA: 0x281F048 Offset: 0x281F048 VA: 0x281F048
	public static extern bool Variant_is_fundamental_type(HandleRef jarg1) { }

	// RVA: 0x281F0D0 Offset: 0x281F0D0 VA: 0x281F0D0
	public static extern IntPtr Variant_AsString(HandleRef jarg1) { }

	// RVA: 0x281F150 Offset: 0x281F150 VA: 0x281F150
	public static extern uint Variant_blob_size(HandleRef jarg1) { }

	// RVA: 0x281F1D0 Offset: 0x281F1D0 VA: 0x281F1D0
	public static extern IntPtr Variant_vector__SWIG_0(HandleRef jarg1) { }

	// RVA: 0x281F250 Offset: 0x281F250 VA: 0x281F250
	public static extern IntPtr Variant_map__SWIG_0(HandleRef jarg1) { }

	// RVA: 0x281F2D0 Offset: 0x281F2D0 VA: 0x281F2D0
	public static extern long Variant_int64_value(HandleRef jarg1) { }

	// RVA: 0x281F350 Offset: 0x281F350 VA: 0x281F350
	public static extern double Variant_double_value(HandleRef jarg1) { }

	// RVA: 0x281F3D0 Offset: 0x281F3D0 VA: 0x281F3D0
	public static extern bool Variant_bool_value(HandleRef jarg1) { }

	// RVA: 0x281F458 Offset: 0x281F458 VA: 0x281F458
	public static extern string Variant_string_value(HandleRef jarg1) { }

	// RVA: 0x281F4F0 Offset: 0x281F4F0 VA: 0x281F4F0
	public static extern IntPtr Variant_untyped_mutable_blob_data(HandleRef jarg1) { }

	// RVA: 0x281F570 Offset: 0x281F570 VA: 0x281F570
	public static extern IntPtr FutureString_SWIGUpcast(IntPtr jarg1) { }

	// RVA: 0x281F5F0 Offset: 0x281F5F0 VA: 0x281F5F0
	public static extern IntPtr FutureVoid_SWIGUpcast(IntPtr jarg1) { }
}

// Namespace: 
