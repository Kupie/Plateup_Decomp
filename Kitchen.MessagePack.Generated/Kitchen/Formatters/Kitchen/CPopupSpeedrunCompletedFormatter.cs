using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000029 RID: 41
	public sealed class CPopupSpeedrunCompletedFormatter : IMessagePackFormatter<CPopupSpeedrunCompleted>, IMessagePackFormatter
	{
		// Token: 0x06000072 RID: 114 RVA: 0x00005FB4 File Offset: 0x000041B4
		public void Serialize(ref MessagePackWriter writer, CPopupSpeedrunCompleted value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.Write(value.ThisRunMilliseconds);
			writer.Write(value.PreviousBestMilliseconds);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00005FD8 File Offset: 0x000041D8
		public CPopupSpeedrunCompleted Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			CPopupSpeedrunCompleted cpopupSpeedrunCompleted = default(CPopupSpeedrunCompleted);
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
						cpopupSpeedrunCompleted.PreviousBestMilliseconds = reader.ReadInt32();
					}
				}
				else
				{
					cpopupSpeedrunCompleted.ThisRunMilliseconds = reader.ReadInt32();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return cpopupSpeedrunCompleted;
		}
	}
}
