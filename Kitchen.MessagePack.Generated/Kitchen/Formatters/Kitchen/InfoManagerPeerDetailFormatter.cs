using System;
using Controllers;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000071 RID: 113
	public sealed class InfoManagerPeerDetailFormatter : IMessagePackFormatter<InfoManagerPeerDetail>, IMessagePackFormatter
	{
		// Token: 0x0600014A RID: 330 RVA: 0x0000E334 File Offset: 0x0000C534
		public void Serialize(ref MessagePackWriter writer, InfoManagerPeerDetail value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(3);
			resolver.GetFormatterWithVerify<SourceIdentifier>().Serialize(ref writer, value.Identifier, options);
			resolver.GetFormatterWithVerify<string>().Serialize(ref writer, value.MainName, options);
			writer.Write(value.HasPlayers);
		}

		// Token: 0x0600014B RID: 331 RVA: 0x0000E374 File Offset: 0x0000C574
		public InfoManagerPeerDetail Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			InfoManagerPeerDetail infoManagerPeerDetail = default(InfoManagerPeerDetail);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					infoManagerPeerDetail.Identifier = resolver.GetFormatterWithVerify<SourceIdentifier>().Deserialize(ref reader, options);
					break;
				case 1:
					infoManagerPeerDetail.MainName = resolver.GetFormatterWithVerify<string>().Deserialize(ref reader, options);
					break;
				case 2:
					infoManagerPeerDetail.HasPlayers = reader.ReadBoolean();
					break;
				default:
					reader.Skip();
					break;
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return infoManagerPeerDetail;
		}
	}
}
