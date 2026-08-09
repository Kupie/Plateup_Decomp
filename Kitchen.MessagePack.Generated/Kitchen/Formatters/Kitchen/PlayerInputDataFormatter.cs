using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000AF RID: 175
	public sealed class PlayerInputDataFormatter : IMessagePackFormatter<PlayerInputData>, IMessagePackFormatter
	{
		// Token: 0x06000204 RID: 516 RVA: 0x00011A75 File Offset: 0x0000FC75
		public void Serialize(ref MessagePackWriter writer, PlayerInputData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(2);
			writer.Write(value.PlayerID);
			resolver.GetFormatterWithVerify<CInputData>().Serialize(ref writer, value.Input, options);
		}

		// Token: 0x06000205 RID: 517 RVA: 0x00011AA4 File Offset: 0x0000FCA4
		public PlayerInputData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			PlayerInputData playerInputData = default(PlayerInputData);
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
						playerInputData.Input = resolver.GetFormatterWithVerify<CInputData>().Deserialize(ref reader, options);
					}
				}
				else
				{
					playerInputData.PlayerID = reader.ReadInt32();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return playerInputData;
		}
	}
}
