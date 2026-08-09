using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000A8 RID: 168
	public sealed class ParametersDisplayView_ViewDataFormatter : IMessagePackFormatter<ParametersDisplayView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060001EF RID: 495 RVA: 0x00011324 File Offset: 0x0000F524
		public void Serialize(ref MessagePackWriter writer, ParametersDisplayView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(7);
			writer.Write(value.ExpectedGroupCount);
			writer.Write(value.MinimumGroupSize);
			writer.Write(value.MaximumGroupSize);
			writer.Write(value.IsNight);
			resolver.GetFormatterWithVerify<DecorationValues>().Serialize(ref writer, value.Decoration, options);
			writer.Write(value.ExtraGroups);
			resolver.GetFormatterWithVerify<DecorationType>().Serialize(ref writer, value.Theme, options);
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x000113A0 File Offset: 0x0000F5A0
		public ParametersDisplayView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			ParametersDisplayView.ViewData viewData = default(ParametersDisplayView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.ExpectedGroupCount = reader.ReadInt32();
					break;
				case 1:
					viewData.MinimumGroupSize = reader.ReadInt32();
					break;
				case 2:
					viewData.MaximumGroupSize = reader.ReadInt32();
					break;
				case 3:
					viewData.IsNight = reader.ReadBoolean();
					break;
				case 4:
					viewData.Decoration = resolver.GetFormatterWithVerify<DecorationValues>().Deserialize(ref reader, options);
					break;
				case 5:
					viewData.ExtraGroups = reader.ReadInt32();
					break;
				case 6:
					viewData.Theme = resolver.GetFormatterWithVerify<DecorationType>().Deserialize(ref reader, options);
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
