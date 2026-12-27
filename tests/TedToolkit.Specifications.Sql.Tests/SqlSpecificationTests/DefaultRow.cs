// -----------------------------------------------------------------------
// <copyright file="DefaultRow.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace TedToolkit.Specifications.Sql.Tests.SqlSpecificationTests;

internal sealed record DefaultRow(int Id, int Amount, DefaultCustomer? Customer);