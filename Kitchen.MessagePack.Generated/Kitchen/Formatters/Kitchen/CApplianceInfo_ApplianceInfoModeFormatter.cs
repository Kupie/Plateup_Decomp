using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200001A RID: 26
	public sealed class CApplianceInfo_ApplianceInfoModeFormatter : IMessagePackFormatter<CApplianceInfo.ApplianceInfoMode>, IMessagePackFormatter
	{
		// Token: 0x06000045 RID: 69 RVA: 0x000054E6 File Offset: 0x000036E6
		public void Serialize(ref MessagePackWriter writer, CApplianceInfo.ApplianceInfoMode value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x000054EF File Offset: 0x000036EF
		public CApplianceInfo.ApplianceInfoMode Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (CApplianceInfo.ApplianceInfoMode)reader.ReadInt32();
		}
	}
}
