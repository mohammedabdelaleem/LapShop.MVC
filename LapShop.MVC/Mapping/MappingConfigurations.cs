namespace LapShop.MVC.Mapping;

using Mapster;
using LapShop.MVC.Models; // adjust namespace to where TbSalesInvoiceItem lives

public class MappingConfigurations : IRegister
{
	public void Register(TypeAdapterConfig config)
	{
		config.NewConfig<TbSalesInvoiceItem, TbSalesInvoiceItem>()
			.Ignore(dest => dest.Id) // don’t overwrite PK
			.Ignore(dest => dest.InvoiceId);    // set manually in SaveAsync


		config.NewConfig<TbSalesInvoice, TbSalesInvoice>()
	.Ignore(dest => dest.TbSalesInvoiceItems)
	.Ignore(dest => dest.User);

	}
}
