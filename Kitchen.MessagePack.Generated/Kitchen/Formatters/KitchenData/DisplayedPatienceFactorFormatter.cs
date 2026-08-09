using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.KitchenData
{
	// Token: 0x02000104 RID: 260
	public sealed class DisplayedPatienceFactorFormatter : IMessagePackFormatter<DisplayedPatienceFactor>, IMessagePackFormatter
	{
		// Token: 0x06000303 RID: 771 RVA: 0x0001556D File Offset: 0x0001376D
		public void Serialize(ref MessagePackWriter writer, DisplayedPatienceFactor value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x06000304 RID: 772 RVA: 0x00015576 File Offset: 0x00013776
		public DisplayedPatienceFactor Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (DisplayedPatienceFactor)reader.ReadInt32();
		}
	}
}
