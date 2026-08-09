using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000F4 RID: 244
	public sealed class WeatherView_ViewDataFormatter : IMessagePackFormatter<WeatherView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060002D3 RID: 723 RVA: 0x00014C90 File Offset: 0x00012E90
		public void Serialize(ref MessagePackWriter writer, WeatherView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(2);
			resolver.GetFormatterWithVerify<WeatherMode>().Serialize(ref writer, value.Weather, options);
			writer.Write(value.IsWeatherActive);
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00014CC0 File Offset: 0x00012EC0
		public WeatherView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			WeatherView.ViewData viewData = default(WeatherView.ViewData);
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
						viewData.IsWeatherActive = reader.ReadBoolean();
					}
				}
				else
				{
					viewData.Weather = resolver.GetFormatterWithVerify<WeatherMode>().Deserialize(ref reader, options);
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
