using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000BD RID: 189
	public sealed class RerollBlueprintView_ViewDataFormatter : IMessagePackFormatter<RerollBlueprintView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x0600022E RID: 558 RVA: 0x0001253C File Offset: 0x0001073C
		public void Serialize(ref MessagePackWriter writer, RerollBlueprintView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.Write(value.Price);
			writer.Write(value.PlayerMoney);
		}

		// Token: 0x0600022F RID: 559 RVA: 0x00012560 File Offset: 0x00010760
		public RerollBlueprintView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			RerollBlueprintView.ViewData viewData = default(RerollBlueprintView.ViewData);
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
						viewData.PlayerMoney = reader.ReadInt32();
					}
				}
				else
				{
					viewData.Price = reader.ReadInt32();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
