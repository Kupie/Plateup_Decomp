using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200004A RID: 74
	public sealed class DrinkDataFormatter : IMessagePackFormatter<DrinkData>, IMessagePackFormatter
	{
		// Token: 0x060000D5 RID: 213 RVA: 0x00007C9F File Offset: 0x00005E9F
		public void Serialize(ref MessagePackWriter writer, DrinkData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(3);
			writer.Write(value.Component1);
			writer.Write(value.Component2);
			writer.Write(value.Component3);
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00007CCC File Offset: 0x00005ECC
		public DrinkData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			DrinkData drinkData = default(DrinkData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					drinkData.Component1 = reader.ReadInt32();
					break;
				case 1:
					drinkData.Component2 = reader.ReadInt32();
					break;
				case 2:
					drinkData.Component3 = reader.ReadInt32();
					break;
				default:
					reader.Skip();
					break;
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return drinkData;
		}
	}
}
