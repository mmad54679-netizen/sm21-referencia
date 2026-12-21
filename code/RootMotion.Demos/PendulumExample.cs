// namespace: RootMotion.Demos
// kind: class
// source: dump.cs lines 423945-423994

public class PendulumExample : MonoBehaviour // TypeDefIndex: 7873
{
	// Fields
	[TooltipAttribute] // RVA: 0xE2C93C Offset: 0xE2C93C VA: 0xE2C93C
	[RangeAttribute] // RVA: 0xE2C93C Offset: 0xE2C93C VA: 0xE2C93C
	public float weight; // 0x18
	[TooltipAttribute] // RVA: 0xE2C990 Offset: 0xE2C990 VA: 0xE2C990
	public float hangingDistanceMlp; // 0x1C
	[TooltipAttribute] // RVA: 0xE2C9C8 Offset: 0xE2C9C8 VA: 0xE2C9C8
	[HideInInspector] // RVA: 0xE2C9C8 Offset: 0xE2C9C8 VA: 0xE2C9C8
	public Vector3 rootTargetPosition; // 0x20
	[TooltipAttribute] // RVA: 0xE2CA14 Offset: 0xE2CA14 VA: 0xE2CA14
	[HideInInspector] // RVA: 0xE2CA14 Offset: 0xE2CA14 VA: 0xE2CA14
	public Quaternion rootTargetRotation; // 0x2C
	[SerializeField] // RVA: 0xE2CA60 Offset: 0xE2CA60 VA: 0xE2CA60
	private Transform target; // 0x40
	[SerializeField] // RVA: 0xE2CA70 Offset: 0xE2CA70 VA: 0xE2CA70
	private Transform leftHandTarget; // 0x48
	[SerializeField] // RVA: 0xE2CA80 Offset: 0xE2CA80 VA: 0xE2CA80
	private Transform rightHandTarget; // 0x50
	[SerializeField] // RVA: 0xE2CA90 Offset: 0xE2CA90 VA: 0xE2CA90
	private Transform leftFootTarget; // 0x58
	[SerializeField] // RVA: 0xE2CAA0 Offset: 0xE2CAA0 VA: 0xE2CAA0
	private Transform rightFootTarget; // 0x60
	[SerializeField] // RVA: 0xE2CAB0 Offset: 0xE2CAB0 VA: 0xE2CAB0
	private Transform pelvisTarget; // 0x68
	[SerializeField] // RVA: 0xE2CAC0 Offset: 0xE2CAC0 VA: 0xE2CAC0
	private Transform bodyTarget; // 0x70
	[SerializeField] // RVA: 0xE2CAD0 Offset: 0xE2CAD0 VA: 0xE2CAD0
	private Transform headTarget; // 0x78
	[SerializeField] // RVA: 0xE2CAE0 Offset: 0xE2CAE0 VA: 0xE2CAE0
	private Vector3 pelvisDownAxis; // 0x80
	private FullBodyBipedIK ik; // 0x90
	private Quaternion rootRelativeToPelvis; // 0x98
	private Vector3 pelvisToRoot; // 0xA8
	private float lastWeight; // 0xB4

	// Methods

	// RVA: 0x1D30FE0 Offset: 0x1D30FE0 VA: 0x1D30FE0
	private void Start() { }

	// RVA: 0x1D3131C Offset: 0x1D3131C VA: 0x1D3131C
	private void LateUpdate() { }

	// RVA: 0x1D31A6C Offset: 0x1D31A6C VA: 0x1D31A6C
	public void .ctor() { }
}

// Namespace: RootMotion.Demos
