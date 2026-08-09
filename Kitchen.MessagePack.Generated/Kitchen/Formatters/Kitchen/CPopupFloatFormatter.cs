using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000027 RID: 39
	public sealed class CPopupFloatFormatter : IMessagePackFormatter<CPopupFloat>, IMessagePackFormatter
	{
		// Token: 0x0600006C RID: 108 RVA: 0x00005E95 File Offset: 0x00004095
		public void Serialize(ref MessagePackWriter writer, CPopupFloat value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.Value);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00005EAC File Offset: 0x000040AC
		public CPopupFloat Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			CPopupFloat cpopupFloat = default(CPopupFloat);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					cpopupFloat.Value = reader.ReadInt32();
				}
				else
				{
					reader.Skip();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return cpopupFloat;
		}
	}
}
