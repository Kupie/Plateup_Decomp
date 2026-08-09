using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000042 RID: 66
	public sealed class DayDisplayView_ViewDataFormatter : IMessagePackFormatter<DayDisplayView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060000BD RID: 189 RVA: 0x00007524 File Offset: 0x00005724
		public void Serialize(ref MessagePackWriter writer, DayDisplayView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(17);
			writer.Write(value.Day);
			writer.Write(value.IsPractice);
			writer.Write(value.IsNight);
			writer.Write(value.Tier);
			resolver.GetFormatterWithVerify<Seed>().Serialize(ref writer, value.Seed, options);
			writer.Write(value.CurrentSetting);
			writer.Write(value.HasRunTimer);
			writer.Write(value.IsSpeedrun);
			resolver.GetFormatterWithVerify<SpeedrunScore>().Serialize(ref writer, value.SpeedrunScore, options);
			writer.Write(value.ShowSeed);
			writer.Write(value.SeedAffectsEverything);
			writer.Write(value.IsSpeedrunMode);
			writer.Write(value.LivesplitScore);
			writer.Write(value.LivesplitIsRunning);
			writer.Write(value.Heat);
			writer.Write(value.AlwaysShowRunTimerEnabled);
			writer.Write(value.LiveSplitOptionEnabled);
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00007618 File Offset: 0x00005818
		public DayDisplayView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			DayDisplayView.ViewData viewData = default(DayDisplayView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.Day = reader.ReadInt32();
					break;
				case 1:
					viewData.IsPractice = reader.ReadBoolean();
					break;
				case 2:
					viewData.IsNight = reader.ReadBoolean();
					break;
				case 3:
					viewData.Tier = reader.ReadInt32();
					break;
				case 4:
					viewData.Seed = resolver.GetFormatterWithVerify<Seed>().Deserialize(ref reader, options);
					break;
				case 5:
					viewData.CurrentSetting = reader.ReadInt32();
					break;
				case 6:
					viewData.HasRunTimer = reader.ReadBoolean();
					break;
				case 7:
					viewData.IsSpeedrun = reader.ReadBoolean();
					break;
				case 8:
					viewData.SpeedrunScore = resolver.GetFormatterWithVerify<SpeedrunScore>().Deserialize(ref reader, options);
					break;
				case 9:
					viewData.ShowSeed = reader.ReadBoolean();
					break;
				case 10:
					viewData.SeedAffectsEverything = reader.ReadBoolean();
					break;
				case 11:
					viewData.IsSpeedrunMode = reader.ReadBoolean();
					break;
				case 12:
					viewData.LivesplitScore = reader.ReadInt64();
					break;
				case 13:
					viewData.LivesplitIsRunning = reader.ReadBoolean();
					break;
				case 14:
					viewData.Heat = reader.ReadInt32();
					break;
				case 15:
					viewData.AlwaysShowRunTimerEnabled = reader.ReadBoolean();
					break;
				case 16:
					viewData.LiveSplitOptionEnabled = reader.ReadBoolean();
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
