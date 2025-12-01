using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CarConstractor
{
    public class Car
    {
        public string Text { get; set; }
        public Car()
        {
            Text = "car object created";
        }

        public string Display()
        {
            return Text;
        }
    }
}