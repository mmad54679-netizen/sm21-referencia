// namespace: (global)
// kind: class
// source: dump.cs lines 505929-506081

public class TransferWindowHandler // TypeDefIndex: 9811
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE460D8 Offset: 0xE460D8 VA: 0xE460D8
	private readonly Dictionary<short, List<TransferWindow>> <transferWindows>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE460E8 Offset: 0xE460E8 VA: 0xE460E8
	private readonly Dictionary<short, DateTime> <transferWindowEndDates>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE460F8 Offset: 0xE460F8 VA: 0xE460F8
	private readonly Dictionary<short, DateTime> <transferWindowNextStartDates>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE46108 Offset: 0xE46108 VA: 0xE46108
	private readonly Dictionary<short, DateTime> <transferWindowCurrentStartDates>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE46118 Offset: 0xE46118 VA: 0xE46118
	private bool <sendTransferWindowClosedMessage>k__BackingField; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE46128 Offset: 0xE46128 VA: 0xE46128
	private bool <sendTransferWindowOpenMessage>k__BackingField; // 0x31
	[CompilerGeneratedAttribute] // RVA: 0xE46138 Offset: 0xE46138 VA: 0xE46138
	private List<short> <internationalTransferAssociations>k__BackingField; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xE46148 Offset: 0xE46148 VA: 0xE46148
	private bool <transferWindowAnalytics>k__BackingField; // 0x40

	// Properties
	public Dictionary<short, List<TransferWindow>> transferWindows { get; }
	private Dictionary<short, DateTime> transferWindowEndDates { get; }
	private Dictionary<short, DateTime> transferWindowNextStartDates { get; }
	private Dictionary<short, DateTime> transferWindowCurrentStartDates { get; }
	private bool sendTransferWindowClosedMessage { get; set; }
	private bool sendTransferWindowOpenMessage { get; set; }
	public List<short> internationalTransferAssociations { get; set; }
	private bool transferWindowAnalytics { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE5AD24 Offset: 0xE5AD24 VA: 0xE5AD24
	// RVA: 0x13BAF78 Offset: 0x13BAF78 VA: 0x13BAF78
	public Dictionary<short, List<TransferWindow>> get_transferWindows() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5AD34 Offset: 0xE5AD34 VA: 0xE5AD34
	// RVA: 0x13BAF80 Offset: 0x13BAF80 VA: 0x13BAF80
	private Dictionary<short, DateTime> get_transferWindowEndDates() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5AD44 Offset: 0xE5AD44 VA: 0xE5AD44
	// RVA: 0x13BAF88 Offset: 0x13BAF88 VA: 0x13BAF88
	private Dictionary<short, DateTime> get_transferWindowNextStartDates() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5AD54 Offset: 0xE5AD54 VA: 0xE5AD54
	// RVA: 0x13BAF90 Offset: 0x13BAF90 VA: 0x13BAF90
	private Dictionary<short, DateTime> get_transferWindowCurrentStartDates() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5AD64 Offset: 0xE5AD64 VA: 0xE5AD64
	// RVA: 0x13BAF98 Offset: 0x13BAF98 VA: 0x13BAF98
	private bool get_sendTransferWindowClosedMessage() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5AD74 Offset: 0xE5AD74 VA: 0xE5AD74
	// RVA: 0x13BAFA0 Offset: 0x13BAFA0 VA: 0x13BAFA0
	private void set_sendTransferWindowClosedMessage(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5AD84 Offset: 0xE5AD84 VA: 0xE5AD84
	// RVA: 0x13BAFAC Offset: 0x13BAFAC VA: 0x13BAFAC
	private bool get_sendTransferWindowOpenMessage() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5AD94 Offset: 0xE5AD94 VA: 0xE5AD94
	// RVA: 0x13BAFB4 Offset: 0x13BAFB4 VA: 0x13BAFB4
	private void set_sendTransferWindowOpenMessage(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5ADA4 Offset: 0xE5ADA4 VA: 0xE5ADA4
	// RVA: 0x13BAFC0 Offset: 0x13BAFC0 VA: 0x13BAFC0
	public List<short> get_internationalTransferAssociations() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5ADB4 Offset: 0xE5ADB4 VA: 0xE5ADB4
	// RVA: 0x13BAFC8 Offset: 0x13BAFC8 VA: 0x13BAFC8
	public void set_internationalTransferAssociations(List<short> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5ADC4 Offset: 0xE5ADC4 VA: 0xE5ADC4
	// RVA: 0x13BAFD0 Offset: 0x13BAFD0 VA: 0x13BAFD0
	private bool get_transferWindowAnalytics() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5ADD4 Offset: 0xE5ADD4 VA: 0xE5ADD4
	// RVA: 0x13BAFD8 Offset: 0x13BAFD8 VA: 0x13BAFD8
	private void set_transferWindowAnalytics(bool value) { }

	// RVA: 0x13BAFE4 Offset: 0x13BAFE4 VA: 0x13BAFE4
	internal void Initialise() { }

	// RVA: 0x13BB07C Offset: 0x13BB07C VA: 0x13BB07C
	public void getAssocsOutsideTransferWindow() { }

	// RVA: 0x13BB6D0 Offset: 0x13BB6D0 VA: 0x13BB6D0
	public void SendTransferWindowInfoMessages(int managedClubCountry) { }

	// RVA: 0x13BBCEC Offset: 0x13BBCEC VA: 0x13BBCEC
	public DateTime GetMidSeasonTransferWindowDate(short assocId) { }

	// RVA: 0x13BBB84 Offset: 0x13BBB84 VA: 0x13BBB84
	public bool transferWindowsExist(short associd) { }

	// RVA: 0x13BBF38 Offset: 0x13BBF38 VA: 0x13BBF38
	public DateTime calculateCurrentTransferWindowEndDate(short associd) { }

	// RVA: 0x13BC298 Offset: 0x13BC298 VA: 0x13BC298
	public DateTime calculateNextTransferWindowDate(short associd) { }

	// RVA: 0x13BC600 Offset: 0x13BC600 VA: 0x13BC600
	public bool insideTransferWindow(short associd) { }

	// RVA: 0x13BB1B8 Offset: 0x13BB1B8 VA: 0x13BB1B8
	public bool IsAssociationsOutsideOfTransferWindow(short associd) { }

	// RVA: 0x13BCE54 Offset: 0x13BCE54 VA: 0x13BCE54
	public byte getTransferWindowId(short associd) { }

	// RVA: 0x13BC6DC Offset: 0x13BC6DC VA: 0x13BC6DC
	public void SetupAssociationTransferWindows() { }

	// RVA: 0x13BD134 Offset: 0x13BD134 VA: 0x13BD134
	public bool isFirstDayOfTransferWindow(short associd, DateTime date) { }

	// RVA: 0x13BD268 Offset: 0x13BD268 VA: 0x13BD268
	public bool isLastDayOfTransferWindow(short associd, DateTime date) { }

	// RVA: 0x13BD364 Offset: 0x13BD364 VA: 0x13BD364
	public DateTime getNextTransferWindowDate(short associd) { }

	// RVA: 0x13BBC28 Offset: 0x13BBC28 VA: 0x13BBC28
	public DateTime getCurrentTransferWindowEndDate(short associd) { }

	// RVA: 0x13BB2B8 Offset: 0x13BB2B8 VA: 0x13BB2B8
	public void updateTransferWindows(bool transferWindowAnalytics) { }

	// RVA: 0x13BD428 Offset: 0x13BD428 VA: 0x13BD428
	internal int DaysToEndOfWindow(short associationId) { }

	// RVA: 0x13BD508 Offset: 0x13BD508 VA: 0x13BD508
	public void CheckIfWindowClosingSoon() { }

	// RVA: 0x13BD6B8 Offset: 0x13BD6B8 VA: 0x13BD6B8
	public void CheckIfWindowOpeningSoon() { }

	// RVA: 0x13BD7D4 Offset: 0x13BD7D4 VA: 0x13BD7D4
	public double getCurrentTransferWindowPosition(short assocId) { }

	// RVA: 0x13BD968 Offset: 0x13BD968 VA: 0x13BD968
	private DateTime getCurrentTransferWindowStartDate(short assocId) { }

	// RVA: 0x13BD9D0 Offset: 0x13BD9D0 VA: 0x13BD9D0
	public void CheckIfWindowChangingSoon(bool managedClubInsideTransferWindow) { }

	// RVA: 0x13BD9DC Offset: 0x13BD9DC VA: 0x13BD9DC
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3A3F8 Offset: 0xE3A3F8 VA: 0xE3A3F8
[Serializable]
