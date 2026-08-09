using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000040 RID: 64
	public sealed class CustomerNameSubview_ViewDataFormatter : IMessagePackFormatter<CustomerNameSubview.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060000B7 RID: 183 RVA: 0x000071C4 File Offset: 0x000053C4
		public void Serialize(ref MessagePackWriter writer, CustomerNameSubview.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(4);
			resolver.GetFormatterWithVerify<string>().Serialize(ref writer, value.Name, options);
			writer.Write(value.CustomOrder);
			writer.Write(value.HasTwitchTip);
			writer.Write(value.IsHalloween);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00007214 File Offset: 0x00005414
		public CustomerNameSubview.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			CustomerNameSubview.ViewData viewData = default(CustomerNameSubview.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.Name = resolver.GetFormatterWithVerify<string>().Deserialize(ref reader, options);
					break;
				case 1:
					viewData.CustomOrder = reader.ReadInt32();
					break;
				case 2:
					viewData.HasTwitchTip = reader.ReadBoolean();
					break;
				case 3:
					viewData.IsHalloween = reader.ReadBoolean();
					break;
				default:
					reader.Skip();
					break;
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
