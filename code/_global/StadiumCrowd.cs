// namespace: (global)
// kind: class
// source: dump.cs lines 470453-470508

public class StadiumCrowd : MonoBehaviour // TypeDefIndex: 9131
{
	// Fields
	private Material defaultMaterial; // 0x18
	private Material homeCrowd; // 0x20
	private Material awayCrowd; // 0x28
	private Vector4 homeOffsetVector; // 0x30
	private Vector4 awayOffsetVector; // 0x40
	private StadiumCrowd.Action homeAction; // 0x50
	private StadiumCrowd.Action awayAction; // 0x54
	private float capacity; // 0x58
	private float crowdSpeed; // 0x5C
	private bool materialsLoaded; // 0x60

	// Properties
	public StadiumCrowd.Action HomeCurrentAction { get; }
	public StadiumCrowd.Action AwayCurrentAction { get; }
	public float Capacity { get; }

	// Methods

	// RVA: 0x141877C Offset: 0x141877C VA: 0x141877C
	public StadiumCrowd.Action get_HomeCurrentAction() { }

	// RVA: 0x1418784 Offset: 0x1418784 VA: 0x1418784
	public StadiumCrowd.Action get_AwayCurrentAction() { }

	// RVA: 0x141878C Offset: 0x141878C VA: 0x141878C
	public float get_Capacity() { }

	// RVA: 0x1418794 Offset: 0x1418794 VA: 0x1418794
	public void LoadMaterials() { }

	// RVA: 0x1418854 Offset: 0x1418854 VA: 0x1418854
	private void Awake() { }

	// RVA: 0x1418858 Offset: 0x1418858 VA: 0x1418858
	public void SetTeam(StadiumCrowd.Team team, StadiumPieceModel pieceModel, bool showCrowd) { }

	// RVA: 0x14189E0 Offset: 0x14189E0 VA: 0x14189E0
	public void SetCrowdCapacity(int stadiumCapacity, int stadiumAttendance) { }

	// RVA: 0x1418C28 Offset: 0x1418C28 VA: 0x1418C28
	public void SetCrowdColours(StadiumCrowd.Team team, Color colour1, Color colour2) { }

	// RVA: 0x1418B40 Offset: 0x1418B40 VA: 0x1418B40
	public void SetCrowdState(StadiumCrowd.Team team, StadiumCrowd.Action newAction) { }

	// RVA: 0x1418D44 Offset: 0x1418D44 VA: 0x1418D44
	public void SetCrowdSpeed(float speed) { }

	// RVA: 0x1418DDC Offset: 0x1418DDC VA: 0x1418DDC
	public void .ctor() { }
}

// Namespace: 
