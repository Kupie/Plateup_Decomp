using System;
using MessagePack;
using MessagePack.Formatters;
using UnityEngine;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000B1 RID: 177
	public sealed class PlayerPingView_ViewDataFormatter : IMessagePackFormatter<PlayerPingView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x0600020A RID: 522 RVA: 0x00011B5A File Offset: 0x0000FD5A
		public void Serialize(ref MessagePackWriter writer, PlayerPingView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(1);
			resolver.GetFormatterWithVerify<Color>().Serialize(ref writer, value.Colour, options);
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00011B7C File Offset: 0x0000FD7C
		public PlayerPingView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			PlayerPingView.ViewData viewData = default(PlayerPingView.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					viewData.Colour = resolver.GetFormatterWithVerify<Color>().Deserialize(ref reader, options);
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
