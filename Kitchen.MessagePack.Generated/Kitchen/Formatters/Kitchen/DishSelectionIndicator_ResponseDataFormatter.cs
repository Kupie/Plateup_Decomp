using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000047 RID: 71
	public sealed class DishSelectionIndicator_ResponseDataFormatter : IMessagePackFormatter<DishSelectionIndicator.ResponseData>, IMessagePackFormatter
	{
		// Token: 0x060000CC RID: 204 RVA: 0x00007A84 File Offset: 0x00005C84
		public void Serialize(ref MessagePackWriter writer, DishSelectionIndicator.ResponseData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.Write(value.IsComplete);
			writer.Write(value.Dish);
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00007AA8 File Offset: 0x00005CA8
		public DishSelectionIndicator.ResponseData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			DishSelectionIndicator.ResponseData responseData = default(DishSelectionIndicator.ResponseData);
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
						responseData.Dish = reader.ReadInt32();
					}
				}
				else
				{
					responseData.IsComplete = reader.ReadBoolean();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return responseData;
		}
	}
}
