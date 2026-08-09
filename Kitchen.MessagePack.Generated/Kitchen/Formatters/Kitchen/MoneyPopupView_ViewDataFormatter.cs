using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200008F RID: 143
	public sealed class MoneyPopupView_ViewDataFormatter : IMessagePackFormatter<MoneyPopupView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060001A4 RID: 420 RVA: 0x0000FD0C File Offset: 0x0000DF0C
		public void Serialize(ref MessagePackWriter writer, MoneyPopupView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.Write(value.Amount);
			writer.Write(value.TwitchBits);
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0000FD30 File Offset: 0x0000DF30
		public MoneyPopupView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			MoneyPopupView.ViewData viewData = default(MoneyPopupView.ViewData);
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
						viewData.TwitchBits = reader.ReadInt32();
					}
				}
				else
				{
					viewData.Amount = reader.ReadInt32();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
