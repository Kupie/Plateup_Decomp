using System;
using System.Collections.Generic;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000DA RID: 218
	public sealed class StartDayWarningView_ViewDataFormatter : IMessagePackFormatter<StartDayWarningView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000285 RID: 645 RVA: 0x000139B8 File Offset: 0x00011BB8
		public void Serialize(ref MessagePackWriter writer, StartDayWarningView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(6);
			resolver.GetFormatterWithVerify<StartDayWarning>().Serialize(ref writer, value.Warning, options);
			resolver.GetFormatterWithVerify<WarningLevel>().Serialize(ref writer, value.WarningLevel, options);
			resolver.GetFormatterWithVerify<List<PlayerInputData>>().Serialize(ref writer, value.Inputs, options);
			resolver.GetFormatterWithVerify<HashSet<int>>().Serialize(ref writer, value.ClearReadyState, options);
			writer.Write(value.Paused);
			writer.Write(value.IsNight);
		}

		// Token: 0x06000286 RID: 646 RVA: 0x00013A38 File Offset: 0x00011C38
		public StartDayWarningView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			StartDayWarningView.ViewData viewData = default(StartDayWarningView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.Warning = resolver.GetFormatterWithVerify<StartDayWarning>().Deserialize(ref reader, options);
					break;
				case 1:
					viewData.WarningLevel = resolver.GetFormatterWithVerify<WarningLevel>().Deserialize(ref reader, options);
					break;
				case 2:
					viewData.Inputs = resolver.GetFormatterWithVerify<List<PlayerInputData>>().Deserialize(ref reader, options);
					break;
				case 3:
					viewData.ClearReadyState = resolver.GetFormatterWithVerify<HashSet<int>>().Deserialize(ref reader, options);
					break;
				case 4:
					viewData.Paused = reader.ReadBoolean();
					break;
				case 5:
					viewData.IsNight = reader.ReadBoolean();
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
