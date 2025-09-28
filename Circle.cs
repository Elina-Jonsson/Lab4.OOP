using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4.OOP
{
    internal class Circle  // create class
    {
        // private variabel that stores circles radius 
        private double _radius;

      
        // constructor - a method that is called when a new object of the class is created
        public Circle(double r)
        {
            _radius = r;

           /* if (r >= 0) // för mitt andra program
            {
                _radius = r;
            }
            else 
            {
                //standard value if radius is unvalid
                _radius = 0;
            }
            */
        }

        // method that calculate and returns area
        public double GetArea()
        {
            return Math.PI * _radius * _radius;

        }
    }
}
