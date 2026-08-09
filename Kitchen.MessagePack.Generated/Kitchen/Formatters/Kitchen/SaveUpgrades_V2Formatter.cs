using System;
using MessagePack;
using MessagePack.Formatters;
using UnityEngine;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000C7 RID: 199
	public sealed class SaveUpgrades_V2Formatter : IMessagePackFormatter<SaveUpgrades.V2>, IMessagePackFormatter
	{
		// Token: 0x0600024C RID: 588 RVA: 0x00012C0C File Offset: 0x00010E0C
		public void Serialize(ref MessagePackWriter writer, SaveUpgrades.V2 value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(4);
			writer.Write(value.ID);
			writer.Write(value.IsFromLevel);
			writer.Write(value.HasLocation);
			resolver.GetFormatterWithVerify<Vector3>().Serialize(ref writer, value.Location, options);
		}

		// Token: 0x0600024D RID: 589 RVA: 0x00012C5C File Offset: 0x00010E5C
		public SaveUpgrades.V2 Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			SaveUpgrades.V2 v = default(SaveUpgrades.V2);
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
					v.HasLocation = reader.ReadBoolean();
					break;
				case 3:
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
