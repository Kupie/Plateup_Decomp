using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000052 RID: 82
	public sealed class EventIndicatorView_ViewDataFormatter : IMessagePackFormatter<EventIndicatorView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060000ED RID: 237 RVA: 0x000082F9 File Offset: 0x000064F9
		public void Serialize(ref MessagePackWriter writer, EventIndicatorView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(1);
			resolver.GetFormatterWithVerify<EventType>().Serialize(ref writer, value.Event, options);
		}

		// Token: 0x060000EE RID: 238 RVA: 0x0000831C File Offset: 0x0000651C
		public EventIndicatorView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			EventIndicatorView.ViewData viewData = default(EventIndicatorView.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					viewData.Event = resolver.GetFormatterWithVerify<EventType>().Deserialize(ref reader, options);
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
