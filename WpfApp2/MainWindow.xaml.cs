using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp2 {
	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window {
		private bool initialized;

		public MainWindow() {
			InitializeComponent();
			initialized = true;
		}

		private void ButtonBase_OnClick(object sender, RoutedEventArgs e) {
			var R = (byte)RSlider.Value;
			var G = (byte)GSlider.Value;
			var B = (byte)BSlider.Value;

			GoyResult.Background = new SolidColorBrush(Color.FromRgb(R, G, B));
			GoyResult.Text = $"{R}, {G}, {B}";
		}

		private void Slider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) {
			if (!initialized) return;

			var R = (byte)RSlider.Value;
			var G = (byte)GSlider.Value;
			var B = (byte)BSlider.Value;

			RValue.Text = R.ToString();
			GValue.Text = G.ToString();
			BValue.Text = B.ToString();

			GoyBox.Fill = new SolidColorBrush(Color.FromRgb(R, G, B));
		}
	}
}