// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 427859-427953

public abstract class IKSolver // TypeDefIndex: 7967
{
	// Fields
	[HideInInspector] // RVA: 0xE2EB54 Offset: 0xE2EB54 VA: 0xE2EB54
	public Vector3 IKPosition; // 0x10
	[TooltipAttribute] // RVA: 0xE2EB64 Offset: 0xE2EB64 VA: 0xE2EB64
	[RangeAttribute] // RVA: 0xE2EB64 Offset: 0xE2EB64 VA: 0xE2EB64
	public float IKPositionWeight; // 0x1C
	[CompilerGeneratedAttribute] // RVA: 0xE2EBB8 Offset: 0xE2EBB8 VA: 0xE2EBB8
	private bool <initiated>k__BackingField; // 0x20
	public IKSolver.UpdateDelegate OnPreInitiate; // 0x28
	public IKSolver.UpdateDelegate OnPostInitiate; // 0x30
	public IKSolver.UpdateDelegate OnPreUpdate; // 0x38
	public IKSolver.UpdateDelegate OnPostUpdate; // 0x40
	protected bool firstInitiation; // 0x48
	[SerializeField] // RVA: 0xE2EBC8 Offset: 0xE2EBC8 VA: 0xE2EBC8
	[HideInInspector] // RVA: 0xE2EBC8 Offset: 0xE2EBC8 VA: 0xE2EBC8
	protected Transform root; // 0x50

	// Properties
	public bool initiated { get; set; }

	// Methods

	// RVA: 0x26D66A0 Offset: 0x26D66A0 VA: 0x26D66A0
	public bool IsValid() { }

	// RVA: -1 Offset: -1 Slot: 4
	public abstract bool IsValid(ref string message);

	// RVA: 0x26D671C Offset: 0x26D671C VA: 0x26D671C
	public void Initiate(Transform root) { }

	// RVA: 0x26D245C Offset: 0x26D245C VA: 0x26D245C
	public void Update() { }

	// RVA: 0x26D6A74 Offset: 0x26D6A74 VA: 0x26D6A74 Slot: 5
	public virtual Vector3 GetIKPosition() { }

	// RVA: 0x26D6A80 Offset: 0x26D6A80 VA: 0x26D6A80
	public void SetIKPosition(Vector3 position) { }

	// RVA: 0x26D6A8C Offset: 0x26D6A8C VA: 0x26D6A8C
	public float GetIKPositionWeight() { }

	// RVA: 0x26D6A94 Offset: 0x26D6A94 VA: 0x26D6A94
	public void SetIKPositionWeight(float weight) { }

	// RVA: 0x26D6B18 Offset: 0x26D6B18 VA: 0x26D6B18
	public Transform GetRoot() { }

	[CompilerGeneratedAttribute] // RVA: 0xE35E30 Offset: 0xE35E30 VA: 0xE35E30
	// RVA: 0x26D6B20 Offset: 0x26D6B20 VA: 0x26D6B20
	public bool get_initiated() { }

	[CompilerGeneratedAttribute] // RVA: 0xE35E40 Offset: 0xE35E40 VA: 0xE35E40
	// RVA: 0x26D6B28 Offset: 0x26D6B28 VA: 0x26D6B28
	private void set_initiated(bool value) { }

	// RVA: -1 Offset: -1 Slot: 6
	public abstract IKSolver.Point[] GetPoints();

	// RVA: -1 Offset: -1 Slot: 7
	public abstract IKSolver.Point GetPoint(Transform transform);

	// RVA: -1 Offset: -1 Slot: 8
	public abstract void FixTransforms();

	// RVA: -1 Offset: -1 Slot: 9
	public abstract void StoreDefaultLocalState();

	// RVA: -1 Offset: -1 Slot: 10
	protected abstract void OnInitiate();

	// RVA: -1 Offset: -1 Slot: 11
	protected abstract void OnUpdate();

	// RVA: 0x26D6B34 Offset: 0x26D6B34 VA: 0x26D6B34
	protected void LogWarning(string message) { }

	// RVA: 0x26D6B4C Offset: 0x26D6B4C VA: 0x26D6B4C
	public static Transform ContainsDuplicateBone(IKSolver.Bone[] bones) { }

	// RVA: 0x26D6C88 Offset: 0x26D6C88 VA: 0x26D6C88
	public static bool HierarchyIsValid(IKSolver.Bone[] bones) { }

	// RVA: 0x26D6D34 Offset: 0x26D6D34 VA: 0x26D6D34
	protected static float PreSolveBones(ref IKSolver.Bone[] bones) { }

	// RVA: 0x26D70B8 Offset: 0x26D70B8 VA: 0x26D70B8
	protected void .ctor() { }
}

// Namespace: 
[Serializable]
