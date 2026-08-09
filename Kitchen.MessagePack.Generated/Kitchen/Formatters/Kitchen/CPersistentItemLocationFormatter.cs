using System;
using MessagePack;
using MessagePack.Formatters;
using UnityEngine;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000023 RID: 35
	public sealed class CPersistentItemLocationFormatter : IMessagePackFormatter<CPersistentItemLocation>, IMessagePackFormatter
	{
		// Token: 0x06000060 RID: 96 RVA: 0x00005BFC File Offset: 0x00003DFC
		public void Serialize(ref MessagePackWriter writer, CPersistentItemLocation value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(1);
			resolver.GetFormatterWithVerify<Vector3>().Serialize(ref writer, value.Position, options);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00005C20 File Offset: 0x00003E20
		public CPersistentItemLocation Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			CPersistentItemLocation cpersistentItemLocation = default(CPersistentItemLocation);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					cpersistentItemLocation.Position = resolver.GetFormatterWithVerify<Vector3>().Deserialize(ref reader, options);
				}
				else
				{
					reader.Skip();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return cpersistentItemLocation;
		}
	}
}
