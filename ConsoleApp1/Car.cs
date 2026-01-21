using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Car : Vehicle
    {

        public Car(int id, string model, int year, string color)
            : base(id, model, year, color)
        {
        }

        public override void ShowShortInfo()
        {
            Console.Write("Car ");
            base.ShowShortInfo();
        }

    }

}
