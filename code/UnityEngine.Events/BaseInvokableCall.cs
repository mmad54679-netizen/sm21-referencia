// namespace: UnityEngine.Events
// kind: class
// source: dump.cs lines 275958-276004

internal abstract class BaseInvokableCall // TypeDefIndex: 4056
{
	// Methods

	// RVA: 0x23124B0 Offset: 0x23124B0 VA: 0x23124B0
	protected void .ctor() { }

	// RVA: 0x23124B8 Offset: 0x23124B8 VA: 0x23124B8
	protected void .ctor(object target, MethodInfo function) { }

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void Invoke(object[] args);

	// RVA: -1 Offset: -1
	protected static void ThrowOnInvalidArg<T>(object arg) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1938F70 Offset: 0x1938F70 VA: 0x1938F70
	|-BaseInvokableCall.ThrowOnInvalidArg<bool>
	|
	|-RVA: 0x1939108 Offset: 0x1939108 VA: 0x1939108
	|-BaseInvokableCall.ThrowOnInvalidArg<int>
	|
	|-RVA: 0x19392A0 Offset: 0x19392A0 VA: 0x19392A0
	|-BaseInvokableCall.ThrowOnInvalidArg<Int32Enum>
	|
	|-RVA: 0x1939438 Offset: 0x1939438 VA: 0x1939438
	|-BaseInvokableCall.ThrowOnInvalidArg<object>
	|
	|-RVA: 0x19395D0 Offset: 0x19395D0 VA: 0x19395D0
	|-BaseInvokableCall.ThrowOnInvalidArg<float>
	|
	|-RVA: 0x1939768 Offset: 0x1939768 VA: 0x1939768
	|-BaseInvokableCall.ThrowOnInvalidArg<Color>
	|
	|-RVA: 0x1939900 Offset: 0x1939900 VA: 0x1939900
	|-BaseInvokableCall.ThrowOnInvalidArg<Vector2>
	*/

	// RVA: 0x2312574 Offset: 0x2312574 VA: 0x2312574
	protected static bool AllowInvoke(Delegate delegate) { }

	// RVA: -1 Offset: -1 Slot: 5
	public abstract bool Find(object targetObj, MethodInfo method);
}

// Namespace: UnityEngine.Events
