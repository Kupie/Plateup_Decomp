using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000077 RID: 119
	public sealed class InstantProcessToolView_ViewDataFormatter : IMessagePackFormatter<InstantProcessToolView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x0600015C RID: 348 RVA: 0x0000E879 File Offset: 0x0000CA79
		public void Serialize(ref MessagePackWriter writer, InstantProcessToolView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.WriteNil();
			writer.Write(value.OnCooldown);
		}

		// Token: 0x0600015D RID: 349 RVA: 0x0000E894 File Offset: 0x0000CA94
		public InstantProcessToolView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			InstantProcessToolView.ViewData viewData = default(InstantProcessToolView.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 1)
				{
					viewData.OnCooldown = reader.ReadBoolean();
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
