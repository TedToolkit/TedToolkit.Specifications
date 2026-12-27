// -----------------------------------------------------------------------
// <copyright file="GenericContainer.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace TedToolkit.Specifications.Tests.SelectionTests;

internal static class GenericContainer<T>
{
    internal sealed record Item<TOther>(T Value, TOther Name);
}