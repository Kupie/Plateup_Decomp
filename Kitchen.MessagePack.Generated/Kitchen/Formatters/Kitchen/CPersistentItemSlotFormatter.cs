using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000024 RID: 36
	public sealed class CPersistentItemSlotFormatter : IMessagePackFormatter<CPersistentItemSlot>, IMessagePackFormatter
	{
		// Token: 0x06000063 RID: 99 RVA: 0x00005CA8 File Offset: 0x00003EA8
		public void Serialize(ref MessagePackWriter writer, CPersistentItemSlot value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.SlotID);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00005CC0 File Offset: 0x00003EC0
		public CPersistentItemSlot Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			CPersistentItemSlot cpersistentItemSlot = default(CPersistentItemSlot);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					cpersistentItemSlot.SlotID = reader.ReadInt32();
				}
				else
				{
					reader.Skip();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return cpersistentItemSlot;
		}
	}
}
