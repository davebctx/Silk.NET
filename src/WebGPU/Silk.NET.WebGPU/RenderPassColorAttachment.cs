// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Silk.NET.WebGPU;

public unsafe partial struct RenderPassColorAttachment
{
    /// <summary>
    /// As WGPU_RENDER_PASS_COLOR_ATTACHMENT_INIT: <see cref="DepthSlice"/> undefined (<see cref="WebGPU.DepthSliceUndefined"/>),
    /// as it must be for anything but a 3D texture (a zeroed attachment, depth slice 0, fails validation for 2D views).
    /// Object initialisers (<c>new RenderPassColorAttachment { ... }</c>) start from this.
    /// </summary>
    public RenderPassColorAttachment()
    {
        DepthSlice = WebGPU.DepthSliceUndefined;
    }
}
