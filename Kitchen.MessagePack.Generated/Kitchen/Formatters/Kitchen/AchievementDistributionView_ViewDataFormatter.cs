using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000009 RID: 9
	public sealed class AchievementDistributionView_ViewDataFormatter : IMessagePackFormatter<AchievementDistributionView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000012 RID: 18 RVA: 0x00004519 File Offset: 0x00002719
		public void Serialize(ref MessagePackWriter writer, AchievementDistributionView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(1);
			resolver.GetFormatterWithVerify<string>().Serialize(ref writer, value.Achievement, options);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x0000453C File Offset: 0x0000273C
		public AchievementDistributionView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			AchievementDistributionView.ViewData viewData = default(AchievementDistributionView.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					viewData.Achievement = resolver.GetFormatterWithVerify<string>().Deserialize(ref reader, options);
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
