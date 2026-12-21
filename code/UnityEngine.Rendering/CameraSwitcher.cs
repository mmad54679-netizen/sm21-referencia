// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 310018-310071

public class CameraSwitcher : MonoBehaviour // TypeDefIndex: 5039
{
	// Fields
	public Camera[] m_Cameras; // 0x18
	private int m_CurrentCameraIndex; // 0x20
	private Camera m_OriginalCamera; // 0x28
	private Vector3 m_OriginalCameraPosition; // 0x30
	private Quaternion m_OriginalCameraRotation; // 0x3C
	private Camera m_CurrentCamera; // 0x50
	private GUIContent[] m_CameraNames; // 0x58
	private int[] m_CameraIndices; // 0x60
	private DebugUI.EnumField m_DebugEntry; // 0x68
	private int m_DebugEntryEnumIndex; // 0x70

	// Methods

	// RVA: 0x1BE6848 Offset: 0x1BE6848 VA: 0x1BE6848
	private void OnEnable() { }

	// RVA: 0x1BE6CB4 Offset: 0x1BE6CB4 VA: 0x1BE6CB4
	private void OnDisable() { }

	// RVA: 0x1BE6C94 Offset: 0x1BE6C94 VA: 0x1BE6C94
	private int GetCameraCount() { }

	// RVA: 0x1BE6D4C Offset: 0x1BE6D4C VA: 0x1BE6D4C
	private Camera GetNextCamera() { }

	// RVA: 0x1BE6DA0 Offset: 0x1BE6DA0 VA: 0x1BE6DA0
	private void SetCameraIndex(int index) { }

	// RVA: 0x1BE6FDC Offset: 0x1BE6FDC VA: 0x1BE6FDC
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5A8C Offset: 0xDF5A8C VA: 0xDF5A8C
	// RVA: 0x1BE6FEC Offset: 0x1BE6FEC VA: 0x1BE6FEC
	private int <OnEnable>b__10_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5A9C Offset: 0xDF5A9C VA: 0xDF5A9C
	// RVA: 0x1BE6FF4 Offset: 0x1BE6FF4 VA: 0x1BE6FF4
	private void <OnEnable>b__10_1(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5AAC Offset: 0xDF5AAC VA: 0xDF5AAC
	// RVA: 0x1BE6FF8 Offset: 0x1BE6FF8 VA: 0x1BE6FF8
	private int <OnEnable>b__10_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5ABC Offset: 0xDF5ABC VA: 0xDF5ABC
	// RVA: 0x1BE7000 Offset: 0x1BE7000 VA: 0x1BE7000
	private void <OnEnable>b__10_3(int value) { }
}

// Namespace: UnityEngine.Rendering
[HelpURLAttribute] // RVA: 0xDF42FC Offset: 0xDF42FC VA: 0xDF42FC
[ExecuteAlways] // RVA: 0xDF42FC Offset: 0xDF42FC VA: 0xDF42FC
