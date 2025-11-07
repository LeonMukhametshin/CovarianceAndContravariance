namespace CovarianceAndContravariance
{
    public class Examples
    {
        private static void Main(string[] args)
        {
            CovarianceExample();
            ContravarianceExample();
        }

        private static void CovarianceExample()
        {
            IEnumerable<Audi> audiModels = new List<Audi>()
            {
                new Audi("R8"),
                new Audi("A4"),
                new Audi("Q7")
            };
            IEnumerable<ICar> cars = audiModels;

            foreach (var audi in cars)
            {
                Console.WriteLine(audi.Model);
            }
        }

        private static void ContravarianceExample()
        {
            ICarService<ICar> baseCarService = new UnivercalCarService();

            ICarService<Audi> audiService = baseCarService;
            ICarService<BMW> bmwService = baseCarService;

            Audi myAudi = new("R8");
            BMW myBMW = new("M5");

            audiService.ServeceCar(myAudi);
            bmwService.ServeceCar(myBMW);
        }
    }
}