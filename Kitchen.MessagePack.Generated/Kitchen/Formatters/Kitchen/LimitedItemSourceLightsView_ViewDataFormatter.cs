using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000087 RID: 135
	public sealed class LimitedItemSourceLightsView_ViewDataFormatter : IMessagePackFormatter<LimitedItemSourceLightsView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x0600018C RID: 396 RVA: 0x0000F720 File Offset: 0x0000D920
		public void Serialize(ref MessagePackWriter writer, LimitedItemSourceLightsView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.Write(value.DisplayedType);
			writer.Write(value.Amount);
		}

		// Token: 0x0600018D RID: 397 RVA: 0x0000F744 File Offset: 0x0000D944
		public LimitedItemSourceLightsView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			LimitedItemSourceLightsView.ViewData viewData = default(LimitedItemSourceLightsView.ViewData);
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
						viewData.Amount = reader.ReadInt32();
					}
				}
				else
				{
					viewData.DisplayedType = reader.ReadInt32();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
