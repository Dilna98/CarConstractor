using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CarConstractor
{
    public partial class ConstractorProgram : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Car obj1 = new Car();
            TextBox3.Text = obj1.Display();
            Student obj2 = new Student("ANU",15);
            TextBox2.Text = obj2.Displayresult();
            Rectangle obj3 = new Rectangle(5);
            TextBox1.Text = obj3.Displayarea().ToString();
        }
    }
}