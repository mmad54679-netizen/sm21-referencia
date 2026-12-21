// namespace: System
// kind: class
// source: dump.cs lines 52531-52819

public sealed class TimeZoneInfo : IEquatable<TimeZoneInfo>, ISerializable, IDeserializationCallback // TypeDefIndex: 314
{
	// Fields
	private TimeSpan baseUtcOffset; // 0x10
	private string daylightDisplayName; // 0x18
	private string displayName; // 0x20
	private string id; // 0x28
	private static TimeZoneInfo local; // 0x0
	private List<KeyValuePair<DateTime, TimeType>> transitions; // 0x30
	private static bool readlinkNotFound; // 0x8
	private string standardDisplayName; // 0x38
	private bool supportsDaylightSavingTime; // 0x40
	private static TimeZoneInfo utc; // 0x10
	private static string timeZoneDirectory; // 0x18
	private TimeZoneInfo.AdjustmentRule[] adjustmentRules; // 0x48
	private static RegistryKey timeZoneKey; // 0x20
	private static RegistryKey localZoneKey; // 0x28
	private static ReadOnlyCollection<TimeZoneInfo> systemTimeZones; // 0x30

	// Properties
	public TimeSpan BaseUtcOffset { get; }
	public string DisplayName { get; }
	public string Id { get; }
	public static TimeZoneInfo Local { get; }
	public bool SupportsDaylightSavingTime { get; }
	public static TimeZoneInfo Utc { get; }
	private static string TimeZoneDirectory { get; }
	private static bool IsWindows { get; }
	private static RegistryKey TimeZoneKey { get; }
	private static RegistryKey LocalZoneKey { get; }

	// Methods

	// RVA: 0x19BFAB8 Offset: 0x19BFAB8 VA: 0x19BFAB8
	internal static bool UtcOffsetOutOfRange(TimeSpan offset) { }

	// RVA: 0x19BFAE8 Offset: 0x19BFAE8 VA: 0x19BFAE8
	private static List<TimeZoneInfo.AdjustmentRule> CreateAdjustmentRule(int year, out long[] data, out string[] names, string standardNameCurrentYear, string daylightNameCurrentYear) { }

	// RVA: 0x19C01E0 Offset: 0x19C01E0 VA: 0x19C01E0
	private static TimeZoneInfo CreateLocalUnity() { }

	// RVA: 0x19C0674 Offset: 0x19C0674 VA: 0x19C0674
	internal static extern uint EnumDynamicTimeZoneInformation(uint dwIndex, out TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION lpTimeZoneInformation) { }

	// RVA: 0x19C0758 Offset: 0x19C0758 VA: 0x19C0758
	internal static extern uint GetDynamicTimeZoneInformation(out TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION pTimeZoneInformation) { }

	// RVA: 0x19C082C Offset: 0x19C082C VA: 0x19C082C
	internal static extern uint GetDynamicTimeZoneInformationWin32(out TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION pTimeZoneInformation) { }

	// RVA: 0x19C0900 Offset: 0x19C0900 VA: 0x19C0900
	internal static extern uint GetDynamicTimeZoneInformationEffectiveYears(ref TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION lpTimeZoneInformation, out uint FirstYear, out uint LastYear) { }

	// RVA: 0x19C09F8 Offset: 0x19C09F8 VA: 0x19C09F8
	internal static extern bool GetTimeZoneInformationForYear(ushort wYear, ref TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION pdtzi, out TimeZoneInfo.TIME_ZONE_INFORMATION ptzi) { }

	// RVA: 0x19C0B38 Offset: 0x19C0B38 VA: 0x19C0B38
	internal static TimeZoneInfo.AdjustmentRule CreateAdjustmentRuleFromTimeZoneInformation(ref TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION timeZoneInformation, DateTime startDate, DateTime endDate, int defaultBaseUtcOffset) { }

	// RVA: 0x19C0DCC Offset: 0x19C0DCC VA: 0x19C0DCC
	private static bool TransitionTimeFromTimeZoneInformation(TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION timeZoneInformation, out TimeZoneInfo.TransitionTime transitionTime, bool readStartDate) { }

	// RVA: 0x19C0F60 Offset: 0x19C0F60 VA: 0x19C0F60
	internal static TimeZoneInfo TryCreateTimeZone(TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION timeZoneInformation) { }

	// RVA: 0x19C18A8 Offset: 0x19C18A8 VA: 0x19C18A8
	internal static TimeZoneInfo GetLocalTimeZoneInfoWinRTFallback() { }

