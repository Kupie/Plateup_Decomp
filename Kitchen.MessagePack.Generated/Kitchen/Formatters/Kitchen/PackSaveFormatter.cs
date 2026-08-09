using System;
using System.Collections.Generic;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200009F RID: 159
	public sealed class PackSaveFormatter : IMessagePackFormatter<PackSave>, IMessagePackFormatter
	{
		// Token: 0x060001D4 RID: 468 RVA: 0x00010AF3 File Offset: 0x0000ECF3
		public void Serialize(ref MessagePackWriter writer, PackSave value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(2);
			writer.Write(value.SaveVersion);
			resolver.GetFormatterWithVerify<List<ISaveObject>>().Serialize(ref writer, value.SaveObjects, options);
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x00010B20 File Offset: 0x0000ED20
		public PackSave Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			PackSave packSave = default(PackSave);
			for (int i = 0; i < num; i++)
			{
				if (i != 0)
				{
					if (i != 1)
					{
						reader.Skip();
					}
					else
					{
						packSave.SaveObjects = resolver.GetFormatterWithVerify<List<ISaveObject>>().Deserialize(ref reader, options);
					}
				}
				else
				{
					packSave.SaveVersion = reader.ReadInt32();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return packSave;
		}
	}
}
