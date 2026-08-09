using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200002F RID: 47
	public sealed class CardSelectorView_ViewDataFormatter : IMessagePackFormatter<CardSelectorView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000084 RID: 132 RVA: 0x00006489 File Offset: 0x00004689
		public void Serialize(ref MessagePackWriter writer, CardSelectorView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(4);
			writer.Write(value.CardID);
			writer.Write(value.CardIndex);
			writer.Write(value.CardCount);
			writer.Write(value.HasFranchise);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x000064C4 File Offset: 0x000046C4
		public CardSelectorView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			CardSelectorView.ViewData viewData = default(CardSelectorView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.CardID = reader.ReadInt32();
					break;
				case 1:
					viewData.CardIndex = reader.ReadInt32();
					break;
				case 2:
					viewData.CardCount = reader.ReadInt32();
					break;
				case 3:
					viewData.HasFranchise = reader.ReadBoolean();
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
