// -----------------------------------------------------------------------
// <copyright file="ChainRoot.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace TedToolkit.Specifications.Tests.SelectionTests;

internal sealed record ChainRoot(ChainChild? Child, ChainChild? Other);