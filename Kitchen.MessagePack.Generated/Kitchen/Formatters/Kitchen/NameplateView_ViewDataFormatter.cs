using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000091 RID: 145
	public sealed class NameplateView_ViewDataFormatter : IMessagePackFormatter<NameplateView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060001AA RID: 426 RVA: 0x0000FE68 File Offset: 0x0000E068
		public void Serialize(ref MessagePackWriter writer, NameplateView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(3);
			writer.Write(value.RequestingInputSource);
			resolver.GetFormatterWithVerify<string>().Serialize(ref writer, value.RestaurantName, options);
			resolver.GetFormatterWithVerify<string>().Serialize(ref writer, value.StartingRestaurantName, options);
		}

		// Token: 0x060001AB RID: 427 RVA: 0x0000FEA8 File Offset: 0x0000E0A8
		public NameplateView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			NameplateView.ViewData viewData = default(NameplateView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.RequestingInputSource = reader.ReadInt32();
					break;
				case 1:
					viewData.RestaurantName = resolver.GetFormatterWithVerify<string>().Deserialize(ref reader, options);
					break;
				case 2:
					viewData.StartingRestaurantName = resolver.GetFormatterWithVerify<string>().Deserialize(ref reader, options);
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
