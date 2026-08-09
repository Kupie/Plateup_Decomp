using System;
using Controllers;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Controllers
{
	// Token: 0x02000113 RID: 275
	public sealed class InputUpdateEventFormatter : IMessagePackFormatter<InputUpdateEvent>, IMessagePackFormatter
	{
		// Token: 0x06000330 RID: 816 RVA: 0x00015C66 File Offset: 0x00013E66
		public void Serialize(ref MessagePackWriter writer, InputUpdateEvent value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(2);
			writer.Write(value.User);
			resolver.GetFormatterWithVerify<InputState>().Serialize(ref writer, value.State, options);
		}

		// Token: 0x06000331 RID: 817 RVA: 0x00015C94 File Offset: 0x00013E94
		public InputUpdateEvent Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			InputUpdateEvent inputUpdateEvent = default(InputUpdateEvent);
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
						inputUpdateEvent.State = resolver.GetFormatterWithVerify<InputState>().Deserialize(ref reader, options);
					}
				}
				else
				{
					inputUpdateEvent.User = reader.ReadInt32();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return inputUpdateEvent;
		}
	}
}
