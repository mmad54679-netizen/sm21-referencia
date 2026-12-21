// namespace: Mono
// kind: struct
// source: dump.cs lines 392-413

internal struct MonoAssemblyName // TypeDefIndex: 18
{
	// Fields
	internal IntPtr name; // 0x0
	internal IntPtr culture; // 0x8
	internal IntPtr hash_value; // 0x10
	internal IntPtr public_key; // 0x18
	[FixedBufferAttribute] // RVA: 0xD95B58 Offset: 0xD95B58 VA: 0xD95B58
	internal MonoAssemblyName.<public_key_token>e__FixedBuffer public_key_token; // 0x20
	internal uint hash_alg; // 0x34
	internal uint hash_len; // 0x38
	internal uint flags; // 0x3C
	internal ushort major; // 0x40
	internal ushort minor; // 0x42
	internal ushort build; // 0x44
	internal ushort revision; // 0x46
	internal ushort arch; // 0x48
}

// Namespace: 
[UnsafeValueTypeAttribute] // RVA: 0xD8D034 Offset: 0xD8D034 VA: 0xD8D034
[CompilerGeneratedAttribute] // RVA: 0xD8D034 Offset: 0xD8D034 VA: 0xD8D034
