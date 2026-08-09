using System;
using MessagePack;
using MessagePack.Formatters;
using UnityEngine;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000A5 RID: 165
	public sealed class PackSaveUpgrades_V2Formatter : IMessagePackFormatter<PackSaveUpgrades.V2>, IMessagePackFormatter
	{
		// Token: 0x060001E6 RID: 486 RVA: 0x000110A8 File Offset: 0x0000F2A8
		public void Serialize(ref MessagePackWriter writer, PackSaveUpgrades.V2 value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(4);
			writer.Write(value.ID);
			writer.Write(value.IsFromLevel);
			resolver.GetFormatterWithVerify<Vector3>().Serialize(ref writer, value.Location, options);
			writer.Write(value.HasLocation);
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x000110F8 File Offset: 0x0000F2F8
		public PackSaveUpgrades.V2 Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			PackSaveUpgrades.V2 v = default(PackSaveUpgrades.V2);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					v.ID = reader.ReadInt32();
					break;
				case 1:
					v.IsFromLevel = reader.ReadBoolean();
					break;
				case 2:
					v.Location = resolver.GetFormatterWithVerify<Vector3>().Deserialize(ref reader, options);
					break;
				case 3:
					v.HasLocation = reader.ReadBoolean();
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
