using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200000F RID: 15
	public sealed class ApplianceInteractionView_ViewDataFormatter : IMessagePackFormatter<ApplianceInteractionView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000024 RID: 36 RVA: 0x00004A5F File Offset: 0x00002C5F
		public void Serialize(ref MessagePackWriter writer, ApplianceInteractionView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.Write(value.IsBeingActedOn);
			writer.Write(value.IsBeingGrabbed);
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00004A80 File Offset: 0x00002C80
		public ApplianceInteractionView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			ApplianceInteractionView.ViewData viewData = default(ApplianceInteractionView.ViewData);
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
						viewData.IsBeingGrabbed = reader.ReadBoolean();
					}
				}
				else
				{
					viewData.IsBeingActedOn = reader.ReadBoolean();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
