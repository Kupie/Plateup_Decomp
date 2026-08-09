using System;
using Controllers;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200001F RID: 31
	public sealed class CInputDataFormatter : IMessagePackFormatter<CInputData>, IMessagePackFormatter
	{
		// Token: 0x06000054 RID: 84 RVA: 0x00005779 File Offset: 0x00003979
		public void Serialize(ref MessagePackWriter writer, CInputData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(4);
			writer.WriteNil();
			resolver.GetFormatterWithVerify<InputState>().Serialize(ref writer, value.State, options);
			writer.Write(value.IsCaptured);
			writer.Write(value.IsDisconnected);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x000057B8 File Offset: 0x000039B8
		public CInputData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			CInputData cinputData = default(CInputData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 1:
					cinputData.State = resolver.GetFormatterWithVerify<InputState>().Deserialize(ref reader, options);
					break;
				case 2:
					cinputData.IsCaptured = reader.ReadBoolean();
					break;
				case 3:
					cinputData.IsDisconnected = reader.ReadBoolean();
					break;
				default:
					reader.Skip();
					break;
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return cinputData;
		}
	}
}
