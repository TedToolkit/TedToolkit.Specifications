// -----------------------------------------------------------------------
// <copyright file="Entity.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace TedToolkit.Specifications.Tests;

internal sealed record Entity(int? Number, string? Text, bool Enabled = false);