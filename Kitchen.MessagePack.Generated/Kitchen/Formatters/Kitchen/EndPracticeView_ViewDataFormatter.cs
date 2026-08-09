using System;
using System.Collections.Generic;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200004E RID: 78
	public sealed class EndPracticeView_ViewDataFormatter : IMessagePackFormatter<EndPracticeView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060000E1 RID: 225 RVA: 0x00007FD8 File Offset: 0x000061D8
		public void Serialize(ref MessagePackWriter writer, EndPracticeView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(2);
			resolver.GetFormatterWithVerify<List<PlayerInputData>>().Serialize(ref writer, value.Inputs, options);
			writer.Write(value.Paused);
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00008008 File Offset: 0x00006208
		public EndPracticeView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			EndPracticeView.ViewData viewData = default(EndPracticeView.ViewData);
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
						viewData.Paused = reader.ReadBoolean();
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
