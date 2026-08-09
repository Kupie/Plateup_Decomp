using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200008A RID: 138
	public sealed class LoadoutPedestalView_ViewDataFormatter : IMessagePackFormatter<LoadoutPedestalView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000195 RID: 405 RVA: 0x0000FAC5 File Offset: 0x0000DCC5
		public void Serialize(ref MessagePackWriter writer, LoadoutPedestalView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.WriteNil();
			writer.Write(value.IsDisabled);
		}

		// Token: 0x06000196 RID: 406 RVA: 0x0000FAE0 File Offset: 0x0000DCE0
		public LoadoutPedestalView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			LoadoutPedestalView.ViewData viewData = default(LoadoutPedestalView.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 1)
				{
					viewData.IsDisabled = reader.ReadBoolean();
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
