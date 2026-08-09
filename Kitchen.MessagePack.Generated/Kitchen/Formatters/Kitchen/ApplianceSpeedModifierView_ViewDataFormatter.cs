using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000012 RID: 18
	public sealed class ApplianceSpeedModifierView_ViewDataFormatter : IMessagePackFormatter<ApplianceSpeedModifierView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x0600002D RID: 45 RVA: 0x00004CDD File Offset: 0x00002EDD
		public void Serialize(ref MessagePackWriter writer, ApplianceSpeedModifierView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.Speed);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00004CF4 File Offset: 0x00002EF4
		public ApplianceSpeedModifierView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			ApplianceSpeedModifierView.ViewData viewData = default(ApplianceSpeedModifierView.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					viewData.Speed = reader.ReadSingle();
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
