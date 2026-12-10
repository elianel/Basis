using Basis.Network.Core;
using Basis.Scripts.Device_Management;
using TMPro;
using UnityEngine;

namespace Basis.BasisUI
{
    public class ChatQuickInputProvider : BasisMenuActionProvider<BasisMainMenu>
    {
        private static readonly object PopupOwner = new object();

        [RuntimeInitializeOnLoadMethod]
        public static void AddToMenu()
        {
            BasisMenuBase<BasisMainMenu>.AddProvider(new ChatQuickInputProvider());
            BasisSettingsDefaults.ShowChatOnMainMenu.OnChanged -= OnShowSettingChanged;
            BasisSettingsDefaults.ShowChatOnMainMenu.OnChanged += OnShowSettingChanged;
            BasisSettingsDefaults.ChatDisabled.OnChanged -= OnShowSettingChanged;
            BasisSettingsDefaults.ChatDisabled.OnChanged += OnShowSettingChanged;
        }

        private static void OnShowSettingChanged(bool isEnabled)
        {
            BasisDeviceManagement.EnqueueOnMainThread(RefreshMainMenuButtons);
        }

        private static void RefreshMainMenuButtons()
        {
            if (BasisMainMenu.Instance)
            {
                BasisMainMenu.Instance.BindProvidersToButtons();
            }
        }

        public override string Title => BasisLocalization.Get("menu.provider.chat");
        public override string IconAddress => AddressableAssets.Sprites.Chatbox;

        public override int Order => 6;
        public override bool Hidden => !BasisSettingsDefaults.ShowChatOnMainMenu.RawValue || BasisSettingsDefaults.ChatDisabled.RawValue;

        public override void RunAction()
        {
            OpenPopup();
        }

        public static void OpenPopup()
        {
            if (BasisMenuVirtualKeyboardPanel.IsTextRequestOpen(PopupOwner))
            {
                BasisNetworkHandleChatTyping.SendTypingState(false);
                BasisMenuVirtualKeyboardPanel.CloseTextRequest(PopupOwner);
                return;
            }

            BasisMenuVirtualKeyboardPanel.OpenInput(
                PopupOwner,
                BasisLocalization.Get("settings.tab.chat"),
                BasisLocalization.Get("settings.chat.message.tooltip"),
                string.Empty,
                BasisChatSanitizer.MaxMessageCharacters,
                TMP_InputField.ContentType.Standard,
                OnTextChanged,
                OnTextSubmitted,
                OnTextCancelled);
        }

        private static void OnTextChanged(string text)
        {
            BasisNetworkHandleChatTyping.SendTypingState(!string.IsNullOrEmpty(text));
        }

        private static void OnTextSubmitted(string text)
        {
            BasisNetworkHandleChatTyping.SendTypingState(false);
            if (!string.IsNullOrEmpty(text))
            {
                BasisNetworkHandleChat.SendChatMessage(text);
            }
        }

        private static void OnTextCancelled()
        {
            BasisNetworkHandleChatTyping.SendTypingState(false);
        }
    }
}
