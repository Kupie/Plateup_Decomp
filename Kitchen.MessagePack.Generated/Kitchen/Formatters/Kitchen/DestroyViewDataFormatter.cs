using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000043 RID: 67
	public sealed class DestroyViewDataFormatter : IMessagePackFormatter<DestroyViewData>, IMessagePackFormatter
	{
		// Token: 0x060000C0 RID: 192 RVA: 0x00007801 File Offset: 0x00005A01
		public void Serialize(ref MessagePackWriter writer, DestroyViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.PurgeCacheOnly);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00007818 File Offset: 0x00005A18
		public DestroyViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			DestroyViewData destroyViewData = default(DestroyViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					destroyViewData.PurgeCacheOnly = reader.ReadBoolean();
				}
				else
				{
					reader.Skip();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return destroyViewData;
		}
	}
}
