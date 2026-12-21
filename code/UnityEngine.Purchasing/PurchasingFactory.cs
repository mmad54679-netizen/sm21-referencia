// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 352968-353024

internal class PurchasingFactory : IPurchasingBinder, IExtensionProvider // TypeDefIndex: 6062
{
	// Fields
	private Dictionary<Type, IStoreConfiguration> m_ConfigMap; // 0x10
	private Dictionary<Type, IStoreExtension> m_ExtensionMap; // 0x18
	private IStore m_Store; // 0x20
	private ICatalogProvider m_CatalogProvider; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE0489C Offset: 0xE0489C VA: 0xE0489C
	private string <storeName>k__BackingField; // 0x30

	// Properties
	public string storeName { get; set; }
	public IStore service { get; set; }

	// Methods

	// RVA: 0x2B65928 Offset: 0x2B65928 VA: 0x2B65928
	public void .ctor(IPurchasingModule first, IPurchasingModule[] remainingModules) { }

	[CompilerGeneratedAttribute] // RVA: 0xE04B2C Offset: 0xE04B2C VA: 0xE04B2C
	// RVA: 0x2B66B10 Offset: 0x2B66B10 VA: 0x2B66B10
	public string get_storeName() { }

	[CompilerGeneratedAttribute] // RVA: 0xE04B3C Offset: 0xE04B3C VA: 0xE04B3C
	// RVA: 0x2B66B18 Offset: 0x2B66B18 VA: 0x2B66B18
	private void set_storeName(string value) { }

	// RVA: 0x2B66B20 Offset: 0x2B66B20 VA: 0x2B66B20
	public IStore get_service() { }

	// RVA: 0x2B66BA4 Offset: 0x2B66BA4 VA: 0x2B66BA4
	public void set_service(IStore value) { }

	// RVA: 0x2B66BAC Offset: 0x2B66BAC VA: 0x2B66BAC Slot: 4
	public void RegisterStore(string name, IStore s) { }

	// RVA: -1 Offset: -1 Slot: 5
	public void RegisterExtension<T>(T instance) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193CBF8 Offset: 0x193CBF8 VA: 0x193CBF8
	|-PurchasingFactory.RegisterExtension<object>
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public void RegisterConfiguration<T>(T instance) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193CB50 Offset: 0x193CB50 VA: 0x193CB50
	|-PurchasingFactory.RegisterConfiguration<object>
	*/

	// RVA: 0x2B66BC4 Offset: 0x2B66BC4 VA: 0x2B66BC4
	internal ICatalogProvider GetCatalogProvider() { }
}

// Namespace: UnityEngine.Purchasing
