using System.Windows.Controls;

namespace Client
{
    public partial class Item : UserControl
    {
        public Item(string data)
        {
            InitializeComponent();
            string[] dataSplit = data.Split('^');
            if (dataSplit.Length == 2 )
            {
                Header.Content = dataSplit[0];
                Text.Content = dataSplit[1];
            }
        }
    }
}