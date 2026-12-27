// -----------------------------------------------------------------------
// <copyright file="SourceValues.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace TedToolkit.Specifications.Tests.SelectionTests;

internal sealed record SourceValues(dynamic Value, nint Signed, nuint Unsigned, List<dynamic> Items);