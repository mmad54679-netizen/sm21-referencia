// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 401169-401318

public class StandardPurchasingModule : AbstractPurchasingModule, IAndroidStoreSelection, IStoreConfiguration // TypeDefIndex: 7344
{
	// Fields
	private AppStore m_AppStorePlatform; // 0x18
	private INativeStoreProvider m_NativeStoreProvider; // 0x20
	private RuntimePlatform m_RuntimePlatform; // 0x28
	private bool m_UseCloudCatalog; // 0x2C
	[CompilerGeneratedAttribute] // RVA: 0xE24BF4 Offset: 0xE24BF4 VA: 0xE24BF4
	private string <m_persistentDataPath>k__BackingField; // 0x30
	private static StandardPurchasingModule ModuleInstance; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xE24C04 Offset: 0xE24C04 VA: 0xE24C04
	private IUtil <util>k__BackingField; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xE24C14 Offset: 0xE24C14 VA: 0xE24C14
	private ILogger <logger>k__BackingField; // 0x40
	[CompilerGeneratedAttribute] // RVA: 0xE24C24 Offset: 0xE24C24 VA: 0xE24C24
	private IAsyncWebUtil <webUtil>k__BackingField; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xE24C34 Offset: 0xE24C34 VA: 0xE24C34
	private StandardPurchasingModule.StoreInstance <storeInstance>k__BackingField; // 0x50
	private static Dictionary<AppStore, string> AndroidStoreNameMap; // 0x8
	private CloudCatalogImpl m_CloudCatalog; // 0x58
	[CompilerGeneratedAttribute] // RVA: 0xE24C44 Offset: 0xE24C44 VA: 0xE24C44
	private FakeStoreUIMode <useFakeStoreUIMode>k__BackingField; // 0x60
	[CompilerGeneratedAttribute] // RVA: 0xE24C54 Offset: 0xE24C54 VA: 0xE24C54
	private bool <useFakeStoreAlways>k__BackingField; // 0x64
	private WinRTStore windowsStore; // 0x68

