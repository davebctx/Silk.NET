// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Text;
using Silk.NET.Core.Native;

namespace Silk.NET.WebGPU;

public unsafe partial struct StringView
{
    /// <summary>
    /// WGPU_STRLEN: as a <see cref="Length"/>, the string is null-terminated (or, with a null <see cref="Data"/>, the
    /// null value: e.g. an optional label or entry point that isn't given).
    /// </summary>
    public static readonly nuint NullTerminatedLength = unchecked((nuint) ulong.MaxValue);

    /// <summary>A null-terminated UTF-8 string (or null, the null value) as a view of it.</summary>
    public static implicit operator StringView(byte* nullTerminated)
        => new StringView { Data = nullTerminated, Length = NullTerminatedLength };

    /// <summary>The string (empty for the null value).</summary>
    public override string ToString()
    {
        if (Data == null)
        {
            return string.Empty;
        }

        return Length == NullTerminatedLength
            ? SilkMarshal.PtrToString((nint) Data) ?? string.Empty
            : Encoding.UTF8.GetString(Data, (int) Length);
    }
}
