using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200003B RID: 59
	public sealed class CrateInboxView_ViewDataFormatter : IMessagePackFormatter<CrateInboxView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060000A8 RID: 168 RVA: 0x00006CE9 File Offset: 0x00004EE9
		public void Serialize(ref MessagePackWriter writer, CrateInboxView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.Amount);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00006D00 File Offset: 0x00004F00
		public CrateInboxView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			CrateInboxView.ViewData viewData = default(CrateInboxView.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					viewData.Amount = reader.ReadInt32();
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
