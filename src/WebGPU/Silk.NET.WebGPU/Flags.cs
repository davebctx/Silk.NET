// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// The flag types: the standard webgpu.h declares them as WGPUFlags (uint64_t) typedefs with static const values, not
// C enums, so the generator doesn't produce them. generator.json's type map points the typedefs at these.

using System;
using Silk.NET.Core.Attributes;

namespace Silk.NET.WebGPU;

[Flags]
[NativeName("Name", "WGPUBufferUsage")]
public enum BufferUsage : ulong
{
    None = 0x0,
    MapRead = 0x1,
    MapWrite = 0x2,
    CopySrc = 0x4,
    CopyDst = 0x8,
    Index = 0x10,
    Vertex = 0x20,
    Uniform = 0x40,
    Storage = 0x80,
    Indirect = 0x100,
    QueryResolve = 0x200,
}

[Flags]
[NativeName("Name", "WGPUColorWriteMask")]
public enum ColorWriteMask : ulong
{
    None = 0x0,
    Red = 0x1,
    Green = 0x2,
    Blue = 0x4,
    Alpha = 0x8,
    All = 0xF,
}

[Flags]
[NativeName("Name", "WGPUMapMode")]
public enum MapMode : ulong
{
    None = 0x0,
    Read = 0x1,
    Write = 0x2,
}

[Flags]
[NativeName("Name", "WGPUShaderStage")]
public enum ShaderStage : ulong
{
    None = 0x0,
    Vertex = 0x1,
    Fragment = 0x2,
    Compute = 0x4,
}

[Flags]
[NativeName("Name", "WGPUTextureUsage")]
public enum TextureUsage : ulong
{
    None = 0x0,
    CopySrc = 0x1,
    CopyDst = 0x2,
    TextureBinding = 0x4,
    StorageBinding = 0x8,
    RenderAttachment = 0x10,
    TransientAttachment = 0x20,
}
