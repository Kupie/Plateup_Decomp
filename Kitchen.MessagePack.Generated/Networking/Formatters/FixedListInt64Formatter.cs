using System;
using MessagePack;
using MessagePack.Formatters;
using Unity.Collections;

namespace Networking.Formatters
{
	// Token: 0x02000118 RID: 280
	[MessagePackFormatter(typeof(FixedListInt64))]
	public class FixedListInt64Formatter : IMessagePackFormatter<FixedListInt64>, IMessagePackFormatter
	{
		// Token: 0x0600033E RID: 830 RVA: 0x00015F04 File Offset: 0x00014104
		public void Serialize(ref MessagePackWriter writer, FixedListInt64 value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(value.Length);
			for (int i = 0; i < value.Length; i++)
			{
				writer.Write(value[i]);
			}
		}

		// Token: 0x0600033F RID: 831 RVA: 0x00015F40 File Offset: 0x00014140
		public FixedListInt64 Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			int num = reader.ReadArrayHeader();
			if (num == 0)
			{
				return default(FixedListInt64);
			}
			FixedListInt64 fixedListInt = default(FixedListInt64);
			for (int i = 0; i < num; i++)
			{
				int num2 = reader.ReadInt32();
				fixedListInt.Add(in num2);
			}
			return fixedListInt;
		}

		// Token: 0x04000016 RID: 22
		public static readonly FixedListInt64Formatter Instance = new FixedListInt64Formatter();
	}
}
