using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000096 RID: 150
	public sealed class OptionalFormatter<T> : IMessagePackFormatter<Optional<T>>, IMessagePackFormatter where T : struct, IPackSaved
	{
		// Token: 0x060001B9 RID: 441 RVA: 0x00010390 File Offset: 0x0000E590
		public void Serialize(ref MessagePackWriter writer, Optional<T> value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(2);
			resolver.GetFormatterWithVerify<T>().Serialize(ref writer, value.Value, options);
			writer.Write(value.Exists);
		}

		// Token: 0x060001BA RID: 442 RVA: 0x000103C0 File Offset: 0x0000E5C0
		public Optional<T> Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			Optional<T> optional = default(Optional<T>);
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
						optional.Exists = reader.ReadBoolean();
					}
				}
				else
				{
					optional.Value = resolver.GetFormatterWithVerify<T>().Deserialize(ref reader, options);
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return optional;
		}
	}
}
