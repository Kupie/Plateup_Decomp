using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000B9 RID: 185
	public sealed class ProfileIdentifierFormatter : IMessagePackFormatter<ProfileIdentifier>, IMessagePackFormatter
	{
		// Token: 0x06000222 RID: 546 RVA: 0x000121F1 File Offset: 0x000103F1
		public void Serialize(ref MessagePackWriter writer, ProfileIdentifier value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(1);
			resolver.GetFormatterWithVerify<string>().Serialize(ref writer, value._Value, options);
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00012214 File Offset: 0x00010414
		public ProfileIdentifier Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			ProfileIdentifier profileIdentifier = default(ProfileIdentifier);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					profileIdentifier._Value = resolver.GetFormatterWithVerify<string>().Deserialize(ref reader, options);
				}
				else
				{
					reader.Skip();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return profileIdentifier;
		}
	}
}
