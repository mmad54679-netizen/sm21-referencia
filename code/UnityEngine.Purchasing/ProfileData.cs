// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 400841-401116

internal class ProfileData // TypeDefIndex: 7342
{
	// Fields
	private IUtil m_Util; // 0x10
	private static ProfileData ProfileInstance; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xE24A84 Offset: 0xE24A84 VA: 0xE24A84
	private string <AppId>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE24A94 Offset: 0xE24A94 VA: 0xE24A94
	private string <UserId>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE24AA4 Offset: 0xE24AA4 VA: 0xE24AA4
	private ulong <SessionId>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE24AB4 Offset: 0xE24AB4 VA: 0xE24AB4
	private string <Platform>k__BackingField; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE24AC4 Offset: 0xE24AC4 VA: 0xE24AC4
	private int <PlatformId>k__BackingField; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xE24AD4 Offset: 0xE24AD4 VA: 0xE24AD4
	private string <SdkVer>k__BackingField; // 0x40
	[CompilerGeneratedAttribute] // RVA: 0xE24AE4 Offset: 0xE24AE4 VA: 0xE24AE4
	private string <OsVer>k__BackingField; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xE24AF4 Offset: 0xE24AF4 VA: 0xE24AF4
	private int <ScreenWidth>k__BackingField; // 0x50
	[CompilerGeneratedAttribute] // RVA: 0xE24B04 Offset: 0xE24B04 VA: 0xE24B04
	private int <ScreenHeight>k__BackingField; // 0x54
	[CompilerGeneratedAttribute] // RVA: 0xE24B14 Offset: 0xE24B14 VA: 0xE24B14
	private float <ScreenDpi>k__BackingField; // 0x58
	[CompilerGeneratedAttribute] // RVA: 0xE24B24 Offset: 0xE24B24 VA: 0xE24B24
	private string <ScreenOrientation>k__BackingField; // 0x60
	[CompilerGeneratedAttribute] // RVA: 0xE24B34 Offset: 0xE24B34 VA: 0xE24B34
	private string <DeviceId>k__BackingField; // 0x68
	[CompilerGeneratedAttribute] // RVA: 0xE24B44 Offset: 0xE24B44 VA: 0xE24B44
	private string <BuildGUID>k__BackingField; // 0x70
	[CompilerGeneratedAttribute] // RVA: 0xE24B54 Offset: 0xE24B54 VA: 0xE24B54
	private string <IapVer>k__BackingField; // 0x78
	[CompilerGeneratedAttribute] // RVA: 0xE24B64 Offset: 0xE24B64 VA: 0xE24B64
	private string <AdsGamerToken>k__BackingField; // 0x80
	[CompilerGeneratedAttribute] // RVA: 0xE24B74 Offset: 0xE24B74 VA: 0xE24B74
	private Nullable<bool> <TrackingOptOut>k__BackingField; // 0x88
	[CompilerGeneratedAttribute] // RVA: 0xE24B84 Offset: 0xE24B84 VA: 0xE24B84
	private Nullable<int> <AdsABGroup>k__BackingField; // 0x8C
	[CompilerGeneratedAttribute] // RVA: 0xE24B94 Offset: 0xE24B94 VA: 0xE24B94
	private string <AdsGameId>k__BackingField; // 0x98
	[CompilerGeneratedAttribute] // RVA: 0xE24BA4 Offset: 0xE24BA4 VA: 0xE24BA4
	private Nullable<int> <StoreABGroup>k__BackingField; // 0xA0
	[CompilerGeneratedAttribute] // RVA: 0xE24BB4 Offset: 0xE24BB4 VA: 0xE24BB4
	private string <CatalogId>k__BackingField; // 0xA8
	[CompilerGeneratedAttribute] // RVA: 0xE24BC4 Offset: 0xE24BC4 VA: 0xE24BC4
	private string <StoreName>k__BackingField; // 0xB0
	[CompilerGeneratedAttribute] // RVA: 0xE24BD4 Offset: 0xE24BD4 VA: 0xE24BD4
	private string <GameVersion>k__BackingField; // 0xB8
	[CompilerGeneratedAttribute] // RVA: 0xE24BE4 Offset: 0xE24BE4 VA: 0xE24BE4
	private Nullable<bool> <StoreTestEnabled>k__BackingField; // 0xC0

