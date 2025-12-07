using DeepSeekAPI.Models;
using DeepSeekAPI.Services;

using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace DeepSeekAPI.ViewModels
{
    public class ChatViewModel : INotifyPropertyChanged
    {
        private string userInput;
        public string UserInput
        {
            get => userInput;
            set { userInput = value; OnPropertyChanged(); }
        }

        public ObservableCollection<ChatMessage> Messages { get; set; }

        public ICommand SendCommand { get; set; }

        private readonly DeepSeekService deepSeekService;

        public ChatViewModel()
        {
            Messages = new ObservableCollection<ChatMessage>();
            deepSeekService = new DeepSeekService();
            SendCommand = new RelayCommand(async _ => await SendMessage());
        }

        private async Task SendMessage()
        {
            if (string.IsNullOrWhiteSpace(UserInput)) return;

            string input = UserInput;
            UserInput = string.Empty;

            // 用户消息
            Application.Current.Dispatcher.Invoke(() =>
            {
                Messages.Add(new ChatMessage { Sender = "你", Content = input });
            });

            // 调用 DeepSeek API
            string reply = await deepSeekService.GetReplyAsync(input);

            // AI消息
            Application.Current.Dispatcher.Invoke(() =>
            {
                Messages.Add(new ChatMessage { Sender = "AI", Content = reply });
            });
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
