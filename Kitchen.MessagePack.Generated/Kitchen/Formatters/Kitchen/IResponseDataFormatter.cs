using System;
using System.Collections.Generic;
using MessagePack;
using MessagePack.Formatters;
using MessagePack.Internal;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200006D RID: 109
	public sealed class IResponseDataFormatter : IMessagePackFormatter<IResponseData>, IMessagePackFormatter
	{
		// Token: 0x0600013E RID: 318 RVA: 0x00009D40 File Offset: 0x00007F40
		public IResponseDataFormatter()
		{
			this.typeToKeyAndJumpMap = new Dictionary<RuntimeTypeHandle, KeyValuePair<int, int>>(17, RuntimeTypeHandleEqualityComparer.Default)
			{
				{
					typeof(InfoManagerResponseData).TypeHandle,
					new KeyValuePair<int, int>(-1983764585, 0)
				},
				{
					typeof(StartDayWarningView.ResponseData).TypeHandle,
					new KeyValuePair<int, int>(-1741453998, 1)
				},
				{
					typeof(EndgamePopupView.ResponseData).TypeHandle,
					new KeyValuePair<int, int>(-1682717986, 2)
				},
				{
					typeof(GenericPopupView.ResponseData).TypeHandle,
					new KeyValuePair<int, int>(-1607102936, 3)
				},
				{
					typeof(ProfileEditorView.ResponseData).TypeHandle,
					new KeyValuePair<int, int>(-803814639, 4)
				},
				{
					typeof(GenericChoiceView.ResponseData).TypeHandle,
					new KeyValuePair<int, int>(-653212088, 5)
				},
				{
					typeof(UnlockSelectPopupView.ResponseData).TypeHandle,
					new KeyValuePair<int, int>(-418533289, 6)
				},
				{
					typeof(TransitionPopupView.ResponseData).TypeHandle,
					new KeyValuePair<int, int>(-20693806, 7)
				},
				{
					typeof(EndPracticeView.ResponseData).TypeHandle,
					new KeyValuePair<int, int>(38070481, 8)
				},
				{
					typeof(PlayerView.ResponseData).TypeHandle,
					new KeyValuePair<int, int>(539469367, 9)
				},
				{
					typeof(SeededRunIndicatorView.ResponseData).TypeHandle,
					new KeyValuePair<int, int>(724754306, 10)
				},
				{
					typeof(StarIncreaseView.ResponseData).TypeHandle,
					new KeyValuePair<int, int>(1002405037, 11)
				},
				{
					typeof(NewsUIView.ResponseData).TypeHandle,
					new KeyValuePair<int, int>(1265805642, 12)
				},
				{
					typeof(DishSelectionIndicator.ResponseData).TypeHandle,
					new KeyValuePair<int, int>(1536855452, 13)
				},
				{
					typeof(CostumeChangeIndicator.ResponseData).TypeHandle,
					new KeyValuePair<int, int>(1913071919, 14)
				},
				{
					typeof(EndOfDayPopupView.ResponseData).TypeHandle,
					new KeyValuePair<int, int>(1989749035, 15)
				},
				{
					typeof(NameplateView.ResponseData).TypeHandle,
					new KeyValuePair<int, int>(1989952665, 16)
				}
			};
			this.keyToJumpMap = new Dictionary<int, int>(17)
			{
				{ -1983764585, 0 },
				{ -1741453998, 1 },
				{ -1682717986, 2 },
				{ -1607102936, 3 },
				{ -803814639, 4 },
				{ -653212088, 5 },
				{ -418533289, 6 },
				{ -20693806, 7 },
				{ 38070481, 8 },
				{ 539469367, 9 },
				{ 724754306, 10 },
				{ 1002405037, 11 },
				{ 1265805642, 12 },
				{ 1536855452, 13 },
				{ 1913071919, 14 },
				{ 1989749035, 15 },
				{ 1989952665, 16 }
			};
		}

		// Token: 0x0600013F RID: 319 RVA: 0x0000A070 File Offset: 0x00008270
		public void Serialize(ref MessagePackWriter writer, IResponseData value, MessagePackSerializerOptions options)
		{
			KeyValuePair<int, int> keyValuePair;
			if (value == null || !this.typeToKeyAndJumpMap.TryGetValue(value.GetType().TypeHandle, out keyValuePair))
			{
				writer.WriteNil();
				return;
			}
			writer.WriteArrayHeader(2);
			writer.WriteInt32(keyValuePair.Key);
			switch (keyValuePair.Value)
			{
			case 0:
				options.Resolver.GetFormatterWithVerify<InfoManagerResponseData>().Serialize(ref writer, (InfoManagerResponseData)value, options);
				return;
			case 1:
				options.Resolver.GetFormatterWithVerify<StartDayWarningView.ResponseData>().Serialize(ref writer, (StartDayWarningView.ResponseData)value, options);
				return;
			case 2:
				options.Resolver.GetFormatterWithVerify<EndgamePopupView.ResponseData>().Serialize(ref writer, (EndgamePopupView.ResponseData)value, options);
				return;
			case 3:
				options.Resolver.GetFormatterWithVerify<GenericPopupView.ResponseData>().Serialize(ref writer, (GenericPopupView.ResponseData)value, options);
				return;
			case 4:
				options.Resolver.GetFormatterWithVerify<ProfileEditorView.ResponseData>().Serialize(ref writer, (ProfileEditorView.ResponseData)value, options);
				return;
			case 5:
				options.Resolver.GetFormatterWithVerify<GenericChoiceView.ResponseData>().Serialize(ref writer, (GenericChoiceView.ResponseData)value, options);
				return;
			case 6:
				options.Resolver.GetFormatterWithVerify<UnlockSelectPopupView.ResponseData>().Serialize(ref writer, (UnlockSelectPopupView.ResponseData)value, options);
				return;
			case 7:
				options.Resolver.GetFormatterWithVerify<TransitionPopupView.ResponseData>().Serialize(ref writer, (TransitionPopupView.ResponseData)value, options);
				return;
			case 8:
				options.Resolver.GetFormatterWithVerify<EndPracticeView.ResponseData>().Serialize(ref writer, (EndPracticeView.ResponseData)value, options);
				return;
			case 9:
				options.Resolver.GetFormatterWithVerify<PlayerView.ResponseData>().Serialize(ref writer, (PlayerView.ResponseData)value, options);
				return;
			case 10:
				options.Resolver.GetFormatterWithVerify<SeededRunIndicatorView.ResponseData>().Serialize(ref writer, (SeededRunIndicatorView.ResponseData)value, options);
				return;
			case 11:
				options.Resolver.GetFormatterWithVerify<StarIncreaseView.ResponseData>().Serialize(ref writer, (StarIncreaseView.ResponseData)value, options);
				return;
			case 12:
				options.Resolver.GetFormatterWithVerify<NewsUIView.ResponseData>().Serialize(ref writer, (NewsUIView.ResponseData)value, options);
				return;
			case 13:
				options.Resolver.GetFormatterWithVerify<DishSelectionIndicator.ResponseData>().Serialize(ref writer, (DishSelectionIndicator.ResponseData)value, options);
				return;
			case 14:
				options.Resolver.GetFormatterWithVerify<CostumeChangeIndicator.ResponseData>().Serialize(ref writer, (CostumeChangeIndicator.ResponseData)value, options);
				return;
			case 15:
				options.Resolver.GetFormatterWithVerify<EndOfDayPopupView.ResponseData>().Serialize(ref writer, (EndOfDayPopupView.ResponseData)value, options);
				return;
			case 16:
				options.Resolver.GetFormatterWithVerify<NameplateView.ResponseData>().Serialize(ref writer, (NameplateView.ResponseData)value, options);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0000A2B8 File Offset: 0x000084B8
		public IResponseData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			if (reader.ReadArrayHeader() != 2)
			{
				throw new InvalidOperationException("Invalid Union data was detected. Type:global::Kitchen.IResponseData");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadInt32();
			if (!this.keyToJumpMap.TryGetValue(num, out num))
			{
				num = -1;
			}
			IResponseData responseData = null;
			switch (num)
			{
			case 0:
				responseData = options.Resolver.GetFormatterWithVerify<InfoManagerResponseData>().Deserialize(ref reader, options);
				break;
			case 1:
				responseData = options.Resolver.GetFormatterWithVerify<StartDayWarningView.ResponseData>().Deserialize(ref reader, options);
				break;
			case 2:
				responseData = options.Resolver.GetFormatterWithVerify<EndgamePopupView.ResponseData>().Deserialize(ref reader, options);
				break;
			case 3:
				responseData = options.Resolver.GetFormatterWithVerify<GenericPopupView.ResponseData>().Deserialize(ref reader, options);
				break;
			case 4:
				responseData = options.Resolver.GetFormatterWithVerify<ProfileEditorView.ResponseData>().Deserialize(ref reader, options);
				break;
			case 5:
				responseData = options.Resolver.GetFormatterWithVerify<GenericChoiceView.ResponseData>().Deserialize(ref reader, options);
				break;
			case 6:
				responseData = options.Resolver.GetFormatterWithVerify<UnlockSelectPopupView.ResponseData>().Deserialize(ref reader, options);
				break;
			case 7:
				responseData = options.Resolver.GetFormatterWithVerify<TransitionPopupView.ResponseData>().Deserialize(ref reader, options);
				break;
			case 8:
				responseData = options.Resolver.GetFormatterWithVerify<EndPracticeView.ResponseData>().Deserialize(ref reader, options);
				break;
			case 9:
				responseData = options.Resolver.GetFormatterWithVerify<PlayerView.ResponseData>().Deserialize(ref reader, options);
				break;
			case 10:
				responseData = options.Resolver.GetFormatterWithVerify<SeededRunIndicatorView.ResponseData>().Deserialize(ref reader, options);
				break;
			case 11:
				responseData = options.Resolver.GetFormatterWithVerify<StarIncreaseView.ResponseData>().Deserialize(ref reader, options);
				break;
			case 12:
				responseData = options.Resolver.GetFormatterWithVerify<NewsUIView.ResponseData>().Deserialize(ref reader, options);
				break;
			case 13:
				responseData = options.Resolver.GetFormatterWithVerify<DishSelectionIndicator.ResponseData>().Deserialize(ref reader, options);
				break;
			case 14:
				responseData = options.Resolver.GetFormatterWithVerify<CostumeChangeIndicator.ResponseData>().Deserialize(ref reader, options);
				break;
			case 15:
				responseData = options.Resolver.GetFormatterWithVerify<EndOfDayPopupView.ResponseData>().Deserialize(ref reader, options);
				break;
			case 16:
				responseData = options.Resolver.GetFormatterWithVerify<NameplateView.ResponseData>().Deserialize(ref reader, options);
				break;
			default:
				reader.Skip();
				break;
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return responseData;
		}

		// Token: 0x0400000E RID: 14
		private readonly Dictionary<RuntimeTypeHandle, KeyValuePair<int, int>> typeToKeyAndJumpMap;

		// Token: 0x0400000F RID: 15
		private readonly Dictionary<int, int> keyToJumpMap;
	}
}
