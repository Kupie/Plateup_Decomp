using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200008C RID: 140
	public sealed class MaintainInViewDataFormatter : IMessagePackFormatter<MaintainInViewData>, IMessagePackFormatter
	{
		// Token: 0x0600019B RID: 411 RVA: 0x0000FB72 File Offset: 0x0000DD72
		public void Serialize(ref MessagePackWriter writer, MaintainInViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(3);
			resolver.GetFormatterWithVerify<ViewIdentifier>().Serialize(ref writer, value.View, options);
			writer.Write(value.Radius);
			writer.Write(value.ShouldMaintain);
		}

		// Token: 0x0600019C RID: 412 RVA: 0x0000FBAC File Offset: 0x0000DDAC
		public MaintainInViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			MaintainInViewData maintainInViewData = default(MaintainInViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					maintainInViewData.View = resolver.GetFormatterWithVerify<ViewIdentifier>().Deserialize(ref reader, options);
					break;
				case 1:
					maintainInViewData.Radius = reader.ReadSingle();
					break;
				case 2:
					maintainInViewData.ShouldMaintain = reader.ReadBoolean();
					break;
				default:
					reader.Skip();
					break;
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return maintainInViewData;
		}
	}
}
