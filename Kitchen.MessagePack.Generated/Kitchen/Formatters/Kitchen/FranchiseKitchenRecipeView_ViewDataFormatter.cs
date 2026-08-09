using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000059 RID: 89
	public sealed class FranchiseKitchenRecipeView_ViewDataFormatter : IMessagePackFormatter<FranchiseKitchenRecipeView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000102 RID: 258 RVA: 0x00008709 File Offset: 0x00006909
		public void Serialize(ref MessagePackWriter writer, FranchiseKitchenRecipeView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(2);
			writer.Write(value.Dish);
			resolver.GetFormatterWithVerify<string>().Serialize(ref writer, value.LocalisationKey, options);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00008738 File Offset: 0x00006938
		public FranchiseKitchenRecipeView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			FranchiseKitchenRecipeView.ViewData viewData = default(FranchiseKitchenRecipeView.ViewData);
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
						viewData.LocalisationKey = resolver.GetFormatterWithVerify<string>().Deserialize(ref reader, options);
					}
				}
				else
				{
					viewData.Dish = reader.ReadInt32();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
