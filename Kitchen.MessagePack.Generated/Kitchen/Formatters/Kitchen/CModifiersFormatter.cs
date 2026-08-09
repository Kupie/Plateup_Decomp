using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000022 RID: 34
	public sealed class CModifiersFormatter : IMessagePackFormatter<CModifiers>, IMessagePackFormatter
	{
		// Token: 0x0600005D RID: 93 RVA: 0x00005B50 File Offset: 0x00003D50
		public void Serialize(ref MessagePackWriter writer, CModifiers value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(1);
			resolver.GetFormatterWithVerify<DataObjectList>().Serialize(ref writer, value.Modifiers, options);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00005B74 File Offset: 0x00003D74
		public CModifiers Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			CModifiers cmodifiers = default(CModifiers);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					cmodifiers.Modifiers = resolver.GetFormatterWithVerify<DataObjectList>().Deserialize(ref reader, options);
				}
				else
				{
					reader.Skip();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return cmodifiers;
		}
	}
}
