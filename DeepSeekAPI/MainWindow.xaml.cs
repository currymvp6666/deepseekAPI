using System.Windows;
using System.Windows.Input;

using DeepSeekAPI.ViewModels;

namespace DeepSeekAPI
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // 回车发送消息
        private void InputBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                var vm = (ChatViewModel)DataContext;
                if (vm.SendCommand.CanExecute(null))
                    vm.SendCommand.Execute(null);
                e.Handled = true;
            }
        }
    }
}
