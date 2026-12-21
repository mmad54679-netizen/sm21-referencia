// namespace: (global)
// kind: class
// source: dump.cs lines 541049-541082

public class AsyncImageController : MonoBehaviour // TypeDefIndex: 10681
{
	// Fields
	public static AsyncImageController instance; // 0x0
	public Texture2D defaultBadge; // 0x18
	private Texture2D homeBadge; // 0x20
	private Texture2D awayBadge; // 0x28

	// Properties
	public Texture2D HomeBadge { get; }
	public Texture2D AwayBadge { get; }

	// Methods

	// RVA: 0x13197B8 Offset: 0x13197B8 VA: 0x13197B8
	public Texture2D get_HomeBadge() { }

	// RVA: 0x13197C0 Offset: 0x13197C0 VA: 0x13197C0
	public Texture2D get_AwayBadge() { }

	// RVA: 0x13197C8 Offset: 0x13197C8 VA: 0x13197C8
	private void Awake() { }

	// RVA: 0x13198DC Offset: 0x13198DC VA: 0x13198DC
	public void LoadHomeBadge(short clubID) { }

	// RVA: 0x1319A70 Offset: 0x1319A70 VA: 0x1319A70
	public void LoadAwayBadge(short clubID) { }

	// RVA: 0x1319C04 Offset: 0x1319C04 VA: 0x1319C04
	public void .ctor() { }
}

// Namespace: 
