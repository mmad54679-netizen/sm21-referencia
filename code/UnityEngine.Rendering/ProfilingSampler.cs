// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 313034-313126

public class ProfilingSampler // TypeDefIndex: 5113
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDF531C Offset: 0xDF531C VA: 0xDF531C
	private CustomSampler <sampler>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDF532C Offset: 0xDF532C VA: 0xDF532C
	private CustomSampler <inlineSampler>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xDF533C Offset: 0xDF533C VA: 0xDF533C
	private string <name>k__BackingField; // 0x20

	// Properties
	internal CustomSampler sampler { get; set; }
	internal CustomSampler inlineSampler { get; set; }
	public string name { get; set; }
	public bool enableRecording { set; }
	public float gpuElapsedTime { get; }
	public int gpuSampleCount { get; }
	public float cpuElapsedTime { get; }
	public int cpuSampleCount { get; }
	public float inlineCpuElapsedTime { get; }
	public int inlineCpuSampleCount { get; }

	// Methods

	// RVA: -1 Offset: -1
	public static ProfilingSampler Get<TEnum>(TEnum marker) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F5D810 Offset: 0x1F5D810 VA: 0x1F5D810
	|-ProfilingSampler.Get<Int32Enum>
	|-ProfilingSampler.Get<RenderGraphProfileId>
	|-ProfilingSampler.Get<URPProfileId>
	|
	|-RVA: 0x1F5D8E0 Offset: 0x1F5D8E0 VA: 0x1F5D8E0
	|-ProfilingSampler.Get<object>
	*/

	// RVA: 0x1DBA36C Offset: 0x1DBA36C VA: 0x1DBA36C
	public void .ctor(string name) { }

	// RVA: 0x1DBA438 Offset: 0x1DBA438 VA: 0x1DBA438
	internal bool IsValid() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5C40 Offset: 0xDF5C40 VA: 0xDF5C40
	// RVA: 0x1DBA458 Offset: 0x1DBA458 VA: 0x1DBA458
	internal CustomSampler get_sampler() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5C50 Offset: 0xDF5C50 VA: 0xDF5C50
	// RVA: 0x1DBA460 Offset: 0x1DBA460 VA: 0x1DBA460
	private void set_sampler(CustomSampler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5C60 Offset: 0xDF5C60 VA: 0xDF5C60
	// RVA: 0x1DBA468 Offset: 0x1DBA468 VA: 0x1DBA468
	internal CustomSampler get_inlineSampler() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5C70 Offset: 0xDF5C70 VA: 0xDF5C70
	// RVA: 0x1DBA470 Offset: 0x1DBA470 VA: 0x1DBA470
	private void set_inlineSampler(CustomSampler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5C80 Offset: 0xDF5C80 VA: 0xDF5C80
	// RVA: 0x1DBA478 Offset: 0x1DBA478 VA: 0x1DBA478
	public string get_name() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5C90 Offset: 0xDF5C90 VA: 0xDF5C90
	// RVA: 0x1DBA480 Offset: 0x1DBA480 VA: 0x1DBA480
	private void set_name(string value) { }

	// RVA: 0x1DBA488 Offset: 0x1DBA488 VA: 0x1DBA488
	public void set_enableRecording(bool value) { }

	// RVA: 0x1DBA48C Offset: 0x1DBA48C VA: 0x1DBA48C
	public float get_gpuElapsedTime() { }

	// RVA: 0x1DBA494 Offset: 0x1DBA494 VA: 0x1DBA494
	public int get_gpuSampleCount() { }

	// RVA: 0x1DBA49C Offset: 0x1DBA49C VA: 0x1DBA49C
	public float get_cpuElapsedTime() { }

	// RVA: 0x1DBA4A4 Offset: 0x1DBA4A4 VA: 0x1DBA4A4
	public int get_cpuSampleCount() { }

	// RVA: 0x1DBA4AC Offset: 0x1DBA4AC VA: 0x1DBA4AC
	public float get_inlineCpuElapsedTime() { }

	// RVA: 0x1DBA4B4 Offset: 0x1DBA4B4 VA: 0x1DBA4B4
	public int get_inlineCpuSampleCount() { }

	// RVA: 0x1DBA4BC Offset: 0x1DBA4BC VA: 0x1DBA4BC
	private void .ctor() { }
}

// Namespace: UnityEngine.Rendering
