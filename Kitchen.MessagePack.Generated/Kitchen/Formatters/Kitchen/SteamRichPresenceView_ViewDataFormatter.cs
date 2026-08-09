using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000DD RID: 221
	public sealed class SteamRichPresenceView_ViewDataFormatter : IMessagePackFormatter<SteamRichPresenceView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x0600028E RID: 654 RVA: 0x00013C2F File Offset: 0x00011E2F
		public void Serialize(ref MessagePackWriter writer, SteamRichPresenceView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(2);
			resolver.GetFormatterWithVerify<CRichPresenceData>().Serialize(ref writer, value.Data, options);
			writer.Write(value.HeatLevel);
		}

		// Token: 0x0600028F RID: 655 RVA: 0x00013C5C File Offset: 0x00011E5C
		public SteamRichPresenceView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			SteamRichPresenceView.ViewData viewData = default(SteamRichPresenceView.ViewData);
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
						viewData.HeatLevel = reader.ReadInt32();
					}
				}
				else
				{
					viewData.Data = resolver.GetFormatterWithVerify<CRichPresenceData>().Deserialize(ref reader, options);
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
