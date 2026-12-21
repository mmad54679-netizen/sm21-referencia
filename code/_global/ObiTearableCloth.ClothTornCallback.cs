// namespace: (global)
// kind: class
// source: dump.cs lines 402912-402929

public sealed class ObiTearableCloth.ClothTornCallback : MulticastDelegate // TypeDefIndex: 7412
{
	// Methods

	// RVA: 0x231C0A8 Offset: 0x231C0A8 VA: 0x231C0A8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x231C0B8 Offset: 0x231C0B8 VA: 0x231C0B8 Slot: 12
	public virtual void Invoke(ObiTearableCloth cloth, ObiTearableCloth.ObiClothTornEventArgs tearInfo) { }

	// RVA: 0x231C4A0 Offset: 0x231C4A0 VA: 0x231C4A0 Slot: 13
	public virtual IAsyncResult BeginInvoke(ObiTearableCloth cloth, ObiTearableCloth.ObiClothTornEventArgs tearInfo, AsyncCallback callback, object object) { }

	// RVA: 0x231C4D0 Offset: 0x231C4D0 VA: 0x231C4D0 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
