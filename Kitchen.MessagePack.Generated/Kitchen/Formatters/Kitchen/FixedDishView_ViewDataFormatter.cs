using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000056 RID: 86
	public sealed class FixedDishView_ViewDataFormatter : IMessagePackFormatter<FixedDishView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060000F9 RID: 249 RVA: 0x0000848A File Offset: 0x0000668A
		public void Serialize(ref MessagePackWriter writer, FixedDishView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(1);
			resolver.GetFormatterWithVerify<FixedDishReason>().Serialize(ref writer, value.Reason, options);
		}

		// Token: 0x060000FA RID: 250 RVA: 0x000084AC File Offset: 0x000066AC
		public FixedDishView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			FixedDishView.ViewData viewData = default(FixedDishView.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					viewData.Reason = resolver.GetFormatterWithVerify<FixedDishReason>().Deserialize(ref reader, options);
				}
				else
				{
					reader.Skip();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
