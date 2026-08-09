using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200003D RID: 61
	public sealed class CreateFranchiseTextView_ViewDataFormatter : IMessagePackFormatter<CreateFranchiseTextView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060000AE RID: 174 RVA: 0x00006E08 File Offset: 0x00005008
		public void Serialize(ref MessagePackWriter writer, CreateFranchiseTextView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(3);
			writer.Write(value.CardCount);
			writer.Write(value.ExpValue);
			writer.Write(value.IsScrapMode);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00006E38 File Offset: 0x00005038
		public CreateFranchiseTextView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			CreateFranchiseTextView.ViewData viewData = default(CreateFranchiseTextView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.CardCount = reader.ReadInt32();
					break;
				case 1:
					viewData.ExpValue = reader.ReadInt32();
					break;
				case 2:
					viewData.IsScrapMode = reader.ReadBoolean();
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
