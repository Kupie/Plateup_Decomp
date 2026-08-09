using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000EE RID: 238
	public sealed class VariableProviderView_ViewDataFormatter : IMessagePackFormatter<VariableProviderView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060002C1 RID: 705 RVA: 0x00014A78 File Offset: 0x00012C78
		public void Serialize(ref MessagePackWriter writer, VariableProviderView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.Write(value.ProviderID);
			writer.Write(value.ProviderIndex);
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x00014A9C File Offset: 0x00012C9C
		public VariableProviderView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			VariableProviderView.ViewData viewData = default(VariableProviderView.ViewData);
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
						viewData.ProviderIndex = reader.ReadInt32();
					}
				}
				else
				{
					viewData.ProviderID = reader.ReadInt32();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
