using System;
using Kitchen.Layouts;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000083 RID: 131
	public sealed class LayoutChoiceView_ViewDataFormatter : IMessagePackFormatter<LayoutChoiceView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000180 RID: 384 RVA: 0x0000F37C File Offset: 0x0000D57C
		public void Serialize(ref MessagePackWriter writer, LayoutChoiceView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(5);
			writer.WriteNil();
			resolver.GetFormatterWithVerify<SerialisedLayoutBlueprint>().Serialize(ref writer, value.Blueprint, options);
			writer.Write(value.SettingID);
			resolver.GetFormatterWithVerify<Seed>().Serialize(ref writer, value.Seed, options);
			writer.Write(value.ShowSeed);
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0000F3DC File Offset: 0x0000D5DC
		public LayoutChoiceView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			LayoutChoiceView.ViewData viewData = default(LayoutChoiceView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 1:
					viewData.Blueprint = resolver.GetFormatterWithVerify<SerialisedLayoutBlueprint>().Deserialize(ref reader, options);
					break;
				case 2:
					viewData.SettingID = reader.ReadInt32();
					break;
				case 3:
					viewData.Seed = resolver.GetFormatterWithVerify<Seed>().Deserialize(ref reader, options);
					break;
				case 4:
					viewData.ShowSeed = reader.ReadBoolean();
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