	// RVA: 0x19C1A44 Offset: 0x19C1A44 VA: 0x19C1A44
	internal static string GetLocalTimeZoneKeyNameWin32Fallback() { }

	// RVA: 0x19C1B54 Offset: 0x19C1B54 VA: 0x19C1B54
	internal static TimeZoneInfo FindSystemTimeZoneByIdWinRTFallback(string id) { }

	// RVA: 0x19C1EC4 Offset: 0x19C1EC4 VA: 0x19C1EC4
	internal static List<TimeZoneInfo> GetSystemTimeZonesWinRTFallback() { }

	// RVA: 0x19C2070 Offset: 0x19C2070 VA: 0x19C2070
	public TimeSpan get_BaseUtcOffset() { }

	// RVA: 0x19C2078 Offset: 0x19C2078 VA: 0x19C2078
	public string get_DisplayName() { }

	// RVA: 0x19C2080 Offset: 0x19C2080 VA: 0x19C2080
	public string get_Id() { }

	// RVA: 0x19C2088 Offset: 0x19C2088 VA: 0x19C2088
	public static TimeZoneInfo get_Local() { }

	// RVA: 0x19C25F4 Offset: 0x19C25F4 VA: 0x19C25F4
	private static extern int readlink(string path, byte[] buffer, int buflen) { }

	// RVA: 0x19C26AC Offset: 0x19C26AC VA: 0x19C26AC
	private static string readlink(string path) { }

	// RVA: 0x19C285C Offset: 0x19C285C VA: 0x19C285C
	private static bool TryGetNameFromPath(string path, out string name) { }

	// RVA: 0x19C2140 Offset: 0x19C2140 VA: 0x19C2140
	private static TimeZoneInfo CreateLocal() { }

	// RVA: 0x19C30BC Offset: 0x19C30BC VA: 0x19C30BC
	private static TimeZoneInfo FindSystemTimeZoneByIdCore(string id) { }

	// RVA: 0x19C3140 Offset: 0x19C3140 VA: 0x19C3140
	private static void GetSystemTimeZonesCore(List<TimeZoneInfo> systemTimeZones) { }

	// RVA: 0x19C3B70 Offset: 0x19C3B70 VA: 0x19C3B70
	public bool get_SupportsDaylightSavingTime() { }

	// RVA: 0x19C19B4 Offset: 0x19C19B4 VA: 0x19C19B4
	public static TimeZoneInfo get_Utc() { }

	// RVA: 0x19C2A94 Offset: 0x19C2A94 VA: 0x19C2A94
	private static string get_TimeZoneDirectory() { }

	// RVA: 0x19C2B00 Offset: 0x19C2B00 VA: 0x19C2B00
	private static bool get_IsWindows() { }

	// RVA: 0x19C2C7C Offset: 0x19C2C7C VA: 0x19C2C7C
	private static string TrimSpecial(string str) { }

	// RVA: 0x19C3A40 Offset: 0x19C3A40 VA: 0x19C3A40
	private static RegistryKey get_TimeZoneKey() { }

	// RVA: 0x19C2B4C Offset: 0x19C2B4C VA: 0x19C2B4C
	private static RegistryKey get_LocalZoneKey() { }

	// RVA: 0x19C3B88 Offset: 0x19C3B88 VA: 0x19C3B88
	private static bool TryAddTicks(DateTime date, long ticks, out DateTime result, DateTimeKind kind = 0) { }

	// RVA: 0x19C3D04 Offset: 0x19C3D04 VA: 0x19C3D04
	public static void ClearCachedData() { }

	// RVA: 0x19C3D68 Offset: 0x19C3D68 VA: 0x19C3D68
	public static DateTime ConvertTime(DateTime dateTime, TimeZoneInfo sourceTimeZone, TimeZoneInfo destinationTimeZone) { }

	// RVA: 0x19C4168 Offset: 0x19C4168 VA: 0x19C4168
	private DateTime ConvertTimeFromUtc(DateTime dateTime) { }

	// RVA: 0x19C40D4 Offset: 0x19C40D4 VA: 0x19C40D4
	public static DateTime ConvertTimeFromUtc(DateTime dateTime, TimeZoneInfo destinationTimeZone) { }

	// RVA: 0x19C42EC Offset: 0x19C42EC VA: 0x19C42EC
	internal static DateTime ConvertTimeToUtc(DateTime dateTime, TimeZoneInfoOptions flags) { }

	// RVA: 0x19C40CC Offset: 0x19C40CC VA: 0x19C40CC
	public static DateTime ConvertTimeToUtc(DateTime dateTime, TimeZoneInfo sourceTimeZone) { }

