using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000D4 RID: 212
	public sealed class SpeedrunScoreFormatter : IMessagePackFormatter<SpeedrunScore>, IMessagePackFormatter
	{
		// Token: 0x06000273 RID: 627 RVA: 0x0001365B File Offset: 0x0001185B
		public void Serialize(ref MessagePackWriter writer, SpeedrunScore value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(1);
			resolver.GetFormatterWithVerify<TimeSpan>().Serialize(ref writer, value.Duration, options);
		}

		// Token: 0x06000274 RID: 628 RVA: 0x00013680 File Offset: 0x00011880
		public SpeedrunScore Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			TimeSpan timeSpan = default(TimeSpan);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					timeSpan = resolver.GetFormatterWithVerify<TimeSpan>().Deserialize(ref reader, options);
				}
				else
				{
					reader.Skip();
				}
			}
			SpeedrunScore speedrunScore = new SpeedrunScore(timeSpan);
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return speedrunScore;
		}
	}
}
