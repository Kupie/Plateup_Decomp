using System;
using Controllers;
using Kitchen.Modules;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000E3 RID: 227
	public sealed class TutorialBubbleView_ViewDataFormatter : IMessagePackFormatter<TutorialBubbleView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060002A0 RID: 672 RVA: 0x000141B8 File Offset: 0x000123B8
		public void Serialize(ref MessagePackWriter writer, TutorialBubbleView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(3);
			resolver.GetFormatterWithVerify<TutorialMessage>().Serialize(ref writer, value.Message, options);
			resolver.GetFormatterWithVerify<Button>().Serialize(ref writer, value.ButtonPrompt, options);
			resolver.GetFormatterWithVerify<InputPromptAnimation>().Serialize(ref writer, value.Animation, options);
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0001420C File Offset: 0x0001240C
		public TutorialBubbleView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			TutorialBubbleView.ViewData viewData = default(TutorialBubbleView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.Message = resolver.GetFormatterWithVerify<TutorialMessage>().Deserialize(ref reader, options);
					break;
				case 1:
					viewData.ButtonPrompt = resolver.GetFormatterWithVerify<Button>().Deserialize(ref reader, options);
					break;
				case 2:
					viewData.Animation = resolver.GetFormatterWithVerify<InputPromptAnimation>().Deserialize(ref reader, options);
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
