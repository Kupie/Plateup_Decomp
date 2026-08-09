using System;
using Kitchen.Layouts;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen.Layouts
{
	// Token: 0x020000FB RID: 251
	public sealed class FeatureTypeFormatter : IMessagePackFormatter<FeatureType>, IMessagePackFormatter
	{
		// Token: 0x060002E8 RID: 744 RVA: 0x00014FDB File Offset: 0x000131DB
		public void Serialize(ref MessagePackWriter writer, FeatureType value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x00014FE4 File Offset: 0x000131E4
		public FeatureType Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (FeatureType)reader.ReadInt32();
		}
	}
}
