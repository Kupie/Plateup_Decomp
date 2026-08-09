using System;
using Controllers;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;
using UnityEngine;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000072 RID: 114
	public sealed class InfoManagerPlayerDetailFormatter : IMessagePackFormatter<InfoManagerPlayerDetail>, IMessagePackFormatter
	{
		// Token: 0x0600014D RID: 333 RVA: 0x0000E434 File Offset: 0x0000C634
		public void Serialize(ref MessagePackWriter writer, InfoManagerPlayerDetail value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(8);
			writer.Write(value.ID);
			resolver.GetFormatterWithVerify<SourceIdentifier>().Serialize(ref writer, value.Identifier, options);
			resolver.GetFormatterWithVerify<string>().Serialize(ref writer, value.MainName, options);
			resolver.GetFormatterWithVerify<string>().Serialize(ref writer, value.SubName, options);
			writer.Write(value.Index);
			writer.Write(value.JoinProgress);
			resolver.GetFormatterWithVerify<Color>().Serialize(ref writer, value.Colour, options);
			resolver.GetFormatterWithVerify<DataObjectList>().Serialize(ref writer, value.Cosmetics, options);
		}

		// Token: 0x0600014E RID: 334 RVA: 0x0000E4D0 File Offset: 0x0000C6D0
		public InfoManagerPlayerDetail Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			InfoManagerPlayerDetail infoManagerPlayerDetail = default(InfoManagerPlayerDetail);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					infoManagerPlayerDetail.ID = reader.ReadInt32();
					break;
				case 1:
					infoManagerPlayerDetail.Identifier = resolver.GetFormatterWithVerify<SourceIdentifier>().Deserialize(ref reader, options);
					break;
				case 2:
					infoManagerPlayerDetail.MainName = resolver.GetFormatterWithVerify<string>().Deserialize(ref reader, options);
					break;
				case 3:
					infoManagerPlayerDetail.SubName = resolver.GetFormatterWithVerify<string>().Deserialize(ref reader, options);
					break;
				case 4:
					infoManagerPlayerDetail.Index = reader.ReadInt32();
					break;
				case 5:
					infoManagerPlayerDetail.JoinProgress = reader.ReadSingle();
					break;
				case 6:
					infoManagerPlayerDetail.Colour = resolver.GetFormatterWithVerify<Color>().Deserialize(ref reader, options);
					break;
				case 7:
					infoManagerPlayerDetail.Cosmetics = resolver.GetFormatterWithVerify<DataObjectList>().Deserialize(ref reader, options);
					break;
				default:
					reader.Skip();
					break;
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return infoManagerPlayerDetail;
		}
	}
}