	// RVA: 0x19C431C Offset: 0x19C431C VA: 0x19C431C
	private static DateTime ConvertTimeToUtc(DateTime dateTime, TimeZoneInfo sourceTimeZone, TimeZoneInfoOptions flags) { }

	// RVA: 0x19C458C Offset: 0x19C458C VA: 0x19C458C
	internal static TimeSpan GetDateTimeNowUtcOffsetFromUtc(DateTime time, out bool isAmbiguousLocalDst) { }

	// RVA: 0x19C3B78 Offset: 0x19C3B78 VA: 0x19C3B78
	public static TimeZoneInfo CreateCustomTimeZone(string id, TimeSpan baseUtcOffset, string displayName, string standardDisplayName) { }

	// RVA: 0x19C4634 Offset: 0x19C4634 VA: 0x19C4634
	public static TimeZoneInfo CreateCustomTimeZone(string id, TimeSpan baseUtcOffset, string displayName, string standardDisplayName, string daylightDisplayName, TimeZoneInfo.AdjustmentRule[] adjustmentRules) { }

	// RVA: 0x19C05C4 Offset: 0x19C05C4 VA: 0x19C05C4
	public static TimeZoneInfo CreateCustomTimeZone(string id, TimeSpan baseUtcOffset, string displayName, string standardDisplayName, string daylightDisplayName, TimeZoneInfo.AdjustmentRule[] adjustmentRules, bool disableDaylightSavingTime) { }

	// RVA: 0x19C463C Offset: 0x19C463C VA: 0x19C463C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x19C46B0 Offset: 0x19C46B0 VA: 0x19C46B0 Slot: 4
	public bool Equals(TimeZoneInfo other) { }

	// RVA: 0x19C2DF0 Offset: 0x19C2DF0 VA: 0x19C2DF0
	public static TimeZoneInfo FindSystemTimeZoneById(string id) { }

	// RVA: 0x19C2F3C Offset: 0x19C2F3C VA: 0x19C2F3C
	private static TimeZoneInfo FindSystemTimeZoneByFileName(string id, string filepath) { }

	// RVA: 0x19C4888 Offset: 0x19C4888 VA: 0x19C4888
	private static TimeZoneInfo FromRegistryKey(string id, RegistryKey key) { }

	// RVA: 0x19C4DB0 Offset: 0x19C4DB0 VA: 0x19C4DB0
	private static void ParseRegTzi(List<TimeZoneInfo.AdjustmentRule> adjustmentRules, int start_year, int end_year, byte[] buffer) { }

	// RVA: 0x19C52E0 Offset: 0x19C52E0 VA: 0x19C52E0
	public TimeZoneInfo.AdjustmentRule[] GetAdjustmentRules() { }

	// RVA: 0x19C5378 Offset: 0x19C5378 VA: 0x19C5378 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x19C541C Offset: 0x19C541C VA: 0x19C541C Slot: 5
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x19C1DF0 Offset: 0x19C1DF0 VA: 0x19C1DF0
	public static ReadOnlyCollection<TimeZoneInfo> GetSystemTimeZones() { }

	// RVA: 0x19C42C8 Offset: 0x19C42C8 VA: 0x19C42C8
	public TimeSpan GetUtcOffset(DateTime dateTime) { }

	// RVA: 0x19C44BC Offset: 0x19C44BC VA: 0x19C44BC
	private TimeSpan GetUtcOffset(DateTime dateTime, out bool isDST) { }

	// RVA: 0x19C5588 Offset: 0x19C5588 VA: 0x19C5588
	private static TimeSpan GetUtcOffsetHelper(DateTime dateTime, TimeZoneInfo tz, out bool isDST) { }

	// RVA: 0x19C4700 Offset: 0x19C4700 VA: 0x19C4700
	public bool HasSameRules(TimeZoneInfo other) { }

	// RVA: 0x19C5C9C Offset: 0x19C5C9C VA: 0x19C5C9C
	public bool IsAmbiguousTime(DateTime dateTime) { }

	// RVA: 0x19C5BFC Offset: 0x19C5BFC VA: 0x19C5BFC
	private bool IsInDST(TimeZoneInfo.AdjustmentRule rule, DateTime dateTime) { }

	// RVA: 0x19C604C Offset: 0x19C604C VA: 0x19C604C
	private bool IsInDSTForYear(TimeZoneInfo.AdjustmentRule rule, DateTime dateTime, int year) { }

	// RVA: 0x19C3F78 Offset: 0x19C3F78 VA: 0x19C3F78
	public bool IsInvalidTime(DateTime dateTime) { }

