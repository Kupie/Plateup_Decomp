using System;
using MessagePack;
using MessagePack.Formatters;
using Unity.Collections;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000020 RID: 32
	public sealed class CLocationChoiceFormatter : IMessagePackFormatter<CLocationChoice>, IMessagePackFormatter
	{
		// Token: 0x06000057 RID: 87 RVA: 0x00005874 File Offset: 0x00003A74
		public void Serialize(ref MessagePackWriter writer, CLocationChoice value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(11);
			resolver.GetFormatterWithVerify<SaveState>().Serialize(ref writer, value.State, options);
			writer.Write(value.Slot);
			writer.Write(value.Setting);
			resolver.GetFormatterWithVerify<Seed>().Serialize(ref writer, value.Seed, options);
			writer.Write(value.FranchiseTier);
			resolver.GetFormatterWithVerify<FixedString64>().Serialize(ref writer, value.RestaurantName, options);
			resolver.GetFormatterWithVerify<FixedString64>().Serialize(ref writer, value.RestaurantSafeName, options);
			writer.Write(value.Day);
			writer.Write(value.MainDish);
			writer.Write(value.RunID);
			writer.Write(value.RunHeat);
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00005930 File Offset: 0x00003B30
		public CLocationChoice Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			CLocationChoice clocationChoice = default(CLocationChoice);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					clocationChoice.State = resolver.GetFormatterWithVerify<SaveState>().Deserialize(ref reader, options);
					break;
				case 1:
					clocationChoice.Slot = reader.ReadInt32();
					break;
				case 2:
					clocationChoice.Setting = reader.ReadInt32();
					break;
				case 3:
					clocationChoice.Seed = resolver.GetFormatterWithVerify<Seed>().Deserialize(ref reader, options);
					break;
				case 4:
					clocationChoice.FranchiseTier = reader.ReadInt32();
					break;
				case 5:
					clocationChoice.RestaurantName = resolver.GetFormatterWithVerify<FixedString64>().Deserialize(ref reader, options);
					break;
				case 6:
					clocationChoice.RestaurantSafeName = resolver.GetFormatterWithVerify<FixedString64>().Deserialize(ref reader, options);
					break;
				case 7:
					clocationChoice.Day = reader.ReadInt32();
					break;
				case 8:
					clocationChoice.MainDish = reader.ReadInt32();
					break;
				case 9:
					clocationChoice.RunID = reader.ReadInt32();
					break;
				case 10:
					clocationChoice.RunHeat = reader.ReadInt32();
					break;
				default:
					reader.Skip();
					break;
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return clocationChoice;
		}
	}
}
