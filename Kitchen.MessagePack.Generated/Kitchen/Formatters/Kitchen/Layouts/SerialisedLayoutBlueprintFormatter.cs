using System;
using System.Buffers;
using Kitchen.Layouts;
using MessagePack;
using MessagePack.Formatters;
using MessagePack.Internal;

namespace Kitchen.Formatters.Kitchen.Layouts
{
	// Token: 0x02000100 RID: 256
	public sealed class SerialisedLayoutBlueprintFormatter : IMessagePackFormatter<SerialisedLayoutBlueprint>, IMessagePackFormatter
	{
		// Token: 0x060002F7 RID: 759 RVA: 0x00015286 File Offset: 0x00013486
		public void Serialize(ref MessagePackWriter writer, SerialisedLayoutBlueprint value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.Data);
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x0001529C File Offset: 0x0001349C
		public SerialisedLayoutBlueprint Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			byte[] array = null;
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					ReadOnlySequence<byte>? readOnlySequence = reader.ReadBytes();
					array = CodeGenHelpers.GetArrayFromNullableSequence(in readOnlySequence);
				}
				else
				{
					reader.Skip();
				}
			}
			SerialisedLayoutBlueprint serialisedLayoutBlueprint = new SerialisedLayoutBlueprint(array);
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return serialisedLayoutBlueprint;
		}
	}
}
