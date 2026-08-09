using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000051 RID: 81
	public sealed class EntityUpdateFormatter : IMessagePackFormatter<EntityUpdate>, IMessagePackFormatter
	{
		// Token: 0x060000EA RID: 234 RVA: 0x000081E0 File Offset: 0x000063E0
		public void Serialize(ref MessagePackWriter writer, EntityUpdate value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(3);
			resolver.GetFormatterWithVerify<ViewIdentifier>().Serialize(ref writer, value.Identifier, options);
			resolver.GetFormatterWithVerify<IViewData>().Serialize(ref writer, value.Data, options);
			resolver.GetFormatterWithVerify<MessageType>().Serialize(ref writer, value.Type, options);
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00008234 File Offset: 0x00006434
		public EntityUpdate Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			EntityUpdate entityUpdate = default(EntityUpdate);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					entityUpdate.Identifier = resolver.GetFormatterWithVerify<ViewIdentifier>().Deserialize(ref reader, options);
					break;
				case 1:
					entityUpdate.Data = resolver.GetFormatterWithVerify<IViewData>().Deserialize(ref reader, options);
					break;
				case 2:
					entityUpdate.Type = resolver.GetFormatterWithVerify<MessageType>().Deserialize(ref reader, options);
					break;
				default:
					reader.Skip();
					break;
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return entityUpdate;
		}
	}
}
