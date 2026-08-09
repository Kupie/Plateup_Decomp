using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000049 RID: 73
	public sealed class DrawPathableGhostView_ViewDataFormatter : IMessagePackFormatter<DrawPathableGhostView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060000D2 RID: 210 RVA: 0x00007BC9 File Offset: 0x00005DC9
		public void Serialize(ref MessagePackWriter writer, DrawPathableGhostView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(3);
			writer.Write(value.IsPathable);
			writer.Write(value.IsCustomerVisible);
			writer.Write(value.IsEmptyAhead);
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00007BF8 File Offset: 0x00005DF8
		public DrawPathableGhostView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			DrawPathableGhostView.ViewData viewData = default(DrawPathableGhostView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.IsPathable = reader.ReadBoolean();
					break;
				case 1:
					viewData.IsCustomerVisible = reader.ReadBoolean();
					break;
				case 2:
					viewData.IsEmptyAhead = reader.ReadBoolean();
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
