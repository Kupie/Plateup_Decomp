using System;
using Controllers;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000EC RID: 236
	public sealed class UserInputUpdateFormatter : IMessagePackFormatter<UserInputUpdate>, IMessagePackFormatter
	{
		// Token: 0x060002BB RID: 699 RVA: 0x000148F2 File Offset: 0x00012AF2
		public void Serialize(ref MessagePackWriter writer, UserInputUpdate value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(2);
			resolver.GetFormatterWithVerify<SourceIdentifier>().Serialize(ref writer, value.SourceIdentifier, options);
			resolver.GetFormatterWithVerify<InputUpdateEvent>().Serialize(ref writer, value.Data, options);
		}

		// Token: 0x060002BC RID: 700 RVA: 0x00014928 File Offset: 0x00012B28
		public UserInputUpdate Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			UserInputUpdate userInputUpdate = default(UserInputUpdate);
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
						userInputUpdate.Data = resolver.GetFormatterWithVerify<InputUpdateEvent>().Deserialize(ref reader, options);
					}
				}
				else
				{
					userInputUpdate.SourceIdentifier = resolver.GetFormatterWithVerify<SourceIdentifier>().Deserialize(ref reader, options);
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return userInputUpdate;
		}
	}
}
