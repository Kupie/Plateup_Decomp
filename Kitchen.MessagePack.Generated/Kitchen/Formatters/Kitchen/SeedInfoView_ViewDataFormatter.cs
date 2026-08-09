using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000C9 RID: 201
	public sealed class SeedInfoView_ViewDataFormatter : IMessagePackFormatter<SeedInfoView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000252 RID: 594 RVA: 0x00012D3F File Offset: 0x00010F3F
		public void Serialize(ref MessagePackWriter writer, SeedInfoView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.Write(value.IsSeedOverride);
			writer.Write(value.IsFunctionMode);
		}

		// Token: 0x06000253 RID: 595 RVA: 0x00012D60 File Offset: 0x00010F60
		public SeedInfoView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			SeedInfoView.ViewData viewData = default(SeedInfoView.ViewData);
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
						viewData.IsFunctionMode = reader.ReadBoolean();
					}
				}
				else
				{
					viewData.IsSeedOverride = reader.ReadBoolean();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
