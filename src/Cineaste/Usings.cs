global using System.Security.Claims;
global using System.Text.Json;

global using Cineaste.Application;
global using Cineaste.Common;
global using Cineaste.Core.Domain;
global using Cineaste.Core.Domain.Franchises;
global using Cineaste.Core.Domain.Kinds;
global using Cineaste.Core.Domain.Lists;
global using Cineaste.Core.Domain.Movies;
global using Cineaste.Core.Domain.Series;
global using Cineaste.Core.Domain.Titles;
global using Cineaste.Persistence;
global using Cineaste.Data;
global using Cineaste.Identity;
global using Cineaste.Shared.Models;
global using Cineaste.Shared.Models.Franchise;
global using Cineaste.Shared.Models.Lists;
global using Cineaste.Shared.Models.Movies;
global using Cineaste.Shared.Models.Posters;
global using Cineaste.Shared.Models.Series;
global using Cineaste.Shared.Models.Shared;
global using Cineaste.Shared.Validation;

global using FluentValidation;

global using Microsoft.AspNetCore.Http.HttpResults;
global using Microsoft.AspNetCore.Mvc;
global using Microsoft.EntityFrameworkCore;
