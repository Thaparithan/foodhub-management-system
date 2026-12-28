using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace foodhub.Com_codes
{
    public class FormNavigator
    {
        public static void OpenForm(Form currentForm, Form targetForm)
        {
            targetForm.Show();
            currentForm.Hide();
        }

        public static void Logout(Form currentForm)
        {
            LOGINPAGE login = new LOGINPAGE(); 
            login.Show();
            currentForm.Hide();
        }
    }
}
