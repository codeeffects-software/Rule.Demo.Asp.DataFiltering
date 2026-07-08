using System.Collections.Concurrent;
using CodeEffects.Demo.Asp.Filter.Entities;
using CodeEffects.Rule.Common.Models;
using CodeEffects.Rule.Editor;
using CodeEffects.Rule.Editor.Models;
using CodeEffects.Rule.Engine;
using Microsoft.AspNetCore.Mvc;

namespace CodeEffects.Demo.Asp.Filter.Services
{
	public static class Api
	{
		// Simple in-memory rule storage for the sake of this demo
		private static readonly ConcurrentDictionary<string, Rule> Storage = new();

		public static void MapEndpoints(WebApplication app)
		{
			// Returns client settings for the editor
			app.MapGet("/api/settings", (DataSources sources) =>
			{
				var settings = new Settings();
				var editor = GetControl(sources, settings);

				if(settings.Toolbar)
				{
					// Load all available rules into the Rules menu of the Toolbar
					editor.ToolBarRules = [.. Storage.Select(r => new MenuItem(r.Key, r.Value.Name))];
				}

				// Set UI settings for the editor (Help String, etc)
				settings.GlobalData = editor.GetGlobalData();

				// Set the source-related settings for the editor
				settings.EditorData = editor.GetEditorData();

				return Results.Ok(settings);
			});

			// Loads a rule by its ID
			app.MapGet("/api/load/{filterId}", (string filterId, DataSources sources) =>
			{
				Storage.TryGetValue(filterId, out var value);

				var editor = GetControl(sources, new Settings());
				editor.LoadRuleXml(value?.Xml);

				return Results.Ok(editor.GetRuleData());
			});

			app.MapPost("/api/save", ([FromBody] string filter, DataSources sources) =>
			{
				var editor = GetControl(sources, new Settings());
				editor.LoadRuleData(filter);

				var response = new Response();

				if(editor.IsEmpty)
				{
					response.IsFilterEmpty = true;
				}
				else if(!editor.IsValid)
				{
					response.IsFilterValid = false;

					// Load invalid elements into the editor
					response.ClientInvalidData = editor.GetInvalidData();
				}
				else
				{
					Storage[editor.Rule.ID] = new Rule
					{
						Name = editor.Rule.Name,
						Xml = editor.GetRuleXml()
					};

					response.Output = editor.Rule.ID;
				}

				return Results.Ok(response);
			});

			app.MapPost("/api/delete", ([FromBody] string filterId) =>
			{
				Storage.TryRemove(filterId, out _);
			});

			app.MapPost("/api/search", ([FromBody] string filter, DataSources sources) =>
			{
				var editor = GetControl(sources, new Settings());
				editor.RuleNameIsRequired = false; // No need to validate filter's name
				editor.LoadRuleData(filter);   // Load filter into the editor

				var response = new Response();

				if(editor.IsEmpty)
				{
					response.IsFilterEmpty = true;
					response.Output = "The filter is empty";
				}
				else if(!editor.IsValid)
				{
					response.IsFilterValid = false;
					response.Output = "The filter is invalid";

					// Load invalid filter elements into the editor
					response.ClientInvalidData = editor.GetInvalidData();
				}
				else
				{
					// Get the XML of the filter
					var xml = editor.GetRuleXml();

					var ps = new EvaluationParameters
					{
						LINQProviderType = LinqProviderType.Entities,
						PerformNullChecks = false // ============================== This is IMPORTANT. Otherwise, the provider will throw an exception on null table references
					};

					var q = from c in sources.Customers.Filter<Customer>(xml, ps)
							select new Record
							{
								CustomerID = c.CustomerId,
								FirstName = c.FirstName,
								LastName = c.LastName,
								CompanyName = c.CompanyName,
								CellPhone = c.CellPhone,
								Email = c.Email,
								BillingStreet = c.BillingAddress.Street,
								BillingCity = c.BillingAddress.City,
								BillingState = c.BillingAddress.State
							};

					response.Records = [.. q];
				}

				return Results.Ok(response);
			});
		}
		private static Control GetControl(DataSources sources, Settings settings)
		{
			// Use the ID of the div element that contains the editor
			var editor = new Control("divEditor");

			// Set the editor to use the source object
			editor.SourceType = typeof(Entities.Customer);
			editor.EvaluationMode = EvaluationMode.Filter;

			// In real-world scenarios, data sources that do not change frequently
			// can be cached to reduce the number of database requests
			editor.DataSources =
				[
					new DataSourceHolder { Name = "Countries", Delegate = sources.Countries },
					new DataSourceHolder { Name = "Colors", Delegate = sources.Colors },
					new DataSourceHolder { Name = "ProductTypes", Delegate = sources.ProductTypes },
					new DataSourceHolder { Name = "Sizes", Delegate = sources.Sizes },
					new DataSourceHolder { Name = "Manufacturers", Delegate = sources.Manufacturers }
				];

			return editor;
		}
	}
	public class Rule
	{
		public string? Name { set; get; }
		public string? Xml { get; set; }
	}
	public class Settings
	{
		public string? GlobalData { get; set; }
		public string? EditorData { get; set; }

		public bool Toolbar { get; set; } = true;
		public bool HelpString { get; set; } = true;
		public bool Dots { get; set; } = false;
	}
	public class Response
	{
		public bool IsFilterEmpty { get; set; } = false;
		public bool IsFilterValid { get; set; } = true;

		public string? ClientInvalidData { get; set; }
		public string? Output { get; set; }

		public List<Record> Records { get; set; } = new List<Record>();
	}
}