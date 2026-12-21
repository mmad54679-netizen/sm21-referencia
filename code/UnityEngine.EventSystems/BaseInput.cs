// namespace: UnityEngine.EventSystems
// kind: class
// source: dump.cs lines 304852-304919

public class BaseInput : UIBehaviour // TypeDefIndex: 4878
{
	// Properties
	public virtual string compositionString { get; }
	public virtual IMECompositionMode imeCompositionMode { get; set; }
	public virtual Vector2 compositionCursorPos { get; set; }
	public virtual bool mousePresent { get; }
	public virtual Vector2 mousePosition { get; }
	public virtual Vector2 mouseScrollDelta { get; }
	public virtual bool touchSupported { get; }
	public virtual int touchCount { get; }

	// Methods

	// RVA: 0x1A5DAE4 Offset: 0x1A5DAE4 VA: 0x1A5DAE4 Slot: 17
	public virtual string get_compositionString() { }

	// RVA: 0x1A5DAEC Offset: 0x1A5DAEC VA: 0x1A5DAEC Slot: 18
	public virtual IMECompositionMode get_imeCompositionMode() { }

	// RVA: 0x1A5DAF4 Offset: 0x1A5DAF4 VA: 0x1A5DAF4 Slot: 19
	public virtual void set_imeCompositionMode(IMECompositionMode value) { }

	// RVA: 0x1A5DB00 Offset: 0x1A5DB00 VA: 0x1A5DB00 Slot: 20
	public virtual Vector2 get_compositionCursorPos() { }

	// RVA: 0x1A5DB08 Offset: 0x1A5DB08 VA: 0x1A5DB08 Slot: 21
	public virtual void set_compositionCursorPos(Vector2 value) { }

	// RVA: 0x1A5DB10 Offset: 0x1A5DB10 VA: 0x1A5DB10 Slot: 22
	public virtual bool get_mousePresent() { }

	// RVA: 0x1A5DB18 Offset: 0x1A5DB18 VA: 0x1A5DB18 Slot: 23
	public virtual bool GetMouseButtonDown(int button) { }

	// RVA: 0x1A5DB24 Offset: 0x1A5DB24 VA: 0x1A5DB24 Slot: 24
	public virtual bool GetMouseButtonUp(int button) { }

	// RVA: 0x1A5DB30 Offset: 0x1A5DB30 VA: 0x1A5DB30 Slot: 25
	public virtual bool GetMouseButton(int button) { }

	// RVA: 0x1A5DB3C Offset: 0x1A5DB3C VA: 0x1A5DB3C Slot: 26
	public virtual Vector2 get_mousePosition() { }

	// RVA: 0x1A5DB44 Offset: 0x1A5DB44 VA: 0x1A5DB44 Slot: 27
	public virtual Vector2 get_mouseScrollDelta() { }

	// RVA: 0x1A5DB4C Offset: 0x1A5DB4C VA: 0x1A5DB4C Slot: 28
	public virtual bool get_touchSupported() { }

	// RVA: 0x1A5DB54 Offset: 0x1A5DB54 VA: 0x1A5DB54 Slot: 29
	public virtual int get_touchCount() { }

	// RVA: 0x1A5DB5C Offset: 0x1A5DB5C VA: 0x1A5DB5C Slot: 30
	public virtual Touch GetTouch(int index) { }

	// RVA: 0x1A5DB68 Offset: 0x1A5DB68 VA: 0x1A5DB68 Slot: 31
	public virtual float GetAxisRaw(string axisName) { }

	// RVA: 0x1A5DB74 Offset: 0x1A5DB74 VA: 0x1A5DB74 Slot: 32
	public virtual bool GetButtonDown(string buttonName) { }

	// RVA: 0x1A5DB80 Offset: 0x1A5DB80 VA: 0x1A5DB80
	public void .ctor() { }
}

// Namespace: UnityEngine.EventSystems
[RequireComponent] // RVA: 0xDE9B5C Offset: 0xDE9B5C VA: 0xDE9B5C
