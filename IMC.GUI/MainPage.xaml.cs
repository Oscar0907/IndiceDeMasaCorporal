namespace IMC.GUI
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
            LimpiarInformacion();
        }

        private void OnCalcularButtonClicked(object sender, EventArgs e)
        {
            decimal peso = Convert.ToDecimal(PesoEntry.Text);
            decimal estatura = Convert.ToDecimal(EstaturaEntry.Text);
            decimal IMC = IndiceDeMasaCorporal(peso, estatura);
            ImcLabel.Text = IMC.ToString("G6");
            SituacionNutricionalLabel.Text = DeterminaEstadoNutricional(IMC);
        }

        private void OnLimpiarButtonClicked(object sender, EventArgs e)
        {
            NewMethod();
        }

        private void NewMethod()
        {
            LimpiarInformacion();
        }

        private void LimpiarInformacion()
        {
            PesoEntry.Text = string.Empty;
            EstaturaEntry.Text = string.Empty;
            SituacionNutricionalLabel.Text = string.Empty;
            ImcLabel.Text = string.Empty;
        }

        private decimal IndiceDeMasaCorporal(decimal peso, decimal estatura)
        {
            return peso / (estatura * estatura);
        }

        private string DeterminaEstadoNutricional (decimal IMC) 
        {
            if (IMC < 18.5m)
            {
                return "Peso bajo";
            }
            if (IMC > 25m) 
            {
                return "Peso normal";
            }
            if (IMC > 30M)
            {
                return "Sobrepeso";
            }
            if (IMC > 40) 
            {
                return "Obesidad";
            }
                return "obesidad extrema";               
        }
    }
}
