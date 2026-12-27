// -----------------------------------------------------------------------
// <copyright file="NestedRow.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

using System.Data.Common;

namespace TedToolkit.Specifications.Sql.Tests.SqlSpecificationTests;

internal sealed record NestedRow(int Id, NestedCustomer? Customer, NestedCustomer? Alternate);