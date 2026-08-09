using System;
using MessagePack;
using MessagePack.Formatters;
using Platforms;

namespace Kitchen.Formatters.Platforms
{
	// Token: 0x02000008 RID: 8
	public sealed class PlatformUserFormatter : IMessagePackFormatter<PlatformUser>, IMessagePackFormatter
	{
		// Token: 0x0600000F RID: 15 RVA: 0x0000444D File Offset: 0x0000264D
		public void Serialize(ref MessagePackWriter writer, PlatformUser value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(2);
			resolver.GetFormatterWithVerify<PlatformType>().Serialize(ref writer, value.Platform, options);
			writer.Write(value.Identifier);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x0000447C File Offset: 0x0000267C
		public PlatformUser Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			PlatformUser platformUser = default(PlatformUser);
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
						platformUser.Identifier = reader.ReadInt32();
					}
				}
				else
				{
					platformUser.Platform = resolver.GetFormatterWithVerify<PlatformType>().Deserialize(ref reader, options);
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return platformUser;
		}
	}
}
