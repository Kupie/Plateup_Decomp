using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200000B RID: 11
	public sealed class ApplianceDecorationView_ViewDataFormatter : IMessagePackFormatter<ApplianceDecorationView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000018 RID: 24 RVA: 0x00004675 File Offset: 0x00002875
		public void Serialize(ref MessagePackWriter writer, ApplianceDecorationView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(2);
			resolver.GetFormatterWithVerify<DecorationValues>().Serialize(ref writer, value.Decorations, options);
			writer.Write(value.IsNight);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000046A4 File Offset: 0x000028A4
		public ApplianceDecorationView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			ApplianceDecorationView.ViewData viewData = default(ApplianceDecorationView.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i != 0)
				{
					if (i != 1)
					{
						reader.Skip();
					}
					else
					{
						viewData.IsNight = reader.ReadBoolean();
					}
				}
				else
				{
					viewData.Decorations = resolver.GetFormatterWithVerify<DecorationValues>().Deserialize(ref reader, options);
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
