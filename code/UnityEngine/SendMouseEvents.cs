// namespace: UnityEngine
// kind: class
// source: dump.cs lines 290104-290130

internal class SendMouseEvents // TypeDefIndex: 4529
{
	// Fields
	private static bool s_MouseUsed; // 0x0
	private static readonly SendMouseEvents.HitInfo[] m_LastHit; // 0x8
	private static readonly SendMouseEvents.HitInfo[] m_MouseDownHit; // 0x10
	private static readonly SendMouseEvents.HitInfo[] m_CurrentHit; // 0x18
	private static Camera[] m_Cameras; // 0x20

	// Methods

	[RequiredByNativeCodeAttribute] // RVA: 0xDCF78C Offset: 0xDCF78C VA: 0xDCF78C
	// RVA: 0x2BCA488 Offset: 0x2BCA488 VA: 0x2BCA488
	private static void SetMouseMoved() { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDCF79C Offset: 0xDCF79C VA: 0xDCF79C
	// RVA: 0x2BCA4F4 Offset: 0x2BCA4F4 VA: 0x2BCA4F4
	private static void DoSendMouseEvents(int skipRTCameras) { }

	// RVA: 0x2BCAEF0 Offset: 0x2BCAEF0 VA: 0x2BCAEF0
	private static void SendEvents(int i, SendMouseEvents.HitInfo hit) { }

	// RVA: 0x2BCB54C Offset: 0x2BCB54C VA: 0x2BCB54C
	private static void .cctor() { }
}

// Namespace: 
