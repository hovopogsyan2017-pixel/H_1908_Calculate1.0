using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using CalculateLybrari;

namespace Calculate
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();


        }
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            num1.Text = string.Empty;
            num2.Text = string.Empty;
            den1.Text = string.Empty;
            den2.Text = string.Empty;
            lblEntirePart.Content = string.Empty;
            lblAnsNum.Content = string.Empty;
            lblAnsDen.Content = string.Empty;
        }

        private void operatorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            try
            {
                if (operatorComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Selected the ing");
                    return;
                }

                ComboBoxItem selectedItem = (ComboBoxItem)operatorComboBox.SelectedItem;
                char mathOperator = selectedItem.Content.ToString()[0];

                int upAbouve1 = int.Parse(num1.Text);
                int upAbouve2 = int.Parse(num2.Text);
                int down1 = int.Parse(den1.Text);
                int down2 = int.Parse(den2.Text);

                Fraction fract_1 = new Fraction(upAbouve1, down1);
                Fraction fract_2 = new Fraction(upAbouve2, down2);
                Fraction result;

                switch (mathOperator)
                {
                    case '+':
                        result = fract_1 + fract_2;
                        break;
                    case '-':
                        result = fract_2 - fract_1;
                        break;
                    case '*':
                        result = fract_2 * fract_1;
                        break;
                    case '/':
                        result = fract_2 / fract_1;
                        break;
                    default:
                        throw new InvalidOperationException("Invalide operator");
                        break;
                }
                result = OtherActivities.Reduction(result);
                lblAnsNum.Content = result.Numerator;
                lblAnsDen.Content = result.Denominator;
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (DivideByZeroException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            int num = int.Parse(lblAnsNum.Content.ToString());
            int den = int.Parse(lblAnsDen.Content.ToString());
            int entirePart = OtherActivities.RemoveTheEntirePart(ref num, den);
            lblEntirePart.Content = entirePart.ToString();
            lblAnsNum.Content = num;
            lblAnsDen.Content = den;
        }
    }
}
