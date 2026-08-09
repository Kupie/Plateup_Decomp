using System;
using MessagePack;
using MessagePack.Formatters;
using UnityEngine;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000C2 RID: 194
	public sealed class SaveCardSets_V1Formatter : IMessagePackFormatter<SaveCardSets.V1>, IMessagePackFormatter
	{
		// Token: 0x0600023D RID: 573 RVA: 0x000128B1 File Offset: 0x00010AB1
		public void Serialize(ref MessagePackWriter writer, SaveCardSets.V1 value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(3);
			writer.Write(value.HasLocation);
			writer.Write(value.Tier);
			resolver.GetFormatterWithVerify<Vector3>().Serialize(ref writer, value.Location, options);
		}

		// Token: 0x0600023E RID: 574 RVA: 0x000128EC File Offset: 0x00010AEC
		public SaveCardSets.V1 Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			SaveCardSets.V1 v = default(SaveCardSets.V1);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					v.HasLocation = reader.ReadBoolean();
					break;
				case 1:
					v.Tier = reader.ReadInt32();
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
