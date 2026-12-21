// namespace: UnityEngine
// kind: class
// source: dump.cs lines 294143-294187

public class AndroidJavaProxy // TypeDefIndex: 4632
{
	// Fields
	public readonly AndroidJavaClass javaInterface; // 0x10
	internal IntPtr proxyObject; // 0x18
	private static readonly GlobalJavaObjectRef s_JavaLangSystemClass; // 0x0
	private static readonly IntPtr s_HashCodeMethodID; // 0x8

	// Methods

	// RVA: 0x2B1EC9C Offset: 0x2B1EC9C VA: 0x2B1EC9C
	public void .ctor(string javaInterface) { }

	// RVA: 0x2B1ED0C Offset: 0x2B1ED0C VA: 0x2B1ED0C
	public void .ctor(AndroidJavaClass javaInterface) { }

	// RVA: 0x2B1ED6C Offset: 0x2B1ED6C VA: 0x2B1ED6C Slot: 1
	protected override void Finalize() { }

	// RVA: 0x2B1EDD8 Offset: 0x2B1EDD8 VA: 0x2B1EDD8 Slot: 4
	public virtual AndroidJavaObject Invoke(string methodName, object[] args) { }

	// RVA: 0x2B1FF24 Offset: 0x2B1FF24 VA: 0x2B1FF24 Slot: 5
	public virtual AndroidJavaObject Invoke(string methodName, AndroidJavaObject[] javaArgs) { }

	// RVA: 0x2B206E0 Offset: 0x2B206E0 VA: 0x2B206E0 Slot: 6
	public virtual bool equals(AndroidJavaObject obj) { }

	// RVA: 0x2B2076C Offset: 0x2B2076C VA: 0x2B2076C Slot: 7
	public virtual int hashCode() { }

	// RVA: 0x2B20828 Offset: 0x2B20828 VA: 0x2B20828 Slot: 8
	public virtual string toString() { }

	// RVA: 0x2B20888 Offset: 0x2B20888 VA: 0x2B20888
	internal AndroidJavaObject GetProxyObject() { }

	// RVA: 0x2B1FCE8 Offset: 0x2B1FCE8 VA: 0x2B1FCE8
	internal IntPtr GetRawProxy() { }

	// RVA: 0x2B208FC Offset: 0x2B208FC VA: 0x2B208FC
	private static void .cctor() { }
}

// Namespace: UnityEngine
