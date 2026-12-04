// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// wgpu.h's flag types: WGPUFlags (uint64_t) typedefs with static const values, not C enums, so the generator doesn't
// produce them. generator.json's type map points the typedefs at these.

using System;
using Silk.NET.Core.Attributes;

namespace Silk.NET.WebGPU.Extensions.WGPU;

[Flags]
[NativeName("Name", "WGPUInstanceBackend")]
public enum InstanceBackend : ulong
{
    All = 0x0,
    Vulkan = 1 << 0,
    GL = 1 << 1,
    Metal = 1 << 2,
    DX12 = 1 << 3,
    BrowserWebGpu = 1 << 5,
    Primary = Vulkan | Metal | DX12 | BrowserWebGpu,
    Secondary = GL,
}

[Flags]
[NativeName("Name", "WGPUInstanceFlag")]
public enum InstanceFlag : ulong
{
    Empty = 0x0,
    Debug = 1 << 0,
    Validation = 1 << 1,
    DiscardHalLabels = 1 << 2,
    AllowUnderlyingNoncompliantAdapter = 1 << 3,
    GpuBasedValidation = 1 << 4,
    ValidationIndirectCall = 1 << 5,
    AutomaticTimestampNormalization = 1 << 6,
    Default = 1 << 24,
    Debugging = 1 << 25,
    AdvancedDebugging = 1 << 26,
    WithEnv = 1 << 27,
}
