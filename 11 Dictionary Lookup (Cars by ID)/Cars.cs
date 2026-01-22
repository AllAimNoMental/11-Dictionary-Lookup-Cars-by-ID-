using System;
using System.Collections.Generic;
using System.Text;

namespace Cars
{
    public class Car
    {
        public Guid Id;
       public  string Model;

       public Car(string model)
        {
            Id = Guid.NewGuid();
            Model = model;
        }
    }
}
