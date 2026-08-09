using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000DB RID: 219
	public sealed class StartGameTextView_ViewDataFormatter : IMessagePackFormatter<StartGameTextView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000288 RID: 648 RVA: 0x00013B43 File Offset: 0x00011D43
		public void Serialize(ref MessagePackWriter writer, StartGameTextView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(1);
			resolver.GetFormatterWithVerify<SLoadoutStatus.RequiredActions>().Serialize(ref writer, value.Actions, options);
		}

		// Token: 0x06000289 RID: 649 RVA: 0x00013B64 File Offset: 0x00011D64
		public StartGameTextView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			StartGameTextView.ViewData viewData = default(StartGameTextView.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					viewData.Actions = resolver.GetFormatterWithVerify<SLoadoutStatus.RequiredActions>().Deserialize(ref reader, options);
				}
				else
				{
					reader.Skip();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
