using System;
using System.Text;
using Kitchen.Modules;
using KitchenData;
using TMPro;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000189 RID: 393
	public class UnlockCardElement : Element
	{
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000520 RID: 1312 RVA: 0x00015524 File Offset: 0x00013724
		// (set) Token: 0x06000521 RID: 1313 RVA: 0x0001552C File Offset: 0x0001372C
		public ICard CurrentCard { get; private set; }

		// Token: 0x06000522 RID: 1314 RVA: 0x00015535 File Offset: 0x00013735
		private void Awake()
		{
			if (this.EditorForceCard)
			{
				this.SetUnlock(this.EditorForceCard);
			}
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x000153BC File Offset: 0x000135BC
		public void SetUIMode(bool is_ui_mode)
		{
			base.gameObject.SetLayer(LayerMask.NameToLayer(is_ui_mode ? "UI" : "Default"));
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x00015550 File Offset: 0x00013750
		public void SetUnlock(int unlock)
		{
			Unlock unlock2;
			if (!GameData.Main.TryGet<Unlock>(unlock, out unlock2, false))
			{
				Debug.LogError(string.Format("Tried to draw a card for {0}", unlock));
				return;
			}
			ICard card = unlock2;
			if (card != null)
			{
				this.SetUnlock(card);
				return;
			}
			Debug.LogError(string.Format("Tried to draw a card for {0} ({1})", unlock2.name, unlock2.ID));
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x000155B0 File Offset: 0x000137B0
		public void SetUnlock(ICard unlock)
		{
			this.CurrentCard = unlock;
			if (unlock == null)
			{
				this.Title.text = "";
				this.Description.text = "";
				this.Reward.text = "";
				return;
			}
			this.Title.text = unlock.Name;
			Contract contract = unlock as Contract;
			if (contract != null && Math.Abs(contract.ExperienceMultiplier - 1f) > 0.01f)
			{
				this.Reward.text = string.Format("x{0} XP", Mathf.Round(contract.ExperienceMultiplier * 10f) / 10f);
				this.RewardContainer.gameObject.SetActive(true);
			}
			else
			{
				UnlockCard unlockCard = unlock as UnlockCard;
				if (unlockCard != null && unlockCard.ExpMult > 0f)
				{
					this.Reward.text = string.Format("x{0} XP", Mathf.Round(unlockCard.ExpMult.AsMultiplier() * 10f) / 10f);
					this.RewardContainer.gameObject.SetActive(true);
				}
				else if (unlock.ExpReward != Unlock.RewardLevel.None)
				{
					this.Reward.text = string.Format("+{0} XP", (int)unlock.ExpReward);
					this.RewardContainer.gameObject.SetActive(true);
				}
				else
				{
					this.RewardContainer.gameObject.SetActive(false);
				}
			}
			Unlock unlock2 = unlock as Unlock;
			if (unlock2 != null && unlock2.CustomerMultiplier != DishCustomerChange.None)
			{
				int num = -unlock2.CustomerMultiplier.Value();
				bool flag = num > 0;
				int num2 = Mathf.FloorToInt((float)num * DifficultyHelpers.CustomerChangePerPoint);
				this.CustomerChange.text = (flag ? "+" : "") + num2.ToString() + "% <size=130><sprite name=\"queue\" color=#D13E0F></size>";
				this.CustomerChangeContainer.SetActive(true);
			}
			else
			{
				this.CustomerChangeContainer.SetActive(false);
			}
			this.Icon.text = unlock.Icon;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(unlock.Description);
			if (unlock.FlavourText != "")
			{
				stringBuilder.Append("\n\n<style=desc>" + unlock.FlavourText + "</style>");
			}
			string infoString = this.GetInfoString(unlock);
			if (infoString != "")
			{
				stringBuilder.Append("\n" + infoString);
			}
			this.Description.text = stringBuilder.ToString();
			base.MemoryManagerHandle.Register<Material>(this.Card.material).SetColor(UnlockCardElement.TitleParameter, unlock.Colour);
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x00015858 File Offset: 0x00013A58
		public void SetText(string icon, string title, string main_text, string sub_text, Color colour)
		{
			this.Title.text = title;
			this.Icon.text = icon;
			this.RewardContainer.gameObject.SetActive(false);
			this.CustomerChangeContainer.SetActive(false);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(main_text);
			if (sub_text != "")
			{
				stringBuilder.Append("\n\n<style=desc>" + sub_text + "</style>");
			}
			this.Description.text = stringBuilder.ToString();
			base.MemoryManagerHandle.Register<Material>(this.Card.material).SetColor(UnlockCardElement.TitleParameter, colour);
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x00015904 File Offset: 0x00013B04
		public string GetInfoString(ICard card)
		{
			Dish dish = card as Dish;
			if (dish == null || dish.HideInfoPanel)
			{
				return "";
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("<line-height=110%><size=130><align=\"center\">");
			stringBuilder.AppendLine(this.GetInfoIconString("INFO_RECIPE_DIFFICULTY", "star", dish.RecipeDifficulty()));
			if (dish.HasExtendedInfoPanel)
			{
				stringBuilder.AppendLine(this.GetInfoIconString("INFO_EATING_TIME", "clock", dish.EatingTime()));
				stringBuilder.AppendLine(this.GetInfoIconString("INFO_DISH_VALUE", "coin", dish.DishValue()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x000159A0 File Offset: 0x00013BA0
		private string GetInfoIconString(string type, string icon, int count)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(GameData.Main.GlobalLocalisation[type]);
			stringBuilder.Append("<pos=40%><cspace=0.2em>");
			for (int i = 0; i < 5; i++)
			{
				stringBuilder.Append(string.Concat(new string[]
				{
					"<sprite name=\"",
					icon,
					"\" ",
					(count <= i) ? "color=#000000" : "",
					">"
				}));
			}
			stringBuilder.Append("</cspace>");
			return stringBuilder.ToString();
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000529 RID: 1321 RVA: 0x00015A38 File Offset: 0x00013C38
		public override Bounds BoundingBox
		{
			get
			{
				Vector3 vector = this.Card.bounds.size.XZY();
				return new Bounds(base.transform.localPosition + new Vector3(0f, vector.y / 2f, 0f), vector);
			}
		}

		// Token: 0x04000468 RID: 1128
		public TextMeshPro Title;

		// Token: 0x04000469 RID: 1129
		public TextMeshPro Description;

		// Token: 0x0400046A RID: 1130
		public TextMeshPro Icon;

		// Token: 0x0400046B RID: 1131
		public Renderer Card;

		// Token: 0x0400046C RID: 1132
		public TextMeshPro Reward;

		// Token: 0x0400046D RID: 1133
		public GameObject RewardContainer;

		// Token: 0x0400046E RID: 1134
		public TextMeshPro CustomerChange;

		// Token: 0x0400046F RID: 1135
		public GameObject CustomerChangeContainer;

		// Token: 0x04000470 RID: 1136
		public UnlockCard EditorForceCard;

		// Token: 0x04000471 RID: 1137
		private static readonly int TitleParameter = Shader.PropertyToID("_Title");
	}
}
