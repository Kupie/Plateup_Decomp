using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200001D RID: 29
	public sealed class CExpChangeFormatter : IMessagePackFormatter<CExpChange>, IMessagePackFormatter
	{
		// Token: 0x0600004E RID: 78 RVA: 0x00005534 File Offset: 0x00003734
		public void Serialize(ref MessagePackWriter writer, CExpChange value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(4);
			resolver.GetFormatterWithVerify<SPlayerLevel>().Serialize(ref writer, value.Old, options);
			resolver.GetFormatterWithVerify<SPlayerLevel>().Serialize(ref writer, value.New, options);
			writer.Write(value.ExpGranted);
			writer.Write(value.ExpIdentifier);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x0000558C File Offset: 0x0000378C
		public CExpChange Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			CExpChange cexpChange = default(CExpChange);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					cexpChange.Old = resolver.GetFormatterWithVerify<SPlayerLevel>().Deserialize(ref reader, options);
					break;
				case 1:
					cexpChange.New = resolver.GetFormatterWithVerify<SPlayerLevel>().Deserialize(ref reader, options);
					break;
				case 2:
					cexpChange.ExpGranted = reader.ReadInt32();
					break;
				case 3:
					cexpChange.ExpIdentifier = reader.ReadInt32();
					break;
				default:
					reader.Skip();
					break;
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return cexpChange;
		}
	}
}
