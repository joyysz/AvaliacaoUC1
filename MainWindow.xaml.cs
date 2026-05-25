using System.Windows;
using System.Windows.Controls;

namespace Avaliacao;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void BtnCalcular_OnClick(object sender, RoutedEventArgs e)
    {
        if (txtDistancia.Text == "")
        {
            MessageBox.Show("Preencha os campos vazios!");
            return;
        }

        decimal distancia, peso;
        if (!decimal.TryParse(txtDistancia.Text, out distancia) || !decimal.TryParse(txtPeso.Text, out peso))
        {
            MessageBox.Show("Digite apenas números!");
            return;
        }

        decimal valor = (distancia * 1.50m) + (peso * 0.50m);
        if (cmbVeiculo.Text == "Van Elétrica")
        {
            valor += valor * 0.20m;
        }
        else if (cmbVeiculo.Text == "Caminhão a Hidrogênio")
        {
            valor += valor * 0.50m;
        }
        else if (chkCupom.IsChecked == true)
        {
            valor -= valor * 0.10m;
        }
        lblValorTotal.Text = valor.ToString("C");
    }

    private void BtnFinalizar_OnClick(object sender, RoutedEventArgs e)
    {
        double quantidade = Convert.ToDouble(txt.Text);
        double preco = Convert.ToDouble(txtPreco.Text);

        double valor = quantidade * preco;
        lblValorTotal.Text = valor.ToString("C");

        string veiculo = cmbVeiculo.Text;

        lstHistorico.Items.Add("Veiculo:" + veiculo + "| Valor final:" + valor.ToString("C"));
    }
}

