using System;
using Controllers;
using Kitchen.NetworkSupport;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000AE RID: 174
	public sealed class PlayerInfoFormatter : IMessagePackFormatter<PlayerInfo>, IMessagePackFormatter
	{
		// Token: 0x06000201 RID: 513 RVA: 0x00011894 File Offset: 0x0000FA94
		public void Serialize(ref MessagePackWriter writer, PlayerInfo value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(10);
			writer.WriteNil();
			writer.Write(value.ID);
			resolver.GetFormatterWithVerify<ConnectionType>().Serialize(ref writer, value.Connection, options);
			resolver.GetFormatterWithVerify<SourceIdentifier>().Serialize(ref writer, value.Identifier, options);
			resolver.GetFormatterWithVerify<string>().Serialize(ref writer, value.Username, options);
			resolver.GetFormatterWithVerify<PlayerProfile>().Serialize(ref writer, value.Profile, options);
			writer.Write(value.JoinProgress);
			writer.Write(value.Index);
			writer.WriteNil();
			writer.Write(value.IsReportedDisconnectedByServer);
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00011938 File Offset: 0x0000FB38
		public PlayerInfo Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			PlayerInfo playerInfo = default(PlayerInfo);
			int i = 0;
			while (i < num)
			{
				switch (i)
				{
				case 1:
					playerInfo.ID = reader.ReadInt32();
					break;
				case 2:
					playerInfo.Connection = resolver.GetFormatterWithVerify<ConnectionType>().Deserialize(ref reader, options);
					break;
				case 3:
					playerInfo.Identifier = resolver.GetFormatterWithVerify<SourceIdentifier>().Deserialize(ref reader, options);
					break;
				case 4:
					playerInfo.Username = resolver.GetFormatterWithVerify<string>().Deserialize(ref reader, options);
					break;
				case 5:
					playerInfo.Profile = resolver.GetFormatterWithVerify<PlayerProfile>().Deserialize(ref reader, options);
					break;
				case 6:
					playerInfo.JoinProgress = reader.ReadSingle();
					break;
				case 7:
					playerInfo.Index = reader.ReadInt32();
					break;
				case 8:
					goto IL_0104;
				case 9:
					playerInfo.IsReportedDisconnectedByServer = reader.ReadBoolean();
					break;
				default:
					goto IL_0104;
				}
				IL_010A:
				i++;
				continue;
				IL_0104:
				reader.Skip();
				goto IL_010A;
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return playerInfo;
		}
	}
}
