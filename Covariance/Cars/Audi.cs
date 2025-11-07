namespace CovarianceAndContravariance
{
    public class Audi : ICar
    {
        public string Model { get; }

        public Audi(string model)
        {
            Model = model;
        }
    }
}
