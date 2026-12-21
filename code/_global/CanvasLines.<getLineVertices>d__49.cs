// namespace: (global)
// kind: class
// source: dump.cs lines 575568-575632

private sealed class CanvasLines.<getLineVertices>d__49 : IEnumerable<UIVertex>, IEnumerable, IEnumerator<UIVertex>, IEnumerator, IDisposable // TypeDefIndex: 11627
{
	// Fields
	private int <>1__state; // 0x10
	private UIVertex <>2__current; // 0x14
	private int <>l__initialThreadId; // 0x60
	public CanvasLines <>4__this; // 0x68
	private float <halfThickness>5__2; // 0x70
	private float <z>5__3; // 0x74
	private int <i>5__4; // 0x78
	private CanvasLines.LineSegement <seg>5__5; // 0x80
	private int <totalLines>5__6; // 0x88
	private Nullable<CanvasLines.Line> <peek>5__7; // 0x8C
	private Nullable<CanvasLines.Line> <prev>5__8; // 0xF8
	private float <tileUv>5__9; // 0x164
	private float <totalUv>5__10; // 0x168
	private int <j>5__11; // 0x16C
	private CanvasLines.Line <line>5__12; // 0x170
	private UIVertex <v1>5__13; // 0x1D8
	private UIVertex <v2>5__14; // 0x224
	private UIVertex <v3>5__15; // 0x270
	private UIVertex <v4>5__16; // 0x2BC
	private float <myZ>5__17; // 0x308
	private Vector3 <a1>5__18; // 0x30C
	private Vector3 <a2>5__19; // 0x318

	// Properties
	private UIVertex System.Collections.Generic.IEnumerator<UnityEngine.UIVertex>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHiddenAttribute] // RVA: 0xE6A388 Offset: 0xE6A388 VA: 0xE6A388
	// RVA: 0x1D584E0 Offset: 0x1D584E0 VA: 0x1D584E0
	public void .ctor(int <>1__state) { }

	[DebuggerHiddenAttribute] // RVA: 0xE6A398 Offset: 0xE6A398 VA: 0xE6A398
	// RVA: 0x1D58518 Offset: 0x1D58518 VA: 0x1D58518 Slot: 7
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1D5851C Offset: 0x1D5851C VA: 0x1D5851C Slot: 8
	private bool MoveNext() { }

	[DebuggerHiddenAttribute] // RVA: 0xE6A3A8 Offset: 0xE6A3A8 VA: 0xE6A3A8
	// RVA: 0x1D591AC Offset: 0x1D591AC VA: 0x1D591AC Slot: 6
	private UIVertex System.Collections.Generic.IEnumerator<UnityEngine.UIVertex>.get_Current() { }

	[DebuggerHiddenAttribute] // RVA: 0xE6A3B8 Offset: 0xE6A3B8 VA: 0xE6A3B8
	// RVA: 0x1D591BC Offset: 0x1D591BC VA: 0x1D591BC Slot: 10
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHiddenAttribute] // RVA: 0xE6A3C8 Offset: 0xE6A3C8 VA: 0xE6A3C8
	// RVA: 0x1D5921C Offset: 0x1D5921C VA: 0x1D5921C Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }

	[DebuggerHiddenAttribute] // RVA: 0xE6A3D8 Offset: 0xE6A3D8 VA: 0xE6A3D8
	// RVA: 0x1D59288 Offset: 0x1D59288 VA: 0x1D59288 Slot: 4
	private IEnumerator<UIVertex> System.Collections.Generic.IEnumerable<UnityEngine.UIVertex>.GetEnumerator() { }

	[DebuggerHiddenAttribute] // RVA: 0xE6A3E8 Offset: 0xE6A3E8 VA: 0xE6A3E8
	// RVA: 0x1D59334 Offset: 0x1D59334 VA: 0x1D59334 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
}

// Namespace: ChartAndGraph
