// namespace: System.Reflection
// kind: class
// source: dump.cs lines 62387-62417

public class ManifestResourceInfo // TypeDefIndex: 528
{
	// Fields
	private Assembly _containingAssembly; // 0x10
	private string _containingFileName; // 0x18
	private ResourceLocation _resourceLocation; // 0x20

	// Properties
	public virtual Assembly ReferencedAssembly { get; }
	public virtual string FileName { get; }
	public virtual ResourceLocation ResourceLocation { get; }

	// Methods

	// RVA: 0x23DB840 Offset: 0x23DB840 VA: 0x23DB840
	public void .ctor(Assembly containingAssembly, string containingFileName, ResourceLocation resourceLocation) { }

	// RVA: 0x23DB880 Offset: 0x23DB880 VA: 0x23DB880 Slot: 4
	public virtual Assembly get_ReferencedAssembly() { }

	// RVA: 0x23DB888 Offset: 0x23DB888 VA: 0x23DB888 Slot: 5
	public virtual string get_FileName() { }

	// RVA: 0x23DB890 Offset: 0x23DB890 VA: 0x23DB890 Slot: 6
	public virtual ResourceLocation get_ResourceLocation() { }
}

// Namespace: System.Reflection
[FlagsAttribute] // RVA: 0xD8F1C8 Offset: 0xD8F1C8 VA: 0xD8F1C8
[ComVisibleAttribute] // RVA: 0xD8F1C8 Offset: 0xD8F1C8 VA: 0xD8F1C8
[Serializable]
