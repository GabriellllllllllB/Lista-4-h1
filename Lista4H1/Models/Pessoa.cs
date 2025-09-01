namespace Lista4H1.Models
{
    public class Pessoa
    {
        public string nome { get; set; }
        public string CPF { get; set; }
        public string peso { get; set; }
        public string altura { get; set; }
        public string IMC { get; set; }

        public double CalcularIMC()
        {
            double pesoDouble = double.Parse(peso);
            double alturaDouble = double.Parse(altura);
            double imc = pesoDouble / (alturaDouble * alturaDouble);
            IMC = imc.ToString("F2");
            return imc;
        }
    }
}
