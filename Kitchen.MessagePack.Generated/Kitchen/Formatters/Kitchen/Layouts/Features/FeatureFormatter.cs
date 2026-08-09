using System;
using Kitchen.Layouts;
using Kitchen.Layouts.Features;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen.Layouts.Features
{
	// Token: 0x02000101 RID: 257
	public sealed class FeatureFormatter : IMessagePackFormatter<Feature>, IMessagePackFormatter
	{
		// Token: 0x060002FA RID: 762 RVA: 0x00015318 File Offset: 0x00013518
		public void Serialize(ref MessagePackWriter writer, Feature value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(3);
			resolver.GetFormatterWithVerify<LayoutPosition>().Serialize(ref writer, value.Tile1, options);
			resolver.GetFormatterWithVerify<LayoutPosition>().Serialize(ref writer, value.Tile2, options);
			resolver.GetFormatterWithVerify<FeatureType>().Serialize(ref writer, value.Type, options);
		}

		// Token: 0x060002FB RID: 763 RVA: 0x00015374 File Offset: 0x00013574
		public Feature Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			LayoutPosition layoutPosition = default(LayoutPosition);
			LayoutPosition layoutPosition2 = default(LayoutPosition);
			FeatureType featureType = FeatureType.Generic;
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					layoutPosition = resolver.GetFormatterWithVerify<LayoutPosition>().Deserialize(ref reader, options);
					break;
				case 1:
					layoutPosition2 = resolver.GetFormatterWithVerify<LayoutPosition>().Deserialize(ref reader, options);
					break;
				case 2:
					featureType = resolver.GetFormatterWithVerify<FeatureType>().Deserialize(ref reader, options);
					break;
				default:
					reader.Skip();
					break;
				}
			}
			Feature feature = new Feature(layoutPosition, layoutPosition2, featureType);
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return feature;
		}
	}
}
