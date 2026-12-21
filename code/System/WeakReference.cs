// namespace: System
// kind: class
// source: dump.cs lines 58588-58635

public class WeakReference : ISerializable // TypeDefIndex: 421
{
	// Fields
	private bool isLongReference; // 0x10
	private GCHandle gcHandle; // 0x14

	// Properties
	public virtual bool IsAlive { get; }
	public virtual object Target { get; set; }
	public virtual bool TrackResurrection { get; }

	// Methods

	// RVA: 0x28582CC Offset: 0x28582CC VA: 0x28582CC
	private void AllocateHandle(object target) { }

	// RVA: 0x2858300 Offset: 0x2858300 VA: 0x2858300
	protected void .ctor() { }

	// RVA: 0x2858308 Offset: 0x2858308 VA: 0x2858308
	public void .ctor(object target) { }

	// RVA: 0x285833C Offset: 0x285833C VA: 0x285833C
	public void .ctor(object target, bool trackResurrection) { }

	// RVA: 0x2858380 Offset: 0x2858380 VA: 0x2858380
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x2858490 Offset: 0x2858490 VA: 0x2858490 Slot: 5
	public virtual bool get_IsAlive() { }

	// RVA: 0x28584B4 Offset: 0x28584B4 VA: 0x28584B4 Slot: 6
	public virtual object get_Target() { }

	// RVA: 0x28584F8 Offset: 0x28584F8 VA: 0x28584F8 Slot: 7
	public virtual void set_Target(object value) { }

	// RVA: 0x2858504 Offset: 0x2858504 VA: 0x2858504 Slot: 8
	public virtual bool get_TrackResurrection() { }

	// RVA: 0x285850C Offset: 0x285850C VA: 0x285850C Slot: 1
	protected override void Finalize() { }

	// RVA: 0x285857C Offset: 0x285857C VA: 0x285857C Slot: 9
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }
}

// Namespace: System
