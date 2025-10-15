namespace IMC.Model
{
    public static class IndiceDeMasaCorporalLib
    {
        public static decimal IndiceDeMasaCorporal(decimal peso, decimal estatura)
        {
            return peso / (estatura * estatura);
        }

        public static string DeterminaEstadoNutricional(decimal IMC)
        {
            if (IMC < 18.5m)
            {
                return "Peso bajo";
            }
            if (IMC < 25m)
            {
                return "Peso normal";
            }
            if (IMC < 30M)
            {
                return "Sobrepeso";
            }
            if (IMC < 40)
            {
                return "Obesidad";
            }
            return "obesidad extrema";
        }
    }
}
