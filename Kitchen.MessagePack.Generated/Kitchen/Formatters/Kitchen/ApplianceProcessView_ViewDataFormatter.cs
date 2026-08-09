using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000011 RID: 17
	public sealed class ApplianceProcessView_ViewDataFormatter : IMessagePackFormatter<ApplianceProcessView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x0600002A RID: 42 RVA: 0x00004BC0 File Offset: 0x00002DC0
		public void Serialize(ref MessagePackWriter writer, ApplianceProcessView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(5);
			writer.Write(value.CurrentProcess);
			writer.Write(value.IsBad);
			writer.Write(value.Progress);
			writer.Write(value.IsActive);
			writer.Write(value.IsGhost);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00004C10 File Offset: 0x00002E10
		public ApplianceProcessView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			ApplianceProcessView.ViewData viewData = default(ApplianceProcessView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.CurrentProcess = reader.ReadInt32();
					break;
				case 1:
					viewData.IsBad = reader.ReadBoolean();
					break;
				case 2:
					viewData.Progress = reader.ReadSingle();
					break;
				case 3:
					viewData.IsActive = reader.ReadBoolean();
					break;
				case 4:
					viewData.IsGhost = reader.ReadBoolean();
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
