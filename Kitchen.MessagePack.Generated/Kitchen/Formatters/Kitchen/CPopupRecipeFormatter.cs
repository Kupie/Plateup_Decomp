using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000028 RID: 40
	public sealed class CPopupRecipeFormatter : IMessagePackFormatter<CPopupRecipe>, IMessagePackFormatter
	{
		// Token: 0x0600006F RID: 111 RVA: 0x00005F24 File Offset: 0x00004124
		public void Serialize(ref MessagePackWriter writer, CPopupRecipe value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.ID);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00005F3C File Offset: 0x0000413C
		public CPopupRecipe Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			CPopupRecipe cpopupRecipe = default(CPopupRecipe);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					cpopupRecipe.ID = reader.ReadInt32();
				}
				else
				{
					reader.Skip();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return cpopupRecipe;
		}
	}
}
