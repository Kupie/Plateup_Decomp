using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200003A RID: 58
	public sealed class CostumeChangeIndicator_ViewDataFormatter : IMessagePackFormatter<CostumeChangeIndicator.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060000A5 RID: 165 RVA: 0x00006C54 File Offset: 0x00004E54
		public void Serialize(ref MessagePackWriter writer, CostumeChangeIndicator.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.WriteNil();
			writer.Write(value.Player);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00006C70 File Offset: 0x00004E70
		public CostumeChangeIndicator.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			CostumeChangeIndicator.ViewData viewData = default(CostumeChangeIndicator.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 1)
				{
					viewData.Player = reader.ReadInt32();
				}
				else
				{
					reader.Skip();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