	// Properties
	public string AppId { get; set; }
	public string UserId { get; set; }
	public ulong SessionId { get; set; }
	public string Platform { get; set; }
	public int PlatformId { get; set; }
	public string SdkVer { get; set; }
	public string OsVer { get; set; }
	public int ScreenWidth { get; set; }
	public int ScreenHeight { get; set; }
	public float ScreenDpi { get; set; }
	public string ScreenOrientation { get; set; }
	public string DeviceId { get; set; }
	public string BuildGUID { get; }
	public string IapVer { get; set; }
	public string AdsGamerToken { get; set; }
	public Nullable<bool> TrackingOptOut { get; set; }
	public Nullable<int> AdsABGroup { get; set; }
	public string AdsGameId { get; set; }
	public Nullable<int> StoreABGroup { get; }
	public string CatalogId { get; }
	public string StoreName { get; set; }
	public string GameVersion { get; set; }
	public Nullable<bool> StoreTestEnabled { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE24F04 Offset: 0xE24F04 VA: 0xE24F04
	// RVA: 0x1BAAA48 Offset: 0x1BAAA48 VA: 0x1BAAA48
	public string get_AppId() { }

	[CompilerGeneratedAttribute] // RVA: 0xE24F14 Offset: 0xE24F14 VA: 0xE24F14
	// RVA: 0x1BAAA50 Offset: 0x1BAAA50 VA: 0x1BAAA50
	internal void set_AppId(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE24F24 Offset: 0xE24F24 VA: 0xE24F24
	// RVA: 0x1BAAA58 Offset: 0x1BAAA58 VA: 0x1BAAA58
	public string get_UserId() { }

	[CompilerGeneratedAttribute] // RVA: 0xE24F34 Offset: 0xE24F34 VA: 0xE24F34
	// RVA: 0x1BAAA60 Offset: 0x1BAAA60 VA: 0x1BAAA60
	internal void set_UserId(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE24F44 Offset: 0xE24F44 VA: 0xE24F44
	// RVA: 0x1BAAA68 Offset: 0x1BAAA68 VA: 0x1BAAA68
	public ulong get_SessionId() { }

	[CompilerGeneratedAttribute] // RVA: 0xE24F54 Offset: 0xE24F54 VA: 0xE24F54
	// RVA: 0x1BAAA70 Offset: 0x1BAAA70 VA: 0x1BAAA70
	internal void set_SessionId(ulong value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE24F64 Offset: 0xE24F64 VA: 0xE24F64
	// RVA: 0x1BAAA78 Offset: 0x1BAAA78 VA: 0x1BAAA78
	public string get_Platform() { }

	[CompilerGeneratedAttribute] // RVA: 0xE24F74 Offset: 0xE24F74 VA: 0xE24F74
	// RVA: 0x1BAAA80 Offset: 0x1BAAA80 VA: 0x1BAAA80
	internal void set_Platform(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE24F84 Offset: 0xE24F84 VA: 0xE24F84
	// RVA: 0x1BAAA88 Offset: 0x1BAAA88 VA: 0x1BAAA88
	public int get_PlatformId() { }

	[CompilerGeneratedAttribute] // RVA: 0xE24F94 Offset: 0xE24F94 VA: 0xE24F94
	// RVA: 0x1BAAA90 Offset: 0x1BAAA90 VA: 0x1BAAA90
	internal void set_PlatformId(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE24FA4 Offset: 0xE24FA4 VA: 0xE24FA4
	// RVA: 0x1BAAA98 Offset: 0x1BAAA98 VA: 0x1BAAA98
	public string get_SdkVer() { }

	[CompilerGeneratedAttribute] // RVA: 0xE24FB4 Offset: 0xE24FB4 VA: 0xE24FB4
	// RVA: 0x1BAAAA0 Offset: 0x1BAAAA0 VA: 0x1BAAAA0
	internal void set_SdkVer(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE24FC4 Offset: 0xE24FC4 VA: 0xE24FC4
	// RVA: 0x1BAAAA8 Offset: 0x1BAAAA8 VA: 0x1BAAAA8
	public string get_OsVer() { }

	[CompilerGeneratedAttribute] // RVA: 0xE24FD4 Offset: 0xE24FD4 VA: 0xE24FD4
	// RVA: 0x1BAAAB0 Offset: 0x1BAAAB0 VA: 0x1BAAAB0
	internal void set_OsVer(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE24FE4 Offset: 0xE24FE4 VA: 0xE24FE4
	// RVA: 0x1BAAAB8 Offset: 0x1BAAAB8 VA: 0x1BAAAB8
	public int get_ScreenWidth() { }

	[CompilerGeneratedAttribute] // RVA: 0xE24FF4 Offset: 0xE24FF4 VA: 0xE24FF4
	// RVA: 0x1BAAAC0 Offset: 0x1BAAAC0 VA: 0x1BAAAC0
	internal void set_ScreenWidth(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE25004 Offset: 0xE25004 VA: 0xE25004
	// RVA: 0x1BAAAC8 Offset: 0x1BAAAC8 VA: 0x1BAAAC8
	public int get_ScreenHeight() { }

	[CompilerGeneratedAttribute] // RVA: 0xE25014 Offset: 0xE25014 VA: 0xE25014
	// RVA: 0x1BAAAD0 Offset: 0x1BAAAD0 VA: 0x1BAAAD0
	internal void set_ScreenHeight(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE25024 Offset: 0xE25024 VA: 0xE25024
	// RVA: 0x1BAAAD8 Offset: 0x1BAAAD8 VA: 0x1BAAAD8
	public float get_ScreenDpi() { }

	[CompilerGeneratedAttribute] // RVA: 0xE25034 Offset: 0xE25034 VA: 0xE25034
	// RVA: 0x1BAAAE0 Offset: 0x1BAAAE0 VA: 0x1BAAAE0
	internal void set_ScreenDpi(float value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE25044 Offset: 0xE25044 VA: 0xE25044
	// RVA: 0x1BAAAE8 Offset: 0x1BAAAE8 VA: 0x1BAAAE8
	public string get_ScreenOrientation() { }

	[CompilerGeneratedAttribute] // RVA: 0xE25054 Offset: 0xE25054 VA: 0xE25054
	// RVA: 0x1BAAAF0 Offset: 0x1BAAAF0 VA: 0x1BAAAF0
	internal void set_ScreenOrientation(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE25064 Offset: 0xE25064 VA: 0xE25064
	// RVA: 0x1BAAAF8 Offset: 0x1BAAAF8 VA: 0x1BAAAF8
	public string get_DeviceId() { }

	[CompilerGeneratedAttribute] // RVA: 0xE25074 Offset: 0xE25074 VA: 0xE25074
	// RVA: 0x1BAAB00 Offset: 0x1BAAB00 VA: 0x1BAAB00
	internal void set_DeviceId(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE25084 Offset: 0xE25084 VA: 0xE25084
	// RVA: 0x1BAAB08 Offset: 0x1BAAB08 VA: 0x1BAAB08
	public string get_BuildGUID() { }

	[CompilerGeneratedAttribute] // RVA: 0xE25094 Offset: 0xE25094 VA: 0xE25094
	// RVA: 0x1BAAB10 Offset: 0x1BAAB10 VA: 0x1BAAB10
	public string get_IapVer() { }

	[CompilerGeneratedAttribute] // RVA: 0xE250A4 Offset: 0xE250A4 VA: 0xE250A4
	// RVA: 0x1BAAB18 Offset: 0x1BAAB18 VA: 0x1BAAB18
	internal void set_IapVer(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE250B4 Offset: 0xE250B4 VA: 0xE250B4
	// RVA: 0x1BAAB20 Offset: 0x1BAAB20 VA: 0x1BAAB20
	public string get_AdsGamerToken() { }

	[CompilerGeneratedAttribute] // RVA: 0xE250C4 Offset: 0xE250C4 VA: 0xE250C4
	// RVA: 0x1BAAB28 Offset: 0x1BAAB28 VA: 0x1BAAB28
	internal void set_AdsGamerToken(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE250D4 Offset: 0xE250D4 VA: 0xE250D4
	// RVA: 0x1BAAB30 Offset: 0x1BAAB30 VA: 0x1BAAB30
	public Nullable<bool> get_TrackingOptOut() { }

	[CompilerGeneratedAttribute] // RVA: 0xE250E4 Offset: 0xE250E4 VA: 0xE250E4
	// RVA: 0x1BAAB38 Offset: 0x1BAAB38 VA: 0x1BAAB38
	internal void set_TrackingOptOut(Nullable<bool> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE250F4 Offset: 0xE250F4 VA: 0xE250F4
	// RVA: 0x1BAAB40 Offset: 0x1BAAB40 VA: 0x1BAAB40
	public Nullable<int> get_AdsABGroup() { }

	[CompilerGeneratedAttribute] // RVA: 0xE25104 Offset: 0xE25104 VA: 0xE25104
	// RVA: 0x1BAAB48 Offset: 0x1BAAB48 VA: 0x1BAAB48
	internal void set_AdsABGroup(Nullable<int> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE25114 Offset: 0xE25114 VA: 0xE25114
	// RVA: 0x1BAAB50 Offset: 0x1BAAB50 VA: 0x1BAAB50
	public string get_AdsGameId() { }

	[CompilerGeneratedAttribute] // RVA: 0xE25124 Offset: 0xE25124 VA: 0xE25124
	// RVA: 0x1BAAB58 Offset: 0x1BAAB58 VA: 0x1BAAB58
	internal void set_AdsGameId(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE25134 Offset: 0xE25134 VA: 0xE25134
	// RVA: 0x1BAAB60 Offset: 0x1BAAB60 VA: 0x1BAAB60
	public Nullable<int> get_StoreABGroup() { }

	[CompilerGeneratedAttribute] // RVA: 0xE25144 Offset: 0xE25144 VA: 0xE25144
	// RVA: 0x1BAAB68 Offset: 0x1BAAB68 VA: 0x1BAAB68
	public string get_CatalogId() { }

	[CompilerGeneratedAttribute] // RVA: 0xE25154 Offset: 0xE25154 VA: 0xE25154
	// RVA: 0x1BAAB70 Offset: 0x1BAAB70 VA: 0x1BAAB70
	public string get_StoreName() { }

	[CompilerGeneratedAttribute] // RVA: 0xE25164 Offset: 0xE25164 VA: 0xE25164
	// RVA: 0x1BAAB78 Offset: 0x1BAAB78 VA: 0x1BAAB78
	internal void set_StoreName(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE25174 Offset: 0xE25174 VA: 0xE25174
	// RVA: 0x1BAAB80 Offset: 0x1BAAB80 VA: 0x1BAAB80
	public string get_GameVersion() { }

	[CompilerGeneratedAttribute] // RVA: 0xE25184 Offset: 0xE25184 VA: 0xE25184
	// RVA: 0x1BAAB88 Offset: 0x1BAAB88 VA: 0x1BAAB88
	internal void set_GameVersion(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE25194 Offset: 0xE25194 VA: 0xE25194
	// RVA: 0x1BAAB90 Offset: 0x1BAAB90 VA: 0x1BAAB90
	public Nullable<bool> get_StoreTestEnabled() { }

	// RVA: 0x1BAAB98 Offset: 0x1BAAB98 VA: 0x1BAAB98
	private void .ctor(IUtil util) { }

	// RVA: 0x1B9BEC8 Offset: 0x1B9BEC8 VA: 0x1B9BEC8
	internal Dictionary<string, object> GetProfileDict() { }

	// RVA: 0x1BAB194 Offset: 0x1BAB194 VA: 0x1BAB194
	internal Dictionary<string, object> GetProfileIds() { }

	// RVA: 0x1B9BE3C Offset: 0x1B9BE3C VA: 0x1B9BE3C
	internal static ProfileData Instance(IUtil util) { }

	// RVA: 0x1BAB284 Offset: 0x1BAB284 VA: 0x1BAB284
	internal void SetGamerToken(string gamerToken) { }

	// RVA: 0x1BAB2B8 Offset: 0x1BAB2B8 VA: 0x1BAB2B8
	internal void SetTrackingOptOut(Nullable<bool> trackingOptOut) { }

	// RVA: 0x1BAB314 Offset: 0x1BAB314 VA: 0x1BAB314
	internal void SetGameId(string gameid) { }

	// RVA: 0x1BAB348 Offset: 0x1BAB348 VA: 0x1BAB348
	internal void SetABGroup(Nullable<int> abgroup) { }

	// RVA: 0x1BA6474 Offset: 0x1BA6474 VA: 0x1BA6474
	internal void SetStoreName(string storename) { }
}

// Namespace: UnityEngine.Purchasing
