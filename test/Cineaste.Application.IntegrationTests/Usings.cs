global using System.Collections.Immutable;

global using Cineaste.Application.Lists;
global using Cineaste.Application.Posters;
global using Cineaste.Application.Testing;
global using Cineaste.Application.Testing.Fixture;
global using Cineaste.Application.Testing.Logging;
global using Cineaste.Common;
global using Cineaste.Core.Domain;
global using Cineaste.Core.Domain.Base;
global using Cineaste.Core.Domain.Franchises;
global using Cineaste.Core.Domain.Kinds;
global using Cineaste.Core.Domain.Lists;
global using Cineaste.Core.Domain.Movies;
global using Cineaste.Core.Domain.Posters;
global using Cineaste.Core.Domain.Series;
global using Cineaste.Core.Domain.Titles;
global using Cineaste.Persistence;
global using Cineaste.Shared.Collections;
global using Cineaste.Shared.Models;
global using Cineaste.Shared.Models.Shared;
global using Cineaste.Shared.Validation;

global using FluentValidation;

global using Microsoft.Extensions.Logging;

global using NSubstitute;

global using Xunit;

global using static Cineaste.Application.Testing.AssertUtils;
