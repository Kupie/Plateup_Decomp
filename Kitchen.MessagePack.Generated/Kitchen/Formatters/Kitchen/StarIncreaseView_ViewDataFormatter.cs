using System;
using System.Collections.Generic;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000D7 RID: 215
	public sealed class StarIncreaseView_ViewDataFormatter : IMessagePackFormatter<StarIncreaseView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x0600027C RID: 636 RVA: 0x00013844 File Offset: 0x00011A44
		public void Serialize(ref MessagePackWriter writer, StarIncreaseView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(2);
			resolver.GetFormatterWithVerify<List<PlayerInputData>>().Serialize(ref writer, value.Inputs, options);
			writer.Write(value.StarCount);
		}

		// Token: 0x0600027D RID: 637 RVA: 0x00013874 File Offset: 0x00011A74
		public StarIncreaseView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			StarIncreaseView.ViewData viewData = default(StarIncreaseView.ViewData);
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
						viewData.StarCount = reader.ReadInt32();
					}
				}
				else
				{
					viewData.Inputs = resolver.GetFormatterWithVerify<List<PlayerInputData>>().Deserialize(ref reader, options);
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
