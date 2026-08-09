using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000089 RID: 137
	public sealed class LoadLocationView_ViewDataFormatter : IMessagePackFormatter<LoadLocationView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000192 RID: 402 RVA: 0x0000F8C4 File Offset: 0x0000DAC4
		public void Serialize(ref MessagePackWriter writer, LoadLocationView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(10);
			resolver.GetFormatterWithVerify<SaveState>().Serialize(ref writer, value.State, options);
			resolver.GetFormatterWithVerify<string>().Serialize(ref writer, value.RestaurantName, options);
			resolver.GetFormatterWithVerify<string>().Serialize(ref writer, value.RestaurantSafeName, options);
			writer.Write(value.Setting);
			writer.Write(value.Selected);
			writer.Write(value.Day);
			writer.Write(value.Slot);
			writer.Write(value.FranchiseTier);
			writer.Write(value.BeingLookedAt);
			writer.Write(value.HeatLevel);
		}

		// Token: 0x06000193 RID: 403 RVA: 0x0000F96C File Offset: 0x0000DB6C
		public LoadLocationView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			LoadLocationView.ViewData viewData = default(LoadLocationView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.State = resolver.GetFormatterWithVerify<SaveState>().Deserialize(ref reader, options);
					break;
				case 1:
					viewData.RestaurantName = resolver.GetFormatterWithVerify<string>().Deserialize(ref reader, options);
					break;
				case 2:
					viewData.RestaurantSafeName = resolver.GetFormatterWithVerify<string>().Deserialize(ref reader, options);
					break;
				case 3:
					viewData.Setting = reader.ReadInt32();
					break;
				case 4:
					viewData.Selected = reader.ReadBoolean();
					break;
				case 5:
					viewData.Day = reader.ReadInt32();
					break;
				case 6:
					viewData.Slot = reader.ReadInt32();
					break;
				case 7:
					viewData.FranchiseTier = reader.ReadInt32();
					break;
				case 8:
					viewData.BeingLookedAt = reader.ReadBoolean();
					break;
				case 9:
					viewData.HeatLevel = reader.ReadInt32();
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
