using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Xml.Linq;

namespace CarConstractor
{
    public class Rectangle
    {
        public int area;
        
        public Rectangle(int a)
        {
            this.area = a;
        }

        public Rectangle(Rectangle r)
        {
            this.area = r.area;
        }
        public int Displayarea()
        {
            return  area * area;
        }
        
    }
}
