using System;
using MessagePack;
using MessagePack.Formatters;
using UnityEngine;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000C6 RID: 198
	public sealed class SaveUpgrades_V1Formatter : IMessagePackFormatter<SaveUpgrades.V1>, IMessagePackFormatter
	{
		// Token: 0x06000249 RID: 585 RVA: 0x00012B1A File Offset: 0x00010D1A
		public void Serialize(ref MessagePackWriter writer, SaveUpgrades.V1 value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(3);
			writer.Write(value.ID);
			writer.Write(value.HasLocation);
			resolver.GetFormatterWithVerify<Vector3>().Serialize(ref writer, value.Location, options);
		}

		// Token: 0x0600024A RID: 586 RVA: 0x00012B54 File Offset: 0x00010D54
		public SaveUpgrades.V1 Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			SaveUpgrades.V1 v = default(SaveUpgrades.V1);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					v.ID = reader.ReadInt32();
					break;
				case 1:
					v.HasLocation = reader.ReadBoolean();
					break;
				case 2:
					v.Location = resolver.GetFormatterWithVerify<Vector3>().Deserialize(ref reader, options);
					break;
				default:
					reader.Skip();
					break;
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return v;
		}
	}
}
