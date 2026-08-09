using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000036 RID: 54
	public sealed class ContractChoiceView_ViewDataFormatter : IMessagePackFormatter<ContractChoiceView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000099 RID: 153 RVA: 0x0000689C File Offset: 0x00004A9C
		public void Serialize(ref MessagePackWriter writer, ContractChoiceView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.Contract);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x000068B4 File Offset: 0x00004AB4
		public ContractChoiceView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			ContractChoiceView.ViewData viewData = default(ContractChoiceView.ViewData);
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
