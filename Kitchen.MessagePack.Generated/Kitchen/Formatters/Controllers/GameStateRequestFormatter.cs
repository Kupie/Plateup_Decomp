using System;
using Controllers;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Controllers
{
	// Token: 0x02000111 RID: 273
	public sealed class GameStateRequestFormatter : IMessagePackFormatter<GameStateRequest>, IMessagePackFormatter
	{
		// Token: 0x0600032A RID: 810 RVA: 0x0001591A File Offset: 0x00013B1A
		public void Serialize(ref MessagePackWriter writer, GameStateRequest value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x0600032B RID: 811 RVA: 0x00015923 File Offset: 0x00013B23
		public GameStateRequest Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (GameStateRequest)reader.ReadInt32();
		}
	}
}
