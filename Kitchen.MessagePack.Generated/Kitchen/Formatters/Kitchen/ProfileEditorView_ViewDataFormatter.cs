using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000B7 RID: 183
	public sealed class ProfileEditorView_ViewDataFormatter : IMessagePackFormatter<ProfileEditorView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x0600021C RID: 540 RVA: 0x00012148 File Offset: 0x00010348
		public void Serialize(ref MessagePackWriter writer, ProfileEditorView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.PlayerID);
		}

		// Token: 0x0600021D RID: 541 RVA: 0x00012160 File Offset: 0x00010360
		public ProfileEditorView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			ProfileEditorView.ViewData viewData = default(ProfileEditorView.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					viewData.PlayerID = reader.ReadInt32();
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