	// Properties
	private string m_persistentDataPath { get; set; }
	internal IUtil util { get; set; }
	internal ILogger logger { get; set; }
	internal IAsyncWebUtil webUtil { get; set; }
	internal StandardPurchasingModule.StoreInstance storeInstance { get; set; }
	public FakeStoreUIMode useFakeStoreUIMode { get; set; }
	public bool useFakeStoreAlways { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE251F4 Offset: 0xE251F4 VA: 0xE251F4
	// RVA: 0x1BAF320 Offset: 0x1BAF320 VA: 0x1BAF320
	private string get_m_persistentDataPath() { }

	[CompilerGeneratedAttribute] // RVA: 0xE25204 Offset: 0xE25204 VA: 0xE25204
	// RVA: 0x1BAF328 Offset: 0x1BAF328 VA: 0x1BAF328
	private void set_m_persistentDataPath(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE25214 Offset: 0xE25214 VA: 0xE25214
	// RVA: 0x1BAF330 Offset: 0x1BAF330 VA: 0x1BAF330
	internal IUtil get_util() { }

	[CompilerGeneratedAttribute] // RVA: 0xE25224 Offset: 0xE25224 VA: 0xE25224
	// RVA: 0x1BAF338 Offset: 0x1BAF338 VA: 0x1BAF338
	private void set_util(IUtil value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE25234 Offset: 0xE25234 VA: 0xE25234
	// RVA: 0x1BAF340 Offset: 0x1BAF340 VA: 0x1BAF340
	internal ILogger get_logger() { }

	[CompilerGeneratedAttribute] // RVA: 0xE25244 Offset: 0xE25244 VA: 0xE25244
	// RVA: 0x1BAF348 Offset: 0x1BAF348 VA: 0x1BAF348
	private void set_logger(ILogger value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE25254 Offset: 0xE25254 VA: 0xE25254
	// RVA: 0x1BAF350 Offset: 0x1BAF350 VA: 0x1BAF350
	internal IAsyncWebUtil get_webUtil() { }

	[CompilerGeneratedAttribute] // RVA: 0xE25264 Offset: 0xE25264 VA: 0xE25264
	// RVA: 0x1BAF358 Offset: 0x1BAF358 VA: 0x1BAF358
	private void set_webUtil(IAsyncWebUtil value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE25274 Offset: 0xE25274 VA: 0xE25274
	// RVA: 0x1BAF360 Offset: 0x1BAF360 VA: 0x1BAF360
	internal StandardPurchasingModule.StoreInstance get_storeInstance() { }

	[CompilerGeneratedAttribute] // RVA: 0xE25284 Offset: 0xE25284 VA: 0xE25284
	// RVA: 0x1BAF368 Offset: 0x1BAF368 VA: 0x1BAF368
	private void set_storeInstance(StandardPurchasingModule.StoreInstance value) { }

	// RVA: 0x1BAF370 Offset: 0x1BAF370 VA: 0x1BAF370
	internal void .ctor(IUtil util, IAsyncWebUtil webUtil, ILogger logger, INativeStoreProvider nativeStoreProvider, RuntimePlatform platform, AppStore android, bool useCloudCatalog, string persistentDataPath) { }

	[CompilerGeneratedAttribute] // RVA: 0xE25294 Offset: 0xE25294 VA: 0xE25294
	// RVA: 0x1BAF43C Offset: 0x1BAF43C VA: 0x1BAF43C
	public FakeStoreUIMode get_useFakeStoreUIMode() { }

	[CompilerGeneratedAttribute] // RVA: 0xE252A4 Offset: 0xE252A4 VA: 0xE252A4
	// RVA: 0x1BAF444 Offset: 0x1BAF444 VA: 0x1BAF444
	public void set_useFakeStoreUIMode(FakeStoreUIMode value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE252B4 Offset: 0xE252B4 VA: 0xE252B4
	// RVA: 0x1BAF44C Offset: 0x1BAF44C VA: 0x1BAF44C
	public bool get_useFakeStoreAlways() { }

	[CompilerGeneratedAttribute] // RVA: 0xE252C4 Offset: 0xE252C4 VA: 0xE252C4
	// RVA: 0x1BAF454 Offset: 0x1BAF454 VA: 0x1BAF454
	public void set_useFakeStoreAlways(bool value) { }

	// RVA: 0x1BAF460 Offset: 0x1BAF460 VA: 0x1BAF460
	public static StandardPurchasingModule Instance() { }

	// RVA: 0x1BAF4C0 Offset: 0x1BAF4C0 VA: 0x1BAF4C0
	public static StandardPurchasingModule Instance(AppStore androidStore) { }

	// RVA: 0x1BAF7F8 Offset: 0x1BAF7F8 VA: 0x1BAF7F8 Slot: 5
	public override void Configure() { }

	// RVA: 0x1BAFE60 Offset: 0x1BAFE60 VA: 0x1BAFE60
	private StandardPurchasingModule.StoreInstance InstantiateStore() { }

	// RVA: 0x1BB0304 Offset: 0x1BB0304 VA: 0x1BB0304
	private IStore InstantiateAndroid() { }

	// RVA: 0x1BB04F0 Offset: 0x1BB04F0 VA: 0x1BB04F0
	private IStore InstantiateGoogleStore() { }

	// RVA: 0x1BB0A10 Offset: 0x1BB0A10 VA: 0x1BB0A10
	private void BindGoogleExtension(GooglePlayStoreExtensions googlePlayStoreExtensions) { }

	// RVA: 0x1BB0924 Offset: 0x1BB0924 VA: 0x1BB0924
	private static GooglePlayStoreExtensions BuildGooglePlayStoreExtensions(IGooglePlayStoreService googlePlayStoreService, IGooglePlayStoreFinishTransactionService googlePlayStoreFinishTransactionService, IGooglePurchaseCallback googlePurchaseCallback) { }

	// RVA: 0x1BB0750 Offset: 0x1BB0750 VA: 0x1BB0750
	private static IGooglePlayStoreService BuildGooglePlayStoreServiceAar(IGooglePurchaseCallback googlePurchaseCallback) { }

	// RVA: 0x1BB0240 Offset: 0x1BB0240 VA: 0x1BB0240
	private IStore InstantiateUDP() { }

	// RVA: 0x1BB0720 Offset: 0x1BB0720 VA: 0x1BB0720
	private IStore InstantiateAndroidHelper(JSONStore store) { }

	// RVA: 0x1BB0A70 Offset: 0x1BB0A70 VA: 0x1BB0A70
	private INativeStore GetAndroidNativeStore(JSONStore store) { }

	// RVA: 0x1BB0130 Offset: 0x1BB0130 VA: 0x1BB0130
	private IStore InstantiateApple() { }

	// RVA: 0x1BB03A8 Offset: 0x1BB03A8 VA: 0x1BB03A8
	private IStore instantiateWindowsStore() { }

	// RVA: 0x1BB009C Offset: 0x1BB009C VA: 0x1BB009C
	private IStore InstantiateFakeStore() { }

	// RVA: 0x1BB0B50 Offset: 0x1BB0B50 VA: 0x1BB0B50
	private static void .cctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE252D4 Offset: 0xE252D4 VA: 0xE252D4
	// RVA: 0x1BB0C60 Offset: 0x1BB0C60 VA: 0x1BB0C60
	private void <Configure>b__49_0(Action<HashSet<ProductDefinition>> callback) { }
}

// Namespace: 
