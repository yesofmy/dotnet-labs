using System.Text;
using System.Windows;

namespace LetterCounter
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ProcessButton_Click(object sender, RoutedEventArgs e)
        {
            string word = WordTextBox.Text;

            int count = 0;
            StringBuilder positions = new StringBuilder();

            for (int i = 0; i < word.Length; i++)
            {
                if (word[i] == 'i' || word[i] == 'I')
                {
                    count++;
                    positions.Append((i + 1) + " ");
                }
            }

            if (count == 0)
            {
                ResultTextBlock.Text = "The letter 'i' was not found.";
            }
            else
            {
                ResultTextBlock.Text =
                    $"Number of letters 'i': {count}\n" +
                    $"Positions: {positions}";
            }
        }
    }
}
