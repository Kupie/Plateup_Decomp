using System;
using Controllers;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000037 RID: 55
	public sealed class ControlCommandFormatter : IMessagePackFormatter<ControlCommand>, IMessagePackFormatter
	{
		// Token: 0x0600009C RID: 156 RVA: 0x0000692C File Offset: 0x00004B2C
		public void Serialize(ref MessagePackWriter writer, ControlCommand value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(3);
			resolver.GetFormatterWithVerify<SourceIdentifier>().Serialize(ref writer, value.SourceIdentifier, options);
			resolver.GetFormatterWithVerify<CommandType>().Serialize(ref writer, value.Type, options);
			resolver.GetFormatterWithVerify<ICommandData>().Serialize(ref writer, value.Data, options);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00006980 File Offset: 0x00004B80
		public ControlCommand Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			ControlCommand controlCommand = default(ControlCommand);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					controlCommand.SourceIdentifier = resolver.GetFormatterWithVerify<SourceIdentifier>().Deserialize(ref reader, options);
					break;
				case 1:
					controlCommand.Type = resolver.GetFormatterWithVerify<CommandType>().Deserialize(ref reader, options);
					break;
				case 2:
					controlCommand.Data = resolver.GetFormatterWithVerify<ICommandData>().Deserialize(ref reader, options);
					break;
				default:
					reader.Skip();
					break;
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return controlCommand;
		}
	}
}
