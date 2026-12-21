// namespace: (global)
// kind: class
// source: dump.cs lines 532202-532244

public class ScheduleScreen : MonoBehaviour // TypeDefIndex: 10460
{
	// Fields
	private static GameObject SelectedRow; // 0x0
	public Sprite leagueTicket; // 0x18
	public Sprite contCompTicket; // 0x20
	public Sprite friendlyTicket; // 0x28
	private GameObject scheduleScreen; // 0x30
	public bool isModal; // 0x38

	// Methods

	// RVA: 0x16F70F8 Offset: 0x16F70F8 VA: 0x16F70F8
	public void drawScheduleScreen(short clubid = 0) { }

	[IteratorStateMachineAttribute] // RVA: 0xE5F5B4 Offset: 0xE5F5B4 VA: 0xE5F5B4
	// RVA: 0x16F9250 Offset: 0x16F9250 VA: 0x16F9250
	private IEnumerator SetScrollPosition() { }

	// RVA: 0x16F737C Offset: 0x16F737C VA: 0x16F737C
	private void drawScheduleRows(List<ClubScheduleInfo> schedule, int theMonth, int viewingClubId) { }

	// RVA: 0x16F92F4 Offset: 0x16F92F4 VA: 0x16F92F4
	private void setMonthArrowOnclicks(int currentMonth) { }

	// RVA: 0x16F724C Offset: 0x16F724C VA: 0x16F724C
	private void removeScheduleRows() { }

	// RVA: 0x16F9540 Offset: 0x16F9540 VA: 0x16F9540
	public void switchMonths(int theMonth) { }

	// RVA: 0x16F9610 Offset: 0x16F9610 VA: 0x16F9610
	public void drawFixtureDetails(ClubScheduleInfo scheduleItem) { }

	// RVA: 0x16F9BCC Offset: 0x16F9BCC VA: 0x16F9BCC
	private Sprite GetTicketImage(int compType) { }

	// RVA: 0x16F9C00 Offset: 0x16F9C00 VA: 0x16F9C00
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3BCC8 Offset: 0xE3BCC8 VA: 0xE3BCC8
