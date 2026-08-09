using System;
using System.Collections.Generic;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000050 RID: 80
	public sealed class EndgamePopupView_ViewDataFormatter : IMessagePackFormatter<EndgamePopupView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060000E7 RID: 231 RVA: 0x00008134 File Offset: 0x00006334
		public void Serialize(ref MessagePackWriter writer, EndgamePopupView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(1);
			resolver.GetFormatterWithVerify<List<PlayerInputData>>().Serialize(ref writer, value.Inputs, options);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00008158 File Offset: 0x00006358
		public EndgamePopupView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			EndgamePopupView.ViewData viewData = default(EndgamePopupView.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					viewData.Inputs = resolver.GetFormatterWithVerify<List<PlayerInputData>>().Deserialize(ref reader, options);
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
