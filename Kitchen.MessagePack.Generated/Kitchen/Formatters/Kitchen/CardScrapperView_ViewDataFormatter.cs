using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200002E RID: 46
	public sealed class CardScrapperView_ViewDataFormatter : IMessagePackFormatter<CardScrapperView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000081 RID: 129 RVA: 0x000063D9 File Offset: 0x000045D9
		public void Serialize(ref MessagePackWriter writer, CardScrapperView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.Write(value.HasFranchise);
			writer.Write(value.FranchiseExpValue);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x000063FC File Offset: 0x000045FC
		public CardScrapperView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			CardScrapperView.ViewData viewData = default(CardScrapperView.ViewData);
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
						viewData.FranchiseExpValue = reader.ReadInt32();
					}
				}
				else
				{
					viewData.HasFranchise = reader.ReadBoolean();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
