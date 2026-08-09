using System;
using Kitchen.Layouts;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000D1 RID: 209
	public sealed class SiteView_ViewDataFormatter : IMessagePackFormatter<SiteView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x0600026A RID: 618 RVA: 0x000133A8 File Offset: 0x000115A8
		public void Serialize(ref MessagePackWriter writer, SiteView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(5);
			writer.WriteNil();
			resolver.GetFormatterWithVerify<LayoutBlueprint>().Serialize(ref writer, value.Floorplan, options);
			writer.Write(value.Setting);
			resolver.GetFormatterWithVerify<Seed>().Serialize(ref writer, value.Seed, options);
			writer.Write(value.ShowSeed);
		}

		// Token: 0x0600026B RID: 619 RVA: 0x00013408 File Offset: 0x00011608
		public SiteView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			SiteView.ViewData viewData = default(SiteView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 1:
					viewData.Floorplan = resolver.GetFormatterWithVerify<LayoutBlueprint>().Deserialize(ref reader, options);
					break;
				case 2:
					viewData.Setting = reader.ReadInt32();
					break;
				case 3:
					viewData.Seed = resolver.GetFormatterWithVerify<Seed>().Deserialize(ref reader, options);
					break;
				case 4:
					viewData.ShowSeed = reader.ReadBoolean();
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
