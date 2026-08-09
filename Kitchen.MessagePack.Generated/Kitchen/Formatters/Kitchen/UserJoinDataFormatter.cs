using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000ED RID: 237
	public sealed class UserJoinDataFormatter : IMessagePackFormatter<UserJoinData>, IMessagePackFormatter
	{
		// Token: 0x060002BE RID: 702 RVA: 0x000149CC File Offset: 0x00012BCC
		public void Serialize(ref MessagePackWriter writer, UserJoinData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(1);
			resolver.GetFormatterWithVerify<string>().Serialize(ref writer, value.Version, options);
		}

		// Token: 0x060002BF RID: 703 RVA: 0x000149F0 File Offset: 0x00012BF0
		public UserJoinData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			UserJoinData userJoinData = default(UserJoinData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					userJoinData.Version = resolver.GetFormatterWithVerify<string>().Deserialize(ref reader, options);
				}
				else
				{
					reader.Skip();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return userJoinData;
		}
	}
}
