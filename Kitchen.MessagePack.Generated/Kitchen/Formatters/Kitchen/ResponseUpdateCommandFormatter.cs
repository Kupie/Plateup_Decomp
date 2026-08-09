using System;
using Controllers;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000BE RID: 190
	public sealed class ResponseUpdateCommandFormatter : IMessagePackFormatter<ResponseUpdateCommand>, IMessagePackFormatter
	{
		// Token: 0x06000231 RID: 561 RVA: 0x000125F0 File Offset: 0x000107F0
		public void Serialize(ref MessagePackWriter writer, ResponseUpdateCommand value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(4);
			resolver.GetFormatterWithVerify<SourceIdentifier>().Serialize(ref writer, value.SourceIdentifier, options);
			resolver.GetFormatterWithVerify<IResponseData>().Serialize(ref writer, value.Data, options);
			resolver.GetFormatterWithVerify<Type>().Serialize(ref writer, value.HandleType, options);
			resolver.GetFormatterWithVerify<ViewIdentifier>().Serialize(ref writer, value.ViewSourceIdentifier, options);
		}

		// Token: 0x06000232 RID: 562 RVA: 0x00012658 File Offset: 0x00010858
		public ResponseUpdateCommand Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			SourceIdentifier sourceIdentifier = default(SourceIdentifier);
			IResponseData responseData = null;
			Type type = null;
			ViewIdentifier viewIdentifier = default(ViewIdentifier);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					sourceIdentifier = resolver.GetFormatterWithVerify<SourceIdentifier>().Deserialize(ref reader, options);
					break;
				case 1:
					responseData = resolver.GetFormatterWithVerify<IResponseData>().Deserialize(ref reader, options);
					break;
				case 2:
					type = resolver.GetFormatterWithVerify<Type>().Deserialize(ref reader, options);
					break;
				case 3:
					viewIdentifier = resolver.GetFormatterWithVerify<ViewIdentifier>().Deserialize(ref reader, options);
					break;
				default:
					reader.Skip();
					break;
				}
			}
			ResponseUpdateCommand responseUpdateCommand = new ResponseUpdateCommand(sourceIdentifier, responseData, type, viewIdentifier);
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return responseUpdateCommand;
		}
	}
}
