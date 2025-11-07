namespace CovarianceAndContravariance
{
    public class BMW : ICar
    {
        public string Model { get; }

        public BMW(string model)
        {
            Model = model;
        }
    }
}
