using Fine.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.X509Certificates;

namespace Fine.Controllers
{
    public class CarController : Controller
    {
        List<Car> _cars = new List<Car>();
        public CarController()
        {
            _cars.Add(new Car
            {
                Id = 1,
                Model = "BMW M5",
                Year = new DateOnly(2022, 5, 10),
                OwnerName = "Əli Məmmədov",
                PassengerCount = 5,
                Passport = "AA1234567",
                Fuel = "Benzin",
                Point = 9.5
            });

            _cars.Add(new Car
            {
                Id = 2,
                Model = "Mercedes S-Class",
                Year = new DateOnly(2023, 1, 15),
                OwnerName = "Vüsal Hüseynov",
                PassengerCount = 4,
                Passport = "ZE998877",
                Fuel = "Dizel",
                Point = 9.8
            });

            _cars.Add(new Car
            {
                Id = 3,
                Model = "Audi A6",
                Year = new DateOnly(2021, 11, 20),
                OwnerName = "Leyla Əliyeva",
                PassengerCount = 5,
                Passport = "AA001122",
                Fuel = "Hibrid",
                Point = 9.2
            });

            _cars.Add(new Car
            {
                Id = 4,
                Model = "Tesla Model S",
                Year = new DateOnly(2023, 6, 1),
                OwnerName = "Anar Qasımov",
                PassengerCount = 5,
                Passport = "MY776655",
                Fuel = "Elektrik",
                Point = 10.0
            });

            _cars.Add(new Car
            {
                Id = 5,
                Model = "Toyota Camry",
                Year = new DateOnly(2020, 3, 12),
                OwnerName = "Elnur Rzayev",
                PassengerCount = 5,
                Passport = "CB554433",
                Fuel = "Benzin",
                Point = 8.5
            });

            _cars.Add(new Car
            {
                Id = 6,
                Model = "Hyundai Santa Fe",
                Year = new DateOnly(2022, 8, 25),
                OwnerName = "Nigar Vəliyeva",
                PassengerCount = 7,
                Passport = "AA443322",
                Fuel = "Dizel",
                Point = 8.9
            });

            _cars.Add(new Car
            {
                Id = 7,
                Model = "Kia K5",
                Year = new DateOnly(2021, 4, 18),
                OwnerName = "Rəşad Bağırov",
                PassengerCount = 5,
                Passport = "ZE112233",
                Fuel = "Qaz",
                Point = 8.2
            });

            _cars.Add(new Car
            {
                Id = 8,
                Model = "Porsche Taycan",
                Year = new DateOnly(2023, 10, 5),
                OwnerName = "Fuad Muradov",
                PassengerCount = 4,
                Passport = "AA887766",
                Fuel = "Elektrik",
                Point = 9.9
            });

            _cars.Add(new Car
            {
                Id = 9,
                Model = "Volvo XC90",
                Year = new DateOnly(2022, 12, 12),
                OwnerName = "Səbinə Həsənova",
                PassengerCount = 7,
                Passport = "MY112244",
                Fuel = "Hibrid",
                Point = 9.4
            });

            _cars.Add(new Car
            {
                Id = 10,
                Model = "Lexus RX450",
                Year = new DateOnly(2021, 7, 30),
                OwnerName = "Tural Abbasov",
                PassengerCount = 5,
                Passport = "AA556677",
                Fuel = "Benzin",
                Point = 9.1
            });
        }
        public IActionResult Index()
        {
             
            return View(_cars.ToList());
        }
    }
}

