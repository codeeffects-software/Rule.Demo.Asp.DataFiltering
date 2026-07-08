using CodeEffects.Demo.Asp.Filter.Entities;
using CodeEffects.Rule.Editor.Client;
using Microsoft.EntityFrameworkCore;

namespace CodeEffects.Demo.Asp.Filter.Services;

public class DataSources(Store db)
{
	private readonly Store db = db;

	public DbSet<Customer> Customers { get { return this.db.Customers; } }

	public List<DataSourceItem> Countries()
	{
		return [.. this.db.Countries.Select(c => new DataSourceItem { ID = c.CountryId, Name = c.Name })];
	}
	public List<DataSourceItem> Colors()
	{
		return [.. this.db.Colors.Select(c => new DataSourceItem { ID = c.ColorId, Name = c.Name })];
	}
	public List<DataSourceItem> ProductTypes()
	{
		return [.. this.db.ProductTypes.Select(c => new DataSourceItem { ID = c.ProductTypeId, Name = c.Name })];
	}
	public List<DataSourceItem> Sizes()
	{
		return [.. this.db.Sizes.Select(c => new DataSourceItem { ID = c.SizeId, Name = c.Name })];
	}
	public List<DataSourceItem> Manufacturers()
	{
		return [.. this.db.Manufacturers.Select(c => new DataSourceItem { ID = c.ManufacturerId, Name = c.Name })];
	}
}