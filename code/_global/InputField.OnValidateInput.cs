// namespace: (global)
// kind: class
// source: dump.cs lines 299244-299262

public sealed class InputField.OnValidateInput : MulticastDelegate // TypeDefIndex: 4749
{
	// Methods

	// RVA: 0x215EAD8 Offset: 0x215EAD8 VA: 0x215EAD8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x215EAE8 Offset: 0x215EAE8 VA: 0x215EAE8 Slot: 12
	public virtual char Invoke(string text, int charIndex, char addedChar) { }

	// RVA: 0x215EF24 Offset: 0x215EF24 VA: 0x215EF24 Slot: 13
	public virtual IAsyncResult BeginInvoke(string text, int charIndex, char addedChar, AsyncCallback callback, object object) { }

	// RVA: 0x215EFE0 Offset: 0x215EFE0 VA: 0x215EFE0 Slot: 14
	public virtual char EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[Serializable]
