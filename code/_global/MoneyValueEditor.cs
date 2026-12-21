// namespace: (global)
// kind: class
// source: dump.cs lines 546429-546525

public class MoneyValueEditor : MonoBehaviour // TypeDefIndex: 10799
{
	// Fields
	private Color showInputField; // 0x18
	private Color hideInputField; // 0x28
	private MoneyValueEditor.ValueInputFields focusedInputField; // 0x38
	private InputField millionsInput; // 0x40
	private InputField thousandsInput; // 0x48
	private InputField hundredsInput; // 0x50
	private GameObject hundredMillions; // 0x58
	private GameObject tensMillions; // 0x60
	private GameObject millions; // 0x68
	private GameObject hundredThousands; // 0x70
	private GameObject tensThousands; // 0x78
	private GameObject thousands; // 0x80
	private GameObject hundreds; // 0x88
	private GameObject tens; // 0x90
	private GameObject ones; // 0x98
	private GameObject[] wheels; // 0xA0
	[CompilerGeneratedAttribute] // RVA: 0xE48170 Offset: 0xE48170 VA: 0xE48170
	private OnAmountChanged <Callback>k__BackingField; // 0xA8
	private double totalValue; // 0xB0
	private int millionsVal; // 0xB8
	private double maxAmount; // 0xC0

	// Properties
	public OnAmountChanged Callback { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE61C38 Offset: 0xE61C38 VA: 0xE61C38
	// RVA: 0x12998A8 Offset: 0x12998A8 VA: 0x12998A8
	public OnAmountChanged get_Callback() { }

	[CompilerGeneratedAttribute] // RVA: 0xE61C48 Offset: 0xE61C48 VA: 0xE61C48
	// RVA: 0x12998B0 Offset: 0x12998B0 VA: 0x12998B0
	public void set_Callback(OnAmountChanged value) { }

	// RVA: 0x12998B8 Offset: 0x12998B8 VA: 0x12998B8
	private void Update() { }

	// RVA: 0x1299BC4 Offset: 0x1299BC4 VA: 0x1299BC4
	public void Init() { }

	// RVA: 0x129A308 Offset: 0x129A308 VA: 0x129A308
	public void SetValue(double transferOffer, double clubBalance) { }

	// RVA: 0x129ABD0 Offset: 0x129ABD0 VA: 0x129ABD0
	public double GetNewValue() { }

	// RVA: 0x129ACE8 Offset: 0x129ACE8 VA: 0x129ACE8
	private void SetMillions(InputField input) { }

	// RVA: 0x129AF48 Offset: 0x129AF48 VA: 0x129AF48
	private void IncMillions() { }

	// RVA: 0x129AF64 Offset: 0x129AF64 VA: 0x129AF64
	private void DecMillions() { }

	// RVA: 0x129AD78 Offset: 0x129AD78 VA: 0x129AD78
	private void UpdateMillions() { }

	// RVA: 0x129AFC0 Offset: 0x129AFC0 VA: 0x129AFC0
	private void SetThousands(InputField input) { }

	// RVA: 0x129B1B4 Offset: 0x129B1B4 VA: 0x129B1B4
	private void SetHundreds(InputField input) { }

	// RVA: 0x129B3A8 Offset: 0x129B3A8 VA: 0x129B3A8
	private void IncWheel(int index) { }

	// RVA: 0x129B52C Offset: 0x129B52C VA: 0x129B52C
	private void DecWheel(int index) { }

	// RVA: 0x129A7E0 Offset: 0x129A7E0 VA: 0x129A7E0
	private void SetTextColour() { }

	// RVA: 0x129AF7C Offset: 0x129AF7C VA: 0x129AF7C
	private void UpdateValue() { }

	// RVA: 0x129B904 Offset: 0x129B904 VA: 0x129B904
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE61C58 Offset: 0xE61C58 VA: 0xE61C58
	// RVA: 0x129B994 Offset: 0x129B994 VA: 0x129B994
	private void <Init>b__25_0(string <p0>) { }

	[CompilerGeneratedAttribute] // RVA: 0xE61C68 Offset: 0xE61C68 VA: 0xE61C68
	// RVA: 0x129B99C Offset: 0x129B99C VA: 0x129B99C
	private void <Init>b__25_1(string <p0>) { }

	[CompilerGeneratedAttribute] // RVA: 0xE61C78 Offset: 0xE61C78 VA: 0xE61C78
	// RVA: 0x129B9A4 Offset: 0x129B9A4 VA: 0x129B9A4
	private void <Init>b__25_2(string <p0>) { }
}

// Namespace: 
