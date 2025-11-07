namespace CovarianceAndContravariance
{
    public interface ICarService<in T> where T : ICar
    {
        void ServeceCar(T car);
    }
}
