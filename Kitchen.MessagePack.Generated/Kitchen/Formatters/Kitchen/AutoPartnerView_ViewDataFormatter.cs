using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000015 RID: 21
	public sealed class AutoPartnerView_ViewDataFormatter : IMessagePackFormatter<AutoPartnerView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000036 RID: 54 RVA: 0x00004FC9 File Offset: 0x000031C9
		public void Serialize(ref MessagePackWriter writer, AutoPartnerView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.GroupID);
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00004FE0 File Offset: 0x000031E0
		public AutoPartnerView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			AutoPartnerView.ViewData viewData = default(AutoPartnerView.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					viewData.GroupID = reader.ReadInt32();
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
