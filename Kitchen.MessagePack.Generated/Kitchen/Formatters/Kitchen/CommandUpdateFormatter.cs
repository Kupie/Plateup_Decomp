using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000033 RID: 51
	public sealed class CommandUpdateFormatter : IMessagePackFormatter<CommandUpdate>, IMessagePackFormatter
	{
		// Token: 0x06000090 RID: 144 RVA: 0x000066D1 File Offset: 0x000048D1
		public void Serialize(ref MessagePackWriter writer, CommandUpdate value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(1);
			resolver.GetFormatterWithVerify<ICommandUpdate>().Serialize(ref writer, value.Command, options);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x000066F4 File Offset: 0x000048F4
		public CommandUpdate Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			CommandUpdate commandUpdate = default(CommandUpdate);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					commandUpdate.Command = resolver.GetFormatterWithVerify<ICommandUpdate>().Deserialize(ref reader, options);
				}
				else
				{
					reader.Skip();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return commandUpdate;
		}
	}
}
