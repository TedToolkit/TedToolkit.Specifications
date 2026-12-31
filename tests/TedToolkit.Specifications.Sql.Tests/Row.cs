// -----------------------------------------------------------------------
// <copyright file="Row.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace TedToolkit.Specifications.Sql.Tests;

internal sealed record Row(int Id, int? Number, string? Text, bool? Enabled, Guid? Key, Status? Status);