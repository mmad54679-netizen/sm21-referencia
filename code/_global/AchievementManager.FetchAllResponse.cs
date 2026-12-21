// namespace: (global)
// kind: class
// source: dump.cs lines 561229-561262

internal class AchievementManager.FetchAllResponse : BaseReferenceHolder, IEnumerable<NativeAchievement>, IEnumerable // TypeDefIndex: 11197
{
	// Methods

	// RVA: 0x1DD26E0 Offset: 0x1DD26E0 VA: 0x1DD26E0
	internal void .ctor(IntPtr selfPointer) { }

	// RVA: 0x1DD27FC Offset: 0x1DD27FC VA: 0x1DD27FC
	internal CommonErrorStatus.ResponseStatus Status() { }

	// RVA: 0x1DD28A0 Offset: 0x1DD28A0 VA: 0x1DD28A0
	internal UIntPtr Length() { }

	// RVA: 0x1DD28B8 Offset: 0x1DD28B8 VA: 0x1DD28B8
	private NativeAchievement GetElement(UIntPtr index) { }

	// RVA: 0x1DD2A1C Offset: 0x1DD2A1C VA: 0x1DD2A1C Slot: 6
	public IEnumerator<NativeAchievement> GetEnumerator() { }

	// RVA: 0x1DD2AE4 Offset: 0x1DD2AE4 VA: 0x1DD2AE4 Slot: 7
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x1DD2AE8 Offset: 0x1DD2AE8 VA: 0x1DD2AE8 Slot: 5
	protected override void CallDispose(HandleRef selfPointer) { }

	// RVA: 0x1DD2AF8 Offset: 0x1DD2AF8 VA: 0x1DD2AF8
	internal static AchievementManager.FetchAllResponse FromPointer(IntPtr pointer) { }

	[CompilerGeneratedAttribute] // RVA: 0xE69D28 Offset: 0xE69D28 VA: 0xE69D28
	// RVA: 0x1DD2B94 Offset: 0x1DD2B94 VA: 0x1DD2B94
	private NativeAchievement <GetEnumerator>b__4_0(UIntPtr index) { }
}

// Namespace: GooglePlayGames.Native.PInvoke
