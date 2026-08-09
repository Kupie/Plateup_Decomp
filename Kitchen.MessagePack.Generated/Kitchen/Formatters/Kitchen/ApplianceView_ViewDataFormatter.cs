using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000013 RID: 19
	public sealed class ApplianceView_ViewDataFormatter : IMessagePackFormatter<ApplianceView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000030 RID: 48 RVA: 0x00004D6C File Offset: 0x00002F6C
		public void Serialize(ref MessagePackWriter writer, ApplianceView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(6);
			writer.Write(value.ApplianceID);
			writer.Write(value.Broken);
			writer.Write(value.InteractTarget);
			writer.Write(value.DrawUsing);
			writer.Write(value.MarkedForDeletion);
			writer.Write(value.IsOnFire);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00004DC8 File Offset: 0x00002FC8
		public ApplianceView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			ApplianceView.ViewData viewData = default(ApplianceView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.ApplianceID = reader.ReadInt32();
					break;
				case 1:
					viewData.Broken = reader.ReadBoolean();
					break;
				case 2:
					viewData.InteractTarget = reader.ReadBoolean();
					break;
				case 3:
					viewData.DrawUsing = reader.ReadInt32();
					break;
				case 4:
					viewData.MarkedForDeletion = reader.ReadBoolean();
					break;
				case 5:
					viewData.IsOnFire = reader.ReadBoolean();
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
