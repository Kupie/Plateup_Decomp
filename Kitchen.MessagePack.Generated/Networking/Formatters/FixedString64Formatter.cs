using System;
using MessagePack;
using MessagePack.Formatters;
using Unity.Collections;

namespace Networking.Formatters
{
	// Token: 0x02000119 RID: 281
	[MessagePackFormatter(typeof(FixedString64))]
	public class FixedString64Formatter : IMessagePackFormatter<FixedString64>, IMessagePackFormatter
	{
		// Token: 0x06000342 RID: 834 RVA: 0x00015F9C File Offset: 0x0001419C
		public void Serialize(ref MessagePackWriter writer, FixedString64 value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(value.Length);
			for (int i = 0; i < value.Length; i++)
			{
				writer.Write(value[i]);
			}
		}

		// Token: 0x06000343 RID: 835 RVA: 0x00015FD8 File Offset: 0x000141D8
		public FixedString64 Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			int num = reader.ReadArrayHeader();
			if (num == 0)
			{
				return default(FixedString64);
			}
			FixedString64 fixedString = default(FixedString64);
			for (int i = 0; i < num; i++)
			{
				byte b = reader.ReadByte();
				fixedString.Add(in b);
			}
			return fixedString;
		}

		// Token: 0x04000017 RID: 23
		public static readonly FixedString64Formatter Instance = new FixedString64Formatter();
	}
}
