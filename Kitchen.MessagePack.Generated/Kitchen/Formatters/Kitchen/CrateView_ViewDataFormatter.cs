using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200003C RID: 60
	public sealed class CrateView_ViewDataFormatter : IMessagePackFormatter<CrateView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060000AB RID: 171 RVA: 0x00006D78 File Offset: 0x00004F78
		public void Serialize(ref MessagePackWriter writer, CrateView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.Prefab);
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00006D90 File Offset: 0x00004F90
		public CrateView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			CrateView.ViewData viewData = default(CrateView.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					viewData.Prefab = reader.ReadInt32();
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
