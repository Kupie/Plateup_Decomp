using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000B6 RID: 182
	public sealed class ProfileEditorView_ResponseDataFormatter : IMessagePackFormatter<ProfileEditorView.ResponseData>, IMessagePackFormatter
	{
		// Token: 0x06000219 RID: 537 RVA: 0x000120B8 File Offset: 0x000102B8
		public void Serialize(ref MessagePackWriter writer, ProfileEditorView.ResponseData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.IsComplete);
		}

		// Token: 0x0600021A RID: 538 RVA: 0x000120D0 File Offset: 0x000102D0
		public ProfileEditorView.ResponseData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			ProfileEditorView.ResponseData responseData = default(ProfileEditorView.ResponseData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					responseData.IsComplete = reader.ReadBoolean();
				}
				else
				{
					reader.Skip();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return responseData;
		}
	}
}
