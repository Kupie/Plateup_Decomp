using System;
using System.Collections.Generic;
using Kitchen.Layouts;
using Kitchen.Layouts.Features;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen.Layouts
{
	// Token: 0x020000FC RID: 252
	public sealed class LayoutBlueprintFormatter : IMessagePackFormatter<LayoutBlueprint>, IMessagePackFormatter
	{
		// Token: 0x060002EB RID: 747 RVA: 0x00014FF4 File Offset: 0x000131F4
		public void Serialize(ref MessagePackWriter writer, LayoutBlueprint value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(3);
			writer.Write(value.ID);
			resolver.GetFormatterWithVerify<Dictionary<LayoutPosition, Room>>().Serialize(ref writer, value.Tiles, options);
			resolver.GetFormatterWithVerify<List<Feature>>().Serialize(ref writer, value.Features, options);
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0001504C File Offset: 0x0001324C
		public LayoutBlueprint Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			LayoutBlueprint layoutBlueprint = new LayoutBlueprint();
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					layoutBlueprint.ID = reader.ReadInt32();
					break;
				case 1:
					layoutBlueprint.Tiles = resolver.GetFormatterWithVerify<Dictionary<LayoutPosition, Room>>().Deserialize(ref reader, options);
					break;
				case 2:
					layoutBlueprint.Features = resolver.GetFormatterWithVerify<List<Feature>>().Deserialize(ref reader, options);
					break;
				default:
					reader.Skip();
					break;
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return layoutBlueprint;
		}
	}
}