	// RVA: 0x19C6284 Offset: 0x19C6284 VA: 0x19C6284 Slot: 6
	private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	// RVA: 0x19C6380 Offset: 0x19C6380 VA: 0x19C6380
	private static void Validate(string id, TimeSpan baseUtcOffset, TimeZoneInfo.AdjustmentRule[] adjustmentRules) { }

	// RVA: 0x19C67B0 Offset: 0x19C67B0 VA: 0x19C67B0 Slot: 3
	public override string ToString() { }

	// RVA: 0x19C67B8 Offset: 0x19C67B8 VA: 0x19C67B8
	private void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x19C13F8 Offset: 0x19C13F8 VA: 0x19C13F8
	private void .ctor(string id, TimeSpan baseUtcOffset, string displayName, string standardDisplayName, string daylightDisplayName, TimeZoneInfo.AdjustmentRule[] adjustmentRules, bool disableDaylightSavingTime) { }

	// RVA: 0x19C5A40 Offset: 0x19C5A40 VA: 0x19C5A40
	private TimeZoneInfo.AdjustmentRule GetApplicableRule(DateTime dateTime) { }

	// RVA: 0x19C5820 Offset: 0x19C5820 VA: 0x19C5820
	private bool TryGetTransitionOffset(DateTime dateTime, out TimeSpan offset, out bool isDst) { }

	// RVA: 0x19C5E88 Offset: 0x19C5E88 VA: 0x19C5E88
	private static DateTime TransitionPoint(TimeZoneInfo.TransitionTime transition, int year) { }

	// RVA: 0x19C519C Offset: 0x19C519C VA: 0x19C519C
	private static TimeZoneInfo.AdjustmentRule[] ValidateRules(List<TimeZoneInfo.AdjustmentRule> adjustmentRules) { }

	// RVA: 0x19C4BFC Offset: 0x19C4BFC VA: 0x19C4BFC
	private static TimeZoneInfo BuildFromStream(string id, Stream stream) { }

	// RVA: 0x19C6AAC Offset: 0x19C6AAC VA: 0x19C6AAC
	private static bool ValidTZFile(byte[] buffer, int length) { }

	// RVA: 0x19C7484 Offset: 0x19C7484 VA: 0x19C7484
	private static int SwapInt32(int i) { }

	// RVA: 0x19C748C Offset: 0x19C748C VA: 0x19C748C
	private static int ReadBigEndianInt32(byte[] buffer, int start) { }

	// RVA: 0x19C6B9C Offset: 0x19C6B9C VA: 0x19C6B9C
	private static TimeZoneInfo ParseTZBuffer(string id, byte[] buffer, int length) { }

	// RVA: 0x19C7520 Offset: 0x19C7520 VA: 0x19C7520
	private static Dictionary<int, string> ParseAbbreviations(byte[] buffer, int index, int count) { }

	// RVA: 0x19C76F0 Offset: 0x19C76F0 VA: 0x19C76F0
	private static Dictionary<int, TimeType> ParseTimesTypes(byte[] buffer, int index, int count, Dictionary<int, string> abbreviations) { }

	// RVA: 0x19C7888 Offset: 0x19C7888 VA: 0x19C7888
	private static List<KeyValuePair<DateTime, TimeType>> ParseTransitions(byte[] buffer, int index, int count, Dictionary<int, TimeType> time_types) { }

	// RVA: 0x19C79E4 Offset: 0x19C79E4 VA: 0x19C79E4
	private static DateTime DateTimeFromUnixTime(long unix_time) { }

	// RVA: 0x19C7A2C Offset: 0x19C7A2C VA: 0x19C7A2C
	internal static TimeSpan GetLocalUtcOffset(DateTime dateTime, TimeZoneInfoOptions flags) { }

	// RVA: 0x19C7A64 Offset: 0x19C7A64 VA: 0x19C7A64
	internal TimeSpan GetUtcOffset(DateTime dateTime, TimeZoneInfoOptions flags) { }

	// RVA: 0x19C45D0 Offset: 0x19C45D0 VA: 0x19C45D0
	internal static TimeSpan GetUtcOffsetFromUtc(DateTime time, TimeZoneInfo zone, out bool isDaylightSavings, out bool isAmbiguousLocalDst) { }

	// RVA: 0x19C7A88 Offset: 0x19C7A88 VA: 0x19C7A88
	internal void .ctor() { }
}

// Namespace: 
[TypeForwardedFromAttribute] // RVA: 0xD8E3C0 Offset: 0xD8E3C0 VA: 0xD8E3C0
[Serializable]
