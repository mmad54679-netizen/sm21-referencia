// namespace: (global)
// kind: class
// source: dump.cs lines 441267-441315

public class FPSLabel : Text // TypeDefIndex: 8415
{
	// Fields
	[SerializeField] // RVA: 0xE3DA50 Offset: 0xE3DA50 VA: 0xE3DA50
	protected float _updateInterval; // 0xF0
	[SerializeField] // RVA: 0xE3DA60 Offset: 0xE3DA60 VA: 0xE3DA60
	protected string _formatString; // 0xF8
	private float _fps; // 0x100
	private float _accum; // 0x104
	private int _frames; // 0x108
	private float _timeleft; // 0x10C

	// Properties
	public float updateInterval { get; set; }
	public string formatString { get; set; }
	public float fps { get; set; }

	// Methods

	// RVA: 0x16CC9FC Offset: 0x16CC9FC VA: 0x16CC9FC
	public float get_updateInterval() { }

	// RVA: 0x16CCA04 Offset: 0x16CCA04 VA: 0x16CCA04
	public void set_updateInterval(float value) { }

	// RVA: 0x16CCA0C Offset: 0x16CCA0C VA: 0x16CCA0C
	public string get_formatString() { }

	// RVA: 0x16CCA14 Offset: 0x16CCA14 VA: 0x16CCA14
	public void set_formatString(string value) { }

	// RVA: 0x16CCA1C Offset: 0x16CCA1C VA: 0x16CCA1C
	public float get_fps() { }

	// RVA: 0x16CCA24 Offset: 0x16CCA24 VA: 0x16CCA24
	public void set_fps(float value) { }

	// RVA: 0x16CCA2C Offset: 0x16CCA2C VA: 0x16CCA2C Slot: 85
	protected virtual void Update() { }

	// RVA: 0x16CCB2C Offset: 0x16CCB2C VA: 0x16CCB2C
	public void UpdateFPS() { }

	// RVA: 0x16CCB40 Offset: 0x16CCB40 VA: 0x16CCB40
	public void .ctor() { }
}

// Namespace: 
[RequireComponent] // RVA: 0xE379A4 Offset: 0xE379A4 VA: 0xE379A4
