using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200001E RID: 30
	public sealed class CGenericChoicePopupFormatter : IMessagePackFormatter<CGenericChoicePopup>, IMessagePackFormatter
	{
		// Token: 0x06000051 RID: 81 RVA: 0x00005660 File Offset: 0x00003860
		public void Serialize(ref MessagePackWriter writer, CGenericChoicePopup value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(3);
			resolver.GetFormatterWithVerify<GenericChoiceType>().Serialize(ref writer, value.Type, options);
			resolver.GetFormatterWithVerify<GenericChoiceDecision>().Serialize(ref writer, value.Decision, options);
			resolver.GetFormatterWithVerify<PopupType>().Serialize(ref writer, value.TextSet, options);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000056B4 File Offset: 0x000038B4
		public CGenericChoicePopup Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			CGenericChoicePopup cgenericChoicePopup = default(CGenericChoicePopup);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					cgenericChoicePopup.Type = resolver.GetFormatterWithVerify<GenericChoiceType>().Deserialize(ref reader, options);
					break;
				case 1:
					cgenericChoicePopup.Decision = resolver.GetFormatterWithVerify<GenericChoiceDecision>().Deserialize(ref reader, options);
					break;
				case 2:
					cgenericChoicePopup.TextSet = resolver.GetFormatterWithVerify<PopupType>().Deserialize(ref reader, options);
					break;
				default:
					reader.Skip();
					break;
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return cgenericChoicePopup;
		}
	}
}
