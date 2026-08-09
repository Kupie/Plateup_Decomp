using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000035 RID: 53
	public sealed class ContractBubbleView_ViewDataFormatter : IMessagePackFormatter<ContractBubbleView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000096 RID: 150 RVA: 0x0000680C File Offset: 0x00004A0C
		public void Serialize(ref MessagePackWriter writer, ContractBubbleView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.Contract);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00006824 File Offset: 0x00004A24
		public ContractBubbleView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			ContractBubbleView.ViewData viewData = default(ContractBubbleView.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					viewData.Contract = reader.ReadInt32();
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
