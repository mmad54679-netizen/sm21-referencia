// namespace: UnityEngine.Networking
// kind: class
// source: dump.cs lines 305954-305992

public sealed class DownloadHandlerTexture : DownloadHandler // TypeDefIndex: 4914
{
	// Fields
	private Texture2D mTexture; // 0x18
	private bool mHasTexture; // 0x20
	private bool mNonReadable; // 0x21

	// Properties
	public Texture2D texture { get; }

	// Methods

	// RVA: 0x2BD1220 Offset: 0x2BD1220 VA: 0x2BD1220
	private static IntPtr Create(DownloadHandlerTexture obj, bool readable) { }

	// RVA: 0x2BD1270 Offset: 0x2BD1270 VA: 0x2BD1270
	private void InternalCreateTexture(bool readable) { }

	// RVA: 0x2BD12C8 Offset: 0x2BD12C8 VA: 0x2BD12C8
	public void .ctor(bool readable) { }

	// RVA: 0x2BD1334 Offset: 0x2BD1334 VA: 0x2BD1334 Slot: 5
	protected override byte[] GetData() { }

	// RVA: 0x2BD133C Offset: 0x2BD133C VA: 0x2BD133C
	public Texture2D get_texture() { }

	// RVA: 0x2BD1340 Offset: 0x2BD1340 VA: 0x2BD1340
	private Texture2D InternalGetTexture() { }

	[NativeThrowsAttribute] // RVA: 0xDEF524 Offset: 0xDEF524 VA: 0xDEF524
	// RVA: 0x2BD146C Offset: 0x2BD146C VA: 0x2BD146C
	private Texture2D InternalGetTextureNative() { }

	// RVA: 0x2BD14AC Offset: 0x2BD14AC VA: 0x2BD14AC
	public static Texture2D GetContent(UnityWebRequest www) { }
}

// Namespace: 
