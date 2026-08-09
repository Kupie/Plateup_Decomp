using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000026 RID: 38
	public sealed class CPopupEndDayDataFormatter : IMessagePackFormatter<CPopupEndDayData>, IMessagePackFormatter
	{
		// Token: 0x06000069 RID: 105 RVA: 0x00005DE4 File Offset: 0x00003FE4
		public void Serialize(ref MessagePackWriter writer, CPopupEndDayData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.Write(value.Base);
			writer.Write(value.PlayerBonus);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00005E08 File Offset: 0x00004008
		public CPopupEndDayData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			CPopupEndDayData cpopupEndDayData = default(CPopupEndDayData);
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
						cpopupEndDayData.PlayerBonus = reader.ReadInt32();
					}
				}
				else
				{
					cpopupEndDayData.Base = reader.ReadInt32();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return cpopupEndDayData;
		}
	}
}
