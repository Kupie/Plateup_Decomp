using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000CB RID: 203
	public sealed class SeededRunIndicatorView_ViewDataFormatter : IMessagePackFormatter<SeededRunIndicatorView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000258 RID: 600 RVA: 0x00012E98 File Offset: 0x00011098
		public void Serialize(ref MessagePackWriter writer, SeededRunIndicatorView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(3);
			resolver.GetFormatterWithVerify<Seed>().Serialize(ref writer, value.FixedSeed, options);
			writer.Write(value.IsForcedSeed);
			writer.Write(value.OpenPromptFor);
		}

		// Token: 0x06000259 RID: 601 RVA: 0x00012ED4 File Offset: 0x000110D4
		public SeededRunIndicatorView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			SeededRunIndicatorView.ViewData viewData = default(SeededRunIndicatorView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.FixedSeed = resolver.GetFormatterWithVerify<Seed>().Deserialize(ref reader, options);
					break;
				case 1:
					viewData.IsForcedSeed = reader.ReadBoolean();
					break;
				case 2:
					viewData.OpenPromptFor = reader.ReadInt32();
					break;
				default:
					reader.Skip();
					break;
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
