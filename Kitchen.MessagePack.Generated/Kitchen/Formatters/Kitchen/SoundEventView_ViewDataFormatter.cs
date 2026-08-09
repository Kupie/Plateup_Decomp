using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000D2 RID: 210
	public sealed class SoundEventView_ViewDataFormatter : IMessagePackFormatter<SoundEventView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x0600026D RID: 621 RVA: 0x000134DB File Offset: 0x000116DB
		public void Serialize(ref MessagePackWriter writer, SoundEventView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(1);
			resolver.GetFormatterWithVerify<SoundEvent>().Serialize(ref writer, value.Event, options);
		}

		// Token: 0x0600026E RID: 622 RVA: 0x000134FC File Offset: 0x000116FC
		public SoundEventView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			SoundEventView.ViewData viewData = default(SoundEventView.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					viewData.Event = resolver.GetFormatterWithVerify<SoundEvent>().Deserialize(ref reader, options);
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
