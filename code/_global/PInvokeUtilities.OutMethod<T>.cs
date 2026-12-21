// namespace: (global)
// kind: class
// source: dump.cs lines 563493-563555

internal sealed class PInvokeUtilities.OutMethod<T> : MulticastDelegate // TypeDefIndex: 11259
{
	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204BF50 Offset: 0x204BF50 VA: 0x204BF50
	|-PInvokeUtilities.OutMethod<byte>..ctor
	|
	|-RVA: 0x204C29C Offset: 0x204C29C VA: 0x204C29C
	|-PInvokeUtilities.OutMethod<IntPtr>..ctor
	|
	|-RVA: 0x204C5E8 Offset: 0x204C5E8 VA: 0x204C5E8
	|-PInvokeUtilities.OutMethod<object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public virtual UIntPtr Invoke([In] [Out] T[] out_bytes, UIntPtr out_size) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204BF60 Offset: 0x204BF60 VA: 0x204BF60
	|-PInvokeUtilities.OutMethod<byte>.Invoke
	|
	|-RVA: 0x204C2AC Offset: 0x204C2AC VA: 0x204C2AC
	|-PInvokeUtilities.OutMethod<IntPtr>.Invoke
	|
	|-RVA: 0x204C5F8 Offset: 0x204C5F8 VA: 0x204C5F8
	|-PInvokeUtilities.OutMethod<object>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual IAsyncResult BeginInvoke([In] [Out] T[] out_bytes, UIntPtr out_size, AsyncCallback callback, object object) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204C1D8 Offset: 0x204C1D8 VA: 0x204C1D8
	|-PInvokeUtilities.OutMethod<byte>.BeginInvoke
	|
	|-RVA: 0x204C524 Offset: 0x204C524 VA: 0x204C524
	|-PInvokeUtilities.OutMethod<IntPtr>.BeginInvoke
	|
	|-RVA: 0x204C870 Offset: 0x204C870 VA: 0x204C870
	|-PInvokeUtilities.OutMethod<object>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual UIntPtr EndInvoke(IAsyncResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204C270 Offset: 0x204C270 VA: 0x204C270
	|-PInvokeUtilities.OutMethod<byte>.EndInvoke
	|
	|-RVA: 0x204C5BC Offset: 0x204C5BC VA: 0x204C5BC
	|-PInvokeUtilities.OutMethod<IntPtr>.EndInvoke
	|
	|-RVA: 0x204C908 Offset: 0x204C908 VA: 0x204C908
	|-PInvokeUtilities.OutMethod<object>.EndInvoke
	*/
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3D208 Offset: 0xE3D208 VA: 0xE3D208
