using System;
using System.Collections.Concurrent;
using System.Text;
using System.Threading.Tasks;
using Controllers;
using Kitchen.Modules;
using Platforms;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Kitchen
{
	// Token: 0x02000181 RID: 385
	public class TextInputView : MonoBehaviour, IInputConsumer
	{
		// Token: 0x060004F4 RID: 1268 RVA: 0x000147D7 File Offset: 0x000129D7
		public static void RequestTextInput(string title, string text, int max_len, Action<TextInputView.TextInputState, string> callback)
		{
			TextInputView.CurrentCallback = callback;
			TextInputView.Main.Setup(title, text, max_len, true);
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x000147ED File Offset: 0x000129ED
		public static void RequestSeedInput(string title, string text, Action<TextInputView.TextInputState, string> callback)
		{
			TextInputView.CurrentCallback = callback;
			TextInputView.Main.SetupSeed(title, text, false);
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x00014802 File Offset: 0x00012A02
		public static void ReportComplete(TextInputView view)
		{
			Action<TextInputView.TextInputState, string> currentCallback = TextInputView.CurrentCallback;
			TextInputView.CurrentCallback = null;
			if (currentCallback == null)
			{
				return;
			}
			currentCallback(view.State, view.Value);
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060004F7 RID: 1271 RVA: 0x00014828 File Offset: 0x00012A28
		// (set) Token: 0x060004F8 RID: 1272 RVA: 0x0001486C File Offset: 0x00012A6C
		public string Value
		{
			get
			{
				object obj = this.valueLock;
				string value;
				lock (obj)
				{
					value = this._Value;
				}
				return value;
			}
			private set
			{
				object obj = this.valueLock;
				lock (obj)
				{
					this._Value = (this.IsSeedMode ? value.ToLower() : value);
					string text = (this.IsSeedMode ? "<sprite name=\"seed\">" : "");
					this.ValueBox.text = text + this._Value.Replace(" ", "<style=space>_</style>");
				}
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060004F9 RID: 1273 RVA: 0x000148F8 File Offset: 0x00012AF8
		// (set) Token: 0x060004FA RID: 1274 RVA: 0x0001493C File Offset: 0x00012B3C
		public TextInputView.TextInputState State
		{
			get
			{
				object obj = this.stateLock;
				TextInputView.TextInputState state;
				lock (obj)
				{
					state = this._State;
				}
				return state;
			}
			private set
			{
				object obj = this.stateLock;
				lock (obj)
				{
					this._State = value;
					InputSource @default = InputSourceIdentifier.Default;
					if (this._State == TextInputView.TextInputState.EnteringText)
					{
						LocalInputSourceConsumers.Register(this, false);
						if (!@default.IsValidLock(this.Lock))
						{
							this.Lock = @default.SetLock(PlayerLockState.NonPause);
						}
					}
					else
					{
						LocalInputSourceConsumers.Remove(this);
						@default.ConsumeAllInputs();
						@default.ReleaseLock(this.Lock);
					}
					if (this._State == TextInputView.TextInputState.TextEntryCancelled || this._State == TextInputView.TextInputState.TextEntryComplete)
					{
						this.Complete();
					}
				}
			}
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x000149E0 File Offset: 0x00012BE0
		public void SetTitle(string title)
		{
			this.Title.text = title;
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x000149F0 File Offset: 0x00012BF0
		public void Setup(string title, string value, int max_len = 20, bool allow_blocking = true)
		{
			this.SetTitle(title);
			this.MaxLength = max_len;
			this.Container.SetActive(!PlatformSettings.UseSoftwareKeyboard);
			this.State = TextInputView.TextInputState.EnteringText;
			this.IsSeedMode = false;
			this.Value = value;
			if (PlatformSettings.UseSoftwareKeyboard)
			{
				this.OpenSoftwareKeyboard(title, value, max_len, allow_blocking);
			}
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x00014A48 File Offset: 0x00012C48
		public void SetupSeed(string title, string value, bool allow_blocking = false)
		{
			this.SetTitle(title);
			this.MaxLength = 8;
			this.Container.SetActive(true);
			this.State = TextInputView.TextInputState.EnteringText;
			this.IsSeedMode = true;
			this.Value = value;
			if (PlatformSettings.UseSoftwareKeyboard)
			{
				this.OpenSoftwareKeyboard(title, value, 8, allow_blocking);
			}
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x00014A98 File Offset: 0x00012C98
		private async void OpenSoftwareKeyboard(string title, string value, int max_len, bool allow_blocking = false)
		{
			if (PlatformSettings.AllowsAsyncKeyboard || allow_blocking)
			{
				ValueTuple<bool, string> valueTuple = await Platform.Current.OpenSoftwareKeyboard(title, max_len, value);
				this.Value = this.SanitizeInput(valueTuple.Item2);
				this.State = (valueTuple.Item1 ? TextInputView.TextInputState.TextEntryComplete : TextInputView.TextInputState.TextEntryCancelled);
			}
			else
			{
				await this.UseUIKeyboard();
			}
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x00014AF4 File Offset: 0x00012CF4
		private async Task UseUIKeyboard()
		{
			this.SeedInput.gameObject.SetActive(true);
			this.NonSeedInput.SetActive(false);
			this.IsUsingSeedInputElement = true;
			this.SeedInput.StartUsage(true);
			while (this.IsUsingSeedInputElement)
			{
				await Task.Delay(50);
			}
			this.State = TextInputView.TextInputState.TextEntryComplete;
			this.SeedInput.gameObject.SetActive(false);
			this.NonSeedInput.SetActive(true);
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x00014B3C File Offset: 0x00012D3C
		public InputConsumerState TakeInput(int player_id, InputState state)
		{
			if (this.IsUsingSeedInputElement)
			{
				if (this.SeedInput.HandleInteraction(state))
				{
					return InputConsumerState.Consumed;
				}
				if (state.IsAdvancingMenu || state.IsCancellingMenu)
				{
					this.Value = this.SeedInput.GetResult();
					this.IsUsingSeedInputElement = false;
					return InputConsumerState.Consumed;
				}
				return InputConsumerState.NotConsumed;
			}
			else
			{
				if (state.IsCancellingMenu && InputSourceIdentifier.DefaultInputSource.GetCurrentController(player_id) != ControllerType.Keyboard)
				{
					this.State = TextInputView.TextInputState.TextEntryCancelled;
					return InputConsumerState.Consumed;
				}
				if (this.State == TextInputView.TextInputState.EnteringText)
				{
					return InputConsumerState.Consumed;
				}
				return InputConsumerState.NotConsumed;
			}
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x00014BBB File Offset: 0x00012DBB
		private void Start()
		{
			TextInputView.Main = this;
			if (Keyboard.current == null)
			{
				Debug.LogWarning("There is no current keyboard - no listener will be added to onTextInput!");
				return;
			}
			Keyboard.current.onTextInput += this.OnTextInput;
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x00014BEB File Offset: 0x00012DEB
		private void Update()
		{
			if (this.State != TextInputView.TextInputState.EnteringText)
			{
				return;
			}
			this.UpdateCaret();
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x00014BFD File Offset: 0x00012DFD
		private void OnDestroy()
		{
			Keyboard.current.onTextInput -= this.OnTextInput;
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x00014C18 File Offset: 0x00012E18
		private bool IsValidCharacter(ref char c)
		{
			if (!this.IsPrintable(c) || this.Value.Length >= this.MaxLength)
			{
				return false;
			}
			if (this.IsSeedMode)
			{
				c = char.ToLower(c);
			}
			return !this.IsSeedMode || "abcdefghijklmnopqrstuvwxyz123456789".Contains(c.ToString());
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x00014C6F File Offset: 0x00012E6F
		private void HandleNewCharacter(char c)
		{
			if (this.IsUsingSeedInputElement)
			{
				return;
			}
			if (this.IsValidCharacter(ref c))
			{
				this.Value += c.ToString();
			}
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x00014C9C File Offset: 0x00012E9C
		private string SanitizeInput(string s)
		{
			if (s == null)
			{
				return "";
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (char c in s)
			{
				if (this.IsValidCharacter(ref c))
				{
					stringBuilder.Append(c);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00014CEC File Offset: 0x00012EEC
		private void OnTextInput(char c)
		{
			if (this.IsUsingSeedInputElement)
			{
				return;
			}
			if (this.State != TextInputView.TextInputState.EnteringText)
			{
				return;
			}
			if (Keyboard.current.vKey.isPressed && Keyboard.current.ctrlKey.isPressed)
			{
				foreach (char c2 in GUIUtility.systemCopyBuffer)
				{
					this.HandleNewCharacter(c2);
				}
			}
			else
			{
				this.HandleNewCharacter(c);
			}
			if (c == '\b' && this.Value.Length > 0)
			{
				this.Value = this.Value.Substring(0, this.Value.Length - 1);
			}
			if (c == '\n' || c == '\r')
			{
				this.State = TextInputView.TextInputState.TextEntryComplete;
			}
			if (c == '\u001b')
			{
				this.State = TextInputView.TextInputState.TextEntryCancelled;
			}
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00014DAB File Offset: 0x00012FAB
		private void Complete()
		{
			this.Container.SetActive(false);
			TextInputView.ReportComplete(this);
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00014DBF File Offset: 0x00012FBF
		private bool IsPrintable(char c)
		{
			return c != '\n' && c != '\r' && (char.IsLetterOrDigit(c) || char.IsWhiteSpace(c) || char.IsPunctuation(c) || char.IsSymbol(c));
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x00014DF0 File Offset: 0x00012FF0
		private void UpdateCaret()
		{
			if (this.ValueBox.text.Length == 0)
			{
				this.Caret.localPosition = new Vector3(0f, 0f, 0f);
				return;
			}
			Vector3 localPosition = this.Caret.localPosition;
			localPosition.x = this.ValueBox.textBounds.max.x;
			this.Caret.localPosition = localPosition;
		}

		// Token: 0x04000431 RID: 1073
		private readonly object valueLock = new object();

		// Token: 0x04000432 RID: 1074
		private readonly object stateLock = new object();

		// Token: 0x04000433 RID: 1075
		public static TextInputView Main;

		// Token: 0x04000434 RID: 1076
		public static Action<TextInputView.TextInputState, string> CurrentCallback;

		// Token: 0x04000435 RID: 1077
		private bool ListenerSet;

		// Token: 0x04000436 RID: 1078
		public int MaxLength = 20;

		// Token: 0x04000437 RID: 1079
		private InputLock.Lock Lock;

		// Token: 0x04000438 RID: 1080
		private string _Value = "";

		// Token: 0x04000439 RID: 1081
		private TextInputView.TextInputState _State;

		// Token: 0x0400043A RID: 1082
		[SerializeField]
		private TextMeshPro ValueBox;

		// Token: 0x0400043B RID: 1083
		[SerializeField]
		private TextMeshPro Title;

		// Token: 0x0400043C RID: 1084
		[SerializeField]
		private Transform Caret;

		// Token: 0x0400043D RID: 1085
		[SerializeField]
		private GameObject Container;

		// Token: 0x0400043E RID: 1086
		[SerializeField]
		private SeedInputElement SeedInput;

		// Token: 0x0400043F RID: 1087
		[SerializeField]
		private GameObject NonSeedInput;

		// Token: 0x04000440 RID: 1088
		[SerializeField]
		private bool IsUsingSeedInputElement;

		// Token: 0x04000441 RID: 1089
		private bool IsSeedMode;

		// Token: 0x04000442 RID: 1090
		private readonly ConcurrentQueue<bool> SteamGamepadTextInputSubmitted = new ConcurrentQueue<bool>();

		// Token: 0x04000443 RID: 1091
		private const char Escape = '\u001b';

		// Token: 0x04000444 RID: 1092
		private const char NewLine = '\n';

		// Token: 0x04000445 RID: 1093
		private const char CarriageReturn = '\r';

		// Token: 0x04000446 RID: 1094
		private const char BackSpace = '\b';

		// Token: 0x02000182 RID: 386
		public enum TextInputState
		{
			// Token: 0x04000448 RID: 1096
			Waiting,
			// Token: 0x04000449 RID: 1097
			EnteringText,
			// Token: 0x0400044A RID: 1098
			TextEntryComplete,
			// Token: 0x0400044B RID: 1099
			TextEntryCancelled
		}
	}
}
