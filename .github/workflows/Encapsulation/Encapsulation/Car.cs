using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulation
{
    public interface IVehicle
    {
        void Start();
        void Stop();
    }
    public class Car : IVehicle
    {
        public virtual int Horses { get; set; }
        public virtual string Brand { get; set; }
        public Car(int horses, string brand)
        {
            Horses = horses;
            Brand = brand;
        }
        public void Start()
        {
            throw new ArgumentException("The car is start.");
        }
        public void Stop()
        {
            throw new ArgumentException("The car is not started.");
        }
    }
    public class SportCar : Car
    {
      
        public SportCar(int horses, string brand) : base(horses, brand)
        {
        }
    }
}
