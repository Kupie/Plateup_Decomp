using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000E0 RID: 224
	public sealed class TimeDisplayView_ViewDataFormatter : IMessagePackFormatter<TimeDisplayView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000297 RID: 663 RVA: 0x00013EFC File Offset: 0x000120FC
		public void Serialize(ref MessagePackWriter writer, TimeDisplayView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(10);
			writer.Write(value.TimeOfDay);
			writer.Write(value.IsNight);
			writer.Write(value.Day);
			writer.Write(value.IsPractice);
			writer.Write(value.MorningRush);
			writer.Write(value.LunchRush);
			writer.Write(value.DinnerRush);
			writer.Write(value.PrepTime);
			writer.Write(value.Setting);
			resolver.GetFormatterWithVerify<DataObjectList>().Serialize(ref writer, value.Packs, options);
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00013F98 File Offset: 0x00012198
		public TimeDisplayView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			TimeDisplayView.ViewData viewData = default(TimeDisplayView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.TimeOfDay = reader.ReadSingle();
					break;
				case 1:
					viewData.IsNight = reader.ReadBoolean();
					break;
				case 2:
					viewData.Day = reader.ReadInt32();
					break;
				case 3:
					viewData.IsPractice = reader.ReadBoolean();
					break;
				case 4:
					viewData.MorningRush = reader.ReadBoolean();
					break;
				case 5:
					viewData.LunchRush = reader.ReadBoolean();
					break;
				case 6:
					viewData.DinnerRush = reader.ReadBoolean();
					break;
				case 7:
					viewData.PrepTime = reader.ReadSingle();
					break;
				case 8:
					viewData.Setting = reader.ReadInt32();
					break;
				case 9:
					viewData.Packs = resolver.GetFormatterWithVerify<DataObjectList>().Deserialize(ref reader, options);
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
