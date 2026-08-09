using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000074 RID: 116
	public sealed class InfoManagerResponseUpdateFormatter : IMessagePackFormatter<InfoManagerResponseUpdate>, IMessagePackFormatter
	{
		// Token: 0x06000153 RID: 339 RVA: 0x0000E6B8 File Offset: 0x0000C8B8
		public void Serialize(ref MessagePackWriter writer, InfoManagerResponseUpdate value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(2);
			writer.Write(value.PlayerID);
			resolver.GetFormatterWithVerify<PlayerProfile>().Serialize(ref writer, value.Profile, options);
		}

		// Token: 0x06000154 RID: 340 RVA: 0x0000E6E8 File Offset: 0x0000C8E8
		public InfoManagerResponseUpdate Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			InfoManagerResponseUpdate infoManagerResponseUpdate = default(InfoManagerResponseUpdate);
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
						infoManagerResponseUpdate.Profile = resolver.GetFormatterWithVerify<PlayerProfile>().Deserialize(ref reader, options);
					}
				}
				else
				{
					infoManagerResponseUpdate.PlayerID = reader.ReadInt32();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return infoManagerResponseUpdate;
		}
	}
}
