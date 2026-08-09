using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000060 RID: 96
	public sealed class GenericPopupView_ViewDataFormatter : IMessagePackFormatter<GenericPopupView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000117 RID: 279 RVA: 0x00008BF8 File Offset: 0x00006DF8
		public void Serialize(ref MessagePackWriter writer, GenericPopupView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(2);
			writer.Write(value.PlayerID);
			resolver.GetFormatterWithVerify<CInputData>().Serialize(ref writer, value.Input, options);
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00008C28 File Offset: 0x00006E28
		public GenericPopupView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			GenericPopupView.ViewData viewData = default(GenericPopupView.ViewData);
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
						viewData.Input = resolver.GetFormatterWithVerify<CInputData>().Deserialize(ref reader, options);
					}
				}
				else
				{
					viewData.PlayerID = reader.ReadInt32();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
