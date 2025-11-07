namespace CovarianceAndContravariance
{
    public class UnivercalCarService : ICarService<ICar>
    {
        public void ServeceCar(ICar car)
        {
            Console.WriteLine($"Обслуживаем {car.Model}");
        }
    }
}
