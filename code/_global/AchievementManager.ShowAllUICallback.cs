// namespace: (global)
// kind: class
// source: dump.cs lines 564998-565015

internal sealed class AchievementManager.ShowAllUICallback : MulticastDelegate // TypeDefIndex: 11306
{
	// Methods

	// RVA: 0x287AD5C Offset: 0x287AD5C VA: 0x287AD5C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x287AD6C Offset: 0x287AD6C VA: 0x287AD6C Slot: 12
	public virtual void Invoke(CommonErrorStatus.UIStatus arg0, IntPtr arg1) { }

	// RVA: 0x287AFFC Offset: 0x287AFFC VA: 0x287AFFC Slot: 13
	public virtual IAsyncResult BeginInvoke(CommonErrorStatus.UIStatus arg0, IntPtr arg1, AsyncCallback callback, object object) { }

	// RVA: 0x287B0A8 Offset: 0x287B0A8 VA: 0x287B0A8 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: GooglePlayGames.Native.Cwrapper
