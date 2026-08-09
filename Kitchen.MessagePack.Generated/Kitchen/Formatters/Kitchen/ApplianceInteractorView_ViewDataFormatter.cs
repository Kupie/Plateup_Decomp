using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000010 RID: 16
	public sealed class ApplianceInteractorView_ViewDataFormatter : IMessagePackFormatter<ApplianceInteractorView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000027 RID: 39 RVA: 0x00004B0D File Offset: 0x00002D0D
		public void Serialize(ref MessagePackWriter writer, ApplianceInteractorView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.Write(value.Process);
			writer.Write(value.IsInteracting);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00004B30 File Offset: 0x00002D30
		public ApplianceInteractorView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			ApplianceInteractorView.ViewData viewData = default(ApplianceInteractorView.ViewData);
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
						viewData.IsInteracting = reader.ReadBoolean();
					}
				}
				else
				{
					viewData.Process = reader.ReadInt32();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
