using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200002D RID: 45
	public sealed class CardPedestalView_ViewDataFormatter : IMessagePackFormatter<CardPedestalView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x0600007E RID: 126 RVA: 0x000062BC File Offset: 0x000044BC
		public void Serialize(ref MessagePackWriter writer, CardPedestalView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(5);
			writer.Write(value.IsSelected);
			writer.Write(value.BlockedBy);
			writer.Write(value.UnselectableTooManyCards);
			writer.Write(value.CardID);
			writer.Write(value.IsForcedCard);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0000630C File Offset: 0x0000450C
		public CardPedestalView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			CardPedestalView.ViewData viewData = default(CardPedestalView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.IsSelected = reader.ReadBoolean();
					break;
				case 1:
					viewData.BlockedBy = reader.ReadInt32();
					break;
				case 2:
					viewData.UnselectableTooManyCards = reader.ReadBoolean();
					break;
				case 3:
					viewData.CardID = reader.ReadInt32();
					break;
				case 4:
					viewData.IsForcedCard = reader.ReadBoolean();
					break;
				default:
					reader.Skip();
					break;
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
