using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200008E RID: 142
	public sealed class MoneyDisplayView_ViewDataFormatter : IMessagePackFormatter<MoneyDisplayView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060001A1 RID: 417 RVA: 0x0000FC7C File Offset: 0x0000DE7C
		public void Serialize(ref MessagePackWriter writer, MoneyDisplayView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.Money);
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0000FC94 File Offset: 0x0000DE94
		public MoneyDisplayView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			MoneyDisplayView.ViewData viewData = default(MoneyDisplayView.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					viewData.Money = reader.ReadInt32();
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
